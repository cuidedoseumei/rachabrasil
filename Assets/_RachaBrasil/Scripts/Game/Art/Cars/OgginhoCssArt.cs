using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Ogginho CSS: o Fiat Oggi CSS de 1984, o sedãzinho de 2 portas feito no Brasil a partir do 147. A
    /// forma foi traçada numa vista de lado sem perspectiva: o porta-malas curto com o aerofólio na
    /// tampa, a coluna traseira inclinada, o teto reto com a pinga-chuva saltada atrás, o para-brisa
    /// deitado e o capô baixo até a frente curta. Detalhes: os para-choques pretos envolventes com o
    /// defletor embaixo da frente, as caixas de roda com a borda de plástico, o vinco da cintura e o de
    /// baixo, os vidros com a moldura preta, o quebra-vento, o retrovisor preto, a maçaneta preta, a
    /// lanterna vermelha, o farol com a seta âmbar, o escapamento e as rodas de aço com os furos ovais.
    /// Medidas: 2,23 m de entre-eixos e 1,37 m de altura; o comprimento ficou o do traçado, 3,66 m.
    /// </summary>
    internal static class OgginhoCssArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 ChromeDark = new Color32(104, 108, 116, 255);
        private static readonly Color32 Pipe = new Color32(132, 134, 140, 255);
        private static readonly Color32 Well = new Color32(12, 12, 16, 255);
        private static readonly Color32 Frame = new Color32(16, 16, 20, 255);
        private static readonly Color32 Rubber = new Color32(44, 44, 50, 255);
        private static readonly Color32 RubberLight = new Color32(70, 70, 78, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampRed = new Color32(156, 26, 30, 255);
        private static readonly Color32 LampAmber = new Color32(222, 128, 36, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "ogginho_css",
                inspiration = "Fiat Oggi CSS 1.4 1984 (sedã de 2 portas)",
                widthM = 1.58f,
                heightM = 1.37f,
                wheelbaseM = 2.225f,
                rearOverhangM = 0.781f,
                frontOverhangM = 0.649f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.OggiSteelHoles
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,781
            float front = p.FrontAxleX; // 3,006
            float length = front + 0.649f;
            float px = p.Pixel;

            // Lataria: porta-malas curto com o aerofólio, coluna inclinada, teto reto, para-brisa deitado e
            // o capô baixo; os para-choques, o defletor e o escapamento entram no contorno.
            p.Poly(c.Base, 0.07f, 0.903f, 0.09f, 0.873f, 0.065f, 0.814f, 0.05f, 0.764f, 0.045f, 0.714f,
                0.045f, 0.564f, 0.06f, 0.544f, 0.015f, 0.544f, 0f, 0.518f, 0f, 0.464f, 0.005f, 0.444f, 0.04f, 0.394f, 0.093f, 0.363f, 0.093f, 0.269f,
                0.5f, 0.269f, 0.5f, 0.303f, 0.6f, 0.224f, 2.7f, 0.224f, 3.3f, 0.254f, 3.342f, 0.256f, 3.567f, 0.256f, 3.57f, 0.274f, 3.6f, 0.314f,
                3.625f, 0.354f, 3.625f, 0.444f, 3.655f, 0.454f, 3.655f, 0.534f, 3.64f, 0.546f, 3.605f, 0.546f, 3.605f, 0.714f, 3.58f, 0.758f, 3.55f, 0.784f,
                3.5f, 0.806f, 3.45f, 0.822f, 3.4f, 0.837f, 3.35f, 0.847f, 3.3f, 0.859f, 3.25f, 0.865f, 3.2f, 0.875f, 3.15f, 0.881f, 3.1f, 0.887f,
                3.05f, 0.893f, 3f, 0.897f, 2.95f, 0.903f, 2.9f, 0.905f, 2.85f, 0.909f, 2.8f, 0.911f, 2.75f, 0.911f, 2.7f, 0.915f, 2.66f, 0.929f,
                2.63f, 0.949f, 2.6f, 0.978f, 2.55f, 1.028f, 2.5f, 1.075f, 2.45f, 1.121f, 2.4f, 1.167f, 2.35f, 1.212f, 2.3f, 1.256f, 2.25f, 1.305f,
                2.2f, 1.33f, 2.15f, 1.342f, 2.1f, 1.353f, 2.05f, 1.356f, 2f, 1.358f, 1.95f, 1.361f, 1.9f, 1.365f, 1.8f, 1.368f, 1.7f, 1.37f,
                1.5f, 1.37f, 1.4f, 1.368f, 1.3f, 1.365f, 1.2f, 1.361f, 1.1f, 1.353f, 1.05f, 1.345f, 1f, 1.338f, 0.93f, 1.336f, 0.895f, 1.329f,
                0.882f, 1.259f, 0.85f, 1.225f, 0.8f, 1.181f, 0.75f, 1.137f, 0.7f, 1.09f, 0.65f, 1.042f, 0.6f, 0.996f, 0.55f, 0.964f, 0.5f, 0.958f,
                0.45f, 0.952f, 0.4f, 0.947f, 0.36f, 0.939f, 0.32f, 0.942f, 0.3f, 0.947f, 0.25f, 0.952f, 0.2f, 0.952f, 0.15f, 0.95f, 0.1f, 0.939f,
                0.08f, 0.931f);
            p.SealBody();

            // Luz: acima da cintura mais claro e a parte de cima brilhando.
            p.Rect(c.Light, 0f, 0.754f, length, 0.974f);
            p.TopLight(c.Lighter, 0.984f);
            p.Line(c.Lighter, 0.06f, 0.752f, 3.6f, 0.752f);
            p.Line(c.Darker, 0.06f, 0.752f - px, 3.6f, 0.752f - px);
            p.Line(c.Lighter, 0.1f, 0.508f, 3.33f, 0.508f);
            p.Line(c.Darker, 0.1f, 0.508f - px, 3.33f, 0.508f - px);
            p.Line(c.Light, 1.12f, 0.319f, 2.68f, 0.319f);

            // Aerofólio na tampa do porta-malas.
            p.Poly(c.Lighter, 0.075f, 0.919f, 0.09f, 0.933f, 0.3f, 0.946f, 0.32f, 0.939f, 0.1f, 0.919f);

            // Bordas de plástico das caixas de roda.
            p.Ellipse(Rubber, rear, 0.2805f, 0.335f, 0.40f);
            p.Ellipse(Rubber, front, 0.2805f, 0.335f, 0.40f);
            p.Ellipse(RubberLight, rear, 0.2805f + px, 0.33f, 0.395f);
            p.Ellipse(RubberLight, front, 0.2805f + px, 0.33f, 0.395f);
            p.Ellipse(Rubber, rear, 0.2805f, 0.325f, 0.39f);
            p.Ellipse(Rubber, front, 0.2805f, 0.325f, 0.39f);

            // Lanterna vermelha na traseira.
            p.Rect(Frame, 0.045f, 0.564f, 0.14f, 0.714f);
            p.Rect(LampRed, 0.05f, 0.572f, 0.135f, 0.706f);
            p.Rect(Shade(LampRed, 1.3f), 0.05f, 0.673f, 0.135f, 0.706f);

            // Vidros com a moldura preta: o traseiro, a coluna, o da porta e o quebra-vento.
            p.Poly(Frame, 0.77f, 0.899f, 2.47f, 0.899f, 2.47f, 0.944f, 2.19f, 1.264f, 1.06f, 1.264f, 0.77f, 0.944f);
            p.Poly(Glass, 0.84f, 0.929f, 1.525f, 0.929f, 1.525f, 1.229f, 1.15f, 1.229f, 0.84f, 0.949f);
            p.Poly(GlassLight, 1f, 0.929f, 1.525f, 0.929f, 1.525f, 1.229f, 1.15f, 1.229f, 1f, 1.084f);
            p.Poly(Glass, 1.645f, 0.933f, 2.105f, 0.933f, 2.105f, 1.229f, 1.645f, 1.229f);
            p.Poly(GlassLight, 1.66f, 0.944f, 2.09f, 0.944f, 2.09f, 1.214f, 1.66f, 1.214f);
            p.Poly(Glass, 2.14f, 0.933f, 2.43f, 0.933f, 2.14f, 1.219f);
            p.Poly(GlassMid, 2.15f, 0.944f, 2.4f, 0.944f, 2.15f, 1.194f);

            // Para-brisa deitado e o limpador.
            p.Poly(GlassMid, 2.21f, 1.324f, 2.62f, 0.954f, 2.66f, 0.954f, 2.29f, 1.284f);
            p.Line(Frame, 2.6f, 0.944f, 2.66f, 1.014f);

            // Retrovisor preto.
            p.Poly(Frame, 2.27f, 0.879f, 2.37f, 0.919f, 2.4f, 0.893f, 2.32f, 0.873f);
            p.Rect(Frame, 2.35f, 0.919f, 2.45f, 1.014f);
            p.Rect(RubberLight, 2.355f, 0.988f, 2.445f, 1.008f);

            // Recorte da porta e a maçaneta preta.
            p.Line(c.Darker, 1.553f, 0.899f, 1.54f, 0.814f);
            p.Line(c.Darker, 1.54f, 0.814f, 1.53f, 0.363f);
            p.Line(c.Darker, 1.53f, 0.363f, 1.56f, 0.324f);
            p.Line(c.Darker, 1.56f, 0.324f, 2.55f, 0.324f);
            p.Line(c.Darker, 2.567f, 0.324f, 2.567f, 0.899f);
            p.Rect(Frame, 1.575f, 0.784f, 1.71f, 0.829f);
            p.Rect(RubberLight, 1.585f, 0.819f, 1.7f, 0.826f);
            p.Ellipse(ChromeDark, 1.69f, 0.804f, 0.012f, 0.012f);

            // Corte do capô.
            p.Line(c.Darker, 2.69f, 0.893f, 2.69f, 0.754f);
            p.Line(c.Lighter, 2.75f, 0.734f, 3.55f, 0.734f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.2805f, 0.305f, 0.37f);
            p.Ellipse(Well, front, 0.2805f, 0.305f, 0.37f);

            // Farol com a seta âmbar embaixo.
            p.Rect(Frame, 3.475f, 0.534f, 3.605f, 0.704f);
            p.Rect(LampLens, 3.485f, 0.623f, 3.6f, 0.697f);
            p.Rect(LampAmber, 3.485f, 0.542f, 3.6f, 0.619f);

            // Para-choques pretos envolventes e o defletor da frente.
            p.Poly(Rubber, 0f, 0.518f, 0.015f, 0.544f, 0.53f, 0.544f, 0.5f, 0.314f, 0.3f, 0.324f, 0.1f, 0.358f,
                0.04f, 0.394f, 0.005f, 0.454f);
            p.Rect(RubberLight, 0.02f, 0.528f, 0.48f, 0.538f);
            p.Poly(Rubber, 3.33f, 0.544f, 3.64f, 0.546f, 3.655f, 0.534f, 3.655f, 0.454f, 3.625f, 0.444f,
                3.625f, 0.354f, 3.6f, 0.314f, 3.57f, 0.274f, 3.567f, 0.256f, 3.342f, 0.256f, 3.33f, 0.363f);
            p.Rect(RubberLight, 3.35f, 0.528f, 3.645f, 0.538f);
            p.Line(Frame, 3.35f, 0.368f, 3.62f, 0.368f);

            // Escapamento saindo embaixo da traseira.
            p.Rect(Pipe, 0.093f, 0.272f, 0.33f, 0.314f);
            p.Rect(Shade(Pipe, 1.25f), 0.093f, 0.301f, 0.33f, 0.31f);
            p.Rect(Frame, 0.093f, 0.276f, 0.1f, 0.309f);
            p.Rect(ChromeDark, 0.33f, 0.276f, 0.5f, 0.298f);

            p.ClipToBody();
        }

        private static Color32 Shade(Color32 color, float k)
        {
            return PlaceholderArt.Shade(color, k);
        }
    }
}
