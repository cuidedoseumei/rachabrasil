using NUnit.Framework;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;

namespace RachaBrasil.Tests
{
    /// <summary>Testes da papeleta: as parciais novas (100 m e 300 m) e o cartão montado do resultado.</summary>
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
                finished = run.finished,
                time60ft = run.time60ft,
                time100 = run.time100,
                time201 = run.time201,
                speed201Kmh = run.speed201Kmh,
                time300 = run.time300,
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
            Assert.AreEqual(5, slip.rows.Count);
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
            Assert.AreEqual(8, slip.rows.Count);
            Assert.AreEqual(TimeSlip.Number(mine.speed201Kmh, 2), Value(slip, "km/h", true, 0));
            Assert.AreEqual(TimeSlip.Number(mine.trapSpeedKmh, 2), Value(slip, "km/h", true, 1));
            Assert.AreEqual(TimeSlip.Number(mine.time300, 3), Value(slip, "300 m"));
            Assert.AreEqual(TimeSlip.Number(mine.elapsedTime, 3), Value(slip, "402 m"));
            Assert.Greater(mine.trapSpeedKmh, mine.speed201Kmh);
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
            Assert.AreEqual("quebrou", slip.leftFoul);
            Assert.IsNull(slip.rightFoul);
            Assert.AreEqual("VENCEDOR: PISTA 2", slip.verdict);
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
