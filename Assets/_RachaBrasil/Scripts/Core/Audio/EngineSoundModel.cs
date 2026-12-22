using System;

namespace RachaBrasil.Audio
{
    /// <summary>
    /// Como o motor deve soar num instante: volume e afinação de cada uma das três faixas de giro,
    /// quanto do timbre é de "pé embaixo", os estouros do corte e o apito do turbo.
    /// </summary>
    public struct EngineMix
    {
        /// <summary>Volume da faixa de giro baixo, médio e alto (somam potência constante).</summary>
        public float lowVolume;
        public float midVolume;
        public float highVolume;
        /// <summary>Afinação de cada faixa: rotação do carro ÷ rotação em que o laço foi gravado.</summary>
        public float lowPitch;
        public float midPitch;
        public float highPitch;
        /// <summary>0 = pé fora (abafado), 1 = pé embaixo (áspero).</summary>
        public float load01;
        /// <summary>Volume geral do motor, 0..1.</summary>
        public float volume;
        /// <summary>Estouros de escape do corte de giro e do two-step, 0..1.</summary>
        public float popsVolume;
        public float turboVolume;
        public float turboPitch;
        /// <summary>Sopro do óxido nitroso entrando pela admissão, 0..1 (0 = nitro fechado). Ver <see cref="NitroSoundModel"/>.</summary>
        public float nitroVolume;
    }

    /// <summary>
    /// As contas do som do motor, separadas do Unity para poderem ser testadas: o motor é feito de
    /// três laços gravados em rotações fixas (<see cref="LowRpm"/>, <see cref="MidRpm"/> e
    /// <see cref="HighRpm"/>); conforme o giro sobe, um laço vai dando lugar ao seguinte e cada um
    /// é afinado para a rotação de verdade.
    /// </summary>
    public static class EngineSoundModel
    {
        public const float LowRpm = 1500f;
        public const float MidRpm = 3500f;
        public const float HighRpm = 7000f;

        /// <summary>Rotação em que o laço de cada faixa foi sintetizado.</summary>
        public static float BandRpm(int band)
        {
            return band <= 0 ? LowRpm : (band == 1 ? MidRpm : HighRpm);
        }

