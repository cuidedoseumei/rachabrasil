using System;
using RachaBrasil.Data;
using UnityEngine;

namespace RachaBrasil.Garage
{
    /// <summary>
    /// Os mapas da injeção programável, no jeito de um módulo de arrancada de verdade:
    ///
    ///   MAPAS DE INJEÇÃO ....... compensação de combustível por rotação e por pressão (%)
    ///   MAPAS DE IGNIÇÃO ....... ponto por rotação e compensação por pressão (graus)
    ///   2-STEP ................. ponto atrasado e enriquecimento no corte de arrancada
    ///   COMPENSAÇÕES POR TEMPO . ponto e rotação máxima em função do tempo depois da largada
    ///   BOOSTCONTROLLER ........ pressão por marcha
    ///   SHIFT LIGHT ............ giro de troca por marcha
    ///
    /// Tudo é relativo ao "mapa padrão" que o próprio módulo gera para o motor: com todos os
    /// valores no padrão o carro anda exatamente como andava antes de existir este mapa.
    /// Os valores de fora (corte de giro, two-step, pressão do mapa, pressão de largada e ajuste
    /// rápido de ignição) continuam em <see cref="TuneSetup"/>.
    ///
    /// Os eixos (rotação, pressão e tempo) não ficam gravados: saem das peças montadas
    /// (<see cref="RpmAxis"/>, <see cref="BoostAxis"/>, <see cref="TimeAxisSec"/>).
    /// </summary>
    [Serializable]
    public sealed class EcuMap
    {
        // ----------------------------------------------------------- dimensões
        public const int RpmPoints = 10;
        public const int BoostPoints = 6;

        /// <summary>Tempo depois da largada (s) de cada ponto das compensações por tempo.</summary>
        public static readonly float[] TimeAxisSec = { 0f, 0.25f, 0.5f, 0.75f, 1f, 1.5f, 2f, 3f };

        public static int TimePoints
        {
            get { return TimeAxisSec.Length; }
        }

        // -------------------------------------------------------------- faixas
        public const float FuelPctMin = -25f;
        public const float FuelPctMax = 40f;
        public const float IgnitionRpmMinDeg = -15f;
        public const float IgnitionRpmMaxDeg = 10f;
        public const float IgnitionBoostMinDeg = -15f;
        public const float IgnitionBoostMaxDeg = 5f;
        public const float TimeTimingMinDeg = -25f;
        public const float TimeTimingMaxDeg = 0f;
        public const float TwoStepRetardMaxDeg = 25f;
        public const float TwoStepEnrichMaxPct = 50f;

        /// <summary>Atraso de ponto do 2-step do mapa padrão (graus).</summary>
        public const float DefaultTwoStepRetardDeg = 10f;
        /// <summary>Enriquecimento do 2-step do mapa padrão (%).</summary>
        public const float DefaultTwoStepEnrichPct = 20f;

        // --------------------------------------------------------------- dados
        [Tooltip("Falso em save antigo ou recém-criado: os mapas são gerados de novo (mapa padrão).")]
        public bool generated;

        [Tooltip("Mapa principal de injeção por rotação: compensação sobre o mapa padrão (%). + = mais rico.")]
        public float[] fuelByRpmPct;

        [Tooltip("Compensação de injeção por pressão de turbo (%), somada à de rotação.")]
        public float[] fuelByBoostPct;

        [Tooltip("Mapa principal de ignição por rotação: graus a mais (+) ou a menos (−) que o mapa padrão.")]
        public float[] ignitionByRpmDeg;

        [Tooltip("Compensação de ponto por pressão de turbo (graus). Normalmente atrasa em pressão alta.")]
        public float[] ignitionByBoostDeg;

        [Tooltip("Atraso do ponto no 2-step (graus). Mais atraso joga mais calor no escape e enche a turbina mais rápido.")]
        public float twoStepRetardDeg = DefaultTwoStepRetardDeg;

        [Tooltip("Enriquecimento no 2-step (%). Esfria o escape: protege a turbina do calor do ponto atrasado.")]
        public float twoStepEnrichPct = DefaultTwoStepEnrichPct;

        [Tooltip("Avanço/atraso por tempo depois da largada ligado.")]
        public bool timeTimingEnabled;

        [Tooltip("Graus somados ao ponto em cada instante depois da largada (só atraso).")]
        public float[] timingByTimeDeg;

        [Tooltip("Rotação por tempo (corte) ligada: um limitador que sobe com o tempo depois da largada.")]
        public bool timeRpmEnabled;

