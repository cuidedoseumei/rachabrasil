using RachaBrasil.Data;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Physics
{
    /// <summary>
    /// Datalogger: lê do estado da puxada o que a injeção e os sensores mostrariam. Só lê; a física
    /// dá os mesmos números com ou sem gravação.
    /// </summary>
    public static partial class CarPhysicsCalculator
    {
        /// <summary>Uma amostra do datalogger para o estado atual (o tempo fica por conta de quem grava).</summary>
        public static RunLogSample ReadLogSample(VehicleSpec s, RunState st)
        {
            float rpm = st.rpm;
            float boost = st.boostBar;
            float timeTiming = st.launched ? st.ecuTimeTimingDeg : 0f;
            bool twoStep = !st.launched && st.twoStepActive;

            float lean = 0f;
            float torque = st.broken ? 0f : EngineTorqueKgfm(s, rpm, boost, st.throttle, out lean, timeTiming);
            if (torque > 0f && st.onLimiter) torque *= PhysicsConstants.LimiterTorqueFactor;
            if (torque > 0f && st.ecuTractionCut) torque *= TractionCutFactor(s, rpm, st.time);
            if (torque > 0f && st.launched && st.tcCut > 0f) torque *= 1f - st.tcCut;

            float fuelPct = EcuFuelPct(s, rpm, boost);
            float timing = EcuMap.ReferenceIgnitionDeg(s.hasTurbo, s.idleRpm, s.stockPeakTorqueRpm, rpm) +
                           EcuTimingDeg(s, rpm, boost, timeTiming);
            if (twoStep)
            {
                fuelPct += s.twoStepEnrichPct;
                timing -= s.twoStepRetardDeg;
            }

            LogFlags flags = LogFlags.None;
            if (st.onLimiter) flags |= LogFlags.Limiter;
            if (st.ecuTractionCut) flags |= LogFlags.TimeCut;
            if (twoStep) flags |= LogFlags.TwoStep;
            if (st.launched && st.shiftTimer > 0f) flags |= LogFlags.Shifting;
            if (st.launched && !st.clutchLocked) flags |= LogFlags.ClutchSlip;
            if (st.launched && st.wheelSpinning) flags |= LogFlags.WheelSpin;
            if (st.launched && st.frontLifting) flags |= LogFlags.FrontLift;
            if (st.launched && st.tcActive) flags |= LogFlags.TractionControl;

            return new RunLogSample
            {
                distanceM = st.distanceM,
                speedKmh = st.speedMs * PhysicsConstants.MsToKmh,
                rpm = rpm,
                gear = st.launched ? st.gear : 1,
                boostBar = boost,
                lambda = LambdaFor(s, fuelPct) / Mathf.Max(0.05f, 1f - lean),
                timingDeg = timing,
                knockDeg = st.throttle > 0.05f ? KnockIndexDeg(s, rpm, boost, lean, timeTiming) - (twoStep ? s.twoStepRetardDeg : 0f) : 0f,
                injectorDuty = InjectorDuty(s, rpm, boost, fuelPct, st.throttle),
                slip = st.launched ? Mathf.Max(0f, st.slip) : 0f,
                torqueKgfm = torque,
                accelG = st.accelMs2 / PhysicsConstants.Gravity,
                tireTemp01 = st.tireTemp01,
                flags = flags
            };
        }

        /// <summary>
        /// A mesma puxada de <see cref="SimulateRun(VehicleSpec, RaceDistance, DriverProfile, RunOptions)"/>,
        /// gravada no datalogger (com o alinhamento no 2-step antes da largada).
        /// </summary>
        public static RunLog SimulateRunLog(VehicleSpec s, RaceDistance distance, DriverProfile driver, RunOptions options,
            string carName, string trackName, string source)
        {
            var logger = new RunLogger(s, carName, trackName, distance, true, source);
            RunState st;
            SimulateRun(s, distance, driver, options, logger, out st);
            return logger.Finish(st);
        }
    }
}
