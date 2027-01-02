using System.Collections.Generic;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;

namespace RachaBrasil.Tests
{
    /// <summary>Testes dos eventos especiais: a Meia Milha (804 m, por tração) e o Apocalipse na carreira.</summary>
    [TestFixture]
    public class SpecialEventsTests
    {
        private static TrackData Airport
        {
            get { return TestGarage.Track(SpecialEvents.HalfMileTrackId); }
        }

        private static HalfMileEvent Create(string carId = "opalao_4100", int seed = 5)
        {
            return SpecialEvents.CreateHalfMile(TestGarage.Database, TestGarage.Build(carId), "Você", Airport, CarPrep.Mexido, 0.6f, seed);
        }

        private static LaneResult Pass(float speedKmh, bool finished = true)
        {
            return new LaneResult { isPlayer = true, launched = true, finished = finished, elapsedTime = 20f, trapSpeedKmh = speedKmh };
        }

        [Test]
        public void HalfMile_IsOnlyOnTheLongTrack()
        {
            Assert.IsTrue(Airport.Supports(RaceDistance.M804));
            Assert.IsNull(SpecialEvents.HalfMileTrackBlock(Airport));
            Assert.IsFalse(TestGarage.Velopark.Supports(RaceDistance.M804));
            Assert.IsNotNull(SpecialEvents.HalfMileTrackBlock(TestGarage.Velopark));
            Assert.AreEqual(804.672f, RaceDistance.M804.Meters(), 0.001f);
            Assert.AreEqual("804 m", RaceDistance.M804.ToLabel());
        }

        [Test]
        public void DistanceButton_CyclesOnlyThroughWhatTheTrackOffers()
        {
            Assert.AreEqual(3, Airport.DistanceCount);
            Assert.AreEqual(RaceDistance.M402, Airport.NextDistance(RaceDistance.M201));
            Assert.AreEqual(RaceDistance.M804, Airport.NextDistance(RaceDistance.M402));
            Assert.AreEqual(RaceDistance.M201, Airport.NextDistance(RaceDistance.M804));

            TrackData velopark = TestGarage.Velopark;
            Assert.AreEqual(2, velopark.DistanceCount);
            Assert.AreEqual(RaceDistance.M201, velopark.NextDistance(RaceDistance.M402));
            Assert.AreEqual(RaceDistance.M201, velopark.NextDistance(RaceDistance.M804));
        }

        [Test]
        public void HalfMileRun_IsLongerAndFasterThanTheQuarter()
        {
            CarBuild build = TestGarage.Build("opalao_4100");
            RunResult quarter = TestGarage.Run(build, Airport, RaceDistance.M402);
            RunResult half = TestGarage.Run(build, Airport, RaceDistance.M804);
            Assert.IsTrue(half.finished);
            Assert.AreEqual(quarter.elapsedTime, half.state.time402, 0.02f);
            Assert.Greater(half.elapsedTime, quarter.elapsedTime);
            Assert.GreaterOrEqual(half.trapSpeedKmh, quarter.trapSpeedKmh - 0.5f);
        }

        [Test]
        public void EveryAvailableCar_FinishesTheHalfMile()
        {
            foreach (CarData car in TestGarage.Database.AvailableCars)
            {
                RunResult run = TestGarage.Run(CarBuild.CreateStock(car, TestGarage.Database), Airport, RaceDistance.M804);
                Assert.IsTrue(run.finished, car.displayName + " não completou os 804 m");
            }
        }

        [Test]
        public void Field_HasSixPerDrivetrainCountingThePlayer()
        {
            HalfMileEvent halfMile = Create();
            var names = new HashSet<string>();
            foreach (HalfMileEntry entry in halfMile.entries) Assert.IsTrue(names.Add(entry.name), "Nome repetido: " + entry.name);

            foreach (DrivetrainType drivetrain in HalfMileEvent.Categories)
            {
                List<HalfMileEntry> category = halfMile.Standings(drivetrain);
                bool hasCars = TestGarage.Database.AvailableCars.Exists(c => c.Drivetrain == drivetrain);
                Assert.AreEqual(hasCars || halfMile.Player.Drivetrain == drivetrain ? SpecialEvents.HalfMilePerCategory : 0, category.Count,
                    HalfMileEvent.CategoryLabel(drivetrain));
                foreach (HalfMileEntry entry in category) Assert.AreEqual(drivetrain, entry.Drivetrain);
            }

            Assert.AreEqual(DrivetrainType.RWD, halfMile.Player.Drivetrain);
            Assert.AreEqual(0, halfMile.OverallPosition(halfMile.Player));
        }

