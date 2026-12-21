using RachaBrasil.Data;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Physics
{
    /// <summary>
    /// As peças acrescentadas depois da divisão por componente: peso e lastro, volante, polias, óleo,
    /// ignição, nitro, câmbio automático com conversor de torque e a torção do monobloco (gaiola).
    /// </summary>
    public static partial class CarPhysicsCalculator
    {
        // =====================================================================
        //  PESO: alívio, gaiola, lastro, bateria e o que cada peça põe ou tira
        // =====================================================================

        /// <summary>
        /// Massa (com piloto), divisão de peso e altura do centro de gravidade com as peças montadas. O lastro
        /// vai sobre o eixo de tração; a bateria realocada sai da frente (na tração dianteira ela já está lá).
        /// </summary>
        private static void ResolveWeight(VehicleSpec s, CarBuild build, ChassisSpec chassis)
        {
            float curb = chassis.curbWeightKg;
            float mass = curb + PhysicsConstants.DriverMassKg;
            float front = mass * chassis.frontWeightFraction;
            float cg = chassis.cgHeightM;
            float driveShare = DriveAxleFrontShare(chassis.drivetrain);

            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                PartData part = build.GetPart((PartSlot)i);
                if (part == null) continue;
                float kg = part.weightDeltaKg + part.curbWeightDeltaFraction * curb;
                float share = part.weightOverDriveAxle ? driveShare
                    : part.weightAtEngine ? EngineFrontShare(chassis)
                    : Mathf.Clamp01(part.weightFrontShare);
                mass += kg;
                front += kg * share;
                if (part.weightMovedToDriveAxleKg > 0f && chassis.drivetrain != DrivetrainType.FWD)
                    front -= part.weightMovedToDriveAxleKg * (1f - driveShare);
                cg += part.cgHeightDeltaMm * 0.001f;
            }

            s.massKg = Mathf.Max(300f, mass);
            s.frontWeightFraction = Mathf.Clamp(front / s.massKg, 0.25f, 0.80f);
            s.cgHeightM = Mathf.Max(0.25f, cg);
            s.cageLevel = build.CageLevel;
        }

        /// <summary>
        /// Que parte do peso do cofre do motor fica no eixo dianteiro. Carro de motor traseiro (Fusca, Brasília)
        /// tem a frente leve (menos de 45% do peso): o motor está atrás do eixo traseiro.
        /// </summary>
        public static float EngineFrontShare(ChassisSpec chassis)
        {
            return chassis.frontWeightFraction < 0.45f ? 0.1f : 0.85f;
        }

        /// <summary>Quanto do peso posto "sobre o eixo de tração" fica na frente.</summary>
        public static float DriveAxleFrontShare(DrivetrainType drivetrain)
        {
            switch (drivetrain)
            {
                case DrivetrainType.FWD: return 1f;
                case DrivetrainType.RWD: return 0f;
                default: return 0.3f;
            }
        }

        // =====================================================================
        //  ÓLEO E ACESSÓRIOS
        // =====================================================================

        /// <summary>
        /// Polias (acessórios roubam menos), cárter (quanto de aceleração o óleo aguenta sem sair do pescador)
        /// e bomba de óleo. A bomba externa com estágios de retorno faz vácuo no cárter: os anéis selam melhor,
        /// o motor rende e gasta menos (o dobro no cárter seco). Cárter seco sem estágio de retorno não
        /// funciona: o óleo não volta para o tanque.
        /// </summary>
        private static void ResolveOilAndAccessories(VehicleSpec s, CarBuild build)
        {
            PartData pulleys = build.GetPart(PartSlot.Polias);
            s.engineOutputMult = pulleys != null && pulleys.accessoryPowerMult > 0f ? pulleys.accessoryPowerMult : 1f;

            PartData sump = build.GetPart(PartSlot.Carter);
            bool dry = sump != null && sump.drySump;
            int scavenge = ScavengeStages(build);
            s.oilControlG = sump != null && sump.oilControlG > 0f ? sump.oilControlG : 1.1f;
            s.drySumpNoScavenge = dry && scavenge == 0;
            if (s.drySumpNoScavenge) s.oilControlG = PhysicsConstants.DrySumpNoScavengeG;
            s.oilPumpMaxRpm = TuningRules.OilPumpMaxRpm(build);

            int effective = Mathf.Min(scavenge, 4);
            s.engineOutputMult *= 1f + (dry ? PhysicsConstants.OilVacuumPowerPerStageDry : PhysicsConstants.OilVacuumPowerPerStageWet) *
                                  effective;
            s.bottomEndWearMult = 1f - PhysicsConstants.OilVacuumWearPerStage * effective;
        }

        /// <summary>Estágios de retorno da bomba de óleo externa (os estágios menos o de pressão).</summary>
        public static int ScavengeStages(CarBuild build)
        {
            return Mathf.Max(0, OilPumpStages(build) - 1);
        }

        /// <summary>
        /// Estágios da bomba de óleo (0 = a interna original). A bomba vem na peça de lubrificação; o lugar
        /// antigo da bomba de óleo ainda conta, para carro montado antes de os dois virarem um componente.
        /// </summary>
        public static int OilPumpStages(CarBuild build)
        {
            PartData sump = build.GetPart(PartSlot.Carter);
            PartData pump = build.GetPart(PartSlot.BombaOleo);
            return Mathf.Max(sump != null ? sump.oilPumpStages : 0, pump != null ? pump.oilPumpStages : 0);
        }

        /// <summary>
        /// Risco por segundo de faltar óleo na bronzina: λ = k × (aceleração / o que o cárter segura − 1)².
        /// </summary>
        public static float OilStarvationHazard(VehicleSpec s, float accelG)
        {
            float over = accelG / Mathf.Max(0.1f, s.oilControlG) - 1f;
            return over > 0f ? PhysicsConstants.OilStarvationK * over * over : 0f;
        }

        // =====================================================================
        //  IGNIÇÃO E NITRO
        // =====================================================================

        private static void ResolveIgnitionAndNitro(VehicleSpec s, CarBuild build, TuneLimits limits)
        {
            EngineSpec engine = build.car.engine;
            PartData ignition = build.GetPart(PartSlot.Ignicao);
            s.ignitionMaxLoadBar = Mathf.Max(StockIgnitionLoadBar(engine), ignition != null ? ignition.ignitionMaxLoadBar : 0f);
            if (ignition != null) s.knockBaseDeg -= ignition.ignitionKnockReliefDeg;

            s.naReferencePowerCv = Mathf.Max(30f, PowerCv(NaturalTorqueKgfm(s, s.peakPowerRpm), s.peakPowerRpm));

            PartData nitro = build.GetPart(PartSlot.Nitro);
            s.nitroCv = 0f;
            if (nitro == null || nitro.nitroShotCv <= 0f) return;
            TuneSetup tune = build.tune;
            s.nitroCv = nitro.nitroShotCv * Mathf.Clamp(tune.nitroShotPct, TuningRules.NitroShotMinPct, TuningRules.NitroShotMaxPct) / 100f;
            s.nitroWet = nitro.nitroWet;
            s.nitroMinRpm = nitro.nitroMinRpm;
            s.nitroDelaySec = Mathf.Clamp(tune.nitroDelaySec, 0f, TuningRules.NitroDelayMaxSec);
            s.nitroKnockDegPerCv = PhysicsConstants.NitroKnockDegPerCvPerLiter / Mathf.Max(0.5f, s.displacementL) *
                                   (limits.canEditTiming ? PhysicsConstants.NitroProgrammableKnockMult : 1f);
        }

        /// <summary>Carga no cilindro (bar) que a ignição original acende.</summary>
        public static float StockIgnitionLoadBar(EngineSpec engine)
        {
            return engine.factoryTurbo
                ? engine.factoryBoostBar + PhysicsConstants.StockIgnitionHeadroomBar
                : PhysicsConstants.StockIgnitionLoadBar;
        }

        /// <summary>
        /// Fração do torque que sobra com a faísca fraca: a carga no cilindro (pressão do turbo mais o nitro em
        /// "bar equivalentes") acima do que a ignição acende faz o motor falhar.
        /// </summary>
        public static float MisfireMult(VehicleSpec s, float loadBar)
        {
            float over = loadBar - s.ignitionMaxLoadBar;
            if (over <= 0f) return 1f;
            return 1f - Mathf.Min(PhysicsConstants.MisfireMaxLoss, PhysicsConstants.MisfireLossPerBar * over);
        }

        /// <summary>Nitro em "bar equivalentes" de carga no cilindro (o nitro dobra a potência como 1 bar).</summary>
        public static float NitroLoadBar(VehicleSpec s, float nitroCv)
        {
            return nitroCv / Mathf.Max(1f, s.naReferencePowerCv);
        }

        /// <summary>
        /// Pressão no cilindro (bar): a da turbina mais o nitro aberto em "bar equivalentes". É ela que se
        /// compara com a pressão segura do miolo (<see cref="VehicleSpec.safeBoostBar"/>).
        /// </summary>
        public static float CylinderLoadBar(VehicleSpec s, float boostBar, float nitroCv)
        {
            return (s.hasTurbo ? Mathf.Max(0f, boostBar) : 0f) + NitroLoadBar(s, Mathf.Max(0f, nitroCv));
        }

        /// <summary>Pressão no cilindro do acerto (bar): pressão-alvo da turbina mais a dose do nitro.</summary>
        public static float TargetLoadBar(VehicleSpec s)
        {
            return CylinderLoadBar(s, s.targetBoostBar, s.nitroCv);
        }

        /// <summary>
        /// Nitro aberto agora (cv): depois do atraso do acerto, acima do giro mínimo do kit e com o pé no fundo.
        /// Fecha nas trocas sem engate rápido (o pé sai).
        /// </summary>
        public static float NitroCvNow(VehicleSpec s, RunState st, float rpm, float throttle, bool shifting)
        {
            if (s.nitroCv <= 0f || !st.launched || st.broken || st.finished) return 0f;
            if (st.time < s.nitroDelaySec || rpm < s.nitroMinRpm || throttle < 0.9f) return 0f;
            if (shifting && !s.powerShift) return 0f;
            return s.nitroCv;
        }

        /// <summary>
        /// Torque a mais do nitro (kgfm) e a mistura: no kit seco o combustível a mais vem dos bicos, que podem
        /// não dar conta (mistura pobre). A faísca também precisa acender a carga a mais.
        /// </summary>
        private static float ApplyNitro(VehicleSpec s, float rpm, float boostBar, float torque, float nitroCv, ref float lean)
        {
            if (nitroCv <= 0f || rpm < 100f) return torque;
            float nitroTorque = TorqueKgfm(nitroCv, rpm) * s.engineHealthMult;
            if (!s.nitroWet)
            {
                float engineCv = Mathf.Max(0f, PowerCv(torque, rpm));
                float demand = (engineCv + nitroCv) * s.fuelFlowFactor;
                if (demand > s.fuelFlowCapCv)
                {
                    float delivered = Mathf.Clamp01(s.fuelFlowCapCv / demand);
                    nitroTorque *= delivered;
                    lean = Mathf.Max(lean, 1f - delivered);
                }
            }

            float baseLoad = s.hasTurbo ? Mathf.Max(0f, boostBar) : 0f;
            float before = MisfireMult(s, baseLoad);
            float after = MisfireMult(s, baseLoad + NitroLoadBar(s, nitroCv));
            return (torque + nitroTorque) * after / Mathf.Max(0.01f, before);
        }

        // =====================================================================
        //  ÁGUA-METANOL
        // =====================================================================

        public static float WaterMethFuelScale(FuelType fuel)
        {
            switch (fuel)
            {
                case FuelType.Etanol: return PhysicsConstants.WaterMethEthanolScale;
                case FuelType.Metanol: return PhysicsConstants.WaterMethMethanolScale;
                case FuelType.Nitrometano: return PhysicsConstants.WaterMethNitromethaneScale;
                default: return 1f;
            }
        }

        // =====================================================================
        //  GAIOLA: torção do monobloco
        // =====================================================================

        /// <summary>
        /// Monobloco sem gaiola torce com muita potência por peso e o pneu perde tração (até 8%). A gaiola
        /// endurece o carro e devolve a tração.
        /// </summary>
        private static void ResolveChassisFlex(VehicleSpec s, CarBuild build)
        {
            PartData cage = build.GetPart(PartSlot.Gaiola);
            float stiffness = cage != null ? Mathf.Clamp01(cage.chassisStiffness) : 0f;
            float cvPerTon = (s.dynoPeakPowerCv + s.nitroCv) / Mathf.Max(0.3f, s.massKg / 1000f);
            float load = Mathf.InverseLerp(PhysicsConstants.ChassisFlexStartCvPerTon, PhysicsConstants.ChassisFlexFullCvPerTon, cvPerTon);
            s.chassisFlexLoss = PhysicsConstants.ChassisFlexMaxLoss * load * (1f - stiffness);
            s.muPeak *= 1f - s.chassisFlexLoss;
        }

        // =====================================================================
        //  CONVERSOR DE TORQUE (câmbio automático)
        // =====================================================================

        /// <summary>
        /// Fator de capacidade do conversor: no giro de estol, carro parado, a bomba pede todo o torque do
        /// motor (com a turbina no que ela enche ali). Torque da bomba = (giro / K)².
        /// </summary>
        private static float ConverterK(VehicleSpec s, float stallRpm)
        {
            float lean;
            float torque = EngineTorqueKgfm(s, stallRpm, SteadyBoostBar(s, stallRpm, 1f), 1f, out lean);
            return stallRpm / Mathf.Sqrt(Mathf.Max(1f, torque));
        }

        /// <summary>
        /// Torque que a bomba do conversor puxa do motor (kgfm). Até o ponto de acoplamento ela pede (giro/K)²;
        /// daí até a turbina alcançar a bomba o torque cai a zero (e fica negativo se a roda empurrar o motor).
        /// </summary>
        public static float ConverterPumpTorqueKgfm(VehicleSpec s, float engineRpm, float turbineRpm)
        {
            if (engineRpm <= 1f || s.converterK <= 0f) return 0f;
            float ratio = engineRpm / s.converterK;
            float capacity = ratio * ratio;
            float sr = turbineRpm / engineRpm;
            float coupling = PhysicsConstants.ConverterCouplingSr;
            float f = sr <= coupling ? 1f : Mathf.Clamp((1f - sr) / (1f - coupling), -1f, 1f);
            return capacity * f;
        }

        /// <summary>Multiplicação de torque do conversor: a de estol com a turbina parada, 1 no acoplamento.</summary>
        public static float ConverterTorqueRatio(VehicleSpec s, float engineRpm, float turbineRpm)
        {
            if (engineRpm <= 1f) return s.converterStallRatio;
            float sr = Mathf.Max(0f, turbineRpm / engineRpm);
            float coupling = PhysicsConstants.ConverterCouplingSr;
            return sr >= coupling ? 1f : Mathf.Lerp(s.converterStallRatio, 1f, sr / coupling);
        }

        /// <summary>Torque na saída do conversor (entrada do câmbio), em kgfm.</summary>
        public static float ConverterTurbineTorqueKgfm(VehicleSpec s, float engineRpm, float turbineRpm)
        {
            return ConverterPumpTorqueKgfm(s, engineRpm, turbineRpm) * ConverterTorqueRatio(s, engineRpm, turbineRpm);
        }

        /// <summary>Giro de estol real (rpm) para uma pressão: onde o torque do motor iguala o que a bomba pede.</summary>
        public static float ConverterStallRpmAt(VehicleSpec s, float boostBar)
        {
            if (s.converterK <= 0f) return s.revLimitRpm;
            float lo = s.idleRpm, hi = s.revLimitRpm;
            for (int i = 0; i < 20; i++)
            {
                float mid = 0.5f * (lo + hi);
                float lean;
                float engine = EngineTorqueKgfm(s, mid, boostBar, 1f, out lean);
                if (engine > ConverterPumpTorqueKgfm(s, mid, 0f)) lo = mid;
                else hi = mid;
            }

            return 0.5f * (lo + hi);
        }
    }
}
