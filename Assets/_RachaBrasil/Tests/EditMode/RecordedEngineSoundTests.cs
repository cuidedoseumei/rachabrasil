using System;
using System.IO;
using NUnit.Framework;
using RachaBrasil.Audio;
using RachaBrasil.Data;
using RachaBrasil.Garage;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Laços de motor gerados para carros específicos: a escolha entre o som original e o
    /// esportivo, a leitura do WAV e os próprios arquivos que vão no jogo.
    /// </summary>
    public class RecordedEngineSoundTests
    {
        // Todo carro liberado tem os laços dele (ou os do carro de mesmo motor, ver LoopCarId).
        private static readonly string[] CarsWithLoops = StarterCatalog.CarsWithEngineSound;

        [Test]
        public void VirtusUsesTheLoopsOfTheUpWithTheSameEngine()
        {
            Assert.AreEqual("upzinho_tsi", RecordedEngineSound.LoopCarId("virtusao_tsi"));
            Assert.AreEqual("focao_glx", RecordedEngineSound.LoopCarId("focao_dois"));
            Assert.AreEqual("civiczao_si", RecordedEngineSound.LoopCarId("civiczao_si"));
            Assert.AreEqual(RecordedEngineSound.ResourcePath("upzinho_tsi", EngineSoundVariant.Original, 1, true),
                RecordedEngineSound.ResourcePath("virtusao_tsi", EngineSoundVariant.Original, 1, true));
        }

        // ------------------------------------------------------------------ variante

        [Test]
        public void StockCarUsesOriginalSound()
        {
            CarBuild build = CarBuild.CreateStock(TestGarage.Database.GetCar("fusqueta_1600"), TestGarage.Database);
            Assert.AreEqual(EngineSoundVariant.Original, RecordedEngineSound.VariantOf(build));
        }

        [Test]
        public void PreparedHeadSwitchesToSportSound()
        {
            CarBuild build = CarBuild.CreateStock(TestGarage.Database.GetCar("fusqueta_1600"), TestGarage.Database);
            Assert.IsTrue(TestGarage.InstallAll(build, "cabecote_comando_bravo"));
            Assert.AreEqual(EngineSoundVariant.Esportivo, RecordedEngineSound.VariantOf(build));
        }

        [Test]
        public void TiresAloneDoNotChangeTheSound()
        {
            CarBuild build = CarBuild.CreateStock(TestGarage.Database.GetCar("fusqueta_1600"), TestGarage.Database);
            Assert.IsTrue(TestGarage.InstallAll(build, "pneu_radial"));
            Assert.AreEqual(EngineSoundVariant.Original, RecordedEngineSound.VariantOf(build));
        }

        [Test]
        public void FactoryTurboIsStillOriginal()
        {
            foreach (CarData car in TestGarage.Database.cars)
            {
                CarBuild build = CarBuild.CreateStock(car, TestGarage.Database);
                Assert.AreEqual(EngineSoundVariant.Original, RecordedEngineSound.VariantOf(build), car.id);
            }
        }

        // ------------------------------------------------------------------ WAV

        private static byte[] Wav(short[] samples, int sampleRate, int channels = 1, int bits = 16, int format = 1)
        {
            using (var stream = new MemoryStream())
            using (var w = new BinaryWriter(stream))
            {
                int dataBytes = samples.Length * 2;
                w.Write(new[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
                w.Write(36 + dataBytes);
                w.Write(new[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E', (byte)'f', (byte)'m', (byte)'t', (byte)' ' });
                w.Write(16);
                w.Write((short)format);
                w.Write((short)channels);
                w.Write(sampleRate);
                w.Write(sampleRate * channels * bits / 8);
                w.Write((short)(channels * bits / 8));
                w.Write((short)bits);
                w.Write(new[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
                w.Write(dataBytes);
                foreach (short s in samples) w.Write(s);
                w.Flush();
                return stream.ToArray();
            }
        }

        [Test]
        public void ReadsMono16BitWav()
        {
            short[] samples = { 0, 16384, -16384, 32767, -32768 };
            float[] data;
            int rate;
            Assert.IsTrue(RecordedEngineSound.TryReadWav(Wav(samples, 44100), out data, out rate));
            Assert.AreEqual(44100, rate);
            Assert.AreEqual(samples.Length, data.Length);
            for (int i = 0; i < samples.Length; i++) Assert.AreEqual(samples[i] / 32768f, data[i], 1e-6f);
        }

        [Test]
        public void StereoWavBecomesMono()
        {
            short[] samples = { 1000, 3000, -2000, -4000 };
            float[] data;
            int rate;
            Assert.IsTrue(RecordedEngineSound.TryReadWav(Wav(samples, 48000, 2), out data, out rate));
            Assert.AreEqual(2, data.Length);
            Assert.AreEqual(2000 / 32768f, data[0], 1e-6f);
            Assert.AreEqual(-3000 / 32768f, data[1], 1e-6f);
        }

        [Test]
        public void RejectsWhatItCannotRead()
        {
            float[] data;
            int rate;
            Assert.IsFalse(RecordedEngineSound.TryReadWav(null, out data, out rate));
            Assert.IsFalse(RecordedEngineSound.TryReadWav(new byte[100], out data, out rate));
            Assert.IsFalse(RecordedEngineSound.TryReadWav(Wav(new short[8], 44100, 1, 16, 3), out data, out rate));
        }

        [Test]
        public void LoopRpmComesFromWholeEngineCycles()
        {
            // 12 ciclos a 1000 rpm = 1,44 s
            int n = (int)Math.Round(12 * 0.12 * 44100);
            Assert.AreEqual(1000f, RecordedEngineSound.LoopRpm(n, 44100, 1010f), 0.5f);
        }

        // ------------------------------------------------------------------ arquivos do jogo

        private static string ResourcesDir()
        {
            string dir = Directory.GetCurrentDirectory();
            while (dir != null)
            {
                string candidate = Path.Combine(dir, "Assets", "_RachaBrasil", "Resources");
                if (Directory.Exists(candidate)) return candidate;
                dir = Path.GetDirectoryName(dir);
            }

            dir = TestContext.CurrentContext.TestDirectory;
            while (dir != null)
            {
                string candidate = Path.Combine(dir, "Assets", "_RachaBrasil", "Resources");
                if (Directory.Exists(candidate)) return candidate;
                dir = Path.GetDirectoryName(dir);
            }

            Assert.Fail("Pasta Resources do jogo não encontrada.");
            return null;
        }

        [Test]
        public void EveryLoopOfEveryVariantIsThereAndLoopsCleanly()
        {
            string resources = ResourcesDir();
            foreach (string carId in CarsWithLoops)
            {
                Assert.IsNotNull(TestGarage.Database.GetCar(carId), "carro do catálogo: " + carId);
                foreach (EngineSoundVariant variant in Enum.GetValues(typeof(EngineSoundVariant)))
                {
                    for (int band = 0; band < 3; band++)
                    {
                        int length = -1;
                        foreach (bool load in new[] { true, false })
                        {
                            string path = Path.Combine(resources, RecordedEngineSound.ResourcePath(carId, variant, band, load) + ".bytes");
                            Assert.IsTrue(File.Exists(path), path);

                            float[] data;
                            int rate;
                            Assert.IsTrue(RecordedEngineSound.TryReadWav(File.ReadAllBytes(path), out data, out rate), path);
                            Assert.AreEqual(44100, rate, path);
                            Assert.That(data.Length / (float)rate, Is.InRange(0.5f, 1.5f), path);

                            float band0 = EngineSoundModel.BandRpm(band);
                            Assert.AreEqual(band0, RecordedEngineSound.LoopRpm(data.Length, rate, band0), band0 * 0.01f, path);

                            // pé embaixo e pé fora do mesmo tamanho: o jogo alinha os dois na passagem
                            if (length < 0) length = data.Length;
                            else Assert.AreEqual(length, data.Length, path);

                            float peak = 0f;
                            float largestStep = 0f;
                            double sum = 0.0;
                            for (int i = 0; i < data.Length; i++)
                            {
                                peak = Math.Max(peak, Math.Abs(data[i]));
                                sum += data[i] * data[i];
                                if (i > 0) largestStep = Math.Max(largestStep, Math.Abs(data[i] - data[i - 1]));
                            }

                            Assert.Less(peak, 1f, path);
                            Assert.Greater(Math.Sqrt(sum / data.Length), 0.05, path + " mudo");
                            // a emenda (fim -> começo) não pode saltar mais que o maior salto de dentro do laço
                            Assert.LessOrEqual(Math.Abs(data[0] - data[data.Length - 1]), largestStep + 1e-4f, path + " estala na emenda");
                        }
                    }
                }
            }
        }
    }
}
