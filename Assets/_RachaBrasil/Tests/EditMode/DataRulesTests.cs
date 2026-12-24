using System.Collections.Generic;
using NUnit.Framework;
using RachaBrasil.Data;
using RachaBrasil.Garage;

namespace RachaBrasil.Tests
{
    /// <summary>Testes do catálogo, das regras de categoria e das regras de acerto.</summary>
    [TestFixture]
    public class DataRulesTests
    {
        [Test]
        public void OnlyCarsWithTheirOwnEngineSound_AreAvailable()
        {
            GameDatabase db = TestGarage.Database;
            var expected = new HashSet<string>(StarterCatalog.CarsWithEngineSound);
            var available = new HashSet<string>();
            foreach (CarData car in db.AvailableCars) available.Add(car.id);
            Assert.IsTrue(expected.SetEquals(available), "Liberados: " + string.Join(", ", available));

            foreach (CarData car in db.cars)
                Assert.AreEqual(!expected.Contains(car.id), car.locked, car.id);

            // Desde 2026-12-19 todos os carros do catálogo têm som próprio.
            Assert.AreEqual(db.cars.Count, available.Count, "Todos os carros têm som próprio");

            // Carro sem som continua no catálogo, para o save achar um carro bloqueado que já era do
            // jogador, e é trocado pelo primeiro liberado.
            GameDatabase locked = DatabaseWithLocked("voyageira_gl");
            Assert.IsNotNull(locked.GetCar("voyageira_gl"));
            Assert.AreEqual("fusqueta_1600", locked.GetAvailableCar("voyageira_gl").id);
            Assert.AreEqual("opalao_4100", locked.GetAvailableCar("opalao_4100").id);
        }

        /// <summary>Catálogo novo com alguns carros bloqueados, como se ainda não tivessem som.</summary>
        internal static GameDatabase DatabaseWithLocked(params string[] ids)
        {
            GameDatabase db = StarterCatalog.CreateDatabase();
            foreach (string id in ids) db.GetCar(id).locked = true;
            db.RebuildIndex();
            return db;
        }

        [Test]
        public void LockedRivalCar_IsReplacedByAnAvailableOne_WithTheSameDrivetrain()
        {
            GameDatabase db = DatabaseWithLocked("golzera_g4", "godzilla_gt_erre", "voyageira_gl");
            foreach (CarData car in db.cars)
            {
                CarData standIn = db.GetStandInCar(car.id);
                Assert.IsFalse(standIn.locked, car.id);
                if (!car.locked) Assert.AreSame(car, standIn, car.id);
                else if (car.Drivetrain != DrivetrainType.AWD) Assert.AreEqual(car.Drivetrain, standIn.Drivetrain, car.id);
            }

            Assert.AreEqual("kadettao_gsi", db.GetStandInCar("golzera_g4").id);
            Assert.AreEqual("porschao_nove_onze_turbo", db.GetStandInCar("godzilla_gt_erre").id);
        }

        [Test]
        public void Catalog_HasUniqueIds_AndCompleteStockCars()
        {
            GameDatabase db = TestGarage.Database;
            var ids = new HashSet<string>();
            foreach (CarData car in db.cars) Assert.IsTrue(ids.Add(car.id), "ID duplicado: " + car.id);
            foreach (PartData part in db.parts) Assert.IsTrue(ids.Add(part.id), "ID duplicado: " + part.id);
            foreach (TrackData track in db.tracks) Assert.IsTrue(ids.Add(track.id), "ID duplicado: " + track.id);

            Assert.GreaterOrEqual(db.cars.Count, 17);
            Assert.GreaterOrEqual(db.tracks.Count, 7);

            foreach (CarData car in db.cars)
            {
                CarBuild build = CarBuild.CreateStock(car, db);
                for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                {
                    var slot = (PartSlot)i;
                    if (slot == PartSlot.Turbina)
                        Assert.AreEqual(car.engine.factoryTurbo, build.HasTurbo, car.displayName);
                    else if (slot == PartSlot.Paraquedas)
                        Assert.IsFalse(build.HasParachute, car.displayName + " não sai de fábrica com paraquedas");
                    else
                        Assert.IsNotNull(build.GetPart(slot), car.displayName + " sem " + slot);
                }

                Assert.Greater(car.engine.naPeakPowerRpm, car.engine.naPeakTorqueRpm, car.displayName);
                Assert.AreEqual(car.GearCount, build.tune.gearRatios.Length);
            }
        }

