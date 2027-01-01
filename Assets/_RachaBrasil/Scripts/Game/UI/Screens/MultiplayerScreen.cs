using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Network;
using RachaBrasil.Race;
using RachaBrasil.Save;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Aba Multiplayer. Desafios e ranking conversam só com o <see cref="INetworkRaceService"/>:
    ///
    ///   DESAFIOS ...... PvP assíncrono: corre contra o fantasma (a puxada gravada) de outro piloto
    ///   RANKING ....... melhores tempos da pista
    ///   X1 AO VIVO .... cria uma sala ou entra com o código de um amigo (ver <see cref="LiveRoomScreen"/>)
    ///
    /// Hoje o serviço é o <see cref="OfflineRaceService"/> (pilotos de exemplo simulados no próprio
    /// aparelho). Trocar por um backend de verdade não muda uma linha desta tela.
    /// </summary>
    public sealed class MultiplayerScreen : GameScreen
    {
        public override string MusicId
        {
            get { return RachaBrasil.Audio.MusicCatalog.Multiplayer; }
        }

        public override string BackdropShot
        {
            get { return "multiplayer"; }
        }

        private static readonly string[] TabNames = { "X1 AO VIVO", "DESAFIOS", "RANKING" };
        private const int LiveTab = 0;

        private int tab;
        private float scroll;
        private bool loading;
        private string error;
        private List<GhostChallenge> challenges;
        private List<LeaderboardEntry> leaderboard;
        private int requestId;

        private SavedQuickRace Choice
        {
            get { return App.Data.quickRace; }
        }

        private INetworkRaceService Service
        {
            get { return App.Network; }
        }

        public override void OnShow()
        {
            SavedQuickRace choice = Choice;
            choice.carId = Database.GetAvailableCar(choice.carId).id;
            TrackData track = Database.GetTrack(choice.trackId);
            if (track == null)
            {
                track = Database.tracks[0];
                choice.trackId = track.id;
            }

            choice.distance = Mathf.Clamp(choice.distance, 0, 1);
            if (!track.Supports((RaceDistance)choice.distance)) choice.distance = track.supports201 ? 0 : 1;
            Fetch();
        }

        public override void OnHide()
        {
            requestId++; // respostas que chegarem depois são ignoradas
            Service.CancelFetches(); // a corrida fica com o quadro inteiro
        }

        /// <summary>Pede ao serviço os desafios e o ranking da pista escolhida.</summary>
        private void Fetch()
        {
            int id = ++requestId;
            Service.CancelFetches();
            loading = false;
            error = null;
            challenges = null;
            leaderboard = null;
            scroll = 0f;
            // Preparar os pilotos da casa custa caro; quem está no x1 não precisa deles.
            if (tab == LiveTab) return;
            loading = true;
            SavedQuickRace choice = Choice;
            var distance = (RaceDistance)choice.distance;

            Service.FetchChallenges(choice.trackId, distance, reply =>
            {
                if (id != requestId) return;
                loading = false;
                if (reply.ok) challenges = reply.value;
                else error = reply.error;
            });

            Service.FetchLeaderboard(choice.trackId, distance, reply =>
            {
                if (id != requestId) return;
                if (reply.ok) leaderboard = reply.value;
            });
        }

        // =====================================================================
        //  TELA
        // =====================================================================

        public override void Draw()
        {
            SavedOnline score = App.Data.online;
            App.Header("MULTIPLAYER", Service.ServiceName + " · Placar " + score.wins + " V · " + score.losses + " D");
            Rect area = ContentArea;
            SavedQuickRace choice = Choice;
            TrackData track = Database.GetTrack(choice.trackId);
            CarBuild car = App.GetSandboxCar(choice.carId);

            // ---- pista, distância e carro
            float third = (area.width - 20f) / 3f;
            int step = Ui.Stepper(new Rect(area.x, area.y, third + 60f, 42f), track.displayName, true, 15);
            if (step != 0)
            {
                int index = Database.tracks.IndexOf(track);
                TrackData next = Database.tracks[(index + step + Database.tracks.Count) % Database.tracks.Count];
                choice.trackId = next.id;
                if (!next.Supports((RaceDistance)choice.distance)) choice.distance = next.supports201 ? 0 : 1;
                App.MarkDirty();
                Fetch();
                return;
            }

            bool both = track.supports201 && track.supports402;
            if (Ui.Button(new Rect(area.x + third + 68f, area.y, 86f, 42f), ((RaceDistance)choice.distance).ToLabel(), ButtonKind.Normal, both, 15))
            {
                choice.distance = choice.distance == 0 ? 1 : 0;
                App.MarkDirty();
                Fetch();
                return;
            }

            float carX = area.x + third + 166f;
            float carWidth = area.xMax - carX - 132f;
            step = Ui.Stepper(new Rect(carX, area.y, carWidth, 42f), "Seu carro: " + car.car.NameWithYear, true, 14);
            if (step != 0)
            {
                List<CarData> cars = Database.AvailableCars;
                int index = cars.FindIndex(c => c.id == choice.carId);
                choice.carId = cars[(index + step + cars.Count) % cars.Count].id;
                App.MarkDirty();
            }

            if (Ui.Button(new Rect(area.xMax - 124f, area.y, 124f, 42f), "OFICINA", ButtonKind.Normal, true, 14, icon: UiIcon.Wrench))
                App.Push(new WorkshopScreen(car, null, "OFICINA LIVRE"));

            int before = tab;
            tab = Ui.Tabs(new Rect(area.x, area.y + 52f, Mathf.Min(area.width, 620f), 40f), TabNames, tab);
            if (tab != before)
            {
                // Saindo do x1 busca; voltando a ele, desiste. Entre desafios e ranking vale a mesma busca.
                if (before == LiveTab || tab == LiveTab) Fetch();
                scroll = 0f;
            }

            var body = new Rect(area.x, area.y + 102f, area.width, area.height - 102f);
            switch (tab)
            {
                case LiveTab: DrawLive(body); break;
                case 1: DrawChallenges(body, track); break;
                default: DrawLeaderboard(body); break;
            }
        }

        // ------------------------------------------------------------ desafios

        private void DrawChallenges(Rect rect, TrackData track)
        {
            if (loading)
            {
                int dots = 1 + Mathf.FloorToInt(Ui.Now * 3f) % 3;
                Ui.Label(new Rect(rect.x, rect.y + 40f, rect.width, 40f), "Preparando os pilotos" + new string('.', dots) + " " + Mathf.RoundToInt(Service.FetchProgress * 100f) + "%", 20, UiTheme.TextDim,
                    TextAnchor.MiddleCenter);
                return;
            }

            if (error != null || challenges == null)
            {
                Ui.Label(new Rect(rect.x, rect.y + 40f, rect.width, 60f), error ?? "Sem desafios nesta pista.", 17, UiTheme.Orange,
                    TextAnchor.MiddleCenter);
                return;
            }

            const float rowHeight = 96f;
            Ui.BeginScroll(rect, ref scroll, challenges.Count * (rowHeight + 8f) + 30f);
            float width = rect.width - 12f;
            for (int i = 0; i < challenges.Count; i++)
                DrawChallenge(new Rect(0f, i * (rowHeight + 8f), width, rowHeight), challenges[i]);

            Ui.Label(new Rect(0f, challenges.Count * (rowHeight + 8f), width, 24f),
                "Você corre contra a puxada gravada do outro piloto: a reação e o tempo dele são os de verdade.", 12, UiTheme.TextFaint,
                TextAnchor.MiddleLeft, false);
            Ui.EndScroll();
        }

        private void DrawChallenge(Rect rect, GhostChallenge challenge)
        {
            GhostRun ghost = challenge.ghost;
            CarData car = Database.GetCar(ghost.car.carId);

            Ui.Panel(rect);
            Ui.Box(new Rect(rect.x, rect.y, 5f, rect.height),
                challenge.isOwnGhost ? UiTheme.Blue : (challenge.alreadyBeaten ? UiTheme.Green : UiTheme.Orange));

            var preview = new Rect(rect.x + 14f, rect.y + 10f, 160f, rect.height - 20f);
            Ui.Box(preview, UiTheme.PanelDark);
            if (car != null) UiWidgets.DrawCar(Ui, new Rect(preview.x + 8f, preview.y + 8f, preview.width - 16f, preview.height - 16f), car);

            float x = preview.xMax + 16f;
            float width = rect.xMax - x - 230f;
            Ui.Label(new Rect(x, rect.y + 8f, width, 26f), challenge.title, 19, UiTheme.Text);
            Ui.Label(new Rect(x, rect.y + 36f, width, 20f),
                (car != null ? car.NameWithYear : ghost.car.carId) + " · " + ((RaceCategory)ghost.category).ToLabel(), 13, UiTheme.TextDim,
                TextAnchor.MiddleLeft, false);
            Ui.Label(new Rect(x, rect.y + 60f, width, 24f),
                Num(ghost.elapsedTime, 3) + " s · " + Num(ghost.trapSpeedKmh, 0) + " km/h · reação " + Num(ghost.reactionTime, 3) + " s", 15,
                UiTheme.Yellow);

            string badge = challenge.isOwnGhost ? "SEU FANTASMA" : (challenge.alreadyBeaten ? "JÁ VENCIDO" : (ghost.isBot ? "PILOTO DA CASA" : "ONLINE"));
            Ui.Label(new Rect(rect.xMax - 214f, rect.y + 8f, 200f, 20f), badge, 12,
                challenge.isOwnGhost ? UiTheme.Blue : (challenge.alreadyBeaten ? UiTheme.Green : UiTheme.TextDim), TextAnchor.MiddleRight);

            if (Ui.Button(new Rect(rect.xMax - 214f, rect.y + 36f, 200f, 48f), challenge.isOwnGhost ? "CORRER CONTRA MIM" : "DESAFIAR",
                    ButtonKind.Primary, true, 15, icon: UiIcon.Flag))
            {
                GhostChallenge chosen = challenge;
                App.SaveNow();
                App.Push(RaceScreen.ForChallenge(chosen, () => BuildSetup(chosen)));
            }
        }

        private RaceSetup BuildSetup(GhostChallenge challenge)
        {
            GhostRun ghost = challenge.ghost;
            TrackData track = Database.GetTrack(ghost.trackId);
            CarBuild player = App.GetSandboxCar(Choice.carId);
            CarBuild opponent = ghost.BuildCar(Database);

            RaceSetup setup = RaceSetup.Create(track, ghost.Distance, player, opponent, null, App.NextSeed());
            setup.mode = GameMode.Multiplayer;
            setup.opponentGhost = ghost.trace;
            setup.opponentName = ghost.ownerName;
            OnlinePlayer local = Service.LocalPlayer;
            setup.playerName = local != null ? local.displayName : "Você";
            App.ApplyRaceSettings(setup);
            return setup;
        }

        // ------------------------------------------------------------- ranking

        private void DrawLeaderboard(Rect rect)
        {
            if (leaderboard == null)
            {
                Ui.Label(new Rect(rect.x, rect.y + 40f, rect.width, 40f), loading ? "Preparando o ranking... " + Mathf.RoundToInt(Service.FetchProgress * 100f) + "%" : "Ranking indisponível nesta pista.", 18,
                    UiTheme.TextDim, TextAnchor.MiddleCenter);
                return;
            }

            const float rowHeight = 46f;
            Ui.Label(new Rect(rect.x + 14f, rect.y, 60f, 24f), "POS.", 11, UiTheme.TextDim);
            Ui.Label(new Rect(rect.x + 80f, rect.y, 300f, 24f), "PILOTO", 11, UiTheme.TextDim);
            Ui.Label(new Rect(rect.x + rect.width * 0.42f, rect.y, 300f, 24f), "CARRO", 11, UiTheme.TextDim);
            Ui.Label(new Rect(rect.xMax - 330f, rect.y, 150f, 24f), "TEMPO", 11, UiTheme.TextDim, TextAnchor.MiddleRight);
            Ui.Label(new Rect(rect.xMax - 176f, rect.y, 150f, 24f), "FINAL", 11, UiTheme.TextDim, TextAnchor.MiddleRight);

            var view = new Rect(rect.x, rect.y + 28f, rect.width, rect.height - 28f);
            Ui.BeginScroll(view, ref scroll, leaderboard.Count * (rowHeight + 4f));
            float width = view.width - 12f;
            for (int i = 0; i < leaderboard.Count; i++)
            {
                LeaderboardEntry entry = leaderboard[i];
                var row = new Rect(0f, i * (rowHeight + 4f), width, rowHeight);
                Ui.Box(row, entry.isLocalPlayer ? UiTheme.PanelLight : UiTheme.Panel);
                if (entry.isLocalPlayer) Ui.Box(new Rect(row.x, row.y, 5f, row.height), UiTheme.Blue);
                Color color = entry.isLocalPlayer ? UiTheme.Blue : UiTheme.Text;
                Ui.Label(new Rect(row.x + 14f, row.y, 60f, rowHeight), entry.position + "º", 18, entry.position == 1 ? UiTheme.Yellow : color);
                Ui.Label(new Rect(row.x + 80f, row.y, row.width * 0.42f - 90f, rowHeight), entry.playerName, 16, color);
                Ui.Label(new Rect(row.x + row.width * 0.42f, row.y, row.width * 0.30f, rowHeight), entry.carName, 14, UiTheme.TextDim,
                    TextAnchor.MiddleLeft, false);
                Ui.Label(new Rect(row.xMax - 318f, row.y, 150f, rowHeight), Num(entry.elapsedTime, 3) + " s", 17, color, TextAnchor.MiddleRight);
                Ui.Label(new Rect(row.xMax - 164f, row.y, 150f, rowHeight), Num(entry.trapSpeedKmh, 0) + " km/h", 14, UiTheme.TextDim,
                    TextAnchor.MiddleRight, false);
            }

            Ui.EndScroll();
        }

        // ---------------------------------------------------------- x1 ao vivo

        private void DrawLive(Rect rect)
        {
            float width = Mathf.Min(rect.width, 820f);
            var panel = new Rect(rect.x, rect.y, width, Mathf.Min(rect.height, 330f));
            Rect inner = Ui.Panel(panel, "X1 AO VIVO");
            float y = inner.y;
            Ui.Paragraph(inner.x, ref y, inner.width,
                "Corra contra um amigo, cada um no seu aparelho. Um cria a sala e passa o código; o outro entra com ele.", 17,
                UiTheme.Text);
            y += 6f;
            Ui.Paragraph(inner.x, ref y, inner.width,
                "Ganha a menor soma de reação e tempo de pista, medida no aparelho de cada um: internet lenta não atrapalha o " +
                "resultado. Aqui o carro não gasta nada.", 15, UiTheme.TextDim);

            string unavailable = App.LiveConnector.UnavailableReason;
            if (unavailable != null)
            {
                y += 6f;
                Ui.Paragraph(inner.x, ref y, inner.width, unavailable, 15, UiTheme.Orange);
            }

            float half = (inner.width - 12f) * 0.5f;
            float buttonY = panel.yMax - 72f;
            if (Ui.Button(new Rect(inner.x, buttonY, half, 54f), "CRIAR SALA", ButtonKind.Primary, unavailable == null, 18, UiIcon.Flag))
                App.Push(new LiveRoomScreen(null));
            if (Ui.Button(new Rect(inner.x + half + 12f, buttonY, half, 54f), "ENTRAR COM CÓDIGO", ButtonKind.Normal, unavailable == null, 18,
                    UiIcon.People))
                App.Push(new JoinRoomScreen());
        }
    }
}
