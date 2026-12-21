using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Save;
using UnityEngine;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Loja de usados: carros de até um degrau acima, com problema em poucas peças para andar como os novos
    /// do degrau; o conserto dessas peças cabe no que sobra e devolve o carro ao que ele rende de verdade.
    /// </summary>
    [TestFixture]
    public class UsedCarLotTests
    {
        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        private static CareerManager NewCareer()
        {
            return new CareerManager(Db, CareerManager.CreateNewProfile("Teste"));
        }

        [Test]
        public void LotIsTheSameForTheSameCareerBatchAndTier()
        {
            CareerManager career = NewCareer();
            TrackData track = career.UsedLotReferenceTrack;
            UsedCarLotStock a = UsedCarLot.Generate(Db, 1, 0, UsedCarLot.StableHash("Teste"), track);
            UsedCarLotStock b = UsedCarLot.Generate(Db, 1, 0, UsedCarLot.StableHash("Teste"), track);
            Assert.AreEqual(a.listings.Count, b.listings.Count);
            for (int i = 0; i < a.listings.Count; i++)
            {
                Assert.AreEqual(a.listings[i].Car.id, b.listings[i].Car.id);
                Assert.AreEqual(a.listings[i].price, b.listings[i].price);
                Assert.AreEqual(a.listings[i].predictedTime, b.listings[i].predictedTime, 1e-4f);
            }
        }

        [Test]
        public void UsedCarsRunLikeTheNewCarsOfTheTierAndRepairBringsThemBack()
        {
            CareerManager career = NewCareer();
            for (int batch = 0; batch < 4; batch++)
            {
                UsedCarLotStock lot = UsedCarLot.Generate(Db, 1, batch, UsedCarLot.StableHash("Teste"), career.UsedLotReferenceTrack);
                Assert.Greater(lot.listings.Count, 0, "leva " + batch);
                Assert.Greater(lot.newSlowest, lot.newFastest);
                foreach (UsedCarListing listing in lot.listings)
                {
                    string label = listing.Car.id + " (leva " + batch + ")";
                    Assert.LessOrEqual(listing.Car.careerTier, 2, label);
                    // Nunca mais rápido que os novos do degrau (com a folga da calibragem), nem que ele mesmo novo.
                    Assert.GreaterOrEqual(listing.predictedTime, lot.newFastest - UsedCarLot.FitToleranceSec - 0.01f, label);
                    Assert.Greater(listing.predictedTime, listing.repairedTime, label);
                    Assert.LessOrEqual(listing.riskPerRun, UsedCarLot.MaxRiskPerRun + 1e-4f, label);
                    Assert.Greater(listing.repairCost, 0, label);

                    // Problema em poucas peças; o resto só com o uso normal.
                    Assert.That(listing.problemSlots.Count, Is.InRange(1, UsedCarLot.MaxProblemParts), label);
                    for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                        if (!listing.problemSlots.Contains((PartSlot)i))
                            Assert.GreaterOrEqual(listing.build.GetCondition((PartSlot)i), UsedCarLot.HealthyMinCondition - 1e-4f,
                                label + " " + (PartSlot)i);
                    Assert.LessOrEqual(listing.problemRepairCost, listing.price * UsedCarLot.MaxProblemRepairShare + 1f, label);

                    // Aspirado não tem turbo para gastar: o grupo do turbo vem inteiro e não entra na revisão.
                    if (!listing.build.HasTurbo)
                        for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                            if (((PartSlot)i).Group() == PartGroup.Turbo)
                                Assert.AreEqual(1f, listing.build.GetCondition((PartSlot)i), label + " " + (PartSlot)i);

                    // Consertando só as peças com problema, o carro anda o tempo prometido e fica longe de quebrar.
                    CarBuild repaired = listing.build.Clone();
                    int cost = 0;
                    foreach (PartSlot slot in listing.problemSlots)
                    {
                        cost += repaired.GetRepairCost(slot);
                        repaired.Repair(slot);
                    }

                    Assert.AreEqual(listing.problemRepairCost, cost, label);
                    Assert.AreEqual(listing.repairedTime, UsedCarLot.PredictTime(repaired, lot.track, lot.distance), 0.02f, label);
                    Assert.LessOrEqual(CarPhysicsCalculator.Evaluate(repaired, lot.track, lot.distance).breakdown.totalRisk,
                        UsedCarLot.MaxRiskPerRun + 1e-4f, label);
                }
            }
        }

        [Test]
        public void FirstSpotOfTheStartingLotIsACarFromTheTierAboveThatFitsTheStartingMoney()
        {
            CareerManager career = NewCareer();
            UsedCarLotStock lot = career.GetUsedLot();
            UsedCarListing first = lot.listings[0];
            Assert.AreEqual(0, first.index);
            Assert.AreEqual(2, first.Car.careerTier, first.Car.id);
            // Cabe no dinheiro do começo já com o conserto das peças com problema.
            Assert.LessOrEqual(first.price + first.problemRepairCost, EconomyRules.StartingMoney - UsedCarLot.OpportunityReserve);

            string reason;
            Assert.IsFalse(career.CanBuyCar(first.Car, out reason), "a concessionária ainda não vende o carro novo");
            Assert.IsTrue(career.CanBuyUsed(first, out reason), reason);
        }

        [Test]
        public void BuyingAUsedCarKeepsItsWearAndTakesItOffTheLot()
        {
            CareerManager career = NewCareer();
            UsedCarListing listing = career.GetUsedLot().listings[0];
            int moneyBefore = career.Profile.money;

            string reason;
            CarBuild bought = career.BuyUsed(listing, out reason);
            Assert.IsNotNull(bought, reason);
            Assert.AreEqual(moneyBefore - listing.price, career.Profile.money);
            Assert.AreSame(bought, career.Profile.ActiveCar);
            Assert.AreNotEqual(listing.build.instanceId, bought.instanceId);
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                Assert.AreEqual(listing.build.GetCondition((PartSlot)i), bought.GetCondition((PartSlot)i), 1e-5f);
            Assert.AreEqual(listing.repairCost, bought.GetTotalRepairCost());

            foreach (UsedCarListing other in career.GetUsedLot().listings)
                Assert.AreNotEqual(listing.index, other.index);
            Assert.IsFalse(career.CanBuyUsed(listing, out reason));
            Assert.IsNull(career.BuyUsed(listing, out reason));

            // Revender na hora não dá lucro.
            Assert.LessOrEqual(career.GetSaleValue(bought), listing.price);
        }

        [Test]
        public void CannotBuyWithoutMoney()
        {
            CareerManager career = NewCareer();
            UsedCarListing listing = career.GetUsedLot().listings[0];
            career.Profile.money = listing.price - 10;
            string reason;
            Assert.IsFalse(career.CanBuyUsed(listing, out reason));
            StringAssert.Contains("Faltam", reason);
        }

        [Test]
        public void LotChangesEveryFewRacesAndSoldSpotsComeBackWithTheNewBatch()
        {
            CareerManager career = NewCareer();
            string reason;
            UsedCarListing listing = career.GetUsedLot().listings[0];
            Assert.IsNotNull(career.BuyUsed(listing, out reason), reason);
            Assert.AreEqual(UsedCarLot.ListingsPerBatch - 1, career.GetUsedLot().listings.Count);

            career.Profile.stats.races = UsedCarLot.RacesPerRefresh - 1;
            Assert.AreEqual(1, career.UsedLotRacesUntilRefresh);
            Assert.AreEqual(UsedCarLot.ListingsPerBatch - 1, career.GetUsedLot().listings.Count);

            career.Profile.stats.races = UsedCarLot.RacesPerRefresh;
            Assert.AreEqual(UsedCarLot.ListingsPerBatch, career.GetUsedLot().listings.Count);
            Assert.AreEqual(1, career.Profile.usedLotBatch);
            Assert.AreEqual(0, career.Profile.usedLotSold.Count);
        }

        [Test]
        public void SaveKeepsTheUsedCarWearAndTheSoldSpots()
        {
            CareerManager career = NewCareer();
            string reason;
            UsedCarListing listing = career.GetUsedLot().listings[0];
            CarBuild bought = career.BuyUsed(listing, out reason);
            Assert.IsNotNull(bought, reason);

            var data = new SaveData { career = SaveMapper.ToSaved(career.Profile) };
            SaveData loaded = SaveSystem.FromJson(SaveSystem.ToJson(data));
            PlayerProfile profile = SaveMapper.ToProfile(loaded.career, Db);
            CarBuild restored = profile.FindCar(bought.instanceId);
            Assert.IsNotNull(restored);
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                Assert.AreEqual(bought.GetCondition((PartSlot)i), restored.GetCondition((PartSlot)i), 1e-4f, ((PartSlot)i).ToString());
            Assert.AreEqual(career.Profile.usedLotBatch, profile.usedLotBatch);
            CollectionAssert.AreEqual(career.Profile.usedLotSold, profile.usedLotSold);

            var reloaded = new CareerManager(Db, profile);
            foreach (UsedCarListing other in reloaded.GetUsedLot().listings)
                Assert.AreNotEqual(listing.index, other.index);
        }

        [Test]
        public void BrokenUsedCarCannotRaceUntilTheBrokenPartIsRepaired()
        {
            CareerManager career = NewCareer();
            UsedCarListing broken = null;
            for (int batch = 0; batch < 12 && broken == null; batch++)
            {
                UsedCarLotStock lot = UsedCarLot.Generate(Db, 1, batch, UsedCarLot.StableHash("Teste"), career.UsedLotReferenceTrack);
                foreach (UsedCarListing listing in lot.listings)
                    if (listing.hasBrokenPart)
                    {
                        broken = listing;
                        break;
                    }
            }

            Assert.IsNotNull(broken, "nenhum carro parado em 12 levas");
            Assert.IsTrue(broken.build.HasBrokenPart);
            Assert.AreEqual(0f, broken.build.GetCondition(broken.brokenSlot));
            Assert.Greater(broken.brokenRepairCost, 0);

            CarBuild fixedCar = broken.build.Clone();
            fixedCar.Repair(broken.brokenSlot);
            Assert.IsFalse(fixedCar.HasBrokenPart);
            Assert.AreEqual(broken.predictedTime, UsedCarLot.PredictTime(fixedCar, career.UsedLotReferenceTrack, RaceDistance.M201), 1e-3f);
        }
    }
}
