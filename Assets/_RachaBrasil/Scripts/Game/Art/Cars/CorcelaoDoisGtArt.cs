using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Corcelão II GT: o Ford Corcel II GT de 1980, o cupê de 2 portas feito no Brasil. A forma foi traçada
    /// numa vista de lado sem perspectiva: traseira reta e alta, a coluna traseira comprida e deitada até
    /// o teto reto, para-brisa inclinado e o capô comprido até a frente reta. Detalhes: a parte de baixo
    /// preta de ponta a ponta com o filete vermelho do GT, os para-choques pretos envolventes, o vidro
    /// traseiro grande e o da porta com a moldura preta, a coluna preta, o quebra-vento, o retrovisor
    /// preto, a maçaneta embutida, o vinco do ombro, as caixas de roda com a borda saltada, a lanterna
    /// âmbar e vermelha, o farol retangular com o friso e as rodas de seis raios com o aro cromado.
    /// Medidas: 2,44 m de entre-eixos e 1,34 m de altura; o comprimento ficou o do traçado, 4,41 m.
    /// </summary>
    internal static class CorcelaoDoisGtArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 ChromeDark = new Color32(104, 108, 116, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(30, 30, 34, 255);
        private static readonly Color32 Frame = new Color32(22, 22, 26, 255);
        private static readonly Color32 Rubber = new Color32(40, 40, 46, 255);
        private static readonly Color32 RubberLight = new Color32(64, 64, 72, 255);
        private static readonly Color32 StripeRed = new Color32(168, 36, 36, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampRed = new Color32(150, 22, 28, 255);
        private static readonly Color32 LampAmber = new Color32(222, 128, 36, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "corcelao_dois_gt",
                inspiration = "Ford Corcel II GT 1.6 1980 (cupê)",
                widthM = 1.66f,
                heightM = 1.34f,
                wheelbaseM = 2.438f,
                rearOverhangM = 1.096f,
                frontOverhangM = 0.876f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.CorcelIiGtSixSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 1,096
            float front = p.FrontAxleX; // 3,534
            float length = front + 0.876f;
            float px = p.Pixel;

            // Lataria: traseira reta e alta, coluna comprida e deitada, teto reto, para-brisa inclinado e o
            // capô comprido até a frente reta; os para-choques entram no contorno.
            p.Poly(c.Base, 0.8f, 0.311f, 0.39f, 0.311f, 0.3f, 0.334f, 0.23f, 0.358f, 0.19f, 0.381f,
                0.17f, 0.405f, 0.04f, 0.409f, 0.01f, 0.433f, 0f, 0.461f, 0f, 0.498f, 0.02f, 0.517f, 0.05f, 0.522f, 0.05f, 0.855f, 0.07f, 0.864f,
                0.1f, 0.867f, 0.15f, 0.88f, 0.2f, 0.894f, 0.25f, 0.904f, 0.3f, 0.917f, 0.35f, 0.931f, 0.4f, 0.94f, 0.45f, 0.951f, 0.5f, 0.964f,
                0.55f, 0.97f, 0.6f, 0.981f, 0.65f, 1.004f, 0.7f, 1.024f, 0.75f, 1.05f, 0.8f, 1.073f, 0.85f, 1.097f, 0.9f, 1.12f, 0.95f, 1.144f,
                1f, 1.166f, 1.05f, 1.19f, 1.1f, 1.213f, 1.15f, 1.237f, 1.2f, 1.26f, 1.25f, 1.289f, 1.3f, 1.306f, 1.35f, 1.316f, 1.4f, 1.319f,
                1.5f, 1.326f, 1.6f, 1.333f, 1.7f, 1.336f, 1.9f, 1.34f, 2f, 1.34f, 2.2f, 1.336f, 2.35f, 1.333f, 2.45f, 1.326f, 2.5f, 1.323f,
                2.55f, 1.313f, 2.6f, 1.28f, 2.65f, 1.246f, 2.7f, 1.213f, 2.75f, 1.18f, 2.8f, 1.147f, 2.85f, 1.114f, 2.9f, 1.08f, 2.95f, 1.05f,
                3f, 1.017f, 3.1f, 0.987f, 3.15f, 0.958f, 3.2f, 0.947f, 3.3f, 0.947f, 3.4f, 0.94f, 3.5f, 0.934f, 3.6f, 0.924f, 3.7f, 0.917f,
                3.8f, 0.904f, 3.9f, 0.894f, 4f, 0.877f, 4.1f, 0.858f, 4.2f, 0.834f, 4.25f, 0.817f, 4.3f, 0.803f, 4.32f, 0.78f, 4.325f, 0.527f,
                4.4f, 0.527f, 4.41f, 0.508f, 4.41f, 0.442f, 4.39f, 0.423f, 4.33f, 0.414f, 4.33f, 0.339f, 4.28f, 0.339f, 4.28f, 0.405f, 4.17f, 0.311f,
                4f, 0.292f, 3.92f, 0.283f, 3.25f, 0.226f, 1.4f, 0.226f, 0.85f, 0.301f);
            p.SealBody();

            // Luz: acima do vinco do ombro mais claro e a parte de cima brilhando.
            p.Rect(c.Light, 0f, 0.705f, length, 0.874f);
            p.TopLight(c.Lighter, 0.883f);
            p.Line(c.Lighter, 0.05f, 0.707f, 4.32f, 0.707f);
            p.Line(c.Dark, 0.05f, 0.707f - px, 4.32f, 0.707f - px);

            // Bordas saltadas das caixas de roda (a parte de baixo fica preta com a saia).
            p.Ellipse(c.Lighter, rear, 0.2945f, 0.39f, 0.352f);
            p.Ellipse(c.Lighter, front, 0.2945f, 0.385f, 0.346f);

            // Parte de baixo preta de ponta a ponta com o filete vermelho do GT.
            p.Poly(Black, 0f, 0.029f, 0f, 0.496f, 0.8f, 0.491f, 1.7f, 0.474f, 2.9f, 0.47f,
                3.9f, 0.48f, 4.42f, 0.484f, 4.42f, 0.029f);
            p.Poly(StripeRed, 0f, 0.48f, 0.8f, 0.475f, 1.7f, 0.458f, 2.9f, 0.454f, 3.9f, 0.464f, 4.42f, 0.468f, 4.42f, 0.456f, 3.9f, 0.452f, 2.9f, 0.442f,
                1.7f, 0.446f, 0.8f, 0.463f, 0f, 0.467f);

            // Lanterna âmbar e vermelha na traseira.
            p.Rect(Frame, 0.05f, 0.588f, 0.105f, 0.709f);
            p.Rect(LampAmber, 0.055f, 0.649f, 0.1f, 0.705f);
            p.Rect(LampRed, 0.055f, 0.592f, 0.1f, 0.646f);

            // Vidros com a moldura preta: o traseiro grande, a coluna preta, o da porta e o quebra-vento.
            p.Poly(Frame, 0.83f, 0.902f, 0.86f, 0.878f, 2.92f, 0.878f, 2.9f, 0.902f, 2.48f, 1.3f,
                1.3f, 1.3f, 1.28f, 1.286f);
            p.Poly(Glass, 0.885f, 0.906f, 1.69f, 0.906f, 1.69f, 1.269f, 1.33f, 1.269f, 0.895f, 0.93f);
            p.Poly(GlassMid, 1.27f, 1.23f, 1.69f, 1.23f, 1.69f, 1.269f, 1.33f, 1.269f);
            p.Poly(GlassLight, 1.2f, 0.911f, 1.31f, 1.249f, 1.36f, 1.249f, 1.25f, 0.911f);
            p.Poly(Glass, 1.82f, 0.906f, 2.535f, 0.906f, 2.515f, 1.249f, 2.44f, 1.269f, 1.82f, 1.269f);
            p.Poly(GlassMid, 1.82f, 1.23f, 2.517f, 1.23f, 2.515f, 1.249f, 2.44f, 1.269f, 1.82f, 1.269f);
            p.Poly(GlassLight, 1.98f, 0.911f, 2.08f, 1.263f, 2.13f, 1.263f, 2.03f, 0.911f);
            p.Poly(Glass, 2.575f, 0.911f, 2.84f, 0.911f, 2.57f, 1.155f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassMid, 2.47f, 1.314f, 2.5f, 1.323f, 2.55f, 1.313f, 2.6f, 1.28f, 2.65f, 1.246f, 2.7f, 1.213f, 2.75f, 1.18f, 2.8f, 1.147f, 2.85f, 1.114f,
                2.9f, 1.08f, 2.95f, 1.05f, 3f, 1.017f, 3.1f, 0.987f, 3.15f, 0.958f, 3.1f, 0.935f, 2.92f, 0.902f);
            p.Line(Frame, 2.98f, 0.958f, 3.15f, 0.977f);

            // Retrovisor preto.
            p.Rect(Frame, 2.56f, 0.902f, 2.665f, 0.996f);
            p.Rect(RubberLight, 2.565f, 0.963f, 2.66f, 0.991f);

            // Recorte da porta e a maçaneta embutida.
            p.Line(c.Darker, 1.72f, 0.878f, 1.67f, 0.827f);
            p.Line(c.Darker, 1.67f, 0.827f, 1.655f, 0.686f);
            p.Line(c.Darker, 1.655f, 0.686f, 1.655f, 0.489f);
            p.Line(c.Darker, 2.94f, 0.878f, 3.04f, 0.845f);
            p.Line(c.Darker, 3.04f, 0.845f, 3.07f, 0.761f);
            p.Line(c.Darker, 3.07f, 0.761f, 3.08f, 0.489f);
            p.Rect(Frame, 1.8f, 0.789f, 1.95f, 0.817f);
            p.Rect(c.Dark, 1.81f, 0.813f, 1.94f, 0.817f);
            p.Ellipse(ChromeDark, 1.75f, 0.806f, 0.012f, 0.011f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.2945f, 0.375f, 0.34f);
            p.Ellipse(Well, front, 0.2945f, 0.37f, 0.333f);

            // Farol retangular com o friso em cima.
            p.Poly(ChromeDark, 4.215f, 0.531f, 4.215f, 0.705f, 4.325f, 0.714f, 4.325f, 0.531f);
            p.Rect(LampLens, 4.225f, 0.541f, 4.318f, 0.7f);
            p.Rect(Chrome, 4.22f, 0.714f, 4.32f, 0.728f);

            // Para-choques pretos envolventes.
            p.Poly(Rubber, 0.26f, 0.405f, 0.04f, 0.409f, 0.01f, 0.433f, 0f, 0.461f, 0f, 0.498f, 0.02f, 0.517f,
                0.2f, 0.517f, 0.26f, 0.498f);
            p.Rect(RubberLight, 0.02f, 0.503f, 0.2f, 0.512f);
            p.Poly(Rubber, 4.07f, 0.498f, 4.09f, 0.527f, 4.4f, 0.527f, 4.41f, 0.508f, 4.41f, 0.442f, 4.39f, 0.423f,
                4.09f, 0.414f);
            p.Rect(RubberLight, 4.1f, 0.512f, 4.39f, 0.522f);
            p.Rect(Rubber, 4.28f, 0.339f, 4.33f, 0.414f);

            p.ClipToBody();
        }
    }
}
