using System.Collections.Generic;
using System.Text;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// O desenho do tutorial da primeira corrida (<see cref="RaceTutorial"/>): os cartões que param a
    /// corrida, a faixa de instrução no alto e a luz em volta das letras e dos símbolos de cada etapa
    /// (barra do pneu, pinheirinho, giro, pedais e botões). Nos textos, o que está entre chaves
    /// ("{ZONA IDEAL}") sai aceso, pulsando em amarelo.
    /// </summary>
    public sealed class RaceTutorialCoach
    {
        /// <summary>O que o jogador fez no cartão deste quadro.</summary>
        public enum CardAnswer
        {
            None,
            Continue,
            Skip
        }

        /// <summary>Uma tecla (ou botão de toque) acesa no cartão: a tecla e o que ela faz.</summary>
        private struct Chip
        {
            public string key;
            public string label;

            public Chip(string key, string label)
            {
                this.key = key;
                this.label = label;
            }
        }

        private static readonly Color Lit = UiTheme.Yellow;
        private static readonly Color LightHot = new Color(1f, 0.93f, 0.62f, 1f);

        private readonly List<Rect> spots = new List<Rect>();
        private readonly StringBuilder builder = new StringBuilder();

        public RaceTutorial Tutorial { get; private set; }

        public RaceTutorialCoach()
        {
            Tutorial = new RaceTutorial();
        }

        /// <summary>Pulso de 0 a 1 que faz as luzes respirarem.</summary>
        private static float Pulse
        {
            get { return 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4.2f); }
        }

        // =====================================================================
        //  CORRIDA
        // =====================================================================

        /// <summary>
        /// Desenha o passo atual por cima da corrida. Devolve o que o jogador respondeu num cartão
        /// (os passos sem cartão devolvem <see cref="CardAnswer.None"/>).
        /// </summary>
        public CardAnswer Draw(Ui ui, RaceHud hud, DragRaceSession session, bool touch)
        {
            if (session == null) return CardAnswer.None;
            spots.Clear();
            RaceLane player = session.Player;

            switch (Tutorial.Step)
            {
                case TutorialStep.Intro:
                    return Card(ui, hud, "BEM-VINDO À PISTA",
                        "Ei corredor, sei que você deve ser experiente, mas vou te mostrar como correr por aqui, {é fácil demais}.\n" +
                        "São só quatro passos: {burnout}, {alinhar}, {largar no verde} e {trocar as marchas}.",
                        null, "BORA!", true);

                case TutorialStep.BurnoutTips:
                    Spot(hud.TireBarRect);
                    if (touch)
                    {
                        Spot(hud.TouchRect(RaceTouchLayout.Throttle));
                        Spot(hud.TouchRect(RaceTouchLayout.Action));
                    }

                    return Card(ui, hud, "1 · BURNOUT",
                        "Primeiro esquente os pneus: segure o {ACELERADOR} e o carro faz o burnout. Fique de olho na barra " +
                        "{PNEUS}: o ponto certo é a {ZONA IDEAL}, em verde. Pneu frio patina; quente demais gasta.\n" +
                        "No ponto, vá {ALINHAR}.",
                        touch
                            ? new[] { new Chip("ACELERADOR", "pedal da direita"), new Chip("ALINHAR", "botão da esquerda") }
                            : new[] { new Chip("W", "acelerar"), new Chip("ENTER", "alinhar") },
                        "ENTENDI", false);

                case TutorialStep.StagingTips:
                    Spot(hud.TreeRect);
                    Spot(hud.DashboardRect);
                    if (touch)
                    {
                        Spot(hud.TouchRect(RaceTouchLayout.Brake));
                        Spot(hud.TouchRect(RaceTouchLayout.Throttle));
                    }

                    return Card(ui, hud, "2 · ALINHAR E LARGAR",
                        "{SEGURE o FREIO}: o carro encosta na linha e acendem as luzes do {STAGE} no {PINHEIRINHO}.\n" +
                        "Sem soltar o freio, suba o giro com o {ACELERADOR}" + LaunchRpmText(hud) + ".\n" +
                        "Os amarelos acendem um por um: quando acender o {VERDE}, {SOLTE o FREIO}. Soltar antes é queimar a largada.",
                        touch
                            ? new[] { new Chip("FREIO", "segure; solte no verde"), new Chip("ACELERADOR", "sobe o giro") }
                            : new[] { new Chip("ESPAÇO", "freio: segure, solte no verde"), new Chip("W", "sobe o giro") },
                        "ENTENDI", false);

                case TutorialStep.ShiftTips:
                    Spot(hud.DashboardRect);
                    if (touch) Spot(hud.TouchRect(RaceTouchLayout.Shift));
                    return Card(ui, hud, "3 · TROCA DE MARCHA",
                        "Acendeu a {LUZ DE TROCA}: troque a marcha {AGORA}!\n" +
                        "A puxada é assim até a chegada: o acelerador vai a 100% sozinho e você só {TROCA} quando a luz acender.",
                        touch ? new[] { new Chip("TROCA", "botão redondo da direita") } : new[] { new Chip("E", "trocar a marcha") },
                        "TROCAR AGORA", false);
            }

            DrawBanner(ui, hud, session, player, touch);
            return CardAnswer.None;
        }

        /// <summary>Faixa de instrução dos passos em que a corrida anda, no lugar da caixa do painel.</summary>
        private void DrawBanner(Ui ui, RaceHud hud, DragRaceSession session, RaceLane player, bool touch)
        {
            string title;
            string line;
            switch (Tutorial.Step)
            {
                case TutorialStep.Burnout:
                    title = "1 · BURNOUT";
                    Spot(hud.TireBarRect);
                    if (player.tireTemp01 < player.spec.tireOptTempMin)
                    {
                        line = "Segure " + (touch ? "o {ACELERADOR}" : "{[W]}") + " até o pneu chegar na {ZONA IDEAL}";
                        if (touch) Spot(hud.TouchRect(RaceTouchLayout.Throttle));
                    }
                    else
                    {
                        line = player.TireInIdealZone
                            ? "Pneu no ponto! Agora " + (touch ? "toque em {ALINHAR}" : "aperte {[ENTER]} para alinhar")
                            : "Passou do ponto: solte o acelerador e " + (touch ? "toque em {ALINHAR}" : "aperte {[ENTER]}");
                        if (touch) Spot(hud.TouchRect(RaceTouchLayout.Action));
                    }

                    break;

                case TutorialStep.Rolling:
                    title = "2 · ALINHAMENTO";
                    line = "O carro vai sozinho até a linha de largada...";
                    Spot(hud.TreeRect);
                    break;

                case TutorialStep.Staging:
                    title = "2 · ALINHAMENTO";
                    line = (touch ? "{SEGURE o FREIO}" : "{SEGURE [ESPAÇO]}") + " para entrar no {STAGE}";
                    Spot(hud.TreeRect);
                    if (touch) Spot(hud.TouchRect(RaceTouchLayout.Brake));
                    break;

                case TutorialStep.Launch:
                {
                    ChristmasTree tree = session.Tree;
                    Spot(hud.TreeRect);
                    if (tree.IsGreen && !player.launched)
                    {
                        title = "VERDE!";
                        line = touch ? "{SOLTE O FREIO!}" : "{SOLTE O [ESPAÇO]!}";
                    }
                    else
                    {
                        title = tree.IsActive ? "2 · ATENÇÃO NOS AMARELOS" : "2 · ALINHADO";
                        line = "Segure o freio, suba o giro com " + (touch ? "o {ACELERADOR}" : "{[W]}") + LaunchRpmText(hud) +
                               " e solte no {VERDE}";
                        Spot(hud.DashboardRect);
                    }

                    if (touch) Spot(hud.TouchRect(RaceTouchLayout.Brake));
                    break;
                }

                case TutorialStep.Run:
                    title = "3 · PUXADA";
                    line = "Saiu! O acelerador vai sozinho. Espere a {LUZ DE TROCA} acender...";
                    Spot(hud.DashboardRect);
                    break;

                case TutorialStep.Shifting:
                    title = "3 · PUXADA";
                    bool lastGear = player.Gear >= player.spec.gearCount;
                    line = lastGear
                        ? "Última marcha: agora é só segurar até a {CHEGADA}"
                        : "Isso! Troque com " + (touch ? "{TROCA}" : "{[E]}") + " sempre que a {LUZ} acender, até a chegada";
                    Spot(hud.DashboardRect);
                    if (touch && !lastGear) Spot(hud.TouchRect(RaceTouchLayout.Shift));
                    break;

                case TutorialStep.Braking:
                    title = "4 · FRENAGEM";
                    if (player.redLight)
                        line = "{QUEIMOU!} O freio foi solto antes do verde.";
                    else if (player.stage == LaneStage.Done)
                        line = "Esperando o adversário... " + (touch ? "toque em {PULAR}" : "{[ENTER]} pula") + " para ver o resultado";
                    else
                        line = "Passou a linha! O {FREIO} e o {PARAQUEDAS} são automáticos";
                    if (touch && player.stage == LaneStage.Done) Spot(hud.TouchRect(RaceTouchLayout.Action));
                    break;

                default:
                    return;
            }

            DrawSpots();

            // A faixa fica onde o painel põe a caixa de instrução, crescendo para baixo se precisar.
            Rect box = hud.InstructionRect;
            if (box.width < 1f) box = new Rect(ui.Width * 0.5f - 290f, 40f, 580f, 54f);
            float textHeight = ui.RichTextHeight(Strip(line), 16, box.width - 24f);
            box.height = Mathf.Max(box.height, 30f + textHeight + 8f);
            float pulse = Pulse;
            UiSkin.Glow(box, UiTheme.WithAlpha(Lit, 0.25f + 0.25f * pulse), 16f);
            UiSkin.Glass(box, 14f, 0.84f);
            UiSkin.Stroke(box, UiTheme.WithAlpha(Lit, 0.55f + 0.35f * pulse), 2f, 14f);
            GlowText(ui, new Rect(box.x, box.y + 3f, box.width, 24f), "{" + title + "}", 18, TextAnchor.MiddleCenter);
            GlowText(ui, new Rect(box.x + 12f, box.y + 28f, box.width - 24f, box.height - 30f), line, 16, TextAnchor.UpperCenter);
        }

        private static string LaunchRpmText(RaceHud hud)
        {
            float rpm = hud.LaunchHintRpm;
            return rpm > 0f ? " perto de {" + Mathf.RoundToInt(rpm / 100f) * 100 + " rpm}" : "";
        }

        // =====================================================================
        //  CARTÃO (A CORRIDA PARADA)
        // =====================================================================

        private CardAnswer Card(Ui ui, RaceHud hud, string title, string body, Chip[] chips, string continueLabel, bool intro)
        {
            // A tela escurece, menos onde está aceso: o olho vai direto para o que importa.
            DimExcept(ui, new Color(0.01f, 0.02f, 0.05f, 0.62f));
            DrawSpots();

            Rect safe = ui.Safe;
            // Entre os pedais de toque (a 20% de cada lado) e abaixo da barra do pneu e da instrução.
            float left = safe.x + safe.width * 0.21f;
            float right = safe.xMax - safe.width * 0.21f;
            float top = Mathf.Max(Mathf.Max(hud.InstructionRect.yMax, hud.TireBarRect.yMax), Mathf.Max(safe.y, 0f) + 60f) + 12f;
            float bottom = ui.Height - 14f;
            for (int i = 0; i < spots.Count; i++)
            {
                Rect spot = spots[i];
                // O giro aceso fica à vista embaixo; o pinheirinho aceso, à direita.
                if (spot == hud.DashboardRect) bottom = Mathf.Min(bottom, spot.y - 14f);
                else if (spot == hud.TreeRect && spot.x < right + 10f && spot.x > ui.Width * 0.5f) right = Mathf.Min(right, spot.x - 16f);
            }

            float width = Mathf.Min(intro ? 640f : 600f, right - left);
            const float pad = 22f;
            float inner = width - pad * 2f;

            // A letra diminui até o cartão caber na altura livre; em tela muito baixa as teclas saem
            // do cartão (os botões continuam acesos na tela).
            int size = 17;
            float bodyHeight;
            float height;
            while (true)
            {
                bodyHeight = ui.RichTextHeight(Strip(body), size, inner, false);
                height = pad + 34f + 10f + bodyHeight + (chips != null ? 14f + 40f : 0f) + 18f + 48f + pad;
                if (height <= bottom - top) break;
                if (size > 14)
                {
                    size--;
                    continue;
                }

                if (chips == null) break;
                chips = null;
                size = 16;
            }

            float x = left + (right - left - width) * 0.5f;
            float y = Mathf.Max(top, top + (bottom - top - height) * 0.4f);
            var rect = new Rect(x, y, width, height);

            float pulse = Pulse;
            UiSkin.Glow(rect, UiTheme.WithAlpha(Lit, 0.22f + 0.22f * pulse), 20f);
            ui.Window(rect);
            UiSkin.Stroke(rect, UiTheme.WithAlpha(Lit, 0.5f + 0.4f * pulse), 2f, UiSkin.Radius);

            float cy = rect.y + pad;
            GlowText(ui, new Rect(rect.x + pad, cy, inner, 34f), "{" + title + "}", 24, TextAnchor.MiddleLeft);
            cy += 34f + 10f;
            GlowText(ui, new Rect(rect.x + pad, cy, inner, bodyHeight), body, size, TextAnchor.UpperLeft, false);
            cy += bodyHeight;

            if (chips != null)
            {
                cy += 14f;
                float cx = rect.x + pad;
                for (int i = 0; i < chips.Length; i++) cx = DrawChip(ui, cx, cy, chips[i]) + 12f;
                cy += 40f;
            }

            // Botões: continuar (aceso) e pular o tutorial.
            float by = rect.yMax - pad - 48f;
            float continueWidth = Mathf.Min(220f, inner * 0.5f);
            var continueRect = new Rect(rect.xMax - pad - continueWidth, by, continueWidth, 48f);
            UiSkin.Glow(continueRect, UiTheme.WithAlpha(Lit, 0.35f + 0.35f * pulse), 16f);
            CardAnswer answer = CardAnswer.None;
            if (ui.Button(continueRect, continueLabel, ButtonKind.Primary, true, 18, intro ? UiIcon.Flag : UiIcon.Play))
                answer = CardAnswer.Continue;
            float skipWidth = Mathf.Min(200f, inner - continueWidth - 12f);
            if (ui.Button(new Rect(rect.x + pad, by, skipWidth, 48f), "PULAR TUTORIAL", ButtonKind.Quiet, true, 14, UiIcon.Exit))
                answer = CardAnswer.Skip;
            return answer;
        }

        /// <summary>Tecla acesa: a tecla (ou o nome do botão de toque) numa plaquinha dourada e o que ela faz.</summary>
        private static float DrawChip(Ui ui, float x, float y, Chip chip)
        {
            const float height = 36f;
            float keyWidth = Mathf.Max(height, ui.TextWidth(chip.key, 15) + 22f);
            float labelWidth = ui.TextWidth(chip.label, 14, false) + 18f;
            var rect = new Rect(x, y, keyWidth + labelWidth, height);
            float pulse = Pulse;

            UiSkin.Glow(rect, UiTheme.WithAlpha(Lit, 0.30f + 0.30f * pulse), 14f);
            UiSkin.Fill(rect, new Color(0.02f, 0.04f, 0.08f, 0.95f), 9f);
            UiSkin.Stroke(rect, UiTheme.WithAlpha(Lit, 0.6f + 0.3f * pulse), 1.5f, 9f);
            var key = new Rect(rect.x + 4f, rect.y + 4f, keyWidth - 8f, height - 8f);
            UiSkin.Gradient(key, Color.Lerp(new Color(1f, 0.88f, 0.48f), Color.white, pulse * 0.35f), new Color(0.95f, 0.62f, 0.02f), 6f);
            ui.Label(key, chip.key, 15, UiTheme.Dark, TextAnchor.MiddleCenter);
            ui.Label(new Rect(key.xMax + 10f, rect.y, labelWidth - 10f, height), chip.label, 14, UiTheme.Text, TextAnchor.MiddleLeft, false);
            return rect.xMax;
        }

        // =====================================================================
        //  RESULTADO
        // =====================================================================

        /// <summary>O fecho do tutorial, conforme a corrida acabou (texto com as partes acesas entre chaves).</summary>
        public static string Summary(DragRaceSession session)
        {
            RaceLane player = session.Player;
            if (player.redLight)
                return "{Queimou a largada}: o freio foi solto antes do {VERDE}. Corra de novo e só solte quando o verde acender.";
            if (player.neverLaunched)
                return "O carro não largou: quando acender o {VERDE}, é só {soltar o freio}. Corra de novo!";

            const string recap = "É só isso: {burnout} até a zona ideal, {segurar o freio}, {soltar no verde} e {trocar na luz}. " +
                                 "Na carreira cada corrida tem inscrição, gasta peças e paga prêmio.";
            RaceResult result = session.Result;
            return result != null && result.playerWon ? "{Mandou bem, corredor!} " + recap : "O novato chegou antes desta vez, mas o caminho é esse. " + recap;
        }

        /// <summary>Caixa acesa com o fecho do tutorial (no pé do resultado).</summary>
        public void DrawSummary(Ui ui, Rect rect, string summary)
        {
            float pulse = Pulse;
            UiSkin.Glow(rect, UiTheme.WithAlpha(Lit, 0.22f + 0.22f * pulse), 14f);
            UiSkin.Fill(rect, new Color(0.02f, 0.04f, 0.08f, 0.92f), 10f);
            UiSkin.Stroke(rect, UiTheme.WithAlpha(Lit, 0.5f + 0.35f * pulse), 1.5f, 10f);
            GlowText(ui, new Rect(rect.x + 12f, rect.y + 8f, rect.width - 24f, rect.height - 16f), summary, 14, TextAnchor.UpperLeft, false);
        }

        /// <summary>Luz pulsando em volta de um botão (o botão principal do resultado).</summary>
        public static void Highlight(Rect rect)
        {
            float pulse = Pulse;
            UiSkin.Glow(rect, UiTheme.WithAlpha(Lit, 0.35f + 0.35f * pulse), 16f);
        }

        // =====================================================================
        //  LUZES
        // =====================================================================

        private void Spot(Rect rect)
        {
            if (rect.width > 1f && rect.height > 1f) spots.Add(rect);
        }

        /// <summary>Anel dourado pulsando em volta de cada parte acesa do painel.</summary>
        private void DrawSpots()
        {
            float pulse = Pulse;
            for (int i = 0; i < spots.Count; i++)
            {
                Rect rect = Grow(spots[i], 6f);
                UiSkin.Glow(rect, UiTheme.WithAlpha(Lit, 0.40f + 0.45f * pulse), 20f);
                UiSkin.Stroke(rect, UiTheme.WithAlpha(Color.Lerp(Lit, LightHot, pulse), 0.75f + 0.25f * pulse), 2.5f, 14f);
            }
        }

        /// <summary>Escurece a tela inteira, deixando sem véu os retângulos acesos (faixa por faixa na vertical).</summary>
        private void DimExcept(Ui ui, Color color)
        {
            var edges = new List<float> { 0f, ui.Height };
            for (int i = 0; i < spots.Count; i++)
            {
                Rect hole = Grow(spots[i], 6f);
                edges.Add(Mathf.Clamp(hole.yMin, 0f, ui.Height));
                edges.Add(Mathf.Clamp(hole.yMax, 0f, ui.Height));
            }

            edges.Sort();
            var cuts = new List<Vector2>();
            for (int e = 0; e + 1 < edges.Count; e++)
            {
                float y0 = edges[e];
                float y1 = edges[e + 1];
                if (y1 - y0 < 0.5f) continue;
                float mid = (y0 + y1) * 0.5f;

                cuts.Clear();
                for (int i = 0; i < spots.Count; i++)
                {
                    Rect hole = Grow(spots[i], 6f);
                    if (mid > hole.yMin && mid < hole.yMax) cuts.Add(new Vector2(hole.xMin, hole.xMax));
                }

                cuts.Sort((a, b) => a.x.CompareTo(b.x));
                float x = 0f;
                for (int i = 0; i < cuts.Count; i++)
                {
                    if (cuts[i].x > x) UiSkin.Flat(new Rect(x, y0, cuts[i].x - x, y1 - y0), color);
                    x = Mathf.Max(x, cuts[i].y);
                }

                if (x < ui.Width) UiSkin.Flat(new Rect(x, y0, ui.Width - x, y1 - y0), color);
            }
        }

        private static Rect Grow(Rect rect, float by)
        {
            return new Rect(rect.x - by, rect.y - by, rect.width + by * 2f, rect.height + by * 2f);
        }

        // =====================================================================
        //  TEXTO ACESO
        // =====================================================================

        /// <summary>
        /// Escreve o texto com as partes entre chaves acesas: primeiro um brilho dourado só nelas
        /// (cópias levemente deslocadas, com o resto transparente), depois o texto por cima.
        /// </summary>
        private void GlowText(Ui ui, Rect rect, string markup, int size, TextAnchor anchor, bool bold = true)
        {
            float pulse = Pulse;
            string glow = Markup(markup, new Color(Lit.r, Lit.g, Lit.b, 0.10f + 0.12f * pulse), true);
            for (int ring = 1; ring <= 2; ring++)
            {
                float d = ring * 1.6f;
                for (int k = 0; k < 8; k++)
                {
                    float angle = k * Mathf.PI * 0.25f;
                    var offset = new Rect(rect.x + Mathf.Cos(angle) * d, rect.y + Mathf.Sin(angle) * d, rect.width, rect.height);
                    ui.RichLabel(offset, glow, size, Color.clear, anchor, bold);
                }
            }

            ui.RichLabel(rect, Markup(markup, Color.Lerp(Lit, LightHot, pulse * 0.6f), false), size, UiTheme.Text, anchor, bold);
        }

        /// <summary>
        /// Troca as chaves por marcas de cor do IMGUI. Na passada do brilho o texto comum fica
        /// transparente (ocupa o mesmo lugar, para o brilho cair certinho atrás das letras acesas).
        /// </summary>
        private string Markup(string text, Color lit, bool glowPass)
        {
            builder.Length = 0;
            string litHex = ColorUtility.ToHtmlStringRGBA(lit);
            int i = 0;
            while (i < text.Length)
            {
                int open = text.IndexOf('{', i);
                if (open < 0)
                {
                    Plain(text.Substring(i), glowPass);
                    break;
                }

                int close = text.IndexOf('}', open + 1);
                if (close < 0)
                {
                    Plain(text.Substring(i), glowPass);
                    break;
                }

                Plain(text.Substring(i, open - i), glowPass);
                builder.Append("<color=#").Append(litHex).Append('>').Append(text, open + 1, close - open - 1).Append("</color>");
                i = close + 1;
            }

            return builder.ToString();
        }

        private void Plain(string text, bool glowPass)
        {
            if (text.Length == 0) return;
            if (glowPass) builder.Append("<color=#00000000>").Append(text).Append("</color>");
            else builder.Append(text);
        }

        /// <summary>O texto sem as chaves (para medir a altura).</summary>
        private static string Strip(string markup)
        {
            return markup.Replace("{", "").Replace("}", "");
        }
    }
}
