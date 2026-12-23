using NUnit.Framework;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Save;
using RachaBrasil.Tuning;
using UnityEngine;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Mapas da injeção programável: sem mapa base o padrão não muda nada; o mapa padrão que o módulo
    /// gera ao montar a injeção rende no máximo 80% do acertado; e cada mapa mexe no motor do jeito
    /// prometido (pobre rende e detona, rico protege, ponto por tempo e rotação por tempo seguram a
    /// patinação, pressão por marcha, shift light, 2-step e o save).
    /// </summary>
    [TestFixture]
    public class EcuMapTests
    {
        private static VehicleSpec Spec(CarBuild build)
        {
            TuningRules.ClampTune(build);
            return CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
        }

        private static float Torque(VehicleSpec s, float rpm, float boost)
        {
            float lean;
            return CarPhysicsCalculator.EngineTorqueKgfm(s, rpm, boost, 1f, out lean);
        }

        private static CarBuild GolzeraPro(float boost, string tire = "pneu_radial_largo")
        {
            CarBuild build = TestGarage.GolzeraTurbo(boost, true, tire);
            TestGarage.InstallAll(build, "injecao_programavel_pro");
            build.tune.boostBar = boost;
            TuningRules.ClampTune(build);
            return build;
        }

        // ------------------------------------------------------------ mapa padrão

        [Test]
        public void NeutralDefaultMap_ChangesNothing()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            VehicleSpec withMap = Spec(build);
            Assert.IsTrue(withMap.ecuActive, "injeção programável liga os mapas");
            Assert.IsTrue(build.tune.ecu.IsDefault);

            VehicleSpec withoutMap = Spec(build);
            withoutMap.ecuActive = false;

            for (float rpm = 2000f; rpm <= 7000f; rpm += 500f)
                Assert.AreEqual(Torque(withoutMap, rpm, 1.2f), Torque(withMap, rpm, 1.2f), 0f, "torque a " + rpm);

            RunResult a = CarPhysicsCalculator.SimulateRun(withMap, RaceDistance.M201, DriverProfile.Ideal(), RunOptions.Prediction());
            RunResult b = CarPhysicsCalculator.SimulateRun(withoutMap, RaceDistance.M201, DriverProfile.Ideal(), RunOptions.Prediction());
            Assert.AreEqual(b.elapsedTime, a.elapsedTime, 0f);
        }

        [Test]
        public void StockInjection_IgnoresTheMap()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap");
            build.tune.ecu.fuelByRpmPct[5] = -20f;
            build.tune.ecu.ignitionByRpmDeg[5] = 8f;
            VehicleSpec s = Spec(build);
            Assert.IsFalse(s.ecuActive);
            Assert.AreEqual(0, TuningRules.GetLimits(build).ecuTier);
            Assert.AreEqual(-20f, build.tune.ecu.fuelByRpmPct[5], "o mapa fica guardado para quando voltar o módulo");
        }

        // --------------------------------------------- mapa padrão gerado pelo módulo

        private static TuningManager Workshop(CarBuild build)
        {
            return new TuningManager(TestGarage.Database, build, null, TestGarage.Velopark, RaceDistance.M201);
        }

        private static float PeakPowerCv(CarBuild build)
        {
            TuningRules.ClampTune(build);
            return CarPhysicsCalculator.BuildSpec(build, null).dynoPeakPowerCv;
        }

        /// <summary>Acerta os mapas por rotação no melhor ponto de cada giro, como um bom preparador.</summary>
        private static void TuneToBest(CarBuild build)
        {
            TuningRules.ClampTune(build);
            VehicleSpec s = CarPhysicsCalculator.BuildSpec(build, null);
            EcuMap ecu = build.tune.ecu;
            for (int i = 0; i < EcuMap.RpmPoints; i++)
            {
                float rpm = s.ecuRpmAxis[i];
                float fuel, ignition;
                CarPhysicsCalculator.BestEcuTorqueKgfm(s, rpm, CarPhysicsCalculator.SteadyBoostBar(s, rpm, 1f), out fuel, out ignition);
                ecu.fuelByRpmPct[i] = fuel - ecu.baseFuelByRpmPct[i];
                ecu.ignitionByRpmDeg[i] = ignition - ecu.baseIgnitionByRpmDeg[i];
                Assert.That(ecu.fuelByRpmPct[i], Is.InRange(EcuMap.FuelPctMin, EcuMap.FuelPctMax), "a tabela alcança o acerto");
                Assert.That(ecu.ignitionByRpmDeg[i], Is.InRange(EcuMap.IgnitionRpmMinDeg, EcuMap.IgnitionRpmMaxDeg), "a tabela alcança o acerto");
            }

            TuningRules.ClampTune(build);
        }

        [Test]
        public void InstallingTheInjection_DefaultMapGivesAtMost80Percent_UntilTuned()
        {
            foreach (string carId in new[] { "fusqueta_1600", "golzera_quadrado_ap", "opalao_4100" })
            {
                CarBuild build = TestGarage.Build(carId);
                // Os três são carburados de fábrica: a programável vem com a conversão para injeção.
                if (build.car.carbureted) build.Install(TestGarage.Database.GetPart(InductionRules.ConversionId));
                string reason;
                Assert.IsTrue(Workshop(build).BuyOrInstall(TestGarage.Database.GetPart("modulo_ft300"), out reason), reason);

                EcuMap ecu = build.tune.ecu;
                Assert.IsTrue(ecu.HasBaseMap, carId + ": o módulo gera o mapa padrão ao ser montado");
                Assert.IsTrue(ecu.IsDefault, carId);

                float padrao = PeakPowerCv(build);
                TuneToBest(build);
                float acertado = PeakPowerCv(build);
                Assert.LessOrEqual(padrao, acertado * EcuMap.DefaultMapPerformance, carId + ": mapa padrão no máximo 80%");
                Assert.Greater(padrao, acertado * 0.75f, carId + ": o mapa padrão anda, só não rende tudo");
            }
        }

        [Test]
        public void GeneratedDefaultMap_IsRichRetardedAndSafe_AtEveryRpm()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            Assert.IsTrue(CarPhysicsCalculator.GenerateDefaultEcuMap(build));
            VehicleSpec s = CarPhysicsCalculator.BuildSpec(build, null);

            for (int i = 0; i < EcuMap.RpmPoints; i++)
            {
                float rpm = s.ecuRpmAxis[i];
                float boost = CarPhysicsCalculator.SteadyBoostBar(s, rpm, 1f);
                float lean;
                float torque = CarPhysicsCalculator.EngineTorqueKgfm(s, rpm, boost, 1f, out lean);
                float fuel, ignition;
                float best = CarPhysicsCalculator.BestEcuTorqueKgfm(s, rpm, boost, out fuel, out ignition);

                Assert.LessOrEqual(torque, best * EcuMap.DefaultMapPerformance + 1e-3f, "torque a " + rpm);
                Assert.LessOrEqual(CarPhysicsCalculator.KnockIndexDeg(s, rpm, boost, lean, 0f), 0f, "não detona a " + rpm);
                Assert.Less(CarPhysicsCalculator.ReadEcu(s, rpm, boost).lambda, 0.75f, "rico a " + rpm);
                Assert.Less(build.tune.ecu.baseIgnitionByRpmDeg[i], ignition, "atrasado a " + rpm);
            }
        }

        [Test]
        public void DefaultMap_HintsThatThereIsPowerLeft()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            CarPhysicsCalculator.GenerateDefaultEcuMap(build);
            PerformanceSummary summary = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M201);
            Assert.IsTrue(TestGarage.HasWarning(summary, BuildWarningType.MisturaRicaNoMapa));
            Assert.IsTrue(TestGarage.HasWarning(summary, BuildWarningType.PontoAtrasadoNoMapa));
        }

        [Test]
        public void DefaultMap_FollowsNewParts_ButThePlayersMapStays()
        {
            // Carburado de fábrica: a injeção programável pede a conversão antes.
            CarBuild build = TestGarage.Build("golzera_quadrado_ap", InductionRules.ConversionId);
            TuningManager workshop = Workshop(build);
            string reason;
            Assert.IsTrue(workshop.BuyOrInstall(TestGarage.Database.GetPart("modulo_ft300"), out reason), reason);
            float naBase = build.tune.ecu.baseFuelByRpmPct[5];

            // Ainda no padrão: o módulo refaz o mapa padrão para a turbina.
            Assert.IsTrue(workshop.BuyOrInstall(TestGarage.Database.GetPart("turbina_pequena"), out reason), reason);
            Assert.IsTrue(build.tune.ecu.IsDefault);
            Assert.AreNotEqual(naBase, build.tune.ecu.baseFuelByRpmPct[5], "mapa padrão novo para o motor turbo");

            // Mapa próprio: trocar peça não mexe nele.
            build.tune.ecu.fuelByRpmPct[5] = -6f;
            workshop.ApplyEcu();
            float[] turboBase = (float[])build.tune.ecu.baseIgnitionByRpmDeg.Clone();
            Assert.IsTrue(workshop.BuyOrInstall(TestGarage.Database.GetPart("cambio_forjado"), out reason), reason);
            Assert.AreEqual(-6f, build.tune.ecu.fuelByRpmPct[5], 1e-4f);
            CollectionAssert.AreEqual(turboBase, build.tune.ecu.baseIgnitionByRpmDeg);

            // GERAR MAPA PADRÃO volta para o mapa padrão das peças montadas.
            workshop.ResetEcu();
            Assert.IsTrue(build.tune.ecu.IsDefault);
            Assert.IsTrue(build.tune.ecu.HasBaseMap);
        }

        [Test]
        public void ReadyMadeCars_KeepTheNeutralMap()
        {
            CarBuild build = RachaBrasil.Career.BuildPresets.Create(TestGarage.Database, TestGarage.Database.GetCar("golzera_quadrado_ap"),
                RachaBrasil.Career.CarPrep.TurboForte);
            Assert.IsFalse(build.tune.ecu.HasBaseMap, "adversários e carros prontos vêm acertados como antes");
        }

        [Test]
        public void Save_KeepsTheGeneratedDefaultMap()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            CarPhysicsCalculator.GenerateDefaultEcuMap(build);
            float[] fuel = (float[])build.tune.ecu.baseFuelByRpmPct.Clone();
            float[] ignition = (float[])build.tune.ecu.baseIgnitionByRpmDeg.Clone();

            string json = JsonUtility.ToJson(SaveMapper.ToSaved(build));
            EcuMap back = SaveMapper.ToBuild(JsonUtility.FromJson<SavedCar>(json), TestGarage.Database).tune.ecu;
            Assert.IsTrue(back.HasBaseMap);
            CollectionAssert.AreEqual(fuel, back.baseFuelByRpmPct);
            CollectionAssert.AreEqual(ignition, back.baseIgnitionByRpmDeg);

            // Save de antes do mapa base: o JsonUtility devolve vetor vazio, que vira "sem mapa base".
            back.baseFuelByRpmPct = new float[0];
            back.baseIgnitionByRpmDeg = new float[0];
            back.Sanitize(build.car.GearCount);
            Assert.IsFalse(back.HasBaseMap);
        }

        // ------------------------------------------------------------------ mistura

        [Test]
        public void LeanerTurboMap_MakesMorePower_AndKnocksMore()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            VehicleSpec stock = Spec(build);
            for (int i = 0; i < EcuMap.RpmPoints; i++) build.tune.ecu.fuelByRpmPct[i] = -10f;
            VehicleSpec lean = Spec(build);

            Assert.Greater(Torque(lean, 5500f, 1.2f), Torque(stock, 5500f, 1.2f) * 1.01f);
            Assert.Greater(CarPhysicsCalculator.KnockIndexDeg(lean, 5500f, 1.2f, 0f, 0f),
                CarPhysicsCalculator.KnockIndexDeg(stock, 5500f, 1.2f, 0f, 0f) + 2f);
            Assert.Greater(CarPhysicsCalculator.ReadEcu(lean, 5500f, 1.2f).lambda, CarPhysicsCalculator.ReadEcu(stock, 5500f, 1.2f).lambda);
        }

        [Test]
        public void RicherMap_CoolsKnock_CostsPower_AndInjectorFlow()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            VehicleSpec stock = Spec(build);
            for (int i = 0; i < EcuMap.BoostPoints; i++) build.tune.ecu.fuelByBoostPct[i] = 20f;
            VehicleSpec rich = Spec(build);

            Assert.Less(CarPhysicsCalculator.KnockIndexDeg(rich, 5500f, 1.2f, 0f, 0f),
                CarPhysicsCalculator.KnockIndexDeg(stock, 5500f, 1.2f, 0f, 0f) - 2f);
            Assert.Less(Torque(rich, 5500f, 1.2f), Torque(stock, 5500f, 1.2f));
            Assert.Greater(CarPhysicsCalculator.ReadEcu(rich, 5500f, 1.2f).injectorDuty,
                CarPhysicsCalculator.ReadEcu(stock, 5500f, 1.2f).injectorDuty * 1.15f);
        }

        [Test]
        public void LeanMap_ShowsWarning()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            for (int i = 0; i < EcuMap.RpmPoints; i++) build.tune.ecu.fuelByRpmPct[i] = -18f;
            TuningRules.ClampTune(build);
            PerformanceSummary summary = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M201);
            Assert.IsTrue(TestGarage.HasWarning(summary, BuildWarningType.MisturaPobreNoMapa));
        }

        // -------------------------------------------------------------------- ponto

        [Test]
        public void IgnitionMap_ActsOnlyAroundItsRpm()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            VehicleSpec stock = Spec(build);
            float[] axis = TuningRules.EcuRpmAxis(build);
            int cell = EcuMap.RpmPoints - 3;
            build.tune.ecu.ignitionByRpmDeg[cell] = 4f;
            VehicleSpec advanced = Spec(build);

            Assert.Greater(Torque(advanced, axis[cell], 1.2f), Torque(stock, axis[cell], 1.2f) * 1.015f, "ganha no ponto mexido");
            Assert.AreEqual(Torque(stock, axis[1], 1.2f), Torque(advanced, axis[1], 1.2f), 1e-4f, "longe dele não muda");
            Assert.AreEqual(4f, CarPhysicsCalculator.KnockIndexDeg(advanced, axis[cell], 1.2f, 0f, 0f) -
                                CarPhysicsCalculator.KnockIndexDeg(stock, axis[cell], 1.2f, 0f, 0f), 1e-3f);
        }

        [Test]
        public void BoostIgnitionCompensation_RetardsOnlyUnderBoost()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            VehicleSpec stock = Spec(build);
            for (int i = 2; i < EcuMap.BoostPoints; i++) build.tune.ecu.ignitionByBoostDeg[i] = -4f;
            VehicleSpec retarded = Spec(build);

            Assert.AreEqual(Torque(stock, 5000f, 0f), Torque(retarded, 5000f, 0f), 1e-4f);
            Assert.Less(CarPhysicsCalculator.KnockIndexDeg(retarded, 5000f, 1.2f, 0f, 0f),
                CarPhysicsCalculator.KnockIndexDeg(stock, 5000f, 1.2f, 0f, 0f) - 3f);
        }

        // ------------------------------------------------------- funções de arrancada

        [Test]
        public void TwoStepRetard_SpoolsFaster_ButHeatWearsTheTurbo()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            VehicleSpec stock = Spec(build);
            build.tune.ecu.twoStepRetardDeg = 22f;
            build.tune.ecu.twoStepEnrichPct = 0f;
            VehicleSpec hot = Spec(build);

            Assert.Greater(hot.twoStepSpoolBonus, stock.twoStepSpoolBonus);
            Assert.Greater(hot.twoStepHeat, 1.5f);

            float stagedStock = StagedBoost(stock, 1.0f);
            float stagedHot = StagedBoost(hot, 1.0f);
            Assert.Greater(stagedHot, stagedStock, "mais atraso enche mais rápido parado");

            RunResult runStock = CarPhysicsCalculator.SimulateRun(stock, RaceDistance.M201, DriverProfile.Ideal(), RunOptions.Prediction());
            RunResult runHot = CarPhysicsCalculator.SimulateRun(hot, RaceDistance.M201, DriverProfile.Ideal(), RunOptions.Prediction());
            float wearStock = CarPhysicsCalculator.ComputeWear(stock, runStock).wearBySlot[(int)PartSlot.Turbina];
            float wearHot = CarPhysicsCalculator.ComputeWear(hot, runHot).wearBySlot[(int)PartSlot.Turbina];
            Assert.Greater(wearHot, wearStock * 1.1f);
        }

        private static float StagedBoost(VehicleSpec s, float seconds)
        {
            RunState st = CarPhysicsCalculator.CreateRunState(s, RaceDistance.M201, RunOptions.Prediction());
            var input = new DriverInput { throttle = 1f, twoStep = true };
            for (float t = 0f; t < seconds; t += PhysicsConstants.FixedDt)
                CarPhysicsCalculator.Step(s, st, input, PhysicsConstants.FixedDt);
            return st.boostBar;
        }

        [Test]
        public void TimeCompensations_NeedTheFullModule()
        {
            CarBuild basic = TestGarage.GolzeraTurbo(1.6f, true, "pneu_rua");
            basic.tune.ecu.timeTimingEnabled = true;
            for (int i = 0; i < EcuMap.TimePoints; i++) basic.tune.ecu.timingByTimeDeg[i] = -10f;
            Assert.IsNull(Spec(basic).ecuTimingByTimeDeg, "FT-300 não tem compensação por tempo");

            CarBuild pro = GolzeraPro(1.6f, "pneu_rua");
            pro.tune.ecu.timeTimingEnabled = true;
            for (int i = 0; i < EcuMap.TimePoints; i++) pro.tune.ecu.timingByTimeDeg[i] = -10f;
            Assert.IsNotNull(Spec(pro).ecuTimingByTimeDeg);
        }

        [Test]
        public void TimingByTime_PullsTorqueAndKnockRightAfterLaunch()
        {
            CarBuild build = GolzeraPro(1.6f);
            VehicleSpec stock = Spec(build);
            build.tune.ecu.timeTimingEnabled = true;
            float[] retard = { -14f, -14f, -12f, -10f, -6f, -2f, 0f, 0f };
            for (int i = 0; i < retard.Length; i++) build.tune.ecu.timingByTimeDeg[i] = retard[i];
            VehicleSpec tamed = Spec(build);

            Assert.AreEqual(-11f, CarPhysicsCalculator.TimeTimingDeg(tamed, 0.5f + 0.125f), 1e-4f);
            Assert.AreEqual(0f, CarPhysicsCalculator.TimeTimingDeg(tamed, 5f), 0f, "depois da curva volta ao mapa");

            float lean;
            float full = CarPhysicsCalculator.EngineTorqueKgfm(tamed, 5000f, 1.2f, 1f, out lean);
            float pulled = CarPhysicsCalculator.EngineTorqueKgfm(tamed, 5000f, 1.2f, 1f, out lean,
                CarPhysicsCalculator.TimeTimingDeg(tamed, 0.1f));
            Assert.AreEqual(1f + PhysicsConstants.TimingLossPerDeg * -14f, pulled / full, 1e-3f);

            var driver = new DriverProfile { launchRpm = stock.twoStepRpm };
            RunResult a = CarPhysicsCalculator.SimulateRun(stock, RaceDistance.M201, driver, RunOptions.Prediction());
            RunResult b = CarPhysicsCalculator.SimulateRun(tamed, RaceDistance.M201, driver, RunOptions.Prediction());
            Assert.Less(b.state.hazardKnock, a.state.hazardKnock + 1e-6f, "atrasar nunca detona mais");
            Assert.Less(b.state.peakGearboxStress, a.state.peakGearboxStress + 1e-4f, "menos tranco na saída");
        }

        [Test]
        public void RpmByTime_HoldsTheFlare_AndImprovesTheSixtyFoot()
        {
            CarBuild build = GolzeraPro(1.6f, "pneu_radial");
            VehicleSpec stock = Spec(build);
            float two = build.tune.twoStepRpm;
            build.tune.ecu.timeRpmEnabled = true;
            float[] offset = { -900f, -700f, -500f, -300f, 0f, 500f, 1200f, 3000f };
            for (int i = 0; i < offset.Length; i++) build.tune.ecu.rpmByTime[i] = two + offset[i];
            VehicleSpec controlled = Spec(build);
            Assert.IsNotNull(controlled.ecuRpmByTime);

            float limit = CarPhysicsCalculator.TimeRpmLimit(controlled, 0f);
            Assert.AreEqual(1f, CarPhysicsCalculator.TractionCutFactor(controlled, limit - 10f, 0f), 0f);
            Assert.Less(CarPhysicsCalculator.TractionCutFactor(controlled, limit + 150f, 0f), 0.6f);
            Assert.AreEqual(1f, CarPhysicsCalculator.TractionCutFactor(stock, 9000f, 0f), 0f, "desligada não corta");

            var driver = new DriverProfile { launchRpm = two };
            RunResult a = CarPhysicsCalculator.SimulateRun(stock, RaceDistance.M201, driver, RunOptions.Prediction());
            RunResult b = CarPhysicsCalculator.SimulateRun(controlled, RaceDistance.M201, driver, RunOptions.Prediction());
            Assert.Less(b.state.spinTime, a.state.spinTime - 0.2f, "menos patinação");
            Assert.Less(b.time60ft, a.time60ft - 0.02f, "60 pés melhor");
            Assert.Less(b.elapsedTime, a.elapsedTime, "e a puxada inteira");
        }

        // ---------------------------------------------------------- BoostController

        [Test]
        public void BoostByGear_CapsSecondGear()
        {
            CarBuild build = GolzeraPro(1.6f);
            build.tune.ecu.boostByGearBar[0] = 1.0f; // 2ª marcha
            VehicleSpec s = Spec(build);

            var st = new RunState { launched = true, gear = 2 };
            Assert.AreEqual(1.0f, CarPhysicsCalculator.LaunchBoostCap(s, st), 1e-4f);
            st.gear = 3;
            Assert.AreEqual(float.MaxValue, CarPhysicsCalculator.LaunchBoostCap(s, st));
        }

        [Test]
        public void BoostByGear_AboveTheMapMeansFull()
        {
            CarBuild build = GolzeraPro(1.2f);
            build.tune.ecu.boostByGearBar[1] = 3f;
            TuningRules.ClampTune(build);
            Assert.AreEqual(0f, build.tune.ecu.boostByGearBar[1]);
        }

        // -------------------------------------------------------------- shift light

        [Test]
        public void ShiftLight_OverridesTheIdealPoint()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            VehicleSpec auto = Spec(build);
            build.tune.ecu.shiftRpm[0] = 5200f;
            VehicleSpec custom = Spec(build);

            Assert.AreEqual(5200f, custom.shiftRpm[0], 0.1f);
            Assert.AreEqual(auto.shiftRpm[1], custom.shiftRpm[1], 0.1f, "marcha em automático continua no ideal");
        }

        // -------------------------------------------------------------------- save

        [Test]
        public void Save_KeepsTheMaps()
        {
            CarBuild build = GolzeraPro(1.4f);
            EcuMap ecu = build.tune.ecu;
            ecu.fuelByRpmPct[3] = 7f;
            ecu.ignitionByBoostDeg[4] = -3.5f;
            ecu.twoStepRetardDeg = 15f;
            ecu.timeRpmEnabled = true;
            ecu.rpmByTime[0] = 5000f;
            ecu.boostByGearBar[0] = 1.1f;
            ecu.shiftRpm[1] = 6000f;
            TuningRules.ClampTune(build);

            string json = JsonUtility.ToJson(SaveMapper.ToSaved(build));
            CarBuild loaded = SaveMapper.ToBuild(JsonUtility.FromJson<SavedCar>(json), TestGarage.Database);
            EcuMap back = loaded.tune.ecu;

            Assert.AreEqual(7f, back.fuelByRpmPct[3], 1e-4f);
            Assert.AreEqual(-3.5f, back.ignitionByBoostDeg[4], 1e-4f);
            Assert.AreEqual(15f, back.twoStepRetardDeg, 1e-4f);
            Assert.IsTrue(back.timeRpmEnabled);
            Assert.AreEqual(5000f, back.rpmByTime[0], 1e-4f);
            Assert.AreEqual(1.1f, back.boostByGearBar[0], 1e-4f);
            Assert.AreEqual(6000f, back.shiftRpm[1], 1e-4f);
        }

        [Test]
        public void OldSave_WithoutMaps_GetsTheDefaultMap()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
            SavedCar saved = SaveMapper.ToSaved(build);
            saved.ecu = new EcuMap(); // como o JsonUtility devolve um save antigo: nada gerado
            CarBuild loaded = SaveMapper.ToBuild(saved, TestGarage.Database);

            Assert.IsTrue(loaded.tune.ecu.generated);
            Assert.IsTrue(loaded.tune.ecu.IsDefault);
            Assert.AreEqual(EcuMap.RpmPoints, loaded.tune.ecu.fuelByRpmPct.Length);
            Assert.AreEqual(loaded.car.GearCount - 1, loaded.tune.ecu.shiftRpm.Length);

            saved.ecu = null;
            Assert.IsTrue(SaveMapper.ToBuild(saved, TestGarage.Database).tune.ecu.IsDefault);
        }

        // ------------------------------------------------------------------- eixos

        [Test]
        public void Axes_CoverTheEngine()
        {
            float[] rpm = EcuMap.RpmAxis(7400f);
            Assert.AreEqual(1500f, rpm[0]);
            Assert.AreEqual(7500f, rpm[rpm.Length - 1]);
            for (int i = 1; i < rpm.Length; i++) Assert.Greater(rpm[i], rpm[i - 1]);

            float[] boost = EcuMap.BoostAxis(1.8f);
            Assert.AreEqual(0f, boost[0]);
            Assert.AreEqual(2.0f, boost[boost.Length - 1], 1e-4f);

            Assert.AreEqual(5f, EcuMap.Interpolate(new[] { 0f, 10f }, new[] { 0f, 10f }, 5f), 1e-5f);
            Assert.AreEqual(10f, EcuMap.Interpolate(new[] { 0f, 10f }, new[] { 0f, 10f }, 50f), 1e-5f);
        }
    }
}
