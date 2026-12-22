using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Treino livre da carreira: o carro selecionado, sozinho, na pista e na distância que o jogador
    /// escolher. Não cobra nada e não gasta peça; serve para testar o acerto antes de pagar uma etapa.
    /// </summary>
    public sealed class PracticeScreen : GameScreen
    {
        private static readonly RaceDistance[] Distances = { RaceDistance.M201, RaceDistance.M402, RaceDistance.M804 };

        public override string MusicId
        {
            get { return RachaBrasil.Audio.MusicCatalog.Career; }
        }

        public override string BackdropShot
        {
            get { return "corrida"; }
        }

        private PerformanceSummary summary;
        private string blockedReason;
        private bool stale = true;

        public override void OnShow()
        {
            // A pista guardada some do catálogo? Volta para a da próxima etapa.
            if (Database.GetTrack(Profile.practiceTrackId) == null)
            {
                CareerEvent next = Career.NextEvent;
                TrackData nextTrack = next != null ? Database.GetTrack(next.trackId) : null;
                Profile.practiceTrackId = (nextTrack ?? Database.tracks[0]).id;
                Profile.practiceDistance = next != null ? (int)next.distance : 0;
            }

            stale = true;
        }

        private TrackData Track
        {
            get { return Database.GetTrack(Profile.practiceTrackId) ?? Database.tracks[0]; }
        }

        private RaceDistance Distance
        {
            get { return CareerPractice.FitDistance(Track, (RaceDistance)Mathf.Clamp(Profile.practiceDistance, 0, 2)); }
        }

        private void Changed()
        {
            stale = true;
            App.MarkDirty();
        }

        private RaceSetup BuildSetup()
        {
            RaceSetup setup = CareerPractice.CreateSetup(Profile.ActiveCar, Track, Distance, Profile.playerName, App.NextSeed());
            App.ApplyRaceSettings(setup);
            return setup;
        }

        private void Refresh()
        {
            if (!stale) return;
            stale = false;
            summary = null;
            CarBuild build = Profile.ActiveCar;
            if (build == null)
            {
                blockedReason = "Você ainda não tem carro. Passe na concessionária.";
                return;
            }

            summary = CarPhysicsCalculator.Evaluate(build, Track, Distance, CategoryRules.Classify(build));
            if (!BuildSetup().Validate(out blockedReason)) return;
            blockedReason = null;
        }

        public override void Draw()
        {
            Refresh();
            App.Header("TREINO LIVRE", "Escolha a pista e a distância: sem adversário, sem custo e sem desgaste", true);
            Rect area = ContentArea;
            float bottomHeight = Mathf.Clamp(area.height * 0.48f, 200f, 284f);
            var tracks = new Rect(area.x, area.y, area.width, area.height - bottomHeight - 12f);
            DrawTracks(tracks);
            DrawBottom(new Rect(area.x, tracks.yMax + 12f, area.width, bottomHeight));
        }

        // =====================================================================
        //  CARTÕES DAS PISTAS
        // =====================================================================

        private void DrawTracks(Rect rect)
        {
            Ui.Label(new Rect(rect.x, rect.y, rect.width, 18f), "PISTA", 12, UiTheme.Yellow);
            const int columns = 4;
            const float gap = 12f;
            float top = rect.y + 22f;
            int rows = Mathf.CeilToInt((Database.tracks.Count + 1) / (float)columns);
            float cardWidth = (rect.width - gap * (columns - 1)) / columns;
            float cardHeight = Mathf.Min(116f, (rect.yMax - top - gap * (rows - 1)) / rows);
            TrackData current = Track;

            for (int i = 0; i < Database.tracks.Count; i++)
            {
                TrackData track = Database.tracks[i];
                var card = new Rect(rect.x + (i % columns) * (cardWidth + gap), top + (i / columns) * (cardHeight + gap), cardWidth, cardHeight);
                if (TrackCard(card, track, track == current) && track != current)
                {
                    Profile.practiceTrackId = track.id;
                    // A distância escolhida fica, se a pista nova tiver; senão vai para a que ela tem.
                    Profile.practiceDistance = (int)CareerPractice.FitDistance(track, Distance);
                    Changed();
                }
            }

            // A casa que sobra na grade explica as siglas do preparo.
            int last = Database.tracks.Count;
            if (last % columns != 0)
            {
                var info = new Rect(rect.x + (last % columns) * (cardWidth + gap), top + (last / columns) * (cardHeight + gap), cardWidth, cardHeight);
                UiSkin.Stroke(info, UiTheme.Line, 1f, 8f);
                Ui.Label(new Rect(info.x + 12f, info.y + 6f, info.width - 24f, info.height - 12f),
                    "Cola, Alto e Médio: pista tratada, largada no pinheirinho. No Prep: asfalto cru, largada na lanterna.", 13,
                    UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            }
        }

        private bool TrackCard(Rect rect, TrackData track, bool selected)
        {
            bool clicked = Ui.Button(rect, "", ButtonKind.Normal);
            if (selected)
            {
                UiSkin.Glow(rect, UiTheme.WithAlpha(UiTheme.Yellow, 0.35f), 12f);
                UiSkin.Stroke(rect, UiTheme.Yellow, 2f, 8f);
            }

            float x = rect.x + 12f;
            float w = rect.width - 24f;
            bool roomy = rect.height >= 96f;
            int nameSize = roomy ? 21 : 18;
            Ui.Label(new Rect(x, rect.y + 6f, w, 28f), track.displayName, nameSize, UiTheme.Text, TextAnchor.MiddleLeft, true, true);
            if (roomy) Ui.Label(new Rect(x, rect.y + 32f, w, 20f), track.location, 13, UiTheme.TextDim, TextAnchor.MiddleLeft, false);

            // Selo do preparo e as distâncias da pista, no pé do cartão.
            string prep = PrepLabel(track.prepLevel);
            float chipWidth = Ui.TextWidth(prep, 11) + 14f;
            float chipY = rect.yMax - (roomy ? 30f : 26f);
            UiSkin.Fill(new Rect(x, chipY, chipWidth, 19f), PrepColor(track.prepLevel), 4f);
            Ui.Label(new Rect(x, chipY, chipWidth, 19f), prep, 11, UiTheme.BackgroundDeep, TextAnchor.MiddleCenter);
            Ui.Label(new Rect(x + chipWidth + 8f, chipY - 1f, w - chipWidth - 8f, 21f), DistanceList(track), 13, UiTheme.TextDim,
                TextAnchor.MiddleLeft, false);
            return clicked;
        }

        private static string PrepLabel(TrackPrepLevel level)
        {
            switch (level)
            {
                case TrackPrepLevel.VHT: return "COLA";
                case TrackPrepLevel.Alto: return "ALTO";
                case TrackPrepLevel.Medio: return "MÉDIO";
                default: return "NO PREP";
            }
        }

        private static Color PrepColor(TrackPrepLevel level)
        {
            switch (level)
            {
                case TrackPrepLevel.VHT: return UiTheme.Green;
                case TrackPrepLevel.Alto: return UiTheme.Blue;
                case TrackPrepLevel.Medio: return UiTheme.Yellow;
                default: return UiTheme.Orange;
            }
        }

        private static string DistanceList(TrackData track)
        {
            string text = "";
            for (int i = 0; i < Distances.Length; i++)
            {
                if (!track.Supports(Distances[i])) continue;
                string number = Distances[i].ToLabel().Replace(" m", "");
                text += text.Length == 0 ? number : " · " + number;
            }

            return text + " m";
        }

        // =====================================================================
        //  FAIXA DE BAIXO: CARRO, DISTÂNCIA, PREVISÃO E LARGADA
        // =====================================================================

        private void DrawBottom(Rect rect)
        {
            Ui.Panel(rect);
            var inner = new Rect(rect.x + 20f, rect.y + 14f, rect.width - 40f, rect.height - 28f);
            float carWidth = Mathf.Min(360f, inner.width * 0.31f);
            float distanceWidth = Mathf.Min(330f, inner.width * 0.27f);
            const float gap = 24f;
            DrawCar(new Rect(inner.x, inner.y, carWidth, inner.height));
            DrawDistance(new Rect(inner.x + carWidth + gap, inner.y, distanceWidth, inner.height));
            float forecastX = inner.x + carWidth + distanceWidth + gap * 2f;
            DrawForecast(new Rect(forecastX, inner.y, inner.xMax - forecastX, inner.height));
        }

        private void DrawCar(Rect rect)
        {
            CarBuild build = Profile.ActiveCar;
            Ui.Label(new Rect(rect.x, rect.y, rect.width, 18f), "SEU CARRO", 12, UiTheme.Yellow);
            if (build == null || summary == null)
            {
                Ui.Label(new Rect(rect.x, rect.y + 24f, rect.width, 40f), "Sua garagem está vazia.", 16, UiTheme.TextDim);
                return;
            }

            float y = rect.y + 22f;
            const float buttons = 42f;
            float previewHeight = Mathf.Clamp(rect.height - 22f - 4f - 26f - 20f - 8f - buttons - 4f, 44f, 96f);
            Ui.Box(new Rect(rect.x, y, rect.width, previewHeight), UiTheme.PanelDark);
            UiWidgets.DrawCar(Ui, new Rect(rect.x + 24f, y + 6f, rect.width - 48f, previewHeight - 12f), build);
            y += previewHeight + 4f;
            Ui.Label(new Rect(rect.x, y, rect.width, 26f), build.car.NameWithYear, 20, UiTheme.Text, TextAnchor.MiddleLeft, true, true);
            y += 26f;
            string category = CategoryRules.HasOfficialCategory(build) ? ShortCategory(CategoryRules.Classify(build).ToLabel()) : "regra livre";
            Ui.Label(new Rect(rect.x, y, rect.width, 20f), UiWidgets.SpecLine(build, summary) + " · " + category, 13, UiTheme.TextDim,
                TextAnchor.MiddleLeft, false);

            float by = rect.yMax - buttons;
            float half = (rect.width - 8f) * 0.5f;
            if (Ui.Button(new Rect(rect.x, by, half, buttons), "OFICINA", ButtonKind.Normal, true, 16))
                App.Push(new WorkshopScreen(build, Profile, "OFICINA"));
            if (Ui.Button(new Rect(rect.x + half + 8f, by, half, buttons), "DINAMÔMETRO", ButtonKind.Normal, true, 16))
                App.Push(new DynoScreen(build, Track, "Carreira"));
        }

        private void DrawDistance(Rect rect)
        {
            TrackData track = Track;
            RaceDistance distance = Distance;
            Ui.Label(new Rect(rect.x, rect.y, rect.width, 18f), "DISTÂNCIA", 12, UiTheme.Yellow);
            const float gap = 8f;
            float top = rect.y + 24f;
            float buttonHeight = Mathf.Clamp((rect.yMax - top - gap * 2f) / 3f, 36f, 52f);
            for (int i = 0; i < Distances.Length; i++)
            {
                RaceDistance option = Distances[i];
                bool has = track.Supports(option);
                string label = has ? option.ToLabel() : option.ToLabel() + " · " + MissingDistanceNote(option);
                var button = new Rect(rect.x, top + i * (buttonHeight + gap), rect.width, buttonHeight);
                if (Ui.Button(button, label, option == distance ? ButtonKind.Selected : ButtonKind.Normal, has, has ? 22 : 17) &&
                    option != distance)
                {
                    Profile.practiceDistance = (int)option;
                    Changed();
                }
            }
        }

        private void DrawForecast(Rect rect)
        {
            TrackData track = Track;
            RaceDistance distance = Distance;
            Ui.Label(new Rect(rect.x, rect.y, rect.width, 18f), "PREVISÃO · " + track.displayName.ToUpper() + " " + distance.ToLabel().ToUpper(),
                12, UiTheme.Yellow);
            bool compact = rect.height < 220f;
            float goHeight = compact ? 52f : 60f;
            var go = new Rect(rect.x, rect.yMax - goHeight, rect.width, goHeight);
            float y = rect.y + 22f;

            if (summary != null)
            {
                RunResult run = summary.predictedRun;
                float bigHeight = compact ? 44f : 58f;
                Ui.Label(new Rect(rect.x, y, rect.width, bigHeight), run.finished ? Num(run.elapsedTime, 3) + " s" : "não completa",
                    compact ? 42 : 56, run.finished ? UiTheme.Text : UiTheme.Red, TextAnchor.MiddleLeft, true, true);
                y += bigHeight + 2f;
                Ui.Label(new Rect(rect.x, y, rect.width, 20f),
                    "60 pés " + (run.time60ft >= 0f ? Num(run.time60ft, 3) + " s" : "—") + "   ·   Final " +
                    (run.finished ? Num(run.trapSpeedKmh, 1) + " km/h" : "—"), 15, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                y += 22f;

                BestTime best = Profile.GetBestTime(track.id, distance);
                string extra = "Risco por puxada " + UiWidgets.Percent(summary.breakdown.totalRisk) + " · melhor na carreira: " +
                               (best != null ? Num(best.elapsedTime, 3) + " s" : "—");
                if (blockedReason == null && y + 20f <= go.y - 6f)
                    Ui.Label(new Rect(rect.x, y, rect.width, 20f), extra, 14, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            }

            if (blockedReason != null)
            {
                float height = Ui.TextHeight(blockedReason, 13, rect.width, false);
                Ui.Label(new Rect(rect.x, go.y - height - 6f, rect.width, height), blockedReason, 13, UiTheme.Orange, TextAnchor.UpperLeft, false);
            }

            bool canGo = blockedReason == null;
            if (Ui.Button(go, canGo ? "TREINAR" : "NÃO PODE", ButtonKind.Primary, canGo, compact ? 24 : 28, canGo ? UiIcon.Flag : UiIcon.None)) Go();
        }

        /// <summary>"Traseira Aspirada (TA)" vira "TA"; sem sigla, fica o nome inteiro.</summary>
        private static string ShortCategory(string label)
        {
            int open = label.LastIndexOf('(');
            int close = label.LastIndexOf(')');
            return open >= 0 && close > open + 1 ? label.Substring(open + 1, close - open - 1) : label;
        }

        private string MissingDistanceNote(RaceDistance option)
        {
            TrackData only = null;
            int count = 0;
            for (int i = 0; i < Database.tracks.Count; i++)
            {
                if (!Database.tracks[i].Supports(option)) continue;
                only = Database.tracks[i];
                count++;
            }

            if (count != 1) return "não nesta pista";
            string name = only.displayName;
            return "só no " + (name.StartsWith("Aeroporto") ? "Aeroporto" : name);
        }

        public override void OnConfirm()
        {
            Refresh();
            if (blockedReason == null) Go();
        }

        private void Go()
        {
            App.SaveNow();
            App.Push(RaceScreen.ForPractice(BuildSetup));
        }
    }
}
