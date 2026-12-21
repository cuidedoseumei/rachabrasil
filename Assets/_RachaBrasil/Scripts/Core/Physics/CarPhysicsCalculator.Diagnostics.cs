using System.Collections.Generic;
using System.Globalization;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Physics
{
    /// <summary>
    /// Diagnóstico de "peças erradas" (sinergia negativa). As penalidades em si já saem da física
    /// (o carro fica lento ou quebra); aqui elas são DETECTADAS e explicadas ao jogador, como um
    /// mecânico faria, para a tela da oficina.
    /// </summary>
    public static partial class CarPhysicsCalculator
    {
        // Formato numérico brasileiro (vírgula decimal) sem depender das culturas instaladas no aparelho.
        private static readonly NumberFormatInfo PtBr = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = "."
        };

        /// <summary>
        /// Relatório completo de um carro em uma pista e distância: dinamômetro, previsão de tempo,
        /// risco de quebra, avisos e categoria. É a chamada única que a oficina faz a cada mudança.
        /// </summary>
        public static PerformanceSummary Evaluate(CarBuild build, TrackData track, RaceDistance distance,
            RaceCategory category = RaceCategory.Livre)
        {
            if (track != null) category = CategoryRules.ResolveCategory(track, category);

            VehicleSpec spec = BuildSpec(build, track);
            DynoResult dyno = ComputeDyno(spec);
            RunResult run = SimulateRun(spec, distance, DriverProfile.Ideal(), RunOptions.Prediction());
            BreakdownReport breakdown = EstimateBreakdown(run.state);

            var summary = new PerformanceSummary
            {
                spec = spec,
                dyno = dyno,
                predictedRun = run,
                breakdown = breakdown,
                category = CategoryRules.Classify(build),
                parachuteRequired = run.finished && IsParachuteRequired(spec, track, distance, run.trapSpeedKmh)
            };
            summary.warnings = Diagnose(build, track, distance, spec, dyno, run, breakdown);
            if (summary.parachuteRequired)
            {
                summary.warnings.Add(spec.hasParachute
                    ? new BuildWarning(BuildWarningType.ParaquedasObrigatorio, WarningSeverity.Info,
                        "Velocidade final prevista de " + F0(run.trapSpeedKmh) +
                        " km/h: o paraquedas é obrigatório. O seu abre sozinho depois da chegada.")
                    : new BuildWarning(BuildWarningType.ParaquedasObrigatorio, WarningSeverity.Critico,
                        "Velocidade final prevista de " + F0(run.trapSpeedKmh) +
                        " km/h e o carro está sem paraquedas: só no freio ele não para na área de escape."));
            }

            return summary;
        }

        /// <summary>Lista os problemas do projeto, do mais grave ao menos grave.</summary>
        public static List<BuildWarning> Diagnose(CarBuild build, TrackData track, RaceDistance distance,
            VehicleSpec s, DynoResult dyno, RunResult run, BreakdownReport risk)
        {
            var warnings = new List<BuildWarning>();
            FuelProperties fuel = FuelDatabase.Get(build.fuel);
            PartData injection = build.GetPart(PartSlot.Modulo);
            PartSlot weakestTorque, weakestBoost, weakestGearbox;
            EngineTorqueCapacityKgfm(build, out weakestTorque);
            SafeBoostBar(build, out weakestBoost);
            GearboxCapacityMult(build, out weakestGearbox);
            PartData turbo = build.GetPart(PartSlot.Turbina);
            PartData suspension = build.GetPart(PartSlot.Suspensao);
            bool programmable = injection != null && injection.isProgrammable;

            // ------------------------------------------------------------ TURBO
            if (s.hasTurbo)
            {
                // Excesso de turbina em motor pequeno / de baixo giro → turbo lag.
                float fullBoostRpm = dyno.fullBoostRpm;
                if (fullBoostRpm < 0f || fullBoostRpm > s.revLimitRpm * 0.88f)
                {
                    string when = fullBoostRpm < 0f
                        ? "nem chega a encher antes do corte (" + F0(s.revLimitRpm) + " rpm)"
                        : "só enche a " + F0(fullBoostRpm) + " rpm (corte em " + F0(s.revLimitRpm) + ")";
                    warnings.Add(new BuildWarning(BuildWarningType.TurboGrandeDemais, WarningSeverity.Critico,
                        "Turbina grande demais para um motor " + F1(s.displacementL) + ": " + when +
                        ". Turbo lag severo: o carro sai morto."));
                }
                else if (fullBoostRpm > s.revLimitRpm * 0.72f)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.TurboGrandeDemais, WarningSeverity.Atencao,
                        "A turbina só enche a " + F0(fullBoostRpm) + " rpm: faixa útil estreita."));
                }

                if (!s.hasTwoStep && fullBoostRpm > s.revLimitRpm * 0.5f)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.TurboSemTwoStep, WarningSeverity.Atencao,
                        "Sem two-step a turbina não enche com o carro parado: a largada sai sem pressão."));
                }

                float choke = TurboChokeLoss(s);
                if (choke > 0.10f)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.TurbinaAfogada, WarningSeverity.Atencao,
                        "Turbina pequena demais para este motor: falta vazão em alta e você perde cerca de " +
                        F0(choke * 100f) + "% da potência."));
                }

                // Válvula de alívio pequena para a turbina (ou nenhuma): a pressão não desce do que ela faz aberta.
                if (s.wastegateCreepBar > 0.15f && s.wastegateCreepBar > 0.5f * s.targetBoostBar)
                {
                    PartData valve = build.GetPart(PartSlot.Wastegate);
                    bool noValve = !HasInternalWastegate(turbo) && (valve == null || valve.wastegateValveCv <= 0f);
                    warnings.Add(new BuildWarning(BuildWarningType.WastegatePequena,
                        s.wastegateCreepBar > s.targetBoostBar ? WarningSeverity.Critico : WarningSeverity.Atencao,
                        (noValve
                            ? "Turbina de 60 mm para cima não tem válvula interna: sem wastegate externa ela vai sozinha a "
                            : "A wastegate é pequena para a turbina: com ela toda aberta a pressão ainda sobe a ") +
                        F2(s.wastegateCreepBar) + " bar. A injeção não baixa disso, nem na largada" +
                        (s.wastegateCreepBar > s.targetBoostBar
                            ? ", e o que passa do mapa (" + F2(s.targetBoostBar) + " bar) entra sem combustível e detona."
                            : ".")));
                }

                if (turbo != null && !turbo.isFactoryMatchedTurbo && (injection == null || !injection.hasBoostControl))
                {
                    warnings.Add(new BuildWarning(BuildWarningType.TurbinaSemInjecao, WarningSeverity.Atencao,
                        "Sem controle eletrônico a pressão fica presa na mola da válvula (" + F2(s.targetBoostBar) +
                        " bar)."));
                }

                // Pressão alta demais para junta/cabeçote.
                if (s.targetBoostBar > s.safeBoostBar && risk.overBoostRisk >= 0.005f)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.PressaoAcimaDoMotor,
                        risk.overBoostRisk > 0.10f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                        "Pressão de " + F2(s.targetBoostBar) + " bar" +
                        (s.nitroCv > 0f ? " (mais " + F2(NitroLoadBar(s, s.nitroCv)) + " bar do nitro aberto)" : "") +
                        " acima do que o motor aguenta (" + F2(s.safeBoostBar) + " bar). O elo mais fraco é: " + weakestBoost.ToLabel().ToLowerInvariant() +
                        ". Chance de " + s.boostFailure.ToLabel().ToLowerInvariant() + ": " + Pct(risk.overBoostRisk) +
                        " por puxada."));
                }
            }

            // Nitro é pressão positiva entrando pela admissão: a dose soma com a pressão da turbina (ou vale
            // sozinha no aspirado) contra o que junta, pistões, bloco e cabeçote aguentam.
            if (s.nitroCv > 0f && risk.overBoostRisk >= 0.005f && TargetLoadBar(s) > s.safeBoostBar &&
                !(s.hasTurbo && s.targetBoostBar > s.safeBoostBar))
            {
                float nitroBar = NitroLoadBar(s, s.nitroCv);
                warnings.Add(new BuildWarning(BuildWarningType.PressaoAcimaDoMotor,
                    risk.overBoostRisk > 0.10f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    "O nitro de " + F0(s.nitroCv) + " cv enche o cilindro como " + F2(nitroBar) + " bar de turbo" +
                    (s.hasTurbo ? ", por cima dos " + F2(s.targetBoostBar) + " bar da turbina" : "") + ": são " +
                    F2(TargetLoadBar(s)) + " bar para um motor que aguenta " + F2(s.safeBoostBar) +
                    " bar. O elo mais fraco é: " + weakestBoost.ToLabel().ToLowerInvariant() + ". Chance de " +
                    s.boostFailure.ToLabel().ToLowerInvariant() + ": " + Pct(risk.overBoostRisk) +
                    " por puxada. Feche a abertura do nitro" + (s.hasTurbo ? ", baixe a pressão" : "") +
                    " ou reforce o miolo."));
            }

            // ------------------------------------------------------ MIOLO / QUEBRA
            // Muita potência com miolo original → biela quebrada no meio da pista (DNF).
            if (risk.torqueRisk >= 0.01f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.MioloSobrecarregado,
                    risk.torqueRisk > 0.10f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    "O motor faz " + F1(Mathf.Max(dyno.peakTorqueKgfm, run.state.peakTorqueKgfm)) + " kgfm" +
                    (s.nitroCv > 0f ? " com o nitro" : "") + " para um miolo que aguenta " +
                    F1(s.engineTorqueCapacityKgfm) + " kgfm. O elo mais fraco é: " + weakestTorque.ToLabel().ToLowerInvariant() +
                    ". Chance de " + s.torqueFailure.ToLabel().ToLowerInvariant() + ": " + Pct(risk.torqueRisk) +
                    " por puxada."));
            }

            // A detonação da puxada de verdade: além da faixa leve fura pistão; dentro dela só gasta o miolo.
            float knock = RunKnockDeg(s, run != null ? run.state : null);
            if (knock > PhysicsConstants.KnockLightBandDeg)
            {
                warnings.Add(new BuildWarning(BuildWarningType.Detonacao,
                    risk.knockRisk > 0.10f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    "Ponto e pressão demais para " + fuel.displayName + ": o motor está detonando (" + F1(knock) +
                    "° além do limite). Risco de furar pistão: " + Pct(risk.knockRisk) +
                    "."));
            }
            else if (knock > 0.05f && run != null && run.state.knockDegTime > 0f)
            {
                // Faixa leve: não fura pistão, mas o miolo gasta mais rápido a cada puxada.
                float wearMult = KnockWearMult(run.state);
                warnings.Add(new BuildWarning(BuildWarningType.DetonacaoLeve, WarningSeverity.Atencao,
                    "Detonação leve (" + F1(knock) + "° além do limite, a faixa vai até " +
                    F1(PhysicsConstants.KnockLightBandDeg) + "°): não fura pistão, mas o miolo gasta " +
                    F1(wearMult) + "× mais rápido (pistões " + F1(wearMult * KnockPistonWearMult(run.state)) +
                    "×)."));
            }

            bool oilPumpLimits = TuningRules.IsRevLimitedByOilPump(build);
            if (s.revLimitRpm > s.safeRpm + 50f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.GiroAcimaDoSeguro,
                    risk.overRevRisk > 0.10f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    oilPumpLimits
                        ? "Corte de giro em " + F0(s.revLimitRpm) + " rpm, acima do que a bomba de óleo original segura (" +
                          F0(s.safeRpm) + " rpm): falta pressão e a bronzina funde."
                        : "Corte de giro em " + F0(s.revLimitRpm) + " rpm, acima do giro seguro (" + F0(s.safeRpm) +
                          " rpm) para estas molas, pistões, bielas e virabrequim. As válvulas podem flutuar."));
            }
            else if (oilPumpLimits && dyno.peakPowerRpm >= s.revLimitRpm - 150f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.CorteBaixo, WarningSeverity.Info,
                    "A bomba de óleo original não segura mais que " + F0(s.oilPumpMaxRpm) + " rpm e o motor ainda ganha " +
                    "potência ali."));
            }

            if (s.revLimitRpm < s.safeRpm - 300f && dyno.peakPowerRpm >= s.revLimitRpm - 150f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.CorteBaixo, WarningSeverity.Info,
                    "O motor ainda está ganhando potência quando bate no corte (" + F0(s.revLimitRpm) +
                    " rpm). Com estas molas e este miolo dá para girar até " + F0(s.safeRpm) +
                    " rpm com segurança."));
            }

            // -------------------------------------------------------- COMBUSTÍVEL
            if (fuel.requiresProgrammableInjection && !programmable)
            {
                warnings.Add(new BuildWarning(BuildWarningType.CombustivelExigeInjecao, WarningSeverity.Critico,
                    fuel.displayName + " precisa de injeção programável com mapa próprio. Com o sistema original " +
                    "a mistura fica pobre: o carro perde potência e pode furar pistão."));
            }

            // Só falta de vazão; a mistura pobre de bico gasto já aparece no aviso de peça gasta.
            float lean = MaxLeanSeverity(s);
            if (lean <= s.injectorWornLean + 0.001f) lean = 0f;
            if (lean > 0.03f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.BicosInsuficientes,
                    lean > 0.15f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    "Os bicos não dão conta: falta " + F0(lean * 100f) + "% de combustível em alta. " +
                    fuel.displayName + " consome " + F1(s.fuelFlowFactor) + "× o volume da gasolina" +
                    (s.hasTurbo ? " e o turbo gasta 20% a mais por cv" : "") + " — " +
                    (InjectorFlowCv(build) <= FuelPumpCapacityCv(build)
                        ? "o limite são os bicos."
                        : "o limite é a bomba.")));
            }

            // Mapa da injeção: pobre esquenta e detona; rico demais e ponto atrasado (como o mapa padrão
            // que o módulo gera) deixam potência na mesa.
            if (s.ecuActive)
            {
                float leanest = MinFuelPctUnderLoad(s);
                float richest = MaxFuelPctUnderLoad(s);
                if (leanest <= -6f)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.MisturaPobreNoMapa,
                        leanest <= -15f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                        "Mistura pobre em carga total no mapa de injeção (lambda " + F2(LambdaFor(s, leanest)) +
                        "). Rende um pouco mais, mas esquenta a câmara e chama detonação."));
                }

                float richLoss = 1f - MixturePowerMult(s, richest) / MixturePowerMult(s, BestPowerFuelPct(s));
                if (LambdaFor(s, richest) < 0.74f && richLoss > 0.03f)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.MisturaRicaNoMapa, WarningSeverity.Info,
                        "Mistura rica em carga total no mapa de injeção (lambda " + F2(LambdaFor(s, richest)) +
                        "): segura, mas afoga o motor e perde " + F0(richLoss * 100f) +
                        "% de potência nessa faixa."));
                }

                float knockMargin = -MaxKnockIndexDeg(s);
                float peakTiming = EcuTimingDeg(s, s.dynoPeakPowerRpm, s.targetBoostBar);
                if (knockMargin >= 4f && peakTiming < PhysicsConstants.TimingMbtDeg - 0.5f)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.PontoAtrasadoNoMapa, WarningSeverity.Info,
                        "Ponto de ignição conservador: sobram " + F0(knockMargin) +
                        "° até a detonação em carga total."));
                }
            }

            if (risk.fuelRisk > 0.02f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.RiscoCombustivel, WarningSeverity.Atencao,
                    fuel.displayName + " tem risco próprio de " + Pct(risk.fuelRisk) +
                    " de explodir o motor a cada puxada, mesmo com tudo forjado, e o desgaste é " +
                    F1(fuel.wearMultiplier) + "× o da gasolina."));
            }

            // ------------------------------------------------------------- PNEUS
            // O acelerador vai a 100% sozinho: muita potência com pneu de rua / radial fino fica
            // queimando pneu nas primeiras marchas.
            RunState rs = run.state;
            float spinFraction = rs.lowGearTime > 0.1f ? rs.spinTimeLowGears / rs.lowGearTime : 0f;
            if (spinFraction > 0.45f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.PneuNaoSegura,
                    spinFraction > 0.70f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    "Potência demais para o pneu " + s.tireType.ToLabel() + " " + F0(s.tireWidthMm) +
                    " mm: com o acelerador a 100% o carro fica queimando pneu " + F0(spinFraction * 100f) +
                    "% do tempo nas 3 primeiras marchas."));
            }

            // Pneu mais cheio que o ideal segura menos mas rola mais solto: em carro que não patina é
            // uma escolha válida, não um erro. Mais vazio que o ideal só perde (segura menos e arrasta).
            float signedDeviation = (build.tune.tirePressurePsi - s.optimalTirePressurePsi) / s.optimalTirePressurePsi;
            bool firmOnPurpose = signedDeviation > 0f && spinFraction < 0.10f;
            if (Mathf.Abs(signedDeviation) > 0.25f && !firmOnPurpose)
            {
                warnings.Add(new BuildWarning(BuildWarningType.CalibragemErrada, WarningSeverity.Atencao,
                    "Calibragem de " + F0(build.tune.tirePressurePsi) + " psi longe do ideal para este pneu nesta pista (" +
                    F0(s.optimalTirePressurePsi) + " psi): " +
                    (signedDeviation < 0f
                        ? "o pneu murcho segura menos e ainda arrasta mais."
                        : "o pneu segura menos e o carro patina.")));
            }

            // ------------------------------------------------------------ CÂMBIO
            // Teste direto: a mesma puxada com o câmbio 12% mais curto e 12% mais longo. Se alguma
            // for claramente mais rápida, a relação atual está errada para esta distância.
            if (run.finished)
            {
                float shorterEt = SimulateWithFinalDrive(s, distance, GearingProbeFactor, run.launchRpm);
                float longerEt = SimulateWithFinalDrive(s, distance, 1f / GearingProbeFactor, run.launchRpm);
                float threshold = run.elapsedTime * (1f - GearingProbeGain);
                RunState st = run.state;

                if (shorterEt > 0f && shorterEt < threshold && shorterEt <= longerEt)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.CambioLongo, WarningSeverity.Atencao,
                        "Câmbio longo demais para os " + distance.ToLabel() + ": cruza a linha em " +
                        st.gear + "ª a " + F0(st.rpm) + " rpm."));
                }
                else if (longerEt > 0f && longerEt < threshold)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.CambioCurto, WarningSeverity.Atencao,
                        "Câmbio curto demais para os " + distance.ToLabel() + "."));
                }
            }

            if (risk.gearboxRisk >= 0.01f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.CambioSobrecarregado,
                    risk.gearboxRisk > 0.10f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    "A transmissão aguenta " + F1(s.gearboxTorqueCapacityKgfm) + " kgfm e está recebendo " +
                    F1(risk.peakGearboxStress * s.gearboxTorqueCapacityKgfm) +
                    " kgfm com o tranco da largada. O elo mais fraco é: " + weakestGearbox.ToLabel().ToLowerInvariant() +
                    ". Chance de quebrar: " + Pct(risk.gearboxRisk) + " por puxada."));
            }

            // --------------------------------------------------------- EMBREAGEM
            // Patinar na saída é do jogo; patinar depois, nas marchas, é a embreagem que não segura o
            // motor: o giro sobe sem o carro, ela esquenta e gasta. A deslizante patina de propósito
            // (é o controle de tração dela): nela só avisa quando o calor já tira a aderência.
            float heatShare = s.clutchHeatHalfKj > 0f ? rs.clutchSlipEnergyKj / s.clutchHeatHalfKj : 0f;
            bool slipperOverheats = s.clutchSlipper && heatShare > 0.5f;
            if (!s.isAutomatic && (s.clutchSlipper ? slipperOverheats : rs.clutchOverloadTime > 0.3f))
            {
                WarningSeverity severity = (s.clutchSlipper ? heatShare > 1f : rs.clutchOverloadTime > 2f)
                    ? WarningSeverity.Critico : WarningSeverity.Atencao;
                string slipped = "patina " + F1(rs.clutchOverloadTime) + " s fora da largada (" +
                                 F0(rs.clutchSlipEnergyKj) + " kJ de calor)";
                warnings.Add(new BuildWarning(BuildWarningType.EmbreagemPatinando, severity, s.clutchSlipper
                    ? "A embreagem deslizante " + slipped + " e perde aderência com o calor: a regulagem é fraca para " +
                      "este motor."
                    : "A embreagem segura " + F1(s.clutchCapacityKgfm) + " kgfm e o motor faz " +
                      F1(Mathf.Max(dyno.peakTorqueKgfm, rs.peakTorqueKgfm)) + (s.nitroCv > 0f ? " com o nitro" : "") +
                      " kgfm: ela " + slipped + ", esquenta e gasta."));
            }

            if (s.clutchSlipper && !s.isAutomatic &&
                Mathf.Abs(build.tune.clutchBasePct - TuningRules.ClutchBaseDefaultPct) < 0.01f &&
                Mathf.Abs(build.tune.clutchCounterweightG - TuningRules.ClutchCounterweightDefaultG) < 0.01f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.EmbreagemSemAcerto, WarningSeverity.Info,
                    "Embreagem deslizante no ajuste de fábrica (" + F0(TuningRules.ClutchBaseDefaultPct) + "% de base, " +
                    F0(TuningRules.ClutchCounterweightDefaultG) + " g de contrapeso): ela só rende acertada para o carro e a pista."));
            }

            // --------------------------------------------------------- SUSPENSÃO
            if (s.isNoPrep && suspension != null && suspension.tier == 0)
            {
                warnings.Add(new BuildWarning(BuildWarningType.SuspensaoNoPrep, WarningSeverity.Atencao,
                    "Pista sem tratamento e irregular com suspensão original: o pneu não copia o chão."));
            }

            // ------------------------------------------------ IGNIÇÃO, ÓLEO, CHASSI
            float ignitionLoad = (s.hasTurbo ? s.targetBoostBar : 0f) + NitroLoadBar(s, s.nitroCv);
            if (ignitionLoad > s.ignitionMaxLoadBar + 0.05f)
            {
                float loss = 1f - MisfireMult(s, ignitionLoad);
                warnings.Add(new BuildWarning(BuildWarningType.FalhaDeIgnicao,
                    loss > 0.10f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    "A ignição acende até " + F1(s.ignitionMaxLoadBar) + " bar de carga e o motor pede " + F1(ignitionLoad) +
                    " bar" + (s.nitroCv > 0f ? " (com o nitro)" : "") + ": a faísca apaga e o motor falha, perdendo até " +
                    F0(loss * 100f) + "% do torque em cima."));
            }

            if (s.drySumpNoScavenge)
            {
                warnings.Add(new BuildWarning(BuildWarningType.FaltaDeOleo, WarningSeverity.Critico,
                    "Cárter seco sem bomba externa de estágios: o óleo não volta para o tanque e a bronzina funde."));
            }
            else if (risk.oilRisk >= 0.005f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.FaltaDeOleo,
                    risk.oilRisk > 0.03f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    "O carro chega a " + F1(rs.peakAccelG) + " g na largada e o óleo deste cárter aguenta " + F1(s.oilControlG) +
                    " g: ele foge do pescador e a bronzina fica seca. Chance de fundir: " + Pct(risk.oilRisk) +
                    " por puxada."));
            }

            if (track != null && track.enforcesCategories && run.finished)
            {
                int cage = CategoryRules.RequiredCageLevel(run.elapsedTime, distance);
                if (cage > s.cageLevel)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.GaiolaObrigatoria, WarningSeverity.Critico,
                        "Tempo previsto de " + F2(run.elapsedTime) + " s nos " + distance.ToLabel() + ": a pista oficial exige " +
                        CategoryRules.CageLevelName(cage) + " abaixo de " + F2(CategoryRules.CageEtLimitSec(cage, distance)) +
                        " s. Sem ela a puxada é desclassificada."));
                }

                RaceCategory category = CategoryRules.Classify(build);
                float minKg = CategoryRules.MinWeightKg(build, category);
                if (minKg > 0f && build.WeightKg < minKg - 0.5f)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.AbaixoDoPesoMinimo, WarningSeverity.Critico,
                        "O carro pesa " + F0(build.WeightKg) + " kg sem piloto e o mínimo da " + category + " é " + F0(minKg) +
                        " kg: não pode correr nas pistas oficiais."));
                }
            }

            if (s.chassisFlexLoss > 0.02f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.MonoblocoTorcendo, WarningSeverity.Info,
                    "Muita potência para o peso: o monobloco torce na largada e o pneu perde " + F0(s.chassisFlexLoss * 100f) +
                    "% de tração."));
            }

            PartData bars = build.GetPart(PartSlot.BarrasTracao);
            if (bars != null && bars.adjustableAntiSquat && s.drivetrain != DrivetrainType.FWD)
            {
                float ideal = IdealAntiSquatPct(s.trackGrip, s.trackBumpiness);
                if (Mathf.Abs(build.tune.antiSquatPct - ideal) > 20f)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.AntiSquatErrado, WarningSeverity.Info,
                        "Anti-squat do four-link em " + F0(build.tune.antiSquatPct) + "%: nesta pista o carro planta melhor perto de " +
                        F0(ideal) + "%."));
                }
            }

            // ----------------------------------------------------------- DESGASTE
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                var slot = (PartSlot)i;
                if (build.GetPart(slot) == null) continue;
                float condition = build.GetCondition(slot);
                if (condition < CarBuild.WornThreshold)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.PecaGasta,
                        condition < 0.15f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                        slot.ToLabel() + " com " + F0(condition * 100f) +
                        "% de vida útil: rende menos e quebra mais fácil."));
                }
            }

            warnings.Sort((a, b) => ((int)b.severity).CompareTo((int)a.severity));
            return warnings;
        }

        private const float GearingProbeFactor = 1.12f;
        private const float GearingProbeGain = 0.012f;

        /// <summary>ET da mesma puxada com o diferencial multiplicado por um fator (-1 se não completar).</summary>
        private static float SimulateWithFinalDrive(VehicleSpec s, RaceDistance distance, float factor, float launchRpm)
        {
            float original = s.finalDrive;
            s.finalDrive = original * factor;
            var driver = new DriverProfile { launchRpm = launchRpm };
            RunResult probe = SimulateRun(s, distance, driver, RunOptions.Prediction());
            s.finalDrive = original;
            return probe.finished ? probe.elapsedTime : -1f;
        }

        /// <summary>Maior perda de potência (0..1) por falta de vazão do compressor ao longo do giro.</summary>
        public static float TurboChokeLoss(VehicleSpec s)
        {
            if (!s.hasTurbo) return 0f;
            float worst = 0f;
            for (float rpm = s.peakTorqueRpm; rpm <= s.revLimitRpm; rpm += 250f)
            {
                float boost = SteadyBoostBar(s, rpm, 1f);
                float airPowerCv = PowerCv(NaturalTorqueKgfm(s, rpm) * BoostAirFactor(s, boost) * s.intakeTempFactor, rpm);
                if (airPowerCv > s.turboFlowCapCv)
                    worst = Mathf.Max(worst, 1f - s.turboFlowCapCv / airPowerCv);
            }

            return worst;
        }

        /// <summary>Pior falta de combustível (0..1) ao longo do giro, em carga total.</summary>
        public static float MaxLeanSeverity(VehicleSpec s)
        {
            float worst = 0f;
            for (float rpm = s.peakTorqueRpm; rpm <= s.revLimitRpm; rpm += 250f)
            {
                float lean;
                EngineTorqueKgfm(s, rpm, SteadyBoostBar(s, rpm, 1f), 1f, out lean);
                if (lean > worst) worst = lean;
            }

            return worst;
        }

        // ----------------------------------------------------- formatação pt-BR
        private static string F0(float value) { return value.ToString("0", PtBr); }
        private static string F1(float value) { return value.ToString("0.0", PtBr); }
        private static string F2(float value) { return value.ToString("0.00", PtBr); }
        private static string Pct(float probability) { return (probability * 100f).ToString("0", PtBr) + "%"; }
    }
}
