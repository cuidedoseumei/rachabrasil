using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Save;
using RachaBrasil.Tuning;
using UnityEngine;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Special order: uma por componente, a última opção, +40% sobre a peça anterior (forjada ou billet),
    /// medidas detalhadas guardadas no ID e montagem simulada antes de encomendar.
    /// </summary>
    [TestFixture]
    public class SpecialOrderTests
    {
        private const string Car = "golzera_quadrado_ap";

        private static readonly PartSlot[] OrderSlots =
        {
            PartSlot.Pistoes, PartSlot.Bielas, PartSlot.Virabrequim, PartSlot.Bloco,
            PartSlot.Cabecote, PartSlot.Comando, PartSlot.Turbina, PartSlot.Bicos, PartSlot.Alivio
        };

        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        private static VehicleSpec Spec(CarBuild build)
        {
            return CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
        }

        private static PartData Order(PartSlot slot, bool billet, params object[] keyValues)
        {
            PartData part = Db.GetSpecialOrder(slot, billet, SpecialOrders.Values(slot, keyValues));
            Assert.IsNotNull(part, slot.ToString());
            return part;
        }

        private static TuningManager Workshop(CarBuild build, int money, out PlayerProfile profile)
        {
            profile = CareerManager.CreateNewProfile("Teste");
            profile.garage.Add(build);
            profile.activeCarInstanceId = build.instanceId;
            profile.money = money;
            return new TuningManager(Db, build, profile, TestGarage.Velopark, RaceDistance.M201);
        }

        [Test]
        public void Rival_DoesNotPayForAnOrderThatBarelyGainsTime()
        {
            // A turbina sob medida sai a 1,4× a biturbo: no turbo de rua do Astra ela andava um centésimo a mais
            // por uns R$ 70 mil. O preparador fica com a de prateleira.
            CarBuild rival = BuildPresets.Create(Db, Db.GetCar("astrinha_gsi"), CarPrep.TurboDeRua, EventClass.Livre,
                TestGarage.Velopark, RaceDistance.M402);
            Assert.IsFalse(rival.GetPart(PartSlot.Turbina).IsSpecialOrder, rival.GetPart(PartSlot.Turbina).id);
        }

        [Test]
        public void OneOrderPerComponent_BilletOnlyWhereTheCatalogHasBillet()
        {
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                var slot = (PartSlot)i;
                Assert.AreEqual(OrderSlots.Contains(slot), SpecialOrders.Allows(slot), slot.ToString());
                bool catalogBillet = Db.GetParts(slot).Any(p => p.isBillet);
                Assert.AreEqual(catalogBillet, SpecialOrders.AllowsBillet(slot), slot.ToString());
            }
        }

        [Test]
        public void Price_IsThePreviousOptionPlusFortyPercent()
        {
            CarData car = Db.GetCar(Car);
            foreach (PartSlot slot in OrderSlots)
            {
                foreach (bool billet in new[] { false, true })
                {
                    if (billet && !SpecialOrders.AllowsBillet(slot)) continue;
                    PartData basePart = Db.GetSpecialOrderBase(slot, billet);
                    // A base é a melhor (mais cara) do catálogo naquele material: a opção logo antes da encomenda.
                    PartData best = Db.GetParts(slot).Where(p => p.isBillet == billet).OrderBy(p => p.basePriceBRL).Last();
                    Assert.AreSame(best, basePart, slot + (billet ? " billet" : ""));

                    PartData custom = Db.GetSpecialOrder(slot, billet, SpecialOrders.Defaults(slot));
                    Assert.AreEqual(Mathf.RoundToInt(basePart.basePriceBRL * 1.4f / 10f) * 10, custom.basePriceBRL, slot.ToString());
                    Assert.AreEqual(basePart.GetPrice(car) * 1.4f, custom.GetPrice(car), 10f, slot.ToString());
                    Assert.AreEqual(billet, custom.isBillet, slot.ToString());
                }
            }
        }

        [Test]
        public void SameMeasures_GiveTheSamePart_AndTheIdCarriesThem()
        {
            PartData custom = Order(PartSlot.Virabrequim, true, "stroke", 5.6f); // encaixa em 6 mm
            Assert.AreEqual("virabrequim_billet~so:stroke=6", custom.id);
            Assert.AreSame(custom, Order(PartSlot.Virabrequim, true, "stroke", 6f));
            Assert.AreSame(custom, Db.GetPart("virabrequim_billet~so:stroke=6"));
            Assert.AreSame(Db.GetPart("virabrequim_billet"), custom.BasePart);
            Assert.AreEqual(6f, custom.strokeDeltaMm);

            PartData cam = Order(PartSlot.Comando, false, "dur", 296f, "lift", 11.5f);
            Assert.AreEqual("comando_310_roletado~so:dur=296;lift=11.5", cam.id);
            Assert.IsNull(Db.GetPart("comando_310_roletado~so:dur=lixo"));
            Assert.IsNull(Db.GetPart("comando_272~so:dur=296;lift=11"), "Só a última peça da lista é base de encomenda");
        }

        [Test]
        public void DefaultMeasures_CopyEveryNumberOfTheBase()
        {
            var skip = new HashSet<string> { "id", "displayName", "description", "basePriceBRL", "specialOrder",
                "maxBoreOversizeMm", "maxStrokeGain" };
            foreach (PartSlot slot in OrderSlots)
            {
                PartData basePart = Db.GetSpecialOrderBase(slot, false);
                PartData copy = Db.GetSpecialOrder(slot, false, SpecialOrders.Defaults(slot));
                foreach (FieldInfo field in typeof(PartData).GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    if (skip.Contains(field.Name)) continue;
                    if (slot == PartSlot.Turbina && field.Name.StartsWith("turbo")) continue; // turbina é feita do zero
                    object a = field.GetValue(basePart), b = field.GetValue(copy);
                    if (a is float) Assert.AreEqual((float)a, (float)b, 1e-4f, slot + "." + field.Name);
                    else Assert.AreEqual(a, b, slot + "." + field.Name);
                }
            }
        }

        [Test]
        public void CustomTurbo_AtTheDefaults_IsLikeTheCatalogTwin()
        {
            PartData twin = Db.GetPart("biturbo_082_roletado");
            PartData custom = Db.GetSpecialOrder(PartSlot.Turbina, false, SpecialOrders.Defaults(PartSlot.Turbina));
            Assert.AreEqual(twin.turboFlowCapacityCv, custom.turboFlowCapacityCv, twin.turboFlowCapacityCv * 0.03f);
            Assert.AreEqual(twin.turboFullSpoolFlow, custom.turboFullSpoolFlow, twin.turboFullSpoolFlow * 0.03f);
            Assert.AreEqual(twin.turboMaxBoostBar, custom.turboMaxBoostBar, 0.05f);
            Assert.AreEqual(twin.turboSpoolTimeSec, custom.turboSpoolTimeSec, 0.02f);
        }

        [Test]
        public void BiggerTurboWheel_FlowsMore_ButSpoolsLater_AndTwoFlowTwice()
        {
            PartData small = Order(PartSlot.Turbina, false, "count", 1, "wheel", 56f);
            PartData big = Order(PartSlot.Turbina, false, "count", 1, "wheel", 70f);
            PartData twin = Order(PartSlot.Turbina, false, "count", 2, "wheel", 56f);
            PartData openAr = Order(PartSlot.Turbina, false, "count", 1, "wheel", 56f, "ar", 1.0f);
            Assert.Greater(big.turboFlowCapacityCv, small.turboFlowCapacityCv);
            Assert.Greater(big.turboFullSpoolFlow, small.turboFullSpoolFlow);
            Assert.Greater(big.turboSpoolTimeSec, small.turboSpoolTimeSec);
            Assert.AreEqual(2f * small.turboFlowCapacityCv, twin.turboFlowCapacityCv, 1f);
            Assert.AreEqual(2, twin.turboCount);
            // Com o rotor da turbina casado, o compressor é o limite: abrir a carcaça quente só faz encher mais tarde.
            Assert.AreEqual(small.turboFlowCapacityCv, openAr.turboFlowCapacityCv, 1f);
            Assert.Greater(openAr.turboFullSpoolFlow, small.turboFullSpoolFlow, "Carcaça mais aberta enche mais tarde");
            StringAssert.Contains("Turbina", small.displayName);
            StringAssert.Contains("Biturbo", twin.displayName);
        }

        [Test]
        public void Turbo_HousingsWheelsAndShaft_AllChangeTheTurbo()
        {
            PartData baseTurbo = Order(PartSlot.Turbina, false, "count", 1, "wheel", 70f);
            Assert.AreEqual(SpecialOrders.MatchedTurbineWheelMm(70f), baseTurbo.turboTurbineWheelMm, "Sem pedir, vem o rotor da turbina casado");

            // Carcaça fria maior: mais ar em cima, enche um pouco mais tarde.
            PartData bigCold = Order(PartSlot.Turbina, false, "count", 1, "wheel", 70f, "car", 0.85f);
            Assert.Greater(bigCold.turboFlowCapacityCv, baseTurbo.turboFlowCapacityCv * 0.999f);
            Assert.Greater(bigCold.turboFullSpoolFlow, baseTurbo.turboFullSpoolFlow);

            // Rotor da turbina menor: enche antes, mas o lado quente segura a vazão.
            PartData smallHot = Order(PartSlot.Turbina, false, "count", 1, "wheel", 70f, "twheel", 58f);
            Assert.Less(smallHot.turboFullSpoolFlow, baseTurbo.turboFullSpoolFlow);
            Assert.Less(smallHot.turboFlowCapacityCv, baseTurbo.turboFlowCapacityCv);
            Assert.Less(SpecialOrders.TurboSideCv(smallHot, false), SpecialOrders.TurboSideCv(smallHot, true));

            // Eixo: cerâmico enche mais rápido, aguenta mais pressão e gasta menos; bucha, o contrário.
            PartData bucha = Order(PartSlot.Turbina, false, "count", 1, "wheel", 70f, "shaft", 0f);
            PartData ceramic = Order(PartSlot.Turbina, false, "count", 1, "wheel", 70f, "shaft", 2f);
            Assert.Less(ceramic.turboSpoolTimeSec, baseTurbo.turboSpoolTimeSec);
            Assert.Greater(bucha.turboSpoolTimeSec, baseTurbo.turboSpoolTimeSec);
            Assert.Greater(ceramic.turboMaxBoostBar, bucha.turboMaxBoostBar);
            Assert.Less(ceramic.baseWearPerRun, bucha.baseWearPerRun);
            StringAssert.Contains("eixo roletado cerâmico", SpecialOrders.Summary(ceramic, null).ToLowerInvariant());
        }

        [Test]
        public void Turbo_ThatDoesNotClose_CannotBeOrdered()
        {
            CarBuild build = TestGarage.Build(Car);
            PlayerProfile profile;
            TuningManager workshop = Workshop(build, 1000000, out profile);
            string reason;

            // Rotor da turbina pequeno demais para girar o compressor.
            PartData weak = Order(PartSlot.Turbina, false, "count", 1, "wheel", 80f, "twheel", 56f);
            EngineAssembly a = workshop.SimulateSpecialOrder(weak);
            Assert.IsFalse(a.Feasible);
            Assert.AreEqual("turbo-rotor", a.problems[0].code);
            Assert.IsFalse(workshop.CanFit(weak, out reason));
            StringAssert.Contains("pequeno demais", reason);

            // Carcaça fria apertada para o rotor grande: surge.
            PartData tight = Order(PartSlot.Turbina, false, "count", 1, "wheel", 90f, "car", 0.45f);
            Assert.AreEqual("turbo-carcaca", workshop.SimulateSpecialOrder(tight).problems[0].code);

            // Casada, fecha.
            Assert.IsTrue(workshop.SimulateSpecialOrder(Order(PartSlot.Turbina, false, "count", 1, "wheel", 80f)).Feasible);
        }

        [Test]
        public void OldTurboOrders_StillOpen_WithTheMatchedTurbineWheel()
        {
            PartData old = Db.GetPart("biturbo_082_roletado~so:count=1;wheel=82;ar=0.88");
            Assert.IsNotNull(old);
            Assert.AreEqual(SpecialOrders.MatchedTurbineWheelMm(82f), old.turboTurbineWheelMm);
            Assert.AreEqual(SpecialOrders.TurboReferenceColdAr, old.turboColdAR, 0.001f);
            Assert.AreEqual(SpecialOrders.ShaftRoletado, old.turboShaft);
        }

        [Test]
        public void Injectors_FlowWhatWasOrdered()
        {
            PartData custom = Order(PartSlot.Bicos, false, "lb", 500f, "per", 2f);
            Assert.AreEqual(500f, custom.injectorLbPerHour);
            Assert.AreEqual(2, custom.injectorsPerCylinder);
            EngineSpec engine = Db.GetCar(Car).engine;
            Assert.AreEqual(500f * 2f * 4f * PartData.CvPerInjectorLbPerHour, custom.InjectorFlowCv(engine), 1f);
        }

        [Test]
        public void LongerCam_MorePowerUpTop_LessDownLow()
        {
            CarBuild baseCam = TestGarage.Build(Car, "molas_titanio", "comando_310_roletado");
            CarBuild longer = TestGarage.Build(Car, "molas_titanio");
            longer.Install(Order(PartSlot.Comando, false, "dur", 326f, "lift", 13f));
            VehicleSpec a = Spec(baseCam), b = Spec(longer);
            Assert.Greater(b.peakPowerRpm, a.peakPowerRpm);
            Assert.Greater(b.lowEndDeficit, a.lowEndDeficit);
            Assert.Greater(b.airflowMult, a.airflowMult);
        }

        [Test]
        public void Pistons_CompressionTradesTorqueForBoost()
        {
            CarBuild baseBuild = TestGarage.Build(Car, "pistoes_forjados_pro");
            CarBuild high = TestGarage.Build(Car);
            high.Install(Order(PartSlot.Pistoes, false, "cr", 1.5f));
            CarBuild low = TestGarage.Build(Car);
            low.Install(Order(PartSlot.Pistoes, false, "cr", -2f));
            VehicleSpec a = Spec(baseBuild), h = Spec(high), l = Spec(low);

            Assert.Greater(h.peakTorqueKgfmNa, a.peakTorqueKgfmNa);
            Assert.Greater(h.knockBaseDeg, a.knockBaseDeg);
            Assert.Less(l.peakTorqueKgfmNa, a.peakTorqueKgfmNa);
            Assert.Greater(low.GetPart(PartSlot.Pistoes).boostToleranceMult, Db.GetPart("pistoes_forjados_pro").boostToleranceMult,
                "Taxa baixa aguenta mais pressão");
            Assert.AreEqual(10.5f, EngineAssembly.Of(high).compressionRatio, 0.01f);
        }

        // ================================================================ montagem

        [Test]
        public void Stroker_NeedsThePistonPinRaised_ThenGivesDisplacement_AndCostsRpm()
        {
            CarBuild build = TestGarage.Build(Car, "bloco_competicao");
            PlayerProfile profile;
            TuningManager workshop = Workshop(build, 1000000, out profile);
            float stockRpm = TuningRules.GetSafeRpm(build);
            float stockLiters = Spec(build).displacementL;

            // Só o virabrequim: o pistão sobe metade do curso a mais e bate no cabeçote.
            PartData crank = Order(PartSlot.Virabrequim, false, "stroke", 8f);
            EngineAssembly alone = workshop.SimulateSpecialOrder(crank);
            Assert.IsFalse(alone.Feasible);
            Assert.AreEqual("deck", alone.problems[0].code);
            Assert.AreEqual(-4f, alone.pistonClearanceMm, 0.01f);
            string reason;
            Assert.IsFalse(workshop.BuySpecialOrder(PartSlot.Virabrequim, false, crank.specialOrder.values, out reason));
            StringAssert.Contains("bate no cabeçote", reason);

            // Pistões com o pino 4 mm mais alto primeiro (ficam no buraco), depois o virabrequim fecha.
            Assert.IsTrue(workshop.BuySpecialOrder(PartSlot.Pistoes, false, SpecialOrders.Values(PartSlot.Pistoes, "pin", -4f), out reason), reason);
            Assert.IsTrue(workshop.BuySpecialOrder(PartSlot.Virabrequim, false, crank.specialOrder.values, out reason), reason);
            EngineAssembly assembly = EngineAssembly.Of(build);
            Assert.IsTrue(assembly.Feasible);
            Assert.AreEqual(0f, assembly.pistonClearanceMm, 0.01f);
            Assert.AreEqual(86.4f + 8f, assembly.strokeMm, 0.01f);
            Assert.Greater(Spec(build).displacementL, stockLiters * 1.08f);
            Assert.Less(TuningRules.GetSafeRpm(build), stockRpm + 200f, "Pistão mais leve não paga o curso maior");
            Assert.Less(EngineAssembly.Of(build).rodRevFactor, 1f);
        }

        [Test]
        public void TheRodCannotBeInfinitelyLong_NorTooShort()
        {
            CarBuild build = TestGarage.Build(Car);
            PlayerProfile profile;
            TuningManager workshop = Workshop(build, 1000000, out profile);

            // Biela mais longa: o pistão sai do bloco.
            EngineAssembly longRod = workshop.SimulateSpecialOrder(Order(PartSlot.Bielas, false, "len", 6f));
            Assert.IsFalse(longRod.Feasible);
            Assert.AreEqual("deck", longRod.problems[0].code);

            // Com o bloco de deck alto ela cabe.
            string reason;
            Assert.IsTrue(workshop.BuySpecialOrder(PartSlot.Bloco, false, SpecialOrders.Values(PartSlot.Bloco, "deck", 6f), out reason), reason);
            Assert.IsTrue(workshop.SimulateSpecialOrder(Order(PartSlot.Bielas, false, "len", 6f)).Feasible);

            // Biela curta com curso longo: a saia do pistão bate no contrapeso.
            CarBuild shortRods = TestGarage.Build(Car, "bloco_billet");
            shortRods.Install(Order(PartSlot.Virabrequim, false, "stroke", 16f));
            shortRods.Install(Order(PartSlot.Bielas, false, "len", -20f));
            EngineAssembly a = EngineAssembly.Of(shortRods);
            Assert.Less(a.rodRatio, EngineAssembly.MinRodRatio);
            Assert.IsTrue(a.problems.Any(p => p.code == "rs"));
        }

        [Test]
        public void Oversize_IsLimitedByTheBlock()
        {
            CarBuild build = TestGarage.Build(Car);
            PartData pistons = Order(PartSlot.Pistoes, false, "bore", 2f);
            EngineAssembly original = EngineAssembly.With(build, pistons);
            Assert.IsTrue(original.problems.Any(p => p.code == "camisa"), "Bloco original: até +1 mm");

            build.Install(Db.GetPart("bloco_encamisado"));
            EngineAssembly sleeved = EngineAssembly.With(build, pistons);
            Assert.IsTrue(sleeved.Feasible);
            Assert.AreEqual(83f, sleeved.boreMm, 0.01f);
            Assert.Greater(sleeved.DisplacementMult, 1.04f);
        }

        [Test]
        public void BigValves_NeedABigBore_AndHighLift_NeedsSprings()
        {
            CarBuild build = TestGarage.Build(Car);
            Assert.IsFalse(EngineAssembly.With(build, Order(PartSlot.Cabecote, true, "valve", 4f)).Feasible, "41,6 mm num cilindro de 81");
            Assert.IsTrue(EngineAssembly.With(build, Order(PartSlot.Cabecote, true, "valve", 2.5f)).Feasible);

            PartData cam = Order(PartSlot.Comando, false, "lift", 13f);
            EngineAssembly a = EngineAssembly.With(build, cam);
            Assert.IsTrue(a.problems.Any(p => p.code == "molas"), "Molas originais: 12 mm");
            build.Install(Db.GetPart("molas_reforcadas"));
            Assert.IsTrue(EngineAssembly.With(build, cam).Feasible);
        }

        [Test]
        public void Workshop_BuysAtFortyPercent_InstallsRightAway_AndListsItLast()
        {
            CarBuild build = TestGarage.Build(Car, "molas_titanio");
            PlayerProfile profile;
            TuningManager workshop = Workshop(build, 50000, out profile);
            Assert.IsTrue(workshop.AllowsSpecialOrder(PartSlot.Comando));
            Assert.IsFalse(workshop.AllowsSpecialOrder(PartSlot.Cambio));

            int price = workshop.GetSpecialOrderPrice(PartSlot.Comando, false);
            Assert.AreEqual(Db.GetPart("comando_310_roletado").GetPrice(build.car) * 1.4f, price, 10f);

            string reason;
            float[] values = SpecialOrders.Values(PartSlot.Comando, "dur", 300f, "lift", 13f);
            Assert.IsTrue(workshop.BuySpecialOrder(PartSlot.Comando, false, values, out reason), reason);
            PartData custom = build.GetPart(PartSlot.Comando);
            Assert.IsTrue(custom.IsSpecialOrder);
            Assert.AreEqual(50000 - price, profile.money);

            // A vitrine mostra a sob medida no fim da lista, como montada.
            List<PartOffer> offers = workshop.GetOffers(PartSlot.Comando);
            Assert.AreSame(custom, offers[offers.Count - 1].part);
            Assert.IsTrue(offers[offers.Count - 1].installed);

            // Trocando, a sob medida fica guardada e continua na vitrine (montar de novo é de graça).
            Assert.IsTrue(workshop.BuyOrInstall(Db.GetPart("comando_original"), out reason), reason);
            PartOffer stored = workshop.GetOffers(PartSlot.Comando).Find(o => o.part == custom);
            Assert.IsNotNull(stored);
            Assert.IsTrue(stored.stored);
            Assert.AreEqual(0, stored.price);
        }

        [Test]
        public void Workshop_BlocksACatalogPartThatDoesNotFit_ButUndoingAKitAlwaysHasAnOrder()
        {
            CarBuild build = TestGarage.Build(Car, "molas_reforcadas");
            PlayerProfile profile;
            TuningManager workshop = Workshop(build, 1000000, out profile);
            string reason;
            Assert.IsTrue(workshop.BuySpecialOrder(PartSlot.Comando, false, SpecialOrders.Values(PartSlot.Comando, "lift", 13f), out reason), reason);

            // Molas originais não aguentam o levante do comando montado.
            PartOffer springs = workshop.GetOffers(PartSlot.Molas).Find(o => o.part.id == "molas_originais");
            Assert.IsFalse(springs.canInstall);
            StringAssert.Contains("espiras", springs.blockedReason);

            // Tirando o comando primeiro, as molas voltam.
            Assert.IsTrue(workshop.BuyOrInstall(Db.GetPart("comando_original"), out reason), reason);
            Assert.IsTrue(workshop.BuyOrInstall(Db.GetPart("molas_originais"), out reason), reason);
        }

        // =================================================================== save

        [Test]
        public void Save_KeepsTheMeasures_AndOldOrdersStillLoad()
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            CarBuild build = TestGarage.Build(Car, "bloco_competicao", "virabrequim_forjado~so:6:0", "comando_296~so:-4:0");
            build.Install(Order(PartSlot.Bielas, true, "len", -3f));
            profile.garage.Add(build);
            profile.activeCarInstanceId = build.instanceId;
            profile.Store(build.instanceId, Db.GetPart("pistoes_forjados~so:-1:0.5"), 0.8f);
            profile.Store(build.instanceId, Order(PartSlot.Pistoes, false, "cr", -1f, "pin", -3f), 0.9f);

            string json = JsonUtility.ToJson(SaveMapper.ToSaved(profile));
            PlayerProfile loaded = SaveMapper.ToProfile(JsonUtility.FromJson<SavedCareer>(json), Db);
            CarBuild car = loaded.ActiveCar;

            Assert.AreSame(Db.GetPart("virabrequim_forjado~so:6:0"), car.GetPart(PartSlot.Virabrequim));
            Assert.AreSame(Db.GetPart("comando_296~so:-4:0"), car.GetPart(PartSlot.Comando));
            Assert.AreSame(Db.GetPart("bielas_billet~so:len=-3"), car.GetPart(PartSlot.Bielas));
            Assert.AreEqual(Spec(build).displacementL, Spec(car).displacementL, 1e-5f);
            Assert.IsNotNull(loaded.FindStored(car.instanceId, Db.GetPart("pistoes_forjados~so:-1:0.5")));
            Assert.IsNotNull(loaded.FindStored(car.instanceId, Db.GetPart("pistoes_forjados_pro~so:cr=-1;bore=0;pin=-3")));
        }

        [Test]
        public void OldOrders_KeepTheirNumbers_AndTheOldStrokerIsAKit()
        {
            PartData cam = Db.GetPart("comando_272~so:6:0");
            Assert.IsTrue(cam.specialOrder.legacy);
            Assert.AreEqual(278f, cam.camDurationDeg);
            Assert.AreSame(Db.GetPart("comando_272"), cam.BasePart);

            CarBuild stroker = TestGarage.Build(Car, "virabrequim_forjado~so:6:0");
            EngineAssembly a = EngineAssembly.Of(stroker);
            Assert.AreEqual(0f, a.pistonClearanceMm, 0.01f, "O kit antigo vinha com pistões compensados");
            Assert.IsTrue(a.Feasible);
            Assert.Greater(Spec(stroker).displacementL, Spec(TestGarage.Build(Car)).displacementL * 1.05f);
        }

        // ================================================================ rivais

        private static int CountSpecialOrders(CarBuild build)
        {
            int count = 0;
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                PartData part = build.GetPart((PartSlot)i);
                if (part != null && part.IsSpecialOrder) count++;
            }

            return count;
        }

        private static CarBuild ShelfRival(string carId, CarPrep prep, EventClass eventClass)
        {
            CarBuild build = CarBuild.CreateStock(Db.GetCar(carId), Db);
            BuildPresets.Apply(Db, build, prep, eventClass);
            // Turbina de 60 mm para cima não tem válvula interna: a mesma wastegate do rival (TestGarage.Preset).
            if (CarPhysicsCalculator.WastegateCreepBar(build) > 0f) build.Install(Db.GetPart("wastegate_60"));
            BuildPresets.TuneLaunch(build, TestGarage.Velopark);
            if (BuildPresets.TuneTiming(build, TestGarage.Velopark)) BuildPresets.TuneLaunch(build, TestGarage.Velopark);
            return build;
        }

        [Test]
        public void Rivals_OrderSpecialParts_ThatFit_AndGetFaster_WithoutMuchMoreRisk()
        {
            // O Golzera turbo forte de radial já patina com o que tem (força a mais vira fumaça e nenhuma
            // encomenda compensa): no turbo forte, um carro que ainda aproveita força.
            foreach (CarPrep prep in new[] { CarPrep.AspiradoForte, CarPrep.TurboForte, CarPrep.Bolido })
            {
                EventClass eventClass = prep == CarPrep.Bolido ? EventClass.TurboA
                    : prep == CarPrep.TurboForte ? EventClass.TurboB : EventClass.Aspirado;
                string carId = prep == CarPrep.TurboForte ? "temprao_turbo" : Car;
                CarBuild shelf = ShelfRival(carId, prep, eventClass);
                CarBuild rival = TestGarage.Preset(Db.GetCar(carId), prep, eventClass, TestGarage.Velopark);
                Assert.Greater(CountSpecialOrders(rival), 0, prep.ToString());
                Assert.IsTrue(EngineAssembly.Of(rival).Feasible, prep.ToString());
                for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                {
                    PartData part = rival.GetPart((PartSlot)i);
                    if (part != null && part.IsSpecialOrder) Assert.IsFalse(part.isBillet, "Rival encomenda forjado");
                }

                PerformanceSummary a = CarPhysicsCalculator.Evaluate(shelf, TestGarage.Velopark, RaceDistance.M201);
                PerformanceSummary b = CarPhysicsCalculator.Evaluate(rival, TestGarage.Velopark, RaceDistance.M201);
                Assert.Less(b.predictedRun.elapsedTime, a.predictedRun.elapsedTime, prep.ToString());
                Assert.LessOrEqual(b.breakdown.totalRisk, a.breakdown.totalRisk + 2f * BuildPresets.SpecialOrderMaxAddedRisk, prep.ToString());
            }
        }

        [Test]
        public void Rivals_PickTheSameMeasures_EveryTime()
        {
            CarBuild a = BuildPresets.Create(Db, Db.GetCar(Car), CarPrep.Bolido, EventClass.TurboA, TestGarage.Velopark);
            CarBuild b = BuildPresets.Create(Db, Db.GetCar(Car), CarPrep.Bolido, EventClass.TurboA, TestGarage.Velopark);
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                Assert.AreSame(a.GetPart((PartSlot)i), b.GetPart((PartSlot)i), ((PartSlot)i).ToString());
        }

        [Test]
        public void WithoutATrack_AndInThePlayersShortcut_NothingIsOrdered()
        {
            Assert.AreEqual(0, CountSpecialOrders(BuildPresets.Create(Db, Db.GetCar(Car), CarPrep.Bolido, EventClass.TurboA)));
            Assert.AreEqual(0, CountSpecialOrders(ShelfRival(Car, CarPrep.Bolido, EventClass.TurboA)));
            Assert.AreEqual(0, CountSpecialOrders(BuildPresets.Create(Db, Db.GetCar(Car), CarPrep.Original, EventClass.Livre,
                TestGarage.Velopark)));
        }

        [Test]
        public void Summary_DescribesTheMeasuresInThisEngine()
        {
            CarData car = Db.GetCar(Car);
            Assert.AreEqual("Curso 92,4 mm (+6) · billet", SpecialOrders.Summary(Order(PartSlot.Virabrequim, true, "stroke", 6f), car));
            Assert.AreEqual("Duração 296° · levante 11,5 mm",
                SpecialOrders.Summary(Order(PartSlot.Comando, false, "dur", 296f, "lift", 11.5f), car));
            StringAssert.Contains("10,0:1 (+1,0)", SpecialOrders.Summary(Order(PartSlot.Pistoes, false, "cr", 1f), car));
            StringAssert.Contains("Virabrequim Billet sob medida", Order(PartSlot.Virabrequim, true, "stroke", 6f).DisplayNameFor(car));
        }
    }
}
