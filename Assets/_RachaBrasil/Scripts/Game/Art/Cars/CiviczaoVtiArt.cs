using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Civiczão VTi: o hatch de 3 portas de 1994. A forma foi traçada numa vista de lado sem
    /// perspectiva: para-choque traseiro saltado, tampa deitada com o vidro traseiro até o aerofólio
    /// na ponta do teto, teto comprido e baixo, para-brisa deitado e o capô longo caindo até os faróis
    /// estreitos. Para-choques e retrovisor da cor do carro, friso escuro na lateral, letreiro "VTEC"
    /// atrás da porta, como nas fotos, e rodas de raios cruzados da vista de lado. Medidas: 2,57 m de
    /// entre-eixos e 1,35 m de altura da ficha; o comprimento ficou o do traçado, 4,00 m.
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
                rearOverhangM = 0.684f,
                frontOverhangM = 0.741f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.CivicLattice
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,684
            float front = p.FrontAxleX; // 3,254
            float length = front + 0.741f;
            float px = p.Pixel;

            // Lataria: para-choque traseiro saltado, tampa deitada até o aerofólio na ponta do teto,
            // teto comprido descendo devagar, para-brisa deitado e o capô longo caindo até o bico.
            p.Poly(c.Base,
                0.17f, 0.21f, 0.057f, 0.26f, 0.053f, 0.34f, 0.043f, 0.38f, 0.014f, 0.42f, 0f, 0.46f,
                0f, 0.54f, 0.014f, 0.58f, 0.04f, 0.605f, 0.082f, 0.625f, 0.078f, 0.66f, 0.071f, 0.74f,
                0.074f, 0.82f, 0.082f, 0.86f, 0.096f, 0.9f, 0.131f, 0.94f, 0.156f, 0.98f, 0.199f, 1.02f,
                0.234f, 1.06f, 0.273f, 1.1f, 0.315f, 1.14f, 0.358f, 1.18f, 0.4f, 1.22f, 0.45f, 1.265f,
                0.5f, 1.29f, 0.6f, 1.301f, 0.72f, 1.315f, 0.84f, 1.326f, 0.96f, 1.337f, 1.08f, 1.344f,
                1.2f, 1.351f, 1.32f, 1.354f, 1.68f, 1.354f, 1.8f, 1.347f, 1.92f, 1.337f, 2.04f, 1.319f,
                2.1f, 1.308f, 2.16f, 1.291f, 2.22f, 1.266f, 2.28f, 1.234f, 2.34f, 1.202f, 2.4f, 1.17f,
                2.46f, 1.138f, 2.52f, 1.103f, 2.58f, 1.071f, 2.64f, 1.039f, 2.7f, 1.003f, 2.76f, 0.968f,
                2.82f, 0.935f, 2.88f, 0.915f, 2.94f, 0.904f, 3f, 0.894f, 3.06f, 0.89f, 3.12f, 0.876f,
                3.18f, 0.869f, 3.24f, 0.858f, 3.3f, 0.847f, 3.36f, 0.837f, 3.42f, 0.823f, 3.48f, 0.808f,
                3.54f, 0.794f, 3.6f, 0.777f, 3.66f, 0.755f, 3.72f, 0.734f, 3.78f, 0.706f, 3.84f, 0.67f,
                3.9f, 0.61f, 3.94f, 0.56f, 3.975f, 0.52f, 3.995f, 0.46f, 3.995f, 0.4f, 3.967f, 0.34f,
                3.96f, 0.26f, 3.952f, 0.22f, 3.92f, 0.18f, 3.6f, 0.175f, 1f, 0.18f, 0.4f, 0.2f);
            p.SealBody();

            // Luz: a lateral arredondada pega o céu logo abaixo da linha dos vidros e escurece
            // para baixo do friso.
            p.Rect(c.Light, 0f, 0.78f, length, 0.87f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.5f);
            p.TopLight(c.Lighter, 0.7f);

            // Vidro traseiro deitado, visto de lado como uma faixa escura sob o aerofólio.
            p.Poly(Glass, 0.115f, 0.93f, 0.37f, 1.195f, 0.455f, 1.195f, 0.285f, 0.93f);
            p.Poly(GlassMid, 0.3f, 1.12f, 0.37f, 1.195f, 0.455f, 1.195f, 0.41f, 1.12f);

            // Moldura preta dos vidros: vigia lateral grande com o canto de trás arredondado, coluna
            // do meio preta e o vidro da porta subindo até a coluna do para-brisa.
            p.Poly(Black, 0.59f, 0.95f, 0.59f, 1.23f, 0.62f, 1.275f, 0.67f, 1.293f, 2.02f, 1.3f,
                2.07f, 1.28f, 2.52f, 0.865f, 2.5f, 0.85f, 1.4f, 0.87f, 0.65f, 0.935f);
            p.Poly(Glass, 0.617f, 0.955f, 0.617f, 1.225f, 0.65f, 1.258f, 1.383f, 1.258f, 1.383f, 0.897f);
            p.Poly(Glass, 1.517f, 0.89f, 1.517f, 1.275f, 2.017f, 1.275f, 2.467f, 0.89f);
            p.Poly(GlassMid, 0.617f, 1.19f, 0.617f, 1.225f, 0.65f, 1.258f, 1.383f, 1.258f, 1.383f, 1.19f);
            p.Poly(GlassMid, 1.517f, 1.19f, 1.517f, 1.275f, 2.017f, 1.275f, 2.115f, 1.19f);
            p.Poly(GlassLight, 0.84f, 0.935f, 0.95f, 1.258f, 1f, 1.258f, 0.89f, 0.93f);
            p.Poly(GlassLight, 1.74f, 0.89f, 1.86f, 1.275f, 1.91f, 1.275f, 1.79f, 0.89f);
            p.Poly(GlassMid, 2.17f, 1.28f, 2.28f, 1.234f, 2.46f, 1.138f, 2.64f, 1.039f, 2.8f, 0.945f,
                2.74f, 0.9f, 2.717f, 0.883f); // para-brisa

            // Grade preta do pé do para-brisa.
            p.Poly(Black, 2.72f, 0.885f, 2.8f, 0.945f, 2.96f, 0.905f, 2.95f, 0.89f);

            // Retrovisor da cor do carro preso na quina do vidro da porta.
            p.Poly(Black, 2.36f, 0.88f, 2.46f, 0.88f, 2.46f, 0.99f, 2.38f, 1f);
            p.Poly(c.Base, 2.42f, 0.855f, 2.62f, 0.85f, 2.645f, 0.93f, 2.6f, 0.995f, 2.44f, 1f);
            p.Rect(c.Lighter, 2.45f, 0.99f - px, 2.6f, 0.99f);
            p.Rect(c.Dark, 2.42f, 0.855f, 2.62f, 0.855f + px);

            // Recortes da porta e maçaneta embutida perto da borda de trás.
            p.Rect(c.Darker, 1.47f, 0.27f, 1.47f + px, 0.87f);
            p.Rect(c.Darker, 2.775f, 0.27f, 2.775f + px, 0.842f);
            p.Rect(Black, 1.55f, 0.735f, 1.75f, 0.8f);
            p.Rect(BlackLight, 1.57f, 0.75f, 1.73f, 0.785f);

            // Friso escuro correndo das portas até o para-lama, letreiro "VTEC" atrás da porta e a
            // lanterninha lateral âmbar no para-lama dianteiro.
            p.Rect(Trim, 1f, 0.475f, 2.98f, 0.508f);
            p.Rect(BlackLight, 1f, 0.475f, 2.98f, 0.475f + px);
            p.Rect(Letter, 1.13f, 0.445f, 1.4f, 0.462f);
            p.Rect(LampAmber, 2.817f, 0.567f, 2.892f, 0.592f);

            // Soleira escura entre as rodas e lábio preto embaixo do para-choque dianteiro.
            p.Rect(Black, 0.9f, 0f, 3f, 0.25f);
            p.Rect(c.Darker, 0.9f, 0.25f, 3f, 0.25f + px);
            p.Poly(Black, 3.617f, 0.175f, 3.617f, 0.225f, 3.958f, 0.225f, 3.94f, 0.175f);

            // Emendas dos para-choques da cor do carro.
            p.Line(c.Darker, 0.08f, 0.625f, 0.37f, 0.633f);
            p.Line(c.Darker, 3.62f, 0.56f, 3.96f, 0.53f);

            // Caixas de roda redondas e justas no pneu.
            p.Ellipse(Well, rear, 0.298f, 0.33f, 0.335f);
            p.Ellipse(Well, front, 0.298f, 0.33f, 0.335f);

            // Lanterna traseira enrolando no canto: vermelha com o pisca âmbar na ponta da lateral.
            p.Poly(LampRed, 0.075f, 0.683f, 0.075f, 0.842f, 0.22f, 0.842f, 0.22f, 0.683f);
            p.Poly(LampAmber, 0.22f, 0.683f, 0.22f, 0.842f, 0.25f, 0.842f, 0.292f, 0.8f, 0.292f, 0.72f,
                0.26f, 0.683f);
            p.Rect(c.Darker, 0.075f, 0.683f - px, 0.26f, 0.683f);

            // Farol estreito acompanhando a queda do capô, com o pisca âmbar na ponta de trás, e as
            // fendas no canto do para-choque.
            p.Poly(LampClear, 3.667f, 0.62f, 3.7f, 0.65f, 3.87f, 0.645f, 3.9f, 0.6f, 3.88f, 0.542f,
                3.69f, 0.545f);
            p.Poly(LampAmber, 3.667f, 0.62f, 3.7f, 0.65f, 3.72f, 0.65f, 3.72f, 0.545f, 3.69f, 0.545f);
            p.Rect(GlassMid, 3.74f, 0.555f, 3.86f, 0.565f);
            p.Rect(Black, 3.9f, 0.33f, 3.94f, 0.345f);
            p.Rect(Black, 3.9f, 0.365f, 3.94f, 0.38f);
            p.Rect(Black, 3.9f, 0.4f, 3.94f, 0.415f);

            p.ClipToBody();

            // Aerofólio da cor do carro na ponta do teto, sobre o vidro traseiro.
            p.Poly(c.Base, 0.335f, 1.272f, 0.355f, 1.292f, 0.5f, 1.295f, 0.47f, 1.24f, 0.435f, 1.195f,
                0.4f, 1.215f);
            p.Line(c.Darker, 0.335f, 1.272f, 0.435f, 1.195f);
            p.Rect(c.Lighter, 0.355f, 1.292f - px, 0.5f, 1.292f);

            // Ponteira do escapamento aparecendo por baixo do para-choque.
            p.Rect(Chrome, 0.058f, 0.242f, 0.167f, 0.292f);
            p.Rect(Black, 0.058f, 0.242f, 0.058f + px, 0.292f);
        }
    }
}