        [Tooltip("Rotação máxima em cada instante depois da largada (rpm). Acima dela a injeção corta ignição.")]
        public float[] rpmByTime;

        [Tooltip("Pressão alvo da 2ª marcha em diante (bar; índice 0 = 2ª). 0 = cheia, a do mapa.")]
        public float[] boostByGearBar;

        [Tooltip("Giro do shift light de cada marcha (índice 0 = 1ª). 0 = automático (o giro ideal).")]
        public float[] shiftRpm;

        // ============================================================== criação

        /// <summary>Mapa padrão para um carro: tudo zerado, 2-step no padrão.</summary>
        public static EcuMap CreateDefault(int gearCount)
        {
            var map = new EcuMap();
            map.ResetToDefault(gearCount);
            return map;
        }

        /// <summary>Gera de novo o mapa padrão (o "gerenciador de ajustes" do módulo).</summary>
        public void ResetToDefault(int gearCount)
        {
            generated = true;
            fuelByRpmPct = new float[RpmPoints];
            fuelByBoostPct = new float[BoostPoints];
            ignitionByRpmDeg = new float[RpmPoints];
            ignitionByBoostDeg = new float[BoostPoints];
            twoStepRetardDeg = DefaultTwoStepRetardDeg;
            twoStepEnrichPct = DefaultTwoStepEnrichPct;
            timeTimingEnabled = false;
            timingByTimeDeg = new float[TimePoints];
            timeRpmEnabled = false;
            rpmByTime = new float[TimePoints];
            boostByGearBar = new float[Mathf.Max(0, gearCount - 1)];
            shiftRpm = new float[Mathf.Max(0, gearCount - 1)];
        }

        public EcuMap Clone()
        {
            var copy = (EcuMap)MemberwiseClone();
            copy.fuelByRpmPct = CloneArray(fuelByRpmPct);
            copy.fuelByBoostPct = CloneArray(fuelByBoostPct);
            copy.ignitionByRpmDeg = CloneArray(ignitionByRpmDeg);
            copy.ignitionByBoostDeg = CloneArray(ignitionByBoostDeg);
            copy.timingByTimeDeg = CloneArray(timingByTimeDeg);
            copy.rpmByTime = CloneArray(rpmByTime);
            copy.boostByGearBar = CloneArray(boostByGearBar);
            copy.shiftRpm = CloneArray(shiftRpm);
            return copy;
        }

        private static float[] CloneArray(float[] values)
        {
            return values != null ? (float[])values.Clone() : null;
        }

        /// <summary>
        /// Deixa os vetores no tamanho certo (save antigo, câmbio com outro número de marchas) e
        /// os valores nas faixas válidas. Não liga nem desliga nada.
        /// </summary>
        public void Sanitize(int gearCount)
        {
            if (!generated)
            {
                ResetToDefault(gearCount);
                return;
            }

            fuelByRpmPct = Fit(fuelByRpmPct, RpmPoints, 0f);
            fuelByBoostPct = Fit(fuelByBoostPct, BoostPoints, 0f);
            ignitionByRpmDeg = Fit(ignitionByRpmDeg, RpmPoints, 0f);
            ignitionByBoostDeg = Fit(ignitionByBoostDeg, BoostPoints, 0f);
            timingByTimeDeg = Fit(timingByTimeDeg, TimePoints, 0f);
            rpmByTime = Fit(rpmByTime, TimePoints, 0f);
            boostByGearBar = Fit(boostByGearBar, Mathf.Max(0, gearCount - 1), 0f);
            shiftRpm = Fit(shiftRpm, Mathf.Max(0, gearCount - 1), 0f);

            ClampAll(fuelByRpmPct, FuelPctMin, FuelPctMax);
            ClampAll(fuelByBoostPct, FuelPctMin, FuelPctMax);
            ClampAll(ignitionByRpmDeg, IgnitionRpmMinDeg, IgnitionRpmMaxDeg);
            ClampAll(ignitionByBoostDeg, IgnitionBoostMinDeg, IgnitionBoostMaxDeg);
            ClampAll(timingByTimeDeg, TimeTimingMinDeg, TimeTimingMaxDeg);
            twoStepRetardDeg = Mathf.Clamp(twoStepRetardDeg, 0f, TwoStepRetardMaxDeg);
            twoStepEnrichPct = Mathf.Clamp(twoStepEnrichPct, 0f, TwoStepEnrichMaxPct);
            for (int i = 0; i < boostByGearBar.Length; i++) boostByGearBar[i] = Mathf.Max(0f, boostByGearBar[i]);
            for (int i = 0; i < shiftRpm.Length; i++) shiftRpm[i] = Mathf.Max(0f, shiftRpm[i]);
            for (int i = 0; i < rpmByTime.Length; i++) rpmByTime[i] = Mathf.Max(0f, rpmByTime[i]);
        }

