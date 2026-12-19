using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Pumão GTB: o Puma GTB de 1978, primeira série, o cupê grande de fibra com o seis-em-linha do Opala.
    /// A forma foi traçada numa vista de lado sem perspectiva: traseira curta com o rabo levantado, o teto
    /// descendo em fastback comprido, para-brisa inclinado e o capô muito comprido caindo até a frente.
    /// Detalhes: a grade de aletas na coluna traseira, os vidros com a moldura cromada, a coluna preta, o
    /// quebra-vento, o retrovisor cromado em bala, a maçaneta cromada, o vinco do ombro, a soleira preta, a
    /// lanterna na quina, a grade preta na frente, os para-choques cromados com a borracha preta, a saia
    /// preta embaixo, o escapamento à mostra e as rodas de liga de cinco raios finos com o miolo de cinco
    /// porcas. Medidas: 2,42 m de entre-eixos e 1,26 m de altura; o comprimento ficou o do traçado, 4,24 m.
    /// </summary>
    internal static class PumaoGtbArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 238, 242, 255);
        private static readonly Color32 ChromeDark = new Color32(104, 108, 116, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 Rubber = new Color32(34, 34, 38, 255);
        private static readonly Color32 LampRed = new Color32(150, 22, 28, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "pumao_gtb",
                inspiration = "Puma GTB 4.1 1978 (primeira série)",
                widthM = 1.74f,
                heightM = 1.26f,
                wheelbaseM = 2.42f,
                rearOverhangM = 0.978f,
                frontOverhangM = 0.845f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.PumaGtbFiveSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,978
            float front = p.FrontAxleX; // 3,398
            float length = front + 0.845f;
            float px = p.Pixel;

            // Lataria: rabo levantado, fastback comprido, para-brisa inclinado e o capô muito comprido até a
            // frente; os para-choques, a saia da frente e o escapamento entram no contorno.
            p.Poly(c.Base, 0.62f, 0.271f, 0.2f, 0.276f, 0.2f, 0.316f, 0.07f, 0.316f, 0.06f, 0.33f,
                0.07f, 0.345f, 0.12f, 0.345f, 0.09f, 0.375f, 0.07f, 0.415f, 0.06f, 0.445f, 0.01f, 0.447f, 0f, 0.474f, 0.005f, 0.509f, 0.03f, 0.514f,
                0.055f, 0.519f, 0.055f, 0.812f, 0.06f, 0.836f, 0.1f, 0.854f, 0.15f, 0.864f, 0.2f, 0.872f, 0.25f, 0.872f, 0.3f, 0.882f, 0.35f, 0.904f,
                0.4f, 0.921f, 0.45f, 0.943f, 0.5f, 0.96f, 0.55f, 0.977f, 0.6f, 0.999f, 0.65f, 1.016f, 0.7f, 1.034f, 0.75f, 1.048f, 0.8f, 1.066f,
                0.85f, 1.083f, 0.9f, 1.097f, 0.95f, 1.115f, 1f, 1.129f, 1.05f, 1.143f, 1.1f, 1.158f, 1.15f, 1.175f, 1.2f, 1.193f, 1.25f, 1.203f,
                1.3f, 1.214f, 1.35f, 1.221f, 1.4f, 1.228f, 1.45f, 1.235f, 1.5f, 1.242f, 1.6f, 1.249f, 1.7f, 1.256f, 1.85f, 1.26f, 1.95f, 1.256f,
                2.05f, 1.253f, 2.1f, 1.249f, 2.15f, 1.246f, 2.2f, 1.238f, 2.25f, 1.228f, 2.3f, 1.214f, 2.35f, 1.179f, 2.4f, 1.154f, 2.45f, 1.122f,
                2.5f, 1.094f, 2.55f, 1.066f, 2.6f, 1.034f, 2.65f, 1.002f, 2.7f, 0.97f, 2.75f, 0.941f, 2.8f, 0.921f, 2.85f, 0.914f, 2.9f, 0.911f,
                3f, 0.907f, 3.05f, 0.904f, 3.1f, 0.9f, 3.15f, 0.896f, 3.2f, 0.893f, 3.25f, 0.889f, 3.3f, 0.886f, 3.35f, 0.879f, 3.4f, 0.875f,
                3.45f, 0.868f, 3.5f, 0.864f, 3.55f, 0.857f, 3.6f, 0.85f, 3.65f, 0.84f, 3.7f, 0.832f, 3.75f, 0.823f, 3.8f, 0.809f, 3.85f, 0.798f,
                3.9f, 0.784f, 3.95f, 0.769f, 4f, 0.755f, 4.05f, 0.737f, 4.1f, 0.716f, 4.15f, 0.696f, 4.2f, 0.683f, 4.2f, 0.653f, 4.17f, 0.613f,
                4.155f, 0.564f, 4.15f, 0.501f, 4.22f, 0.498f, 4.245f, 0.474f, 4.24f, 0.44f, 4.21f, 0.43f, 4.125f, 0.43f, 4.125f, 0.316f, 4f, 0.296f,
                3.85f, 0.286f, 3.73f, 0.266f, 3.05f, 0.216f, 1.3f, 0.214f, 1.25f, 0.236f);
            p.SealBody();

            // Luz: o ombro claro, a parte de cima brilhando e a de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.712f, length, 0.851f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.464f);
            p.TopLight(c.Lighter, 0.861f);

            // Vinco do ombro saindo do rabo e o vinco do capô.
            p.Line(c.Lighter, 0.12f, 0.846f, 0.6f, 0.881f);
            p.Line(c.Lighter, 0.6f, 0.881f, 1.12f, 0.916f);
            p.Line(c.Lighter, 2.9f, 0.886f, 3.6f, 0.841f);
            p.Line(c.Lighter, 3.6f, 0.841f, 4f, 0.742f);

            // Escapamento cromado e a saia preta atrás.
            p.Rect(ChromeDark, 0.07f, 0.316f, 0.27f, 0.345f);
            p.Rect(Chrome, 0.07f, 0.33f, 0.27f, 0.345f);
            p.Rect(Black, 0.2f, 0.271f, 0.62f, 0.316f);

            // Lanterna na quina traseira.
            p.Rect(LampRed, 0.055f, 0.544f, 0.075f, 0.633f);

            // Grade de aletas na coluna traseira.
            p.Poly(Black, 0.84f, 0.995f, 0.87f, 0.95f, 1.165f, 0.941f, 1.14f, 1.109f, 1.12f, 1.106f,
                0.86f, 1.01f);
            p.Line(ChromeDark, 0.895f, 0.96f, 0.905f, 1.011f);
            p.Line(ChromeDark, 0.939f, 0.96f, 0.949f, 1.027f);
            p.Line(ChromeDark, 0.983f, 0.96f, 0.993f, 1.043f);
            p.Line(ChromeDark, 1.027f, 0.96f, 1.037f, 1.06f);
            p.Line(ChromeDark, 1.071f, 0.96f, 1.081f, 1.075f);
            p.Line(ChromeDark, 1.115f, 0.96f, 1.125f, 1.091f);

            // Vidros com a moldura cromada: o de trás, a coluna preta, o da porta e o quebra-vento.
            p.Poly(Chrome, 1.13f, 1.109f, 1.3f, 1.137f, 1.6f, 1.164f, 2f, 1.167f, 2.21f, 1.159f,
                2.585f, 0.873f, 1.15f, 0.916f);
            p.Poly(Glass, 1.17f, 0.936f, 1.515f, 0.916f, 1.515f, 1.131f, 1.3f, 1.114f, 1.17f, 1.094f);
            p.Poly(GlassLight, 1.27f, 0.926f, 1.34f, 1.114f, 1.38f, 1.117f, 1.31f, 0.923f);
            p.Rect(Black, 1.525f, 0.891f, 1.58f, 1.151f);
            p.Poly(Glass, 1.595f, 0.896f, 2.165f, 0.888f, 2.15f, 1.141f, 1.595f, 1.151f);
            p.Poly(GlassMid, 1.595f, 1.104f, 2.155f, 1.104f, 2.15f, 1.141f, 1.595f, 1.151f);
            p.Poly(GlassLight, 1.72f, 0.896f, 1.8f, 1.149f, 1.85f, 1.149f, 1.77f, 0.896f);
            p.Line(Chrome, 2.18f, 1.129f, 2.23f, 0.886f);
            p.Poly(Glass, 2.24f, 0.891f, 2.525f, 0.888f, 2.21f, 1.127f, 2.195f, 1.127f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassMid, 2.22f, 1.169f, 2.25f, 1.228f, 2.3f, 1.214f, 2.35f, 1.179f, 2.4f, 1.154f, 2.45f, 1.122f, 2.5f, 1.094f, 2.55f, 1.066f, 2.6f, 1.034f,
                2.65f, 1.002f, 2.7f, 0.97f, 2.75f, 0.941f, 2.82f, 0.916f, 2.7f, 0.891f, 2.57f, 0.883f);
            p.Line(Black, 2.73f, 0.911f, 2.84f, 0.95f);

            // Retrovisor cromado em bala.
            p.Rect(ChromeDark, 2.33f, 0.826f, 2.44f, 0.851f);
            p.Line(Chrome, 2.3f, 0.881f, 2.36f, 0.851f);
            p.Ellipse(ChromeDark, 2.275f, 0.906f, 0.045f, 0.04f);
            p.Ellipse(Chrome, 2.275f, 0.909f, 0.038f, 0.033f);
            p.Ellipse(ChromeLight, 2.265f, 0.921f, 0.022f, 0.012f);

            // Recorte da porta.
            p.Line(c.Darker, 1.565f, 0.871f, 2.7f, 0.871f);
            p.Line(c.Darker, 2.7f, 0.871f, 2.735f, 0.841f);
            p.Line(c.Darker, 2.735f, 0.841f, 2.735f, 0.345f);
            p.Line(c.Darker, 2.735f, 0.345f, 2.69f, 0.316f);
            p.Line(c.Darker, 2.69f, 0.316f, 1.7f, 0.321f);
            p.Line(c.Darker, 1.7f, 0.321f, 1.65f, 0.345f);
            p.Line(c.Darker, 1.65f, 0.345f, 1.62f, 0.415f);
            p.Line(c.Darker, 1.62f, 0.415f, 1.58f, 0.564f);
            p.Line(c.Darker, 1.58f, 0.564f, 1.56f, 0.762f);
            p.Line(c.Darker, 1.56f, 0.762f, 1.565f, 0.871f);

            // Maçaneta cromada.
            p.Rect(c.Dark, 1.66f, 0.707f, 1.76f, 0.727f);
            p.Rect(Chrome, 1.6f, 0.727f, 1.8f, 0.752f);
            p.Rect(ChromeLight, 1.61f, 0.744f, 1.79f, 0.75f);

            // Soleira preta.
            p.Rect(Black, 1.3f, 0.214f, 3f, 0.271f);

            // Caixas de roda com a borda do para-lama.
            p.Ellipse(c.Light, rear, 0.3285f, 0.402f, 0.398f);
            p.Ellipse(Well, rear, 0.3285f, 0.39f, 0.386f);
            p.Ellipse(c.Light, front, 0.3285f, 0.392f, 0.384f);
            p.Ellipse(Well, front, 0.3285f, 0.38f, 0.372f);

            // Grade preta na frente.
            p.Rect(Black, 4.135f, 0.534f, 4.2f, 0.678f);
            p.Line(ChromeDark, 4.155f, 0.544f, 4.155f, 0.668f);
            p.Line(ChromeDark, 4.175f, 0.544f, 4.175f, 0.668f);

            // Saia preta embaixo do bico.
            p.Rect(Black, 4.05f, 0.316f, 4.125f, 0.43f);

            // Para-choques cromados com a borracha preta.
            p.Poly(Chrome, 0f, 0.474f, 0.005f, 0.509f, 0.32f, 0.514f, 0.335f, 0.484f, 0.32f, 0.447f,
                0.01f, 0.447f);
            p.Rect(Rubber, 0.02f, 0.459f, 0.31f, 0.492f);
            p.Rect(ChromeLight, 0.02f, 0.499f, 0.31f, 0.509f);
            p.Poly(Chrome, 3.88f, 0.474f, 3.895f, 0.499f, 4.22f, 0.498f, 4.245f, 0.474f, 4.24f, 0.44f,
                3.895f, 0.44f);
            p.Rect(Rubber, 3.905f, 0.454f, 4.17f, 0.484f);
            p.Rect(ChromeLight, 3.905f, 0.489f, 4.22f, 0.496f);

            p.ClipToBody();
        }
    }
}
