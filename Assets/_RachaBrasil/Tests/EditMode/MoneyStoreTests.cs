using System.Collections.Generic;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Save;

namespace RachaBrasil.Tests
{
    /// <summary>Loja de dinheiro: pacotes pela mesma taxa e cada pagamento rendendo uma vez só.</summary>
    [TestFixture]
    public class MoneyStoreTests
    {
        [Test]
        public void PacksGoFromTenToAHundredReaisAtTheSameRate()
        {
            IReadOnlyList<MoneyPack> packs = MoneyStore.Packs;
            Assert.AreEqual(1000, packs[0].priceCents);
            Assert.AreEqual(100000, packs[0].money);
            Assert.AreEqual(10000, packs[packs.Count - 1].priceCents);
            Assert.AreEqual(1000000, packs[packs.Count - 1].money);
            for (int i = 0; i < packs.Count; i++)
            {
                Assert.AreEqual(packs[i].priceCents / 100 * MoneyStore.MoneyPerReal, packs[i].money);
                Assert.AreSame(packs[i], MoneyStore.Find(packs[i].id));
                Assert.AreSame(packs[i], MoneyStore.FindByProduct(packs[i].productId));
                Assert.AreSame(packs[i], MoneyStore.FindBySteamItem(packs[i].steamItemDef));
                StringAssert.IsMatch("^[a-z0-9_.]+$", packs[i].productId, "o Play Console só aceita minúsculas, número, _ e .");
                if (i > 0) Assert.Greater(packs[i].priceCents, packs[i - 1].priceCents);
            }
        }

        [Test]
        public void PriceLabelShowsReaisAndCents()
        {
            Assert.AreEqual("R$ 10,00", MoneyStore.PriceLabel(1000));
            Assert.AreEqual("R$ 100,00", MoneyStore.PriceLabel(10000));
            Assert.AreEqual("R$ 1.249,90", MoneyStore.PriceLabel(124990));
        }

        [Test]
        public void PaymentAddsMoneyOnceAndStaysOutOfRaceEarnings()
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            var purchases = new List<SavedPurchase>();
            MoneyPack pack = MoneyStore.Packs[0];
            int before = profile.money;

            Assert.IsTrue(MoneyStore.Record(purchases, profile, pack, "t1", false, "2026-12-19T00:00:00Z"));
            Assert.IsFalse(MoneyStore.Record(purchases, profile, pack, "t1", false, "2026-12-19T00:00:01Z"));
            Assert.IsFalse(MoneyStore.Record(purchases, profile, pack, "", false, null));

            Assert.AreEqual(before + pack.money, profile.money);
            Assert.AreEqual(pack.money, profile.stats.moneyBought);
            Assert.AreEqual(0, profile.stats.moneyEarned);
            Assert.AreEqual(1, purchases.Count);
            Assert.IsTrue(purchases[0].granted);
            Assert.AreEqual("Teste", purchases[0].playerName);
        }

        [Test]
        public void PaymentWithoutCareerWaitsForTheNextOne()
        {
            var purchases = new List<SavedPurchase>();
            MoneyPack pack = MoneyStore.Packs[1];
            Assert.IsTrue(MoneyStore.Record(purchases, null, pack, "t2", false, null));
            Assert.IsFalse(purchases[0].granted);

            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            int before = profile.money;
            Assert.AreEqual(pack.money, MoneyStore.GrantPending(purchases, profile));
            Assert.AreEqual(0, MoneyStore.GrantPending(purchases, profile));
            Assert.AreEqual(before + pack.money, profile.money);
        }

        [Test]
        public void PurchasesSurviveTheSave()
        {
            var data = new SaveData();
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            MoneyStore.Record(data.purchases, profile, MoneyStore.Packs[3], "t3", true, "2026-12-19T00:00:00Z");
            data.career = SaveMapper.ToSaved(profile);

            SaveData loaded = SaveSystem.FromJson(SaveSystem.ToJson(data));
            Assert.AreEqual(1, loaded.purchases.Count);
            Assert.IsTrue(MoneyStore.WasRecorded(loaded.purchases, "t3"));
            Assert.IsTrue(loaded.purchases[0].test);
            Assert.AreEqual(profile.money, loaded.career.money);
            Assert.AreEqual(1000000, loaded.career.stats.moneyBought);
        }

