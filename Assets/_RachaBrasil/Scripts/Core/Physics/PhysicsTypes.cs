using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Physics
{
    /// <summary>
    /// Carro "resolvido": todos os números efetivos depois de combinar dados de fábrica, peças,
    /// acerto, combustível, desgaste e pista. É calculado uma vez por
    /// <see cref="CarPhysicsCalculator.BuildSpec"/> e depois só lido a cada passo da simulação
    /// (sem alocação: seguro para mobile).
    /// </summary>
    public sealed class VehicleSpec
    {
        public CarData car;
        public FuelType fuel;
        public DrivetrainType drivetrain;

        // ---- atmosfera
        public float ambientPressureBar;
        public float airDensity;
        /// <summary>Correção de potência pela temperatura do ar: √(293 K / T).</summary>
        public float intakeTempFactor;

        // ---- chassi
        public float massKg;
        public float frontWeightFraction;
        public float cgHeightM;
        public float wheelbaseM;
        public float dragArea;
        public float tireRadiusM;

        // ---- motor (curva aspirada já com cabeçote/comando)
        public float displacementL;
        public float idleRpm;
        public float peakTorqueKgfmNa;
        public float peakTorqueRpm;
        public float peakPowerRpm;
        /// <summary>Pico de torque do motor original (só para mostrar o ponto em graus absolutos).</summary>
        public float stockPeakTorqueRpm;
        public float curveFalloff;
        public float curveExponent;
        public float lowEndDeficit;
        /// <summary>Enchimento do motor sobre o de fábrica: o fluxo das peças já com o teto do aspirado.</summary>
        public float airflowMult;
        /// <summary>Faixa que o comando pede (rpm) e a que o motor aproveita com o cabeçote, a admissão e o escape montados.</summary>
        public float camBandShiftAskedRpm;
        public float camBandShiftRpm;
        /// <summary>Fluxo das peças de respiro multiplicado, antes do teto (o que a bancada de fluxo mede).</summary>
        public float partsAirflowMult;
        public float fuelPowerMult;
        /// <summary>
        /// Fração do calor da compressão do turbo que chega ao cilindro: 1 sem nada; o intercooler, a
        /// água-metanol e a evaporação do combustível tiram cada um a sua parte.
        /// </summary>
        public float chargeHeatKept = 1f;
        /// <summary>Curso do pistão (m), o de fábrica e o montado, e o quanto a faixa de giro foi esticada.</summary>
        public float strokeM;
        public float stockStrokeM;
        public float bandStretch = 1f;
        public float timingPowerMult;
        public float engineHealthMult;
        public float engineInertia;

        // ---- giro
        public float revLimitRpm;
        public float safeRpm;
        public bool hasTwoStep;
        public float twoStepRpm;

        // ---- turbo
        public bool hasTurbo;
        public float targetBoostBar;
        public float turboMaxBoostBar;
        public float turboFlowCapCv;
        public float spoolFullFlow;
        public float spoolStartFlow;
        public float spoolTimeSec;
        /// <summary>
        /// Pressão (bar) que a turbina faz com a válvula de alívio toda aberta, já cheia: a válvula pequena para a
        /// turbina não desvia o escape todo e a pressão sobe acima do mapa ("boost creep"). 0 = a válvula segura
        /// qualquer pressão. A injeção não consegue baixar a pressão abaixo disto, nem na largada.
        /// </summary>
        public float wastegateCreepBar;
        /// <summary>A injeção limita a pressão na largada em <see cref="launchBoostBar"/>: alinhado (two-step) e, na 1ª
        /// marcha, subindo até a do mapa em <see cref="launchBoostRampSec"/>.</summary>
        public bool hasLaunchBoost;
        /// <summary>Pressão de largada (bar). Só vale com <see cref="hasLaunchBoost"/>.</summary>
        public float launchBoostBar;
        /// <summary>Rampa da pressão de largada (s), contada de quando solta o two-step.</summary>
        public float launchBoostRampSec = TuningRules.LaunchBoostRampDefaultSec;

        // ---- combustível
        public float fuelFlowCapCv;
        public float fuelFlowFactor;
        public float knockBaseDeg;
        /// <summary>Ajuste rápido de ignição do acerto (graus sobre o mapa padrão), já dentro da faixa.</summary>
        public float timingDeg;
        public float fuelBaseHazard;
        /// <summary>Mistura pobre permanente causada por bicos gastos (0 com injeção nova).</summary>
        public float injectorWornLean;
        public float fuelWearMult;

        // ---- injeção programável (mapas; ver CarPhysicsCalculator.Ecu.cs)
        /// <summary>Os mapas de rotação/pressão valem (injeção programável montada).</summary>
        public bool ecuActive;
        public float[] ecuRpmAxis;
        public float[] ecuBoostAxis;
        public float[] ecuFuelByRpmPct;
        public float[] ecuFuelByBoostPct;
        public float[] ecuIgnitionByRpmDeg;
        public float[] ecuIgnitionByBoostDeg;
        /// <summary>Mapa base que o módulo gerou (%, sobre <see cref="baseLambda"/>) ou nulo (padrão neutro).</summary>
        public float[] ecuBaseFuelByRpmPct;
        /// <summary>Mapa base de ignição que o módulo gerou (graus sobre o ponto de referência) ou nulo.</summary>
        public float[] ecuBaseIgnitionByRpmDeg;
        /// <summary>Lambda de referência do motor em carga total (o que anda sem mapa base nem compensação).</summary>
        public float baseLambda = 0.85f;
        /// <summary>Ponto por tempo depois da largada (graus) ou nulo se desligado.</summary>
        public float[] ecuTimingByTimeDeg;
        /// <summary>Rotação máxima por tempo depois da largada (rpm) ou nulo se desligada.</summary>
        public float[] ecuRpmByTime;
        /// <summary>Fluxo extra de escape no two-step (ponto atrasado). 1,35 no mapa padrão.</summary>
        public float twoStepSpoolBonus = PhysicsConstants.TwoStepSpoolBonus;
        /// <summary>Calor no escape durante o two-step (1 = mapa padrão). Acima disso gasta a turbina.</summary>
        public float twoStepHeat = 1f;
        /// <summary>Atraso de ponto e enriquecimento no 2-step (graus, %). Só para o datalogger mostrar.</summary>
        public float twoStepRetardDeg;
        public float twoStepEnrichPct;
        /// <summary>Teto de pressão de cada marcha (índice 0 = 1ª); <see cref="float.MaxValue"/> = cheia.</summary>
        public float[] boostCapByGear;
        /// <summary>
        /// Controle de tração ativo (injeção completa): alvo de patinação por tempo depois da largada
        /// (fração, 0,12 = 12%) ou nulo se desligado.
        /// </summary>
        public float[] tcSlipTarget;
        /// <summary>Patinação mínima para o controle atuar (fração).</summary>
        public float tcMinSlip;
        /// <summary>Nível de reação (1 a 10).</summary>
        public float tcReaction;
        /// <summary>Atraso de ponto máximo (graus), primeiro passo do controle.</summary>
        public float tcMaxRetardDeg;
        /// <summary>Corte de ignição máximo (0 a 0,9), segundo passo.</summary>
        public float tcMaxCut;
        /// <summary>Pressão tirada do turbo com o controle atuando (bar).</summary>
        public float tcBoostCutBar;
        /// <summary>Segundos depois da largada até o controle atuar.</summary>
        public float tcStartSec;

        // ---- transmissão
        public float[] gearRatios;
        public float finalDrive;
        public int gearCount;
        public float shiftTimeSec;
        public bool powerShift;

        // Embreagem (o jeito que ela agarra na largada)
        /// <summary>Torque que ela passa no giro de largada ÷ torque do motor ali (1 = segura o giro).</summary>
        public float clutchGrab = 1f;
        /// <summary>Quanto a capacidade sobe por segundo depois de soltar (platô fechando).</summary>
        public float clutchClampPerSec = 1f;
        /// <summary>Multiplica o tranco de largada no câmbio.</summary>
        public float clutchShockMult = 1f;
        /// <summary>Torque (kgfm) que a embreagem segura casada; na deslizante, a parte das molas (pressão base).
        /// O padrão é "sem limite", para specs montados à mão.</summary>
        public float clutchCapacityKgfm = 1e6f;
        /// <summary>Calor: capacidade ÷ (1 + (energia patinada / este valor)²). 0 = não esquenta.</summary>
        public float clutchHeatHalfKj;
        /// <summary>Deslizante de arrancada: aperta pela pressão base + contrapesos (∝ giro²), sem pedal.</summary>
        public bool clutchSlipper;
        /// <summary>Deslizante: capacidade dos contrapesos (kgfm) em <see cref="clutchCounterweightRefRpm"/>.</summary>
        public float clutchCounterweightKgfm;
        public float clutchCounterweightRefRpm = 7000f;
        public float drivetrainEfficiency;
        /// <summary>Giro ideal de troca para cada marcha (índice 0 = 1ª). Alimenta a Shift Light.</summary>
        public float[] shiftRpm;

        // ---- tração
        public TireType tireType;
        public float tireWidthMm;
        /// <summary>Atrito de pico com pneu na temperatura ideal (pista, largura, calibragem e desgaste inclusos).</summary>
        public float muPeak;
        /// <summary>Perda de atrito com o pneu patinando de vez (cinético = pico × (1 − perda)).</summary>
        public float spinLoss;
        /// <summary>Escorregamento do pico de atrito: o radial e o slick torcem e crescem mais antes de soltar.</summary>
        public float tireOptimalSlip;
        /// <summary>
        /// Resistência ao rolamento (fração do peso). Cresce com pneu mais largo que o original e
        /// com calibragem mais baixa: aderência sobrando custa velocidade em carro fraco.
        /// </summary>
        public float rollingResistance;
        /// <summary>Inércia de cada roda+pneu de tração (kg·m²). Pneu mais largo pesa mais.</summary>
        public float driveWheelInertia;
        public float brakingMu;
        public float tireOptTempMin;
        public float tireOptTempMax;
        public float tireColdPenalty;
        public float tireHotPenalty;
        public float tireHeatRate;
        /// <summary>RWD: fração da transferência aproveitada. FWD: fração da transferência que alivia a frente.</summary>
        public float transferUse;
        public float frontLiftLimit;
        public float awdTractionEfficiency;
        /// <summary>
        /// Diferencial: razão de bias (torque da roda que agarra ÷ o da que patina). 1 = aberto; 100 = spool.
        /// </summary>
        public float diffBiasRatio = 1f;
        /// <summary>Diferença de peso entre as rodas de tração (fração do peso de cada roda): pista, piso e acerto.</summary>
        public float diffImbalance;
        /// <summary>
        /// Eixo rígido de tração traseira: o torque do cardã torce o eixo e alivia uma roda. Peso tirado de uma roda por
        /// newton de força na roda × relação do diferencial (fração já descontada a parte que o chassi absorve).
        /// </summary>
        public float diffTorqueReaction;
        /// <summary>Pulo do eixo na largada (wheel hop) no instante da saída, com pneu que agarra por inteiro: fração do peso de uma roda que alivia.</summary>
        public float launchHop;
        /// <summary>O mesmo pulo no carro de rua (sem barras, amortecedor original, suspensão nova): a referência do atrito dos pneus.</summary>
        public float launchHopReference;
        /// <summary>
        /// Tração dianteira: constante de tempo (s) com que a transferência de peso sai do eixo de tração depois da
        /// largada (o amortecedor de arrancada segura a frente). 0 = na hora, como no carro de rua.
        /// </summary>
        public float transferTauSec;
        public bool hasWheelieBar;
        /// <summary>Paraquedas instalado: abre sozinho depois da chegada.</summary>
        public bool hasParachute;
        public float trackGrip;
        /// <summary>Calibragem ideal do pneu nesta pista (psi).</summary>
        public float optimalTirePressurePsi;

        // ---- pico real do conjunto (com turbo em regime)
        public float dynoPeakPowerCv;
        public float dynoPeakPowerRpm;
        public float dynoPeakTorqueKgfm;

        // ---- desgaste base das peças instaladas (índice = PartSlot)
        public float[] baseWearBySlot = new float[GameEnumExtensions.PartSlotCount];

        // ---- resistência das peças
        public float engineTorqueCapacityKgfm;
        public float safeBoostBar;
        public float gearboxTorqueCapacityKgfm;
        public float engineHazardMult;
        public float gearboxHazardMult;
        /// <summary>Fadiga das peças gastas (já com o fator de desgaste): λ = k × esforço².</summary>
        public float engineFatigueK;
        public float gearboxFatigueK;
        /// <summary>Quebra por excesso de torque/pressão/tranco: aponta o componente mais fraco.</summary>
        public FailureType torqueFailure = FailureType.BielaQuebrada;
        public FailureType boostFailure = FailureType.JuntaQueimada;
        public FailureType gearboxFailure = FailureType.CambioQuebrado;
        /// <summary>Giro acima do seguro: a válvula flutua, ou a bronzina funde se é a bomba de óleo que limita.</summary>
        public FailureType overRevFailure = FailureType.ValvulaFlutuou;
        /// <summary>Intercooler: multiplica a detonação por bar de pressão (1 = sem intercooler).</summary>
        public float knockPerBarMult = 1f;
        /// <summary>Risco da turbina gasta (já com o fator de desgaste): λ = k × (pressão / máxima)².</summary>
        public float turboWornK;

        // ---- pista
        public float trackBumpiness;
        public bool isNoPrep;

        // ---- peças acrescentadas depois (volante, óleo, ignição, nitro, automático, chassi)
        /// <summary>Potência que chega ao volante (polias e vácuo do cárter seco). 1 = original.</summary>
        public float engineOutputMult = 1f;
        /// <summary>Quanto mais rápido o motor sobe de giro solto (volante leve). 1 = original.</summary>
        public float freeRevRateMult = 1f;
        /// <summary>Aceleração (g) até onde o óleo fica no pescador.</summary>
        public float oilControlG = 99f;
        /// <summary>Giro em que a bomba de óleo interna cavita.</summary>
        public float oilPumpMaxRpm = 99999f;
        /// <summary>Cárter seco sem estágio de retorno: o óleo não volta para o tanque.</summary>
        public bool drySumpNoScavenge;
        /// <summary>Desgaste do miolo com o vácuo do cárter (bomba externa com retorno). 1 = original.</summary>
        public float bottomEndWearMult = 1f;
        /// <summary>Carga no cilindro (bar equivalentes) que a ignição ainda acende.</summary>
        public float ignitionMaxLoadBar = 99f;
        /// <summary>Potência do motor aspirado no pico (cv): base para converter nitro em "bar equivalentes".</summary>
        public float naReferencePowerCv = 100f;
        /// <summary>Nitro na dose do acerto (cv); 0 = sem nitro.</summary>
        public float nitroCv;
        public bool nitroWet;
        public float nitroMinRpm;
        public float nitroDelaySec;
        /// <summary>Graus de detonação por cv de nitro.</summary>
        public float nitroKnockDegPerCv;
        /// <summary>Quanto da rotação da turbina sobra na troca com o pé tirado (blow-off).</summary>
        public float blowOffRetention = 1f;
        /// <summary>Câmbio automático com conversor de torque (sem embreagem).</summary>
        public bool isAutomatic;
        public float converterStallRpm;
        public float converterStallRatio = 2f;
        /// <summary>Fator de capacidade do conversor: torque da bomba = (giro / K)² (kgfm).</summary>
        public float converterK;
        /// <summary>Inércia de cada roda livre (kg·m²).</summary>
        public float freeWheelInertia;
        /// <summary>Inércia do cardã (kg·m², do lado do câmbio).</summary>
        public float driveshaftInertia;
        /// <summary>Multiplica o atrito de rolamento do carro todo (pneus finos na frente).</summary>
        public float rollingAxleFactor = 1f;
        /// <summary>Perda de aderência pela torção do monobloco (0..1).</summary>
        public float chassisFlexLoss;
        /// <summary>Nível da gaiola (regra das pistas oficiais).</summary>
        public int cageLevel;
    }

    /// <summary>Comandos do piloto em um passo da simulação (jogador ou IA).</summary>
    public struct DriverInput
    {
        /// <summary>Acelerador, 0..1.</summary>
        public float throttle;
        /// <summary>Freio, 0..1 (usado após a chegada).</summary>
        public float brake;
        /// <summary>Two-step acionado (só tem efeito alinhado, antes de largar).</summary>
        public bool twoStep;
        /// <summary>Soltou o freio/embreagem: o carro larga neste passo.</summary>
        public bool launch;
        /// <summary>Pedido de troca para a próxima marcha (pulso de um passo).</summary>
        public bool shiftUp;
        /// <summary>Abrir o paraquedas.</summary>
        public bool parachute;
    }

    /// <summary>Perfil do piloto automático (IA, previsões da oficina e câmbio automático).</summary>
    public sealed class DriverProfile
    {
        /// <summary>Tempo de reação no pinheirinho (s). Não entra no ET, só decide a corrida.</summary>
        public float reactionTimeSec = 0.20f;
        /// <summary>
        /// Controle de pé no burnout (só a IA usa): 1 = para o burnout no meio da zona ideal; menos que
        /// isso erra o ponto. Na puxada ninguém dosa: o acelerador vai a 100% sozinho.
        /// </summary>
        public float throttleControl = 1f;
        /// <summary>Erro na troca (rpm): positivo = troca tarde, negativo = troca cedo.</summary>
        public float shiftErrorRpm;
        /// <summary>Giro de largada fixo. 0 = usa o two-step do acerto (ou o melhor giro "no pé" se não houver two-step).</summary>
        public float launchRpm;
        /// <summary>Procura o melhor giro de largada mesmo com two-step (a IA "acerta" o próprio two-step).</summary>
        public bool optimizeLaunch;
        /// <summary>Tempo segurando o giro alinhado antes de largar (enche a turbina no two-step).</summary>
        public float stagingHoldSec = 1.5f;

        public static DriverProfile Ideal()
        {
            return new DriverProfile();
        }

        /// <summary>Perfil por habilidade (0 = novato, 1 = profissional), para os adversários da carreira.</summary>
        public static DriverProfile FromSkill(float skill01)
        {
            if (skill01 < 0f) skill01 = 0f;
            if (skill01 > 1f) skill01 = 1f;
            return new DriverProfile
            {
                reactionTimeSec = 0.45f - 0.33f * skill01,
                throttleControl = 0.35f + 0.65f * skill01,
                shiftErrorRpm = -500f * (1f - skill01),
                optimizeLaunch = true
            };
        }
    }

    /// <summary>Opções de uma puxada.</summary>
    public struct RunOptions
    {
        /// <summary>Semente do sorteio de quebra (mesma semente = mesmo resultado; base do PvP por fantasma).</summary>
        public int seed;
        /// <summary>Se falso, o carro nunca quebra (usado em previsões e no dinamômetro).</summary>
        public bool allowFailures;
        /// <summary>Temperatura do pneu ao alinhar (0..1). Negativo = temperatura ideal.</summary>
        public float tireTemp01;
        /// <summary>Segundos de burnout com o pneu acima da zona ideal (aumenta o desgaste).</summary>
        public float burnoutOverheatSec;

        public static RunOptions Prediction()
        {
            return new RunOptions { seed = 0, allowFailures = false, tireTemp01 = -1f };
        }

        public static RunOptions Race(int seed, float tireTemp01)
        {
            return new RunOptions { seed = seed, allowFailures = true, tireTemp01 = tireTemp01 };
        }
    }

    /// <summary>
    /// Estado completo de um carro durante a puxada. O <c>DragRaceManager</c> (Etapa 2) mantém um
    /// por carro e chama <see cref="CarPhysicsCalculator.Step"/> a cada FixedUpdate.
    /// </summary>
    public sealed class RunState
    {
        // ---- dinâmica
        /// <summary>Tempo desde que o piloto largou (s). O ET da pista desconta o rollout: ver <see cref="ElapsedTime"/>.</summary>
        public float time;
        /// <summary>Tempo alinhado antes de largar (s).</summary>
        public float stagedTime;
        public float distanceM;
        public float speedMs;
        public float accelMs2;
        public float rpm;
        public float boostBar;
        /// <summary>Velocidade tangencial do pneu de tração (m/s). Maior que <see cref="speedMs"/> = patinando.</summary>
        public float wheelSpeedMs;
        /// <summary>Escorregamento do pneu de tração (0 = tracionando; fumaça a partir de ~0,1).</summary>
        public float slip;
        /// <summary>Fração do peso jogada para o eixo traseiro pela aceleração (squat / empinada visual).</summary>
        public float weightTransfer;
        /// <summary>Marcha atual, começando em 1.</summary>
        public int gear = 1;
        public float shiftTimer;
        public float throttle;
        public float tireTemp01;
        public float launchRpm;
        public float parachuteTimer;
        /// <summary>Graus que a compensação de ponto por tempo está aplicando agora.</summary>
        public float ecuTimeTimingDeg;
        /// <summary>A rotação por tempo (controle de tração da injeção) está cortando agora.</summary>
        public bool ecuTractionCut;
        /// <summary>
        /// Nível do controle de tração ativo: 0 = parado; 0 a 1 = atrasando o ponto; 1 a 2 = cortando
        /// ignição também.
        /// </summary>
        public float tcLevel;
        /// <summary>Graus que o controle de tração está atrasando agora.</summary>
        public float tcRetardDeg;
        /// <summary>Fração do torque que o controle de tração está cortando agora (0 a 0,9).</summary>
        public float tcCut;
        /// <summary>O controle de tração está atuando agora.</summary>
        public bool tcActive;
        /// <summary>Tempo segurando no two-step antes de largar (s): calor no escape.</summary>
        public float twoStepTime;

        // ---- flags (HUD, áudio e câmeras leem daqui)
        public bool launched;
        public bool finished;
        public bool broken;
        public bool onLimiter;
        public bool twoStepActive;
        /// <summary>Largou soltando o two-step: a pressão de largada e a rampa só valem assim.</summary>
        public bool launchedOnTwoStep;
        /// <summary>
        /// Torque (kgfm, lado do motor) que a embreagem passa no giro de largada: o torque do motor
        /// no giro e na pressão em que o carro largou. Mais pressão no two-step = mais força na saída.
        /// </summary>
        public float clutchRefTorqueKgfm;
        /// <summary>A embreagem da largada já casou (motor e roda no mesmo giro). Só volta na próxima puxada.</summary>
        public bool clutchLocked;
        /// <summary>Largada: o pedal ainda está subindo (até a embreagem casar pela primeira vez).</summary>
        public bool clutchEngaging;
        /// <summary>Tempo (s) que a embreagem patinou por falta de capacidade, fora da largada.</summary>
        public float clutchOverloadTime;
        /// <summary>Energia dissipada patinando a embreagem (kJ): é o que gasta o disco.</summary>
        public float clutchSlipEnergyKj;
        /// <summary>Torque (kgfm, lado do motor) passando pelo câmbio neste passo: o da embreagem enquanto ela patina.</summary>
        public float driveTorqueKgfm;
        /// <summary>Nitro aberto neste passo (cv); 0 = fechado.</summary>
        public float nitroCv;
        /// <summary>Tempo com o nitro aberto (s): vira o custo da recarga.</summary>
        public float nitroTime;
        /// <summary>Maior aceleração da puxada (g).</summary>
        public float peakAccelG;
        public bool wheelSpinning;
        /// <summary>Frente levantando (empinada) — a câmera usa para empinar a carroceria.</summary>
        public bool frontLifting;
        public bool parachuteDeployed;
        public FailureType failure;
        public float failureDistanceM;
        /// <summary>Que quebra cada tipo de abuso causa neste carro (componente mais fraco; vem do VehicleSpec).</summary>
        public FailureType torqueFailure = FailureType.BielaQuebrada;
        public FailureType boostFailure = FailureType.JuntaQueimada;
        public FailureType gearboxFailure = FailureType.CambioQuebrado;
        public FailureType overRevFailure = FailureType.ValvulaFlutuou;

        // ---- cronometragem (todos os tempos abaixo já são ET: contados a partir do rollout)
        public float targetDistanceM;
        /// <summary>Instante (desde a largada) em que o carro saiu do feixe de Stage e o cronômetro disparou.</summary>
        public float rolloutTime = -1f;
        /// <summary>Tempo da largada do piloto até a chegada (ET + rollout). Somado à reação, decide quem ganhou.</summary>
        public float finishTimeFromLaunch = -1f;
        public float time60ft = -1f;
        public float time100 = -1f;
        public float time201 = -1f;
        public float speed201Ms;
        public float time300 = -1f;
        public float time402 = -1f;
        public float speed402Ms;
        public float finishTime = -1f;
        public float finishSpeedMs;

        // ---- quebra (risco acumulado ∫λ dt)
        public bool allowFailures;
        public float engineFailThreshold = float.MaxValue;
        public float gearboxFailThreshold = float.MaxValue;
        public float engineHazard;
        public float gearboxHazard;
        public float hazardTorque;
        public float hazardRpm;
        public float hazardKnock;
        public float hazardBoost;
        public float hazardFuel;
        public float hazardTurbo;
        /// <summary>Falta de óleo: cárter que não segura o óleo na largada ou bomba cavitando.</summary>
        public float hazardOil;

        // ---- sintomas antes da quebra (0 = nenhum, 1 = aviso, 2 = crítico)
        public int symptomLevel;
        public FailureType symptomCause;

        /// <summary>Quanto do limiar sorteado do motor já foi consumido (0..1). Zero em previsões.</summary>
        public float EngineDistress
        {
            get { return engineFailThreshold < float.MaxValue ? Mathf.Clamp01(engineHazard / engineFailThreshold) : 0f; }
        }

        /// <summary>Quanto do limiar sorteado do câmbio já foi consumido (0..1). Zero em previsões.</summary>
        public float GearboxDistress
        {
            get { return gearboxFailThreshold < float.MaxValue ? Mathf.Clamp01(gearboxHazard / gearboxFailThreshold) : 0f; }
        }

        /// <summary>O pior dos dois: o que o painel mostra como "saúde" durante a puxada.</summary>
        public float Distress
        {
            get { return Mathf.Max(EngineDistress, GearboxDistress); }
        }

        // ---- telemetria (desgaste e diagnóstico)
        public float maxBoostBar;
        /// <summary>Maior pressão no cilindro da puxada (bar): turbina mais o nitro aberto em "bar equivalentes".</summary>
        public float maxLoadBar;
        public float peakTorqueKgfm;
        public float peakPowerCv;
        public float peakEngineStress;
        public float peakGearboxStress;
        public float maxRpm;
        public float maxSpeedMs;
        public float limiterTime;
        public float knockTime;
        /// <summary>Detonação acumulada com o pé no fundo: ∫ índice de detonação dt (grau·s).</summary>
        public float knockDegTime;
        /// <summary>
        /// Maior índice de detonação da puxada com o pé no fundo (graus além do limite; negativo = folga).
        /// <see cref="float.MinValue"/> se o pé não foi ao fundo.
        /// </summary>
        public float maxKnockDeg = float.MinValue;
        public float leanTime;
        public float spinTime;
        public float spinTimeLowGears;
        public float lowGearTime;
        public float powerBandTime;
        public float boostAt60ft;
        public float frontLiftTime;
        public float fullThrottleTime;
        public float burnoutOverheatSec;
        public int shiftCount;

        /// <summary>ET parcial para o painel: tempo desde que o cronômetro disparou.</summary>
        public float ElapsedTime
        {
            get { return rolloutTime >= 0f ? time - rolloutTime : 0f; }
        }

        public float SpeedKmh
        {
            get { return speedMs * PhysicsConstants.MsToKmh; }
        }

        /// <summary>Aceleração longitudinal em g (para squat/empinada visual).</summary>
        public float AccelG
        {
            get { return accelMs2 / PhysicsConstants.Gravity; }
        }
    }

    /// <summary>Resultado de uma puxada simulada.</summary>
    public sealed class RunResult
    {
        public RaceDistance distance;
        /// <summary>Completou a prova (não quebrou).</summary>
        public bool finished;
        public FailureType failure;
        public float failureDistanceM;
        /// <summary>Tempo de pista (ET) na distância da prova, em segundos. -1 se DNF.</summary>
        public float elapsedTime = -1f;
        /// <summary>Velocidade na linha de chegada (km/h).</summary>
        public float trapSpeedKmh;
        public float time60ft = -1f;
        public float time100 = -1f;
        public float time201 = -1f;
        public float speed201Kmh;
        public float time300 = -1f;
        public float reactionTimeSec;
        /// <summary>Tempo da largada do piloto até a chegada (ET + rollout). -1 se DNF.</summary>
        public float timeFromLaunch = -1f;
        /// <summary>Giro de largada usado.</summary>
        public float launchRpm;
        /// <summary>Estado final com toda a telemetria (entrada do cálculo de desgaste).</summary>
        public RunState state;

        public bool IsDnf
        {
            get { return !finished; }
        }
    }

    /// <summary>Curva do dinamômetro.</summary>
    public sealed class DynoResult
    {
        public float[] rpm;
        /// <summary>Torque no motor (kgfm).</summary>
        public float[] torqueKgfm;
        /// <summary>Potência no motor (cv).</summary>
        public float[] powerCv;
        /// <summary>Potência na roda (cv), já com as perdas da transmissão.</summary>
        public float[] wheelPowerCv;
        public float[] boostBar;

        public float peakPowerCv;
        public float peakPowerRpm;
        public float peakTorqueKgfm;
        public float peakTorqueRpm;
        public float peakWheelPowerCv;
        public float peakBoostBar;
        /// <summary>Giro em que a turbina atinge 90% da pressão alvo (0 = aspirado, -1 = nunca enche).</summary>
        public float fullBoostRpm;

        // ------------------------------------------------------------- nitro aberto
        // Segunda passada, com o nitro na dose do acerto e a mesma conta da corrida. Abaixo do giro mínimo
        // do kit o nitro não abre e os valores são os da curva sem nitro. Nulos sem kit de nitro.
        // A curva sem nitro continua a principal (picos acima): a potência só muda com o nitro acionado.

        /// <summary>Dose de nitro do acerto (cv); 0 = sem kit.</summary>
        public float nitroShotCv;
        /// <summary>Giro a partir do qual o kit abre.</summary>
        public float nitroMinRpm;
        /// <summary>Torque no motor com o nitro aberto (kgfm).</summary>
        public float[] nitroTorqueKgfm;
        /// <summary>Potência no motor com o nitro aberto (cv).</summary>
        public float[] nitroPowerCv;
        /// <summary>Potência na roda com o nitro aberto (cv).</summary>
        public float[] nitroWheelPowerCv;
        /// <summary>Pressão da turbina com o nitro aberto (o nitro ajuda a encher).</summary>
        public float[] nitroBoostBar;
        /// <summary>Mistura pobre com o nitro aberto (0 = certa; kit seco com bico pequeno empobrece).</summary>
        public float[] nitroLean;

        public float peakNitroPowerCv;
        public float peakNitroPowerRpm;
        public float peakNitroTorqueKgfm;
        public float peakNitroTorqueRpm;
        public float peakNitroWheelPowerCv;

        /// <summary>Tem a curva com o nitro aberto.</summary>
        public bool HasNitro
        {
            get { return nitroShotCv > 0f && nitroPowerCv != null; }
        }

        /// <summary>O nitro está aberto nesse giro.</summary>
        public bool NitroOpenAt(float rpm)
        {
            return HasNitro && rpm >= nitroMinRpm;
        }
    }

    /// <summary>Probabilidades de quebra em uma puxada (0..1).</summary>
    public sealed class BreakdownReport
    {
        public float totalRisk;
        public float engineRisk;
        public float gearboxRisk;
        /// <summary>Parcelas do risco de motor por causa.</summary>
        public float torqueRisk;
        public float overRevRisk;
        public float knockRisk;
        public float overBoostRisk;
        public float fuelRisk;
        public float turboRisk;
        /// <summary>Falta de óleo (cárter que não segura o óleo na largada).</summary>
        public float oilRisk;
        public FailureType mostLikelyFailure;
        public float peakEngineStress;
        public float peakGearboxStress;
    }

    /// <summary>Desgaste causado por uma puxada.</summary>
    public sealed class WearReport
    {
        /// <summary>Fração de durabilidade perdida por slot (índice = <see cref="PartSlot"/>).</summary>
        public float[] wearBySlot = new float[GameEnumExtensions.PartSlotCount];
        public FailureType failure;
    }

    public enum WarningSeverity
    {
        Info = 0,
        Atencao = 1,
        Critico = 2
    }

    /// <summary>Tipos de problema de "peças erradas" detectados pelo diagnóstico do mecânico.</summary>
    public enum BuildWarningType
    {
        TurboGrandeDemais = 0,
        TurboSemTwoStep = 1,
        TurbinaAfogada = 2,
        TurbinaSemInjecao = 3,
        MioloSobrecarregado = 4,
        PressaoAcimaDoMotor = 5,
        Detonacao = 6,
        GiroAcimaDoSeguro = 7,
        BicosInsuficientes = 8,
        CombustivelExigeInjecao = 9,
        PneuNaoSegura = 10,
        CambioLongo = 11,
        CambioCurto = 12,
        CambioSobrecarregado = 13,
        CalibragemErrada = 14,
        SuspensaoNoPrep = 15,
        PecaGasta = 16,
        RiscoCombustivel = 17,
        ParaquedasObrigatorio = 18,
        CorteBaixo = 19,
        MisturaPobreNoMapa = 20,
        MisturaRicaNoMapa = 21,
        PontoAtrasadoNoMapa = 22,
        EmbreagemPatinando = 23,
        EmbreagemSemAcerto = 24,
        /// <summary>O acerto automático não achou acerto com margem de segurança: uma peça não deixa.</summary>
        AcertoSemMargem = 25,
        /// <summary>Detonação leve (dentro da faixa): não quebra, mas gasta o miolo.</summary>
        DetonacaoLeve = 26,
        /// <summary>A ignição não acende a carga (pressão + nitro): o motor falha em cima.</summary>
        FalhaDeIgnicao = 27,
        /// <summary>O óleo foge do pescador na largada (cárter) ou o cárter seco está sem bomba de estágios.</summary>
        FaltaDeOleo = 28,
        /// <summary>O tempo previsto exige gaiola na pista oficial e o carro não tem.</summary>
        GaiolaObrigatoria = 29,
        /// <summary>Abaixo do peso mínimo da categoria.</summary>
        AbaixoDoPesoMinimo = 30,
        /// <summary>Muita potência por peso sem gaiola: o monobloco torce e perde tração.</summary>
        MonoblocoTorcendo = 31,
        /// <summary>Anti-squat do four-link longe do ideal da pista.</summary>
        AntiSquatErrado = 32,
        /// <summary>Wastegate pequena para a turbina (ou turbina grande sem wastegate externa): a pressão sobe acima do pedido.</summary>
        WastegatePequena = 33
    }

    /// <summary>Um aviso do diagnóstico, pronto para a UI da oficina.</summary>
    public sealed class BuildWarning
    {
        public BuildWarningType type;
        public WarningSeverity severity;
        /// <summary>Texto em pt-BR explicando o problema e a solução.</summary>
        public string message;

        public BuildWarning(BuildWarningType type, WarningSeverity severity, string message)
        {
            this.type = type;
            this.severity = severity;
            this.message = message;
        }
    }

    /// <summary>Resumo completo de um carro em uma pista/distância: o "relatório da oficina".</summary>
    public sealed class PerformanceSummary
    {
        public VehicleSpec spec;
        public DynoResult dyno;
        public RunResult predictedRun;
        public BreakdownReport breakdown;
        public List<BuildWarning> warnings;
        public RaceCategory category;
        public bool parachuteRequired;
    }
}
