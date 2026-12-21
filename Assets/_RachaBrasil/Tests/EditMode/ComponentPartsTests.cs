using System.Collections.Generic;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Save;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Peças por componente: elo mais fraco, quebra no componente certo, billet nas categorias,
    /// vazão de combustível e conversão dos saves de antes da divisão.
    /// </summary>
    [TestFixture]
    public class ComponentPartsTests
    {
        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        [Test]
        public void ForgedParts_ShrinkTheFactoryAdvantage_AndTopPartsDependOnlyOnTheSize()
        {
            CarData evo = Db.GetCar("lancerao_evo"), kadett = Db.GetCar("kadettao_gsi");
            float Held(CarData car, string partId) =>
                CarPhysicsCalculator.PartTorqueCapacityKgfm(car, Db.GetPart(partId), 2.0f);

            float stockRatio = Held(evo, "bielas_originais") / Held(kadett, "bielas_originais");
            float forgedRatio = Held(evo, "bielas_forjadas_h") / Held(kadett, "bielas_forjadas_h");
            Assert.Greater(stockRatio, 1.5f, "O miolo de fábrica do Evo é bem mais forte");
            Assert.Greater(forgedRatio, 1f, "Com forjada, o Evo ainda leva um pouco de vantagem");
            Assert.Less(forgedRatio, stockRatio - 0.3f, "...mas bem menos que a de fábrica");
            Assert.AreEqual(Held(kadett, "bielas_billet"), Held(evo, "bielas_billet"), 1e-3f, "Billet só depende do tamanho");
            Assert.AreEqual(CarPhysicsCalculator.PartSafeBoostBar(kadett, Db.GetPart("bloco_billet")),
                CarPhysicsCalculator.PartSafeBoostBar(evo, Db.GetPart("bloco_billet")), 1e-3f);
        }

        [Test]
        public void EveryComponent_HasAtLeastThreeOptions_AndTheMainOnesMore()
        {
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                var slot = (PartSlot)i;
                if (slot == PartSlot.Paraquedas || slot == PartSlot.BombaOleo) continue;
                Assert.GreaterOrEqual(Db.GetParts(slot).Count, 3, slot.ToString());
            }

            foreach (PartSlot slot in new[] { PartSlot.Cabecote, PartSlot.Comando, PartSlot.Modulo, PartSlot.Bicos,
                         PartSlot.Turbina, PartSlot.Cambio, PartSlot.Suspensao, PartSlot.Pneus })
                Assert.GreaterOrEqual(Db.GetParts(slot).Count, 5, slot.ToString());

            Assert.GreaterOrEqual(Db.parts.Count, 85);
        }

        [Test]
        public void Catalog_HasTheFourBilletEngineParts()
        {
            var billet = new HashSet<PartSlot>();
            foreach (PartData part in Db.parts)
                if (part.isBillet) billet.Add(part.slot);
            Assert.IsTrue(billet.SetEquals(new[] { PartSlot.Bloco, PartSlot.Cabecote, PartSlot.Virabrequim, PartSlot.Bielas }));
        }

        [Test]
        public void PartNames_DoNotCarryTheEngine()
        {
            CarData golzera = Db.GetCar("golzera_quadrado_ap");
            CarData chevette = Db.GetCar("chevettao_tubarao");
            Assert.AreEqual("Comando 272°", Db.GetPart("comando_272").DisplayNameFor(golzera));
            Assert.AreEqual("Bicos 60 lb", Db.GetPart("bicos_60").DisplayNameFor(chevette));
            Assert.AreEqual("Comando Original", Db.GetPart("comando_original").DisplayNameFor(golzera));
            Assert.AreEqual("Turbina .48 (41 mm)", Db.GetPart("turbina_048").DisplayNameFor(golzera));
        }

        [Test]
        public void ForgedPistons_DoNothing_WithStockRods()
        {
            CarBuild stock = TestGarage.Build("golzera_quadrado_ap");
            CarBuild pistons = TestGarage.Build("golzera_quadrado_ap", "pistoes_forjados");
            CarBuild both = TestGarage.Build("golzera_quadrado_ap", "pistoes_forjados", "bielas_forjadas_i");

            PartSlot weakest;
            Assert.AreEqual(CarPhysicsCalculator.EngineTorqueCapacityMult(stock, out weakest),
                CarPhysicsCalculator.EngineTorqueCapacityMult(pistons, out weakest), 1e-4f);
            Assert.AreEqual(PartSlot.Bielas, weakest, "Com pistão forjado, a biela original é quem cede");
            Assert.AreEqual(1.8f, CarPhysicsCalculator.EngineTorqueCapacityMult(both, out weakest), 1e-4f);
        }

        [Test]
        public void OverTorque_BreaksTheWeakestComponent()
        {
            CarBuild rods = TestGarage.Build("golzera_quadrado_ap", "pistoes_forjados_competicao", "bielas_billet",
                "bloco_billet");
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(rods, TestGarage.Velopark);
            Assert.AreEqual(FailureType.VirabrequimQuebrado, spec.torqueFailure);
            Assert.AreEqual(PartSlot.Virabrequim, spec.torqueFailure.BrokenSlot());

            rods.ApplyWear(null, spec.torqueFailure);
            Assert.AreEqual(0f, rods.GetCondition(PartSlot.Virabrequim), 0f);
            Assert.AreEqual(1f, rods.GetCondition(PartSlot.Bielas), 0f);
        }

        [Test]
        public void Boost_IsHeldByTheWeakestOfGasketPistonsBlockAndHead()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap", "turbina_media", "pistoes_forjados");
            PartSlot weakest;
            Assert.AreEqual(1f, CarPhysicsCalculator.BoostToleranceMult(build, out weakest), 1e-4f);
            Assert.AreEqual(PartSlot.Junta, weakest, "Pistão forjado sem junta MLS: a junta queima");

            TestGarage.InstallAll(build, "junta_oring");
            Assert.AreEqual(2.4f, CarPhysicsCalculator.BoostToleranceMult(build, out weakest), 1e-4f);
            Assert.AreEqual(PartSlot.Pistoes, weakest);
        }

        [Test]
        public void SafeRpm_SumsTheSprings_AndTakesTheWeakestOfTheBottomEnd()
        {
            // Bomba de óleo externa: a original não passa de 15% acima do corte de fábrica.
            CarBuild build = TestGarage.Build("golzera_quadrado_ap", "molas_titanio", "pistoes_forjados_competicao",
                "bomba_oleo_externa_1");
            float redline = build.car.engine.redlineRpm;
            Assert.AreEqual(redline + 1500f, TuningRules.GetSafeRpm(build), 1f, "Bielas originais seguram o giro");

            TestGarage.InstallAll(build, "bielas_forjadas_h");
            Assert.AreEqual(redline + 1500f + 800f, TuningRules.GetSafeRpm(build), 1f, "Agora o limite é o virabrequim original");
        }

        [Test]
        public void FuelFlow_IsTheSmallerOfInjectorsAndPump_AndScalesWithCylinders()
        {
            CarBuild ap = TestGarage.Build("golzera_quadrado_ap", "bicos_80");
            float stock = ap.car.engine.nominalPowerCv * PhysicsConstants.StockFuelFlowMargin;
            Assert.AreEqual(stock, CarPhysicsCalculator.FuelFlowCapacityCv(ap), 1f, "Bico grande com bomba original: manda a bomba");

            TestGarage.InstallAll(ap, "bomba_dupla");
            Assert.AreEqual(80f * 4f * PartData.CvPerInjectorLbPerHour, CarPhysicsCalculator.FuelFlowCapacityCv(ap), 1f);

            CarBuild v8 = TestGarage.Build("mavericao_v8", "bicos_80", "bomba_dupla");
            Assert.AreEqual(CarPhysicsCalculator.FuelFlowCapacityCv(ap) * 2f, CarPhysicsCalculator.FuelFlowCapacityCv(v8), 1f,
                "O mesmo jogo de bicos dá o dobro num V8");
        }

        [Test]
        public void Billet_OnlyRunsInSlickClassesAndNoPrep()
        {
            CarBuild turbo = TestGarage.GolzeraTurbo(1.5f, true);
            Assert.AreEqual(RaceCategory.DTR, CategoryRules.Classify(turbo));

            TestGarage.InstallAll(turbo, "bielas_billet");
            string reason;
            Assert.AreEqual(RaceCategory.DTS, CategoryRules.Classify(turbo));
            Assert.IsFalse(CategoryRules.IsEligible(turbo, RaceCategory.DTR, out reason));
            StringAssert.Contains("billet", reason);
            Assert.IsTrue(CategoryRules.IsEligible(turbo, RaceCategory.DTS, out reason), reason);

            CarBuild aspirated = TestGarage.Build("golzera_quadrado_ap", "cabecote_billet");
            Assert.AreEqual(RaceCategory.Livre, CategoryRules.Classify(aspirated));
            Assert.IsFalse(CategoryRules.IsEligible(aspirated, RaceCategory.DA, out reason));
        }

        [Test]
        public void Intercooler_AndWastegate_HelpOnlyTheTurboCar()
        {
            CarBuild plain = TestGarage.GolzeraTurbo(1.6f, true);
            CarBuild cooled = plain.Clone();
            TestGarage.InstallAll(cooled, "intercooler_ar_agua");
            TestGarage.InstallAll(cooled, "wastegate_44");

            VehicleSpec a = CarPhysicsCalculator.BuildSpec(plain, TestGarage.Velopark);
            VehicleSpec b = CarPhysicsCalculator.BuildSpec(cooled, TestGarage.Velopark);
            Assert.Greater(b.dynoPeakPowerCv, a.dynoPeakPowerCv);
            Assert.Less(b.knockPerBarMult, a.knockPerBarMult);
            Assert.Less(b.spoolTimeSec, a.spoolTimeSec);
            Assert.AreEqual(TuningRules.GetTurboMaxBoostBar(plain) + 0.4f, TuningRules.GetTurboMaxBoostBar(cooled), 1e-4f);
        }

        [Test]
        public void CeramicClutch_BitesFaster_AndShocksTheGearbox()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.4f, true);
            TestGarage.InstallAll(build, "embreagem_ceramica");
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            VehicleSpec stock = CarPhysicsCalculator.BuildSpec(TestGarage.Build("golzera_quadrado_ap"), TestGarage.Velopark);
            Assert.Greater(spec.clutchClampPerSec, stock.clutchClampPerSec);
            Assert.Greater(spec.clutchShockMult, 1f);
            Assert.Greater(spec.clutchGrab, stock.clutchGrab);
        }

        [Test]
        public void OldSave_KitsBecomeComponents_WithTheSameNumbers()
        {
            // Save de antes da divisão: "miolo_forjado", "cabecote_trabalhado", "injecao_programavel".
            var saved = new SavedCar { instanceId = "abc", carId = "golzera_quadrado_ap", fuel = (int)FuelType.Etanol };
            saved.parts.Add(new SavedPart { slot = 0, partId = "miolo_forjado", condition = 0.8f });
            saved.parts.Add(new SavedPart { slot = 1, partId = "cabecote_trabalhado", condition = 0.9f });
            saved.parts.Add(new SavedPart { slot = 2, partId = "turbina_media", condition = 1f });
            saved.parts.Add(new SavedPart { slot = 3, partId = "injecao_programavel", condition = 1f });
            saved.parts.Add(new SavedPart { slot = 4, partId = "cambio_engate_rapido", condition = 1f });

            var warnings = new List<string>();
            CarBuild build = SaveMapper.ToBuild(saved, Db, warnings);
            Assert.IsEmpty(warnings);
            Assert.AreEqual("pistoes_forjados", build.GetPart(PartSlot.Pistoes).id);
            Assert.AreEqual("bielas_forjadas_i", build.GetPart(PartSlot.Bielas).id);
            Assert.AreEqual(0.8f, build.GetCondition(PartSlot.Bielas), 1e-4f, "Herda o desgaste do kit antigo");
            Assert.AreEqual("comando_284", build.GetPart(PartSlot.Comando).id);
            Assert.AreEqual("modulo_ft300", build.GetPart(PartSlot.Modulo).id);
            Assert.AreEqual("turbina_media", build.GetPart(PartSlot.Turbina).id, "O número antigo do slot é ignorado");
            Assert.AreEqual("diferencial_reforcado", build.GetPart(PartSlot.Diferencial).id);

            // Mesmos números de antes: miolo forjado = 1,8× o torque, 2,4× a pressão. A injeção (bicos de 80 lb): 512 cv
            // na gasolina no aspirado e, com a turbina, 512 × 0,5/0,6 = 427 (manual da FuelTech: turbo consome 0,6).
            PartSlot weakest;
            Assert.AreEqual(1.8f * PhysicsConstantsWorn(0.8f), CarPhysicsCalculator.EngineTorqueCapacityMult(build, out weakest), 1e-4f);
            Assert.AreEqual(2.4f, CarPhysicsCalculator.BoostToleranceMult(build, out weakest), 1e-4f);
            Assert.AreEqual(427f, CarPhysicsCalculator.FuelFlowCapacityCv(build), 5f);
            Assert.AreEqual(4.5f * PhysicsConstantsWorn(1f), CarPhysicsCalculator.GearboxCapacityMult(build, out weakest), 1e-4f);

            // E volta do save com os IDs novos.
            CarBuild again = SaveMapper.ToBuild(SaveMapper.ToSaved(build), Db, warnings);
            Assert.IsEmpty(warnings);
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                Assert.AreSame(build.GetPart((PartSlot)i), again.GetPart((PartSlot)i), ((PartSlot)i).ToString());
        }

        [Test]
        public void OldSave_StoredKit_IsStoredAsItsUpgradedComponents()
        {
            PlayerProfile profile = new PlayerProfile { playerName = "Teste", money = 1000 };
            CarBuild car = CarBuild.CreateStock(Db.GetCar("golzera_quadrado_ap"), Db);
            profile.garage.Add(car);
            profile.activeCarInstanceId = car.instanceId;
            SavedCareer saved = SaveMapper.ToSaved(profile);
            saved.storedParts.Add(new SavedStoredPart { carInstanceId = car.instanceId, partId = "miolo_forjado", condition = 0.7f });

            PlayerProfile loaded = SaveMapper.ToProfile(saved, Db);
            Assert.IsNotNull(loaded.FindStored(car.instanceId, Db.GetPart("pistoes_forjados")));
            Assert.IsNotNull(loaded.FindStored(car.instanceId, Db.GetPart("junta_mls")));
            Assert.AreEqual(3, loaded.storedParts.Count);
        }

        private static float PhysicsConstantsWorn(float condition)
        {
            return PhysicsConstants.WornCapacityFloor + (1f - PhysicsConstants.WornCapacityFloor) * condition;
        }
    }
}
