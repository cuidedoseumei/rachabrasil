using System;
using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>
    /// Motor base do carro. Os números "na" descrevem o motor SEM sobrealimentação
    /// (equivalente aspirado), ao nível do mar e 20 °C. Para carros turbo de fábrica,
    /// eles são calculados a partir da ficha técnica (ver <c>StarterCatalog</c>), de modo que
    /// motor base + turbina original + pressão de fábrica reproduzam os números nominais.
    /// </summary>
    [Serializable]
    public sealed class EngineSpec
    {
        [Tooltip("Nome paródia do motor (ex.: 'APzão 1.8').")]
        public string engineName = "Motor";

        [Tooltip("Cilindrada em cm³.")]
        public int displacementCc = 1600;

        public int cylinders = 4;

        [Tooltip("Válvulas por cilindro (2 ou 4): o cabeçote multiválvulas enche mais no limite.")]
        public int valvesPerCylinder = 2;

        [Header("Geometria interna (0 = estimada pela cilindrada)")]
        [Tooltip("Diâmetro do cilindro (mm). 0 = motor 'quadrado' estimado pela cilindrada.")]
        public float boreMm;

        [Tooltip("Curso do virabrequim (mm). 0 = igual ao diâmetro.")]
        public float strokeMm;

        [Tooltip("Comprimento da biela, centro a centro (mm). 0 = 1,65 × o curso.")]
        public float rodLengthMm;

        [Tooltip("Taxa de compressão de fábrica (ex.: 9,0 = 9,0:1). 0 = 9,0.")]
        public float compressionRatio;

        [Header("Curva base (equivalente aspirado, nível do mar, 20 °C)")]
        [Tooltip("Torque máximo sem turbo (kgfm).")]
        public float naPeakTorqueKgfm = 12f;

        [Tooltip("Giro do torque máximo.")]
        public float naPeakTorqueRpm = 3000f;

        [Tooltip("Potência máxima sem turbo (cv).")]
        public float naPeakPowerCv = 80f;

        [Tooltip("Giro da potência máxima.")]
        public float naPeakPowerRpm = 5400f;

        public float idleRpm = 900f;

        [Tooltip("Corte de giro de fábrica = giro seguro com peças originais.")]
        public float redlineRpm = 6000f;

        [Header("Ficha técnica (exibição na loja e teste de calibração)")]
        public float nominalPowerCv = 80f;
        public float nominalTorqueKgfm = 12f;

        [Header("Turbo de fábrica")]
        public bool factoryTurbo;

        [Tooltip("Pressão de turbo original (bar).")]
        public float factoryBoostBar;

        [Tooltip("Giro em que a turbina original entrega pressão total.")]
        public float factoryFullBoostRpm = 3000f;

        [Tooltip("ECU original já tem controle de largada (launch control), equivalente ao two-step.")]
        public bool hasFactoryLaunchControl;

        [Header("Resistência com miolo original")]
        [Tooltip("Torque (kgfm) que pistões/bielas ORIGINAIS aguentam. Acima de ~85% disso começa o risco de quebra.")]
        public float stockInternalsTorqueLimitKgfm = 25f;

        [Tooltip("Pressão de turbo (bar) segura para junta/cabeçote com miolo original.")]
        public float stockSafeBoostBar = 0.8f;

        [Tooltip("Tendência à detonação em graus. Positivo = taxa de compressão alta (detona fácil). " +
                 "Negativo = motor turbo de fábrica (taxa baixa / injeção direta).")]
        public float knockSensitivityDeg;

        public float DisplacementLiters
        {
            get { return displacementCc / 1000f; }
        }
    }

    /// <summary>Câmbio original do carro.</summary>
    [Serializable]
    public sealed class GearboxSpec
    {
        [Tooltip("Relações de fábrica, da 1ª à última.")]
        public float[] gearRatios = { 3.45f, 1.94f, 1.29f, 0.97f, 0.80f };

        [Tooltip("Relação do diferencial.")]
        public float finalDrive = 4.11f;

        [Tooltip("Tempo de troca do câmbio original (s). Manual em H ≈ 0,45; dupla embreagem ≈ 0,10.")]
        public float shiftTimeSec = 0.45f;

        [Tooltip("Torque (kgfm) que o câmbio ORIGINAL aguenta.")]
        public float torqueCapacityKgfm = 25f;
    }

    /// <summary>Chassi, pesos e aerodinâmica.</summary>
    [Serializable]
    public sealed class ChassisSpec
    {
        public DrivetrainType drivetrain = DrivetrainType.FWD;

        [Tooltip("Peso em ordem de marcha (kg), sem piloto.")]
        public float curbWeightKg = 900f;

        [Range(0.3f, 0.7f)]
        [Tooltip("Fração do peso sobre o eixo dianteiro (0,60 = 60% na frente).")]
        public float frontWeightFraction = 0.60f;

        [Tooltip("Entre-eixos (m).")]
        public float wheelbaseM = 2.40f;

        [Tooltip("Altura do centro de gravidade (m).")]
        public float cgHeightM = 0.50f;

        [Header("Aerodinâmica")]
        [Tooltip("Coeficiente de arrasto (Cx).")]
        public float dragCoefficient = 0.40f;

        [Tooltip("Área frontal (m²).")]
        public float frontalAreaM2 = 1.90f;

        [Header("Pneus de tração")]
        [Tooltip("Diâmetro externo do pneu de tração (m).")]
        public float tireDiameterM = 0.58f;

        [Tooltip("Largura do pneu original (mm).")]
        public float stockTireWidthMm = 175f;

        [Tooltip("Maior largura de pneu que cabe na caixa de roda (mm).")]
        public float maxTireWidthMm = 225f;

        [Tooltip("Coeficiente de atrito do pneu de rua original. Antigo ≈ 0,90; esportivo moderno ≈ 1,20.")]
        public float stockTireMu = 0.90f;
    }

    /// <summary>
    /// Definição imutável de um carro da concessionária (dados de fábrica).
    /// O estado do carro do jogador (peças instaladas, acerto, desgaste) fica em
    /// <see cref="RachaBrasil.Garage.CarBuild"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "Car_Novo", menuName = "Racha Brasil/Carro", order = 0)]
    public sealed class CarData : ScriptableObject
    {
        [Header("Identidade")]
        [Tooltip("ID estável usado no save. Nunca altere depois de publicar.")]
        public string id = "carro_novo";

        [Tooltip("Nome paródia exibido ao jogador.")]
        public string displayName = "Carro Novo";

        [Tooltip("Ano de fabricação. 0 = ainda não definido (o jogo mostra só o nome).")]
        public int year = 1990;
        public CarEra era = CarEra.Anos80e90;

        [TextArea(2, 4)]
        public string description = "";

        [Tooltip("Bloqueado: fica fora da concessionária, da escolha de carro e dos adversários " +
                 "(hoje, os carros que ainda não ganharam som de motor próprio). Quem já tem o carro " +
                 "na garagem continua com ele.")]
        public bool locked;

        [Header("Economia / Carreira")]
        [Tooltip("Preço na concessionária (R$).")]
        public int priceBRL = 10000;

        [Tooltip("Multiplicador do preço das peças para este carro (importado custa mais).")]
        public float partsCostMultiplier = 1f;

        [Range(1, 6)]
        [Tooltip("Degrau da carreira em que o carro é liberado (1 = inicial).")]
        public int careerTier = 1;

        [Header("Visual")]
        [Tooltip("Silhueta usada pela arte provisória enquanto não houver sprite final.")]
        public CarBodyStyle bodyStyle = CarBodyStyle.Hatch;

        [Tooltip("Cor da pintura de fábrica.")]
        public Color paintColor = new Color(0.8f, 0.1f, 0.1f, 1f);

        [Tooltip("Sprite final da visão lateral (frente para a direita, sem rodas). Vazio = arte provisória.")]
        public Sprite sideSprite;

        [Tooltip("Sprite final da roda (visão lateral). Vazio = arte provisória.")]
        public Sprite wheelSprite;

        [Header("Ficha técnica")]
        [Tooltip("Saiu de fábrica carburado. A admissão dele é o carburador (corpo duplo, trio de 40, quadrijet); " +
                 "bicos e injeção programável só depois da Conversão para Injeção (ver InductionRules).")]
        public bool carbureted;
        public EngineSpec engine = new EngineSpec();
        public GearboxSpec gearbox = new GearboxSpec();
        public ChassisSpec chassis = new ChassisSpec();

        public DrivetrainType Drivetrain
        {
            get { return chassis.drivetrain; }
        }

        public int GearCount
        {
            get { return gearbox.gearRatios != null ? gearbox.gearRatios.Length : 0; }
        }

        /// <summary>Relação peso/potência de fábrica (kg/cv). Útil para ordenar a loja.</summary>
        public float StockWeightToPower
        {
            get { return engine.nominalPowerCv > 0f ? chassis.curbWeightKg / engine.nominalPowerCv : 0f; }
        }

        /// <summary>Nome com o ano de fabricação, como o jogo mostra: "Chevettão Tubarão (1974)".</summary>
        public string NameWithYear
        {
            get { return year > 0 ? displayName + " (" + year + ")" : displayName; }
        }
    }
}
