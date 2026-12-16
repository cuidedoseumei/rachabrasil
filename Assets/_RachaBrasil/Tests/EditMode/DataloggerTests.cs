using NUnit.Framework;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Datalogger: gravar não muda a puxada, os canais batem com a física (lambda, ponto, 2-step,
    /// trocas, 60 pés) e o mapa aparece na gravação.
    /// </summary>
    [TestFixture]
    public class DataloggerTests
    {
        private static CarBuild GolzeraPro(float boost)
        {
            CarBuild build = TestGarage.GolzeraTurbo(boost, true);
            TestGarage.InstallAll(build, "injecao_programavel_pro");
            build.tune.boostBar = boost;
            TuningRules.ClampTune(build);
            return build;
        }

        private static RunLog Log(CarBuild build, RaceDistance distance = RaceDistance.M402)
        {
            TuningRules.ClampTune(build);
            VehicleSpec s = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            return CarPhysicsCalculator.SimulateRunLog(s, distance, DriverProfile.Ideal(), RunOptions.Prediction(),
                build.car.NameWithYear, "Velopark", "Simulação");
        }

        [Test]
        public void Logging_DoesNotChangeTheRun()
        {
            CarBuild build = GolzeraPro(1.6f);
            VehicleSpec s = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            RunResult plain = CarPhysicsCalculator.SimulateRun(s, RaceDistance.M402, DriverProfile.Ideal(), RunOptions.Prediction());
            RunLog log = Log(build);

            Assert.IsTrue(plain.finished);
            Assert.IsTrue(log.finished);
            Assert.AreEqual(plain.elapsedTime, log.elapsedTime, 0f);
            Assert.AreEqual(plain.time60ft, log.time60ft, 0f);
            Assert.AreEqual(plain.trapSpeedKmh, log.trapSpeedKmh, 0.001f);
        }

        [Test]
        public void Log_HasFiftySamplesPerSecond_AndStartsOnTheTwoStep()
        {
            RunLog log = Log(GolzeraPro(1.6f));

            Assert.Less(log.StartTime, -0.5f, "Grava o alinhamento antes da largada");
            Assert.GreaterOrEqual(log.StartTime, -RunLogger.PreLaunchKeepSec - 0.05f);
            Assert.AreEqual(log.elapsedTime, log.EndTime, 0.6f, "Grava até a chegada");
            float perSecond = log.Count / (log.EndTime - log.StartTime);
            Assert.AreEqual(1f / RunLogger.SampleIntervalSec, perSecond, 3f);

            RunLogSample staged = log.SampleAt(-0.2f);
            Assert.IsTrue(staged.Has(LogFlags.TwoStep), "Alinhado, segurando no 2-step");
            Assert.AreEqual(log.twoStepRpm, staged.rpm, 150f);
            Assert.Greater(staged.boostBar, 0.2f, "O 2-step enche a turbina parado");
        }

        [Test]
        public void Events_MarkLaunchShiftsAndSixtyFeet()
        {
            CarBuild build = GolzeraPro(1.6f);
            RunLog log = Log(build);

            int launches = 0, shifts = 0, sixty = 0, finish = 0;
            foreach (RunLogEvent e in log.events)
            {
                if (e.type == RunLogEventType.Launch) launches++;
                if (e.type == RunLogEventType.Shift) shifts++;
                if (e.type == RunLogEventType.SixtyFeet) sixty++;
                if (e.type == RunLogEventType.Finish) finish++;
            }

            Assert.AreEqual(1, launches);
            Assert.AreEqual(1, sixty);
            Assert.AreEqual(1, finish);
            Assert.GreaterOrEqual(shifts, 2, "402 m pede trocas");
            Assert.AreEqual(log.MaxAfterLaunch(LogChannel.Gear), shifts + 1, 0.01f, "Cada troca sobe uma marcha");
        }

        [Test]
        public void Channels_MatchTheEcuReadout()
        {
            CarBuild build = GolzeraPro(1.6f);
            VehicleSpec s = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            RunLog log = Log(build);

            int compared = 0;
            foreach (RunLogSample sample in log.samples)
            {
                if (sample.time < 1f || sample.flags != LogFlags.None) continue;
                EcuReadout ecu = CarPhysicsCalculator.ReadEcu(s, sample.rpm, sample.boostBar);
                Assert.AreEqual(ecu.lambda, sample.lambda, 0.001f, "lambda em t=" + sample.time);
                Assert.AreEqual(ecu.injectorDuty, sample.injectorDuty, 0.001f, "bicos em t=" + sample.time);
                float reference = EcuMap.ReferenceIgnitionDeg(s.hasTurbo, s.idleRpm, s.stockPeakTorqueRpm, sample.rpm);
                Assert.AreEqual(ecu.timingDeg + reference, sample.timingDeg, 0.001f, "ponto em t=" + sample.time);
                compared++;
            }

            Assert.Greater(compared, 50);
        }

        [Test]
        public void TwoStepRetard_ShowsInTheTimingChannel()
        {
            CarBuild build = GolzeraPro(1.6f);
            build.tune.ecu.twoStepRetardDeg = 20f;
            RunLog retarded = Log(build);
            build.tune.ecu.twoStepRetardDeg = 5f;
            RunLog mild = Log(build);

            RunLogSample a = retarded.SampleAt(-0.3f);
            RunLogSample b = mild.SampleAt(-0.3f);
            Assert.IsTrue(a.Has(LogFlags.TwoStep) && b.Has(LogFlags.TwoStep));
            Assert.AreEqual(15f, b.timingDeg - a.timingDeg, 1f, "15° a mais de atraso no 2-step");
        }

        [Test]
        public void LeanerMap_ShowsUpAsHigherLambda_AndMoreKnock()
        {
            CarBuild build = GolzeraPro(1.6f);
            RunLog before = Log(build);
            for (int i = 0; i < build.tune.ecu.fuelByRpmPct.Length; i++) build.tune.ecu.fuelByRpmPct[i] -= 10f;
            RunLog leaner = Log(build);

            Assert.Greater(leaner.MaxAfterLaunch(LogChannel.Lambda), before.MaxAfterLaunch(LogChannel.Lambda) + 0.03f, "Mais pobre = lambda maior");
            Assert.Greater(leaner.MaxAfterLaunch(LogChannel.Knock), before.MaxAfterLaunch(LogChannel.Knock));
        }

        [Test]
        public void StockCar_IsLoggedToo()
        {
            RunLog log = Log(TestGarage.Build("golzera_quadrado_ap"), RaceDistance.M201);

            Assert.IsTrue(log.finished);
            Assert.IsFalse(log.ecuActive);
            Assert.Greater(log.MaxAfterLaunch(LogChannel.Rpm), 4000f);
            Assert.AreEqual(0f, log.MaxAfterLaunch(LogChannel.Boost), 0.001f, "Aspirado não tem pressão");
        }

        [Test]
        public void LogBook_KeepsTheLastRunsOfEachCar()
        {
            var book = new RunLogBook();
            for (int i = 0; i < RunLogBook.KeepPerCar + 3; i++) book.Add("a", new RunLog { elapsedTime = i });
            book.Add("b", new RunLog());

            Assert.AreEqual(RunLogBook.KeepPerCar, book.For("a").Count);
            Assert.AreEqual(RunLogBook.KeepPerCar + 2, book.Latest("a").elapsedTime, 0f);
            Assert.AreEqual(1, book.For("b").Count);
            Assert.AreEqual(0, book.For("c").Count);
            Assert.IsNull(book.Latest("c"));
        }
        // ------------------------------------------------------------ leituras da gravação

        private static RunLog Synthetic(System.Func<int, RunLogSample, RunLogSample> shape)
        {
            var log = new RunLog { finished = true, elapsedTime = 2f };
            for (int i = 0; i <= 100; i++)
            {
                var sample = new RunLogSample
                {
                    time = i * 0.02f,
                    distanceM = i * 0.6f,
                    rpm = 4000f + i * 30f,
                    gear = 1,
                    lambda = 0.86f,
                    timingDeg = 20f,
                    knockDeg = -3f,
                    injectorDuty = 0.6f
                };
                log.samples.Add(shape(i, sample));
            }

            log.events.Add(new RunLogEvent { time = 2f, type = RunLogEventType.Finish });
            return log;
        }

        private static bool Has(System.Collections.Generic.List<LogFinding> findings, LogFindingLevel atLeast, string text)
        {
            foreach (LogFinding f in findings)
                if (f.level >= atLeast && f.text.Contains(text)) return true;
            return false;
        }

        [Test]
        public void Analysis_CleanRun_SaysNothingIsWrong()
        {
            var findings = RunLogAnalysis.Findings(Synthetic((i, s) => s));

            Assert.AreEqual(1, findings.Count);
            Assert.AreEqual(LogFindingLevel.Ok, findings[0].level);
        }

        [Test]
        public void Analysis_PointsAtSpinOffTheLine()
        {
            var findings = RunLogAnalysis.Findings(Synthetic((i, s) =>
            {
                if (i < 25) s.flags |= LogFlags.WheelSpin;
                return s;
            }));

            Assert.IsTrue(Has(findings, LogFindingLevel.Problem, "Patinou"), "0,5 s patinando nos 60 pés");
            Assert.AreEqual(0.02f, findings[0].time, 0.001f, "Leva o cursor ao começo da patinada");
        }

        [Test]
        public void Analysis_PointsAtLeanMixtureAndKnock_ButIgnoresShifts()
        {
            var findings = RunLogAnalysis.Findings(Synthetic((i, s) =>
            {
                if (i == 50)
                {
                    s.lambda = 0.95f;
                    s.knockDeg = 2f;
                }

                if (i == 70)
                {
                    s.flags |= LogFlags.Shifting;
                    s.lambda = 1.3f;
                    s.injectorDuty = 1.2f;
                }

                return s;
            }));

            Assert.IsTrue(Has(findings, LogFindingLevel.Problem, "pobre: lambda 0,95"));
            Assert.IsTrue(Has(findings, LogFindingLevel.Problem, "Detonação de 2,0°"));
            Assert.IsFalse(Has(findings, LogFindingLevel.Ok, "Bicos"), "Troca de marcha não conta");
        }

        [Test]
        public void Analysis_OfARealLeanMap_FindsTheProblem()
        {
            CarBuild build = GolzeraPro(1.6f);
            for (int i = 0; i < build.tune.ecu.fuelByRpmPct.Length; i++) build.tune.ecu.fuelByRpmPct[i] -= 20f;
            var findings = RunLogAnalysis.Findings(Log(build));

            Assert.IsTrue(Has(findings, LogFindingLevel.Attention, "pobre") || Has(findings, LogFindingLevel.Attention, "Detonação") ||
                          Has(findings, LogFindingLevel.Problem, "Quebrou"));
        }

        [Test]
        public void Analysis_OfAStockCar_HasNoFuelOrTimingComplaints()
        {
            var findings = RunLogAnalysis.Findings(Log(TestGarage.Build("golzera_quadrado_ap"), RaceDistance.M201));

            Assert.IsFalse(Has(findings, LogFindingLevel.Ok, "Mistura"), Describe(findings));
            Assert.IsFalse(Has(findings, LogFindingLevel.Ok, "Detonação"), Describe(findings));
            Assert.IsFalse(Has(findings, LogFindingLevel.Ok, "Bicos"), Describe(findings));
        }

        private static string Describe(System.Collections.Generic.List<LogFinding> findings)
        {
            var text = new System.Text.StringBuilder();
            foreach (LogFinding f in findings) text.Append(f.level).Append(": ").Append(f.text).Append('\n');
            return text.ToString();
        }
    }
}
