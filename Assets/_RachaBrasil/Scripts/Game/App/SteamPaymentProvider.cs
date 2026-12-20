#if RB_STEAMWORKS && UNITY_STANDALONE
using System;
using System.Collections.Generic;
using RachaBrasil.Career;
using Steamworks;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Cobrança pelo Steam (Steamworks.NET), usando o Steam Inventory Service: cada pacote de dinheiro
    /// é um item consumível à venda (<see cref="MoneyPack.steamItemDef"/>, cadastrado no Steamworks com
    /// o preço). Não precisa de servidor próprio.
    ///
    /// A compra abre a janela do Steam por cima do jogo. Quando o jogador paga, o item aparece no
    /// inventário dele; o jogo então grava o dinheiro e consome o item. Item pago que sobrou no
    /// inventário (o jogo fechou no meio) é entregue do mesmo jeito na abertura seguinte.
    /// </summary>
    public sealed class SteamPaymentProvider : IPaymentProvider, IPaymentTicker
    {
        private readonly bool started;
        private bool pricesReady;
        private string currency;
        private string notice = "Conectando ao Steam...";
        private readonly HashSet<int> consumeResults = new HashSet<int>();
        private readonly Callback<SteamInventoryResultReady_t> resultReady;
        private readonly CallResult<SteamInventoryRequestPricesResult_t> pricesResult;
        private readonly CallResult<SteamInventoryStartPurchaseResult_t> purchaseResult;
        private Action<PaymentResult> startingPurchase;

        public SteamPaymentProvider()
        {
            try
            {
                started = SteamAPI.Init();
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Racha Brasil] Steam não iniciou: " + e.Message);
            }

            if (!started)
            {
                notice = "Abra o jogo pelo Steam para usar a loja de dinheiro.";
                return;
            }

            Application.quitting += SteamAPI.Shutdown;
            resultReady = Callback<SteamInventoryResultReady_t>.Create(OnInventoryResult);
            pricesResult = CallResult<SteamInventoryRequestPricesResult_t>.Create(OnPrices);
            purchaseResult = CallResult<SteamInventoryStartPurchaseResult_t>.Create(OnPurchaseStarted);
            pricesResult.Set(SteamInventory.RequestPrices());

            // Itens pagos que ficaram sem entregar: a resposta chega em OnInventoryResult.
            SteamInventoryResult_t all;
            SteamInventory.GetAllItems(out all);
        }

        public bool Available
        {
            get { return started && pricesReady; }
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

        public void Tick()
        {
            if (started) SteamAPI.RunCallbacks();
        }

        public string PriceLabel(MoneyPack pack)
        {
            ulong current, basePrice;
            if (!Available || !SteamInventory.GetItemPrice(new SteamItemDef_t(pack.steamItemDef), out current, out basePrice))
                return MoneyStore.PriceLabel(pack.priceCents);
            // O Steam manda o preço em centavos da moeda da conta do jogador.
            if (currency == "BRL") return MoneyStore.PriceLabel((int)current);
            return currency + " " + (current / 100UL) + "." + (current % 100UL).ToString("00");
        }

        private void OnPrices(SteamInventoryRequestPricesResult_t result, bool ioFailure)
        {
            pricesReady = !ioFailure && result.m_result == EResult.k_EResultOK && SteamInventory.GetNumItemsWithPrices() > 0;
            currency = result.m_rgchCurrency;
            notice = pricesReady ? "Pagamento pela carteira do Steam." : "A loja do Steam não respondeu. Tente de novo mais tarde.";
        }

        public void Purchase(MoneyPack pack, Action<PaymentResult> done)
        {
            if (!Available || pack == null)
            {
                done(new PaymentResult { success = false, error = "A loja não está disponível agora." });
                return;
            }

            if (startingPurchase != null)
            {
                done(new PaymentResult { success = false, error = "Já tem uma compra em andamento." });
                return;
            }

            startingPurchase = done;
            purchaseResult.Set(SteamInventory.StartPurchase(new[] { new SteamItemDef_t(pack.steamItemDef) }, new uint[] { 1 }, 1));
        }

        /// <summary>O Steam aceitou abrir a compra: daqui em diante o jogador paga (ou desiste) na janela do Steam.</summary>
        private void OnPurchaseStarted(SteamInventoryStartPurchaseResult_t result, bool ioFailure)
        {
            Action<PaymentResult> done = startingPurchase;
            startingPurchase = null;
            if (done == null) return;
            bool opened = !ioFailure && result.m_result == EResult.k_EResultOK;
            if (!opened) Debug.LogWarning("[Racha Brasil] O Steam não abriu a compra: " + result.m_result);
            done(new PaymentResult
            {
                success = false,
                pending = opened,
                error = opened ? null : "O Steam não abriu a compra. Nada foi cobrado."
            });
        }

        /// <summary>Chega a cada mudança do inventário: na abertura, depois de um pagamento e depois de cada consumo.</summary>
        private void OnInventoryResult(SteamInventoryResultReady_t ready)
        {
            SteamInventoryResult_t handle = ready.m_handle;
            // Resposta de um consumo nosso: os itens que ela lista já foram entregues.
            bool ownConsume = consumeResults.Remove(handle.m_SteamInventoryResult);
            if (!ownConsume && ready.m_result == EResult.k_EResultOK) DeliverItems(handle);
            SteamInventory.DestroyResult(handle);
        }

        private void DeliverItems(SteamInventoryResult_t handle)
        {
            uint count = 0;
            if (!SteamInventory.GetResultItems(handle, null, ref count) || count == 0) return;
            var items = new SteamItemDetails_t[count];
            if (!SteamInventory.GetResultItems(handle, items, ref count)) return;

            const int goneFlags = (int)(ESteamItemFlags.k_ESteamItemRemoved | ESteamItemFlags.k_ESteamItemConsumed);
            for (int i = 0; i < count; i++)
            {
                SteamItemDetails_t item = items[i];
                MoneyPack pack = MoneyStore.FindBySteamItem(item.m_iDefinition.m_SteamItemDef);
                if (pack == null || (item.m_unFlags & goneFlags) != 0) continue;

                // Uma unidade por vez: grava o dinheiro e só então consome. A chave junta o item e
                // quantas unidades restam, então a unidade já gravada (jogo fechou antes do consumo)
                // não rende de novo: é só consumida.
                for (int left = item.m_unQuantity; left >= 1; left--)
                {
                    string id = "steam-" + item.m_itemId.m_SteamItemInstanceID + "-" + left;
                    if (Deliver == null || !Deliver(pack, id)) break;
                    SteamInventoryResult_t consumed;
                    if (SteamInventory.ConsumeItem(out consumed, item.m_itemId, 1))
                        consumeResults.Add(consumed.m_SteamInventoryResult);
                }
            }
        }
    }
}
#endif
