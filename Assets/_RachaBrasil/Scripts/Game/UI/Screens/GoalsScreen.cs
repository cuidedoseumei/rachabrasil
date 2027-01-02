using System.Collections.Generic;
using RachaBrasil.Career;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Os desafios do dia e da semana, à esquerda, e as conquistas da carreira, à direita. Aqui só se
    /// olha: o prêmio cai no caixa sozinho, na corrida que fecha o desafio.
    /// </summary>
    public sealed class GoalsScreen : GameScreen
    {
        private float goalsScroll;
        private float achievementsScroll;

        public override void OnShow()
        {
            if (Career.RefreshGoals()) App.SaveNow();
            AnnounceNews(App);
        }

        /// <summary>Avisa o que fechou longe da tela pós-corrida (torneio, carro comprado, save antigo).</summary>
        public static void AnnounceNews(GameApp app)
        {
            List<GoalNews> news = app.Career.TakeGoalNews();
            if (news.Count == 0) return;
            int total = 0;
            for (int i = 0; i < news.Count; i++) total += news[i].reward;
            string text = news.Count == 1 ? news[0].text : news.Count + " desafios e conquistas fechados";
            app.Toast(text + ": +" + Money(total), UiTheme.Green, 4f);
        }

        public override void Draw()
        {
            App.Header("DESAFIOS", "Valem nas corridas da carreira e nos eventos especiais · o prêmio cai sozinho no caixa", true);
            Rect area = ContentArea;
            float half = (area.width - 16f) * 0.5f;
            DrawGoals(Ui.Panel(new Rect(area.x, area.y, half, area.height), "DO DIA E DA SEMANA"));
            DrawAchievements(Ui.Panel(new Rect(area.x + half + 16f, area.y, half, area.height),
                "CONQUISTAS · " + Achievements.CountWon(Profile) + " DE " + Achievements.All.Count));
        }

        private void DrawGoals(Rect inner)
        {
            GoalProgress goals = Profile.goals;
            const float row = 74f;
            const float gap = 8f;
            const float heading = 26f;
            int rows = goals.daily.Count + goals.weekly.Count;
            float content = heading * 2f + rows * (row + gap) - gap + 44f; // sem o vão depois da última linha
            Ui.BeginScroll(inner, ref goalsScroll, content);
            float width = inner.width - 10f;
            float y = 0f;

            Ui.Label(new Rect(0f, y, width, 22f), "HOJE · trocam à meia-noite", 13, UiTheme.Yellow);
            y += heading;
            for (int i = 0; i < goals.daily.Count; i++)
            {
                DrawGoal(new Rect(0f, y, width, row), goals.daily[i]);
                y += row + gap;
            }

            Ui.LabelLine(new Rect(0f, y, width, 24f),
                goals.dailyBonusPaid
                    ? "Fechou os três: bônus de " + Money(CareerGoals.DailyBonus(goals)) + " pago."
                    : "Feche os três e ganhe mais " + Money(CareerGoals.DailyBonus(goals)) + ".",
                14, goals.dailyBonusPaid ? UiTheme.Green : UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            y += 44f;

            int days = CareerGoals.DaysLeftInWeek(goals.day);
            Ui.Label(new Rect(0f, y, width, 22f), "SEMANA · " + (days == 1 ? "último dia" : "faltam " + days + " dias"), 13, UiTheme.Yellow);
            y += heading;
            for (int i = 0; i < goals.weekly.Count; i++)
            {
                DrawGoal(new Rect(0f, y, width, row), goals.weekly[i]);
                y += row + gap;
            }

            Ui.EndScroll();
        }

        private void DrawGoal(Rect rect, Goal goal)
        {
            string title = CareerGoals.Title(goal);
            if (title.Length > 0) title = char.ToUpper(title[0]) + title.Substring(1);
            DrawRow(rect, title, null, goal.progress, goal.target, goal.reward, goal.Done, 15);
        }

        private void DrawAchievements(Rect inner)
        {
            const float row = 74f;
            const float gap = 8f;
            Ui.BeginScroll(inner, ref achievementsScroll, Achievements.All.Count * (row + gap) - gap);
            float y = 0f;
            // As que faltam primeiro: são o que dá para buscar.
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < Achievements.All.Count; i++)
                {
                    Achievement item = Achievements.All[i];
                    bool won = Achievements.Has(Profile, item.id);
                    if (won != (pass == 1)) continue;
                    // Fora da vista não desenha (nem calcula o progresso).
                    if (y + row >= achievementsScroll && y <= achievementsScroll + inner.height)
                        DrawRow(new Rect(0f, y, inner.width - 10f, row), item.name, item.description,
                            won ? item.target : Mathf.Min(item.progress(Profile), item.target), item.target, item.reward, won, 16);
                    y += row + gap;
                }
            }

            Ui.EndScroll();
        }

        /// <summary>Uma linha: título e prêmio em cima, descrição (se houver) e a barra com a conta embaixo.</summary>
        private void DrawRow(Rect rect, string title, string description, int progress, int target, int reward, bool done, int titleSize)
        {
            Ui.Box(rect, UiTheme.PanelDark);
            Ui.Box(new Rect(rect.x, rect.y, 4f, rect.height), done ? UiTheme.Green : UiTheme.Line);
            float x = rect.x + 14f;
            float width = rect.width - 24f;
            const float rewardWidth = 92f;
            Color color = done ? UiTheme.Green : UiTheme.Text;
            var titleRect = new Rect(x, rect.y + 6f, width - rewardWidth - 6f, description == null ? 40f : 22f);
            if (description == null) Ui.Label(titleRect, title, titleSize, color);
            else
            {
                Ui.LabelLine(titleRect, title, titleSize, color);
                Ui.LabelLine(new Rect(x, rect.y + 27f, width, 20f), description, 13, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            }

            Ui.LabelLine(new Rect(rect.xMax - 10f - rewardWidth, rect.y + 6f, rewardWidth, 22f), "+" + Money(reward), 15,
                done ? UiTheme.TextDim : UiTheme.Yellow, TextAnchor.MiddleRight);

            float barY = rect.yMax - 18f;
            if (done)
            {
                Ui.Label(new Rect(x, barY - 5f, width, 18f), "FEITO", 12, UiTheme.Green);
                return;
            }

            const float countWidth = 70f;
            Ui.Bar(new Rect(x, barY, width - countWidth, 8f), target > 0 ? progress / (float)target : 0f, UiTheme.Blue);
            Ui.LabelLine(new Rect(rect.xMax - 10f - countWidth, barY - 6f, countWidth, 20f), progress + " / " + target, 13, UiTheme.TextDim,
                TextAnchor.MiddleRight);
        }
    }
}
