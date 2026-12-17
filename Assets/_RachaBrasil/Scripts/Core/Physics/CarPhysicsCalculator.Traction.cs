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
            s.spinLoss = 0.28f;
            s.rollingResistance = 0.013f;
            s.brakingMu = 0.9f;
            s.tireOptTempMin = 0.15f;
            s.tireOptTempMax = 0.45f;
            s.tireColdPenalty = 0.06f;
            s.tireHotPenalty = 0.15f;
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
            s.driveWheelInertia = PhysicsConstants.WheelInertiaKgM2 *
                                  Mathf.Pow(widthRatio, PhysicsConstants.WheelInertiaWidthExponent);

            // Suspensão gasta (amortecedor batido, buchas folgadas): copia pior o piso e controla
            // pior a transferência de peso.
            float suspensionCondition = build.GetCondition(PartSlot.Suspensao);
            float compliance = (suspension != null ? suspension.bumpCompliance : 0.5f) *
                               WornFactor(PhysicsConstants.WornSuspensionComplianceFloor, suspensionCondition);
            float bumpFactor = 1f - s.trackBumpiness * (1f - compliance) * PhysicsConstants.BumpGripLoss;
            float tireCondition = build.GetCondition(PartSlot.Pneus);
            float wearFactor = 0.75f + 0.25f * tireCondition;

            s.trackGrip = trackGrip;
            s.muPeak = baseMu * Mathf.Pow(trackGrip, prepSensitivity) * widthFactor * pressureFactor * bumpFactor * wearFactor;
            s.brakingMu *= Mathf.Pow(trackGrip, 0.25f);

            // Suspensão: quanto da transferência de peso o carro consegue aproveitar (ou evitar).
            float control = (suspension != null ? suspension.weightTransferControl : 0f) *
                            WornFactor(PhysicsConstants.WornSuspensionControlFloor, suspensionCondition);
            s.hasWheelieBar = suspension != null && suspension.hasWheelieBar;
            switch (s.drivetrain)
            {
                case DrivetrainType.RWD:
                    // Traseira: peso indo para trás é bom. Suspensão drag planta o pneu.
                    s.transferUse = Mathf.Lerp(0.80f, 1.00f, control);
                    break;
                case DrivetrainType.FWD:
                    // Dianteira: peso indo para trás alivia o pneu de tração. Suspensão travada evita isso.
                    s.transferUse = Mathf.Lerp(PhysicsConstants.FwdTransferUseStock, PhysicsConstants.FwdTransferUseDrag, control);
                    break;
                default:
                    s.transferUse = 1f;
                    break;
            }

            s.frontLiftLimit = s.hasWheelieBar ? 1f : PhysicsConstants.FrontLiftLimitNoWheelieBar;
            s.awdTractionEfficiency = Mathf.Lerp(0.93f, 0.98f, control);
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
        /// Temperatura do pneu rodando na corrida: patinar esquenta (mais quanto maior o
        /// escorregamento), rodar colado esfria devagar. Pneu que passa da zona ideal perde
        /// aderência e patina mais — o carro forte com pouco pneu fica queimando a puxada inteira.
        /// </summary>
        public static float UpdateRunningTireTemp(VehicleSpec s, float temp01, float slip, float dt)
        {
            float heating = slip > 0f
                ? s.tireHeatRate * PhysicsConstants.SpinHeatFactor * Mathf.Clamp01(slip / PhysicsConstants.SlipSaturation)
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
        public static float TractionLimitN(VehicleSpec s, float mu, out bool frontLiftLimited)
        {
            frontLiftLimited = false;
            float weight = s.massKg * PhysicsConstants.Gravity;
            float hOverL = s.cgHeightM / s.wheelbaseM;

            switch (s.drivetrain)
            {
                case DrivetrainType.RWD:
                {
                    float rearWeight = weight * (1f - s.frontWeightFraction);
                    float denominator = 1f - mu * s.transferUse * hOverL;
                    float force = denominator > 0.05f ? mu * rearWeight / denominator : float.MaxValue;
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
                    float frontWeight = weight * s.frontWeightFraction;
                    return mu * frontWeight / (1f + mu * s.transferUse * hOverL);
                }
                default:
                    return mu * weight * s.awdTractionEfficiency;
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
