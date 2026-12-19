using System;
using System.Collections.Generic;
using System.Globalization;

namespace RachaBrasil.Career
{
    /// <summary>Um pacote de dinheiro do jogo, vendido por dinheiro de verdade.</summary>
    public sealed class MoneyPack
    {
        /// <summary>ID interno, gravado no save.</summary>
        public string id;

        /// <summary>ID do produto na loja da plataforma (Google Play, App Store...).</summary>
        public string productId;

        public string name;

        /// <summary>Quanto dinheiro do jogo o pacote dá.</summary>
        public int money;

        /// <summary>Preço em centavos de real.</summary>
        public int priceCents;
    }

    /// <summary>Uma compra de pacote, gravada no save para o mesmo pagamento nunca render duas vezes.</summary>
    [Serializable]
    public sealed class SavedPurchase
    {
        public string transactionId;
        public string packId;
        public int money;
        public int priceCents;
        public string purchasedAtUtc;

        /// <summary>Falso enquanto o dinheiro não entrou em nenhuma carreira (pagou sem carreira aberta).</summary>
        public bool granted;

        /// <summary>Nome do piloto da carreira que recebeu.</summary>
        public string playerName;

        /// <summary>Compra de build de teste: nada foi cobrado.</summary>
        public bool test;
    }

    /// <summary>
    /// A loja de dinheiro: o jogo é de graça e a renda vem daqui. Todos os pacotes saem pela mesma
    /// taxa, <see cref="MoneyPerReal"/> de dinheiro do jogo por real.
    /// </summary>
    public static class MoneyStore
    {
        public const int MoneyPerReal = 10000;

        private static readonly MoneyPack[] packs =
        {
            Pack("dinheiro_100k", "Troco do racha", 10),
            Pack("dinheiro_250k", "Caixa da oficina", 25),
            Pack("dinheiro_500k", "Patrocínio", 50),
            Pack("dinheiro_1m", "Mala cheia", 100)
        };

        public static IReadOnlyList<MoneyPack> Packs
        {
            get { return packs; }
        }

        private static MoneyPack Pack(string id, string name, int priceReais)
        {
            return new MoneyPack
            {
                id = id,
                productId = "com.rachabrasil." + id,
                name = name,
                money = priceReais * MoneyPerReal,
                priceCents = priceReais * 100
            };
        }

        public static MoneyPack Find(string id)
        {
            for (int i = 0; i < packs.Length; i++)
                if (packs[i].id == id) return packs[i];
            return null;
        }

        /// <summary>Preço em dinheiro de verdade: "R$ 10,00".</summary>
        public static string PriceLabel(int priceCents)
        {
            return EconomyRules.Money(priceCents / 100) + "," + (priceCents % 100).ToString("00", CultureInfo.InvariantCulture);
        }

        public static bool WasRecorded(List<SavedPurchase> purchases, string transactionId)
        {
            return Find(purchases, transactionId) != null;
        }

        private static SavedPurchase Find(List<SavedPurchase> purchases, string transactionId)
        {
            if (purchases == null || string.IsNullOrEmpty(transactionId)) return null;
            for (int i = 0; i < purchases.Count; i++)
                if (purchases[i] != null && purchases[i].transactionId == transactionId) return purchases[i];
            return null;
        }

        /// <summary>
        /// Registra um pagamento confirmado e põe o dinheiro na carreira. Sem carreira aberta
        /// (<paramref name="profile"/> nulo) a compra fica pendente e entra na próxima que abrir
        /// (<see cref="GrantPending"/>). Retorna falso, sem mudar nada, se o pagamento já estava
        /// registrado ou não tem identificação.
        /// </summary>
        public static bool Record(List<SavedPurchase> purchases, PlayerProfile profile, MoneyPack pack, string transactionId,
            bool test, string utcNow)
        {
            if (purchases == null || pack == null || string.IsNullOrEmpty(transactionId)) return false;
            if (Find(purchases, transactionId) != null) return false;

            var purchase = new SavedPurchase
            {
                transactionId = transactionId,
                packId = pack.id,
                money = pack.money,
                priceCents = pack.priceCents,
                purchasedAtUtc = utcNow,
                test = test
            };
            purchases.Add(purchase);
            if (profile != null) Grant(purchase, profile);
            return true;
        }

        /// <summary>Entrega à carreira as compras pagas que ainda não entraram em nenhuma. Retorna o total entregue.</summary>
        public static int GrantPending(List<SavedPurchase> purchases, PlayerProfile profile)
        {
            if (purchases == null || profile == null) return 0;
            int total = 0;
            for (int i = 0; i < purchases.Count; i++)
            {
                SavedPurchase purchase = purchases[i];
                if (purchase == null || purchase.granted || purchase.money <= 0) continue;
                Grant(purchase, profile);
                total += purchase.money;
            }

            return total;
        }

        private static void Grant(SavedPurchase purchase, PlayerProfile profile)
        {
            profile.money += purchase.money;
            profile.stats.moneyBought += purchase.money;
            purchase.granted = true;
            purchase.playerName = profile.playerName;
        }
    }

    public sealed class PaymentResult
    {
        public bool success;

        /// <summary>Identificação única do pagamento, dada por quem cobrou.</summary>
        public string transactionId;

        /// <summary>Por que não deu certo (cancelou, cartão recusado...), para mostrar ao jogador.</summary>
        public string error;
    }

    /// <summary>
    /// Quem cobra de verdade: a loja da plataforma (Google Play, App Store) ou um meio de pagamento
    /// próprio. O jogo só conhece esta interface.
    /// </summary>
    public interface IPaymentProvider
    {
        /// <summary>Falso quando o build não tem como cobrar: a aba mostra os pacotes, sem vender.</summary>
        bool Available { get; }

        /// <summary>Verdadeiro quando a compra é de mentira (build de teste): nada é cobrado.</summary>
        bool IsTest { get; }

        void Purchase(MoneyPack pack, Action<PaymentResult> done);
    }

    /// <summary>Build de teste: a compra dá certo na hora e não cobra nada.</summary>
    public sealed class TestPaymentProvider : IPaymentProvider
    {
        public bool Available
        {
            get { return true; }
        }

        public bool IsTest
        {
            get { return true; }
        }

        public void Purchase(MoneyPack pack, Action<PaymentResult> done)
        {
            done(new PaymentResult { success = true, transactionId = "teste-" + Guid.NewGuid().ToString("N") });
        }
    }

    /// <summary>Build sem meio de pagamento ligado: não vende.</summary>
    public sealed class UnavailablePaymentProvider : IPaymentProvider
    {
        public bool Available
        {
            get { return false; }
        }

        public bool IsTest
        {
            get { return false; }
        }

        public void Purchase(MoneyPack pack, Action<PaymentResult> done)
        {
            done(new PaymentResult { success = false, error = "A loja ainda não está aberta nesta versão." });
        }
    }
}
