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
        /// Ganho de torque de um motor sobrealimentado em relação ao aspirado, na gasolina, ao nível do mar
        /// e com o arrefecimento original (<see cref="BoostAirFactor"/>). Usado pelo catálogo para derivar o
        /// motor base dos carros turbo de fábrica.
        /// </summary>
        public static float FactoryBoostTorqueFactor(float boostBar)
        {
            float heatKept = 1f - FuelDatabase.Get(FuelType.GasolinaPremium).chargeCoolingShare;
            return BoostAirFactor(PhysicsConstants.SeaLevelPressureBar, boostBar, heatKept, true);
        }

        /// <summary>
        /// Ar que entra no cilindro em relação ao motor aspirado ao nível do mar, para uma pressão de turbo.
        ///
        ///   razão de pressão no coletor  RP = (P_atm + P_turbo) / 1,013
        ///   o compressor esquenta o ar:  T2/T1 = 1 + (RPc^0,2857 − 1) / rendimento,  RPc = (P_atm + P_turbo) / P_atm
        ///   intercooler, água-metanol e a evaporação do combustível tiram parte desse calor (<paramref name="heatKept"/>)
        ///   massa de ar ∝ RP / √(T_coletor / T1)   (ar quente é menos denso, mas enche um pouco melhor)
        ///   × contrapressão de escape, que cresce com a pressão
        ///
        /// Com intercooler bom o ganho encosta na razão de pressão; sem ele, cada bar rende menos que o anterior.
        /// </summary>
        public static float BoostAirFactor(float ambientBar, float boostBar, float heatKept, bool hasTurbo)
        {
            boostBar = hasTurbo ? Mathf.Max(0f, boostBar) : 0f;
            float pressureRatio = (ambientBar + boostBar) / PhysicsConstants.SeaLevelPressureBar;
            if (!hasTurbo) return pressureRatio;

            float compressorRatio = (ambientBar + boostBar) / Mathf.Max(0.1f, ambientBar);
            float heat = (Mathf.Pow(compressorRatio, PhysicsConstants.AirCompressionExponent) - 1f) /
                         PhysicsConstants.CompressorEfficiency;
            float tempRatio = 1f + heat * Mathf.Clamp01(heatKept);
            float backpressure = 1f - PhysicsConstants.TurboBackpressureBaseLoss -
                                 PhysicsConstants.TurboBackpressureLossPerBar * boostBar;
            return pressureRatio / Mathf.Sqrt(tempRatio) * Mathf.Max(0.5f, backpressure);
        }

        /// <summary>O mesmo para o carro montado (sem a temperatura do dia, que entra à parte).</summary>
        public static float BoostAirFactor(VehicleSpec s, float boostBar)
        {
            return BoostAirFactor(s.ambientPressureBar, boostBar, s.chargeHeatKept, s.hasTurbo);
        }

        /// <summary>
        /// Quanto da faixa do comando (rpm) o motor aproveita: até onde cabeçote, admissão e escape respiram
        /// (<see cref="PhysicsConstants.CamBandSupportBaseRpm"/> de folga de fábrica mais
        /// <see cref="PhysicsConstants.CamBandSupportRpmPerFlow"/> por 100% de fluxo a mais), e só uma parte do resto.
        /// </summary>
        public static float CamBandShift(float camShiftRpm, float supportFlowMult)
        {
            if (camShiftRpm <= 0f) return camShiftRpm;
            float support = PhysicsConstants.CamBandSupportBaseRpm +
                            PhysicsConstants.CamBandSupportRpmPerFlow * Mathf.Max(0f, supportFlowMult - 1f);
            if (camShiftRpm <= support) return camShiftRpm;
            return support + PhysicsConstants.CamBandUnsupportedShare * (camShiftRpm - support);
        }

        /// <summary>
        /// Enchimento do aspirado com as peças de respiro: o fluxo das peças (<paramref name="partsAirflow"/>,
        /// multiplicado) rende inteiro no começo e achata conforme o motor chega perto do teto de pressão média
        /// efetiva: ganho = folga × tanh((fluxo − 1) / folga), folga = teto / PME de fábrica − 1. Um motor
        /// que já sai de fábrica enchendo bem (Vetequi) ganha menos com as mesmas peças que um Opalão.
        /// </summary>
        public static float BreathingTorqueMult(EngineSpec engine, float partsAirflow)
        {
            if (partsAirflow <= 1f) return Mathf.Max(0.1f, partsAirflow);
            float headroom = BreathingHeadroom(engine);
            return 1f + headroom * (float)System.Math.Tanh((partsAirflow - 1f) / headroom);
        }

        /// <summary>Folga do motor de fábrica até o teto de enchimento do aspirado (0,3 = cabe +30% de torque).</summary>
        public static float BreathingHeadroom(EngineSpec engine)
        {
            float ceilingBar = engine.valvesPerCylinder >= 4
                ? PhysicsConstants.NaBmepCeilingFourValveBar
                : PhysicsConstants.NaBmepCeilingTwoValveBar;
            float stockBar = engine.naPeakTorqueKgfm / Mathf.Max(0.1f, engine.DisplacementLiters) /
                             PhysicsConstants.KgfmPerLiterPerBmepBar;
            return Mathf.Max(PhysicsConstants.NaMinHeadroom, ceilingBar / Mathf.Max(1f, stockBar) - 1f);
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

            PartData turbo = build.GetPart(PartSlot.Turbina);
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
            ResolveWeight(s, build, chassis);
            s.wheelbaseM = chassis.wheelbaseM;
            s.dragArea = chassis.dragCoefficient * chassis.frontalAreaM2;
            s.tireRadiusM = chassis.tireDiameterM * 0.5f;

            // -------------------------------------------------- curva do motor (NA)
            // A curva passa exatamente pelos dois pontos da ficha técnica:
            //   (rpm de torque máx, torque máx) e (rpm de potência máx, potência máx).
            // Acima do torque máximo:  T(rpm) = Tmax × (1 − b·x^n),  x = (rpm − rpmT)/(rpmP − rpmT)
            //   b = 1 − Tp/Tmax                         (garante a potência nominal em rpmP)
            //   n = (1 − b)·(rpmP − rpmT)/(b·rpmP)      (garante que o pico de potência cai em rpmP)
            // Cabeçote, comando, admissão e escape: os fluxos se multiplicam (até o teto de enchimento do
            // aspirado, BreathingTorqueMult) e as faixas se somam.
            float airflow = 1f;
            float bandShift = 0f;
            float lowEndLoss = 0f;
            // O comando só sobe a faixa de potência até onde o resto respira (cabeçote, admissão e escape):
            // comando bravo em cabeçote original rende como um manso e ainda perde em baixa.
            float camShift = 0f;
            float supportFlow = 1f;
            for (int i = 0; i < BreathingSlots.Length; i++)
            {
                PartData breathing = build.GetPart(BreathingSlots[i]);
                if (breathing == null || !InductionRules.ManifoldWorks(breathing, turbo != null)) continue;
                airflow *= breathing.airflowMult;
                lowEndLoss += breathing.lowEndTorqueLoss;
                if (BreathingSlots[i] == PartSlot.Comando)
                {
                    camShift = breathing.powerbandShiftRpm;
                    continue;
                }

                bandShift += breathing.powerbandShiftRpm;
                supportFlow *= breathing.airflowMult;
            }

            s.camBandShiftAskedRpm = camShift;
            s.camBandShiftRpm = CamBandShift(camShift, supportFlow);
            bandShift += s.camBandShiftRpm;
            float torqueAtPowerPeak = TorqueKgfm(engine.naPeakPowerCv, engine.naPeakPowerRpm);
            float plateauRatio = Mathf.Clamp(torqueAtPowerPeak / engine.naPeakTorqueKgfm, 0.50f, 0.98f);

            // A montagem do motor (peças sob medida): diâmetro e curso mudam a cilindrada; a taxa de
            // compressão real (domo do pistão, curso, folga no bloco) muda o torque e a detonação.
            EngineAssembly assembly = EngineAssembly.Of(build);
            float displacementMult = assembly.DisplacementMult;
            float compression = assembly.CompressionDelta;
            if (Mathf.Abs(compression) < 0.001f) compression = 0f;
            float compressionMult = 1f + EngineAssembly.CompressionTorquePerPoint * compression;

            s.displacementL = engine.DisplacementLiters * displacementMult;
            s.idleRpm = engine.idleRpm;
            s.stockPeakTorqueRpm = engine.naPeakTorqueRpm;
            s.partsAirflowMult = airflow;
            airflow = BreathingTorqueMult(engine, airflow);
            s.airflowMult = airflow;
            s.peakTorqueKgfmNa = engine.naPeakTorqueKgfm * airflow * displacementMult * compressionMult;
            s.peakTorqueRpm = engine.naPeakTorqueRpm + bandShift * 0.7f;
            s.peakPowerRpm = Mathf.Max(engine.naPeakPowerRpm + bandShift, s.peakTorqueRpm + 500f);
            s.strokeM = assembly.strokeMm * 0.001f;
            s.stockStrokeM = assembly.stockStrokeMm * 0.001f;
            s.bandStretch = s.peakPowerRpm / Mathf.Max(1f, engine.naPeakPowerRpm);
            s.curveFalloff = 1f - plateauRatio;
            s.curveExponent = Mathf.Clamp(
                plateauRatio * (s.peakPowerRpm - s.peakTorqueRpm) / (s.curveFalloff * s.peakPowerRpm), 1.2f, 6f);
            s.lowEndDeficit = PhysicsConstants.BaseLowEndDeficit + lowEndLoss;
            s.engineInertia = PhysicsConstants.EngineInertiaBaseKgM2 +
                              PhysicsConstants.EngineInertiaPerLiterKgM2 * s.displacementL;
            // Volante leve: menos inércia (sobe de giro mais rápido, mas segura menos o giro na saída).
            PartData flywheel = build.GetPart(PartSlot.Volante);
            float flywheelMult = flywheel != null && flywheel.flywheelInertiaMult > 0f ? flywheel.flywheelInertiaMult : 1f;
            float inertiaMult = 1f - PhysicsConstants.FlywheelInertiaShare + PhysicsConstants.FlywheelInertiaShare * flywheelMult;
            s.engineInertia *= inertiaMult;
            s.freeRevRateMult = 1f / Mathf.Sqrt(inertiaMult);
            ResolveOilAndAccessories(s, build);

            // Motor cansado rende menos: até -12% com miolo/cabeçote no fim.
            float engineCondition = Mathf.Min(build.GetCondition(PartSlot.Pistoes), build.GetCondition(PartSlot.Cabecote));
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
            s.chargeHeatKept = 1f - Mathf.Clamp01(fuel.chargeCoolingShare);
            s.fuelFlowFactor = FuelFlowFactor(build.fuel);
            s.fuelBaseHazard = fuel.baseFailureHazardPerSec;
            s.fuelWearMult = fuel.wearMultiplier;
            // Índice de detonação (graus). > 0 = detonando. Cresce com ponto, taxa do motor e pressão.
            s.knockBaseDeg = timing + engine.knockSensitivityDeg - fuel.knockToleranceDeg +
                             EngineAssembly.CompressionKnockDegPerPoint * compression;
            ResolveIgnitionAndNitro(s, build, limits);
            s.fuelFlowCapCv = FuelFlowCapacityCv(build);
            // Bico ou bomba gastos entregam menos combustível: perto do limite a mistura empobrece e detona.
            float injectionCondition = Mathf.Min(build.GetCondition(PartSlot.Bicos), build.GetCondition(PartSlot.Bomba));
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

                // Escape mais livre: a turbina enche com menos fluxo (coletor da turbina e escapamento).
                PartData exhaust = build.GetPart(PartSlot.Escape);
                if (exhaust != null && exhaust.spoolFlowMult > 0f) s.spoolFullFlow *= exhaust.spoolFlowMult;
                PartData manifold = build.GetPart(PartSlot.ColetorEscape);
                if (InductionRules.IsTurboManifold(manifold) && manifold.spoolFlowMult > 0f) s.spoolFullFlow *= manifold.spoolFlowMult;

                // Wastegate externa: a válvula não abre antes da hora, a turbina enche mais rápido. Válvula pequena
                // para a turbina não alivia o escape todo e a pressão sobe acima do mapa.
                PartData wastegate = build.GetPart(PartSlot.Wastegate);
                if (wastegate != null && wastegate.spoolTimeMult > 0f) s.spoolTimeSec *= wastegate.spoolTimeMult;
                s.wastegateCreepBar = WastegateCreepBar(build);

                // Intercooler: ar comprimido mais frio rende mais por bar e detona menos.
                PartData intercooler = build.GetPart(PartSlot.Intercooler);
                float coolerEfficiency = intercooler != null ? Mathf.Clamp01(intercooler.intercoolerEfficiency) : 0f;
                s.chargeHeatKept *= 1f - coolerEfficiency;
                s.knockPerBarMult = 1f - PhysicsConstants.IntercoolerKnockRelief * coolerEfficiency;

                // Água-metanol: esfria o ar e segura a detonação com pressão (rende menos no álcool, que já é frio).
                PartData waterMeth = build.GetPart(PartSlot.AguaMetanol);
                if (waterMeth != null && (waterMeth.waterMethKnockRelief > 0f || waterMeth.waterMethCooling > 0f))
                {
                    float scale = WaterMethFuelScale(build.fuel);
                    s.knockPerBarMult *= 1f - Mathf.Clamp01(waterMeth.waterMethKnockRelief) * scale;
                    s.chargeHeatKept *= 1f - Mathf.Clamp01(waterMeth.waterMethCooling) * scale;
                }

                // Blow-off: quanto da rotação da turbina sobra numa troca com o pé tirado.
                PartData blowOff = build.GetPart(PartSlot.BlowOff);
                float retention = blowOff != null ? blowOff.blowOffRetention : 0f;
                float floor = turbo.isFactoryMatchedTurbo ? PhysicsConstants.FactoryBlowOffRetention : PhysicsConstants.NoBlowOffRetention;
                s.blowOffRetention = Mathf.Max(retention, floor);

                s.spoolStartFlow = s.spoolFullFlow * PhysicsConstants.SpoolStartFraction;

                s.hasLaunchBoost = limits.canEditLaunchBoost;
                s.launchBoostBar = s.hasLaunchBoost && tune.launchBoostBar > 0f
                    ? Mathf.Clamp(tune.launchBoostBar, TuningRules.LaunchBoostMinBar, s.targetBoostBar)
                    : s.targetBoostBar;
                s.launchBoostRampSec = tune.EffectiveLaunchBoostRampSec;
            }

            // -------------------------------------------------------- transmissão
            bool customRatios = limits.canEditRatios && tune.gearRatios != null &&
                                tune.gearRatios.Length == build.GearCount;
            s.gearRatios = (float[])(customRatios ? tune.gearRatios : build.StockGearRatios).Clone();
            s.finalDrive = limits.canEditRatios ? tune.finalDrive : build.StockFinalDrive;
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

            // Câmbio automático: o conversor de torque faz o papel da embreagem.
            s.isAutomatic = build.IsAutomatic;
            if (s.isAutomatic)
            {
                PartData converter = build.GetPart(PartSlot.Conversor);
                s.converterStallRpm = converter != null && converter.converterStallRpm > 0f ? converter.converterStallRpm : 2400f;
                s.converterStallRatio = converter != null && converter.converterStallTorqueRatio > 1f
                    ? converter.converterStallTorqueRatio
                    : 2f;
                s.drivetrainEfficiency *= PhysicsConstants.AutomaticEfficiencyMult;
                s.clutchSlipper = false;
            }

            // ------------------------------------------------------------- tração
            float trackGrip = track != null ? track.gripCoefficient : 0.90f;
            s.trackBumpiness = track != null ? track.bumpiness : 0f;
            s.isNoPrep = track != null && track.isNoPrep;
            ResolveTraction(s, build, chassis, tune, tire, suspension, trackGrip);

            // -------------------------------------------- resistência das peças
            // Elo mais fraco: o motor aguenta o que o componente mais fraco aguenta (já descontado o
            // desgaste de cada um), e é ele que quebra.
            PartSlot weakestTorque;
            PartSlot weakestBoost;
            PartSlot weakestGearbox;
            s.engineTorqueCapacityKgfm = EngineTorqueCapacityKgfm(build, out weakestTorque);
            s.safeBoostBar = SafeBoostBar(build, out weakestBoost);
            s.gearboxTorqueCapacityKgfm = car.gearbox.torqueCapacityKgfm * GearboxCapacityMult(build, out weakestGearbox);
            s.torqueFailure = weakestTorque.TorqueFailure();
            s.boostFailure = weakestBoost.BoostFailure();
            s.overRevFailure = TuningRules.IsRevLimitedByOilPump(build) ? FailureType.BronzinaFundida : FailureType.ValvulaFlutuou;
            s.gearboxFailure = weakestGearbox == PartSlot.Diferencial ? FailureType.SemieixoQuebrado
                : weakestGearbox == PartSlot.Cardan ? FailureType.CardanQuebrado
                : FailureType.CambioQuebrado;

            float internalsCondition = MinCondition(build, BottomEndSlots);
            float gearboxCondition = MinCondition(build, DrivelineSlotsFor(build));
            s.engineHazardMult = WornHazard(Mathf.Min(internalsCondition, MinCondition(build, TopEndSlots)));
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
            ResolveChassisFlex(s, build);
            if (s.isAutomatic) s.converterK = ConverterK(s, s.converterStallRpm);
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
        //  COMPONENTES: ELO MAIS FRACO
        // =====================================================================

        /// <summary>Componentes que mexem no fluxo de ar (fluxos se multiplicam, faixas se somam).</summary>
        private static readonly PartSlot[] BreathingSlots =
            { PartSlot.Cabecote, PartSlot.Comando, PartSlot.Admissao, PartSlot.ColetorEscape, PartSlot.Escape };

        /// <summary>Parte de baixo do motor. Em empate, cede o primeiro da lista (a biela, como na vida real).</summary>
        private static readonly PartSlot[] BottomEndSlots =
            { PartSlot.Bielas, PartSlot.Pistoes, PartSlot.Virabrequim, PartSlot.Bloco };

        /// <summary>Quem segura a pressão do turbo. Em empate, cede a junta.</summary>
        private static readonly PartSlot[] BoostSlots =
            { PartSlot.Junta, PartSlot.Pistoes, PartSlot.Bloco, PartSlot.Cabecote };

        private static readonly PartSlot[] TopEndSlots =
            { PartSlot.Cabecote, PartSlot.Comando, PartSlot.Molas, PartSlot.Junta };

        private static readonly PartSlot[] DrivelineSlots = { PartSlot.Cambio, PartSlot.Diferencial };

        /// <summary>Tração traseira e integral: o cardã também é elo da transmissão.</summary>
        private static readonly PartSlot[] DrivelineSlotsWithShaft = { PartSlot.Cambio, PartSlot.Diferencial, PartSlot.Cardan };

        private static PartSlot[] DrivelineSlotsFor(CarBuild build)
        {
            return build.car.Drivetrain == DrivetrainType.FWD ? DrivelineSlots : DrivelineSlotsWithShaft;
        }

        private static float MinCondition(CarBuild build, PartSlot[] slots)
        {
            float min = 1f;
            for (int i = 0; i < slots.Length; i++)
                min = Mathf.Min(min, build.GetCondition(slots[i]));
            return min;
        }

        /// <summary>
        /// Torque que o motor aguenta (kgfm): o da peça mais fraca do miolo (<see cref="PartTorqueCapacityKgfm"/>). Com as
        /// quatro peças do topo (pistões Pro e bielas, virabrequim e bloco billet) vale pelo menos o torque delas
        /// pela cilindrada, seja qual for o motor de fábrica: o billet aguenta pelo tamanho do motor (um Fusca
        /// 2.3 aguenta mais que um 1.6), não pelo que o motor original rendia. Cresce com a cilindrada elevada a
        /// <see cref="PhysicsConstants.TopEngineTorqueSizeExponent"/>: nos recordes, motor pequeno tira mais
        /// torque por litro (2.0 de 2000 cv, ~68 kgfm/L; VW a ar 3.0, ~47; V8 Pro Mod, ~38).
        /// </summary>
        public static float EngineTorqueCapacityKgfm(CarBuild build, out PartSlot weakest)
        {
            float liters = EngineAssembly.Of(build).displacementCc / 1000f;
            weakest = BottomEndSlots[0];
            float fromStock = float.MaxValue;
            for (int i = 0; i < BottomEndSlots.Length; i++)
            {
                PartSlot slot = BottomEndSlots[i];
                float value = PartTorqueCapacityKgfm(build.car, build.GetPart(slot), liters) * WornCapacity(build.GetCondition(slot));
                if (value < fromStock)
                {
                    fromStock = value;
                    weakest = slot;
                }
            }

            float atOneLiter = float.MaxValue;
            for (int i = 0; i < BottomEndSlots.Length; i++)
            {
                PartData part = build.GetPart(BottomEndSlots[i]);
                float value = part != null ? part.torqueFloorKgfmAtOneLiter : 0f;
                atOneLiter = Mathf.Min(atOneLiter, value * WornCapacity(build.GetCondition(BottomEndSlots[i])));
            }

            if (atOneLiter <= 0f) return fromStock;
            return Mathf.Max(fromStock, TopEngineTorqueKgfm(atOneLiter, liters));
        }

        /// <summary>
        /// Torque (kgfm) que uma peça do miolo aguenta neste motor: o múltiplo dela sobre a base. A base é o
        /// motor de fábrica para peça original, um motor típico do mesmo tamanho para peça de topo, e a média
        /// geométrica dos dois no meio (<see cref="PartData.factoryStrengthShare"/>).
        /// </summary>
        public static float PartTorqueCapacityKgfm(CarData car, PartData part, float liters)
        {
            float typical = PhysicsConstants.TypicalInternalsKgfmPerSizedLiter *
                            Mathf.Pow(Mathf.Max(0.1f, liters), PhysicsConstants.TopEngineTorqueSizeExponent);
            float share = part != null ? part.factoryStrengthShare : 1f;
            return (part != null ? part.torqueCapacityMult : 1f) * Blend(car.engine.stockInternalsTorqueLimitKgfm, typical, share);
        }

        /// <summary>Pressão segura (bar) que uma peça aguenta neste motor, com a mesma base da de torque.</summary>
        public static float PartSafeBoostBar(CarData car, PartData part)
        {
            float share = part != null ? part.factoryStrengthShare : 1f;
            return (part != null ? part.boostToleranceMult : 1f) *
                   Blend(car.engine.stockSafeBoostBar, PhysicsConstants.TypicalSafeBoostBar, share);
        }

        /// <summary>Média geométrica com peso: <paramref name="share"/> de fábrica, o resto do típico.</summary>
        private static float Blend(float factory, float typical, float share)
        {
            share = Mathf.Clamp01(share);
            if (share >= 1f || factory <= 0f) return factory;
            if (share <= 0f) return typical;
            return Mathf.Pow(factory, share) * Mathf.Pow(typical, 1f - share);
        }

        /// <summary>Torque que as peças do topo aguentam num motor desta cilindrada (kgfm).</summary>
        public static float TopEngineTorqueKgfm(float atOneLiter, float liters)
        {
            return atOneLiter * Mathf.Pow(Mathf.Max(0.1f, liters), PhysicsConstants.TopEngineTorqueSizeExponent);
        }

        /// <summary>
        /// Múltiplo do torque que o miolo original aguenta: o MENOR entre bielas, pistões, virabrequim e
        /// bloco, cada um já com o seu desgaste. É só o múltiplo das peças; o torque de verdade, que pesa a força
        /// de fábrica de cada peça, é <see cref="EngineTorqueCapacityKgfm"/>.
        /// </summary>
        public static float EngineTorqueCapacityMult(CarBuild build, out PartSlot weakest)
        {
            weakest = BottomEndSlots[0];
            float min = float.MaxValue;
            for (int i = 0; i < BottomEndSlots.Length; i++)
            {
                PartSlot slot = BottomEndSlots[i];
                PartData part = build.GetPart(slot);
                float value = (part != null ? part.torqueCapacityMult : 1f) * WornCapacity(build.GetCondition(slot));
                if (value < min)
                {
                    min = value;
                    weakest = slot;
                }
            }

            return min;
        }

        /// <summary>
        /// Pressão segura do motor (bar): a da peça mais fraca (<see cref="PartSafeBoostBar"/>). Com as quatro
        /// peças do topo (junta com o-ring, pistões Pro, bloco e cabeçote billet) o motor já não é o original,
        /// e aguenta pelo menos o piso delas, seja qual for o motor de fábrica: motor pequeno de pressão
        /// original baixa (Fusca, Chevette) não fica preso abaixo dos outros.
        /// </summary>
        public static float SafeBoostBar(CarBuild build, out PartSlot weakest)
        {
            weakest = BoostSlots[0];
            float fromStock = float.MaxValue;
            for (int i = 0; i < BoostSlots.Length; i++)
            {
                float value = PartSafeBoostBar(build.car, build.GetPart(BoostSlots[i]));
                if (value < fromStock)
                {
                    fromStock = value;
                    weakest = BoostSlots[i];
                }
            }

            float floor = float.MaxValue;
            for (int i = 0; i < BoostSlots.Length; i++)
            {
                PartData part = build.GetPart(BoostSlots[i]);
                floor = Mathf.Min(floor, part != null ? part.boostFloorBar : 0f);
            }

            return Mathf.Max(fromStock, floor);
        }

        /// <summary>Múltiplo da pressão segura do motor original: o MENOR entre junta, pistões, bloco e cabeçote.</summary>
        public static float BoostToleranceMult(CarBuild build, out PartSlot weakest)
        {
            weakest = BoostSlots[0];
            float min = float.MaxValue;
            for (int i = 0; i < BoostSlots.Length; i++)
            {
                PartData part = build.GetPart(BoostSlots[i]);
                float value = part != null ? part.boostToleranceMult : 1f;
                if (value < min)
                {
                    min = value;
                    weakest = BoostSlots[i];
                }
            }

            return min;
        }

        /// <summary>Múltiplo do torque que o câmbio original aguenta: o MENOR entre câmbio e diferencial/semieixos.</summary>
        public static float GearboxCapacityMult(CarBuild build, out PartSlot weakest)
        {
            PartSlot[] slots = DrivelineSlotsFor(build);
            weakest = slots[0];
            float min = float.MaxValue;
            for (int i = 0; i < slots.Length; i++)
            {
                PartSlot slot = slots[i];
                PartData part = build.GetPart(slot);
                float value = (part != null ? part.gearboxCapacityMult : 1f) * WornCapacity(build.GetCondition(slot));
                if (value < min)
                {
                    min = value;
                    weakest = slot;
                }
            }

            return min;
        }

        /// <summary>
        /// Combustível que o sistema entrega, em cv na gasolina neste motor (peças novas): o MENOR entre bicos e
        /// bomba. Peça original = potência nominal × margem de fábrica.
        /// </summary>
        public static float FuelFlowCapacityCv(CarBuild build)
        {
            return Mathf.Min(InjectorFlowCv(build), FuelPumpCapacityCv(build));
        }

        /// <summary>
        /// Vazão dos bicos em cv na gasolina neste motor. O bico é medido no aspirado (consumo 0,5); com turbo o
        /// motor gasta 0,6 por cv e o mesmo bico alimenta 1/1,2 disso (manual da FuelTech).
        /// </summary>
        public static float InjectorFlowCv(CarBuild build)
        {
            // Carro carburado sem conversão: quem dá o combustível é o carburador (o de fábrica = o original).
            PartData carburetor = InductionRules.ActiveCarburetor(build.car, build.GetPart(PartSlot.Admissao));
            if (carburetor != null && carburetor.fuelPumpCapacityCv > 0f) return carburetor.fuelPumpCapacityCv;
            PartData injectors = carburetor != null ? null : build.GetPart(PartSlot.Bicos);
            float flow = injectors != null ? injectors.InjectorFlowCv(build.car.engine) : 0f;
            return flow > 0f ? flow * FuelConsumptionFactor(build) : StockFuelFlowCv(build);
        }

        /// <summary>Potência (cv na gasolina, neste motor) que a bomba alimenta, com o mesmo consumo dos bicos.</summary>
        public static float FuelPumpCapacityCv(CarBuild build)
        {
            PartData pump = build.GetPart(PartSlot.Bomba);
            return pump != null && pump.fuelPumpCapacityCv > 0f
                ? pump.fuelPumpCapacityCv * FuelConsumptionFactor(build)
                : StockFuelFlowCv(build);
        }

        /// <summary>
        /// cv que a mesma vazão alimenta neste motor em relação ao aspirado: 1 sem turbo; 0,5 ÷ 0,6 com turbo.
        /// </summary>
        public static float FuelConsumptionFactor(CarBuild build)
        {
            return build.HasTurbo ? PhysicsConstants.NaBsfc / PhysicsConstants.TurboBsfc : 1f;
        }

        /// <summary>
        /// Bico e bomba originais: a potência nominal × a margem de fábrica. Motor aspirado que ganhou turbo gasta mais
        /// por cv e a mesma vazão rende menos; no turbo de fábrica eles já vêm do tamanho do turbo.
        /// </summary>
        private static float StockFuelFlowCv(CarBuild build)
        {
            float stock = build.car.engine.nominalPowerCv * PhysicsConstants.StockFuelFlowMargin;
            return build.car.engine.factoryTurbo ? stock : stock * FuelConsumptionFactor(build);
        }

        /// <summary>
        /// Vazão de combustível por cv em relação à gasolina (manual da FuelTech): etanol 1,4×, metanol 2,1×. O
        /// nitrometano, que queima com pouco ar, ~4,5×.
        /// </summary>
        public static float FuelFlowFactor(FuelType fuel)
        {
            switch (fuel)
            {
                case FuelType.Etanol: return PhysicsConstants.EthanolFlowFactor;
                case FuelType.Metanol: return PhysicsConstants.MethanolFlowFactor;
                case FuelType.Nitrometano: return PhysicsConstants.NitromethaneFlowFactor;
                default: return 1f;
            }
        }

        // =====================================================================
        //  WASTEGATE
        // =====================================================================

        /// <summary>
        /// Vazão de turbina (cv, por turbina) que a válvula de alívio desvia por inteiro. A interna existe só em
        /// turbina abaixo de 60 mm (<see cref="PhysicsConstants.InternalWastegateMaxTurboCv"/>) e alivia
        /// <see cref="PhysicsConstants.InternalWastegateFlowShare"/> da vazão dela; a turbina de fábrica vem casada com
        /// a válvula. A externa alivia a vazão da peça. 0 = turbina sem válvula nenhuma.
        /// </summary>
        public static float WastegateValveCv(CarBuild build)
        {
            PartData turbo = build.GetPart(PartSlot.Turbina);
            if (turbo == null) return 0f;
            float perTurbo = TurboFlowPerTurbineCv(turbo);
            if (turbo.isFactoryMatchedTurbo) return float.MaxValue;
            PartData wastegate = build.GetPart(PartSlot.Wastegate);
            if (wastegate != null && wastegate.wastegateValveCv > 0f) return wastegate.wastegateValveCv;
            return HasInternalWastegate(turbo) ? perTurbo * PhysicsConstants.InternalWastegateFlowShare : 0f;
        }

        /// <summary>Turbina abaixo de 60 mm (vazão por turbina abaixo de 900 cv): tem a válvula interna na carcaça.</summary>
        public static bool HasInternalWastegate(PartData turbo)
        {
            if (turbo == null) return false;
            return turbo.isFactoryMatchedTurbo || TurboFlowPerTurbineCv(turbo) < PhysicsConstants.InternalWastegateMaxTurboCv;
        }

        private static float TurboFlowPerTurbineCv(PartData turbo)
        {
            return turbo.turboFlowCapacityCv / Mathf.Max(1, turbo.turboCount);
        }

        /// <summary>
        /// Pressão (bar) que a turbina faz com a válvula toda aberta ("boost creep"): a fração da vazão da turbina
        /// que a válvula não alivia × a pressão máxima da turbina. Turbina grande sem wastegate externa vai sozinha à
        /// pressão máxima; válvula de 38 mm numa turbina de 1100 cv não segura pressão baixa.
        /// </summary>
        public static float WastegateCreepBar(CarBuild build)
        {
            PartData turbo = build.GetPart(PartSlot.Turbina);
            if (turbo == null || turbo.isFactoryMatchedTurbo) return 0f;
            float perTurbo = TurboFlowPerTurbineCv(turbo);
            if (perTurbo <= 0f) return 0f;
            float unrelieved = Mathf.Clamp01(1f - WastegateValveCv(build) / perTurbo);
            return unrelieved * turbo.turboMaxBoostBar;
        }

        /// <summary>
        /// Pressão em regime da turbina com a válvula toda aberta, neste giro (0 se ela segura qualquer pressão). Só
        /// aparece com a turbina cheia: abaixo disso a válvula fica fechada de qualquer jeito. Sobe com o escape que
        /// passa da vazão de pressão cheia até <see cref="PhysicsConstants.WastegateCreepFullFlowMult"/> × ela.
        /// </summary>
        public static float CreepBoostBar(VehicleSpec s, float rpm, float throttle, float flowBonus = 1f)
        {
            if (!s.hasTurbo || s.wastegateCreepBar <= 0f) return 0f;
            float flow = s.displacementL * rpm * s.airflowMult * flowBonus;
            float x = Mathf.InverseLerp(s.spoolFullFlow, s.spoolFullFlow * PhysicsConstants.WastegateCreepFullFlowMult, flow);
            return s.wastegateCreepBar * Smooth01(x) * Mathf.Clamp01(throttle);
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
        ///       × ar no cilindro (<see cref="BoostAirFactor"/>): razão de pressão ÷ √(aquecimento do ar
        ///         comprimido) × contrapressão de escape
        ///       × √(293 K / T_ar)
        ///       limitado pela vazão do compressor   (turbina pequena "afoga" motor grande)
        ///       limitado pela vazão dos bicos        (mistura pobre: perde torque e detona)
        ///       × combustível × ponto × saúde do motor × acelerador
        ///       − atrito a mais por girar acima do motor de fábrica (<see cref="ExtraFrictionKgfm"/>)
        /// </summary>
        /// <param name="leanSeverity">0 = mistura correta; 1 = sem combustível nenhum.</param>
        /// <param name="extraTimingDeg">Graus somados ao ponto (ponto por tempo depois da largada).</param>
        public static float EngineTorqueKgfm(VehicleSpec s, float rpm, float boostBar, float throttle, out float leanSeverity,
            float extraTimingDeg = 0f)
        {
            leanSeverity = 0f;
            float torque = NaturalTorqueKgfm(s, rpm);

            torque *= BoostAirFactor(s, boostBar) * s.intakeTempFactor;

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

            // Pressão acima do mapa (a válvula não segurou): a injeção mede o combustível pela pressão do mapa, o ar a
            // mais entra sem combustível. Não rende nada e a mistura empobrece (detona).
            if (s.hasTurbo && boostBar > s.targetBoostBar + 0.01f)
            {
                float mapped = BoostAirFactor(s, s.targetBoostBar) / BoostAirFactor(s, boostBar);
                if (mapped < 1f)
                {
                    torque *= mapped;
                    leanSeverity = Mathf.Max(leanSeverity, 1f - mapped);
                }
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

            torque *= s.fuelPowerMult * timingMult * s.engineHealthMult * s.engineOutputMult;
            // Faísca fraca para a pressão no cilindro: o motor falha.
            if (s.hasTurbo) torque *= MisfireMult(s, Mathf.Max(0f, boostBar));

            float t = Mathf.Clamp01(throttle);
            float engineBrake = PhysicsConstants.EngineBrakeFraction * s.peakTorqueKgfmNa *
                                (rpm / Mathf.Max(s.revLimitRpm, 1f)) * (1f - t);
            return torque * t - engineBrake - ExtraFrictionKgfm(s, rpm);
        }

        /// <summary>
        /// Atrito a mais (kgfm) por o pistão andar mais rápido que no motor de fábrica no mesmo ponto da curva:
        /// comando e coletor que levam a potência para giro mais alto, ou virabrequim de curso maior. Pressão
        /// média de atrito de Chen-Flynn (linear e quadrática na velocidade média do pistão), só a diferença.
        /// </summary>
        public static float ExtraFrictionKgfm(VehicleSpec s, float rpm)
        {
            if (s.strokeM <= 0f || s.stockStrokeM <= 0f) return 0f;
            float speed = 2f * s.strokeM * rpm / 60f;
            float stockSpeed = 2f * s.stockStrokeM * rpm / Mathf.Max(1f, s.bandStretch) / 60f;
            if (speed <= stockSpeed) return 0f;
            float bar = PhysicsConstants.FrictionBarPerMs * (speed - stockSpeed) +
                        PhysicsConstants.FrictionBarPerMs2 * (speed * speed - stockSpeed * stockSpeed);
            return bar * s.displacementL * PhysicsConstants.KgfmPerLiterPerBmepBar;
        }

        /// <summary>Índice de detonação em graus (&gt; 0 = detonando) para uma pressão e mistura.</summary>
        public static float KnockIndexDeg(VehicleSpec s, float boostBar, float leanSeverity)
        {
            return s.knockBaseDeg +
                   (s.hasTurbo ? boostBar * PhysicsConstants.KnockDegPerBar * s.knockPerBarMult : 0f) +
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
            // A válvula pequena não segura o mapa: acima dele vale a pressão que a turbina faz com ela aberta.
            return Mathf.Max(s.targetBoostBar * Smooth01(x) * Mathf.Clamp01(throttle), CreepBoostBar(s, rpm, throttle, flowBonus));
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
            // A injeção só baixa a pressão abrindo a válvula: abaixo do que a turbina faz com ela toda aberta não desce.
            float target = Mathf.Max(Mathf.Min(SteadyBoostBar(s, rpm, throttle, flowBonus), capBar),
                CreepBoostBar(s, rpm, throttle, flowBonus));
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
            ComputeDynoNitro(s, result);
            return result;
        }

        /// <summary>
        /// Segunda passada com o nitro aberto na dose do acerto, com a mesma conta da corrida: a partir do giro
        /// mínimo do kit, o nitro ajuda a turbina a encher, soma o torque dele (o kit seco limitado pelos bicos)
        /// e a faísca precisa acender a carga a mais. Abaixo do giro mínimo fica igual à curva sem nitro.
        /// </summary>
        private static void ComputeDynoNitro(VehicleSpec s, DynoResult result)
        {
            if (s.nitroCv <= 0f) return;
            int count = result.rpm.Length;
            result.nitroShotCv = s.nitroCv;
            result.nitroMinRpm = s.nitroMinRpm;
            result.nitroTorqueKgfm = new float[count];
            result.nitroPowerCv = new float[count];
            result.nitroWheelPowerCv = new float[count];
            result.nitroBoostBar = new float[count];
            result.nitroLean = new float[count];

            float flowBonus = 1f + PhysicsConstants.NitroSpoolBonus * s.nitroCv / Mathf.Max(1f, s.naReferencePowerCv);
            for (int i = 0; i < count; i++)
            {
                float rpm = result.rpm[i];
                float torque = result.torqueKgfm[i];
                float boost = result.boostBar[i];
                float lean = 0f;
                if (rpm >= s.nitroMinRpm)
                {
                    boost = SteadyBoostBar(s, rpm, 1f, flowBonus);
                    torque = EngineTorqueKgfm(s, rpm, boost, 1f, out lean);
                    torque = ApplyNitro(s, rpm, boost, torque, s.nitroCv, ref lean);
                }

                float power = PowerCv(torque, rpm);
                result.nitroTorqueKgfm[i] = torque;
                result.nitroPowerCv[i] = power;
                result.nitroWheelPowerCv[i] = power * s.drivetrainEfficiency;
                result.nitroBoostBar[i] = boost;
                result.nitroLean[i] = lean;

                if (power > result.peakNitroPowerCv)
                {
                    result.peakNitroPowerCv = power;
                    result.peakNitroPowerRpm = rpm;
                }

                if (torque > result.peakNitroTorqueKgfm)
                {
                    result.peakNitroTorqueKgfm = torque;
                    result.peakNitroTorqueRpm = rpm;
                }
            }

            result.peakNitroWheelPowerCv = result.peakNitroPowerCv * s.drivetrainEfficiency;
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
