using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Uninho Bota: o Uno 1.5R de 1990, a "bota" alta e curta com a traseira quase em pé, o teto
    /// reto e comprido, o capô caindo forte até o bico e a faixa cinza com o letreiro entre as
    /// rodas. Medidas tiradas da foto de perfil e da ficha de fábrica: 3,64 m de comprimento,
    /// 1,43 m de altura, 2,36 m de entre-eixos.
    /// </summary>
    internal static class UninhoBotaArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 BlackLight = new Color32(56, 56, 62, 255);
        private static readonly Color32 Band = new Color32(62, 64, 70, 255);
        private static readonly Color32 BandLight = new Color32(160, 164, 172, 255);
        private static readonly Color32 Letter = new Color32(150, 154, 162, 255);
        private static readonly Color32 LampRed = new Color32(166, 20, 24, 255);
        private static readonly Color32 LampAmber = new Color32(240, 150, 40, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "uninho_bota",
                inspiration = "Fiat Uno 1.5R 1990 (3 portas)",
                widthM = 1.55f,
                heightM = 1.43f,
                wheelbaseM = 2.36f,
                rearOverhangM = 0.57f,
                frontOverhangM = 0.71f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.FourWindow
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,57
            float front = p.FrontAxleX; // 2,93
            float length = front + 0.71f;
            float px = p.Pixel;

            // Lataria: tampa traseira reta e quase em pé com o aerofólio na ponta do teto, teto alto e reto, para-brisa deitado e o capô
            // descendo forte até o bico baixo.
            p.Poly(c.Base,
                0.04f, 0.40f, 0.037f, 0.58f, 0.06f, 0.90f, 0.10f, 1.25f, 0.115f, 1.40f, 0.13f, 1.425f,
                0.42f, 1.43f, 2.04f, 1.39f, 2.12f, 1.34f, 2.63f, 1.00f, 3.10f, 0.84f, 3.53f, 0.71f,
                3.60f, 0.66f, 3.62f, 0.52f, 3.60f, 0.40f, 3.40f, 0.30f, 0.60f, 0.27f, 0.20f, 0.33f);
            p.SealBody();

            // Luz: lateral lisa e alta, clara no ombro e mais escura embaixo.
            p.Rect(c.Light, 0f, 0.80f, length, 0.955f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.62f);
            p.TopLight(c.Lighter, 0.70f);

            // Vinco do ombro logo abaixo dos vidros.
            p.Rect(c.Lighter, 0.10f, 0.90f, 3.20f, 0.90f + px);
            p.Rect(c.Dark, 0.10f, 0.90f - px, 3.20f, 0.90f);

            // Vidros: o traseiro lateral grande, coluna do meio preta e o vidro da porta,
            // emoldurados de preto como no Uno.
            p.Poly(Black, 0.36f, 0.955f, 0.40f, 1.30f, 0.47f, 1.38f, 2.03f, 1.37f, 2.46f, 0.955f);
            p.Poly(Glass, 0.45f, 0.98f, 0.47f, 1.30f, 0.52f, 1.35f, 1.30f, 1.35f, 1.30f, 0.98f);
            p.Poly(Glass, 1.43f, 0.98f, 1.43f, 1.35f, 2.01f, 1.35f, 2.40f, 0.98f);
            p.Poly(GlassMid, 0.47f, 1.28f, 0.52f, 1.35f, 1.30f, 1.35f, 1.30f, 1.28f);
            p.Poly(GlassMid, 1.43f, 1.28f, 1.43f, 1.35f, 2.01f, 1.35f, 2.10f, 1.28f);
            p.Poly(GlassLight, 0.82f, 0.98f, 0.94f, 1.35f, 0.99f, 1.35f, 0.87f, 0.98f);
            p.Poly(GlassLight, 1.66f, 0.98f, 1.78f, 1.35f, 1.83f, 1.35f, 1.71f, 0.98f);
            p.Poly(GlassMid, 2.61f, 1.00f, 2.12f, 1.36f, 2.08f, 1.36f, 2.56f, 1.00f); // para-brisa

            // Retrovisor preto na quina da porta.
            p.Poly(Black, 2.33f, 0.87f, 2.47f, 0.86f, 2.46f, 0.99f, 2.35f, 1.00f);
            p.Rect(BlackLight, 2.35f, 0.99f - px, 2.45f, 0.99f);

            // Recortes da porta, com a maçaneta na ponta de trás, e pisca lateral no paralama.
            p.Rect(c.Darker, 1.30f, 0.30f, 1.30f + px, 0.955f);
            p.Rect(c.Darker, 2.51f, 0.30f, 2.51f + px, 0.98f);
            p.Rect(Black, 1.34f, 0.765f, 1.44f, 0.80f);
            p.Rect(LampAmber, 2.64f, 0.71f, 2.70f, 0.74f);

            // Faixa do 1.5R entre as rodas, com filete claro em cima e o letreiro: cinza-escura
            // em carro claro, prata em carro escuro (como no Uno preto).
            bool darkPaint = c.Base.r + c.Base.g + c.Base.b < 270;
            Color32 band = darkPaint ? BandLight : Band;
            Color32 letter = darkPaint ? Band : Letter;
            p.Rect(band, 0.88f, 0.37f, 2.62f, 0.53f);
            p.Rect(Chrome, 0.88f, 0.53f, 2.62f, 0.53f + px);
            p.Rect(letter, 2.02f, 0.43f, 2.40f, 0.47f);
            p.Rect(band, 2.17f, 0.43f, 2.19f, 0.47f);

            // Soleira preta de ponta a ponta.
            p.Rect(Black, 0f, 0f, length, 0.37f);

            // Caixas de roda justas no pneu, como no Uno.
            p.Ellipse(Well, rear, 0.28f, 0.31f, 0.31f);
            p.Ellipse(Well, front, 0.28f, 0.31f, 0.29f);

            // Tampa traseira cinza-escura do 1.5R, vista de lado como uma faixa ao longo da traseira.
            p.Poly(Band, 0.037f, 0.60f, 0.06f, 0.90f, 0.10f, 1.25f, 0.115f, 1.40f, 0.17f, 1.40f,
                0.155f, 1.25f, 0.115f, 0.90f, 0.09f, 0.62f);

            // Lanterna traseira (âmbar em cima, vermelha embaixo) e pisca no canto da frente.
            p.Rect(LampAmber, 0.04f, 0.76f, 0.15f, 0.84f);
            p.Rect(LampRed, 0.04f, 0.64f, 0.15f, 0.76f);
            p.Rect(LampAmber, 3.54f, 0.55f, 3.62f, 0.66f);

            p.ClipToBody();

            // Aerofólio na ponta do teto, saindo um pouco para trás da tampa: quina viva, sem
            // arredondado.
            p.Poly(Band, 0.055f, 1.37f, 0.07f, 1.43f, 0.38f, 1.43f, 0.38f, 1.405f, 0.17f, 1.385f);
            p.Rect(BlackLight, 0.055f, 1.37f, 0.17f, 1.37f + px);

            // Para-choques pretos de plástico.
            p.Poly(Black, 0f, 0.42f, 0f, 0.61f, 0.02f, 0.63f, 0.36f, 0.63f, 0.36f, 0.40f, 0.30f, 0.39f);
            p.Rect(BlackLight, 0.02f, 0.63f - px, 0.36f, 0.63f);
            p.Poly(Black, 3.32f, 0.33f, 3.32f, 0.54f, length, 0.54f, length, 0.37f, 3.56f, 0.32f);
            p.Rect(BlackLight, 3.32f, 0.54f - px, length, 0.54f);

            // Ponteira do escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.08f, 0.30f, 0.26f, 0.34f);
            p.Rect(Black, 0.08f, 0.30f, 0.08f + px, 0.34f);
        }
    }
}
