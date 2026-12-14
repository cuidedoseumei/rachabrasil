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
                summary.warnings.Add(new BuildWarning(BuildWarningType.ParaquedasObrigatorio, WarningSeverity.Info,
                    "Velocidade final prevista de " + F0(run.trapSpeedKmh) +
                    " km/h: abra o paraquedas depois da chegada ou o carro não para na área de escape."));
            }

            return summary;
        }

        /// <summary>Lista os problemas do projeto, do mais grave ao menos grave.</summary>
        public static List<BuildWarning> Diagnose(CarBuild build, TrackData track, RaceDistance distance,
            VehicleSpec s, DynoResult dyno, RunResult run, BreakdownReport risk)
        {
            var warnings = new List<BuildWarning>();
            FuelProperties fuel = FuelDatabase.Get(build.fuel);
            PartData injection = build.GetPart(PartSlot.Injecao);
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
                        ". Turbo lag severo — o carro sai morto, pior ainda nos 201 m. Use uma turbina menor, " +
                        "comando mais bravo ou mais giro."));
                }
                else if (fullBoostRpm > s.revLimitRpm * 0.72f)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.TurboGrandeDemais, WarningSeverity.Atencao,
                        "A turbina só enche a " + F0(fullBoostRpm) + " rpm: faixa útil estreita. " +
                        "Encurte o câmbio para não cair fora da pressão nas trocas."));
                }

                if (!s.hasTwoStep && fullBoostRpm > s.revLimitRpm * 0.5f)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.TurboSemTwoStep, WarningSeverity.Atencao,
                        "Sem two-step a turbina não enche com o carro parado: a largada sai sem pressão. " +
                        "Instale uma injeção programável."));
                }

                float choke = TurboChokeLoss(s);
                if (choke > 0.10f)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.TurbinaAfogada, WarningSeverity.Atencao,
                        "Turbina pequena demais para este motor: falta vazão em alta e você perde cerca de " +
                        F0(choke * 100f) + "% da potência. Use uma turbina maior."));
                }

                if (turbo != null && !turbo.isFactoryMatchedTurbo && (injection == null || !injection.hasBoostControl))
                {
                    warnings.Add(new BuildWarning(BuildWarningType.TurbinaSemInjecao, WarningSeverity.Atencao,
                        "Sem controle eletrônico a pressão fica presa na mola da válvula (" + F2(s.targetBoostBar) +
                        " bar). Instale uma injeção programável para ajustar a pressão."));
                }

                // Pressão alta demais para junta/cabeçote.
                if (s.targetBoostBar > s.safeBoostBar && risk.overBoostRisk >= 0.005f)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.PressaoAcimaDoMotor,
                        risk.overBoostRisk > 0.10f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                        "Pressão de " + F2(s.targetBoostBar) + " bar acima do que o motor aguenta com este miolo (" +
                        F2(s.safeBoostBar) + " bar). Chance de queimar a junta: " + Pct(risk.overBoostRisk) + " por puxada."));
                }
            }

            // ------------------------------------------------------ MIOLO / QUEBRA
            // Muita potência com miolo original → biela quebrada no meio da pista (DNF).
            if (risk.torqueRisk >= 0.01f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.MioloSobrecarregado,
                    risk.torqueRisk > 0.10f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    "O motor faz " + F1(dyno.peakTorqueKgfm) + " kgfm para um miolo dimensionado para " +
                    F1(s.engineTorqueCapacityKgfm) + " kgfm. Chance de quebrar biela/pistão: " + Pct(risk.torqueRisk) +
                    " por puxada. Monte pistões e bielas forjados ou baixe a pressão."));
            }

            // Só avisa quando a detonação já pesa no risco (>= 0,5% por puxada).
            float knock = KnockIndexDeg(s, s.targetBoostBar, 0f);
            if (knock > 0f && risk.knockRisk >= 0.005f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.Detonacao,
                    risk.knockRisk > 0.10f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    "Ponto e pressão demais para " + fuel.displayName + ": o motor está detonando (" + F1(knock) +
                    "° além do limite). Risco de furar pistão: " + Pct(risk.knockRisk) +
                    ". Atrase o ponto, baixe a pressão ou troque de combustível."));
            }

            if (s.revLimitRpm > s.safeRpm + 50f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.GiroAcimaDoSeguro,
                    risk.overRevRisk > 0.10f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    "Corte de giro em " + F0(s.revLimitRpm) + " rpm, acima do giro seguro (" + F0(s.safeRpm) +
                    " rpm) para este cabeçote e miolo. As válvulas podem flutuar."));
            }

            if (s.revLimitRpm < s.safeRpm - 300f && dyno.peakPowerRpm >= s.revLimitRpm - 150f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.CorteBaixo, WarningSeverity.Info,
                    "O motor ainda está ganhando potência quando bate no corte (" + F0(s.revLimitRpm) +
                    " rpm). Com este cabeçote e miolo dá para girar até " + F0(s.safeRpm) +
                    " rpm com segurança: suba o corte de giro no mapa."));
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
                    fuel.displayName + " consome " + F1(fuel.flowFactor) +
                    "× o volume da gasolina — instale bicos de alta vazão."));
            }

            if (risk.fuelRisk > 0.02f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.RiscoCombustivel, WarningSeverity.Atencao,
                    fuel.displayName + " tem risco próprio de " + Pct(risk.fuelRisk) +
                    " de explodir o motor a cada puxada, mesmo com tudo forjado, e o desgaste é " +
                    F1(fuel.wearMultiplier) + "× o da gasolina."));
            }

            // ------------------------------------------------------------- PNEUS
            // Muita potência com pneu de rua / radial fino → destraciona nas primeiras marchas.
            var floored = new DriverProfile { throttleControl = 0f, launchRpm = run.launchRpm };
            RunResult flooredRun = SimulateRun(s, distance, floored, RunOptions.Prediction());
            RunState fs = flooredRun.state;
            float spinFraction = fs.lowGearTime > 0.1f ? fs.spinTimeLowGears / fs.lowGearTime : 0f;
            if (spinFraction > 0.45f)
            {
                string sixtyFoot = flooredRun.time60ft > 0f && run.time60ft > 0f
                    ? " Os 60 pés sobem de " + F2(run.time60ft) + " s (dosando no pé) para " + F2(flooredRun.time60ft) +
                      " s com o pé no fundo."
                    : "";
                warnings.Add(new BuildWarning(BuildWarningType.PneuNaoSegura,
                    spinFraction > 0.70f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    "Potência demais para o pneu " + s.tireType.ToLabel() + " " + F0(s.tireWidthMm) +
                    " mm: com o pé no fundo o carro patina " + F0(spinFraction * 100f) +
                    "% do tempo nas 3 primeiras marchas." + sixtyFoot +
                    " Use pneu mais largo/macio, melhore a suspensão ou dose o acelerador."));
            }

            float pressureDeviation = Mathf.Abs(build.tune.tirePressurePsi - s.optimalTirePressurePsi) /
                                      s.optimalTirePressurePsi;
            if (pressureDeviation > 0.25f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.CalibragemErrada, WarningSeverity.Atencao,
                    "Calibragem de " + F0(build.tune.tirePressurePsi) + " psi longe do ideal para este pneu nesta pista (" +
                    F0(s.optimalTirePressurePsi) + " psi): você está perdendo aderência."));
            }

            // ------------------------------------------------------------ CÂMBIO
            // Teste direto: a mesma puxada com o câmbio 12% mais curto e 12% mais longo. Se alguma
            // for claramente mais rápida, a relação atual está errada para esta distância.
            if (run.finished)
            {
                PartData gearbox = build.GetPart(PartSlot.Cambio);
                string howTo = gearbox != null && gearbox.allowsCustomRatios
                    ? ""
                    : " (para mudar as relações é preciso um câmbio com engrenagens forjadas ou de engate rápido)";
                float shorterEt = SimulateWithFinalDrive(s, distance, GearingProbeFactor, run.launchRpm);
                float longerEt = SimulateWithFinalDrive(s, distance, 1f / GearingProbeFactor, run.launchRpm);
                float threshold = run.elapsedTime * (1f - GearingProbeGain);
                RunState st = run.state;

                if (shorterEt > 0f && shorterEt < threshold && shorterEt <= longerEt)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.CambioLongo, WarningSeverity.Atencao,
                        "Câmbio longo demais para os " + distance.ToLabel() + ": o carro cruza a linha em " +
                        st.gear + "ª a " + F0(st.rpm) + " rpm e passa pouco tempo na faixa de potência máxima (" +
                        F0(s.dynoPeakPowerRpm) + " rpm). Encurtando 12% ele ganha " +
                        F2(run.elapsedTime - shorterEt) + " s" + howTo + "."));
                }
                else if (longerEt > 0f && longerEt < threshold)
                {
                    warnings.Add(new BuildWarning(BuildWarningType.CambioCurto, WarningSeverity.Atencao,
                        "Câmbio curto demais para os " + distance.ToLabel() + ": as marchas acabam cedo e o carro perde " +
                        "tempo trocando ou no corte. Alongando 12% ele ganha " +
                        F2(run.elapsedTime - longerEt) + " s" + howTo + "."));
                }
            }

            if (risk.gearboxRisk >= 0.01f)
            {
                warnings.Add(new BuildWarning(BuildWarningType.CambioSobrecarregado,
                    risk.gearboxRisk > 0.10f ? WarningSeverity.Critico : WarningSeverity.Atencao,
                    "O câmbio foi feito para " + F1(s.gearboxTorqueCapacityKgfm) + " kgfm e está recebendo " +
                    F1(risk.peakGearboxStress * s.gearboxTorqueCapacityKgfm) +
                    " kgfm com o tranco da largada. Chance de quebrar: " + Pct(risk.gearboxRisk) +
                    " por puxada. Reforce o câmbio ou largue com menos giro."));
            }

            // --------------------------------------------------------- SUSPENSÃO
            if (s.isNoPrep && suspension != null && suspension.tier == 0)
            {
                warnings.Add(new BuildWarning(BuildWarningType.SuspensaoNoPrep, WarningSeverity.Atencao,
                    "Pista sem tratamento e irregular com suspensão original: o pneu não copia o chão. " +
                    "No Prep pede suspensão de rosca ou drag."));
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
                        "% de vida útil: rende menos e quebra mais fácil. Faça a manutenção."));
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
                float pressureRatio = (s.ambientPressureBar + boost) / PhysicsConstants.SeaLevelPressureBar;
                float airFactor = pressureRatio <= 1f ? pressureRatio : Mathf.Pow(pressureRatio, s.chargeCoolingExponent);
                float airPowerCv = PowerCv(NaturalTorqueKgfm(s, rpm) * airFactor * s.intakeTempFactor *
                                           PhysicsConstants.TurboBackpressureMult, rpm);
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