        [Test]
        public void Catalog_EverySlot_HasAnOriginalPart_ExceptAspiratedTurbo()
        {
            GameDatabase db = TestGarage.Database;
            CarData aspirated = db.GetCar("golzera_quadrado_ap");
            CarData turbo = db.GetCar("lancerao_evo");
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                var slot = (PartSlot)i;
                if (slot == PartSlot.Paraquedas) continue;
                Assert.IsNotNull(db.GetStockPart(slot, turbo), "Original de " + slot);
                // A bomba de óleo passou para a lubrificação: o lugar antigo só tem a original.
                if (slot != PartSlot.BombaOleo) Assert.GreaterOrEqual(db.GetParts(slot).Count, 3, "Opções de " + slot);
            }

            Assert.IsNull(db.GetStockPart(PartSlot.Turbina, aspirated));
            // Paraquedas é opcional: não há original, só o de arrancada para comprar.
            Assert.IsNull(db.GetStockPart(PartSlot.Paraquedas, turbo));
            Assert.GreaterOrEqual(db.GetParts(PartSlot.Paraquedas).Count, 1);
        }

        [Test]
        public void Categories_ClassifyByDrivetrainAspirationAndTire()
        {
            Assert.AreEqual(RaceCategory.DA, CategoryRules.Classify(TestGarage.Build("golzera_quadrado_ap")));
            Assert.AreEqual(RaceCategory.TA, CategoryRules.Classify(TestGarage.Build("opalao_4100")));
            Assert.AreEqual(RaceCategory.DTB, CategoryRules.Classify(TestGarage.GolzeraTurbo(1f, true, "pneu_radial_largo")));
            Assert.AreEqual(RaceCategory.DTA, CategoryRules.Classify(TestGarage.GolzeraTurbo(1f, true, "pneu_slick")));
            // O pneu original do Bêeme (285 mm) passa do limite da Turbo B (275 mm).
            Assert.AreEqual(RaceCategory.TTA, CategoryRules.Classify(TestGarage.Build("beeme_m_tres")));
            Assert.AreEqual(RaceCategory.TTB, CategoryRules.Classify(TestGarage.Build("opalao_4100", "turbina_media", "pneu_drag_radial")));
            Assert.AreEqual(RaceCategory.TTA, CategoryRules.Classify(TestGarage.Build("beeme_m_tres", "pneu_slick")));
        }

        [Test]
        public void Categories_AreEnforcedOnOfficialTracks_AndFreeOnNoPrep()
        {
            CarBuild slickCar = TestGarage.GolzeraTurbo(1f, true, "pneu_slick");
            string reason;

            Assert.IsFalse(CategoryRules.CanEnter(slickCar, TestGarage.Velopark, RaceDistance.M201, RaceCategory.DTB, out reason));
            Assert.IsNotNull(reason);
            Assert.IsTrue(CategoryRules.CanEnter(slickCar, TestGarage.Velopark, RaceDistance.M201, RaceCategory.DTA, out reason));
            Assert.IsFalse(CategoryRules.CanEnter(slickCar, TestGarage.Velopark, RaceDistance.M201, RaceCategory.TTA, out reason));
            Assert.IsFalse(CategoryRules.CanEnter(slickCar, TestGarage.Velopark, RaceDistance.M201, RaceCategory.DA, out reason));
            Assert.IsFalse(CategoryRules.CanEnter(slickCar, TestGarage.Velopark, RaceDistance.M201, RaceCategory.Livre, out reason));

            TrackData reta = TestGarage.Track("reta_011");
            Assert.IsTrue(CategoryRules.CanEnter(slickCar, reta, RaceDistance.M201, RaceCategory.Livre, out reason));
            Assert.IsTrue(CategoryRules.CanEnter(TestGarage.Build("opalao_4100"), reta, RaceDistance.M201, RaceCategory.DTB, out reason));
            Assert.IsFalse(CategoryRules.CanEnter(slickCar, reta, RaceDistance.M402, RaceCategory.Livre, out reason),
                "A Reta 011 só tem 201 m");
            foreach (TrackData track in TestGarage.Database.tracks)
                Assert.IsTrue(track.redLightDisqualifies, track.displayName + ": queimou, perdeu, em qualquer pista");
        }

