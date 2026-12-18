using System.Collections.Generic;
using System.Globalization;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Physics
{
    /// <summary>
    /// Margem de segurança de todo acerto automático (largada, embreagem, ponto, pressão dos carros
    /// prontos e dos rivais). O acerto automático procura o menor tempo, mas só entre os acertos que
    /// ficam longe da quebra:
    ///   · risco de quebra que o acerto controla (motor sem o risco próprio do combustível, e câmbio)
    ///     até <see cref="MaxRiskPerRun"/> por puxada;
    ///   · embreagem deslizante com no máximo <see cref="MaxSlipperHeatShare"/> do calor que ela aguenta
    ///     (o aviso de "esquentando" vem a 50%);
    ///   · ponto de ignição a pelo menos <see cref="KnockMarginDeg"/> da detonação.
    /// Acerto que passa da margem leva uma multa em segundos (<see cref="PenaltySec"/> por margem
    /// estourada inteira): se nenhum acerto fica dentro, ganha o mais seguro, e
    /// <see cref="Review"/> diz qual peça não deixa acertar o carro com margem.
    /// </summary>
    public static class TuneSafety
    {
        /// <summary>Risco de quebra por puxada que um acerto automático aceita (0,5%).</summary>
        public const float MaxRiskPerRun = 0.005f;

        /// <summary>Fração do calor da embreagem deslizante que o acerto automático aceita.</summary>
        public const float MaxSlipperHeatShare = 0.35f;

        /// <summary>Graus de folga até a detonação que o ponto automático deixa.</summary>
        public const float KnockMarginDeg = 1.5f;

        /// <summary>Patinação da embreagem comum fora da largada (s) que o acerto aceita.</summary>
        public const float MaxClutchOverloadSec = 0.3f;

        /// <summary>Segundos de multa por margem estourada inteira (o dobro do limite = 1 margem).</summary>
        public const float PenaltySec = 10f;

        // Limite de risco de quem está acertando agora (o preparador com ou sem garantia); 0 = o padrão.
        [System.ThreadStatic] private static float riskLimit;
        [System.ThreadStatic] private static bool riskLimitCombined;

        /// <summary>
        /// Risco de quebra por puxada que o acerto automático aceita agora: <see cref="MaxRiskPerRun"/>,
        /// ou o de <see cref="UseRiskLimit"/> enquanto ele valer.
        /// </summary>
        public static float RiskLimit
        {
            get { return riskLimit > 0f ? riskLimit : MaxRiskPerRun; }
        }

        /// <summary>
        /// Troca o limite de risco até o <c>Dispose</c> (use com <c>using</c>). Com <paramref name="combined"/>,
        /// motor e câmbio somam no mesmo limite quando o risco do motor entra na conta.
        /// </summary>
        public static RiskLimitScope UseRiskLimit(float maxRiskPerRun, bool combined)
        {
            return new RiskLimitScope(maxRiskPerRun, combined);
        }

        /// <summary>Devolve o limite de antes quando acaba.</summary>
        public struct RiskLimitScope : System.IDisposable
        {
            private readonly float previous;
            private readonly bool previousCombined;

            internal RiskLimitScope(float limit, bool combined)
            {
                previous = riskLimit;
                previousCombined = riskLimitCombined;
                riskLimit = limit;
                riskLimitCombined = combined;
            }

            public void Dispose()
            {
                riskLimit = previous;
                riskLimitCombined = previousCombined;
            }
        }

        // Formato numérico brasileiro (vírgula decimal) sem depender das culturas instaladas no aparelho.
        private static readonly NumberFormatInfo PtBr = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = "."
        };

        /// <summary>Chance de quebrar o câmbio (ou outra peça da transmissão) nesta puxada.</summary>
        public static float GearboxRisk(RunState st)
        {
            return Probability(st.gearboxHazard);
        }

        /// <summary>Chance de quebrar o motor nesta puxada sem o risco próprio do combustível (que o acerto não tira).</summary>
        public static float EngineRisk(RunState st)
        {
            return Probability(st.engineHazard - st.hazardFuel);
        }

        /// <summary>
        /// Chance de quebrar o motor ou o câmbio nesta puxada, sem o risco próprio do combustível: o
        /// risco que o acerto põe (o desgaste e o combustível ficam de fora).
        /// </summary>
        public static float TuneRisk(RunState st)
        {
            return Probability(st.engineHazard - st.hazardFuel + st.gearboxHazard);
        }

        /// <summary>Fração do calor que a embreagem aguenta usada na puxada.</summary>
        public static float ClutchHeatShare(VehicleSpec s, RunState st)
        {
            return s.clutchHeatHalfKj > 0f ? st.clutchSlipEnergyKj / s.clutchHeatHalfKj : 0f;
        }

        /// <summary>
        /// Quanto a largada passou da margem (0 = dentro): tranco no câmbio e calor da embreagem
        /// deslizante, as duas coisas que o giro do two-step, a pressão de largada e a regulagem da
        /// embreagem mudam.
        /// </summary>
        public static float LaunchExcess(VehicleSpec s, RunState st)
        {
            float excess = Over(GearboxRisk(st), RiskLimit);
            if (s.clutchSlipper) excess += Over(ClutchHeatShare(s, st), MaxSlipperHeatShare);
            return excess;
        }

        /// <summary>Quanto o risco do motor (sem o do combustível) passou da margem (0 = dentro).</summary>
        public static float EngineExcess(RunState st)
        {
            return Over(EngineRisk(st), RiskLimit);
        }

        /// <summary>
        /// Largada e motor juntos (0 = dentro): o que um acerto que mexe no torque minimiza. No limite
        /// combinado (<see cref="UseRiskLimit"/>) motor e câmbio dividem o mesmo limite.
        /// </summary>
        public static float FullExcess(VehicleSpec s, RunState st)
        {
            if (!riskLimitCombined) return LaunchExcess(s, st) + EngineExcess(st);
            float excess = Over(TuneRisk(st), RiskLimit);
            if (s.clutchSlipper) excess += Over(ClutchHeatShare(s, st), MaxSlipperHeatShare);
            return excess;
        }

        /// <summary>Tempo com a multa da margem: é o que o acerto automático minimiza.</summary>
        public static float Score(float timeSec, float excess)
        {
            return timeSec >= float.MaxValue ? float.MaxValue : timeSec + PenaltySec * excess;
        }

        private static float Over(float value, float limit)
        {
            return value > limit ? (value - limit) / limit : 0f;
        }

        private static float Probability(float hazard)
        {
            return 1f - Mathf.Exp(-Mathf.Max(0f, hazard));
        }

        // =====================================================================
        //  REVISÃO: o que não deu para acertar com margem
        // =====================================================================

        /// <summary>
        /// Confere o carro depois de um acerto automático e devolve um aviso para cada margem que
        /// continuou estourada, dizendo qual peça não deixa acertar o carro com segurança e o que
        /// trocar. Lista vazia = o acerto ficou dentro da margem.
        /// </summary>
        /// <param name="engineIsAuto">
        /// A pressão e o ponto também foram escolhidos pelo acerto automático (carro pronto, rival)?
        /// Na oficina eles são do jogador e o diagnóstico já avisa do risco do motor.
        /// </param>
        public static List<BuildWarning> Review(CarBuild build, PerformanceSummary summary, bool engineIsAuto)
        {
            var issues = new List<BuildWarning>();
            if (build == null || summary == null || summary.predictedRun == null) return issues;
            VehicleSpec s = summary.spec;
            RunState st = summary.predictedRun.state;
            CarData car = build.car;

            // ---- embreagem
            PartData clutch = build.GetPart(PartSlot.Embreagem);
            string clutchName = clutch != null ? clutch.DisplayNameFor(car) : "embreagem";
            if (s.clutchSlipper)
            {
                float heat = ClutchHeatShare(s, st);
                if (heat > MaxSlipperHeatShare)
                {
                    issues.Add(Issue(heat > 2f * MaxSlipperHeatShare,
                        "a " + clutchName + " não segura este motor com margem: mesmo no melhor acerto ela patina e usa " + Pct(heat) +
                        " do calor que aguenta (" + F0(st.clutchSlipEnergyKj) + " de " + F0(s.clutchHeatHalfKj) +
                        " kJ). Monte uma embreagem mais forte ou baixe a pressão."));
                }
            }
            else if (st.clutchOverloadTime > MaxClutchOverloadSec)
            {
                issues.Add(Issue(st.clutchOverloadTime > 2f,
                    "a " + clutchName + " segura " + F1(s.clutchCapacityKgfm) + " kgfm e o motor faz " +
                    F1(summary.dyno != null ? summary.dyno.peakTorqueKgfm : st.peakTorqueKgfm) +
                    " kgfm: nenhum acerto evita que ela patine nas marchas (" + F1(st.clutchOverloadTime) +
                    " s). Monte uma embreagem mais forte."));
            }

            // ---- câmbio e transmissão
            float gearbox = GearboxRisk(st);
            if (gearbox > RiskLimit)
            {
                PartSlot weakest;
                CarPhysicsCalculator.GearboxCapacityMult(build, out weakest);
                issues.Add(Issue(gearbox > 0.05f,
                    "o elo mais fraco da transmissão, " + PartName(build, weakest) +
                    ", não aguenta o tranco nem com a largada mais mansa que rende: " + Pct(gearbox) +
                    " de chance de quebrar por puxada. Reforce esta peça."));
            }

            if (!engineIsAuto) return issues;

            // ---- motor (pressão e ponto escolhidos pelo acerto automático)
            float knock = CarPhysicsCalculator.MaxKnockIndexDeg(s);
            if (s.ecuActive && knock > -KnockMarginDeg + 0.05f)
            {
                issues.Add(Issue(knock > 0f,
                    "o motor fica a " + F1(Mathf.Max(0f, -knock)) + "° da detonação mesmo com o ponto todo atrasado: " +
                    FuelDatabase.Get(build.fuel).displayName + " não aguenta esta pressão com estes pistões. " +
                    "Use pistões de taxa menor ou um combustível melhor."));
            }

            float engine = EngineRisk(st);
            if (engine > RiskLimit)
            {
                PartSlot weakest;
                string cause;
                if (st.hazardBoost >= st.hazardTorque)
                {
                    CarPhysicsCalculator.BoostToleranceMult(build, out weakest);
                    cause = "a pressão";
                }
                else
                {
                    CarPhysicsCalculator.EngineTorqueCapacityMult(build, out weakest);
                    cause = "o torque";
                }

                issues.Add(Issue(engine > 0.05f,
                    "o elo mais fraco do motor, " + PartName(build, weakest) + ", não aguenta " + cause + " nem com " +
                    (build.HasTurbo ? "a pressão no mínimo: " : "o ponto atrasado: ") +
                    Pct(engine) + " de chance de quebrar por puxada. Reforce esta peça."));
            }

            return issues;
        }

        private static BuildWarning Issue(bool critical, string message)
        {
            return new BuildWarning(BuildWarningType.AcertoSemMargem, critical ? WarningSeverity.Critico : WarningSeverity.Atencao,
                "Acerto automático sem margem: " + message);
        }

        private static string PartName(CarBuild build, PartSlot slot)
        {
            PartData part = build.GetPart(slot);
            return part != null ? part.DisplayNameFor(build.car) + " (" + slot.ToLabel().ToLowerInvariant() + ")" : slot.ToLabel();
        }

        private static string F0(float value) { return value.ToString("0", PtBr); }
        private static string F1(float value) { return value.ToString("0.0", PtBr); }

        private static string Pct(float fraction)
        {
            float pct = fraction * 100f;
            return pct.ToString(pct < 10f ? "0.0" : "0", PtBr) + "%";
        }
    }
}
