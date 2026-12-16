using RachaBrasil.Data;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Physics
{
    /// <summary>
    /// Motor de física e penalidades do Racha Brasil. Classe estática, sem estado e determinística:
    /// o mesmo carro + pista + comandos + semente produz sempre o mesmo resultado (requisito
    /// para validar tempos de fantasma no multiplayer).
    ///
    /// Fluxo de uso:
    ///   1. <see cref="BuildSpec"/>      — resolve peças + acerto + combustível + pista em números efetivos.
    ///   2. <see cref="ComputeDyno"/>    — curva de CV e kgfm (dinamômetro).
    ///   3. <see cref="Step"/>           — um passo da puxada com os comandos do jogador (tempo real).
    ///      <see cref="SimulateRun"/>    — puxada inteira com piloto automático (IA / previsão).
    ///   4. <see cref="EstimateBreakdown"/> / <see cref="ComputeWear"/> — risco de quebra e desgaste.
    ///   5. <see cref="Diagnose"/>       — avisos de "peças erradas" para a oficina.
    ///
    /// Este arquivo: resolução do carro, motor (torque/CV), turbo e dinamômetro.
    /// Demais partes: .Traction.cs, .Simulation.cs, .Reliability.cs, .Diagnostics.cs.
    /// </summary>
    public static partial class CarPhysicsCalculator
    {
        // =====================================================================
        //  FÓRMULAS BÁSICAS
        // =====================================================================

        /// <summary>Potência em cv a partir do torque: CV = kgfm × rpm / 716,2.</summary>
        public static float PowerCv(float torqueKgfm, float rpm)
        {
            return torqueKgfm * rpm / PhysicsConstants.CvFactor;
        }

        /// <summary>Torque em kgfm a partir da potência: kgfm = CV × 716,2 / rpm.</summary>
        public static float TorqueKgfm(float powerCv, float rpm)
        {
            return rpm > 0f ? powerCv * PhysicsConstants.CvFactor / rpm : 0f;
        }

        /// <summary>Pressão atmosférica (bar) pela altitude — atmosfera padrão ISA.</summary>
        public static float PressureAtAltitudeBar(float altitudeM)
        {
            float factor = Mathf.Max(0.01f, 1f - 2.25577e-5f * altitudeM);
            return PhysicsConstants.SeaLevelPressureBar * Mathf.Pow(factor, 5.25588f);
        }

        /// <summary>Densidade do ar (kg/m³) pela lei dos gases ideais.</summary>
        public static float AirDensity(float pressureBar, float tempC)
        {
            return pressureBar * 100000f / (PhysicsConstants.AirGasConstant * (273.15f + tempC));
        }

        /// <summary>
        /// Ganho de torque de um motor sobrealimentado em relação ao aspirado, na gasolina e ao
        /// nível do mar: (pressão absoluta / 1 atm)^0,88 × perda por contrapressão.
        /// Usado pelo catálogo para derivar o motor base dos carros turbo de fábrica.
        /// </summary>
        public static float FactoryBoostTorqueFactor(float boostBar)
        {
            float pr = (PhysicsConstants.SeaLevelPressureBar + boostBar) / PhysicsConstants.SeaLevelPressureBar;
            float exponent = FuelDatabase.Get(FuelType.GasolinaPremium).chargeCoolingExponent;
            return Mathf.Pow(pr, exponent) * PhysicsConstants.TurboBackpressureMult;
        }

        /// <summary>Velocidade (m/s) em uma marcha e giro, sem patinação.</summary>
        public static float SpeedAtRpm(VehicleSpec s, int gear, float rpm)
        {
            float ratio = s.gearRatios[Mathf.Clamp(gear, 1, s.gearCount) - 1] * s.finalDrive;
            return rpm / ratio / 60f * 2f * Mathf.PI * s.tireRadiusM;
        }

        // =====================================================================
        //  RESOLUÇÃO DO CARRO (peças + acerto + combustível + pista)
        // =====================================================================

        /// <summary>
        /// Combina tudo em um <see cref="VehicleSpec"/>. <paramref name="track"/> nulo = condição
        /// padrão de dinamômetro (nível do mar, 20 °C, aderência 0,90).
        /// </summary>
        public static VehicleSpec BuildSpec(CarBuild build, TrackData track)
        {
            CarData car = build.car;
            EngineSpec engine = car.engine;
            ChassisSpec chassis = car.chassis;
            TuneSetup tune = build.tune;
            FuelProperties fuel = FuelDatabase.Get(build.fuel);
            TuneLimits limits = TuningRules.GetLimits(build);

            PartData internals = build.GetPart(PartSlot.Miolo);
            PartData head = build.GetPart(PartSlot.Cabecote);
            PartData turbo = build.GetPart(PartSlot.Turbina);
            PartData injection = build.GetPart(PartSlot.Injecao);
            PartData gearbox = build.GetPart(PartSlot.Cambio);
            PartData suspension = build.GetPart(PartSlot.Suspensao);
            PartData tire = build.GetPart(PartSlot.Pneus);

            var s = new VehicleSpec
            {
                car = car,
                fuel = build.fuel,
                drivetrain = chassis.drivetrain
            };

            // ---------------------------------------------------------- atmosfera
            float altitude = track != null ? track.altitudeM : 0f;
            float tempC = track != null ? track.ambientTempC : 20f;
            s.ambientPressureBar = PressureAtAltitudeBar(altitude);
            s.airDensity = AirDensity(s.ambientPressureBar, tempC);
            s.intakeTempFactor = Mathf.Sqrt(PhysicsConstants.ReferenceTempK / (273.15f + tempC));

            // ------------------------------------------------------------- chassi
            s.massKg = chassis.curbWeightKg + PhysicsConstants.DriverMassKg;
            s.frontWeightFraction = chassis.frontWeightFraction;
            s.cgHeightM = chassis.cgHeightM;
            s.wheelbaseM = chassis.wheelbaseM;
            s.dragArea = chassis.dragCoefficient * chassis.frontalAreaM2;
            s.tireRadiusM = chassis.tireDiameterM * 0.5f;

            // -------------------------------------------------- curva do motor (NA)
            // A curva passa exatamente pelos dois pontos da ficha técnica:
            //   (rpm de torque máx, torque máx) e (rpm de potência máx, potência máx).
            // Acima do torque máximo:  T(rpm) = Tmax × (1 − b·x^n),  x = (rpm − rpmT)/(rpmP − rpmT)
            //   b = 1 − Tp/Tmax                         (garante a potência nominal em rpmP)
            //   n = (1 − b)·(rpmP − rpmT)/(b·rpmP)      (garante que o pico de potência cai em rpmP)
            float airflow = head != null ? head.airflowMult : 1f;
            float bandShift = head != null ? head.powerbandShiftRpm : 0f;
            float torqueAtPowerPeak = TorqueKgfm(engine.naPeakPowerCv, engine.naPeakPowerRpm);
            float plateauRatio = Mathf.Clamp(torqueAtPowerPeak / engine.naPeakTorqueKgfm, 0.50f, 0.98f);

            s.displacementL = engine.DisplacementLiters;
            s.idleRpm = engine.idleRpm;
            s.airflowMult = airflow;
            s.peakTorqueKgfmNa = engine.naPeakTorqueKgfm * airflow;
            s.peakTorqueRpm = engine.naPeakTorqueRpm + bandShift * 0.7f;
            s.peakPowerRpm = Mathf.Max(engine.naPeakPowerRpm + bandShift, s.peakTorqueRpm + 500f);
            s.curveFalloff = 1f - plateauRatio;
            s.curveExponent = Mathf.Clamp(
                plateauRatio * (s.peakPowerRpm - s.peakTorqueRpm) / (s.curveFalloff * s.peakPowerRpm), 1.2f, 6f);
            s.lowEndDeficit = PhysicsConstants.BaseLowEndDeficit + (head != null ? head.lowEndTorqueLoss : 0f);
            s.engineInertia = PhysicsConstants.EngineInertiaBaseKgM2 +
                              PhysicsConstants.EngineInertiaPerLiterKgM2 * s.displacementL;

            // Motor cansado rende menos: até -12% com miolo/cabeçote no fim.
            float engineCondition = Mathf.Min(build.GetCondition(PartSlot.Miolo), build.GetCondition(PartSlot.Cabecote));
            s.engineHealthMult = 0.88f + 0.12f * engineCondition;

            // --------------------------------------------------------------- giro
            s.safeRpm = limits.safeRpm;
            s.revLimitRpm = Mathf.Clamp(tune.revLimitRpm, limits.revLimitMin, limits.revLimitMax);
            s.hasTwoStep = limits.hasTwoStep;
            s.twoStepRpm = Mathf.Clamp(tune.twoStepRpm, limits.twoStepMin, s.revLimitRpm - 200f);

            // ------------------------------------------------- combustível e ponto
            float timing = limits.canEditTiming
                ? Mathf.Clamp(tune.ignitionTimingDeg, limits.timingMin, limits.timingMax)
                : 0f;
            s.timingDeg = timing;
            s.timingPowerMult = TimingMult(timing);
            s.fuelPowerMult = fuel.powerMultiplier;
            s.chargeCoolingExponent = fuel.chargeCoolingExponent;
            s.fuelFlowFactor = fuel.flowFactor;
            s.fuelBaseHazard = fuel.baseFailureHazardPerSec;
            s.fuelWearMult = fuel.wearMultiplier;
            // Índice de detonação (graus). > 0 = detonando. Cresce com ponto, taxa do motor e pressão.
            s.knockBaseDeg = timing + engine.knockSensitivityDeg - fuel.knockToleranceDeg;
            s.fuelFlowCapCv = injection != null && injection.maxFuelFlowCv > 0f
                ? injection.maxFuelFlowCv
                : engine.nominalPowerCv * PhysicsConstants.StockFuelFlowMargin;
            // Bico gasto entrega menos combustível: perto do limite a mistura empobrece e detona.
            float injectionCondition = build.GetCondition(PartSlot.Injecao);
            s.fuelFlowCapCv *= WornFactor(PhysicsConstants.WornInjectionFlowFloor, injectionCondition);
            s.injectorWornLean = PhysicsConstants.WornInjectorLean * (1f - Mathf.Clamp01(injectionCondition));

            // -------------------------------------------------------------- turbo
            s.hasTurbo = turbo != null;
            if (turbo != null)
            {
                s.targetBoostBar = TuningRules.GetEffectiveBoostBar(build);
                s.turboMaxBoostBar = TuningRules.GetTurboMaxBoostBar(build);
                if (turbo.isFactoryMatchedTurbo)
                {
                    s.turboFlowCapCv = engine.nominalPowerCv * PhysicsConstants.FactoryTurboFlowMargin;
                    s.spoolFullFlow = s.displacementL * engine.factoryFullBoostRpm;
                    s.spoolTimeSec = PhysicsConstants.FactoryTurboSpoolTimeSec;
                }
                else
                {
                    s.turboFlowCapCv = turbo.turboFlowCapacityCv;
                    s.spoolFullFlow = turbo.turboFullSpoolFlow;
                    s.spoolTimeSec = turbo.turboSpoolTimeSec;
                }

                // Turbina gasta: folga no eixo e rotor comido sopram menos, enchem mais devagar e podem estourar.
                float turboCondition = build.GetCondition(PartSlot.Turbina);
                float turboMissing = 1f - Mathf.Clamp01(turboCondition);
                s.turboFlowCapCv *= WornFactor(PhysicsConstants.WornTurboFlowFloor, turboCondition);
                s.spoolTimeSec *= 1f + PhysicsConstants.WornTurboSpoolPenalty * turboMissing;
                s.turboWornK = PhysicsConstants.TurboWornK * turboMissing * turboMissing * turboMissing;

                s.spoolStartFlow = s.spoolFullFlow * PhysicsConstants.SpoolStartFraction;

                s.hasLaunchBoost = limits.canEditLaunchBoost;
                s.launchBoostBar = s.hasLaunchBoost && tune.launchBoostBar > 0f
                    ? Mathf.Clamp(tune.launchBoostBar, TuningRules.LaunchBoostMinBar, s.targetBoostBar)
                    : s.targetBoostBar;
                s.launchBoostRampSec = tune.EffectiveLaunchBoostRampSec;
            }

            // -------------------------------------------------------- transmissão
            bool customRatios = limits.canEditRatios && tune.gearRatios != null &&
                                tune.gearRatios.Length == car.GearCount;
            s.gearRatios = (float[])(customRatios ? tune.gearRatios : car.gearbox.gearRatios).Clone();
            s.finalDrive = limits.canEditRatios ? tune.finalDrive : car.gearbox.finalDrive;
            s.gearCount = s.gearRatios.Length;
            s.shiftTimeSec = car.gearbox.shiftTimeSec;
            if (gearbox != null && gearbox.shiftTimeSec > 0f)
                s.shiftTimeSec = Mathf.Min(s.shiftTimeSec, gearbox.shiftTimeSec);
            s.powerShift = gearbox != null && gearbox.powerShift;

            // Embreagem: gasta, ela pega menos (desliza mais) e fecha mais devagar.
            PartData clutch = build.GetPart(PartSlot.Embreagem);
            float clutchCondition = build.GetCondition(PartSlot.Embreagem);
            s.clutchGrab = (clutch != null ? clutch.clutchGrab : 1f) * WornCapacity(clutchCondition);
            s.clutchClampPerSec = (clutch != null ? clutch.clutchClampPerSec : 1f) * WornCapacity(clutchCondition);
            s.clutchShockMult = clutch != null ? clutch.clutchShockMult : 1f;
            // Capacidade: o disco é do tamanho do motor de fábrica do carro; gasta, segura menos.
            float clutchRef = car.engine.nominalTorqueKgfm * WornCapacity(clutchCondition);
            s.clutchSlipper = clutch != null && clutch.clutchSlipper;
            s.clutchHeatHalfKj = clutch != null ? clutch.clutchHeatHalfKj : 200f;
            float clutchCapacityX = clutch != null ? clutch.clutchCapacityX : 1.5f;
            if (s.clutchSlipper)
            {
                s.clutchCapacityKgfm = clutchCapacityX * clutchRef * tune.clutchBasePct / TuningRules.ClutchBaseMaxPct;
                s.clutchCounterweightKgfm = clutch.clutchCounterweightX * clutchRef *
                                            tune.clutchCounterweightG / TuningRules.ClutchCounterweightMaxG;
                s.clutchCounterweightRefRpm = car.engine.redlineRpm;
            }
            else
            {
                s.clutchCapacityKgfm = clutchCapacityX * clutchRef;
                s.clutchCounterweightKgfm = 0f;
            }
            switch (s.drivetrain)
            {
                case DrivetrainType.FWD: s.drivetrainEfficiency = PhysicsConstants.DrivetrainEfficiencyFwd; break;
                case DrivetrainType.RWD: s.drivetrainEfficiency = PhysicsConstants.DrivetrainEfficiencyRwd; break;
                default: s.drivetrainEfficiency = PhysicsConstants.DrivetrainEfficiencyAwd; break;
            }

            // ------------------------------------------------------------- tração
            float trackGrip = track != null ? track.gripCoefficient : 0.90f;
            s.trackBumpiness = track != null ? track.bumpiness : 0f;
            s.isNoPrep = track != null && track.isNoPrep;
            ResolveTraction(s, build, chassis, tune, tire, suspension, trackGrip);

            // -------------------------------------------- resistência das peças
            float internalsCondition = build.GetCondition(PartSlot.Miolo);
            float gearboxCondition = build.GetCondition(PartSlot.Cambio);
            s.engineTorqueCapacityKgfm = engine.stockInternalsTorqueLimitKgfm *
                                         (internals != null ? internals.torqueCapacityMult : 1f) *
                                         WornCapacity(internalsCondition);
            s.safeBoostBar = engine.stockSafeBoostBar * (internals != null ? internals.boostToleranceMult : 1f);
            s.gearboxTorqueCapacityKgfm = car.gearbox.torqueCapacityKgfm *
                                          (gearbox != null ? gearbox.gearboxCapacityMult : 1f) *
                                          WornCapacity(gearboxCondition);
            s.engineHazardMult = WornHazard(Mathf.Min(internalsCondition, build.GetCondition(PartSlot.Cabecote)));
            s.gearboxHazardMult = WornHazard(gearboxCondition);
            s.engineFatigueK = PhysicsConstants.EngineFatigueK * Squared(1f - Mathf.Clamp01(internalsCondition));
            s.gearboxFatigueK = PhysicsConstants.GearboxFatigueK * Squared(1f - Mathf.Clamp01(gearboxCondition));

            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                PartData part = build.GetPart((PartSlot)i);
                s.baseWearBySlot[i] = part != null ? part.baseWearPerRun : 0f;
            }

            s.hasParachute = build.HasParachute;

            // ------------------------------------------- mapas da injeção programável
            ResolveEcu(s, build, limits);

            // ---------------------------------- derivados: pico de potência e trocas
            ResolvePowerBand(s);
            s.shiftRpm = ComputeShiftPoints(s);
            ApplyShiftLightOverrides(s, build);
            return s;
        }

        private static float WornCapacity(float condition)
        {
            return PhysicsConstants.WornCapacityFloor + (1f - PhysicsConstants.WornCapacityFloor) * Mathf.Clamp01(condition);
        }

        /// <summary>Fator de uma peça gasta: <paramref name="floor"/> com durabilidade zero, 1 com peça nova.</summary>
        internal static float WornFactor(float floor, float condition)
        {
            return floor + (1f - floor) * Mathf.Clamp01(condition);
        }

        private static float Squared(float x)
        {
            return x * x;
        }

        private static float WornHazard(float condition)
        {
            float missing = 1f - Mathf.Clamp01(condition);
            return 1f + PhysicsConstants.WornHazardK * missing * missing;
        }

        // =====================================================================
        //  MOTOR: TORQUE E POTÊNCIA
        // =====================================================================

        /// <summary>
        /// Torque do motor aspirado (kgfm) em ar padrão, já com cabeçote/comando.
        /// Abaixo do torque máximo cai em parábola até a marcha lenta; acima, segue a lei
        /// T = Tmax·(1 − b·x^n) calibrada pela ficha técnica.
        /// </summary>
        public static float NaturalTorqueKgfm(VehicleSpec s, float rpm)
        {
            if (rpm <= s.peakTorqueRpm)
            {
                float span = Mathf.Max(s.peakTorqueRpm - s.idleRpm, 1f);
                float x = Mathf.Clamp((s.peakTorqueRpm - rpm) / span, 0f, 1.5f);
                return s.peakTorqueKgfmNa * Mathf.Max(0.2f, 1f - s.lowEndDeficit * x * x);
            }

            float y = (rpm - s.peakTorqueRpm) / Mathf.Max(s.peakPowerRpm - s.peakTorqueRpm, 1f);
            return s.peakTorqueKgfmNa * Mathf.Max(0f, 1f - s.curveFalloff * Mathf.Pow(y, s.curveExponent));
        }

        /// <summary>
        /// Torque efetivo no virabrequim (kgfm) para um giro, pressão de turbo e posição de acelerador.
        ///
        ///   T = T_aspirado(rpm)
        ///       × densidade do ar:  PR = (P_atm + P_turbo)/1,013 ;  PR ≤ 1 → PR ;  PR > 1 → PR^expoente_do_combustível
        ///       × √(293 K / T_ar)
        ///       × 0,94 se houver turbina (contrapressão de escape)
        ///       limitado pela vazão do compressor   (turbina pequena "afoga" motor grande)
        ///       limitado pela vazão dos bicos        (mistura pobre: perde torque e detona)
        ///       × combustível × ponto × saúde do motor × acelerador
        /// </summary>
        /// <param name="leanSeverity">0 = mistura correta; 1 = sem combustível nenhum.</param>
        /// <param name="extraTimingDeg">Graus somados ao ponto (ponto por tempo depois da largada).</param>
        public static float EngineTorqueKgfm(VehicleSpec s, float rpm, float boostBar, float throttle, out float leanSeverity,
            float extraTimingDeg = 0f)
        {
            leanSeverity = 0f;
            float torque = NaturalTorqueKgfm(s, rpm);

            float manifoldBar = s.ambientPressureBar + (s.hasTurbo ? Mathf.Max(0f, boostBar) : 0f);
            float pressureRatio = manifoldBar / PhysicsConstants.SeaLevelPressureBar;
            float airFactor = pressureRatio <= 1f ? pressureRatio : Mathf.Pow(pressureRatio, s.chargeCoolingExponent);
            torque *= airFactor * s.intakeTempFactor;
            if (s.hasTurbo) torque *= PhysicsConstants.TurboBackpressureMult;

            // Potência "de ar" (cv equivalentes na gasolina): base dos limites de vazão.
            float airPowerCv = PowerCv(torque, rpm);
            if (s.hasTurbo && airPowerCv > s.turboFlowCapCv)
            {
                torque *= s.turboFlowCapCv / airPowerCv;
                airPowerCv = s.turboFlowCapCv;
            }

            // Mapa de injeção: mais rico pede mais vazão dos bicos.
            float fuelPct = s.ecuActive ? EcuFuelPct(s, rpm, boostBar) : 0f;
            float fuelDemandCv = airPowerCv * s.fuelFlowFactor * (1f + fuelPct * 0.01f);
            if (fuelDemandCv > s.fuelFlowCapCv)
            {
                float delivered = s.fuelFlowCapCv / fuelDemandCv;
                leanSeverity = 1f - delivered;
                torque *= delivered;
            }

            // Bico gasto pulveriza mal e um cilindro sempre trabalha pobre: perde um pouco de torque
            // e soma graus de detonação mesmo com vazão sobrando.
            if (s.injectorWornLean > 0f && fuelDemandCv > 0f)
            {
                torque *= 1f - 0.5f * s.injectorWornLean;
                leanSeverity = Mathf.Max(leanSeverity, s.injectorWornLean);
            }

            float timingMult = s.timingPowerMult;
            if (s.ecuActive)
            {
                timingMult = TimingMult(EcuTimingDeg(s, rpm, boostBar, extraTimingDeg));
                torque *= MixturePowerMult(s, fuelPct);
            }
            else if (extraTimingDeg != 0f)
            {
                timingMult = TimingMult(s.timingDeg + extraTimingDeg);
            }

            torque *= s.fuelPowerMult * timingMult * s.engineHealthMult;

            float t = Mathf.Clamp01(throttle);
            float engineBrake = PhysicsConstants.EngineBrakeFraction * s.peakTorqueKgfmNa *
                                (rpm / Mathf.Max(s.revLimitRpm, 1f)) * (1f - t);
            return torque * t - engineBrake;
        }

        /// <summary>Índice de detonação em graus (&gt; 0 = detonando) para uma pressão e mistura.</summary>
        public static float KnockIndexDeg(VehicleSpec s, float boostBar, float leanSeverity)
        {
            return s.knockBaseDeg +
                   (s.hasTurbo ? boostBar * PhysicsConstants.KnockDegPerBar : 0f) +
                   leanSeverity * PhysicsConstants.LeanKnockDeg;
        }

        /// <summary>
        /// Índice de detonação num giro, com os mapas da injeção: ponto do mapa e da compensação por
        /// pressão, ponto por tempo (<paramref name="extraTimingDeg"/>) e mistura (pobre soma, rica esfria).
        /// </summary>
        public static float KnockIndexDeg(VehicleSpec s, float rpm, float boostBar, float leanSeverity, float extraTimingDeg)
        {
            float knock = KnockIndexDeg(s, boostBar, leanSeverity);
            if (s.ecuActive)
            {
                knock += EcuTimingDeg(s, rpm, boostBar, extraTimingDeg) - s.timingDeg;
                knock += MixtureKnockDeg(EcuFuelPct(s, rpm, boostBar));
            }
            else
            {
                knock += extraTimingDeg;
            }

            return knock;
        }

        // =====================================================================
        //  TURBO: PRESSÃO EM REGIME E TURBO LAG
        // =====================================================================

        /// <summary>
        /// Pressão de turbo em regime (bar) para um giro. O que enche a turbina é o fluxo de escape:
        ///   fluxo = cilindrada (L) × rpm × fluxo do cabeçote
        /// A pressão sobe em "S" entre 45% e 100% do fluxo de pressão total da turbina. Motor pequeno
        /// com turbina grande nunca chega no fluxo necessário → turbo lag severo.
        /// </summary>
        /// <param name="flowBonus">1 em carga; &gt; 1 no two-step; &lt; 1 acelerando parado sem carga.</param>
        public static float SteadyBoostBar(VehicleSpec s, float rpm, float throttle, float flowBonus = 1f)
        {
            if (!s.hasTurbo) return 0f;
            float flow = s.displacementL * rpm * s.airflowMult * flowBonus;
            float x = Mathf.InverseLerp(s.spoolStartFlow, s.spoolFullFlow, flow);
            return s.targetBoostBar * Smooth01(x) * Mathf.Clamp01(throttle);
        }

        /// <summary>
        /// Atraso dinâmico da turbina (turbo lag): a pressão persegue o valor de regime com uma
        /// constante de tempo que cresce quando o fluxo de escape é baixo.
        /// </summary>
        /// <param name="capBar">Teto da injeção (pressão de largada); sem teto = <see cref="float.MaxValue"/>.</param>
        /// <summary>
        /// Teto de pressão que a injeção programável impõe: alinhado a turbina fica na pressão de
        /// largada; depois de soltar o two-step, na 1ª marcha, o teto sobe até a pressão do mapa em
        /// <see cref="VehicleSpec.launchBoostRampSec"/>; da 2ª em diante vale a pressão por marcha
        /// (se houver) ou a do mapa.
        /// </summary>
        public static float LaunchBoostCap(VehicleSpec s, RunState st)
        {
            if (!s.hasTurbo) return float.MaxValue;
            if (!st.launched) return s.hasLaunchBoost ? s.launchBoostBar : float.MaxValue;
            if (st.gear <= 1)
            {
                // A rampa conta a partir de soltar o two-step (como as compensações por tempo da
                // injeção). Largou sem two-step: a turbina enche livre.
                if (!s.hasLaunchBoost || !st.launchedOnTwoStep) return float.MaxValue;
                if (s.launchBoostBar >= s.targetBoostBar || s.launchBoostRampSec >= TuningRules.LaunchBoostRampHoldSec)
                    return s.launchBoostBar;
                return Mathf.Lerp(s.launchBoostBar, s.targetBoostBar, st.time / Mathf.Max(0.05f, s.launchBoostRampSec));
            }
            // BoostController por marcha (injeção completa): da 2ª em diante.
            if (s.boostCapByGear != null && st.gear - 1 < s.boostCapByGear.Length) return s.boostCapByGear[st.gear - 1];
            return float.MaxValue;
        }

        public static float UpdateBoost(VehicleSpec s, float currentBoostBar, float rpm, float throttle, float flowBonus, float dt,
            float capBar = float.MaxValue)
        {
            if (!s.hasTurbo) return 0f;
            float target = Mathf.Min(SteadyBoostBar(s, rpm, throttle, flowBonus), capBar);
            float tau;
            if (target > currentBoostBar)
            {
                float flow = Mathf.Max(s.displacementL * rpm * s.airflowMult * flowBonus, 1f);
                tau = s.spoolTimeSec * Mathf.Clamp(s.spoolFullFlow / flow, 0.6f, 3f);
            }
            else
            {
                tau = PhysicsConstants.BoostDecayTauSec;
            }

            return currentBoostBar + (target - currentBoostBar) * (1f - Mathf.Exp(-dt / Mathf.Max(tau, 0.01f)));
        }

        // =====================================================================
        //  DINAMÔMETRO
        // =====================================================================

        /// <summary>
        /// Passada de dinamômetro: varre o giro em carga total, com a turbina em regime, e devolve
        /// as curvas de torque (kgfm) e potência (cv) no motor e na roda.
        /// </summary>
        public static DynoResult ComputeDyno(VehicleSpec s, float stepRpm = 250f)
        {
            float start = Mathf.Max(1000f, Mathf.Ceil(s.idleRpm / stepRpm) * stepRpm);
            int count = Mathf.Max(2, Mathf.FloorToInt((s.revLimitRpm - start) / stepRpm) + 1);
            if (start + (count - 1) * stepRpm < s.revLimitRpm - 1f) count++;

            var result = new DynoResult
            {
                rpm = new float[count],
                torqueKgfm = new float[count],
                powerCv = new float[count],
                wheelPowerCv = new float[count],
                boostBar = new float[count],
                fullBoostRpm = s.hasTurbo ? -1f : 0f
            };

            for (int i = 0; i < count; i++)
            {
                float rpm = Mathf.Min(start + i * stepRpm, s.revLimitRpm);
                float boost = SteadyBoostBar(s, rpm, 1f);
                float lean;
                float torque = EngineTorqueKgfm(s, rpm, boost, 1f, out lean);
                float power = PowerCv(torque, rpm);

                result.rpm[i] = rpm;
                result.torqueKgfm[i] = torque;
                result.powerCv[i] = power;
                result.wheelPowerCv[i] = power * s.drivetrainEfficiency;
                result.boostBar[i] = boost;

                if (power > result.peakPowerCv)
                {
                    result.peakPowerCv = power;
                    result.peakPowerRpm = rpm;
                }

                if (torque > result.peakTorqueKgfm)
                {
                    result.peakTorqueKgfm = torque;
                    result.peakTorqueRpm = rpm;
                }

                if (boost > result.peakBoostBar) result.peakBoostBar = boost;
                if (s.hasTurbo && result.fullBoostRpm < 0f && boost >= 0.9f * s.targetBoostBar)
                    result.fullBoostRpm = rpm;
            }

            result.peakWheelPowerCv = result.peakPowerCv * s.drivetrainEfficiency;
            return result;
        }

        /// <summary>Calcula o pico real de potência do conjunto (com turbo em regime) e guarda no spec.</summary>
        private static void ResolvePowerBand(VehicleSpec s)
        {
            s.dynoPeakPowerCv = 0f;
            s.dynoPeakPowerRpm = s.peakPowerRpm;
            s.dynoPeakTorqueKgfm = 0f;
            for (float rpm = Mathf.Max(1000f, s.idleRpm); rpm <= s.revLimitRpm; rpm += 100f)
            {
                float lean;
                float torque = EngineTorqueKgfm(s, rpm, SteadyBoostBar(s, rpm, 1f), 1f, out lean);
                float power = PowerCv(torque, rpm);
                if (power > s.dynoPeakPowerCv)
                {
                    s.dynoPeakPowerCv = power;
                    s.dynoPeakPowerRpm = rpm;
                }

                if (torque > s.dynoPeakTorqueKgfm) s.dynoPeakTorqueKgfm = torque;
            }
        }

        /// <summary>
        /// Giro ideal de troca por marcha: o ponto em que a força na roda na PRÓXIMA marcha (no giro
        /// em que ela vai cair) passa a ser maior que a da marcha atual. Se isso nunca acontece,
        /// troca pouco antes do corte. É o que acende a Shift Light.
        /// </summary>
        public static float[] ComputeShiftPoints(VehicleSpec s)
        {
            var points = new float[s.gearCount];
            float latest = s.revLimitRpm - 150f;
            for (int g = 0; g < s.gearCount; g++)
            {
                points[g] = latest;
                if (g == s.gearCount - 1) break;

                float ratioNow = s.gearRatios[g];
                float ratioNext = s.gearRatios[g + 1];
                for (float rpm = s.peakTorqueRpm; rpm <= latest; rpm += 50f)
                {
                    float lean;
                    float rpmNext = rpm * ratioNext / ratioNow;
                    float forceNow = EngineTorqueKgfm(s, rpm, SteadyBoostBar(s, rpm, 1f), 1f, out lean) * ratioNow;
                    float forceNext = EngineTorqueKgfm(s, rpmNext, SteadyBoostBar(s, rpmNext, 1f), 1f, out lean) * ratioNext;
                    if (forceNext > forceNow)
                    {
                        points[g] = rpm;
                        break;
                    }
                }
            }

            return points;
        }

        // =====================================================================
        //  UTILITÁRIOS
        // =====================================================================

        /// <summary>Curva em "S" suave entre 0 e 1 (3x² − 2x³).</summary>
        private static float Smooth01(float x)
        {
            x = Mathf.Clamp01(x);
            return x * x * (3f - 2f * x);
        }
    }
}
