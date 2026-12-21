using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Uninho Bota: o Uno 1.5R de 1990. A forma foi traçada numa vista de lado sem perspectiva:
    /// a "bota" alta e curta, a traseira em pé até a lanterna e a tampa reta inclinada subindo até o
    /// aerofólio na ponta do teto, o teto comprido, o para-brisa deitado e o capô que abraça os
    /// para-lamas descendo até o bico baixo. Do 1.5R ficam a tampa traseira cinza-escura, o aerofólio,
    /// a faixa com o letreiro entre as rodas, os para-choques pretos e as rodas de quatro janelas das
    /// fotos. Medidas da ficha: 2,36 m de entre-eixos e 1,43 m de altura; o comprimento ficou o do
    /// traçado, 3,57 m.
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
                rearOverhangM = 0.545f,
                frontOverhangM = 0.664f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.FourWindow
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,545
            float front = p.FrontAxleX; // 2,905
            float length = front + 0.664f;
            float px = p.Pixel;

            // Lataria: traseira em pé até a lanterna, tampa reta inclinada até a ponta do teto, teto
            // comprido, para-brisa deitado e o capô descendo até o bico baixo.
            p.Poly(c.Base,
                0.06f, 0.25f, 0.045f, 0.468f, 0.05f, 0.645f, 0.054f, 0.832f, 0.067f, 0.936f, 0.077f, 0.988f,
                0.112f, 1.04f, 0.179f, 1.092f, 0.218f, 1.144f, 0.26f, 1.196f, 0.298f, 1.248f, 0.321f, 1.3f,
                0.327f, 1.352f, 0.36f, 1.383f, 0.45f, 1.397f, 0.55f, 1.41f, 0.77f, 1.424f, 0.914f, 1.431f,
                1.395f, 1.431f, 1.587f, 1.424f, 1.78f, 1.414f, 1.924f, 1.404f, 1.972f, 1.394f, 2.02f, 1.381f,
                2.068f, 1.352f, 2.145f, 1.3f, 2.219f, 1.248f, 2.289f, 1.196f, 2.363f, 1.144f, 2.43f, 1.092f,
                2.501f, 1.05f, 2.549f, 1.014f, 2.645f, 0.973f, 2.693f, 0.957f, 2.838f, 0.931f, 2.982f, 0.907f,
                3.126f, 0.874f, 3.271f, 0.84f, 3.367f, 0.813f, 3.415f, 0.794f, 3.463f, 0.771f, 3.495f, 0.738f,
                3.515f, 0.686f, 3.52f, 0.572f, 3.5f, 0.416f, 3.45f, 0.27f, 3.3f, 0.239f, 0.6f, 0.229f,
                0.2f, 0.25f);
            p.SealBody();

            // Luz: lateral lisa e alta, clara no ombro e mais escura embaixo.
            p.Rect(c.Light, 0f, 0.832f, length, 0.95f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.624f);
            p.TopLight(c.Lighter, 0.728f);

            // Linha do capô que abraça o para-lama, descendo do pé do para-brisa até o bico.
            p.Line(c.Dark, 2.44f, 0.832f, 3.4f, 0.74f);
            p.Line(c.Lighter, 2.44f, 0.832f + px, 3.4f, 0.74f + px);

            // Vidros emoldurados de preto: o traseiro lateral grande com o canto de trás inclinado,
            // a coluna do meio preta e o vidro da porta; o para-brisa aparece além da coluna.
            p.Poly(Black, 0.39f, 0.95f, 0.555f, 1.342f, 0.6f, 1.371f, 1.98f, 1.371f, 2.03f, 1.352f,
                2.36f, 0.95f);
            p.Poly(Glass, 0.42f, 0.98f, 0.575f, 1.342f, 1.233f, 1.342f, 1.233f, 0.98f);
            p.Poly(Glass, 1.333f, 0.98f, 1.333f, 1.342f, 2.008f, 1.342f, 2.31f, 0.98f);
            p.Poly(GlassMid, 0.545f, 1.269f, 0.575f, 1.342f, 1.233f, 1.342f, 1.233f, 1.269f);
            p.Poly(GlassMid, 1.333f, 1.269f, 1.333f, 1.342f, 2.008f, 1.342f, 2.068f, 1.269f);
            p.Poly(GlassLight, 0.86f, 0.98f, 0.97f, 1.342f, 1.02f, 1.342f, 0.91f, 0.98f);
            p.Poly(GlassLight, 1.66f, 0.98f, 1.77f, 1.342f, 1.82f, 1.342f, 1.71f, 0.98f);
            p.Poly(GlassMid, 2.07f, 1.347f, 2.535f, 1.024f, 2.43f, 1.024f, 2.055f, 1.316f); // para-brisa

            // Retrovisor preto na quina da porta.
            p.Poly(Black, 2.21f, 0.915f, 2.35f, 0.91f, 2.34f, 1.04f, 2.22f, 1.045f);
            p.Rect(BlackLight, 2.22f, 1.04f - px, 2.34f, 1.04f);

            // Recortes da porta, com a maçaneta e a fechadura na ponta de trás, e pisca lateral no
            // para-lama.
            p.Rect(c.Darker, 1.283f, 0.346f, 1.283f + px, 0.95f);
            p.Rect(c.Darker, 2.433f, 0.346f, 2.433f + px, 1.009f);
            p.Rect(Black, 1.3f, 0.77f, 1.37f, 0.806f);
            p.Rect(ChromeDark, 1.31f, 0.853f, 1.33f, 0.879f);
            p.Rect(LampAmber, 2.55f, 0.74f, 2.617f, 0.764f);

            // Faixa do 1.5R entre as rodas, com filete claro em cima e o letreiro: cinza-escura
            // em carro claro, prata em carro escuro (como no Uno preto).
            bool darkPaint = c.Base.r + c.Base.g + c.Base.b < 270;
            Color32 band = darkPaint ? BandLight : Band;
            Color32 letter = darkPaint ? Band : Letter;
            p.Rect(band, 0.75f, 0.37f, 2.70f, 0.53f);
            p.Rect(Chrome, 0.75f, 0.53f, 2.70f, 0.53f + px);
            p.Rect(letter, 1.98f, 0.43f, 2.38f, 0.47f);
            p.Rect(band, 2.13f, 0.43f, 2.15f, 0.47f);

            // Soleira preta de ponta a ponta.
            p.Rect(Black, 0f, 0f, length, 0.37f);

            // Caixas de roda justas no pneu, como no Uno.
            p.Ellipse(Well, rear, 0.28f, 0.31f, 0.31f);
            p.Ellipse(Well, front, 0.28f, 0.31f, 0.29f);

            // Tampa traseira cinza-escura do 1.5R, vista de lado como uma faixa ao longo da traseira,
            // da lanterna até o aerofólio.
            p.Poly(Band, 0.054f, 0.832f, 0.067f, 0.936f, 0.077f, 0.988f, 0.112f, 1.04f, 0.179f, 1.092f,
                0.218f, 1.144f, 0.26f, 1.196f, 0.298f, 1.248f, 0.321f, 1.3f, 0.327f, 1.352f, 0.4f, 1.352f,
                0.375f, 1.248f, 0.3f, 1.144f, 0.2f, 1.04f, 0.16f, 0.988f, 0.14f, 0.832f);

            // Lanterna traseira (âmbar em cima, vermelha embaixo) e pisca no canto da frente.
            p.Rect(LampAmber, 0.04f, 0.728f, 0.145f, 0.832f);
            p.Rect(LampRed, 0.04f, 0.59f, 0.145f, 0.728f);
            p.Rect(LampAmber, 3.45f, 0.575f, 3.53f, 0.718f);

            p.ClipToBody();

            // Aerofólio na ponta do teto, saindo um pouco para trás da tampa: quina viva, sem
            // arredondado.
            p.Poly(Band, 0.3f, 1.364f, 0.315f, 1.402f, 0.48f, 1.402f, 0.48f, 1.383f, 0.36f, 1.371f);
            p.Rect(BlackLight, 0.3f, 1.364f, 0.36f, 1.364f + px);

            // Para-choques pretos de plástico, envolvendo até as caixas de roda.
            p.Poly(Black, 0.003f, 0.437f, 0.003f, 0.59f, 0.02f, 0.601f, 0.34f, 0.601f, 0.31f, 0.47f,
                0.27f, 0.423f, 0.25f, 0.375f, 0.235f, 0.30f, 0.2f, 0.346f, 0.07f, 0.346f);
            p.Rect(BlackLight, 0.02f, 0.601f - px, 0.34f, 0.601f);
            p.Poly(Black, 3.15f, 0.554f, 3.567f, 0.554f, 3.567f, 0.416f, 3.55f, 0.312f, 3.52f, 0.25f,
                3.3f, 0.226f, 3.215f, 0.22f, 3.215f, 0.28f, 3.20f, 0.375f, 3.17f, 0.44f);
            p.Rect(BlackLight, 3.15f, 0.554f - px, 3.567f, 0.554f);

            // Ponteira do escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.06f, 0.265f, 0.2f, 0.302f);
            p.Rect(Black, 0.06f, 0.265f, 0.06f + px, 0.302f);
        }
    }
}
