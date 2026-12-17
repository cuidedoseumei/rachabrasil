using System.Collections.Generic;
using RachaBrasil.Audio;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// A Meia Milha: as passadas do jogador à esquerda e as classificações à direita (geral e por
    /// tração). Não tem mata-mata: são três passadas sozinho e vale a maior velocidade na chegada dos
    /// 804 m. As regras ficam em <see cref="HalfMileEvent"/>.
    ///
    /// No modo livre o carro volta a ficar inteiro no fim. Na carreira o carro é o do jogador (o
    /// desgaste é de verdade, a oficina cobra) e o evento paga prêmio por categoria e pela geral.
    /// O evento vive enquanto a tela está aberta: sair é abandonar.
    /// </summary>
    public sealed class HalfMileScreen : GameScreen
    {
        private static readonly Color PlayerColor = new Color(0.45f, 0.8f, 1f, 1f);

        private readonly HalfMileEvent halfMile;
        private readonly string fieldLabel;
        /// <summary>Degrau da carreira que define os prêmios. 0 = modo livre (sem dinheiro).</summary>
        private readonly int careerTier;
        private bool prizeSettled;
        private int tab; // 0 = geral; 1..3 = categorias
        private float scroll;
        private string message;
        private Color messageColor = UiTheme.TextDim;

        /// <param name="careerTier">Degrau da carreira (inscrição já paga). 0 = modo livre.</param>
        public HalfMileScreen(HalfMileEvent halfMile, string fieldLabel, int careerTier = 0)
        {
            this.halfMile = halfMile;
            this.fieldLabel = fieldLabel;
            this.careerTier = careerTier;
            message = "São " + HalfMileEvent.Passes + " passadas sozinho. Vale a maior velocidade na chegada dos 804 m.";
            if (!InCareer) Player.build.RepairAll();
            // Abre na categoria do jogador.
            tab = 1 + System.Array.IndexOf(HalfMileEvent.Categories, Player.Drivetrain);
        }

        private bool InCareer
        {
            get { return careerTier > 0; }
        }

        private HalfMileEntry Player
        {
            get { return halfMile.Player; }
        }

        // =====================================================================
        //  PASSOS
        // =====================================================================

        public override void OnBack()
        {
            if (halfMile.Finished)
            {
                Close();
                return;
            }

            App.Confirm("Sair da " + HalfMileEvent.Name + "?",
                InCareer
                    ? "O evento não fica guardado: saindo agora ele é abandonado, a inscrição não volta e não há prêmio."
                    : "O evento não fica guardado: saindo agora ele é abandonado.", "SAIR", Close, ButtonKind.Danger);
        }

        private void Close()
        {
            if (!InCareer) Player.build.RepairAll();
            App.Back();
        }

        public override void OnConfirm()
        {
            NextStep();
        }

        private void OpenWorkshop()
        {
            App.Push(new WorkshopScreen(Player.build, InCareer ? Profile : null, InCareer ? "OFICINA" : "OFICINA LIVRE"));
        }

        private void NextStep()
        {
            if (halfMile.Finished)
            {
                Close();
                return;
            }

            if (Player.build.HasBrokenPart)
            {
                App.Confirm("Ficar sem esta passada?",
                    "O carro está quebrado. Dá para consertar na oficina e correr; se pular, a passada fica sem marca.",
                    "PULAR A PASSADA", Skip, ButtonKind.Danger);
                return;
            }

            RaceSetup setup = RaceSetup.Create(halfMile.track, HalfMileEvent.Distance, Player.build, null, null, App.NextSeed());
            setup.mode = InCareer ? GameMode.Carreira : GameMode.CorridaRapida;
            setup.openClass = true;
            setup.category = RaceCategory.Livre;
            setup.classLabel = HalfMileEvent.ClassLabel(Player.Drivetrain);
            setup.wearsCar = true;
            setup.playerName = Player.name;
            App.ApplyRaceSettings(setup);

            string reason;
            if (!setup.Validate(out reason))
            {
                App.Toast(reason, UiTheme.Orange, 6f);
                return;
            }

            App.Push(RaceScreen.ForTournament(setup, OnPass));
        }

        private void Skip()
        {
            halfMile.SkipPlayerPass();
            AfterPass(null);
        }

        private void OnPass(RaceResult result)
        {
            if (InCareer) Career.RecordSpecialRun(Player.build, result, halfMile.track.id, HalfMileEvent.Distance, false);
            else if (result.Player.wear != null) Player.build.ApplyWear(result.Player.wear.wearBySlot, result.Player.wear.failure);
            halfMile.ReportPlayerPass(result.Player);
            AfterPass(result.Player);
        }

        private void AfterPass(LaneResult mine)
        {
            float speed = Player.passSpeeds[halfMile.PassesDone - 1];
            string pass = speed > 0f
                ? "Passada " + halfMile.PassesDone + ": " + TimeSlip.Number(speed, 1) + " km/h."
                : "Passada " + halfMile.PassesDone + " sem marca" + (mine != null && mine.redLight ? " (queimou a largada)." : ".");
            int category = halfMile.CategoryPosition(Player);
            int overall = halfMile.OverallPosition(Player);
            string place = category > 0
                ? " Você está em " + category + "º na " + HalfMileEvent.CategoryLabel(Player.Drivetrain).ToLower() + " e " + overall + "º na geral."
                : " Você ainda não tem marca.";

            if (!halfMile.Finished)
            {
                message = pass + place;
                messageColor = speed > 0f ? UiTheme.Text : UiTheme.Orange;
            }
            else
            {
                message = "Fim da " + HalfMileEvent.Name + "." + (category > 0
                    ? " Você terminou em " + category + "º na " + HalfMileEvent.CategoryLabel(Player.Drivetrain).ToLower() + " e " + overall + "º na geral."
                    : " Você ficou sem marca.") + SettlePrize(category, overall);
                messageColor = category == 1 || overall == 1 ? UiTheme.Yellow : UiTheme.Text;
            }

            if (InCareer) App.SaveNow();
        }

        /// <summary>Na carreira, paga o prêmio da categoria e o da geral (somam) e diz quanto foi.</summary>
        private string SettlePrize(int category, int overall)
        {
            if (!InCareer || prizeSettled) return "";
            prizeSettled = true;
            int categoryPrize = SpecialEvents.HalfMileCategoryPrizeFor(halfMile.track, careerTier, category);
            int overallPrize = SpecialEvents.HalfMileOverallPrizeFor(halfMile.track, careerTier, overall);
            Career.PaySpecialPrize(SpecialEvents.HalfMileId, categoryPrize + overallPrize, overall == 1);
            if (categoryPrize + overallPrize <= 0) return " Sem prêmio desta vez: paga até o 3º de cada classificação.";
            App.Sound.Play(Sfx.Cash);
            string text = " Prêmio:";
            if (categoryPrize > 0) text += " " + Money(categoryPrize) + " pela categoria";
            if (overallPrize > 0) text += (categoryPrize > 0 ? " +" : "") + " " + Money(overallPrize) + " pela geral";
            return text + ".";
        }

        private string StepLabel()
        {
            if (halfMile.Finished) return "FECHAR";
            if (Player.build.HasBrokenPart) return "CARRO QUEBRADO";
            return "PASSADA " + (halfMile.PassesDone + 1) + " DE " + HalfMileEvent.Passes;
        }

        // =====================================================================
        //  DESENHO
        // =====================================================================

        public override void Draw()
        {
            App.Header(HalfMileEvent.Name.ToUpper(), halfMile.track.displayName + " · 804 m · " + halfMile.entries.Count +
                                                    " pilotos · por tração · rivais: " + fieldLabel, InCareer);
            Rect area = ContentArea;
            float leftWidth = Mathf.Clamp(area.width * 0.36f, 330f, 440f);
            DrawPlayer(new Rect(area.x, area.y, leftWidth, area.height));
            DrawStandings(new Rect(area.x + leftWidth + 14f, area.y, area.width - leftWidth - 14f, area.height));
        }

        private void DrawPlayer(Rect rect)
        {
            Rect inner = Ui.Panel(rect, "SUAS PASSADAS");
            bool large = UiScale.Large;
            float buttonHeight = large ? 64f : 56f;
            float y = inner.y - 2f;
            float w = inner.width;
            HalfMileEntry player = Player;

            Ui.Label(new Rect(inner.x, y, w, 24f), Fit(player.build.car.NameWithYear, 16, w, true), 16, PlayerColor);
            y += 24f;
            Ui.Label(new Rect(inner.x, y, w, 20f), "Categoria: " + HalfMileEvent.CategoryLabel(player.Drivetrain), 13, UiTheme.Blue,
                TextAnchor.MiddleLeft, false);
            y += 26f;

            for (int i = 0; i < HalfMileEvent.Passes; i++)
            {
                var row = new Rect(inner.x, y, w, 34f);
                float speed = player.passSpeeds[i];
                bool best = speed > 0f && Mathf.Approximately(speed, player.bestSpeedKmh);
                bool next = !halfMile.Finished && i == halfMile.PassesDone;
                Ui.Box(row, next ? UiTheme.PanelLight : UiTheme.PanelDark);
                if (best) Ui.Box(new Rect(row.x, row.y, 4f, row.height), UiTheme.Green);
                Ui.Label(new Rect(row.x + 12f, row.y, w * 0.5f, row.height), "Passada " + (i + 1), 14, next ? UiTheme.Text : UiTheme.TextDim);
                string text = speed < 0f ? (next ? "é a próxima" : "—") : (speed > 0f ? TimeSlip.Number(speed, 1) + " km/h" : "sem marca");
                Ui.Label(new Rect(row.x, row.y, w - 10f, row.height), text, speed > 0f ? 17 : 13,
                    speed > 0f ? UiTheme.Text : (speed == 0f ? UiTheme.Orange : UiTheme.TextFaint), TextAnchor.MiddleRight);
                y += 38f;
            }

            y += 4f;
            int category = halfMile.CategoryPosition(player);
            int overall = halfMile.OverallPosition(player);
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Melhor marca",
                player.bestSpeedKmh > 0f ? TimeSlip.Number(player.bestSpeedKmh, 1) + " km/h" : "—", UiTheme.Text, 14);
            y += 22f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Na categoria", category > 0 ? category + "º" : "—", UiTheme.Text, 14);
            y += 22f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Na geral", overall > 0 ? overall + "º" : "—", UiTheme.Text, 14);
            y += 28f;

            bool live = !halfMile.Finished;
            float shopWidth = live ? Mathf.Min(138f, w * 0.36f) : 0f;
            var button = new Rect(inner.x + (live ? shopWidth + 8f : 0f), rect.yMax - buttonHeight - 12f, w - (live ? shopWidth + 8f : 0f),
                buttonHeight);
            float messageHeight = Mathf.Min(Ui.TextHeight(message, 13, w, false), 76f);
            float messageY = button.y - 10f - messageHeight;

            if (InCareer && y + 62f < messageY)
            {
                TrackData track = halfMile.track;
                Ui.Label(new Rect(inner.x, y, w, 18f), "PRÊMIOS (1º · 2º · 3º)", 11, UiTheme.Yellow);
                y += 20f;
                UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 20f), "Categoria", PrizeLine(track, true), UiTheme.Green, 13);
                y += 20f;
                UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 20f), "Geral", PrizeLine(track, false), UiTheme.Green, 13);
            }

            Ui.Label(new Rect(inner.x, messageY, w, messageHeight), message, 13, messageColor, TextAnchor.LowerLeft, false);
            if (live && Ui.Button(new Rect(inner.x, button.y, shopWidth, buttonHeight), "OFICINA", ButtonKind.Normal, true, 15, UiIcon.Wrench))
                OpenWorkshop();
            bool broken = live && Player.build.HasBrokenPart;
            if (Ui.Button(button, StepLabel(), broken ? ButtonKind.Danger : ButtonKind.Primary, true, large ? 18 : 17,
                    halfMile.Finished ? UiIcon.Check : UiIcon.Flag))
                NextStep();
        }

        private string PrizeLine(TrackData track, bool category)
        {
            string text = "";
            for (int position = 1; position <= 3; position++)
            {
                int prize = category
                    ? SpecialEvents.HalfMileCategoryPrizeFor(track, careerTier, position)
                    : SpecialEvents.HalfMileOverallPrizeFor(track, careerTier, position);
                text += (position > 1 ? " · " : "") + Money(prize);
            }

            return text;
        }

        private void DrawStandings(Rect rect)
        {
            Rect inner = Ui.Panel(rect, "CLASSIFICAÇÃO");
            var labels = new string[1 + HalfMileEvent.Categories.Length];
            labels[0] = "GERAL";
            for (int i = 0; i < HalfMileEvent.Categories.Length; i++)
                labels[i + 1] = HalfMileEvent.CategoryLabel(HalfMileEvent.Categories[i]).ToUpper().Replace("TRAÇÃO ", "");
            int chosen = Ui.Tabs(new Rect(inner.x, inner.y - 2f, inner.width, 38f), labels, tab, 6f);
            if (chosen != tab)
            {
                tab = chosen;
                scroll = 0f;
            }

            List<HalfMileEntry> order = tab == 0 ? halfMile.Standings() : halfMile.Standings(HalfMileEvent.Categories[tab - 1]);
            var list = new Rect(inner.x, inner.y + 46f, inner.width, rect.yMax - 12f - (inner.y + 46f));
            if (order.Count == 0)
            {
                Ui.Label(list, "Nenhum carro desta tração no evento.", 14, UiTheme.TextFaint, TextAnchor.UpperLeft, false);
                return;
            }

            float rowHeight = Mathf.Clamp(list.height / order.Count, 26f, 46f);
            bool scrolls = rowHeight * order.Count > list.height + 1f;
            if (scrolls) Ui.BeginScroll(list, ref scroll, rowHeight * order.Count);
            float x = scrolls ? 0f : list.x;
            float top = scrolls ? 0f : list.y;
            float width = list.width - (scrolls ? 12f : 0f);
            bool showPasses = width >= 560f;
            for (int i = 0; i < order.Count; i++)
                DrawRow(new Rect(x, top + i * rowHeight, width, rowHeight - (rowHeight < 36f ? 2f : 4f)), order[i], i + 1, showPasses);
            if (scrolls) Ui.EndScroll();
        }

        private void DrawRow(Rect row, HalfMileEntry entry, int position, bool showPasses)
        {
            bool marked = entry.bestSpeedKmh > 0f;
            bool leader = halfMile.PassesDone > 0 && position == 1 && marked;
            Ui.Box(row, leader ? UiTheme.WithAlpha(UiTheme.Yellow, 0.18f) : (entry.isPlayer ? UiTheme.PanelLight : UiTheme.PanelDark));
            if (entry.isPlayer) Ui.Box(new Rect(row.x, row.y, 4f, row.height), PlayerColor);

            Color nameColor = entry.isPlayer ? PlayerColor : (entry.broken ? UiTheme.TextFaint : UiTheme.Text);
            Ui.Label(new Rect(row.x + 10f, row.y, 34f, row.height), marked ? position + "º" : "—", 15, UiTheme.TextDim);

            const float speedWidth = 104f;
            float passesWidth = showPasses ? 190f : 0f;
            float textX = row.x + 46f;
            float textWidth = row.width - 46f - speedWidth - passesWidth - 12f;
            string tag = tab == 0 ? " · " + ShortCategory(entry.Drivetrain) : "";
            string car = entry.build.car.displayName + tag + (entry.broken ? " · quebrou" : "");
            if (row.height < 34f)
            {
                // Lista cheia (a geral): uma linha só por piloto.
                Ui.Label(new Rect(textX, row.y, textWidth, row.height), Fit(entry.name + " · " + car, 13, textWidth, true), 13, nameColor);
            }
            else
            {
                Ui.Label(new Rect(textX, row.y + 1f, textWidth, row.height * 0.56f), Fit(entry.name, 15, textWidth, true), 15, nameColor);
                Ui.Label(new Rect(textX, row.y + row.height * 0.52f, textWidth, row.height * 0.44f), Fit(car, 12, textWidth, false), 12,
                    entry.broken ? UiTheme.Red : UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            }

            if (showPasses)
            {
                string passes = "";
                for (int i = 0; i < HalfMileEvent.Passes; i++)
                {
                    float speed = entry.passSpeeds[i];
                    passes += (i > 0 ? "  ·  " : "") + (speed > 0f ? TimeSlip.Number(speed, 0) : (speed == 0f ? "x" : "–"));
                }

                Ui.Label(new Rect(row.xMax - speedWidth - passesWidth - 8f, row.y, passesWidth, row.height), passes, 12, UiTheme.TextFaint,
                    TextAnchor.MiddleRight, false);
            }

            Ui.Label(new Rect(row.xMax - speedWidth - 8f, row.y, speedWidth, row.height),
                marked ? TimeSlip.Number(entry.bestSpeedKmh, 1) + " km/h" : (halfMile.PassesDone == 0 ? "falta correr" : "sem marca"),
                marked ? (row.height < 34f ? 14 : 16) : 12, marked ? UiTheme.Text : UiTheme.TextFaint, TextAnchor.MiddleRight);
        }

        private static string ShortCategory(DrivetrainType drivetrain)
        {
            switch (drivetrain)
            {
                case DrivetrainType.FWD: return "dianteira";
                case DrivetrainType.RWD: return "traseira";
                default: return "4x4";
            }
        }

        /// <summary>Corta o texto com reticências para caber.</summary>
        private string Fit(string text, int size, float width, bool bold)
        {
            if (string.IsNullOrEmpty(text) || Ui.TextWidth(text, size, bold) <= width) return text;
            int length = text.Length;
            while (length > 1 && Ui.TextWidth(text.Substring(0, length) + "…", size, bold) > width) length--;
            return text.Substring(0, length).TrimEnd() + "…";
        }
    }
}
