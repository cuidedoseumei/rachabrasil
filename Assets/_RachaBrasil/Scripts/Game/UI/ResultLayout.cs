using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Onde fica o painel de resultado. Na pista com placar, e com tela larga o bastante, o painel
    /// vai para a esquerda e a câmera da lateral leva o placar para a faixa livre da direita, para
    /// o tempo e a velocidade finais aparecerem ao lado dos números do painel.
    /// Medidas na tela virtual de 720 de altura (a mesma do HUD e das telas).
    /// </summary>
    public static class ResultLayout
    {
        public const float PanelWidth = 800f;

        /// <summary>Faixa da direita reservada ao placar (5,2 m a 4,6 de ortho dão ~407 de largura).</summary>
        public const float ScoreboardRoom = 440f;

        private const float Margin = 24f;

        private static int scoreboardFrame = -10;

        /// <summary>A câmera chama a cada quadro em que está mostrando o placar no resultado.</summary>
        public static void MarkScoreboardShown()
        {
            scoreboardFrame = Time.frameCount;
        }

        /// <summary>Cabe o painel inteiro à esquerda e o placar à direita.</summary>
        public static bool Fits(float width)
        {
            return width >= PanelWidth + Margin * 2f + ScoreboardRoom;
        }

        private static bool Beside(float width)
        {
            return Time.frameCount - scoreboardFrame <= 1 && Fits(width);
        }

        /// <summary>Centro do painel de resultado (e dos botões embaixo dele).</summary>
        public static float PanelCenterX(float width)
        {
            return Beside(width) ? (width - ScoreboardRoom) * 0.5f : width * 0.5f;
        }

        /// <summary>Largura da coluna de botões ao lado do painel, na interface ampliada.</summary>
        public const float SideButtonsWidth = 264f;

        /// <summary>
        /// Retângulo do painel de resultado. No computador fica no meio (ou à esquerda do placar), com
        /// os botões embaixo. Na interface ampliada não sobra altura para os botões embaixo: o painel
        /// ocupa a tela de cima a baixo e os botões vão numa coluna à direita dele.
        /// </summary>
        public static Rect Panel(float width, float height, float safeLeft, float safeRight)
        {
            if (!UiScale.Large)
            {
                float cx = PanelCenterX(width);
                return new Rect(cx - PanelWidth * 0.5f, 96f, PanelWidth, 470f);
            }

            float room = width - safeLeft - safeRight - 24f;
            float panelWidth = Mathf.Min(PanelWidth, room - SideButtonsWidth - 12f);
            float x = safeLeft + 12f + Mathf.Max(0f, (room - panelWidth - 12f - SideButtonsWidth) * 0.5f);
            return new Rect(x, 10f, panelWidth, height - 20f);
        }

        /// <summary>Onde a câmera põe o centro do placar, em fração da largura da tela.</summary>
        public static float Scoreboard01(float width)
        {
            return (width - ScoreboardRoom * 0.5f) / width;
        }
    }
}
