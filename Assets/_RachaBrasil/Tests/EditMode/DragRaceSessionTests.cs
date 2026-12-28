using System.Collections.Generic;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Testes do controlador da corrida: as quatro fases, o pinheirinho e as regras de vitória.
    /// Um "piloto de teste" faz o papel do jogador, passo a passo, como o teclado faria.
    /// </summary>
    [TestFixture]
    public class DragRaceSessionTests
    {
        /// <summary>Como o piloto de teste se comporta.</summary>
        internal sealed class TestDriver
        {
            /// <summary>Temperatura em que para o burnout. Negativo = meio da Zona Ideal; 0 = não faz burnout.</summary>
            public float burnoutTemp = -1f;
            /// <summary>Reação: segundos depois do verde (negativo = antes do verde).</summary>
            public float reaction = 0.10f;
            public bool stage = true;
            public bool launch = true;
            public bool shift = true;
            /// <summary>Tempo parado no Pre-Stage antes de alinhar (s).</summary>
            public float waitAtPreStage;
            /// <summary>Tira o pé (desiste para salvar o carro) no primeiro sinal de quebra.</summary>
            public bool liftOnSymptom;

            public PlayerCommand Command(DragRaceSession session)
            {
                RaceLane lane = session.Player;
                var cmd = new PlayerCommand { twoStep = true };
                switch (lane.stage)
                {
                    case LaneStage.Burnout:
                    {
                        float target = burnoutTemp < 0f
                            ? (lane.spec.tireOptTempMin + lane.spec.tireOptTempMax) * 0.5f + 0.05f
                            : burnoutTemp;
                        cmd.throttle = lane.tireTemp01 < target ? 1f : 0f;
                        cmd.advance = lane.tireTemp01 >= target;
                        break;
                    }
                    case LaneStage.PreStaged:
                        cmd.clutchHeld = stage && lane.stageTimer >= waitAtPreStage;
                        break;
                    case LaneStage.Staged:
                    {
                        ChristmasTree tree = session.Tree;
                        bool release = false;
                        if (launch && tree.IsActive)
                            release = reaction >= 0f
                                ? tree.IsGreen && tree.TimeSinceGreen >= reaction
                                : tree.TimeToGreen <= -reaction;
                        cmd.clutchHeld = !release;
                        cmd.throttle = 1f;
                        break;
                    }
                    case LaneStage.Running:
                        // Acelerador, freio e paraquedas são automáticos: o piloto só troca
                        // (e pode tirar o pé quando o carro avisa que vai quebrar).
                        cmd.shiftUp = shift && CarPhysicsCalculator.ShouldShiftUp(lane.spec, lane.state);
                        cmd.liftToSave = liftOnSymptom && lane.state.symptomLevel >= 1;
                        break;
                }

                return cmd;
            }
        }

        internal static RaceResult Drive(DragRaceSession session, TestDriver driver, int maxSteps = 120 * 240)
        {
            for (int i = 0; i < maxSteps && !session.IsFinished; i++)
                session.Tick(driver.Command(session));
            Assert.IsTrue(session.IsFinished, "A corrida não terminou (fase " + session.Phase + ")");
            return session.Result;
        }

        private static RaceSetup Setup(string trackId, RaceDistance distance, CarBuild player, CarBuild rival,
            float rivalSkill = 0.6f, int seed = 7)
        {
            return RaceSetup.Create(TestGarage.Track(trackId), distance, player, rival,
                rival != null ? DriverProfile.FromSkill(rivalSkill) : null, seed);
        }

        private static CarBuild Bolido()
        {
            CarBuild build = TestGarage.Build("opalao_4100", "miolo_forjado_pro", "cabecote_competicao",
                "injecao_programavel_pro", "turbina_grande_roletada", "cambio_engate_rapido", "suspensao_drag", "pneu_slick",
                "embreagem_multidisco", "ignicao_capacitiva", "carter_seco", "bomba_oleo_externa_3", "gaiola_completa_cromo",
                "alivio_estagio1"); // com o 4.1 de 116 cv, é o alívio que o põe acima dos 240 km/h do paraquedas
            build.fuel = FuelType.Metanol;
            build.tune.boostBar = 3.6f;
            build.tune.revLimitRpm = 7500f;
            build.tune.twoStepRpm = 4500f;
            TuningRules.ClampTune(build);
            BuildPresets.TuneClutch(build, TestGarage.Velopark, RaceDistance.M402);
            return build;
        }

        // ------------------------------------------------------------- fases

        [Test]
        public void TwoStep_HoldsTheLaunchRpmFromTheWorkshop_WithoutThePedal()
        {
            foreach (bool twoStepOn in new[] { true, false })
            {
                CarBuild build = TestGarage.GolzeraTurbo(1.2f, true);
                build.tune.twoStepRpm = 4500f;
                var session = new DragRaceSession(Setup("velopark", RaceDistance.M201, build, null));
                var driver = new TestDriver();
                for (int i = 0; i < 120 * 240 && !session.IsFinished; i++)
                {
                    PlayerCommand cmd = driver.Command(session);
                    cmd.twoStep = twoStepOn;
                    if (session.Player.stage == LaneStage.Staged) cmd.throttle = 0f;  // pé fora do acelerador
                    session.Tick(cmd);
                }

                Assert.IsTrue(session.IsFinished);
                float launchRpm = session.Player.state.launchRpm;
                if (twoStepOn)
                    Assert.AreEqual(4500f, launchRpm, 50f, "Com o two-step o giro de largada é o da oficina, sem pisar");
                else
                    Assert.Less(launchRpm, 1500f, "Sem two-step e sem pé o carro larga em marcha lenta");
            }
        }

        [Test]
        public void Race_GoesThroughTheFourPhases_InOrder()
        {
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                TestGarage.Build("kadettao_gsi"), TestGarage.Build("golzera_quadrado_ap")));
            var phases = new List<RacePhase> { session.Phase };
            session.PhaseChanged += phases.Add;
            var events = new List<RaceEventType>();
            session.EventRaised += e => events.Add(e.type);

            RaceResult result = Drive(session, new TestDriver());

            CollectionAssert.AreEqual(new[]
            {
                RacePhase.Burnout, RacePhase.Staging, RacePhase.Tree,
                RacePhase.Running, RacePhase.Shutdown, RacePhase.Finished
            }, phases);
            CollectionAssert.Contains(events, RaceEventType.PreStaged);
            CollectionAssert.Contains(events, RaceEventType.Staged);
            CollectionAssert.Contains(events, RaceEventType.TreeActivated);
            CollectionAssert.Contains(events, RaceEventType.Green);
            CollectionAssert.Contains(events, RaceEventType.Launched);
            CollectionAssert.Contains(events, RaceEventType.Shifted);
            CollectionAssert.Contains(events, RaceEventType.CrossedFinish);

            Assert.IsTrue(session.Tree.PreStage[0] && session.Tree.Stage[0]);
            Assert.IsTrue(session.Tree.PreStage[1] && session.Tree.Stage[1]);
            Assert.IsTrue(session.Tree.Green);
            Assert.AreEqual(2, result.lanes.Length);
            Assert.IsTrue(result.Player.finished);
            Assert.AreEqual(LaneFoul.None, result.Player.foul);
            Assert.AreEqual(0.10f, result.Player.reactionTime, 0.02f);
            Assert.IsNotNull(result.headline);
        }

        [Test]
        public void PlayerDrivenRun_MatchesTheWorkshopPrediction()
        {
            CarBuild build = TestGarage.Build("kadettao_gsi");
            TrackData track = TestGarage.Velopark;
            RunResult predicted = TestGarage.Run(build, track, RaceDistance.M402);

            var session = new DragRaceSession(Setup("velopark", RaceDistance.M402, build, null));
            RaceResult result = Drive(session, new TestDriver());

            Assert.IsTrue(result.playerWon, result.headline);
            Assert.AreEqual(1, result.lanes.Length);
            Assert.AreEqual(predicted.elapsedTime, result.Player.elapsedTime, 0.6f);
            Assert.AreEqual(predicted.trapSpeedKmh, result.Player.trapSpeedKmh, 6f);
            Assert.AreEqual(result.Player.reactionTime + result.Player.run.elapsedTime, result.Player.totalTime, 0.0011f);
        }

        // ------------------------------------------------------------ burnout

        [Test]
        public void Burnout_ColdSlicks_LaunchWorseThanTiresInTheIdealZone()
        {
            CarBuild car = TestGarage.GolzeraTurbo(1.8f, true, "pneu_slick");

            var cold = new DragRaceSession(Setup("velopark", RaceDistance.M201, car.Clone(), null));
            RaceResult coldResult = Drive(cold, new TestDriver { burnoutTemp = 0f });

            var warm = new DragRaceSession(Setup("velopark", RaceDistance.M201, car.Clone(), null));
            RaceResult warmResult = Drive(warm, new TestDriver());

            Assert.Less(coldResult.Player.tireTempAtLaunch, 0.2f);
            Assert.That(warmResult.Player.tireTempAtLaunch, Is.InRange(0.55f, 0.82f));
            Assert.Greater(coldResult.Player.time60ft, warmResult.Player.time60ft + 0.10f);
        }

        [Test]
        public void Burnout_Overheating_WearsTheTiresMore()
        {
            CarBuild car = TestGarage.GolzeraTurbo(1.4f, true, "pneu_slick");

            var ideal = new DragRaceSession(Setup("velopark", RaceDistance.M201, car.Clone(), null));
            RaceResult idealResult = Drive(ideal, new TestDriver());

            var cooked = new DragRaceSession(Setup("velopark", RaceDistance.M201, car.Clone(), null));
            RaceResult cookedResult = Drive(cooked, new TestDriver { burnoutTemp = 0.99f });

            Assert.Greater(cooked.Player.burnoutOverheatSec, 0.5f);
            Assert.Greater(cookedResult.Player.wear.wearBySlot[(int)PartSlot.Pneus],
                idealResult.Player.wear.wearBySlot[(int)PartSlot.Pneus] * 1.3f);
        }

        [Test]
        public void Staging_TiresCoolDownWhileWaiting()
        {
            CarBuild car = TestGarage.GolzeraTurbo(1.4f, true, "pneu_slick");
            var quick = new DragRaceSession(Setup("velopark", RaceDistance.M201, car.Clone(), null));
            RaceResult quickResult = Drive(quick, new TestDriver());
            var slow = new DragRaceSession(Setup("velopark", RaceDistance.M201, car.Clone(), null));
            RaceResult slowResult = Drive(slow, new TestDriver { waitAtPreStage = 20f });

            Assert.Less(slowResult.Player.tireTempAtLaunch, quickResult.Player.tireTempAtLaunch - 0.08f);
        }

        // --------------------------------------------------------- pinheirinho

        [Test]
        public void Tree_Full_CountsThreeAmbersHalfASecondApart()
        {
            var tree = new ChristmasTree(TreeMode.Completo);
            Assert.IsFalse(tree.IsActive);
            Assert.AreEqual(-1f, tree.TimeToGreen, 0f);

            tree.Activate(1f);
            Assert.AreEqual(2.5f, tree.TimeToGreen, 0.001f);

            const float dt = 1f / 120f;
            var lit = new List<string>();
            string last = "";
            float greenAt = -1f;
            for (int i = 1; i <= 480; i++)
            {
                bool green = tree.Tick(dt);
                string now = (tree.Amber1 ? "1" : "") + (tree.Amber2 ? "2" : "") + (tree.Amber3 ? "3" : "") + (tree.Green ? "V" : "");
                if (now != last)
                {
                    lit.Add(now);
                    last = now;
                }

                if (green) greenAt = i * dt;
            }

            CollectionAssert.AreEqual(new[] { "1", "2", "3", "V" }, lit);
            Assert.AreEqual(2.5f, greenAt, 0.02f);
            Assert.IsTrue(tree.IsGreen);
            Assert.AreEqual(0f, tree.TimeToGreen, 0f);
        }

        [Test]
        public void Tree_ProAndFlashlight_HaveTheirOwnTiming()
        {
            const float dt = 1f / 120f;

            var pro = new ChristmasTree(TreeMode.Pro);
            pro.Activate(0.5f);
            float proGreen = -1f;
            bool allAmbers = false;
            for (int i = 1; i <= 240 && proGreen < 0f; i++)
            {
                if (pro.Tick(dt)) proGreen = i * dt;
                if (pro.Amber1 && pro.Amber2 && pro.Amber3) allAmbers = true;
            }

            Assert.IsTrue(allAmbers);
            Assert.AreEqual(0.9f, proGreen, 0.02f);

            var flashlight = new ChristmasTree(TreeMode.Lanterna);
            flashlight.Activate(2f);
            float lightAt = -1f;
            for (int i = 1; i <= 480 && lightAt < 0f; i++)
            {
                if (flashlight.Tick(dt)) lightAt = i * dt;
                Assert.IsFalse(flashlight.Amber1 || flashlight.Amber2 || flashlight.Amber3);
            }

            Assert.AreEqual(2f, lightAt, 0.02f);
        }

        [Test]
        public void RedLight_OnOfficialTrack_Disqualifies_EvenIfFaster()
        {
            // Jogador com carro muito mais forte, mas sai 0,15 s antes do verde.
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                TestGarage.GolzeraTurbo(1.4f, true), TestGarage.Build("voyageira_gl")));
            RaceResult result = Drive(session, new TestDriver { reaction = -0.15f });

            Assert.IsTrue(result.Player.redLight);
            Assert.AreEqual(LaneFoul.Queimou, result.Player.foul);
            Assert.IsTrue(session.Tree.Red[0]);
            Assert.IsFalse(session.Tree.Red[1]);
            Assert.AreEqual(-0.15f, result.Player.reactionTime, 0.02f);
            Assert.IsTrue(result.Player.finished, "Quem queima ainda completa a puxada e recebe o tempo");
            Assert.Less(session.Lanes[0].finishClock, session.Lanes[1].finishClock);
            Assert.IsFalse(result.playerWon);
            Assert.AreEqual(1, result.winnerLane);
            StringAssert.Contains("queimou", result.headline);
        }

        [Test]
        public void NoPrep_JumpingTheLantern_Disqualifies_EvenIfFaster()
        {
            foreach (string trackId in new[] { "reta_011", "aeroporto_abandonado" })
            {
                // Jogador com carro muito mais forte, mas sai antes de a lanterna acender.
                var session = new DragRaceSession(Setup(trackId, RaceDistance.M201,
                    TestGarage.GolzeraTurbo(1.4f, true), TestGarage.Build("voyageira_gl"), 0.5f));
                Assert.AreEqual(TreeMode.Lanterna, session.Tree.Mode);
                var events = new List<RaceEvent>();
                session.EventRaised += events.Add;

                RaceResult result = Drive(session, new TestDriver { reaction = -0.5f });

                Assert.IsTrue(result.Player.redLight, trackId);
                Assert.AreEqual(LaneFoul.Queimou, result.Player.foul);
                Assert.IsTrue(events.Exists(e => e.type == RaceEventType.RedLight && e.lane == 0), "A tela avisa que queimou");
                Assert.IsTrue(result.Player.finished);
                Assert.Less(result.Player.totalTime, result.Opponent.totalTime, "Chegou na frente e mesmo assim perde");
                Assert.IsFalse(result.playerWon, result.headline);
                Assert.AreEqual(1, result.winnerLane);
                StringAssert.Contains("queimou", result.headline);

                // O adversário espera a lanterna, como no pinheirinho.
                Assert.GreaterOrEqual(result.Opponent.reactionTime, 0f);
            }
        }

        [Test]
        public void NoPrep_JumpingTheLantern_Solo_InvalidatesTheRun()
        {
            var session = new DragRaceSession(Setup("aeroporto_abandonado", RaceDistance.M804,
                TestGarage.Build("kadettao_gsi"), null));
            RaceResult result = Drive(session, new TestDriver { reaction = -0.3f });

            Assert.AreEqual(LaneFoul.Queimou, result.Player.foul, "Na Meia Milha a passada queimada fica sem marca");
            Assert.AreEqual(-1, result.winnerLane);
            StringAssert.StartsWith("Puxada invalidada", result.headline);
        }

        [Test]
        public void Flashlight_TheRivalNeverReactsUnderTwoTenths_EvenTheBest()
        {
            // Sem contagem a luz acende de surpresa: gente de verdade não reage abaixo de 0,20 s.
            float fastestFlashlight = float.MaxValue;
            float fastestTree = float.MaxValue;
            for (int seed = 1; seed <= 25; seed++)
            {
                var street = new DragRaceSession(Setup("reta_011", RaceDistance.M201,
                    TestGarage.Build("voyageira_gl"), TestGarage.Build("kadettao_gsi"), 1f, seed));
                RaceResult result = Drive(street, new TestDriver());
                if (!result.Opponent.redLight)
                    fastestFlashlight = System.Math.Min(fastestFlashlight, result.Opponent.reactionTime);

                var official = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                    TestGarage.Build("voyageira_gl"), TestGarage.Build("kadettao_gsi"), 1f, seed));
                RaceResult treeResult = Drive(official, new TestDriver());
                if (!treeResult.Opponent.redLight)
                    fastestTree = System.Math.Min(fastestTree, treeResult.Opponent.reactionTime);
            }

            Assert.GreaterOrEqual(fastestFlashlight, RaceConstants.FlashlightAiMinReactionSec - 1e-4f, "lanterna");
            Assert.Less(fastestFlashlight, RaceConstants.FlashlightAiMinReactionSec + RaceConstants.AiReactionJitterSec + 0.01f,
                "o melhor piloto fica perto do piso");
            Assert.Less(fastestTree, RaceConstants.FlashlightAiMinReactionSec, "no pinheirinho o profissional segue mais rápido");
        }

        [Test]
        public void AiDriver_SometimesRedLights_OnOfficialTracks()
        {
            int aiRedLights = 0;
            for (int seed = 1; seed <= 150; seed++)
            {
                var session = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                    TestGarage.Build("voyageira_gl"), TestGarage.Build("kadettao_gsi"), 0.8f, seed));
                RaceResult result = Drive(session, new TestDriver());
                if (!result.Opponent.redLight) continue;

                aiRedLights++;
                Assert.IsTrue(result.playerWon, "Adversário queimou: o jogador ganha mesmo sendo mais lento");
            }

            Assert.That(aiRedLights, Is.InRange(1, 20));
        }

        // -------------------------------------------------------------- vitória

        [Test]
        public void Winner_IsWhoCrossesFirst_CountingTheReaction()
        {
            CarBuild car = TestGarage.Build("kadettao_gsi");

            // Mesmo carro dos dois lados: reação boa ganha, reação dormida perde.
            var sharp = new DragRaceSession(Setup("velopark", RaceDistance.M201, car.Clone(), car.Clone(), 0.3f, 3));
            RaceResult sharpResult = Drive(sharp, new TestDriver { reaction = 0.02f });
            var asleep = new DragRaceSession(Setup("velopark", RaceDistance.M201, car.Clone(), car.Clone(), 0.3f, 3));
            RaceResult asleepResult = Drive(asleep, new TestDriver { reaction = 1.2f });

            Assert.IsTrue(sharpResult.playerWon, sharpResult.headline);
            Assert.IsFalse(asleepResult.playerWon, asleepResult.headline);
            Assert.Greater(asleepResult.marginSec, 0.3f);
            StringAssert.StartsWith("Derrota por", asleepResult.headline);
            StringAssert.StartsWith("Vitória por", sharpResult.headline);
            // O ET não inclui a reação: dormir na largada não muda o tempo de pista.
            Assert.AreEqual(sharpResult.Player.elapsedTime, asleepResult.Player.elapsedTime, 0.05f);
        }

        [Test]
        public void Breaking_IsADnf_AndLosesTheRace()
        {
            CarBuild risky = TestGarage.GolzeraTurbo(2.2f, false);
            bool sawBreak = false;
            for (int seed = 1; seed <= 12 && !sawBreak; seed++)
            {
                var session = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                    risky.Clone(), TestGarage.Build("voyageira_gl"), 0.5f, seed));
                var events = new List<RaceEvent>();
                session.EventRaised += events.Add;
                RaceResult result = Drive(session, new TestDriver());
                if (result.Player.foul != LaneFoul.Quebrou) continue;

                sawBreak = true;
                Assert.IsFalse(result.Player.finished);
                Assert.AreNotEqual(FailureType.None, result.Player.failure);
                Assert.Less(result.Player.failureDistanceM, RaceDistance.M201.Meters());
                Assert.IsFalse(result.playerWon);
                Assert.AreEqual(result.Player.failure, result.Player.wear.failure);
                Assert.IsTrue(events.Exists(e => e.type == RaceEventType.Broke && e.lane == 0));

                // O carro avisou antes de quebrar.
                int symptom = events.FindIndex(e => e.type == RaceEventType.Symptom && e.lane == 0);
                int broke = events.FindIndex(e => e.type == RaceEventType.Broke && e.lane == 0);
                Assert.GreaterOrEqual(symptom, 0, "Quebra sem sintoma antes");
                Assert.Less(symptom, broke);
                Assert.GreaterOrEqual(events[symptom].SymptomLevel, 1);
            }

            Assert.IsTrue(sawBreak, "Com 74% de risco, alguma das 12 puxadas tinha que quebrar");
        }

        [Test]
        public void LiftingAtTheFirstSymptom_SavesTheEngine()
        {
            CarBuild risky = TestGarage.GolzeraTurbo(2.2f, false);
            int brokeIgnoring = 0, brokeLifting = 0, warned = 0;
            for (int seed = 1; seed <= 30; seed++)
            {
                var ignoring = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                    risky.Clone(), TestGarage.Build("voyageira_gl"), 0.5f, seed));
                if (Drive(ignoring, new TestDriver()).Player.foul == LaneFoul.Quebrou) brokeIgnoring++;

                var lifting = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                    risky.Clone(), TestGarage.Build("voyageira_gl"), 0.5f, seed));
                RaceResult result = Drive(lifting, new TestDriver { liftOnSymptom = true });
                if (result.Player.foul == LaneFoul.Quebrou) brokeLifting++;
                if (lifting.Player.state.symptomLevel >= 1) warned++;
                if (lifting.Player.gaveUp)
                {
                    // Tirou o pé: perde a puxada, mas o carro para e a corrida acaba normalmente.
                    Assert.AreEqual(LaneFoul.Desistiu, result.Player.foul);
                    Assert.IsFalse(result.playerWon);
                    Assert.Less(lifting.Player.state.time, PhysicsConstants.MaxRunTimeSec - 1f);
                }
            }

            Assert.Greater(brokeIgnoring, 10, "A 2,2 bar com miolo original a maioria quebra");
            Assert.Greater(warned, brokeIgnoring / 2);
            Assert.Less(brokeLifting, brokeIgnoring / 3, "Tirar o pé no aviso tem que salvar a maior parte dos motores");
        }

        [Test]
        public void NitroAboveSafePressure_WarnsWhileStaging()
        {
            // Motor aspirado original com 250 cv de nitro: a dose vale mais "bar" do que o miolo aguenta.
            CarBuild big = TestGarage.Build("golzera_quadrado_ap", "cambio_forjado", "embreagem_ceramica", "nitro_placa_250");
            big.tune.nitroShotPct = 100f;
            var risky = new DragRaceSession(Setup("velopark", RaceDistance.M201, big, TestGarage.Build("voyageira_gl")));
            var events = new List<RaceEvent>();
            risky.EventRaised += events.Add;
            Drive(risky, new TestDriver());
            Assert.IsTrue(risky.Player.NitroOverSafe);
            int warning = events.FindIndex(e => e.type == RaceEventType.NitroOverSafe);
            int launched = events.FindIndex(e => e.type == RaceEventType.Launched && e.lane == 0);
            Assert.GreaterOrEqual(warning, 0, "Nitro acima da pressão segura tem que avisar no alinhamento");
            Assert.Less(warning, launched, "O aviso vem antes da largada");
            Assert.AreEqual(1, events.FindAll(e => e.type == RaceEventType.NitroOverSafe).Count, "Avisa uma vez só");
            Assert.Greater(events[warning].value, (int)(risky.Player.spec.safeBoostBar * 100f));

            // Dose pequena cabe na pressão segura: nada de aviso.
            CarBuild small = TestGarage.Build("golzera_quadrado_ap", "cambio_forjado", "embreagem_ceramica", "nitro_seco_75");
            small.tune.nitroShotPct = 50f;
            var safe = new DragRaceSession(Setup("velopark", RaceDistance.M201, small, TestGarage.Build("voyageira_gl")));
            var safeEvents = new List<RaceEvent>();
            safe.EventRaised += safeEvents.Add;
            Drive(safe, new TestDriver());
            Assert.IsFalse(safe.Player.NitroOverSafe);
            Assert.IsFalse(safeEvents.Exists(e => e.type == RaceEventType.NitroOverSafe));
        }

        [Test]
        public void LaunchBoostAboveSafe_WarnsWhileStaging()
        {
            // Miolo original aguenta 1,2 bar; o two-step enche a turbina acima disso parado na linha.
            var risky = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                TestGarage.GolzeraTurbo(1.8f, false), TestGarage.Build("voyageira_gl")));
            var events = new List<RaceEvent>();
            risky.EventRaised += events.Add;
            float boostAtWarning = -1f;
            risky.EventRaised += e =>
            {
                if (e.type == RaceEventType.LaunchBoostOverSafe) boostAtWarning = risky.Player.BoostBar;
            };
            Drive(risky, new TestDriver());

            int warning = events.FindIndex(e => e.type == RaceEventType.LaunchBoostOverSafe);
            int launched = events.FindIndex(e => e.type == RaceEventType.Launched && e.lane == 0);
            Assert.GreaterOrEqual(warning, 0, "Pressão acima da segura no alinhamento tem que avisar");
            Assert.Less(warning, launched, "O aviso vem antes da largada");
            Assert.AreEqual(0, events[warning].lane);
            Assert.AreEqual(1, events.FindAll(e => e.type == RaceEventType.LaunchBoostOverSafe).Count, "Avisa uma vez só");
            Assert.Greater(boostAtWarning, risky.Player.spec.safeBoostBar);

            // Forjado aguenta a mesma pressão: nada de aviso.
            var safe = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                TestGarage.GolzeraTurbo(1.8f, true), TestGarage.Build("voyageira_gl")));
            var safeEvents = new List<RaceEvent>();
            safe.EventRaised += safeEvents.Add;
            Drive(safe, new TestDriver());
            Assert.IsFalse(safeEvents.Exists(e => e.type == RaceEventType.LaunchBoostOverSafe));
        }

        [Test]
        public void NeverLaunching_ForfeitsTheRace()
        {
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                TestGarage.Build("kadettao_gsi"), TestGarage.Build("voyageira_gl")));
            RaceResult result = Drive(session, new TestDriver { launch = false });

            Assert.AreEqual(LaneFoul.NaoLargou, result.Player.foul);
            Assert.IsFalse(result.Player.launched);
            Assert.IsFalse(result.playerWon);
            Assert.IsTrue(result.Opponent.finished);
        }

        [Test]
        public void HeadStartDeal_OnlyAppliesOnNoPrep()
        {
            CarBuild car = TestGarage.Build("kadettao_gsi");

            RaceSetup noPrep = Setup("reta_011", RaceDistance.M201, car.Clone(), car.Clone(), 0.9f, 5);
            noPrep.playerHeadStartM = 40f;
            var session = new DragRaceSession(noPrep);
            Assert.AreEqual(40f, session.Player.headStartM, 0f);
            Assert.AreEqual(40f + RaceConstants.BurnoutBoxM, session.Player.TrackPositionM, 0.001f);
            RaceResult result = Drive(session, new TestDriver { reaction = 0.3f });
            Assert.IsTrue(result.playerWon, "40 m de vantagem com carros iguais: " + result.headline);

            RaceSetup official = Setup("velopark", RaceDistance.M201, car.Clone(), car.Clone(), 0.9f, 5);
            official.playerHeadStartM = 40f;
            Assert.AreEqual(0f, new DragRaceSession(official).Player.headStartM, 0f);
        }

        // --------------------------------------------- frenagem e paraquedas

        [Test]
        public void InstalledParachute_OpensByItself_AfterTheFinishLine()
        {
            CarBuild withChuteBuild = Bolido();
            Assert.IsTrue(TestGarage.InstallAll(withChuteBuild, "paraquedas_arrancada"));
            // O paraquedas pesa: a embreagem deslizante é acertada de novo para o peso novo.
            BuildPresets.TuneClutch(withChuteBuild, TestGarage.Velopark, RaceDistance.M402);
            var withChute = new DragRaceSession(Setup("velopark", RaceDistance.M402, withChuteBuild, TestGarage.Build("kadettao_gsi")));
            var events = new List<RaceEvent>();
            withChute.EventRaised += events.Add;
            RaceResult clean = Drive(withChute, new TestDriver());

            Assert.Greater(clean.Player.trapSpeedKmh, 240f);
            Assert.IsTrue(clean.Player.parachuteRequired);
            Assert.IsTrue(clean.Player.parachuteDeployed, "O piloto não apertou nada: o paraquedas abre sozinho");
            Assert.AreEqual(LaneFoul.None, clean.Player.foul);
            Assert.IsTrue(clean.playerWon, clean.headline);
            Assert.Greater(clean.Player.wear.wearBySlot[(int)PartSlot.Paraquedas], 0f, "Abrir o paraquedas gasta a peça");
            RaceEvent crossed = events.Find(e => e.type == RaceEventType.CrossedFinish && e.lane == 0);
            Assert.IsTrue(events.IndexOf(crossed) < events.FindIndex(e => e.type == RaceEventType.ParachuteOpened && e.lane == 0),
                "Só abre depois de cruzar a linha");
        }

        [Test]
        public void FastCarWithoutParachute_CannotOpenOne_AndIsDisqualified()
        {
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M402, Bolido(), TestGarage.Build("kadettao_gsi")));
            Assert.IsFalse(session.Player.spec.hasParachute);
            RaceResult dirty = Drive(session, new TestDriver());

            Assert.IsTrue(dirty.Player.parachuteRequired);
            Assert.IsFalse(dirty.Player.parachuteDeployed, "Sem a peça não existe paraquedas para abrir");
            Assert.That(dirty.Player.foul, Is.EqualTo(LaneFoul.SemParaquedas).Or.EqualTo(LaneFoul.PassouDaAreaDeEscape));
            Assert.IsFalse(dirty.playerWon, "Cruzou na frente, mas a puxada foi invalidada");
            Assert.Less(session.Lanes[0].finishClock, session.Lanes[1].finishClock);
        }

        [Test]
        public void AfterTheLaunch_ThrottleAndBrakeAreAutomatic()
        {
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M201, TestGarage.Build("kadettao_gsi"), null));
            var driver = new TestDriver();
            bool sawRunning = false;
            bool sawBraking = false;
            for (int i = 0; i < 120 * 240 && !session.IsFinished; i++)
            {
                PlayerCommand cmd = driver.Command(session);
                RaceLane lane = session.Player;
                // O piloto "tira o pé" o tempo todo depois de largar: não muda nada.
                bool running = lane.stage == LaneStage.Running;
                if (running) cmd.throttle = 0f;
                bool crossedBefore = running && lane.state.finished;
                session.Tick(cmd);
                if (!running || lane.stage != LaneStage.Running) continue;

                if (!crossedBefore)
                {
                    sawRunning = true;
                    Assert.AreEqual(1f, lane.lastInput.throttle, 0f);
                    Assert.AreEqual(0f, lane.lastInput.brake, 0f);
                }
                else
                {
                    sawBraking = true;
                    Assert.AreEqual(0f, lane.lastInput.throttle, 0f);
                    Assert.AreEqual(1f, lane.lastInput.brake, 0f);
                }
            }

            Assert.IsTrue(sawRunning && sawBraking);
            Assert.AreEqual(LaneFoul.None, session.Result.Player.foul);
            Assert.IsTrue(session.Result.Player.finished);
            Assert.Less(session.Player.state.distanceM - session.RaceDistanceM, session.ShutdownLengthM,
                "Freou sozinho dentro da área de escape");
        }

        [Test]
        public void SlowCar_StopsOnTheBrakes_WithoutNeedingTheParachute()
        {
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M402, TestGarage.Build("fusqueta_1600"), null));
            RaceResult result = Drive(session, new TestDriver());

            Assert.IsFalse(result.Player.parachuteRequired);
            Assert.AreEqual(LaneFoul.None, result.Player.foul);
            Assert.IsTrue(result.playerWon);
            Assert.Less(session.Player.state.distanceM - session.RaceDistanceM, session.ShutdownLengthM);
        }

        // ------------------------------------------------------- outras regras

        [Test]
        public void AutoShift_ChangesGearsForThePlayer()
        {
            RaceSetup setup = Setup("velopark", RaceDistance.M201, TestGarage.Build("kadettao_gsi"), null);
            setup.autoShift = true;
            var auto = new DragRaceSession(setup);
            RaceResult autoResult = Drive(auto, new TestDriver { shift = false });

            var manual = new DragRaceSession(Setup("velopark", RaceDistance.M201, TestGarage.Build("kadettao_gsi"), null));
            RaceResult stuckInFirst = Drive(manual, new TestDriver { shift = false });

            Assert.Greater(auto.Player.Gear, 2);
            Assert.AreEqual(1, manual.Player.Gear);
            Assert.Less(autoResult.Player.elapsedTime, stuckInFirst.Player.elapsedTime - 1.5f);
        }

        [Test]
        public void SameSeedAndSameInputs_GiveTheSameRace()
        {
            RaceResult a = Drive(new DragRaceSession(Setup("interlagos", RaceDistance.M402,
                TestGarage.GolzeraTurbo(1.8f, false), TestGarage.Build("kadettao_gsi"), 0.7f, 42)), new TestDriver());
            RaceResult b = Drive(new DragRaceSession(Setup("interlagos", RaceDistance.M402,
                TestGarage.GolzeraTurbo(1.8f, false), TestGarage.Build("kadettao_gsi"), 0.7f, 42)), new TestDriver());

            Assert.AreEqual(a.winnerLane, b.winnerLane);
            Assert.AreEqual(a.Player.foul, b.Player.foul);
            Assert.AreEqual(a.Player.elapsedTime, b.Player.elapsedTime, 0f);
            Assert.AreEqual(a.Opponent.elapsedTime, b.Opponent.elapsedTime, 0f);
            Assert.AreEqual(a.Opponent.reactionTime, b.Opponent.reactionTime, 0f);
            Assert.AreEqual(a.headline, b.headline);
        }

        [Test]
        public void PlayersRun_IsLogged_FromTheTwoStepToTheFinish()
        {
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M402, TestGarage.GolzeraTurbo(1.6f, true),
                TestGarage.Build("kadettao_gsi")));
            RaceResult result = Drive(session, new TestDriver());

            RunLog log = session.PlayerLog;
            Assert.IsNotNull(log);
            Assert.IsFalse(log.simulated);
            Assert.AreEqual(result.Player.finished, log.finished);
            Assert.AreEqual(result.Player.elapsedTime, log.elapsedTime, 0.0006f); // o resultado é em milésimos
            Assert.AreEqual(result.Player.time60ft, log.time60ft, 0.0001f);
            Assert.Less(log.StartTime, 0f, "Grava o alinhamento");
            Assert.Greater(log.EndTime, log.elapsedTime, "Continua um pouco depois da chegada");
            Assert.Greater(log.Count, 300);
        }

        [Test]
        public void RunToEnd_SkipsTheWait_WhenThePlayerAlreadyStopped()
        {
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                TestGarage.Build("kadettao_gsi"), TestGarage.Build("voyageira_gl")));
            var driver = new TestDriver();
            for (int i = 0; i < 120 * 120 && session.Player.stage != LaneStage.Done; i++)
                session.Tick(driver.Command(session));
            Assert.AreEqual(LaneStage.Done, session.Player.stage);

            session.RunToEnd();
            Assert.IsTrue(session.IsFinished);
            Assert.AreEqual(LaneFoul.None, session.Result.Player.foul, "Pular a espera não é desistir");
            Assert.IsFalse(session.Result.Player.gaveUp);
            Assert.IsTrue(session.Result.Player.finished);
        }

        [Test]
        public void GiveUp_AfterTheLaunch_LiftsOff_AndLoses()
        {
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                TestGarage.Build("kadettao_gsi"), TestGarage.Build("voyageira_gl")));
            var driver = new TestDriver();
            for (int i = 0; i < 120 * 60 && session.Phase != RacePhase.Running; i++)
                session.Tick(driver.Command(session));
            Assert.AreEqual(RacePhase.Running, session.Phase);

            session.GiveUp();
            Assert.IsTrue(session.IsFinished);
            Assert.IsTrue(session.Result.Player.launched);
            Assert.IsFalse(session.Result.Player.finished, "Desistiu: tira o pé e não chega");
            Assert.Less(session.Player.state.distanceM, session.RaceDistanceM);
            Assert.AreEqual(LaneFoul.Desistiu, session.Result.Player.foul);
            Assert.IsTrue(session.Result.Player.gaveUp);
            Assert.IsFalse(session.Result.playerWon);
            StringAssert.Contains("desistiu", session.Result.headline);
        }

        [Test]
        public void GiveUp_AfterCrossingTheLine_StillLoses()
        {
            // Carro bem mais forte: cruzaria na frente, mas desiste antes de o adversário chegar.
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                TestGarage.GolzeraTurbo(1.0f, true, "pneu_slick"), TestGarage.Build("fusqueta_1600")));
            var driver = new TestDriver();
            for (int i = 0; i < 120 * 60 && !(session.Player.state != null && session.Player.state.finished); i++)
                session.Tick(driver.Command(session));
            Assert.IsTrue(session.Player.state.finished);
            Assert.IsFalse(session.Opponent.state != null && session.Opponent.state.finished);

            session.GiveUp();
            Assert.IsTrue(session.IsFinished);
            Assert.IsFalse(session.Result.Player.finished);
            Assert.AreEqual(LaneFoul.Desistiu, session.Result.Player.foul);
            Assert.AreEqual(1, session.Result.winnerLane);
            Assert.IsFalse(session.Result.playerWon);
        }

        [Test]
        public void GiveUp_InTheBurnout_FinishesTheRace()
        {
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                TestGarage.Build("kadettao_gsi"), TestGarage.Build("voyageira_gl")));
            var driver = new TestDriver { burnoutTemp = 0.99f };
            for (int i = 0; i < 120; i++)
                session.Tick(driver.Command(session));
            Assert.AreEqual(RacePhase.Burnout, session.Phase);
            Assert.AreEqual(LaneStage.Burnout, session.Player.stage);

            session.GiveUp();
            AssertForfeitedWithoutLaunching(session);
        }

        [Test]
        public void GiveUp_AtThePreStage_FinishesTheRace()
        {
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                TestGarage.Build("kadettao_gsi"), TestGarage.Build("voyageira_gl")));
            var driver = new TestDriver { stage = false };
            // Espera o adversário alinhar: é o caso em que só falta o jogador.
            for (int i = 0; i < 120 * 60 && session.Opponent.stage != LaneStage.Staged; i++)
                session.Tick(driver.Command(session));
            Assert.AreEqual(RacePhase.Staging, session.Phase);
            Assert.AreEqual(LaneStage.PreStaged, session.Player.stage);
            Assert.AreEqual(LaneStage.Staged, session.Opponent.stage);

            session.GiveUp();
            AssertForfeitedWithoutLaunching(session);
        }

        [Test]
        public void GiveUp_OnTheTree_FinishesTheRace_WithoutLaunching()
        {
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                TestGarage.Build("kadettao_gsi"), TestGarage.Build("voyageira_gl")));
            var driver = new TestDriver { launch = false };
            for (int i = 0; i < 120 * 60 && session.Phase != RacePhase.Tree; i++)
                session.Tick(driver.Command(session));
            Assert.AreEqual(RacePhase.Tree, session.Phase);
            Assert.IsFalse(session.Tree.IsGreen);

            session.GiveUp();
            AssertForfeitedWithoutLaunching(session);
        }

        [Test]
        public void GivingUp_NeverWins_EvenWhenTheRivalRedLights()
        {
            int rivalRedLights = 0;
            for (int seed = 1; seed <= 150; seed++)
            {
                var session = new DragRaceSession(Setup("velopark", RaceDistance.M201,
                    TestGarage.Build("kadettao_gsi"), TestGarage.Build("voyageira_gl"), 0.8f, seed));
                session.GiveUp();
                RaceResult result = session.Result;

                Assert.IsTrue(session.IsFinished);
                Assert.IsFalse(result.Player.launched);
                Assert.IsFalse(result.playerWon, "Quem desiste nunca vence (semente " + seed + "): " + result.headline);
                if (!result.Opponent.redLight)
                {
                    Assert.AreEqual(1, result.winnerLane);
                    continue;
                }

                rivalRedLights++;
                Assert.AreEqual(-1, result.winnerLane, "O adversário queimou e o jogador não correu: ninguém leva");
                StringAssert.StartsWith("Sem vencedor", result.headline);
            }

            Assert.Greater(rivalRedLights, 0, "Alguma das 150 sementes tinha que ter o adversário queimando");
        }

        [Test]
        public void NobodyLaunching_HasNoWinner()
        {
            RaceSetup setup = Setup("velopark", RaceDistance.M201,
                TestGarage.Build("kadettao_gsi"), TestGarage.Build("voyageira_gl"));
            // O adversário "dorme" na linha: reação maior que o prazo para largar.
            setup.opponentDriver.reactionTimeSec = RaceConstants.NoLaunchTimeoutSec + 5f;
            var session = new DragRaceSession(setup);
            RaceResult result = Drive(session, new TestDriver { launch = false });

            Assert.IsFalse(result.Player.launched);
            Assert.IsFalse(result.Opponent.launched);
            Assert.AreEqual(-1, result.winnerLane);
            Assert.IsFalse(result.playerWon);
        }

        private static void AssertForfeitedWithoutLaunching(DragRaceSession session)
        {
            Assert.IsTrue(session.IsFinished, "Uma chamada de GiveUp tem que terminar a corrida (fase " + session.Phase + ")");
            Assert.IsFalse(session.Result.Player.launched);
            Assert.IsTrue(session.Result.Player.gaveUp);
            Assert.AreEqual(LaneFoul.Desistiu, session.Result.Player.foul);
            Assert.IsFalse(session.Result.Player.redLight);
            Assert.IsTrue(session.Result.Opponent.finished);
            Assert.IsFalse(session.Result.playerWon);
            Assert.AreEqual(1, session.Result.winnerLane);
        }

        [Test]
        public void Setup_Validate_RefusesAllWheelDriveOnOfficialTracks()
        {
            string reason;
            RaceSetup official = Setup("velopark", RaceDistance.M201, TestGarage.Build("lancerao_evo"), null);
            Assert.IsFalse(official.Validate(out reason));
            StringAssert.Contains("No Prep", reason);

            RaceSetup noPrep = Setup("reta_011", RaceDistance.M201, TestGarage.Build("lancerao_evo"), null);
            Assert.IsTrue(noPrep.Validate(out reason), reason);

            RaceSetup tooLong = Setup("reta_011", RaceDistance.M402, TestGarage.Build("lancerao_evo"), null);
            Assert.IsFalse(tooLong.Validate(out reason));
        }

        [Test]
        public void LaneReadouts_FeedTheHud()
        {
            var session = new DragRaceSession(Setup("velopark", RaceDistance.M201, TestGarage.GolzeraTurbo(1.2f, true), null));
            var driver = new TestDriver();
            RaceLane lane = session.Player;

            bool sawSmokeInBurnout = false;
            bool sawShiftLight = false;
            bool sawTwoStep = false;
            float maxBoostStaged = 0f;
            for (int i = 0; i < 120 * 240 && !session.IsFinished; i++)
            {
                session.Tick(driver.Command(session));
                if (lane.stage == LaneStage.Burnout && lane.Smoke > 0.5f) sawSmokeInBurnout = true;
                if (lane.stage == LaneStage.Staged)
                {
                    if (lane.state.twoStepActive) sawTwoStep = true;
                    if (lane.BoostBar > maxBoostStaged) maxBoostStaged = lane.BoostBar;
                }

                if (lane.ShiftLight) sawShiftLight = true;
                Assert.That(lane.ShiftProgress, Is.InRange(0f, 1f));
            }

            Assert.IsTrue(sawSmokeInBurnout);
            Assert.IsTrue(sawTwoStep, "Segurando o acelerador alinhado, o two-step segura o giro");
            Assert.Greater(maxBoostStaged, 0.3f, "O two-step enche a turbina antes da largada");
            Assert.IsTrue(sawShiftLight);
            Assert.IsTrue(lane.TireInIdealZone || lane.tireTemp01 > 0.3f);
        }
    }
}
