using System;
using System.Collections.Generic;
using NUnit.Framework;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Network;
using RachaBrasil.Physics;
using RachaBrasil.Race;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// X1 ao vivo: dois jogadores simulados, cada um com a sua sala e a sua corrida, ligados por uma
    /// internet de mentira com atraso e engasgos.
    /// </summary>
    public class LiveRaceTests
    {
        private const float Frame = 1f / 60f;

        /// <summary>Internet de mentira: entrega tudo, na ordem, com atraso e oscilação.</summary>
        private sealed class FakeNet
        {
            public float now;
            public float latency;
            public float jitter;
            public readonly End a = new End();
            public readonly End b = new End();
            private readonly Random random = new Random(7);

            public FakeNet(float latency, float jitter)
            {
                this.latency = latency;
                this.jitter = jitter;
                a.net = b.net = this;
                a.other = b;
                b.other = a;
            }

            public sealed class End : ILiveLink
            {
                public FakeNet net;
                public End other;
                public int bytesSent;
                public bool muted;
                private float lastArrival;
                private readonly Queue<KeyValuePair<float, byte[]>> inbox = new Queue<KeyValuePair<float, byte[]>>();

                public LiveLinkState State { get; private set; } = LiveLinkState.Connected;

                public void Tick()
                {
                }

                public void Send(byte[] data, int length)
                {
                    Assert.LessOrEqual(length, LiveProtocol.MaxPacketBytes);
                    if (State != LiveLinkState.Connected || muted) return;
                    bytesSent += length;
                    var copy = new byte[length];
                    Buffer.BlockCopy(data, 0, copy, 0, length);
                    float arrival = net.now + net.latency + net.jitter * (float)net.random.NextDouble();
                    lastArrival = Math.Max(lastArrival, arrival);
                    other.inbox.Enqueue(new KeyValuePair<float, byte[]>(lastArrival, copy));
                }

                public byte[] Receive()
                {
                    return inbox.Count > 0 && inbox.Peek().Key <= net.now ? inbox.Dequeue().Value : null;
                }

                public void Close()
                {
                    State = LiveLinkState.Closed;
                }

                public void Drop()
                {
                    State = LiveLinkState.Closed;
                }
            }
        }

        private sealed class Player
        {
            public LiveRoom room;
            public DragRaceSession session;
            public RaceResult result;
            public float reaction = 0.15f;
            public float waitBeforeBurnout;
            public bool neverLaunch;
            /// <summary>Solta o freio um instante quando alinha, para cruzar com a ordem do pinheirinho.</summary>
            public bool blip;
            public float maxJumpM;
            private float lastOpponentX = float.NaN;

            public void Step(int seed)
            {
                room.Tick(Frame);
                if (session == null && room.Race != null) session = new DragRaceSession(room.CreateRaceSetup(seed));
                if (session == null || session.IsFinished) return;
                for (int i = 0; i < 2 && !session.IsFinished; i++)
                {
                    session.Tick(Command());
                    RaceLane rival = session.Opponent;
                    if (!rival.launched || rival.stage != LaneStage.Running) continue;
                    float x = rival.TrackPositionM;
                    if (!float.IsNaN(lastOpponentX)) maxJumpM = Math.Max(maxJumpM, Math.Abs(x - lastOpponentX));
                    lastOpponentX = x;
                }

                if (!session.IsFinished) return;
                result = session.Result;
                room.FinishRace(result);
            }

            private PlayerCommand Command()
            {
                RaceLane lane = session.Player;
                var cmd = new PlayerCommand { twoStep = true };
                switch (lane.stage)
                {
                    case LaneStage.Burnout:
                        if (session.Clock < waitBeforeBurnout) break;
                        float target = (lane.spec.tireOptTempMin + lane.spec.tireOptTempMax) * 0.5f;
                        cmd.throttle = lane.tireTemp01 < target ? 1f : 0f;
                        cmd.advance = lane.tireTemp01 >= target;
                        break;
                    case LaneStage.PreStaged:
                        cmd.clutchHeld = true;
                        break;
                    case LaneStage.Staged:
                        float sinceGreen = session.Tree.IsGreen ? session.Tree.TimeSinceGreen : -session.Tree.TimeToGreen;
                        bool release = session.Tree.IsActive && sinceGreen >= reaction && !neverLaunch;
                        // Pisca o freio bem na janela em que a ordem do pinheirinho pode estar no caminho.
                        if (blip && !session.Tree.IsActive && lane.armedTime > RaceConstants.ArmedHoldSec + 0.05f) release = true;
                        cmd.clutchHeld = !release;
                        cmd.throttle = 1f;
                        break;
                    case LaneStage.Running:
                        cmd.shiftUp = CarPhysicsCalculator.ShouldShiftUp(lane.spec, lane.state);
                        break;
                }

                return cmd;
            }
        }

        private FakeNet net;
        private Player host;
        private Player guest;

        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        private void Open(float latency, float jitter, string hostCar = "uninho_bota", string guestCar = "chevettao_tubarao")
        {
            net = new FakeNet(latency, jitter);
            host = new Player { room = new LiveRoom(net.a, true, "ABC123", "Renan", Db) };
            guest = new Player { room = new LiveRoom(net.b, false, null, "Mari", Db) };
            host.room.SetTrack("velopark", RaceDistance.M201, false);
            host.room.SetCar(CarBuild.CreateStock(Db.GetCar(hostCar), Db));
            guest.room.SetCar(CarBuild.CreateStock(Db.GetCar(guestCar), Db));
            Run(4f);
            Assert.AreEqual(LiveRoomState.Lobby, host.room.State, host.room.CloseReason);
            Assert.AreEqual(LiveRoomState.Lobby, guest.room.State, guest.room.CloseReason);
        }

        private void Run(float seconds, Func<bool> until = null)
        {
            float end = net.now + seconds;
            while (net.now < end && (until == null || !until()))
            {
                net.now += Frame;
                host.Step(11);
                guest.Step(12);
            }
        }

        private void Ready()
        {
            host.session = guest.session = null;
            host.result = guest.result = null;
            host.room.SetReady(true);
            guest.room.SetReady(true);
        }

        private void RaceToTheEnd()
        {
            Ready();
            Run(240f, () => host.result != null && guest.result != null);
            Assert.IsNotNull(host.result, "A corrida de quem criou não terminou: " + host.room.CloseReason);
            Assert.IsNotNull(guest.result, "A corrida de quem entrou não terminou: " + guest.room.CloseReason);
        }

        /// <summary>Os dois aparelhos contam a mesma história, cada um do seu lado.</summary>
        private void AssertSameStory()
        {
            AssertSameLane(host.result.Player, guest.result.Opponent);
            AssertSameLane(guest.result.Player, host.result.Opponent);
            int hostWinner = host.result.winnerLane;
            int expected = hostWinner < 0 ? -1 : 1 - hostWinner;
            Assert.AreEqual(expected, guest.result.winnerLane, host.result.headline + " / " + guest.result.headline);
            Assert.AreEqual(host.result.marginSec, guest.result.marginSec);
        }

        private static void AssertSameLane(LaneResult own, LaneResult seen)
        {
            Assert.AreEqual(own.totalTime, seen.totalTime);
            Assert.AreEqual(own.elapsedTime, seen.elapsedTime);
            Assert.AreEqual(own.reactionTime, seen.reactionTime);
            Assert.AreEqual(own.trapSpeedKmh, seen.trapSpeedKmh);
            Assert.AreEqual(own.redLight, seen.redLight);
            Assert.AreEqual(own.foul, seen.foul);
            Assert.AreEqual(own.driverName, seen.driverName);
            Assert.AreEqual(own.carName, seen.carName);
        }

        // ================================================================ corrida

        [TestCase(0.01f, 0f)]
        [TestCase(0.08f, 0.04f)]
        [TestCase(0.35f, 0.5f)]
        public void Race_EndsTheSameOnBothDevices_WhateverTheLatency(float latency, float jitter)
        {
            Open(latency, jitter);
            host.reaction = 0.30f;
            guest.reaction = 0.12f;
            guest.waitBeforeBurnout = 2f;
            RaceToTheEnd();

            AssertSameStory();
            Assert.IsTrue(host.result.Player.finished && guest.result.Player.finished);
            Assert.AreEqual(0.30f, host.result.Player.reactionTime, 0.02f, "A rede não entra na reação");
            Assert.AreEqual(0.12f, guest.result.Player.reactionTime, 0.02f, "A rede não entra na reação");
            Assert.AreEqual(1, host.room.LocalWins + host.room.OpponentWins);
            Assert.AreEqual(host.room.LocalWins, guest.room.OpponentWins);
        }

        [Test]
        public void Times_AreTheSameAsWithoutANetwork()
        {
            Open(0.01f, 0f);
            RaceToTheEnd();
            float fast = host.result.Player.elapsedTime;
            Open(0.35f, 0.5f);
            RaceToTheEnd();
            Assert.AreEqual(fast, host.result.Player.elapsedTime, 0.02f, "Internet ruim não muda o tempo de pista (só o pneu, que esfria esperando o outro alinhar)");
        }

        [Test]
        public void OpponentCar_MovesSmoothly_OnAPhoneNetwork()
        {
            Open(0.08f, 0.05f);
            RaceToTheEnd();
            // A 130 km/h o carro anda 0,30 m por passo; alcançando atraso, até o dobro.
            Assert.Less(host.maxJumpM, 1.2f);
            Assert.Less(guest.maxJumpM, 1.2f);
            TestContext.WriteLine("maior salto: " + host.maxJumpM + " m; bytes: " + net.a.bytesSent + " / " + net.b.bytesSent);
            Assert.Less(net.a.bytesSent, 30000, "A corrida inteira tem que ser leve");
        }

        [Test]
        public void RedLight_BurnsOnlyWhoLeftFirst_OnBothDevices()
        {
            Open(0.15f, 0.05f);
            host.reaction = -0.10f;
            guest.reaction = -0.25f;
            RaceToTheEnd();
            AssertSameStory();
            Assert.AreEqual(LaneFoul.Queimou, guest.result.Player.foul);
            Assert.AreEqual(LaneFoul.None, host.result.Player.foul);
            Assert.IsTrue(host.result.playerWon);

            host.reaction = -0.05f;
            guest.reaction = 0.2f;
            RaceToTheEnd();
            AssertSameStory();
            Assert.AreEqual(LaneFoul.Queimou, host.result.Player.foul);
            Assert.IsTrue(guest.result.playerWon);
        }

        [Test]
        public void ReleasingTheBrakeWhileTheTreeOrderTravels_IsNotARedLight()
        {
            Open(0.2f, 0f);
            guest.blip = true;
            RaceToTheEnd();
            AssertSameStory();
            Assert.IsFalse(guest.result.Player.redLight);
            Assert.IsTrue(guest.result.Player.finished);
        }

        [Test]
        public void NotLaunching_LosesOnBothDevices()
        {
            Open(0.08f, 0.02f);
            guest.neverLaunch = true;
            RaceToTheEnd();
            AssertSameStory();
            Assert.AreEqual(LaneFoul.NaoLargou, guest.result.Player.foul);
            Assert.IsTrue(host.result.playerWon);
        }

        [Test]
        public void ExactTie_HasTheSameWinnerOnBothDevices()
        {
            Open(0.05f, 0f, "uninho_bota", "uninho_bota");
            RaceToTheEnd();
            AssertSameStory();
            Assert.GreaterOrEqual(host.result.winnerLane, 0);
        }

        [Test]
        public void Rematch_KeepsTheRoomAndTheScore()
        {
            Open(0.05f, 0.02f);
            for (int i = 0; i < 3; i++)
            {
                RaceToTheEnd();
                AssertSameStory();
            }

            Assert.AreEqual(3, host.room.LocalWins + host.room.OpponentWins);
            Assert.AreEqual(host.room.LocalWins, guest.room.OpponentWins);
            Assert.AreEqual(LiveRoomState.Lobby, host.room.State);
        }

        // ================================================================= quedas

        [Test]
        public void OpponentLeavingMidRun_LetsThePlayerFinish_AndDoesNotCount()
        {
            Open(0.05f, 0f);
            Ready();
            Run(120f, () => host.session != null && host.session.Opponent.launched && host.session.Player.launched);
            guest.room.Leave();
            Run(120f, () => host.result != null);
            Assert.IsNotNull(host.result);
            Assert.IsTrue(host.result.playerWon);
            Assert.AreEqual(LaneFoul.Desistiu, host.result.Opponent.foul);
            Assert.AreEqual(0, host.room.LocalWins);
            Assert.AreEqual(LiveRoomState.Closed, host.room.State);
            StringAssert.Contains("Mari saiu", host.room.CloseReason);
        }

        [Test]
        public void SilentOpponent_IsGivenUpAfterTheTimeout()
        {
            Open(0.05f, 0f);
            net.b.muted = true;
            Run(LiveRoom.SilenceTimeoutSec - 2f);
            Assert.IsTrue(host.room.IsOpen);
            Run(4f);
            Assert.IsFalse(host.room.IsOpen);
            StringAssert.Contains("parou de responder", host.room.CloseReason);
        }

        [Test]
        public void DroppedConnection_ClosesTheRoom()
        {
            Open(0.05f, 0f);
            net.a.Drop();
            Run(0.1f);
            Assert.IsFalse(host.room.IsOpen);
            StringAssert.Contains("caiu", host.room.CloseReason);
        }

        // =================================================================== sala

        [Test]
        public void ChangingTrackOrCar_ClearsReady_AndAStaleReadyDoesNotStart()
        {
            Open(0.1f, 0f);
            guest.room.SetReady(true);
            host.room.SetTrack("velopark", RaceDistance.M402, false); // cruza com o "pronto" no caminho
            host.room.SetReady(true);
            Run(1f);
            Assert.AreEqual(LiveRoomState.Lobby, host.room.State, "O pronto era para a outra distância");
            Assert.AreEqual(RaceDistance.M402, guest.room.Distance);
            Assert.IsFalse(guest.room.LocalReady);

            guest.room.SetCar(CarBuild.CreateStock(Db.GetCar("fusqueta_1600"), Db));
            Run(1f);
            Assert.AreEqual("fusqueta_1600", host.room.OpponentCar.car.id);
            guest.room.SetReady(true);
            Run(1f);
            Assert.AreEqual(LiveRoomState.Racing, host.room.State);
            Assert.AreEqual(LiveRoomState.Racing, guest.room.State);
        }

        [Test]
        public void BigCarMessage_TravelsInPieces()
        {
            Open(0.02f, 0f);
            CarBuild car = TestGarage.GolzeraTurbo(1.0f, true);
            guest.room.SetCar(car);
            Run(1f);
            Assert.AreEqual(car.car.id, host.room.OpponentCar.car.id);
            Assert.AreEqual(car.tune.boostBar, host.room.OpponentCar.tune.boostBar, 1e-3f);
        }

        [Test]
        public void GarbageFromTheNetwork_ClosesTheRoom_AndNeverThrows()
        {
            var random = new Random(3);
            for (int i = 0; i < 60; i++)
            {
                Open(0f, 0f);
                var junk = new byte[1 + random.Next(200)];
                random.NextBytes(junk);
                junk[0] = 1;
                if (junk.Length > 1) junk[1] = (byte)(i % 16);
                net.b.Send(junk, junk.Length);
                Assert.DoesNotThrow(() => Run(0.1f));
            }
        }

        [Test]
        public void DifferentGameVersions_DoNotRaceTogether()
        {
            net = new FakeNet(0.01f, 0f);
            GameDatabase other = GameDatabase.LoadOrCreateDefault();
            CarData car = other.GetCar("uninho_bota");
            float before = car.chassis.curbWeightKg;
            try
            {
                host = new Player { room = new LiveRoom(net.a, true, "ABC123", "Renan", Db) };
                car.chassis.curbWeightKg = before + 10f;
                guest = new Player { room = new LiveRoom(net.b, false, null, "Mari", other) };
            }
            finally
            {
                car.chassis.curbWeightKg = before;
            }

            Run(1f);
            Assert.IsFalse(host.room.IsOpen);
            Assert.IsFalse(guest.room.IsOpen);
            StringAssert.Contains("versões diferentes", host.room.CloseReason);
            StringAssert.Contains("versões diferentes", guest.room.CloseReason);
        }

        [Test]
        public void SameGame_WithRoundingFromAnotherDevice_StillRacesTogether()
        {
            // PC e celular fazem as mesmas contas, mas a última casa pode sair diferente; e um texto de ficha
            // pode trazer vírgula num aparelho e ponto no outro.
            GameDatabase other = GameDatabase.LoadOrCreateDefault();
            CatalogMark mine = LiveProtocol.MarkOf(Db);
            var weights = new List<float>();
            string text = other.cars[0].description;
            CatalogMark theirs;
            try
            {
                foreach (CarData car in other.cars)
                {
                    weights.Add(car.chassis.curbWeightKg);
                    car.chassis.curbWeightKg = car.chassis.curbWeightKg * 1.0000002f;
                }

                other.cars[0].description = text + " 1,5 kg";
                theirs = LiveProtocol.MarkOf(other);
            }
            finally
            {
                for (int i = 0; i < weights.Count; i++) other.cars[i].chassis.curbWeightKg = weights[i];
                other.cars[0].description = text;
            }

            Assert.AreNotEqual(mine.numbers, theirs.numbers);
            Assert.IsTrue(mine.Matches(theirs), mine + " e " + theirs);
        }

        [Test]
        public void RoomCode_ForgivesHowItWasTyped()
        {
            Assert.AreEqual("AB12CD", RoomCode.Clean(" ab1-2cd "));
            Assert.IsTrue(RoomCode.LooksComplete("AB12CD"));
            Assert.IsFalse(RoomCode.LooksComplete("AB1"));
            Assert.AreEqual("", RoomCode.Clean(null));
        }

        [Test]
        public void PlayerName_ArrivesClean()
        {
            Assert.AreEqual("b", LiveProtocol.CleanName("<b>\n"));
            Assert.AreEqual("Adversário", LiveProtocol.CleanName("  "));
            Assert.AreEqual(LiveProtocol.MaxNameLength, LiveProtocol.CleanName(new string('x', 200)).Length);
        }
    }
}
