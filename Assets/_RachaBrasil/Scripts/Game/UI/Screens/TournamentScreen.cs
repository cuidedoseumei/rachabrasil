using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// O torneio eliminatório da Corrida Rápida: a classificação à esquerda, a chave à direita e um
    /// botão só para o próximo passo (tomada de tempo, a bateria do jogador ou, depois de eliminado,
    /// ver o resto). As regras ficam em <see cref="Tournament"/>; aqui é só a tela.
    /// O torneio vive enquanto a tela está aberta: sair é abandonar.
    /// </summary>
    public sealed class TournamentScreen : GameScreen
    {
        private static readonly Color PlayerColor = new Color(0.45f, 0.8f, 1f, 1f);
        private static readonly Color Wire = new Color(1f, 1f, 1f, 0.22f);

        private readonly Tournament tournament;
        private readonly string fieldLabel;
        private string message;
        private Color messageColor = UiTheme.TextDim;

        public TournamentScreen(Tournament tournament, string fieldLabel)
        {
            this.tournament = tournament;
            this.fieldLabel = fieldLabel;
            message = "Os rivais já marcaram tempo. Faça a sua tomada de tempo: ela define a sua posição na chave.";
        }

        private TournamentEntry Player
        {
            get { return tournament.entries[tournament.PlayerIndex]; }
        }

        // =====================================================================
        //  PASSOS
        // =====================================================================

        public override void OnBack()
        {
            if (tournament.Phase == TournamentPhase.Finished)
            {
                App.Back();
                return;
            }

            App.Confirm("Sair do torneio?", "O torneio não fica guardado: saindo agora ele é abandonado.", "SAIR", App.Back,
                ButtonKind.Danger);
        }

        public override void OnConfirm()
        {
            NextStep();
        }

        private void NextStep()
        {
            switch (tournament.Phase)
            {
                case TournamentPhase.Qualifying:
                    Race(null);
                    break;
                case TournamentPhase.Eliminations:
                    if (tournament.PlayerMatch != null) Race(tournament.PlayerOpponent);
                    else WatchRound();
                    break;
                default:
                    App.Back();
                    break;
            }
        }

        private void Race(TournamentEntry opponent)
        {
            RaceSetup setup = RaceSetup.Create(tournament.track, tournament.distance, Player.build,
                opponent != null ? opponent.build : null, opponent != null ? opponent.driver : null, App.NextSeed());
            setup.mode = GameMode.CorridaRapida;
            setup.playerName = Player.name;
            if (opponent != null) setup.opponentName = opponent.name;
            App.ApplyRaceSettings(setup);

            string reason;
            if (!setup.Validate(out reason))
            {
                App.Toast(reason, UiTheme.Orange, 6f);
                return;
            }

            if (opponent == null) App.Push(RaceScreen.ForTournament(setup, OnQualified));
            else App.Push(RaceScreen.ForTournament(setup, OnHeatRun));
        }

        private void OnQualified(RaceResult result)
        {
            LaneResult mine = result.Player;
            bool timed = mine.finished && mine.elapsedTime >= 0f;
            tournament.SetPlayerQualifying(timed ? mine.elapsedTime : -1f);
            TournamentEntry opponent = tournament.PlayerOpponent;
            message = (timed
                          ? "Você fez " + TimeSlip.Number(mine.elapsedTime, 3) + " s e larga em " + Player.seed + "º."
                          : "Você ficou sem tempo e larga em último.") +
                      " Primeira bateria contra " + opponent.name + " (" + opponent.seed + "º).";
            messageColor = timed ? UiTheme.Text : UiTheme.Orange;
        }

        private void OnHeatRun(RaceResult result)
        {
            TournamentEntry opponent = tournament.PlayerOpponent;
            string round = tournament.CurrentRoundName.ToLower();
            tournament.ReportPlayerMatch(result);
            tournament.SimulateRound(); // as outras baterias da mesma rodada

            if (tournament.Phase == TournamentPhase.Finished)
            {
                SayChampion();
                return;
            }

            if (result.playerWon)
            {
                TournamentEntry next = tournament.PlayerOpponent;
                message = "Você passou por " + opponent.name + ". Agora é a " + tournament.CurrentRoundName.ToLower() + ", contra " +
                          next.name + " (" + next.seed + "º).";
                messageColor = UiTheme.Green;
            }
            else
            {
                message = "Você caiu na " + round + " para " + opponent.name + ". Dá para ver como o torneio termina.";
                messageColor = UiTheme.Red;
            }
        }

        private void WatchRound()
        {
            tournament.SimulateRound();
            if (tournament.Phase == TournamentPhase.Finished) SayChampion();
            else
            {
                message = "Agora é a " + tournament.CurrentRoundName.ToLower() + ".";
                messageColor = UiTheme.TextDim;
            }
        }

        private void SayChampion()
        {
            TournamentEntry champion = tournament.entries[tournament.Champion];
            if (champion.isPlayer)
            {
                message = "Você é o campeão do torneio!";
                messageColor = UiTheme.Yellow;
            }
            else
            {
                message = champion.name + " é o campeão, de " + champion.build.car.displayName + ".";
                messageColor = Player.eliminated && tournament.rounds[tournament.rounds.Length - 1][0].Has(tournament.PlayerIndex)
                    ? UiTheme.Orange
                    : UiTheme.TextDim;
            }
        }

        private string StepLabel()
        {
            switch (tournament.Phase)
            {
                case TournamentPhase.Qualifying:
                    return "TOMADA DE TEMPO";
                case TournamentPhase.Eliminations:
                    return (tournament.PlayerMatch != null ? "CORRER: " : "VER: ") + tournament.CurrentRoundName.ToUpper();
                default:
                    return "FECHAR O TORNEIO";
            }
        }

        // =====================================================================
        //  DESENHO
        // =====================================================================

        public override void Draw()
        {
            App.Header("TORNEIO", tournament.track.displayName + " · " + tournament.distance.ToLabel() + " · " +
                                  tournament.entries.Count + " carros · rivais: " + fieldLabel);
            Rect area = ContentArea;
            float leftWidth = Mathf.Clamp(area.width * 0.34f, 320f, 420f);
            DrawStandings(new Rect(area.x, area.y, leftWidth, area.height));
            DrawLadder(new Rect(area.x + leftWidth + 14f, area.y, area.width - leftWidth - 14f, area.height));
        }

        private void DrawStandings(Rect rect)
        {
            Rect inner = Ui.Panel(rect, "CLASSIFICAÇÃO");
            bool large = UiScale.Large;
            float buttonHeight = large ? 64f : 56f;
            float messageHeight = Mathf.Min(Ui.TextHeight(message, 14, inner.width, false), 80f);
            float footer = buttonHeight + messageHeight + 22f;

            List<TournamentEntry> order = tournament.Standings();
            float y = inner.y - 4f;
            float rowHeight = Mathf.Clamp((rect.yMax - footer - y) / order.Count, 26f, 46f);
            bool compact = rowHeight < 36f;
            for (int i = 0; i < order.Count; i++)
            {
                TournamentEntry entry = order[i];
                var row = new Rect(inner.x, y, inner.width, rowHeight - 4f);
                bool champion = tournament.Champion >= 0 && tournament.entries[tournament.Champion] == entry;
                Ui.Box(row, champion ? UiTheme.WithAlpha(UiTheme.Yellow, 0.18f) : (entry.isPlayer ? UiTheme.PanelLight : UiTheme.PanelDark));
                if (entry.isPlayer) Ui.Box(new Rect(row.x, row.y, 4f, row.height), PlayerColor);

                Color nameColor = entry.eliminated ? UiTheme.TextFaint : (entry.isPlayer ? PlayerColor : UiTheme.Text);
                Color dim = entry.eliminated ? UiTheme.TextFaint : UiTheme.TextDim;
                Ui.Label(new Rect(row.x + 10f, row.y, 34f, row.height), (i + 1) + "º", 15, dim);

                float timeWidth = 84f;
                float textX = row.x + 46f;
                float textWidth = row.width - 46f - timeWidth - 8f;
                string car = entry.build.car.displayName;
                if (compact)
                {
                    Ui.Label(new Rect(textX, row.y, textWidth, row.height), Fit(entry.name + " · " + car, 14, textWidth, true), 14, nameColor);
                }
                else
                {
                    Ui.Label(new Rect(textX, row.y + 2f, textWidth, row.height * 0.55f), Fit(entry.name, 15, textWidth, true), 15, nameColor);
                    Ui.Label(new Rect(textX, row.y + row.height * 0.52f, textWidth, row.height * 0.42f), Fit(car, 12, textWidth, false), 12, dim,
                        TextAnchor.MiddleLeft, false);
                }

                string time = entry.qualifyTime >= 0f
                    ? TimeSlip.Number(entry.qualifyTime, 3)
                    : (entry.isPlayer && tournament.Phase == TournamentPhase.Qualifying ? "falta correr" : "sem tempo");
                Ui.Label(new Rect(row.xMax - timeWidth - 8f, row.y, timeWidth, row.height), time, entry.qualifyTime >= 0f ? 16 : 12,
                    entry.eliminated ? UiTheme.TextFaint : UiTheme.Text, TextAnchor.MiddleRight);
                y += rowHeight;
            }

            var button = new Rect(inner.x, rect.yMax - buttonHeight - 12f, inner.width, buttonHeight);
            Ui.Label(new Rect(inner.x, button.y - messageHeight - 8f, inner.width, messageHeight), message, 14, messageColor,
                TextAnchor.LowerLeft, false);
            UiIcon icon = tournament.Phase == TournamentPhase.Finished ? UiIcon.Check
                : (tournament.Phase == TournamentPhase.Eliminations && tournament.PlayerMatch == null ? UiIcon.Play : UiIcon.Flag);
            if (Ui.Button(button, StepLabel(), ButtonKind.Primary, true, large ? 20 : 19, icon)) NextStep();
        }

        private void DrawLadder(Rect rect)
        {
            Rect inner = Ui.Panel(rect, "CHAVE");
            if (tournament.rounds.Length == 0)
            {
                float y = inner.y + 6f;
                Ui.Paragraph(inner.x, ref y, inner.width,
                    "A chave sai depois da sua tomada de tempo.", 18, UiTheme.Text, true);
                y += 6f;
                Ui.Paragraph(inner.x, ref y, inner.width,
                    "Todo mundo faz uma puxada sozinho. O mais rápido enfrenta o mais lento, o segundo enfrenta o penúltimo, e assim " +
                    "por diante: os dois melhores só podem se encontrar na final.", 15, UiTheme.TextDim);
                Ui.Paragraph(inner.x, ref y, inner.width,
                    "Cada bateria vale uma vez só. Quem perde está fora; quem queima a largada ou quebra perde a bateria.", 15,
                    UiTheme.TextDim);
                Ui.Paragraph(inner.x, ref y, inner.width,
                    "Como na Corrida Rápida, nada custa e nada gasta. O carro é o que estava escolhido ao entrar.", 15, UiTheme.TextDim);
                return;
            }

            int columns = tournament.rounds.Length;
            const float titleHeight = 26f;
            float gap = Mathf.Clamp(inner.width * 0.04f, 18f, 44f);
            float cardWidth = Mathf.Min(280f, (inner.width - gap * (columns - 1)) / columns);
            float fieldTop = inner.y + titleHeight;
            float fieldHeight = rect.yMax - 12f - fieldTop;
            float cardHeight = Mathf.Clamp(fieldHeight / tournament.rounds[0].Length - 10f, 44f, 64f);

            for (int r = 0; r < columns; r++)
            {
                TournamentMatch[] round = tournament.rounds[r];
                float x = inner.x + r * (cardWidth + gap);
                bool current = tournament.Phase == TournamentPhase.Eliminations && r == tournament.currentRound;
                Ui.Label(new Rect(x, inner.y - 4f, cardWidth, titleHeight), Tournament.RoundName(round.Length).ToUpper(), 12,
                    current ? UiTheme.Yellow : UiTheme.TextDim, TextAnchor.MiddleCenter);

                float slotHeight = fieldHeight / round.Length;
                for (int i = 0; i < round.Length; i++)
                {
                    float centerY = fieldTop + (i + 0.5f) * slotHeight;
                    var card = new Rect(x, centerY - cardHeight * 0.5f, cardWidth, cardHeight);
                    DrawMatch(card, round[i], current);

                    if (r + 1 >= columns) continue;
                    // Fio até a bateria seguinte: sai do meio do cartão, junta com o par e segue.
                    float midX = card.xMax + gap * 0.5f;
                    float nextY = fieldTop + (i / 2 + 0.5f) * slotHeight * 2f;
                    Ui.Box(new Rect(card.xMax, centerY - 1f, gap * 0.5f, 2f), Wire);
                    Ui.Box(new Rect(midX - 1f, Mathf.Min(centerY, nextY), 2f, Mathf.Abs(nextY - centerY)), Wire);
                    if (i % 2 == 0) Ui.Box(new Rect(midX, nextY - 1f, gap * 0.5f, 2f), Wire);
                }
            }

            if (tournament.Champion >= 0)
            {
                TournamentEntry champion = tournament.entries[tournament.Champion];
                float x = inner.x + (columns - 1) * (cardWidth + gap);
                float y = fieldTop + fieldHeight * 0.5f + cardHeight * 0.5f + 14f;
                Ui.Icon(new Rect(x + cardWidth * 0.5f - 14f, y, 28f, 28f), UiIcon.Trophy, UiTheme.Yellow);
                Ui.Label(new Rect(x, y + 30f, cardWidth, 22f), "CAMPEÃO", 12, UiTheme.Yellow, TextAnchor.MiddleCenter);
                Ui.Label(new Rect(x, y + 50f, cardWidth, 26f), Fit(champion.name, 18, cardWidth, true), 18,
                    champion.isPlayer ? PlayerColor : UiTheme.Text, TextAnchor.MiddleCenter);
                Ui.Label(new Rect(x, y + 74f, cardWidth, 20f), Fit(champion.build.car.displayName, 12, cardWidth, false), 12, UiTheme.TextDim,
                    TextAnchor.MiddleCenter, false);
            }
        }

        private void DrawMatch(Rect card, TournamentMatch match, bool current)
        {
            bool mine = match.Has(tournament.PlayerIndex);
            Ui.Box(card, UiTheme.PanelDark);
            if (current && !match.played) Ui.Outline(card, mine ? PlayerColor : UiTheme.Line, mine ? 2f : 1f);
            float half = card.height * 0.5f;
            DrawSide(new Rect(card.x, card.y, card.width, half), match, match.a, match.timeA, match.foulA);
            Ui.Box(new Rect(card.x + 6f, card.y + half - 0.5f, card.width - 12f, 1f), UiTheme.Line);
            DrawSide(new Rect(card.x, card.y + half, card.width, half), match, match.b, match.timeB, match.foulB);
        }

        private void DrawSide(Rect row, TournamentMatch match, int index, float time, LaneFoul foul)
        {
            if (index < 0)
            {
                Ui.Label(new Rect(row.x + 10f, row.y, row.width - 20f, row.height), "aguardando", 12, UiTheme.TextFaint, TextAnchor.MiddleLeft, false);
                return;
            }

            TournamentEntry entry = tournament.entries[index];
            bool won = match.played && match.winner == index;
            bool lost = match.played && !won;
            if (won) Ui.Box(new Rect(row.x, row.y + 2f, 4f, row.height - 4f), UiTheme.Green);

            Color color = lost ? UiTheme.TextFaint : (entry.isPlayer ? PlayerColor : UiTheme.Text);
            float resultWidth = match.played ? 78f : 0f;
            float nameWidth = row.width - 46f - resultWidth;
            Ui.Label(new Rect(row.x + 10f, row.y, 30f, row.height), entry.seed + "º", 12, lost ? UiTheme.TextFaint : UiTheme.TextDim);
            Ui.Label(new Rect(row.x + 40f, row.y, nameWidth, row.height), Fit(entry.name, 14, nameWidth, true), 14, color);
            if (!match.played) return;

            string result;
            Color resultColor = lost ? UiTheme.TextFaint : UiTheme.Text;
            if (foul == LaneFoul.Queimou)
            {
                result = "queimou";
                resultColor = lost ? UiTheme.WithAlpha(UiTheme.Red, 0.7f) : UiTheme.Red;
            }
            else if (time >= 0f) result = TimeSlip.Number(time, 3);
            else if (foul == LaneFoul.Quebrou) result = "quebrou";
            else result = foul == LaneFoul.Desistiu ? "desistiu" : "—";
            Ui.Label(new Rect(row.xMax - resultWidth - 8f, row.y, resultWidth, row.height), result, 13, resultColor, TextAnchor.MiddleRight);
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
