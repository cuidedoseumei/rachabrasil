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
    ///
    /// Antes de entregar, o recibo é conferido com a chave pública do aplicativo
    /// (<see cref="LicenseKey"/>, ver <see cref="GooglePlayReceipt"/>): compra respondida por
    /// aplicativo de fraude não tem a assinatura do Google e é recusada. Sem a chave preenchida a
    /// loja não abre.
    /// </summary>
    public sealed class GooglePlayPaymentProvider : IPaymentProvider
    {
        /// <summary>
        /// Chave pública de licenciamento do aplicativo: Play Console → Monetização → Configuração de
        /// monetização → Licenciamento (o texto longo em base64). Não é segredo; colar aqui antes do
        /// primeiro build de loja.
        /// </summary>
        public static readonly string LicenseKey = "";


        private StoreController store;
        private bool ready;
        private string notice = "Conectando à loja...";
        private Action<PaymentResult> waiting;

        public GooglePlayPaymentProvider()
        {
            if (string.IsNullOrEmpty(LicenseKey))
            {
                notice = "A loja de dinheiro ainda não foi configurada nesta versão.";
                Debug.LogWarning("[Racha Brasil] Loja de dinheiro fechada: falta a chave de licenciamento do Google Play.");
                return;
            }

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

            waiting = done;
            store.PurchaseProduct(pack.productId);
        }

        private void OnPurchasePending(PendingOrder order)
        {
            // Tudo o que vale vem dos dados assinados pelo Google (produto, quantidade, identificação),
            // não do que o pedido diz por fora.
            string error;
            GooglePlayPurchase purchase = GooglePlayReceipt.Validate(order.Info != null ? order.Info.Receipt : null,
                LicenseKey, Application.identifier, out error);
            MoneyPack pack = purchase != null ? MoneyStore.FindByProduct(purchase.productId) : null;
            if (pack == null)
            {
                // Não fecha o pedido: se era um pagamento de verdade, o Google devolve o dinheiro sozinho.
                Debug.LogWarning("[Racha Brasil] Compra recusada: " + (error ?? "produto desconhecido"));
                Finish(new PaymentResult { success = false, error = "A loja não confirmou o pagamento. Nada foi entregue." });
                return;
            }

            bool delivered = true;
            for (int unit = 0; unit < purchase.Units; unit++)
                if (Deliver == null || !Deliver(pack, GooglePlayReceipt.TransactionId(purchase, unit))) delivered = false;

            // Só fecha o pedido na loja com o dinheiro gravado: sem isso ele volta na próxima abertura.
            if (delivered) store.ConfirmPurchase(order);
            if (waiting != null)
                Finish(new PaymentResult
                {
                    success = delivered,
                    transactionId = GooglePlayReceipt.TransactionId(purchase, 0),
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
            if (done != null) done(result);
        }
    }
}
#endif
