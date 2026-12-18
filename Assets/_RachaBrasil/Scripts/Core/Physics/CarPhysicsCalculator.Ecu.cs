using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Physics
{
    /// <summary>Leitura dos mapas da injeção num giro e pressão (o que a tela da injeção mostra).</summary>
    public struct EcuReadout
    {
        /// <summary>Lambda da mistura em carga total (1 = estequiométrica; menor = mais rica).</summary>
        public float lambda;
        /// <summary>Ponto de ignição em relação ao ponto de referência do motor (graus), já somadas todas as tabelas.</summary>
        public float timingDeg;
        /// <summary>Ponto de ignição em relação ao mapa padrão que o módulo gerou (graus): o que o jogador mexeu.</summary>
        public float timingVsDefaultDeg;
        /// <summary>Quanto da vazão dos bicos está sendo usada (1 = no limite).</summary>
        public float injectorDuty;
        /// <summary>Índice de detonação (graus; &gt; 0 = detonando).</summary>
        public float knockDeg;
        /// <summary>Potência relativa ao motor sem mapa (mistura e ponto de referência; 1 = igual).</summary>
        public float powerFactor;
    }

    /// <summary>
    /// Injeção programável: como os mapas mexem no motor.
    ///
    /// MAPA PADRÃO. Ao montar a injeção (ou no GERAR MAPA PADRÃO) o módulo gera um mapa base para as
    /// peças montadas, rico e com ponto atrasado, que rende no máximo 80% do mapa acertado em cada giro
    /// (<see cref="GenerateDefaultEcuMap"/>). As tabelas do jogador somam sobre ele. Sem mapa base (carros
    /// prontos, adversários) a referência é a mistura e o ponto do motor sem mapa.
    ///
    /// MISTURA. A referência é lambda 0,85 no aspirado e 0,78 no turbo. O mapa base mais a
    /// compensação de combustível (%) mudam o lambda:  λ = λ_ref / (1 + comp/100).
    ///   Potência ∝ 1 − 3·(λ − 0,87)²   (o máximo fica perto de λ 0,87)
    ///   Mais pobre que o padrão: soma detonação como bico faltando (25° a cada 100%)
    ///   Mais rico: esfria a câmara (−0,15° por %, até −3°) e gasta mais vazão de bico
    ///
    /// PONTO. Ponto total = ajuste rápido + mapa por rotação + compensação por pressão + ponto por tempo,
    /// com o mesmo efeito do ajuste rápido: adiantar rende até +10% de torque no MBT (+8°), numa curva que
    /// dá mais nos primeiros graus (+1° ≈ +2,3%, +4° ≈ +7,5%); passar do MBT ou atrasar perde 1,2% por grau,
    /// e cada grau entra inteiro no índice de detonação.
    ///
    /// 2-STEP. O atraso do ponto joga calor no escape: fluxo para encher a turbina × (1 + 0,035 × atraso).
    /// O enriquecimento esfria. Calor acima do padrão gasta a turbina pelo tempo segurando no 2-step.
    ///
    /// POR TEMPO. Depois da largada, o ponto por tempo atrasa e a rotação por tempo corta a ignição se o
    /// giro passar da curva (o pneu patinando faz o giro subir): controle de tração passivo, como na pista.
    /// </summary>
    public static partial class CarPhysicsCalculator
    {
        /// <summary>Ganho/perda de torque por grau de ponto em relação ao mapa padrão.</summary>
        public static float TimingMult(float timingDeg)
        {
            if (timingDeg < 0f) return 1f + PhysicsConstants.TimingLossPerDeg * timingDeg;
            if (timingDeg > PhysicsConstants.TimingMbtDeg)
                return 1f + PhysicsConstants.TimingMbtGain -
                       PhysicsConstants.TimingLossPerDeg * (timingDeg - PhysicsConstants.TimingMbtDeg);
            float toMbt = 1f - timingDeg / PhysicsConstants.TimingMbtDeg;
            return 1f + PhysicsConstants.TimingMbtGain * (1f - toMbt * toMbt);
        }

        /// <summary>Copia os mapas do acerto para o spec (só com injeção programável).</summary>
        private static void ResolveEcu(VehicleSpec s, CarBuild build, TuneLimits limits)
        {
            s.baseLambda = s.hasTurbo ? PhysicsConstants.BaseLambdaTurbo : PhysicsConstants.BaseLambdaNa;
            s.twoStepSpoolBonus = PhysicsConstants.TwoStepSpoolBonus;
            s.twoStepHeat = 1f;
            s.ecuActive = false;
            s.ecuTimingByTimeDeg = null;
            s.ecuRpmByTime = null;
            s.boostCapByGear = null;
            s.tcSlipTarget = null;
            s.ecuBaseFuelByRpmPct = null;
            s.ecuBaseIgnitionByRpmDeg = null;

            EcuMap ecu = build.tune.ecu;
            if (!limits.HasEcu || ecu == null || !ecu.generated) return;

            s.ecuActive = true;
            s.ecuRpmAxis = EcuMap.RpmAxis(limits.revLimitMax);
            s.ecuBoostAxis = EcuMap.BoostAxis(Mathf.Max(s.hasTurbo ? s.turboMaxBoostBar : 0f, 0.5f));
            s.ecuFuelByRpmPct = AnyNonZero(ecu.fuelByRpmPct) ? (float[])ecu.fuelByRpmPct.Clone() : null;
            s.ecuIgnitionByRpmDeg = AnyNonZero(ecu.ignitionByRpmDeg) ? (float[])ecu.ignitionByRpmDeg.Clone() : null;
            s.ecuFuelByBoostPct = s.hasTurbo && AnyNonZero(ecu.fuelByBoostPct) ? (float[])ecu.fuelByBoostPct.Clone() : null;
            s.ecuIgnitionByBoostDeg = s.hasTurbo && AnyNonZero(ecu.ignitionByBoostDeg)
                ? (float[])ecu.ignitionByBoostDeg.Clone()
                : null;
            if (ecu.HasBaseMap)
            {
                s.ecuBaseFuelByRpmPct = (float[])ecu.baseFuelByRpmPct.Clone();
                s.ecuBaseIgnitionByRpmDeg = (float[])ecu.baseIgnitionByRpmDeg.Clone();
            }

            // 2-step: atraso enche a turbina; calor sem enriquecimento gasta a turbina.
            if (s.hasTwoStep)
            {
                s.twoStepSpoolBonus = Mathf.Abs(ecu.twoStepRetardDeg - EcuMap.DefaultTwoStepRetardDeg) < 0.001f
                    ? PhysicsConstants.TwoStepSpoolBonus
                    : 1f + PhysicsConstants.TwoStepSpoolPerRetardDeg * ecu.twoStepRetardDeg;
                s.twoStepHeat = TwoStepHeat(ecu.twoStepRetardDeg, ecu.twoStepEnrichPct) /
                                TwoStepHeat(EcuMap.DefaultTwoStepRetardDeg, EcuMap.DefaultTwoStepEnrichPct);
                s.twoStepRetardDeg = ecu.twoStepRetardDeg;
                s.twoStepEnrichPct = ecu.twoStepEnrichPct;
            }

            if (limits.HasAdvancedEcu)
            {
                if (ecu.timeTimingEnabled && AnyNonZero(ecu.timingByTimeDeg))
                    s.ecuTimingByTimeDeg = (float[])ecu.timingByTimeDeg.Clone();
                if (ecu.timeRpmEnabled)
                    s.ecuRpmByTime = (float[])ecu.rpmByTime.Clone();

                // Controle de tração ativo: o FT-600 vem com os sensores de roda (tração x livre).
                if (ecu.tractionEnabled && ecu.tractionSlipPct != null &&
                    (ecu.tractionRetardDeg > 0f || ecu.tractionCutPct > 0f || (s.hasTurbo && ecu.tractionBoostCutBar > 0f)))
                {
                    s.tcSlipTarget = new float[ecu.tractionSlipPct.Length];
                    for (int i = 0; i < s.tcSlipTarget.Length; i++) s.tcSlipTarget[i] = ecu.tractionSlipPct[i] * 0.01f;
                    s.tcMinSlip = ecu.tractionMinSlipPct * 0.01f;
                    s.tcReaction = ecu.tractionReaction;
                    s.tcMaxRetardDeg = ecu.tractionRetardDeg;
                    s.tcMaxCut = ecu.tractionCutPct * 0.01f;
                    s.tcBoostCutBar = s.hasTurbo ? ecu.tractionBoostCutBar : 0f;
                    s.tcStartSec = ecu.tractionStartSec;
                }

                if (s.hasTurbo)
                {
                    s.boostCapByGear = new float[s.gearCount];
                    s.boostCapByGear[0] = float.MaxValue; // 1ª: pressão de largada (hasLaunchBoost)
                    for (int g = 1; g < s.gearCount; g++)
                    {
                        float bar = g - 1 < ecu.boostByGearBar.Length ? ecu.boostByGearBar[g - 1] : 0f;
                        s.boostCapByGear[g] = bar > 0f ? Mathf.Clamp(bar, TuningRules.BoostMinBar, s.targetBoostBar) : float.MaxValue;
                    }
                }
            }
        }

        /// <summary>Shift light por marcha: troca os giros ideais pelos que o jogador gravou.</summary>
        private static void ApplyShiftLightOverrides(VehicleSpec s, CarBuild build)
        {
            EcuMap ecu = build.tune.ecu;
            if (!s.ecuActive || ecu == null || ecu.shiftRpm == null) return;
            for (int g = 0; g < s.gearCount - 1 && g < ecu.shiftRpm.Length; g++)
                if (ecu.shiftRpm[g] > 0f)
                    s.shiftRpm[g] = Mathf.Min(ecu.shiftRpm[g], s.revLimitRpm - 50f);
        }

        private static float TwoStepHeat(float retardDeg, float enrichPct)
        {
            return Mathf.Max(0.05f, retardDeg / 10f) * (1f - 0.5f * Mathf.Clamp01(enrichPct / 40f));
        }

        private static bool AnyNonZero(float[] values)
        {
            if (values == null) return false;
            for (int i = 0; i < values.Length; i++)
                if (Mathf.Abs(values[i]) > 0.0001f) return true;
            return false;
        }

        // =====================================================================
        //  MISTURA
        // =====================================================================

        /// <summary>Mapa base de injeção que o módulo gerou, num giro (%; 0 sem mapa base).</summary>
        public static float EcuBaseFuelPct(VehicleSpec s, float rpm)
        {
            return s.ecuActive && s.ecuBaseFuelByRpmPct != null ? EcuMap.Interpolate(s.ecuRpmAxis, s.ecuBaseFuelByRpmPct, rpm) : 0f;
        }

        /// <summary>Mapa base de ignição que o módulo gerou, num giro (graus; 0 sem mapa base).</summary>
        public static float EcuBaseIgnitionDeg(VehicleSpec s, float rpm)
        {
            return s.ecuActive && s.ecuBaseIgnitionByRpmDeg != null
                ? EcuMap.Interpolate(s.ecuRpmAxis, s.ecuBaseIgnitionByRpmDeg, rpm)
                : 0f;
        }

        /// <summary>
        /// Combustível total (%) sobre a mistura de referência num giro e pressão: mapa base +
        /// compensação por rotação + compensação por pressão.
        /// </summary>
        public static float EcuFuelPct(VehicleSpec s, float rpm, float boostBar)
        {
            if (!s.ecuActive) return 0f;
            float pct = EcuBaseFuelPct(s, rpm);
            if (s.ecuFuelByRpmPct != null) pct += EcuMap.Interpolate(s.ecuRpmAxis, s.ecuFuelByRpmPct, rpm);
            if (s.ecuFuelByBoostPct != null) pct += EcuMap.Interpolate(s.ecuBoostAxis, s.ecuFuelByBoostPct, Mathf.Max(0f, boostBar));
            return Mathf.Clamp(pct, -60f, 80f);
        }

        /// <summary>Lambda em carga total para uma compensação de combustível.</summary>
        public static float LambdaFor(VehicleSpec s, float fuelPct)
        {
            return s.baseLambda / Mathf.Max(0.2f, 1f + fuelPct * 0.01f);
        }

        /// <summary>Potência relativa por lambda: 1 − 3·(λ − 0,87)², com piso.</summary>
        public static float LambdaPowerFactor(float lambda)
        {
            float d = lambda - PhysicsConstants.BestPowerLambda;
            return Mathf.Max(0.3f, 1f - PhysicsConstants.LambdaPowerK * d * d);
        }

        /// <summary>Potência relativa ao mapa padrão para uma compensação de combustível.</summary>
        public static float MixturePowerMult(VehicleSpec s, float fuelPct)
        {
            if (fuelPct == 0f) return 1f;
            return LambdaPowerFactor(LambdaFor(s, fuelPct)) / LambdaPowerFactor(s.baseLambda);
        }

        /// <summary>Combustível (%) sobre a referência que dá a lambda de máxima potência.</summary>
        public static float BestPowerFuelPct(VehicleSpec s)
        {
            return (s.baseLambda / PhysicsConstants.BestPowerLambda - 1f) * 100f;
        }

                /// <summary>Graus de detonação da mistura: pobre soma, rica esfria (até −3°).</summary>
        public static float MixtureKnockDeg(float fuelPct)
        {
            if (fuelPct < 0f) return -fuelPct * 0.01f * PhysicsConstants.LeanKnockDeg;
            return -Mathf.Min(PhysicsConstants.RichCoolingMaxDeg, fuelPct * PhysicsConstants.RichCoolingDegPerPct);
        }

        // =====================================================================
        //  PONTO
        // =====================================================================

        /// <summary>
        /// Ponto total em relação ao ponto de referência do motor (graus): ajuste rápido + mapa base +
        /// mapa por rotação + compensação por pressão + <paramref name="extraDeg"/> (ponto por tempo).
        /// </summary>
        public static float EcuTimingDeg(VehicleSpec s, float rpm, float boostBar, float extraDeg = 0f)
        {
            float timing = s.timingDeg + extraDeg;
            if (s.ecuActive)
            {
                timing += EcuBaseIgnitionDeg(s, rpm);
                if (s.ecuIgnitionByRpmDeg != null) timing += EcuMap.Interpolate(s.ecuRpmAxis, s.ecuIgnitionByRpmDeg, rpm);
                if (s.ecuIgnitionByBoostDeg != null)
                    timing += EcuMap.Interpolate(s.ecuBoostAxis, s.ecuIgnitionByBoostDeg, Mathf.Max(0f, boostBar));
            }

            return Mathf.Clamp(timing, PhysicsConstants.EcuTimingMinDeg, PhysicsConstants.EcuTimingMaxDeg);
        }

        // =====================================================================
        //  CONTROLE DE TRAÇÃO ATIVO
        // =====================================================================

        /// <summary>Quanto o nível do controle sobe por segundo, por ponto de reação, a cada 10% de erro.</summary>
        public const float TractionLevelRatePerReaction = 1.5f;

        /// <summary>Quantas vezes mais rápido o controle devolve a potência do que tira.</summary>
        public const float TractionReleaseFactor = 4f;

        /// <summary>Alvo de patinação (fração) do controle de tração no instante <paramref name="timeSec"/>.</summary>
        public static float TractionSlipTarget(VehicleSpec s, float timeSec)
        {
            return s.tcSlipTarget != null ? EcuMap.Interpolate(EcuMap.TimeAxisSec, s.tcSlipTarget, timeSec) : float.MaxValue;
        }

        /// <summary>
        /// Controle de tração ativo, como no módulo: compara a roda de tração com a roda livre
        /// (<see cref="RunState.slip"/>, do passo anterior). Patinou acima do mínimo e do alvo, ele
        /// entra; o nível sobe com o erro e com a reação (1 a 10). Primeiro atrasa o ponto até o
        /// máximo; se não segurar, corta ignição também. Abaixo do alvo, devolve aos poucos. Parado
        /// na troca e antes do tempo de início.
        /// </summary>
        public static void UpdateTractionControl(VehicleSpec s, RunState st, bool shifting, float dt)
        {
            if (s.tcSlipTarget == null || st.broken || !st.launched || st.time < s.tcStartSec)
            {
                st.tcLevel = 0f;
                st.tcRetardDeg = 0f;
                st.tcCut = 0f;
                st.tcActive = false;
                return;
            }

            if (!shifting)
            {
                float target = TractionSlipTarget(s, st.time);
                float slip = st.slip;
                if (st.tcLevel > 0f || (slip > s.tcMinSlip && slip > target))
                {
                    // Sobe com o erro; abaixo do alvo devolve mais rápido (não segura o motor à toa).
                    float error = Mathf.Clamp(slip - target, -0.15f, 0.30f);
                    if (error < 0f) error *= TractionReleaseFactor;
                    float stages = (s.tcMaxRetardDeg > 0f ? 1f : 0f) + (s.tcMaxCut > 0f ? 1f : 0f);
                    st.tcLevel = Mathf.Clamp(st.tcLevel + dt * TractionLevelRatePerReaction * s.tcReaction * error / 0.10f, 0f,
                        Mathf.Max(1f, stages));
                }
            }

            float level = st.tcLevel;
            if (s.tcMaxRetardDeg > 0f)
            {
                st.tcRetardDeg = Mathf.Min(level, 1f) * s.tcMaxRetardDeg;
                st.tcCut = Mathf.Clamp01(level - 1f) * s.tcMaxCut;
            }
            else
            {
                st.tcRetardDeg = 0f;
                st.tcCut = Mathf.Min(level, 1f) * s.tcMaxCut;
            }

            st.tcActive = level > 0f;
        }

        /// <summary>Pressão máxima com o controle de tração tirando pressão (bar).</summary>
        public static float TractionBoostCap(VehicleSpec s, RunState st, float capBar)
        {
            if (!st.tcActive || s.tcBoostCutBar <= 0f) return capBar;
            float top = Mathf.Min(capBar, s.targetBoostBar);
            return Mathf.Max(0f, top - s.tcBoostCutBar * Mathf.Min(1f, st.tcLevel));
        }

        /// <summary>Graus do ponto por tempo no instante <paramref name="timeSec"/> depois da largada.</summary>
        public static float TimeTimingDeg(VehicleSpec s, float timeSec)
        {
            return s.ecuTimingByTimeDeg != null ? EcuMap.Interpolate(EcuMap.TimeAxisSec, s.ecuTimingByTimeDeg, timeSec) : 0f;
        }

        /// <summary>Rotação máxima da rotação por tempo (ou <see cref="float.MaxValue"/> desligada).</summary>
        public static float TimeRpmLimit(VehicleSpec s, float timeSec)
        {
            return s.ecuRpmByTime != null ? EcuMap.Interpolate(EcuMap.TimeAxisSec, s.ecuRpmByTime, timeSec) : float.MaxValue;
        }

        /// <summary>Fração do torque que sobra com o corte da rotação por tempo (progressivo em 200 rpm).</summary>
        public static float TractionCutFactor(VehicleSpec s, float rpm, float timeSec)
        {
            float limit = TimeRpmLimit(s, timeSec);
            if (rpm <= limit) return 1f;
            float t = Mathf.Clamp01((rpm - limit) / PhysicsConstants.TractionCutProgressionRpm);
            return Mathf.Lerp(1f, PhysicsConstants.LimiterTorqueFactor, t);
        }

        // =====================================================================
        //  LEITURA (tela da injeção)
        // =====================================================================

        /// <summary>
        /// O que a "sonda" e o módulo mostrariam em carga total num giro e pressão: lambda, ponto,
        /// uso dos bicos, detonação e potência relativa ao mapa padrão.
        /// </summary>
        public static EcuReadout ReadEcu(VehicleSpec s, float rpm, float boostBar)
        {
            float lean;
            EngineTorqueKgfm(s, rpm, boostBar, 1f, out lean);
            float fuelPct = EcuFuelPct(s, rpm, boostBar);
            float timing = EcuTimingDeg(s, rpm, boostBar);
            return new EcuReadout
            {
                lambda = LambdaFor(s, fuelPct) / Mathf.Max(0.05f, 1f - lean),
                timingDeg = timing,
                timingVsDefaultDeg = timing - EcuBaseIgnitionDeg(s, rpm),
                injectorDuty = InjectorDuty(s, rpm, boostBar, fuelPct, 1f),
                knockDeg = KnockIndexDeg(s, rpm, boostBar, lean, 0f),
                powerFactor = MixturePowerMult(s, fuelPct) * TimingMult(timing)
            };
        }

        /// <summary>
        /// Uso dos bicos (1 = vazão máxima) num giro, pressão e borboleta: o ar que o motor puxa vira
        /// pedido de combustível, mais a compensação do mapa.
        /// </summary>
        public static float InjectorDuty(VehicleSpec s, float rpm, float boostBar, float fuelPct, float throttle)
        {
            if (s.fuelFlowCapCv <= 0f) return 0f;
            float airTorque = NaturalTorqueKgfm(s, rpm);
            float manifoldBar = s.ambientPressureBar + (s.hasTurbo ? Mathf.Max(0f, boostBar) : 0f);
            float pressureRatio = manifoldBar / PhysicsConstants.SeaLevelPressureBar;
            airTorque *= (pressureRatio <= 1f ? pressureRatio : Mathf.Pow(pressureRatio, s.chargeCoolingExponent)) * s.intakeTempFactor;
            if (s.hasTurbo) airTorque *= PhysicsConstants.TurboBackpressureMult;
            float airPowerCv = PowerCv(airTorque, rpm);
            if (s.hasTurbo) airPowerCv = Mathf.Min(airPowerCv, s.turboFlowCapCv);
            float demand = airPowerCv * s.fuelFlowFactor * (1f + fuelPct * 0.01f) * Mathf.Clamp01(throttle);
            return demand / s.fuelFlowCapCv;
        }

        /// <summary>
        /// Detonação que a puxada tem de verdade (o maior índice com o pé no fundo, o mesmo que pesa no
        /// risco e no desgaste); sem puxada, o pior caso de <see cref="MaxKnockIndexDeg"/>. É o que os
        /// avisos mostram: o pior caso supõe a pressão cheia em giro onde a turbina ainda não encheu.
        /// </summary>
        public static float RunKnockDeg(VehicleSpec s, RunState st)
        {
            return st != null && st.maxKnockDeg > float.MinValue ? st.maxKnockDeg : MaxKnockIndexDeg(s);
        }

        /// <summary>
        /// Pior índice de detonação ao longo do giro com a pressão do mapa cheia (pior caso: serve para
        /// os acertos automáticos deixarem folga; para avisar o jogador use <see cref="RunKnockDeg"/>).
        /// </summary>
        public static float MaxKnockIndexDeg(VehicleSpec s)
        {
            if (!s.ecuActive) return KnockIndexDeg(s, s.targetBoostBar, 0f);
            float worst = float.MinValue;
            for (float rpm = s.peakTorqueRpm; rpm <= s.revLimitRpm; rpm += 250f)
                worst = Mathf.Max(worst, KnockIndexDeg(s, rpm, s.targetBoostBar, 0f, 0f));
            return worst;
        }

        /// <summary>Compensação de combustível mais pobre (mais negativa) usada em carga total.</summary>
        public static float MinFuelPctUnderLoad(VehicleSpec s)
        {
            if (!s.ecuActive) return 0f;
            float worst = 0f;
            for (float rpm = s.peakTorqueRpm; rpm <= s.revLimitRpm; rpm += 250f)
                worst = Mathf.Min(worst, EcuFuelPct(s, rpm, SteadyBoostBar(s, rpm, 1f)));
            return worst;
        }

        /// <summary>Compensação de combustível mais rica usada em carga total.</summary>
        public static float MaxFuelPctUnderLoad(VehicleSpec s)
        {
            if (!s.ecuActive) return 0f;
            float worst = 0f;
            for (float rpm = s.peakTorqueRpm; rpm <= s.revLimitRpm; rpm += 250f)
                worst = Mathf.Max(worst, EcuFuelPct(s, rpm, SteadyBoostBar(s, rpm, 1f)));
            return worst;
        }

        // =====================================================================
        //  MAPA PADRÃO (o que o módulo gera para as peças montadas)
        // =====================================================================

        /// <summary>
        /// Gera o mapa padrão da injeção para as peças montadas, como o gerenciador de ajustes do
        /// módulo: zera as compensações e grava um mapa base rico (lambda ~0,70) e com ponto
        /// atrasado, seguro, que rende no máximo <see cref="EcuMap.DefaultMapPerformance"/> do torque
        /// do mapa acertado em cada giro do eixo. O resto o jogador tira acertando os mapas.
        /// Sem injeção programável só zera o mapa e tira o mapa base. Devolve se gerou o mapa base.
        /// </summary>
        public static bool GenerateDefaultEcuMap(CarBuild build)
        {
            if (build.tune.ecu == null) build.tune.ecu = EcuMap.CreateDefault(build.GearCount);
            EcuMap ecu = build.tune.ecu;
            ecu.ResetToDefault(build.GearCount);
            ecu.ClearBaseMap();
            TuningRules.ClampTune(build);
            if (!TuningRules.GetLimits(build).HasEcu) return false;

            // Dinamômetro (nível do mar, 20 °C), mapa zerado e sem mapa base: a referência do motor.
            VehicleSpec s = BuildSpec(build, null);
            if (!s.ecuActive) return false;

            var fuel = new float[EcuMap.RpmPoints];
            var ignition = new float[EcuMap.RpmPoints];
            for (int i = 0; i < EcuMap.RpmPoints; i++)
            {
                float rpm = s.ecuRpmAxis[i];
                float boost = SteadyBoostBar(s, rpm, 1f);
                DefaultMapPoint(s, rpm, boost, out fuel[i], out ignition[i]);
            }

            ecu.SetBaseMap(fuel, ignition);
            return true;
        }

        /// <summary>
        /// Depois de trocar peça ou combustível. Injeção programável recém-montada com o mapa no padrão
        /// ganha o mapa padrão gerado para o carro; e, enquanto o jogador não mexe no mapa padrão gerado,
        /// ele acompanha as peças novas (vale de novo no máximo 80% do acertado). Mapa próprio do
        /// jogador fica como está: com peça nova, acertar de novo é com ele.
        /// </summary>
        public static void RefreshDefaultEcuMap(CarBuild build, bool injectionInstalled)
        {
            EcuMap ecu = build.tune.ecu;
            if (ecu != null && !ecu.IsDefault) return;
            if (injectionInstalled || (ecu != null && ecu.HasBaseMap)) GenerateDefaultEcuMap(build);
        }

        /// <summary>
        /// Melhor torque que o mapa consegue num giro e pressão sem detonar (o "mapa acertado"): para
        /// cada mistura, o ponto mais adiantado que não detona (adiantar além do MBT, 8°, perde torque).
        /// Usa as tabelas de rotação do <paramref name="s"/> e as deixa como estavam.
        /// </summary>
        public static float BestEcuTorqueKgfm(VehicleSpec s, float rpm, float boostBar, out float fuelPct, out float ignitionDeg)
        {
            float[] savedFuel = s.ecuFuelByRpmPct;
            float[] savedIgnition = s.ecuIgnitionByRpmDeg;
            float[] savedBaseFuel = s.ecuBaseFuelByRpmPct;
            float[] savedBaseIgnition = s.ecuBaseIgnitionByRpmDeg;
            s.ecuBaseFuelByRpmPct = null;
            s.ecuBaseIgnitionByRpmDeg = null;

            float best = float.MinValue;
            fuelPct = 0f;
            ignitionDeg = 0f;
            float fallback = float.MinValue;
            float fallbackFuel = 0f;
            float bestPowerFuel = BestPowerFuelPct(s);
            float tableMin = EcuMap.IgnitionRpmMinDeg;
            float tableMax = EcuMap.IgnitionRpmMaxDeg;
            for (float f = -40f; f <= 60f; f += 1f)
            {
                float knock, lean;
                MapPointTorque(s, rpm, boostBar, f, 0f, out knock, out lean);
                // O índice de detonação sobe grau a grau com o ponto.
                float t = Mathf.Clamp(Mathf.Min(-knock, PhysicsConstants.TimingMbtDeg - s.timingDeg), tableMin, tableMax);
                float torque = MapPointTorque(s, rpm, boostBar, f, t, out knock, out lean);
                if (knock > 0.01f)
                {
                    // Detona mesmo com o ponto no mínimo: só vale se nenhuma mistura for segura.
                    if (torque > fallback)
                    {
                        fallback = torque;
                        fallbackFuel = f;
                    }

                    continue;
                }

                // Empate (giro onde o motor já não faz torque): fica a mistura de máxima potência.
                bool tie = Mathf.Abs(torque - best) <= 0.0001f &&
                           Mathf.Abs(f - bestPowerFuel) < Mathf.Abs(fuelPct - bestPowerFuel);
                if (torque > best + 0.0001f || tie)
                {
                    best = torque;
                    fuelPct = f;
                    ignitionDeg = t;
                }
            }

            if (best == float.MinValue)
            {
                best = fallback;
                fuelPct = fallbackFuel;
                ignitionDeg = tableMin;
            }

            s.ecuFuelByRpmPct = savedFuel;
            s.ecuIgnitionByRpmDeg = savedIgnition;
            s.ecuBaseFuelByRpmPct = savedBaseFuel;
            s.ecuBaseIgnitionByRpmDeg = savedBaseIgnition;
            return best;
        }

        /// <summary>Mapa padrão de um ponto do eixo: rico e atrasado até render no máximo 80% do acertado.</summary>
        private static void DefaultMapPoint(VehicleSpec s, float rpm, float boostBar, out float fuelPct, out float ignitionDeg)
        {
            float bestFuel, bestIgnition;
            float best = BestEcuTorqueKgfm(s, rpm, boostBar, out bestFuel, out bestIgnition);
            // 1 ponto de folga: entre os pontos do eixo o mapa é interpolado e não pode passar dos 80%.
            float target = best * (EcuMap.DefaultMapPerformance - 0.01f);

            // Começa rico (lambda ~0,70, pelo menos 5% mais rico que o acertado) com o ponto do acertado
            // e vai atrasando; se o ponto chegar no fim, enriquece mais. Nunca tão longe que as
            // tabelas do jogador não consigam voltar ao acertado.
            float richest = Mathf.Min(bestFuel - EcuMap.FuelPctMin, 60f);
            float mostRetarded = Mathf.Max(bestIgnition - EcuMap.IgnitionRpmMaxDeg, PhysicsConstants.EcuTimingMinDeg - s.timingDeg);
            float rich = (s.baseLambda / EcuMap.DefaultMapLambda - 1f) * 100f;
            float f = Mathf.Min(Mathf.Ceil(Mathf.Max(rich, bestFuel + 5f)), richest);
            float t = Mathf.Floor(bestIgnition * 2f) / 2f;

            float knock, lean;
            float[] savedFuel = s.ecuFuelByRpmPct;
            float[] savedIgnition = s.ecuIgnitionByRpmDeg;
            float[] savedBaseFuel = s.ecuBaseFuelByRpmPct;
            float[] savedBaseIgnition = s.ecuBaseIgnitionByRpmDeg;
            s.ecuBaseFuelByRpmPct = null;
            s.ecuBaseIgnitionByRpmDeg = null;

            // Com os bicos no limite, mapa mais rico não entra: a mistura de verdade empobrece e detona.
            // O mapa padrão só enriquece até onde os bicos entregam.
            float bestLean;
            MapPointTorque(s, rpm, boostBar, bestFuel, bestIgnition, out knock, out bestLean);
            while (f > bestFuel)
            {
                MapPointTorque(s, rpm, boostBar, f, t, out knock, out lean);
                if (lean <= bestLean + 0.001f) break;
                f -= 1f;
            }

            for (int guard = 0; guard < 400; guard++)
            {
                if (MapPointTorque(s, rpm, boostBar, f, t, out knock, out lean) <= target) break;
                if (t - 0.5f >= mostRetarded)
                {
                    t -= 0.5f;
                    continue;
                }

                if (f + 1f > richest) break;
                MapPointTorque(s, rpm, boostBar, f + 1f, t, out knock, out lean);
                if (lean > bestLean + 0.001f) break;
                f += 1f;
            }

            s.ecuFuelByRpmPct = savedFuel;
            s.ecuIgnitionByRpmDeg = savedIgnition;
            s.ecuBaseFuelByRpmPct = savedBaseFuel;
            s.ecuBaseIgnitionByRpmDeg = savedBaseIgnition;
            fuelPct = f;
            ignitionDeg = t;
        }

        /// <summary>Torque em carga total e detonação com o mapa por rotação inteiro em (combustível, ponto).</summary>
        private static float MapPointTorque(VehicleSpec s, float rpm, float boostBar, float fuelPct, float ignitionDeg, out float knock,
            out float lean)
        {
            s.ecuFuelByRpmPct = Filled(fuelPct);
            s.ecuIgnitionByRpmDeg = Filled(ignitionDeg);
            float torque = EngineTorqueKgfm(s, rpm, boostBar, 1f, out lean);
            knock = KnockIndexDeg(s, rpm, boostBar, lean, 0f);
            return torque;
        }

        private static float[] Filled(float value)
        {
            var values = new float[EcuMap.RpmPoints];
            for (int i = 0; i < values.Length; i++) values[i] = value;
            return values;
        }
    }
}
