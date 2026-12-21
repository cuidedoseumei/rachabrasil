using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Race;
using RachaBrasil.Save;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Treino livre da carreira: puxada solo com o carro do jogador, na pista e na distância escolhidas,
    /// sem custo e sem gastar o carro.
    /// </summary>
    [TestFixture]
    public class CareerPracticeTests
    {
        private static TrackData Airport
        {
            get { return TestGarage.Track(SpecialEvents.HalfMileTrackId); }
        }

        private static float[] Conditions(CarBuild build)
        {
            var conditions = new float[GameEnumExtensions.PartSlotCount];
            for (int i = 0; i < conditions.Length; i++)
            {
                InstalledPart part = build.GetInstalled((PartSlot)i);
                conditions[i] = part != null ? part.condition : -1f;
            }

            return conditions;
        }

        /// <summary>Esquenta o pneu, alinha, solta no verde e troca na luz.</summary>
        private static void Drive(DragRaceSession session)
        {
            for (int i = 0; i < 120 * 240 && !session.IsFinished; i++)
            {
                RaceLane lane = session.Player;
                var cmd = new PlayerCommand();
                switch (lane.stage)
                {
                    case LaneStage.Burnout:
                        float target = (lane.spec.tireOptTempMin + lane.spec.tireOptTempMax) * 0.5f;
                        cmd.throttle = lane.tireTemp01 < target ? 1f : 0f;
                        cmd.advance = lane.tireTemp01 >= target;
                        break;
                    case LaneStage.PreStaged:
                        cmd.clutchHeld = true;
                        break;
                    case LaneStage.Staged:
                        bool go = session.Tree.IsGreen && session.Tree.TimeSinceGreen >= 0.2f;
                        cmd.clutchHeld = !go;
                        cmd.throttle = 0.6f;
                        break;
                    case LaneStage.Running:
                        cmd.shiftUp = lane.ShiftLight;
                        break;
                }

                session.Tick(cmd);
            }
        }

        [Test]
        public void Setup_IsSolo_OnTheChosenTrackAndDistance_WithoutWear()
        {
            CarBuild build = TestGarage.Build("chevettao_tubarao");
            RaceSetup setup = CareerPractice.CreateSetup(build, TestGarage.Velopark, RaceDistance.M402, "Zé", 7);

            string reason;
            Assert.IsTrue(setup.Validate(out reason), reason);
            Assert.IsTrue(setup.IsSolo, "Treino é sem adversário");
            Assert.AreEqual(TestGarage.Velopark.id, setup.track.id);
            Assert.AreEqual(RaceDistance.M402, setup.distance);
            Assert.IsFalse(setup.AppliesWear, "Treino não gasta o carro");
            Assert.AreEqual("Zé", setup.playerName);
            Assert.AreNotSame(build, setup.playerBuild, "Corre uma cópia do carro da garagem");
        }

        [Test]
        public void Distance_FallsBackToOneTheTrackHas()
        {
            Assert.IsFalse(TestGarage.Velopark.Supports(RaceDistance.M804));
            Assert.AreEqual(RaceDistance.M201, CareerPractice.FitDistance(TestGarage.Velopark, RaceDistance.M804));
            Assert.AreEqual(RaceDistance.M804, CareerPractice.FitDistance(Airport, RaceDistance.M804));

            RaceSetup setup = CareerPractice.CreateSetup(TestGarage.Build("chevettao_tubarao"), Airport, RaceDistance.M804, "Zé", 3);
            Assert.AreEqual(RaceDistance.M804, setup.distance, "A meia milha também dá para treinar");
        }

        [Test]
        public void AFullRun_LeavesTheGarageCarUntouched()
        {
            CarBuild build = TestGarage.Build("chevettao_tubarao");
            float[] before = Conditions(build);

            var session = new DragRaceSession(CareerPractice.CreateSetup(build, TestGarage.Velopark, RaceDistance.M402, "Zé", 5));
            Drive(session);

            Assert.IsTrue(session.IsFinished);
            Assert.IsTrue(session.Result.Player.finished, "O treino vai até a chegada");
            CollectionAssert.AreEqual(before, Conditions(build), "Nenhuma peça gastou");
        }

        [Test]
        public void CarWithoutOfficialCategory_PracticesOnTreatedTracks_ByTheOpenRules()
        {
            CarData awdCar = TestGarage.Database.cars.Find(c => c.Drivetrain == DrivetrainType.AWD);
            Assert.IsNotNull(awdCar, "Precisa de um carro 4x4 no catálogo");
            CarBuild build = CarBuild.CreateStock(awdCar, TestGarage.Database);
            Assert.IsTrue(TestGarage.Velopark.enforcesCategories);

            RaceSetup setup = CareerPractice.CreateSetup(build, TestGarage.Velopark, RaceDistance.M201, "Zé", 1);
            string reason;
            Assert.IsTrue(setup.openClass);
            Assert.IsTrue(setup.Validate(out reason), reason);
        }

        [Test]
        public void BrokenCar_CannotPractice()
        {
            CarBuild build = TestGarage.Build("chevettao_tubarao");
            build.GetInstalled(PartSlot.Pistoes).condition = 0f;

            Assert.IsTrue(build.HasBrokenPart);
            string reason;
            Assert.IsFalse(CareerPractice.CreateSetup(build, TestGarage.Velopark, RaceDistance.M201, "Zé", 1).Validate(out reason));
            StringAssert.Contains("quebrada", reason);
        }

        [Test]
        public void ChosenTrackAndDistance_SurviveTheSave()
        {
            var profile = new PlayerProfile { playerName = "Zé", money = 1000, practiceTrackId = Airport.id, practiceDistance = (int)RaceDistance.M804 };
            SavedCareer saved = SaveMapper.ToSaved(profile);
            PlayerProfile loaded = SaveMapper.ToProfile(SaveSystem.FromJson(SaveSystem.ToJson(new SaveData { career = saved })).career,
                TestGarage.Database);

            Assert.AreEqual(Airport.id, loaded.practiceTrackId);
            Assert.AreEqual((int)RaceDistance.M804, loaded.practiceDistance);
        }
    }
}
