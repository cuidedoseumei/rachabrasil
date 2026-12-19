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
            App.Header("TREINO LIVRE", "Sozinho na pista, sem inscrição, sem combustível e sem desgaste", true);
            Rect area = ContentArea;
            float rightWidth = Mathf.Min(440f, area.width * 0.42f);
            var left = new Rect(area.x, area.y, area.width - rightWidth - 16f, area.height);
            var right = new Rect(left.xMax + 16f, area.y, rightWidth, area.height);
            DrawCar(left);
            DrawPractice(right);
        }

        private void DrawCar(Rect rect)
        {
            CarBuild build = Profile.ActiveCar;
            Rect inner = Ui.Panel(rect, "SEU CARRO");
            if (build == null || summary == null)
            {
                Ui.Label(new Rect(inner.x, inner.y + 40f, inner.width, 60f), "Sua garagem está vazia.", 20, UiTheme.TextDim,
                    TextAnchor.MiddleCenter);
                return;
            }

            float x = inner.x;
            float w = inner.width;
            float y = inner.y - 4f;
            float bottom = rect.yMax - 66f;

            float previewHeight = Mathf.Clamp((bottom - y) * 0.34f, 70f, 170f);
            Ui.Box(new Rect(x, y, w, previewHeight), UiTheme.PanelDark);
            UiWidgets.DrawCar(Ui, new Rect(x + 30f, y + 12f, w - 60f, previewHeight - 24f), build);
            y += previewHeight + 8f;

            Ui.Label(new Rect(x, y, w, 28f), build.car.NameWithYear, 20, UiTheme.Text);
            y += 28f;
            Ui.Label(new Rect(x, y, w, 20f), UiWidgets.SpecLine(build, summary), 14, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            y += 22f;
            string category = CategoryRules.HasOfficialCategory(build)
                ? "Categoria: " + CategoryRules.Classify(build).ToLabel()
                : "Sem categoria oficial: nas pistas tratadas corre na regra livre";
            Ui.Label(new Rect(x, y, w, 20f), category, 13, UiTheme.Blue, TextAnchor.MiddleLeft, false);
            y += 30f;

            // ---- previsão na pista e distância escolhidas
            TrackData track = Track;
            RaceDistance distance = Distance;
            Ui.Label(new Rect(x, y, w, 18f), "PREVISÃO · " + track.displayName + " " + distance.ToLabel(), 12, UiTheme.Yellow);
            y += 22f;
            RunResult run = summary.predictedRun;
            float row = bottom - y >= 150f ? 26f : 22f;
            UiWidgets.Stat(Ui, new Rect(x, y, w, row), "Tempo de pista", run.finished ? Num(run.elapsedTime, 3) + " s" : "não completa",
                run.finished ? UiTheme.Text : UiTheme.Red);
            y += row;
            UiWidgets.Stat(Ui, new Rect(x, y, w, row), "60 pés", run.time60ft >= 0f ? Num(run.time60ft, 3) + " s" : "—", UiTheme.Text);
            y += row;
            UiWidgets.Stat(Ui, new Rect(x, y, w, row), "Velocidade final", run.finished ? Num(run.trapSpeedKmh, 1) + " km/h" : "—", UiTheme.Text);
            y += row;
            UiWidgets.Stat(Ui, new Rect(x, y, w, row), "Risco por puxada",
                UiWidgets.Percent(summary.breakdown.totalRisk), UiWidgets.RiskColor(summary.breakdown.totalRisk));
            y += row;
            if (y + row <= bottom)
            {
                BestTime best = Profile.GetBestTime(track.id, distance);
                UiWidgets.Stat(Ui, new Rect(x, y, w, row), "Seu melhor na carreira aqui",
                    best != null ? Num(best.elapsedTime, 3) + " s" : "—", UiTheme.TextDim);
            }

            // ---- oficina e dinamômetro, para mexer e voltar a treinar
            float by = rect.yMax - 62f;
            float half = (w - 10f) * 0.5f;
            if (Ui.Button(new Rect(x, by, half, 50f), "OFICINA", ButtonKind.Normal, true, 17, UiIcon.Wrench))
                App.Push(new WorkshopScreen(build, Profile, "OFICINA"));
            if (Ui.Button(new Rect(x + half + 10f, by, half, 50f), "DINAMÔMETRO", ButtonKind.Normal, true, 17, UiIcon.Gauge))
                App.Push(new DynoScreen(build, track, "Carreira"));
        }

        private void DrawPractice(Rect rect)
        {
            TrackData track = Track;
            RaceDistance distance = Distance;
            Rect inner = Ui.Panel(rect, "A PISTA");
            float x = inner.x;
            float w = inner.width;
            float y = inner.y - 4f;

            Ui.Label(new Rect(x, y, w, 18f), "PISTA", 11, UiTheme.Yellow);
            y += 20f;
            int step = Ui.Stepper(new Rect(x, y, w, 44f), track.displayName, true, 16);
            if (step != 0)
            {
                int index = Database.tracks.IndexOf(track);
                TrackData next = Database.tracks[(index + step + Database.tracks.Count) % Database.tracks.Count];
                Profile.practiceTrackId = next.id;
                // A distância escolhida fica, se a pista nova tiver; senão vai para a que ela tem.
                Profile.practiceDistance = (int)CareerPractice.FitDistance(next, distance);
                Changed();
                return;
            }

            y += 50f;
            Ui.Label(new Rect(x, y, w, 36f), UiWidgets.TrackLine(track), 12, UiTheme.TextDim, TextAnchor.UpperLeft, false);
            y += Ui.TextHeight(UiWidgets.TrackLine(track), 12, w, false) + 4f;
            string rule = track.enforcesCategories ? "Pista tratada · largada no pinheirinho" : "No Prep · largada na lanterna";
            Ui.Label(new Rect(x, y, w, 18f), rule, 12, UiTheme.Blue, TextAnchor.MiddleLeft, false);
            y += 30f;

            Ui.Label(new Rect(x, y, w, 18f), "DISTÂNCIA", 11, UiTheme.Yellow);
            y += 22f;
            const float gap = 8f;
            float buttonWidth = (w - gap * (Distances.Length - 1)) / Distances.Length;
            for (int i = 0; i < Distances.Length; i++)
            {
                RaceDistance option = Distances[i];
                bool has = track.Supports(option);
                var button = new Rect(x + i * (buttonWidth + gap), y, buttonWidth, 46f);
                if (Ui.Button(button, option.ToLabel(), option == distance ? ButtonKind.Selected : ButtonKind.Normal, has, 17) &&
                    option != distance)
                {
                    Profile.practiceDistance = (int)option;
                    Changed();
                }
            }

            y += 52f;
            if (track.DistanceCount < Distances.Length)
            {
                Ui.Label(new Rect(x, y, w, 18f), "804 m só no " + AirportName() + ".", 12, UiTheme.TextFaint, TextAnchor.MiddleLeft, false);
                y += 24f;
            }

            y += 6f;
            const string note = "Sem adversário, só você e o relógio. Não cobra inscrição nem combustível, não gasta peça e não " +
                                "conta etapa nem estatística da carreira. O resultado mostra o desgaste que a puxada teria.";
            float noteHeight = Ui.TextHeight(note, 13, w, false);
            var go = new Rect(x, rect.yMax - 72f, w, 60f);
            float reasonHeight = blockedReason != null ? Ui.TextHeight(blockedReason, 13, w, false) + 8f : 0f;
            if (y + noteHeight <= go.y - reasonHeight - 6f)
                Ui.Label(new Rect(x, y, w, noteHeight), note, 13, UiTheme.TextDim, TextAnchor.UpperLeft, false);

            if (blockedReason != null)
                Ui.Label(new Rect(x, go.y - reasonHeight, w, reasonHeight - 8f), blockedReason, 13, UiTheme.Orange, TextAnchor.UpperLeft, false);

            bool canGo = blockedReason == null;
            if (Ui.Button(go, canGo ? "TREINAR" : "NÃO PODE", ButtonKind.Primary, canGo, 22, canGo ? UiIcon.Flag : UiIcon.None)) Go();
        }

        private string AirportName()
        {
            TrackData airport = Database.GetTrack(SpecialEvents.HalfMileTrackId);
            return airport != null ? airport.displayName : "Aeroporto Abandonado";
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
