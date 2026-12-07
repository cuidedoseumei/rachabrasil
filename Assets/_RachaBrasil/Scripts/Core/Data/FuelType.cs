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

        /// <summary>Multiplicador de potência/torque. Gasolina 1.00, Etanol 1.12, Metanol 1.25, Nitro 1.45.</summary>
        public float powerMultiplier;

        /// <summary>Multiplicador de desgaste de motor/turbina por puxada.</summary>
        public float wearMultiplier;

        /// <summary>
        /// Margem contra detonação, em graus de ponto. Cada bar de turbo "consome"
        /// <c>PhysicsConstants.KnockDegPerBar</c> graus dessa margem; o avanço de ponto do mapa também.
        /// </summary>
        public float knockToleranceDeg;

        /// <summary>
        /// Expoente de ganho com a pressão (resfriamento da carga pelo calor latente).
        /// Torque ∝ (pressão absoluta)^expoente. Álcoois resfriam mais a admissão → expoente maior.
        /// </summary>
        public float chargeCoolingExponent;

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
                chargeCoolingExponent = 0.88f,
                flowFactor = 1.00f,
                baseFailureHazardPerSec = 0f,
                requiresProgrammableInjection = false,
                costPerRunBRL = 30
            },
            new FuelProperties
            {
                type = FuelType.Etanol,
                displayName = "Álcool (Etanol)",
                description = "+12% de potência, resfria mais o motor e aceita mais pressão/ponto. Desgaste leve.",
                powerMultiplier = 1.12f,
                wearMultiplier = 1.25f,
                knockToleranceDeg = 9f,
                chargeCoolingExponent = 0.92f,
                flowFactor = 1.45f,
                baseFailureHazardPerSec = 0f,
                requiresProgrammableInjection = false,
                costPerRunBRL = 25
            },
            new FuelProperties
            {
                type = FuelType.Metanol,
                displayName = "Metanol",
                description = "+25% de potência e enorme margem contra detonação. Exige bicos de alta vazão. Desgaste moderado/alto.",
                powerMultiplier = 1.25f,
                wearMultiplier = 2.20f,
                knockToleranceDeg = 14f,
                chargeCoolingExponent = 0.96f,
                flowFactor = 2.20f,
                baseFailureHazardPerSec = 0.0008f,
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
                chargeCoolingExponent = 0.94f,
                flowFactor = 4.50f,
                baseFailureHazardPerSec = 0.020f,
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
