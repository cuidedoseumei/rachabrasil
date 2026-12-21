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
        public void PurgaUmaVezSoRolandoParaALinhaOuNoPreEstagio()
        {
            Assert.IsFalse(NitroSoundModel.PurgeDue(false, LaneStage.RollingToLine, 5f, false), "Sem kit não purga");
            Assert.IsFalse(NitroSoundModel.PurgeDue(true, LaneStage.Burnout, 5f, false), "No burnout ainda não");
            Assert.IsFalse(NitroSoundModel.PurgeDue(true, LaneStage.RollingToLine, 0.1f, false), "Acabou de sair do burnout");
            Assert.IsTrue(NitroSoundModel.PurgeDue(true, LaneStage.RollingToLine, NitroSoundModel.PurgeDelaySec, false));
            Assert.IsTrue(NitroSoundModel.PurgeDue(true, LaneStage.PreStaged, 0f, false), "Alinhou rápido: purga no pré-estágio");
            Assert.IsFalse(NitroSoundModel.PurgeDue(true, LaneStage.PreStaged, 0f, true), "Já purgou");
            Assert.IsFalse(NitroSoundModel.PurgeDue(true, LaneStage.Running, 3f, false), "Correndo não purga");
        }
    }
}
