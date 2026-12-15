using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Dodjão Charger: o cupê R/T de 1975 sobre a carroceria do Dart, com teto de vinil preto,
    /// colunas traseiras compridas e a faixa preta correndo a lateral. Medidas tiradas da foto de
    /// perfil e da ficha de fábrica: 4,96 m de comprimento, 1,30 m de altura, 2,82 m de entre-eixos.
    /// </summary>
    internal static class DodjaoChargerArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 240, 244, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 Vinyl = new Color32(30, 30, 34, 255);
        private static readonly Color32 VinylLight = new Color32(58, 58, 66, 255);
        private static readonly Color32 LampRed = new Color32(166, 20, 24, 255);
        private static readonly Color32 LampAmber = new Color32(240, 150, 40, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "dodjao_charger",
                inspiration = "Dodge Charger R/T 1975 (nacional, base Dart)",
                widthM = 1.86f,
                heightM = 1.31f,
                wheelbaseM = 2.82f,
                rearOverhangM = 1.29f,
                frontOverhangM = 0.85f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Rally
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 1,29
            float front = p.FrontAxleX; // 4,11
            float length = front + 0.85f;
            float px = p.Pixel;

            // Lataria: traseira reta, coluna traseira comprida caindo até o porta-malas, teto baixo,
            // para-brisa deitado e o capô enorme e reto até a frente.
            p.Poly(c.Base,
                0.066f, 0.40f, 0.062f, 0.70f, 0.066f, 0.86f, 0.094f, 0.90f, 0.14f, 0.92f, 0.58f, 0.92f,
                1.05f, 1.04f, 1.52f, 1.175f, 1.99f, 1.27f, 2.30f, 1.30f, 2.84f, 1.30f, 2.93f, 1.28f,
                3.40f, 0.92f, 3.87f, 0.91f, 4.62f, 0.90f, 4.80f, 0.89f, 4.87f, 0.865f, 4.94f, 0.80f,
                4.96f, 0.70f, 4.955f, 0.55f, 4.91f, 0.45f, 4.76f, 0.385f, 4.53f, 0.375f, 4.40f, 0.31f,
                3.70f, 0.29f, 1.70f, 0.29f, 0.95f, 0.34f, 0.58f, 0.36f, 0.25f, 0.38f);
            p.SealBody();

            // Luz: o ombro reto pega o céu, a lateral escurece para baixo.
            p.Rect(c.Light, 0f, 0.80f, length, 0.92f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.50f);
            p.Rect(c.Dark, 0f, 0f, length, 0.36f);
            p.TopLight(c.Lighter, 0.70f);
            p.Rect(c.Lighter, 0.10f, 0.875f - px, 4.85f, 0.875f); // vinco do ombro

            // Faixa preta lateral, caindo de leve da traseira para a frente.
            p.Poly(Black, 0.07f, 0.735f, 0.07f, 0.765f, 4.95f, 0.675f, 4.95f, 0.645f);

            // Teto de vinil preto: cobre o teto e a coluna traseira inteira até o porta-malas.
            p.Poly(Vinyl, 0.58f, 0.92f, 1.05f, 1.04f, 1.52f, 1.175f, 1.99f, 1.27f, 2.30f, 1.30f,
                2.84f, 1.30f, 2.93f, 1.28f, 2.90f, 1.25f, 2.30f, 1.25f, 1.57f, 0.92f);
            p.Line(VinylLight, 0.70f, 0.94f, 1.95f, 1.255f);
            p.Rect(Chrome, 0.58f, 0.92f, 1.60f, 0.92f + px); // friso na borda do vinil

            // Vidros laterais sem coluna do meio: o traseiro com a quina curva e o da porta.
            p.Poly(Chrome, 1.53f, 0.91f, 1.78f, 1.12f, 2.08f, 1.245f, 2.30f, 1.265f, 2.92f, 1.265f, 3.36f, 0.91f);
            p.Poly(Glass, 1.58f, 0.925f, 1.81f, 1.11f, 2.10f, 1.23f, 2.30f, 1.25f, 2.89f, 1.25f, 3.32f, 0.925f);
            p.Poly(GlassMid, 1.95f, 1.18f, 2.10f, 1.23f, 2.30f, 1.25f, 2.89f, 1.25f, 2.97f, 1.18f);
            p.Poly(GlassLight, 2.55f, 0.925f, 2.68f, 1.25f, 2.74f, 1.25f, 2.61f, 0.925f);
            p.Poly(GlassLight, 1.84f, 0.925f, 1.93f, 1.15f, 1.97f, 1.15f, 1.89f, 0.925f);
            p.Rect(Chrome, 2.20f, 0.925f, 2.20f + px, 1.25f); // encontro dos dois vidros
            p.Poly(GlassMid, 3.38f, 0.93f, 2.95f, 1.265f, 2.91f, 1.265f, 3.33f, 0.93f); // para-brisa

            // Retrovisor cromado na porta.
            p.Rect(Chrome, 2.97f, 0.92f, 3.07f, 0.985f);
            p.Rect(ChromeLight, 2.97f, 0.985f - px, 3.07f, 0.985f);

            // Recortes da porta e maçaneta.
            p.Rect(c.Darker, 2.16f, 0.30f, 2.16f + px, 0.92f);
            p.Rect(c.Darker, 3.44f, 0.30f, 3.44f + px, 0.92f);
            p.Rect(Chrome, 2.21f, 0.82f, 2.37f, 0.845f);
            p.Rect(c.Dark, 2.21f, 0.82f - px, 2.37f, 0.82f);

            // Tampa do tanque redonda na coluna e letreiro "Charger R/T" sobre a faixa.
            p.Ellipse(ChromeDark, 0.89f, 0.81f, 0.045f, 0.045f);
            p.Ellipse(Chrome, 0.89f, 0.81f, 0.032f, 0.032f);
            p.Rect(Chrome, 1.55f, 0.77f, 1.85f, 0.785f);

            // Friso cromado da soleira entre as rodas.
            p.Rect(Chrome, 1.75f, 0.32f, 3.70f, 0.34f);

            // Caixas de roda com friso cromado na borda.
            float trim = Mathf.Max(0.022f, px);
            p.Ellipse(Chrome, rear, 0.31f, 0.39f + trim, 0.33f + trim);
            p.Ellipse(Chrome, front, 0.31f, 0.40f + trim, 0.34f + trim);
            p.Ellipse(Well, rear, 0.31f, 0.39f, 0.33f);
            p.Ellipse(Well, front, 0.31f, 0.40f, 0.34f);

            // Lanternas laterais: vermelha atrás, âmbar na frente; grade vista de canto.
            p.Rect(LampRed, 0.36f, 0.48f, 0.43f, 0.52f);
            p.Rect(LampAmber, 4.53f, 0.45f, 4.62f, 0.49f);
            p.Rect(Black, 4.93f, 0.57f, 4.96f, 0.80f);
            p.Rect(LampRed, 0.062f, 0.62f, 0.09f, 0.78f);

            p.ClipToBody();

            // Para-choques cromados que dobram os cantos.
            p.Rect(Chrome, 0f, 0.45f, 0.28f, 0.60f);
            p.Rect(ChromeLight, 0f, 0.60f - px, 0.28f, 0.60f);
            p.Rect(ChromeDark, 0f, 0.45f, 0.28f, 0.45f + px);

            p.Rect(Chrome, 4.72f, 0.45f, length, 0.56f);
            p.Rect(ChromeLight, 4.72f, 0.56f - px, length, 0.56f);
            p.Rect(ChromeDark, 4.72f, 0.45f, length, 0.45f + px);

            // Ponteira do escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.10f, 0.28f, 0.34f, 0.325f);
            p.Rect(Black, 0.10f, 0.28f, 0.10f + px, 0.325f);
        }
    }
}