        [Test]
        public void Categories_NitroOnlyInTurboA()
        {
            CarBuild radialCar = TestGarage.GolzeraTurbo(1f, true, "pneu_radial_largo");
            radialCar.fuel = FuelType.Nitrometano;
            string reason;
            Assert.IsFalse(CategoryRules.IsEligible(radialCar, RaceCategory.DTB, out reason));
            Assert.IsTrue(CategoryRules.IsEligible(radialCar, RaceCategory.DTA, out reason));
            Assert.AreEqual(RaceCategory.DTA, CategoryRules.Classify(radialCar));
        }

        [Test]
        public void Categories_AllWheelDrive_OnlyRacesOnNoPrep()
        {
            string reason;
            foreach (CarData car in TestGarage.Database.cars)
            {
                if (car.Drivetrain != DrivetrainType.AWD) continue;
                CarBuild awd = CarBuild.CreateStock(car, TestGarage.Database);

                Assert.AreEqual(RaceCategory.Livre, CategoryRules.Classify(awd), car.displayName);
                Assert.IsFalse(CategoryRules.HasOfficialCategory(awd), car.displayName);
                foreach (RaceCategory category in CategoryRules.Official)
                {
                    Assert.IsFalse(CategoryRules.IsEligible(awd, category, out reason), car.displayName + " em " + category);
                    Assert.IsFalse(CategoryRules.CanEnter(awd, TestGarage.Velopark, RaceDistance.M201, category, out reason));
                    Assert.IsNotNull(reason);
                }

                Assert.IsTrue(CategoryRules.CanEnter(awd, TestGarage.Track("reta_011"), RaceDistance.M201, RaceCategory.Livre, out reason), reason);
                Assert.IsTrue(CategoryRules.CanEnter(awd, TestGarage.Track("aeroporto_abandonado"), RaceDistance.M402, RaceCategory.Livre, out reason), reason);
            }

            Assert.IsTrue(CategoryRules.HasOfficialCategory(TestGarage.Build("opalao_4100")));
            Assert.IsTrue(CategoryRules.HasOfficialCategory(TestGarage.Build("golzera_quadrado_ap")));
        }

        [Test]
        public void Tuning_LimitsDependOnInstalledParts()
        {
            CarBuild stock = TestGarage.Build("golzera_quadrado_ap");
            TuneLimits stockLimits = TuningRules.GetLimits(stock);
            Assert.IsFalse(stockLimits.canEditBoost);
            Assert.IsFalse(stockLimits.canEditTiming);
            Assert.IsFalse(stockLimits.canEditRatios);
            Assert.IsFalse(stockLimits.hasTwoStep);

            CarBuild prepared = TestGarage.Build("golzera_quadrado_ap", "miolo_forjado", "cabecote_trabalhado",
                "injecao_programavel", "turbina_media", "cambio_forjado");
            TuneLimits limits = TuningRules.GetLimits(prepared);
            // O comando trabalhado passa do que a bomba de óleo original aguenta: ela limita o giro.
            Assert.IsTrue(TuningRules.IsRevLimitedByOilPump(prepared));
            Assert.AreEqual(TuningRules.OilPumpMaxRpm(prepared), limits.safeRpm, 0.1f);
            TestGarage.InstallAll(prepared, "bomba_oleo_externa_1");
            limits = TuningRules.GetLimits(prepared);
            Assert.IsTrue(limits.canEditBoost);
            Assert.IsTrue(limits.canEditTiming);
            Assert.IsTrue(limits.canEditRatios);
            Assert.IsTrue(limits.hasTwoStep);
            Assert.AreEqual(3.0f, limits.boostMax, 0.001f);
            Assert.AreEqual(stock.car.engine.redlineRpm + 1600f, limits.safeRpm, 0.1f);

            prepared.tune.boostBar = 9f;
            prepared.tune.ignitionTimingDeg = 40f;
            prepared.tune.tirePressurePsi = 200f;
            TuningRules.ClampTune(prepared);
            Assert.AreEqual(limits.boostMax, prepared.tune.boostBar, 0.001f);
            Assert.AreEqual(TuningRules.TimingMaxDeg, prepared.tune.ignitionTimingDeg, 0.001f);
            Assert.AreEqual(TuningRules.PressureMaxPsi, prepared.tune.tirePressurePsi, 0.001f);

            Assert.IsTrue(TuningRules.HasTwoStep(TestGarage.Build("godzilla_gt_erre")), "Controle de largada de fábrica");
        }