        [Test]
        public void ThreePasses_BestSpeedCountsAndEventEnds()
        {
            HalfMileEvent halfMile = Create();
            halfMile.ReportPlayerPass(Pass(150f));
            Assert.AreEqual(1, halfMile.PassesDone);
            halfMile.ReportPlayerPass(Pass(180f));
            halfMile.ReportPlayerPass(Pass(0f, false)); // quebrou: sem marca
            Assert.IsTrue(halfMile.Finished);
            Assert.AreEqual(180f, halfMile.Player.bestSpeedKmh, 0.001f);
            Assert.AreEqual(0f, halfMile.Player.passSpeeds[2]);

            halfMile.ReportPlayerPass(Pass(999f)); // acabou: não conta mais
            Assert.AreEqual(180f, halfMile.Player.bestSpeedKmh, 0.001f);

            foreach (HalfMileEntry entry in halfMile.entries)
            {
                if (entry.isPlayer) continue;
                Assert.IsTrue(entry.bestSpeedKmh > 0f || entry.broken, entry.name + " ficou sem marca sem quebrar");
                for (int i = 0; i < HalfMileEvent.Passes; i++) Assert.GreaterOrEqual(entry.passSpeeds[i], 0f);
            }
        }

        [Test]
        public void Standings_RankBySpeedInTheCategoryAndOverall()
        {
            HalfMileEvent halfMile = Create();
            halfMile.ReportPlayerPass(Pass(999f));
            Assert.AreEqual(1, halfMile.OverallPosition(halfMile.Player));
            Assert.AreEqual(1, halfMile.CategoryPosition(halfMile.Player));

            List<HalfMileEntry> overall = halfMile.Standings();
            Assert.AreEqual(halfMile.entries.Count, overall.Count);
            for (int i = 1; i < overall.Count; i++)
                if (overall[i].bestSpeedKmh > 0f) Assert.GreaterOrEqual(overall[i - 1].bestSpeedKmh, overall[i].bestSpeedKmh);

            HalfMileEvent slow = Create();
            slow.ReportPlayerPass(Pass(1f));
            Assert.AreEqual(slow.entries.Count, slow.OverallPosition(slow.Player));
            Assert.AreEqual(SpecialEvents.HalfMilePerCategory, slow.CategoryPosition(slow.Player));
        }

        [Test]
        public void RedLightOrSkippedPass_LeavesNoMark()
        {
            HalfMileEvent halfMile = Create();
            LaneResult burned = Pass(200f);
            burned.foul = LaneFoul.Queimou;
            halfMile.ReportPlayerPass(burned);
            halfMile.SkipPlayerPass();
            Assert.AreEqual(2, halfMile.PassesDone);
            Assert.Less(halfMile.Player.bestSpeedKmh, 0f);
            Assert.AreEqual(0, halfMile.CategoryPosition(halfMile.Player));
        }

        [Test]
        public void Prizes_GrowWithTheTierAndPayOnlyThePodium()
        {
            TrackData track = Airport;
            for (int tier = 1; tier <= CareerEvents.MaxLevel; tier++)
            {
                Assert.Greater(SpecialEvents.HalfMileEntryFee(track, tier), 0);
                Assert.Greater(SpecialEvents.HalfMileCategoryPrizeFor(track, tier, 1), SpecialEvents.HalfMileCategoryPrizeFor(track, tier, 2));
                Assert.Greater(SpecialEvents.HalfMileOverallPrizeFor(track, tier, 1), SpecialEvents.HalfMileCategoryPrizeFor(track, tier, 1));
                Assert.Greater(SpecialEvents.HalfMileCategoryPrizeFor(track, tier, 3), 0);
                Assert.AreEqual(0, SpecialEvents.HalfMileCategoryPrizeFor(track, tier, 4));
                Assert.AreEqual(0, SpecialEvents.HalfMileOverallPrizeFor(track, tier, 0));

                TrackData velopark = TestGarage.Velopark;
                Assert.Greater(SpecialEvents.ApocalipsePrizeFor(velopark, tier, 1), SpecialEvents.ApocalipseEntryFee(velopark, tier));
                Assert.Greater(SpecialEvents.ApocalipsePrizeFor(velopark, tier, 2), SpecialEvents.ApocalipsePrizeFor(velopark, tier, 3));
                Assert.AreEqual(0, SpecialEvents.ApocalipsePrizeFor(velopark, tier, 0));
                if (tier > 1)
                    Assert.Greater(SpecialEvents.ApocalipsePrizeFor(velopark, tier, 1), SpecialEvents.ApocalipsePrizeFor(velopark, tier - 1, 1));
            }
        }

