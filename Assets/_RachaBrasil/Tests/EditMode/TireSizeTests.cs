using System.Collections.Generic;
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
    /// <summary>Largura do pneu de arrancada: escolhida na compra, da original até a que cabe na caixa de roda.</summary>
    [TestFixture]
    public class TireSizeTests
    {
        private const string Fusca = "fusqueta_1600";   // pneu original 165 mm, cabe até 225 mm

        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        private static VehicleSpec Spec(CarBuild build)
        {
            return CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
        }

        [Test]
        public void Widths_GoFromTheStockTireToTheWheelWell_InStepsOf10()
        {
            List<float> widths = TireSizes.WidthsFor(Db.GetCar(Fusca));
            CollectionAssert.AreEqual(new[] { 165f, 175f, 185f, 195f, 205f, 215f, 225f }, widths);

            foreach (CarData car in Db.cars)
            {
                List<float> carWidths = TireSizes.WidthsFor(car);
                Assert.Greater(carWidths.Count, 1, car.id);
                Assert.GreaterOrEqual(carWidths[0], car.chassis.stockTireWidthMm, car.id);
                Assert.LessOrEqual(carWidths[carWidths.Count - 1], car.chassis.maxTireWidthMm, car.id);
                foreach (float w in carWidths) Assert.AreEqual(5f, w % 10f, car.id + " " + w);
            }
        }

        [Test]
        public void RadialAndSlick_HaveWidths_StreetTireDoesNot()
        {
            Assert.IsTrue(TireSizes.Allows(Db.GetPart("pneu_radial")));
            Assert.IsTrue(TireSizes.Allows(Db.GetPart("pneu_drag_radial")));
            Assert.IsTrue(TireSizes.Allows(Db.GetPart("pneu_slick")));
            Assert.IsFalse(TireSizes.Allows(Db.GetPart("pneu_rua")));
            Assert.IsNull(Db.GetTireSize(Db.GetPart("pneu_rua"), 185f));
            Assert.IsNull(Db.GetPart("comando_272~w:185"));
        }

        [Test]
        public void TheIdCarriesTheWidth_AndAlwaysGivesTheSameTire()
        {
            PartData slick = Db.GetPart("pneu_slick");
            PartData sized = Db.GetPart("pneu_slick~w:205");
            Assert.IsNotNull(sized);
            Assert.AreSame(sized, Db.GetPart("pneu_slick~w:205"));
            Assert.AreSame(sized, Db.GetTireSize(slick, 205f));
            Assert.AreEqual(205f, sized.tireWidthMm);
            Assert.AreSame(slick, sized.BasePart);
            Assert.IsTrue(sized.IsSizedTire);
            Assert.IsFalse(sized.IsSpecialOrder);
            Assert.AreEqual(TireType.Slick, sized.tireType);
            Assert.AreEqual(slick.basePriceBRL, sized.basePriceBRL, "Mudar a largura não muda o preço.");
            StringAssert.Contains("205 mm", sized.displayName);
        }

        [Test]
        public void ChosenWidth_IsTheWidthTheCarRunsOn_AndWiderGripsMoreButRollsHarder()
        {
            CarBuild narrow = TestGarage.Build(Fusca, "pneu_slick~w:165");
            CarBuild wide = TestGarage.Build(Fusca, "pneu_slick~w:225");
            VehicleSpec n = Spec(narrow), w = Spec(wide);
            Assert.AreEqual(165f, n.tireWidthMm, 0.01f);
            Assert.AreEqual(225f, w.tireWidthMm, 0.01f);
            Assert.Greater(w.muPeak, n.muPeak);
            Assert.Greater(w.rollingResistance, n.rollingResistance);
            Assert.Greater(w.driveWheelInertia, n.driveWheelInertia);
        }

        [Test]
        public void TooWide_DoesNotFitTheWheelWell()
        {
            CarBuild build = CarBuild.CreateStock(Db.GetCar(Fusca), Db);
            string reason;
            Assert.IsFalse(build.CanInstall(Db.GetPart("pneu_drag_radial~w:255"), out reason));
            StringAssert.Contains("225 mm", reason);
            Assert.IsTrue(build.CanInstall(Db.GetPart("pneu_drag_radial~w:225"), out reason), reason);
            // O slick vai até 10 polegadas, e não passa disso.
            Assert.IsFalse(build.CanInstall(Db.GetPart("pneu_slick~w:265"), out reason));
            StringAssert.Contains("255 mm", reason);
        }

        [Test]
        public void Slick_GoesUpTo10Inches_InAnyCar()
        {
            PartData slick = Db.GetPart("pneu_slick");
            PartData radial = Db.GetPart("pneu_drag_radial");
            foreach (CarData car in Db.cars)
            {
                List<float> widths = TireSizes.WidthsFor(car, slick);
                float widest = widths[widths.Count - 1];
                Assert.AreEqual(Mathf.Max(TireSizes.SlickMaxWidthMm, TireSizes.WidthsFor(car)[TireSizes.WidthsFor(car).Count - 1]), widest, car.id);
                Assert.GreaterOrEqual(widest, 255f, car.id);
                // O slick do catálogo vem no mais largo; o radial continua na caixa de roda.
                Assert.AreEqual(TireSizes.MaxFor(car, slick), TireSizes.WidthMm(slick, car), car.id);
                Assert.LessOrEqual(TireSizes.WidthMm(radial, car), car.chassis.maxTireWidthMm, car.id);
            }

            // O Gol (caixa de 225 mm) monta o slick de 10" e anda nele.
            CarBuild gol = TestGarage.Build("golzera_quadrado_ap", "pneu_slick~w:255");
            string reason;
            Assert.IsTrue(gol.CanInstall(Db.GetPart("pneu_slick~w:255"), out reason), reason);
            Assert.AreEqual(255f, Spec(gol).tireWidthMm);
            StringAssert.Contains("10\"", Db.GetPart("pneu_slick~w:255").displayName);
        }

        [Test]
        public void TenInchSlick_GripsMore_ThanTheWheelWellOne()
        {
            float narrow = Spec(TestGarage.Build("golzera_quadrado_ap", "pneu_slick~w:225")).muPeak;
            float wide = Spec(TestGarage.Build("golzera_quadrado_ap", "pneu_slick~w:255")).muPeak;
            Assert.AreEqual(Mathf.Pow(255f / 225f, PhysicsConstants.SlickWidthExponent), wide / narrow, 0.001f);
        }

        [Test]
        public void SlickStaysForbiddenInRadialClasses_InAnyWidth()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.0f, true, "pneu_slick~w:185");
            string reason;
            Assert.IsFalse(CategoryRules.IsEligible(build, RaceCategory.DTB, out reason));
            Assert.IsTrue(CategoryRules.IsEligible(build, RaceCategory.DTA, out reason), reason);

            build = TestGarage.GolzeraTurbo(1.0f, true, "pneu_drag_radial~w:225");
            Assert.IsTrue(CategoryRules.IsEligible(build, RaceCategory.DTB, out reason), reason);
        }

        [Test]
        public void Workshop_SellsEachWidth_AtTheSamePrice_AndKeepsTheOldTireStored()
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            CarBuild build = CarBuild.CreateStock(Db.GetCar(Fusca), Db);
            profile.garage.Add(build);
            profile.activeCarInstanceId = build.instanceId;
            profile.money = 50000;
            var workshop = new TuningManager(Db, build, profile, TestGarage.Velopark, RaceDistance.M201);

            PartData radial = Db.GetPart("pneu_drag_radial");
            PartOffer offer = workshop.GetOffers(PartSlot.Pneus).Find(o => o.part == radial);
            Assert.IsTrue(offer.allowsTireWidth);
            Assert.IsFalse(workshop.GetOffers(PartSlot.Pneus).Find(o => o.part.id == "pneu_rua").allowsTireWidth);

            // A largura padrão do catálogo é o próprio pneu do catálogo.
            float standard = TireSizes.Nearest(build.car, workshop.GetTireWidth(radial));
            Assert.AreSame(radial, workshop.GetTireSize(radial, standard));

            PartData narrow = workshop.GetTireSize(radial, 175f);
            Assert.AreNotSame(radial, narrow);
            string reason;
            Assert.IsTrue(workshop.BuyOrInstall(narrow, out reason), reason);
            Assert.AreEqual(50000 - radial.GetPrice(build.car), profile.money);
            Assert.AreEqual(175f, Spec(build).tireWidthMm, 0.01f);

            Assert.IsTrue(workshop.BuyOrInstall(workshop.GetTireSize(radial, 215f), out reason), reason);
            PartOffer stored = workshop.GetOffer(narrow);
            Assert.IsTrue(stored.stored);
            Assert.AreEqual(0, stored.price);
        }

        [Test]
        public void Save_KeepsTheWidth()
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            CarBuild build = TestGarage.Build(Fusca, "pneu_slick~w:205");
            profile.garage.Add(build);
            profile.activeCarInstanceId = build.instanceId;
            profile.Store(build.instanceId, Db.GetPart("pneu_radial~w:175"), 0.6f);

            string json = JsonUtility.ToJson(SaveMapper.ToSaved(profile));
            PlayerProfile loaded = SaveMapper.ToProfile(JsonUtility.FromJson<SavedCareer>(json), Db);
            CarBuild car = loaded.ActiveCar;

            Assert.AreSame(Db.GetPart("pneu_slick~w:205"), car.GetPart(PartSlot.Pneus));
            Assert.AreEqual(205f, Spec(car).tireWidthMm, 0.01f);
            Assert.IsNotNull(loaded.FindStored(car.instanceId, Db.GetPart("pneu_radial~w:175")));
        }
    }
}
