using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Network;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using RachaBrasil.Save;
using RachaBrasil.Tuning;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Testes da Etapa 3: oficina (TuningManager), carreira (CareerManager), save e multiplayer
    /// por fantasma. Como nos outros, cada teste é uma garantia de design.
    /// </summary>
    [TestFixture]
    public class CareerAndSaveTests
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

        /// <summary>Piloto de teste: burnout na zona, alinha, larga com a reação pedida e troca no ponto (acelerador e freio são automáticos).</summary>
        private static RaceResult Drive(DragRaceSession session, float reaction = 0.12f, bool launch = true)
        {
            for (int i = 0; i < 120 * 240 && !session.IsFinished; i++)
            {
                RaceLane lane = session.Player;
                var cmd = new PlayerCommand { twoStep = true };
                switch (lane.stage)
                {
                    case LaneStage.Burnout:
                        float target = (lane.spec.tireOptTempMin + lane.spec.tireOptTempMax) * 0.5f;
                        cmd.throttle = lane.tireTemp01 < target ? 1f : 0f;
                        cmd.advance = lane.tireTemp01 >= target;
                        break;
                    case LaneStage.PreStaged:
                        cmd.clutchHeld = true;
                        break;
                    case LaneStage.Staged:
                        bool release = launch && session.Tree.IsGreen && session.Tree.TimeSinceGreen >= reaction;
                        cmd.clutchHeld = !release;
                        cmd.throttle = 1f;
                        break;
                    case LaneStage.Running:
                        cmd.shiftUp = CarPhysicsCalculator.ShouldShiftUp(lane.spec, lane.state);
                        break;
                }

                session.Tick(cmd);
            }

            Assert.IsTrue(session.IsFinished, "A corrida não terminou (fase " + session.Phase + ")");
            return session.Result;
        }

        // ============================================================== oficina

        [Test]
        public void Workshop_BuyingAPart_ChargesThePrice_AndStoresTheOldOne()
        {
            PlayerProfile profile = ProfileWith("golzera_quadrado_ap", 10000);
            TuningManager workshop = Workshop(profile);
            PartData cam = Db.GetPart("comando_272");
            PartData stockCam = profile.ActiveCar.GetPart(PartSlot.Comando);
            int price = cam.GetPrice(profile.ActiveCar.car);

            string reason;
            Assert.IsTrue(workshop.BuyOrInstall(cam, out reason), reason);

            Assert.AreEqual(10000 - price, profile.money);
            Assert.AreSame(cam, profile.ActiveCar.GetPart(PartSlot.Comando));
            Assert.IsNotNull(profile.FindStored(profile.ActiveCar.instanceId, stockCam), "A peça original deveria ficar guardada");
        }

        [Test]
        public void Workshop_PuttingAStoredPartBack_IsFree_AndKeepsItsCondition()
        {
            PlayerProfile profile = ProfileWith("golzera_quadrado_ap", 20000);
            TuningManager workshop = Workshop(profile);
            CarBuild car = profile.ActiveCar;
            PartData radial = Db.GetPart("pneu_radial");
            PartData slick = Db.GetPart("pneu_slick");

            string reason;
            Assert.IsTrue(workshop.BuyOrInstall(radial, out reason), reason);
            car.SetCondition(PartSlot.Pneus, 0.6f);
            Assert.IsTrue(workshop.BuyOrInstall(slick, out reason), reason);
            int moneyBefore = profile.money;

            Assert.IsTrue(workshop.BuyOrInstall(radial, out reason), reason);

            Assert.AreEqual(moneyBefore, profile.money, "Remontar peça guardada não custa nada");
            Assert.AreEqual(0.6f, car.GetCondition(PartSlot.Pneus), 1e-4f, "A peça volta com o desgaste que tinha");
            Assert.IsNotNull(profile.FindStored(car.instanceId, slick), "O slick foi para o estoque");
        }

        [Test]
        public void Workshop_WithoutMoney_RefusesAndChangesNothing()
        {
            PlayerProfile profile = ProfileWith("golzera_quadrado_ap", 500);
            TuningManager workshop = Workshop(profile);
            PartData turbo = Db.GetPart("turbina_media");

            string reason;
            Assert.IsFalse(workshop.BuyOrInstall(turbo, out reason));

            StringAssert.Contains("Faltam", reason);
            Assert.AreEqual(500, profile.money);
            Assert.IsFalse(profile.ActiveCar.HasTurbo);
        }

        [Test]
        public void Workshop_FreeMode_CostsNothing()
        {
            CarBuild car = CarBuild.CreateStock(Db.GetCar("golzera_quadrado_ap"), Db);
            var workshop = new TuningManager(Db, car, null, TestGarage.Velopark, RaceDistance.M201);

            string reason;
            Assert.IsTrue(workshop.IsSandbox);
            Assert.IsTrue(workshop.BuyOrInstall(Db.GetPart("turbina_grande_roletada"), out reason), reason);
            foreach (PartOffer offer in workshop.GetOffers(PartSlot.Pistoes))
                Assert.AreEqual(0, offer.price, offer.part.displayName);
        }

        [Test]
        public void Workshop_Preview_ShowsTheGain_WithoutTouchingTheCar()
        {
            PlayerProfile profile = ProfileWith("golzera_quadrado_ap", 0);
            TuningManager workshop = Workshop(profile);
            PartData head = Db.GetPart("cabecote_valvulas_maiores");

            BuildComparison comparison = workshop.Preview(head);

            Assert.Greater(comparison.PowerDeltaCv, 5f, "Cabeçote trabalhado deveria dar potência");
            Assert.Less(comparison.TimeDeltaSec, 0f, "E baixar o tempo");
            Assert.AreNotSame(head, profile.ActiveCar.GetPart(PartSlot.Cabecote), "A prévia não monta a peça");
        }

        [Test]
        public void Workshop_Methanol_NeedsProgrammableInjection()
        {
            PlayerProfile profile = ProfileWith("golzera_quadrado_ap", 50000);
            // Carburado de fábrica: a injeção programável pede a conversão antes.
            profile.ActiveCar.Install(Db.GetPart(InductionRules.ConversionId));
            TuningManager workshop = Workshop(profile);

            string reason;
            Assert.IsFalse(workshop.SetFuel(FuelType.Metanol, out reason));
            StringAssert.Contains("injeção programável", reason);

            Assert.IsTrue(workshop.BuyOrInstall(Db.GetPart("modulo_ft300"), out reason), reason);
            Assert.IsTrue(workshop.SetFuel(FuelType.Metanol, out reason), reason);
            Assert.AreEqual(FuelType.Metanol, profile.ActiveCar.fuel);
        }

        [Test]
        public void Workshop_Repair_CostsMoney_EvenForFactoryParts()
        {
            PlayerProfile profile = ProfileWith("golzera_quadrado_ap", 20000);
            TuningManager workshop = Workshop(profile);
            CarBuild car = profile.ActiveCar;
            int cost = 0;
            foreach (PartSlot slot in PartGroup.Motor.Slots())
            {
                car.SetCondition(slot, 0f);
                cost += workshop.GetRepairCost(slot);
            }

            Assert.Greater(cost, 500, "Refazer o motor original não pode ser de graça");
            Assert.IsTrue(car.HasBrokenPart);

            string reason;
            foreach (PartSlot slot in PartGroup.Motor.Slots())
                Assert.IsTrue(workshop.Repair(slot, out reason), reason);
            Assert.AreEqual(20000 - cost, profile.money);
            Assert.IsFalse(car.HasBrokenPart);
        }

        [Test]
        public void Workshop_Tune_IsLimitedByTheParts()
        {
            PlayerProfile profile = ProfileWith("golzera_quadrado_ap", 100000);
            // Carburado de fábrica: a injeção programável pede a conversão antes.
            profile.ActiveCar.Install(Db.GetPart(InductionRules.ConversionId));
            TuningManager workshop = Workshop(profile);
            CarBuild car = profile.ActiveCar;

            workshop.SetTiming(8f);
            Assert.AreEqual(0f, car.tune.ignitionTimingDeg, "Sem injeção programável não se mexe no ponto");
            Assert.IsFalse(workshop.Limits.canEditBoost);

            string reason;
            workshop.BuyOrInstall(Db.GetPart("modulo_ft300"), out reason);
            workshop.BuyOrInstall(Db.GetPart("turbina_pequena"), out reason);
            workshop.SetTiming(8f);
            workshop.SetBoost(9f);

            Assert.AreEqual(8f, car.tune.ignitionTimingDeg, 1e-4f);
            Assert.AreEqual(workshop.Limits.boostMax, car.tune.boostBar, 1e-4f, "A pressão para no máximo da turbina");
            Assert.IsTrue(workshop.AutoTuneLaunch());
        }

        // ============================================================= carreira

        [Test]
        public void NewCareer_AffordsAnOldNationalCar_AndNothingElse()
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            var career = new CareerManager(Db, profile);

            string reason;
            Assert.AreEqual(1, career.CurrentLevel);
            Assert.AreEqual("n1_e1", career.NextEvent.id);
            Assert.IsFalse(career.CanBuyCar(Db.GetCar("opalao_4100"), out reason), "Opala é do nível 3");
            Assert.IsFalse(career.CanBuyCar(Db.GetCar("golzera_quadrado_ap"), out reason), "Gol é do nível 2");

            GameDatabase locked = DataRulesTests.DatabaseWithLocked("voyageira_gl");
            var lockedCareer = new CareerManager(locked, CareerManager.CreateNewProfile("Teste"));
            Assert.IsFalse(lockedCareer.CanBuyCar(locked.GetCar("voyageira_gl"), out reason), "Carro bloqueado (sem som próprio)");

            CarBuild car = career.BuyCar(Db.GetCar("chevettao_tubarao"), out reason);
            Assert.IsNotNull(car, reason);
            Assert.AreEqual(EconomyRules.StartingMoney - 8000, profile.money);
            Assert.AreSame(car, profile.ActiveCar);

            Assert.IsFalse(career.SellCar(car, out reason), "Não pode vender o único carro");
        }

        [Test]
        public void SellingACar_PaysForTheCarAndItsUpgrades()
        {
            PlayerProfile profile = ProfileWith("golzera_quadrado_ap", 60000);
            var career = new CareerManager(Db, profile);
            CarBuild first = profile.ActiveCar;
            int stockValue = career.GetSaleValue(first);

            string reason;
            Workshop(profile).BuyOrInstall(Db.GetPart("turbina_media"), out reason);
            Assert.Greater(career.GetSaleValue(first), stockValue, "Peça de preparação entra no valor de venda");
            Assert.Less(stockValue, first.car.priceBRL, "Usado vale menos que o de tabela");

            profile.garage.Add(CarBuild.CreateStock(Db.GetCar("uninho_bota"), Db));
            int money = profile.money;
            int value = career.GetSaleValue(first);
            Assert.IsTrue(career.SellCar(first, out reason), reason);
            Assert.AreEqual(money + value, profile.money);
            Assert.AreEqual(1, profile.garage.Count);
            Assert.AreEqual(0, profile.storedParts.Count, "As peças guardadas do carro vão junto");
            Assert.IsNotNull(profile.ActiveCar);
        }

        /// <summary>Marca como vencidas todas as etapas antes desta (níveis anteriores inclusive).</summary>
        private static void WinStagesBefore(PlayerProfile profile, int level, int stage)
        {
            for (int l = 1; l <= level; l++)
                for (int e = 1; e <= CareerEvents.StagesPerLevel && (l < level || e < stage); e++)
                    profile.GetProgress(CareerEvents.Id(l, e), true).wins = 1;
        }

        [Test]
        public void Career_HasSixLevelsOfEightStages_StreetFirst_With402OnStagesFourAndEight()
        {
            var career = new CareerManager(Db, CareerManager.CreateNewProfile("Teste"));
            Assert.AreEqual(6, CareerEvents.MaxLevel);
            Assert.AreEqual(CareerEvents.MaxLevel * CareerEvents.StagesPerLevel, career.Events.Count);

            float lastFirstSkill = -1f;
            for (int level = 1; level <= CareerEvents.MaxLevel; level++)
            {
                float lastSkill = -1f;
                Assert.Greater(career.GetStage(level, 1).rivalSkill, lastFirstSkill, level + ": cada nível começa mais difícil");
                lastFirstSkill = career.GetStage(level, 1).rivalSkill;
                for (int stage = 1; stage <= CareerEvents.StagesPerLevel; stage++)
                {
                    CareerEvent careerEvent = career.GetStage(level, stage);
                    Assert.IsNotNull(careerEvent, level + "/" + stage);
                    TrackData track = Db.GetTrack(careerEvent.trackId);
                    string id = careerEvent.id;
                    Assert.AreEqual(stage <= 4, track.isNoPrep, id + ": etapas 1 a 4 na rua, 5 a 8 em pista tratada");
                    Assert.AreEqual(stage <= 4, careerEvent.street, id);
                    Assert.AreEqual(stage == 4 || stage == 8 ? RaceDistance.M402 : RaceDistance.M201, careerEvent.distance, id);
                    Assert.IsTrue(track.Supports(careerEvent.distance), id);
                    Assert.Greater(careerEvent.prize, careerEvent.entryFee, id);
                    Assert.Greater(careerEvent.rivalSkill, lastSkill, id + ": o piloto do outro lado fica mais experiente");
                    Assert.IsFalse(string.IsNullOrEmpty(careerEvent.name), id);
                    lastSkill = careerEvent.rivalSkill;
                }
            }

            Assert.AreEqual("Rei da Reta", career.GetStage(6, 8).name);
            Assert.Greater(career.GetStage(6, 8).prize, career.GetStage(1, 8).prize * 20, "O dinheiro cresce com o nível");
        }

        [Test]
        public void PrizesAreAThirdOfTheOldTiers()
        {
            // Velopark (prêmio base 2000) no nível 4 pagava 2000 × 16; caiu para um terço e, depois, para
            // 3,5× (Nacional, Elite e Lenda pagam menos desde 2026-12-19).
            Assert.AreEqual(3.5f, CareerEvents.MoneyFactor(4), 1e-4f);
            var career = new CareerManager(Db, CareerManager.CreateNewProfile("Teste"));
            CareerEvent velopark = career.GetStage(4, 7);
            Assert.AreEqual("velopark", velopark.trackId);
            Assert.AreEqual(7000, velopark.prize, 50);
        }

        [Test]
        public void UpperLevelsPayLessThanBefore()
        {
            // O corte de 2026-12-19: Nacional, Elite e Lenda pagam menos que os 16/3, 40/3 e 30 de antes,
            // e o dinheiro continua crescendo de um nível para o outro.
            Assert.Less(CareerEvents.MoneyFactor(4), 16f / 3f * 0.7f);
            Assert.Less(CareerEvents.MoneyFactor(5), 40f / 3f * 0.5f);
            Assert.Less(CareerEvents.MoneyFactor(6), 30f * 0.4f);
            for (int level = 2; level <= CareerEvents.MaxLevel; level++)
                Assert.Greater(CareerEvents.MoneyFactor(level), CareerEvents.MoneyFactor(level - 1), "nível " + level);
        }

        [Test]
        public void Stages_OpenInOrder_AndTheFinalOpensTheNextLevel()
        {
            PlayerProfile profile = ProfileWith("uninho_bota", 50000);
            var career = new CareerManager(Db, profile);

            string reason;
            Assert.IsTrue(career.IsEventUnlocked(career.GetStage(1, 1), out reason), reason);
            Assert.IsFalse(career.IsEventUnlocked(career.GetStage(1, 2), out reason), "Etapa 2 só depois da 1");
            profile.GetProgress("n1_e1", true).wins = 1;
            Assert.IsTrue(career.IsEventUnlocked(career.GetStage(1, 2), out reason), reason);
            Assert.AreEqual("n1_e2", career.NextEvent.id);

            WinStagesBefore(profile, 1, 8);
            Assert.IsFalse(career.IsEventUnlocked(career.GetStage(2, 1), out reason), "Nível 2 só depois da final do 1");
            Assert.IsFalse(career.IsCarUnlocked(Db.GetCar("golzera_quadrado_ap")));
            Assert.AreEqual(1, career.CurrentLevel);

            profile.GetProgress("n1_e8", true).wins = 1;
            Assert.AreEqual(2, career.CurrentLevel);
            Assert.AreEqual("n2_e1", career.NextEvent.id);
            Assert.IsTrue(career.IsEventUnlocked(career.GetStage(2, 1), out reason), reason);
            Assert.IsTrue(career.IsCarUnlocked(Db.GetCar("golzera_quadrado_ap")));
            Assert.IsFalse(career.IsCarUnlocked(Db.GetCar("opalao_4100")));

            WinStagesBefore(profile, 6, 8);
            Assert.IsFalse(career.CareerCompleted);
            profile.GetProgress("n6_e8", true).wins = 1;
            Assert.IsTrue(career.CareerCompleted);
        }

        [Test]
        public void StageCategory_ComesFromThePlayersCar()
        {
            var career = new CareerManager(Db, ProfileWith("uninho_bota", 5000));
            CareerEvent street = career.GetStage(1, 1);
            CareerEvent official = career.GetStage(1, 5);
            CarBuild front = CarBuild.CreateStock(Db.GetCar("uninho_bota"), Db);
            CarBuild rear = CarBuild.CreateStock(Db.GetCar("chevettao_tubarao"), Db);
            CarBuild awd = CarBuild.CreateStock(Db.GetCar("lancerao_evo"), Db);

            Assert.AreEqual(RaceCategory.Livre, CareerManager.ResolveCategory(street, front), "Rua não tem categoria");
            Assert.AreEqual(RaceCategory.DA, CareerManager.ResolveCategory(official, front));
            Assert.AreEqual(RaceCategory.TA, CareerManager.ResolveCategory(official, rear));
            Assert.IsFalse(CareerManager.RunsOpenRules(official, front));
            Assert.IsTrue(CareerManager.RunsOpenRules(official, awd), "Tração integral corre a pista tratada pela regra livre");
            Assert.IsFalse(CareerManager.RunsOpenRules(street, awd));
        }

        [Test]
        public void AllWheelDrive_RunsEveryStage()
        {
            PlayerProfile profile = ProfileWith("lancerao_evo", 500000);
            var career = new CareerManager(Db, profile);
            WinStagesBefore(profile, 4, 8);

            string reason;
            CareerEvent official = career.GetStage(4, 8);
            Assert.IsTrue(career.CanEnter(official, profile.ActiveCar, out reason), reason);
            CareerRace race = career.EnterEvent(official, 1, true, out reason);
            Assert.IsNotNull(race, reason);
            Assert.IsTrue(race.setup.openClass);
            Assert.AreEqual(DrivetrainType.AWD, race.rival.car.Drivetrain);
            Assert.IsTrue(race.setup.Validate(out reason), reason);
        }

        [Test]
        public void Rival_IsUsuallyAnotherCar_WithAboutTheSameTime_AndTheStagesExperience()
        {
            // (carro, preparação, nível, etapa): rua e pista tratada, aspirado, turbo radial, slick e 4x4.
            var cases = new[]
            {
                new { car = "uninho_bota", prep = CarPrep.Original, level = 1, stage = 1 },
                new { car = "uninho_bota", prep = CarPrep.Original, level = 1, stage = 5 },
                new { car = "chevettao_tubarao", prep = CarPrep.Mexido, level = 2, stage = 6 },
                new { car = "golzera_quadrado_ap", prep = CarPrep.TurboDeRua, level = 3, stage = 4 },
                new { car = "golzera_quadrado_ap", prep = CarPrep.TurboDeRua, level = 3, stage = 7 },
                new { car = "opalao_4100", prep = CarPrep.Bolido, level = 5, stage = 8 },
                new { car = "lancerao_evo", prep = CarPrep.Original, level = 4, stage = 2 }
            };

            foreach (var c in cases)
            {
                PlayerProfile profile = ProfileWith(c.car, 5000000);
                var career = new CareerManager(Db, profile);
                CareerEvent careerEvent = career.GetStage(c.level, c.stage);
                TrackData track = Db.GetTrack(careerEvent.trackId);
                BuildPresets.Apply(Db, profile.ActiveCar, c.prep);
                BuildPresets.TuneForTrack(profile.ActiveCar, track, careerEvent.distance);
                CarBuild player = profile.ActiveCar;
                string label = c.car + "/" + c.prep + " em " + careerEvent.id;

                CareerRival rival = career.GetRival(careerEvent, player);
                Assert.IsNotNull(rival, label);
                // Outro carro; o mesmo modelo só quando ele é o único da tração ou quando nenhum outro anda parelho.
                bool onlyOfItsKind = Db.AvailableCars.FindAll(car => car.Drivetrain == player.car.Drivetrain).Count == 1;
                if (!onlyOfItsKind && rival.car.id == player.car.id)
                    Assert.Less(System.Math.Abs(rival.predictedTime - Target(careerEvent, rival)) / Target(careerEvent, rival), RivalMatcher.SameModelAbove,
                        label + ": o mesmo modelo só se for para ficar parelho");
                Assert.AreEqual(player.car.Drivetrain, rival.car.Drivetrain, label + ": mesma tração");
                Assert.AreEqual(careerEvent.rivalSkill, rival.skill, 1e-5f, label);
                StringAssert.StartsWith(careerEvent.rivalNickname, rival.name);
                if (!careerEvent.street && CategoryRules.HasOfficialCategory(player))
                    Assert.AreEqual(CategoryRules.Classify(player), CategoryRules.Classify(rival.build), label + ": mesma categoria");

                Assert.Greater(rival.playerTime, 0f, label);
                // O alvo é o tempo do jogador mais a folga da etapa; mais rápido que o alvo, o carro vem cansado.
                float target = Target(careerEvent, rival);
                float gap = System.Math.Abs(rival.predictedTime - target) / target;
                Assert.GreaterOrEqual(rival.predictedTime, target * (1f - 0.015f), label + ": não anda mais que o alvo da etapa");
                TestContext.WriteLine(label + ": " + rival.name + " (" + rival.car.id + " " + rival.prep + ") " +
                                      rival.predictedTime.ToString("0.000") + " x " + rival.playerTime.ToString("0.000") +
                                      " (alvo " + target.ToString("0.000") + (rival.worn ? ", cansado" : "") + ")");
                Assert.Less(gap, 0.04f, label + ": tempo previsto no alvo da etapa");
                Assert.AreSame(rival, career.GetRival(careerEvent, player), "Carro igual: mesmo adversário (guardado)");
            }
        }

        /// <summary>O alvo do adversário: a folga do jogador, ou o ritmo da etapa se o carro do jogador não chega nele.</summary>
        private static float Target(CareerEvent careerEvent, CareerRival rival)
        {
            float edge = rival.playerTime * (1f + careerEvent.playerEdge);
            Assert.AreEqual(rival.stageTime > 0f && rival.stageTime < edge, rival.playerBelowPace, "abaixo do ritmo só quando o ritmo anda mais que a folga");
            return rival.playerBelowPace ? rival.stageTime : edge;
        }

        [Test]
        public void Pace_RisesStageByStage_FromBelowTheStockCar_ToAlmostABolido()
        {
            float last = float.MinValue;
            for (int level = 1; level <= CareerEvents.MaxLevel; level++)
            for (int stage = 1; stage <= CareerEvents.StagesPerLevel; stage++)
            {
                float pace = CareerEvents.Pace(level, stage);
                Assert.GreaterOrEqual(pace, last - 1e-6f, level + "/" + stage + ": o ritmo só sobe");
                last = pace;
            }

            Assert.Less(CareerEvents.Pace(1, 1), -0.2f, "o começo do Estreante fica abaixo do carro original");
            Assert.GreaterOrEqual(CareerEvents.Pace(6, 8), 0.85f, "a última etapa pede quase um bólido");
            // Cada nível pede um degrau de preparação a mais (pedido de 2026-12-19): o ritmo sobe pelo menos
            // 0,12 dentro de cada nível a partir do Amador, o Regional fecha no aspirado forte e o Nacional,
            // no turbo forte (ritmos do Chevettão medidos com o ganho realista das peças: 0,18 e 0,50).
            for (int level = 2; level <= CareerEvents.MaxLevel; level++)
                Assert.GreaterOrEqual(CareerEvents.Pace(level, 8) - CareerEvents.Pace(level, 1), 0.12f, "nível " + level);
            Assert.GreaterOrEqual(CareerEvents.Pace(3, 8), 0.18f, "o Regional fecha no aspirado forte");
            Assert.GreaterOrEqual(CareerEvents.Pace(4, 8), 0.45f, "o Nacional fecha no turbo forte");
        }

        [Test]
        public void StockCar_WinsTheStart_ButNotTheAmador_WithoutParts()
        {
            // O pedido: um carro original não pode ganhar a carreira inteira só com a folga.
            PlayerProfile profile = ProfileWith("chevettao_tubarao", 50000);
            var career = new CareerManager(Db, profile);
            CarBuild player = profile.ActiveCar;

            CareerRival first = career.GetRival(career.GetStage(1, 1), player);
            Assert.IsFalse(first.playerBelowPace, "a primeira etapa é para carro original");
            Assert.Greater(first.predictedTime, first.playerTime * 1.05f);

            CareerEvent amador = career.GetStage(2, 1);
            CareerRival rival = career.GetRival(amador, player);
            Assert.IsTrue(rival.playerBelowPace, "o Amador pede peças");
            Assert.Less(rival.predictedTime, rival.playerTime * 0.97f, "o adversário anda mais que o carro original");
            Assert.Less(System.Math.Abs(rival.predictedTime - rival.stageTime) / rival.stageTime, 0.02f, "no ritmo da etapa");

            // Com o mexido, o Amador volta a ter folga.
            BuildPresets.Apply(Db, player, CarPrep.Mexido);
            BuildPresets.TuneForTrack(player, Db.GetTrack(amador.trackId), amador.distance);
            CareerRival prepared = career.GetRival(amador, player);
            Assert.IsFalse(prepared.playerBelowPace, "mexido acompanha o começo do Amador");
            Assert.Greater(prepared.predictedTime, prepared.playerTime);
        }

        [Test]
        public void EachAttempt_BringsAnotherCarOrColor_NeverThePlayersColor()
        {
            PlayerProfile profile = ProfileWith("chevettao_tubarao", 50000);
            var career = new CareerManager(Db, profile);
            CarBuild player = profile.ActiveCar;
            BuildPresets.Apply(Db, player, CarPrep.Mexido);
            player.paintId = "vermelho";
            CareerEvent careerEvent = career.GetStage(1, 2);

            var cars = new HashSet<string>();
            var paints = new HashSet<string>();
            for (int attempt = 0; attempt < 8; attempt++)
            {
                profile.GetProgress(careerEvent.id, true).attempts = attempt;
                CareerRival rival = career.GetRival(careerEvent, player);
                Assert.IsNotNull(rival);
                Assert.AreNotEqual("vermelho", rival.build.paintId, "nunca a cor do jogador");
                cars.Add(rival.car.id);
                paints.Add(rival.build.paintId);
                Assert.AreSame(rival, career.GetRival(careerEvent, player), "mesma tentativa: mesmo adversário");
                float target = Target(careerEvent, rival);
                Assert.GreaterOrEqual(rival.predictedTime, target * (1f - RivalMatcher.FitTolerance - 0.001f));
                Assert.LessOrEqual(rival.predictedTime, target * (1f + RivalMatcher.CloseEnough + 0.001f));
            }

            Assert.GreaterOrEqual(cars.Count, 3, "carros diferentes: " + string.Join(", ", cars));
            Assert.GreaterOrEqual(paints.Count, 4, "cores diferentes");
        }

        [Test]
        public void PlayerEdge_IsBigInTheFirstLevel_AndAlmostNothingInTheLast()
        {
            float last = float.MaxValue;
            for (int level = 1; level <= CareerEvents.MaxLevel; level++)
            for (int stage = 1; stage <= CareerEvents.StagesPerLevel; stage++)
            {
                float edge = CareerEvents.PlayerEdge(level, stage);
                Assert.LessOrEqual(edge, last + 1e-6f, level + "/" + stage + ": a folga só diminui");
                last = edge;
            }

            Assert.GreaterOrEqual(CareerEvents.PlayerEdge(1, 1), 0.07f);
            Assert.LessOrEqual(CareerEvents.PlayerEdge(6, 8), 0.005f);
        }

        [Test]
        public void TheSlowestCar_StillGetsASlowerRival_TiredIfNeeded()
        {
            // O Chevettão original é o traseiro mais lento: na primeira etapa o adversário anda uns 8% mais
            // devagar (o ritmo da etapa fica abaixo dele), nem que o carro dele venha cansado.
            PlayerProfile profile = ProfileWith("chevettao_tubarao", 50000);
            var career = new CareerManager(Db, profile);
            CareerEvent careerEvent = career.GetStage(1, 1);
            CareerRival rival = career.GetRival(careerEvent, profile.ActiveCar);
            Assert.IsNotNull(rival);
            float target = Target(careerEvent, rival);
            TestContext.WriteLine(rival.name + " " + rival.prep + (rival.worn ? " cansado " : " ") + rival.predictedTime + " x " + rival.playerTime);
            Assert.Greater(rival.predictedTime, rival.playerTime * 1.05f, "o seu carro anda mais");
            Assert.Less(System.Math.Abs(rival.predictedTime - target) / target, 0.02f);

            // O carro do adversário em corrida é o cansado (peças gastas), e não quebra demais.
            if (rival.worn)
            {
                Assert.Less(rival.build.GetCondition(PartSlot.Pistoes), 1f);
                TrackData track = Db.GetTrack(careerEvent.trackId);
                Assert.Less(CarPhysicsCalculator.Evaluate(rival.build, track, careerEvent.distance).breakdown.totalRisk, RivalMatcher.MaxRivalRisk);
            }
        }

        [Test]
        public void ThePace_NeverAsksMoreThanThePlayersOwnCarCanDo()
        {
            // O Chevettão no bólido não acompanhava a Lenda 4 em diante: todo carro tem de terminar a carreira.
            CarData car = Db.GetCar("chevettao_tubarao");
            foreach (CareerEvent careerEvent in CareerEvents.Create(Db))
            {
                if (careerEvent.level != CareerEvents.MaxLevel) continue;
                TrackData track = Db.GetTrack(careerEvent.trackId);
                float ceiling = RivalMatcher.CarCeilingTime(Db, car, track, careerEvent.distance);
                float stage = RivalMatcher.StageTime(Db, car, track, careerEvent.distance, careerEvent.pace);
                Assert.Greater(ceiling, 0f, careerEvent.id);
                Assert.GreaterOrEqual(stage, ceiling * (1f + RivalMatcher.CeilingMargin) - 0.001f, careerEvent.id);
                // O carro forte segue no ritmo da tração.
                Assert.GreaterOrEqual(stage, RivalMatcher.StageTime(Db, car.Drivetrain, track, careerEvent.distance, careerEvent.pace) - 0.001f);
            }
        }

        [Test]
        public void EnteringAStage_ChargesEntryAndFuel_AndHasNoBet()
        {
            PlayerProfile profile = ProfileWith("uninho_bota", 3000);
            var career = new CareerManager(Db, profile);
            WinStagesBefore(profile, 1, 5);
            CareerEvent careerEvent = career.GetStage(1, 5);

            string reason;
            CareerRace race = career.EnterEvent(careerEvent, 11, false, out reason);

            Assert.IsNotNull(race, reason);
            Assert.AreEqual(3000 - careerEvent.entryFee - EconomyRules.FuelCost(FuelType.GasolinaPremium), profile.money);
            Assert.AreEqual(GameMode.Carreira, race.setup.mode);
            Assert.AreEqual(RaceCategory.DA, race.setup.category);
            Assert.IsTrue(race.setup.AppliesWear);
            Assert.AreEqual(0f, race.setup.playerHeadStartM, "Sem acordo de luz");
            Assert.AreEqual(0f, race.setup.opponentHeadStartM);
            Assert.AreEqual(race.rival.name, race.setup.opponentName);

            profile.money = 10;
            Assert.IsNull(career.EnterEvent(careerEvent, 12, false, out reason));
            StringAssert.Contains("Faltam", reason);
        }

        [Test]
        public void WinningAStage_PaysThePrize_WearsTheCar_AndOpensTheNext()
        {
            PlayerProfile profile = ProfileWith("uninho_bota", 3000);
            var career = new CareerManager(Db, profile);
            CareerEvent careerEvent = career.GetStage(1, 1);

            string reason;
            CareerRace race = career.EnterEvent(careerEvent, 21, true, out reason);
            Assert.IsNotNull(race, reason);
            int afterEntry = profile.money;
            RaceResult result = Drive(new DragRaceSession(race.setup));
            Assert.IsTrue(result.playerWon, result.headline);

            RaceOutcome outcome = career.CompleteRace(race, result);

            Assert.IsTrue(outcome.won);
            Assert.IsTrue(outcome.firstWin);
            Assert.IsTrue(outcome.stageCleared);
            Assert.AreEqual(careerEvent.prize, outcome.prize);
            Assert.AreEqual(afterEntry + careerEvent.prize, profile.money);
            Assert.AreEqual(outcome.prize - outcome.entryFee - outcome.fuelCost, outcome.net);
            Assert.Less(profile.ActiveCar.GetCondition(PartSlot.Pneus), 1f, "A puxada gasta pneu na carreira");
            Assert.IsTrue(outcome.newBestTime);
            Assert.IsNotNull(profile.GetBestTime("reta_011", RaceDistance.M201));
            Assert.AreEqual(1, profile.stats.wins);
            Assert.Less(career.GetPrize(careerEvent), careerEvent.prize, "Correr de novo uma etapa vencida paga menos");
            Assert.AreEqual("n1_e2", career.NextEvent.id);
        }

        [Test]
        public void TheLastStage_IsTheKingOfTheStrip_AndAnyCarEnters()
        {
            CareerEvent final = new CareerManager(Db, CareerManager.CreateNewProfile("Teste")).GetStage(6, 8);
            Assert.IsFalse(Db.GetTrack(final.trackId).isNoPrep, "A final é em pista preparada.");
            Assert.AreEqual(RaceDistance.M402, final.distance);

            // Tração integral e aspirado com nitrometano (sem categoria oficial) entram pela regra livre.
            foreach (string carId in new[] { "lancerao_evo", "fusqueta_1600" })
            {
                PlayerProfile profile = ProfileWith(carId, 5000000);
                if (carId == "fusqueta_1600") profile.ActiveCar.fuel = FuelType.Nitrometano;
                WinStagesBefore(profile, 6, 8);
                var career = new CareerManager(Db, profile);

                string reason;
                Assert.IsTrue(career.CanEnter(final, profile.ActiveCar, out reason), carId + ": " + reason);
                CareerRace race = career.EnterEvent(final, 1, true, out reason);
                Assert.IsNotNull(race, carId + ": " + reason);
                Assert.IsTrue(race.setup.openClass);
                Assert.IsTrue(race.setup.Validate(out reason), carId + ": " + reason);
            }
        }

        [Test]
        public void BrokeAndBroken_ThePlayerIsNeverStuck()
        {
            PlayerProfile profile = ProfileWith("uninho_bota", 20);
            var career = new CareerManager(Db, profile);
            CarBuild car = profile.ActiveCar;
            car.SetCondition(PartSlot.Bielas, 0f);

            string reason;
            Assert.IsFalse(career.CanEnter(career.GetEvent("n1_e1"), car, out reason));
            Assert.IsTrue(career.CanAskHelp(car));
            Assert.IsTrue(career.AskHelp(car));
            Assert.IsFalse(car.HasBrokenPart);
            Assert.Less(car.GetCondition(PartSlot.Bielas), 0.5f, "Conserto fiado não deixa o motor novo");

            Assert.IsTrue(career.CanDoOddJob);
            Assert.AreEqual(EconomyRules.OddJobPay, career.DoOddJob());
            Assert.IsTrue(career.CanEnter(career.GetEvent("n1_e1"), car, out reason), reason);

            profile.money = 5000;
            Assert.IsFalse(career.CanDoOddJob, "Bico é só para quem está sem dinheiro");
        }

        // ================================================================= save

        private static PlayerProfile BusyProfile()
        {
            PlayerProfile profile = ProfileWith("golzera_quadrado_ap", 80000);
            TuningManager workshop = Workshop(profile);
            string reason;
            // Carburado de fábrica: a conversão para injeção antes da programável.
            workshop.BuyOrInstall(Db.GetPart(InductionRules.ConversionId), out reason);
            workshop.BuyOrInstall(Db.GetPart("modulo_ft300"), out reason);
            workshop.BuyOrInstall(Db.GetPart("turbina_media"), out reason);
            workshop.BuyOrInstall(Db.GetPart("cambio_forjado"), out reason);
            workshop.SetFuel(FuelType.Etanol, out reason);
            workshop.SetBoost(1.3f);
            workshop.SetLaunchBoost(0.9f);
            workshop.SetTiming(2f);
            workshop.SetGearRatio(0, 3.1f);
            profile.ActiveCar.SetCondition(PartSlot.Turbina, 0.42f);
            profile.garage.Add(CarBuild.CreateStock(Db.GetCar("fusqueta_1600"), Db));
            profile.GetProgress("n1_e1", true).wins = 3;
            profile.RegisterTime("velopark", RaceDistance.M201, "golzera_quadrado_ap", 9.87f, 131f, 0.11f);
            profile.stats.races = 12;
            return profile;
        }

        [Test]
        public void Save_RoundTrip_KeepsEverythingThatMatters()
        {
            PlayerProfile original = BusyProfile();
            var data = new SaveData { career = SaveMapper.ToSaved(original) };
            data.settings.autoShift = true;

            SaveData loaded = SaveSystem.FromJson(SaveSystem.ToJson(data));
            Assert.IsNotNull(loaded);
            PlayerProfile profile = SaveMapper.ToProfile(loaded.career, Db);

            Assert.IsNotNull(profile);
            Assert.AreEqual(original.money, profile.money);
            Assert.AreEqual(2, profile.garage.Count);
            Assert.IsTrue(loaded.settings.autoShift);

            CarBuild before = original.ActiveCar;
            CarBuild after = profile.ActiveCar;
            Assert.AreEqual(before.instanceId, after.instanceId);
            Assert.AreEqual("turbina_media", after.GetPart(PartSlot.Turbina).id);
            Assert.AreEqual(0.42f, after.GetCondition(PartSlot.Turbina), 1e-4f);
            Assert.AreEqual(FuelType.Etanol, after.fuel);
            Assert.AreEqual(1.3f, after.tune.boostBar, 1e-4f);
            Assert.AreEqual(0.9f, after.tune.EffectiveLaunchBoostBar, 1e-4f);
            Assert.AreEqual(2f, after.tune.ignitionTimingDeg, 1e-4f);
            Assert.AreEqual(3.1f, after.tune.gearRatios[0], 1e-4f);
            Assert.AreEqual(original.storedParts.Count, profile.storedParts.Count);
            Assert.AreEqual(3, profile.GetWins("n1_e1"));
            Assert.AreEqual(9.87f, profile.GetBestTime("velopark", RaceDistance.M201).elapsedTime, 1e-4f);
            Assert.AreEqual(12, profile.stats.races);

            // O carro salvo anda igual ao original.
            float etBefore = TestGarage.Run(before, TestGarage.Velopark, RaceDistance.M201).elapsedTime;
            float etAfter = TestGarage.Run(after, TestGarage.Velopark, RaceDistance.M201).elapsedTime;
            Assert.AreEqual(etBefore, etAfter, 1e-3f);
        }

        [Test]
        public void Save_KeepsTheClutch_AndOldSavesGetTheOriginalOne()
        {
            PlayerProfile original = BusyProfile();
            original.ActiveCar.Install(Db.GetPart("embreagem_multidisco"), 0.7f);
            original.ActiveCar.tune.clutchBasePct = 65f;
            original.ActiveCar.tune.clutchCounterweightG = 34f;
            SavedCareer saved = SaveMapper.ToSaved(original);

            PlayerProfile profile = SaveMapper.ToProfile(SaveSystem.FromJson(SaveSystem.ToJson(new SaveData { career = saved })).career, Db);
            Assert.AreEqual("embreagem_multidisco", profile.ActiveCar.GetPart(PartSlot.Embreagem).id);
            Assert.AreEqual(0.7f, profile.ActiveCar.GetCondition(PartSlot.Embreagem), 1e-4f);
            Assert.AreEqual(65f, profile.ActiveCar.tune.clutchBasePct, 1e-4f);
            Assert.AreEqual(34f, profile.ActiveCar.tune.clutchCounterweightG, 1e-4f);

            // Save de antes das embreagens: não tem a peça, o carro volta com a de fábrica e nova.
            saved.cars[0].parts.RemoveAll(p => p.slot == (int)PartSlot.Embreagem);
            var warnings = new List<string>();
            CarBuild old = SaveMapper.ToProfile(saved, Db, warnings).ActiveCar;
            Assert.AreEqual("embreagem_original", old.GetPart(PartSlot.Embreagem).id);
            Assert.AreEqual(1f, old.GetCondition(PartSlot.Embreagem), 1e-4f);

            // Save sem a regulagem (base 0): fica a de fábrica.
            saved.cars[0].clutchBasePct = 0f;
            saved.cars[0].clutchCounterweightG = 0f;
            CarBuild noSetup = SaveMapper.ToProfile(saved, Db).ActiveCar;
            Assert.AreEqual(TuningRules.ClutchBaseDefaultPct, noSetup.tune.clutchBasePct, 1e-4f);
            Assert.AreEqual(TuningRules.ClutchCounterweightDefaultG, noSetup.tune.clutchCounterweightG, 1e-4f);
            Assert.AreEqual(0, warnings.Count);
        }

        [Test]
        public void Save_WithIdsThatNoLongerExist_StillLoads()
        {
            SavedCareer saved = SaveMapper.ToSaved(BusyProfile());
            saved.cars[1].carId = "carro_que_saiu_do_jogo";
            saved.cars[0].parts.Find(p => p.slot == (int)PartSlot.Turbina).partId = "turbina_que_saiu_do_jogo";
            var warnings = new List<string>();

            PlayerProfile profile = SaveMapper.ToProfile(saved, Db, warnings);

            Assert.IsNotNull(profile);
            Assert.AreEqual(1, profile.garage.Count, "O carro desconhecido some; o resto fica");
            Assert.IsFalse(profile.ActiveCar.HasTurbo, "Peça desconhecida volta para a original (aspirado)");
            Assert.AreEqual(2, warnings.Count);
        }

        [Test]
        public void Save_FromBeforeTheVolumeOptions_KeepsTheDefaultVolumes()
        {
            // Save gravado antes de existirem os volumes: os campos faltam no arquivo.
            string json = SaveSystem.ToJson(new SaveData())
                .Replace("\"sfxVolume\"", "\"campoAntigo1\"")
                .Replace("\"ambienceVolume\"", "\"campoAntigo2\"");
            SaveData old = SaveSystem.FromJson(json);
            Assert.AreEqual(new GameSettings().sfxVolume, old.settings.sfxVolume, 1e-6f);
            Assert.AreEqual(new GameSettings().ambienceVolume, old.settings.ambienceVolume, 1e-6f);
            Assert.Greater(old.settings.sfxVolume, 0f, "Jogo novo não pode começar mudo");

            var data = new SaveData();
            data.settings.sfxVolume = 0.35f;
            data.settings.ambienceVolume = 0f;
            SaveData loaded = SaveSystem.FromJson(SaveSystem.ToJson(data));
            Assert.AreEqual(0.35f, loaded.settings.sfxVolume, 1e-6f);
            Assert.AreEqual(0f, loaded.settings.ambienceVolume, 1e-6f);
        }

        [Test]
        public void Save_NewCareerNotStarted_LoadsAsNoCareer()
        {
            SaveData loaded = SaveSystem.FromJson(SaveSystem.ToJson(new SaveData()));
            Assert.IsNotNull(loaded);
            Assert.IsNull(SaveMapper.ToProfile(loaded.career, Db));
        }

        [Test]
        public void SaveSystem_WritesToDisk_AndRecoversFromACorruptedFile()
        {
            string directory = Path.Combine(Path.GetTempPath(), "racha_brasil_teste_" + System.Guid.NewGuid().ToString("N"));
            try
            {
                var system = new SaveSystem(directory);
                Assert.IsFalse(system.Exists);
                Assert.IsNull(system.Load());

                var data = new SaveData { career = SaveMapper.ToSaved(BusyProfile()) };
                Assert.IsTrue(system.Save(data), system.LastError);
                data.career.money = 123456;
                Assert.IsTrue(system.Save(data), system.LastError);
                Assert.AreEqual(123456, system.Load().career.money);

                // O aparelho desligou no meio da gravação: o arquivo principal ficou cortado.
                File.WriteAllText(system.FilePath, "{\"version\":1,\"career\":{\"mon");
                SaveData recovered = system.Load();

                Assert.IsNotNull(recovered, "Deveria ler a cópia de segurança");
                Assert.IsTrue(system.LoadedFromBackup);
                Assert.AreEqual(80000 - 3800 - 4300 - 4200 - 8000, recovered.career.money, "A cópia é o save anterior (conversão, FT-300, turbina e câmbio)");

                system.Delete();
                Assert.IsFalse(system.Exists);
            }
            finally
            {
                if (Directory.Exists(directory)) Directory.Delete(directory, true);
            }
        }

        private static string TempSaveDirectory()
        {
            return Path.Combine(Path.GetTempPath(), "racha_brasil_teste_" + System.Guid.NewGuid().ToString("N"));
        }

        [Test]
        public void SaveFile_IsSealed_AndAnEditedFileIsRefused()
        {
            string directory = TempSaveDirectory();
            try
            {
                var system = new SaveSystem(directory);
                var data = new SaveData { career = SaveMapper.ToSaved(BusyProfile()) };
                data.career.money = 4321;
                Assert.IsTrue(system.Save(data), system.LastError);

                string text = File.ReadAllText(system.FilePath);
                Assert.IsTrue(SaveSeal.IsSealed(text));
                StringAssert.DoesNotContain("money", text, "o arquivo não pode mostrar o dinheiro");
                StringAssert.DoesNotContain("4321", text);
                Assert.AreEqual(4321, system.Load().career.money);

                // Um caractere trocado no meio: a assinatura não confere mais.
                int middle = SaveSeal.Header.Length + (text.Length - SaveSeal.Header.Length) / 2;
                char swapped = text[middle] == 'A' ? 'B' : 'A';
                File.WriteAllText(system.FilePath, text.Substring(0, middle) + swapped + text.Substring(middle + 1));
                File.Delete(system.BackupPath);
                Assert.IsNull(system.Load());

                // Save em texto aberto escrito à mão: o jogo de loja não lê.
                File.WriteAllText(system.FilePath, "{\"version\":1,\"career\":{\"started\":true,\"money\":99999999}}");
                Assert.IsNull(system.Load());
                // O arquivo que não abriu fica guardado: o jogo vai gravar por cima do principal.
                StringAssert.Contains("99999999", File.ReadAllText(system.UnreadablePath));
            }
            finally
            {
                if (Directory.Exists(directory)) Directory.Delete(directory, true);
            }
        }

        [Test]
        public void SaveFile_OfAnotherAccount_IsRefused_AndKeepsItsOwnerWithoutTheStore()
        {
            string directory = TempSaveDirectory();
            try
            {
                var mine = new SaveSystem(directory) { Owner = "steam:111" };
                var data = new SaveData { career = SaveMapper.ToSaved(BusyProfile()) };
                Assert.IsTrue(mine.Save(data), mine.LastError);
                Assert.IsNotNull(mine.Load());

                var other = new SaveSystem(directory) { Owner = "steam:222" };
                Assert.IsNull(other.Load());
                Assert.IsTrue(other.RefusedForeignSave);

                // Jogo aberto fora do Steam: o save abre, mas continua sendo da conta 111 ao regravar.
                var offline = new SaveSystem(directory);
                SaveData loaded = offline.Load();
                Assert.IsNotNull(loaded);
                Assert.IsTrue(offline.Save(loaded), offline.LastError);
                Assert.IsNull(new SaveSystem(directory) { Owner = "steam:222" }.Load());
                Assert.IsNotNull(new SaveSystem(directory) { Owner = "steam:111" }.Load());
            }
            finally
            {
                if (Directory.Exists(directory)) Directory.Delete(directory, true);
            }
        }

        [Test]
        public void TestBuildSave_DoesNotOpenInTheStoreGame_AndOnlyTestBuildsReadPlainSaves()
        {
            string directory = TempSaveDirectory();
            try
            {
                var test = new SaveSystem(directory) { TestBuild = true };
                Assert.IsTrue(test.Save(new SaveData { career = SaveMapper.ToSaved(BusyProfile()) }), test.LastError);
                Assert.IsNotNull(test.Load());
                Assert.IsNull(new SaveSystem(directory).Load(), "save de build de teste não vale no jogo de loja");

                // Save antigo, de antes do lacre: o build de teste ainda lê.
                File.Delete(test.BackupPath);
                File.WriteAllText(test.FilePath, "{\"version\":1,\"career\":{\"started\":true,\"money\":50}}");
                Assert.AreEqual(50, test.Load().career.money);
            }
            finally
            {
                if (Directory.Exists(directory)) Directory.Delete(directory, true);
            }
        }

        [Test]
        public void Save_FromANewerGame_IsRefused()
        {
            var data = new SaveData { version = SaveData.CurrentVersion + 1 };
            string json = SaveSystem.ToJson(data);
            Assert.IsNull(SaveSystem.FromJson(json), "Save de versão mais nova não pode ser lido (e sobrescrito) por um jogo antigo");
        }

        [Test]
        public void Save_FromTheOldClock_CountsTimesFromTheLaunch()
        {
            var data = new SaveData { version = 1 };
            data.career.bestTimes.Add(new BestTime { trackId = "velopark", distance = (int)RaceDistance.M201, elapsedTime = 9f });
            data.ghosts.Add(new GhostRun
            {
                elapsedTime = 9f,
                totalTime = 9.5f,
                trace = new GhostTrace { rolloutTime = 0.3f, time60ft = 2f, finishTime = 9f }
            });

            SaveData loaded = SaveSystem.Upgrade(data);
            Assert.AreEqual(9.25f, loaded.career.bestTimes[0].elapsedTime, 1e-4f);
            Assert.AreEqual(9.3f, loaded.ghosts[0].elapsedTime, 1e-4f);
            Assert.AreEqual(9.5f, loaded.ghosts[0].totalTime, 1e-4f, "O total já contava desde a largada");
            Assert.AreEqual(2.3f, loaded.ghosts[0].trace.time60ft, 1e-4f);
            Assert.AreEqual(9.3f, loaded.ghosts[0].trace.finishTime, 1e-4f);
            Assert.AreEqual(-1f, loaded.ghosts[0].trace.time402, "Parcial que não existe continua sem tempo");

            SaveData again = SaveSystem.Upgrade(loaded);
            Assert.AreEqual(9.25f, again.career.bestTimes[0].elapsedTime, 1e-4f, "Só converte uma vez");
            Assert.AreEqual(9.3f, again.ghosts[0].elapsedTime, 1e-4f);
        }

        // =========================================================== multiplayer

        [Test]
        public void Ghost_RepeatsExactlyTheRecordedRun()
        {
            TrackData track = TestGarage.Velopark;
            CarBuild car = TestGarage.GolzeraTurbo(1.0f, true);
            var solo = new DragRaceSession(RaceSetup.Create(track, RaceDistance.M201, car, null, null, 5));
            RaceResult recorded = Drive(solo, 0.15f);
            GhostRun ghost = GhostRun.FromLane(solo, 0, "eu", "Eu");

            Assert.IsNotNull(ghost);
            Assert.IsTrue(ghost.IsUsable);
            Assert.AreEqual(recorded.Player.elapsedTime, ghost.elapsedTime, 1e-4f);

            // Viaja pelo JSON, como viajaria pela rede ou pelo save.
            ghost = UnityEngine.JsonUtility.FromJson<GhostRun>(UnityEngine.JsonUtility.ToJson(ghost));
            Assert.IsTrue(ghost.IsUsable);

            // Outro carro, outra semente: o fantasma faz o mesmo tempo de pista e a mesma reação.
            CarBuild challenger = CarBuild.CreateStock(Db.GetCar("uninho_bota"), Db);
            RaceSetup setup = RaceSetup.Create(track, RaceDistance.M201, challenger, ghost.BuildCar(Db), null, 99);
            setup.opponentGhost = ghost.trace;
            setup.opponentName = ghost.ownerName;
            var race = new DragRaceSession(setup);
            RaceResult result = Drive(race, 0.10f);

            LaneResult replay = result.Opponent;
            Assert.IsTrue(replay.finished);
            Assert.AreEqual(recorded.Player.elapsedTime, replay.elapsedTime, 0.002f);
            Assert.AreEqual(recorded.Player.trapSpeedKmh, replay.trapSpeedKmh, 0.05f);
            Assert.AreEqual(recorded.Player.reactionTime, replay.reactionTime, 0.02f);
            Assert.IsFalse(result.playerWon, "Uno original não ganha de Gol turbo");
        }

        [Test]
        public void OfflineService_OffersBeatableGhosts_AndAnswersLater()
        {
            var service = new OfflineRaceService(Db, new List<GhostRun>(), new SavedOnline());
            List<GhostChallenge> challenges = null;

            service.FetchChallenges("velopark", RaceDistance.M201, r => challenges = r.value);
            Assert.IsNull(challenges, "A resposta nunca chega dentro da própria chamada");
            for (int i = 0; i < PrepareTicks && challenges == null; i++) service.Tick(1f / 60f);

            Assert.IsNotNull(challenges);
            Assert.GreaterOrEqual(challenges.Count, 4);
            float previous = float.MaxValue;
            foreach (GhostChallenge challenge in challenges)
            {
                Assert.IsTrue(challenge.ghost.IsUsable, challenge.title);
                Assert.IsTrue(challenge.ghost.isBot);
                Assert.IsNotNull(challenge.ghost.BuildCar(Db), challenge.title);
                Assert.LessOrEqual(challenge.ghost.totalTime, previous, "Do mais lento ao mais rápido");
                previous = challenge.ghost.totalTime;
            }

            // Mesmo pedido, mesmos fantasmas (o serviço é determinístico).
            var again = new OfflineRaceService(Db, new List<GhostRun>(), new SavedOnline());
            List<GhostChallenge> second = null;
            again.FetchChallenges("velopark", RaceDistance.M201, r => second = r.value);
            for (int i = 0; i < PrepareTicks && second == null; i++) again.Tick(1f / 60f);
            Assert.AreEqual(challenges[0].ghost.elapsedTime, second[0].ghost.elapsedTime, 1e-5f);
        }

        /// <summary>Os pilotos da casa ficam prontos aos pedaços, um pouco por quadro: folga larga para máquina lenta.</summary>
        private const int PrepareTicks = 20000;

        [Test]
        public void OfflineService_PreparesTheRivalsInSlices_WithoutFreezingTheScreen()
        {
            var service = new OfflineRaceService(Db, new List<GhostRun>(), new SavedOnline());
            List<GhostChallenge> challenges = null;
            List<LeaderboardEntry> ranking = null;

            service.FetchChallenges("velopark", RaceDistance.M201, r => challenges = r.value);
            service.FetchLeaderboard("velopark", RaceDistance.M201, r => ranking = r.value);
            Assert.AreEqual(0f, service.FetchProgress, "Nada é calculado dentro do pedido: era isso que congelava o jogo");

            int frames = 0;
            float last = 0f;
            while (ranking == null && frames < PrepareTicks)
            {
                service.Tick(1f / 60f);
                frames++;
                Assert.GreaterOrEqual(service.FetchProgress, last);
                last = service.FetchProgress;
            }

            Assert.IsNotNull(challenges);
            Assert.IsNotNull(ranking);
            Assert.AreEqual(challenges.Count, ranking.Count);
            Assert.Greater(frames, 30, "A conta tem de se espalhar por muitos quadros");
        }

        [Test]
        public void OfflineService_CanceledFetchNeverAnswers_AndTheNextOneWorks()
        {
            var service = new OfflineRaceService(Db, new List<GhostRun>(), new SavedOnline());
            bool answered = false;
            service.FetchChallenges("velopark", RaceDistance.M201, r => answered = true);
            for (int i = 0; i < 5; i++) service.Tick(1f / 60f);
            service.CancelFetches();

            List<GhostChallenge> other = null;
            service.FetchChallenges("interlagos", RaceDistance.M201, r => other = r.value);
            for (int i = 0; i < PrepareTicks && other == null; i++) service.Tick(1f / 60f);

            Assert.IsFalse(answered);
            Assert.IsNotNull(other);
            foreach (GhostChallenge challenge in other) Assert.AreEqual("interlagos", challenge.ghost.trackId);
        }

        [Test]
        public void OfflineService_KeepsThePlayersBestGhost_AndTheScore()
        {
            var ghosts = new List<GhostRun>();
            var score = new SavedOnline();
            var service = new OfflineRaceService(Db, ghosts, score);
            TrackData track = TestGarage.Velopark;

            var slow = new DragRaceSession(RaceSetup.Create(track, RaceDistance.M201,
                CarBuild.CreateStock(Db.GetCar("uninho_bota"), Db), null, null, 3));
            Drive(slow, 0.2f);
            var fast = new DragRaceSession(RaceSetup.Create(track, RaceDistance.M201, TestGarage.GolzeraTurbo(1.0f, true), null, null, 4));
            Drive(fast, 0.2f);
            GhostRun slowGhost = GhostRun.FromLane(slow, 0, "eu", "Eu");
            GhostRun fastGhost = GhostRun.FromLane(fast, 0, "eu", "Eu");

            service.UploadGhost(slowGhost, null);
            service.UploadGhost(fastGhost, null);
            service.UploadGhost(slowGhost, null);

            Assert.AreEqual(1, ghosts.Count, "Um fantasma por pista e distância");
            Assert.AreSame(fastGhost, ghosts[0], "Fica o melhor tempo");

            List<GhostChallenge> challenges = null;
            service.FetchChallenges("velopark", RaceDistance.M201, r => challenges = r.value);
            for (int i = 0; i < PrepareTicks && challenges == null; i++) service.Tick(1f / 60f);
            Assert.IsTrue(challenges[0].isOwnGhost);

            ChallengeOutcome outcome = null;
            service.SubmitChallengeResult(challenges[1], fastGhost, true, -0.3f, r => outcome = r.value);
            for (int i = 0; i < 60 && outcome == null; i++) service.Tick(1f / 60f);
            Assert.AreEqual(1, score.wins);
            Assert.Contains(challenges[1].id, score.beatenChallengeIds);
        }

        // ---------------------------------------------------------------- várias carreiras

        private static SavedCareer Started(string name, int money)
        {
            return new SavedCareer { started = true, playerName = name, money = money };
        }

        [Test]
        public void CareerSlots_StartingAnother_KeepsTheOldOne()
        {
            var data = new SaveData { career = Started("Juca", 9000) };

            CareerSlots.ShelveActive(data);
            data.career = Started("Bia", 14000);

            Assert.AreEqual(2, CareerSlots.Count(data));
            Assert.AreEqual("Bia", data.career.playerName);
            Assert.AreEqual("Juca", data.shelvedCareers[0].playerName);
            Assert.AreEqual(9000, data.shelvedCareers[0].money);
        }

        [Test]
        public void CareerSlots_Activate_SwapsWithoutLosingAnything()
        {
            var data = new SaveData { career = Started("Bia", 14000) };
            data.shelvedCareers.Add(Started("Juca", 9000));
            data.shelvedCareers.Add(Started("Duda", 300));

            Assert.IsTrue(CareerSlots.Activate(data, 1));

            Assert.AreEqual("Duda", data.career.playerName);
            Assert.AreEqual(3, CareerSlots.Count(data));
            var names = new List<string>();
            foreach (SavedCareer career in data.shelvedCareers) names.Add(career.playerName);
            CollectionAssert.AreEquivalent(new[] { "Bia", "Juca" }, names);
            Assert.IsFalse(CareerSlots.Activate(data, 7));
            Assert.AreEqual("Duda", data.career.playerName);
        }

        [Test]
        public void CareerSlots_Deleting_OnlyTouchesThatCareer()
        {
            var data = new SaveData { career = Started("Bia", 14000) };
            data.shelvedCareers.Add(Started("Juca", 9000));
            data.shelvedCareers.Add(Started("Duda", 300));
            data.sandboxCars.Add(new SavedCar { carId = "golzera_quadrado_ap" });

            Assert.IsTrue(CareerSlots.DeleteShelved(data, 0));
            Assert.AreEqual("Duda", data.shelvedCareers[0].playerName);
            Assert.AreEqual("Bia", data.career.playerName);

            CareerSlots.DeleteActive(data);
            Assert.IsFalse(CareerSlots.HasActive(data));
            Assert.AreEqual(1, CareerSlots.Count(data));
            Assert.AreEqual("Duda", data.shelvedCareers[0].playerName);
            Assert.AreEqual(1, data.sandboxCars.Count);
        }

        [Test]
        public void CareerSlots_LimitsHowManyCareersFit()
        {
            var data = new SaveData { career = Started("A", 1) };
            for (int i = 1; i < CareerSlots.MaxCareers; i++)
            {
                Assert.IsTrue(CareerSlots.CanStartAnother(data));
                CareerSlots.ShelveActive(data);
                data.career = Started("C" + i, i);
            }

            Assert.IsFalse(CareerSlots.CanStartAnother(data));
        }

        [Test]
        public void Save_WithSeveralCareers_SurvivesJson_AndOldSavesStillLoad()
        {
            var data = new SaveData { career = SaveMapper.ToSaved(ProfileWith("golzera_quadrado_ap", 7777)) };
            data.shelvedCareers.Add(SaveMapper.ToSaved(ProfileWith("fusqueta_1600", 1234)));

            SaveData back = SaveSystem.FromJson(SaveSystem.ToJson(data));

            Assert.AreEqual(1, back.shelvedCareers.Count);
            PlayerProfile shelved = SaveMapper.ToProfile(back.shelvedCareers[0], Db);
            Assert.AreEqual(1234, shelved.money);
            Assert.AreEqual("fusqueta_1600", shelved.ActiveCar.car.id);
            Assert.AreEqual(7777, SaveMapper.ToProfile(back.career, Db).money);

            // Save de antes das várias carreiras: sem o campo, carrega com a prateleira vazia.
            SaveData old = SaveSystem.FromJson("{\"version\":1,\"career\":{\"started\":true,\"money\":50}}");
            Assert.IsNotNull(old);
            Assert.AreEqual(0, old.shelvedCareers.Count);
            Assert.AreEqual(50, old.career.money);
        }
    }
}
