using System;
using NUnit.Framework;
using RachaBrasil.Audio;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.Tests
{
    public class TurboSoundModelTests
    {
        private const float Limit = 7000f;

        /// <summary>Turbina média (.50, 560 cv) num motor de 110 cv aspirado.</summary>
        private static TurboSoundModel Medium(bool valve = true)
        {
            return new TurboSoundModel(true, 560f, 110f, Limit, valve, valve);
        }

        /// <summary>Deixa o eixo assentar no ponto pedido e devolve o som.</summary>
        private static TurboMix Settle(TurboSoundModel turbo, float rpm, float boostBar, float throttle = 1f)
        {
            TurboMix mix = default(TurboMix);
            for (int i = 0; i < 300; i++) mix = turbo.Step(rpm, boostBar, throttle, 0.02f);
            return mix;
        }

        [Test]
        public void ComAMesmaPressaoOApitoSobeComOGiro()
        {
            // Mais giro = mais ar passando = a roda gira mais, mesmo sem mudar a pressão (a pressão
            // pesa mais que a vazão na rotação da roda: o tom sobe uns 6%, e o sopro bem mais).
            TurboSoundModel turbo = Medium();
            TurboMix low = Settle(turbo, 3500f, 1.2f);
            TurboMix high = Settle(turbo, 6800f, 1.2f);
            Assert.Greater(high.whistlePitch, low.whistlePitch * 1.04f);
            Assert.Greater(high.whooshVolume, low.whooshVolume);
        }

        [Test]
        public void MaisPressaoApitaMaisAltoEMaisAgudo()
        {
            TurboSoundModel turbo = Medium();
            TurboMix low = Settle(turbo, 6000f, 0.5f);
            TurboMix mid = Settle(turbo, 6000f, 1.2f);
            TurboMix high = Settle(turbo, 6000f, 2f);
            Assert.Greater(mid.whistleVolume, low.whistleVolume);
            Assert.Greater(high.whistleVolume, mid.whistleVolume);
            Assert.Greater(high.whistlePitch, mid.whistlePitch);
            Assert.Greater(mid.whistlePitch, low.whistlePitch);
            Assert.LessOrEqual(high.whistleVolume, 1f);
            Assert.LessOrEqual(high.whooshVolume, 1f);
        }

        [Test]
        public void TurbinaGrandeApitaMaisGrave()
        {
            var small = new TurboSoundModel(true, 300f, 110f, Limit, true, true);
            var big = new TurboSoundModel(true, 1500f, 110f, Limit, true, true);
            Assert.Greater(big.WheelDiameterMm, small.WheelDiameterMm * 2f);
            Assert.Less(Settle(big, 6500f, 1.5f).whistlePitch, Settle(small, 6500f, 1.5f).whistlePitch);
            Assert.Greater(Settle(big, 6500f, 1.5f).whooshVolume, Settle(small, 6500f, 1.5f).whooshVolume);
        }

        [Test]
        public void OApitoDaTurbinaFicaNaFaixaOuvidaNosVideos()
        {
            // Turbina de rua cheia: alguns kHz (os vídeos e as medições publicadas ficam entre ~2 e 8 kHz).
            TurboSoundModel turbo = Medium();
            Settle(turbo, 6500f, 1.5f);
            Assert.That(turbo.WhistleHzNow, Is.InRange(1500f, 8000f));
        }

        [Test]
        public void OEixoDesceDevagarQuandoTiraOPe()
        {
            TurboSoundModel turbo = Medium();
            TurboMix full = Settle(turbo, 6500f, 1.5f);
            TurboMix after = turbo.Step(6000f, 0f, 0f, 0.1f);
            Assert.Less(after.whistlePitch, full.whistlePitch);
            Assert.Greater(after.whistlePitch, full.whistlePitch * 0.75f, "a roda não para de uma vez");
        }

        [Test]
        public void SemValvulaAVoltaDoArFreiaARodaMaisRapido()
        {
            TurboSoundModel valve = Medium(true);
            TurboSoundModel none = Medium(false);
            Settle(valve, 6500f, 1.5f);
            Settle(none, 6500f, 1.5f);
            float valveHz = 0f, noneHz = 0f;
            for (int i = 0; i < 10; i++)
            {
                valve.Step(5000f, 0f, 0f, 0.02f);
                none.Step(5000f, 0f, 0f, 0.02f);
            }

            valveHz = valve.WhistleHzNow;
            noneHz = none.WhistleHzNow;
            Assert.Less(noneHz, valveHz);
        }

        [Test]
        public void ComValvulaFazBlowOffSemValvulaFazFlutter()
        {
            Assert.AreEqual(TurboLiftSound.BlowOff, Medium(true).LiftSound(1.2f));
            Assert.AreEqual(TurboLiftSound.Flutter, Medium(false).LiftSound(1.2f));
            Assert.AreEqual(TurboLiftSound.None, Medium(false).LiftSound(0.1f), "sem pressão não alivia nada");
            var aspirated = new TurboSoundModel(false, 300f, 110f, Limit, false, false);
            Assert.AreEqual(TurboLiftSound.None, aspirated.LiftSound(1.2f));
            TurboMix mix = Settle(aspirated, 6000f, 1.2f);
            Assert.AreEqual(0f, mix.whistleVolume);
            Assert.AreEqual(0f, mix.whooshVolume);
        }

        [Test]
        public void AValvulaVemDaFisicaDoCarro()
        {
            // Turbina de fábrica tem válvula; turbina montada sem blow-off não tem; com blow-off tem.
            VehicleSpec factory = CarPhysicsCalculator.BuildSpec(TestGarage.Build("lancerao_evo"), TestGarage.Velopark);
            Assert.IsTrue(factory.hasTurbo);
            Assert.IsTrue(TurboSoundModel.HasValve(factory));

            CarBuild bare = TestGarage.GolzeraTurbo(1.2f, true);
            VehicleSpec noValve = CarPhysicsCalculator.BuildSpec(bare, TestGarage.Velopark);
            Assert.IsTrue(noValve.hasTurbo);
            Assert.IsFalse(TurboSoundModel.HasValve(noValve));
            Assert.AreEqual(TurboLiftSound.Flutter, TurboSoundModel.For(noValve).LiftSound(1.2f));

            CarBuild withValve = TestGarage.GolzeraTurbo(1.2f, true);
            TestGarage.InstallAll(withValve, "blowoff_dupla");
            Assert.IsTrue(TurboSoundModel.HasValve(CarPhysicsCalculator.BuildSpec(withValve, TestGarage.Velopark)));
        }

        [Test]
        public void OFlutterAbafaOsLacosEnquantoToca()
        {
            TurboSoundModel turbo = Medium(false);
            TurboMix before = Settle(turbo, 6000f, 1.2f);
            turbo.Duck(0.5f);
            TurboMix ducked = turbo.Step(6000f, 1.2f, 1f, 0.02f);
            Assert.Less(ducked.whistleVolume, before.whistleVolume * 0.5f);
            TurboMix back = Settle(turbo, 6000f, 1.2f);
            Assert.AreEqual(before.whistleVolume, back.whistleVolume, 1e-4f);
        }

        [Test]
        public void TamanhoDoAlivioSegueAPressao()
        {
            Assert.AreEqual(0, TurboSoundModel.LiftSizeIndex(0.5f));
            Assert.AreEqual(1, TurboSoundModel.LiftSizeIndex(1.2f));
            Assert.AreEqual(2, TurboSoundModel.LiftSizeIndex(2.5f));
            Assert.Less(TurboSoundModel.FlutterSeconds(0), TurboSoundModel.FlutterSeconds(2));
        }

        [Test]
        public void BlowOffEFlutterDeCadaTamanhoSaoEfeitosValidos()
        {
            float lastBlowOff = 0f, lastFlutter = 0f;
            for (int size = 0; size < SoundSynth.TurboLiftSizes.Length; size++)
            {
                float size01 = SoundSynth.TurboLiftSizes[size];
                float[] blowOff = SoundSynth.CreateBlowOff(size01);
                float[] flutter = SoundSynth.CreateTurboFlutter(size01, 3200f);
                AssertShot(blowOff, "blow-off " + size, 0.9f);
                AssertShot(flutter, "flutter " + size, 1f);

                float blowOffSec = (float)blowOff.Length / SoundSynth.SampleRate;
                float flutterSec = (float)flutter.Length / SoundSynth.SampleRate;
                Assert.Greater(blowOffSec, lastBlowOff, "mais pressão, alívio mais longo");
                Assert.Greater(flutterSec, lastFlutter, "mais pressão, flutter mais longo");
                Assert.AreEqual(TurboSoundModel.FlutterSeconds(size) + 0.05f, flutterSec, 0.01f);
                lastBlowOff = blowOffSec;
                lastFlutter = flutterSec;
            }
        }

        [Test]
        public void OFlutterBatemEmGolpesDeArUnsOitoPorSegundo()
        {
            // Envelope em janelas de 10 ms: conta os golpes (subidas fortes) no primeiro meio segundo.
            float[] data = SoundSynth.CreateTurboFlutter(0.66f, 3200f);
            int window = SoundSynth.SampleRate / 100;
            int windows = SoundSynth.SampleRate / 2 / window;
            var envelope = new float[windows];
            for (int w = 0; w < windows; w++)
            {
                double sum = 0.0;
                for (int i = 0; i < window; i++) sum += data[w * window + i] * data[w * window + i];
                envelope[w] = (float)Math.Sqrt(sum / window);
            }

            float max = 0f;
            foreach (float value in envelope) max = Math.Max(max, value);
            int pulses = 0;
            bool high = false;
            foreach (float value in envelope)
            {
                if (!high && value > max * 0.6f)
                {
                    pulses++;
                    high = true;
                }
                else if (high && value < max * 0.3f) high = false;
            }

            Assert.That(pulses, Is.InRange(3, 6), "golpes no primeiro meio segundo");
        }

        [Test]
        public void LacosDaTurbinaEmendamETemOTomCerto()
        {
            float[] whistle = SoundSynth.Create(SoundLoop.TurboWhistle);
            // Cruzamentos de zero subindo ≈ frequência do apito.
            int crossings = 0;
            for (int i = 1; i < whistle.Length; i++)
                if (whistle[i - 1] < 0f && whistle[i] >= 0f) crossings++;
            float hz = crossings / ((float)whistle.Length / SoundSynth.SampleRate);
            Assert.AreEqual(SoundSynth.TurboWhistleBaseHz, hz, SoundSynth.TurboWhistleBaseHz * 0.08f);
            Assert.IsNotNull(SoundSynth.Create(SoundLoop.TurboWhoosh));
        }

        private static void AssertShot(float[] data, string name, float maxPeak)
        {
            float peak = 0f;
            double sum = 0.0;
            for (int i = 0; i < data.Length; i++)
            {
                Assert.IsFalse(float.IsNaN(data[i]) || float.IsInfinity(data[i]), name + ": amostra inválida");
                peak = Math.Max(peak, Math.Abs(data[i]));
                sum += data[i] * data[i];
            }

            float seconds = (float)data.Length / SoundSynth.SampleRate;
            Assert.That(seconds, Is.InRange(0.1f, 1.5f), name + ": duração");
            Assert.That(peak, Is.InRange(0.45f, maxPeak), name + ": pico");
            Assert.GreaterOrEqual(Math.Sqrt(sum / data.Length), 0.02, name + ": quase mudo");
            Assert.LessOrEqual(Math.Abs(data[0]), 0.01f, name + ": começa fora do zero");
            Assert.LessOrEqual(Math.Abs(data[data.Length - 1]), 0.01f, name + ": termina fora do zero");
        }
    }
}
