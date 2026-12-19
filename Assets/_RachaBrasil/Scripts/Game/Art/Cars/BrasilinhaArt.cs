using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Brasilinha 1600: a perua-hatch de 2 portas de 1978. A forma foi traçada numa vista de lado sem
    /// perspectiva: teto reto e comprido, traseira caindo inclinada até as lanternas, vidro lateral
    /// traseiro grande, porta comprida com quebra-vento, para-brisa deitado e frente curta. As duas
    /// fendas na coluna, as aletas de ventilação do motor embaixo do vidro traseiro, a tampa do tanque
    /// no para-lama da frente, os para-choques de lâmina com garra de borracha e as rodas de aço com
    /// calotinha seguem as fotos de Brasílias nacionais.
    /// Medidas da ficha: 2,40 m de entre-eixos e 1,43 m de altura; o comprimento ficou o do traçado,
    /// 3,94 m.
    /// </summary>
    internal static class BrasilinhaArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 206, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 240, 244, 255);
        private static readonly Color32 ChromeDark = new Color32(108, 112, 122, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 BlackLight = new Color32(56, 56, 62, 255);
        private static readonly Color32 LampRed = new Color32(166, 20, 24, 255);
        private static readonly Color32 LampAmber = new Color32(232, 128, 36, 255);
        private static readonly Color32 LampClear = new Color32(214, 222, 228, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "brasilinha_1600",
                inspiration = "Volkswagen Brasília 1600 1978 (2 portas)",
                widthM = 1.60f,
                heightM = 1.43f,
                wheelbaseM = 2.40f,
                rearOverhangM = 0.794f,
                frontOverhangM = 0.747f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.VwDome
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,794
            float front = p.FrontAxleX; // 3,194
            float length = front + 0.747f;
            float px = p.Pixel;

            // Lataria: traseira reta embaixo e inclinada até o teto, teto reto, para-brisa deitado e a
            // frente curta descendo até o farol.
            p.Poly(c.Base,
                0.2f, 0.34f, 0.167f, 0.378f, 0.13f, 0.433f, 0.12f, 0.515f, 0.12f, 0.722f, 0.144f, 0.742f,
                0.157f, 0.784f, 0.194f, 0.825f, 0.224f, 0.866f, 0.258f, 0.907f, 0.288f, 0.949f, 0.331f, 0.99f,
                0.368f, 1.031f, 0.405f, 1.072f, 0.441f, 1.113f, 0.478f, 1.155f, 0.515f, 1.196f, 0.552f, 1.237f,
                0.592f, 1.278f, 0.622f, 1.32f, 0.66f, 1.351f, 0.702f, 1.378f, 0.752f, 1.392f, 0.852f, 1.406f,
                1.003f, 1.417f, 1.254f, 1.427f, 1.605f, 1.43f, 1.905f, 1.424f, 2.106f, 1.417f,
                2.206f, 1.406f, 2.256f, 1.399f, 2.307f, 1.389f, 2.357f, 1.365f, 2.407f, 1.317f,
                2.457f, 1.278f, 2.507f, 1.237f, 2.557f, 1.199f, 2.607f, 1.158f, 2.658f, 1.117f, 2.708f, 1.075f,
                2.758f, 1.03f, 2.808f, 0.986f, 2.85f, 0.954f, 3f, 0.936f, 3.159f, 0.924f, 3.333f, 0.902f,
                3.46f, 0.889f, 3.583f, 0.859f, 3.66f, 0.852f, 3.71f, 0.837f, 3.767f, 0.807f, 3.842f, 0.765f,
                3.853f, 0.739f, 3.835f, 0.722f, 3.8f, 0.619f, 3.783f, 0.533f, 3.79f, 0.464f, 3.783f, 0.378f,
                3.7f, 0.309f, 3.55f, 0.278f, 2.85f, 0.24f, 1.2f, 0.24f, 0.483f, 0.309f, 0.3f, 0.33f);
            p.SealBody();

            // Luz: o ombro pega o céu, a parte de baixo entra para dentro e escurece.
            p.Rect(c.Light, 0f, 0.825f, length, 0.933f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.515f);
            p.Rect(c.Dark, 0f, 0f, length, 0.34f);
            p.Rect(c.Light, 0.75f, 1.351f, 2.30f, 1.443f); // teto
            p.TopLight(c.Lighter, 0.763f);

            // Vincos: o de cima logo abaixo da maçaneta e o de baixo na altura das caixas de roda.
            p.Rect(c.Lighter, 0.15f, 0.814f - px, 3.80f, 0.814f);
            p.Rect(c.Dark, 0.30f, 0.515f, 3.60f, 0.515f + px);

            // Vidro traseiro inclinado aparece de lado como uma fatia junto ao contorno.
            p.Poly(GlassMid, 0.27f, 0.933f, 0.64f, 1.34f, 0.675f, 1.34f, 0.305f, 0.933f);

            // Vidro lateral traseiro grande, vidro da porta com quebra-vento e o para-brisa.
            p.Poly(Chrome, 0.555f, 0.933f, 0.555f, 0.959f, 0.775f, 1.33f, 1.565f, 1.33f, 1.565f, 0.933f);
            p.Poly(Glass, 0.585f, 0.949f, 0.585f, 0.964f, 0.79f, 1.311f, 1.55f, 1.311f, 1.55f, 0.949f);
            p.Poly(Black, 1.6f, 0.928f, 1.6f, 1.335f, 2.34f, 1.335f, 2.65f, 0.928f);
            p.Poly(Glass, 1.615f, 0.943f, 1.615f, 1.32f, 2.33f, 1.32f, 2.62f, 0.943f);
            // Reflexos.
            p.Poly(GlassMid, 0.71f, 1.186f, 0.79f, 1.311f, 1.55f, 1.311f, 1.55f, 1.186f);
            p.Poly(GlassMid, 1.615f, 1.186f, 1.615f, 1.32f, 2.33f, 1.32f, 2.43f, 1.186f);
            p.Poly(GlassLight, 1.05f, 0.949f, 1.2f, 1.311f, 1.26f, 1.311f, 1.11f, 0.949f);
            p.Poly(GlassLight, 1.86f, 0.943f, 2.01f, 1.32f, 2.07f, 1.32f, 1.92f, 0.943f);
            p.Rect(Chrome, 2.30f, 0.943f, 2.333f, 1.32f); // haste do quebra-vento
            p.Poly(GlassMid, 2.84f, 0.959f, 2.36f, 1.356f, 2.33f, 1.356f, 2.8f, 0.959f);

            // Friso na base dos vidros e calha do teto.
            p.Rect(Chrome, 0.555f, 0.933f - px, 2.65f, 0.933f);
            p.Rect(c.Dark, 0.72f, 1.34f, 2.33f, 1.34f + px);

            // As duas fendas de ventilação na coluna traseira.
            p.Poly(Black, 0.6f, 1.177f, 0.683f, 1.271f, 0.708f, 1.271f, 0.625f, 1.177f);
            p.Poly(Black, 0.492f, 1.039f, 0.575f, 1.134f, 0.6f, 1.134f, 0.517f, 1.039f);

            // Aletas de ventilação do motor embaixo do vidro traseiro.
            for (int i = 0; i < 13; i++)
            {
                float x = 0.33f + i * 0.05f;
                p.Poly(Black, x, 0.778f, x + 0.06f, 0.882f, x + 0.082f, 0.882f, x + 0.022f, 0.778f);
            }

            // Porta comprida, maçaneta de puxar e retrovisor cromado na quina.
            p.Rect(c.Darker, 1.60f, 0.318f, 1.60f + px, 0.928f);
            p.Line(c.Darker, 2.65f, 0.91f, 2.692f, 0.688f);
            p.Line(c.Darker, 2.692f, 0.688f, 2.667f, 0.318f);
            p.Rect(c.Darker, 1.60f, 0.318f, 2.667f, 0.318f + px);
            p.Rect(c.Dark, 1.64f, 0.799f, 1.79f, 0.825f);
            p.Rect(Chrome, 1.617f, 0.825f, 1.817f, 0.845f);
            p.Rect(Chrome, 2.59f, 0.933f, 2.61f, 0.959f);
            p.Poly(Chrome, 2.55f, 0.959f, 2.66f, 0.959f, 2.655f, 1.026f, 2.555f, 1.026f);
            p.Rect(ChromeLight, 2.555f, 1.026f - px, 2.655f, 1.026f);

            // Tampa do tanque no para-lama dianteiro.
            p.Rect(c.Darker, 2.933f, 0.76f, 3.097f, 0.873f);
            p.Rect(c.Base, 2.933f + px, 0.76f + px, 3.097f - px, 0.873f - px);

            // Friso cromado na soleira, entre as rodas.
            p.Rect(Chrome, 1.20f, 0.287f, 2.80f, 0.305f);

            // Caixas de roda redondas, sem friso.
            p.Ellipse(Well, rear, 0.31f, 0.33f, 0.345f);
            p.Ellipse(Well, front, 0.31f, 0.345f, 0.36f);

            // Lanterna traseira que dobra o canto e farol recuado no bico.
            p.Rect(Chrome, 0.117f, 0.554f, 0.292f, 0.704f);
            p.Rect(LampRed, 0.125f, 0.565f, 0.20f, 0.693f);
            p.Rect(LampAmber, 0.20f, 0.565f, 0.284f, 0.693f);
            p.Rect(c.Darker, 0.125f, 0.629f, 0.284f, 0.629f + px);
            p.Rect(Chrome, 3.783f, 0.533f, 3.825f, 0.704f);
            p.Rect(LampClear, 3.80f, 0.557f, 3.825f, 0.68f);

            p.ClipToBody();

            // Para-choques cromados de lâmina com friso de borracha e garra de borracha nas pontas.
            p.Poly(Chrome, 0.042f, 0.402f, 0.042f, 0.515f, 0.3f, 0.515f, 0.333f, 0.5f, 0.333f, 0.412f,
                0.3f, 0.402f);
            p.Rect(ChromeLight, 0.042f, 0.515f - px, 0.30f, 0.515f);
            p.Rect(Black, 0.042f, 0.438f, 0.333f, 0.469f);
            p.Rect(Black, 0.008f, 0.369f, 0.092f, 0.567f);
            p.Rect(BlackLight, 0.008f, 0.567f - px, 0.092f, 0.567f);

            p.Poly(Chrome, 3.608f, 0.402f, 3.608f, 0.507f, 3.9f, 0.507f, 3.9f, 0.395f);
            p.Rect(ChromeLight, 3.608f, 0.507f - px, 3.90f, 0.507f);
            p.Rect(Black, 3.608f, 0.438f, 3.833f, 0.469f);
            p.Rect(LampAmber, 3.833f, 0.433f, 3.883f, 0.464f);
            p.Rect(Black, 3.858f, 0.361f, length, 0.559f);
            p.Rect(BlackLight, 3.858f, 0.559f - px, length, 0.559f);

            // Escapamento saindo embaixo da traseira.
            p.Rect(ChromeDark, 0.092f, 0.299f, 0.233f, 0.335f);
            p.Rect(Black, 0.092f, 0.299f, 0.092f + px, 0.335f);
        }
    }
}
