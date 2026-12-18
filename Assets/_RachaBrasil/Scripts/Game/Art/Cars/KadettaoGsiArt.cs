using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Kadettão GSi: o hatch de 3 portas de 1992 com a traseira quase reta, o aerofólio no alto da
    /// tampa, o triângulo preto com aletas na coluna traseira e a faixa de proteção correndo a
    /// lateral entre os para-choques pretos. Medidas tiradas da foto de perfil e da ficha de fábrica:
    /// 4,00 m de comprimento, 1,39 m de altura, 2,52 m de entre-eixos.
    /// </summary>
    internal static class KadettaoGsiArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 BlackLight = new Color32(56, 56, 62, 255);
        private static readonly Color32 Letter = new Color32(200, 204, 210, 255);
        private static readonly Color32 LampRed = new Color32(166, 20, 24, 255);
        private static readonly Color32 LampAmber = new Color32(232, 128, 36, 255);
        private static readonly Color32 LampClear = new Color32(214, 222, 228, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "kadettao_gsi",
                inspiration = "Chevrolet Kadett GSi 2.0 1992 (hatch 3 portas)",
                widthM = 1.66f,
                heightM = 1.39f,
                wheelbaseM = 2.52f,
                rearOverhangM = 0.77f,
                frontOverhangM = 0.71f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Turbine
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,77
            float front = p.FrontAxleX; // 3,29
            float length = front + 0.71f;
            float px = p.Pixel;

            // Lataria: traseira quase reta, teto alto e comprido, para-brisa deitado e o capô curto
            // caindo até o bico com os faróis.
            p.Poly(c.Base,
                0.07f, 0.32f, 0.062f, 0.62f, 0.062f, 1.00f, 0.07f, 1.06f, 0.10f, 1.085f, 0.41f, 1.124f,
                0.59f, 1.204f, 0.77f, 1.268f, 0.93f, 1.332f, 1.09f, 1.356f, 1.33f, 1.38f, 1.49f, 1.38f,
                1.97f, 1.356f, 2.09f, 1.324f, 2.215f, 1.292f, 2.30f, 1.244f, 2.455f, 1.132f, 2.616f, 1.003f,
                2.736f, 0.907f, 3.02f, 0.883f, 3.26f, 0.835f, 3.54f, 0.803f, 3.71f, 0.746f, 3.80f, 0.706f,
                3.87f, 0.68f, 3.92f, 0.62f, 3.94f, 0.54f, 3.93f, 0.45f, 3.85f, 0.30f, 3.75f, 0.26f,
                3.30f, 0.20f, 0.80f, 0.20f, 0.30f, 0.28f);
            p.SealBody();

            // Luz: a lateral lisa pega o céu na linha da cintura e escurece para baixo.
            p.Rect(c.Light, 0f, 0.80f, length, 0.93f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.46f);
            p.TopLight(c.Lighter, 0.70f);
            p.Rect(c.Lighter, 0.10f, 0.86f - px, 3.80f, 0.86f); // vinco da cintura

            // Vidros: triângulo preto com aletas na coluna traseira, vidro fixo traseiro,
            // coluna do meio preta e o vidro da porta até a coluna do para-brisa.
            p.Poly(Black, 0.47f, 0.99f, 0.89f, 1.31f, 2.09f, 1.315f, 2.21f, 1.275f, 2.44f, 1.115f,
                2.62f, 0.93f, 2.62f, 0.90f, 0.95f, 0.925f);
            for (int i = 0; i < 5; i++)
            {
                float x = 0.58f + i * 0.065f;
                p.Line(BlackLight, x, 0.985f, x + 0.05f, 1.02f + i * 0.05f);
            }
            p.Rect(Chrome, 0.89f, 0.93f, 0.89f + px, 1.31f);
            p.Poly(Glass, 0.93f, 0.95f, 0.93f, 1.29f, 1.46f, 1.29f, 1.46f, 0.945f);
            p.Poly(Glass, 1.60f, 0.94f, 1.60f, 1.29f, 2.07f, 1.29f, 2.19f, 1.255f, 2.41f, 1.11f,
                2.57f, 0.94f);
            p.Poly(GlassMid, 0.93f, 1.22f, 0.93f, 1.29f, 1.46f, 1.29f, 1.46f, 1.22f);
            p.Poly(GlassMid, 1.60f, 1.22f, 1.60f, 1.29f, 2.07f, 1.29f, 2.19f, 1.255f, 2.24f, 1.22f);
            p.Poly(GlassLight, 1.10f, 0.95f, 1.22f, 1.29f, 1.27f, 1.29f, 1.15f, 0.95f);
            p.Poly(GlassLight, 1.84f, 0.94f, 1.96f, 1.29f, 2.01f, 1.29f, 1.89f, 0.94f);
            p.Poly(GlassMid, 2.72f, 0.915f, 2.28f, 1.255f, 2.24f, 1.255f, 2.67f, 0.915f); // para-brisa

            // Retrovisor preto na quina da porta.
            p.Poly(Black, 2.50f, 0.90f, 2.64f, 0.90f, 2.62f, 1.00f, 2.52f, 1.01f);
            p.Rect(BlackLight, 2.52f, 1.00f - px, 2.61f, 1.00f);

            // Recortes da porta e maçaneta.
            p.Rect(c.Darker, 1.53f, 0.22f, 1.53f + px, 0.93f);
            p.Poly(c.Darker, 2.74f, 0.27f, 2.74f + px, 0.27f, 2.73f + px, 0.90f, 2.73f, 0.90f);
            p.Rect(ChromeDark, 1.60f, 0.765f, 1.73f, 0.79f);
            p.Rect(c.Dark, 1.60f, 0.765f - px, 1.73f, 0.765f);

            // Tampa do tanque redonda na lateral traseira.
            p.Ellipse(c.Dark, 0.40f, 0.80f, 0.06f, 0.06f);
            p.Ellipse(c.Base, 0.40f, 0.80f, 0.06f - px, 0.06f - px);

            // Faixa de proteção preta com o filete cromado e o letreiro "Kadett GSi".
            p.Rect(Black, 0f, 0.46f, length, 0.54f);
            p.Rect(Chrome, 0f, 0.505f, length, 0.505f + px);
            p.Rect(Letter, 2.38f, 0.475f, 2.72f, 0.49f);

            // Saia preta entre as rodas com filete claro no alto.
            p.Rect(Black, 0f, 0f, length, 0.265f);
            p.Rect(ChromeDark, 0f, 0.265f, length, 0.265f + px);

            // Caixas de roda: a da frente mais alta, as duas justas no pneu.
            p.Ellipse(Well, rear, 0.29f, 0.36f, 0.31f);
            p.Ellipse(Well, front, 0.29f, 0.37f, 0.35f);

            // Lanterna traseira dobrando o canto (pisca âmbar em cima) e farol no bico.
            p.Rect(LampRed, 0.062f, 0.66f, 0.13f, 0.80f);
            p.Rect(LampAmber, 0.062f, 0.80f, 0.13f, 0.89f);
            p.Rect(LampClear, 3.87f, 0.55f, 3.94f, 0.67f);
            p.Rect(LampAmber, 3.82f, 0.55f, 3.87f, 0.60f);

            p.ClipToBody();

            // Aerofólio no alto da tampa traseira, saindo um pouco para trás.
            p.Poly(c.Base, 0.015f, 1.065f, 0.02f, 1.10f, 0.16f, 1.115f, 0.16f, 1.09f);
            p.Rect(c.Dark, 0.015f, 1.065f, 0.16f, 1.065f + px);

            // Para-choques pretos de plástico, envolventes.
            p.Poly(Black, 0f, 0.31f, 0f, 0.62f, 0.03f, 0.64f, 0.45f, 0.64f, 0.45f, 0.46f, 0.40f, 0.30f,
                0.05f, 0.30f);
            p.Rect(BlackLight, 0.02f, 0.64f - px, 0.45f, 0.64f);
            p.Rect(LampRed, 0f, 0.38f, 0.02f, 0.44f); // neblina traseira

            p.Poly(Black, 3.70f, 0.24f, 3.70f, 0.54f, 3.98f, 0.54f, length, 0.50f, length, 0.40f,
                3.87f, 0.23f);
            p.Rect(BlackLight, 3.70f, 0.54f - px, 3.98f, 0.54f);

            // Ponteira do escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.12f, 0.24f, 0.32f, 0.28f);
            p.Rect(Black, 0.12f, 0.24f, 0.12f + px, 0.28f);
        }
    }
}
