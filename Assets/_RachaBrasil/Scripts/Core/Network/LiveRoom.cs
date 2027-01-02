using System;
using System.IO;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Race;
using RachaBrasil.Save;
using UnityEngine;

namespace RachaBrasil.Network
{
    public enum LiveRoomState
    {
        /// <summary>Esperando o amigo entrar e se apresentar.</summary>
        Waiting = 0,
        /// <summary>Os dois na sala, escolhendo carro e pista.</summary>
        Lobby = 1,
        Racing = 2,
        Closed = 3
    }

    /// <summary>
    /// A sala do x1 ao vivo, igual nos dois aparelhos. Quem criou (<see cref="IsHost"/>) escolhe a pista e
    /// dá a partida quando os dois estão prontos; cada um escolhe o próprio carro. Depois da corrida a sala
    /// continua aberta para a revanche, com o placar.
    ///
    /// Não sabe nada de internet: fala com o outro aparelho por um <see cref="ILiveLink"/>.
    /// </summary>
    public sealed class LiveRoom : ILiveRaceSender
    {
        private const float PingEverySec = 1f;
        /// <summary>Sem nenhuma notícia por este tempo, o outro é dado como fora.</summary>
        public const float SilenceTimeoutSec = 12f;
        private const float HelloTimeoutSec = 15f;

        private readonly ILiveLink link;
        private readonly GameDatabase database;
        private readonly string localName;
        private readonly CatalogMark catalog;
        private readonly byte[] packet = new byte[LiveProtocol.MaxPacketBytes];
        private readonly MemoryStream incoming = new MemoryStream();

        private bool helloSent;
        private bool helloReceived;
        private bool opponentCarReceived;
        private float sinceSent;
        private float sinceReceived;
        /// <summary>Número da escolha de pista: um "pronto" dado para a pista anterior não vale.</summary>
        private int trackRevision;
        private SavedCar localCar;

        public bool IsHost { get; private set; }
        public LiveRoomState State { get; private set; }
        /// <summary>Por que a sala fechou, em pt-BR.</summary>
        public string CloseReason { get; private set; }
        /// <summary>Código para o amigo entrar (só em quem criou).</summary>
        public string Code { get; private set; }

        public string OpponentName { get; private set; }
        public CarBuild OpponentCar { get; private set; }
        public string TrackId { get; private set; }
        public RaceDistance Distance { get; private set; }
        public bool ProTree { get; private set; }
        public bool LocalReady { get; private set; }
        public bool OpponentReady { get; private set; }
        public int LocalWins { get; private set; }
        public int OpponentWins { get; private set; }
        /// <summary>A corrida em andamento. Nula na sala.</summary>
        public LiveOpponent Race { get; private set; }

        public bool IsOpen
        {
            get { return State != LiveRoomState.Closed; }
        }

        public LiveRoom(ILiveLink link, bool isHost, string code, string localName, GameDatabase database)
        {
            this.link = link;
            this.database = database;
            this.localName = LiveProtocol.CleanName(localName);
            catalog = LiveProtocol.MarkOf(database);
            IsHost = isHost;
            Code = code;
            OpponentName = "Adversário";
            State = LiveRoomState.Waiting;
        }

        // =====================================================================
        //  ESCOLHAS DO JOGADOR
        // =====================================================================

        /// <summary>O carro deste jogador. Trocar de carro tira o "pronto".</summary>
        public void SetCar(CarBuild car)
        {
            localCar = SaveMapper.ToSaved(car);
            if (State == LiveRoomState.Racing || State == LiveRoomState.Closed) return;
            SetReady(false);
            if (helloReceived) SendCar();
        }

        /// <summary>Pista, distância e pinheirinho. Só quem criou a sala escolhe; tira o "pronto" dos dois.</summary>
        public void SetTrack(string trackId, RaceDistance distance, bool proTree)
        {
            if (!IsHost || State == LiveRoomState.Racing || State == LiveRoomState.Closed) return;
            if (TrackId == trackId && Distance == distance && ProTree == proTree) return;
            TrackId = trackId;
            Distance = distance;
            ProTree = proTree;
            trackRevision++;
            LocalReady = OpponentReady = false;
            if (helloReceived) SendTrack();
        }

