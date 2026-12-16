using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Civiczão VTi: o hatch de 3 portas de 1994 com o teto comprido e baixo, a tampa traseira
    /// deitada com o aerofólio da cor do carro na ponta do teto, o capô longo e caído e os faróis
    /// estreitos. Para-choques da cor do carro, friso fino na lateral, letreiro "VTEC" atrás da
    /// porta e rodas de liga de cinco raios. Medidas tiradas da foto de perfil e da ficha de
    /// fábrica: 4,07 m de comprimento, 1,35 m de altura, 2,57 m de entre-eixos.
    /// </summary>
    internal static class CiviczaoVtiArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 BlackLight = new Color32(56, 56, 62, 255);
        private static readonly Color32 Trim = new Color32(70, 72, 80, 255);
        private static readonly Color32 Letter = new Color32(196, 200, 208, 255);
        private static readonly Color32 LampRed = new Color32(170, 22, 26, 255);
        private static readonly Color32 LampAmber = new Color32(234, 122, 30, 255);
        private static readonly Color32 LampClear = new Color32(216, 224, 230, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "civiczao_vti",
                inspiration = "Honda Civic VTi 1.6 16V VTEC 1994 (hatch 3 portas)",
                widthM = 1.70f,
                heightM = 1.35f,
                wheelbaseM = 2.57f,
                rearOverhangM = 0.69f,
                frontOverhangM = 0.81f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Alloy5
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,69
            float front = p.FrontAxleX; // 3,26
            float length = front + 0.81f;
            float px = p.Pixel;

            // Lataria: para-choque traseiro saltado, tampa deitada até o aerofólio na ponta do teto,
            // teto comprido descendo devagar, para-brisa deitado e o capô longo caindo até o bico.
            p.Poly(c.Base,
                0.05f, 0.27f, 0f, 0.32f, 0f, 0.57f, 0.015f, 0.60f, 0.055f, 0.62f, 0.07f, 0.70f,
                0.078f, 0.80f, 0.09f, 0.87f, 0.13f, 0.93f, 0.20f, 1.01f, 0.30f, 1.11f, 0.38f, 1.19f,
                0.345f, 1.255f, 0.35f, 1.285f, 0.53f, 1.314f, 0.83f, 1.322f, 1.14f, 1.337f, 1.30f, 1.345f,
                1.60f, 1.345f, 1.80f, 1.327f, 2.00f, 1.305f, 2.12f, 1.285f, 2.20f, 1.23f, 2.36f, 1.146f,
                2.55f, 1.02f, 2.70f, 0.93f, 2.82f, 0.89f, 3.04f, 0.856f, 3.29f, 0.826f, 3.54f, 0.772f,
                3.74f, 0.71f, 3.87f, 0.655f, 3.95f, 0.615f, 4.01f, 0.555f, 4.06f, 0.50f, length, 0.44f,
                4.065f, 0.30f, 4.04f, 0.22f, 3.70f, 0.21f, 0.42f, 0.21f, 0.30f, 0.265f);
            p.SealBody();

            // Luz: a lateral arredondada pega o céu logo abaixo da linha dos vidros e escurece
            // para baixo do friso.
            p.Rect(c.Light, 0f, 0.76f, length, 0.88f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.50f);
            p.TopLight(c.Lighter, 0.70f);

            // Vidro traseiro deitado, visto de lado como uma faixa escura sob o aerofólio.
            p.Poly(Glass, 0.13f, 0.93f, 0.38f, 1.19f, 0.44f, 1.19f, 0.19f, 0.93f);

            // Moldura preta dos vidros: vigia lateral grande, coluna do meio preta e o vidro da
            // porta subindo até a coluna do para-brisa.
            p.Poly(Black, 0.60f, 0.99f, 0.62f, 1.27f, 1.55f, 1.29f, 2.12f, 1.268f, 2.20f, 1.225f,
                2.40f, 1.10f, 2.66f, 0.92f, 1.50f, 0.90f, 0.70f, 0.92f);
            p.Poly(Glass, 0.64f, 1.00f, 0.65f, 1.245f, 1.42f, 1.255f, 1.42f, 0.93f, 0.71f, 0.945f);
            p.Poly(Glass, 1.53f, 0.925f, 1.53f, 1.265f, 2.10f, 1.248f, 2.18f, 1.21f, 2.38f, 1.09f,
                2.59f, 0.935f);
            p.Poly(GlassMid, 0.65f, 1.18f, 0.65f, 1.245f, 1.42f, 1.255f, 1.42f, 1.18f);
            p.Poly(GlassMid, 1.53f, 1.18f, 1.53f, 1.265f, 2.10f, 1.248f, 2.18f, 1.21f, 2.225f, 1.18f);
            p.Poly(GlassLight, 0.86f, 0.94f, 0.98f, 1.25f, 1.03f, 1.25f, 0.91f, 0.94f);
            p.Poly(GlassLight, 1.76f, 0.93f, 1.88f, 1.26f, 1.93f, 1.26f, 1.81f, 0.93f);
            p.Poly(GlassMid, 2.72f, 0.92f, 2.25f, 1.225f, 2.20f, 1.225f, 2.66f, 0.92f); // para-brisa

            // Retrovisor da cor do carro preso na quina do vidro da porta.
            p.Poly(Black, 2.47f, 0.90f, 2.62f, 0.90f, 2.60f, 0.97f, 2.50f, 0.98f);
            p.Poly(c.Base, 2.52f, 0.86f, 2.66f, 0.86f, 2.67f, 0.94f, 2.56f, 0.96f);
            p.Rect(c.Lighter, 2.56f, 0.95f - px, 2.66f, 0.95f);

            // Recortes da porta e maçaneta embutida perto da borda de trás.
            p.Rect(c.Darker, 1.475f, 0.23f, 1.475f + px, 0.91f);
            p.Poly(c.Darker, 2.80f, 0.23f, 2.80f + px, 0.23f, 2.79f + px, 0.89f, 2.79f, 0.89f);
            p.Rect(c.Dark, 1.55f, 0.765f, 1.70f, 0.79f);
            p.Rect(c.Darker, 1.55f, 0.765f, 1.70f, 0.765f + px);

            // Friso fino escuro correndo das portas até o para-lama, letreiro "VTEC" atrás da porta
            // e a lanterninha lateral âmbar no para-lama dianteiro.
            p.Rect(Trim, 1.06f, 0.495f, 2.95f, 0.53f);
            p.Rect(BlackLight, 1.06f, 0.495f, 2.95f, 0.495f + px);
            p.Rect(Letter, 1.13f, 0.44f, 1.40f, 0.46f);
            p.Rect(LampAmber, 2.85f, 0.565f, 2.93f, 0.595f);

            // Soleira escura entre as rodas.
            p.Rect(Black, 0f, 0f, length, 0.245f);
            p.Rect(c.Darker, 0f, 0.245f, length, 0.245f + px);

            // Emendas dos para-choques da cor do carro.
            p.Line(c.Darker, 0f, 0.595f, 0.36f, 0.60f);
            p.Line(c.Darker, 3.64f, 0.53f, length, 0.50f);

            // Caixas de roda redondas e justas no pneu.
            p.Ellipse(Well, rear, 0.30f, 0.35f, 0.34f);
            p.Ellipse(Well, front, 0.30f, 0.35f, 0.30f);

            // Lanterna traseira enrolando no canto: vermelha com o pisca âmbar na ponta da lateral.
            p.Poly(LampRed, 0.072f, 0.70f, 0.080f, 0.84f, 0.24f, 0.835f, 0.24f, 0.70f);
            p.Poly(LampAmber, 0.24f, 0.70f, 0.24f, 0.835f, 0.31f, 0.81f, 0.31f, 0.72f);
            p.Rect(c.Darker, 0.072f, 0.70f - px, 0.31f, 0.70f);

            // Farol estreito acompanhando a queda do capô, com o pisca âmbar embaixo.
            p.Poly(LampClear, 3.74f, 0.64f, 3.94f, 0.585f, 4.00f, 0.535f, 3.78f, 0.56f);
            p.Poly(GlassMid, 3.74f, 0.64f, 3.79f, 0.625f, 3.80f, 0.565f, 3.78f, 0.56f);
            p.Rect(LampAmber, 3.92f, 0.47f, 4.03f, 0.50f);

            p.ClipToBody();

            // Ponteira do escapamento aparecendo por baixo do para-choque.
            p.Rect(Chrome, 0.10f, 0.215f, 0.26f, 0.255f);
            p.Rect(Black, 0.10f, 0.215f, 0.10f + px, 0.255f);
        }
    }
}