        [Test]
        public void PendingPurchasePaysThePackValueNotTheNumberInTheSave()
        {
            // Compra "pendente" escrita à mão no save, com valor inventado e com pacote que não existe.
            var purchases = new List<SavedPurchase>
            {
                new SavedPurchase { transactionId = "x1", packId = MoneyStore.Packs[0].id, money = 999999999 },
                new SavedPurchase { transactionId = "x2", packId = "pacote_inventado", money = 5000000 }
            };
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            int before = profile.money;

            Assert.AreEqual(MoneyStore.Packs[0].money, MoneyStore.GrantPending(purchases, profile));
            Assert.AreEqual(before + MoneyStore.Packs[0].money, profile.money);
            Assert.IsFalse(purchases[1].granted);
        }

        [Test]
        public void UndoneDeliveryLeavesNothingBehind_AndCanBeDeliveredAgain()
        {
            // A gravação no disco falhou depois da entrega: desfaz, e a loja reapresenta o pagamento.
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            var purchases = new List<SavedPurchase>();
            MoneyPack pack = MoneyStore.Packs[2];
            int before = profile.money;

            Assert.IsTrue(MoneyStore.Record(purchases, profile, pack, "t9", false, null));
            MoneyStore.Undo(purchases, profile, "t9");
            Assert.AreEqual(before, profile.money);
            Assert.AreEqual(0, profile.stats.moneyBought);
            Assert.AreEqual(0, purchases.Count);

            Assert.IsTrue(MoneyStore.Record(purchases, profile, pack, "t9", false, null));
            Assert.AreEqual(before + pack.money, profile.money);
        }

        [Test]
        public void MoneyIsNotKeptInMemoryAsThePlainNumber()
        {
            var profile = new PlayerProfile { money = 123456 };
            profile.money += 44;
            Assert.AreEqual(123500, profile.money);
            profile.money = -7;
            Assert.AreEqual(-7, profile.money);
            profile.money = 123500;

            System.Reflection.FieldInfo[] fields = typeof(PlayerProfile).GetFields(
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            foreach (System.Reflection.FieldInfo field in fields)
                if (field.FieldType == typeof(int))
                    Assert.AreNotEqual(123500, (int)field.GetValue(profile), "o saldo aparece puro no campo " + field.Name);

            // Editor de memória mexeu em uma das cópias para cima: vale a que ficou.
            System.Reflection.FieldInfo copy = typeof(PlayerProfile).GetField("moneyA",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            System.Reflection.FieldInfo key = typeof(PlayerProfile).GetField("keyA",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            copy.SetValue(profile, 99999999 ^ (int)key.GetValue(profile));
            Assert.AreEqual(123500, profile.money);
        }

        [Test]
        public void TestProviderNeverRepeatsATransaction()
        {
            var provider = new TestPaymentProvider();
            string first = null, second = null;
            bool paidWithoutDelivery = true;
            provider.Purchase(MoneyStore.Packs[0], r => paidWithoutDelivery = r.success);
            Assert.IsFalse(paidWithoutDelivery, "sem entrega ligada a compra não vale");

            int delivered = 0;
            provider.Deliver = (pack, id) => { delivered += pack.money; return true; };
            provider.Purchase(MoneyStore.Packs[0], r => first = r.transactionId);
            provider.Purchase(MoneyStore.Packs[0], r => second = r.transactionId);
            Assert.AreEqual(2 * MoneyStore.Packs[0].money, delivered);
            Assert.IsNotNull(first);
            Assert.AreNotEqual(first, second);
            Assert.IsFalse(new UnavailablePaymentProvider().Available);
        }
    }
}