        public void SetReady(bool ready)
        {
            if (State != LiveRoomState.Lobby || ready == LocalReady) return;
            string reason;
            if (ready && !CanRace(out reason)) return;
            LocalReady = ready;
            Write(LiveMessage.Ready, w =>
            {
                w.Write(ready);
                w.Write(trackRevision);
            });
            TryStart();
        }

        /// <summary>Dá para marcar "pronto"? Se não, por quê.</summary>
        public bool CanRace(out string reason)
        {
            reason = null;
            if (State != LiveRoomState.Lobby || localCar == null || TrackId == null || !opponentCarReceived)
            {
                reason = "Esperando o outro jogador.";
                return false;
            }

            return CreateSetup(1, new LiveOpponent(IsHost, null)).Validate(out reason);
        }

        public void Leave()
        {
            Close("Você saiu da sala.", "");
        }

        // =====================================================================
        //  CORRIDA
        // =====================================================================

        /// <summary>Monta a corrida que acabou de ser combinada.</summary>
        public RaceSetup CreateRaceSetup(int seed)
        {
            return CreateSetup(seed, Race);
        }

        private RaceSetup CreateSetup(int seed, LiveOpponent opponent)
        {
            RaceSetup setup = RaceSetup.Create(database.GetTrack(TrackId), Distance, SaveMapper.ToBuild(localCar, database),
                OpponentCar, null, seed);
            setup.mode = GameMode.Multiplayer;
            setup.playerName = localName;
            setup.opponentName = OpponentName;
            setup.liveOpponent = opponent;
            // Entre amigos entra qualquer carro em qualquer pista; o resto das regras continua valendo.
            setup.openClass = true;
            setup.classLabel = "X1 AO VIVO";
            if (ProTree && setup.treeMode == TreeMode.Completo) setup.treeMode = TreeMode.Pro;
            return setup;
        }

        /// <summary>
        /// A corrida acabou neste aparelho: anota o placar e volta para a sala. Falso se ela não valeu (o
        /// outro caiu no meio).
        /// </summary>
        public bool FinishRace(RaceResult result)
        {
            if (Race == null) return false;
            bool counts = Race.Result != null;
            Race = null;
            if (counts && result.winnerLane == 0) LocalWins++;
            if (counts && result.winnerLane == 1) OpponentWins++;
            if (State == LiveRoomState.Racing) State = LiveRoomState.Lobby;
            return counts;
        }

        private void TryStart()
        {
            if (!IsHost || State != LiveRoomState.Lobby || !LocalReady || !OpponentReady) return;
            Write(LiveMessage.Start, null);
            BeginRace();
        }

        private void BeginRace()
        {
            LocalReady = OpponentReady = false;
            Race = new LiveOpponent(IsHost, this);
            State = LiveRoomState.Racing;
        }

        // =====================================================================
        //  QUADRO
        // =====================================================================

        public void Tick(float deltaTime)
        {
            if (State == LiveRoomState.Closed) return;
            link.Tick();

            // Primeiro o que já chegou: a despedida do outro explica melhor do que "a conexão caiu".
            byte[] data;
            while (State != LiveRoomState.Closed && (data = link.Receive()) != null) ReceivePacket(data);
            if (State == LiveRoomState.Closed) return;

            if (link.State == LiveLinkState.Closed)
            {
                Close(helloReceived ? "A conexão com " + OpponentName + " caiu." : "A conexão da sala caiu.", null);
                return;
            }

            if (link.State != LiveLinkState.Connected) return;

            SendHello();

            // Um quadro que demorou (troca de tela, aplicativo em segundo plano) não conta como silêncio do outro.
            float elapsed = Mathf.Min(deltaTime, 0.25f);
            sinceSent += elapsed;
            sinceReceived += elapsed;
            if (sinceSent >= PingEverySec) Write(LiveMessage.Ping, null);
            if (sinceReceived >= (helloReceived ? SilenceTimeoutSec : HelloTimeoutSec))
                Close(OpponentName + " parou de responder.", "");
        }

