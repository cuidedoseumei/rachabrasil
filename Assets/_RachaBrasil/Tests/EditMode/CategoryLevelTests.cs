using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// As categorias por nível (opção C): a Turbo Radial dividida em Turbo C e Turbo B, a Turbo Slick virando
    /// Turbo A. A regra de cada nível, a classificação na mais restrita e a carreira com os três níveis.
    /// </summary>
    [TestFixture]
    public class CategoryLevelTests
    {
        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        /// <summary>Golzera turbo de entrada: semi-slick de 205 mm, câmbio forjado (em H), turbina .50 de bucha.</summary>
        private static CarBuild TurboCGolzera(params string[] extra)
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.2f, true, "pneu_radial_largo~w:205");
            foreach (string id in extra) TestGarage.InstallAll(build, id);
            return build;
        }

        private static PartData CustomTurbo(int count, int shaft)
        {
            return Db.GetSpecialOrder(PartSlot.Turbina, false,
                SpecialOrders.Values(PartSlot.Turbina, "count", count, "wheel", 54f, "ar", 0.70f, "shaft", shaft));
        }

        [Test]
        public void Numbers_KeepTheOldCategories_AndAddTurboC()
        {
            // Os números gravados (fantasmas, recordes) continuam abrindo: Radial = Turbo B, Slick = Turbo A.
            Assert.AreEqual(2, (int)RaceCategory.DTB);
            Assert.AreEqual(3, (int)RaceCategory.TTB);
            Assert.AreEqual(4, (int)RaceCategory.DTA);
            Assert.AreEqual(5, (int)RaceCategory.TTA);
            Assert.AreEqual(6, (int)RaceCategory.Livre);
            Assert.AreEqual(7, (int)RaceCategory.DTC);
            Assert.AreEqual(8, (int)RaceCategory.TTC);
            Assert.AreEqual(8, CategoryRules.Official.Length);
            foreach (RaceCategory category in CategoryRules.Official)
                StringAssert.Contains("(" + category + ")", category.ToLabel());
        }

        [Test]
        public void TurboC_IsTheEntryLevel_StreetOrSemiSlick_HPattern_OneBushingTurbo()
        {
            CarBuild build = TurboCGolzera();
            Assert.AreEqual(205f, CategoryRules.TireWidthMm(build), 0.5f);
            Assert.AreEqual(RaceCategory.DTC, CategoryRules.Classify(build));
            string reason;
            Assert.IsTrue(CategoryRules.IsEligible(build, RaceCategory.DTC, out reason), reason);
            // Quem cabe na C pode correr acima dela.
            Assert.IsTrue(CategoryRules.IsEligible(build, RaceCategory.DTB, out reason), reason);
            Assert.IsTrue(CategoryRules.IsEligible(build, RaceCategory.DTA, out reason), reason);

            Assert.AreEqual(0.88f, CategoryRules.MinWeightFraction(RaceCategory.DTC), 1e-4f);
            Assert.AreEqual(0.88f, CategoryRules.MinWeightFraction(RaceCategory.TTC), 1e-4f);
            Assert.AreEqual(0.88f, CategoryRules.MinWeightFraction(RaceCategory.DTB), 1e-4f);
            Assert.AreEqual(0.80f, CategoryRules.MinWeightFraction(RaceCategory.DTA), 1e-4f);
            Assert.IsFalse(CategoryRules.AllowsNitro(RaceCategory.DTC));
            Assert.IsFalse(CategoryRules.AllowsBillet(RaceCategory.TTC));
            Assert.IsFalse(CategoryRules.IsFuelAllowed(RaceCategory.DTC, FuelType.Nitrometano));
        }

        [Test]
        public void TurboC_FactoryTurbo_Counts()
        {
            CarBuild uno = TestGarage.Build("uninho_turbo");
            Assert.IsTrue(uno.GetPart(PartSlot.Turbina).isFactoryMatchedTurbo);
            Assert.AreEqual(RaceCategory.DTC, CategoryRules.Classify(uno));
        }

        [Test]
        public void TurboC_Tires_NoDragRadial_UpTo215mm()
        {
            CarBuild drag = TurboCGolzera("pneu_drag_radial~w:205");
            string reason;
            Assert.AreEqual(RaceCategory.DTB, CategoryRules.Classify(drag));
            Assert.IsFalse(CategoryRules.IsEligible(drag, RaceCategory.DTC, out reason));
            StringAssert.Contains("Drag radial", reason);

            CarBuild at215 = TurboCGolzera("pneu_radial_largo~w:215");
            Assert.AreEqual(RaceCategory.DTC, CategoryRules.Classify(at215), "215 mm ainda vale");

            CarBuild wide = TurboCGolzera("pneu_radial_largo~w:225");
            Assert.AreEqual(RaceCategory.DTB, CategoryRules.Classify(wide));
            Assert.IsFalse(CategoryRules.IsEligible(wide, RaceCategory.DTC, out reason));
            StringAssert.Contains("215 mm", reason);

            CarBuild street = TurboCGolzera("pneu_rua");
            Assert.AreEqual(RaceCategory.DTC, CategoryRules.Classify(street));

            CarBuild slick = TurboCGolzera("pneu_slick~w:205");
            Assert.AreEqual(RaceCategory.DTA, CategoryRules.Classify(slick));
        }

        [Test]
        public void OnlyTheDragRadial_IsMarkedDragRadial_InAnyWidth()
        {
            foreach (PartData part in Db.GetParts(PartSlot.Pneus))
                Assert.AreEqual(part.id == "pneu_drag_radial", part.dragRadial, part.id);
            Assert.IsTrue(Db.GetPart("pneu_drag_radial~w:245").dragRadial);
            Assert.IsFalse(Db.GetPart("pneu_radial_largo~w:245").dragRadial);
        }

        [Test]
        public void TurboC_Gearbox_OnlyHPattern()
        {
            Assert.AreEqual(RaceCategory.DTC, CategoryRules.Classify(TurboCGolzera("cambio_dentes_retos")));

            CarBuild power = TurboCGolzera("cambio_powershift");
            string reason;
            Assert.AreEqual(RaceCategory.DTB, CategoryRules.Classify(power), "Engate rápido vai para a Turbo B");
            Assert.IsFalse(CategoryRules.IsEligible(power, RaceCategory.DTC, out reason));
            StringAssert.Contains("câmbio em H", reason);

            // Automático (só tração traseira): fora da C, dentro da B.
            CarBuild opala = TestGarage.Build("opalao_4100", "injecao_programavel", "turbina_media", "pneu_radial");
            Assert.AreEqual(RaceCategory.TTC, CategoryRules.Classify(opala));
            TestGarage.InstallAll(opala, "cambio_pauerglaide");
            Assert.IsTrue(opala.IsAutomatic);
            Assert.AreEqual(RaceCategory.TTB, CategoryRules.Classify(opala));
        }

        [Test]
        public void TurboB_NoSequential_AndOneTurbo()
        {
            foreach (string id in new[] { "cambio_sequencial", "cambio_pro_mod" })
            {
                CarBuild sequential = TurboCGolzera(id);
                string reason;
                Assert.IsTrue(CategoryRules.HasSequentialGearbox(sequential), id);
                Assert.AreEqual(RaceCategory.DTA, CategoryRules.Classify(sequential), id);
                Assert.IsFalse(CategoryRules.IsEligible(sequential, RaceCategory.DTB, out reason), id);
                StringAssert.Contains("sequencial", reason);
            }

            Assert.IsFalse(CategoryRules.IsSequentialGearbox(Db.GetPart("cambio_powershift")));
            Assert.IsFalse(CategoryRules.IsSequentialGearbox(Db.GetPart("cambio_pauerglaide")));

            CarBuild biturbo = TurboCGolzera();
            Assert.IsTrue(biturbo.Install(CustomTurbo(2, SpecialOrders.ShaftBucha)));
            Assert.AreEqual(2, CategoryRules.TurboCount(biturbo));
            Assert.AreEqual(RaceCategory.DTA, CategoryRules.Classify(biturbo), "Biturbo só na Turbo A");
        }

        [Test]
        public void TurboB_Tires_UpTo275mm()
        {
            Assert.AreEqual(275f, CategoryRules.MaxTireWidthMm(RaceCategory.TTB), 1e-4f);
            Assert.AreEqual(0f, CategoryRules.MaxTireWidthMm(RaceCategory.TTA), 1e-4f);

            CarBuild at275 = TestGarage.Build("mavericao_v8", "injecao_programavel", "turbina_media", "pneu_drag_radial~w:275");
            Assert.AreEqual(275f, CategoryRules.TireWidthMm(at275), 0.5f);
            Assert.AreEqual(RaceCategory.TTB, CategoryRules.Classify(at275), "275 mm ainda vale");

            CarBuild wide = TestGarage.Build("mavericao_v8", "injecao_programavel", "turbina_media", "pneu_drag_radial~w:285");
            string reason;
            Assert.AreEqual(RaceCategory.TTA, CategoryRules.Classify(wide), "Mais largo que 275 mm vai para a Turbo A");
            Assert.IsFalse(CategoryRules.IsEligible(wide, RaceCategory.TTB, out reason));
            StringAssert.Contains("275 mm", reason);
            Assert.IsTrue(CategoryRules.IsEligible(wide, RaceCategory.TTA, out reason), reason);

            // Pneu original de 285 mm: o Bêeme turbo de fábrica não tem Turbo B, nem a preparação da classe.
            CarBuild bmw = TestGarage.Build("beeme_m_tres");
            Assert.AreEqual(RaceCategory.TTA, CategoryRules.Classify(bmw));
            Assert.AreEqual(RaceCategory.TTA,
                CategoryRules.Classify(BuildPresets.Create(Db, Db.GetCar("beeme_m_tres"), CarPrep.TurboForte, EventClass.TurboB)));

            // A preparação da Turbo B põe o drag radial até 275 mm; os carros de caixa larga (Mavericão, Dodjão e
            // Landauzão) cabem na TTB com o pneu na medida do catálogo.
            foreach (string carId in new[] { "mavericao_v8", "dodjao_charger", "landauzao_v8" })
            {
                CarBuild bolido = BuildPresets.Create(Db, Db.GetCar(carId), CarPrep.Bolido, EventClass.TurboB);
                Assert.IsTrue(CategoryRules.HasDragRadial(bolido), carId);
                Assert.LessOrEqual(CategoryRules.TireWidthMm(bolido), CategoryRules.TurboBMaxTireWidthMm + 0.5f, carId);
                Assert.AreEqual(RaceCategory.TTB, CategoryRules.Classify(bolido), carId);

                CarBuild turbo = TestGarage.Build(carId, "injecao_programavel", "turbina_media", "pneu_radial_largo");
                Assert.LessOrEqual(CategoryRules.TireWidthMm(turbo), CategoryRules.TurboBMaxTireWidthMm + 0.5f, carId);
                Assert.AreEqual(RaceCategory.TTB, CategoryRules.Classify(turbo), carId + ": semi-slick largo do catálogo");
            }
        }

        [Test]
        public void TurboC_OnlyBushingTurbo_TheBallBearingGoesToTurboB()
        {
            CarBuild ball = TurboCGolzera("turbina_047_roletada");
            string reason;
            Assert.AreEqual(RaceCategory.DTB, CategoryRules.Classify(ball));
            Assert.IsFalse(CategoryRules.IsEligible(ball, RaceCategory.DTC, out reason));
            StringAssert.Contains("bucha", reason);

            CarBuild custom = TurboCGolzera();
            Assert.IsTrue(custom.Install(CustomTurbo(1, SpecialOrders.ShaftBucha)));
            Assert.AreEqual(RaceCategory.DTC, CategoryRules.Classify(custom), "Sob medida de bucha vale na C");
            Assert.IsTrue(custom.Install(CustomTurbo(1, SpecialOrders.ShaftRoletado)));
            Assert.AreEqual(RaceCategory.DTB, CategoryRules.Classify(custom));
            Assert.IsTrue(custom.Install(CustomTurbo(1, SpecialOrders.ShaftCeramico)));
            Assert.AreEqual(RaceCategory.DTB, CategoryRules.Classify(custom));
        }

        [Test]
        public void NitroBilletAndNitromethane_GoStraightToTurboA()
        {
            Assert.AreEqual(RaceCategory.DTA, CategoryRules.Classify(TurboCGolzera("nitro_seco_75")));
            Assert.AreEqual(RaceCategory.DTA, CategoryRules.Classify(TurboCGolzera("bielas_billet")));
            CarBuild nitromethane = TurboCGolzera();
            nitromethane.fuel = FuelType.Nitrometano;
            Assert.AreEqual(RaceCategory.DTA, CategoryRules.Classify(nitromethane));
        }

        [Test]
        public void EventClasses_MapToTheCategories_InCareerOrder()
        {
            Assert.Less((int)EventClass.Aspirado, (int)EventClass.TurboC);
            Assert.Less((int)EventClass.TurboC, (int)EventClass.TurboB);
            Assert.Less((int)EventClass.TurboB, (int)EventClass.TurboA);
            foreach (RaceCategory category in CategoryRules.Official)
            {
                EventClass eventClass = RivalMatcher.ClassFor(category);
                DrivetrainType drivetrain = CategoryRules.IsFrontWheelCategory(category) ? DrivetrainType.FWD : DrivetrainType.RWD;
                Assert.AreEqual(category, eventClass.CategoryFor(drivetrain), category.ToString());
            }

            Assert.AreEqual(EventClass.Livre, RivalMatcher.ClassFor(RaceCategory.Livre));
        }

        [Test]
        public void Career_TurboC_ComesBetweenTheAspiratedLevels_AndTurboB()
        {
            Assert.AreEqual(EventClass.Aspirado, CareerEvents.LevelClass(1));
            Assert.AreEqual(EventClass.Aspirado, CareerEvents.LevelClass(3));
            Assert.AreEqual(EventClass.TurboC, CareerEvents.LevelClass(4));
            Assert.AreEqual(EventClass.TurboB, CareerEvents.LevelClass(5));
            Assert.AreEqual(EventClass.TurboA, CareerEvents.LevelClass(6));
            foreach (CareerEvent careerEvent in CareerEvents.Create(Db))
                Assert.AreEqual(CareerEvents.LevelClass(careerEvent.level), careerEvent.levelClass, careerEvent.id);
        }

        [Test]
        public void Presets_FitTheClass_TurboCAndTurboB()
        {
            foreach (string carId in new[] { "chevettao_tubarao", "golzera_quadrado_ap", "opalao_4100" })
            {
                CarData car = Db.GetCar(carId);
                for (int p = 0; p <= (int)CarPrep.Bolido; p++)
                {
                    var prep = (CarPrep)p;
                    foreach (EventClass eventClass in new[] { EventClass.TurboC, EventClass.TurboB })
                    {
                        CarBuild build = BuildPresets.Create(Db, car, prep, eventClass);
                        RaceCategory expected = eventClass.CategoryFor(car.Drivetrain);
                        string label = carId + "/" + prep + "/" + eventClass;
                        Assert.AreEqual(expected, CategoryRules.Classify(build), label);
                        Assert.IsTrue(CategoryRules.IsEligible(build, expected, out string reason), label + ": " + reason);
                    }
                }
            }

            // A Turbo C troca só o que a regra proíbe: o bólido fica com pneu até 215 mm, câmbio em H e turbina de bucha.
            CarBuild bolido = BuildPresets.Create(Db, Db.GetCar("opalao_4100"), CarPrep.Bolido, EventClass.TurboC);
            Assert.LessOrEqual(CategoryRules.TireWidthMm(bolido), CategoryRules.TurboCMaxTireWidthMm);
            Assert.IsTrue(CategoryRules.HasHPatternGearbox(bolido));
            Assert.IsTrue(CategoryRules.HasBushingTurbo(bolido));
            Assert.AreEqual(FuelType.Metanol, bolido.fuel);
        }

        [Test]
        public void Presets_WithTrack_SpecialOrdersKeepTheCategory()
        {
            // Com pista o rival encomenda turbina sob medida: na Turbo C de bucha, na Turbo B uma só.
            foreach (EventClass eventClass in new[] { EventClass.TurboC, EventClass.TurboB })
            {
                CarData car = Db.GetCar("opalao_4100");
                foreach (CarPrep prep in new[] { CarPrep.TurboDeRua, CarPrep.Bolido })
                {
                    CarBuild build = BuildPresets.Create(Db, car, prep, eventClass, TestGarage.Velopark);
                    Assert.AreEqual(eventClass.CategoryFor(car.Drivetrain), CategoryRules.Classify(build), prep + "/" + eventClass);
                }
            }

            // Na Aspirado a preparação turbo vira aspirado forte, e o rival não encomenda turbina.
            CarBuild aspirated = BuildPresets.Create(Db, Db.GetCar("golzera_quadrado_ap"), CarPrep.TurboDeRua, EventClass.Aspirado,
                TestGarage.Velopark);
            Assert.IsFalse(aspirated.HasTurbo);
            Assert.AreEqual(RaceCategory.DA, CategoryRules.Classify(aspirated));
        }

        [Test]
        public void CareerRival_RacesInTheSameTurboCCategory()
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            CarBuild player = CarBuild.CreateStock(Db.GetCar("opalao_4100"), Db);
            BuildPresets.Apply(Db, player, CarPrep.TurboForte, EventClass.TurboC);
            profile.garage.Add(player);
            profile.activeCarInstanceId = player.instanceId;
            Assert.AreEqual(RaceCategory.TTC, CategoryRules.Classify(player));

            var career = new CareerManager(Db, profile);
            CareerEvent careerEvent = career.GetStage(4, 6);
            Assert.IsFalse(careerEvent.street);
            BuildPresets.TuneForTrack(player, Db.GetTrack(careerEvent.trackId), careerEvent.distance);
            Assert.AreEqual(RaceCategory.TTC, CareerManager.ResolveCategory(careerEvent, player));

            CareerRival rival = career.GetRival(careerEvent, player);
            Assert.IsNotNull(rival);
            Assert.AreEqual(RaceCategory.TTC, CategoryRules.Classify(rival.build), rival.car.id + " " + rival.prep);
        }
    }
}
