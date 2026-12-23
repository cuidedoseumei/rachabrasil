using System;
using System.Collections.Generic;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Tuning;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// A oficina da opção C: dez grupos, o selo de estágio de cada peça, a linha "Precisa de", as notas de
    /// capacidade da loja e os kits de estágio (o que o carro tem, o que falta e a compra de tudo de uma vez).
    /// </summary>
    [TestFixture]
    public class WorkshopStageTests
    {
        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        private static PlayerProfile ProfileWith(string carId, int money)
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            CarBuild build = CarBuild.CreateStock(Db.GetCar(carId), Db);
            profile.garage.Add(build);
            profile.activeCarInstanceId = build.instanceId;
            profile.money = money;
            return profile;
        }

        private static TuningManager Workshop(PlayerProfile profile)
        {
            return new TuningManager(Db, profile.ActiveCar, profile, TestGarage.Velopark, RaceDistance.M201);
        }

        // ------------------------------------------------------------------ grupos

        [Test]
        public void TheWorkshop_HasTenGroups_AndEveryComponentInExactlyOne()
        {
            Assert.AreEqual(10, GameEnumExtensions.PartGroupCount);
            Assert.AreEqual(GameEnumExtensions.PartGroupCount, Enum.GetValues(typeof(PartGroup)).Length);
            var seen = new HashSet<PartSlot>();
            for (int g = 0; g < GameEnumExtensions.PartGroupCount; g++)
            {
                var group = (PartGroup)g;
                PartSlot[] slots = group.Slots();
                Assert.Greater(slots.Length, 0, group.ToString());
                Assert.IsFalse(string.IsNullOrEmpty(group.ToLabel()));
                Assert.IsFalse(string.IsNullOrEmpty(group.ShortLabel()));
                foreach (PartSlot slot in slots)
                {
                    Assert.IsTrue(seen.Add(slot), slot + " aparece em dois grupos");
                    Assert.AreEqual(group, slot.Group(), slot.ToString());
                }
            }

            foreach (PartSlot slot in (PartSlot[])Enum.GetValues(typeof(PartSlot)))
                Assert.AreEqual(!slot.IsHiddenInWorkshop(), seen.Contains(slot), slot.ToString());
        }

        [Test]
        public void TheGroups_FollowTheNewLayout()
        {
            CollectionAssert.AreEqual(new[] { PartSlot.Pistoes, PartSlot.Bielas, PartSlot.Virabrequim, PartSlot.Bloco, PartSlot.Junta },
                PartGroup.Motor.Slots());
            CollectionAssert.AreEqual(new[] { PartSlot.Cabecote, PartSlot.Comando, PartSlot.Molas }, PartGroup.Cabecote.Slots());
            CollectionAssert.AreEqual(new[] { PartSlot.Carter, PartSlot.Polias, PartSlot.Volante }, PartGroup.Lubrificacao.Slots());
            CollectionAssert.AreEqual(new[] { PartSlot.Modulo, PartSlot.Bicos, PartSlot.Bomba, PartSlot.Ignicao },
                PartGroup.Alimentacao.Slots());
            CollectionAssert.AreEqual(new[] { PartSlot.Nitro, PartSlot.AguaMetanol }, PartGroup.Nitro.Slots());
            CollectionAssert.AreEqual(new[] { PartSlot.Alivio, PartSlot.Lastro, PartSlot.Gaiola, PartSlot.Paraquedas },
                PartGroup.Carroceria.Slots());
            Assert.AreEqual(PartGroup.Lubrificacao, PartSlot.BombaOleo.Group());
        }

        [Test]
        public void AnUnknownComponent_FallsInAGroup_WithoutBreaking()
        {
            // O coletor de escape (39) vem de outra frente: tem de cair em "Admissão e escape".
            Assert.AreEqual(PartGroup.AdmissaoEscape, ((PartSlot)39).Group());
            Assert.AreEqual(PartGroup.Carroceria, ((PartSlot)77).Group());
            foreach (PartSlot slot in PartGroup.AdmissaoEscape.Slots())
                Assert.IsTrue(Enum.IsDefined(typeof(PartSlot), slot), "componente que o enum não tem: " + (int)slot);
        }

        // ------------------------------------------------------------------ estágio

        [Test]
        public void EveryShopPart_HasAStage_AndFactoryPartsHaveNone()
        {
            foreach (PartData part in Db.parts)
            {
                if (part.basePriceBRL <= 0) Assert.AreEqual(PartStage.Original, part.Stage, part.id);
                else Assert.AreNotEqual(PartStage.Original, part.Stage, part.id);
            }
        }

        [Test]
        public void TheStageTable_OnlyNamesPartsTheCatalogKnows()
        {
            foreach (string id in PartStages.TableIds)
                Assert.IsTrue(Db.GetPart(id) != null || StarterCatalog.LegacyParts.ContainsKey(id),
                    "a tabela de estágios cita uma peça que não existe: " + id);
        }

        [Test]
        public void EveryPartOnSale_HasItsStageInTheTable()
        {
            // A regra de reserva (pelo tier) é só para não quebrar: peça nova à venda entra na tabela.
            for (int s = 0; s < GameEnumExtensions.PartSlotCount; s++)
                foreach (PartData part in Db.GetParts((PartSlot)s))
                    if (part.basePriceBRL > 0 && part.tier > 0)
                        Assert.IsTrue(PartStages.InTable(part), "peça à venda sem selo na tabela de estágios: " + part.id);
        }

        [Test]
        public void TheStage_NeverGoesDown_AsTheTierGoesUp()
        {
            // Só as peças da tabela: as que entram depois usam a regra de reserva até entrarem nela.
            for (int s = 0; s < GameEnumExtensions.PartSlotCount; s++)
            {
                List<PartData> parts = Db.GetParts((PartSlot)s);
                foreach (PartData a in parts)
                foreach (PartData b in parts)
                {
                    if (!PartStages.InTable(a) || !PartStages.InTable(b) || a.tier >= b.tier) continue;
                    // Carburador e admissão de injeção são escadas separadas no mesmo componente.
                    if (InductionRules.IsCarburetorUpgrade(a) && InductionRules.IsInjectionIntake(b)) continue;
                    Assert.LessOrEqual((int)a.Stage, (int)b.Stage, a.id + " (nível " + a.tier + ") × " + b.id + " (nível " + b.tier + ")");
                }
            }
        }

        [Test]
        public void APartOutsideTheTable_GetsTheStageByTier()
        {
            PartData copy = Db.GetPart("comando_296").CreateCopy();
            copy.id = "peca_que_ninguem_conhece";
            copy.isBillet = false;
            copy.tier = 2;
            Assert.AreEqual(PartStage.Forte, copy.Stage);
            copy.tier = 9;
            Assert.AreEqual(PartStage.Pro, copy.Stage);
            copy.isBillet = true;
            copy.tier = 1;
            Assert.AreEqual(PartStage.Pro, copy.Stage, "billet é sempre Pro");
            copy.stage = PartStage.Rua;
            Assert.AreEqual(PartStage.Rua, copy.Stage, "o campo preenchido vale mais que a tabela");
        }

        [Test]
        public void SizedTiresAndSpecialOrders_KeepTheStageOfTheirBase()
        {
            PartData slick = Db.GetPart("pneu_slick");
            CarData car = Db.GetCar("opalao_4100");
            List<float> widths = TireSizes.WidthsFor(car, slick);
            PartData sized = Db.GetTireSize(slick, widths[widths.Count - 1]);
            if (sized != null && sized != slick) Assert.AreEqual(slick.Stage, sized.Stage);

            PartData order = Db.GetSpecialOrder(PartSlot.Bielas, false, SpecialOrders.Defaults(PartSlot.Bielas));
            Assert.IsNotNull(order);
            Assert.AreEqual(order.BasePart.Stage, order.Stage);
        }

        // ------------------------------------------------------------------ "Precisa de"

        /// <summary>A linha "Precisa de" da peça, em minúsculas (null vira "").</summary>
        private static string Needs(string id)
        {
            return (PartStages.Needs(Db.GetPart(id)) ?? "").ToLowerInvariant();
        }

        [Test]
        public void ThePartsThatOnlyWorkTogether_SayWhatTheyNeed()
        {
            StringAssert.Contains("controle de pressão", Needs("turbina_media"));
            StringAssert.Contains("molas", Needs("comando_284"));
            Assert.IsNull(PartStages.Needs(Db.GetPart("comando_272")), "comando manso não pede molas");
            StringAssert.Contains("conversor", Needs("cambio_turbo_hidra"));
            StringAssert.Contains("bicos", Needs("nitro_seco_75"));
            StringAssert.Contains("quatro do topo", Needs("bielas_billet"));
            StringAssert.Contains("calibragem", Needs("pneu_slick"));
            Assert.IsNull(PartStages.Needs(Db.GetPart("pistoes_originais")));
        }

        // ------------------------------------------------------------------ notas da loja

        [Test]
        public void TheShop_ShowsWhatTheDrivelineHolds_AndTheFuelMargin()
        {
            PlayerProfile profile = ProfileWith("astrinha_gsi", 100000);
            TuningManager workshop = Workshop(profile);
            CarData car = profile.ActiveCar.car;

            PartData gearbox = Db.GetPart("cambio_forjado");
            ShopNote note = workshop.GetShopNote(gearbox);
            Assert.IsNotNull(note);
            StringAssert.StartsWith("aguenta ", note.text);
            StringAssert.Contains(UnityEngine.Mathf.RoundToInt(car.gearbox.torqueCapacityKgfm * gearbox.gearboxCapacityMult) + " kgfm",
                note.text);
            Assert.IsFalse(note.shortfall, "o câmbio forjado aguenta o motor original");

            StringAssert.StartsWith("aguenta", workshop.GetShopNote(Db.GetPart("embreagem_ceramica")).text);
            StringAssert.StartsWith("aguenta até", workshop.GetShopNote(Db.GetPart("embreagem_multidisco")).text);
            StringAssert.StartsWith("aguenta", workshop.GetShopNote(Db.GetPart("diferencial_reforcado")).text);
            Assert.IsNull(workshop.GetShopNote(Db.GetPart("cardan_reforcado")), "tração dianteira não tem cardã");

            ShopNote injectors = workshop.GetShopNote(Db.GetPart("bicos_80"));
            Assert.IsNotNull(injectors);
            StringAssert.StartsWith("sobra ", injectors.text, "bicos de 80 lb sobram num aspirado de fábrica");
            ShopNote pump = workshop.GetShopNote(Db.GetPart("bomba_alta"));
            StringAssert.StartsWith("sobra ", pump.text);
            Assert.IsNull(workshop.GetShopNote(Db.GetPart("comando_272")));
        }

        [Test]
        public void TheShop_SaysFromWhichPowerEachTurbinePaysOff()
        {
            PlayerProfile profile = ProfileWith("astrinha_gsi", 100000);
            TuningManager workshop = Workshop(profile);
            PartData smallest = Db.GetPart("turbina_pequena");
            StringAssert.StartsWith("até ", workshop.GetShopNote(smallest).text, "a menor não tem 'a partir de'");

            PartData medium = Db.GetPart("turbina_media");
            Assert.Greater(workshop.TurboStartsAtCv(medium), 0f);
            Assert.Less(workshop.TurboStartsAtCv(medium), medium.turboFlowCapacityCv);
            StringAssert.StartsWith("a partir de ", workshop.GetShopNote(medium).text);
            Assert.Greater(workshop.TurboStartsAtCv(Db.GetPart("turbina_096_roletada")), workshop.TurboStartsAtCv(medium));
        }

        [Test]
        public void TheShopNote_TurnsIntoAShortfall_WhenTheInjectorsAreTooSmall()
        {
            PlayerProfile profile = ProfileWith("astrinha_gsi", 100000);
            CarBuild build = profile.ActiveCar;
            BuildPresets.Apply(Db, build, CarPrep.TurboForte);
            TuningManager workshop = Workshop(profile);
            ShopNote note = workshop.GetShopNote(Db.GetPart("bicos_originais"));
            Assert.IsNotNull(note);
            StringAssert.StartsWith("falta ", note.text);
            Assert.IsTrue(note.shortfall);
        }

        // ------------------------------------------------------------------ kits

        [Test]
        public void EveryKitPart_IsInTheCatalog_AndTheKitsCoverAllStages()
        {
            var stages = new HashSet<PartStage>();
            foreach (StageKit kit in StageKits.All)
            {
                stages.Add(kit.stage);
                Assert.IsNotNull(StageKits.Get(kit.id));
                var slots = new HashSet<PartSlot>();
                foreach (KitItem item in kit.items)
                {
                    PartSlot? slot = null;
                    foreach (string id in item.partIds)
                    {
                        List<PartData> found = Db.GetPartOrLegacy(id);
                        Assert.Greater(found.Count, 0, kit.id + ": " + id);
                        if (slot == null) slot = found[0].slot;
                        Assert.AreEqual(slot, found[0].slot, kit.id + ": as alternativas são do mesmo componente");
                    }

                    Assert.IsTrue(slots.Add(slot.Value), kit.id + ": dois itens no mesmo componente (" + slot + ")");
                }
            }

            foreach (PartStage stage in PartStages.Shop) Assert.IsTrue(stages.Contains(stage), "falta kit " + stage);
        }

        [Test]
        public void TheKit_ShowsWhatTheCarHas_WhatIsMissing_AndWhatItCosts()
        {
            PlayerProfile profile = ProfileWith("astrinha_gsi", 100000);
            TuningManager workshop = Workshop(profile);
            StageKit kit = StageKits.Get("turbo_rua");

            KitStatus before = workshop.GetKitStatus(kit);
            Assert.AreEqual(0, before.haveCount, "o carro de fábrica não tem nada do turbo de rua");
            Assert.AreEqual(before.applicableCount, before.missingCount);
            int sum = 0;
            foreach (KitItemStatus item in before.items) sum += item.price;
            Assert.AreEqual(sum, before.missingPrice);
            Assert.Greater(before.missingPrice, 0);
            Assert.IsTrue(before.canBuyAll, before.buyAllBlockedReason);

            // Uma peça melhor que a do kit já conta.
            string reason;
            Assert.IsTrue(workshop.BuyOrInstall(Db.GetPart("pistoes_forjados_competicao"), out reason), reason);
            KitStatus after = workshop.GetKitStatus(kit);
            Assert.AreEqual(1, after.haveCount);
            KitItemStatus pistons = after.items.Find(i => i.slot == PartSlot.Pistoes);
            Assert.AreEqual(KitItemState.Better, pistons.state);
            Assert.AreEqual(before.missingPrice - pistons.part.GetPrice(profile.ActiveCar.car), after.missingPrice);
        }

        [Test]
        public void BuyingTheWholeKit_InstallsEverything_AndChargesTheMissingPrice()
        {
            PlayerProfile profile = ProfileWith("astrinha_gsi", 200000);
            TuningManager workshop = Workshop(profile);
            StageKit kit = StageKits.Get("turbo_rua");
            KitStatus before = workshop.GetKitStatus(kit);

            string reason;
            Assert.IsTrue(workshop.BuyKit(kit, out reason), reason);
            Assert.AreEqual(200000 - before.missingPrice, profile.money);
            KitStatus after = workshop.GetKitStatus(kit);
            Assert.IsTrue(after.Complete);
            Assert.AreEqual(after.applicableCount, after.haveCount);
            Assert.IsTrue(profile.ActiveCar.HasTurbo);
            Assert.IsFalse(workshop.BuyKit(kit, out reason), "kit completo não compra de novo");
        }

        [Test]
        public void WithoutEnoughMoney_TheKitBuysNothing()
        {
            PlayerProfile profile = ProfileWith("astrinha_gsi", 3000);
            TuningManager workshop = Workshop(profile);
            StageKit kit = StageKits.Get("turbo_rua");
            KitStatus status = workshop.GetKitStatus(kit);
            Assert.IsFalse(status.canBuyAll);
            StringAssert.StartsWith("Faltam", status.buyAllBlockedReason);

            string reason;
            Assert.IsFalse(workshop.BuyKit(kit, out reason));
            Assert.AreEqual(3000, profile.money);
            Assert.IsFalse(profile.ActiveCar.HasTurbo);
        }

        [Test]
        public void TheKit_LeavesOutWhatDoesNotFitTheCar_AndCountsTheFactoryTurbo()
        {
            PlayerProfile front = ProfileWith("astrinha_gsi", 0);
            KitStatus pista = Workshop(front).GetKitStatus(StageKits.Get("turbo_pista"));
            KitItemStatus cardan = pista.items.Find(i => i.slot == PartSlot.Cardan);
            Assert.AreEqual(KitItemState.NotForThisCar, cardan.state, "tração dianteira não tem cardã");
            Assert.AreEqual(pista.items.Count - 1, pista.applicableCount);

            PlayerProfile turbo = ProfileWith("lancerao_evo", 0);
            KitStatus street = Workshop(turbo).GetKitStatus(StageKits.Get("turbo_rua"));
            Assert.AreEqual(KitItemState.Better, street.items.Find(i => i.slot == PartSlot.Turbina).state,
                "a turbina de fábrica já vale no turbo de rua");
        }

        [Test]
        public void InTheSandbox_TheKitIsFree()
        {
            CarBuild build = CarBuild.CreateStock(Db.GetCar("opalao_4100"), Db);
            var workshop = new TuningManager(Db, build, null, TestGarage.Velopark, RaceDistance.M201);
            StageKit kit = StageKits.Get("aspirado_forte");
            KitStatus status = workshop.GetKitStatus(kit);
            Assert.AreEqual(0, status.missingPrice);
            string reason;
            Assert.IsTrue(workshop.BuyKit(kit, out reason), reason);
            Assert.IsTrue(workshop.GetKitStatus(kit).Complete);
        }
    }
}
