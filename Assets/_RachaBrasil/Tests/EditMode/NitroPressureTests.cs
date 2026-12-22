using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// O nitro é pressão positiva entrando pela admissão: aberto, conta contra a pressão segura do miolo como
    /// a pressão da turbina (junta, pistões, bloco e cabeçote), também no motor aspirado. Fechado, não muda nada.
    /// </summary>
    public class NitroPressureTests
    {
        private static CarBuild AspiratedGolzera(string nitroId, float shotPct)
        {
            // Câmbio e embreagem que aguentam o nitro: o teste é do motor.
            CarBuild build = TestGarage.Build("golzera_quadrado_ap", "cambio_forjado", "embreagem_ceramica",
                "pneu_radial_largo", "ignicao_bobinas_individuais");
            if (nitroId != null) TestGarage.InstallAll(build, nitroId);
            build.tune.nitroShotPct = shotPct;
            build.tune.nitroDelaySec = 0.8f;
            return build;
        }

        [Test]
        public void NitroOpen_CountsAsCylinderPressure_EvenOnAnAspiratedEngine()
        {
            PerformanceSummary without = CarPhysicsCalculator.Evaluate(AspiratedGolzera(null, 100f), TestGarage.Velopark, RaceDistance.M402);
            Assert.AreEqual(0f, without.breakdown.overBoostRisk, 1e-6f);
            Assert.AreEqual(0f, without.predictedRun.state.maxLoadBar, 1e-6f);

            PerformanceSummary big = CarPhysicsCalculator.Evaluate(AspiratedGolzera("nitro_placa_250", 100f), TestGarage.Velopark, RaceDistance.M402);
            VehicleSpec spec = big.spec;
            Assert.IsFalse(spec.hasTurbo);
            float nitroBar = CarPhysicsCalculator.NitroLoadBar(spec, spec.nitroCv);
            Assert.Greater(nitroBar, spec.safeBoostBar, "250 cv num 1.8 original é mais que o miolo aguenta de pressão");
            Assert.AreEqual(nitroBar, big.predictedRun.state.maxLoadBar, 0.01f);
            Assert.Greater(big.breakdown.overBoostRisk, 0.05f, "Nitro acima da pressão segura queima a junta como o turbo");
            Assert.IsTrue(TestGarage.HasWarning(big, BuildWarningType.PressaoAcimaDoMotor));
        }

        [Test]
        public void SmallShot_WithinTheSafePressure_AddsNoGasketRisk()
        {
            PerformanceSummary small = CarPhysicsCalculator.Evaluate(AspiratedGolzera("nitro_seco_75", 50f), TestGarage.Velopark, RaceDistance.M402);
            Assert.Less(CarPhysicsCalculator.TargetLoadBar(small.spec), small.spec.safeBoostBar);
            Assert.AreEqual(0f, small.breakdown.overBoostRisk, 1e-6f);
            Assert.IsFalse(TestGarage.HasWarning(small, BuildWarningType.PressaoAcimaDoMotor));
        }

        [Test]
        public void NitroAddsToTheTurboPressure_AgainstTheSameLimit()
        {
            // 1,0 bar fica dentro do que o miolo original aguenta; com o nitro por cima passa.
            CarBuild turbo = TestGarage.GolzeraTurbo(1.0f, false);
            PerformanceSummary alone = CarPhysicsCalculator.Evaluate(turbo, TestGarage.Velopark, RaceDistance.M402);
            Assert.Less(alone.breakdown.overBoostRisk, 0.005f);

            TestGarage.InstallAll(turbo, "nitro_molhado_150");
            turbo.tune.nitroShotPct = 100f;
            turbo.tune.nitroDelaySec = 0.8f;
            PerformanceSummary both = CarPhysicsCalculator.Evaluate(turbo, TestGarage.Velopark, RaceDistance.M402);
            Assert.Greater(both.predictedRun.state.maxLoadBar, both.predictedRun.state.maxBoostBar + 0.3f);
            Assert.Greater(both.breakdown.overBoostRisk, alone.breakdown.overBoostRisk + 0.02f);
            Assert.IsTrue(TestGarage.HasWarning(both, BuildWarningType.PressaoAcimaDoMotor));
        }

        [Test]
        public void NitroClosed_ChangesNothing_PowerOnlyComesWithItOpen()
        {
            // Atraso maior que a puxada: o kit está no carro mas nunca abre.
            CarBuild build = AspiratedGolzera("nitro_placa_250", 100f);
            build.tune.nitroDelaySec = TuningRules.NitroDelayMaxSec;
            PerformanceSummary closed = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M201);
            if (closed.predictedRun.state.nitroTime <= 0f)
            {
                Assert.AreEqual(0f, closed.predictedRun.state.maxLoadBar, 1e-6f);
                Assert.AreEqual(0f, closed.breakdown.overBoostRisk, 1e-6f);
            }

            PerformanceSummary stock = CarPhysicsCalculator.Evaluate(AspiratedGolzera(null, 100f), TestGarage.Velopark, RaceDistance.M201);
            Assert.AreEqual(stock.dyno.peakPowerCv, closed.dyno.peakPowerCv, 0.01f, "O dinamômetro de referência é sem nitro");
        }

        [Test]
        public void AutoTune_ClosesTheShot_UntilTheEngineIsWithinTheMargin()
        {
            CarBuild build = AspiratedGolzera("nitro_fogger_400", 100f);
            float wideOpen = TuneSafety.EngineRisk(TestGarage.Run(build, TestGarage.Velopark, RaceDistance.M402).state);
            Assert.Greater(wideOpen, 0.10f, "400 cv de nitro num 1.8 original, tudo aberto, quebra");

            Assert.IsTrue(BuildPresets.TuneNitro(build, TestGarage.Velopark, RaceDistance.M402));
            Assert.Less(build.tune.nitroShotPct, 100f);
            float tuned = TuneSafety.EngineRisk(TestGarage.Run(build, TestGarage.Velopark, RaceDistance.M402).state);
            Assert.Less(tuned, wideOpen / 4f, "O acerto automático fecha o nitro para ficar longe da quebra");
        }
    }
}
