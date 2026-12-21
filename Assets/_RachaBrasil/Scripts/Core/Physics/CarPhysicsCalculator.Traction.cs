using RachaBrasil.Data;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Physics
{
    /// <summary>Aderência: pneu × pista × calibragem × temperatura × transferência de peso.</summary>
    public static partial class CarPhysicsCalculator
    {
        /// <summary>
        /// Resolve o atrito de pico e os parâmetros de tração do carro:
        ///
        ///   μ = μ_pneu × grip_pista^sensibilidade × (largura/205)^0,3 × calibragem × piso × desgaste
        ///
        /// - sensibilidade: slick depende 100% do tratamento (VHT); pneu de rua quase não muda.
        /// - largura: pneu fino tem menos área de contato → menos atrito.
        /// - calibragem: perde até 35% longe da pressão ideal do composto.
        /// - piso: pista irregular (No Prep) castiga suspensão que não copia o chão.
        ///
        /// O outro lado da aderência: pneu mais largo que o original e calibragem baixa aumentam a
        /// resistência ao rolamento, e roda larga pesa mais. Carro forte troca isso por tração;
        /// carro fraco, que não patina nem com pneu de rua, só perde velocidade.
        /// </summary>
        private static void ResolveTraction(VehicleSpec s, CarBuild build, ChassisSpec chassis, TuneSetup tune,
            PartData tire, PartData suspension, float trackGrip)
        {
            float baseMu = chassis.stockTireMu;
            float prepSensitivity = 0.25f;
            float widthFraction = 0f;
            float optimalPressure = 26f;

            s.tireType = TireType.Rua;
            s.spinLoss = 0.30f;
            s.rollingResistance = 0.013f;
            s.brakingMu = 0.9f;
            s.tireOptTempMin = 0.15f;
            s.tireOptTempMax = 0.45f;
            s.tireColdPenalty = 0.06f;
            s.tireHotPenalty = 0.25f;
            s.tireHeatRate = 0.25f;

            if (tire != null)
            {
                if (!tire.usesCarStockCompound) baseMu = tire.baseMu;
                prepSensitivity = tire.prepSensitivity;
                widthFraction = tire.widthFraction;
                optimalPressure = tire.optimalPressurePsi;
                s.tireType = tire.tireType;
                s.spinLoss = tire.spinLoss;
                s.rollingResistance = tire.rollingResistance;
                s.brakingMu = tire.brakingMu;
                s.tireOptTempMin = tire.optimalTempMin;
                s.tireOptTempMax = tire.optimalTempMax;
                s.tireColdPenalty = tire.coldGripPenalty;
                s.tireHotPenalty = tire.hotGripPenalty;
                s.tireHeatRate = tire.burnoutHeatRate;
            }

            // Largura escolhida na compra (TireSizes) ou a padrão do pneu; nunca mais que cabe no carro
            // (a caixa de roda, ou 10 polegadas no slick).
            s.tireWidthMm = tire != null && tire.tireWidthMm > 0f
                ? Mathf.Min(tire.tireWidthMm, TireSizes.MaxFor(build.car, tire))
                : tire != null ? TireSizes.WidthMm(tire, build.car)
                : Mathf.Lerp(chassis.stockTireWidthMm, chassis.maxTireWidthMm, widthFraction);
            float widthFactor = Mathf.Pow(s.tireWidthMm / PhysicsConstants.ReferenceTireWidthMm,
                s.tireType == TireType.Slick ? PhysicsConstants.SlickWidthExponent : PhysicsConstants.TireWidthExponent);

            // Beadlock: o pneu não gira no aro, então dá para rodar mais vazio (mais área) e ele segura mais.
            PartData wheels = build.GetPart(PartSlot.Rodas);
            bool beadlock = wheels != null && wheels.beadlock && s.tireType != TireType.Rua;
            if (beadlock)
            {
                optimalPressure *= BeadlockPressureFactor;
                baseMu *= BeadlockGripMult;
            }

            s.optimalTirePressurePsi = optimalPressure * (s.isNoPrep ? PhysicsConstants.NoPrepPressureFactor : 1f);
            float pressureDeviation = (tune.tirePressurePsi - s.optimalTirePressurePsi) / s.optimalTirePressurePsi;
            float pressureFactor = Mathf.Max(PhysicsConstants.MinPressureGripFactor,
                1f - PhysicsConstants.PressureGripLoss * pressureDeviation * pressureDeviation);
            // Largura e calibragem mudam a área de contato: mais área, mais atrito e mais arrasto.
            float stockWidth = Mathf.Max(100f, chassis.stockTireWidthMm);
            float widthRatio = s.tireWidthMm / stockWidth;
            float pressure = Mathf.Max(1f, tune.tirePressurePsi);
            s.rollingResistance *= Mathf.Pow(widthRatio, PhysicsConstants.RollingWidthExponent) *
                                   Mathf.Pow(s.optimalTirePressurePsi / pressure, PhysicsConstants.RollingPressureExponent);
            float wheelMult = wheels != null && wheels.rotatingInertiaMult > 0f ? wheels.rotatingInertiaMult : 1f;
            s.driveWheelInertia = PhysicsConstants.WheelInertiaKgM2 * wheelMult *
                                  Mathf.Pow(widthRatio, PhysicsConstants.WheelInertiaWidthExponent);

            // Rodas livres (a frente da tração traseira) e o cardã.
            PartData frontTires = s.drivetrain == DrivetrainType.RWD ? build.GetPart(PartSlot.PneusDianteiros) : null;
            float frontMult = frontTires != null && frontTires.rotatingInertiaMult > 0f ? frontTires.rotatingInertiaMult : 1f;
            s.freeWheelInertia = PhysicsConstants.WheelInertiaKgM2 * wheelMult * frontMult;
            float frontRolling = frontTires != null && frontTires.frontRollingMult > 0f ? frontTires.frontRollingMult : 1f;
            s.rollingAxleFactor = 1f - s.frontWeightFraction * (1f - frontRolling);
            PartData shaft = s.drivetrain != DrivetrainType.FWD ? build.GetPart(PartSlot.Cardan) : null;
            s.driveshaftInertia = s.drivetrain == DrivetrainType.FWD ? 0f
                : PhysicsConstants.DriveshaftInertiaKgM2 * (shaft != null && shaft.rotatingInertiaMult > 0f ? shaft.rotatingInertiaMult : 1f);

            // Suspensão gasta (amortecedor batido, buchas folgadas): copia pior o piso e controla
            // pior a transferência de peso.
            float suspensionCondition = build.GetCondition(PartSlot.Suspensao);
            float compliance = (suspension != null ? suspension.bumpCompliance : 0.5f) *
                               WornFactor(PhysicsConstants.WornSuspensionComplianceFloor, suspensionCondition);

            // Barras de tração, four-link (anti-squat) e amortecedores somam ao controle da suspensão.
            float controlBonus;
            float liftMult;
            ResolveChassisTune(s, build, tune, trackGrip, ref compliance, out controlBonus, out liftMult);
            float bumpFactor = 1f - s.trackBumpiness * (1f - compliance) * PhysicsConstants.BumpGripLoss;
            float tireCondition = build.GetCondition(PartSlot.Pneus);
            float wearFactor = 0.75f + 0.25f * tireCondition;

            s.tireOptimalSlip = s.tireType == TireType.Slick ? PhysicsConstants.SlickOptimalSlip
                : s.tireType == TireType.RadialSemiSlick ? PhysicsConstants.RadialOptimalSlip
                : PhysicsConstants.TireOptimalSlip;
            s.trackGrip = trackGrip;
            s.muPeak = baseMu * Mathf.Pow(trackGrip, prepSensitivity) * widthFactor * pressureFactor * bumpFactor * wearFactor;
            s.brakingMu *= Mathf.Pow(trackGrip, 0.25f);

            // Suspensão: quanto da transferência de peso o carro consegue aproveitar (ou evitar).
            float control = (suspension != null ? suspension.weightTransferControl : 0f) *
                            WornFactor(PhysicsConstants.WornSuspensionControlFloor, suspensionCondition);
            control = Mathf.Clamp(control + controlBonus, 0f, PhysicsConstants.TransferControlMax);
            s.hasWheelieBar = suspension != null && suspension.hasWheelieBar;
            switch (s.drivetrain)
            {
                case DrivetrainType.RWD:
                    // Traseira: peso indo para trás é bom. Suspensão drag planta o pneu.
                    s.transferUse = Mathf.LerpUnclamped(0.80f, 1.00f, control);
                    break;
                case DrivetrainType.FWD:
                    // Dianteira: peso indo para trás alivia o pneu de tração. Suspensão travada evita isso.
                    s.transferUse = Mathf.Max(0f, Mathf.LerpUnclamped(PhysicsConstants.FwdTransferUseStock,
                        PhysicsConstants.FwdTransferUseDrag, control));
                    break;
                default:
                    s.transferUse = 1f;
                    break;
            }

            s.frontLiftLimit = (s.hasWheelieBar ? 1f : PhysicsConstants.FrontLiftLimitNoWheelieBar) * liftMult;
            s.awdTractionEfficiency = Mathf.Lerp(0.93f, 0.98f, control);
            ResolveDifferentialAndLaunch(s, build, tune, compliance);
        }

        /// <summary>
        /// Diferencial e a largada. O diferencial aberto dá às duas rodas o torque da roda que tem menos chão: a
        /// diferença de peso entre elas (pista, piso, e no eixo rígido o torque do cardã, que alivia uma roda) vira
        /// tração perdida; o autoblocante, o blocante e o spool mandam o torque para a roda que agarra. Na largada,
        /// com pneu que agarra, o eixo sem barras pula e alivia uma roda; barras e amortecedores seguram o pulo. Na
        /// tração dianteira o amortecedor de arrancada (extensão dura na frente) ainda atrasa a saída do peso do eixo.
        /// A referência é o carro de rua (diferencial aberto, sem barras, amortecedor original, pista boa): é nele
        /// que o atrito dos pneus foi medido; o do slick, no carro de arrancada (com barras e amortecedores de arrancada).
        /// </summary>
        private static void ResolveDifferentialAndLaunch(VehicleSpec s, CarBuild build, TuneSetup tune, float compliance)
        {
            PartData diff = build.GetPart(PartSlot.Diferencial);
            s.diffBiasRatio = diff != null && diff.diffBiasRatio > 1f ? diff.diffBiasRatio : 1f;
            s.diffImbalance = PhysicsConstants.DiffBaseImbalance +
                              PhysicsConstants.DiffBumpImbalance * s.trackBumpiness * (1f - Mathf.Clamp01(compliance));
            s.diffTorqueReaction = s.drivetrain == DrivetrainType.FWD
                ? 0f
                : PhysicsConstants.DiffTorqueReactionShare * s.tireRadiusM / PhysicsConstants.DriveAxleTrackM;

            PartData bars = build.GetPart(PartSlot.BarrasTracao);
            PartData dampers = build.GetPart(PartSlot.Amortecedores);
            float hopControl = bars != null ? Mathf.Clamp01(bars.launchHopControl) : 0f;
            float damperControl = dampers != null ? Mathf.Clamp01(dampers.damperLaunchControl) : 0f;
            if (dampers != null && dampers.adjustableDampers && dampers.damperRange > 0f)
            {
                // A mesma regulagem do acerto: na traseira, frente solta e traseira firme; na dianteira, as duas firmes.
                float front = Mathf.Clamp01(tune.damperFront) - 0.5f;
                float rear = Mathf.Clamp01(tune.damperRear) - 0.5f;
                float lean = s.drivetrain == DrivetrainType.FWD ? front + rear : rear - front;
                damperControl = Mathf.Clamp01(damperControl + 0.25f * dampers.damperRange * lean);
            }

            // Suspensão gasta copia pior o piso e pula mais.
            float suspensionWear = 1f - WornFactor(PhysicsConstants.WornSuspensionControlFloor, build.GetCondition(PartSlot.Suspensao));
            float hop = s.drivetrain == DrivetrainType.FWD ? PhysicsConstants.LaunchHopFwd
                : s.drivetrain == DrivetrainType.RWD ? PhysicsConstants.LaunchHopRwd
                : 0.5f * PhysicsConstants.LaunchHopRwd;
            // O atrito de cada pneu foi medido no carro em que ele anda: o de rua e o radial no carro de rua; o slick no
            // carro de arrancada, que já larga com barras e amortecedores de arrancada.
            s.launchHopReference = s.tireType == TireType.Slick
                ? hop * (1f - PhysicsConstants.SlickReferenceHopControl) *
                  (1f - PhysicsConstants.LaunchHopDamperShare * PhysicsConstants.SlickReferenceDamperControl)
                : hop;
            s.launchHop = hop * (1f - hopControl) * (1f - PhysicsConstants.LaunchHopDamperShare * damperControl) *
                          (1f + suspensionWear);

            s.transferTauSec = s.drivetrain == DrivetrainType.FWD
                ? PhysicsConstants.TransferTauFwdDrag * damperControl
                : 0f;
        }

        /// <summary>
        /// Pulo do eixo (fração do peso de uma roda que alivia) <paramref name="timeSec"/> depois da largada, com este
        /// atrito de pico: só o pneu que agarra deixa o eixo pular. Antes da largada ou sem tempo (&lt; 0), 0.
        /// </summary>
        public static float LaunchHopAt(VehicleSpec s, float mu, float timeSec)
        {
            return HopAt(s.launchHop, mu, timeSec);
        }

        private static float HopAt(float hop, float mu, float timeSec)
        {
            // Depois de ~6 constantes de tempo o pulo já sumiu (e^-6 = 0,25%).
            if (timeSec < 0f || hop <= 0f || timeSec > 6f * PhysicsConstants.LaunchHopTauSec) return 0f;
            float bite = Mathf.InverseLerp(PhysicsConstants.LaunchHopMuStart, PhysicsConstants.LaunchHopMuFull, mu);
            return hop * bite * Mathf.Exp(-timeSec / PhysicsConstants.LaunchHopTauSec);
        }

        /// <summary>
        /// Tração do eixo (diferencial e pulo do eixo) em relação ao carro de rua na mesma pista lisa e no mesmo
        /// instante: 1 = igual. Barras, amortecedores e um diferencial que trava passam de 1; pista irregular e
        /// suspensão gasta ficam abaixo. Separado do resto para o eixo dianteiro da integral, sem reação do cardã.
        /// </summary>
        public static float AxleGripFactor(VehicleSpec s, float mu, float launchTimeSec)
        {
            return AxleGripFactor(s, mu, launchTimeSec, s.diffTorqueReaction);
        }

        private static float AxleGripFactor(VehicleSpec s, float mu, float launchTimeSec, float torqueReaction)
        {
            float hop = HopAt(s.launchHop, mu, launchTimeSec);
            float hopRef = HopAt(s.launchHopReference, mu, launchTimeSec);
            float c = s.finalDrive > 0.1f ? torqueReaction / s.finalDrive : 0f;
            float bias = s.diffBiasRatio > 1f ? s.diffBiasRatio : 1f;
            float share = Mathf.Max(0f, PhysicsConstants.LaunchHopGripShare);
            float axle = AxleShare(bias, s.diffImbalance + hop, mu, c) * (1f - share * hop);
            float reference = AxleShare(1f, PhysicsConstants.DiffBaseImbalance + hopRef, mu, c) * (1f - share * hopRef);
            return axle / Mathf.Max(0.01f, reference);
        }

        /// <summary>
        /// Fração de μ·N que o eixo põe no chão (0..1). Com a roda mais leve aliviada por <paramref name="imbalance"/>
        /// (fração do peso de cada roda) e pela reação do cardã (eixo rígido, <paramref name="c"/> por newton de força),
        /// a roda leve segura μ·(N/2·(1 − δ) − F·c) e o diferencial manda à outra até bias × isso:
        ///   F = (1 + bias)·μ·N/2·(1 − δ) / (1 + (1 + bias)·μ·c),  no máximo μ·N (as duas no limite).
        /// Aberto (bias 1): F = μ·N·(1 − δ)/(1 + 2μc). Spool: μ·N. O aberto perde quando uma roda alivia (pista
        /// irregular, eixo pulando); o autoblocante, o blocante e o spool ganham em degraus.
        /// </summary>
        private static float AxleShare(float bias, float imbalance, float mu, float c)
        {
            if (bias >= PhysicsConstants.SpoolBiasRatio) return 1f;
            float share = (1f + bias) * 0.5f * (1f - Mathf.Clamp01(imbalance)) / (1f + (1f + bias) * Mathf.Max(0f, mu) * c);
            return Mathf.Clamp(share, 0.01f, 1f);
        }

        /// <summary>Beadlock: calibragem ideal × isto (roda mais vazio sem o pneu girar no aro) e atrito × isto.</summary>
        public const float BeadlockPressureFactor = 0.8f;
        public const float BeadlockGripMult = 1.05f;

        /// <summary>
        /// Anti-squat ideal (%) numa pista: 100% na pista colada e lisa; menos na pista ruim, onde o eixo
        /// empurrando a traseira faz o pneu sapatear.
        /// </summary>
        public static float IdealAntiSquatPct(float trackGrip, float bumpiness)
        {
            return 70f + 30f * Mathf.InverseLerp(0.6f, 1.0f, trackGrip) - 30f * bumpiness;
        }

        /// <summary>
        /// Barras de tração, four-link e amortecedores. As barras somam controle da transferência de peso. O
        /// four-link tem o anti-squat do acerto: perto do ideal da pista ele soma, longe tira, e acima do ideal
        /// a pista irregular faz o pneu sapatear. Os amortecedores reguláveis: na tração traseira a frente solta
        /// (extensão macia) joga peso para trás e a traseira dura bate o pneu no chão, mas a frente sobe mais
        /// e a traseira dura copia pior o piso; na dianteira é o contrário (frente dura segura o peso no eixo).
        /// </summary>
        private static void ResolveChassisTune(VehicleSpec s, CarBuild build, TuneSetup tune, float trackGrip,
            ref float compliance, out float controlBonus, out float liftMult)
        {
            controlBonus = 0f;
            liftMult = 1f;

            PartData bars = build.GetPart(PartSlot.BarrasTracao);
            if (bars != null)
            {
                controlBonus += bars.tractionControlBonus;
                if (bars.adjustableAntiSquat && s.drivetrain != DrivetrainType.FWD)
                {
                    float ideal = IdealAntiSquatPct(trackGrip, s.trackBumpiness);
                    float dev = (tune.antiSquatPct - ideal) / 50f;
                    controlBonus += Mathf.Max(-0.1f, PhysicsConstants.AntiSquatBonus * (1f - dev * dev));
                    if (tune.antiSquatPct > ideal)
                        compliance -= s.trackBumpiness * (tune.antiSquatPct - ideal) / 100f * 0.5f;
                }
            }

            PartData dampers = build.GetPart(PartSlot.Amortecedores);
            if (dampers != null)
            {
                controlBonus += dampers.tractionControlBonus;
                compliance += dampers.bumpCompliance;
                if (dampers.adjustableDampers && dampers.damperRange > 0f)
                {
                    float range = dampers.damperRange;
                    float front = Mathf.Clamp01(tune.damperFront) - 0.5f;
                    float rear = Mathf.Clamp01(tune.damperRear) - 0.5f;
                    compliance -= range * PhysicsConstants.DamperCompliancePerRange * rear;
                    switch (s.drivetrain)
                    {
                        case DrivetrainType.FWD:
                            controlBonus += range * PhysicsConstants.DamperControlPerRange * (front + rear);
                            break;
                        default:
                            float share = s.drivetrain == DrivetrainType.AWD ? 0.5f : 1f;
                            controlBonus += share * range * PhysicsConstants.DamperControlPerRange * (rear - front);
                            liftMult = 1f + range * PhysicsConstants.DamperLiftPerRange * front;
                            break;
                    }
                }
            }

            compliance = Mathf.Clamp(compliance, 0f, 0.98f);
        }

        /// <summary>
        /// Fator de aderência pela temperatura do pneu (0..1, vinda do burnout).
        /// Dentro da zona ideal = 1. Frio perde até <c>coldPenalty</c>; superaquecido até <c>hotPenalty</c>.
        /// </summary>
        public static float TireTempGripFactor(VehicleSpec s, float temp01)
        {
            temp01 = Mathf.Clamp01(temp01);
            if (temp01 < s.tireOptTempMin)
            {
                float cold = (s.tireOptTempMin - temp01) / Mathf.Max(s.tireOptTempMin, 0.001f);
                return 1f - s.tireColdPenalty * cold;
            }

            if (temp01 > s.tireOptTempMax)
            {
                float hot = (temp01 - s.tireOptTempMax) / Mathf.Max(1f - s.tireOptTempMax, 0.001f);
                return 1f - s.tireHotPenalty * hot;
            }

            return 1f;
        }

        /// <summary>
        /// Temperatura do pneu rodando na corrida: patinar esquenta com a potência que vira calor no
        /// contato (<paramref name="slipPowerKw"/> = força × velocidade de escorregamento), menos num pneu
        /// largo; rodar colado esfria devagar. Pneu que passa da zona ideal perde aderência e patina mais:
        /// o carro forte com pouco pneu fica queimando a puxada inteira.
        /// </summary>
        public static float UpdateRunningTireTemp(VehicleSpec s, float temp01, float slipPowerKw, float dt)
        {
            float width = Mathf.Max(0.5f, (s.tireWidthMm > 0f ? s.tireWidthMm : PhysicsConstants.ReferenceTireWidthMm) /
                                          PhysicsConstants.ReferenceTireWidthMm);
            float heating = slipPowerKw > 0f
                ? s.tireHeatRate * PhysicsConstants.SpinHeatPerKw * slipPowerKw / width
                : 0f;
            float cooling = PhysicsConstants.RunningTireCoolRate * temp01;
            return Mathf.Clamp01(temp01 + (heating - cooling) * dt);
        }

        /// <summary>
        /// Evolução da temperatura do pneu durante o burnout (Etapa 2 chama a cada frame).
        /// Segurar o acelerador aquece; soltar deixa esfriar devagar.
        /// </summary>
        /// <param name="overheatSec">Acumula o tempo acima da zona ideal (vira desgaste extra).</param>
        public static float UpdateBurnoutTemp(VehicleSpec s, float temp01, float throttle, float dt, ref float overheatSec)
        {
            float heating = s.tireHeatRate * Mathf.Clamp01(throttle);
            float cooling = 0.04f * temp01;
            temp01 = Mathf.Clamp01(temp01 + (heating - cooling) * dt);
            if (temp01 > s.tireOptTempMax) overheatSec += dt;
            return temp01;
        }

        /// <summary>
        /// Força máxima de tração (N) que o carro consegue pôr no chão, já com a transferência de
        /// peso na aceleração (forma fechada, pois a transferência depende da própria força):
        ///
        ///   Traseira:  F = μ·Wt / (1 − μ·k·h/L)    (peso vai para o eixo de tração)
        ///   Dianteira: F = μ·Wd / (1 + μ·k·h/L)    (peso sai do eixo de tração)
        ///   Integral:  F = μ·W·eficiência
        ///
        /// h = altura do CG, L = entre-eixos, k = ação da suspensão (<see cref="VehicleSpec.transferUse"/>).
        /// </summary>
        /// <param name="frontLiftLimited">Verdadeiro quando o limite é a frente levantar (empinada), não o atrito.</param>
        /// <param name="launchTimeSec">
        /// Segundos desde a largada: a transferência de peso ainda está chegando (<see cref="VehicleSpec.transferTauSec"/>)
        /// na tração dianteira e o eixo pode estar pulando (<see cref="LaunchHopAt"/>). Negativo = em regime, sem pulo.
        /// </param>
        public static float TractionLimitN(VehicleSpec s, float mu, out bool frontLiftLimited, float launchTimeSec = -1f)
        {
            frontLiftLimited = false;
            float weight = s.massKg * PhysicsConstants.Gravity;
            float hOverL = s.cgHeightM / s.wheelbaseM;

            // Diferencial e eixo pulando, em relação ao carro de rua (é nele que o atrito do pneu foi medido).
            float transfer = s.transferUse;
            if (launchTimeSec >= 0f && s.transferTauSec > 0f)
                transfer *= 1f - Mathf.Exp(-launchTimeSec / s.transferTauSec);

            switch (s.drivetrain)
            {
                case DrivetrainType.RWD:
                {
                    float muAxle = mu * AxleGripFactor(s, mu, launchTimeSec);
                    float rearWeight = weight * (1f - s.frontWeightFraction);
                    float denominator = 1f - muAxle * transfer * hOverL;
                    float force = denominator > 0.05f ? muAxle * rearWeight / denominator : float.MaxValue;
                    float liftCap = mu * weight * s.frontLiftLimit;
                    if (force >= liftCap)
                    {
                        force = liftCap;
                        frontLiftLimited = true;
                    }

                    return force;
                }
                case DrivetrainType.FWD:
                {
                    float muAxle = mu * AxleGripFactor(s, mu, launchTimeSec);
                    float frontWeight = weight * s.frontWeightFraction;
                    return muAxle * frontWeight / (1f + muAxle * transfer * hOverL);
                }
                default:
                {
                    // Integral: o eixo dianteiro não tem a reação do cardã do eixo rígido.
                    float rear = AxleGripFactor(s, mu, launchTimeSec);
                    float front = AxleGripFactor(s, mu, launchTimeSec, 0f);
                    return mu * 0.5f * (front + rear) * weight * s.awdTractionEfficiency;
                }
            }
        }

        // ------------------------------------------------- frenagem / paraquedas

        /// <summary>
        /// Distância (m) para parar a partir de uma velocidade, freando no limite, com ou sem paraquedas.
        /// </summary>
        public static float ComputeStoppingDistanceM(VehicleSpec s, float speedMs, bool parachute)
        {
            const float dt = 0.02f;
            float distance = 0f;
            float time = 0f;
            float weight = s.massKg * PhysicsConstants.Gravity;
            while (speedMs > 0.5f && time < 120f)
            {
                float dragArea = s.dragArea;
                if (parachute)
                    dragArea += PhysicsConstants.ParachuteCdA * Mathf.Clamp01(time / PhysicsConstants.ParachuteDeployTimeSec);
                float force = s.brakingMu * weight + s.rollingResistance * weight +
                              0.5f * s.airDensity * dragArea * speedMs * speedMs;
                float newSpeed = Mathf.Max(0f, speedMs - force / s.massKg * dt);
                distance += (speedMs + newSpeed) * 0.5f * dt;
                speedMs = newSpeed;
                time += dt;
            }

            return distance;
        }

        /// <summary>
        /// O paraquedas é obrigatório quando a velocidade final passa do limite da pista OU quando,
        /// só no freio, o carro não para dentro de 85% da área de escape.
        /// </summary>
        public static bool IsParachuteRequired(VehicleSpec s, TrackData track, RaceDistance distance, float trapSpeedKmh)
        {
            if (track == null) return trapSpeedKmh >= 240f;
            if (trapSpeedKmh >= track.parachuteRequiredSpeedKmh) return true;
            float stopping = ComputeStoppingDistanceM(s, trapSpeedKmh / PhysicsConstants.MsToKmh, false);
            return stopping > track.GetShutdownLengthM(distance) * 0.85f;
        }
    }
}
