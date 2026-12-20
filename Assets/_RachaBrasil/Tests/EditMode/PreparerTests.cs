using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Save;
using RachaBrasil.Tuning;
using UnityEngine;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Acerto do preparador: mapa com 99% do acertado e mais folga até a detonação, preço de R$ 1.000 a
    /// R$ 20.000 pela potência e pela complexidade, cobrança na carreira e aviso quando o carro muda.
    /// </summary>
    [TestFixture]
    public class PreparerTests
    {
        private static CarBuild GolzeraPro(float boost)
        {
            CarBuild build = TestGarage.GolzeraTurbo(boost, true);
            TestGarage.InstallAll(build, "injecao_programavel_pro");
            build.tune.boostBar = boost;
            TuningRules.ClampTune(build);
            CarPhysicsCalculator.GenerateDefaultEcuMap(build);
            return build;
        }

        /// <summary>Golzera turbo com módulo completo e miolo original: a pressão para no risco do motor, não no limite da turbina.</summary>
        private static CarBuild GolzeraProStockInternals()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.0f, false);
            TestGarage.InstallAll(build, "injecao_programavel_pro");
            TuningRules.ClampTune(build);
            CarPhysicsCalculator.GenerateDefaultEcuMap(build);
            return build;
        }

        private static CarBuild GolzeraAspiratedEcu()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap");
            TestGarage.InstallAll(build, "injecao_programavel");
            CarPhysicsCalculator.GenerateDefaultEcuMap(build);
            return build;
        }

        private static float Torque(VehicleSpec s, float rpm, float boost)
        {
            float lean;
            return CarPhysicsCalculator.EngineTorqueKgfm(s, rpm, boost, 1f, out lean);
        }

        private static PlayerProfile Career(CarBuild build, int money)
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            profile.garage.Add(build);
            profile.activeCarInstanceId = build.instanceId;
            profile.money = money;
            return profile;
        }

        // ------------------------------------------------------------ o mapa

        [Test]
        public void PreparerMap_Gives96PercentOfTheTunedMap_Or98WithTheExperienced()
        {
            foreach (CarBuild build in new[] { GolzeraPro(1.6f), GolzeraAspiratedEcu(), Experienced(GolzeraPro(1.6f)), Experienced(GolzeraAspiratedEcu()) })
            {
                float share = EcuMap.PreparerPerformance(build.tune.ecu.preparerExperienced);
                Assert.IsTrue(CarPhysicsCalculator.GeneratePreparerEcuMap(build));
                VehicleSpec s = CarPhysicsCalculator.BuildSpec(build, null);

                for (int i = 0; i < EcuMap.RpmPoints; i++)
                {
                    float rpm = s.ecuRpmAxis[i];
                    float boost = CarPhysicsCalculator.SteadyBoostBar(s, rpm, 1f);
                    float bestFuel, bestIgnition;
                    float best = CarPhysicsCalculator.BestEcuTorqueKgfm(s, rpm, boost, out bestFuel, out bestIgnition);
                    float mine = Torque(s, rpm, boost);
                    string where = build.car.id + " a " + rpm + " rpm";

                    Assert.GreaterOrEqual(mine, best * share - 0.001f, where);
                    Assert.LessOrEqual(mine, best * (share + 0.012f), "Não passa do que o preparador entrega: " + where);
                    Assert.LessOrEqual(mine, best + 0.001f, where);

                    EcuReadout read = CarPhysicsCalculator.ReadEcu(s, rpm, boost);
                    Assert.LessOrEqual(read.knockDeg, 0.01f, "Não detona: " + where);
                }
            }
        }

        [Test]
        public void PreparerMap_LeavesMoreKnockMarginThanTheEdge()
        {
            CarBuild build = GolzeraPro(1.6f);
            CarPhysicsCalculator.GeneratePreparerEcuMap(build);
            VehicleSpec s = CarPhysicsCalculator.BuildSpec(build, null);

            float rpm = s.peakTorqueRpm;
            float boost = CarPhysicsCalculator.SteadyBoostBar(s, rpm, 1f);
            float bestFuel, bestIgnition;
            CarPhysicsCalculator.BestEcuTorqueKgfm(s, rpm, boost, out bestFuel, out bestIgnition);
            float preparerKnock = CarPhysicsCalculator.ReadEcu(s, rpm, boost).knockDeg;

            // O mapa no limite, com os valores do acertado nas tabelas (sem o mapa base).
            CarBuild edge = build.Clone();
            edge.tune.ecu.ClearBaseMap();
            for (int i = 0; i < EcuMap.RpmPoints; i++)
            {
                edge.tune.ecu.fuelByRpmPct[i] = bestFuel;
                edge.tune.ecu.ignitionByRpmDeg[i] = bestIgnition;
            }

            VehicleSpec e = CarPhysicsCalculator.BuildSpec(edge, null);
            float edgeKnock = CarPhysicsCalculator.ReadEcu(e, rpm, boost).knockDeg;
            Assert.Less(preparerKnock, edgeKnock - 0.3f, "O preparador deixa folga até a detonação");
        }

        [Test]
        public void PreparerMap_IsFasterThanTheDefaultMap()
        {
            CarBuild build = GolzeraPro(1.6f);
            RunResult before = TestGarage.Run(build, TestGarage.Velopark, RaceDistance.M402);
            CarPhysicsCalculator.GeneratePreparerEcuMap(build);
            RunResult after = TestGarage.Run(build, TestGarage.Velopark, RaceDistance.M402);

            Assert.IsTrue(after.finished);
            Assert.Less(after.elapsedTime, before.elapsedTime - 0.1f);
        }

        [Test]
        public void PreparerMapAlone_KeepsTheOtherSettings_AndShowsAsChangesOverTheDefault()
        {
            CarBuild build = GolzeraPro(1.6f);
            EcuMap ecu = build.tune.ecu;
            ecu.twoStepRetardDeg = 17f;
            ecu.fuelByBoostPct[2] = 6f;
            float[] baseFuel = (float[])ecu.baseFuelByRpmPct.Clone();

            CarPhysicsCalculator.GeneratePreparerEcuMap(build);

            Assert.AreEqual(17f, ecu.twoStepRetardDeg, 0f, "2-step fica como estava");
            Assert.AreEqual(0f, ecu.fuelByBoostPct[2], 0f, "Compensação por pressão zerada: o mapa já cobre");
            Assert.AreEqual(baseFuel, ecu.baseFuelByRpmPct, "O mapa padrão continua por baixo");
            Assert.IsFalse(ecu.IsDefault);
        }

        [Test]
        public void Preparer_AlsoRetunesTheLaunch_SoTheExtraPowerDoesNotMakeItSlower()
        {
            // Bólidos com o mapa padrão: com 25% a mais de potência e a largada antiga, patinavam mais.
            foreach (string carId in new[] { "mavericao_v8", "dodjao_charger", "lancerao_evo" })
            {
                CarBuild build = BuildPresets.Create(TestGarage.Database, TestGarage.Database.GetCar(carId), CarPrep.Bolido);
                CarPhysicsCalculator.GenerateDefaultEcuMap(build);
                var workshop = new TuningManager(TestGarage.Database, build, null, TestGarage.Velopark, RaceDistance.M201);
                PreparerJob job = workshop.StartPreparer();
                job.RunToEnd();
                Assert.Less(job.Comparison.TimeDeltaSec, -0.1f, carId);

                string reason;
                Assert.IsTrue(workshop.HirePreparer(job, out reason), reason);
                Assert.AreEqual(job.Comparison.after.predictedRun.elapsedTime, workshop.Summary.predictedRun.elapsedTime, 0.0001f,
                    "O resultado mostrado é o que o carro fica: " + carId);
                Assert.LessOrEqual(TuneSafety.EngineRisk(workshop.Summary.predictedRun.state), TuneSafety.MaxRiskPerRun + 0.0001f,
                    "Dentro da margem de segurança: " + carId);
            }
        }

        // ------------------------------------------------------------ o acerto completo

        [Test]
        public void FullTune_UndoesABadSetupInEverySettingTheCarHas()
        {
            // Turbo com módulo completo, two-step e controle de pressão: tudo que o preparador mexe.
            CarBuild build = GolzeraPro(1.6f);
            TuneLimits limits = TuningRules.GetLimits(build);
            Assert.IsTrue(limits.HasAdvancedEcu && limits.hasTwoStep && limits.canEditBoost);

            // Acerto ruim em tudo.
            EcuMap ecu = build.tune.ecu;
            build.tune.boostBar = limits.boostMin;
            build.tune.revLimitRpm = limits.revLimitMin;
            ecu.twoStepRetardDeg = 25f;
            ecu.twoStepEnrichPct = 0f;
            float shiftMin = TuningRules.ShiftLightMinRpm(build);
            for (int i = 0; i < ecu.shiftRpm.Length; i++) ecu.shiftRpm[i] = shiftMin;
            ecu.timeTimingEnabled = true;
            for (int i = 0; i < ecu.timingByTimeDeg.Length; i++) ecu.timingByTimeDeg[i] = EcuMap.TimeTimingMinDeg;
            TuningRules.ClampTune(build);
            float bad = TestGarage.Run(build, TestGarage.Velopark, RaceDistance.M201).elapsedTime;

            Assert.IsTrue(PreparerTuner.Tune(build, TestGarage.Velopark, RaceDistance.M201));
            ecu = build.tune.ecu; // o acerto pode vir num objeto novo
            PerformanceSummary tuned = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M201);

            Assert.Less(tuned.predictedRun.elapsedTime, bad - 0.3f);
            Assert.Greater(build.tune.boostBar, limits.boostMin + 0.5f, "Pressão");
            Assert.Greater(build.tune.revLimitRpm, limits.revLimitMin, "Corte");
            for (int i = 0; i < ecu.shiftRpm.Length; i++) Assert.AreNotEqual(shiftMin, ecu.shiftRpm[i], "Shift light da " + (i + 1) + "ª");
            Assert.IsFalse(ecu.timeTimingEnabled && ecu.timingByTimeDeg[4] <= EcuMap.TimeTimingMinDeg, "Ponto por tempo");
            Assert.AreEqual(PreparerTuner.TwoStepEnrichFor(ecu.twoStepRetardDeg), ecu.twoStepEnrichPct, 0.01f,
                "2-step sem esquentar a turbina mais que o de fábrica");
            Assert.LessOrEqual(TuneSafety.TuneRisk(tuned.predictedRun.state), PreparerTuner.MaxRisk + 0.0001f);
            Assert.IsTrue(CarPhysicsCalculator.HasCurrentPreparerMap(build));
            Assert.AreEqual(PreparerLevel.Novato, PreparerTuner.LevelOf(build));
        }

        // ------------------------------------------------------------ novato e experiente

        private static CarBuild Experienced(CarBuild build)
        {
            TuningRules.ClampTune(build);
            build.tune.ecu.preparerExperienced = true;
            return build;
        }

        [Test]
        public void Levels_AreNovato96AndExperiente98()
        {
            Assert.AreEqual(0.96f, PreparerTuner.PerformanceFor(PreparerLevel.Novato), 1e-5f);
            Assert.AreEqual(0.98f, PreparerTuner.PerformanceFor(PreparerLevel.Experiente), 1e-5f);
        }

        [Test]
        public void Experienced_IsFasterThanTheNovato_BothUnderOnePercentRisk()
        {
            CarBuild novato = GolzeraProStockInternals();
            CarBuild experiente = novato.Clone();
            PreparerTuner.Tune(novato, TestGarage.Velopark, RaceDistance.M201, PreparerLevel.Novato);
            PreparerTuner.Tune(experiente, TestGarage.Velopark, RaceDistance.M201, PreparerLevel.Experiente);
            PerformanceSummary a = CarPhysicsCalculator.Evaluate(novato, TestGarage.Velopark, RaceDistance.M201);
            PerformanceSummary b = CarPhysicsCalculator.Evaluate(experiente, TestGarage.Velopark, RaceDistance.M201);
            float riskA = TuneSafety.TuneRisk(a.predictedRun.state);
            float riskB = TuneSafety.TuneRisk(b.predictedRun.state);
            TestContext.WriteLine("novato: " + a.predictedRun.elapsedTime + " s, " + a.dyno.peakPowerCv + " cv, " + riskA + "; " +
                                  "experiente: " + b.predictedRun.elapsedTime + " s, " + b.dyno.peakPowerCv + " cv, " + riskB);

            Assert.LessOrEqual(riskA, PreparerTuner.MaxRisk + 0.0001f, "Novato: até 1%");
            Assert.LessOrEqual(riskB, PreparerTuner.MaxRisk + 0.0001f, "Experiente: até 1%");
            Assert.Less(b.predictedRun.elapsedTime, a.predictedRun.elapsedTime, "O experiente anda mais");
            Assert.AreEqual(PreparerLevel.Novato, PreparerTuner.LevelOf(novato));
            Assert.AreEqual(PreparerLevel.Experiente, PreparerTuner.LevelOf(experiente));
            Assert.AreEqual(TuneSafety.MaxRiskPerRun, TuneSafety.RiskLimit, "O limite do preparador não fica valendo depois");
        }

        [Test]
        public void Experienced_CostsFiftyPercentMore()
        {
            Assert.AreEqual(1500, EconomyRules.PreparerTunePrice(80f, 1f, true));
            Assert.AreEqual(1000, EconomyRules.PreparerTunePrice(80f, 1f));
            foreach (float cv in new[] { 150f, 320f, 700f, 3000f })
                Assert.AreEqual(Mathf.RoundToInt(EconomyRules.PreparerTunePrice(cv, 1.25f) * 1.5f),
                    EconomyRules.PreparerTunePrice(cv, 1.25f, true), cv + " cv");
        }

        [Test]
        public void KnockWarnings_FollowTheRealRun_NotFullBoostWhereTheTurboHasNotSpooled()
        {
            // Golzera "Turbo de rua" com o preparador: 2,1 bar. O pior caso do mapa supõe a pressão cheia
            // a 3.400 rpm, onde a turbina ainda não encheu, e dava "detonando 2,9°" com 0% de risco.
            CarBuild build = TestGarage.Build("golzera_quadrado_ap");
            BuildPresets.Apply(TestGarage.Database, build, CarPrep.TurboDeRua);
            PreparerTuner.Tune(build, TestGarage.Velopark, RaceDistance.M201, PreparerLevel.Experiente);
            PerformanceSummary summary = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M201);
            float runKnock = CarPhysicsCalculator.RunKnockDeg(summary.spec, summary.predictedRun.state);

            Assert.Greater(CarPhysicsCalculator.MaxKnockIndexDeg(summary.spec), PhysicsConstants.KnockLightBandDeg,
                "O pior caso continua pessimista (é o que os acertos automáticos usam)");
            Assert.LessOrEqual(runKnock, PhysicsConstants.KnockLightBandDeg, "A puxada de verdade fica na faixa leve");
            Assert.AreEqual(0f, summary.breakdown.knockRisk, 1e-4f);
            Assert.IsFalse(TestGarage.HasWarning(summary, BuildWarningType.Detonacao), "Sem aviso de furar pistão com 0% de risco");
            foreach (BuildWarning warning in summary.warnings)
                if (warning.type == BuildWarningType.DetonacaoLeve)
                    StringAssert.Contains(runKnock.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ','), warning.message, "O aviso leve diz a detonação da puxada");
        }

        [Test]
        public void Level_CanBeSwapped_ButNotPaidTwice_AndSurvivesTheSave()
        {
            CarBuild build = GolzeraProStockInternals();
            PlayerProfile profile = Career(build, 60000);
            var workshop = new TuningManager(TestGarage.Database, build, profile, TestGarage.Velopark, RaceDistance.M201);
            PreparerQuote novato = workshop.GetPreparerQuote(PreparerLevel.Novato);
            PreparerQuote experiente = workshop.GetPreparerQuote(PreparerLevel.Experiente);
            Assert.AreEqual(PreparerLevel.Experiente, experiente.level);
            Assert.Greater(experiente.tunedPowerCv, novato.tunedPowerCv, "O mapa do experiente rende mais");
            Assert.Greater(experiente.careerPrice, novato.careerPrice);
            string reason;

            Assert.IsTrue(workshop.HirePreparer(out reason, PreparerLevel.Novato), reason);
            Assert.IsTrue(workshop.HasCurrentPreparerMapFor(PreparerLevel.Novato));
            Assert.IsFalse(workshop.HirePreparer(out reason, PreparerLevel.Novato), "A mesma opção não se paga duas vezes");
            StringAssert.Contains("novato", reason);
            int afterFirst = profile.money;

            PreparerJob job = workshop.StartPreparer(PreparerLevel.Experiente);
            Assert.IsNotNull(job, "Dá para trocar para a outra opção");
            job.RunToEnd();
            Assert.LessOrEqual(job.TuneRisk, PreparerTuner.MaxRisk + 0.0001f);
            Assert.IsTrue(workshop.HirePreparer(job, out reason), reason);
            Assert.AreEqual(afterFirst - job.Price, profile.money);
            Assert.AreEqual(PreparerLevel.Experiente, workshop.CurrentPreparerLevel);
            foreach (BuildWarning warning in workshop.AutoTuneIssues)
                Assert.AreNotEqual(BuildWarningType.AcertoSemMargem, warning.type, "Dentro do limite não é aviso: " + warning.message);

            CarBuild loaded = SaveMapper.ToBuild(SaveMapper.ToSaved(build), TestGarage.Database);
            Assert.IsTrue(CarPhysicsCalculator.HasCurrentPreparerMap(loaded));
            Assert.AreEqual(PreparerLevel.Experiente, PreparerTuner.LevelOf(loaded));

            workshop.ResetEcu();
            Assert.AreEqual(PreparerLevel.Novato, PreparerTuner.LevelOf(build), "Mapa padrão volta sem a marca");
        }

        [Test]
        public void FullTune_IsAtLeastAsFastAsMapAndLaunchAlone()
        {
            CarBuild build = GolzeraPro(1.6f);
            CarBuild mapOnly = build.Clone();
            CarPhysicsCalculator.GeneratePreparerEcuMap(mapOnly);
            BuildPresets.TuneLaunch(mapOnly, TestGarage.Velopark, RaceDistance.M201);

            PreparerTuner.Tune(build, TestGarage.Velopark, RaceDistance.M201);

            Assert.LessOrEqual(TestGarage.Run(build, TestGarage.Velopark, RaceDistance.M201).elapsedTime,
                TestGarage.Run(mapOnly, TestGarage.Velopark, RaceDistance.M201).elapsedTime + 0.002f);
        }

        [Test]
        public void FullTune_WithTheBasicModule_LeavesTimeCompsBoostByGearAndTractionAlone()
        {
            CarBuild build = GolzeraAspiratedEcu();
            Assert.IsFalse(TuningRules.GetLimits(build).HasAdvancedEcu);
            PreparerTuner.Tune(build, TestGarage.Velopark, RaceDistance.M201);
            EcuMap ecu = build.tune.ecu;

            Assert.IsFalse(ecu.timeTimingEnabled);
            Assert.IsFalse(ecu.timeRpmEnabled);
            Assert.IsFalse(ecu.tractionEnabled);
            foreach (float bar in ecu.boostByGearBar) Assert.AreEqual(0f, bar);
            Assert.AreEqual(0f, build.tune.boostBar, "Aspirado não ganha pressão");
            Assert.IsTrue(CarPhysicsCalculator.HasCurrentPreparerMap(build));
        }

        [Test]
        public void TwoStepEnrichment_KeepsTheFactoryHeat()
        {
            Assert.AreEqual(EcuMap.DefaultTwoStepEnrichPct, PreparerTuner.TwoStepEnrichFor(EcuMap.DefaultTwoStepRetardDeg), 0.01f);
            Assert.AreEqual(EcuMap.DefaultTwoStepEnrichPct, PreparerTuner.TwoStepEnrichFor(5f), 0.01f, "Nunca menos que o de fábrica");
            Assert.AreEqual(40f, PreparerTuner.TwoStepEnrichFor(15f), 0.01f);
        }

        [Test]
        public void Job_WorksOnACopy_ReportsProgress_AndIsRefusedIfTheCarChanged()
        {
            CarBuild build = GolzeraPro(1.6f);
            var workshop = new TuningManager(TestGarage.Database, build, null, TestGarage.Velopark, RaceDistance.M201);
            PreparerJob job = workshop.StartPreparer();
            string reason;

            Assert.IsFalse(workshop.HirePreparer(job, out reason), "Ainda não terminou");
            float last = 0f;
            int steps = 0;
            while (job.Step())
            {
                Assert.GreaterOrEqual(job.Progress, last - 0.0001f);
                Assert.IsFalse(string.IsNullOrEmpty(job.Stage));
                last = job.Progress;
                steps++;
            }

            Assert.Greater(steps, 10, "Aos pedaços");
            Assert.AreEqual(1f, job.Progress);
            Assert.IsTrue(build.tune.ecu.IsDefault, "O carro só muda quando o jogador aceita");
            Assert.Greater(job.Changes.Count, 1);
            StringAssert.Contains("96%", job.Changes[0]);

            workshop.SetRevLimit(build.tune.revLimitRpm - 300f);
            Assert.IsFalse(workshop.HirePreparer(job, out reason));
            StringAssert.Contains("mudou", reason);
        }

        [Test]
        public void StockInjection_HasNoPreparer()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap");
            var workshop = new TuningManager(TestGarage.Database, build, null, TestGarage.Velopark, RaceDistance.M201);
            string reason;

            Assert.IsNull(workshop.PreparerQuote);
            Assert.IsFalse(workshop.HirePreparer(out reason));
            Assert.IsFalse(CarPhysicsCalculator.GeneratePreparerEcuMap(build));
        }

        // ------------------------------------------------------------ preço

        [Test]
        public void Price_GoesFromOneToTwentyThousand_ByPowerAndComplexity()
        {
            Assert.AreEqual(EconomyRules.PreparerMinPrice, EconomyRules.PreparerTunePrice(90f, 1f));
            Assert.AreEqual(EconomyRules.PreparerMaxPrice, EconomyRules.PreparerTunePrice(3000f, 2f));
            Assert.Greater(EconomyRules.PreparerTunePrice(400f, 1f), EconomyRules.PreparerTunePrice(200f, 1f));
            Assert.Greater(EconomyRules.PreparerTunePrice(400f, 1.3f), EconomyRules.PreparerTunePrice(400f, 1f));
            Assert.AreEqual(0, EconomyRules.PreparerTunePrice(437f, 1.17f) % 100, "Arredondado a R$ 100");

            var simple = new TuningManager(TestGarage.Database, GolzeraAspiratedEcu(), Career(GolzeraAspiratedEcu(), 0),
                TestGarage.Velopark, RaceDistance.M201).PreparerQuote;
            var turbo = new TuningManager(TestGarage.Database, GolzeraPro(1.6f), Career(GolzeraPro(1.6f), 0),
                TestGarage.Velopark, RaceDistance.M201).PreparerQuote;

            Assert.LessOrEqual(simple.price, 3000, "Aspirado fraco com módulo básico sai perto do mínimo");
            Assert.AreEqual(0, simple.complexity.Count);
            Assert.Greater(turbo.price, simple.price);
            Assert.Contains("turbo", turbo.complexity);
            Assert.Contains("módulo completo", turbo.complexity);
            Assert.Greater(turbo.tunedPowerCv, CarPhysicsCalculator.Evaluate(GolzeraPro(1.6f), TestGarage.Velopark, RaceDistance.M201).dyno.peakPowerCv);
        }

        // ------------------------------------------------------------ oficina

        [Test]
        public void Career_PaysThePreparer_AndCannotPayTwiceForTheSameCar()
        {
            CarBuild build = GolzeraPro(1.6f);
            PlayerProfile profile = Career(build, 30000);
            var workshop = new TuningManager(TestGarage.Database, build, profile, TestGarage.Velopark, RaceDistance.M201);
            int price = workshop.PreparerQuote.price;
            float before = workshop.Summary.predictedRun.elapsedTime;
            string reason;

            Assert.GreaterOrEqual(price, EconomyRules.PreparerMinPrice);
            PreparerJob job = workshop.StartPreparer();
            job.RunToEnd();
            Assert.LessOrEqual(job.Price, price, "Nunca mais caro que o orçamento do botão");
            Assert.AreEqual(Mathf.Min(price, EconomyRules.PreparerTunePrice(job.Comparison.after.dyno.peakPowerCv,
                workshop.PreparerQuote.complexityFactor)), job.Price, "Pela potência que o carro ficou");
            price = job.Price;
            Assert.IsTrue(workshop.HirePreparer(job, out reason), reason);
            Assert.AreEqual(30000 - price, profile.money);
            Assert.IsTrue(workshop.HasCurrentPreparerMap);
            Assert.Less(workshop.Summary.predictedRun.elapsedTime, before);

            Assert.IsFalse(workshop.HirePreparer(out reason), "Mapa já feito para este carro");
            Assert.AreEqual(30000 - price, profile.money);
        }

        [Test]
        public void Career_WithoutMoney_KeepsTheMap()
        {
            CarBuild build = GolzeraPro(1.6f);
            PlayerProfile profile = Career(build, 500);
            var workshop = new TuningManager(TestGarage.Database, build, profile, TestGarage.Velopark, RaceDistance.M201);
            string reason;

            Assert.IsFalse(workshop.HirePreparer(out reason));
            StringAssert.StartsWith("Faltam", reason);
            Assert.AreEqual(500, profile.money);
            Assert.IsTrue(build.tune.ecu.IsDefault);
        }

        [Test]
        public void FreeMode_PreparerIsFree_ButShowsTheCareerPrice()
        {
            CarBuild build = GolzeraPro(1.6f);
            var workshop = new TuningManager(TestGarage.Database, build, null, TestGarage.Velopark, RaceDistance.M201);
            string reason;

            Assert.AreEqual(0, workshop.PreparerQuote.price);
            Assert.GreaterOrEqual(workshop.PreparerQuote.careerPrice, EconomyRules.PreparerMinPrice);
            Assert.IsTrue(workshop.HirePreparer(out reason), reason);
        }

        [Test]
        public void ChangingTheCar_MakesThePreparerMapOutdated()
        {
            CarBuild build = GolzeraPro(1.4f);
            var workshop = new TuningManager(TestGarage.Database, build, null, TestGarage.Velopark, RaceDistance.M201);
            string reason;
            workshop.HirePreparer(out reason);
            Assert.IsFalse(workshop.HasOutdatedPreparerMap);

            workshop.SetBoost(build.tune.boostBar - 0.3f);
            Assert.IsTrue(workshop.HasOutdatedPreparerMap, "Outra pressão: o mapa foi feito para outra");
            Assert.IsFalse(workshop.HasCurrentPreparerMap);
            Assert.IsTrue(workshop.HirePreparer(out reason), "Dá para chamar de novo: " + reason);
            Assert.IsTrue(workshop.HasCurrentPreparerMap);

            workshop.ResetEcu();
            Assert.IsFalse(workshop.HasOutdatedPreparerMap, "Mapa padrão não é do preparador");
            Assert.IsFalse(workshop.HasCurrentPreparerMap);
        }

        [Test]
        public void PreparerMap_SurvivesTheSave()
        {
            CarBuild build = GolzeraPro(1.6f);
            CarPhysicsCalculator.GeneratePreparerEcuMap(build);
            CarBuild loaded = SaveMapper.ToBuild(SaveMapper.ToSaved(build), TestGarage.Database);

            Assert.IsTrue(CarPhysicsCalculator.HasCurrentPreparerMap(loaded));
            Assert.AreEqual(build.tune.ecu.fuelByRpmPct, loaded.tune.ecu.fuelByRpmPct);
        }
    }
}
