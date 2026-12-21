using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>
    /// Peça de hardware (Nível 1). Uma única classe cobre todos os slots: apenas a seção
    /// correspondente a <see cref="slot"/> é lida pelo <c>CarPhysicsCalculator</c>.
    /// As peças são universais; o preço escala por <see cref="CarData.partsCostMultiplier"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "Part_Nova", menuName = "Racha Brasil/Peça", order = 1)]
    public sealed class PartData : ScriptableObject
    {
        [Header("Identidade")]
        [Tooltip("ID estável usado no save. Nunca altere depois de publicar.")]
        public string id = "peca_nova";

        public string displayName = "Peça Nova";

        [TextArea(2, 4)]
        public string description = "";

        public PartSlot slot = PartSlot.Pistoes;

        [Tooltip("0 = original de fábrica; quanto maior, mais preparada.")]
        public int tier;

        [Tooltip("Selo de estágio na loja (Rua, Forte, Pista, Competição, Pro). Original = vem da tabela " +
                 "PartStages (por ID) ou da regra de reserva pelo tier. Leia por Stage.")]
        public PartStage stage;

        /// <summary>Selo de estágio desta peça (<see cref="PartStages.Of"/>).</summary>
        public PartStage Stage
        {
            get { return PartStages.Of(this); }
        }

        [Header("Economia e durabilidade")]
        [Tooltip("Preço base (R$). O preço final é multiplicado pelo fator do carro.")]
        public int basePriceBRL;

        [Range(0f, 0.2f)]
        [Tooltip("Fração de durabilidade perdida por puxada em uso normal (0,01 = 1%). " +
                 "O cálculo de desgaste multiplica isto por combustível, esforço, detonação etc.")]
        public float baseWearPerRun = 0.005f;

        [Range(0f, 1f)]
        [Tooltip("Custo para reparar 100% da durabilidade, como fração do preço da peça.")]
        public float repairCostFactor = 0.5f;

        [Tooltip("Peça billet: usinada de um bloco maciço. Só vale na Turbo A e nas pistas No Prep.")]
        public bool isBillet;

        // ------------------------------------------------------------------ MOTOR
        [Header("Motor (pistões, bielas, virabrequim, bloco) e resistência")]
        [Tooltip("Pistões, bielas, virabrequim, bloco, câmbio: múltiplo do torque que o motor original aguenta. " +
                 "O motor aguenta o MENOR valor entre pistões, bielas, virabrequim e bloco (elo mais fraco).")]
        public float torqueCapacityMult = 1f;

        [Tooltip("Pistões, junta, bloco e cabeçote: múltiplo da pressão de turbo segura do motor original. " +
                 "Vale o MENOR entre os quatro.")]
        public float boostToleranceMult = 1f;

        [Tooltip("Quanto da força do motor de fábrica a peça ainda carrega (0 a 1). 1 = peça original ou retrabalhada: " +
                 "os múltiplos valem sobre o motor original. 0 = peça de topo feita do zero: vale sobre um motor típico " +
                 "do mesmo tamanho, seja qual for o de fábrica. No meio, meio a meio (média geométrica).")]
        [Range(0f, 1f)] public float factoryStrengthShare = 1f;

        [Tooltip("Peças do topo (junta com o-ring, pistões Pro, bloco e cabeçote billet): pressão segura mínima (bar), " +
                 "seja qual for o motor original. Só vale quando as quatro têm; vale a MENOR. 0 = não tem.")]
        public float boostFloorBar;

        [Tooltip("Peças do topo (pistões Pro e bielas, virabrequim e bloco billet): torque que o motor aguenta (kgfm) " +
                 "num motor de 1,0 L, seja qual for o original. Cresce com a cilindrada elevada a 0,6 (motor pequeno " +
                 "aguenta mais por litro). Só vale quando as quatro têm; vale a MENOR. O motor aguenta o maior entre " +
                 "isto e o múltiplo do original. 0 = não tem.")]
        public float torqueFloorKgfmAtOneLiter;

        [Tooltip("Giro extra seguro (rpm) sobre o corte de fábrica. Pistões, bielas e virabrequim: vale o menor " +
                 "dos três (parte de baixo). Molas e válvulas: soma (parte de cima).")]
        public float revLimitBonusRpm;

        [Tooltip("Pistões sob medida: pontos de taxa de compressão sobre a original. Mais taxa = mais torque, " +
                 "mais detonação e menos pressão de turbo segura.")]
        public float compressionDelta;

        [Tooltip("Pistões sob medida: sobremedida do diâmetro (mm). Aumenta a cilindrada.")]
        public float boreOversizeMm;

        [Tooltip("Virabrequim sob medida: curso a mais (mm; negativo = curso menor). Aumenta a cilindrada " +
                 "e o torque, mas baixa o giro seguro (pistão mais rápido).")]
        public float strokeDeltaMm;

        [Tooltip("Virabrequim sob medida das versões antigas: vinha em kit com pistões de pino mais baixo, " +
                 "então o pistão não sobe além do bloco com o curso maior.")]
        public bool strokerKit;

        [Tooltip("Pistões sob medida: altura de compressão (centro do pino ao topo) a mais, em mm. Negativo = " +
                 "pino mais alto no pistão (compensa curso ou biela maiores).")]
        public float compressionHeightDeltaMm;

        [Tooltip("Bielas sob medida: comprimento a mais (mm), centro a centro.")]
        public float rodLengthDeltaMm;

        [Tooltip("Bloco sob medida: altura do deck a mais (mm). Bloco mais alto deixa usar biela mais longa.")]
        public float deckHeightDeltaMm;

        [Tooltip("Bloco: sobremedida máxima do diâmetro que as paredes dos cilindros aceitam (mm).")]
        public float maxBoreOversizeMm;

        [Tooltip("Bloco: quanto o curso pode crescer, em fração do original, antes de o contrapeso bater no bloco.")]
        public float maxStrokeGain;

        // --------------------------------------------------------------- CABEÇOTE
        [Header("Cabeçote, comando, admissão e escape")]
        [Tooltip("Multiplicador de fluxo de ar (torque em toda a curva). Cabeçote, comando, admissão e escape se multiplicam.")]
        public float airflowMult = 1f;

        [Tooltip("Quanto a faixa de potência sobe (rpm). Comando bravo empurra a potência para o alto.")]
        public float powerbandShiftRpm;

        [Range(0f, 0.4f)]
        [Tooltip("Perda extra de torque em baixa (0,10 = -10% na marcha lenta, sumindo até o giro de torque máximo).")]
        public float lowEndTorqueLoss;

        [Tooltip("Escape: multiplica o fluxo de escape que a turbina precisa para encher (0,9 = enche 10% antes). 1 = neutro.")]
        public float spoolFlowMult = 1f;

        [Tooltip("Comando: duração (graus). Só informativo; base das medidas do comando sob medida.")]
        public float camDurationDeg;

        [Tooltip("Comando: levante da válvula (mm). Tem de caber no curso das molas. 0 = 9,5 mm.")]
        public float camLiftMm;

        [Tooltip("Cabeçote: válvula de admissão maior que a de fábrica (mm).")]
        public float valveSizeMm;

        [Tooltip("Molas: levante máximo antes de as espiras encostarem (mm). 0 = 12 mm.")]
        public float springMaxLiftMm;

        // ---------------------------------------------------------------- TURBINA
        [Header("Turbina")]
        [Tooltip("Turbina original de fábrica: vazão e resposta são derivadas do motor do carro.")]
        public bool isFactoryMatchedTurbo;

        [Tooltip("Pressão máxima que a turbina sustenta (bar).")]
        public float turboMaxBoostBar;

        [Tooltip("Potência máxima (cv, na gasolina) que a vazão do compressor suporta. Turbina pequena 'afoga' motor grande.")]
        public float turboFlowCapacityCv;

        [Tooltip("Fluxo de escape para pressão total, em litros × rpm. Ex.: 8000 = enche a 4000 rpm num 2.0 " +
                 "e só a 8000 rpm num 1.0 (turbo lag severo em motor pequeno).")]
        public float turboFullSpoolFlow;

        [Tooltip("Constante de tempo de enchimento (s) já no fluxo ideal. Roletada enche mais rápido.")]
        public float turboSpoolTimeSec = 0.4f;

        [Tooltip("Quantas turbinas (2 = biturbo). Só informativo.")]
        public int turboCount = 1;

        [Tooltip("Turbina sob medida: A/R da carcaça quente. 0 = não informado.")]
        public float turboAR;

        [Tooltip("Turbina sob medida: A/R da carcaça fria (do compressor). 0 = não informado.")]
        public float turboColdAR;

        [Tooltip("Turbina sob medida: diâmetro do rotor do compressor (mm). 0 = não informado.")]
        public float turboCompressorWheelMm;

        [Tooltip("Turbina sob medida: diâmetro do rotor da turbina, o do lado quente (mm). 0 = não informado.")]
        public float turboTurbineWheelMm;

        [Tooltip("Turbina sob medida: eixo (0 = bucha, 1 = roletado, 2 = roletado cerâmico). -1 = não informado.")]
        public int turboShaft = -1;

        [Tooltip("Pressão fixa da válvula de alívio quando NÃO há controle eletrônico de pressão (bar).")]
        public float wastegateSpringBar = 0.5f;

        [Header("Wastegate e intercooler")]
        [Tooltip("Wastegate externa: pressão a mais que a turbina consegue segurar sem a válvula abrir antes da hora (bar).")]
        public float wastegateExtraBoostBar;

        [Tooltip("Wastegate externa: multiplica o tempo de enchimento (0,9 = enche 10% mais rápido). 1 = neutro.")]
        public float spoolTimeMult = 1f;

        [Tooltip("Wastegate externa: vazão de turbina (cv) que a válvula alivia por inteiro, por turbina. Turbina maior " +
                 "que isso não segura pressão baixa: o escape que não passa pela válvula empurra a turbina acima do " +
                 "mapa. 0 = válvula interna da turbina (só existe em turbina abaixo de 60 mm).")]
        public float wastegateValveCv;

        [Range(0f, 1f)]
        [Tooltip("Intercooler: quanto esfria o ar comprimido. 0 = nenhum/original, 1 = perfeito. " +
                 "Mais ar por bar de pressão e menos detonação.")]
        public float intercoolerEfficiency;

        // ---------------------------------------------------------------- INJEÇÃO
        [Header("Alimentação (módulo, bicos, bomba)")]
        [Tooltip("Injeção programável (libera mapa de ponto, metanol e nitrometano).")]
        public bool isProgrammable;

        [Tooltip("Nível do módulo programável: 1 = básico (mapas, 2-step, shift light), 2 = completo " +
                 "(soma compensações por tempo e pressão por marcha). 0 com isProgrammable = básico.")]
        public int ecuTier;

        [Tooltip("Libera o Two-Step (corte de giro de largada).")]
        public bool hasTwoStep;

        [Tooltip("Libera o ajuste da pressão de turbo no mapa.")]
        public bool hasBoostControl;

        [Tooltip("Bicos: vazão de cada bico (lb/h). 0 = bicos/carburador original (potência nominal × 1,35). " +
                 "A vazão total cresce com o número de cilindros: o mesmo jogo de bicos rende o dobro num V8.")]
        public float injectorLbPerHour;

        [Tooltip("Bicos por cilindro (2 = rampa dupla).")]
        public int injectorsPerCylinder = 1;

        [Tooltip("Bomba: potência (cv na gasolina, motor aspirado) que a bomba alimenta. Com turbo o motor gasta 20% " +
                 "a mais por cv (consumo específico 0,6 contra 0,5). 0 = bomba original (potência nominal × 1,35).")]
        public float fuelPumpCapacityCv;

        /// <summary>
        /// cv na gasolina por lb/h de bico num motor aspirado: consumo específico 0,5 lb/cv·h e 80% de abertura
        /// (manual da FuelTech). Com turbo o consumo é 0,6 (1,33 cv por lb/h); o etanol pede 1,4× e o metanol 2,1×
        /// a vazão da gasolina.
        /// </summary>
        public const float CvPerInjectorLbPerHour = 1.6f;

        /// <summary>Vazão dos bicos neste motor, em cv na gasolina (0 = original).</summary>
        public float InjectorFlowCv(EngineSpec engine)
        {
            if (injectorLbPerHour <= 0f || engine == null) return 0f;
            return injectorLbPerHour * Mathf.Max(1, injectorsPerCylinder) * engine.cylinders * CvPerInjectorLbPerHour;
        }

        // ----------------------------------------------------------------- CÂMBIO
        [Header("Transmissão (câmbio, embreagem, diferencial)")]
        [Tooltip("Câmbio e diferencial: múltiplo do torque que o câmbio original aguenta. Vale o menor dos dois.")]
        public float gearboxCapacityMult = 1f;

        [Tooltip("Diferencial: quanto do torque ele manda para a roda que agarra mais, em múltiplos do da roda que " +
                 "patina (razão de bias). 0 ou 1 = aberto (as duas rodas ficam com o torque da que tem menos chão); " +
                 "autoblocante ~1,6; blocante ~6; spool (travado) 100.")]
        public float diffBiasRatio;

        [Tooltip("Tempo de troca (s). 0 = usa o tempo do câmbio original do carro.")]
        public float shiftTimeSec;

        [Tooltip("Permite alterar relações de marcha e diferencial no acerto.")]
        public bool allowsCustomRatios;

        [Tooltip("Engate rápido: troca sem tirar o pé, mantendo parte do torque e a pressão do turbo.")]
        public bool powerShift;

        // -------------------------------------------------------------- EMBREAGEM
        [Header("Embreagem")]
        [Tooltip("Quanto ela agarra na largada: torque que passa no giro de largada ÷ torque do motor ali. " +
                 "Acima de 1 'gruda' (mais força, o giro cai, mais tranco); abaixo de 1 desliza e segura o giro.")]
        public float clutchGrab = 1f;

        [Tooltip("Quanto a capacidade sobe por segundo depois de soltar (platô fechando). Alto = casa rápido.")]
        public float clutchClampPerSec = 1f;

        [Tooltip("Multiplica o tranco de largada no câmbio.")]
        public float clutchShockMult = 1f;

        [Tooltip("Torque que ela segura sem patinar, em vezes o torque nominal do motor de fábrica (o disco de " +
                 "cada carro é do tamanho do motor dele). Na deslizante é a parte das molas com a pressão base no máximo.")]
        public float clutchCapacityX = 1.5f;

        [Tooltip("Energia patinada (kJ) em que ela perde metade da capacidade: capacidade ÷ (1 + (energia / este valor)²). " +
                 "Uma largada normal quase não pesa; patinar a puxada toda queima. Disco orgânico vitrifica cedo; cerâmica aguenta calor.")]
        public float clutchHeatHalfKj = 200f;

        [Tooltip("Deslizante de arrancada: sem pedal na largada; aperta pela pressão base das molas e pelos " +
                 "contrapesos, que apertam mais quanto mais alto o giro. Regulável no acerto.")]
        public bool clutchSlipper;

        [Tooltip("Deslizante: capacidade dos contrapesos no corte de fábrica com o contrapeso máximo, em vezes o torque nominal.")]
        public float clutchCounterweightX;

        // -------------------------------------------------------------- SUSPENSÃO
        [Header("Suspensão")]
        [Range(0f, 1f)]
        [Tooltip("Controle de transferência de peso na largada. 0 = original, 1 = drag.")]
        public float weightTransferControl;

        [Range(0f, 1f)]
        [Tooltip("Capacidade de copiar piso irregular (pistas No Prep). 1 = perfeito.")]
        public float bumpCompliance = 0.5f;

        [Tooltip("Wheelie bar: permite usar 100% da transferência de peso sem empinar demais.")]
        public bool hasWheelieBar;

        // ------------------------------------------------------------------ PNEUS
        [Header("Pneus")]
        public TireType tireType = TireType.Rua;

        [Tooltip("Drag radial: radial de competição (composto mole, carcaça de arrancada). Proibido na Turbo C, " +
                 "que só aceita pneu de rua e semi-slick.")]
        public bool dragRadial;

        [Tooltip("Usa o atrito do pneu original do carro (CarData.chassis.stockTireMu) em vez de baseMu.")]
        public bool usesCarStockCompound;

        [Tooltip("Coeficiente de atrito de pico em pista com VHT (grip 1,0), pneu na temperatura ideal.")]
        public float baseMu = 0.9f;

        [Tooltip("Quanto o pneu depende do tratamento da pista: atrito = baseMu × grip^sensibilidade. Slick = 1,0.")]
        public float prepSensitivity = 0.25f;

        [Range(0f, 0.5f)]
        [Tooltip("Fração de tração perdida quando o pneu patina de verdade (atrito cinético < estático).")]
        public float spinLoss = 0.30f;

        [Range(0f, 1f)]
        [Tooltip("Largura usada: 0 = largura original do carro, 1 = máxima que cabe na caixa de roda.")]
        public float widthFraction;

        [Tooltip("Largura escolhida na compra (mm). 0 = a largura de widthFraction no carro.")]
        public float tireWidthMm;

        [Tooltip("Calibragem ideal para arrancada (psi).")]
        public float optimalPressurePsi = 26f;

        [Range(0f, 1f)]
        [Tooltip("Início da zona ideal (verde) de temperatura do burnout, de 0 a 1.")]
        public float optimalTempMin = 0.15f;

        [Range(0f, 1f)]
        [Tooltip("Fim da zona ideal (verde) de temperatura do burnout, de 0 a 1.")]
        public float optimalTempMax = 0.45f;

        [Range(0f, 0.6f)]
        [Tooltip("Perda de aderência com o pneu totalmente frio.")]
        public float coldGripPenalty = 0.06f;

        [Range(0f, 0.6f)]
        [Tooltip("Perda de aderência com o pneu totalmente superaquecido.")]
        public float hotGripPenalty = 0.25f;

        [Tooltip("Velocidade com que o burnout aquece o pneu (fração da barra por segundo, pé no fundo).")]
        public float burnoutHeatRate = 0.25f;

        [Tooltip("Coeficiente de resistência à rolagem.")]
        public float rollingResistance = 0.013f;

        [Tooltip("Atrito disponível para frenagem após a chegada (slick de arrancada freia mal).")]
        public float brakingMu = 0.9f;

        // ------------------------------------------------------ PESO (todas as peças)
        [Header("Peso (qualquer peça)")]
        [Tooltip("Peso a mais (kg; negativo = alívio) em relação à peça original.")]
        public float weightDeltaKg;

        [Tooltip("Peso a mais em fração do peso de fábrica do carro (alívio de peso: -0,05 = 5% mais leve).")]
        public float curbWeightDeltaFraction;

        [Range(0f, 1f)]
        [Tooltip("Que parte do peso a mais (ou a menos) fica no eixo dianteiro.")]
        public float weightFrontShare = 0.5f;

        [Tooltip("O peso a mais vai sobre o eixo de tração (lastro), seja ele qual for.")]
        public bool weightOverDriveAxle;

        [Tooltip("O peso a mais fica no cofre do motor (turbina, intercooler, câmbio...): na frente ou atrás, " +
                 "conforme o carro tem o motor na frente ou atrás (Fusca, Brasília).")]
        public bool weightAtEngine;

        [Tooltip("Peso que muda de lugar (kg) do eixo dianteiro para o de tração, sem mudar o total (bateria na traseira).")]
        public float weightMovedToDriveAxleKg;

        [Tooltip("Altura do centro de gravidade a mais (mm; negativo = mais baixo).")]
        public float cgHeightDeltaMm;

        // --------------------------------------------- MOTOR: VOLANTE, ÓLEO, ACESSÓRIOS
        [Header("Volante, polias, cárter e bomba de óleo")]
        [Tooltip("Volante: multiplica a inércia do volante (que é parte da inércia do motor). 1 = original.")]
        public float flywheelInertiaMult = 1f;

        [Tooltip("Polias e acessórios: multiplica a potência que chega no volante (menos arrasto de acessórios).")]
        public float accessoryPowerMult = 1f;

        [Tooltip("Cárter: aceleração (g) até onde o óleo fica no pescador. 0 = original.")]
        public float oilControlG;

        [Tooltip("Cárter seco: o óleo fica num reservatório e precisa de bomba externa com estágios de retorno.")]
        public bool drySump;

        [Tooltip("Bomba de óleo externa: número de estágios (1 de pressão + os de retorno). 0 = bomba interna.")]
        public int oilPumpStages;

        // ------------------------------------------------- IGNIÇÃO, NITRO, ÁGUA-METANOL
        [Header("Ignição, nitro e água-metanol")]
        [Tooltip("Ignição: carga no cilindro (bar de pressão equivalentes) que a faísca ainda acende. 0 = original.")]
        public float ignitionMaxLoadBar;

        [Tooltip("Ignição: graus a menos de detonação (vela fria). Positivo = alivia.")]
        public float ignitionKnockReliefDeg;

        [Tooltip("Nitro: potência a mais (cv) do kit no máximo.")]
        public float nitroShotCv;

        [Tooltip("Nitro molhado: o kit traz o próprio combustível. Seco: o combustível a mais vem dos bicos.")]
        public bool nitroWet;

        [Tooltip("Nitro: giro mínimo em que o kit abre (rpm).")]
        public float nitroMinRpm;

        [Tooltip("Nitro: custo de recarga por puxada no máximo (R$).")]
        public int nitroRefillBRL;

        [Range(0f, 1f)]
        [Tooltip("Água-metanol: quanto alivia a detonação por bar de pressão (0,3 = 30%).")]
        public float waterMethKnockRelief;

        [Range(0f, 1f)]
        [Tooltip("Água-metanol: quanto esfria o ar comprimido (soma ao intercooler).")]
        public float waterMethCooling;

        // -------------------------------------------------------------- BLOW-OFF
        [Header("Blow-off")]
        [Range(0f, 1f)]
        [Tooltip("Quanto da rotação da turbina sobra depois de uma troca com o pé tirado (0 = sem válvula: o " +
                 "compressor engasga e freia a turbina).")]
        public float blowOffRetention;

        // ------------------------------------------------- CÂMBIO AUTOMÁTICO E CONVERSOR
        [Header("Câmbio automático e conversor")]
        [Tooltip("Câmbio automático (planetário + conversor de torque, sem embreagem).")]
        public bool isAutomatic;

        [Tooltip("Câmbio automático: as relações de fábrica dele.")]
        public float[] automaticGearRatios;

        [Tooltip("Conversor: giro de estol (rpm) com o motor dando todo o torque, carro parado.")]
        public float converterStallRpm;

        [Tooltip("Conversor: multiplicação de torque no estol (2,0 = dobra).")]
        public float converterStallTorqueRatio = 2f;

        // ------------------------------------------------ CARDÃ, RODAS, PNEU DA FRENTE
        [Header("Cardã, rodas e pneus da frente")]
        [Tooltip("Cardã, rodas e pneus da frente: multiplica a inércia que gira (1 = original).")]
        public float rotatingInertiaMult = 1f;

        [Tooltip("Rodas com beadlock: o pneu não gira no aro com pouca pressão.")]
        public bool beadlock;

        [Tooltip("Pneus da frente: multiplica a resistência ao rolamento do eixo que não traciona.")]
        public float frontRollingMult = 1f;

        // ------------------------------------------------ BARRAS, AMORTECEDORES, GAIOLA
        [Header("Barras de tração, amortecedores e gaiola")]
        [Range(0f, 1f)]
        [Tooltip("Barras de tração / amortecedores: controle de transferência de peso somado ao da suspensão.")]
        public float tractionControlBonus;

        [Tooltip("Four-link: anti-squat regulável no acerto.")]
        public bool adjustableAntiSquat;

        [Range(0f, 1f)]
        [Tooltip("Barras de tração: quanto seguram o eixo (ou o motor) na largada. Sem elas, com pneu que agarra, o " +
                 "eixo pula (wheel hop): a força chega aos trancos e uma roda alivia. 0 = sem barras, 1 = four-link de competição.")]
        public float launchHopControl;

        [Range(0f, 1f)]
        [Tooltip("Amortecedores: quanto controlam a transferência de peso na largada. Na tração traseira o peso chega " +
                 "mais depressa ao eixo de tração; na dianteira demora mais a sair dele. 0 = amortecedor de rua.")]
        public float damperLaunchControl;

        [Range(0f, 1f)]
        [Tooltip("Amortecedores: quanto a regulagem de extensão e compressão mexe no carro (0 = não regula).")]
        public float damperRange;

        [Tooltip("Amortecedores: regulagem de extensão e compressão no acerto.")]
        public bool adjustableDampers;

        [Range(0f, 1f)]
        [Tooltip("Gaiola: rigidez que ela dá ao monobloco (0 = nenhuma, 1 = gaiola completa).")]
        public float chassisStiffness;

        [Tooltip("Gaiola: nível de proteção (1 = santo antônio, 2 = gaiola de 6 pontos, 3 = gaiola completa).")]
        public int cageLevel;

        // ----------------------------------------------------------- SOB MEDIDA
        /// <summary>
        /// As medidas, se esta peça é uma encomenda sob medida (special order); null nas peças do catálogo.
        /// Uma peça sob medida é uma cópia da peça base com os números ajustados (<see cref="SpecialOrders"/>).
        /// </summary>
        [System.NonSerialized] public SpecialOrder specialOrder;

        /// <summary>
        /// Pneu numa largura escolhida (<see cref="TireSizes"/>): o pneu do catálogo de onde ele saiu.
        /// null nas peças do catálogo.
        /// </summary>
        [System.NonSerialized] public PartData sizeBase;

        /// <summary>Peça do catálogo de onde a sob medida (ou o pneu na largura escolhida) saiu; ela mesma, se for do catálogo.</summary>
        public PartData BasePart
        {
            get
            {
                if (specialOrder != null && specialOrder.basePart != null) return specialOrder.basePart;
                return sizeBase ?? this;
            }
        }

        public bool IsSpecialOrder
        {
            get { return specialOrder != null; }
        }

        /// <summary>Pneu comprado numa largura escolhida (não a padrão do catálogo).</summary>
        public bool IsSizedTire
        {
            get { return sizeBase != null; }
        }

        /// <summary>Variação de uma peça do catálogo: sob medida ou pneu em outra largura.</summary>
        public bool IsVariant
        {
            get { return specialOrder != null || sizeBase != null; }
        }

        /// <summary>Cópia campo a campo (a base de uma peça sob medida).</summary>
        public PartData CreateCopy()
        {
            var copy = CreateInstance<PartData>();
            System.Reflection.FieldInfo[] fields = typeof(PartData).GetFields(
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.DeclaredOnly);
            for (int i = 0; i < fields.Length; i++)
                if (!fields[i].IsLiteral && !fields[i].IsInitOnly) fields[i].SetValue(copy, fields[i].GetValue(this));
            copy.specialOrder = null;
            copy.sizeBase = null;
            copy.name = name;
            return copy;
        }

        /// <summary>
        /// Nome na loja para este carro. As peças são universais e aparecem só com o nome ("Bicos 60 lb",
        /// "Comando 272°"), sem o motor do carro.
        /// </summary>
        public string DisplayNameFor(CarData car)
        {
            return displayName;
        }

        /// <summary>Preço da peça para um carro específico.</summary>
        public int GetPrice(CarData car)
        {
            float mult = car != null ? car.partsCostMultiplier : 1f;
            return Mathf.RoundToInt(basePriceBRL * mult / 10f) * 10;
        }

        /// <summary>
        /// Quanto a peça vale para reparo e revenda. Peça de loja vale o preço; a original de
        /// fábrica não tem preço de loja, então vale uma fração do preço do carro.
        /// </summary>
        public int GetReferenceValue(CarData car)
        {
            if (basePriceBRL > 0 || car == null) return GetPrice(car);
            return Mathf.RoundToInt(car.priceBRL * StockValueShare(slot) / 10f) * 10;
        }

        /// <summary>Fração do preço do carro que cada conjunto original representa.</summary>
        public static float StockValueShare(PartSlot slot)
        {
            switch (slot)
            {
                case PartSlot.Pistoes: return 0.05f;
                case PartSlot.Bielas: return 0.04f;
                case PartSlot.Virabrequim: return 0.04f;
                case PartSlot.Bloco: return 0.03f;
                case PartSlot.Cabecote: return 0.04f;
                case PartSlot.Comando: return 0.02f;
                case PartSlot.Turbina: return 0.07f;
                case PartSlot.Modulo: return 0.02f;
                case PartSlot.Cambio: return 0.06f;
                case PartSlot.Suspensao: return 0.04f;
                case PartSlot.Pneus:
                case PartSlot.Paraquedas: return 0.03f;
                case PartSlot.Rodas: return 0.03f;
                case PartSlot.Amortecedores: return 0.015f;
                case PartSlot.Volante:
                case PartSlot.Cardan: return 0.01f;
                case PartSlot.Polias:
                case PartSlot.Carter:
                case PartSlot.BombaOleo:
                case PartSlot.Ignicao:
                case PartSlot.BlowOff:
                case PartSlot.PneusDianteiros: return 0.005f;
                // Sem nitro, sem gaiola, sem lastro...: o "original" não é peça nenhuma.
                case PartSlot.Nitro:
                case PartSlot.AguaMetanol:
                case PartSlot.Conversor:
                case PartSlot.BarrasTracao:
                case PartSlot.Gaiola:
                case PartSlot.Alivio:
                case PartSlot.Lastro: return 0f;
                default: return 0.015f;
            }
        }

        /// <summary>Custo para reparar a peça de <paramref name="condition"/> (0..1) até 100%.</summary>
        public int GetRepairCost(CarData car, float condition)
        {
            float missing = 1f - Mathf.Clamp01(condition);
            return Mathf.RoundToInt(GetReferenceValue(car) * repairCostFactor * missing);
        }
    }
}
