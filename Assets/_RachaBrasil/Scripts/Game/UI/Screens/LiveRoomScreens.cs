using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Network;
using RachaBrasil.Save;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Digitar o código da sala do amigo: teclado na tela (toque ou clique), teclado do computador, ou
    /// COLAR o que veio copiado de uma conversa.
    /// </summary>
    public sealed class JoinRoomScreen : GameScreen
    {
        /// <summary>Só as letras e os números que um código de sala do Unity Relay pode ter.</summary>
        private static readonly string[] Keys = { "6789BCDFGH", "JKLMNPQRTW" };

        private string code = "";

        public override string BackdropShot
        {
            get { return "multiplayer"; }
        }

        public override void Update(float deltaTime)
        {
            string typed = App.Pointer.Typed;
            if (App.HasDialog || string.IsNullOrEmpty(typed)) return;
            for (int i = 0; i < typed.Length; i++)
            {
                if (typed[i] == '\b') Erase();
                else code = RoomCode.Clean(code + typed[i]);
            }
        }

        public override void Draw()
        {
            App.Header("ENTRAR NUMA SALA", "Digite o código que o seu amigo passou");
            Rect area = ContentArea;
            float width = Mathf.Min(area.width, 860f);
            float x = area.x + (area.width - width) * 0.5f;
            float y = area.y;

            var box = new Rect(x, y, width - 172f, 58f);
            Ui.Box(box, UiTheme.PanelDark);
            Ui.Label(box, code.Length > 0 ? code : "CÓDIGO", 30, code.Length > 0 ? UiTheme.Yellow : UiTheme.TextFaint, TextAnchor.MiddleCenter);
            if (Ui.Button(new Rect(box.xMax + 12f, y, 160f, 58f), "COLAR", ButtonKind.Normal, true, 17))
            {
                string pasted = RoomCode.Clean(GUIUtility.systemCopyBuffer);
                if (RoomCode.LooksComplete(pasted)) code = pasted;
                else App.Toast("Não há um código de sala copiado.", UiTheme.Orange);
            }

            y += 70f;
            const float gap = 8f;
            float bottom = area.yMax - 64f;
            float keyWidth = (width - gap * 9f) / 10f;
            float keyHeight = Mathf.Min(76f, (bottom - y - gap * Keys.Length) / Keys.Length);
            for (int row = 0; row < Keys.Length; row++)
            {
                string keys = Keys[row];
                float rowX = x + (width - keys.Length * (keyWidth + gap) + gap) * 0.5f;
                for (int i = 0; i < keys.Length; i++)
                    if (Ui.Button(new Rect(rowX + i * (keyWidth + gap), y, keyWidth, keyHeight), keys[i].ToString(), ButtonKind.Normal, true, 24))
                        code = RoomCode.Clean(code + keys[i]);
                y += keyHeight + gap;
            }

            y += 4f;
            if (Ui.Button(new Rect(x, y, 200f, 54f), "APAGAR", ButtonKind.Normal, code.Length > 0, 17, UiIcon.Back)) Erase();
            if (Ui.Button(new Rect(x + width - 300f, y, 300f, 54f), "ENTRAR", ButtonKind.Primary, RoomCode.LooksComplete(code), 19, UiIcon.Flag))
                Join();
        }

        public override void OnConfirm()
        {
            if (RoomCode.LooksComplete(code)) Join();
        }

        private void Erase()
        {
            if (code.Length > 0) code = code.Substring(0, code.Length - 1);
        }

        private void Join()
        {
            App.Replace(new LiveRoomScreen(code));
        }
    }

    /// <summary>
    /// A sala do x1 ao vivo: abre a conexão, mostra o código, deixa cada um escolher o carro (e quem criou,
    /// a pista) e chama a corrida quando os dois estão prontos. As regras da sala estão na
    /// <see cref="LiveRoom"/>; aqui é só tela.
    /// </summary>
    public sealed class LiveRoomScreen : GameScreen
    {
        /// <summary>Código digitado, ou nulo para criar uma sala nova.</summary>
        private readonly string joinCode;
        private bool started;
        private bool closed;
        private string error;
        private LiveRoom room;
        private bool raceShown;

        public LiveRoomScreen(string joinCode)
        {
            this.joinCode = joinCode;
        }

        public override string MusicId
        {
            get { return RachaBrasil.Audio.MusicCatalog.Multiplayer; }
        }

        public override string BackdropShot
        {
            get { return "multiplayer"; }
        }

        private SavedQuickRace Choice
        {
            get { return App.Data.quickRace; }
        }

        // =====================================================================
        //  CICLO
        // =====================================================================

        public override void OnShow()
        {
            raceShown = false;
            if (!started)
            {
                started = true;
                Connect();
                return;
            }

            // Voltou da oficina: o carro pode ter mudado.
            if (room != null && room.IsOpen) room.SetCar(App.GetSandboxCar(Choice.carId));
        }

        private void Connect()
        {
            if (joinCode == null)
            {
                App.LiveConnector.CreateRoom(reply =>
                {
                    if (!reply.ok) error = reply.error;
                    else if (closed) reply.value.link.Close();
                    else Enter(reply.value.link, true, reply.value.code);
                });
                return;
            }

            App.LiveConnector.JoinRoom(joinCode, reply =>
            {
                if (!reply.ok) error = reply.error;
                else if (closed) reply.value.Close();
                else Enter(reply.value, false, joinCode);
            });
        }

        private void Enter(ILiveLink link, bool isHost, string code)
        {
            room = App.OpenLiveRoom(link, isHost, code);
            SavedQuickRace choice = Choice;
            choice.carId = Database.GetAvailableCar(choice.carId).id;
            if (isHost) SetTrack(Database.GetTrack(choice.trackId) ?? Database.tracks[0], (RaceDistance)Mathf.Clamp(choice.distance, 0, 1));
            room.SetCar(App.GetSandboxCar(choice.carId));
        }

        private void SetTrack(TrackData track, RaceDistance distance)
        {
            if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;
            Choice.trackId = track.id;
            Choice.distance = (int)distance;
            App.MarkDirty();
            room.SetTrack(track.id, distance, Settings.proTree);
        }

        public override void Update(float deltaTime)
        {
            if (room == null || room.State != LiveRoomState.Racing || raceShown) return;
            raceShown = true;
            App.Push(RaceScreen.ForLive(room, App.NextSeed()));
        }

        public override void OnBack()
        {
            if (room != null && room.State == LiveRoomState.Lobby)
                App.Confirm("Sair da sala?", "A sala fecha para os dois.", "SAIR", Exit, ButtonKind.Danger);
            else
                Exit();
        }

        private void Exit()
        {
            closed = true;
            App.CloseLiveRoom();
            App.Back();
        }

        public override void OnConfirm()
        {
            if (error != null || (room != null && !room.IsOpen)) Exit();
        }

        // =====================================================================
        //  TELA
        // =====================================================================

        public override void Draw()
        {
            App.Header("X1 AO VIVO", room != null && room.State == LiveRoomState.Lobby
                ? "Placar da sala: você " + room.LocalWins + " × " + room.OpponentWins + " " + room.OpponentName
                : null);

            if (error != null) DrawMessage("NÃO DEU PARA CONECTAR", error);
            else if (room == null) DrawWait(joinCode == null ? "Abrindo a sala" : "Entrando na sala " + joinCode);
            else if (!room.IsOpen) DrawMessage("A SALA FECHOU", room.CloseReason);
            else if (room.State == LiveRoomState.Waiting && room.IsHost) DrawCode();
            else if (room.State == LiveRoomState.Waiting) DrawWait("Falando com o outro jogador");
            else if (room.State == LiveRoomState.Lobby) DrawLobby();
        }

        private void DrawWait(string text)
        {
            Rect area = ContentArea;
            int dots = 1 + Mathf.FloorToInt(Ui.Now * 3f) % 3;
            Ui.Label(new Rect(area.x, area.y + 90f, area.width, 40f), text + new string('.', dots), 22, UiTheme.Text, TextAnchor.MiddleCenter);
        }

        private void DrawMessage(string title, string text)
        {
            Rect area = ContentArea;
            float width = Mathf.Min(area.width, 720f);
            var panel = new Rect(area.x + (area.width - width) * 0.5f, area.y + 30f, width, 240f);
            Rect inner = Ui.Panel(panel, title);
            Ui.Label(new Rect(inner.x, inner.y, inner.width, 100f), text, 17, UiTheme.Text, TextAnchor.UpperLeft, false);
            if (Ui.Button(new Rect(inner.xMax - 220f, panel.yMax - 66f, 220f, 50f), "VOLTAR", ButtonKind.Primary, icon: UiIcon.Back)) Exit();
        }

        private void DrawCode()
        {
            Rect area = ContentArea;
            float width = Mathf.Min(area.width, 720f);
            var panel = new Rect(area.x + (area.width - width) * 0.5f, area.y + 10f, width, 330f);
            Rect inner = Ui.Panel(panel, "PASSE ESTE CÓDIGO PARA O SEU AMIGO");
            var box = new Rect(inner.x, inner.y, inner.width, 96f);
            Ui.Box(box, UiTheme.PanelDark);
            Ui.Label(box, room.Code, 56, UiTheme.Yellow, TextAnchor.MiddleCenter);

            int dots = 1 + Mathf.FloorToInt(Ui.Now * 3f) % 3;
            Ui.Label(new Rect(inner.x, box.yMax + 12f, inner.width, 28f), "Esperando o seu amigo entrar" + new string('.', dots), 17, UiTheme.Text,
                TextAnchor.MiddleCenter);
            Ui.Label(new Rect(inner.x, box.yMax + 42f, inner.width, 40f),
                "Deixe o jogo aberto: no celular, a sala cai se ele ficar muito tempo em segundo plano.", 13, UiTheme.TextDim,
                TextAnchor.UpperCenter, false);

            float half = (inner.width - 12f) * 0.5f;
            float y = panel.yMax - 68f;
            if (Ui.Button(new Rect(inner.x, y, half, 52f), "SAIR", ButtonKind.Normal, true, 17, UiIcon.Exit)) Exit();
            if (Ui.Button(new Rect(inner.x + half + 12f, y, half, 52f), "COPIAR CÓDIGO", ButtonKind.Primary, true, 17))
            {
                GUIUtility.systemCopyBuffer = room.Code;
                App.Toast("Código copiado.", UiTheme.Green);
            }
        }

        private void DrawLobby()
        {
            Rect area = ContentArea;
            DrawTrackRow(new Rect(area.x, area.y, area.width, 46f));

            const float gap = 16f;
            float cardWidth = (area.width - gap) * 0.5f;
            const float buttonHeight = 60f;
            float cardHeight = Mathf.Min(300f, area.height - 58f - buttonHeight - 12f);
            float y = area.y + 58f;
            CarBuild mine = App.GetSandboxCar(Choice.carId);
            DrawDriver(new Rect(area.x, y, cardWidth, cardHeight), "VOCÊ", mine, room.LocalReady, true);
            DrawDriver(new Rect(area.x + cardWidth + gap, y, cardWidth, cardHeight), room.OpponentName, room.OpponentCar, room.OpponentReady, false);
            y += cardHeight + 12f;

            string reason;
            bool canRace = room.CanRace(out reason);
            string label = room.LocalReady ? "CANCELAR" : "PRONTO!";
            if (Ui.Button(new Rect(area.x, y, cardWidth, buttonHeight), label, room.LocalReady ? ButtonKind.Normal : ButtonKind.Primary, canRace, 22,
                    room.LocalReady ? UiIcon.None : UiIcon.Check))
                room.SetReady(!room.LocalReady);

            string status = !canRace ? reason : (room.LocalReady ? "Esperando " + room.OpponentName + " ficar pronto..."
                : (room.OpponentReady ? room.OpponentName + " está pronto e espera você." : "A corrida começa quando os dois estiverem prontos."));
            Ui.Label(new Rect(area.x + cardWidth + gap, y, cardWidth, buttonHeight), status, 16, canRace ? UiTheme.Text : UiTheme.Orange,
                TextAnchor.MiddleCenter, false);
        }

        private void DrawTrackRow(Rect rect)
        {
            TrackData track = room.TrackId != null ? Database.GetTrack(room.TrackId) : null;
            if (track == null) return;
            if (!room.IsHost)
            {
                Ui.Box(rect, UiTheme.PanelDark);
                Ui.LabelLine(new Rect(rect.x + 14f, rect.y, rect.width - 28f, rect.height),
                    track.displayName + " · " + room.Distance.ToLabel() + " · escolha de " + room.OpponentName, 17, UiTheme.Text, TextAnchor.MiddleCenter);
                return;
            }

            int step = Ui.Stepper(new Rect(rect.x, rect.y, rect.width - 132f, rect.height), track.displayName, true, 17);
            if (step != 0)
            {
                List<TrackData> tracks = Database.tracks;
                SetTrack(tracks[(tracks.IndexOf(track) + step + tracks.Count) % tracks.Count], room.Distance);
                return;
            }

            bool both = track.supports201 && track.supports402;
            if (Ui.Button(new Rect(rect.xMax - 120f, rect.y, 120f, rect.height), room.Distance.ToLabel(), ButtonKind.Normal, both, 17))
                SetTrack(track, room.Distance == RaceDistance.M201 ? RaceDistance.M402 : RaceDistance.M201);
        }

        private void DrawDriver(Rect rect, string name, CarBuild car, bool ready, bool mine)
        {
            Ui.Panel(rect);
            Ui.Box(new Rect(rect.x, rect.y, 5f, rect.height), ready ? UiTheme.Green : UiTheme.Orange);
            float x = rect.x + 18f;
            float width = rect.width - 32f;
            Ui.LabelLine(new Rect(x, rect.y + 8f, width - 130f, 30f), name, 20, mine ? UiTheme.Blue : UiTheme.Text);
            Ui.Label(new Rect(rect.xMax - 144f, rect.y + 8f, 130f, 30f), ready ? "PRONTO" : "ESCOLHENDO", 14, ready ? UiTheme.Green : UiTheme.Orange,
                TextAnchor.MiddleRight);
            if (car == null)
            {
                Ui.Label(new Rect(x, rect.y + 50f, width, 30f), "Escolhendo o carro...", 15, UiTheme.TextDim);
                return;
            }

            float controls = mine ? 52f : 8f;
            var picture = new Rect(x, rect.y + 44f, width, rect.height - 44f - 30f - controls);
            Ui.Box(picture, UiTheme.PanelDark);
            UiWidgets.DrawCar(Ui, new Rect(picture.x + 10f, picture.y + 6f, picture.width - 20f, picture.height - 12f), car);
            Ui.LabelLine(new Rect(x, picture.yMax + 2f, width, 26f), car.car.NameWithYear + " · " + CategoryRules.Classify(car).ToLabel(), 14,
                UiTheme.TextDim);
            if (!mine) return;

            float y = rect.yMax - 50f;
            int step = Ui.Stepper(new Rect(x, y, width - 132f, 42f), "TROCAR CARRO", true, 14);
            if (step != 0)
            {
                List<CarData> cars = Database.AvailableCars;
                int index = cars.FindIndex(c => c.id == Choice.carId);
                Choice.carId = cars[(index + step + cars.Count) % cars.Count].id;
                App.MarkDirty();
                room.SetCar(App.GetSandboxCar(Choice.carId));
            }

            if (Ui.Button(new Rect(x + width - 124f, y, 124f, 42f), "OFICINA", ButtonKind.Normal, true, 14, icon: UiIcon.Wrench))
            {
                room.SetReady(false);
                App.Push(new WorkshopScreen(car, null, "OFICINA LIVRE"));
            }
        }
    }
}
