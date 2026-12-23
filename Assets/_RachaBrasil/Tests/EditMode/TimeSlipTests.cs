using NUnit.Framework;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;

namespace RachaBrasil.Tests
{
    /// <summary>Testes da papeleta: as parciais (60 pés, 100 m, 201 m, 402 m, conforme a pista) e o cartão montado do resultado.</summary>
    [TestFixture]
    public class TimeSlipTests
    {
        private static RaceSetup Setup(RaceDistance distance, bool solo)
        {
            CarBuild player = TestGarage.Build("opalao_4100");
            CarBuild rival = solo ? null : TestGarage.Build("chevettao_tubarao");
            return RaceSetup.Create(TestGarage.Velopark, distance, player, rival,
                rival != null ? DriverProfile.FromSkill(0.6f) : null, 7);
        }

        private static LaneResult Lane(int index, string driver, RunResult run, float reaction)
        {
            return new LaneResult
            {
                lane = index,
                isPlayer = index == 0,
                driverName = driver,
                carName = "Carro " + (index + 1),
                launched = true,
                reactionTime = reaction,
                rolloutTime = run.state != null ? run.state.rolloutTime : -1f,
                totalTime = run.finished ? reaction + run.timeFromLaunch : -1f,
                finished = run.finished,
                time60ft = run.time60ft,
                time100 = run.time100,
                time201 = run.time201,
                speed201Kmh = run.speed201Kmh,
                time300 = run.time300,
                time402 = run.state != null ? run.state.time402 : -1f,
                speed402Kmh = run.state != null ? run.state.speed402Ms * PhysicsConstants.MsToKmh : 0f,
                elapsedTime = run.elapsedTime,
                trapSpeedKmh = run.trapSpeedKmh,
                run = run
            };
        }

        private static string Value(TimeSlip slip, string label, bool left = true, int occurrence = 0)
        {
            for (int i = 0; i < slip.rows.Count; i++)
            {
                if (slip.rows[i].label != label) continue;
                if (occurrence-- == 0) return left ? slip.rows[i].left : slip.rows[i].right;
            }

            Assert.Fail("A papeleta não tem a linha " + label);
            return null;
        }

        [Test]
        public void QuarterMileRun_RecordsEveryCheckpointInOrder()
        {
            RunResult run = TestGarage.Run(TestGarage.Build("opalao_4100"), TestGarage.Velopark, RaceDistance.M402);
            Assert.IsTrue(run.finished);
            Assert.Greater(run.time60ft, 0f);
            Assert.Greater(run.time100, run.time60ft);
            Assert.Greater(run.time201, run.time100);
            Assert.Greater(run.time300, run.time201);
            Assert.Greater(run.elapsedTime, run.time300);
            // O carro só acelera: cada trecho de ~100 m leva menos tempo que o anterior.
            Assert.Less(run.time300 - run.time201, run.time201 - run.time100);
            Assert.Less(run.time201 - run.time100, run.time100);
        }

        [Test]
        public void EighthMileSlip_HasNoQuarterMileRows()
        {
            RaceSetup setup = Setup(RaceDistance.M201, false);
            RunResult mine = TestGarage.Run(setup.playerBuild, setup.track, RaceDistance.M201);
            RunResult theirs = TestGarage.Run(setup.opponentBuild, setup.track, RaceDistance.M201);
            var result = new RaceResult
            {
                lanes = new[] { Lane(0, "Você", mine, 0.123f), Lane(1, "Rival", theirs, 0.2f) },
                winnerLane = 0,
                playerWon = true,
                marginSec = 0.152f
            };

            TimeSlip slip = TimeSlip.Build(setup, result, "17/12/2026 14:30", 7);
            Assert.AreEqual(7, slip.rows.Count);
            Assert.AreEqual("0,123", Value(slip, "Reação"));
            Assert.AreEqual("0,200", Value(slip, "Reação", false));
            Assert.AreEqual(TimeSlip.Number(mine.time100, 3), Value(slip, "100 m"));
            Assert.AreEqual(TimeSlip.Number(mine.elapsedTime, 3), Value(slip, "201 m"));
            Assert.AreEqual(TimeSlip.Number(theirs.trapSpeedKmh, 2), Value(slip, "km/h", false));
            Assert.AreEqual("VENCEDOR: PISTA 1 por 0,152 s", slip.verdict);
            StringAssert.Contains("PAPELETA Nº 0007", slip.ToText());
            StringAssert.Contains("PISTA 2", slip.ToText());
        }

        [Test]
        public void QuarterMileSlip_ShowsHalfTrackSpeedAndFinalSpeed()
        {
            RaceSetup setup = Setup(RaceDistance.M402, false);
            RunResult mine = TestGarage.Run(setup.playerBuild, setup.track, RaceDistance.M402);
            RunResult theirs = TestGarage.Run(setup.opponentBuild, setup.track, RaceDistance.M402);
            var result = new RaceResult
            {
                lanes = new[] { Lane(0, "Você", mine, 0.05f), Lane(1, "Rival", theirs, 0.3f) },
                winnerLane = 0,
                playerWon = true,
                marginSec = 1f
            };

            TimeSlip slip = TimeSlip.Build(setup, result, null, 1);
            Assert.AreEqual(9, slip.rows.Count);
            Assert.AreEqual(TimeSlip.Number(mine.speed201Kmh, 2), Value(slip, "km/h", true, 0));
            Assert.AreEqual(TimeSlip.Number(mine.trapSpeedKmh, 2), Value(slip, "km/h", true, 1));
            for (int i = 0; i < slip.rows.Count; i++) Assert.AreNotEqual("300 m", slip.rows[i].label);
            Assert.AreEqual(TimeSlip.Number(mine.elapsedTime, 3), Value(slip, "402 m"));
            Assert.Greater(mine.trapSpeedKmh, mine.speed201Kmh);
        }

