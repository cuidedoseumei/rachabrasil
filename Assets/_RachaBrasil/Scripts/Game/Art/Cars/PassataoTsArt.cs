using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Passatão TS: o Volkswagen Passat TS de 2 portas de 1976, o fastback feito no Brasil. A forma foi
    /// traçada numa vista de lado sem perspectiva: traseira curta e alta, coluna traseira comprida e
    /// deitada até o teto reto, para-brisa inclinado e o capô baixo até o bico reto. Detalhes: a emenda
    /// da tampa traseira ao longo da coluna, o vidro lateral traseiro grande de quina viva, a porta
    /// comprida com o quebra-vento e moldura cromada, a maçaneta e o retrovisor cromados, a tampa do
    /// tanque de cantos redondos, o vinco baixo de ponta a ponta, o filete cromado em cima da soleira
    /// preta, a lanterna na quina, o friso do farol no bico, os para-choques cromados com a borracha
    /// preta e as pontas, o pisca âmbar no para-choque da frente e as rodas de aço com doze furos e o
    /// miolo à mostra com quatro porcas, da vista de lado. Medidas: 2,47 m de entre-eixos e 1,37 m de
    /// altura; o comprimento ficou o do traçado, 4,17 m.
    /// </summary>
    internal static class PassataoTsArt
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
        private static readonly Color32 LampAmber = new Color32(236, 132, 30, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "passatao_ts",
                inspiration = "Volkswagen Passat TS 1.6 1976 (2 portas)",
                widthM = 1.60f,
                heightM = 1.37f,
                wheelbaseM = 2.47f,
                rearOverhangM = 0.924f,
                frontOverhangM = 0.772f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.PassatSteelHub
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,924
            float front = p.FrontAxleX; // 3,394
            float length = front + 0.772f;
            float px = p.Pixel;

            // Lataria: traseira curta e alta, coluna comprida e deitada até o teto reto, para-brisa inclinado
            // e o capô baixo até o bico reto; os para-choques entram no contorno.
            p.Poly(c.Base,
                0.6f, 0.32f, 0.25f, 0.32f, 0.15f, 0.358f, 0.12f, 0.396f, 0.031f, 0.42f, 0.01f, 0.453f,
                0.003f, 0.482f, 0f, 0.511f, 0.003f, 0.539f, 0.008f, 0.57f, 0.097f, 0.596f, 0.087f, 0.625f,
                0.076f, 0.653f, 0.069f, 0.682f, 0.062f, 0.71f, 0.066f, 0.739f, 0.066f, 0.767f, 0.069f, 0.796f,
                0.08f, 0.824f, 0.087f, 0.853f, 0.097f, 0.881f, 0.12f, 0.897f, 0.18f, 0.926f, 0.24f, 0.952f,
                0.3f, 0.982f, 0.36f, 1.008f, 0.42f, 1.035f, 0.48f, 1.061f, 0.54f, 1.08f, 0.6f, 1.104f,
                0.66f, 1.123f, 0.72f, 1.147f, 0.78f, 1.172f, 0.84f, 1.199f, 0.9f, 1.226f, 0.96f, 1.252f,
                1.02f, 1.285f, 1.08f, 1.311f, 1.14f, 1.337f, 1.2f, 1.347f, 1.32f, 1.36f, 1.44f, 1.366f,
                1.56f, 1.37f, 1.98f, 1.37f, 2.1f, 1.366f, 2.22f, 1.36f, 2.34f, 1.347f, 2.4f, 1.337f,
                2.46f, 1.311f, 2.52f, 1.258f, 2.58f, 1.215f, 2.64f, 1.172f, 2.7f, 1.13f, 2.76f, 1.084f,
                2.82f, 1.037f, 2.88f, 1.005f, 2.94f, 0.967f, 3f, 0.933f, 3.06f, 0.922f, 3.18f, 0.921f,
                3.3f, 0.916f, 3.42f, 0.906f, 3.54f, 0.897f, 3.66f, 0.883f, 3.78f, 0.866f, 3.9f, 0.843f,
                3.96f, 0.827f, 4.02f, 0.811f, 4.08f, 0.784f, 4.1f, 0.767f, 4.104f, 0.739f, 4.097f, 0.71f,
                4.093f, 0.682f, 4.087f, 0.653f, 4.083f, 0.625f, 4.076f, 0.596f, 4.073f, 0.568f, 4.133f, 0.563f,
                4.166f, 0.549f, 4.166f, 0.444f, 4.133f, 0.404f, 4.033f, 0.425f, 4.033f, 0.333f, 3.983f, 0.333f,
                3.983f, 0.396f, 3.95f, 0.358f, 3.85f, 0.333f, 3.7f, 0.32f, 3f, 0.238f, 1.3f, 0.238f,
                1.25f, 0.301f);
            p.SealBody();

            // Luz: faixa clara no meio da lateral e a parte de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.606f, length, 0.853f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.472f);
            p.TopLight(c.Lighter, 0.872f);

            // Emenda da tampa traseira descendo pela coluna até a quina.
            p.Line(c.Dark, 1.1f, 1.284f, 0.488f, 1.032f);
            p.Line(c.Dark, 0.488f, 1.032f, 0.142f, 0.879f);
            p.Line(c.Dark, 0.142f, 0.879f, 0.107f, 0.764f);

            // Vinco baixo de ponta a ponta.
            p.Line(c.Lighter, 0.13f, 0.503f, 0.95f, 0.465f);
            p.Line(c.Lighter, 0.95f, 0.465f, 3f, 0.453f);
            p.Line(c.Lighter, 3f, 0.453f, 4.07f, 0.498f);
            p.Line(c.Dark, 0.13f, 0.49f, 0.95f, 0.452f);
            p.Line(c.Dark, 0.95f, 0.452f, 3f, 0.44f);
            p.Line(c.Dark, 3f, 0.44f, 4.07f, 0.485f);

            // Vidro lateral traseiro grande de quina viva, com a moldura cromada.
            p.Poly(Chrome, 0.8f, 0.943f, 0.84f, 0.91f, 1.742f, 0.91f, 1.742f, 1.276f, 1.31f, 1.276f);
            p.Poly(Glass, 0.835f, 0.943f, 0.86f, 0.924f, 1.725f, 0.924f, 1.725f, 1.257f, 1.31f, 1.257f);
            p.Poly(GlassMid, 1.22f, 1.209f, 1.31f, 1.257f, 1.725f, 1.257f, 1.725f, 1.209f);
            p.Poly(GlassLight, 1.3f, 0.924f, 1.4f, 1.252f, 1.45f, 1.252f, 1.35f, 0.924f);

            // Janela da porta com a moldura cromada e o quebra-vento até a coluna da frente.
            p.Poly(Chrome, 1.79f, 0.905f, 1.79f, 1.276f, 2.42f, 1.276f, 2.64f, 0.905f);
            p.Poly(Glass, 1.808f, 0.918f, 1.808f, 1.26f, 2.425f, 1.26f, 2.615f, 0.918f);
            p.Poly(GlassMid, 1.808f, 1.214f, 1.808f, 1.26f, 2.425f, 1.26f, 2.45f, 1.214f);
            p.Poly(GlassLight, 1.98f, 0.919f, 2.08f, 1.257f, 2.13f, 1.257f, 2.03f, 0.919f);
            p.Line(Chrome, 2.39f, 1.243f, 2.4f, 0.918f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassMid, 2.5f, 1.286f, 2.52f, 1.258f, 2.7f, 1.13f, 2.88f, 1.005f, 2.94f, 0.957f,
                2.9f, 0.953f, 2.84f, 1f, 2.66f, 1.129f, 2.48f, 1.262f);
            p.Line(Chrome, 2.47f, 1.262f, 2.9f, 0.948f);
            p.Line(Black, 2.85f, 1.005f, 2.98f, 1.07f);

            // Retrovisor cromado quadrado na ponta da janela.
            p.Line(Chrome, 2.69f, 0.919f, 2.705f, 0.862f);
            p.Rect(ChromeDark, 2.633f, 0.915f, 2.705f, 1.001f);
            p.Rect(Chrome, 2.64f, 0.921f, 2.698f, 0.995f);

            // Recortes da porta comprida.
            p.Line(c.Darker, 1.765f, 0.905f, 1.765f, 0.368f);
            p.Line(c.Darker, 1.765f, 0.368f, 1.8f, 0.333f);
            p.Rect(c.Darker, 1.8f, 0.333f, 2.86f, 0.333f + px);
            p.Line(c.Darker, 2.86f, 0.333f, 2.883f, 0.358f);
            p.Line(c.Darker, 2.883f, 0.358f, 2.88f, 0.872f);
            p.Line(c.Darker, 2.88f, 0.872f, 2.825f, 0.975f);

            // Maçaneta cromada.
            p.Rect(c.Light, 1.82f, 0.782f, 1.97f, 0.803f);
            p.Rect(Chrome, 1.783f, 0.803f, 2.008f, 0.826f);
            p.Rect(Black, 1.8f, 0.808f, 1.99f, 0.815f);

            // Tampa do tanque de cantos redondos.
            p.Rect(c.Darker, 0.458f, 0.587f, 0.617f, 0.705f);
            p.Rect(c.Base, 0.458f + px, 0.587f + px, 0.617f - px, 0.705f - px);

            // Soleira preta com o filete cromado em cima.
            p.Rect(Black, 1.3f, 0.238f, 3f, 0.311f);
            p.Rect(Chrome, 1.3f, 0.311f, 3f, 0.311f + px);

            // Caixas de roda com a borda do para-lama.
            p.Ellipse(c.Light, rear, 0.2875f, 0.39f, 0.36f);
            p.Ellipse(c.Dark, rear, 0.2875f, 0.375f, 0.345f);
            p.Ellipse(Well, rear, 0.2875f, 0.355f, 0.325f);
            p.Ellipse(c.Light, front, 0.2875f, 0.385f, 0.375f);
            p.Ellipse(c.Dark, front, 0.2875f, 0.37f, 0.36f);
            p.Ellipse(Well, front, 0.2875f, 0.35f, 0.34f);

            // Lanterna na quina traseira.
            p.Poly(LampAmber, 0.064f, 0.713f, 0.1f, 0.713f, 0.11f, 0.658f, 0.072f, 0.658f);
            p.Poly(LampRed, 0.072f, 0.658f, 0.11f, 0.658f, 0.125f, 0.587f, 0.085f, 0.587f);

            // Friso do farol no bico.
            p.Rect(Chrome, 4.07f, 0.618f, 4.1f, 0.832f);

            // Para-choques cromados com a borracha preta e as pontas; pisca âmbar no da frente.
            p.Poly(Chrome, 0.008f, 0.444f, 0.008f, 0.563f, 0.07f, 0.563f, 0.07f, 0.523f, 0.3f, 0.523f,
                0.3f, 0.444f);
            p.Rect(Rubber, 0.07f, 0.463f, 0.29f, 0.491f);
            p.Rect(ChromeLight, 0.07f, 0.506f, 0.29f, 0.518f);
            p.Rect(ChromeDark, 0.008f, 0.42f, 0.06f, 0.57f);
            p.Poly(Chrome, 3.883f, 0.436f, 3.883f, 0.523f, 4.12f, 0.523f, 4.12f, 0.563f, 4.166f, 0.549f,
                4.166f, 0.444f, 4.133f, 0.404f, 4.12f, 0.436f);
            p.Rect(Rubber, 3.895f, 0.452f, 4.08f, 0.475f);
            p.Rect(ChromeLight, 3.895f, 0.496f, 4.11f, 0.509f);
            p.Rect(LampAmber, 4.083f, 0.452f, 4.12f, 0.475f);
            p.Rect(ChromeDark, 4.135f, 0.411f, 4.166f, 0.553f);
            p.Rect(Black, 3.983f, 0.333f, 4.033f, 0.428f);

            p.ClipToBody();
        }
    }
}
