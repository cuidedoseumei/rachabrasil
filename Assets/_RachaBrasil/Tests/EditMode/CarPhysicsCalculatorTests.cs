using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Tuning;
using UnityEngine;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Testes de regressão do motor de física. Cada teste trava um comportamento de jogo prometido
    /// no design (fórmulas, penalidades por peças erradas, combustíveis, pistas).
    /// Rodam no Unity (Window > General > Test Runner > EditMode) e fora dele (Tools/BalanceSim).
    /// </summary>
    [TestFixture]
    public class CarPhysicsCalculatorTests
    {
        // ------------------------------------------------------------- fórmulas

        [Test]
        public void PowerFormula_CvIsTorqueTimesRpmOver716()
        {
            Assert.AreEqual(100f, CarPhysicsCalculator.PowerCv(71.62f, 1000f), 0.01f);
            Assert.AreEqual(71.62f, CarPhysicsCalculator.TorqueKgfm(100f, 1000f), 0.01f);
        }

        [Test]
        public void Dyno_EveryStockCar_MatchesFactorySheet()
        {
            foreach (CarData car in TestGarage.Database.cars)
            {
                CarBuild build = CarBuild.CreateStock(car, TestGarage.Database);
                DynoResult dyno = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(build, null));
                Assert.AreEqual(car.engine.nominalPowerCv, dyno.peakPowerCv, car.engine.nominalPowerCv * 0.02f,
                    "Potência de " + car.displayName);
                Assert.AreEqual(car.engine.nominalTorqueKgfm, dyno.peakTorqueKgfm, car.engine.nominalTorqueKgfm * 0.02f,
                    "Torque de " + car.displayName);
            }
        }

        [Test]
        public void StockCars_QuarterMileTimes_ArePlausibleAndOrdered()
        {
            float fusqueta = TestGarage.Run(TestGarage.Build("fusqueta_1600"), null, RaceDistance.M402).elapsedTime;
            float golzera = TestGarage.Run(TestGarage.Build("golzera_quadrado_ap"), null, RaceDistance.M402).elapsedTime;
            float lancerao = TestGarage.Run(TestGarage.Build("lancerao_evo"), null, RaceDistance.M402).elapsedTime;
            float godzilla = TestGarage.Run(TestGarage.Build("godzilla_gt_erre"), null, RaceDistance.M402).elapsedTime;
            float porschao = TestGarage.Run(TestGarage.Build("porschao_nove_onze_turbo"), null, RaceDistance.M402).elapsedTime;

            Assert.That(fusqueta, Is.InRange(18.5f, 21.5f), "Fusqueta 402 m");
            Assert.That(golzera, Is.InRange(16.0f, 18.5f), "Golzera 402 m");
            Assert.That(lancerao, Is.InRange(12.5f, 14.2f), "Lancerão 402 m");
            Assert.That(godzilla, Is.InRange(10.6f, 12.0f), "Godzilla 402 m");
            Assert.That(porschao, Is.InRange(9.8f, 11.0f), "Porschão 402 m");
            Assert.Less(porschao, godzilla);
            Assert.Less(godzilla, lancerao);
            Assert.Less(lancerao, golzera);
            Assert.Less(golzera, fusqueta);
        }

        // ------------------------------------------------- peças erradas: turbina

        private static CarBuild SmallEngineTurbo(string turboId)
        {
            CarBuild build = TestGarage.Build("chevettao_tubarao", "miolo_forjado", "injecao_programavel",
                "cambio_forjado", "pneu_radial", turboId);
            build.fuel = FuelType.Etanol;
            build.tune.boostBar = 1.2f;
            build.tune.twoStepRpm = 4500f;
            return build;
        }

        [Test]
        public void BigTurbo_OnSmallEngine_HasSevereLag_AndIsSlowerIn201()
        {
            // Largada acertada nos dois: com a pressão cheia no 2-step a turbina pequena só patinaria a saída.
            CarBuild smallBuild = SmallEngineTurbo("turbina_pequena");
            CarBuild bigBuild = SmallEngineTurbo("turbina_grande_roletada");
            BuildPresets.TuneLaunch(smallBuild, TestGarage.Velopark);
            BuildPresets.TuneLaunch(bigBuild, TestGarage.Velopark);
            PerformanceSummary small = CarPhysicsCalculator.Evaluate(smallBuild, TestGarage.Velopark, RaceDistance.M201);
            PerformanceSummary big = CarPhysicsCalculator.Evaluate(bigBuild, TestGarage.Velopark, RaceDistance.M201);

            Assert.Greater(small.dyno.fullBoostRpm, 0f, "A turbina pequena enche no motor 1.4");
            Assert.Less(big.dyno.fullBoostRpm, 0f, "A turbina grande nunca enche no motor 1.4");
            Assert.Greater(big.predictedRun.elapsedTime, small.predictedRun.elapsedTime + 0.3f,
                "Turbina grande em motor pequeno tem que ser bem mais lenta nos 201 m (no 1.4 do Chevette, uns 0,4 s)");
            Assert.Greater(big.predictedRun.time60ft, small.predictedRun.time60ft);
            Assert.IsTrue(TestGarage.HasWarning(big, BuildWarningType.TurboGrandeDemais));
            Assert.IsFalse(TestGarage.HasWarning(small, BuildWarningType.TurboGrandeDemais));
        }

        [Test]
        public void BigTurbo_OnBigEngine_SpoolsEarly()
        {
            CarBuild build = TestGarage.Build("opalao_4100", "miolo_forjado", "injecao_programavel",
                "cambio_forjado", "turbina_grande_roletada");
            build.fuel = FuelType.Etanol;
            build.tune.boostBar = 1.2f;
            DynoResult dyno = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(build, null));
            Assert.That(dyno.fullBoostRpm, Is.InRange(1500f, 3500f));
        }

        [Test]
        public void SmallTurbo_OnBigEngine_ChokesAtHighBoost()
        {
            CarBuild build = TestGarage.Build("dodjao_charger", "miolo_forjado", "injecao_programavel", "turbina_pequena");
            build.fuel = FuelType.Etanol;
            build.tune.boostBar = 1.6f;
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, null);
            Assert.Greater(CarPhysicsCalculator.TurboChokeLoss(spec), 0.10f);
        }

        [Test]
        public void Turbo_WithoutProgrammableInjection_IsStuckOnWastegateSpring()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap", "turbina_media");
            build.tune.boostBar = 2.0f;
            TuningRules.ClampTune(build);
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, null);
            Assert.AreEqual(0.5f, spec.targetBoostBar, 0.001f);
            Assert.IsFalse(spec.hasTwoStep);
        }

        // --------------------------------------------------- peças erradas: quebra

        [Test]
        public void StockInternals_BreakRisk_GrowsWithBoost()
        {
            float previous = -1f;
            foreach (float boost in new[] { 0.6f, 1.0f, 1.4f, 1.8f, 2.2f })
            {
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(TestGarage.GolzeraTurbo(boost, false), TestGarage.Velopark);
                float risk = CarPhysicsCalculator.EstimateBreakdown(spec, RaceDistance.M201).engineRisk;
                Assert.GreaterOrEqual(risk, previous, "Risco a " + boost + " bar");
                previous = risk;
            }

            Assert.Greater(previous, 0.5f, "Miolo original a 2,2 bar tem que quebrar mais da metade das vezes");
        }

        [Test]
        public void StockInternals_AtModerateBoost_AreSafe()
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(TestGarage.GolzeraTurbo(0.8f, false), TestGarage.Velopark);
            Assert.Less(CarPhysicsCalculator.EstimateBreakdown(spec, RaceDistance.M201).engineRisk, 0.01f);
        }

        [Test]
        public void ForgedInternals_RemoveTheRisk_AtTheSameBoost()
        {
            PerformanceSummary stock = CarPhysicsCalculator.Evaluate(TestGarage.GolzeraTurbo(2.4f, false), TestGarage.Velopark, RaceDistance.M201);
            PerformanceSummary forged = CarPhysicsCalculator.Evaluate(TestGarage.GolzeraTurbo(2.4f, true), TestGarage.Velopark, RaceDistance.M201);

            Assert.Greater(stock.breakdown.engineRisk, 0.40f);
            Assert.Less(forged.breakdown.engineRisk, 0.02f);
            Assert.IsTrue(TestGarage.HasWarning(stock, BuildWarningType.MioloSobrecarregado) ||
                          TestGarage.HasWarning(stock, BuildWarningType.PressaoAcimaDoMotor));
            Assert.IsFalse(TestGarage.HasWarning(forged, BuildWarningType.MioloSobrecarregado));
        }

        [Test]
        public void Timing_GainsMostInTheFirstDegrees_PeaksAtMbt_AndFallsPastIt()
        {
            Assert.AreEqual(1f, CarPhysicsCalculator.TimingMult(0f), 1e-5f);
            Assert.Greater(CarPhysicsCalculator.TimingMult(1f), 1.007f, "O primeiro grau já vale a pena");
            Assert.AreEqual(1f + PhysicsConstants.TimingMbtGain, CarPhysicsCalculator.TimingMult(PhysicsConstants.TimingMbtDeg), 1e-5f);
            float firstStep = CarPhysicsCalculator.TimingMult(1f) - CarPhysicsCalculator.TimingMult(0f);
            float lastStep = CarPhysicsCalculator.TimingMult(PhysicsConstants.TimingMbtDeg) -
                             CarPhysicsCalculator.TimingMult(PhysicsConstants.TimingMbtDeg - 1f);
            Assert.Greater(firstStep, lastStep * 5f, "Achata perto do MBT");
            Assert.Less(CarPhysicsCalculator.TimingMult(PhysicsConstants.TimingMbtDeg + 2f),
                CarPhysicsCalculator.TimingMult(PhysicsConstants.TimingMbtDeg), "Passar do MBT perde");
            Assert.AreEqual(1f - 2f * PhysicsConstants.TimingLossPerDeg, CarPhysicsCalculator.TimingMult(-2f), 1e-5f);
        }

        [Test]
        public void Timing_AdvancingInsideTheKnockMargin_IsWorthIt()
        {
            // Golzera aspirado na gasolina: o mapa padrão deixa 4° até a detonação.
            CarBuild stockTiming = TestGarage.Build("golzera_quadrado_ap", "injecao_programavel", "pneu_radial_largo");
            stockTiming.fuel = FuelType.GasolinaPremium;
            CarBuild advanced = stockTiming.Clone();
            advanced.tune.ignitionTimingDeg = 4f;

            PerformanceSummary a = CarPhysicsCalculator.Evaluate(stockTiming, TestGarage.Velopark, RaceDistance.M201);
            PerformanceSummary b = CarPhysicsCalculator.Evaluate(advanced, TestGarage.Velopark, RaceDistance.M201);
            Assert.Greater(b.dyno.peakPowerCv, a.dyno.peakPowerCv * 1.02f);
            Assert.Less(b.predictedRun.elapsedTime, a.predictedRun.elapsedTime - 0.03f);
            Assert.AreEqual(0f, b.breakdown.knockRisk, 1e-4f);
        }

        [Test]
        public void Presets_PickTheirTiming_WithoutKnocking()
        {
            foreach (string carId in new[] { "civiczao_vti", "golzera_quadrado_ap", "dodjao_charger", "chevettao_tubarao" })
                foreach (CarPrep prep in new[] { CarPrep.AspiradoForte, CarPrep.TurboForte, CarPrep.Bolido })
                {
                    CarBuild build = BuildPresets.Create(TestGarage.Database, TestGarage.Database.GetCar(carId), prep,
                        EventClass.Livre, TestGarage.Velopark);
                    VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
                    Assert.LessOrEqual(CarPhysicsCalculator.MaxKnockIndexDeg(spec), 0.001f, carId + " " + prep);
                }
        }

        [Test]
        public void KnockHazard_IsZeroInsideTheLightBand_AndRejoinsTheOldCurveAbove()
        {
            float band = PhysicsConstants.KnockLightBandDeg;
            Assert.AreEqual(0f, CarPhysicsCalculator.KnockHazard(0.5f), 0f);
            Assert.AreEqual(0f, CarPhysicsCalculator.KnockHazard(band), 0f);
            // Contínua na borda da faixa: não pula de zero para um risco alto.
            Assert.Less(CarPhysicsCalculator.KnockHazard(band + 0.1f), 0.001f);
            // Bem acima da faixa fica perto da curva antiga (K·índice²).
            float old = PhysicsConstants.KnockK * 6f * 6f;
            Assert.AreEqual(1f, CarPhysicsCalculator.KnockHazard(6f) / old, 0.07f);
        }

        [Test]
        public void LightKnock_DoesNotBreak_ButWearsTheBottomEnd()
        {
            CarBuild clean = TestGarage.GolzeraTurbo(1.0f, true);
            clean.fuel = FuelType.GasolinaPremium;
            clean.tune.ignitionTimingDeg = 0f;
            float knockAtZero = CarPhysicsCalculator.MaxKnockIndexDeg(CarPhysicsCalculator.BuildSpec(clean, TestGarage.Velopark));
            clean.tune.ignitionTimingDeg = -knockAtZero - 0.5f; // meio grau antes de detonar
            CarBuild light = clean.Clone();
            light.tune.ignitionTimingDeg = -knockAtZero + 1f; // 1° de detonação: dentro da faixa leve

            PerformanceSummary a = CarPhysicsCalculator.Evaluate(clean, TestGarage.Velopark, RaceDistance.M201);
            PerformanceSummary b = CarPhysicsCalculator.Evaluate(light, TestGarage.Velopark, RaceDistance.M201);
            Assert.AreEqual(1f, CarPhysicsCalculator.MaxKnockIndexDeg(b.spec), 0.05f);
            Assert.AreEqual(0f, b.breakdown.knockRisk, 0f, "Detonação leve não fura pistão");
            Assert.IsTrue(TestGarage.HasWarning(b, BuildWarningType.DetonacaoLeve));
            Assert.IsFalse(TestGarage.HasWarning(b, BuildWarningType.Detonacao));
            Assert.IsFalse(TestGarage.HasWarning(a, BuildWarningType.DetonacaoLeve));

            float[] wearClean = CarPhysicsCalculator.ComputeWear(a.spec, a.predictedRun).wearBySlot;
            float[] wearLight = CarPhysicsCalculator.ComputeWear(b.spec, b.predictedRun).wearBySlot;
            Assert.Greater(wearLight[(int)PartSlot.Bielas], wearClean[(int)PartSlot.Bielas] * 1.1f);
            Assert.Greater(wearLight[(int)PartSlot.Pistoes], wearClean[(int)PartSlot.Pistoes] * 1.5f);
            Assert.Greater(wearLight[(int)PartSlot.Pistoes] / wearClean[(int)PartSlot.Pistoes],
                wearLight[(int)PartSlot.Bielas] / wearClean[(int)PartSlot.Bielas], "Pistão é o que mais sofre");
            // Só o miolo: cabeçote e câmbio não gastam mais.
            Assert.AreEqual(wearClean[(int)PartSlot.Cabecote], wearLight[(int)PartSlot.Cabecote], wearClean[(int)PartSlot.Cabecote] * 0.05f);
            Assert.AreEqual(wearClean[(int)PartSlot.Cambio], wearLight[(int)PartSlot.Cambio], wearClean[(int)PartSlot.Cambio] * 0.05f);

            // Passando da faixa o risco de furar pistão volta.
            CarBuild heavy = clean.Clone();
            heavy.tune.ignitionTimingDeg = -knockAtZero + 3f;
            PerformanceSummary c = CarPhysicsCalculator.Evaluate(heavy, TestGarage.Velopark, RaceDistance.M201);
            Assert.Greater(c.breakdown.knockRisk, 0.005f);
            Assert.IsTrue(TestGarage.HasWarning(c, BuildWarningType.Detonacao));
        }

        [Test]
        public void Knock_GasolineWithBoostAndAdvance_IsRisky_EthanolIsNot()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.1f, true);
            build.tune.ignitionTimingDeg = 5f;

            build.fuel = FuelType.GasolinaPremium;
            PerformanceSummary gasoline = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M201);
            build.fuel = FuelType.Etanol;
            PerformanceSummary ethanol = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M201);

            Assert.Greater(gasoline.breakdown.knockRisk, 0.15f);
            Assert.IsTrue(TestGarage.HasWarning(gasoline, BuildWarningType.Detonacao));
            Assert.Less(ethanol.breakdown.knockRisk, 0.01f);
            Assert.IsFalse(TestGarage.HasWarning(ethanol, BuildWarningType.Detonacao));
        }

        [Test]
        public void OverRev_AboveSafeRpm_AddsRisk()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap");
            VehicleSpec safe = CarPhysicsCalculator.BuildSpec(build, null);
            build.tune.revLimitRpm = TuningRules.GetSafeRpm(build) + 1400f;
            VehicleSpec over = CarPhysicsCalculator.BuildSpec(build, null);

            float safeRisk = CarPhysicsCalculator.EstimateBreakdown(safe, RaceDistance.M402).overRevRisk;
            // Piloto que troca tarde demais: leva o motor até o corte em toda marcha.
            var lateShifter = new DriverProfile { shiftErrorRpm = 3000f };
            float overRisk = CarPhysicsCalculator.EstimateBreakdown(over, RaceDistance.M402, lateShifter).overRevRisk;
            Assert.AreEqual(0f, safeRisk, 0.001f);
            Assert.Greater(overRisk, 0.05f);
        }

        [Test]
        public void StockGearbox_WithTurboTorqueAndStickyTires_IsAtRisk()
        {
            // Cerâmica para o torque chegar ao câmbio (a original patinaria e aliviaria a caixa).
            CarBuild weak = TestGarage.Build("golzera_quadrado_ap", "miolo_forjado", "injecao_programavel", "turbina_media",
                "pneu_slick", "embreagem_ceramica", "ignicao_bobinas_individuais");
            weak.fuel = FuelType.Etanol;
            weak.tune.boostBar = 2.4f;
            CarBuild strong = TestGarage.GolzeraTurbo(2.4f, true, "pneu_slick");

            float weakRisk = CarPhysicsCalculator.EstimateBreakdown(CarPhysicsCalculator.BuildSpec(weak, TestGarage.Velopark), RaceDistance.M201).gearboxRisk;
            float strongRisk = CarPhysicsCalculator.EstimateBreakdown(CarPhysicsCalculator.BuildSpec(strong, TestGarage.Velopark), RaceDistance.M201).gearboxRisk;
            Assert.Greater(weakRisk, 0.15f, "Turbo forte segue pedindo câmbio forjado");
            Assert.Less(strongRisk, 0.02f);
        }

        [Test]
        public void StockGearbox_TakesALightTurbo()
        {
            // Turbina pequena com pouca pressão: o câmbio original aguenta; puxando 1,8 bar o risco já aparece.
            CarBuild light = TestGarage.Build("golzera_quadrado_ap", "injecao_programavel", "turbina_pequena", "pneu_radial",
                "embreagem_ceramica", "ignicao_bobinas_individuais");
            light.fuel = FuelType.Etanol;
            light.tune.boostBar = 0.8f;
            BuildPresets.TuneLaunch(light, TestGarage.Velopark);
            float lightRisk = CarPhysicsCalculator.Evaluate(light, TestGarage.Velopark, RaceDistance.M201).breakdown.gearboxRisk;

            CarBuild more = light.Clone();
            more.tune.boostBar = 1.8f;
            float moreRisk = CarPhysicsCalculator.Evaluate(more, TestGarage.Velopark, RaceDistance.M201).breakdown.gearboxRisk;
            Assert.Less(lightRisk, 0.005f);
            Assert.Greater(moreRisk, lightRisk + 0.01f);
        }

        // ---------------------------------------------------- peças erradas: pneu

        [Test]
        public void StreetTires_WithBigPower_LoseTheSixtyFoot()
        {
            PerformanceSummary street = CarPhysicsCalculator.Evaluate(TestGarage.GolzeraTurbo(1.8f, true, "pneu_rua"), TestGarage.Velopark, RaceDistance.M201);
            PerformanceSummary radial = CarPhysicsCalculator.Evaluate(TestGarage.GolzeraTurbo(1.8f, true, "pneu_radial_largo"), TestGarage.Velopark, RaceDistance.M201);
            PerformanceSummary slick = CarPhysicsCalculator.Evaluate(TestGarage.GolzeraTurbo(1.8f, true, "pneu_slick"), TestGarage.Velopark, RaceDistance.M201);

            Assert.Greater(street.predictedRun.time60ft, radial.predictedRun.time60ft + 0.25f);
            Assert.Greater(radial.predictedRun.time60ft, slick.predictedRun.time60ft + 0.10f);
            Assert.Greater(street.predictedRun.elapsedTime, slick.predictedRun.elapsedTime + 1.0f);
            Assert.IsTrue(TestGarage.HasWarning(street, BuildWarningType.PneuNaoSegura));
            Assert.IsFalse(TestGarage.HasWarning(slick, BuildWarningType.PneuNaoSegura));
        }

        [Test]
        public void FullThrottle_BigPowerOnStreetTires_BurnsTheTiresTheWholeRun()
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(TestGarage.GolzeraTurbo(1.8f, true, "pneu_rua"), TestGarage.Velopark);
            RunResult run = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, DriverProfile.Ideal(), RunOptions.Prediction());
            RunState st = run.state;

            Assert.Greater(st.fullThrottleTime, run.timeFromLaunch * 0.85f, "Depois da largada o acelerador fica a 100%");
            Assert.Greater(st.spinTime / run.timeFromLaunch, 0.6f, "Muita potência para pneu de rua: patina quase a puxada toda");
            Assert.Greater(st.limiterTime, 0.3f, "Patinando, o giro tem que disparar até o corte");
            Assert.Greater(st.tireTemp01, spec.tireOptTempMax, "Patinando, o pneu passa do ponto e esquenta demais");
        }

        [Test]
        public void SpinningOnTheRun_OverheatsTheTire_AndCostsTime()
        {
            // Mesmo carro; num caso o pneu não esquenta patinando (calor zerado), no outro esquenta.
            VehicleSpec hot = CarPhysicsCalculator.BuildSpec(TestGarage.GolzeraTurbo(1.8f, true, "pneu_rua"), TestGarage.Velopark);
            VehicleSpec noHeat = CarPhysicsCalculator.BuildSpec(TestGarage.GolzeraTurbo(1.8f, true, "pneu_rua"), TestGarage.Velopark);
            noHeat.tireHeatRate = 0f;
            var options = new RunOptions { tireTemp01 = (hot.tireOptTempMin + hot.tireOptTempMax) * 0.5f };
            RunResult burning = CarPhysicsCalculator.SimulateRun(hot, RaceDistance.M201, DriverProfile.Ideal(), options);
            RunResult reference = CarPhysicsCalculator.SimulateRun(noHeat, RaceDistance.M201, DriverProfile.Ideal(), options);

            Assert.Greater(burning.elapsedTime, reference.elapsedTime + 0.1f);
            Assert.GreaterOrEqual(burning.state.spinTime, reference.state.spinTime);
        }

        [Test]
        public void BetterTires_CureTheWheelspin_OfAPowerfulCar()
        {
            float lastSpin = float.MaxValue;
            float lastEt = float.MaxValue;
            foreach (string tire in new[] { "pneu_rua", "pneu_radial", "pneu_radial_largo", "pneu_slick" })
            {
                RunResult run = TestGarage.Run(TestGarage.GolzeraTurbo(1.8f, true, tire), TestGarage.Velopark, RaceDistance.M201);
                float spin = run.state.spinTime / run.timeFromLaunch;
                Assert.Less(spin, lastSpin, tire + " tinha que patinar menos que o pneu anterior");
                Assert.Less(run.elapsedTime, lastEt, tire + " tinha que ser mais rápido que o pneu anterior");
                lastSpin = spin;
                lastEt = run.elapsedTime;
            }
        }

        [Test]
        public void TooMuchGrip_OnAWeakCar_CostsSpeed()
        {
            // Fusqueta original: não patina nem com pneu de rua. Pneu mais largo e mais grudento só
            // aumenta o arrasto e o peso da roda.
            float street = TestGarage.Run(TestGarage.Build("fusqueta_1600"), TestGarage.Velopark, RaceDistance.M201).elapsedTime;
            float radial = TestGarage.Run(TestGarage.Build("fusqueta_1600", "pneu_radial"), TestGarage.Velopark, RaceDistance.M201).elapsedTime;
            float wide = TestGarage.Run(TestGarage.Build("fusqueta_1600", "pneu_radial_largo"), TestGarage.Velopark, RaceDistance.M201).elapsedTime;
            float slick = TestGarage.Run(TestGarage.Build("fusqueta_1600", "pneu_slick"), TestGarage.Velopark, RaceDistance.M201).elapsedTime;

            Assert.Less(street, radial);
            Assert.Less(radial, wide, "Mesmo composto, mais largo: só mais arrasto");
            Assert.Less(wide, slick);
            Assert.Greater(slick, street + 0.15f);
        }

        [Test]
        public void TirePressure_IsATradeOff_BetweenGripAndRollingDrag()
        {
            CarBuild weak = TestGarage.Build("fusqueta_1600", "pneu_radial");
            float weakIdeal = TestGarage.Run(weak, TestGarage.Velopark, RaceDistance.M201).elapsedTime;
            weak.tune.tirePressurePsi *= 1.3f;
            float weakFirm = TestGarage.Run(weak, TestGarage.Velopark, RaceDistance.M201).elapsedTime;
            Assert.Less(weakFirm, weakIdeal, "Carro fraco não precisa da aderência: pneu mais cheio rola mais solto");

            CarBuild strong = TestGarage.GolzeraTurbo(1.8f, true, "pneu_radial_largo");
            float strongIdeal = TestGarage.Run(strong, TestGarage.Velopark, RaceDistance.M201).elapsedTime;
            strong.tune.tirePressurePsi *= 1.3f;
            float strongFirm = TestGarage.Run(strong, TestGarage.Velopark, RaceDistance.M201).elapsedTime;
            Assert.Greater(strongFirm, strongIdeal, "Carro forte precisa da aderência: fora do ideal patina mais");

            VehicleSpec soft = CarPhysicsCalculator.BuildSpec(TestGarage.Build("fusqueta_1600", "pneu_radial"), TestGarage.Velopark);
            CarBuild lowBuild = TestGarage.Build("fusqueta_1600", "pneu_radial");
            lowBuild.tune.tirePressurePsi *= 0.7f;
            VehicleSpec low = CarPhysicsCalculator.BuildSpec(lowBuild, TestGarage.Velopark);
            Assert.Greater(low.rollingResistance, soft.rollingResistance, "Pneu murcho arrasta mais");
        }

        [Test]
        public void ColdSlicks_AreSlowerThanSlicksInTheGreenZone()
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(TestGarage.GolzeraTurbo(1.8f, true, "pneu_slick"), TestGarage.Velopark);
            RunResult cold = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, new RunOptions { tireTemp01 = 0f });
            RunResult ideal = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, new RunOptions { tireTemp01 = 0.7f });
            RunResult cooked = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, new RunOptions { tireTemp01 = 1f });

            Assert.Greater(cold.time60ft, ideal.time60ft + 0.15f);
            Assert.Greater(cooked.time60ft, ideal.time60ft);
        }

        [Test]
        public void WrongTirePressure_CostsGrip()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.8f, true, "pneu_slick");
            float ideal = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark).muPeak;
            build.tune.tirePressurePsi = 32f;
            float overinflated = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark).muPeak;
            Assert.Less(overinflated, ideal * 0.8f);
        }

        // -------------------------------------------------- peças erradas: câmbio

        [Test]
        public void LongGearing_In201_IsSlower_AndGetsFlagged()
        {
            // Com radial: no pneu de rua o carro patina com o pé no fundo, e aí a relação longa até
            // ajuda (a roda tem menos força para destracionar).
            CarBuild tuned = TestGarage.Build("kadettao_gsi", "cambio_forjado", "pneu_radial");
            CarBuild tooLong = TestGarage.Build("kadettao_gsi", "cambio_forjado", "pneu_radial");
            tooLong.tune.finalDrive = tuned.car.gearbox.finalDrive * 0.62f;

            PerformanceSummary tunedSummary = CarPhysicsCalculator.Evaluate(tuned, TestGarage.Velopark, RaceDistance.M201);
            PerformanceSummary longSummary = CarPhysicsCalculator.Evaluate(tooLong, TestGarage.Velopark, RaceDistance.M201);

            Assert.Greater(longSummary.predictedRun.elapsedTime, tunedSummary.predictedRun.elapsedTime + 0.4f);
            Assert.IsTrue(TestGarage.HasWarning(longSummary, BuildWarningType.CambioLongo));
            Assert.IsFalse(TestGarage.HasWarning(tunedSummary, BuildWarningType.CambioLongo));
        }

        [Test]
        public void StockGearbox_DoesNotAllowCustomRatios()
        {
            CarBuild build = TestGarage.Build("kadettao_gsi");
            build.tune.finalDrive = 6f;
            build.tune.gearRatios[0] = 5f;
            TuningRules.ClampTune(build);
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, null);
            Assert.AreEqual(build.car.gearbox.finalDrive, spec.finalDrive, 0.0001f);
            Assert.AreEqual(build.car.gearbox.gearRatios[0], spec.gearRatios[0], 0.0001f);
        }

        // ---------------------------------------------------------- combustíveis

        private static CarBuild FuelTestCar(FuelType fuel)
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap", "miolo_forjado_pro", "injecao_programavel_pro",
                "turbina_media", "cambio_engate_rapido", "suspensao_drag", "pneu_slick");
            build.fuel = fuel;
            build.tune.boostBar = 1.0f;
            build.tune.twoStepRpm = 5000f;
            return build;
        }

        [Test]
        public void Fuels_PowerGain_FollowsTheDesign()
        {
            float gasoline = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(FuelTestCar(FuelType.GasolinaPremium), null)).peakPowerCv;
            float ethanol = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(FuelTestCar(FuelType.Etanol), null)).peakPowerCv;
            float methanol = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(FuelTestCar(FuelType.Metanol), null)).peakPowerCv;
            float nitro = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(FuelTestCar(FuelType.Nitrometano), null)).peakPowerCv;

            // +5%, +10% e +45% de base, mais o ar mais frio no turbo (o álcool tira parte do calor da compressão).
            Assert.That(ethanol / gasoline, Is.InRange(1.05f, 1.12f));
            Assert.That(methanol / gasoline, Is.InRange(1.10f, 1.22f));
            Assert.That(nitro / gasoline, Is.InRange(1.45f, 1.60f));
        }

        [Test]
        public void Fuels_OnNaturallyAspiratedEngine_GiveExactlyTheBaseGain()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap", "injecao_programavel_pro");
            build.fuel = FuelType.GasolinaPremium;
            float gasoline = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(build, null)).peakPowerCv;
            build.fuel = FuelType.Etanol;
            float ethanol = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(build, null)).peakPowerCv;
            build.fuel = FuelType.Nitrometano;
            float nitro = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(build, null)).peakPowerCv;
            Assert.AreEqual(1.05f, ethanol / gasoline, 0.005f);
            Assert.AreEqual(1.45f, nitro / gasoline, 0.005f);
        }

        [Test]
        public void Fuels_WearAndRisk_GrowFromGasolineToNitro()
        {
            float previousWear = 0f;
            foreach (FuelType fuel in new[] { FuelType.GasolinaPremium, FuelType.Etanol, FuelType.Metanol, FuelType.Nitrometano })
            {
                CarBuild build = FuelTestCar(fuel);
                build.tune.boostBar = 0.8f; // sem detonação em nenhum combustível
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
                RunResult run = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, RunOptions.Prediction());
                float wear = CarPhysicsCalculator.ComputeWear(spec, run).wearBySlot[(int)PartSlot.Pistoes];
                Assert.Greater(wear, previousWear, "Desgaste com " + fuel);
                previousWear = wear;
            }

            VehicleSpec nitroSpec = CarPhysicsCalculator.BuildSpec(FuelTestCar(FuelType.Nitrometano), TestGarage.Velopark);
            BreakdownReport nitroRisk = CarPhysicsCalculator.EstimateBreakdown(nitroSpec, RaceDistance.M201);
            VehicleSpec ethanolSpec = CarPhysicsCalculator.BuildSpec(FuelTestCar(FuelType.Etanol), TestGarage.Velopark);
            BreakdownReport ethanolRisk = CarPhysicsCalculator.EstimateBreakdown(ethanolSpec, RaceDistance.M201);

            Assert.Greater(nitroRisk.fuelRisk, 0.04f, "Nitrometano tem risco próprio alto mesmo com tudo forjado");
            Assert.Less(ethanolRisk.totalRisk, 0.01f);
        }

        [Test]
        public void Methanol_WithStockInjection_RunsLean_AndLosesPower()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap");
            float gasoline = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(build, null)).peakPowerCv;
            build.fuel = FuelType.Metanol;
            PerformanceSummary methanol = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M201);

            Assert.Less(methanol.dyno.peakPowerCv, gasoline);
            Assert.IsTrue(TestGarage.HasWarning(methanol, BuildWarningType.BicosInsuficientes));
            Assert.IsTrue(TestGarage.HasWarning(methanol, BuildWarningType.CombustivelExigeInjecao));
        }

        // ---------------------------------------------------------------- pistas

        [Test]
        public void Altitude_HurtsNaturallyAspirated_MoreThanTurbo()
        {
            TrackData curitiba = TestGarage.Track("curitiba_aic");
            float naSea = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(TestGarage.Build("kadettao_gsi"), TestGarage.Velopark)).peakPowerCv;
            float naHigh = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(TestGarage.Build("kadettao_gsi"), curitiba)).peakPowerCv;
            float turboSea = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(TestGarage.Build("lancerao_evo"), TestGarage.Velopark)).peakPowerCv;
            float turboHigh = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(TestGarage.Build("lancerao_evo"), curitiba)).peakPowerCv;

            float naLoss = 1f - naHigh / naSea;
            float turboLoss = 1f - turboHigh / turboSea;
            Assert.That(naLoss, Is.InRange(0.06f, 0.12f));
            Assert.Less(turboLoss, naLoss * 0.6f);
        }

        [Test]
        public void NoPrep_KillsTheSlickAdvantage_AndRewardsSuspension()
        {
            TrackData reta = TestGarage.Track("reta_011");
            CarBuild stockSuspension = OpalaoSlick("suspensao_original");
            CarBuild dragSuspension = OpalaoSlick("suspensao_drag");

            float vht = TestGarage.Run(stockSuspension, TestGarage.Velopark, RaceDistance.M201).time60ft;
            float noPrep = TestGarage.Run(stockSuspension, reta, RaceDistance.M201).time60ft;
            float noPrepDrag = TestGarage.Run(dragSuspension, reta, RaceDistance.M201).time60ft;

            Assert.Greater(noPrep, vht + 0.25f, "Sem tratamento o slick perde muita aderência");
            Assert.Less(noPrepDrag, noPrep - 0.08f, "Suspensão drag ajuda na pista irregular");

            PerformanceSummary summary = CarPhysicsCalculator.Evaluate(stockSuspension, reta, RaceDistance.M201);
            Assert.IsTrue(TestGarage.HasWarning(summary, BuildWarningType.SuspensaoNoPrep));
        }

        private static CarBuild OpalaoSlick(string suspensionId)
        {
            CarBuild build = TestGarage.Build("opalao_4100", "miolo_forjado", "injecao_programavel",
                "turbina_grande_roletada", "wastegate_60", "cambio_forjado", "pneu_slick", "embreagem_ceramica", suspensionId);
            build.fuel = FuelType.Etanol;
            build.tune.boostBar = 1.5f;
            build.tune.twoStepRpm = 3500f;
            return build;
        }

        [Test]
        public void TrackGrip_OrdersTheOfficialTracks()
        {
            CarBuild build = OpalaoSlick("suspensao_rosca");
            float velopark = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark).muPeak;
            float interlagos = CarPhysicsCalculator.BuildSpec(build, TestGarage.Track("interlagos")).muPeak;
            float londrina = CarPhysicsCalculator.BuildSpec(build, TestGarage.Track("londrina")).muPeak;
            float reta = CarPhysicsCalculator.BuildSpec(build, TestGarage.Track("reta_011")).muPeak;
            Assert.Greater(velopark, interlagos);
            Assert.Greater(interlagos, londrina);
            Assert.Greater(londrina, reta);
        }

        // ---------------------------------------------------- quebra e desgaste

        [Test]
        public void SameSeed_GivesTheSameRun()
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(TestGarage.GolzeraTurbo(1.8f, false), TestGarage.Velopark);
            RunResult a = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, RunOptions.Race(1234, 0.5f));
            RunResult b = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, RunOptions.Race(1234, 0.5f));
            Assert.AreEqual(a.finished, b.finished);
            Assert.AreEqual(a.failure, b.failure);
            Assert.AreEqual(a.elapsedTime, b.elapsedTime, 0f);
            Assert.AreEqual(a.failureDistanceM, b.failureDistanceM, 0f);
        }

        [Test]
        public void SimulatedBreakFrequency_MatchesTheEstimatedRisk()
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(TestGarage.GolzeraTurbo(1.8f, false), TestGarage.Velopark);
            float estimated = CarPhysicsCalculator.EstimateBreakdown(spec, RaceDistance.M201).totalRisk;

            const int runs = 400;
            int broken = 0;
            for (int seed = 1; seed <= runs; seed++)
            {
                RunResult run = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, RunOptions.Race(seed, -1f));
                if (run.IsDnf)
                {
                    broken++;
                    Assert.AreNotEqual(FailureType.None, run.failure);
                    Assert.Less(run.failureDistanceM, RaceDistance.M201.Meters());
                }
            }

            Assert.AreEqual(estimated, broken / (float)runs, 0.08f);
        }

        [Test]
        public void Prediction_NeverBreaks()
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(TestGarage.GolzeraTurbo(2.4f, false), TestGarage.Velopark);
            RunResult run = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, RunOptions.Prediction());
            Assert.IsTrue(run.finished);
        }

        [Test]
        public void Wear_IsApplied_AndBreakingZeroesThePart()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.4f, true);
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            RunResult run = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, RunOptions.Prediction());
            WearReport wear = CarPhysicsCalculator.ComputeWear(spec, run);

            build.ApplyWear(wear.wearBySlot, wear.failure);
            Assert.Less(build.GetCondition(PartSlot.Pistoes), 1f);
            Assert.Less(build.GetCondition(PartSlot.Pneus), 1f);
            Assert.Greater(build.GetCondition(PartSlot.Pistoes), 0.95f, "Uma puxada normal gasta pouco");
            Assert.Greater(build.GetTotalRepairCost(), 0);

            build.ApplyWear(null, FailureType.BielaQuebrada);
            Assert.AreEqual(0f, build.GetCondition(PartSlot.Bielas), 0f);
            Assert.IsTrue(build.HasBrokenPart);

            string reason;
            Assert.IsFalse(CategoryRules.CanEnter(build, TestGarage.Velopark, RaceDistance.M201, RaceCategory.DTR, out reason));
            build.RepairAll();
            Assert.IsTrue(CategoryRules.CanEnter(build, TestGarage.Velopark, RaceDistance.M201, RaceCategory.DTR, out reason), reason);
        }

        [Test]
        public void WornEngine_MakesLessPower_AndBreaksMoreEasily()
        {
            CarBuild fresh = TestGarage.GolzeraTurbo(1.6f, false);
            CarBuild worn = TestGarage.GolzeraTurbo(1.6f, false);
            worn.SetCondition(PartSlot.Pistoes, 0.3f);
            worn.SetCondition(PartSlot.Bielas, 0.3f);

            VehicleSpec freshSpec = CarPhysicsCalculator.BuildSpec(fresh, TestGarage.Velopark);
            VehicleSpec wornSpec = CarPhysicsCalculator.BuildSpec(worn, TestGarage.Velopark);
            Assert.Less(wornSpec.dynoPeakPowerCv, freshSpec.dynoPeakPowerCv);
            Assert.Greater(CarPhysicsCalculator.EstimateBreakdown(wornSpec, RaceDistance.M201).engineRisk,
                CarPhysicsCalculator.EstimateBreakdown(freshSpec, RaceDistance.M201).engineRisk * 1.5f);
        }

        [Test]
        public void WornForgedInternals_StartToBreak()
        {
            CarBuild fresh = TestGarage.GolzeraTurbo(2.2f, true);
            CarBuild worn = TestGarage.GolzeraTurbo(2.2f, true);
            worn.SetCondition(PartSlot.Pistoes, 0.1f);
            worn.SetCondition(PartSlot.Bielas, 0.1f);

            float freshRisk = CarPhysicsCalculator.EstimateBreakdown(CarPhysicsCalculator.BuildSpec(fresh, TestGarage.Velopark), RaceDistance.M201).torqueRisk;
            float wornRisk = CarPhysicsCalculator.EstimateBreakdown(CarPhysicsCalculator.BuildSpec(worn, TestGarage.Velopark), RaceDistance.M201).torqueRisk;
            Assert.Less(freshRisk, 0.01f, "Forjado novo a 2,2 bar continua seguro");
            Assert.Greater(wornRisk, 0.05f, "Forjado no fim da vida não pode ser imortal");
        }

        [Test]
        public void Predictions_HaveNoSymptoms_AndRealRunsWarnBeforeBreaking()
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(TestGarage.GolzeraTurbo(1.8f, false), TestGarage.Velopark);
            RunResult prediction = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, RunOptions.Prediction());
            Assert.AreEqual(0, prediction.state.symptomLevel);
            Assert.AreEqual(0f, prediction.state.Distress, 0f);

            int broken = 0;
            for (int seed = 1; seed <= 200; seed++)
            {
                RunResult run = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, RunOptions.Race(seed, -1f));
                if (!run.IsDnf) continue;
                broken++;
                Assert.GreaterOrEqual(run.state.symptomLevel, 1, "Semente " + seed + " quebrou sem sintoma");
            }

            Assert.Greater(broken, 20);
        }

        [Test]
        public void WornTurbo_SpoolsSlower_AndCanBlow()
        {
            CarBuild fresh = TestGarage.GolzeraTurbo(1.8f, true);
            CarBuild worn = TestGarage.GolzeraTurbo(1.8f, true);
            worn.SetCondition(PartSlot.Turbina, 0.1f);

            VehicleSpec freshSpec = CarPhysicsCalculator.BuildSpec(fresh, TestGarage.Velopark);
            VehicleSpec wornSpec = CarPhysicsCalculator.BuildSpec(worn, TestGarage.Velopark);
            Assert.Greater(wornSpec.spoolTimeSec, freshSpec.spoolTimeSec);
            Assert.Less(wornSpec.turboFlowCapCv, freshSpec.turboFlowCapCv);

            BreakdownReport freshRisk = CarPhysicsCalculator.EstimateBreakdown(freshSpec, RaceDistance.M201);
            BreakdownReport wornRisk = CarPhysicsCalculator.EstimateBreakdown(wornSpec, RaceDistance.M201);
            Assert.AreEqual(0f, freshRisk.turboRisk, 0f);
            Assert.Greater(wornRisk.turboRisk, 0.10f);
            Assert.AreEqual(FailureType.TurbinaEstourou, wornRisk.mostLikelyFailure);

            worn.ApplyWear(null, FailureType.TurbinaEstourou);
            Assert.AreEqual(0f, worn.GetCondition(PartSlot.Turbina), 0f);
        }

        [Test]
        public void WornInjection_LeansTheMixture_AndKnocksOnTheEdge()
        {
            CarBuild fresh = TestGarage.GolzeraTurbo(1.0f, true);
            fresh.fuel = FuelType.GasolinaPremium;
            fresh.tune.ignitionTimingDeg = 0f;
            CarBuild worn = fresh.Clone();
            worn.SetCondition(PartSlot.Bicos, 0.1f);

            PerformanceSummary freshSummary = CarPhysicsCalculator.Evaluate(fresh, TestGarage.Velopark, RaceDistance.M201);
            PerformanceSummary wornSummary = CarPhysicsCalculator.Evaluate(worn, TestGarage.Velopark, RaceDistance.M201);
            Assert.Less(freshSummary.breakdown.knockRisk, 0.005f);
            // Bico gasto empobrece e passa da faixa de detonação leve: volta o risco de furar pistão.
            Assert.Greater(wornSummary.breakdown.knockRisk, 0.01f);
            Assert.Less(wornSummary.dyno.peakPowerCv, freshSummary.dyno.peakPowerCv);
            // Não é falta de vazão: não pode mandar trocar os bicos por maiores.
            Assert.IsFalse(TestGarage.HasWarning(wornSummary, BuildWarningType.BicosInsuficientes));
            Assert.IsTrue(TestGarage.HasWarning(wornSummary, BuildWarningType.PecaGasta));
        }

        [Test]
        public void WornSuspension_LaunchesWorse()
        {
            // Dianteira com turbo: a suspensão é quem segura o peso na frente. Gasta, o pneu patina mais.
            CarBuild fresh = TestGarage.Build("golzera_quadrado_ap", "miolo_forjado", "injecao_programavel",
                "turbina_media", "cambio_forjado", "suspensao_rosca", "pneu_radial");
            fresh.fuel = FuelType.Etanol;
            fresh.tune.boostBar = 1.8f;
            fresh.tune.twoStepRpm = 4500f;
            CarBuild worn = fresh.Clone();
            worn.SetCondition(PartSlot.Suspensao, 0.1f);

            float freshSixty = TestGarage.Run(fresh, TestGarage.Velopark, RaceDistance.M201).time60ft;
            float wornSixty = TestGarage.Run(worn, TestGarage.Velopark, RaceDistance.M201).time60ft;
            Assert.Greater(wornSixty, freshSixty + 0.01f);
        }

        // ------------------------------------------------- paraquedas e frenagem

        [Test]
        public void Parachute_ShortensTheStop_AndIsRequiredForFastCars()
        {
            CarBuild build = TestGarage.Build("godzilla_gt_erre", "miolo_forjado", "cabecote_trabalhado",
                "injecao_programavel_pro", "turbina_grande_roletada", "wastegate_60", "cambio_forjado", "suspensao_drag", "pneu_slick",
                "embreagem_multidisco", "ignicao_capacitiva");
            build.fuel = FuelType.Etanol;
            build.tune.boostBar = 3.0f;
            BuildPresets.TuneClutch(build, TestGarage.Velopark, RaceDistance.M402);
            PerformanceSummary fast = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M402);
            PerformanceSummary slow = CarPhysicsCalculator.Evaluate(TestGarage.Build("fusqueta_1600"), TestGarage.Velopark, RaceDistance.M402);

            Assert.Greater(fast.predictedRun.trapSpeedKmh, 240f);
            Assert.IsTrue(fast.parachuteRequired);
            Assert.IsFalse(slow.parachuteRequired);

            float speed = fast.predictedRun.trapSpeedKmh / 3.6f;
            float withChute = CarPhysicsCalculator.ComputeStoppingDistanceM(fast.spec, speed, true);
            float withoutChute = CarPhysicsCalculator.ComputeStoppingDistanceM(fast.spec, speed, false);
            Assert.Less(withChute, withoutChute * 0.85f);

            // Sem a peça, a oficina avisa em vermelho; com ela, só informa.
            BuildWarning missing = fast.warnings.Find(w => w.type == BuildWarningType.ParaquedasObrigatorio);
            Assert.IsNotNull(missing);
            Assert.AreEqual(WarningSeverity.Critico, missing.severity);
            TestGarage.InstallAll(build, "paraquedas_arrancada");
            PerformanceSummary equipped = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M402);
            Assert.IsTrue(equipped.spec.hasParachute);
            Assert.AreEqual(WarningSeverity.Info, equipped.warnings.Find(w => w.type == BuildWarningType.ParaquedasObrigatorio).severity);
        }

        [Test]
        public void Parachute_OnlyOpensIfInstalled()
        {
            CarBuild build = TestGarage.Build("kadettao_gsi");
            VehicleSpec bare = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            RunResult bareRun = CarPhysicsCalculator.SimulateRun(bare, RaceDistance.M201, DriverProfile.Ideal(), RunOptions.Prediction());
            CarPhysicsCalculator.Step(bare, bareRun.state, new DriverInput { brake = 1f, parachute = true }, PhysicsConstants.FixedDt);
            Assert.IsFalse(bareRun.state.parachuteDeployed);

            TestGarage.InstallAll(build, "paraquedas_arrancada");
            VehicleSpec equipped = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            RunResult run = CarPhysicsCalculator.SimulateRun(equipped, RaceDistance.M201, DriverProfile.Ideal(), RunOptions.Prediction());
            CarPhysicsCalculator.Step(equipped, run.state, new DriverInput { brake = 1f, parachute = true }, PhysicsConstants.FixedDt);
            Assert.IsTrue(run.state.parachuteDeployed);
        }

        // ------------------------------------------------- uso em tempo real (Etapa 2)

        // ------------------------------------------------------- pressão de largada

        [Test]
        public void LaunchBoost_NeedsTurboAndProgrammableInjection()
        {
            Assert.IsFalse(TuningRules.GetLimits(TestGarage.Build("golzera_quadrado_ap", "injecao_programavel")).canEditLaunchBoost,
                "Aspirado não tem pressão para regular");
            Assert.IsFalse(TuningRules.GetLimits(TestGarage.Build("golzera_quadrado_ap", "turbina_media")).canEditLaunchBoost,
                "Turbina sem injeção programável fica na mola da válvula");
            TuneLimits evo = TuningRules.GetLimits(TestGarage.Build("lancerao_evo"));
            Assert.IsFalse(evo.canEditLaunchBoost, "Launch control de fábrica segura o giro, mas não fixa a pressão");

            TuneLimits programmable = TuningRules.GetLimits(TestGarage.GolzeraTurbo(1.2f, true));
            Assert.IsTrue(programmable.hasTwoStep);
            Assert.IsTrue(programmable.canEditLaunchBoost);
        }

        [Test]
        public void LaunchBoost_FollowsTheMap_UntilThePlayerLowersIt()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            TuningRules.ClampTune(build);
            Assert.AreEqual(0f, build.tune.launchBoostBar, "De fábrica a pressão de largada é a do mapa");
            Assert.AreEqual(1.2f, build.tune.EffectiveLaunchBoostBar, 1e-4f);

            build.tune.launchBoostBar = 0.7f;
            build.tune.boostBar = 1.5f;
            TuningRules.ClampTune(build);
            Assert.AreEqual(0.7f, build.tune.EffectiveLaunchBoostBar, 1e-4f, "Mexer no mapa não apaga a pressão de largada");

            build.tune.launchBoostBar = 2.0f;
            TuningRules.ClampTune(build);
            Assert.AreEqual(0f, build.tune.launchBoostBar, "Nunca passa da pressão do mapa: vira \"cheia\"");
            Assert.AreEqual(1.5f, build.tune.EffectiveLaunchBoostBar, 1e-4f);
        }

        [Test]
        public void LaunchBoost_HoldsOnTheLine_ThenRampsToTheMapPressure()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.8f, true, "pneu_slick");
            build.tune.launchBoostBar = 0.6f;
            TuningRules.ClampTune(build);
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            Assert.IsTrue(spec.hasLaunchBoost);
            Assert.AreEqual(0.6f, spec.launchBoostBar, 1e-4f);

            RunState state = CarPhysicsCalculator.CreateRunState(spec, RaceDistance.M201, RunOptions.Prediction());
            float dt = PhysicsConstants.FixedDt;
            var staged = new DriverInput { throttle = 1f, twoStep = true };
            for (int i = 0; i < 480; i++) CarPhysicsCalculator.Step(spec, state, staged, dt);
            Assert.AreEqual(0.6f, state.boostBar, 0.03f, "No two-step a turbina enche até a pressão de largada");

            CarPhysicsCalculator.Step(spec, state, new DriverInput { throttle = 1f, twoStep = true, launch = true }, dt);
            float maxEarly = 0f, maxLater = 0f, worstOverRamp = float.MinValue;
            for (int i = 0; i < 6000 && !state.finished; i++)
            {
                var input = new DriverInput { throttle = 1f, shiftUp = CarPhysicsCalculator.ShouldShiftUp(spec, state) };
                CarPhysicsCalculator.Step(spec, state, input, dt);
                if (state.gear == 1)
                {
                    float ramp = Mathf.Lerp(0.6f, spec.targetBoostBar, state.time / spec.launchBoostRampSec);
                    worstOverRamp = Mathf.Max(worstOverRamp, state.boostBar - ramp);
                    if (state.time < 0.1f) maxEarly = Mathf.Max(maxEarly, state.boostBar);
                }
                else maxLater = Mathf.Max(maxLater, state.boostBar);
            }

            Assert.LessOrEqual(maxEarly, 0.6f + 0.1f, "Logo depois de soltar a pressão ainda é a de largada");
            Assert.LessOrEqual(worstOverRamp, 0.01f, "Na 1ª a pressão não passa da rampa até a do mapa");
            Assert.Greater(maxLater, 1.6f, "Da 2ª em diante vale a pressão do mapa");
        }

        [Test]
        public void LowerLaunchBoost_TamesTheWheelspin_AndTheLaunchTuneFindsIt()
        {
            TrackData track = TestGarage.Velopark;

            // Opalão turbo de rua em radial: com a pressão cheia no two-step a embreagem passa mais
            // torque do que o pneu segura e ele patina a 1ª inteira.
            CarBuild tuned = BuildPresets.Create(TestGarage.Database, TestGarage.Database.GetCar("opalao_4100"), CarPrep.TurboDeRua,
                EventClass.Livre, track);
            CarBuild full = tuned.Clone();
            full.tune.launchBoostBar = 0f;
            full.tune.launchBoostRampSec = 0f;
            TuningRules.ClampTune(full);
            Assert.Less(tuned.tune.EffectiveLaunchBoostBar, full.tune.EffectiveLaunchBoostBar, "O acerto de largada baixa a pressão de quem patina");

            RunResult a = TestGarage.Run(full, track, RaceDistance.M201);
            RunResult b = TestGarage.Run(tuned, track, RaceDistance.M201);
            Assert.Less(b.state.spinTime, a.state.spinTime, "Menos pressão na largada, menos patinação");
            Assert.Less(b.elapsedTime, a.elapsedTime);

            // Com aderência sobrando (Fusqueta turbo de rua, motor sobre a tração), a pressão de largada fica cheia.
            CarBuild grippy = BuildPresets.Create(TestGarage.Database, TestGarage.Database.GetCar("fusqueta_1600"), CarPrep.TurboDeRua);
            grippy.tune.launchBoostBar = 0.4f;
            BuildPresets.TuneLaunch(grippy, track);
            Assert.AreEqual(0f, grippy.tune.launchBoostBar, "Quem não patina larga com a pressão cheia");
        }

        [Test]
        public void TunedTwoStep_BeatsLaunchingWithAnEmptyTurbo_OnAStrongRearDriveCar()
        {
            // Antes da rampa da pressão de largada, largar sem two-step (turbina vazia) ganhava de
            // qualquer acerto do two-step nos carros que patinam. O Dodjão turbo forte perdia 0,2 s.
            TrackData track = TestGarage.Velopark;
            CarBuild build = BuildPresets.Create(TestGarage.Database, TestGarage.Database.GetCar("dodjao_charger"), CarPrep.TurboForte);
            BuildPresets.TuneLaunch(build, track);
            Assert.Greater(build.tune.launchBoostBar, 0f, "Patina com a pressão cheia: o acerto baixa a pressão de largada");

            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            float noTwoStepRpm, gain;
            bool better = CarPhysicsCalculator.LaunchesBetterWithoutTwoStep(spec, DriverProfile.Ideal(), RaceDistance.M201, -1f,
                spec.twoStepRpm, 0f, out noTwoStepRpm, out gain);
            // Com o pneu no limite (patinar custa caro), o acerto larga com pouca pressão e deixa a rampa
            // encher: fica perto da turbina vazia, mas nunca pior que ela.
            Assert.IsFalse(better, "Com a largada acertada o two-step tem que valer a peça");
            Assert.LessOrEqual(gain, 0f, "E não perde para largar com a turbina vazia");
        }

        [Test]
        public void InstallingTheProgrammableInjection_TunesTheLaunchForTheReferenceTrack()
        {
            // Carburado de fábrica: a injeção programável pede a conversão antes.
            CarBuild build = TestGarage.Build("golzera_quadrado_ap", InductionRules.ConversionId, "turbina_media", "miolo_forjado",
                "cambio_forjado");
            build.tune.boostBar = 1.6f;
            var workshop = new TuningManager(TestGarage.Database, build, null, TestGarage.Velopark, RaceDistance.M201);
            float genericTwoStep = Mathf.Round(build.car.engine.redlineRpm * 0.65f / 100f) * 100f;

            CarBuild expected = build.Clone();
            string reason;
            Assert.IsTrue(workshop.BuyOrInstall(TestGarage.Database.GetPart("modulo_ft300"), out reason), reason);
            TestGarage.InstallAll(expected, "modulo_ft300");
            CarPhysicsCalculator.RefreshDefaultEcuMap(expected, true);
            BuildPresets.TuneLaunch(expected, TestGarage.Velopark);

            Assert.AreEqual(expected.tune.twoStepRpm, build.tune.twoStepRpm, 1f, "Sai com o giro do acerto de largada");
            Assert.AreEqual(expected.tune.launchBoostBar, build.tune.launchBoostBar, 1e-4f);
            Assert.AreNotEqual(genericTwoStep, build.tune.twoStepRpm, "Não fica no giro genérico de 65% do corte");
        }

        [Test]
        public void Step_DrivenManually_StagesLaunchesShiftsAndFinishes()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            TestGarage.InstallAll(build, "paraquedas_arrancada");
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            RunState state = CarPhysicsCalculator.CreateRunState(spec, RaceDistance.M201, RunOptions.Prediction());
            float dt = PhysicsConstants.FixedDt;

            // Alinhado, segurando o two-step: o giro trava no corte de largada e a turbina enche.
            var staged = new DriverInput { throttle = 1f, twoStep = true };
            for (int i = 0; i < 240; i++) CarPhysicsCalculator.Step(spec, state, staged, dt);
            Assert.IsFalse(state.launched);
            Assert.IsTrue(state.twoStepActive);
            Assert.AreEqual(spec.twoStepRpm, state.rpm, 1f);
            Assert.Greater(state.boostBar, 0.3f);
            Assert.AreEqual(0f, state.distanceM, 0f);

            // Larga e troca sempre que a shift light acender.
            CarPhysicsCalculator.Step(spec, state, new DriverInput { throttle = 1f, launch = true }, dt);
            Assert.IsTrue(state.launched);
            for (int i = 0; i < 6000 && !state.finished; i++)
            {
                var input = new DriverInput { throttle = 1f, shiftUp = CarPhysicsCalculator.ShouldShiftUp(spec, state) };
                CarPhysicsCalculator.Step(spec, state, input, dt);
            }

            Assert.IsTrue(state.finished);
            Assert.Greater(state.gear, 2);
            Assert.Greater(state.time60ft, 0f);
            Assert.AreEqual(state.finishTime, state.time201, 0.0001f);

            // Depois da chegada: freio + paraquedas param o carro.
            float speedAtFinish = state.speedMs;
            for (int i = 0; i < 6000 && state.speedMs > 0.1f; i++)
                CarPhysicsCalculator.Step(spec, state, new DriverInput { brake = 1f, parachute = true }, dt);
            Assert.IsTrue(state.parachuteDeployed);
            Assert.Less(state.speedMs, speedAtFinish * 0.05f);
        }

        [Test]
        public void NeverShifting_HitsTheLimiter_AndIsSlower()
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(TestGarage.Build("kadettao_gsi"), TestGarage.Velopark);
            RunResult auto = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, RunOptions.Prediction());

            RunState state = CarPhysicsCalculator.CreateRunState(spec, RaceDistance.M201, RunOptions.Prediction());
            CarPhysicsCalculator.Step(spec, state, new DriverInput { throttle = 0.6f }, PhysicsConstants.FixedDt);
            CarPhysicsCalculator.Step(spec, state, new DriverInput { throttle = 1f, launch = true }, PhysicsConstants.FixedDt);
            for (int i = 0; i < 6000 && !state.finished; i++)
                CarPhysicsCalculator.Step(spec, state, new DriverInput { throttle = 1f }, PhysicsConstants.FixedDt);

            Assert.IsTrue(state.finished);
            Assert.AreEqual(1, state.gear);
            Assert.Greater(state.limiterTime, 1f);
            Assert.Greater(state.finishTime, auto.elapsedTime + 2f);
        }

        // ------------------------------------------------------ largada e embreagem

        /// <summary>Opalão turbo de rua no slick, com a embreagem pedida: tração sobrando na largada.</summary>
        private static VehicleSpec GrippyTurboOpala(string clutchId = "embreagem_ceramica")
        {
            CarBuild build = BuildPresets.Create(TestGarage.Database, TestGarage.Database.GetCar("opalao_4100"), CarPrep.TurboDeRua);
            build.Install(TestGarage.Database.GetPart("pneu_slick"));
            build.Install(TestGarage.Database.GetPart(clutchId));
            TuningRules.ClampTune(build);
            return CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
        }

        private static RunResult LaunchAt(VehicleSpec spec, float launchRpm)
        {
            DriverProfile driver = DriverProfile.Ideal();
            driver.launchRpm = launchRpm;
            return CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, driver, RunOptions.Prediction());
        }

        /// <summary>Roda a largada passo a passo até <paramref name="untilSec"/> depois de soltar.</summary>
        private static RunState LaunchTrace(VehicleSpec spec, float launchRpm, float untilSec, System.Action<RunState> eachStep = null)
        {
            spec.twoStepRpm = launchRpm;
            RunState st = CarPhysicsCalculator.CreateRunState(spec, RaceDistance.M201, RunOptions.Prediction());
            DriverProfile driver = DriverProfile.Ideal();
            for (int i = 0; i < 20000 && (!st.launched || st.time < untilSec); i++)
            {
                DriverInput input = CarPhysicsCalculator.ComputeAutoInput(spec, st, driver, launchRpm);
                CarPhysicsCalculator.Step(spec, st, input, PhysicsConstants.FixedDt);
                if (st.launched && eachStep != null) eachStep(st);
            }

            return st;
        }

        [Test]
        public void MoreLaunchBoost_WithGripToSpare_GivesABetter60Feet()
        {
            VehicleSpec spec = GrippyTurboOpala();
            Assert.IsTrue(spec.hasTwoStep && spec.hasLaunchBoost);

            float previous = float.MaxValue;
            foreach (float launchBoost in new[] { 0.4f, 0.5f, 0.8f })
            {
                spec.launchBoostBar = launchBoost;
                RunResult run = LaunchAt(spec, 3000f);
                Assert.Less(run.state.spinTime, 0.05f, "No slick este carro não patina");
                Assert.Less(run.time60ft, previous - 0.01f, "Mais pressão no two-step, mais força na saída: " + launchBoost + " bar");
                previous = run.time60ft;
            }
        }

        [Test]
        public void TwoStep_HoldsTheEngineRpm_WhileTheClutchSlips()
        {
            // A original pega macio (a cerâmica gruda e puxa o giro para baixo de propósito).
            VehicleSpec spec = GrippyTurboOpala("embreagem_original");
            spec.launchBoostBar = 0.6f;
            float lowest = float.MaxValue;
            LaunchTrace(spec, 3000f, 0.4f, st => lowest = Mathf.Min(lowest, st.rpm));
            // A embreagem vai fechando e puxa o giro um pouco, mas o motor não "morre" para a lenta.
            Assert.Greater(lowest, 0.8f * 3000f, "Com pressão no two-step o motor fica perto do giro de largada");
        }

        [Test]
        public void LaunchShock_GrowsWithGrip_AndWithTheLaunchRpm()
        {
            CarBuild street = TestGarage.Build("opalao_4100");
            CarBuild slick = TestGarage.Build("opalao_4100", "pneu_slick");
            VehicleSpec streetSpec = CarPhysicsCalculator.BuildSpec(street, TestGarage.Velopark);
            VehicleSpec slickSpec = CarPhysicsCalculator.BuildSpec(slick, TestGarage.Velopark);

            float streetStress = LaunchTrace(streetSpec, 2500f, 0.1f).peakGearboxStress;
            float slickStress = LaunchTrace(slickSpec, 2500f, 0.1f).peakGearboxStress;
            Assert.Greater(slickStress, streetStress + 0.05f, "Slick segura mais o tranco: o câmbio sente mais");

            Assert.AreEqual(2f * CarPhysicsCalculator.LaunchShockTorqueKgfm(slickSpec, 2000f, 0f),
                CarPhysicsCalculator.LaunchShockTorqueKgfm(slickSpec, 4000f, 0f), 0.01f, "O tranco sobe com o giro de largada");
        }

        [Test]
        public void CeramicClutch_GrabsHarder_MoreLaunchAndMoreShock_OnSlicks()
        {
            // Cada embreagem com o two-step regulado para ela: a cerâmica gruda e quer giro mais baixo.
            RunResult[] runs = new RunResult[2];
            VehicleSpec[] specs = new VehicleSpec[2];
            string[] clutches = { "embreagem_original", "embreagem_ceramica" };
            for (int i = 0; i < 2; i++)
            {
                CarBuild build = BuildPresets.Create(TestGarage.Database, TestGarage.Database.GetCar("opalao_4100"), CarPrep.TurboDeRua);
                build.Install(TestGarage.Database.GetPart("pneu_slick"));
                build.Install(TestGarage.Database.GetPart(clutches[i]));
                BuildPresets.TuneLaunch(build, TestGarage.Velopark);
                specs[i] = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
                runs[i] = TestGarage.Run(build, TestGarage.Velopark, RaceDistance.M201);
            }

            Assert.Greater(specs[1].clutchGrab, specs[0].clutchGrab);
            Assert.Less(runs[1].time60ft, runs[0].time60ft, "A cerâmica gruda: sai mais forte no slick");
            Assert.Greater(LaunchTrace(specs[1], 3000f, 0.1f).peakGearboxStress, LaunchTrace(specs[0], 3000f, 0.1f).peakGearboxStress,
                "E dá mais tranco no câmbio");
        }

        [Test]
        public void SlipperClutch_OnlyPaysOff_WhenTunedForTheCarAndTrack()
        {
            // Dodjão de fábrica em pneu de rua: força de sobra para o pneu.
            CarBuild original = TestGarage.Build("dodjao_charger");
            CarBuild factory = TestGarage.Build("dodjao_charger", "embreagem_multidisco");
            CarBuild tuned = factory.Clone();
            Assert.IsTrue(BuildPresets.TuneClutch(tuned, TestGarage.Velopark));
            Assert.IsFalse(BuildPresets.TuneClutch(original, TestGarage.Velopark), "Só a deslizante tem regulagem");

            float a = TestGarage.Run(original, TestGarage.Velopark, RaceDistance.M201).elapsedTime;
            float b = TestGarage.Run(factory, TestGarage.Velopark, RaceDistance.M201).elapsedTime;
            float c = TestGarage.Run(tuned, TestGarage.Velopark, RaceDistance.M201).elapsedTime;
            Assert.Less(c, a - 0.1f, "Acertada, ela patina na saída o que o pneu de rua pede");
            Assert.Less(c, b - 0.1f, "No ajuste de fábrica ela não rende");
            Assert.IsTrue(TestGarage.HasWarning(CarPhysicsCalculator.Evaluate(factory, TestGarage.Velopark, RaceDistance.M201),
                BuildWarningType.EmbreagemSemAcerto));

            // Golzera turbo (tração dianteira): acertada, ela patina de propósito nas marchas, sem esquentar a ponto de avisar.
            CarBuild golzera = BuildPresets.Create(TestGarage.Database, TestGarage.Database.GetCar("golzera_quadrado_ap"), CarPrep.TurboDeRua);
            Assert.AreEqual("embreagem_multidisco", golzera.GetPart(PartSlot.Embreagem).id);
            Assert.IsFalse(TestGarage.HasWarning(CarPhysicsCalculator.Evaluate(golzera, TestGarage.Velopark, RaceDistance.M201),
                BuildWarningType.EmbreagemPatinando));
        }

        [Test]
        public void ClutchCapacity_StockClutchSlipsBehindATurbo_AndTheCeramicHolds()
        {
            // Opalão turbo de rua: ~2× o torque de fábrica. A original segura 1,5×, a cerâmica 2,6×.
            CarBuild stockClutch = BuildPresets.Create(TestGarage.Database, TestGarage.Database.GetCar("opalao_4100"), CarPrep.TurboDeRua);
            stockClutch.Install(TestGarage.Database.GetPart("embreagem_original"));
            CarBuild ceramic = BuildPresets.Create(TestGarage.Database, TestGarage.Database.GetCar("opalao_4100"), CarPrep.TurboDeRua);
            Assert.AreEqual("embreagem_ceramica", ceramic.GetPart(PartSlot.Embreagem).id);

            PerformanceSummary slipping = CarPhysicsCalculator.Evaluate(stockClutch, TestGarage.Velopark, RaceDistance.M201);
            PerformanceSummary holding = CarPhysicsCalculator.Evaluate(ceramic, TestGarage.Velopark, RaceDistance.M201);
            Assert.Greater(slipping.predictedRun.state.clutchOverloadTime, 1f, "A original patina nas marchas");
            Assert.AreEqual(0f, holding.predictedRun.state.clutchOverloadTime, 1e-3f);
            Assert.Less(holding.predictedRun.elapsedTime, slipping.predictedRun.elapsedTime - 0.1f);
            Assert.IsTrue(TestGarage.HasWarning(slipping, BuildWarningType.EmbreagemPatinando));
            Assert.IsFalse(TestGarage.HasWarning(holding, BuildWarningType.EmbreagemPatinando));

            // Gasta, segura menos.
            ceramic.Install(TestGarage.Database.GetPart("embreagem_ceramica"), 0.4f);
            Assert.Less(CarPhysicsCalculator.BuildSpec(ceramic, TestGarage.Velopark).clutchCapacityKgfm,
                CarPhysicsCalculator.BuildSpec(stockClutch, TestGarage.Velopark).clutchCapacityKgfm * 2.6f / 1.5f - 1f);
        }

        [Test]
        public void SlippingTheWholeRun_HeatsTheClutch_AndItLosesGrip()
        {
            VehicleSpec spec = GrippyTurboOpala("embreagem_original");
            var st = new RunState();
            float cold = CarPhysicsCalculator.ClutchCapacityKgfm(spec, st, 3000f);
            st.clutchSlipEnergyKj = 60f;
            Assert.Greater(CarPhysicsCalculator.ClutchCapacityKgfm(spec, st, 3000f), cold * 0.9f, "Uma largada quase não pesa");
            st.clutchSlipEnergyKj = 400f;
            Assert.Less(CarPhysicsCalculator.ClutchCapacityKgfm(spec, st, 3000f), cold * 0.3f, "Patinar a puxada toda queima");
        }

        [Test]
        public void SlipperCounterweights_TightenWithRpm()
        {
            CarBuild build = TestGarage.Build("dodjao_charger", "embreagem_multidisco");
            build.tune.clutchCounterweightG = 40f;
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            float low = CarPhysicsCalculator.ClutchCapacityColdKgfm(spec, 2000f);
            float high = CarPhysicsCalculator.ClutchCapacityColdKgfm(spec, 4000f);
            float springs = spec.clutchCapacityKgfm;
            Assert.AreEqual(4f * (low - springs), high - springs, 0.01f, "Contrapeso aperta com o quadrado do giro");

            build.tune.clutchBasePct = 100f;
            Assert.Greater(CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark).clutchCapacityKgfm, springs * 1.5f);
        }

        [Test]
        public void SlipperTune_KeepsItsTime_WhenAPartChangesTheWeightByAFewKilos()
        {
            // Perto do melhor tempo a deslizante tem um degrau: com o peso certo o slick solta na saída e
            // ela casa logo; uns quilos a mais e o pneu agarra, ela patina a 1ª inteira, esquenta e não
            // casa mais até a chegada (antes do acerto com folga: 8,20 s com +2 kg viravam 9,66 s). O acerto
            // tem de ficar longe do degrau: ±10 kg de peça sem acertar de novo mexem pouco no tempo.
            // O Bólido do DragRaceSessionTests com peso extra no lugar do paraquedas (cópia da peça, para
            // não mexer no catálogo), em vários pesos de partida.
            foreach (float extraKg in new[] { 0f, 30f, 45f, 60f, 100f })
            {
                CarBuild build = TestGarage.Build("opalao_4100", "miolo_forjado_pro", "cabecote_competicao",
                    "injecao_programavel_pro", "turbina_grande_roletada", "cambio_engate_rapido", "suspensao_drag", "pneu_slick",
                    "embreagem_multidisco", "ignicao_capacitiva", "carter_seco", "bomba_oleo_externa_3", "gaiola_completa_cromo");
                build.fuel = FuelType.Metanol;
                build.tune.boostBar = 2.5f;
                build.tune.revLimitRpm = 7500f;
                build.tune.twoStepRpm = 4500f;
                TuningRules.ClampTune(build);
                PartData weight = TestGarage.Database.GetPart("paraquedas_arrancada").CreateCopy();
                weight.weightDeltaKg = extraKg;
                Assert.IsTrue(build.Install(weight));
                Assert.IsTrue(BuildPresets.TuneClutch(build, TestGarage.Velopark, RaceDistance.M402));

                float tuned = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M402).predictedRun.elapsedTime;
                for (float delta = -10f; delta <= 10f; delta += 1f)
                {
                    weight.weightDeltaKg = extraKg + delta;
                    float time = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M402).predictedRun.elapsedTime;
                    Assert.AreEqual(tuned, time, 0.1f, "Acertada com +" + extraKg + " kg (" + build.tune.clutchBasePct + "% de base, " +
                                                       build.tune.clutchCounterweightG + " g), " + delta.ToString("+0;-0") + " kg");
                }
            }
        }

        [Test]
        public void Presets_PickTheClutchForTheTraction()
        {
            GameDatabase db = TestGarage.Database;
            Assert.AreEqual("embreagem_ceramica",
                BuildPresets.Create(db, db.GetCar("opalao_4100"), CarPrep.TurboDeRua).GetPart(PartSlot.Embreagem).id);
            Assert.AreEqual("embreagem_multidisco",
                BuildPresets.Create(db, db.GetCar("golzera_quadrado_ap"), CarPrep.TurboDeRua).GetPart(PartSlot.Embreagem).id);
            Assert.AreEqual("embreagem_multidisco",
                BuildPresets.Create(db, db.GetCar("opalao_4100"), CarPrep.TurboForte).GetPart(PartSlot.Embreagem).id);
            Assert.AreEqual("embreagem_original",
                BuildPresets.Create(db, db.GetCar("opalao_4100"), CarPrep.Original).GetPart(PartSlot.Embreagem).id);
        }
    }
}
