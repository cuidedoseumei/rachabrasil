using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Cento e Quarentinha Rallye: o 147 de 2 portas de 1980 na versão Rallye, curto e alto, com a
    /// tampa traseira inclinada, a coluna traseira larga com a saída de ar, para-choques pretos, as
    /// faixas pretas da versão e as rodas esportivas. Medidas da ficha de fábrica (3,62 m de comprimento,
    /// 2,225 m de entre-eixos, 1,35 m de altura) e proporções tiradas das fotos.
    /// </summary>
    internal static class CentoQuarentinhaArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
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
                carId = "cento_quarentinha_rallye",
                inspiration = "Fiat 147 Rallye 1980 (2 portas)",
                widthM = 1.545f,
                heightM = 1.35f,
                wheelbaseM = 2.225f,
                rearOverhangM = 0.68f,
                frontOverhangM = 0.71f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Alloy5
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,68
            float front = p.FrontAxleX; // 2,905
            float length = front + 0.71f;
            float px = p.Pixel;

            // Lataria: traseira baixa e quase reta, tampa inclinada até o teto curto, para-brisa
            // reto e o capô curto e chato até o bico.
            p.Poly(c.Base,
                0.04f, 0.32f, 0.035f, 0.70f, 0.05f, 0.80f, 0.10f, 0.86f, 0.36f, 1.20f, 0.46f, 1.30f,
                0.56f, 1.34f, 1.98f, 1.34f, 2.06f, 1.31f, 2.42f, 0.96f, 2.52f, 0.93f, 3.40f, 0.85f,
                3.52f, 0.81f, 3.58f, 0.70f, 3.60f, 0.52f, 3.56f, 0.32f, 3.44f, 0.27f, 0.16f, 0.27f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.80f, length, 0.92f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.46f);
            p.TopLight(c.Lighter, 0.72f);
            p.Rect(c.Lighter, 0.10f, 0.92f - px, 2.45f, 0.92f);

            // Vidros: coluna traseira larga, vidro traseiro lateral pequeno, vidro da porta e
            // quebra-vento.
            p.Poly(Black, 0.62f, 0.95f, 0.62f, 1.28f, 1.97f, 1.29f, 2.04f, 1.27f, 2.36f, 0.95f);
            p.Poly(Glass, 0.70f, 0.98f, 0.70f, 1.25f, 1.10f, 1.25f, 1.10f, 0.98f);
            p.Poly(Glass, 1.18f, 0.98f, 1.18f, 1.25f, 1.86f, 1.25f, 1.86f, 0.98f);
            p.Poly(Glass, 1.91f, 0.98f, 1.91f, 1.25f, 2.01f, 1.25f, 2.29f, 0.98f);
            p.Poly(GlassMid, 0.70f, 1.18f, 0.70f, 1.25f, 1.10f, 1.25f, 1.10f, 1.18f);
            p.Poly(GlassMid, 1.18f, 1.18f, 1.18f, 1.25f, 1.86f, 1.25f, 1.86f, 1.18f);
            p.Poly(GlassLight, 1.36f, 0.98f, 1.46f, 1.25f, 1.51f, 1.25f, 1.41f, 0.98f);
            p.Rect(Black, 1.86f, 0.98f, 1.91f, 1.25f);
            p.Poly(GlassMid, 2.44f, 0.95f, 2.08f, 1.31f, 2.04f, 1.31f, 2.38f, 0.95f); // para-brisa

            // Saída de ar na coluna traseira.
            p.Poly(Black, 0.40f, 0.98f, 0.52f, 0.98f, 0.52f, 1.12f);

            // Retrovisor preto esportivo.
            p.Poly(Black, 2.10f, 0.95f, 2.22f, 0.95f, 2.21f, 1.04f, 2.12f, 1.04f);

            // Porta, maçaneta e faixa preta com o letreiro Rallye.
            p.Rect(c.Darker, 1.12f, 0.30f, 1.12f + px, 0.98f);
            p.Rect(c.Darker, 2.44f, 0.32f, 2.44f + px, 0.92f);
            p.Rect(c.Darker, 1.12f, 0.30f, 2.44f, 0.30f + px);
            p.Rect(Chrome, 1.20f, 0.85f, 1.32f, 0.875f);
            p.Rect(Black, 0.05f, 0.50f, 3.58f, 0.56f);
            p.Rect(BlackLight, 0.05f, 0.56f, 3.58f, 0.56f + px);
            p.Rect(Black, 2.62f, 0.58f, 2.92f, 0.62f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.28f, 0.34f, 0.37f);
            p.Ellipse(Well, front, 0.28f, 0.34f, 0.38f);

            // Lanterna traseira e farol no bico.
            p.Rect(LampRed, 0.035f, 0.60f, 0.09f, 0.76f);
            p.Rect(LampAmber, 0.035f, 0.56f, 0.09f, 0.60f);
            p.Rect(LampClear, 3.54f, 0.58f, 3.60f, 0.70f);
            p.Rect(LampAmber, 3.52f, 0.52f, 3.59f, 0.56f);

            p.ClipToBody();

            // Para-choques pretos envolventes.
            p.Poly(Black, 0f, 0.32f, 0f, 0.48f, 0.04f, 0.50f, 0.34f, 0.50f, 0.34f, 0.34f, 0.30f, 0.30f);
            p.Rect(BlackLight, 0.02f, 0.50f - px, 0.34f, 0.50f);
            p.Poly(Black, 3.28f, 0.32f, 3.28f, 0.48f, length - 0.02f, 0.48f, length, 0.44f, length, 0.34f,
                3.52f, 0.30f);
            p.Rect(BlackLight, 3.28f, 0.48f - px, length - 0.02f, 0.48f);

            // Escapamento.
            p.Rect(ChromeDark, 0.10f, 0.23f, 0.28f, 0.27f);
            p.Rect(Black, 0.10f, 0.23f, 0.10f + px, 0.27f);
        }
    }
}
