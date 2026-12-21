using System;

namespace RachaBrasil.Audio
{
    /// <summary>
    /// Sons do óxido nitroso (ver <see cref="NitroSoundModel"/>).
    ///
    /// De onde vem cada parte:
    /// - O jato: o óxido sai da garrafa a ~60 bar por um bico de 1 a 2 mm, em velocidade de som.
    ///   Jato assim é ruído de banda larga, fraco no grave e subindo até o agudo (o pico fica acima
    ///   do que se ouve): um "chhhh" claro. O gás que vira nuvem e se mistura com o ar dá um sopro
    ///   mais encorpado no médio, por baixo.
    /// - O solenoide: um êmbolo de ferro batendo no assento quando a bobina liga ou desliga. É um
    ///   estalo seco e metálico, de poucos milissegundos, com um "toc" grave do corpo da válvula.
    ///   No kit há dois (óxido e combustível): na puxada os dois estalam quase juntos.
    /// - Abrindo na puxada, o gás entra na admissão, não sai livre: o sopro é mais abafado que o
    ///   da purga e fica por baixo do motor.
    /// </summary>
    public static partial class SoundSynth
    {
        private static float[] CreateNitro(Sfx id, ref Rng rng)
        {
            float[] data;
            switch (id)
            {
                case Sfx.NitroPurge:
                {
                    // Estala, o jato sobe em 40 ms (a linha enche), sopra o tempo da nuvem desenhada
                    // (dois bicos no capô) perdendo um pouco de pressão, e o solenoide fecha: corta
                    // seco, sobra a nuvem.
                    data = Buffer(0.70f + 0.27f);
                    const float open = 0.004f;
                    const float close = NitroSoundModel.PurgeSec;
                    AddSolenoidClick(data, 0f, 1f, ref rng);
                    AddJet(data, open, close - open, 0.04f, 1f, 2600f, 0.55f, ref rng);
                    AddSolenoidClick(data, close, 0.6f, ref rng);
                    // a nuvem se desfazendo: sopro baixo e abafado que some rápido
                    AddNoise(data, close, 0.26f, 0.10f, 14f, Filter.BandPass, 1400f, 900f, 0.7f, ref rng);
                    break;
                }

                case Sfx.NitroOn:
                    // Os dois solenoides (óxido e combustível) e o golpe de gás entrando na admissão.
                    data = Buffer(0.38f);
                    AddSolenoidClick(data, 0f, 1f, ref rng);
                    AddSolenoidClick(data, 0.009f, 0.8f, ref rng);
                    AddJet(data, 0.006f, 0.36f, 0.012f, 0.55f, 1500f, 0.9f, ref rng);
                    break;

                case Sfx.NitroOff:
                    // O solenoide fecha e o resto de gás da linha sopra um instante.
                    data = Buffer(0.16f);
                    AddSolenoidClick(data, 0f, 0.8f, ref rng);
                    AddNoise(data, 0.002f, 0.15f, 0.22f, 30f, Filter.HighPass, 2200f, 2200f, 0.7f, ref rng);
                    break;

                default:
                    data = Buffer(0.02f);
                    break;
            }

            return data;
        }

        /// <summary>
        /// Nitro aberto, ouvido por baixo do motor: o gás entrando pela admissão (sopro no médio) e
        /// um pouco do chiado do bico. Não acompanha o giro: o fluxo depende da pressão da garrafa.
        /// </summary>
        private static float[] CreateNitroFlowLoop(ref Rng rng)
        {
            const float seconds = 1.5f;
            float[] hiss = White(seconds + 0.3f, ref rng);
            Sweep(hiss, Filter.HighPass, 2600f, 2600f, 0.6f);
            Normalize(hiss, 1f);

            float[] body = White(seconds + 0.3f, ref rng);
            Sweep(body, Filter.BandPass, 900f, 900f, 0.8f);
            Normalize(body, 1f);

            // turbulência: o sopro "ferve" um pouco (ruído grave modulando o volume)
            float[] churn = White(seconds + 0.3f, ref rng);
            LowPass(churn, 18f);
            Normalize(churn, 1f);

            var raw = new float[hiss.Length];
            for (int i = 0; i < raw.Length; i++)
                raw[i] = (0.55f * hiss[i] + 0.75f * body[i]) * (1f + 0.25f * churn[i]);

            float[] data = MakeLoop(raw, Samples(seconds));
            RemoveDc(data);
            Normalize(data, 0.7f);
            return data;
        }

        /// <summary>
        /// Jato de gás: chiado claro (passa-alta em <paramref name="hissHz"/>) com o sopro no médio
        /// por baixo (<paramref name="body"/> é quanto do médio), subindo em <paramref name="riseSec"/>,
        /// perdendo um pouco de força até o fim e cortando seco.
        /// </summary>
        private static void AddJet(float[] data, float startSec, float lengthSec, float riseSec, float amp, float hissHz,
            float body, ref Rng rng)
        {
            int start = Samples(startSec);
            int count = Math.Min(Samples(lengthSec), data.Length - start);
            if (count <= 0) return;

            var hiss = new float[count];
            for (int i = 0; i < count; i++) hiss[i] = rng.Signed();
            Sweep(hiss, Filter.HighPass, hissHz, hissHz * 0.85f, 0.6f);
            Normalize(hiss, 1f);

            var mid = new float[count];
            for (int i = 0; i < count; i++) mid[i] = rng.Signed();
            Sweep(mid, Filter.BandPass, 1100f, 850f, 0.7f);
            Normalize(mid, 1f);

            var churn = new float[count];
            for (int i = 0; i < count; i++) churn[i] = rng.Signed();
            LowPass(churn, 22f);
            Normalize(churn, 1f);

            int rise = Math.Max(1, Samples(riseSec));
            int cut = Math.Max(1, Samples(0.012f));
            for (int i = 0; i < count; i++)
            {
                double t = (double)i / count;
                double envelope = Math.Min(1.0, (double)i / rise) * (1.0 - 0.3 * t) * (1.0 + 0.18 * churn[i]);
                int left = count - 1 - i;
                if (left < cut) envelope *= (double)left / cut;
                data[start + i] += (float)((hiss[i] + body * mid[i]) * envelope * amp);
            }
        }

        /// <summary>Estalo de solenoide: o êmbolo batendo (metálico, poucos ms) e o "toc" do corpo da válvula.</summary>
        private static void AddSolenoidClick(float[] data, float startSec, float amp, ref Rng rng)
        {
            AddNoise(data, startSec, 0.010f, 1.1f * amp, 380f, Filter.BandPass, 3800f, 3200f, 1.4f, ref rng);
            AddTone(data, startSec, 0.030f, 2350f, 2250f, 0.35f * amp, 140f, Wave.Triangle);
            AddTone(data, startSec, 0.045f, 190f, 120f, 0.45f * amp, 90f, Wave.Sine);
        }
    }
}