        private static float[] Fit(float[] values, int length, float fill)
        {
            if (values != null && values.Length == length) return values;
            var result = new float[length];
            for (int i = 0; i < length; i++)
                result[i] = values != null && values.Length > 0 ? values[Mathf.Min(i, values.Length - 1)] : fill;
            return result;
        }

        private static void ClampAll(float[] values, float min, float max)
        {
            for (int i = 0; i < values.Length; i++) values[i] = Mathf.Clamp(values[i], min, max);
        }

        /// <summary>Tudo no mapa padrão? (a física então anda igual a quem não tem mapa).</summary>
        public bool IsDefault
        {
            get
            {
                return AllZero(fuelByRpmPct) && AllZero(fuelByBoostPct) && AllZero(ignitionByRpmDeg) &&
                       AllZero(ignitionByBoostDeg) && !timeTimingEnabled && !timeRpmEnabled && AllZero(boostByGearBar) &&
                       AllZero(shiftRpm) && Mathf.Abs(twoStepRetardDeg - DefaultTwoStepRetardDeg) < 0.001f &&
                       Mathf.Abs(twoStepEnrichPct - DefaultTwoStepEnrichPct) < 0.001f;
            }
        }

        private static bool AllZero(float[] values)
        {
            if (values == null) return true;
            for (int i = 0; i < values.Length; i++)
                if (Mathf.Abs(values[i]) > 0.0001f) return false;
            return true;
        }

        // ================================================================ eixos

        /// <summary>
        /// Eixo de rotação dos mapas: 10 pontos de 1500 rpm até o maior corte que o motor aceita,
        /// arredondados de 100 em 100 (o módulo de verdade também estica os eixos para o motor).
        /// </summary>
        public static float[] RpmAxis(float maxRpm)
        {
            float start = 1500f;
            float end = Mathf.Max(4500f, Mathf.Ceil(maxRpm / 500f) * 500f);
            var axis = new float[RpmPoints];
            for (int i = 0; i < RpmPoints; i++)
                axis[i] = Mathf.Round(Mathf.Lerp(start, end, i / (float)(RpmPoints - 1)) / 100f) * 100f;
            return axis;
        }

        /// <summary>Eixo de pressão (bar): 6 pontos de 0 até a pressão máxima da turbina, de 0,1 em 0,1.</summary>
        public static float[] BoostAxis(float maxBoostBar)
        {
            float top = Mathf.Max(0.5f, Mathf.Ceil(maxBoostBar / 0.5f) * 0.5f);
            var axis = new float[BoostPoints];
            for (int i = 0; i < BoostPoints; i++)
                axis[i] = Mathf.Round(top * i / (BoostPoints - 1) * 10f) / 10f;
            return axis;
        }

        /// <summary>Interpolação linear numa tabela 1D (fora do eixo vale o valor da ponta).</summary>
        public static float Interpolate(float[] axis, float[] values, float x)
        {
            if (axis == null || values == null || values.Length == 0) return 0f;
            int count = Mathf.Min(axis.Length, values.Length);
            if (x <= axis[0]) return values[0];
            for (int i = 1; i < count; i++)
            {
                if (x <= axis[i])
                {
                    float span = axis[i] - axis[i - 1];
                    float t = span > 0f ? (x - axis[i - 1]) / span : 1f;
                    return values[i - 1] + (values[i] - values[i - 1]) * t;
                }
            }

            return values[count - 1];
        }

        // ===================================================== recursos por módulo

        /// <summary>Nível da injeção montada: 0 = sem módulo programável, 1 = básico, 2 = completo.</summary>
        public static int Tier(PartData injection)
        {
            if (injection == null || !injection.isProgrammable) return 0;
            return Mathf.Max(1, injection.ecuTier);
        }

        /// <summary>Compensações por tempo e pressão por marcha: só no módulo completo.</summary>
        public static bool HasAdvancedFunctions(PartData injection)
        {
            return Tier(injection) >= 2;
        }
    }
}