        [Test]
        public void ApocalipsePlace_FollowsWhereThePlayerFell()
        {
            Tournament tournament = TournamentField.Create(TestGarage.Database, TestGarage.Build("opalao_4100"), "Você",
                TestGarage.Velopark, SpecialEvents.ApocalipseDistance, CarPrep.Mexido, 0.6f, 3);
            tournament.SetPlayerQualifying(9f);
            Assert.AreEqual(-1, SpecialEvents.ApocalipsePlace(tournament));

            // Vence até a semifinal e cai nela.
            while (tournament.rounds[tournament.currentRound].Length > 2)
            {
                tournament.ReportPlayerMatch(Heat(true));
                tournament.SimulateRound();
            }

            Assert.AreEqual(-1, SpecialEvents.ApocalipsePlace(tournament));
            tournament.ReportPlayerMatch(Heat(false));
            Assert.AreEqual(3, SpecialEvents.ApocalipsePlace(tournament));
        }

        [Test]
        public void ApocalipsePlace_ChampionViceAndEarlyExit()
        {
            Tournament early = TournamentField.Create(TestGarage.Database, TestGarage.Build("opalao_4100"), "Você",
                TestGarage.Velopark, SpecialEvents.ApocalipseDistance, CarPrep.Mexido, 0.6f, 4);
            early.SetPlayerQualifying(9f);
            early.ReportPlayerMatch(Heat(false));
            Assert.AreEqual(0, SpecialEvents.ApocalipsePlace(early));

            foreach (bool winsFinal in new[] { true, false })
            {
                Tournament tournament = TournamentField.Create(TestGarage.Database, TestGarage.Build("opalao_4100"), "Você",
                    TestGarage.Velopark, SpecialEvents.ApocalipseDistance, CarPrep.Mexido, 0.6f, 6);
                tournament.SetPlayerQualifying(9f);
                while (tournament.rounds[tournament.currentRound].Length > 1)
                {
                    tournament.ReportPlayerMatch(Heat(true));
                    tournament.SimulateRound();
                }

                tournament.ReportPlayerMatch(Heat(winsFinal));
                Assert.AreEqual(TournamentPhase.Finished, tournament.Phase);
                Assert.AreEqual(winsFinal ? 1 : 2, SpecialEvents.ApocalipsePlace(tournament));
            }
        }

        [Test]
        public void Career_ChargesTheEntryAppliesWearAndPaysThePrize()
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            var career = new CareerManager(TestGarage.Database, profile);
            string reason;
            Assert.IsFalse(career.CanEnterSpecial(Airport, RaceDistance.M804, 100, out reason), "Sem carro não entra");

            CarBuild build = TestGarage.Build("lancerao_evo");
            profile.garage.Add(build);
            profile.activeCarInstanceId = build.instanceId;
            profile.money = 1000;
            Assert.IsTrue(career.CanEnterSpecial(TestGarage.Velopark, RaceDistance.M201, 400, out reason),
                "Tração integral entra no Apocalipse, mesmo em pista oficial: " + reason);
            Assert.IsFalse(career.CanEnterSpecial(Airport, RaceDistance.M804, 5000, out reason));
            StringAssert.Contains("Faltam", reason);

            career.EnterSpecial(SpecialEvents.HalfMileId, 400);
            Assert.AreEqual(600, profile.money);

            var wear = new WearReport { wearBySlot = new float[GameEnumExtensions.PartSlotCount] };
            wear.wearBySlot[(int)PartSlot.Pistoes] = 0.25f;
            var mine = new LaneResult { isPlayer = true, launched = true, finished = true, elapsedTime = 18f, trapSpeedKmh = 210f, reactionTime = 0.2f, wear = wear };
            int races = profile.stats.races;
            career.RecordSpecialRun(build, new RaceResult { lanes = new[] { mine }, winnerLane = -1 }, Airport.id, RaceDistance.M804, false);
            Assert.AreEqual(0.75f, build.GetCondition(PartSlot.Pistoes), 0.001f);
            Assert.AreEqual(races + 1, profile.stats.races);
            Assert.AreEqual(0, profile.stats.losses, "Passada solo não é derrota");
            Assert.IsNotNull(profile.GetBestTime(Airport.id, RaceDistance.M804));
            Assert.IsNull(profile.GetBestTime(Airport.id, RaceDistance.M402));

            int goals = 0;
            foreach (GoalNews news in career.TakeGoalNews()) goals += news.reward; // reação e 150 km/h são conquistas
            career.PaySpecialPrize(SpecialEvents.HalfMileId, 3000, true);
            Assert.AreEqual(3600 + goals, profile.money);
            Assert.AreEqual(1, profile.GetWins(SpecialEvents.HalfMileId));
            Assert.AreEqual(1, career.CurrentLevel, "Evento especial não mexe nos níveis");
        }

        private static RaceResult Heat(bool won)
        {
            var mine = new LaneResult { lane = 0, isPlayer = true, launched = true, finished = true, elapsedTime = 9f, reactionTime = 0.1f };
            var theirs = new LaneResult { lane = 1, launched = true, finished = true, elapsedTime = 9.5f, reactionTime = 0.2f };
            return new RaceResult { lanes = new[] { mine, theirs }, winnerLane = won ? 0 : 1, playerWon = won };
        }
    }
}
