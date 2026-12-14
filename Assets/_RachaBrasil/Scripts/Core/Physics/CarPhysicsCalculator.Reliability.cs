using RachaBrasil.Data;
using UnityEngine;

namespace RachaBrasil.Physics
{
    /// <summary>Quebra (DNF) e desgaste das peças.</summary>
    public static partial class CarPhysicsCalculator
    {
        // =====================================================================
        //  RISCO INSTANTÂNEO (chamado a cada passo da puxada)
        // =====================================================================

        /// <summary>
        /// Acumula o risco de quebra λ·dt do passo e a telemetria usada no desgaste.
        ///
        /// MOTOR (soma de 5 causas, × fator de peça gasta):
        ///   biela      λ = 3,5   × max(0, torque/capacidade_do_miolo − 0,85)^2,62
        ///   válvula    λ = 1,5   × max(0, rpm/giro_seguro − 1)²
        ///   detonação  λ = 0,006 × max(0, índice_de_detonação)² × acelerador
        ///   junta      λ = 0,30  × max(0, pressão/pressão_segura − 1)²
        ///   combustível λ = risco inerente (nitrometano) × acelerador
        /// CÂMBIO:
        ///   λ = 2,0 × max(0, torque×tranco/capacidade − 0,90)^2,6
        ///
        /// (constantes em <see cref="PhysicsConstants"/>; probabilidade na puxada = 1 − e^(−∫λ dt))
        ///
        /// Referência do balanceamento (Golzera AP turbo, miolo original, etanol, 201 m):
        /// 1,0 bar ≈ 0% de quebra, 1,4 bar ≈ 3%, 1,8 bar ≈ 35%, 2,2 bar ≈ 74%. Com miolo forjado ≈ 0%.
        /// </summary>
        private static void AccumulateStress(VehicleSpec s, RunState st, float rpm, float torque, float lean,
            float mu, bool spinning, float throttle, float dt)
        {
            float loadTorque = Mathf.Max(torque, 0f);

            // ---- motor
            float engineStress = loadTorque / s.engineTorqueCapacityKgfm;
            float torqueHazard = PhysicsConstants.EngineOverloadK * Mathf.Pow(
                Mathf.Max(0f, engineStress - PhysicsConstants.EngineOverloadStart), PhysicsConstants.EngineOverloadExp);

            float overRev = rpm / s.safeRpm - 1f;
            float rpmHazard = overRev > 0f ? PhysicsConstants.OverRevK * overRev * overRev : 0f;

            float knock = KnockIndexDeg(s, st.boostBar, lean);
            float knockHazard = knock > 0f ? PhysicsConstants.KnockK * knock * knock * throttle : 0f;

            float overBoost = s.hasTurbo ? st.boostBar / s.safeBoostBar - 1f : 0f;
            float boostHazard = overBoost > 0f ? PhysicsConstants.OverBoostK * overBoost * overBoost : 0f;

            float fuelHazard = s.fuelBaseHazard * throttle;

            float wornMult = s.engineHazardMult;
            torqueHazard *= wornMult;
            rpmHazard *= wornMult;
            knockHazard *= wornMult;
            boostHazard *= wornMult;
            fuelHazard *= wornMult;

            st.hazardTorque += torqueHazard * dt;
            st.hazardRpm += rpmHazard * dt;
            st.hazardKnock += knockHazard * dt;
            st.hazardBoost += boostHazard * dt;
            st.hazardFuel += fuelHazard * dt;
            st.engineHazard = st.hazardTorque + st.hazardRpm + st.hazardKnock + st.hazardBoost + st.hazardFuel;

            // ---- câmbio (pneu grudando na largada dá tranco; patinando alivia)
            float shock = 1f;
            if (st.time < PhysicsConstants.LaunchShockDurationSec && !spinning)
                shock += PhysicsConstants.LaunchShockMax * Mathf.Clamp01(mu - 0.9f);
            float gearboxStress = loadTorque * shock / s.gearboxTorqueCapacityKgfm;
            float gearboxHazard = PhysicsConstants.GearboxOverloadK * Mathf.Pow(
                Mathf.Max(0f, gearboxStress - PhysicsConstants.GearboxOverloadStart),
                PhysicsConstants.GearboxOverloadExp) * s.gearboxHazardMult;
            st.gearboxHazard += gearboxHazard * dt;

            // ---- telemetria
            if (engineStress > st.peakEngineStress) st.peakEngineStress = engineStress;
            if (gearboxStress > st.peakGearboxStress) st.peakGearboxStress = gearboxStress;
            if (loadTorque > st.peakTorqueKgfm) st.peakTorqueKgfm = loadTorque;
            float power = PowerCv(loadTorque, rpm);
            if (power > st.peakPowerCv) st.peakPowerCv = power;
            if (rpm > st.maxRpm) st.maxRpm = rpm;
            if (st.boostBar > st.maxBoostBar) st.maxBoostBar = st.boostBar;
            if (st.onLimiter) st.limiterTime += dt;
            if (knock > 0f && throttle > 0.5f) st.knockTime += dt;
            if (lean > 0.02f && throttle > 0.5f) st.leanTime += dt;
            if (st.frontLifting) st.frontLiftTime += dt;
            if (throttle > 0.95f) st.fullThrottleTime += dt;
            if (rpm >= s.dynoPeakPowerRpm * 0.80f) st.powerBandTime += dt;
            if (st.wheelSpinning) st.spinTime += dt;
            if (st.gear <= 3)
            {
                st.lowGearTime += dt;
                if (st.wheelSpinning) st.spinTimeLowGears += dt;
            }

            // ---- quebra
            if (!st.allowFailures) return;
            if (st.engineHazard >= st.engineFailThreshold)
            {
                FailureType cause = FailureType.BielaQuebrada;
                float worst = torqueHazard;
                if (rpmHazard > worst) { worst = rpmHazard; cause = FailureType.ValvulaFlutuou; }
                if (knockHazard > worst) { worst = knockHazard; cause = FailureType.PistaoFurado; }
                if (boostHazard > worst) { worst = boostHazard; cause = FailureType.JuntaQueimada; }
                if (fuelHazard > worst) { cause = FailureType.MotorExplodiu; }
                Break(st, cause);
            }
            else if (st.gearboxHazard >= st.gearboxFailThreshold)
            {
                Break(st, FailureType.CambioQuebrado);
            }
        }

