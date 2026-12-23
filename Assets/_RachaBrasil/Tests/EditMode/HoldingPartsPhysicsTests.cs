using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// As peças que antes só "aguentavam" e passaram a ter física: diferencial (o aberto perde tração quando uma roda
    /// alivia), wastegate (válvula pequena não segura pressão baixa; turbina de 60 mm para cima não tem válvula
    /// interna), bicos e bomba pelo consumo real (manual da FuelTech) e barras e amortecedores na largada.
    /// </summary>
    public class HoldingPartsPhysicsTests
    {
        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        private static VehicleSpec Spec(CarBuild build, string trackId = "velopark")
        {
            return CarPhysicsCalculator.BuildSpec(build, TestGarage.Track(trackId));
        }

        // ------------------------------------------------------------ diferencial

        [Test]
        public void LockingDiffs_GripMoreThanTheOpenOne_InSteps()
        {
            // Slick, sem barras: na largada o eixo pula e uma roda alivia. Cada degrau trava mais e nunca perde.
            string[] diffs = { "diferencial_original", "diferencial_autoblocante", "diferencial_blocado", "diferencial_pro_mod" };
            float last = 0f;
            float open = 0f;
            float spool = 0f;
            float lsd = 0f;
            foreach (string id in diffs)
            {
                VehicleSpec s = Spec(TestGarage.Build("opalao_4100", "pneu_slick", id));
                float grip = CarPhysicsCalculator.AxleGripFactor(s, s.muPeak, 0f);
                TestContext.WriteLine(id + ": " + grip.ToString("0.000"));
                Assert.GreaterOrEqual(grip, last - 1e-5f, id + " não pode tracionar menos que o degrau de baixo");
                last = grip;
                if (id == "diferencial_original") open = grip;
                if (id == "diferencial_autoblocante") lsd = grip;
                if (id == "diferencial_pro_mod") spool = grip;
            }

            Assert.Greater(spool, open * 1.10f, "O spool corrige a roda que alivia");
            Assert.Greater(lsd, open, "O autoblocante já corrige");
            Assert.Less(lsd, spool, "No tranco da largada o autoblocante ainda escorrega");
        }

        [Test]
        public void StockCar_OnASmoothTrack_IsTheTireReference()
        {
            // O atrito dos pneus foi medido em carro de rua: diferencial aberto, sem barras, pista boa = 1.
            CarBuild build = TestGarage.Build("opalao_4100");
            VehicleSpec s = Spec(build);
            s.diffImbalance = PhysicsConstants.DiffBaseImbalance;
            Assert.AreEqual(1f, CarPhysicsCalculator.AxleGripFactor(s, s.muPeak, -1f), 1e-4f);
            Assert.AreEqual(1f, CarPhysicsCalculator.AxleGripFactor(s, 2.2f, 0f), 1e-4f, "Com pulo de referência também");
        }

        [Test]
        public void OpenDiff_LosesTraction_WhenOneWheelUnloads()
        {
            VehicleSpec open = Spec(TestGarage.Build("opalao_4100", "pneu_radial_largo"));
            VehicleSpec spool = Spec(TestGarage.Build("opalao_4100", "pneu_radial_largo", "diferencial_pro_mod"));
            float even = CarPhysicsCalculator.AxleGripFactor(open, open.muPeak, -1f);
            open.diffImbalance += 0.2f;
            spool.diffImbalance += 0.2f;
            Assert.Less(CarPhysicsCalculator.AxleGripFactor(open, open.muPeak, -1f), even - 0.15f,
                "Roda aliviada: o aberto dá às duas o torque da leve");
            Assert.Greater(CarPhysicsCalculator.AxleGripFactor(spool, spool.muPeak, -1f), even, "O spool não liga");
        }

        [Test]
        public void SolidAxle_TorqueReaction_HurtsTheOpenDiff_OnlyInRearWheelDrive()
        {
            VehicleSpec rwd = Spec(TestGarage.Build("opalao_4100"));
            VehicleSpec fwd = Spec(TestGarage.Build("golzera_quadrado_ap"));
            Assert.Greater(rwd.diffTorqueReaction, 0f);
            Assert.AreEqual(0f, fwd.diffTorqueReaction, 1e-6f, "Motor transversal: o torque não torce eixo rígido");
        }

        [Test]
        public void BumpyTrack_HurtsTheOpenDiff_MoreThanASmoothOne()
        {
            CarBuild build = TestGarage.Build("opalao_4100", "pneu_radial_largo");
            VehicleSpec smooth = Spec(build);
            VehicleSpec bumpy = Spec(build, "reta_011");
            Assume.That(bumpy.trackBumpiness, Is.GreaterThan(smooth.trackBumpiness));
            Assert.Greater(bumpy.diffImbalance, smooth.diffImbalance);
        }

        // --------------------------------------------------- barras e amortecedores

        [Test]
        public void TractionBars_AndDampers_TameTheLaunchHop()
        {
            float none = Spec(TestGarage.Build("opalao_4100", "pneu_slick")).launchHop;
            float bars = Spec(TestGarage.Build("opalao_4100", "pneu_slick", "barras_tracao")).launchHop;
            float fourLink = Spec(TestGarage.Build("opalao_4100", "pneu_slick", "four_link_competicao")).launchHop;
            float dampers = Spec(TestGarage.Build("opalao_4100", "pneu_slick", "amortecedores_arrancada")).launchHop;
            Assert.Greater(none, bars);
            Assert.Greater(bars, fourLink);
            Assert.Greater(none, dampers);

            VehicleSpec s = Spec(TestGarage.Build("opalao_4100", "pneu_slick", "four_link_competicao", "amortecedores_duplo"));
            Assert.Greater(CarPhysicsCalculator.AxleGripFactor(s, s.muPeak, 0f), 1.05f,
                "Four-link de competição agarra mais que o carro de arrancada de referência (barras e amortecedores de arrancada)");

            // O atrito do slick foi medido no carro de arrancada: slick sem barras pula mais e perde da referência.
            VehicleSpec bare = Spec(TestGarage.Build("opalao_4100", "pneu_slick"));
            bare.diffImbalance = PhysicsConstants.DiffBaseImbalance;
            Assert.Less(CarPhysicsCalculator.AxleGripFactor(bare, bare.muPeak, 0f), 0.95f);
            VehicleSpec reference = Spec(TestGarage.Build("opalao_4100", "pneu_slick", "barras_tracao", "amortecedores_arrancada"));
            reference.diffImbalance = PhysicsConstants.DiffBaseImbalance;
            Assert.AreEqual(1f, CarPhysicsCalculator.AxleGripFactor(reference, reference.muPeak, 0f), 1e-3f);
            Assert.Less(CarPhysicsCalculator.LaunchHopAt(s, s.muPeak, 3f), 1e-3f, "Depois da largada o pulo some");
            Assert.AreEqual(0f, CarPhysicsCalculator.LaunchHopAt(s, 0.8f, 0f), 1e-6f, "Pneu de rua solta antes de o eixo pular");
        }

        [Test]
        public void FwdDragDampers_HoldTheWeightOnTheFront_ForAMoment()
        {
            CarBuild stock = TestGarage.Build("golzera_quadrado_ap", "pneu_radial_largo");
            CarBuild drag = TestGarage.Build("golzera_quadrado_ap", "pneu_radial_largo", "amortecedores_duplo");
            VehicleSpec a = Spec(stock);
            VehicleSpec b = Spec(drag);
            Assert.AreEqual(0f, a.transferTauSec, 1e-6f, "No carro de rua o peso sai do eixo na hora");
            Assert.Greater(b.transferTauSec, 0f);
            bool lift;
            float early = CarPhysicsCalculator.TractionLimitN(b, b.muPeak, out lift, 0.02f);
            float steady = CarPhysicsCalculator.TractionLimitN(b, b.muPeak, out lift);
            Assert.Greater(early, steady, "Logo na saída a frente ainda está carregada");
        }

        [Test]
        public void Bars_AndDampers_ShortenTheRun_OfAStrongRearDriveCar()
        {
            // Opala turbo forte de radial: o efeito tem de aparecer no cronômetro, não só no número.
            TrackData track = TestGarage.Velopark;
            CarBuild baseline = BuildPresets.Create(Db, Db.GetCar("opalao_4100"), CarPrep.TurboForte, EventClass.Livre, track, RaceDistance.M402);
            float before = RivalMatcher.PredictTime(baseline, track, RaceDistance.M402);
            foreach (string id in new[] { "four_link_competicao", "amortecedores_duplo" })
            {
                CarBuild build = BuildPresets.Create(Db, Db.GetCar("opalao_4100"), CarPrep.TurboForte, EventClass.Livre, track, RaceDistance.M402);
                Assert.IsTrue(build.Install(Db.GetPart(id)), id);
                BuildPresets.TuneForTrack(build, track, RaceDistance.M402);
                float after = RivalMatcher.PredictTime(build, track, RaceDistance.M402);
                TestContext.WriteLine(id + ": " + before + " -> " + after);
                Assert.Less(after, before - 0.05f, id + " tem de ganhar tempo de verdade na largada");
            }
        }

        // ---------------------------------------------------------------- wastegate

        [Test]
        public void BigTurbo_HasNoInternalWastegate_AndCreepsWithoutAnExternalOne()
        {
            Assert.IsTrue(CarPhysicsCalculator.HasInternalWastegate(Db.GetPart("turbina_054_roletada")), "57 (54 mm)");
            Assert.IsFalse(CarPhysicsCalculator.HasInternalWastegate(Db.GetPart("turbina_060_bucha")), "60 mm");

            CarBuild small = TestGarage.Build("opalao_4100", "turbina_media");
            Assert.AreEqual(0f, CarPhysicsCalculator.WastegateCreepBar(small), 1e-5f, "A interna segura a turbina pequena");

            CarBuild big = TestGarage.Build("opalao_4100", "turbina_grande_roletada");
            PartData turbo = big.GetPart(PartSlot.Turbina);
            Assert.AreEqual(turbo.turboMaxBoostBar, CarPhysicsCalculator.WastegateCreepBar(big), 1e-4f,
                "Sem válvula nenhuma ela vai à pressão máxima");

            TestGarage.InstallAll(big, "wastegate_38");
            float with38 = CarPhysicsCalculator.WastegateCreepBar(big);
            TestGarage.InstallAll(big, "wastegate_44");
            float with44 = CarPhysicsCalculator.WastegateCreepBar(big);
            TestGarage.InstallAll(big, "wastegate_60");
            float with60 = CarPhysicsCalculator.WastegateCreepBar(big);
            Assert.Greater(with38, with44, "Válvula pequena para a turbina não segura pressão baixa");
            Assert.Greater(with44, 0f);
            Assert.AreEqual(0f, with60, 1e-5f);
        }

        [Test]
        public void Creep_CannotBeHeldDown_AndGivesNoPower()
        {
            CarBuild build = TestGarage.Build("opalao_4100", "injecao_programavel_pro", "miolo_forjado_pro", "turbina_grande_roletada",
                "wastegate_38");
            build.fuel = FuelType.Etanol;
            build.tune.boostBar = 1.0f;
            VehicleSpec s = Spec(build);
            Assume.That(s.wastegateCreepBar, Is.GreaterThan(s.targetBoostBar));

            // A injeção pede 0,3 bar (pressão de largada); a turbina cheia não desce da pressão com a válvula aberta.
            float rpm = 6000f;
            float boost = 0f;
            for (int i = 0; i < 2000; i++)
                boost = CarPhysicsCalculator.UpdateBoost(s, boost, rpm, 1f, 1f, PhysicsConstants.FixedDt, 0.3f);
            Assert.Greater(boost, 0.3f + 0.2f);
            Assert.AreEqual(CarPhysicsCalculator.CreepBoostBar(s, rpm, 1f), boost, 0.02f);

            // Acima do mapa o ar entra sem combustível: não rende nada e empobrece.
            float leanAtMap;
            float leanAtCreep;
            float atMap = CarPhysicsCalculator.EngineTorqueKgfm(s, rpm, s.targetBoostBar, 1f, out leanAtMap);
            float atCreep = CarPhysicsCalculator.EngineTorqueKgfm(s, rpm, boost, 1f, out leanAtCreep);
            Assert.LessOrEqual(atCreep, atMap + 0.01f);
            Assert.Greater(leanAtCreep, leanAtMap);
        }

        // ----------------------------------------------------- bicos e bomba (FuelTech)

        [Test]
        public void FuelFlow_FollowsTheFuelTechManual()
        {
            Assert.AreEqual(1.4f, CarPhysicsCalculator.FuelFlowFactor(FuelType.Etanol), 1e-5f);
            Assert.AreEqual(2.1f, CarPhysicsCalculator.FuelFlowFactor(FuelType.Metanol), 1e-5f);
            Assert.AreEqual(1f, CarPhysicsCalculator.FuelFlowFactor(FuelType.GasolinaPremium), 1e-5f);

            // Bico de 80 lb num quatro cilindros: 512 cv no aspirado (consumo 0,5), 427 com turbo (0,6).
            CarBuild na = TestGarage.Build("golzera_quadrado_ap", "bicos_80", "bomba_alta");
            CarBuild turbo = TestGarage.Build("golzera_quadrado_ap", "bicos_80", "bomba_alta", "turbina_media");
            Assert.AreEqual(80f * 4f * 1.6f, CarPhysicsCalculator.InjectorFlowCv(na), 0.5f);
            Assert.AreEqual(80f * 4f * 1.6f * 0.5f / 0.6f, CarPhysicsCalculator.InjectorFlowCv(turbo), 0.5f);

            // Bomba de 255 L/h: ~500 cv na gasolina com turbo.
            Assert.AreEqual(500f, CarPhysicsCalculator.FuelPumpCapacityCv(turbo), 1f);
            Assert.Greater(CarPhysicsCalculator.FuelPumpCapacityCv(na), CarPhysicsCalculator.FuelPumpCapacityCv(turbo));
        }

        [Test]
        public void FactoryTurbo_StockFuelSystem_IsSizedForTheTurbo()
        {
            CarBuild factory = TestGarage.Build("lancerao_evo");
            Assume.That(factory.car.engine.factoryTurbo);
            Assert.AreEqual(factory.car.engine.nominalPowerCv * PhysicsConstants.StockFuelFlowMargin,
                CarPhysicsCalculator.FuelFlowCapacityCv(factory), 1f);
        }

        [Test]
        public void ReadyMadeFactoryTurbos_GetInjectorsAndPumpForTheirPower()
        {
            // O turbo de fábrica nunca anda sem a turbina, nem no "aspirado forte": bicos e bomba do tamanho da potência.
            var cases = new[]
            {
                new { car = "lancerao_evo", prep = CarPrep.AspiradoForte },
                new { car = "godzilla_gt_erre", prep = CarPrep.TurboDeRua },
                new { car = "porschao_nove_onze_turbo", prep = CarPrep.Bolido }
            };
            foreach (var c in cases)
            {
                CarBuild build = BuildPresets.Create(Db, Db.GetCar(c.car), c.prep, EventClass.Livre, TestGarage.Velopark,
                    RaceDistance.M402);
                Assert.IsTrue(build.HasTurbo, c.car);
                VehicleSpec s = Spec(build);
                Assert.LessOrEqual(CarPhysicsCalculator.MaxLeanSeverity(s), 0.01f, c.car + " " + c.prep);
            }

            // O mexido do turbo de fábrica fica pior que o aspirado forte, que já tem injeção para a potência.
            float mexido = RivalMatcher.PredictTime(BuildPresets.Create(Db, Db.GetCar("godzilla_gt_erre"), CarPrep.Mexido,
                EventClass.Livre, TestGarage.Velopark, RaceDistance.M402), TestGarage.Velopark, RaceDistance.M402);
            float forte = RivalMatcher.PredictTime(BuildPresets.Create(Db, Db.GetCar("godzilla_gt_erre"), CarPrep.AspiradoForte,
                EventClass.Livre, TestGarage.Velopark, RaceDistance.M402), TestGarage.Velopark, RaceDistance.M402);
            Assert.Less(forte, mexido);
        }

        [Test]
        public void BiggerInjectors_MatterOnATurboAlcoholCar()
        {
            // Turbo no etanol consome 1,4 × 1,2 a vazão do aspirado na gasolina: o bico pequeno fica pobre.
            CarBuild build = TestGarage.GolzeraTurbo(2.0f, true);
            TestGarage.InstallAll(build, "bicos_42");
            VehicleSpec small = Spec(build);
            TestGarage.InstallAll(build, "bicos_120");
            VehicleSpec big = Spec(build);
            Assert.Greater(CarPhysicsCalculator.MaxLeanSeverity(small), 0.05f);
            Assert.Greater(big.dynoPeakPowerCv, small.dynoPeakPowerCv + 10f);
        }
    }
}