        [Test]
        public void HalfMileSlip_ShowsEveryPartialUpToTheFinish()
        {
            CarBuild player = TestGarage.Build("opalao_4100");
            TrackData track = TestGarage.Track("aeroporto_abandonado");
            RaceSetup setup = RaceSetup.Create(track, RaceDistance.M804, player, null, null, 7);
            RunResult mine = TestGarage.Run(player, track, RaceDistance.M804);
            Assert.IsTrue(mine.finished);
            var result = new RaceResult { lanes = new[] { Lane(0, "Você", mine, 0.1f) }, winnerLane = -1 };

            TimeSlip slip = TimeSlip.Build(setup, result, null, 3);
            string[] labels = { "Reação", "Saída", "60 pés", "100 m", "201 m", "km/h", "402 m", "km/h", "804 m", "km/h", "Total" };
            Assert.AreEqual(labels.Length, slip.rows.Count);
            for (int i = 0; i < labels.Length; i++) Assert.AreEqual(labels[i], slip.rows[i].label);
            Assert.AreEqual(TimeSlip.Number(mine.state.time402, 3), Value(slip, "402 m"));
            Assert.AreEqual(TimeSlip.Number(mine.elapsedTime, 3), Value(slip, "804 m"));
            Assert.Greater(mine.elapsedTime, mine.state.time402);
            Assert.Greater(mine.trapSpeedKmh, mine.state.speed402Ms * PhysicsConstants.MsToKmh - 0.01f);
        }

        [Test]
        public void BrokenCar_KeepsThePartialsItReachedAndNamesTheFoul()
        {
            RaceSetup setup = Setup(RaceDistance.M402, false);
            RunResult mine = TestGarage.Run(setup.playerBuild, setup.track, RaceDistance.M402);
            RunResult theirs = TestGarage.Run(setup.opponentBuild, setup.track, RaceDistance.M402);
            LaneResult broken = Lane(0, "Você", mine, 0.1f);
            broken.finished = false;
            broken.elapsedTime = -1f;
            broken.totalTime = -1f;
            broken.time201 = -1f;
            broken.time300 = -1f;
            broken.foul = LaneFoul.Quebrou;
            var result = new RaceResult { lanes = new[] { broken, Lane(1, "Rival", theirs, 0.3f) }, winnerLane = 1 };

            TimeSlip slip = TimeSlip.Build(setup, result, null, 2);
            Assert.AreNotEqual(TimeSlip.Missing, Value(slip, "60 pés"));
            Assert.AreEqual(TimeSlip.Missing, Value(slip, "201 m"));
            Assert.AreEqual(TimeSlip.Missing, Value(slip, "km/h", true, 0));
            Assert.AreEqual(TimeSlip.Missing, Value(slip, "402 m"));
            Assert.AreEqual(TimeSlip.Missing, Value(slip, "km/h", true, 1));
            Assert.AreNotEqual(TimeSlip.Missing, Value(slip, "Saída"));
            Assert.AreEqual(TimeSlip.Missing, Value(slip, "Total"));
            Assert.AreEqual("quebrou", slip.leftFoul);
            Assert.IsNull(slip.rightFoul);
            Assert.AreEqual("VENCEDOR: PISTA 2", slip.verdict);
        }

        private static decimal Read(TimeSlip slip, string label, bool left)
        {
            return decimal.Parse(Value(slip, label, left).Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <summary>Quem soma na mão os números impressos tem de chegar no total e na diferença do veredito.</summary>
        [Test]
        public void PrintedTimes_AddUpToTheTotalAndToTheMargin()
        {
            for (int seed = 1; seed <= 12; seed++)
            {
                RaceSetup setup = RaceSetup.Create(TestGarage.Velopark, RaceDistance.M201, TestGarage.Build("opalao_4100"),
                    TestGarage.Build("chevettao_tubarao"), DriverProfile.FromSkill(0.6f), seed);
                RaceResult result = DragRaceSessionTests.Drive(new DragRaceSession(setup), new DragRaceSessionTests.TestDriver());
                TimeSlip slip = TimeSlip.Build(setup, result, null, seed);
                foreach (bool left in new[] { true, false })
                {
                    if (Value(slip, "Total", left) == TimeSlip.Missing) continue;
                    Assert.Greater(Read(slip, "Saída", left), 0m);
                    Assert.AreEqual(Read(slip, "Total", left), Read(slip, "Reação", left) + Read(slip, "Saída", left) + Read(slip, "201 m", left));
                }

                if (result.marginSec < 0.001f) continue;
                decimal margin = System.Math.Abs(Read(slip, "Total", true) - Read(slip, "Total", false));
                StringAssert.EndsWith("por " + margin.ToString("F3", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " s", slip.verdict);
                StringAssert.Contains(TimeSlip.Number((float)margin, 3), result.headline);
            }
        }

        [Test]
        public void SoloSlip_HasOnlyOneLane()
        {
            RaceSetup setup = Setup(RaceDistance.M201, true);
            RunResult mine = TestGarage.Run(setup.playerBuild, setup.track, RaceDistance.M201);
            var result = new RaceResult { lanes = new[] { Lane(0, "Você", mine, 0.1f) } };

            TimeSlip slip = TimeSlip.Build(setup, result, null, 3);
            Assert.IsTrue(slip.solo);
            Assert.IsNull(Value(slip, "Reação", false));
            Assert.AreEqual("PUXADA VÁLIDA", slip.verdict);
            StringAssert.DoesNotContain("PISTA 2", slip.ToText());
        }
    }
}