        private static void Break(RunState st, FailureType cause)
        {
            st.broken = true;
            st.failure = cause;
            st.failureDistanceM = st.distanceM;
        }

        // =====================================================================
        //  PROBABILIDADE DE QUEBRA (oficina / pré-corrida)
        // =====================================================================

        /// <summary>
        /// Probabilidade de quebrar em uma puxada, por causa. Roda a puxada com o piloto informado,
        /// sem sortear quebra, e converte o risco acumulado: P = 1 − exp(−∫λ dt).
        /// </summary>
        public static BreakdownReport EstimateBreakdown(VehicleSpec s, RaceDistance distance, DriverProfile driver = null)
        {
            RunResult run = SimulateRun(s, distance, driver, RunOptions.Prediction());
            return EstimateBreakdown(run.state);
        }

        /// <summary>Converte o risco acumulado de uma puxada já simulada em probabilidades.</summary>
        public static BreakdownReport EstimateBreakdown(RunState st)
        {
            var report = new BreakdownReport
            {
                engineRisk = HazardToProbability(st.engineHazard),
                gearboxRisk = HazardToProbability(st.gearboxHazard),
                torqueRisk = HazardToProbability(st.hazardTorque),
                overRevRisk = HazardToProbability(st.hazardRpm),
                knockRisk = HazardToProbability(st.hazardKnock),
                overBoostRisk = HazardToProbability(st.hazardBoost),
                fuelRisk = HazardToProbability(st.hazardFuel),
                peakEngineStress = st.peakEngineStress,
                peakGearboxStress = st.peakGearboxStress
            };
            report.totalRisk = 1f - (1f - report.engineRisk) * (1f - report.gearboxRisk);

            report.mostLikelyFailure = FailureType.None;
            float worst = 0.0005f;
            if (st.hazardTorque > worst) { worst = st.hazardTorque; report.mostLikelyFailure = FailureType.BielaQuebrada; }
            if (st.hazardRpm > worst) { worst = st.hazardRpm; report.mostLikelyFailure = FailureType.ValvulaFlutuou; }
            if (st.hazardKnock > worst) { worst = st.hazardKnock; report.mostLikelyFailure = FailureType.PistaoFurado; }
            if (st.hazardBoost > worst) { worst = st.hazardBoost; report.mostLikelyFailure = FailureType.JuntaQueimada; }
            if (st.hazardFuel > worst) { worst = st.hazardFuel; report.mostLikelyFailure = FailureType.MotorExplodiu; }
            if (st.gearboxHazard > worst) { report.mostLikelyFailure = FailureType.CambioQuebrado; }
            return report;
        }

        private static float HazardToProbability(float accumulatedHazard)
        {
            return 1f - Mathf.Exp(-Mathf.Max(0f, accumulatedHazard));
        }

