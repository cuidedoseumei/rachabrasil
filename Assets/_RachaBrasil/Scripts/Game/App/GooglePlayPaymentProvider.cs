#if RB_UNITY_IAP
using System;
using System.Collections.Generic;
using RachaBrasil.Career;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.Purchasing;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Cobrança pelo Google Play (Unity IAP 5, pacote com.unity.purchasing). Só entra no build quando
    /// o pacote está instalado. Os pacotes de dinheiro são produtos consumíveis, cadastrados no Play
    /// Console com o mesmo ID de <see cref="MoneyPack.productId"/>.
    ///
    /// O dinheiro só é entregue quando a loja apresenta o pedido pago; o pedido só é fechado
    /// (consumido) depois que o jogo gravou a compra. Se o jogo fechar no meio, a loja reapresenta o
    /// pedido na abertura seguinte e a entrega acontece aí, sem cobrar de novo.
    /// </summary>
    public sealed class GooglePlayPaymentProvider : IPaymentProvider
    {
        private StoreController store;
        private bool ready;
        private string notice = "Conectando à loja...";
        private MoneyPack waitingPack;
        private Action<PaymentResult> waiting;

        public GooglePlayPaymentProvider()
        {
            Connect();
        }

        public bool Available
        {
            get { return ready; }
        }

        public bool IsTest
        {
            get { return false; }
        }

        public string Notice
        {
            get { return notice; }
        }

        public Func<MoneyPack, string, bool> Deliver { get; set; }

        public string PriceLabel(MoneyPack pack)
        {
            Product product = ready ? store.GetProductById(pack.productId) : null;
            string price = product != null && product.metadata != null ? product.metadata.localizedPriceString : null;
            return string.IsNullOrEmpty(price) ? MoneyStore.PriceLabel(pack.priceCents) : price;
        }

        private async void Connect()
        {
            try
            {
                try
                {
                    await UnityServices.InitializeAsync();
                }
                catch (Exception e)
                {
                    Debug.LogWarning("[Racha Brasil] Unity Services não iniciou: " + e.Message);
                }

                store = UnityIAPServices.StoreController();
                store.OnPurchasePending += OnPurchasePending;
                store.OnPurchaseFailed += OnPurchaseFailed;
                store.OnPurchaseDeferred += OnPurchaseDeferred;
                store.OnProductsFetched += OnProductsFetched;
                store.OnProductsFetchFailed += failed => Close("produtos não encontrados: " + failed.FailureReason);
                store.OnStoreDisconnected += failure => Close("loja desconectada");

                await store.Connect();

                var definitions = new List<ProductDefinition>();
                IReadOnlyList<MoneyPack> packs = MoneyStore.Packs;
                for (int i = 0; i < packs.Count; i++)
                    definitions.Add(new ProductDefinition(packs[i].productId, packs[i].productId, ProductType.Consumable));
                store.FetchProducts(definitions);
            }
            catch (Exception e)
            {
                Close(e.Message);
            }
        }

        private void Close(string reason)
        {
            ready = false;
            notice = "A loja não respondeu. Confira a internet e tente de novo mais tarde.";
            Debug.LogWarning("[Racha Brasil] Loja de dinheiro fechada: " + reason);
        }

        private void OnProductsFetched(List<Product> products)
        {
            ready = products != null && products.Count > 0;
            notice = ready ? null : "A loja não respondeu. Confira a internet e tente de novo mais tarde.";
            // Pedidos pagos que ficaram sem entregar voltam por OnPurchasePending.
            if (ready) store.FetchPurchases();
        }

        public void Purchase(MoneyPack pack, Action<PaymentResult> done)
        {
            if (!ready || pack == null)
            {
                done(new PaymentResult { success = false, error = "A loja não está disponível agora." });
                return;
            }

            if (waiting != null)
            {
                done(new PaymentResult { success = false, error = "Já tem uma compra em andamento." });
                return;
            }

            waitingPack = pack;
            waiting = done;
            store.PurchaseProduct(pack.productId);
        }

        private void OnPurchasePending(PendingOrder order)
        {
            string transactionId = order.Info != null ? order.Info.TransactionID : null;
            IReadOnlyList<CartItem> items = order.CartOrdered.Items();
            bool delivered = !string.IsNullOrEmpty(transactionId) && items.Count > 0;
            bool hasWaitingPack = false;
            int unit = 0;
            for (int i = 0; delivered && i < items.Count; i++)
            {
                MoneyPack pack = MoneyStore.FindByProduct(items[i].Product.definition.id);
                if (pack == null) continue;
                if (pack == waitingPack) hasWaitingPack = true;
                for (int q = 0; q < Mathf.Max(1, items[i].Quantity); q++)
                {
                    string id = unit == 0 ? transactionId : transactionId + "#" + unit;
                    unit++;
                    if (Deliver == null || !Deliver(pack, id)) delivered = false;
                }
            }

            // Só fecha o pedido na loja com o dinheiro gravado: sem isso ele volta na próxima abertura.
            if (delivered) store.ConfirmPurchase(order);
            if (hasWaitingPack)
                Finish(new PaymentResult
                {
                    success = delivered,
                    transactionId = transactionId,
                    error = delivered ? null : "O pagamento foi feito, mas a entrega falhou. O dinheiro entra na próxima vez que abrir o jogo."
                });
        }

        private void OnPurchaseFailed(FailedOrder order)
        {
            bool cancelled = order.FailureReason == PurchaseFailureReason.UserCancelled;
            if (!cancelled) Debug.LogWarning("[Racha Brasil] Compra falhou: " + order.FailureReason + " " + order.Details);
            Finish(new PaymentResult { success = false, error = cancelled ? "Compra cancelada." : "A compra não foi concluída. Nada foi cobrado." });
        }

        private void OnPurchaseDeferred(DeferredOrder order)
        {
            Finish(new PaymentResult { success = false, error = "Pagamento pendente: o dinheiro entra quando a loja confirmar." });
        }

        private void Finish(PaymentResult result)
        {
            Action<PaymentResult> done = waiting;
            waiting = null;
            waitingPack = null;
            if (done != null) done(result);
        }
    }
}
#endif