        [Test]
        public void Build_FactoryTurbo_CannotGoOnAspiratedCar_AndRemovingTurboWorks()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap");
            string reason;
            Assert.IsFalse(build.CanInstall(TestGarage.Database.GetPart("turbina_original"), out reason));
            Assert.IsNotNull(reason);

            Assert.IsTrue(TestGarage.InstallAll(build, "turbina_pequena"));
            Assert.IsTrue(build.HasTurbo);
            Assert.Greater(build.tune.boostBar, 0f);
            build.RemoveTurbo();
            Assert.IsFalse(build.HasTurbo);
            Assert.AreEqual(0f, build.tune.boostBar, 0f);
        }

        [Test]
        public void Build_Clone_IsIndependent()
        {
            CarBuild original = TestGarage.GolzeraTurbo(1.2f, true);
            CarBuild copy = original.Clone();
            copy.tune.boostBar = 2f;
            copy.tune.gearRatios[0] = 4.5f;
            copy.SetCondition(PartSlot.Bielas, 0.2f);
            TestGarage.InstallAll(copy, "pneu_slick");

            Assert.AreEqual(1.2f, original.tune.boostBar, 0.0001f);
            Assert.AreNotEqual(4.5f, original.tune.gearRatios[0]);
            Assert.AreEqual(1f, original.GetCondition(PartSlot.Bielas), 0f);
            Assert.AreEqual(TireType.RadialSemiSlick, original.TireType);
        }

        [Test]
        public void Parts_PriceScalesWithCar_AndRepairWithDamage()
        {
            PartData forged = TestGarage.Database.GetPart("pistoes_forjados");
            CarData national = TestGarage.Database.GetCar("golzera_quadrado_ap");
            CarData imported = TestGarage.Database.GetCar("godzilla_gt_erre");
            Assert.Greater(forged.GetPrice(imported), forged.GetPrice(national) * 3);
            Assert.AreEqual(0, forged.GetRepairCost(national, 1f));
            Assert.Greater(forged.GetRepairCost(national, 0f), forged.GetRepairCost(national, 0.5f));
        }

        [Test]
        public void Fuels_TableFollowsTheDesign()
        {
            Assert.AreEqual(1.00f, FuelDatabase.Get(FuelType.GasolinaPremium).powerMultiplier, 0.0001f);
            Assert.AreEqual(1.05f, FuelDatabase.Get(FuelType.Etanol).powerMultiplier, 0.0001f);
            Assert.AreEqual(1.10f, FuelDatabase.Get(FuelType.Metanol).powerMultiplier, 0.0001f);
            Assert.AreEqual(1.45f, FuelDatabase.Get(FuelType.Nitrometano).powerMultiplier, 0.0001f);

            float previousWear = 0f;
            for (int i = 0; i < FuelDatabase.Count; i++)
            {
                FuelProperties fuel = FuelDatabase.GetByIndex(i);
                Assert.Greater(fuel.wearMultiplier, previousWear, fuel.displayName);
                previousWear = fuel.wearMultiplier;
            }

            Assert.IsTrue(FuelDatabase.Get(FuelType.Metanol).requiresProgrammableInjection);
            Assert.Greater(FuelDatabase.Get(FuelType.Metanol).flowFactor, 2f);
        }
    }
}
