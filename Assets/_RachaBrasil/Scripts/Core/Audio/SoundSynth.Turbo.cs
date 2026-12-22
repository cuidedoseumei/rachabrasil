using System;

namespace RachaBrasil.Audio
{
    /// <summary>
    /// Sons da turbina (ver <see cref="TurboSoundModel"/>): o apito da roda e o sopro do ar no
    /// compressor (laços), a blow-off soltando a pressão e o flutter da turbina sem válvula.
    /// Feitos a partir de medições publicadas de ruído de turbina; o usuário escolheu a opção B com
    /// o "Flutter 2" (2026-12-22).
    /// </summary>
    public static partial class SoundSynth
    {
        /// <summary>Tom em que o laço do apito foi gerado (o jogo muda o tom pela rotação do eixo).</summary>
        public const float TurboWhistleBaseHz = 3000f;

        /// <summary>
        /// Quanto o flutter toca acima dos outros efeitos da corrida: na amostra aprovada ele ficava
        /// 3 a 4 dB acima do motor (o som guardado fica com pico abaixo de 1 para não saturar).
        /// </summary>
        public const float FlutterPlaybackGain = 1.12f;

        /// <summary>Tamanhos da blow-off e do flutter que o jogo guarda (0..1 = pressão ÷ 2 bar ao tirar o pé).</summary>
        public static readonly float[] TurboLiftSizes = { 0.33f, 0.66f, 1f };

        /// <summary>
        /// Apito da roda do compressor: o tom com um pouco do segundo harmônico e do meio tom
        /// abaixo (a roda nunca é perfeita), mais uma faixa estreita de ruído em volta. O tom
        /// oscila de leve, como o eixo de verdade.
        /// </summary>
        private static float[] CreateTurboWhistleLoop(ref Rng rng)
        {
            const float seconds = 2f;
            int n = Samples(seconds);
            var tone = new float[n];
            double phase = 0.0;
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SampleRate;
                // 3 Hz e 7,5 Hz fecham ciclos inteiros em 2 s: o tom volta ao mesmo ponto na emenda.
                double fm = 0.0025 * Math.Sin(TwoPi * 3.0 * t) + 0.0015 * Math.Sin(TwoPi * 7.5 * t + 1.0);
                phase += TwoPi * TurboWhistleBaseHz * (1.0 + fm) / SampleRate;
                tone[i] = (float)(Math.Sin(phase) + 0.20 * Math.Sin(2.0 * phase + 0.7) + 0.08 * Math.Sin(0.5 * phase));
            }

            Normalize(tone, 1f);
            float[] raw = White(seconds + 0.1f, ref rng);
            BandPassNarrow(raw, TurboWhistleBaseHz, 8.3f);
            float[] noise = MakeLoop(raw, n);
            Normalize(noise, 1f);
            for (int i = 0; i < n; i++) tone[i] += 0.45f * noise[i];
            RemoveDc(tone);
            Normalize(tone, 0.7f);
            return tone;
        }

        /// <summary>Sopro largo do ar passando pelo compressor (de 0,7 a 4,2 kHz), mexendo devagar.</summary>
        private static float[] CreateTurboWhooshLoop(ref Rng rng)
        {
            const float seconds = 2f;
            int n = Samples(seconds);
            float[] raw = White(seconds + 0.14f, ref rng);
            BandPassWide(raw, 700f, 4200f);
            float[] churn = White(seconds + 0.14f, ref rng);
            ButterLowPass(churn, 6f);
            Normalize(churn, 1f);
            for (int i = 0; i < raw.Length; i++) raw[i] *= 1f + 0.25f * churn[i];
            float[] data = MakeLoop(raw, n);
            RemoveDc(data);
            Normalize(data, 0.7f);
            return data;
        }

