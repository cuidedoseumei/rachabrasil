using System.Collections.Generic;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// A garagem dos adversários: os carros prontos de cada pista da carreira, de onde a procura do adversário
    /// tira o carro sem montar nem acertar nada na hora. A tabela é gerada por <c>Tools/RivalGarage</c>.
    /// </summary>
    public class RivalGarageTests
    {
        private const string HowToRegenerate =
            "Gere a garagem dos adversários de novo (na raiz): dotnet run -c Release --project Tools/RivalGarage";

        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        [TearDown]
        public void BackToNormal()
        {
            RivalGarage.Enabled = true;
            RivalMatcher.ClearCache();
        }

        private static readonly EventClass[] OfficialClasses =
            { EventClass.Aspirado, EventClass.TurboC, EventClass.TurboB, EventClass.TurboA };

        [Test]
        public void TheGarage_HasEveryTrackOfTheCareer()
        {
            var seen = new HashSet<string>();
            foreach (CareerEvent careerEvent in CareerEvents.Create(Db))
            {
                TrackData track = Db.GetTrack(careerEvent.trackId);
                string label = track.id + " " + careerEvent.distance;
                var classes = new List<EventClass> { EventClass.Livre };
                if (!careerEvent.street) classes.AddRange(OfficialClasses);
                foreach (EventClass eventClass in classes)
                {
                    if (!seen.Add(label + eventClass)) continue;
                    List<RivalGarage.Entry> entries;
                    Assert.IsTrue(RivalGarage.TryGetEntries(Db, eventClass, track, careerEvent.distance, out entries),
                        label + " " + eventClass + ": sem carros prontos. " + HowToRegenerate);
                    Assert.Greater(entries.Count, 10, label + " " + eventClass);
                }

                if (!seen.Add(label)) continue;
                foreach (CarData car in Db.AvailableCars)
                {
                    CarBuild ceiling;
                    Assert.IsTrue(RivalGarage.TryGetCeiling(Db, car, track, careerEvent.distance, out ceiling),
                        label + ": sem o carro do teto do " + car.id + ". " + HowToRegenerate);
                    List<CarData> middle;
                    Assert.IsTrue(RivalGarage.TryGetPaceCars(Db, car.Drivetrain, track, careerEvent.distance, false, out middle), label);
                    Assert.IsTrue(RivalGarage.TryGetPaceCars(Db, car.Drivetrain, track, careerEvent.distance, true, out middle), label);
                }
            }
        }

        [Test]
        public void TheReadyCars_StillRebuild_AndRunCloseToTheStoredTime()
        {
            // Um carro a cada sete: a puxada de agora contra o tempo guardado. A tabela aguenta a física mudar um
            // pouco (o tempo que vale é o da puxada conferida na procura); mudou muito, é hora de gerar de novo.
            int seen = 0, broken = 0, unfit = 0, far = 0;
            for (int s = 0; s < RivalGarage.SectionCount; s++)
            {
                string[] key = RivalGarage.SectionKey(s).Split('|');
                TrackData track = Db.GetTrack(key[0]);
                var distance = (RaceDistance)int.Parse(key[1]);
                var eventClass = (EventClass)int.Parse(key[2]);
                Assert.IsNotNull(track, RivalGarage.SectionKey(s));
                List<RivalGarage.Entry> entries;
                Assert.IsTrue(RivalGarage.TryGetEntries(Db, eventClass, track, distance, out entries));
                for (int i = s % 7; i < entries.Count; i += 7)
                {
                    seen++;
                    CarBuild build = RivalGarage.Build(Db, entries[i]);
                    float time;
                    if (build == null) broken++;
                    else if (!RivalMatcher.Qualifies(build, eventClass, track, distance, out time)) unfit++;
                    else if (System.Math.Abs(time - entries[i].time) > entries[i].time * 0.03f) far++;
                }
            }

            Assert.Greater(seen, 500, "A garagem dos adversários está vazia. " + HowToRegenerate);
            TestContext.WriteLine(seen + " carros conferidos: " + broken + " não remontam, " + unfit + " não servem mais, " + far +
                                  " a mais de 3% do tempo guardado");
            Assert.LessOrEqual(broken + unfit, seen / 20, "Carros prontos que não remontam ou não servem mais. " + HowToRegenerate);
            Assert.LessOrEqual(far, seen / 10, "A física mudou e os tempos guardados ficaram longe. " + HowToRegenerate);
        }

        [Test]
        public void TheCareerRival_ComesFromTheGarage_AndNoCarIsBuiltOnTheSpot()
        {
            var career = new CareerManager(Db, CareerManager.CreateNewProfile("Teste"));
            int builtBefore = RivalMatcher.PresetsBuiltOnTheSpot;
            foreach (string carId in new[] { "kadettao_gsi", "chevettao_tubarao", "lancerao_evo" })
            foreach (int level in new[] { 2, 4, 5, 6 })
            foreach (int stage in new[] { 2, 6, 8 })
            {
                CareerEvent careerEvent = career.GetStage(level, stage);
                TrackData track = Db.GetTrack(careerEvent.trackId);
                // O carro do jogador: a preparação do nível, e uma abaixo (aí o adversário vem no ritmo da etapa).
                CarPrep prep = level == 2 ? CarPrep.Mexido : level == 4 ? CarPrep.TurboForte : level == 5 ? CarPrep.TurboDePista : CarPrep.Bolido;
                if (stage == 6) prep = prep - 1;
                CarBuild player = CarBuild.CreateStock(Db.GetCar(carId), Db);
                BuildPresets.Apply(Db, player, prep);
                RaceCategory category = CareerManager.ResolveCategory(careerEvent, player);
                string label = carId + " " + prep + " em " + careerEvent.id;

                RivalMatcher.ClearCache();
                CareerRival rival = RivalMatcher.Match(Db, careerEvent, player, category, stage);
                Assert.IsNotNull(rival, label);
                Assert.AreEqual(player.car.Drivetrain, rival.car.Drivetrain, label);
                if (category != RaceCategory.Livre) Assert.AreEqual(category, CategoryRules.Classify(rival.build), label);
                // O tempo dele é o da puxada conferida agora, não o da tabela.
                Assert.AreEqual(RivalMatcher.PredictTime(rival.build, track, careerEvent.distance), rival.predictedTime, 0.0005f, label);
                Assert.Greater(rival.predictedTime, 0f, label);
            }

            Assert.AreEqual(builtBefore, RivalMatcher.PresetsBuiltOnTheSpot,
                "com a garagem dos adversários a procura não monta nem acerta carro nenhum");
        }

        [Test]
        public void SteppedSearch_WithTheGarage_FindsTheSameRivalAsMatch()
        {
            var career = new CareerManager(Db, CareerManager.CreateNewProfile("Teste"));
            CarData car = Db.GetCar("golzera_quadrado_ap");
            foreach (int level in new[] { 1, 3, 6 })
            {
                CareerEvent careerEvent = career.GetStage(level, 7);
                TrackData track = Db.GetTrack(careerEvent.trackId);
                CarBuild player = CarBuild.CreateStock(car, Db);
                BuildPresets.Apply(Db, player, level == 1 ? CarPrep.Original : level == 3 ? CarPrep.AspiradoForte : CarPrep.TurboDePista);
                RaceCategory category = CareerManager.ResolveCategory(careerEvent, player);

                RivalMatcher.ClearCache();
                RivalSearch search = RivalMatcher.StartMatch(Db, careerEvent, player, category, 2);
                int steps = 0;
                float last = 0f;
                while (search.Step())
                {
                    Assert.GreaterOrEqual(search.Progress, last, "o progresso não volta");
                    last = search.Progress;
                    Assert.Less(++steps, 100000);
                }

                Assert.IsTrue(search.Done);
                Assert.IsNotNull(search.Rival);

                RivalMatcher.ClearCache();
                CareerRival atOnce = RivalMatcher.Match(Db, careerEvent, player, category, 2);
                Assert.AreEqual(atOnce.name, search.Rival.name);
                Assert.AreEqual(atOnce.prep, search.Rival.prep);
                Assert.AreEqual(atOnce.worn, search.Rival.worn);
                Assert.AreEqual(atOnce.predictedTime, search.Rival.predictedTime);
                Assert.AreEqual(atOnce.stageTime, search.Rival.stageTime);
                Assert.AreEqual(atOnce.build.paintId, search.Rival.build.paintId);
            }
        }

        [Test]
        public void TheStagePaceAndTheCeiling_AreTheSameWithAndWithoutTheGarage()
        {
            // O ritmo sai dos carros do meio da tração e o teto, do carro pronto do modelo: os mesmos números da
            // conta completa (todos os carros na conta rápida; o carro do teto montado e acertado na hora).
            TrackData track = Db.GetTrack("interlagos");
            CarData car = Db.GetCar("chevettao_tubarao");
            foreach (RaceDistance distance in new[] { RaceDistance.M201, RaceDistance.M402 })
            {
                RivalMatcher.ClearCache();
                float pace = RivalMatcher.StageTime(Db, DrivetrainType.FWD, track, distance, 0.5f);
                float ceiling = RivalMatcher.CarCeilingTime(Db, car, track, distance);

                RivalGarage.Enabled = false;
                RivalMatcher.ClearCache();
                float fullPace = RivalMatcher.StageTime(Db, DrivetrainType.FWD, track, distance, 0.5f);
                float builtCeiling = RivalMatcher.CarCeilingTime(Db, car, track, distance);
                RivalGarage.Enabled = true;

                Assert.Greater(pace, 0f);
                Assert.AreEqual(fullPace, pace, fullPace * 0.01f, "ritmo da etapa em " + distance + ". " + HowToRegenerate);
                Assert.Greater(ceiling, 0f);
                Assert.AreEqual(builtCeiling, ceiling, builtCeiling * 0.02f, "teto do carro em " + distance + ". " + HowToRegenerate);
            }
        }

        [Test]
        public void WithoutTheGarage_TheSearchBuildsTheCarOnTheSpot()
        {
            RivalGarage.Enabled = false;
            var career = new CareerManager(Db, CareerManager.CreateNewProfile("Teste"));
            CareerEvent careerEvent = career.GetStage(1, 2);
            CarBuild player = CarBuild.CreateStock(Db.GetCar("golzera_quadrado_ap"), Db);
            int builtBefore = RivalMatcher.PresetsBuiltOnTheSpot;

            RivalMatcher.ClearCache();
            CareerRival rival = RivalMatcher.Match(Db, careerEvent, player, RaceCategory.Livre, 0);
            Assert.IsNotNull(rival);
            Assert.Greater(RivalMatcher.PresetsBuiltOnTheSpot, builtBefore, "sem a garagem, o carro é montado e acertado na hora");
            Assert.Greater(rival.predictedTime, rival.playerTime, "o seu carro anda mais na primeira etapa de rua");
        }

        [Test]
        public void AReadyCarInText_RebuildsTheSameCar()
        {
            TrackData track = Db.GetTrack("velopark");
            foreach (CarPrep prep in new[] { CarPrep.Mexido, CarPrep.TurboDeRua, CarPrep.Bolido })
            {
                CarData car = Db.GetCar("opalao_4100");
                PresetJob job = BuildPresets.StartCreate(Db, car, prep, EventClass.Livre, track, RaceDistance.M201, true);
                job.RunToEnd();
                var partIds = new List<string>();
                string text = RivalGarage.Encode(Db, job.Build, prep, EventClass.Livre, partIds);
                Assert.IsNotNull(text, prep.ToString());
                CarBuild again = RivalGarage.Decode(Db, car, prep, EventClass.Livre, text, partIds);
                Assert.IsNotNull(again, prep.ToString());
                for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                {
                    PartData before = job.Build.GetPart((PartSlot)i);
                    PartData after = again.GetPart((PartSlot)i);
                    Assert.AreEqual(before != null ? before.id : null, after != null ? after.id : null, prep + " " + (PartSlot)i);
                }

                Assert.AreEqual(job.Build.fuel, again.fuel);
                Assert.AreEqual(RivalMatcher.PredictTime(job.Build, track, RaceDistance.M201),
                    RivalMatcher.PredictTime(again, track, RaceDistance.M201), prep.ToString());
            }

            // Texto estragado ou de peça que não existe mais: nenhum carro, e a procura passa para o próximo.
            Assert.IsNull(RivalGarage.Decode(Db, Db.GetCar("opalao_4100"), CarPrep.Mexido, EventClass.Livre, "999999//"));
            Assert.IsNull(RivalGarage.Decode(Db, Db.GetCar("opalao_4100"), CarPrep.Mexido, EventClass.Livre, "lixo"));
        }
    }
}