        // =====================================================================
        //  DESGASTE POR PUXADA
        // =====================================================================

        /// <summary>
        /// Desgaste de cada peça depois de uma puxada, a partir da telemetria. Cada peça parte do
        /// seu desgaste base e é multiplicada pelo que sofreu:
        ///
        ///   Miolo     × combustível × (1 + 2,5·esforço acima de 60%) × detonação × tempo no corte
        ///   Cabeçote  × √combustível × giro acima do seguro × tempo no corte
        ///   Turbina   × √combustível × pressão acima de 70% do máximo da turbina
        ///   Injeção   × combustível corrosivo (metanol / nitrometano)
        ///   Câmbio    × esforço acima de 60% × número de trocas
        ///   Suspensão × piso irregular × empinadas
        ///   Pneus     × tempo patinando × burnout superaquecido × pista No Prep
        ///   Paraquedas  só quando abre
        ///
        /// Em caso de quebra, a peça quebrada vai a zero (em <c>CarBuild.ApplyWear</c>) e as
        /// vizinhas sofrem dano colateral. No modo Corrida Rápida/Dinamômetro simplesmente não se
        /// aplica o relatório ao carro.
        /// </summary>
        public static WearReport ComputeWear(VehicleSpec s, RunResult run)
        {
            RunState st = run.state;
            var report = new WearReport { failure = run.failure };
            float[] wear = report.wearBySlot;
            float[] baseWear = s.baseWearBySlot;

            float fuel = s.fuelWearMult;
            float sqrtFuel = Mathf.Sqrt(fuel);
            float limiterFactor = 1f + 0.4f * st.limiterTime;
            // Puxada interrompida gasta proporcionalmente menos (mínimo 30%: burnout e largada).
            float completed = Mathf.Clamp(st.distanceM / Mathf.Max(st.targetDistanceM, 1f), 0.3f, 1f);

            wear[(int)PartSlot.Miolo] = baseWear[(int)PartSlot.Miolo] * fuel *
                                        (1f + 2.5f * Mathf.Max(0f, st.peakEngineStress - 0.6f)) *
                                        (1f + 0.6f * st.knockTime) * limiterFactor;

            wear[(int)PartSlot.Cabecote] = baseWear[(int)PartSlot.Cabecote] * sqrtFuel *
                                           (1f + 8f * Mathf.Max(0f, st.maxRpm / s.safeRpm - 0.98f)) * limiterFactor;

            if (s.hasTurbo)
            {
                wear[(int)PartSlot.Turbina] = baseWear[(int)PartSlot.Turbina] * sqrtFuel *
                                              (1f + 2f * Mathf.Max(0f, st.maxBoostBar / Mathf.Max(s.turboMaxBoostBar, 0.1f) - 0.7f));
            }

            wear[(int)PartSlot.Injecao] = baseWear[(int)PartSlot.Injecao] * (fuel > 1.5f ? fuel : 1f);

            wear[(int)PartSlot.Cambio] = baseWear[(int)PartSlot.Cambio] *
                                         (1f + 2.5f * Mathf.Max(0f, st.peakGearboxStress - 0.6f)) *
                                         (1f + 0.04f * st.shiftCount);

            wear[(int)PartSlot.Suspensao] = baseWear[(int)PartSlot.Suspensao] *
                                            (1f + 2f * s.trackBumpiness) * (st.frontLiftTime > 0.2f ? 1.5f : 1f);

            wear[(int)PartSlot.Pneus] = baseWear[(int)PartSlot.Pneus] *
                                        (1f + 0.5f * st.spinTime) * (1f + 0.6f * st.burnoutOverheatSec) *
                                        (s.isNoPrep ? 1.3f : 1f);

            wear[(int)PartSlot.Paraquedas] = st.parachuteDeployed ? baseWear[(int)PartSlot.Paraquedas] : 0f;

            for (int i = 0; i < wear.Length; i++)
                wear[i] *= completed;

            // Dano colateral da quebra.
            switch (run.failure)
            {
                case FailureType.BielaQuebrada:
                case FailureType.MotorExplodiu:
                    wear[(int)PartSlot.Cabecote] += 0.35f;
                    wear[(int)PartSlot.Turbina] += s.hasTurbo ? 0.20f : 0f;
                    break;
                case FailureType.PistaoFurado:
                    wear[(int)PartSlot.Cabecote] += 0.20f;
                    break;
                case FailureType.ValvulaFlutuou:
                case FailureType.JuntaQueimada:
                    wear[(int)PartSlot.Miolo] += 0.25f;
                    break;
            }

            return report;
        }
    }
}
