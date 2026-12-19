using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Opalão 4100: o cupê de duas portas sem coluna central de 1975, seis-em-linha na frente.
    /// A forma foi traçada numa vista de lado sem perspectiva e conferida nas fotos de um cupê
    /// brasileiro: traseira reta com o para-choque dobrando no canto, a caída "fastback" comprida
    /// do teto até a tampa do porta-malas com o friso do vidro de trás, o vidro lateral traseiro em
    /// gota, a porta sem coluna com quebra-vento, o para-brisa deitado, o capô longo e reto até a
    /// lanterna dianteira no canto do para-lama, o letreiro "Opala" no para-lama traseiro, os frisos
    /// cromados das caixas de roda e da soleira e o retrovisor redondo na porta.
    /// Medidas da ficha de fábrica: 2,67 m de entre-eixos e 1,37 m de altura; o comprimento ficou o
    /// do traçado, 4,52 m.
    /// </summary>
    internal static class OpalaoArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 240, 244, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 LampRed = new Color32(160, 20, 24, 255);
        private static readonly Color32 LampAmber = new Color32(240, 150, 40, 255);
        private static readonly Color32 HeadLamp = new Color32(250, 240, 190, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "opalao_4100",
                inspiration = "Chevrolet Opala Cupê 4100 1975",
                widthM = 1.76f,
                heightM = 1.37f,
                wheelbaseM = 2.67f,
                rearOverhangM = 1.124f,
                frontOverhangM = 0.722f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.FullDomeCap,
                drawPaintedWheel = CarWheelArt.FullDomeCap
            };
        }

        // =====================================================================
        //  PERFIL
        // =====================================================================

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 1,124
            float front = p.FrontAxleX; // 3,794
            float length = front + 0.722f;
            float px = p.Pixel;

            // Lataria: traseira reta, a caída comprida do teto até a tampa do porta-malas, teto reto,
            // para-brisa deitado e o capô longo e reto até a frente quase vertical.
            p.Poly(c.Base,
                0.1f, 0.399f, 0.065f, 0.428f, 0.05f, 0.475f, 0.048f, 0.628f, 0.05f, 0.78f, 0.06f, 0.823f,
                0.08f, 0.844f, 0.105f, 0.851f, 0.158f, 0.873f, 0.21f, 0.89f, 0.263f, 0.902f, 0.315f, 0.912f,
                0.368f, 0.922f, 0.421f, 0.934f, 0.473f, 0.944f, 0.526f, 0.962f, 0.579f, 0.977f, 0.631f, 0.994f,
                0.684f, 1.016f, 0.737f, 1.038f, 0.789f, 1.055f, 0.842f, 1.077f, 0.895f, 1.097f, 0.947f, 1.119f,
                1f, 1.141f, 1.053f, 1.158f, 1.105f, 1.18f, 1.158f, 1.202f, 1.21f, 1.219f, 1.263f, 1.241f,
                1.316f, 1.261f, 1.368f, 1.284f, 1.421f, 1.298f, 1.474f, 1.312f, 1.526f, 1.323f, 1.579f, 1.334f,
                1.632f, 1.341f, 1.737f, 1.351f, 1.842f, 1.359f, 2f, 1.367f, 2.16f, 1.369f, 2.37f, 1.367f,
                2.474f, 1.363f, 2.579f, 1.355f, 2.632f, 1.349f, 2.685f, 1.337f, 2.737f, 1.323f, 2.79f, 1.279f,
                2.895f, 1.198f, 3f, 1.119f, 3.106f, 1.038f, 3.2f, 0.961f, 3.316f, 0.951f, 3.474f, 0.944f,
                3.632f, 0.934f, 3.79f, 0.922f, 3.948f, 0.912f, 4.053f, 0.902f, 4.159f, 0.89f, 4.264f, 0.876f,
                4.317f, 0.859f, 4.369f, 0.833f, 4.422f, 0.79f, 4.45f, 0.751f, 4.458f, 0.666f, 4.455f, 0.552f,
                4.43f, 0.447f, 4.36f, 0.38f, 4.3f, 0.323f, 4.25f, 0.285f,
                0.46f, 0.285f, 0.36f, 0.314f, 0.2f, 0.357f);
            p.SealBody();

            // Luz: o vinco da cintura corre o carro inteiro; acima dele a lataria pega o céu.
            p.Rect(c.Light, 0f, 0.856f, length, 0.922f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.475f);
            p.Rect(c.Dark, 0f, 0f, length, 0.38f);
            p.Rect(c.Light, 1.60f, 1.293f, 2.70f, 1.379f); // teto
            p.TopLight(c.Lighter, 0.932f);
            p.Line(c.Lighter, 0.06f, 0.832f, 4.43f, 0.842f);

            // Friso do vidro de trás correndo pela caída, e a fatia do vidro acima dele.
            p.Poly(GlassMid, 0.72f, 1.051f, 1f, 1.155f, 1.32f, 1.279f, 1.37f, 1.293f, 1.32f, 1.268f,
                1f, 1.132f, 0.72f, 1.032f);
            p.Line(Chrome, 0.72f, 1.032f, 1.0f, 1.132f);
            p.Line(Chrome, 1.0f, 1.132f, 1.32f, 1.268f);
            // Para-brisa.
            p.Poly(GlassMid, 3.2f, 0.961f, 2.75f, 1.317f, 2.7f, 1.317f, 3.14f, 0.961f);

            // Vidros laterais sem coluna do meio (cupê "hardtop"), com friso cromado em volta.
            p.Poly(Chrome, 1.35f, 0.959f, 1.355f, 0.989f, 1.4f, 1.065f, 1.45f, 1.125f, 1.52f, 1.179f,
                1.6f, 1.22f, 1.7f, 1.257f, 1.783f, 1.276f, 2.66f, 1.279f, 2.72f, 1.255f, 3.03f, 0.92f);
            p.Poly(Glass, 1.38f, 0.951f, 1.383f, 0.989f, 1.425f, 1.06f, 1.473f, 1.115f, 1.537f, 1.163f,
                1.612f, 1.202f, 1.706f, 1.238f, 1.786f, 1.257f, 2.65f, 1.26f, 2.7f, 1.241f, 2.99f, 0.935f);
            p.Poly(GlassMid, 1.48f, 1.122f, 1.537f, 1.163f, 1.612f, 1.202f, 1.706f, 1.238f, 1.786f, 1.257f,
                2.65f, 1.26f, 2.7f, 1.241f, 2.82f, 1.122f);
            p.Poly(GlassLight, 1.62f, 0.941f, 1.76f, 1.236f, 1.82f, 1.246f, 1.68f, 0.941f);
            p.Poly(GlassLight, 2.3f, 0.927f, 2.44f, 1.26f, 2.5f, 1.26f, 2.36f, 0.927f);
            p.Rect(Chrome, 1.94f, 0.927f, 1.94f + px, 1.276f);  // fim do vidro traseiro
            p.Rect(Chrome, 1.99f, 0.927f, 1.99f + px, 1.276f);  // começo do vidro da porta
            p.Rect(Chrome, 2.68f, 0.927f, 2.68f + px, 1.265f);   // quebra-vento
            p.Rect(Chrome, 1.35f, 0.92f, 3.03f, 0.92f + px);  // friso da cintura

            // Calha do teto.
            p.Line(c.Dark, 1.42f, 1.308f, 2.70f, 1.312f);

            // Recortes da porta e maçaneta perto da traseira da porta.
            p.Rect(c.Darker, 1.92f, 0.333f, 1.92f + px, 0.915f);
            p.Line(c.Darker, 3.04f, 0.915f, 3.09f, 0.792f);
            p.Line(c.Darker, 3.09f, 0.792f, 3.108f, 0.475f);
            p.Line(c.Darker, 3.108f, 0.475f, 3.09f, 0.333f);
            p.Rect(c.Darker, 1.92f, 0.333f, 3.09f, 0.333f + px);
            p.Rect(Chrome, 1.94f, 0.77f, 2.125f, 0.799f);
            p.Rect(c.Dark, 1.94f, 0.77f - px, 2.125f, 0.77f);

            // Letreiro "Opala" no para-lama traseiro.
            p.Rect(Chrome, 0.19f, 0.704f, 0.33f, 0.728f);
            p.Rect(Chrome, 0.19f, 0.704f, 0.205f, 0.761f);
            p.Rect(Chrome, 0.24f, 0.728f, 0.26f, 0.742f);

            // Friso cromado da soleira.
            p.Rect(Chrome, 1.52f, 0.29f, 3.42f, 0.319f);
            p.Rect(ChromeLight, 1.52f, 0.319f - px, 3.42f, 0.319f);

            // Caixas de roda com friso cromado na borda.
            float trim = Mathf.Max(0.022f, px);
            p.Ellipse(Chrome, rear, 0.31f, 0.38f + trim, 0.33f + trim);
            p.Ellipse(Chrome, front, 0.31f, 0.375f + trim, 0.345f + trim);
            p.Ellipse(Well, rear, 0.31f, 0.38f, 0.33f);
            p.Ellipse(Well, front, 0.31f, 0.375f, 0.345f);

            // Lanterna dianteira dobrando o canto do para-lama, com moldura cromada, e o aro do farol.
            p.Poly(Chrome, 4.333f, 0.729f, 4.458f, 0.729f, 4.458f, 0.523f, 4.345f, 0.523f);
            p.Rect(LampAmber, 4.36f, 0.637f, 4.45f, 0.713f);
            p.Rect(LampAmber, 4.36f, 0.542f, 4.45f, 0.618f);
            p.Rect(HeadLamp, 4.45f, 0.647f, 4.458f, 0.704f);

            // Lanterna traseira vista de canto.
            p.Rect(Chrome, 0.048f, 0.656f, 0.085f, 0.761f);
            p.Rect(LampRed, 0.048f, 0.666f, 0.075f, 0.751f);

            p.ClipToBody();

            // Retrovisor redondo na porta.
            p.Rect(Chrome, 2.70f, 0.875f, 2.76f, 0.903f);
            p.Line(Chrome, 2.70f, 0.903f, 2.66f, 0.941f);
            p.Poly(Chrome, 2.6f, 0.927f, 2.65f, 0.927f, 2.67f, 0.951f, 2.67f, 1.008f, 2.65f, 1.032f,
                2.6f, 1.032f, 2.585f, 1.008f, 2.585f, 0.951f);
            p.Rect(ChromeLight, 2.60f, 1.003f, 2.64f, 1.018f);

            // Para-choques cromados de lâmina que dobram nos cantos.
            p.Rect(Chrome, 0f, 0.475f, 0.18f, 0.561f);
            p.Rect(ChromeLight, 0f, 0.561f - px, 0.18f, 0.561f);
            p.Rect(ChromeDark, 0f, 0.475f, 0.18f, 0.475f + px);
            p.Poly(Chrome, 0f, 0.475f, 0.13f, 0.475f, 0.1f, 0.409f, 0.02f, 0.409f);

            p.Rect(Chrome, 4.29f, 0.471f, length, 0.547f);
            p.Rect(ChromeLight, 4.29f, 0.547f - px, length, 0.547f);
            p.Rect(ChromeDark, 4.29f, 0.471f, length, 0.471f + px);
            p.Poly(Chrome, 4.36f, 0.471f, 4.516f, 0.471f, 4.49f, 0.399f, 4.4f, 0.399f);

            // Ponteira do escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.12f, 0.257f, 0.34f, 0.295f);
            p.Rect(Black, 0.12f, 0.257f, 0.12f + px, 0.295f);
        }
    }
}
