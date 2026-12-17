using RachaBrasil.Data;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Career
{
    /// <summary>Todos os números de dinheiro da carreira em um só lugar.</summary>
    public static class EconomyRules
    {
        /// <summary>Dinheiro inicial: dá para um nacional antigo e sobra para a primeira inscrição.</summary>
        public const int StartingMoney = 14000;

        /// <summary>Um carro usado vale esta fração do preço de tabela (antes de descontar o estado).</summary>
        public const float CarResaleFraction = 0.60f;
        /// <summary>Peça de preparação usada vale esta fração do preço, vezes a durabilidade.</summary>
        public const float PartResaleFraction = 0.50f;

        /// <summary>Prêmio de um evento que o jogador já venceu (revanche).</summary>
        public const float RematchPrizeFraction = 0.40f;

        /// <summary>Pintura do carro inteiro na funilaria (carreira; no modo livre é de graça).</summary>
        public const int PaintJobPrice = 1200;

        /// <summary>Conta-giros de arrancada com shift light, instalado (carreira; no modo livre é de graça).</summary>
        public const int TachPrice = 900;

        /// <summary>Trocar só o mostrador (claro por escuro ou o contrário) de um conta-giros já instalado.</summary>
        public const int TachFaceSwapPrice = 250;

        /// <summary>Acerto do preparador: o mais barato (carro fraco e simples) e o mais caro.</summary>
        public const int PreparerMinPrice = 1000;
        public const int PreparerMaxPrice = 20000;
        /// <summary>Quanto cada cv acima de 100 (com o mapa acertado) soma ao acerto do preparador.</summary>
        public const float PreparerPricePerCv = 12f;
        /// <summary>Multiplicadores de complexidade do acerto do preparador.</summary>
        public const float PreparerTurboFactor = 1.25f;
        public const float PreparerTwinTurboFactor = 1.10f;
        public const float PreparerMethanolFactor = 1.15f;
        public const float PreparerNitromethaneFactor = 1.40f;
        public const float PreparerAdvancedEcuFactor = 1.10f;
        public const float PreparerSpecialPartFactor = 1.05f;

        /// <summary>
        /// Preço do acerto do preparador: R$ 1.000 mais <see cref="PreparerPricePerCv"/> por cv acima de 100,
        /// vezes a complexidade, arredondado a R$ 100, entre <see cref="PreparerMinPrice"/> e
        /// <see cref="PreparerMaxPrice"/>.
        /// </summary>
        public static int PreparerTunePrice(float tunedPowerCv, float complexity)
        {
            float price = (PreparerMinPrice + PreparerPricePerCv * Mathf.Max(0f, tunedPowerCv - 100f)) * Mathf.Max(1f, complexity);
            int rounded = Mathf.RoundToInt(price / 100f) * 100;
            return Mathf.Clamp(rounded, PreparerMinPrice, PreparerMaxPrice);
        }

        /// <summary>Bico na oficina do Seu Zé: só aparece quando o dinheiro está abaixo do limite.</summary>
        public const int OddJobPay = 400;
        public const int OddJobMoneyLimit = 800;

        /// <summary>Conserto fiado deixa a peça quebrada neste estado: anda, mas pede reparo de verdade.</summary>
        public const float HelpRepairCondition = 0.36f;

        // ---- "acordo da puxada" (apostas em No Prep)
        /// <summary>Um carro de luz: metros de vantagem na largada.</summary>
        public const float DealHeadStartM = 5f;
        public const float DealEvenPayout = 1.0f;
        /// <summary>Você pediu luz: ganha menos.</summary>
        public const float DealAskedPayout = 0.5f;
        /// <summary>Você deu luz: ganha mais.</summary>
        public const float DealGavePayout = 1.8f;

        public static int FuelCost(FuelType fuel)
        {
            return FuelDatabase.Get(fuel).costPerRunBRL;
        }

        /// <summary>Recarga da garrafa de nitro por puxada: o preço do kit cheio × a porcentagem do acerto.</summary>
        public static int NitroRefillCost(CarBuild build)
        {
            PartData nitro = build != null ? build.GetPart(PartSlot.Nitro) : null;
            if (nitro == null || nitro.nitroShotCv <= 0f) return 0;
            return Mathf.RoundToInt(nitro.nitroRefillBRL * Mathf.Clamp(build.tune.nitroShotPct, TuningRules.NitroShotMinPct,
                TuningRules.NitroShotMaxPct) / 100f);
        }

        /// <summary>O que se gasta em cada puxada além da inscrição: combustível e a recarga do nitro.</summary>
        public static int RunConsumablesCost(CarBuild build)
        {
            return build != null ? FuelCost(build.fuel) + NitroRefillCost(build) : 0;
        }

        /// <summary>Quanto a loja paga por uma peça usada (a original de fábrica não tem valor de revenda).</summary>
        public static int PartResale(PartData part, CarData car, float condition)
        {
            if (part == null || part.basePriceBRL <= 0) return 0;
            return Mathf.RoundToInt(part.GetPrice(car) * PartResaleFraction * Mathf.Clamp01(condition) / 10f) * 10;
        }

        /// <summary>Valor de venda de um carro: tabela usada, menos o reparo pendente das peças originais, mais as peças de preparação.</summary>
        public static int CarResale(CarBuild build)
        {
            if (build == null) return 0;
            float value = build.car.priceBRL * CarResaleFraction;
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                InstalledPart installed = build.GetInstalled((PartSlot)i);
                if (installed == null) continue;
                if (installed.part.basePriceBRL > 0)
                    value += PartResale(installed.part, build.car, installed.condition);
                else
                    value -= installed.part.GetRepairCost(build.car, installed.condition) * CarResaleFraction;
            }

            float floor = build.car.priceBRL * 0.25f;
            return Mathf.RoundToInt(Mathf.Max(floor, value) / 10f) * 10;
        }

        public static float DealPayout(PullDeal deal)
        {
            switch (deal)
            {
                case PullDeal.PedirLuz: return DealAskedPayout;
                case PullDeal.DarLuz: return DealGavePayout;
                default: return DealEvenPayout;
            }
        }

        /// <summary>Dinheiro em reais, do jeito que se escreve no Brasil: R$ 12.500.</summary>
        public static string Money(int value)
        {
            string digits = Mathf.Abs(value).ToString(System.Globalization.CultureInfo.InvariantCulture);
            var text = new System.Text.StringBuilder();
            for (int i = 0; i < digits.Length; i++)
            {
                if (i > 0 && (digits.Length - i) % 3 == 0) text.Append('.');
                text.Append(digits[i]);
            }

            return (value < 0 ? "-R$ " : "R$ ") + text;
        }
    }
}
