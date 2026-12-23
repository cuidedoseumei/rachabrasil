namespace RachaBrasil.Physics
{
    /// <summary>
    /// Constantes de física e de balanceamento. Tudo que é "número mágico" do motor de física
    /// mora aqui, para o balanceamento ser feito em um único lugar.
    /// </summary>
    public static class PhysicsConstants
    {
        // ------------------------------------------------------------------ unidades
        public const float Gravity = 9.80665f;
        /// <summary>1 kgfm = 9,80665 N·m.</summary>
        public const float KgfmToNm = 9.80665f;
        /// <summary>CV = torque (kgfm) × rpm / 716,2.</summary>
        public const float CvFactor = 716.2f;
        public const float MsToKmh = 3.6f;

        // ------------------------------------------------ comando e respiração do motor
        /// <summary>Faixa (rpm) que o comando pode subir com cabeçote, admissão e escape de fábrica.</summary>
        public const float CamBandSupportBaseRpm = 400f;
        /// <summary>Faixa a mais (rpm) por 100% de fluxo a mais em cabeçote, admissão e escape (+7% de fluxo = +630 rpm).</summary>
        public const float CamBandSupportRpmPerFlow = 9000f;
        /// <summary>Parte da faixa do comando que o motor ainda aproveita além do que o resto respira.</summary>
        public const float CamBandUnsupportedShare = 0.15f;
        public const float SixtyFeetM = 18.288f;
        /// <summary>Parciais da papeleta entre os 60 pés e a chegada (as pistas daqui marcam em metros).</summary>
        public const float Distance100M = 100f;
        public const float Distance300M = 300f;
        /// <summary>
        /// Rollout: o cronômetro da pista só dispara quando o pneu dianteiro sai do feixe de Stage
        /// (~30 cm depois de o carro começar a andar), como em uma pista real.
        /// </summary>
        public const float RolloutM = 0.30f;
        public const float Distance201M = 201.168f;
        public const float Distance402M = 402.336f;

        // ----------------------------------------------------------------- atmosfera
        public const float SeaLevelPressureBar = 1.01325f;
        /// <summary>Temperatura de referência da ficha técnica (20 °C, norma DIN).</summary>
        public const float ReferenceTempK = 293.15f;
        public const float AirGasConstant = 287.05f;

        // --------------------------------------------------------------- integração
        /// <summary>Passo fixo da simulação. O mesmo para jogador, IA e fantasmas (determinismo).</summary>
        public const float FixedDt = 1f / 120f;
        public const float MaxRunTimeSec = 60f;

        // -------------------------------------------------------------------- massas
        public const float DriverMassKg = 75f;
        /// <summary>Inércia de cada conjunto roda+pneu (kg·m²).</summary>
        public const float WheelInertiaKgM2 = 0.9f;
        /// <summary>Inércia do motor = base + por litro (kg·m²).</summary>
        public const float EngineInertiaBaseKgM2 = 0.08f;
        public const float EngineInertiaPerLiterKgM2 = 0.04f;

        // --------------------------------------------------------------------- motor
        /// <summary>Queda de torque na marcha lenta em relação ao pico (motor original).</summary>
        public const float BaseLowEndDeficit = 0.28f;
        /// <summary>Fração do torque que sobra batendo no corte de giro.</summary>
        public const float LimiterTorqueFactor = 0.15f;
        /// <summary>Freio-motor com o pé fora, como fração do torque máximo (no giro de corte).</summary>
        public const float EngineBrakeFraction = 0.10f;
        /// <summary>
        /// Perda por contrapressão de escape em motor com turbina instalada: a base (a turbina no caminho do
        /// escape) mais um tanto por bar de pressão, porque a turbina precisa de mais pressão no escape para
        /// soprar mais (bombeamento e gás queimado que sobra no cilindro). Com 1 bar dá ~6%, com 6 bar ~12%.
        /// </summary>
        public const float TurboBackpressureBaseLoss = 0.05f;
        public const float TurboBackpressureLossPerBar = 0.012f;
        /// <summary>
        /// Rendimento do compressor: o ar sai dele mais quente que na compressão ideal,
        /// T2 = T1 × (1 + (RP^0,2857 − 1) / rendimento). Mapas de turbina ficam entre 0,65 e 0,78.
        /// </summary>
        public const float CompressorEfficiency = 0.72f;
        /// <summary>Expoente da compressão ideal do ar, (γ − 1)/γ com γ = 1,4.</summary>
        public const float AirCompressionExponent = 0.2857f;

        /// <summary>
        /// Teto de enchimento do motor aspirado: pressão média efetiva (bar) no torque máximo, na gasolina e
        /// com o ponto de fábrica, de que um motor de duas e de quatro válvulas por cilindro se aproxima com
        /// cabeçote, comando, admissão e escape. Carro de rua fica entre 9 e 13 bar; aspirado de corrida, 15 a 16.
        /// </summary>
        public const float NaBmepCeilingTwoValveBar = 14f;
        public const float NaBmepCeilingFourValveBar = 15f;
        /// <summary>Folga mínima até o teto (motor de fábrica que já nasce perto dele ainda ganha um pouco).</summary>
        public const float NaMinHeadroom = 0.06f;
        /// <summary>1 bar de pressão média efetiva = este torque (kgfm) por litro, num quatro tempos.</summary>
        public const float KgfmPerLiterPerBmepBar = 0.81146f;

        /// <summary>
        /// Atrito que cresce com a velocidade média do pistão (Chen-Flynn): bar de pressão média de atrito
        /// = linear × v + quadrático × v², v em m/s. Só o que passa do motor de fábrica no mesmo ponto da
        /// curva entra na conta (a ficha técnica já traz o atrito original): levar a potência para giro mais
        /// alto, ou aumentar o curso, custa torque.
        /// </summary>
        public const float FrictionBarPerMs = 0.09f;
        public const float FrictionBarPerMs2 = 0.0009f;
        /// <summary>Velocidade com que o motor sobe de giro sem carga (rpm/s).</summary>
        public const float FreeRevRateRpmPerSec = 7000f;

        // --------------------------------------------------------------------- ponto
        /// <summary>
        /// Avanço sobre o mapa padrão (conservador, de fábrica) em que o motor faz o torque máximo (MBT).
        /// Até ele o ganho é uma curva que rende mais nos primeiros graus e achata perto do MBT:
        /// ganho = TimingMbtGain × (1 − (1 − avanço/MBT)²). Passando do MBT o torque cai.
        /// </summary>
        public const float TimingMbtDeg = 8f;
        /// <summary>
        /// Torque a mais no MBT em relação ao mapa padrão (+1° ≈ +0,8%, +4° ≈ +2,6%): mapa de fábrica já
        /// trabalha a poucos graus do ponto ideal.
        /// </summary>
        public const float TimingMbtGain = 0.035f;
        /// <summary>Perda por grau atrasado (e por grau adiantado além do MBT).</summary>
        public const float TimingLossPerDeg = 0.012f;
        /// <summary>Cada bar de turbo consome estes graus da margem de detonação do combustível.</summary>
        public const float KnockDegPerBar = 4f;

        /// <summary>Intercooler perfeito: fração da detonação por bar que ele tira.</summary>
        public const float IntercoolerKnockRelief = 0.35f;
        /// <summary>Mistura 100% pobre equivale a estes graus de detonação.</summary>
        public const float LeanKnockDeg = 25f;

        // ------------------------------------------------------- injeção programável
        /// <summary>Lambda do mapa padrão em carga total: aspirado e turbo (turbo vem mais rico, por segurança).</summary>
        public const float BaseLambdaNa = 0.85f;
        public const float BaseLambdaTurbo = 0.78f;
        /// <summary>Lambda de máxima potência e a queda em volta dele: potência ∝ 1 − k·(λ − λ_max)².</summary>
        public const float BestPowerLambda = 0.87f;
        public const float LambdaPowerK = 3f;
        /// <summary>Mistura mais rica esfria a câmara: graus de detonação a menos por % de enriquecimento, até um teto.</summary>
        public const float RichCoolingDegPerPct = 0.15f;
        public const float RichCoolingMaxDeg = 3f;
        /// <summary>Faixa do ponto total (ajuste rápido + mapas + tempo) em relação ao mapa padrão.</summary>
        public const float EcuTimingMinDeg = -30f;
        public const float EcuTimingMaxDeg = 16f;
        /// <summary>Fluxo extra de escape por grau de atraso no 2-step (10° = +35%, o padrão).</summary>
        public const float TwoStepSpoolPerRetardDeg = 0.035f;
        /// <summary>Desgaste extra da turbina por segundo no 2-step e por unidade de calor acima do padrão.</summary>
        public const float TwoStepHeatWearK = 0.30f;
        /// <summary>Faixa de progressão do corte da rotação por tempo (rpm).</summary>
        public const float TractionCutProgressionRpm = 200f;

        // --------------------------------------------------------------------- turbo
        /// <summary>A turbina começa a encher nesta fração do fluxo de pressão total.</summary>
        public const float SpoolStartFraction = 0.45f;
        /// <summary>Two-step (ponto atrasado) joga calor no escape e ajuda a encher parado.</summary>
        public const float TwoStepSpoolBonus = 1.35f;
        /// <summary>Acelerando parado sem two-step quase não há energia no escape.</summary>
        public const float NoLoadSpoolFactor = 0.40f;
        /// <summary>Queda da pressão ao tirar o pé (o eixo da turbina continua girando por inércia).</summary>
        public const float BoostDecayTauSec = 0.60f;
        public const float FactoryTurboFlowMargin = 1.30f;
        public const float FactoryTurboSpoolTimeSec = 0.30f;
        /// <summary>Folga de vazão do sistema de combustível original sobre a potência nominal.</summary>
        public const float StockFuelFlowMargin = 1.35f;

        // ---- wastegate
        /// <summary>
        /// Turbina com vazão por turbina a partir disto (rotor de 60 mm, 0,25 cv/mm²) não tem válvula interna: a
        /// carcaça de turbina grande é feita para wastegate externa.
        /// </summary>
        public const float InternalWastegateMaxTurboCv = 900f;
        /// <summary>
        /// A válvula interna (furo na carcaça, aberto por uma haste) alivia esta fração da vazão da própria turbina: a
        /// carcaça pequena é feita para ela.
        /// </summary>
        public const float InternalWastegateFlowShare = 1.0f;
        /// <summary>
        /// A pressão da válvula aberta (boost creep) começa quando o escape passa da vazão de pressão cheia e chega
        /// toda a esta vazão × a de pressão cheia (giro alto, ou o two-step com a turbina cheia).
        /// </summary>
        public const float WastegateCreepFullFlowMult = 1.3f;

        // ---- consumo (manual da FuelTech)
        /// <summary>Consumo específico (lb/cv·h): aspirado 0,5; turbo 0,6 (mistura mais rica para segurar a detonação).</summary>
        public const float NaBsfc = 0.5f;
        public const float TurboBsfc = 0.6f;
        /// <summary>Vazão de combustível por cv em relação à gasolina: etanol 1,4×, metanol 2,1×, nitrometano ~4,5×.</summary>
        public const float EthanolFlowFactor = 1.4f;
        public const float MethanolFlowFactor = 2.1f;
        public const float NitromethaneFlowFactor = 4.5f;

        // --------------------------------------------------------------- transmissão
        public const float DrivetrainEfficiencyFwd = 0.90f;
        public const float DrivetrainEfficiencyRwd = 0.88f;
        public const float DrivetrainEfficiencyAwd = 0.86f;
        /// <summary>Fração do torque mantida durante a troca com engate rápido.</summary>
        public const float PowerShiftTorqueFactor = 0.30f;
        /// <summary>
        /// Embreagem da largada: no giro de largada ela passa o torque que o motor faz ali (no giro e
        /// na pressão em que o carro largou) × o quanto ela agarra (<c>clutchGrab</c> da peça; a
        /// original é 1). Com 1 o motor fica no giro de largada enquanto ela patina: o two-step
        /// "segura a rotação" e a pressão vira força na saída.
        /// </summary>
        /// <summary>
        /// A capacidade da embreagem cresce com o giro do motor (giro/giro_de_largada)^expoente, como
        /// numa embreagem centrífuga de arrancada: se o motor sobe, ela aperta e o segura.
        /// </summary>
        public const float ClutchRpmExponent = 2f;
        /// <summary>
        /// Energia de patinação (kJ) que gasta a embreagem o equivalente a mais um desgaste-base.
        /// A capacidade dela também sobe com o tempo depois de soltar (<c>clutchClampPerSec</c> da peça).
        /// </summary>
        public const float ClutchSlipWearRefKj = 60f;

        /// <summary>
        /// Pressão segura mínima (bar) de um motor com as quatro peças do topo (junta com o-ring, pistões
        /// Pro, bloco e cabeçote billet), seja qual for o motor original.
        /// </summary>
        public const float TopEngineBoostFloorBar = 5.5f;

        /// <summary>
        /// Torque das peças do topo pela cilindrada: atOneLiter × litros^isto. Abaixo de 1, motor pequeno aguenta
        /// mais por litro, como nos recordes.
        /// </summary>
        public const float TopEngineTorqueSizeExponent = 0.6f;

        /// <summary>
        /// Miolo de um motor típico, em kgfm por litro^0,6 (a mediana dos aspirados nacionais: AP, Kadett,
        /// Opala, Civic ficam entre 21 e 26). Peça de reposição que não carrega a força de fábrica vale sobre
        /// este motor: forjado num Evo não vira 4× um miolo que já era forte.
        /// </summary>
        public const float TypicalInternalsKgfmPerSizedLiter = 22f;

        /// <summary>Pressão segura de um motor típico (bar), base das peças que não carregam a de fábrica.</summary>
        public const float TypicalSafeBoostBar = 0.8f;

        // -------------------------------------------------------------------- tração
        public const float ReferenceTireWidthMm = 205f;
        public const float TireWidthExponent = 0.30f;
        /// <summary>
        /// No slick de arrancada a largura pesa mais: borracha mole, mais área de contato e parede
        /// que torce e assenta no chão. É ele que dá chão aos carros mais fortes.
        /// </summary>
        public const float SlickWidthExponent = 0.60f;
        /// <summary>
        /// Tração dianteira: fração da transferência de peso que ainda tira peso da frente, sem e com a
        /// suspensão de arrancada no máximo (traseira travada que não deixa o carro sentar).
        /// </summary>
        public const float FwdTransferUseStock = 1.00f;
        public const float FwdTransferUseDrag = 0.00f;
        public const float PressureGripLoss = 0.35f;
        public const float MinPressureGripFactor = 0.65f;
        public const float NoPrepPressureFactor = 0.90f;
        public const float BumpGripLoss = 0.40f;
        /// <summary>
        /// Resistência ao rolamento × (largura / largura original)^expoente: pneu largo arrasta mais.
        /// </summary>
        public const float RollingWidthExponent = 0.6f;
        /// <summary>
        /// Resistência ao rolamento × (calibragem ideal / calibragem)^expoente: pneu mais cheio rola
        /// mais solto (e segura menos); mais vazio gruda e arrasta.
        /// </summary>
        public const float RollingPressureExponent = 0.6f;
        /// <summary>Inércia da roda × (largura / largura original)^expoente: roda e pneu largos pesam mais.</summary>
        public const float WheelInertiaWidthExponent = 1.0f;
        /// <summary>
        /// Patinando na corrida o pneu esquenta com a potência que vira calor no contato: força de tração ×
        /// velocidade de escorregamento (kW). Sobe por segundo: taxa do burnout × isto × kW ÷ (largura/205), pois
        /// pneu largo tem mais borracha para esquentar. Patinada leve (~20 kW) mal mexe; pneu fritando a
        /// 150–250 kW passa da zona ideal em menos de um segundo, perde aderência e patina mais.
        /// </summary>
        public const float SpinHeatPerKw = 0.012f;
        /// <summary>Resfriamento do pneu rodando (fração da temperatura por segundo).</summary>
        public const float RunningTireCoolRate = 0.04f;
        /// <summary>
        /// Escorregamento em que o pneu de rua dá o máximo de atrito (10%; o radial 12%, o slick 15%, que
        /// torcem e crescem antes de soltar). Até aqui ele patina um pouco sem perder força (a "patinada boa"
        /// da largada); passando disso o atrito cai até o cinético.
        /// </summary>
        public const float TireOptimalSlip = 0.10f;
        public const float RadialOptimalSlip = 0.12f;
        public const float SlickOptimalSlip = 0.15f;
        /// <summary>
        /// Queda do atrito depois do pico (curva de pneu): perda × (1 − e^(−(s − s_pico)/isto)). Com 0,25, a 50%
        /// de escorregamento já se perdeu 80% do que se perde, e girando o dobro do chão, 97%.
        /// </summary>
        public const float SlipFalloff = 0.25f;
        /// <summary>Para o contador de patinação e o aviso: escorregamento acima do pico mais isto.</summary>
        public const float SpinCountMargin = 0.05f;
        /// <summary>Velocidade de referência do escorregamento (evita divisão por zero parado).</summary>
        public const float SlipReferenceSpeedMs = 3f;
        /// <summary>A frente levanta quando a transferência de peso chega nesta fração do peso dianteiro.</summary>
        public const float FrontLiftTransferFraction = 0.75f;
        /// <summary>RWD sem wheelie bar só usa esta fração do peso total antes de empinar.</summary>
        public const float FrontLiftLimitNoWheelieBar = 0.94f;

        // ---- diferencial
        /// <summary>
        /// Diferença de peso entre as rodas de tração numa pista boa (fração do peso de cada roda): a faixa da pista,
        /// o piloto de um lado, o acerto. Pista irregular soma <see cref="DiffBumpImbalance"/> × irregularidade.
        /// O diferencial aberto dá às duas rodas o torque da que tem menos chão.
        /// </summary>
        public const float DiffBaseImbalance = 0.03f;
        public const float DiffBumpImbalance = 0.15f;
        /// <summary>Bitola traseira típica (m): braço com que o torque do cardã alivia uma roda do eixo rígido.</summary>
        public const float DriveAxleTrackM = 1.45f;
        /// <summary>
        /// Fração da reação do torque do cardã que chega aos pneus como diferença de peso (o resto o chassi e as
        /// molas absorvem). É o que faz a roda direita do eixo rígido patinar primeiro na largada.
        /// </summary>
        public const float DiffTorqueReactionShare = 0.25f;
        /// <summary>Spool: acima disto a razão de bias conta como travado.</summary>
        public const float SpoolBiasRatio = 100f;

        // ---- largada: pulo do eixo e transferência de peso
        /// <summary>
        /// Pulo do eixo (wheel hop) sem barras, com o pneu que mais agarra: fração do peso de uma roda que alivia
        /// no instante da largada. Some em <see cref="LaunchHopTauSec"/>. Cresce com a aderência do pneu (o pneu
        /// de rua solta antes de o eixo pular).
        /// </summary>
        public const float LaunchHopRwd = 0.35f;
        public const float LaunchHopFwd = 0.25f;
        public const float LaunchHopTauSec = 0.6f;
        /// <summary>Aderência do pneu (atrito de pico) em que o eixo começa a pular e em que pula por inteiro.</summary>
        public const float LaunchHopMuStart = 0.9f;
        public const float LaunchHopMuFull = 2.0f;
        /// <summary>Parte do pulo que tira chão das duas rodas (todo ele alivia uma roda, o que pesa no diferencial aberto).</summary>
        public const float LaunchHopGripShare = 0.35f;
        /// <summary>Amortecedor que segura o eixo: tira esta fração do pulo com controle 1.</summary>
        public const float LaunchHopDamperShare = 0.5f;
        /// <summary>
        /// O atrito do slick foi medido no carro de arrancada: a referência do pulo dele já tem barras de tração e
        /// amortecedores de arrancada (o controle destas peças). Slick sem barras pula mais que a referência.
        /// </summary>
        public const float SlickReferenceHopControl = 0.6f;
        public const float SlickReferenceDamperControl = 0.6f;
        /// <summary>
        /// Tração dianteira: com o amortecedor de arrancada no máximo (extensão dura na frente), o peso sai do eixo de
        /// tração com esta constante de tempo (s) depois da largada, em vez de na hora.
        /// </summary>
        public const float TransferTauFwdDrag = 0.06f;

        // ----------------------------------------------------- frenagem / paraquedas
        /// <summary>Cx × área do paraquedas aberto (m²).</summary>
        public const float ParachuteCdA = 3.0f;
        public const float ParachuteDeployTimeSec = 0.5f;

        // -------------------------------------------------------------------- quebra
        // Risco por segundo λ; probabilidade na puxada = 1 - exp(-∫λ dt).
        // Todas as constantes de risco abaixo foram cortadas pela metade (menos quebra, menos conserto).
        /// <summary>
        /// Esforço (torque / capacidade do miolo) em que o risco de biela começa. A curva sobe devagar
        /// a partir de 70% e fica íngreme acima de 100%: o miolo original a 1,4 bar fica em ~4%,
        /// mas um forjado gasto ou muito exigido também passa a correr risco.
        /// </summary>
        public const float EngineOverloadStart = 0.70f;
        public const float EngineOverloadK = 1.78f;
        public const float EngineOverloadExp = 4.1f;
        public const float OverRevK = 0.75f;
        public const float KnockK = 0.003f;
        /// <summary>
        /// Faixa de detonação leve: até este índice (graus além do limite) a detonação não fura
        /// pistão, só gasta o miolo. Acima dela o risco volta pela curva K·(índice² − faixa²),
        /// que encosta na curva antiga (K·índice²) conforme a detonação aumenta.
        /// </summary>
        public const float KnockLightBandDeg = 1.5f;
        /// <summary>Desgaste extra do miolo (pistões, bielas, virabrequim, bloco) por grau·segundo de detonação.</summary>
        public const float KnockWearPerDegSec = 0.05f;
        /// <summary>Desgaste extra só dos pistões (cabeça e canaletas dos anéis) por grau·segundo de detonação.</summary>
        public const float KnockPistonWearPerDegSec = 0.12f;
        public const float OverBoostK = 0.15f;
        public const float GearboxOverloadStart = 0.90f;
        public const float GearboxOverloadK = 1.0f;
        public const float GearboxOverloadExp = 2.60f;
        /// <summary>
        /// Tranco de largada: o volante do motor descarrega no câmbio a energia do giro de largada
        /// (inércia × giro ÷ tempo do tranco × este fator), limitado ao que o pneu segura antes de
        /// patinar. Proporcional ao atrito (slick dá mais tranco que pneu de rua) e ao giro de largada.
        /// </summary>
        public const float LaunchShockK = 0.3f;
        /// <summary>Tempo de queda do tranco de largada (s).</summary>
        public const float LaunchShockTauSec = 0.15f;
        public const float LaunchShockDurationSec = 0.6f;
        /// <summary>Peça gasta quebra mais: risco × (1 + k × (1 - durabilidade)²).</summary>
        public const float WornHazardK = 3f;
        /// <summary>Peça gasta aguenta menos: capacidade × (0,7 + 0,3 × durabilidade).</summary>
        public const float WornCapacityFloor = 0.70f;
        /// <summary>
        /// Fadiga: peça gasta quebra mesmo sem abuso. λ = k × (1 − durabilidade)² × esforço²,
        /// somado ao risco de biela (miolo) e ao do câmbio.
        /// </summary>
        public const float EngineFatigueK = 0.02f;
        public const float GearboxFatigueK = 0.02f;
        /// <summary>Turbina gasta estoura: λ = k × (1 − durabilidade)³ × (pressão / pressão máxima da turbina)².</summary>
        public const float TurboWornK = 0.075f;
        /// <summary>Turbina gasta sopra menos: vazão × (0,75 + 0,25 × durabilidade) e enche mais devagar.</summary>
        public const float WornTurboFlowFloor = 0.75f;
        public const float WornTurboSpoolPenalty = 0.6f;
        /// <summary>Bico gasto/entupido: vazão × (0,80 + 0,20 × durabilidade) → mistura pobre → detonação.</summary>
        public const float WornInjectionFlowFloor = 0.80f;
        /// <summary>Bico gasto deixa um cilindro pobre: mistura pobre de até 0,08 (≈ +2° de detonação, −4% de torque).</summary>
        public const float WornInjectorLean = 0.08f;
        /// <summary>Suspensão gasta: controle da transferência × (0,5 + 0,5d) e cópia do piso × (0,7 + 0,3d).</summary>
        public const float WornSuspensionControlFloor = 0.50f;
        public const float WornSuspensionComplianceFloor = 0.70f;

        // ------------------------------------------------------------------ desgaste
        /// <summary>
        /// Escala geral do desgaste de toda puxada (não do dano colateral de uma quebra). 0,5 = metade do
        /// desgaste original: menos visitas à oficina entre corridas.
        /// </summary>
        public const float WearScale = 0.5f;

        // ------------------------------------------------------------------ sintomas
        /// <summary>
        /// Fração do limiar de quebra (sorteado na largada) em que o carro começa a dar sinais
        /// (batida, fumaça, chiado) e em que o sinal fica crítico. Só existe em puxada que pode quebrar.
        /// </summary>
        public const float SymptomWarnDistress = 0.60f;
        public const float SymptomCriticalDistress = 0.85f;

        // ============================================================ peças acrescentadas depois
        // ---- volante
        /// <summary>Parte da inércia do motor que é o volante (o resto é virabrequim, bielas e pistões).</summary>
        public const float FlywheelInertiaShare = 0.55f;

        // ---- óleo
        /// <summary>
        /// Falta de óleo na largada: λ = k × (aceleração / o que o cárter segura − 1)². Cárter original numa
        /// largada de slick (2,4 g) ≈ 0,8/s: a bronzina funde em poucas largadas.
        /// </summary>
        public const float OilStarvationK = 0.6f;
        /// <summary>Cárter seco sem retorno: o óleo não volta e falta já com pouca aceleração.</summary>
        public const float DrySumpNoScavengeG = 0.4f;
        /// <summary>Vácuo no cárter: potência a mais por estágio de retorno (cárter seco / cárter molhado).</summary>
        public const float OilVacuumPowerPerStageDry = 0.008f;
        public const float OilVacuumPowerPerStageWet = 0.003f;
        /// <summary>...e desgaste a menos do miolo por estágio de retorno.</summary>
        public const float OilVacuumWearPerStage = 0.04f;

        // ---- ignição
        /// <summary>A ignição original acende até a pressão de fábrica + isto (turbo de fábrica)...</summary>
        public const float StockIgnitionHeadroomBar = 0.5f;
        /// <summary>...ou até isto no carro que saiu aspirado.</summary>
        public const float StockIgnitionLoadBar = 1.0f;
        /// <summary>Falha de ignição: perde esta fração do torque por bar acima do que a faísca acende.</summary>
        public const float MisfireLossPerBar = 0.3f;
        public const float MisfireMaxLoss = 0.6f;

        // ---- nitro
        /// <summary>Detonação do nitro: graus por cv de nitro por litro de motor.</summary>
        public const float NitroKnockDegPerCvPerLiter = 0.03f;
        /// <summary>Injeção programável atrasa o ponto com o nitro aberto: sobra esta parte da detonação.</summary>
        public const float NitroProgrammableKnockMult = 0.3f;
        /// <summary>O nitro ajuda a turbina a encher: fluxo a mais por (cv de nitro / cv do motor aspirado).</summary>
        public const float NitroSpoolBonus = 0.5f;

        // ---- água-metanol: quanto o benefício sobra em cada combustível (álcool já é frio)
        public const float WaterMethEthanolScale = 0.5f;
        public const float WaterMethMethanolScale = 0.25f;
        public const float WaterMethNitromethaneScale = 0.15f;

        // ---- blow-off
        /// <summary>Sem blow-off: quanto da rotação da turbina sobra na troca (o turbo de fábrica recircula um pouco).</summary>
        public const float NoBlowOffRetention = 0.15f;
        public const float FactoryBlowOffRetention = 0.35f;
        /// <summary>Desgaste a mais da turbina por troca sem alívio (o compressor engasga).</summary>
        public const float CompressorSurgeWearPerShift = 0.04f;

        // ---- câmbio automático e conversor
        /// <summary>Acima desta razão de giro (turbina/bomba) o conversor só acopla (não multiplica mais).</summary>
        public const float ConverterCouplingSr = 0.85f;
        /// <summary>Perdas da bomba de óleo e do planetário do automático.</summary>
        public const float AutomaticEfficiencyMult = 0.96f;

        // ---- cardã, rodas
        /// <summary>Inércia do cardã original (kg·m²).</summary>
        public const float DriveshaftInertiaKgM2 = 0.012f;

        // ---- chassi: barras, amortecedores, gaiola
        /// <summary>Controle da transferência de peso pode passar do da suspensão drag com barras e amortecedores.</summary>
        public const float TransferControlMax = 1.25f;
        public const float AntiSquatBonus = 0.08f;
        /// <summary>Amortecedores reguláveis (alcance 1): controle, cópia do piso e empinada por regulagem.</summary>
        public const float DamperControlPerRange = 0.10f;
        public const float DamperCompliancePerRange = 0.15f;
        public const float DamperLiftPerRange = 0.06f;
        /// <summary>Monobloco sem gaiola torce: perde até isto de tração com muita potência por peso.</summary>
        public const float ChassisFlexMaxLoss = 0.08f;
        public const float ChassisFlexStartCvPerTon = 250f;
        public const float ChassisFlexFullCvPerTon = 850f;
    }
}
