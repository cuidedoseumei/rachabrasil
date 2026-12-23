using System;

namespace RachaBrasil.Data
{
    /// <summary>Combustíveis disponíveis. Impactam potência, resistência à detonação e desgaste.</summary>
    public enum FuelType
    {
        GasolinaPremium = 0,
        Etanol = 1,
        Metanol = 2,
        Nitrometano = 3
    }

    /// <summary>
    /// Propriedades físicas e de jogo de um combustível.
    /// Todos os valores são relativos à gasolina premium (referência = 1.0).
    /// </summary>
    [Serializable]
    public sealed class FuelProperties
    {
        public FuelType type;
        public string displayName;
        public string description;

        /// <summary>
        /// Multiplicador de potência/torque com o mesmo ar. Gasolina 1.00, Etanol 1.05, Metanol 1.10, Nitro 1.45.
        /// O álcool rende pouco a mais por quilo de ar; o que ele dá de verdade é margem contra detonação
        /// (mais pressão, ponto e taxa) e ar mais frio.
        /// </summary>
        public float powerMultiplier;

        /// <summary>Multiplicador de desgaste de motor/turbina por puxada.</summary>
        public float wearMultiplier;

        /// <summary>
        /// Margem contra detonação, em graus de ponto. Cada bar de turbo "consome"
        /// <c>PhysicsConstants.KnockDegPerBar</c> graus dessa margem; o avanço de ponto do mapa também.
        /// </summary>
        public float knockToleranceDeg;

        /// <summary>
        /// Fração do calor da compressão do turbo que a evaporação do combustível tira (calor latente).
        /// Álcoois esfriam mais a admissão: o ar comprimido chega mais denso.
        /// </summary>
        public float chargeCoolingShare;

        /// <summary>
        /// Volume de combustível necessário em relação à gasolina, para o mesmo ar admitido
        /// (≈ 14,7 / AFR estequiométrico). Metanol ≈ 2,2× → exige bicos de alta vazão.
        /// </summary>
        public float flowFactor;

        /// <summary>Risco inerente de quebra por segundo de pé no fundo (independe das peças).</summary>
        public float baseFailureHazardPerSec;

        /// <summary>Só funciona direito com injeção programável (mapa próprio).</summary>
        public bool requiresProgrammableInjection;

        /// <summary>Custo do combustível por puxada (R$), cobrado no modo carreira.</summary>
        public int costPerRunBRL;
    }

    /// <summary>Tabela fixa dos 4 combustíveis do jogo.</summary>
    public static class FuelDatabase
    {
        private static readonly FuelProperties[] Fuels =
        {
            new FuelProperties
            {
                type = FuelType.GasolinaPremium,
                displayName = "Gasolina Premium",
                description = "Potência base e desgaste mínimo. Pouca margem contra detonação: não aguenta muita pressão de turbo.",
                powerMultiplier = 1.00f,
                wearMultiplier = 1.00f,
                knockToleranceDeg = 4f,
                chargeCoolingShare = 0.10f,
                flowFactor = 1.00f,
                baseFailureHazardPerSec = 0f,
                requiresProgrammableInjection = false,
                costPerRunBRL = 30
            },
            new FuelProperties
            {
                type = FuelType.Etanol,
                displayName = "Álcool (Etanol)",
                description = "+5% de potência, resfria mais o motor e aceita mais pressão/ponto. Desgaste leve.",
                powerMultiplier = 1.05f,
                wearMultiplier = 1.25f,
                knockToleranceDeg = 9f,
                chargeCoolingShare = 0.30f,
                flowFactor = 1.45f,
                baseFailureHazardPerSec = 0f,
                requiresProgrammableInjection = false,
                costPerRunBRL = 25
            },
            new FuelProperties
            {
                type = FuelType.Metanol,
                displayName = "Metanol",
                description = "+10% de potência e enorme margem contra detonação. Exige bicos de alta vazão. Desgaste moderado/alto.",
                powerMultiplier = 1.10f,
                wearMultiplier = 2.20f,
                knockToleranceDeg = 14f,
                chargeCoolingShare = 0.50f,
                flowFactor = 2.20f,
                baseFailureHazardPerSec = 0.0004f,
                requiresProgrammableInjection = true,
                costPerRunBRL = 90
            },
            new FuelProperties
            {
                type = FuelType.Nitrometano,
                displayName = "Nitrometano",
                description = "+45% de potência extrema. Altíssimo risco de quebra e desgaste severo a cada puxada.",
                powerMultiplier = 1.45f,
                wearMultiplier = 7.00f,
                knockToleranceDeg = 7f,
                chargeCoolingShare = 0.40f,
                flowFactor = 4.50f,
                baseFailureHazardPerSec = 0.010f,
                requiresProgrammableInjection = true,
                costPerRunBRL = 600
            }
        };

        public static FuelProperties Get(FuelType type)
        {
            int index = (int)type;
            if (index < 0 || index >= Fuels.Length) index = 0;
            return Fuels[index];
        }

        public static int Count
        {
            get { return Fuels.Length; }
        }

        public static FuelProperties GetByIndex(int index)
        {
            return Fuels[index];
        }
    }
}
