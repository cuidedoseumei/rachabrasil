using System;
using NUnit.Framework;
using RachaBrasil.Audio;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// O som do jogo é todo sintetizado, então dá para conferir sem ouvir: nada pode estourar o
    /// volume, estalar na ponta, sair mudo ou mudar de uma chamada para a outra.
    /// </summary>
    public class SoundSynthTests
    {
        private static float Peak(float[] data)
        {
            float max = 0f;
            for (int i = 0; i < data.Length; i++) max = Math.Max(max, Math.Abs(data[i]));
            return max;
        }

        private static float Rms(float[] data)
        {
            double sum = 0.0;
            for (int i = 0; i < data.Length; i++) sum += data[i] * data[i];
            return (float)Math.Sqrt(sum / data.Length);
        }

        private static float Mean(float[] data)
        {
            double sum = 0.0;
            for (int i = 0; i < data.Length; i++) sum += data[i];
            return (float)(sum / data.Length);
        }

        /// <summary>O maior salto entre duas amostras vizinhas no miolo do som.</summary>
        private static float LargestStep(float[] data)
        {
            float max = 0f;
            for (int i = 1; i < data.Length; i++) max = Math.Max(max, Math.Abs(data[i] - data[i - 1]));
            return max;
        }

        private static void AssertFinite(float[] data, string name)
        {
            for (int i = 0; i < data.Length; i++)
                if (float.IsNaN(data[i]) || float.IsInfinity(data[i]))
                    Assert.Fail(name + ": amostra inválida na posição " + i);
        }

        [Test]
        public void TodoSomCurtoTemVolumeDuracaoEPontasCertas()
        {
            foreach (Sfx id in Enum.GetValues(typeof(Sfx)))
            {
                float[] data = SoundSynth.Create(id);
                string name = id.ToString();
                AssertFinite(data, name);

                float seconds = (float)data.Length / SoundSynth.SampleRate;
                Assert.GreaterOrEqual(seconds, 0.015f, name + ": curto demais");
                Assert.LessOrEqual(seconds, 1.5f, name + ": longo demais para um efeito");

                float peak = Peak(data);
                Assert.LessOrEqual(peak, 0.9f, name + ": estoura o volume");
                Assert.GreaterOrEqual(peak, 0.5f, name + ": baixo demais");
                Assert.GreaterOrEqual(Rms(data), 0.02f, name + ": quase mudo");

                // Ponta seca estala: o som tem de entrar e sair do zero.
                Assert.LessOrEqual(Math.Abs(data[0]), 0.01f, name + ": começa fora do zero");
                Assert.LessOrEqual(Math.Abs(data[data.Length - 1]), 0.01f, name + ": termina fora do zero");
            }
        }

        [Test]
        public void TodoLacoEmendaSemEstalo()
        {
            foreach (SoundLoop id in Enum.GetValues(typeof(SoundLoop)))
            {
                float[] data = SoundSynth.Create(id);
                string name = id.ToString();
                AssertFinite(data, name);
                Assert.GreaterOrEqual((float)data.Length / SoundSynth.SampleRate, 0.5f, name + ": laço curto demais");
                Assert.LessOrEqual(Peak(data), 0.9f, name + ": estoura o volume");
                Assert.GreaterOrEqual(Rms(data), 0.03f, name + ": quase mudo");
                Assert.LessOrEqual(Math.Abs(Mean(data)), 0.03f, name + ": tem componente contínua");

                // O salto do fim para o começo não pode ser maior que os saltos do miolo.
                float seam = Math.Abs(data[0] - data[data.Length - 1]);
                Assert.LessOrEqual(seam, LargestStep(data) * 1.05f + 0.002f, name + ": estala na emenda");
            }
        }

        [Test]
        public void OMesmoPedidoDevolveSempreOMesmoSom()
        {
            float[] first = SoundSynth.Create(Sfx.EngineBlow);
            float[] second = SoundSynth.Create(Sfx.EngineBlow);
            Assert.AreEqual(first.Length, second.Length);
            for (int i = 0; i < first.Length; i++)
                if (first[i] != second[i]) Assert.Fail("O som mudou na amostra " + i);

            float rpmA, rpmB;
            float[] engineA = SoundSynth.CreateEngineLoop(4, 3500f, true, out rpmA);
            float[] engineB = SoundSynth.CreateEngineLoop(4, 3500f, true, out rpmB);
            Assert.AreEqual(rpmA, rpmB);
            Assert.AreEqual(engineA.Length, engineB.Length);
            for (int i = 0; i < engineA.Length; i++)
                if (engineA[i] != engineB[i]) Assert.Fail("O motor mudou na amostra " + i);
        }

        [Test]
        public void LacoDeMotorFechaEmCiclosInteirosEEmendaSemEstalo()
        {
            int[] cylinders = { 3, 4, 6, 8 };
            float[] rpms = { EngineSoundModel.LowRpm, EngineSoundModel.MidRpm, EngineSoundModel.HighRpm };
            foreach (int count in cylinders)
            {
                foreach (float rpm in rpms)
                {
                    for (int load = 0; load < 2; load++)
                    {
                        string name = count + " cil. a " + rpm + " rpm" + (load == 1 ? " (pé embaixo)" : " (pé fora)");
                        float actual;
                        float[] data = SoundSynth.CreateEngineLoop(count, rpm, load == 1, out actual);
                        AssertFinite(data, name);

                        // A rotação exata do laço fica a menos de 0,5% da pedida...
                        Assert.AreEqual(rpm, actual, rpm * 0.005f, name);
                        // ...e o laço dura um número inteiro de ciclos do motor (duas voltas cada).
                        double cycles = (double)data.Length / SoundSynth.SampleRate / (120.0 / actual);
                        Assert.AreEqual(Math.Round(cycles), cycles, 1e-3, name + ": ciclo quebrado");
                        Assert.GreaterOrEqual(cycles, 4.0, name);

                        Assert.LessOrEqual(Peak(data), 0.9f, name + ": estoura o volume");
                        Assert.GreaterOrEqual(Rms(data), 0.08f, name + ": quase mudo");
                        Assert.LessOrEqual(Math.Abs(Mean(data)), 0.01f, name + ": tem componente contínua");
                        float seam = Math.Abs(data[0] - data[data.Length - 1]);
                        Assert.LessOrEqual(seam, LargestStep(data) * 1.05f + 0.002f, name + ": estala na emenda");
                    }
                }
            }
        }

        [Test]
        public void PeEmbaixoTemMaisAgudoQuePeFora()
        {
            // Energia das diferenças entre amostras = quanto agudo o som tem.
            float unused;
            float[] loaded = SoundSynth.CreateEngineLoop(4, 3500f, true, out unused);
            float[] coasting = SoundSynth.CreateEngineLoop(4, 3500f, false, out unused);
            Assert.Greater(Brightness(loaded), Brightness(coasting) * 2f);
        }

        [Test]
        public void NenhumSomEhSoSubgraveENenhumMotorEhSoChiado()
        {
            // "Brilho" = energia das diferenças entre amostras ÷ energia do som. Um seno puro de
            // 200 Hz dá ~0,03 e um de 4 kHz dá ~0,56. Som abaixo de ~200 Hz some em alto-falante de
            // celular; motor acima de ~4 kHz vira chiado.
            foreach (Sfx id in Enum.GetValues(typeof(Sfx)))
                Assert.GreaterOrEqual(Brightness(SoundSynth.Create(id)), 0.028f, id + ": grave demais para alto-falante pequeno");
            foreach (SoundLoop id in Enum.GetValues(typeof(SoundLoop)))
                Assert.GreaterOrEqual(Brightness(SoundSynth.Create(id)), 0.028f, id + ": grave demais para alto-falante pequeno");

            int[] cylinders = { 3, 4, 6, 8 };
            float[] rpms = { EngineSoundModel.LowRpm, EngineSoundModel.MidRpm, EngineSoundModel.HighRpm };
            foreach (int count in cylinders)
            {
                foreach (float rpm in rpms)
                {
                    float unused;
                    float loaded = Brightness(SoundSynth.CreateEngineLoop(count, rpm, true, out unused));
                    Assert.That(loaded, Is.InRange(0.028f, 0.5f), count + " cil. a " + rpm + " rpm, pé embaixo");
                }
            }
        }

        private static float Brightness(float[] data)
        {
            double sum = 0.0;
            for (int i = 1; i < data.Length; i++)
            {
                double step = data[i] - data[i - 1];
                sum += step * step;
            }

            return (float)Math.Sqrt(sum / data.Length) / Rms(data);
        }

        [Test]
        public void FaixasDoMotorTrocamComPotenciaConstante()
        {
            for (float rpm = 700f; rpm <= 9500f; rpm += 50f)
            {
                EngineMix mix = EngineSoundModel.Evaluate(rpm, 900f, 9000f, 1f, false, false, false, 0f, false);
                float power = mix.lowVolume * mix.lowVolume + mix.midVolume * mix.midVolume + mix.highVolume * mix.highVolume;
                Assert.AreEqual(1f, power, 0.001f, "a " + rpm + " rpm");

                // Nenhuma faixa audível toca fora do que o Unity aceita de afinação (até 3x).
                if (mix.lowVolume > 0.05f) Assert.That(mix.lowPitch, Is.InRange(0.3f, 2.4f), "grave a " + rpm + " rpm");
                if (mix.midVolume > 0.05f) Assert.That(mix.midPitch, Is.InRange(0.4f, 2.1f), "médio a " + rpm + " rpm");
                if (mix.highVolume > 0.05f) Assert.That(mix.highPitch, Is.InRange(0.45f, 1.5f), "agudo a " + rpm + " rpm");
            }
        }

        [Test]
        public void AfinacaoAcompanhaOGiro()
        {
            EngineMix atBand = EngineSoundModel.Evaluate(EngineSoundModel.MidRpm, 900f, 7000f, 1f, false, false, false, 0f, false);
            Assert.AreEqual(1f, atBand.midPitch, 0.0001f);
            Assert.AreEqual(1f, atBand.midVolume, 0.0001f);

            EngineMix higher = EngineSoundModel.Evaluate(EngineSoundModel.MidRpm * 1.2f, 900f, 7000f, 1f, false, false, false, 0f, false);
            Assert.AreEqual(1.2f, higher.midPitch, 0.0001f);
        }

        [Test]
        public void MaisPeEMaisGiroDaoMaisVolume()
        {
            EngineMix idle = EngineSoundModel.Evaluate(900f, 900f, 7000f, 0f, false, false, false, 0f, false);
            EngineMix cruising = EngineSoundModel.Evaluate(4000f, 900f, 7000f, 0f, false, false, false, 0f, false);
            EngineMix flatOut = EngineSoundModel.Evaluate(4000f, 900f, 7000f, 1f, false, false, false, 0f, false);
            Assert.Greater(idle.volume, 0.1f, "marcha lenta tem de ser ouvida");
            Assert.Greater(cruising.volume, idle.volume);
            Assert.Greater(flatOut.volume, cruising.volume);
            Assert.LessOrEqual(flatOut.volume, 1f);
            Assert.Greater(flatOut.load01, cruising.load01);
        }

        [Test]
        public void CorteETwoStepEstouramEMotorQuebradoCala()
        {
            EngineMix normal = EngineSoundModel.Evaluate(6800f, 900f, 7000f, 1f, false, false, false, 0f, false);
            EngineMix limiter = EngineSoundModel.Evaluate(7000f, 900f, 7000f, 1f, true, false, false, 0f, false);
            EngineMix twoStep = EngineSoundModel.Evaluate(4500f, 900f, 7000f, 1f, false, true, false, 0f, false);
            Assert.AreEqual(0f, normal.popsVolume);
            Assert.Greater(limiter.popsVolume, 0f);
            Assert.Greater(twoStep.popsVolume, limiter.popsVolume);

            EngineMix broken = EngineSoundModel.Evaluate(6000f, 900f, 7000f, 1f, true, true, true, 1.5f, true);
            Assert.AreEqual(0f, broken.volume);
            Assert.AreEqual(0f, broken.popsVolume);
            Assert.AreEqual(0f, broken.turboVolume);
            Assert.AreEqual(0f, broken.lowVolume + broken.midVolume + broken.highVolume);
        }

        [Test]
        public void TurboSoApitaComPressao()
        {
            EngineMix aspirated = EngineSoundModel.Evaluate(5000f, 900f, 7000f, 1f, false, false, false, 1.2f, false);
            EngineMix offBoost = EngineSoundModel.Evaluate(5000f, 900f, 7000f, 1f, false, false, true, 0f, false);
            EngineMix lowBoost = EngineSoundModel.Evaluate(5000f, 900f, 7000f, 1f, false, false, true, 0.5f, false);
            EngineMix highBoost = EngineSoundModel.Evaluate(5000f, 900f, 7000f, 1f, false, false, true, 1.8f, false);
            Assert.AreEqual(0f, aspirated.turboVolume);
            Assert.AreEqual(0f, offBoost.turboVolume);
            Assert.Greater(lowBoost.turboVolume, 0f);
            Assert.Greater(highBoost.turboVolume, lowBoost.turboVolume);
            Assert.Greater(highBoost.turboPitch, lowBoost.turboPitch);
            Assert.LessOrEqual(highBoost.turboVolume, 1f);
        }

        [Test]
        public void PneuVentoEDistancia()
        {
            Assert.AreEqual(0f, EngineSoundModel.TireVolume(0f));
            Assert.AreEqual(0f, EngineSoundModel.TireVolume(0.03f));
            Assert.Greater(EngineSoundModel.TireVolume(0.5f), EngineSoundModel.TireVolume(0.1f));
            Assert.AreEqual(1f, EngineSoundModel.TireVolume(2f), 0.0001f);

            Assert.AreEqual(0f, EngineSoundModel.WindVolume(0f));
            Assert.AreEqual(0f, EngineSoundModel.WindVolume(5f));
            Assert.Greater(EngineSoundModel.WindVolume(60f), EngineSoundModel.WindVolume(30f));
            Assert.AreEqual(1f, EngineSoundModel.WindVolume(200f), 0.0001f);

            Assert.AreEqual(1f, EngineSoundModel.DistanceGain(0f), 0.0001f);
            Assert.AreEqual(EngineSoundModel.DistanceGain(-40f), EngineSoundModel.DistanceGain(40f), 0.0001f);
            Assert.Less(EngineSoundModel.DistanceGain(100f), 0.3f);
        }
    }
}
