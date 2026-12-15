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