        /// <summary>
        /// Blow-off soltando a pressão para o ar: "psssh" que desce de tom enquanto a pressão escoa e
        /// treme quando a válvula fecha. Maior com mais pressão (<paramref name="size01"/> = pressão ÷ 2 bar).
        /// </summary>
        public static float[] CreateBlowOff(float size01)
        {
            size01 = Clamp01(size01);
            var rng = new Rng(0xB10F0FFu + (uint)Math.Round(size01 * 1000f));
            float duration = 0.16f + 0.30f * size01;
            int n = Samples(duration + 0.05f);
            var x = new float[n];
            for (int i = 0; i < n; i++) x[i] = rng.Signed();

            // A banda desce de 4,8 kHz a 1,6 kHz em seis trechos (o filtro corre o som todo).
            var data = new float[n];
            const int segments = 6;
            var band = new float[n];
            for (int k = 0; k < segments; k++)
            {
                Array.Copy(x, band, n);
                float hz = 4800f - (4800f - 1600f) * k / (segments - 1);
                BandPassWide(band, hz * 0.55f, Math.Min(hz * 1.6f, 15000f));
                int from = k * n / segments;
                int to = (k + 1) * n / segments;
                for (int i = from; i < to; i++) data[i] = band[i];
            }

            var hiss = (float[])x.Clone();
            ButterHighPass(hiss, 6000f);
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SampleRate;
                double envelope = Math.Min(1.0, t / 0.004) * Math.Exp(-t / (duration * 0.45));
                double tremble = t > duration * 0.6 ? 1.0 - 0.45 * (0.5 + 0.5 * Math.Sin(TwoPi * 32.0 * t)) : 1.0;
                double crack = Math.Min(1.0, t / 0.002) * Math.Exp(-t / 0.03);
                data[i] = (float)(data[i] * envelope * tremble + 0.25 * hiss[i] * crack);
            }

