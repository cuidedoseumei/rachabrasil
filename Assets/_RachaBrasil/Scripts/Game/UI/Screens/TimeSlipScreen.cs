using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// A papeleta da puxada na tela: um cartão de papel, como o que a torre de cronometragem imprime,
    /// com as marcas das duas pistas lado a lado. Abre por cima da tela de resultado; os números vêm
    /// prontos de <see cref="TimeSlip"/>.
    /// </summary>
    public sealed class TimeSlipScreen : GameScreen
    {
        private const float PaperWidth = 500f;
        private const float RowHeight = 30f;

        private static readonly Color Paper = new Color(0.96f, 0.94f, 0.86f, 1f);
        private static readonly Color PaperShade = new Color(0.89f, 0.86f, 0.76f, 1f);
        private static readonly Color Ink = new Color(0.13f, 0.13f, 0.17f, 1f);
        private static readonly Color InkDim = new Color(0.36f, 0.35f, 0.36f, 1f);
        private static readonly Color InkRed = new Color(0.72f, 0.14f, 0.12f, 1f);

        private readonly TimeSlip slip;

        // Escala do cartão no quadro atual: ele encolhe para caber inteiro na altura que sobrar.
        private float scale = 1f;

        public TimeSlipScreen(TimeSlip slip)
        {
            this.slip = slip;
        }

        public override void OnConfirm()
        {
            App.Back();
        }

        public override void Draw()
        {
            App.Header("PAPELETA", slip.trackName + " · " + slip.distanceLabel);
            Rect area = ContentArea;

            int fouls = (slip.leftFoul != null ? 1 : 0) + (slip.rightFoul != null ? 1 : 0);
            float designHeight = 282f + slip.rows.Count * RowHeight + fouls * 20f;
            scale = Mathf.Min(1f, area.height / designHeight, area.width / PaperWidth);

            float width = PaperWidth * scale;
            float height = designHeight * scale;
            var paper = new Rect(area.x + (area.width - width) * 0.5f, area.y + (area.height - height) * 0.5f, width, height);

            Ui.Box(new Rect(paper.x + 6f, paper.y + 8f, paper.width, paper.height), new Color(0f, 0f, 0f, 0.45f));
            Ui.Box(paper, Paper);
            DrawPerforation(paper, paper.y + S(5f));
            DrawPerforation(paper, paper.yMax - S(11f));

            float left = paper.x + S(30f);
            float inner = paper.width - S(60f);
            float y = paper.y + S(22f);

            Line(left, ref y, inner, 34f, "RACHA BRASIL", 26, Ink, TextAnchor.MiddleCenter);
            Line(left, ref y, inner, 20f, "PAPELETA Nº " + slip.number.ToString("D4"), 13, InkDim, TextAnchor.MiddleCenter);
            Line(left, ref y, inner, 24f, slip.trackName + " · " + slip.distanceLabel, 15, Ink, TextAnchor.MiddleCenter);
            Line(left, ref y, inner, 18f, slip.categoryLabel, 12, InkDim, TextAnchor.MiddleCenter);
            Line(left, ref y, inner, 18f, slip.dateText, 12, InkDim, TextAnchor.MiddleCenter);
            Dashes(left, ref y, inner);

            // Colunas: o nome da marca à esquerda e as duas pistas alinhadas pela direita.
            float column = inner * 0.34f;
            float rightX = left + inner - column;
            float leftX = slip.solo ? rightX : rightX - column;
            float labelWidth = leftX - left;

            DrawLaneHeader(leftX, y, column, "PISTA 1", slip.leftDriver, slip.leftCar, !slip.solo && slip.winnerLane == 0);
            if (!slip.solo) DrawLaneHeader(rightX, y, column, "PISTA 2", slip.rightDriver, slip.rightCar, slip.winnerLane == 1);
            y += S(64f);
            Dashes(left, ref y, inner);

            for (int i = 0; i < slip.rows.Count; i++)
            {
                TimeSlipRow row = slip.rows[i];
                var band = new Rect(left, y, inner, S(RowHeight));
                if (row.strong) Ui.Box(band, PaperShade);
                int size = Font(row.strong ? 19 : 17);
                Ui.Label(new Rect(left + S(6f), y, labelWidth, band.height), row.label, Font(15), row.strong ? Ink : InkDim, TextAnchor.MiddleLeft, row.strong);
                Ui.Label(new Rect(leftX, y, column - S(6f), band.height), row.left, size, Ink, TextAnchor.MiddleRight, row.strong);
                if (!slip.solo)
                    Ui.Label(new Rect(rightX, y, column - S(6f), band.height), row.right, size, Ink, TextAnchor.MiddleRight, row.strong);
                y += band.height;
            }

            Dashes(left, ref y, inner);
            if (slip.leftFoul != null) Line(left, ref y, inner, 20f, "Pista 1: " + slip.leftFoul, 13, InkRed, TextAnchor.MiddleCenter);
            if (slip.rightFoul != null) Line(left, ref y, inner, 20f, "Pista 2: " + slip.rightFoul, 13, InkRed, TextAnchor.MiddleCenter);
            Line(left, ref y, inner, 36f, slip.verdict, 18, Ink, TextAnchor.MiddleCenter);
        }

        private void DrawLaneHeader(float x, float y, float width, string lane, string driver, string car, bool winner)
        {
            var tag = new Rect(x + S(4f), y, width - S(8f), S(22f));
            if (winner)
            {
                Ui.Box(tag, Ink);
                Ui.Label(tag, lane + " · VENCEU", Font(12), Paper, TextAnchor.MiddleCenter);
            }
            else
            {
                Ui.Outline(tag, InkDim, 1f);
                Ui.Label(tag, lane, Font(12), InkDim, TextAnchor.MiddleCenter);
            }

            Ui.Label(new Rect(x, y + S(24f), width - S(6f), S(20f)), Fit(driver, Font(14), width - S(6f), true), Font(14), Ink, TextAnchor.MiddleRight);
            Ui.Label(new Rect(x, y + S(43f), width - S(6f), S(18f)), Fit(car, Font(11), width - S(6f), false), Font(11), InkDim,
                TextAnchor.MiddleRight, false);
        }

        /// <summary>Corta o texto com reticências para caber na coluna.</summary>
        private string Fit(string text, int size, float width, bool bold)
        {
            if (string.IsNullOrEmpty(text) || Ui.TextWidth(text, size, bold) <= width) return text;
            int length = text.Length;
            while (length > 1 && Ui.TextWidth(text.Substring(0, length) + "…", size, bold) > width) length--;
            return text.Substring(0, length).TrimEnd() + "…";
        }

        private void Line(float x, ref float y, float width, float height, string text, int size, Color color, TextAnchor anchor)
        {
            if (string.IsNullOrEmpty(text)) return;
            Ui.Label(new Rect(x, y, width, S(height)), text, Font(size), color, anchor);
            y += S(height);
        }

        /// <summary>Linha tracejada de separação, como o picote impresso.</summary>
        private void Dashes(float x, ref float y, float width)
        {
            float dash = S(8f);
            float gap = S(5f);
            float thickness = Mathf.Max(1f, S(2f));
            for (float at = x; at < x + width; at += dash + gap)
                Ui.Box(new Rect(at, y + S(6f), Mathf.Min(dash, x + width - at), thickness), InkDim);
            y += S(14f);
        }

        /// <summary>Furos do papel de impressora no alto e no pé do cartão.</summary>
        private void DrawPerforation(Rect paper, float y)
        {
            float hole = S(6f);
            float step = S(20f);
            for (float at = paper.x + S(12f); at + hole < paper.xMax - S(6f); at += step)
                Ui.Box(new Rect(at, y, hole, hole), PaperShade);
        }

        private float S(float value)
        {
            return value * scale;
        }

        private int Font(int size)
        {
            return Mathf.Max(8, Mathf.RoundToInt(size * scale));
        }
    }
}
