using RachaBrasil.Data;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Physics
{
    public static partial class CarPhysicsCalculator
    {
        // =====================================================================
        //  MAPA DO PREPARADOR
        // =====================================================================

        /// <summary>
        /// O preparador acerta os mapas de injeção e ignição por rotação para as peças montadas: em cada
        /// giro do eixo o motor rende pelo menos <see cref="EcuMap.PreparerPerformance"/> do mapa
        /// acertado, e entre os mapas que rendem isso ele fica com o que deixa mais folga até a detonação
        /// (um pouco mais rico e mais atrasado que o limite). Zera as compensações por pressão, que o mapa
        /// já cobre; 2-step, compensações por tempo, pressão por marcha, shift light, corte e pressão
        /// ficam como estão. O mapa padrão gerado pelo módulo continua por baixo: as tabelas mostram o que
        /// o preparador mudou em cima dele. Devolve falso sem injeção programável.
        /// </summary>
        public static bool GeneratePreparerEcuMap(CarBuild build)
        {
            TuningRules.ClampTune(build);
            if (!TuningRules.GetLimits(build).HasEcu) return false;
            EcuMap ecu = build.tune.ecu;
            for (int i = 0; i < ecu.fuelByBoostPct.Length; i++) ecu.fuelByBoostPct[i] = 0f;
            for (int i = 0; i < ecu.ignitionByBoostDeg.Length; i++) ecu.ignitionByBoostDeg[i] = 0f;

            // Dinamômetro (nível do mar, 20 °C), como o mapa padrão.
            VehicleSpec s = BuildSpec(build, null);
            if (!s.ecuActive) return false;
            // Novato ou experiente: a marca fica no próprio mapa (PreparerTuner põe antes de acertar).
            float performance = EcuMap.PreparerPerformance(ecu.preparerExperienced);

            for (int i = 0; i < EcuMap.RpmPoints; i++)
            {
                float rpm = s.ecuRpmAxis[i];
                float boost = SteadyBoostBar(s, rpm, 1f);
                float fuel, ignition;
                PreparerMapPoint(s, rpm, boost, performance, out fuel, out ignition);
                float baseFuel = ecu.HasBaseMap ? ecu.baseFuelByRpmPct[i] : 0f;
                float baseIgnition = ecu.HasBaseMap ? ecu.baseIgnitionByRpmDeg[i] : 0f;
                ecu.fuelByRpmPct[i] = Mathf.Clamp(fuel - baseFuel, EcuMap.FuelPctMin, EcuMap.FuelPctMax);
                ecu.ignitionByRpmDeg[i] = Mathf.Clamp(ignition - baseIgnition, EcuMap.IgnitionRpmMinDeg, EcuMap.IgnitionRpmMaxDeg);
            }

            TuningRules.ClampTune(build);
            ecu.preparerSignature = PreparerSignature(build);
            return true;
        }

        /// <summary>
        /// O que o mapa do preparador depende: peças montadas, combustível, pressão e corte. Se mudar, o
        /// mapa foi feito para outro carro.
        /// </summary>
        public static string PreparerSignature(CarBuild build)
        {
            var text = new System.Text.StringBuilder();
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                PartData part = build.GetPart((PartSlot)i);
                text.Append(part != null ? part.id : "-").Append('|');
            }

            text.Append((int)build.fuel).Append('|');
            text.Append(Mathf.RoundToInt(build.tune.boostBar * 100f)).Append('|');
            text.Append(Mathf.RoundToInt(build.tune.revLimitRpm));
            return text.ToString();
        }

        /// <summary>O mapa no carro é do preparador e ainda serve para as peças montadas?</summary>
        public static bool HasCurrentPreparerMap(CarBuild build)
        {
            EcuMap ecu = build.tune.ecu;
            return ecu != null && !string.IsNullOrEmpty(ecu.preparerSignature) && ecu.preparerSignature == PreparerSignature(build);
        }

        /// <summary>O mapa no carro é do preparador, mas feito para outras peças (ou outra pressão, corte, combustível)?</summary>
        public static bool HasOutdatedPreparerMap(CarBuild build)
        {
            EcuMap ecu = build.tune.ecu;
            return ecu != null && !string.IsNullOrEmpty(ecu.preparerSignature) && ecu.preparerSignature != PreparerSignature(build);
        }

        /// <summary>Um ponto do mapa do preparador (valores absolutos, sem o mapa base).</summary>
        private static void PreparerMapPoint(VehicleSpec s, float rpm, float boostBar, float performance, out float fuelPct, out float ignitionDeg)
        {
            float bestFuel, bestIgnition;
            float best = BestEcuTorqueKgfm(s, rpm, boostBar, out bestFuel, out bestIgnition);
            float target = best * performance;

            float[] savedFuel = s.ecuFuelByRpmPct;
            float[] savedIgnition = s.ecuIgnitionByRpmDeg;
            float[] savedBaseFuel = s.ecuBaseFuelByRpmPct;
            float[] savedBaseIgnition = s.ecuBaseIgnitionByRpmDeg;
            s.ecuBaseFuelByRpmPct = null;
            s.ecuBaseIgnitionByRpmDeg = null;

            float knock, lean, bestLean;
            MapPointTorque(s, rpm, boostBar, bestFuel, bestIgnition, out knock, out bestLean);
            fuelPct = bestFuel;
            ignitionDeg = bestIgnition;
            float safest = knock;
            float safestTorque = best;
            float minIgnition = Mathf.Max(bestIgnition - 10f, PhysicsConstants.EcuTimingMinDeg - s.timingDeg);

            for (float f = bestFuel; f <= bestFuel + 12f; f += 1f)
            {
                for (float t = bestIgnition; t >= minIgnition; t -= 0.5f)
                {
                    float torque = MapPointTorque(s, rpm, boostBar, f, t, out knock, out lean);
                    // Bicos no limite: mais rico no mapa não entra e a mistura de verdade empobrece.
                    if (lean > bestLean + 0.001f) goto done;
                    // Atrasar só tira torque daqui para baixo.
                    if (torque < target) break;
                    if (knock < safest - 0.0001f || (Mathf.Abs(knock - safest) <= 0.0001f && torque > safestTorque))
                    {
                        safest = knock;
                        safestTorque = torque;
                        fuelPct = f;
                        ignitionDeg = t;
                    }
                }
            }

            done:
            s.ecuFuelByRpmPct = savedFuel;
            s.ecuIgnitionByRpmDeg = savedIgnition;
            s.ecuBaseFuelByRpmPct = savedBaseFuel;
            s.ecuBaseIgnitionByRpmDeg = savedBaseIgnition;
        }
    }
}