            FadeOut(data, 0.010f);
            Normalize(data, 0.5f + 0.4f * size01);
            Fade(data, 1f);
            return data;
        }

        /// <summary>
        /// Flutter da turbina sem blow-off (surge do compressor, o "chuf… chuf"): o ar preso volta
        /// pela roda, a pressão cai, a roda empurra de novo, em ciclos que vão de 8 para 4,5 por
        /// segundo e enfraquecem. Cada ciclo é o sopro do ar voltando com o apito da roda picotado,
        /// que desce de tom enquanto a turbina perde giro. Mais pressão (<paramref name="size01"/>),
        /// flutter mais longo, mais forte e mais rápido no começo. O pico fica abaixo de 1; o jogo toca
        /// com <see cref="FlutterPlaybackGain"/> para chegar ao volume aprovado, por cima do motor.
        /// </summary>
        /// <param name="whistleHz">Tom do apito da turbina ao tirar o pé.</param>
        public static float[] CreateTurboFlutter(float size01, float whistleHz)
        {
            size01 = Clamp01(size01);
            whistleHz = Math.Max(300f, Math.Min(8000f, whistleHz));
            var rng = new Rng(0xF1077E2u + (uint)Math.Round(size01 * 1000f) * 31u + (uint)Math.Round(whistleHz));
            const float rateStart = 8f, rateEnd = 4.5f, attack = 0.18f, body = 0.9f, whistle = 0.2f;
            float duration = 0.55f + 0.85f * size01;
            int n = Samples(duration + 0.05f);

            var air = new float[n];
            var low = new float[n];
            for (int i = 0; i < n; i++)
            {
                air[i] = rng.Signed();
                low[i] = rng.Signed();
            }

            BandPassWide(air, 300f, 1800f);
            Normalize(air, 1f);
            BandPassWide(low, 180f, 600f);
            Normalize(low, 1f);

            var data = new float[n];
            double cycle = 0.0, tonePhase = 0.0;
            double rate0 = rateStart * (0.85 + 0.3 * size01);
            for (int i = 0; i < n; i++)
            {
                double x = (double)i / SampleRate / duration;
                double rate = rate0 * (1.0 - x) + rateEnd * x;
                cycle += rate / SampleRate;
                double inCycle = cycle - Math.Floor(cycle);
                double pulse = inCycle < attack ? inCycle / attack : Math.Exp(-(inCycle - attack) * 6.0);
                double fade = Math.Pow(Math.Max(0.0, 1.0 - x), 1.3);
                tonePhase += TwoPi * whistleHz * (1.0 - 0.4 * Math.Min(1.0, x)) / SampleRate;
                data[i] = (float)((air[i] + body * low[i] + whistle * Math.Sin(tonePhase)) * pulse * fade);
            }

            // Menos picos e o mesmo corpo: os golpes soam cheios sem estourar.
            Normalize(data, 1f);
            const double drive = 2.2;
            double norm = Math.Tanh(drive);
            float level = (0.55f + 0.4f * size01) * 1.05f;
            for (int i = 0; i < n; i++) data[i] = (float)(Math.Tanh(drive * data[i]) / norm) * level;
            FadeOut(data, 0.010f);
            Fade(data, 1f);
            return data;
        }

        // ---- filtros de segunda ordem (Butterworth), em dupla precisão

        private static void Biquad(float[] data, double b0, double b1, double b2, double a1, double a2)
        {
            double x1 = 0, x2 = 0, y1 = 0, y2 = 0;
            for (int i = 0; i < data.Length; i++)
            {
                double x0 = data[i];
                double y0 = b0 * x0 + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2;
                x2 = x1;
                x1 = x0;
                y2 = y1;
                y1 = y0;
                data[i] = (float)y0;
            }
        }

        private static void ButterLowPass(float[] data, float hz)
        {
            double w = TwoPi * hz / SampleRate, cos = Math.Cos(w), alpha = Math.Sin(w) / (2.0 * Math.Sqrt(0.5));
            double a0 = 1.0 + alpha;
            Biquad(data, (1.0 - cos) / 2.0 / a0, (1.0 - cos) / a0, (1.0 - cos) / 2.0 / a0, -2.0 * cos / a0, (1.0 - alpha) / a0);
        }

        private static void ButterHighPass(float[] data, float hz)
        {
            double w = TwoPi * hz / SampleRate, cos = Math.Cos(w), alpha = Math.Sin(w) / (2.0 * Math.Sqrt(0.5));
            double a0 = 1.0 + alpha;
            Biquad(data, (1.0 + cos) / 2.0 / a0, -(1.0 + cos) / a0, (1.0 + cos) / 2.0 / a0, -2.0 * cos / a0, (1.0 - alpha) / a0);
        }

        /// <summary>Faixa larga: passa-alta em <paramref name="lowHz"/> e passa-baixa em <paramref name="highHz"/>.</summary>
        private static void BandPassWide(float[] data, float lowHz, float highHz)
        {
            ButterHighPass(data, lowHz);
            ButterLowPass(data, Math.Min(highHz, SampleRate * 0.45f));
        }

        /// <summary>Faixa estreita em volta de <paramref name="hz"/> (dois passa-faixa em série).</summary>
        private static void BandPassNarrow(float[] data, float hz, float q)
        {
            double w = TwoPi * hz / SampleRate, cos = Math.Cos(w), alpha = Math.Sin(w) / (2.0 * q);
            double a0 = 1.0 + alpha;
            for (int pass = 0; pass < 2; pass++)
                Biquad(data, alpha / a0, 0.0, -alpha / a0, -2.0 * cos / a0, (1.0 - alpha) / a0);
        }

        private static void FadeOut(float[] data, float seconds)
        {
            int edge = Math.Min(data.Length, Samples(seconds));
            for (int i = 0; i < edge; i++) data[data.Length - 1 - i] *= (float)i / edge;
        }

        private static float Clamp01(float value)
        {
            return value < 0f ? 0f : (value > 1f ? 1f : value);
        }
    }
}
