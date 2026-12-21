using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Tuning;
using UnityEngine;

namespace RachaBrasil.Tests
{
    /// <summary>Patinação e temperatura do pneu: patinar é o que mais faz perder tempo.</summary>
    public class TireSpinTests
    {
        private static VehicleSpec Spec(string carId, CarPrep prep, TrackData track)
        {
            CarBuild build = BuildPresets.Create(TestGarage.Database, TestGarage.Database.GetCar(carId), prep, EventClass.Livre, track);
            return CarPhysicsCalculator.BuildSpec(build, track);
        }

        [Test]
        public void SpinGrip_IsFullUpToThePeak_ThenFallsToTheKineticFriction()
        {
            VehicleSpec slick = Spec("civiczao_vti", CarPrep.Bolido, TestGarage.Velopark);
            Assert.AreEqual(TireType.Slick, slick.tireType);
            Assert.AreEqual(PhysicsConstants.SlickOptimalSlip, CarPhysicsCalculator.OptimalSlip(slick), 1e-6f);
            Assert.AreEqual(1f, CarPhysicsCalculator.SpinGripFactor(slick, 0.15f), 1e-6f, "No pico ele dá tudo");

            float previous = 1f;
            for (float slip = 0.2f; slip <= 3f; slip += 0.2f)
            {
                float grip = CarPhysicsCalculator.SpinGripFactor(slick, slip);
                Assert.Less(grip, previous, "Quanto mais escorrega, menos segura");
                previous = grip;
            }

            Assert.Less(CarPhysicsCalculator.SpinGripFactor(slick, 0.5f), 1f - 0.75f * slick.spinLoss, "Com 50% já perdeu a maior parte");
            Assert.AreEqual(1f - slick.spinLoss, CarPhysicsCalculator.SpinGripFactor(slick, 3f), 0.01f, "Girando solto: o cinético");
        }

        [Test]
        public void TireHeat_FollowsThePowerBurnedInTheSlip()
        {
            VehicleSpec spec = Spec("kadettao_gsi", CarPrep.TurboForte, TestGarage.Velopark);
            const float dt = 0.1f;
            float start = 0.5f;
            float light = CarPhysicsCalculator.UpdateRunningTireTemp(spec, start, 20f, dt) - start;
            float heavy = CarPhysicsCalculator.UpdateRunningTireTemp(spec, start, 200f, dt) - start;
            float none = CarPhysicsCalculator.UpdateRunningTireTemp(spec, start, 0f, dt) - start;
            Assert.Less(none, 0f, "Colado no chão ele esfria");
            Assert.Greater(heavy, 5f * Mathf.Max(light, 1e-4f), "Fritando o pneu esquenta muito mais que patinando de leve");

            VehicleSpec wide = Spec("kadettao_gsi", CarPrep.TurboForte, TestGarage.Velopark);
            wide.tireWidthMm = spec.tireWidthMm * 1.5f;
            float wideHeavy = CarPhysicsCalculator.UpdateRunningTireTemp(wide, start, 200f, dt) - start;
            Assert.Less(wideHeavy, heavy, "Pneu mais largo tem mais borracha para esquentar");
        }

        [Test]
        public void TooMuchBoost_SpinsAndLosesTime_WithTheSameTires()
        {
            // O pedido: com mais pressão e o carro patinando mais, ele não pode ficar mais rápido.
            TrackData track = TestGarage.Velopark;
            CarBuild build = BuildPresets.Create(TestGarage.Database, TestGarage.Database.GetCar("kadettao_gsi"), CarPrep.TurboForte,
                EventClass.Livre, track);
            float max = TuningRules.GetLimits(build).boostMax;
            float moderate = TimeAt(build, track, 1.6f, out float moderateSpin);
            float tooMuch = TimeAt(build, track, max, out float tooMuchSpin);
            TestContext.WriteLine("1,6 bar: " + moderate + " s (" + moderateSpin + " s patinando); " + max + " bar: " + tooMuch + " s (" +
                                  tooMuchSpin + " s)");

            Assert.GreaterOrEqual(max, 2.2f, "O pacote aceita bem mais pressão");
            Assert.Greater(tooMuchSpin, moderateSpin + 0.5f, "Com a pressão máxima ele patina bem mais");
            Assert.Greater(tooMuch, moderate + 0.1f, "e perde tempo de verdade");
        }

        private static float TimeAt(CarBuild build, TrackData track, float boostBar, out float spinSec)
        {
            // O jogador que só sobe a pressão: sem limitar a pressão de largada.
            build.tune.launchBoostBar = 0f;
            build.tune.boostBar = boostBar;
            TuningRules.ClampTune(build);
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            RunLog log = CarPhysicsCalculator.SimulateRunLog(spec, RaceDistance.M201, DriverProfile.Ideal(), RunOptions.Prediction(),
                "kadettao_gsi", track.id, "teste");
            spinSec = 0f;
            for (int i = 1; i < log.samples.Count; i++)
                if (log.samples[i].slip > CarPhysicsCalculator.OptimalSlip(spec) + PhysicsConstants.SpinCountMargin)
                    spinSec += log.samples[i].time - log.samples[i - 1].time;
            return log.elapsedTime;
        }
    }
}
