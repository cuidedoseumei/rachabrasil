using NUnit.Framework;
using RachaBrasil.Audio;
using RachaBrasil.Race;

namespace RachaBrasil.Tests
{
    public class CrowdSoundModelTests
    {
        private static float Total(CrowdMix mix)
        {
            return mix.murmur + mix.cheer;
        }

        [Test]
        public void PlateiaVaiSeCalandoEnquantoOCarroAlinhaNoPinheirinho()
        {
            CrowdMix burnout = CrowdSoundModel.Target(LaneStage.Burnout, false, -1f, -1f);
            CrowdMix rolling = CrowdSoundModel.Target(LaneStage.RollingToLine, false, -1f, -1f);
            CrowdMix preStaged = CrowdSoundModel.Target(LaneStage.PreStaged, false, -1f, -1f);
            CrowdMix staged = CrowdSoundModel.Target(LaneStage.Staged, false, -1f, -1f);
            CrowdMix counting = CrowdSoundModel.Target(LaneStage.Staged, true, -1f, -1f);

            Assert.Greater(Total(burnout), Total(rolling));
            Assert.Greater(Total(rolling), Total(preStaged));
            Assert.Greater(Total(preStaged), Total(staged));
            Assert.Greater(Total(staged), Total(counting));
            Assert.Greater(burnout.cheer, 0f, "No burnout a plateia torce");
            Assert.AreEqual(0f, staged.cheer, "Alinhado ninguém grita");
            Assert.Less(Total(counting), 0.15f, "Nas amarelas fica quase em silêncio");
        }

        [Test]
        public void NoVerdeATorcidaExplodeEAcalmaDuranteAPuxada()
        {
            CrowdMix green = CrowdSoundModel.Target(LaneStage.Staged, false, 0f, -1f);
            CrowdMix later = CrowdSoundModel.Target(LaneStage.Running, false, CrowdSoundModel.CheerSettleSec + 1f, -1f);
            CrowdMix counting = CrowdSoundModel.Target(LaneStage.Staged, true, -1f, -1f);

            Assert.AreEqual(1f, green.cheer, 1e-4f, "O verde acende e a torcida grita, mesmo antes de o carro sair");
            Assert.Greater(green.cheer, later.cheer);
            Assert.Greater(Total(later), Total(counting));
            Assert.AreEqual(CrowdSoundModel.Running.cheer, later.cheer, 1e-4f);
        }

        [Test]
        public void NaChegadaATorcidaGritaDeNovoEDepoisAcalma()
        {
            CrowdMix running = CrowdSoundModel.Target(LaneStage.Running, false, 10f, -1f);
            CrowdMix arrived = CrowdSoundModel.Target(LaneStage.Done, false, 10f, 0f);
            CrowdMix result = CrowdSoundModel.Target(LaneStage.Done, false, 30f, CrowdSoundModel.FinishSettleSec + 5f);

            Assert.Greater(arrived.cheer, running.cheer);
            Assert.Less(result.cheer, running.cheer, "Com o resultado na tela a torcida não fica gritando");
            Assert.Greater(result.murmur, 0.3f, "Mas a plateia continua lá");
        }

        [Test]
        public void SobeRapidoEDesceDevagar()
        {
            CrowdMix loud = new CrowdMix(1f, 1f);
            CrowdMix quiet = new CrowdMix(0f, 0f);

            CrowdMix down = CrowdSoundModel.Approach(loud, quiet, 0.5f);
            CrowdMix up = CrowdSoundModel.Approach(quiet, loud, 0.2f);
            Assert.Greater(down.murmur, 0.5f, "Meio segundo não basta para a plateia se calar");
            Assert.AreEqual(0.5f, up.cheer, 1e-4f, "O grito do verde sobe de uma vez");

            CrowdMix settled = loud;
            for (int i = 0; i < 300; i++) settled = CrowdSoundModel.Approach(settled, quiet, 1f / 60f);
            Assert.AreEqual(0f, settled.murmur, 1e-4f, "Chega no alvo e não passa dele");
            Assert.AreEqual(0f, settled.cheer, 1e-4f);
        }
    }
}
