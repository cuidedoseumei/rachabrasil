using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Race
{
    /// <summary>
    /// A parte da corrida que só existe no x1 ao vivo: publica a puxada do jogador e anda a pista do outro
    /// com o que chega da rede. A explicação do desenho está em <see cref="LiveOpponent"/>.
    /// </summary>
    public sealed partial class DragRaceSession
    {
        /// <summary>Um pacote a cada 12 passos (10 por segundo): burnout, alinhamento e telemetria.</summary>
        private const int LiveSendEveryTicks = 12;
        /// <summary>
        /// Quanto o carro do outro segue sozinho, no embalo, quando a telemetria atrasa. Cobre uma internet
        /// de celular comum; passou disso ele espera e depois alcança.
        /// </summary>
        private const float LiveMaxExtrapolationSec = 0.4f;

        private readonly GhostSample[] liveChunk = new GhostSample[GhostRecorder.MaxSamples + 1];
        private int liveTicks;
        private int liveSentSamples;
        private bool liveSentMarks;
        private bool liveSentResult;
        private LiveStatus liveLastStatus;
        private float liveGreenClock;
        /// <summary>O pinheirinho armou com o freio solto (a mensagem cruzou com a mão do jogador): não é queimada.</summary>
        private bool liveMustHoldAgain;

        private LiveOpponent Live
        {
            get { return Setup.liveOpponent; }
        }

        public bool IsLive
        {
            get { return Setup.liveOpponent != null && Lanes.Length > 1; }
        }

        private RaceLane CreateLiveLane(LiveOpponent live)
        {
            var lane = new RaceLane
            {
                index = 1,
                driverName = Setup.opponentName,
                build = Setup.opponentBuild,
                live = live,
                spec = CarPhysicsCalculator.BuildSpec(Setup.opponentBuild, Setup.track)
            };
            lane.burnoutRpm = lane.spec.idleRpm;
            lane.state = CarPhysicsCalculator.CreateRunState(lane.spec, Setup.distance, RunOptions.Race(1, lane.tireTemp01));
            lane.state.targetDistanceM = RaceDistanceM;
            return lane;
        }

        // =====================================================================
        //  SAÍDA: a puxada do jogador
        // =====================================================================

        private void PublishLive()
        {
            RaceLane lane = Player;
            bool due = liveTicks++ % LiveSendEveryTicks == 0;

            if (!lane.launched)
            {
                var status = new LiveStatus
                {
                    stage = lane.stage,
                    armed = lane.stage == LaneStage.Staged && lane.armedTime >= RaceConstants.ArmedHoldSec,
                    throttle = lane.stage == LaneStage.Burnout ? lane.burnoutThrottle : lane.lastInput.throttle,
                    tireTemp01 = lane.tireTemp01,
                    rpm = lane.Rpm,
                    boostBar = lane.BoostBar
                };
                if (lane.stage == LaneStage.Done) PublishLiveResult(lane);
                else if (due || status.stage != liveLastStatus.stage || status.armed != liveLastStatus.armed)
                {
                    liveLastStatus = status;
                    Live.SendStatus(status);
                }

                return;
            }

            bool stopped = lane.stage == LaneStage.Done;
            if (!liveSentMarks && (lane.state.finished || lane.state.broken))
            {
                liveSentMarks = true;
                var marks = new GhostTrace();
                marks.CopyMarks(lane.state);
                Live.SendMarks(marks);
            }

            GhostRecorder recorder = recorders[lane.index];
            if ((due || stopped) && recorder.Count > liveSentSamples)
            {
                int count = recorder.Count - liveSentSamples;
                for (int i = 0; i < count; i++) liveChunk[i] = recorder[liveSentSamples + i];
                Live.SendSamples(liveSentSamples, liveChunk, count);
                liveSentSamples += count;
            }

            if (stopped) PublishLiveResult(lane);
        }

        private void PublishLiveResult(RaceLane lane)
        {
            if (liveSentResult) return;
            liveSentResult = true;
            LaneResult result = BuildLaneResult(lane);
            ClearRedLight(lane, result);
            Live.SendResult(result);
        }

        // =====================================================================
        //  PINHEIRINHO
        // =====================================================================

        /// <summary>Quem entrou na sala arma o pinheirinho quando chega o aviso de quem criou.</summary>
        private void FollowHostTree()
        {
            if (!Live.TreeReceived || Player.stage != LaneStage.Staged) return;
            SnapToStage(Lanes[1]);
            liveMustHoldAgain = Player.armedTime <= 0f;
            Tree.Activate(Live.TreeDelaySec);
            liveGreenClock = Clock + Tree.TimeToGreen;
            Raise(RaceEventType.TreeActivated, -1);
        }

        private void SnapToStage(RaceLane lane)
        {
            if (lane.stage == LaneStage.Burnout) Raise(RaceEventType.BurnoutEnded, lane.index);
            if (lane.stage == LaneStage.Burnout || lane.stage == LaneStage.RollingToLine)
                Raise(RaceEventType.PreStaged, lane.index);
            lane.stagingX = 0f;
            if (lane.stage == LaneStage.Staged) return;
            lane.stage = LaneStage.Staged;
            Tree.SetBeams(lane.index, true, true);
            Raise(RaceEventType.Staged, lane.index);
        }

        // =====================================================================
        //  CHEGADA: a pista do outro
        // =====================================================================

        private void UpdateLiveLane(RaceLane lane, float dt)
        {
            if (lane.stage == LaneStage.Done) return;
            LiveOpponent live = lane.live;
            if (live.Left)
            {
                lane.gaveUp = true;
                Stop(lane);
                return;
            }

            if (lane.stage == LaneStage.Running)
            {
                UpdateLiveRunning(lane, dt);
                return;
            }

            if (live.Result != null && !live.Result.launched)
            {
                lane.neverLaunched = true;
                Stop(lane);
                return;
            }

            LiveStatus status = live.Status;
            lane.tireTemp01 = status.tireTemp01;
            lane.burnoutThrottle = status.stage == LaneStage.Burnout ? status.throttle : 0f;
            float rpm = Mathf.Max(status.rpm, lane.spec.idleRpm);
            lane.burnoutRpm = Mathf.Lerp(lane.burnoutRpm, rpm, 0.15f);
            lane.state.rpm = Mathf.Lerp(lane.state.rpm, rpm, 0.15f);
            lane.state.boostBar = status.boostBar;
            lane.lastInput = new DriverInput { throttle = status.throttle };

            switch (lane.stage)
            {
                case LaneStage.Burnout:
                    if (status.stage == LaneStage.Burnout && !live.Launched) break;
                    lane.stage = LaneStage.RollingToLine;
                    Raise(RaceEventType.BurnoutEnded, lane.index);
                    break;
                case LaneStage.RollingToLine:
                    lane.stagingX = Mathf.MoveTowards(lane.stagingX, RaceConstants.PreStageM, RaceConstants.RollSpeedMs * dt);
                    if (lane.stagingX < RaceConstants.PreStageM) break;
                    lane.stage = LaneStage.PreStaged;
                    Tree.SetBeams(lane.index, true, false);
                    Raise(RaceEventType.PreStaged, lane.index);
                    break;
                case LaneStage.PreStaged:
                    if (status.stage != LaneStage.Staged) break;
                    lane.stagingX = Mathf.MoveTowards(lane.stagingX, 0f, RaceConstants.StageCreepSpeedMs * dt);
                    if (lane.stagingX < 0f) break;
                    lane.stage = LaneStage.Staged;
                    Tree.SetBeams(lane.index, true, true);
                    Raise(RaceEventType.Staged, lane.index);
                    break;
                case LaneStage.Staged:
                    lane.armedTime = status.armed ? RaceConstants.ArmedHoldSec : 0f;
                    if (!live.Launched || !Tree.IsActive) break;
                    // A reação do outro foi medida contra o verde da tela dele: aqui ela conta do verde desta.
                    if (Clock >= liveGreenClock + live.ReactionTime) LaunchLive(lane);
                    break;
            }
        }

        private void LaunchLive(RaceLane lane)
        {
            lane.launched = true;
            lane.launchClock = liveGreenClock + lane.live.ReactionTime;
            lane.reactionTime = lane.live.ReactionTime;
            lane.tireTempAtLaunch = lane.live.TireTempAtLaunch;
            lane.livePlayhead = 0f;
            lane.stage = LaneStage.Running;
            Raise(RaceEventType.Launched, lane.index);
            ShowLiveRedLight();
        }

        private void UpdateLiveRunning(RaceLane lane, float dt)
        {
            LiveOpponent live = lane.live;
            GhostTrace trace = live.Trace;
            RunState st = lane.state;
            bool crossed = st.finished;
            bool wasBroken = st.broken;
            bool hadChute = st.parachuteDeployed;
            int gearBefore = st.gear;

            // A notícia da largada chega atrasada: o carro anda um pouco mais depressa até alcançar o lugar
            // certo, em vez de aparecer lá na frente de repente.
            float behind = Clock - lane.launchClock - lane.livePlayhead;
            float step = Mathf.Min(behind, dt * Mathf.Min(2f, 1f + Mathf.Max(0f, behind) * 3f));
            bool complete = live.Result != null;
            float limit = trace.DurationSec + (complete ? GhostTrace.SampleInterval : LiveMaxExtrapolationSec);
            lane.livePlayhead = Mathf.Min(Mathf.Max(lane.livePlayhead, limit), lane.livePlayhead + Mathf.Max(0f, step));

            if (trace.Count > 0)
            {
                trace.Apply(st, lane.livePlayhead);
                float ahead = lane.livePlayhead - trace.DurationSec;
                if (!complete && ahead > 0f) Extrapolate(st, trace, ahead);
            }

            bool done = crossed || wasBroken;
            lane.lastInput = new DriverInput { throttle = done ? 0f : 1f, brake = done ? 1f : 0f, parachute = st.parachuteDeployed };

            if (st.gear != gearBefore) Raise(RaceEventType.Shifted, lane.index, st.gear);
            if (st.parachuteDeployed && !hadChute) Raise(RaceEventType.ParachuteOpened, lane.index);
            if (st.broken && !wasBroken) Raise(RaceEventType.Broke, lane.index, (int)st.failure);
            if (st.finished && !crossed)
            {
                lane.finishClock = lane.launchClock + st.finishTime;
                Raise(RaceEventType.CrossedFinish, lane.index);
            }

            if (complete && trace.IsOver(lane.livePlayhead)) Stop(lane);
        }

        /// <summary>Faltou telemetria: o carro segue no embalo das duas últimas amostras.</summary>
        private static void Extrapolate(RunState st, GhostTrace trace, float ahead)
        {
            int last = trace.Count - 1;
            float accel = last > 0
                ? (trace.speedCms[last] - trace.speedCms[last - 1]) * 0.01f / GhostTrace.SampleInterval
                : 0f;
            float speed = Mathf.Max(0f, st.speedMs + accel * ahead);
            st.distanceM += (st.speedMs + speed) * 0.5f * ahead;
            st.speedMs = speed;
            st.wheelSpeedMs = speed * (1f + Mathf.Max(0f, st.slip));
        }

        // =====================================================================
        //  QUEIMADA E RESULTADO (iguais nos dois aparelhos)
        // =====================================================================

        /// <summary>
        /// Os dois queimaram? Leva a luz vermelha quem saiu primeiro, pela reação medida em cada aparelho;
        /// reação idêntica queima os dois.
        /// </summary>
        private static bool BurnedFirst(bool launched, float reaction, bool otherLaunched, float otherReaction)
        {
            if (!launched || reaction >= 0f) return false;
            return !otherLaunched || reaction <= otherReaction;
        }

        /// <summary>Acende a luz vermelha com o que se sabe até agora (a notícia do outro pode mudar quem queimou).</summary>
        private void ShowLiveRedLight()
        {
            if (!RedLightDisqualifies) return;
            for (int i = 0; i < 2; i++)
            {
                RaceLane lane = Lanes[i];
                RaceLane other = Lanes[1 - i];
                bool red = BurnedFirst(lane.launched, lane.reactionTime, other.launched, other.reactionTime);
                bool isNew = red && !lane.redLight;
                lane.redLight = red;
                Tree.Red[i] = red;
                if (isNew) Raise(RaceEventType.RedLight, i);
            }
        }

        /// <summary>O resultado viaja sem a queimada: ela depende dos dois e é decidida no fim, igual nos dois lados.</summary>
        private void ClearRedLight(RaceLane lane, LaneResult result)
        {
            if (!lane.redLight) return;
            lane.redLight = false;
            LaneResult clean = BuildLaneResult(lane);
            lane.redLight = true;
            result.redLight = false;
            result.foul = clean.foul;
        }

        private void ResolveLiveResult(RaceResult result)
        {
            LaneResult mine = result.lanes[0];
            LaneResult local = result.lanes[1];
            ClearRedLight(Lanes[0], mine);
            ClearRedLight(Lanes[1], local);

            LaneResult theirs = Live.Result;
            if (theirs == null)
            {
                // Saiu no meio: a puxada dele não vale.
                local.finished = false;
                local.foul = LaneFoul.Desistiu;
                theirs = local;
            }
            else
            {
                theirs.lane = 1;
                theirs.isPlayer = false;
                theirs.driverName = local.driverName;
                theirs.carName = local.carName;
                theirs.run = local.run;
                theirs.wear = local.wear;
                result.lanes[1] = theirs;
            }

            if (!RedLightDisqualifies) return;
            MarkRedLight(mine, BurnedFirst(mine.launched, mine.exactReaction, theirs.launched, theirs.exactReaction));
            MarkRedLight(theirs, BurnedFirst(theirs.launched, theirs.exactReaction, mine.launched, mine.exactReaction));
        }

        private static void MarkRedLight(LaneResult result, bool red)
        {
            result.redLight = red;
            if (red && result.foul != LaneFoul.Desistiu) result.foul = LaneFoul.Queimou;
        }

        private bool LivePlayerWinsTie(LaneResult player, LaneResult rival)
        {
            if (player.exactTotal != rival.exactTotal) return player.exactTotal < rival.exactTotal;
            return Live.IsHost;
        }
    }
}
