using System;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Race
{
    /// <summary>
    /// A corrida inteira, do burnout à parada, sem depender de cena: é uma máquina de estados que
    /// anda em passo fixo (<see cref="PhysicsConstants.FixedDt"/>). O <c>DragRaceManager</c>
    /// só entrega os comandos do jogador a cada passo e avisa a tela do que aconteceu.
    ///
    /// Fases (vistas pelo jogador):
    ///   1. Burnout   — segurar o acelerador até a Zona Ideal de temperatura.
    ///   2. Staging   — o carro rola até o Pre-Stage; segurar o freio/embreagem acende o Stage.
    ///      Tree      — com os dois alinhados o pinheirinho arma; SOLTAR o freio/embreagem larga.
    ///   3. Running   — o acelerador vai a 100% sozinho; o jogador só troca as marchas.
    ///   4. Shutdown  — freio e paraquedas (se instalado) automáticos depois da linha.
    ///
    /// Cada carro percorre o ritual no seu ritmo (<see cref="LaneStage"/>); a fase da corrida
    /// acompanha o carro do jogador.
    /// </summary>
    public sealed partial class DragRaceSession
    {
        private readonly System.Random random;
        private readonly GhostRecorder[] recorders = new GhostRecorder[2];
        private readonly GhostTrace[] ghosts = new GhostTrace[2];
        private RunLogger playerLogger;
        private float greenClock = -1f;
        private bool anyRedLight;

        public RaceSetup Setup { get; private set; }
        public RacePhase Phase { get; private set; }
        public ChristmasTree Tree { get; private set; }
        /// <summary>Índice 0 = jogador; índice 1 = adversário (se houver).</summary>
        public RaceLane[] Lanes { get; private set; }
        public RaceResult Result { get; private set; }
        /// <summary>
        /// Gravação da puxada do jogador (o "fantasma"), disponível quando a corrida termina.
        /// Nula se o jogador não chegou a largar.
        /// </summary>
        public GhostTrace PlayerGhost
        {
            get { return ghosts[0]; }
        }

        /// <summary>
        /// Datalogger da puxada do jogador: giro, pressão, lambda, ponto, patinação... do alinhamento
        /// até logo depois da chegada. Nulo se o jogador não chegou a largar.
        /// </summary>
        public RunLog PlayerLog { get; private set; }

        /// <summary>Gravação da pista pedida (a IA também é gravada: é assim que nascem os fantasmas de exemplo).</summary>
        public GhostTrace GetGhost(int lane)
        {
            return lane >= 0 && lane < ghosts.Length ? ghosts[lane] : null;
        }

        /// <summary>Tempo desde o início da corrida (s).</summary>
        public float Clock { get; private set; }
        /// <summary>Tempo dentro da fase atual (s).</summary>
        public float PhaseClock { get; private set; }

        public float RaceDistanceM { get; private set; }
        public float ShutdownLengthM { get; private set; }
        /// <summary>Queimar a largada desclassifica, no pinheirinho e na lanterna.</summary>
        public bool RedLightDisqualifies { get; private set; }
        /// <summary>Faltas depois da chegada (paraquedas, área de escape) desclassificam (pista oficial).</summary>
        public bool ShutdownRulesEnforced { get; private set; }

        public event Action<RacePhase> PhaseChanged;
        public event Action<RaceEvent> EventRaised;

        public RaceLane Player
        {
            get { return Lanes[0]; }
        }

        public RaceLane Opponent
        {
            get { return Lanes.Length > 1 ? Lanes[1] : null; }
        }

        public bool IsFinished
        {
            get { return Phase == RacePhase.Finished; }
        }

        public DragRaceSession(RaceSetup setup)
        {
            if (setup == null) throw new ArgumentNullException("setup");
            if (setup.track == null) throw new ArgumentException("RaceSetup sem pista.");
            if (setup.playerBuild == null) throw new ArgumentException("RaceSetup sem carro do jogador.");

            Setup = setup;
            random = new System.Random(setup.seed * 7919 + 104729);
            Tree = new ChristmasTree(setup.treeMode);
            RaceDistanceM = setup.distance.Meters();
            ShutdownLengthM = setup.track.GetShutdownLengthM(setup.distance);
            RedLightDisqualifies = setup.track.redLightDisqualifies;
            ShutdownRulesEnforced = setup.track.enforcesCategories;
            Phase = RacePhase.Burnout;

            bool allowDeal = !setup.track.enforcesCategories;
            Lanes = new RaceLane[setup.IsSolo ? 1 : 2];
            Lanes[0] = CreateLane(0, true, setup.playerName, setup.playerBuild, null,
                allowDeal ? setup.playerHeadStartM : 0f, null);
            if (!setup.IsSolo && setup.liveOpponent != null)
            {
                Lanes[1] = CreateLiveLane(setup.liveOpponent);
            }
            else if (!setup.IsSolo)
            {
                GhostTrace ghost = setup.opponentGhost != null && setup.opponentGhost.IsValid ? setup.opponentGhost : null;
                DriverProfile driver = ghost != null
                    ? DriverProfile.Ideal()
                    : (setup.opponentDriver ?? DriverProfile.FromSkill(0.5f));
                Lanes[1] = CreateLane(1, false, setup.opponentName, setup.opponentBuild, driver,
                    allowDeal && ghost == null ? setup.opponentHeadStartM : 0f, ghost);
            }
        }

        private RaceLane CreateLane(int index, bool isPlayer, string name, CarBuild build, DriverProfile driver,
            float headStart, GhostTrace ghost)
        {
            var lane = new RaceLane
            {
                index = index,
                isPlayer = isPlayer,
                driverName = name,
                build = build,
                driver = driver,
                ghost = ghost,
                spec = CarPhysicsCalculator.BuildSpec(build, Setup.track),
                headStartM = Mathf.Clamp(headStart, 0f, RaceDistanceM * 0.5f)
            };
            lane.burnoutRpm = lane.spec.idleRpm;

            if (!isPlayer)
            {
                VehicleSpec s = lane.spec;
                float zoneMid = (s.tireOptTempMin + s.tireOptTempMax) * 0.5f;
                float zoneHalf = (s.tireOptTempMax - s.tireOptTempMin) * 0.5f;
                // Piloto fraco erra mais o ponto do burnout (para os dois lados).
                float error = (1f - Mathf.Clamp01(driver.throttleControl)) * 1.6f * zoneHalf * Signed();
                lane.aiBurnoutTarget = Mathf.Clamp(zoneMid + zoneHalf * 0.35f + error, 0.08f, 0.98f);
                // O fantasma repete o burnout que fez na puxada gravada.
                if (ghost != null) lane.aiBurnoutTarget = Mathf.Clamp(ghost.tireTempAtLaunch, 0.08f, 0.98f);
                lane.aiStageDelay = 0.5f + 1.0f * (float)random.NextDouble();

                // A IA "acerta" o próprio giro de largada.
                float launchRpm = driver.launchRpm;
                if (launchRpm <= 0f && s.hasTwoStep && driver.optimizeLaunch && ghost == null)
                    launchRpm = ChooseAiLaunch(s, driver, lane.aiBurnoutTarget);
                else if (launchRpm <= 0f)
                    launchRpm = s.hasTwoStep && !driver.optimizeLaunch
                        ? s.twoStepRpm
                        : CarPhysicsCalculator.FindBestLaunchRpm(s, driver, lane.aiBurnoutTarget);
                lane.aiLaunchRpm = launchRpm;
                if (s.hasTwoStep) s.twoStepRpm = Mathf.Clamp(launchRpm, s.idleRpm + 600f, s.revLimitRpm - 200f);
            }

            return lane;
        }

        /// <summary>
        /// Rival com two-step: fica com o giro do acerto dele ou o da busca rápida (o que fizer a
        /// puxada mais rápida com o pneu do burnout) e, se largar sem two-step for melhor, desliga.
        /// </summary>
        private float ChooseAiLaunch(VehicleSpec s, DriverProfile driver, float tireTemp01)
        {
            float tuned = s.twoStepRpm;
            float probe = CarPhysicsCalculator.FindBestLaunchRpm(s, driver, tireTemp01);
            float launchRpm = CarPhysicsCalculator.SafeLaunchRunTime(s, driver, Setup.distance, tireTemp01, probe) <
                              CarPhysicsCalculator.SafeLaunchRunTime(s, driver, Setup.distance, tireTemp01, tuned)
                ? probe
                : tuned;

            float noTwoStepRpm, gain;
            if (CarPhysicsCalculator.LaunchesBetterWithoutTwoStep(s, driver, Setup.distance, tireTemp01, launchRpm,
                    RaceConstants.AiTwoStepOffMinGainSec, out noTwoStepRpm, out gain))
            {
                s.hasTwoStep = false;
                return noTwoStepRpm;
            }

            return launchRpm;
        }

        // =====================================================================
        //  PASSO
        // =====================================================================

        /// <summary>Avança a corrida um passo fixo com os comandos do jogador.</summary>
        public void Tick(PlayerCommand command)
        {
            if (Phase == RacePhase.Finished) return;

            float dt = PhysicsConstants.FixedDt;
            Clock += dt;
            PhaseClock += dt;

            if (Tree.Tick(dt))
            {
                greenClock = Clock;
                Raise(RaceEventType.Green, -1);
            }

            for (int i = 0; i < Lanes.Length; i++)
                UpdateLane(Lanes[i], command, dt);

            TryActivateTree();
            if (IsLive) PublishLive();
            UpdatePhase();
        }

        /// <summary>
        /// Roda o resto da corrida de uma vez, com o jogador sem tocar em nada. Serve para pular a
        /// espera quando o jogador já parou e o adversário ainda está na pista (e é o que
        /// <see cref="GiveUp"/> usa).
        ///
        /// O freio/embreagem fica seguro (<c>clutchHeld</c>): quem ainda não largou alinha, o
        /// pinheirinho arma, o carro não sai e leva "não largou"
        /// (<see cref="RaceConstants.NoLaunchTimeoutSec"/> depois do verde). Sem isso o carro nunca
        /// entraria no Stage e a corrida não acabaria.
        /// </summary>
        public void RunToEnd(int maxSteps = 120 * 180)
        {
            var idle = new PlayerCommand { clutchHeld = true };
            for (int i = 0; i < maxSteps && Phase != RacePhase.Finished; i++)
                Tick(idle);
        }

        /// <summary>
        /// O jogador desiste: o carro dele tira o pé (ou nem larga), a corrida roda até o fim e a
        /// puxada dele não vale — perde sempre, mesmo que o adversário erre.
        /// </summary>
        public void GiveUp()
        {
            if (Phase == RacePhase.Finished) return;
            Player.gaveUp = true;
            RunToEnd();
        }

        private void UpdateLane(RaceLane lane, PlayerCommand command, float dt)
        {
            if (lane.live != null)
            {
                UpdateLiveLane(lane, dt);
                return;
            }

            switch (lane.stage)
            {
                case LaneStage.Burnout:
                    UpdateBurnout(lane, command, dt);
                    break;
                case LaneStage.RollingToLine:
                    UpdateRolling(lane, dt);
                    break;
                case LaneStage.PreStaged:
                    UpdatePreStaged(lane, command, dt);
                    break;
                case LaneStage.Staged:
                    UpdateStaged(lane, command, dt);
                    break;
                case LaneStage.Running:
                    UpdateRunning(lane, command, dt);
                    break;
            }
        }

        // ------------------------------------------------------------ fase 1

        private void UpdateBurnout(RaceLane lane, PlayerCommand command, float dt)
        {
            VehicleSpec s = lane.spec;
            float throttle = lane.isPlayer
                ? Mathf.Clamp01(command.throttle)
                : (lane.tireTemp01 < lane.aiBurnoutTarget ? 1f : 0f);

            lane.burnoutTime += dt;
            lane.burnoutThrottle = throttle;
            lane.tireTemp01 = CarPhysicsCalculator.UpdateBurnoutTemp(s, lane.tireTemp01, throttle, dt,
                ref lane.burnoutOverheatSec);

            float targetRpm = Mathf.Lerp(s.idleRpm, s.revLimitRpm * 0.92f, throttle);
            lane.burnoutRpm = Mathf.MoveTowards(lane.burnoutRpm, targetRpm,
                PhysicsConstants.FreeRevRateRpmPerSec * 0.7f * dt);

            bool done = lane.isPlayer
                ? command.advance || lane.burnoutTime >= RaceConstants.BurnoutMaxSec
                : lane.tireTemp01 >= lane.aiBurnoutTarget && lane.burnoutTime >= 1.0f;
            if (!done) return;

            lane.burnoutThrottle = 0f;
            int seed = unchecked(Setup.seed * 31 + lane.index * 7919 + 17);
            lane.state = CarPhysicsCalculator.CreateRunState(s, Setup.distance, RunOptions.Race(seed, lane.tireTemp01));
            lane.state.rpm = lane.burnoutRpm;
            lane.state.targetDistanceM = RaceDistanceM - lane.headStartM;
            if (lane.isPlayer && lane.ghost == null)
                playerLogger = new RunLogger(s, lane.build != null && lane.build.car != null ? lane.build.car.NameWithYear : lane.driverName,
                    Setup.track != null ? Setup.track.displayName : "", Setup.distance, false, ModeLabel(Setup.mode));
            lane.stage = LaneStage.RollingToLine;
            Raise(RaceEventType.BurnoutEnded, lane.index);
        }

        // ------------------------------------------------------------ fase 2

        private void UpdateRolling(RaceLane lane, float dt)
        {
            Cool(lane, dt);
            StepStaged(lane, new DriverInput(), dt);
            lane.stagingX = Mathf.MoveTowards(lane.stagingX, RaceConstants.PreStageM, RaceConstants.RollSpeedMs * dt);
            if (lane.stagingX < RaceConstants.PreStageM) return;

            lane.stage = LaneStage.PreStaged;
            lane.stageTimer = 0f;
            Tree.SetBeams(lane.index, true, false);
            Raise(RaceEventType.PreStaged, lane.index);
        }

        private void UpdatePreStaged(RaceLane lane, PlayerCommand command, float dt)
        {
            Cool(lane, dt);
            lane.stageTimer += dt;

            var input = new DriverInput();
            bool wantsStage;
            if (lane.isPlayer)
            {
                input.throttle = command.throttle;
                input.twoStep = command.twoStep;
                wantsStage = command.clutchHeld;
            }
            else
            {
                // Cortesia de pista: a IA só entra no Stage depois que o jogador saiu do burnout.
                wantsStage = lane.stageTimer >= lane.aiStageDelay && Player.stage != LaneStage.Burnout;
            }

            StepStaged(lane, input, dt);
            WarnLaunchBoost(lane);
            WarnNitroOverSafe(lane);
            if (!wantsStage) return;

            lane.stagingX = Mathf.MoveTowards(lane.stagingX, 0f, RaceConstants.StageCreepSpeedMs * dt);
            if (lane.stagingX < 0f) return;

            lane.stage = LaneStage.Staged;
            lane.armedTime = 0f;
            Tree.SetBeams(lane.index, true, true);
            Raise(RaceEventType.Staged, lane.index);
        }

        private void UpdateStaged(RaceLane lane, PlayerCommand command, float dt)
        {
            Cool(lane, dt);

            DriverInput input;
            bool armed;
            bool launchNow = false;
            if (lane.isPlayer)
            {
                // Com two-step (injeção programável) o giro de largada é o da oficina: alinhado, a
                // injeção segura esse giro sozinha e o jogador só solta o freio no verde. Sem
                // two-step (ou com ele desligado) o giro é no pé.
                bool twoStep = command.twoStep && lane.spec.hasTwoStep;
                input = new DriverInput { throttle = twoStep ? 1f : command.throttle, twoStep = twoStep };
                armed = command.clutchHeld;
                if (command.clutchHeld) liveMustHoldAgain = false;
                // Depois que o pinheirinho armou, soltar o freio/embreagem É largar.
                if (Tree.IsActive) launchNow = !command.clutchHeld && !liveMustHoldAgain;
            }
            else
            {
                // A IA sobe o giro (e enche a turbina no two-step) assim que alinha.
                input = CarPhysicsCalculator.ComputeAutoInput(lane.spec, lane.state, lane.driver, lane.aiLaunchRpm);
                input.launch = false;
                armed = true;
                if (Tree.IsActive) launchNow = Clock >= lane.aiLaunchClock;
            }

            lane.armedTime = armed ? lane.armedTime + dt : 0f;

            if (launchNow)
            {
                Launch(lane);
                input.launch = true;
            }
            else if (Tree.IsGreen && Clock - greenClock >= RaceConstants.NoLaunchTimeoutSec)
            {
                lane.neverLaunched = true;
                lane.stopped = true;
                lane.stage = LaneStage.Done;
                return;
            }

            StepStaged(lane, input, dt);
            WarnLaunchBoost(lane);
            WarnNitroOverSafe(lane);
        }

        /// <summary>
        /// Aviso ainda no alinhamento: com o two-step (ou o pé) enchendo a turbina acima da pressão
        /// segura do miolo, a junta já corre risco parada e logo na largada, onde mal dá tempo de
        /// tirar o pé. Avisa uma vez por puxada, só para o jogador.
        /// </summary>
        private void WarnLaunchBoost(RaceLane lane)
        {
            if (!lane.isPlayer || lane.launchBoostWarned || lane.launched || !lane.BoostOverSafe) return;
            lane.launchBoostWarned = true;
            Raise(RaceEventType.LaunchBoostOverSafe, lane.index, Mathf.RoundToInt(lane.state.boostBar * 100f));
        }

        /// <summary>
        /// Aviso no alinhamento, uma vez por puxada e só para o jogador: a dose do nitro passa da pressão
        /// segura do miolo, então a junta corre risco assim que ele abrir.
        /// </summary>
        private void WarnNitroOverSafe(RaceLane lane)
        {
            if (!lane.isPlayer || lane.nitroOverSafeWarned || lane.launched || !lane.NitroOverSafe) return;
            lane.nitroOverSafeWarned = true;
            Raise(RaceEventType.NitroOverSafe, lane.index,
                Mathf.RoundToInt(Physics.CarPhysicsCalculator.TargetLoadBar(lane.spec) * 100f));
        }

        private void StepStaged(RaceLane lane, DriverInput input, float dt)
        {
            lane.lastInput = input;
            CarPhysicsCalculator.Step(lane.spec, lane.state, input, dt);
            if (lane.isPlayer && playerLogger != null) playerLogger.Record(lane.state, dt);
        }

        private void Cool(RaceLane lane, float dt)
        {
            lane.tireTemp01 = Mathf.Max(0f, lane.tireTemp01 - RaceConstants.StagingCoolRate * lane.tireTemp01 * dt);
        }

        private void TryActivateTree()
        {
            if (Tree.IsActive) return;
            // No x1 ao vivo só um aparelho (o de quem criou a sala) dispara o pinheirinho dos dois.
            if (IsLive && !Live.IsHost)
            {
                FollowHostTree();
                return;
            }

            for (int i = 0; i < Lanes.Length; i++)
            {
                RaceLane lane = Lanes[i];
                if (lane.stage != LaneStage.Staged || lane.armedTime < RaceConstants.ArmedHoldSec) return;
            }

            bool flashlight = Tree.Mode == TreeMode.Lanterna;
            float min = flashlight ? RaceConstants.FlashlightDelayMinSec : RaceConstants.TreeDelayMinSec;
            float max = flashlight ? RaceConstants.FlashlightDelayMaxSec : RaceConstants.TreeDelayMaxSec;
            float delay = Mathf.Lerp(min, max, (float)random.NextDouble());
            Tree.Activate(delay);
            float scheduledGreen = Clock + Tree.TimeToGreen;
            if (IsLive)
            {
                liveGreenClock = scheduledGreen;
                Live.SendTree(delay);
            }

            for (int i = 0; i < Lanes.Length; i++)
            {
                RaceLane lane = Lanes[i];
                if (lane.isPlayer || lane.live != null) continue;

                float reaction = RaceConstants.AiReaction(lane.driver.reactionTimeSec + RaceConstants.AiReactionJitterSec * Signed(),
                    flashlight, random.NextDouble());
                // De vez em quando a IA também queima (só onde queimar desclassifica).
                if (RedLightDisqualifies && random.NextDouble() < RaceConstants.AiRedLightChance)
                    reaction = -(0.01f + 0.08f * (float)random.NextDouble());
                // O fantasma larga com a reação que teve na gravação, boa ou ruim.
                if (lane.ghost != null) reaction = lane.ghost.reactionTime;
                lane.aiReaction = reaction;
                lane.aiLaunchClock = scheduledGreen + reaction;
            }

            Raise(RaceEventType.TreeActivated, -1);
        }

        private void Launch(RaceLane lane)
        {
            lane.launched = true;
            lane.launchClock = Clock;
            lane.reactionTime = Tree.IsGreen ? Tree.TimeSinceGreen : -Tree.TimeToGreen;
            lane.tireTempAtLaunch = lane.tireTemp01;
            lane.state.tireTemp01 = lane.tireTemp01;
            lane.state.burnoutOverheatSec = lane.burnoutOverheatSec;
            lane.stage = LaneStage.Running;
            if ((Setup.recordGhost || IsLive) && lane.ghost == null) recorders[lane.index] = new GhostRecorder();
            Raise(RaceEventType.Launched, lane.index);
            if (IsLive) Live.SendLaunch(lane.reactionTime, lane.tireTempAtLaunch);

            if (lane.reactionTime >= 0f) return;
            if (IsLive)
            {
                ShowLiveRedLight();
                return;
            }

            if (RedLightDisqualifies)
            {
                // Só o primeiro a sair leva a luz vermelha.
                if (anyRedLight) return;
                anyRedLight = true;
                lane.redLight = true;
                Tree.Red[lane.index] = true;
                Raise(RaceEventType.RedLight, lane.index);
                return;
            }

            // Pista sem a regra: saiu "no susto". Não desclassifica, mas o outro sai junto assim que vê.
            for (int i = 0; i < Lanes.Length; i++)
            {
                RaceLane other = Lanes[i];
                if (other == lane || other.isPlayer || other.launched || other.ghost != null) continue;
                other.aiLaunchClock = Mathf.Min(other.aiLaunchClock, Clock + Mathf.Abs(other.aiReaction));
            }
        }

        // -------------------------------------------------------- fases 3 e 4

        private void UpdateRunning(RaceLane lane, PlayerCommand command, float dt)
        {
            VehicleSpec s = lane.spec;
            RunState st = lane.state;
            bool crossed = st.finished;
            bool wasBroken = st.broken;
            bool hadChute = st.parachuteDeployed;
            int gearBefore = st.gear;
            int symptomBefore = st.symptomLevel;

            // Depois da largada ninguém pilota o pedal: acelerador a 100% até a linha, depois freio
            // e paraquedas (se instalado). Ao jogador cabem só as trocas de marcha.
            DriverInput input;
            bool done = crossed || wasBroken;
            if (lane.isPlayer && command.liftToSave && !done && !lane.gaveUp && st.symptomLevel >= 1)
            {
                // Tirou o pé no aviso: o motor se salva, a puxada não vale.
                lane.gaveUp = true;
                Raise(RaceEventType.LiftedToSave, lane.index, (int)st.symptomCause);
            }

            if (lane.isPlayer)
            {
                bool off = done || lane.gaveUp;
                input = new DriverInput
                {
                    throttle = off ? 0f : 1f,
                    brake = off ? 1f : 0f,
                    shiftUp = !off && (command.shiftUp ||
                                       (Setup.autoShift && CarPhysicsCalculator.ShouldShiftUp(s, st)))
                };
            }
            else
            {
                input = CarPhysicsCalculator.ComputeAutoInput(s, st, lane.driver, lane.aiLaunchRpm);
            }

            float sinceFinish = lane.finishClock >= 0f ? Clock - lane.finishClock : 1f;
            input.parachute = done && s.hasParachute && sinceFinish >= RaceConstants.AutoChuteDelaySec;

            lane.lastInput = input;
            if (lane.ghost != null)
                lane.ghost.Apply(st, Clock - lane.launchClock);
            else
                CarPhysicsCalculator.Step(s, st, input, dt);
            if (recorders[lane.index] != null) recorders[lane.index].Record(st);
            if (lane.isPlayer && playerLogger != null && lane.ghost == null) playerLogger.Record(st, dt);

            if (st.gear != gearBefore) Raise(RaceEventType.Shifted, lane.index, st.gear);
            if (st.parachuteDeployed && !hadChute) Raise(RaceEventType.ParachuteOpened, lane.index);
            if (st.symptomLevel > symptomBefore && !st.broken)
                Raise(RaceEventType.Symptom, lane.index, RaceEvent.PackSymptom(st.symptomLevel, st.symptomCause));
            if (st.broken && !wasBroken) Raise(RaceEventType.Broke, lane.index, (int)st.failure);

            if (st.finished && !crossed)
            {
                lane.finishClock = lane.launchClock + st.finishTime;
                if (!st.broken)
                    lane.parachuteRequired = CarPhysicsCalculator.IsParachuteRequired(s, Setup.track, Setup.distance,
                        st.finishSpeedMs * PhysicsConstants.MsToKmh);
                Raise(RaceEventType.CrossedFinish, lane.index);
            }

            // Área de escape: acabou a pista.
            float pastFinish = st.distanceM - st.targetDistanceM;
            if (pastFinish >= ShutdownLengthM)
            {
                if (st.speedMs > RaceConstants.OverrunSpeedMs)
                {
                    lane.overran = true;
                    Raise(RaceEventType.Overran, lane.index);
                }

                st.speedMs = 0f;
                st.wheelSpeedMs = 0f;
                st.accelMs2 = 0f;
                Stop(lane);
                return;
            }

            if ((st.finished || st.broken || lane.gaveUp) && st.speedMs <= RaceConstants.StoppedSpeedMs)
            {
                Stop(lane);
                return;
            }

            // A gravação do fantasma acabou: ele já está parado.
            if (lane.ghost != null && lane.ghost.IsOver(Clock - lane.launchClock))
            {
                Stop(lane);
                return;
            }

            // Largou e ficou pelo caminho (tirou o pé, por exemplo).
            if (!st.finished && !st.broken && st.time >= PhysicsConstants.MaxRunTimeSec)
            {
                lane.timedOut = true;
                Stop(lane);
            }
        }

        private static string ModeLabel(GameMode mode)
        {
            switch (mode)
            {
                case GameMode.Carreira: return "Carreira";
                case GameMode.Multiplayer: return "Multiplayer";
                default: return "Corrida Rápida";
            }
        }

        private void Stop(RaceLane lane)
        {
            if (recorders[lane.index] != null && lane.launched && ghosts[lane.index] == null)
                ghosts[lane.index] = recorders[lane.index].Build(lane.state, lane.reactionTime, lane.tireTempAtLaunch);
            if (lane.isPlayer && playerLogger != null && lane.launched && PlayerLog == null)
                PlayerLog = playerLogger.Finish(lane.state);
            lane.stopped = true;
            lane.stage = LaneStage.Done;
            Raise(RaceEventType.Stopped, lane.index);
        }

        // =====================================================================
        //  FASES
        // =====================================================================

        private void UpdatePhase()
        {
            bool allDone = true;
            for (int i = 0; i < Lanes.Length; i++)
                if (Lanes[i].stage != LaneStage.Done) allDone = false;

            if (allDone)
            {
                Result = BuildResult();
                SetPhase(RacePhase.Finished);
                return;
            }

            RaceLane player = Player;
            RacePhase phase;
            switch (player.stage)
            {
                case LaneStage.Burnout:
                    phase = RacePhase.Burnout;
                    break;
                case LaneStage.RollingToLine:
                case LaneStage.PreStaged:
                    phase = RacePhase.Staging;
                    break;
                case LaneStage.Staged:
                    phase = Tree.IsActive ? RacePhase.Tree : RacePhase.Staging;
                    break;
                case LaneStage.Running:
                    phase = player.state.finished || player.state.broken ? RacePhase.Shutdown : RacePhase.Running;
                    break;
                default:
                    phase = RacePhase.Shutdown; // jogador parado, esperando o adversário
                    break;
            }

            SetPhase(phase);
        }

        private void SetPhase(RacePhase phase)
        {
            if (phase == Phase) return;
            Phase = phase;
            PhaseClock = 0f;
            Action<RacePhase> handler = PhaseChanged;
            if (handler != null) handler(phase);
        }

        private void Raise(RaceEventType type, int lane, int value = 0)
        {
            Action<RaceEvent> handler = EventRaised;
            if (handler != null) handler(new RaceEvent(type, lane, value));
        }

        /// <summary>Número aleatório em [-1, 1].</summary>
        private float Signed()
        {
            return (float)(random.NextDouble() * 2.0 - 1.0);
        }

        // =====================================================================
        //  RESULTADO
        // =====================================================================

        private RaceResult BuildResult()
        {
            var result = new RaceResult { lanes = new LaneResult[Lanes.Length] };
            for (int i = 0; i < Lanes.Length; i++)
                result.lanes[i] = BuildLaneResult(Lanes[i]);
            if (IsLive) ResolveLiveResult(result);

            DecideWinner(result);
            return result;
        }

        private LaneResult BuildLaneResult(RaceLane lane)
        {
            RunState st = lane.state;
            RunResult run = CarPhysicsCalculator.CreateRunResult(st, Setup.distance, lane.reactionTime);
            var r = new LaneResult
            {
                lane = lane.index,
                isPlayer = lane.isPlayer,
                driverName = lane.driverName,
                carName = lane.build.car.displayName,
                launched = lane.launched,
                reactionTime = Milliseconds(lane.reactionTime),
                exactReaction = lane.reactionTime,
                redLight = lane.redLight,
                finished = lane.launched && run.finished,
                time60ft = st.time60ft,
                time100 = st.time100,
                time201 = st.time201,
                speed201Kmh = st.time201 >= 0f ? st.speed201Ms * PhysicsConstants.MsToKmh : 0f,
                time300 = st.time300,
                time402 = st.time402,
                speed402Kmh = st.time402 >= 0f ? st.speed402Ms * PhysicsConstants.MsToKmh : 0f,
                failure = st.failure,
                failureDistanceM = st.failureDistanceM,
                parachuteRequired = lane.parachuteRequired,
                parachuteDeployed = st.parachuteDeployed,
                overran = lane.overran,
                gaveUp = lane.gaveUp,
                tireTempAtLaunch = lane.tireTempAtLaunch,
                run = run
            };

            // Quem desistiu não completou, mesmo que já tivesse cruzado a linha.
            if (lane.gaveUp) r.finished = false;

            if (r.finished)
            {
                r.elapsedTime = Milliseconds(run.elapsedTime);
                r.trapSpeedKmh = run.trapSpeedKmh;
                r.totalTime = Milliseconds(r.reactionTime + r.elapsedTime);
                r.exactTotal = lane.reactionTime + run.elapsedTime;
            }

            if (lane.gaveUp) r.foul = LaneFoul.Desistiu;
            else if (lane.redLight) r.foul = LaneFoul.Queimou;
            else if (st.broken) r.foul = LaneFoul.Quebrou;
            else if (lane.neverLaunched || !lane.launched) r.foul = LaneFoul.NaoLargou;
            else if (lane.timedOut || !st.finished) r.foul = LaneFoul.NaoCompletou;
            else if (lane.overran) r.foul = LaneFoul.PassouDaAreaDeEscape;
            else if (lane.parachuteRequired && !st.parachuteDeployed) r.foul = LaneFoul.SemParaquedas;
            else if (ShutdownRulesEnforced && r.finished &&
                     CategoryRules.RequiredCageLevel(r.elapsedTime, Setup.distance) > lane.spec.cageLevel)
                r.foul = LaneFoul.SemGaiola;

            r.wear = CarPhysicsCalculator.ComputeWear(lane.spec, run);
            if (lane.overran)
            {
                r.wear.wearBySlot[(int)PartSlot.Suspensao] += RaceConstants.OverrunSuspensionDamage;
                r.wear.wearBySlot[(int)PartSlot.Pneus] += RaceConstants.OverrunTireDamage;
            }

            return r;
        }

        /// <summary>A cronometragem é em milésimos: assim a soma dos tempos da tela fecha com o total.</summary>
        private static float Milliseconds(float seconds)
        {
            return (float)Math.Round(seconds, 3);
        }

        /// <summary>A falta desclassifica nesta pista?</summary>
        private bool Disqualifies(LaneFoul foul)
        {
            switch (foul)
            {
                case LaneFoul.None:
                    return false;
                case LaneFoul.SemParaquedas:
                case LaneFoul.PassouDaAreaDeEscape:
                case LaneFoul.SemGaiola:
                    return ShutdownRulesEnforced;
                default:
                    return true;
            }
        }

        /// <summary>
        /// Regras de vitória:
        ///   0. Só ganha quem percorre a pista inteira. Quem não largou, desistiu ou ficou pelo
        ///      caminho nunca vence, nem quando o outro queima; se ninguém completa, não há vencedor.
        ///   1. Queimou perde na hora, em qualquer pista — "o primeiro erro é o pior".
        ///   2. Quem não completa (quebrou, não largou, parou) perde para quem completou.
        ///   3. Falta depois da chegada (paraquedas, área de escape, gaiola) desclassifica em pista oficial.
        ///   4. Entre dois carros válidos, ganha quem cruza a linha primeiro (reação + tempo).
        /// Em No Prep só não vale a regra 3.
        /// </summary>
        private void DecideWinner(RaceResult result)
        {
            LaneResult player = result.lanes[0];
            if (result.lanes.Length == 1)
            {
                bool valid = player.finished && !Disqualifies(player.foul);
                result.winnerLane = valid ? 0 : -1;
                result.playerWon = valid;
                result.headline = valid
                    ? "Puxada válida: " + FormatTime(player.elapsedTime) + " s a " + FormatSpeed(player.trapSpeedKmh) + " km/h"
                    : "Puxada invalidada: " + DescribeFoul(player.foul);
                return;
            }

            LaneResult rival = result.lanes[1];
            int winner;
            string reason;

            if (player.redLight != rival.redLight)
            {
                LaneResult clean = player.redLight ? rival : player;
                if (clean.finished)
                {
                    winner = clean.lane;
                    reason = (player.redLight ? "Você queimou" : rival.driverName + " queimou") + " a largada";
                }
                else
                {
                    // O outro queimou, mas quem ficou limpo não percorreu a pista: ninguém leva.
                    winner = -1;
                    reason = "Sem vencedor: " +
                             (player.redLight ? "você queimou" : rival.driverName + " queimou") + " a largada e " +
                             (clean.isPlayer ? "você " : clean.driverName + " ") + DescribeFoul(clean.foul);
                }
            }
            else if (player.finished != rival.finished)
            {
                winner = player.finished ? 0 : 1;
                LaneResult loser = player.finished ? rival : player;
                reason = (loser.isPlayer ? "Você: " : loser.driverName + ": ") + DescribeFoul(loser.foul);
            }
            else if (!player.finished)
            {
                winner = -1;
                reason = "Ninguém completou a puxada";
            }
            else
            {
                bool playerOut = Disqualifies(player.foul);
                bool rivalOut = Disqualifies(rival.foul);
                if (playerOut != rivalOut)
                {
                    winner = playerOut ? 1 : 0;
                    LaneResult loser = playerOut ? player : rival;
                    reason = (loser.isPlayer ? "Você: " : loser.driverName + ": ") + DescribeFoul(loser.foul);
                }
                else
                {
                    // Quem decide são os totais em milésimos, os mesmos da tela; empatou neles, o relógio cru.
                    result.marginSec = Milliseconds(Mathf.Abs(player.totalTime - rival.totalTime));
                    bool playerFirst = result.marginSec > 0f
                        ? player.totalTime < rival.totalTime
                        : (IsLive ? LivePlayerWinsTie(player, rival) : Lanes[0].finishClock <= Lanes[1].finishClock);
                    winner = playerFirst ? 0 : 1;
                    reason = "por " + FormatTime(result.marginSec) + " s";
                }
            }

            result.winnerLane = winner;
            result.playerWon = winner == 0;
            if (winner < 0) result.headline = reason;
            else if (result.marginSec > 0f || reason.StartsWith("por "))
                result.headline = (winner == 0 ? "Vitória " : "Derrota ") + reason;
            else
                result.headline = (winner == 0 ? "Vitória — " : "Derrota — ") + reason;
        }

        /// <summary>Texto em pt-BR de uma falta.</summary>
        public static string DescribeFoul(LaneFoul foul)
        {
            switch (foul)
            {
                case LaneFoul.Queimou: return "queimou a largada";
                case LaneFoul.Quebrou: return "quebrou";
                case LaneFoul.NaoLargou: return "não largou";
                case LaneFoul.NaoCompletou: return "não completou a puxada";
                case LaneFoul.SemParaquedas: return "não abriu o paraquedas obrigatório";
                case LaneFoul.PassouDaAreaDeEscape: return "não parou na área de escape";
                case LaneFoul.Desistiu: return "desistiu";
                case LaneFoul.SemGaiola: return "andou abaixo do tempo que exige gaiola";
                default: return "sem faltas";
            }
        }

        private static string FormatTime(float seconds)
        {
            return seconds.ToString("F3", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
        }

        private static string FormatSpeed(float kmh)
        {
            return kmh.ToString("F0", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
