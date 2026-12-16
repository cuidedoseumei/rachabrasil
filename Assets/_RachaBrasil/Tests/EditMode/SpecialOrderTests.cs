using System.Reflection;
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
    /// <summary>Special order: peça sob medida, +60%, entregue na hora, medidas guardadas no ID.</summary>
    [TestFixture]
    public class SpecialOrderTests
    {
        private const string Car = "golzera_quadrado_ap";

        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        private static VehicleSpec Spec(CarBuild build)
        {
            return CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
        }

        private static float PeakPower(CarBuild build)
        {
            return CarPhysicsCalculator.ComputeDyno(Spec(build)).peakPowerCv;
        }

        [Test]
        public void OnlyTheSixComponents_AndNeverTheOriginalPart()
        {
            Assert.IsTrue(SpecialOrders.Allows(Db.GetPart("pistoes_forjados")));
            Assert.IsTrue(SpecialOrders.Allows(Db.GetPart("virabrequim_billet")));
            Assert.IsTrue(SpecialOrders.Allows(Db.GetPart("cabecote_cnc")));
            Assert.IsTrue(SpecialOrders.Allows(Db.GetPart("comando_272")));
            Assert.IsTrue(SpecialOrders.Allows(Db.GetPart("turbina_057")));
            Assert.IsTrue(SpecialOrders.Allows(Db.GetPart("bicos_80")));

            Assert.IsFalse(SpecialOrders.Allows(Db.GetPart("comando_original")));
            Assert.IsFalse(SpecialOrders.Allows(Db.GetPart("turbina_original")));
            Assert.IsFalse(SpecialOrders.Allows(Db.GetPart("bicos_originais")));
            Assert.IsFalse(SpecialOrders.Allows(Db.GetPart("cambio_forjado")), "Câmbio forjado já libera as relações");
            Assert.IsFalse(SpecialOrders.Allows(Db.GetPart("bielas_billet")));
        }

        [Test]
        public void Price_IsTheBasePlusSixtyPercent()
        {
            PartData basePart = Db.GetPart("comando_272");
            PartData custom = Db.GetSpecialOrder(basePart, 6f, 0f);
            Assert.AreEqual(Mathf.RoundToInt(basePart.basePriceBRL * 1.6f), custom.basePriceBRL);
            CarData car = Db.GetCar(Car);
            Assert.AreEqual(basePart.GetPrice(car) * 1.6f, custom.GetPrice(car), 10f);
        }

        [Test]
        public void SameMeasures_GiveTheSamePart_AndTheIdCarriesThem()
        {
            PartData basePart = Db.GetPart("comando_272");
            PartData custom = Db.GetSpecialOrder(basePart, 5.2f, 0f); // encaixa em 6°
            Assert.AreEqual("comando_272~so:6:0", custom.id);
            Assert.AreSame(custom, Db.GetSpecialOrder(basePart, 6f, 0f));
            Assert.AreSame(custom, Db.GetPart("comando_272~so:6:0"));
            Assert.AreSame(basePart, custom.BasePart);
            Assert.AreEqual(278f, custom.camDurationDeg);
            Assert.IsNull(Db.GetPart("comando_272~so:lixo"));
            Assert.IsNull(Db.GetPart("comando_original~so:6:0"), "Original não tem sob medida");
        }

        [Test]
        public void ZeroMeasures_CopyEveryNumberOfTheBase()
        {
            PartData basePart = Db.GetPart("turbina_057");
            PartData copy = SpecialOrders.Create(basePart, 0f, 0f);
            foreach (FieldInfo field in typeof(PartData).GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (field.Name == "id" || field.Name == "displayName" || field.Name == "description" ||
                    field.Name == "basePriceBRL" || field.Name == "specialOrder") continue;
                Assert.AreEqual(field.GetValue(basePart), field.GetValue(copy), field.Name);
            }
        }

        [Test]
        public void LongerCam_MorePowerUpTop_LessDownLow()
        {
            CarBuild baseCam = TestGarage.Build(Car, "comando_284");
            CarBuild longer = TestGarage.Build(Car, "comando_284~so:8:0");
            VehicleSpec a = Spec(baseCam), b = Spec(longer);
            Assert.Greater(b.peakPowerRpm, a.peakPowerRpm);
            Assert.Greater(b.lowEndDeficit, a.lowEndDeficit);
            Assert.Greater(b.airflowMult, a.airflowMult);
        }

        [Test]
        public void Stroker_MoreDisplacementAndTorque_LessSafeRpm()
        {
            CarBuild stock = TestGarage.Build(Car, "virabrequim_forjado");
            CarBuild stroker = TestGarage.Build(Car, "virabrequim_forjado~so:6:0");
            VehicleSpec a = Spec(stock), b = Spec(stroker);
            Assert.Greater(b.displacementL, a.displacementL * 1.05f);
            Assert.Greater(b.peakTorqueKgfmNa, a.peakTorqueKgfmNa * 1.05f);
            Assert.AreEqual(TuningRules.GetSafeRpm(stock) - 6f * SpecialOrders.StrokeRpmPerMm, TuningRules.GetSafeRpm(stroker), 1f);

            CarBuild shortStroke = TestGarage.Build(Car, "virabrequim_forjado~so:-4:0");
            Assert.Less(Spec(shortStroke).displacementL, a.displacementL);
        }

        [Test]
        public void Pistons_CompressionTradesTorqueForBoost()
        {
            CarBuild baseBuild = TestGarage.Build(Car, "pistoes_forjados");
            CarBuild high = TestGarage.Build(Car, "pistoes_forjados~so:1.5:0");
            CarBuild low = TestGarage.Build(Car, "pistoes_forjados~so:-2:0");
            VehicleSpec a = Spec(baseBuild), h = Spec(high), l = Spec(low);

            Assert.Greater(h.peakTorqueKgfmNa, a.peakTorqueKgfmNa);
            Assert.Greater(h.knockBaseDeg, a.knockBaseDeg);
            Assert.Less(l.peakTorqueKgfmNa, a.peakTorqueKgfmNa);
            Assert.Greater(Db.GetPart("pistoes_forjados~so:-2:0").boostToleranceMult,
                Db.GetPart("pistoes_forjados").boostToleranceMult, "Taxa baixa aguenta mais pressão");

            CarBuild oversize = TestGarage.Build(Car, "pistoes_forjados~so:0:1");
            Assert.Greater(Spec(oversize).displacementL, a.displacementL);
        }

        [Test]
        public void BiggerTurboWheel_FlowsMore_ButSpoolsLater()
        {
            PartData basePart = Db.GetPart("turbina_057");
            PartData bigger = Db.GetSpecialOrder(basePart, 3f, 1f);
            Assert.Greater(bigger.turboFlowCapacityCv, basePart.turboFlowCapacityCv);
            Assert.Greater(bigger.turboMaxBoostBar, basePart.turboMaxBoostBar);
            Assert.Greater(bigger.turboFullSpoolFlow, basePart.turboFullSpoolFlow);
        }

        [Test]
        public void Injectors_FlowWhatWasOrdered()
        {
            PartData custom = Db.GetPart("bicos_80~so:15:0");
            Assert.AreEqual(95f, custom.injectorLbPerHour);
            EngineSpec engine = Db.GetCar(Car).engine;
            Assert.Greater(custom.InjectorFlowCv(engine), Db.GetPart("bicos_80").InjectorFlowCv(engine));
        }

        [Test]
        public void Workshop_BuysAndInstallsRightAway_AndChargesTheExtra()
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            CarBuild build = CarBuild.CreateStock(Db.GetCar(Car), Db);
            profile.garage.Add(build);
            profile.activeCarInstanceId = build.instanceId;
            profile.money = 50000;
            var workshop = new TuningManager(Db, build, profile, TestGarage.Velopark, RaceDistance.M201);

            PartData basePart = Db.GetPart("comando_272");
            int price = workshop.GetSpecialOrderPrice(basePart);
            Assert.AreEqual(basePart.GetPrice(build.car) * 1.6f, price, 10f);

            string reason;
            Assert.IsTrue(workshop.BuySpecialOrder(basePart, 4f, 0f, out reason), reason);
            PartData custom = build.GetPart(PartSlot.Comando);
            Assert.IsTrue(custom.IsSpecialOrder);
            Assert.AreEqual(50000 - price, profile.money);

            // A vitrine mostra a sob medida logo depois da base, como montada.
            var offers = workshop.GetOffers(PartSlot.Comando);
            int baseIndex = offers.FindIndex(o => o.part == basePart);
            Assert.AreSame(custom, offers[baseIndex + 1].part);
            Assert.IsTrue(offers[baseIndex + 1].installed);
            Assert.IsFalse(offers[baseIndex + 1].allowsSpecialOrder);
            Assert.IsTrue(offers[baseIndex].allowsSpecialOrder);

            // Trocando, a sob medida fica guardada e continua na vitrine (montar de novo é de graça).
            Assert.IsTrue(workshop.BuyOrInstall(Db.GetPart("comando_original"), out reason), reason);
            offers = workshop.GetOffers(PartSlot.Comando);
            PartOffer stored = offers.Find(o => o.part == custom);
            Assert.IsNotNull(stored);
            Assert.IsTrue(stored.stored);
            Assert.AreEqual(0, stored.price);
        }

        [Test]
        public void Save_KeepsTheMeasures()
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            CarBuild build = TestGarage.Build(Car, "virabrequim_billet~so:8:0", "comando_296~so:-4:0");
            profile.garage.Add(build);
            profile.activeCarInstanceId = build.instanceId;
            profile.Store(build.instanceId, Db.GetPart("pistoes_forjados~so:-1:0.5"), 0.8f);

            string json = JsonUtility.ToJson(SaveMapper.ToSaved(profile));
            PlayerProfile loaded = SaveMapper.ToProfile(JsonUtility.FromJson<SavedCareer>(json), Db);
            CarBuild car = loaded.ActiveCar;

            Assert.AreSame(Db.GetPart("virabrequim_billet~so:8:0"), car.GetPart(PartSlot.Virabrequim));
            Assert.AreSame(Db.GetPart("comando_296~so:-4:0"), car.GetPart(PartSlot.Comando));
            Assert.AreEqual(Spec(build).displacementL, Spec(car).displacementL, 1e-5f);
            Assert.IsNotNull(loaded.FindStored(car.instanceId, Db.GetPart("pistoes_forjados~so:-1:0.5")));
        }

        private static int CountSpecialOrders(CarBuild build)
        {
            int count = 0;
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                PartData part = build.GetPart((PartSlot)i);
                if (part != null && part.IsSpecialOrder) count++;
            }

            return count;
        }

        private static CarBuild ShelfRival(string carId, CarPrep prep, EventClass eventClass)
        {
            CarBuild build = CarBuild.CreateStock(Db.GetCar(carId), Db);
            BuildPresets.Apply(Db, build, prep, eventClass);
            BuildPresets.TuneLaunch(build, TestGarage.Velopark);
            if (BuildPresets.TuneTiming(build, TestGarage.Velopark)) BuildPresets.TuneLaunch(build, TestGarage.Velopark);
            return build;
        }

        [Test]
        public void Rivals_OrderSpecialParts_AndGetFaster_WithoutMuchMoreRisk()
        {
            foreach (CarPrep prep in new[] { CarPrep.AspiradoForte, CarPrep.Bolido })
            {
                EventClass eventClass = prep == CarPrep.Bolido ? EventClass.TurboSlick : EventClass.Aspirado;
                CarBuild shelf = ShelfRival(Car, prep, eventClass);
                CarBuild rival = BuildPresets.Create(Db, Db.GetCar(Car), prep, eventClass, TestGarage.Velopark);
                Assert.Greater(CountSpecialOrders(rival), 0, prep.ToString());

                PerformanceSummary a = CarPhysicsCalculator.Evaluate(shelf, TestGarage.Velopark, RaceDistance.M201);
                PerformanceSummary b = CarPhysicsCalculator.Evaluate(rival, TestGarage.Velopark, RaceDistance.M201);
                Assert.Less(b.predictedRun.elapsedTime, a.predictedRun.elapsedTime, prep.ToString());
                Assert.LessOrEqual(b.breakdown.totalRisk, a.breakdown.totalRisk + 2f * BuildPresets.SpecialOrderMaxAddedRisk, prep.ToString());
            }
        }

        [Test]
        public void Rivals_PickTheSameMeasures_EveryTime()
        {
            CarBuild a = BuildPresets.Create(Db, Db.GetCar(Car), CarPrep.Bolido, EventClass.TurboSlick, TestGarage.Velopark);
            CarBuild b = BuildPresets.Create(Db, Db.GetCar(Car), CarPrep.Bolido, EventClass.TurboSlick, TestGarage.Velopark);
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                Assert.AreSame(a.GetPart((PartSlot)i), b.GetPart((PartSlot)i), ((PartSlot)i).ToString());
        }

        [Test]
        public void WithoutATrack_AndInThePlayersShortcut_NothingIsOrdered()
        {
            Assert.AreEqual(0, CountSpecialOrders(BuildPresets.Create(Db, Db.GetCar(Car), CarPrep.Bolido, EventClass.TurboSlick)));
            Assert.AreEqual(0, CountSpecialOrders(ShelfRival(Car, CarPrep.Bolido, EventClass.TurboSlick)));
            Assert.AreEqual(0, CountSpecialOrders(BuildPresets.Create(Db, Db.GetCar(Car), CarPrep.Original, EventClass.Livre,
                TestGarage.Velopark)));
        }

        [Test]
        public void Summary_DescribesTheMeasures()
        {
            CarData car = Db.GetCar(Car);
            Assert.AreEqual("Duração 278°", SpecialOrders.Summary(Db.GetPart("comando_272~so:6:0"), car));
            StringAssert.Contains("+1,0 ponto", SpecialOrders.Summary(Db.GetPart("pistoes_forjados~so:1:0"), car));
            StringAssert.Contains("Comando 272° sob medida p/ APzão 1.8", Db.GetPart("comando_272~so:6:0").DisplayNameFor(car));
        }
    }
}
