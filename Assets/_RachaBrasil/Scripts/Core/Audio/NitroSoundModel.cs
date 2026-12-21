using System;
using RachaBrasil.Race;

namespace RachaBrasil.Audio
{
    /// <summary>
    /// As contas do som do óxido nitroso, separadas do Unity para poderem ser testadas.
    ///
    /// O que se ouve num carro com nitro de verdade:
    /// - a purga no alinhamento: o solenoide da purga estala e o óxido sai em jato pelo bico, um
    ///   chiado forte e agudo (a nuvem branca), em um ou dois toques curtos;
    /// - ao abrir na puxada: o estalo dos solenoides e, por baixo do motor, o sopro do gás entrando
    ///   pela admissão, mais forte quanto maior a dose;
    /// - o motor fica mais cheio e bravo enquanto o nitro está aberto (mais mistura queimando);
    /// - ao fechar (troca de marcha sem engate rápido, tirar o pé, chegada): o sopro corta seco.
    ///
    /// A dose conta em relação à potência do motor aspirado (<c>naReferencePowerCv</c>): 75 cv num
    /// 1.6 muda muito mais o som do que num V8.
    /// </summary>
    public static class NitroSoundModel
    {
        /// <summary>Depois que o carro sai do burnout, quanto tempo rolando até o piloto purgar.</summary>
        public const float PurgeDelaySec = 0.6f;

        /// <summary>Quanto o motor sobe de volume com a dose cheia (1,3 = +2,3 dB).</summary>
        public const float MaxEngineBoost = 1.3f;

        /// <summary>Dose do nitro em relação ao motor aspirado: 0 = fechado, 1 = a mesma potência do motor.</summary>
        public static float Dose(float nitroCv, float naReferencePowerCv)
        {
            if (nitroCv <= 0f) return 0f;
            float dose = nitroCv / Math.Max(1f, naReferencePowerCv);
            return dose > 1.5f ? 1.5f : dose;
        }

        /// <summary>Volume do sopro do gás entrando (0..1) com o nitro aberto nessa dose. Fechado = 0.</summary>
        public static float FlowVolume(float dose)
        {
            if (dose <= 0f) return 0f;
            return 0.45f + 0.55f * (float)Math.Sqrt(Math.Min(1f, dose));
        }

        /// <summary>Quanto o volume do motor sobe com o nitro aberto nessa dose (1 = nada).</summary>
        public static float EngineBoost(float dose)
        {
            if (dose <= 0f) return 1f;
            return 1f + (MaxEngineBoost - 1f) * (float)Math.Sqrt(Math.Min(1f, dose));
        }

        /// <summary>
        /// Aplica o nitro aberto ao som do motor: mais volume, timbre de pé embaixo e o sopro do gás.
        /// </summary>
        public static EngineMix Apply(EngineMix mix, float dose)
        {
            if (dose <= 0f) return mix;
            mix.volume *= EngineBoost(dose);
            mix.load01 = 1f;
            mix.nitroVolume = FlowVolume(dose);
            return mix;
        }

        /// <summary>
        /// Hora de purgar: carro com nitro, rolando para a linha há <see cref="PurgeDelaySec"/>, ou
        /// chegando ao pré-estágio sem ter purgado ainda (quem alinha rápido purga ali). Uma vez só
        /// por corrida. O visual da nuvem usa a mesma regra.
        /// </summary>
        public static bool PurgeDue(bool hasNitro, LaneStage stage, float secondsInStage, bool alreadyPurged)
        {
            if (!hasNitro || alreadyPurged) return false;
            if (stage == LaneStage.RollingToLine) return secondsInStage >= PurgeDelaySec;
            return stage == LaneStage.PreStaged;
        }
    }
}
