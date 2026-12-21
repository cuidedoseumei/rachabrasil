using System;
using RachaBrasil.Race;

namespace RachaBrasil.Audio
{
    /// <summary>Quanto toca de cada camada da plateia, 0..1.</summary>
    public struct CrowdMix
    {
        /// <summary>Conversa da arquibancada (<see cref="SoundLoop.CrowdMurmur"/>).</summary>
        public float murmur;
        /// <summary>Torcida gritando, assobiando e batendo palma (<see cref="SoundLoop.CrowdCheer"/>).</summary>
        public float cheer;

        public CrowdMix(float murmur, float cheer)
        {
            this.murmur = murmur;
            this.cheer = cheer;
        }
    }

    /// <summary>
    /// A plateia acompanha o ritual da arrancada pelo carro do jogador: agitada no burnout, vai
    /// baixando enquanto o carro alinha no pinheirinho (rolando até a linha, Pre-Stage, Stage) e fica
    /// quase em silêncio na contagem das amarelas. No verde a torcida explode e vai acalmando
    /// durante a puxada; na chegada grita de novo e depois volta a conversar.
    ///
    /// Não depende do Unity: o <c>GameAudio</c> pede o alvo a cada quadro e anda até ele com
    /// <see cref="Approach"/>.
    /// </summary>
    public static class CrowdSoundModel
    {
        public static readonly CrowdMix Burnout = new CrowdMix(0.75f, 0.55f);
        public static readonly CrowdMix RollingToLine = new CrowdMix(0.45f, 0f);
        public static readonly CrowdMix PreStaged = new CrowdMix(0.28f, 0f);
        public static readonly CrowdMix Staged = new CrowdMix(0.14f, 0f);
        /// <summary>Amarelas acendendo (ou o atraso antes delas): todo mundo prende a respiração.</summary>
        public static readonly CrowdMix Countdown = new CrowdMix(0.08f, 0f);
        /// <summary>Grito do verde; cai até <see cref="Running"/> em <see cref="CheerSettleSec"/>.</summary>
        public static readonly CrowdMix GreenRoar = new CrowdMix(0.55f, 1f);
        public static readonly CrowdMix Running = new CrowdMix(0.55f, 0.5f);
        /// <summary>Grito da chegada; cai até <see cref="AfterFinish"/> em <see cref="FinishSettleSec"/>.</summary>
        public static readonly CrowdMix Finish = new CrowdMix(0.6f, 0.8f);
        /// <summary>Com o resultado na tela: a plateia comenta a corrida.</summary>
        public static readonly CrowdMix AfterFinish = new CrowdMix(0.55f, 0.15f);
        /// <summary>Jogo pausado: a plateia continua lá, mas sem torcer.</summary>
        public static readonly CrowdMix Paused = new CrowdMix(0.3f, 0f);

        public const float CheerSettleSec = 4f;
        public const float FinishSettleSec = 6f;

        /// <summary>Rapidez para subir (por segundo): o grito do verde vem de uma vez.</summary>
        public const float RisePerSec = 2.5f;

        /// <summary>Rapidez para baixar (por segundo): a plateia vai se calando aos poucos.</summary>
        public const float FallPerSec = 0.6f;

        /// <param name="player">Em que parte do ritual está o carro do jogador.</param>
        /// <param name="treeCounting">A sequência do pinheirinho já foi disparada e o verde ainda não acendeu.</param>
        /// <param name="secondsSinceGreen">Segundos desde o verde; negativo se ainda não acendeu.</param>
        /// <param name="secondsSinceFinish">Segundos desde que o jogador terminou a puxada (cruzou a chegada,
        /// parou ou a corrida acabou); negativo se ainda não terminou.</param>
        public static CrowdMix Target(LaneStage player, bool treeCounting, float secondsSinceGreen, float secondsSinceFinish)
        {
            if (secondsSinceFinish >= 0f)
            {
                float calm = Math.Min(1f, secondsSinceFinish / FinishSettleSec);
                return new CrowdMix(Lerp(Finish.murmur, AfterFinish.murmur, calm), Lerp(Finish.cheer, AfterFinish.cheer, calm));
            }

            if (secondsSinceGreen >= 0f)
            {
                float settle = Math.Min(1f, secondsSinceGreen / CheerSettleSec);
                return new CrowdMix(Lerp(GreenRoar.murmur, Running.murmur, settle),
                    Lerp(GreenRoar.cheer, Running.cheer, settle));
            }

            if (treeCounting) return Countdown;

            switch (player)
            {
                case LaneStage.Burnout: return Burnout;
                case LaneStage.RollingToLine: return RollingToLine;
                case LaneStage.PreStaged: return PreStaged;
                case LaneStage.Staged: return Staged;
                default: return Running;
            }
        }

        /// <summary>Anda de <paramref name="current"/> até <paramref name="target"/>: sobe rápido e desce devagar.</summary>
        public static CrowdMix Approach(CrowdMix current, CrowdMix target, float deltaTime)
        {
            return new CrowdMix(Approach(current.murmur, target.murmur, deltaTime),
                Approach(current.cheer, target.cheer, deltaTime));
        }

        private static float Approach(float current, float target, float deltaTime)
        {
            if (target > current) return Math.Min(target, current + RisePerSec * deltaTime);
            return Math.Max(target, current - FallPerSec * deltaTime);
        }

        private static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * t;
        }
    }
}