        /// <summary>A apresentação é sempre a primeira mensagem, mesmo quando a do outro chega antes.</summary>
        private void SendHello()
        {
            if (helloSent) return;
            helloSent = true;
            sinceReceived = 0f;
            Write(LiveMessage.Hello, w =>
            {
                w.Write(LiveProtocol.Version);
                w.Write(NetworkRules.RulesVersion);
                w.Write(catalog.ids);
                w.Write(catalog.numbers);
                w.Write(localName);
            });
        }

        private void ReceivePacket(byte[] data)
        {
            sinceReceived = 0f;
            try
            {
                if (data.Length < 1 || incoming.Length + data.Length > LiveProtocol.MaxMessageBytes)
                    throw new InvalidDataException("pacote de tamanho inválido");
                incoming.Write(data, 1, data.Length - 1);
                if (data[0] == 0) return;

                byte[] message = incoming.ToArray();
                incoming.SetLength(0);
                using (var reader = new BinaryReader(new MemoryStream(message)))
                    Handle((LiveMessage)reader.ReadByte(), reader);
            }
            catch (Exception)
            {
                // O que vem de fora não é de confiança: qualquer mensagem estragada fecha a sala, nunca o jogo.
                Close("A conexão recebeu dados que o jogo não entende.", "O outro aparelho recebeu dados que não entende.");
            }
        }

        private void Handle(LiveMessage type, BinaryReader r)
        {
            if (!helloReceived && type != LiveMessage.Hello && type != LiveMessage.Ping && type != LiveMessage.Bye)
                throw new InvalidDataException("mensagem antes da apresentação");

            switch (type)
            {
                case LiveMessage.Ping:
                    return;
                case LiveMessage.Bye:
                    string why = r.ReadString();
                    Close(why.Length > 0 ? why : OpponentName + " saiu da sala.", null);
                    return;
                case LiveMessage.Hello:
                    ReceiveHello(r);
                    return;
                case LiveMessage.Track:
                    ReceiveTrack(r);
                    return;
                case LiveMessage.Car:
                    ReceiveCar(r);
                    return;
                case LiveMessage.Ready:
                    bool ready = r.ReadBoolean();
                    int revision = r.ReadInt32();
                    OpponentReady = ready && revision == trackRevision && opponentCarReceived;
                    TryStart();
                    return;
                case LiveMessage.Start:
                    if (IsHost || State != LiveRoomState.Lobby || localCar == null || !opponentCarReceived || TrackId == null)
                        throw new InvalidDataException("largada fora de hora");
                    BeginRace();
                    return;
            }

            // Daqui para baixo é mensagem de corrida.
            if (Race == null) throw new InvalidDataException("mensagem de corrida fora da corrida");
            switch (type)
            {
                case LiveMessage.Status:
                    Race.ReceiveStatus(LiveProtocol.ReadStatus(r));
                    break;
                case LiveMessage.Tree:
                    if (IsHost) throw new InvalidDataException("pinheirinho de quem não criou a sala");
                    Race.ReceiveTree(LiveProtocol.Number(r, 0f, 30f));
                    break;
                case LiveMessage.Launch:
                    float reaction = LiveProtocol.Number(r, -60f, 60f);
                    Race.ReceiveLaunch(reaction, LiveProtocol.Number(r, 0f, 1.5f));
                    break;
                case LiveMessage.Samples:
                    int first;
                    GhostSample[] samples = LiveProtocol.ReadSamples(r, out first);
                    if (!Race.ReceiveSamples(first, samples)) throw new InvalidDataException("telemetria fora de ordem");
                    break;
                case LiveMessage.Marks:
                    Race.ReceiveMarks(LiveProtocol.ReadMarks(r));
                    break;
                case LiveMessage.Result:
                    Race.ReceiveResult(LiveProtocol.ReadResult(r));
                    break;
                default:
                    throw new InvalidDataException("mensagem desconhecida");
            }
        }

