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

        /// <summary>Número do item no Steam Inventory (itemdefid), onde o pacote é um item consumível à venda.</summary>
        public int steamItemDef;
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
            Pack("dinheiro_100k", "Troco do racha", 10, 1001),
            Pack("dinheiro_250k", "Caixa da oficina", 25, 1002),
            Pack("dinheiro_500k", "Patrocínio", 50, 1003),
            Pack("dinheiro_1m", "Mala cheia", 100, 1004)
        };

        public static IReadOnlyList<MoneyPack> Packs
        {
            get { return packs; }
        }

        private static MoneyPack Pack(string id, string name, int priceReais, int steamItemDef)
        {
            return new MoneyPack
            {
                id = id,
                productId = id,
                name = name,
                money = priceReais * MoneyPerReal,
                priceCents = priceReais * 100,
                steamItemDef = steamItemDef
            };
        }

        public static MoneyPack Find(string id)
        {
            for (int i = 0; i < packs.Length; i++)
                if (packs[i].id == id) return packs[i];
            return null;
        }

        public static MoneyPack FindBySteamItem(int steamItemDef)
        {
            for (int i = 0; i < packs.Length; i++)
                if (packs[i].steamItemDef == steamItemDef) return packs[i];
            return null;
        }

        public static MoneyPack FindByProduct(string productId)
        {
            for (int i = 0; i < packs.Length; i++)
                if (packs[i].productId == productId) return packs[i];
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

        /// <summary>
        /// Desfaz um <see cref="Record"/> que não chegou a ser gravado no disco: tira a compra da
        /// lista e o dinheiro da carreira que o recebeu. A loja reapresenta o pagamento depois.
        /// </summary>
        public static void Undo(List<SavedPurchase> purchases, PlayerProfile profile, string transactionId)
        {
            SavedPurchase purchase = Find(purchases, transactionId);
            if (purchase == null) return;
            purchases.Remove(purchase);
            if (!purchase.granted || profile == null) return;
            profile.money = Math.Max(0, profile.money - purchase.money);
            profile.stats.moneyBought = Math.Max(0, profile.stats.moneyBought - purchase.money);
        }

        /// <summary>Entrega à carreira as compras pagas que ainda não entraram em nenhuma. Retorna o total entregue.</summary>
        public static int GrantPending(List<SavedPurchase> purchases, PlayerProfile profile)
        {
            if (purchases == null || profile == null) return 0;
            int total = 0;
            for (int i = 0; i < purchases.Count; i++)
            {
                SavedPurchase purchase = purchases[i];
                if (purchase == null || purchase.granted) continue;
                // O valor vem do pacote, nunca do número gravado: compra de pacote que não existe não rende.
                MoneyPack pack = Find(purchase.packId);
                if (pack == null) continue;
                purchase.money = pack.money;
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

        /// <summary>
        /// A compra foi aberta mas o pagamento se conclui fora do jogo (janela do Steam): não é erro,
        /// e o dinheiro entra por <see cref="IPaymentProvider.Deliver"/> quando a loja confirmar.
        /// </summary>
        public bool pending;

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

        /// <summary>Aviso para o pé da aba (conectando, sem loja...); nulo usa o texto padrão.</summary>
        string Notice { get; }

        /// <summary>
        /// Entrega de um pagamento confirmado: recebe o pacote e a identificação do pagamento e
        /// devolve verdadeiro quando o dinheiro está garantido no save (ou já estava). É o jogo que
        /// preenche. Passa por aqui toda compra paga, inclusive a que ficou pela metade porque o
        /// jogo fechou antes de entregar e a loja reapresenta na abertura seguinte.
        /// </summary>
        Func<MoneyPack, string, bool> Deliver { get; set; }

        /// <summary>Preço a mostrar no botão: a loja da plataforma manda o dela, na moeda do jogador.</summary>
        string PriceLabel(MoneyPack pack);

        /// <summary><paramref name="done"/> só avisa a tela; quem põe o dinheiro é <see cref="Deliver"/>.</summary>
        void Purchase(MoneyPack pack, Action<PaymentResult> done);
    }

    /// <summary>Provedor que precisa rodar a cada quadro (o Steam entrega as respostas assim).</summary>
    public interface IPaymentTicker
    {
        void Tick();
    }

#if UNITY_EDITOR || RB_TEST_BUILD
    /// <summary>
    /// Build de teste: a compra dá certo na hora e não cobra nada. Só é compilado no editor e nos
    /// builds de teste (símbolo RB_TEST_BUILD, posto pelos scripts de build de teste): no jogo de
    /// loja este código nem existe, então não há como ligá-lo mexendo nos arquivos do jogo.
    /// </summary>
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

        public string Notice
        {
            get { return "BUILD DE TESTE: a compra é de mentira, nada é cobrado."; }
        }

        public Func<MoneyPack, string, bool> Deliver { get; set; }

        public string PriceLabel(MoneyPack pack)
        {
            return MoneyStore.PriceLabel(pack.priceCents);
        }

        public void Purchase(MoneyPack pack, Action<PaymentResult> done)
        {
            string transactionId = "teste-" + Guid.NewGuid().ToString("N");
            bool delivered = Deliver != null && Deliver(pack, transactionId);
            done(new PaymentResult
            {
                success = delivered,
                transactionId = transactionId,
                error = delivered ? null : "A compra não foi concluída."
            });
        }
    }

#endif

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

        public string Notice
        {
            get { return "A loja de dinheiro abre no lançamento do jogo."; }
        }

        public Func<MoneyPack, string, bool> Deliver { get; set; }

        public string PriceLabel(MoneyPack pack)
        {
            return MoneyStore.PriceLabel(pack.priceCents);
        }

        public void Purchase(MoneyPack pack, Action<PaymentResult> done)
        {
            done(new PaymentResult { success = false, error = "A loja ainda não está aberta nesta versão." });
        }
    }
}
