using NUnit.Framework;
using RachaBrasil.Audio;
using RachaBrasil.Race;

namespace RachaBrasil.Tests
{
    public class NitroSoundModelTests
    {
        private static EngineMix Pull(float nitroCv, float naReferenceCv)
        {
            return EngineSoundModel.Evaluate(5000f, 900f, 6400f, 1f, false, false, false, 0f, false, nitroCv, naReferenceCv);
        }

        [Test]
        public void NitroFechadoNaoMudaOSomDoMotor()
        {
            EngineMix plain = EngineSoundModel.Evaluate(5000f, 900f, 6400f, 1f, false, false, false, 0f, false);
            EngineMix closed = Pull(0f, 96f);

            Assert.AreEqual(plain.volume, closed.volume, 1e-6f);
            Assert.AreEqual(plain.load01, closed.load01, 1e-6f);
            Assert.AreEqual(0f, closed.nitroVolume);
        }

        [Test]
        public void NitroAbertoDeixaOMotorMaisCheioESopra_MaisComDoseMaior()
        {
            EngineMix closed = Pull(0f, 96f);
            EngineMix small = Pull(75f, 142f);   // kit de 75 cv num V8
            EngineMix big = Pull(75f, 96f);      // o mesmo kit num AP 1.8: dose maior

            Assert.Greater(small.volume, closed.volume);
            Assert.Greater(big.volume, small.volume);
            Assert.Greater(small.nitroVolume, 0f);
            Assert.Greater(big.nitroVolume, small.nitroVolume);
            Assert.LessOrEqual(big.volume, closed.volume * NitroSoundModel.MaxEngineBoost + 1e-5f);
            Assert.LessOrEqual(Pull(999f, 96f).nitroVolume, 1f);
        }

        [Test]
        public void MotorQuebradoNaoTemNitro()
        {
            EngineMix broken = EngineSoundModel.Evaluate(5000f, 900f, 6400f, 1f, false, false, false, 0f, true, 150f, 96f);
            Assert.AreEqual(0f, broken.volume);
            Assert.AreEqual(0f, broken.nitroVolume);
        }

        [Test]
        public void PurgaUmaVezSoAoChegarAoAlinhamento()
        {
            Assert.IsFalse(NitroSoundModel.PurgeDue(false, LaneStage.PreStaged, false, false), "Sem kit não purga");
            Assert.IsFalse(NitroSoundModel.PurgeDue(true, LaneStage.Burnout, false, false), "No burnout ainda não");
            Assert.IsFalse(NitroSoundModel.PurgeDue(true, LaneStage.RollingToLine, false, false), "Rolando para a linha ainda não");
            Assert.IsTrue(NitroSoundModel.PurgeDue(true, LaneStage.PreStaged, false, false), "Chegou ao Pre-Stage: purga");
            Assert.IsTrue(NitroSoundModel.PurgeDue(true, LaneStage.Staged, false, false), "Foi direto ao Stage: purga ali");
            Assert.IsFalse(NitroSoundModel.PurgeDue(true, LaneStage.Staged, false, true), "Já purgou");
            Assert.IsFalse(NitroSoundModel.PurgeDue(true, LaneStage.Staged, true, false), "Já largou");
            Assert.IsFalse(NitroSoundModel.PurgeDue(true, LaneStage.Running, true, false), "Correndo não purga");
        }

        [Test]
        public void PurgaDuraOTempoDaNuvemDesenhada()
        {
            float[] purge = SoundSynth.Create(Sfx.NitroPurge);
            float seconds = (float)purge.Length / SoundSynth.SampleRate;
            Assert.That(seconds, Is.InRange(NitroSoundModel.PurgeSec, NitroSoundModel.PurgeSec + 0.35f));
        }
    }
}