        /// <summary>
        /// Monta o som do motor para o estado atual do carro.
        /// </summary>
        /// <param name="rpm">Giro atual.</param>
        /// <param name="idleRpm">Marcha lenta do carro.</param>
        /// <param name="revLimitRpm">Corte de giro do carro.</param>
        /// <param name="throttle">Acelerador, 0..1.</param>
        /// <param name="onLimiter">Batendo no corte de giro.</param>
        /// <param name="twoStepActive">Segurando o giro no two-step.</param>
        /// <param name="hasTurbo">O carro tem turbina.</param>
        /// <param name="boostBar">Pressão de turbo (bar).</param>
        /// <param name="broken">Motor ou câmbio quebrado: silêncio.</param>
        public static EngineMix Evaluate(float rpm, float idleRpm, float revLimitRpm, float throttle, bool onLimiter,
            bool twoStepActive, bool hasTurbo, float boostBar, bool broken)
        {
            var mix = new EngineMix { lowPitch = 1f, midPitch = 1f, highPitch = 1f, turboPitch = 1f };
            if (broken) return mix;

            if (idleRpm < 300f) idleRpm = 300f;
            if (revLimitRpm < idleRpm + 500f) revLimitRpm = idleRpm + 500f;
            if (rpm < idleRpm * 0.6f) rpm = idleRpm * 0.6f;
            if (rpm > revLimitRpm * 1.1f) rpm = revLimitRpm * 1.1f;
            throttle = Clamp01(throttle);

            // ---- faixas: a passagem é em escala logarítmica (o ouvido escuta razão, não diferença)
            if (rpm <= LowRpm)
            {
                mix.lowVolume = 1f;
            }
            else if (rpm < MidRpm)
            {
                double t = Math.Log(rpm / LowRpm) / Math.Log(MidRpm / LowRpm);
                mix.lowVolume = (float)Math.Cos(t * Math.PI * 0.5);
                mix.midVolume = (float)Math.Sin(t * Math.PI * 0.5);
            }
            else if (rpm < HighRpm)
            {
                double t = Math.Log(rpm / MidRpm) / Math.Log(HighRpm / MidRpm);
                mix.midVolume = (float)Math.Cos(t * Math.PI * 0.5);
                mix.highVolume = (float)Math.Sin(t * Math.PI * 0.5);
            }
            else
            {
                mix.highVolume = 1f;
            }

            mix.lowPitch = rpm / LowRpm;
            mix.midPitch = rpm / MidRpm;
            mix.highPitch = rpm / HighRpm;

            // ---- volume: mais giro e mais pé, mais barulho; em marcha lenta o motor só resmunga
            float revs01 = Clamp01((rpm - idleRpm) / (revLimitRpm - idleRpm));
            mix.load01 = throttle;
            mix.volume = (0.34f + 0.38f * throttle + 0.28f * revs01) * (0.75f + 0.25f * throttle);

            // ---- corte de giro e two-step: o motor falha e o escape estoura
            if (twoStepActive)
            {
                mix.popsVolume = 1f;
                mix.volume *= 0.55f;
            }
            else if (onLimiter)
            {
                mix.popsVolume = 0.6f;
                mix.volume *= 0.7f;
            }

            // ---- turbo: só apita com pressão
            if (hasTurbo && boostBar > 0.05f)
            {
                float boost01 = Clamp01(boostBar / 2f);
                mix.turboVolume = (float)Math.Sqrt(boost01) * (0.35f + 0.65f * throttle);
                mix.turboPitch = 0.62f + 0.75f * boost01;
            }

            return mix;
        }

        /// <summary>
        /// O mesmo, com o nitro: <paramref name="nitroCv"/> é o que está aberto neste instante (0 =
        /// fechado) e <paramref name="naReferencePowerCv"/> a potência do motor aspirado, que dá o
        /// tamanho da dose (<see cref="NitroSoundModel"/>).
        /// </summary>
        public static EngineMix Evaluate(float rpm, float idleRpm, float revLimitRpm, float throttle, bool onLimiter,
            bool twoStepActive, bool hasTurbo, float boostBar, bool broken, float nitroCv, float naReferencePowerCv)
        {
            EngineMix mix = Evaluate(rpm, idleRpm, revLimitRpm, throttle, onLimiter, twoStepActive, hasTurbo, boostBar, broken);
            if (broken) return mix;
            return NitroSoundModel.Apply(mix, NitroSoundModel.Dose(nitroCv, naReferencePowerCv));
        }

        /// <summary>Volume da cantada de pneu a partir da fumaça (0..1) que o carro está fazendo.</summary>
        public static float TireVolume(float smoke01)
        {
            smoke01 = Clamp01(smoke01);
            if (smoke01 < 0.05f) return 0f;
            return (float)Math.Sqrt(smoke01);
        }

        /// <summary>Volume do vento conforme a velocidade (m/s). Abaixo de ~30 km/h não se ouve.</summary>
        public static float WindVolume(float speedMs)
        {
            float t = Clamp01((speedMs - 8f) / 72f);
            return t * (float)Math.Sqrt(t);
        }

        /// <summary>
        /// Quanto do motor do adversário chega ao jogador, pela distância entre os dois carros (m).
        /// Lado a lado = 1; a um quarto de pista de distância, quase nada.
        /// </summary>
        public static float DistanceGain(float metersApart)
        {
            if (metersApart < 0f) metersApart = -metersApart;
            return 1f / (1f + metersApart / 35f);
        }

        private static float Clamp01(float value)
        {
            return value < 0f ? 0f : (value > 1f ? 1f : value);
        }
    }
}
