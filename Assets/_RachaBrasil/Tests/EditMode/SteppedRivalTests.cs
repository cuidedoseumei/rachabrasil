using System.Text;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// A montagem do adversário aos pedaços (para a tela não travar) dá exatamente o mesmo carro e o mesmo
    /// adversário da conta feita de uma vez.
    /// </summary>
    public class SteppedRivalTests
    {
        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        /// <summary>Peças e acerto do carro, para comparar dois carros campo a campo.</summary>
        private static string Describe(CarBuild build)
        {
            var text = new StringBuilder();
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                PartData part = build.GetPart((PartSlot)i);
                text.Append(part != null ? part.id : "-").Append(',');
            }

            TuneSetup tune = build.tune;
            text.Append(tune.boostBar).Append('|').Append(tune.launchBoostBar).Append('|').Append(tune.launchBoostRampSec)
                .Append('|').Append(tune.twoStepRpm).Append('|').Append(tune.clutchBasePct).Append('|')
                .Append(tune.clutchCounterweightG).Append('|').Append(tune.ignitionTimingDeg).Append('|')
                .Append(tune.revLimitRpm).Append('|').Append(tune.damperFront).Append('|').Append(tune.damperRear)
                .Append('|').Append(tune.nitroShotPct).Append('|').Append(tune.nitroDelaySec).Append('|').Append(build.paintId);
            return text.ToString();
        }

        [Test]
        public void SteppedPreset_IsTheSameCarAsTheOneBuiltAtOnce()
        {
            foreach (string carId in new[] { "golzera_quadrado_ap", "lancerao_evo" })
            foreach (CarPrep prep in new[] { CarPrep.Mexido, CarPrep.TurboDeRua, CarPrep.Bolido })
            {
                CarData car = Db.GetCar(carId);
                CarBuild atOnce = BuildPresets.Create(Db, car, prep, EventClass.Livre, TestGarage.Velopark, RaceDistance.M402);

                PresetJob job = BuildPresets.StartCreate(Db, car, prep, EventClass.Livre, TestGarage.Velopark, RaceDistance.M402);
                float last = 0f;
                int steps = 0;
                while (job.Step())
                {
                    Assert.GreaterOrEqual(job.Progress, last, carId + " " + prep + ": o progresso não volta");
                    Assert.Less(job.Progress, 1f);
                    last = job.Progress;
                    Assert.Less(++steps, 100000);
                }

                Assert.IsTrue(job.Done);
                Assert.AreEqual(1f, job.Progress);
                Assert.IsFalse(job.Step(), "depois de pronto não há mais o que fazer");
                Assert.AreEqual(Describe(atOnce), Describe(job.Build), carId + " " + prep);
            }
        }

        [TearDown]
        public void BackToNormal()
        {
            RivalGarage.Enabled = true;
        }

        [Test]
        public void SteppedSearch_FindsTheSameRivalAsMatch()
        {
            // Sem a garagem dos adversários: o caminho que monta e acerta o carro na hora, aos pedaços.
            RivalGarage.Enabled = false;
            var career = new CareerManager(Db, CareerManager.CreateNewProfile("Teste"));
            CarData car = Db.GetCar("golzera_quadrado_ap");
            foreach (int level in new[] { 1, 3 })
            {
                CareerEvent careerEvent = career.GetStage(level, 2);
                TrackData track = Db.GetTrack(careerEvent.trackId);
                CarBuild player = BuildPresets.Create(Db, car, level == 1 ? CarPrep.Original : CarPrep.TurboDeRua, EventClass.Livre,
                    track, careerEvent.distance);
                RaceCategory category = CareerManager.ResolveCategory(careerEvent, player);

                RivalMatcher.ClearCache();
                RivalSearch search = RivalMatcher.StartMatch(Db, careerEvent, player, category, 1);
                int steps = 0;
                while (search.Step()) Assert.Less(++steps, 100000);
                Assert.IsTrue(search.Done);
                Assert.Greater(steps, 1, "a procura com tudo por calcular tem de vir em mais de um pedaço");

                RivalMatcher.ClearCache();
                CareerRival atOnce = RivalMatcher.Match(Db, careerEvent, player, category, 1);
                Assert.IsNotNull(atOnce);
                Assert.IsNotNull(search.Rival);
                Assert.AreEqual(atOnce.name, search.Rival.name);
                Assert.AreEqual(atOnce.prep, search.Rival.prep);
                Assert.AreEqual(atOnce.worn, search.Rival.worn);
                Assert.AreEqual(atOnce.predictedTime, search.Rival.predictedTime);
                Assert.AreEqual(atOnce.stageTime, search.Rival.stageTime);
                Assert.AreEqual(Describe(atOnce.build), Describe(search.Rival.build));

                // Com tudo já guardado, a conta de uma vez continua valendo (nada de pedaço pela metade ficou no caminho).
                CareerRival again = RivalMatcher.Match(Db, careerEvent, player, category, 1);
                Assert.AreEqual(atOnce.name, again.name);
            }

            RivalMatcher.ClearCache();
        }

        [Test]
        public void SteppedSearch_WithTheCarsCeiling_FindsTheSameRivalAsMatch()
        {
            // Chevettão na última da Lenda: o ritmo da tração passa do que ele faz, o teto do carro entra na conta.
            var career = new CareerManager(Db, CareerManager.CreateNewProfile("Teste"));
            CarData car = Db.GetCar("chevettao_tubarao");
            CareerEvent careerEvent = career.GetStage(CareerEvents.MaxLevel, CareerEvents.StagesPerLevel);
            TrackData track = Db.GetTrack(careerEvent.trackId);
            CarBuild player = CarBuild.CreateStock(car, Db);
            RaceCategory category = CareerManager.ResolveCategory(careerEvent, player);

            RivalMatcher.ClearCache();
            RivalSearch search = RivalMatcher.StartMatch(Db, careerEvent, player, category, 0);
            int steps = 0;
            while (search.Step()) Assert.Less(++steps, 100000);
            Assert.IsNotNull(search.Rival);
            Assert.IsTrue(search.Rival.playerBelowPace);
            float ceiling = RivalMatcher.CarCeilingTime(Db, car, track, careerEvent.distance);
            Assert.Greater(ceiling, 0f);
            Assert.GreaterOrEqual(search.Rival.stageTime, ceiling * (1f + RivalMatcher.CeilingMargin) - 0.001f);

            RivalMatcher.ClearCache();
            CareerRival atOnce = RivalMatcher.Match(Db, careerEvent, player, category, 0);
            Assert.AreEqual(atOnce.name, search.Rival.name);
            Assert.AreEqual(atOnce.stageTime, search.Rival.stageTime);
            Assert.AreEqual(atOnce.predictedTime, search.Rival.predictedTime);
            RivalMatcher.ClearCache();
        }

        [Test]
        public void CareerSearch_LeavesTheRivalReadyForTheRace()
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            var career = new CareerManager(Db, profile);
            CareerEvent careerEvent = career.GetStage(1, 1);
            CarBuild player = CarBuild.CreateStock(Db.GetCar("golzera_quadrado_ap"), Db);

            RivalSearch search = career.StartRivalSearch(careerEvent, player);
            Assert.IsNotNull(search);
            search.RunToEnd();
            Assert.IsNotNull(search.Rival);
            Assert.AreSame(search.Rival, career.GetRival(careerEvent, player), "a inscrição usa o adversário já achado");

            RivalSearch ready = career.StartRivalSearch(careerEvent, player);
            Assert.IsTrue(ready.Done, "já guardado: não há o que procurar");
            Assert.AreSame(search.Rival, ready.Rival);
            Assert.IsNull(career.StartRivalSearch(careerEvent, null));
        }
    }
}
