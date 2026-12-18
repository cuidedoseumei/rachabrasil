using System.Collections.Generic;
using NUnit.Framework;
using RachaBrasil.Data;
using RachaBrasil.Physics;
using RachaBrasil.Race;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// O tutorial da primeira corrida: a corrida montada e os passos, com um "aluno" que faz o que a
    /// tela pede (e só continua os cartões quando a corrida está parada).
    /// </summary>
    [TestFixture]
    public class RaceTutorialTests
    {
        /// <summary>O aluno: esquenta o pneu até a Zona Ideal, alinha, solta no verde e troca na luz.</summary>
        private static PlayerCommand Student(DragRaceSession session, bool releaseEarly)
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
                    ChristmasTree tree = session.Tree;
                    bool release = releaseEarly ? tree.IsActive && tree.Amber1 : tree.IsGreen && tree.TimeSinceGreen >= 0.2f;
                    cmd.clutchHeld = !release;
                    cmd.throttle = 0.6f;
                    break;
                case LaneStage.Running:
                    cmd.shiftUp = lane.ShiftLight;
                    break;
            }

            return cmd;
        }

        /// <summary>Corre a corrida do tutorial inteira e devolve os passos por onde passou, em ordem.</summary>
        private static List<TutorialStep> Play(DragRaceSession session, RaceTutorial tutorial, bool releaseEarly)
        {
            var steps = new List<TutorialStep> { tutorial.Step };
            for (int i = 0; i < 120 * 240 && tutorial.Step != TutorialStep.Done; i++)
            {
                if (tutorial.WantsPause)
                {
                    // Corrida parada: nada anda enquanto o jogador lê; o "entendi" continua.
                    float clock = session.Clock;
                    tutorial.Observe(session);
                    Assert.AreEqual(clock, session.Clock, "Com o cartão aberto a corrida não anda");
                    tutorial.Continue();
                }
                else
                {
                    session.Tick(Student(session, releaseEarly));
                    tutorial.Observe(session);
                }

                if (steps[steps.Count - 1] != tutorial.Step) steps.Add(tutorial.Step);
            }

            return steps;
        }

        [Test]
        public void Setup_IsTheFusquetaAgainstANoviceAtVelopark_ManualShiftAndFullTree()
        {
            RaceSetup setup = RaceTutorial.CreateSetup(TestGarage.Database, 11);
            string reason;
            Assert.IsTrue(setup.Validate(out reason), reason);
            Assert.AreEqual(RaceTutorial.TrackId, setup.track.id);
            Assert.AreEqual(RaceDistance.M201, setup.distance);
            Assert.AreEqual(RaceTutorial.PlayerCarId, setup.playerBuild.car.id);
            Assert.IsFalse(setup.IsSolo, "O tutorial é uma corrida contra alguém");
            Assert.IsFalse(setup.autoShift, "No tutorial o jogador aprende a trocar");
            Assert.AreEqual(TreeMode.Completo, setup.treeMode);
            Assert.IsFalse(setup.AppliesWear, "O tutorial não gasta nada");
        }

        [Test]
        public void Tutorial_WalksThroughEveryStep_InOrder()
        {
            var session = new DragRaceSession(RaceTutorial.CreateSetup(TestGarage.Database, 3));
            var tutorial = new RaceTutorial();
            List<TutorialStep> steps = Play(session, tutorial, false);

            CollectionAssert.AreEqual(new[]
            {
                TutorialStep.Intro, TutorialStep.BurnoutTips, TutorialStep.Burnout, TutorialStep.Rolling,
                TutorialStep.StagingTips, TutorialStep.Staging, TutorialStep.Launch, TutorialStep.Run,
                TutorialStep.ShiftTips, TutorialStep.Shifting, TutorialStep.Braking, TutorialStep.Done
            }, steps);
            Assert.IsTrue(session.IsFinished);
            Assert.IsFalse(session.Player.redLight);
            Assert.Greater(session.Player.Gear, 1, "O aluno trocou de marcha");
        }

        [Test]
        public void Restart_SkipsTheIntroAndThePauses()
        {
            var session = new DragRaceSession(RaceTutorial.CreateSetup(TestGarage.Database, 5));
            var tutorial = new RaceTutorial();
            tutorial.Restart();
            List<TutorialStep> steps = Play(session, tutorial, false);

            Assert.AreEqual(TutorialStep.Burnout, steps[0]);
            CollectionAssert.DoesNotContain(steps, TutorialStep.Intro);
            CollectionAssert.DoesNotContain(steps, TutorialStep.StagingTips);
            CollectionAssert.DoesNotContain(steps, TutorialStep.ShiftTips);
            Assert.AreEqual(TutorialStep.Done, steps[steps.Count - 1]);
        }

        [Test]
        public void ReleasingBeforeTheGreen_GoesStraightToBraking_AndEnds()
        {
            var session = new DragRaceSession(RaceTutorial.CreateSetup(TestGarage.Database, 9));
            var tutorial = new RaceTutorial();
            List<TutorialStep> steps = Play(session, tutorial, true);

            Assert.IsTrue(session.Player.redLight, "Soltou no primeiro amarelo: queimou");
            CollectionAssert.DoesNotContain(steps, TutorialStep.ShiftTips, "Queimou: não há troca para ensinar");
            Assert.AreEqual(TutorialStep.Done, steps[steps.Count - 1]);
        }
    }
}
