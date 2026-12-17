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
        public void PreparerMap_Gives99PercentOfTheTunedMap_WithMoreKnockMargin()
        {
            foreach (CarBuild build in new[] { GolzeraPro(1.6f), GolzeraAspiratedEcu() })
            {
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

                    Assert.GreaterOrEqual(mine, best * 0.99f - 0.001f, where);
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
        public void PreparerMap_KeepsTheOtherSettings_AndShowsAsChangesOverTheDefault()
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
                BuildComparison quote = workshop.PreparerQuote.comparison;
                Assert.Less(quote.TimeDeltaSec, -0.1f, carId);

                string reason;
                Assert.IsTrue(workshop.HirePreparer(out reason), reason);
                Assert.AreEqual(quote.after.predictedRun.elapsedTime, workshop.Summary.predictedRun.elapsedTime, 0.0001f,
                    "O orçamento mostra o que o carro fica: " + carId);
            }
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
            Assert.Greater(turbo.comparison.after.dyno.peakPowerCv, turbo.comparison.before.dyno.peakPowerCv);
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
            Assert.IsTrue(workshop.HirePreparer(out reason), reason);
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

            workshop.SetBoost(1.6f);
            Assert.IsTrue(workshop.HasOutdatedPreparerMap, "Mais pressão: o mapa foi feito para outra");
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