        private void ReceiveHello(BinaryReader r)
        {
            // O detalhe entre parênteses diz, num print, qual das conferências não bateu.
            string detail = null;
            int version = r.ReadInt32();
            if (version != LiveProtocol.Version)
            {
                detail = "conexão " + LiveProtocol.Version + " e " + version;
            }
            else
            {
                int rules = r.ReadInt32();
                CatalogMark other;
                other.ids = r.ReadInt32();
                other.numbers = r.ReadDouble();
                if (rules != NetworkRules.RulesVersion) detail = "regras " + NetworkRules.RulesVersion + " e " + rules;
                else if (!catalog.Matches(other)) detail = "fichas " + catalog + " e " + other;
            }

            if (detail != null)
            {
                string reason = "Os dois jogos estão em versões diferentes. Atualizem os dois e tentem de novo. (" + detail + ")";
                Close(reason, reason);
                return;
            }

            if (helloReceived) throw new InvalidDataException("apresentação repetida");
            OpponentName = LiveProtocol.CleanName(r.ReadString());
            helloReceived = true;
            State = LiveRoomState.Lobby;
            SendHello();
            if (IsHost && TrackId != null) SendTrack();
            if (localCar != null) SendCar();
        }

        private void ReceiveTrack(BinaryReader r)
        {
            if (IsHost) throw new InvalidDataException("só quem criou a sala escolhe a pista");
            string id = r.ReadString();
            int distance = r.ReadByte();
            bool pro = r.ReadBoolean();
            int revision = r.ReadInt32();
            TrackData track = database.GetTrack(id);
            if (track == null || !Enum.IsDefined(typeof(RaceDistance), distance) || !track.Supports((RaceDistance)distance))
                throw new InvalidDataException("pista desconhecida");
            TrackId = id;
            Distance = (RaceDistance)distance;
            ProTree = pro;
            trackRevision = revision;
            LocalReady = OpponentReady = false;
        }

        private void ReceiveCar(BinaryReader r)
        {
            CarBuild car = SaveMapper.ToBuild(JsonUtility.FromJson<SavedCar>(r.ReadString()), database);
            if (car == null) throw new InvalidDataException("carro desconhecido");
            OpponentReady = false;
            OpponentCar = car;
            opponentCarReceived = true;
        }

        // =====================================================================
        //  ENVIO
        // =====================================================================

        private void SendTrack()
        {
            Write(LiveMessage.Track, w =>
            {
                w.Write(TrackId);
                w.Write((byte)Distance);
                w.Write(ProTree);
                w.Write(trackRevision);
            });
        }

        private void SendCar()
        {
            Write(LiveMessage.Car, w => w.Write(JsonUtility.ToJson(localCar)));
        }

        void ILiveRaceSender.SendStatus(LiveStatus status)
        {
            Write(LiveMessage.Status, w => LiveProtocol.Write(w, status));
        }

        void ILiveRaceSender.SendTree(float delaySec)
        {
            Write(LiveMessage.Tree, w => w.Write(delaySec));
        }

        void ILiveRaceSender.SendLaunch(float reactionTime, float tireTempAtLaunch)
        {
            Write(LiveMessage.Launch, w =>
            {
                w.Write(reactionTime);
                w.Write(tireTempAtLaunch);
            });
        }

        void ILiveRaceSender.SendSamples(int firstIndex, GhostSample[] samples, int count)
        {
            Write(LiveMessage.Samples, w => LiveProtocol.Write(w, firstIndex, samples, count));
        }

        void ILiveRaceSender.SendMarks(GhostTrace marks)
        {
            Write(LiveMessage.Marks, w => LiveProtocol.Write(w, marks));
        }

        void ILiveRaceSender.SendResult(LaneResult result)
        {
            Write(LiveMessage.Result, w => LiveProtocol.Write(w, result));
        }

        private void Write(LiveMessage type, Action<BinaryWriter> content)
        {
            if (State == LiveRoomState.Closed || link.State != LiveLinkState.Connected) return;
            sinceSent = 0f;
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write((byte)type);
                if (content != null) content(writer);
                writer.Flush();
                LiveProtocol.Send(link, stream.ToArray(), packet);
            }
        }

        /// <param name="farewell">Motivo para o outro lado ("" = saiu). Nulo = não avisa (ele já sabe ou a conexão caiu).</param>
        private void Close(string reason, string farewell)
        {
            if (State == LiveRoomState.Closed) return;
            if (farewell != null) Write(LiveMessage.Bye, w => w.Write(farewell));
            CloseReason = reason;
            State = LiveRoomState.Closed;
            LocalReady = OpponentReady = false;
            if (Race != null) Race.ReceiveLeft();
            link.Close();
        }
    }
}
