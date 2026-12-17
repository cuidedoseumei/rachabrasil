using System.Collections.Generic;
using RachaBrasil.Audio;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// O torneio Apocalipse: a classificação à esquerda, a chave à direita e um botão para o próximo
    /// passo (tomada de tempo, a bateria do jogador ou, depois de eliminado, ver o resto). As regras
    /// ficam em <see cref="Tournament"/>; aqui é a tela e o desgaste do carro do jogador.
    ///
    /// Do começo ao fim não há conserto nem troca de peças: cada puxada gasta o carro e o desgaste
    /// fica (o botão ACERTO abre a oficina só com o acerto). No modo livre o carro volta a ficar inteiro
    /// quando o torneio fecha; na carreira o carro é o do jogador, o desgaste é de verdade e o torneio
    /// vale inscrição e prêmio. O torneio vive enquanto a tela está aberta: sair é abandonar.
    /// </summary>
    public sealed class TournamentScreen : GameScreen
    {
        private static readonly Color PlayerColor = new Color(0.45f, 0.8f, 1f, 1f);
        private static readonly Color Wire = new Color(1f, 1f, 1f, 0.22f);

        private readonly Tournament tournament;
        private readonly string fieldLabel;
        /// <summary>Degrau da carreira que define inscrição e prêmios. 0 = modo livre (sem dinheiro).</summary>
        private readonly int careerTier;
        private bool prizeSettled;
        private string message;
        private Color messageColor = UiTheme.TextDim;

        /// <param name="careerTier">Degrau da carreira (inscrição já paga). 0 = modo livre.</param>
        public TournamentScreen(Tournament tournament, string fieldLabel, int careerTier = 0)
        {
            this.tournament = tournament;
            this.fieldLabel = fieldLabel;
            this.careerTier = careerTier;
            message = "Os rivais já marcaram tempo. Faça a sua tomada de tempo: ela define a sua posição na chave.";
            // No modo livre o carro entra inteiro; daqui até o fim o que gastar fica gasto.
            if (!InCareer) Player.build.RepairAll();
        }

        private bool InCareer
        {
            get { return careerTier > 0; }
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
                Close();
                return;
            }

            App.Confirm("Sair do " + Tournament.Name + "?",
                InCareer
                    ? "O torneio não fica guardado: saindo agora ele é abandonado, a inscrição não volta e o desgaste fica no carro."
                    : "O torneio não fica guardado: saindo agora ele é abandonado.", "SAIR", Close, ButtonKind.Danger);
        }

        /// <summary>Fecha o torneio. No modo livre o carro volta a ficar inteiro; na carreira fica como terminou.</summary>
        private void Close()
        {
            if (!InCareer) Player.build.RepairAll();
            App.Back();
        }

        private void OpenTune()
        {
            App.Push(new WorkshopScreen(Player.build, InCareer ? Profile : null, "ACERTO · " + Tournament.Name.ToUpper(), true));
        }

        /// <summary>
        /// O desgaste (e a quebra) da puxada fica no carro até o fim do torneio. Na carreira a puxada
        /// também entra nas estatísticas e o jogo é gravado.
        /// </summary>
        private void ApplyWear(RaceResult result, bool heat)
        {
            if (InCareer)
            {
                Career.RecordSpecialRun(Player.build, result, tournament.track.id, tournament.distance, heat);
                App.SaveNow();
                return;
            }

            WearReport wear = result.Player.wear;
            if (wear != null) Player.build.ApplyWear(wear.wearBySlot, wear.failure);
        }

        /// <summary>
        /// Na carreira, paga o prêmio assim que o destino do jogador está decidido (campeão, vice ou
        /// semifinalista) e diz quanto foi. Devolve o texto para juntar à mensagem.
        /// </summary>
        private string SettlePrize()
        {
            if (!InCareer || prizeSettled) return "";
            int place = SpecialEvents.ApocalipsePlace(tournament);
            if (place < 0) return "";
            prizeSettled = true;
            int prize = SpecialEvents.ApocalipsePrizeFor(tournament.track, careerTier, place);
            Career.PaySpecialPrize(SpecialEvents.ApocalipseId, prize, place == 1);
            App.SaveNow();
            if (prize <= 0) return " Sem prêmio desta vez: paga do semifinalista para cima.";
            App.Sound.Play(Sfx.Cash);
            return " Prêmio de " + (place == 1 ? "campeão" : (place == 2 ? "vice" : "semifinalista")) + ": " + Money(prize) + ".";
        }

        /// <summary>A peça em pior estado, para o jogador saber quanto carro ainda tem.</summary>
        private string ConditionLine()
        {
            CarBuild build = Player.build;
            int worst = -1;
            float lowest = 2f;
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                if (build.GetInstalled((PartSlot)i) == null) continue;
                float condition = build.GetCondition((PartSlot)i);
                if (condition < lowest)
                {
                    lowest = condition;
                    worst = i;
                }
            }

            if (worst < 0) return "";
            if (lowest <= 0f) return "Carro quebrado: " + ((PartSlot)worst).ToLabel() + ". Sem conserto até o fim.";
            if (lowest >= 0.995f) return "Carro inteiro. Sem conserto e sem troca de peças até o fim: só acerto.";
            return "Pior peça: " + ((PartSlot)worst).ToLabel() + " em " + Mathf.RoundToInt(lowest * 100f) + "%. Sem conserto até o fim.";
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
                    if (tournament.PlayerMatch == null) WatchRound();
                    else if (Player.build.HasBrokenPart) Forfeit();
                    else Race(tournament.PlayerOpponent);
                    break;
                default:
                    Close();
                    break;
            }
        }

        private void Race(TournamentEntry opponent)
        {
            RaceSetup setup = RaceSetup.Create(tournament.track, tournament.distance, Player.build,
                opponent != null ? opponent.build : null, opponent != null ? opponent.driver : null, App.NextSeed());
            setup.mode = InCareer ? GameMode.Carreira : GameMode.CorridaRapida;
            setup.openClass = true;
            setup.category = RaceCategory.Livre;
            setup.classLabel = Tournament.ClassLabel;
            setup.wearsCar = true;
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

        /// <summary>Carro quebrado e sem conserto: o adversário passa sem correr.</summary>
        private void Forfeit()
        {
            TournamentEntry opponent = tournament.PlayerOpponent;
            string round = tournament.CurrentRoundName.ToLower();
            tournament.ForfeitPlayerMatch();
            tournament.SimulateRound();
            if (tournament.Phase == TournamentPhase.Finished)
            {
                SayChampion();
                return;
            }

            message = "Seu carro não alinhou na " + round + ": " + opponent.name + " passou por W.O. Dá para ver como o torneio termina." +
                      SettlePrize();
            messageColor = UiTheme.Red;
        }

        private void OnQualified(RaceResult result)
        {
            ApplyWear(result, false);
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
            ApplyWear(result, true);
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
                message = "Você caiu na " + round + " para " + opponent.name + ". Dá para ver como o torneio termina." + SettlePrize();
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
                message = "Você é o campeão do torneio!" + SettlePrize();
                messageColor = UiTheme.Yellow;
            }
            else
            {
                message = champion.name + " é o campeão, de " + champion.build.car.displayName + "." + SettlePrize();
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
                    if (tournament.PlayerMatch == null) return "VER: " + ShortRound();
                    return Player.build.HasBrokenPart ? "W.O.: CARRO QUEBRADO" : "CORRER: " + ShortRound();
                default:
                    return "FECHAR";
            }
        }

        private string ShortRound()
        {
            string name = tournament.CurrentRoundName.ToUpper();
            return name.Replace(" DE FINAL", "");
        }

        // =====================================================================
        //  DESENHO
        // =====================================================================

        public override void Draw()
        {
            App.Header(Tournament.Name.ToUpper(), tournament.track.displayName + " · " + tournament.distance.ToLabel() + " · " +
                                  tournament.entries.Count + " pilotos · mata-mata · rivais: " + fieldLabel, InCareer);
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
            string condition = ConditionLine();
            float messageHeight = Mathf.Min(Ui.TextHeight(message, 13, inner.width, false), 70f);
            float footer = buttonHeight + messageHeight + 46f;

            List<TournamentEntry> order = tournament.Standings();
            float y = inner.y - 4f;
            float rowHeight = Mathf.Min((rect.yMax - footer - y) / order.Count, 46f);
            bool compact = rowHeight < 36f;
            int rowFont = rowHeight < 24f ? 12 : 14;
            for (int i = 0; i < order.Count; i++)
            {
                TournamentEntry entry = order[i];
                var row = new Rect(inner.x, y, inner.width, rowHeight - (compact ? 2f : 4f));
                bool champion = tournament.Champion >= 0 && tournament.entries[tournament.Champion] == entry;
                Ui.Box(row, champion ? UiTheme.WithAlpha(UiTheme.Yellow, 0.18f) : (entry.isPlayer ? UiTheme.PanelLight : UiTheme.PanelDark));
                if (entry.isPlayer) Ui.Box(new Rect(row.x, row.y, 4f, row.height), PlayerColor);

                Color nameColor = entry.eliminated ? UiTheme.TextFaint : (entry.isPlayer ? PlayerColor : UiTheme.Text);
                Color dim = entry.eliminated ? UiTheme.TextFaint : UiTheme.TextDim;
                Ui.Label(new Rect(row.x + 10f, row.y, 34f, row.height), (i + 1) + "º", compact ? rowFont : 15, dim);

                float timeWidth = 84f;
                float textX = row.x + 46f;
                float textWidth = row.width - 46f - timeWidth - 8f;
                string car = entry.build.car.displayName;
                if (compact)
                {
                    Ui.Label(new Rect(textX, row.y, textWidth, row.height), Fit(entry.name + " · " + car, rowFont, textWidth, true), rowFont,
                        nameColor);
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
                Ui.Label(new Rect(row.xMax - timeWidth - 8f, row.y, timeWidth, row.height), time,
                    entry.qualifyTime >= 0f ? (compact ? rowFont : 16) : 12,
                    entry.eliminated ? UiTheme.TextFaint : UiTheme.Text, TextAnchor.MiddleRight);
                y += rowHeight;
            }

            bool live = tournament.Phase != TournamentPhase.Finished;
            float tuneWidth = live ? Mathf.Min(130f, inner.width * 0.34f) : 0f;
            var button = new Rect(inner.x + (live ? tuneWidth + 8f : 0f), rect.yMax - buttonHeight - 12f,
                inner.width - (live ? tuneWidth + 8f : 0f), buttonHeight);
            Ui.Label(new Rect(inner.x, button.y - 26f, inner.width, 20f), Fit(condition, 12, inner.width, false), 12,
                Player.build.HasBrokenPart ? UiTheme.Red : UiTheme.Yellow, TextAnchor.MiddleLeft, false);
            Ui.Label(new Rect(inner.x, button.y - 30f - messageHeight, inner.width, messageHeight), message, 13, messageColor,
                TextAnchor.LowerLeft, false);
            if (live && Ui.Button(new Rect(inner.x, button.y, tuneWidth, buttonHeight), "ACERTO", ButtonKind.Normal, true, 15, UiIcon.Sliders))
                OpenTune();
            UiIcon icon = tournament.Phase == TournamentPhase.Finished ? UiIcon.Check
                : (tournament.Phase == TournamentPhase.Eliminations && tournament.PlayerMatch == null ? UiIcon.Play : UiIcon.Flag);
            if (Ui.Button(button, StepLabel(), ButtonKind.Primary, true, large ? 18 : 17, icon)) NextStep();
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
                    "Mata-mata de 16 pilotos em pista tratada, com todo tipo de tração. Cada bateria vale uma vez só: quem perde " +
                    "está fora, e quem queima a largada ou quebra perde a bateria.", 15, UiTheme.TextDim);
                Ui.Paragraph(inner.x, ref y, inner.width,
                    "Do começo ao fim não há conserto nem troca de peças: o que a puxada gastar fica gasto, e carro quebrado perde " +
                    "por W.O. Entre as puxadas só o acerto pode mudar (botão ACERTO).", 15, UiTheme.Yellow);
                if (InCareer)
                {
                    TrackData track = tournament.track;
                    Ui.Paragraph(inner.x, ref y, inner.width,
                        "Prêmios: campeão " + Money(SpecialEvents.ApocalipsePrizeFor(track, careerTier, 1)) + " · vice " +
                        Money(SpecialEvents.ApocalipsePrizeFor(track, careerTier, 2)) + " · semifinalista " +
                        Money(SpecialEvents.ApocalipsePrizeFor(track, careerTier, 3)) +
                        ". O carro é o seu: o desgaste e as quebras do torneio ficam nele.", 15, UiTheme.Green);
                }

                return;
            }

            int columns = tournament.rounds.Length;
            const float titleHeight = 26f;
            float gap = Mathf.Clamp(inner.width * 0.04f, 18f, 44f);
            float cardWidth = Mathf.Min(280f, (inner.width - gap * (columns - 1)) / columns);
            float fieldTop = inner.y + titleHeight;
            float fieldHeight = rect.yMax - 12f - fieldTop;
            float cardHeight = Mathf.Clamp(fieldHeight / tournament.rounds[0].Length - 8f, 34f, 64f);
            nameFont = cardHeight < 44f ? 12 : 14;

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

        // Tamanho da letra dos cartões da chave (menor quando a primeira rodada tem oito baterias).
        private int nameFont = 14;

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
            float resultWidth = match.played ? 62f : 0f;
            float nameWidth = row.width - 46f - resultWidth;
            Ui.Label(new Rect(row.x + 10f, row.y, 30f, row.height), entry.seed + "º", 11, lost ? UiTheme.TextFaint : UiTheme.TextDim);
            Ui.Label(new Rect(row.x + 38f, row.y, nameWidth, row.height), Fit(entry.name, nameFont, nameWidth, true), nameFont, color);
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
            else if (foul == LaneFoul.NaoLargou) result = "W.O.";
            else result = foul == LaneFoul.Desistiu ? "desistiu" : "—";
            Ui.Label(new Rect(row.xMax - resultWidth - 8f, row.y, resultWidth, row.height), result, nameFont - 1, resultColor,
                TextAnchor.MiddleRight);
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
