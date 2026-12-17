using NUnit.Framework;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.Tests
{
    /// <summary>A montagem do motor: geometria de fábrica, e as peças do catálogo sempre cabem.</summary>
    [TestFixture]
    public class EngineAssemblyTests
    {
        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        [Test]
        public void StockEngines_CloseExactly_AsTheFactoryMadeThem()
        {
            foreach (CarData car in Db.cars)
            {
                EngineAssembly a = EngineAssembly.Of(CarBuild.CreateStock(car, Db));
                Assert.IsTrue(a.Feasible, car.id);
                Assert.AreEqual(0f, a.pistonClearanceMm, 0.001f, car.id);
                Assert.AreEqual(a.stockCompressionRatio, a.compressionRatio, 0.001f, car.id);
                Assert.AreEqual(1f, a.DisplacementMult, 0.0001f, car.id);
                Assert.AreEqual(1f, a.rodRevFactor, 0.0001f, car.id);
                Assert.AreEqual(car.engine.displacementCc, a.stockDisplacementCc, car.engine.displacementCc * 0.02f,
                    car.id + ": diâmetro × curso da ficha");
                Assert.GreaterOrEqual(a.rodRatio, EngineAssembly.LowRodRatio, car.id);
            }
        }

        [Test]
        public void EveryCatalogPart_FitsTheStockEngine()
        {
            foreach (CarData car in Db.cars)
            {
                CarBuild build = CarBuild.CreateStock(car, Db);
                foreach (PartData part in Db.parts)
                {
                    string reason;
                    if (!build.CanInstall(part, out reason)) continue;
                    EngineAssembly a = EngineAssembly.With(build, part);
                    Assert.IsTrue(a.Feasible, car.id + " + " + part.id + ": " + (a.problems.Count > 0 ? a.problems[0].text : ""));
                }
            }
        }

        [Test]
        public void TheTopCatalogEngine_Fits()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap", "pistoes_forjados_pro", "bielas_billet", "virabrequim_billet",
                "bloco_billet", "cabecote_billet", "comando_310_roletado", "molas_titanio");
            Assert.IsTrue(EngineAssembly.Of(build).Feasible);
        }

        [Test]
        public void Dashboard_HasNumbersForEveryCategory()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.5f, true);
            PerformanceSummary summary = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M201);
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                var slot = (PartSlot)i;
                Tuning.PartInsightPanel panel = Tuning.PartInsight.For(build, summary, slot);
                Assert.Greater(panel.facts.Count, 0, slot.ToString());
                foreach (Tuning.InsightGauge gauge in panel.gauges)
                {
                    Assert.IsFalse(float.IsNaN(gauge.usage) || float.IsInfinity(gauge.usage), slot + ": " + gauge.label);
                    Assert.Greater(gauge.usage, 0f, slot + ": " + gauge.label);
                }
            }

            Tuning.PartInsightPanel pistons = Tuning.PartInsight.For(build, summary, PartSlot.Pistoes);
            Assert.IsTrue(pistons.gauges.Exists(g => g.label == "Pressão no motor"));
            Assert.IsTrue(Tuning.PartInsight.For(build, summary, PartSlot.Bicos).gauges.Exists(g => g.label == "Uso dos bicos"));
        }

        [Test]
        public void SafeRpm_DoesNotChange_WithStockGeometry()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap", "molas_titanio", "virabrequim_forjado", "bomba_oleo_externa_1");
            Assert.AreEqual(build.car.engine.redlineRpm + 1500f + TuningRules.BottomEndRevBonus(build), TuningRules.GetSafeRpm(build), 0.5f);
        }
    }
}
