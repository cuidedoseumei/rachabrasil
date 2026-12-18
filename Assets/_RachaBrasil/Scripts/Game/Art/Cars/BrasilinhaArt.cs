using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Brasilinha 1600: a perua-hatch de 2 portas de 1978, de teto reto e alto, traseira quase vertical
    /// com as aletas de ventilação do motor atrás do vidro lateral, área envidraçada grande, para-brisa
    /// deitado e frente curta caindo até os para-choques cromados. Medidas da ficha de fábrica (4,01 m de
    /// comprimento, 2,40 m de entre-eixos, 1,43 m de altura) e proporções tiradas das fotos.
    /// </summary>
    internal static class BrasilinhaArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 206, 255);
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
                rearOverhangM = 0.86f,
                frontOverhangM = 0.75f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.VwDome
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,86
            float front = p.FrontAxleX; // 3,26
            float length = front + 0.75f;
            float px = p.Pixel;

            // Lataria: traseira reta e alta, teto reto, para-brisa deitado e a frente curta e arredondada.
            p.Poly(c.Base,
                0.05f, 0.34f, 0.045f, 0.90f, 0.06f, 1.02f, 0.10f, 1.30f, 0.16f, 1.38f, 0.30f, 1.42f,
                2.50f, 1.42f, 2.62f, 1.39f, 2.78f, 1.25f, 3.02f, 1.00f, 3.10f, 0.97f, 3.55f, 0.90f,
                3.80f, 0.84f, 3.92f, 0.78f, 3.97f, 0.68f, 3.98f, 0.50f, 3.94f, 0.32f, 3.80f, 0.27f,
                0.20f, 0.27f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.84f, length, 0.97f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.48f);
            p.TopLight(c.Lighter, 0.74f);
            p.Rect(c.Lighter, 0.05f, 0.97f - px, 3.05f, 0.97f);       // cintura reta
            p.Rect(c.Dark, 0.40f, 0.62f, 3.55f, 0.62f + px);          // vinco baixo das portas

            // Vidros: lateral traseiro grande, coluna do meio, vidro da porta com quebra-vento.
            p.Poly(Black, 0.16f, 1.00f, 0.14f, 1.30f, 0.22f, 1.37f, 2.52f, 1.37f, 2.62f, 1.33f,
                2.80f, 1.14f, 2.92f, 1.00f);
            p.Poly(Glass, 0.24f, 1.03f, 0.22f, 1.28f, 0.28f, 1.33f, 1.55f, 1.33f, 1.55f, 1.03f);
            p.Poly(Glass, 1.66f, 1.03f, 1.66f, 1.33f, 2.32f, 1.33f, 2.32f, 1.03f);
            p.Poly(Glass, 2.38f, 1.03f, 2.38f, 1.33f, 2.55f, 1.33f, 2.74f, 1.13f, 2.82f, 1.03f);
            p.Poly(GlassMid, 0.23f, 1.26f, 0.28f, 1.33f, 1.55f, 1.33f, 1.55f, 1.26f);
            p.Poly(GlassMid, 1.66f, 1.26f, 1.66f, 1.33f, 2.32f, 1.33f, 2.32f, 1.26f);
            p.Poly(GlassLight, 0.90f, 1.03f, 1.02f, 1.33f, 1.07f, 1.33f, 0.95f, 1.03f);
            p.Poly(GlassLight, 1.84f, 1.03f, 1.96f, 1.33f, 2.01f, 1.33f, 1.89f, 1.03f);
            p.Rect(ChromeDark, 2.34f, 1.03f, 2.36f, 1.33f); // haste do quebra-vento
            p.Poly(GlassMid, 3.00f, 1.00f, 2.64f, 1.36f, 2.60f, 1.36f, 2.94f, 1.00f); // para-brisa

            // Coluna traseira na cor do carro com as aletas de ventilação do motor.
            for (int i = 0; i < 6; i++)
            {
                float x = 0.22f + i * 0.065f;
                p.Rect(Black, x, 0.86f, x + 0.035f, 0.94f);
            }

            // Retrovisor cromado na quina da porta.
            p.Rect(Chrome, 2.78f, 0.97f, 2.82f, 1.01f);
            p.Poly(Chrome, 2.74f, 1.01f, 2.86f, 1.01f, 2.85f, 1.07f, 2.75f, 1.07f);

            // Porta comprida de 2 portas e maçaneta cromada.
            p.Rect(c.Darker, 1.60f, 0.30f, 1.60f + px, 1.03f);
            p.Rect(c.Darker, 2.86f, 0.32f, 2.86f + px, 0.98f);
            p.Rect(c.Darker, 1.60f, 0.30f, 2.86f, 0.30f + px);
            p.Rect(Chrome, 1.72f, 0.90f, 1.86f, 0.925f);
            p.Rect(ChromeDark, 1.72f, 0.90f - px, 1.86f, 0.90f);

            // Friso cromado na soleira, entre as rodas.
            p.Rect(Chrome, 1.30f, 0.30f, 2.86f, 0.32f);

            // Caixas de roda redondas, bem abertas em volta do pneu.
            p.Ellipse(Well, rear, 0.30f, 0.37f, 0.40f);
            p.Ellipse(Well, front, 0.30f, 0.37f, 0.40f);

            // Lanterna alta na traseira e farol com pisca no bico.
            p.Rect(LampRed, 0.045f, 0.66f, 0.10f, 0.86f);
            p.Rect(LampAmber, 0.045f, 0.62f, 0.10f, 0.66f);
            p.Rect(LampClear, 3.92f, 0.56f, 3.98f, 0.68f);
            p.Rect(LampAmber, 3.88f, 0.50f, 3.97f, 0.55f);

            p.ClipToBody();

            // Para-choques cromados de lâmina, com garra de borracha.
            p.Rect(Chrome, 0f, 0.36f, 0.30f, 0.44f);
            p.Rect(ChromeDark, 0f, 0.36f, 0.30f, 0.36f + px);
            p.Rect(Black, 0.08f, 0.33f, 0.13f, 0.47f);
            p.Rect(Chrome, 3.76f, 0.36f, length, 0.44f);
            p.Rect(ChromeDark, 3.76f, 0.36f, length, 0.36f + px);
            p.Rect(Black, 3.88f, 0.33f, 3.93f, 0.47f);

            // Dois escapamentos da dupla carburação saindo embaixo da traseira.
            p.Rect(ChromeDark, 0.06f, 0.24f, 0.30f, 0.28f);
            p.Rect(Black, 0.06f, 0.24f, 0.06f + px, 0.28f);
        }
    }
}
