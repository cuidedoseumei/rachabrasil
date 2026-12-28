using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using RachaBrasil.Save;
using UnityEngine;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// As peças que vieram depois da divisão por componente: volante, polias, cárter e bomba de óleo, ignição,
    /// nitro, água-metanol, blow-off, câmbio automático com conversor, cardã, rodas, pneus da frente, barras,
    /// amortecedores, gaiola, alívio e lastro, e as regras que vieram com elas.
    /// </summary>
    public class LaterPartsTests
    {
        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        private static readonly PartSlot[] NewSlots =
        {
            PartSlot.Volante, PartSlot.Polias, PartSlot.Carter, PartSlot.BombaOleo, PartSlot.Ignicao, PartSlot.Nitro,
            PartSlot.AguaMetanol, PartSlot.BlowOff, PartSlot.Conversor, PartSlot.Cardan, PartSlot.Rodas,
            PartSlot.PneusDianteiros, PartSlot.BarrasTracao, PartSlot.Amortecedores, PartSlot.Gaiola, PartSlot.Alivio,
            PartSlot.Lastro
        };

        [Test]
        public void EveryNewSlot_HasAStockPart_SoOldSavesKeepWorking()
        {
            CarData opala = Db.GetCar("opalao_4100");
            CarBuild build = CarBuild.CreateStock(opala, Db);
            foreach (PartSlot slot in NewSlots)
            {
                PartData stock = Db.GetStockPart(slot, opala);
                Assert.IsNotNull(stock, slot.ToString());
                Assert.AreEqual(0, stock.tier, slot.ToString());
                Assert.AreSame(stock, build.GetPart(slot), slot + ": carro novo já vem com a original");
                if (slot != PartSlot.BombaOleo) Assert.Greater(Db.GetParts(slot).Count, 2, slot + ": tem opções para escolher");
            }

            // A original não mexe em nada: o carro de fábrica continua igual.
            Assert.AreEqual(opala.chassis.curbWeightKg, build.WeightKg, 0.01f);
            Assert.IsFalse(build.IsAutomatic);
            Assert.IsFalse(build.HasNitro);
            Assert.AreEqual(0, build.CageLevel);
        }

        [Test]
        public void TheWorkshop_ShowsTheBodyworkGroup_WithReliefBallastCageAndParachute()
        {
            CollectionAssert.AreEquivalent(new[] { PartSlot.Alivio, PartSlot.Gaiola, PartSlot.Lastro, PartSlot.Paraquedas },
                PartGroup.Carroceria.Slots());
            foreach (PartSlot slot in NewSlots)
                Assert.IsFalse(string.IsNullOrEmpty(slot.ToLabel()), slot.ToString());
        }

        // ------------------------------------------------------------------ óleo

        [Test]
        public void StickyLaunch_StarvesTheStockSump_AndTheDrySumpFixesIt()
        {
            TrackData track = TestGarage.Track("curitiba_aic");
            CarBuild stock = BuildPresets.Create(Db, Db.GetCar("mavericao_v8"), CarPrep.Bolido);
            TestGarage.InstallAll(stock, "carter_original");
            TestGarage.InstallAll(stock, "bomba_oleo_original");
            PerformanceSummary starved = CarPhysicsCalculator.Evaluate(stock, track, RaceDistance.M402);
            Assert.Greater(starved.predictedRun.state.peakAccelG, 1.5f, "Bólido de slick passa de 1,5 g");
            Assert.Greater(starved.breakdown.oilRisk, 0.005f);
            Assert.IsTrue(TestGarage.HasWarning(starved, BuildWarningType.FaltaDeOleo));

            // O cárter seco já vem com a bomba de estágios que ele precisa.
            TestGarage.InstallAll(stock, "carter_seco");
            Assert.IsFalse(CarPhysicsCalculator.BuildSpec(stock, track).drySumpNoScavenge);
            PerformanceSummary dry = CarPhysicsCalculator.Evaluate(stock, track, RaceDistance.M402);
            Assert.AreEqual(0f, dry.breakdown.oilRisk, 1e-4f);
            Assert.IsFalse(TestGarage.HasWarning(dry, BuildWarningType.FaltaDeOleo));
        }

        [Test]
        public void ExternalOilPump_LiftsTheStockPumpRevCap_AndItsStagesAddPower()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap", "molas_titanio", "bielas_forjadas_h");
            Assert.IsTrue(TuningRules.IsRevLimitedByOilPump(build));
            float capped = TuningRules.GetSafeRpm(build);
            Assert.AreEqual(TuningRules.OilPumpMaxRpm(build), capped, 0.1f);

            TestGarage.InstallAll(build, "bomba_oleo_externa_1");
            Assert.IsFalse(TuningRules.IsRevLimitedByOilPump(build));
            Assert.Greater(TuningRules.GetSafeRpm(build), capped);

            // Cada estágio de retorno faz vácuo no cárter: mais potência e menos desgaste.
            float onePower = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark).dynoPeakPowerCv;
            TestGarage.InstallAll(build, "bomba_oleo_externa_5");
            VehicleSpec five = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            Assert.Greater(five.dynoPeakPowerCv, onePower);
            Assert.Less(five.bottomEndWearMult, 1f);
            Assert.AreEqual(4, Db.GetParts(PartSlot.Carter).FindAll(p => p.oilPumpStages > 0).Count, "Alto volume, 2, 3 e 5 estágios");
            Assert.AreEqual(0, Db.GetParts(PartSlot.BombaOleo).FindAll(p => p.basePriceBRL > 0).Count, "A bomba vem na lubrificação");
        }

        [Test]
        public void OldSave_WithSumpAndOilPump_KeepsTheBestOfBoth_AndRefundsRevisedParts()
        {
            CarData golzera = Db.GetCar("golzera_quadrado_ap");
            var saved = new SavedCareer { started = true, money = 1000 };
            var car = new SavedCar { carId = golzera.id, instanceId = "c1" };
            car.parts.Add(new SavedPart { partId = "carter_defletor", condition = 1f });
            car.parts.Add(new SavedPart { partId = "bomba_oleo_externa_3", condition = 1f });
            car.parts.Add(new SavedPart { partId = "embreagem_ceramica", condition = 1f });
            saved.cars.Add(car);
            saved.activeCarInstanceId = "c1";

            PlayerProfile profile = SaveMapper.ToProfile(saved, Db);
            CarBuild build = profile.FindCar("c1");
            Assert.AreEqual("carter_seco", build.GetPart(PartSlot.Carter).id, "Fica o melhor dos dois");
            Assert.AreEqual(3, CarPhysicsCalculator.OilPumpStages(build));
            // Cárter 900 + bomba 4.400 viram um conjunto de 8.500 (nada a devolver); a cerâmica baixou de 2.800 para 1.400.
            int ceramic = Db.GetPart("embreagem_ceramica").GetPrice(golzera);
            int expected = Mathf.RoundToInt(2800 * golzera.partsCostMultiplier / 10f) * 10 - ceramic;
            Assert.Greater(expected, 0);
            Assert.AreEqual(1000 + expected, profile.money);

            // Salvo de novo, já está na lista nova: não devolve duas vezes.
            PlayerProfile again = SaveMapper.ToProfile(SaveMapper.ToSaved(profile), Db);
            Assert.AreEqual(profile.money, again.money);
        }

        [Test]
        public void WildCam_OnlyLiftsThePowerBand_AsFarAsTheHeadBreathes()
        {
            CarBuild alone = TestGarage.Build("golzera_quadrado_ap", "comando_310_roletado", "molas_titanio");
            VehicleSpec stockHead = CarPhysicsCalculator.BuildSpec(alone, TestGarage.Velopark);
            Assert.Less(stockHead.camBandShiftRpm, stockHead.camBandShiftAskedRpm * 0.5f, "Cabeçote original segura o comando bravo");

            CarBuild supported = TestGarage.Build("golzera_quadrado_ap", "comando_310_roletado", "molas_titanio",
                "cabecote_cnc", "admissao_itb", "escape_dimensionado_3");
            VehicleSpec raceHead = CarPhysicsCalculator.BuildSpec(supported, TestGarage.Velopark);
            Assert.AreEqual(raceHead.camBandShiftAskedRpm, raceHead.camBandShiftRpm, 0.5f, "Com o conjunto todo, a faixa sobe inteira");

            // Comando manso cabe no cabeçote de fábrica.
            CarBuild mild = TestGarage.Build("golzera_quadrado_ap", "comando_260");
            VehicleSpec mildSpec = CarPhysicsCalculator.BuildSpec(mild, TestGarage.Velopark);
            Assert.AreEqual(mildSpec.camBandShiftAskedRpm, mildSpec.camBandShiftRpm, 0.5f);
        }

        // --------------------------------------------------------------- ignição

        [Test]
        public void StockIgnition_MissesAtHighBoost_AndTheCapacitiveOneDoesNot()
        {
            CarBuild stock = TestGarage.GolzeraTurbo(1.0f, true);
            stock.tune.boostBar = 2.0f;
            TuningRules.ClampTune(stock);
            PerformanceSummary misfire = CarPhysicsCalculator.Evaluate(stock, TestGarage.Velopark, RaceDistance.M201);
            Assert.IsTrue(TestGarage.HasWarning(misfire, BuildWarningType.FalhaDeIgnicao));

            CarBuild capacitive = stock.Clone();
            TestGarage.InstallAll(capacitive, "ignicao_capacitiva");
            PerformanceSummary strong = CarPhysicsCalculator.Evaluate(capacitive, TestGarage.Velopark, RaceDistance.M201);
            Assert.IsFalse(TestGarage.HasWarning(strong, BuildWarningType.FalhaDeIgnicao));
            Assert.Greater(strong.dyno.peakPowerCv, misfire.dyno.peakPowerCv * 1.1f);
        }

        // ----------------------------------------------------------------- nitro

        [Test]
        public void Nitro_AddsPower_OnlyInTurboA_AndCostsARefillPerRun()
        {
            // Embreagem e câmbio que aguentam o torque do nitro.
            CarBuild build = TestGarage.Build("opalao_4100", "pneu_slick", "embreagem_ceramica", "cambio_forjado");
            RaceCategory before = CategoryRules.Classify(build);
            Assert.AreEqual(RaceCategory.TA, before);
            float stockEt = TestGarage.Run(build, TestGarage.Velopark, RaceDistance.M402).elapsedTime;

            TestGarage.InstallAll(build, "nitro_molhado_150");
            Assert.IsTrue(build.HasNitro);
            // Aspirado com nitro não cabe em categoria oficial; turbo com nitro só na Turbo A.
            Assert.AreEqual(RaceCategory.Livre, CategoryRules.Classify(build));
            Assert.IsFalse(CategoryRules.IsEligible(build, RaceCategory.TA, out string reason));
            StringAssert.Contains("Nitro", reason);

            build.tune.nitroShotPct = 100f;
            build.tune.nitroDelaySec = 1f;
            RunResult nitro = TestGarage.Run(build, TestGarage.Velopark, RaceDistance.M402);
            Assert.Greater(nitro.state.nitroTime, 1f);
            Assert.Less(nitro.elapsedTime, stockEt - 1f);
            Assert.AreEqual(110, EconomyRules.NitroRefillCost(build));
            build.tune.nitroShotPct = 50f;
            Assert.AreEqual(55, EconomyRules.NitroRefillCost(build));
            Assert.AreEqual(EconomyRules.FuelCost(build.fuel) + 55, EconomyRules.RunConsumablesCost(build));

            CarBuild turbo = TestGarage.GolzeraTurbo(1.0f, true, "pneu_slick");
            TestGarage.InstallAll(turbo, "nitro_seco_75");
            Assert.AreEqual(RaceCategory.DTA, CategoryRules.Classify(turbo));
            Assert.IsTrue(CategoryRules.IsEligible(turbo, RaceCategory.DTA, out _));
            Assert.IsFalse(CategoryRules.AllowsNitro(RaceCategory.DTB));
        }

        [Test]
        public void NitroAutoTune_OpensItLate_EnoughNotToSpinTheTires()
        {
            CarBuild build = TestGarage.Build("opalao_4100", "pneu_radial_largo", "nitro_fogger_400", "ignicao_capacitiva");
            Assert.IsTrue(BuildPresets.TuneNitro(build, TestGarage.Velopark, RaceDistance.M402));
            RunResult tuned = TestGarage.Run(build, TestGarage.Velopark, RaceDistance.M402);
            CarBuild early = build.Clone();
            early.tune.nitroDelaySec = 0f;
            early.tune.nitroShotPct = 100f;
            Assert.LessOrEqual(tuned.elapsedTime, TestGarage.Run(early, TestGarage.Velopark, RaceDistance.M402).elapsedTime + 0.001f);
        }

        [Test]
        public void Dyno_WithoutNitroKit_HasNoNitroCurve()
        {
            CarBuild build = TestGarage.Build("opalao_4100");
            DynoResult dyno = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark), 100f);
            Assert.IsFalse(dyno.HasNitro);
            Assert.IsNull(dyno.nitroPowerCv);
            Assert.AreEqual(0f, dyno.nitroShotCv);
        }

        [Test]
        public void Dyno_WithNitro_RisesOnlyFromTheKitMinimumRpm_AndKeepsTheMainCurve()
        {
            CarBuild build = TestGarage.Build("opalao_4100", "pneu_slick", "embreagem_ceramica", "cambio_forjado", "ignicao_capacitiva");
            DynoResult plain = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark), 100f);
            TestGarage.InstallAll(build, "nitro_molhado_150");
            build.tune.nitroShotPct = 100f;
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            DynoResult dyno = CarPhysicsCalculator.ComputeDyno(spec, 100f);

            Assert.IsTrue(dyno.HasNitro);
            Assert.AreEqual(spec.nitroCv, dyno.nitroShotCv, 0.01f);
            Assert.AreEqual(spec.nitroMinRpm, dyno.nitroMinRpm, 0.01f);
            // A curva principal não muda: a potência só muda com o nitro acionado.
            Assert.AreEqual(plain.peakPowerCv, dyno.peakPowerCv, 0.5f);
            Assert.AreEqual(dyno.peakPowerCv, spec.dynoPeakPowerCv, 2f);

            for (int i = 0; i < dyno.rpm.Length; i++)
            {
                if (dyno.rpm[i] < dyno.nitroMinRpm)
                {
                    Assert.AreEqual(dyno.powerCv[i], dyno.nitroPowerCv[i], 0.001f, "abaixo do giro mínimo o nitro não abre");
                    Assert.IsFalse(dyno.NitroOpenAt(dyno.rpm[i]));
                }
                else
                {
                    Assert.IsTrue(dyno.NitroOpenAt(dyno.rpm[i]));
                    // Kit molhado com faísca boa: o nitro soma a dose inteira (o torque dela no giro).
                    Assert.AreEqual(dyno.powerCv[i] + dyno.nitroShotCv, dyno.nitroPowerCv[i], 3f, "a " + dyno.rpm[i] + " rpm");
                    Assert.AreEqual(dyno.nitroPowerCv[i] * spec.drivetrainEfficiency, dyno.nitroWheelPowerCv[i], 0.01f);
                }
            }

            Assert.Greater(dyno.peakNitroPowerCv, dyno.peakPowerCv + 0.9f * dyno.nitroShotCv);
            Assert.GreaterOrEqual(dyno.peakNitroPowerRpm, dyno.nitroMinRpm);

            // Metade da abertura, metade do ganho.
            build.tune.nitroShotPct = 50f;
            DynoResult half = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark), 100f);
            Assert.AreEqual(0.5f * dyno.nitroShotCv, half.nitroShotCv, 0.01f);
            Assert.Less(half.peakNitroPowerCv, dyno.peakNitroPowerCv - 0.4f * dyno.nitroShotCv);

            // Ignição original: a faísca não acende a carga a mais e o nitro rende menos (igual na corrida).
            CarBuild weakSpark = TestGarage.Build("opalao_diplomata", "pneu_slick", "embreagem_ceramica", "cambio_forjado");
            TestGarage.InstallAll(weakSpark, "nitro_molhado_150");
            weakSpark.tune.nitroShotPct = 100f;
            DynoResult misfire = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(weakSpark, TestGarage.Velopark), 100f);
            Assert.Less(misfire.peakNitroPowerCv - misfire.peakPowerCv, dyno.peakNitroPowerCv - dyno.peakPowerCv - 3f);
        }

        [Test]
        public void Dyno_DryNitroWithSmallInjectors_GainsLessThanWetAtTheSameDose()
        {
            CarBuild wet = TestGarage.Build("golzera_quadrado_ap", "pneu_slick");
            TestGarage.InstallAll(wet, "nitro_molhado_150");
            wet.tune.nitroShotPct = 50f;
            CarBuild dry = TestGarage.Build("golzera_quadrado_ap", "pneu_slick");
            TestGarage.InstallAll(dry, "nitro_seco_75");
            dry.tune.nitroShotPct = 100f;

            VehicleSpec wetSpec = CarPhysicsCalculator.BuildSpec(wet, TestGarage.Velopark);
            VehicleSpec drySpec = CarPhysicsCalculator.BuildSpec(dry, TestGarage.Velopark);
            Assert.AreEqual(wetSpec.nitroCv, drySpec.nitroCv, 0.01f, "mesma dose nos dois kits");
            DynoResult wetDyno = CarPhysicsCalculator.ComputeDyno(wetSpec, 100f);
            DynoResult dryDyno = CarPhysicsCalculator.ComputeDyno(drySpec, 100f);

            float wetGain = wetDyno.peakNitroPowerCv - wetDyno.peakPowerCv;
            float dryGain = dryDyno.peakNitroPowerCv - dryDyno.peakPowerCv;
            Assert.Less(dryGain, wetGain - 5f, "os bicos originais não dão o combustível do nitro seco");
            float maxLean = 0f;
            foreach (float lean in dryDyno.nitroLean) maxLean = Mathf.Max(maxLean, lean);
            Assert.Greater(maxLean, 0f, "o kit seco empobrece a mistura");
        }

        // ------------------------------------------------------------ automático

        [Test]
        public void AutomaticGearbox_OnlyForRearWheelDrive_AndBringsItsOwnRatios()
        {
            PartData powerglide = Db.GetPart("cambio_pauerglaide");
            PartData th400 = Db.GetPart("cambio_turbo_hidra");
            Assert.IsTrue(powerglide.isAutomatic && th400.isAutomatic);

            CarBuild gol = TestGarage.Build("golzera_quadrado_ap");
            Assert.IsFalse(gol.CanInstall(powerglide, out _), "Automático de tração traseira não vai no Gol");

            CarBuild maverick = TestGarage.Build("mavericao_v8");
            Assert.IsTrue(maverick.Install(powerglide));
            Assert.IsTrue(maverick.IsAutomatic);
            Assert.AreEqual(2, maverick.GearCount);
            Assert.AreEqual(2, maverick.tune.gearRatios.Length);
            Assert.AreEqual(1.76f, maverick.tune.gearRatios[0], 0.001f);
            Assert.IsFalse(TuningRules.GetLimits(maverick).canEditClutch, "No automático quem acopla é o conversor");

            Assert.IsTrue(maverick.Install(th400));
            Assert.AreEqual(3, maverick.tune.gearRatios.Length);

            // Volta para o manual: as relações de fábrica voltam.
            Assert.IsTrue(maverick.Install(Db.GetPart("cambio_forjado")));
            Assert.AreEqual(maverick.car.GearCount, maverick.tune.gearRatios.Length);
        }

        [Test]
        public void AutomaticWithStallConverter_RunsTheQuarterMile()
        {
            CarBuild build = BuildPresets.Create(Db, Db.GetCar("mavericao_v8"), CarPrep.TurboForte);
            TestGarage.InstallAll(build, "pneu_slick");
            float manual = TestGarage.Run(build, TestGarage.Velopark, RaceDistance.M402).elapsedTime;

            TestGarage.InstallAll(build, "cambio_turbo_hidra");
            TestGarage.InstallAll(build, "conversor_4500");
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            Assert.IsTrue(spec.isAutomatic);
            Assert.Greater(spec.converterStallRpm, 2500f);
            RunResult run = TestGarage.Run(build, TestGarage.Velopark, RaceDistance.M402);
            Assert.IsTrue(run.finished);
            Assert.Less(run.elapsedTime, manual + 1.5f, "O automático perde pouco para o manual");
            Assert.Greater(run.state.gear, 1, "Troca de marcha sozinho");
        }

        // ------------------------------------------------------------- transmissão

        [Test]
        public void Driveshaft_IsPartOfTheRearDriveline_AndBreaksAsADriveshaft()
        {
            CarBuild gol = TestGarage.Build("golzera_quadrado_ap");
            Assert.IsFalse(gol.CanInstall(Db.GetPart("cardan_aluminio"), out _), "Tração dianteira não tem cardã");

            CarBuild opala = TestGarage.Build("opalao_4100", "cambio_pro_mod", "diferencial_reforcado");
            CarPhysicsCalculator.GearboxCapacityMult(opala, out PartSlot weakest);
            Assert.AreEqual(PartSlot.Cardan, weakest, "Câmbio e diferencial fortes: o cardã original é o elo mais fraco");
            Assert.AreEqual(FailureType.CardanQuebrado, CarPhysicsCalculator.BuildSpec(opala, TestGarage.Velopark).gearboxFailure);
            Assert.AreEqual(PartSlot.Cardan, FailureType.CardanQuebrado.BrokenSlot());
        }

        // ----------------------------------------------------------------- chassi

        [Test]
        public void LightWheelsAndFlywheel_SpinUpFaster()
        {
            // Com slick: no pneu de rua o ganho vira patinação.
            CarBuild stock = TestGarage.Build("opalao_4100", "pneu_slick");
            CarBuild light = TestGarage.Build("opalao_4100", "pneu_slick", "rodas_forjadas", "volante_aluminio", "polias_sem_acessorios");
            VehicleSpec a = CarPhysicsCalculator.BuildSpec(stock, TestGarage.Velopark);
            VehicleSpec b = CarPhysicsCalculator.BuildSpec(light, TestGarage.Velopark);
            Assert.Less(b.engineInertia, a.engineInertia);
            Assert.Less(b.massKg, a.massKg);
            Assert.Greater(b.dynoPeakPowerCv, a.dynoPeakPowerCv, "Sem os acessórios o motor rende mais");
            Assert.Less(TestGarage.Run(light, TestGarage.Velopark, RaceDistance.M402).elapsedTime,
                TestGarage.Run(stock, TestGarage.Velopark, RaceDistance.M402).elapsedTime);
        }

        [Test]
        public void SkinnyFrontTires_OnlyOnRearWheelDrive_AndRollEasier()
        {
            Assert.IsFalse(TestGarage.Build("golzera_quadrado_ap").CanInstall(Db.GetPart("pneu_dianteiro_estreito"), out _));
            CarBuild opala = TestGarage.Build("opalao_4100", "pneu_dianteiro_estreito");
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(opala, TestGarage.Velopark);
            Assert.Less(spec.rollingAxleFactor, 1f);
        }

        [Test]
        public void FourLink_NearTheIdealAntiSquat_GripsMoreThanFarFromIt()
        {
            CarBuild build = TestGarage.Build("opalao_4100", "pneu_slick", "four_link");
            Assert.IsTrue(TuningRules.GetLimits(build).canEditAntiSquat);
            Assert.IsFalse(TestGarage.Build("golzera_quadrado_ap").CanInstall(Db.GetPart("four_link"), out _));

            VehicleSpec probe = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            build.tune.antiSquatPct = CarPhysicsCalculator.IdealAntiSquatPct(probe.trackGrip, probe.trackBumpiness);
            float ideal = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark).transferUse;
            build.tune.antiSquatPct = TuningRules.AntiSquatMinPct;
            float off = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark).transferUse;
            Assert.Greater(ideal, off);
        }

        [Test]
        public void AdjustableDampers_ChangeHowTheCarPlants()
        {
            CarBuild build = TestGarage.Build("opalao_4100", "pneu_slick", "amortecedores_duplo");
            Assert.IsTrue(TuningRules.GetLimits(build).canEditDampers);
            build.tune.damperFront = 0f;
            build.tune.damperRear = 1f;
            float planted = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark).transferUse;
            build.tune.damperFront = 1f;
            build.tune.damperRear = 0f;
            Assert.Greater(planted, CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark).transferUse);
        }

        // ------------------------------------------------------- gaiola e peso

        [Test]
        public void FastCars_NeedACage_OnOfficialTracks()
        {
            Assert.AreEqual(0, CategoryRules.RequiredCageLevel(12f, RaceDistance.M402));
            Assert.AreEqual(1, CategoryRules.RequiredCageLevel(11f, RaceDistance.M402));
            Assert.AreEqual(2, CategoryRules.RequiredCageLevel(9.5f, RaceDistance.M402));
            Assert.AreEqual(3, CategoryRules.RequiredCageLevel(8f, RaceDistance.M402));
            Assert.AreEqual(3, CategoryRules.RequiredCageLevel(5.4f, RaceDistance.M201));

            // O rival rápido sai da oficina com a gaiola que o tempo dele pede.
            TrackData track = TestGarage.Track("curitiba_aic");
            CarBuild bolido = TestGarage.Preset(Db.GetCar("opalao_4100"), CarPrep.Bolido, EventClass.Livre, track,
                RaceDistance.M402);
            RunResult run = CarPhysicsCalculator.Evaluate(bolido, track, RaceDistance.M402).predictedRun;
            Assert.GreaterOrEqual(bolido.CageLevel, CategoryRules.RequiredCageLevel(run.elapsedTime, RaceDistance.M402));
            Assert.Greater(bolido.CageLevel, 0);

            // Sem a gaiola o diagnóstico avisa.
            TestGarage.InstallAll(bolido, "gaiola_sem");
            Assert.IsTrue(TestGarage.HasWarning(CarPhysicsCalculator.Evaluate(bolido, track, RaceDistance.M402),
                BuildWarningType.GaiolaObrigatoria));
        }

        [Test]
        public void Relief_BelowTheCategoryMinimum_NeedsBallast()
        {
            CarBuild build = TestGarage.Build("opalao_4100");
            float curb = build.car.chassis.curbWeightKg;
            Assert.IsTrue(CategoryRules.IsEligible(build, RaceCategory.TA, out _));

            TestGarage.InstallAll(build, "alivio_estagio3");
            Assert.AreEqual(curb * (1f - 0.165f), build.WeightKg, 0.5f);
            Assert.IsFalse(CategoryRules.IsEligible(build, RaceCategory.TA, out string reason), "Aspirada: mínimo 90%");
            StringAssert.Contains("peso mínimo", reason);

            TestGarage.InstallAll(build, "lastro_100");
            Assert.GreaterOrEqual(build.WeightKg, CategoryRules.MinWeightKg(build, RaceCategory.TA));
            Assert.IsTrue(CategoryRules.IsEligible(build, RaceCategory.TA, out _));
            Assert.AreEqual(0f, CategoryRules.MinWeightKg(build, RaceCategory.Livre));
            Assert.AreEqual(0.80f, CategoryRules.MinWeightFraction(RaceCategory.TTA), 1e-4f);
        }

        [Test]
        public void ReliefSpecialOrder_ChoosesPanelByPanel()
        {
            Assert.IsTrue(SpecialOrders.Allows(PartSlot.Alivio));
            float[] all = SpecialOrders.Defaults(PartSlot.Alivio);
            PartData full = Db.GetSpecialOrder(PartSlot.Alivio, false, all);
            PartData stage3 = Db.GetPart("alivio_estagio3");
            Assert.AreEqual(stage3.curbWeightDeltaFraction, full.curbWeightDeltaFraction, 1e-4f, "Todos os painéis = estágio 3");
            Assert.AreEqual(Mathf.RoundToInt(stage3.basePriceBRL * SpecialOrders.PriceMult), full.basePriceBRL);

            var hoodOnly = new float[all.Length];
            hoodOnly[1] = 1f;
            PartData hood = Db.GetSpecialOrder(PartSlot.Alivio, false, hoodOnly);
            Assert.AreEqual(-0.02f, hood.curbWeightDeltaFraction, 1e-4f);
            Assert.AreEqual(1f, hood.weightFrontShare, 1e-4f, "O capô sai todo da frente");
            Assert.Less(hood.basePriceBRL, full.basePriceBRL);

            CarBuild build = TestGarage.Build("opalao_4100");
            Assert.IsTrue(build.Install(hood));
            Assert.AreEqual(hood.id, Db.GetPart(hood.id).id, "O ID refaz a peça (save e multiplayer)");

            PartData none = Db.GetSpecialOrder(PartSlot.Alivio, false, new float[all.Length]);
            Assert.IsFalse(build.CanInstall(none, out _), "Sem painel nenhum não há o que encomendar");
        }

        [Test]
        public void ChassisAndNitroTune_SurviveTheSave()
        {
            CarBuild build = TestGarage.Build("opalao_4100", "pneu_slick", "four_link", "amortecedores_duplo", "nitro_seco_75");
            build.tune.nitroShotPct = 65f;
            build.tune.nitroDelaySec = 1.2f;
            build.tune.antiSquatPct = 85f;
            build.tune.damperFront = 0.25f;
            build.tune.damperRear = 0.75f;
            CarBuild loaded = SaveMapper.ToBuild(JsonUtility.FromJson<SavedCar>(JsonUtility.ToJson(SaveMapper.ToSaved(build))), Db);
            Assert.AreEqual(65f, loaded.tune.nitroShotPct, 0.01f);
            Assert.AreEqual(1.2f, loaded.tune.nitroDelaySec, 0.01f);
            Assert.AreEqual(85f, loaded.tune.antiSquatPct, 0.01f);
            Assert.AreEqual(0.25f, loaded.tune.damperFront, 0.01f);
            Assert.AreEqual(0.75f, loaded.tune.damperRear, 0.01f);
            Assert.AreEqual("nitro_seco_75", loaded.GetPart(PartSlot.Nitro).id);
        }

        [Test]
        public void CardanAndBearingFailures_HaveTheirOwnSoundAndMarks()
        {
            BreakdownProfile bearing = BreakdownEffects.For(FailureType.BronzinaFundida);
            BreakdownProfile shaft = BreakdownEffects.For(FailureType.CardanQuebrado);
            Assert.IsTrue(bearing.InEngine);
            Assert.IsFalse(shaft.InEngine);
            Assert.Greater(shaft.sparks, 0, "O cardã raspa no chão");
        }
    }
}
