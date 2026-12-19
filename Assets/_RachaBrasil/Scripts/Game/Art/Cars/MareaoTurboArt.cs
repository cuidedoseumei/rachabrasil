using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Mareão Turbo: o Fiat Marea sedã de 2005. A forma foi traçada numa vista de lado sem perspectiva:
    /// traseira curta e alta, vidro traseiro comprido e deitado, teto arredondado, para-brisa deitado e
    /// o capô descendo até o bico baixo. Nos vidros, o quebra-vento fixo da porta traseira com a barrinha
    /// preta e a coluna do meio preta. Como nas fotos: lanterna em gota da reestilização brasileira
    /// dobrando a quina, para-choques da cor do carro com o friso preto na ponta, friso de proteção nas
    /// portas, saia lateral, retrovisor e maçanetas da cor do carro, tampa do tanque redonda, farol de
    /// neblina redondo e as rodas de 5 raios com vinco. Medidas: 2,54 m de entre-eixos e 1,43 m de altura da
    /// ficha; o comprimento ficou o do traçado, 4,20 m.
    /// </summary>
    internal static class MareaoTurboArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 ChromeDark = new Color32(150, 154, 162, 255);
        private static readonly Color32 Chrome = new Color32(206, 210, 214, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 LampRed = new Color32(160, 22, 26, 255);
        private static readonly Color32 LampRedDark = new Color32(96, 14, 18, 255);
        private static readonly Color32 LampRedLight = new Color32(232, 90, 90, 255);
        private static readonly Color32 LampClear = new Color32(216, 224, 230, 255);
        private static readonly Color32 LampSmoke = new Color32(120, 124, 132, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "mareao_turbo",
                inspiration = "Fiat Marea Turbo 2.0 20V 2005 (sedã)",
                widthM = 1.74f,
                heightM = 1.43f,
                wheelbaseM = 2.54f,
                rearOverhangM = 0.88f,
                frontOverhangM = 0.779f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.MareaFiveSplit
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,88
            float front = p.FrontAxleX; // 3,42
            float length = front + 0.779f;
            float px = p.Pixel;

            // Lataria: para-choque traseiro arredondado, traseira curta, vidro traseiro comprido, teto
            // arredondado, para-brisa deitado e o capô descendo até o bico baixo.
            p.Poly(c.Base,
                0.55f, 0.186f, 0.55f, 0.29f, 0.3f, 0.31f, 0.12f, 0.316f, 0.07f, 0.331f, 0.06f, 0.373f,
                0.04f, 0.414f, 0.024f, 0.455f, 0.012f, 0.497f, 0.007f, 0.538f, 0.01f, 0.58f, 0.02f, 0.621f,
                0.05f, 0.642f, 0.066f, 0.662f, 0.066f, 0.869f, 0.073f, 0.911f, 0.08f, 0.952f, 0.09f, 0.994f,
                0.108f, 1.025f, 0.13f, 1.041f, 0.24f, 1.059f, 0.36f, 1.069f, 0.48f, 1.081f, 0.54f, 1.117f,
                0.6f, 1.152f, 0.66f, 1.185f, 0.72f, 1.217f, 0.78f, 1.246f, 0.84f, 1.278f, 0.9f, 1.311f,
                0.96f, 1.336f, 1.02f, 1.365f, 1.08f, 1.38f, 1.14f, 1.39f, 1.2f, 1.401f, 1.32f, 1.412f,
                1.44f, 1.419f, 1.56f, 1.426f, 1.8f, 1.429f, 1.98f, 1.422f, 2.1f, 1.419f, 2.16f, 1.412f,
                2.22f, 1.404f, 2.34f, 1.392f, 2.4f, 1.376f, 2.46f, 1.358f, 2.52f, 1.332f, 2.58f, 1.3f,
                2.64f, 1.268f, 2.7f, 1.235f, 2.76f, 1.203f, 2.82f, 1.163f, 2.88f, 1.131f, 2.94f, 1.095f,
                3f, 1.059f, 3.06f, 1.019f, 3.18f, 0.983f, 3.3f, 0.962f, 3.42f, 0.944f, 3.54f, 0.918f,
                3.66f, 0.889f, 3.78f, 0.857f, 3.84f, 0.835f, 3.9f, 0.814f, 3.96f, 0.786f, 4.02f, 0.752f,
                4.08f, 0.706f, 4.12f, 0.642f, 4.125f, 0.58f, 4.19f, 0.538f, 4.199f, 0.455f, 4.16f, 0.414f,
                4.151f, 0.373f, 4.168f, 0.29f, 4.14f, 0.259f, 4f, 0.248f, 3.75f, 0.248f, 3.65f, 0.186f);
            p.SealBody();

            // Luz: o ombro acima do vinco pega o céu e a parte de baixo escurece.
            p.Rect(c.Light, 0f, 0.89f, length, 0.983f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.497f);
            p.TopLight(c.Lighter, 0.828f);

            // Vidro traseiro comprido e deitado, visto de lado como uma faixa junto ao teto.
            p.Poly(GlassMid, 0.48f, 1.081f, 0.54f, 1.117f, 1f, 1.356f, 1.06f, 1.371f, 1.04f, 1.345f,
                0.56f, 1.092f);

            // Moldura preta dos vidros: quebra-vento fixo e vidro da porta de trás, coluna do meio e
            // vidro da porta da frente até o pé do para-brisa.
            p.Poly(Black, 0.905f, 0.952f, 0.95f, 1.066f, 1f, 1.128f, 1.1f, 1.221f, 1.25f, 1.356f,
                1.4f, 1.382f, 2.4f, 1.382f, 2.47f, 1.335f, 2.97f, 0.931f, 2.9f, 0.921f, 1.9f, 0.952f,
                0.95f, 0.983f);
            p.Poly(Glass, 0.96f, 0.985f, 1f, 1.097f, 1.1f, 1.211f, 1.25f, 1.34f, 1.3f, 1.351f,
                1.3f, 0.98f);
            p.Poly(Glass, 1.333f, 0.978f, 1.333f, 1.361f, 1.833f, 1.361f, 1.85f, 0.968f);
            p.Poly(Glass, 1.99f, 0.963f, 1.975f, 1.361f, 2.4f, 1.361f, 2.9f, 0.937f);
            p.Poly(GlassMid, 1.22f, 1.283f, 1.25f, 1.34f, 1.3f, 1.351f, 1.3f, 1.283f);
            p.Poly(GlassMid, 1.333f, 1.283f, 1.333f, 1.361f, 1.833f, 1.361f, 1.836f, 1.283f);
            p.Poly(GlassMid, 1.978f, 1.283f, 1.975f, 1.361f, 2.4f, 1.361f, 2.5f, 1.283f);
            p.Poly(GlassLight, 1.52f, 0.973f, 1.65f, 1.356f, 1.7f, 1.356f, 1.57f, 0.973f);
            p.Poly(GlassLight, 2.25f, 0.952f, 2.4f, 1.356f, 2.45f, 1.345f, 2.3f, 0.95f);
            p.Poly(GlassMid, 2.4f, 1.392f, 2.52f, 1.332f, 2.7f, 1.235f, 2.88f, 1.131f, 3f, 1.059f,
                3.06f, 1.025f, 3f, 1.009f, 2.75f, 1.17f, 2.47f, 1.345f); // para-brisa

            // Grade preta no pé do para-brisa com a palheta.
            p.Poly(Black, 3f, 1.009f, 3.06f, 1.025f, 3.18f, 0.988f, 3.18f, 0.978f, 3.03f, 0.999f);

            // Retrovisor da cor do carro com a base preta no canto do vidro.
            p.Poly(Black, 2.8f, 0.911f, 2.97f, 0.911f, 2.85f, 0.983f);
            p.Poly(c.Base, 2.717f, 0.942f, 2.717f, 1.025f, 2.75f, 1.053f, 2.86f, 1.053f, 2.885f, 0.994f,
                2.86f, 0.937f);
            p.Rect(c.Dark, 2.717f, 0.937f, 2.735f, 1.035f);
            p.Rect(c.Lighter, 2.76f, 1.053f - px, 2.85f, 1.053f);

            // Recortes das portas: a de trás contornando a caixa de roda, a emenda do meio e a da frente.
            p.Line(c.Darker, 0.908f, 0.949f, 0.917f, 0.807f);
            p.Line(c.Darker, 0.917f, 0.807f, 0.98f, 0.724f);
            p.Line(c.Darker, 0.98f, 0.724f, 1.1f, 0.603f);
            p.Line(c.Darker, 1.1f, 0.603f, 1.217f, 0.466f);
            p.Line(c.Darker, 1.217f, 0.466f, 1.275f, 0.396f);
            p.Line(c.Darker, 1.275f, 0.396f, 1.3f, 0.31f);
            p.Rect(c.Darker, 1.3f, 0.31f, 2.992f, 0.31f + px);
            p.Line(c.Darker, 1.958f, 0.963f, 1.975f, 0.31f);
            p.Line(c.Darker, 2.97f, 0.931f, 2.992f, 0.88f);
            p.Line(c.Darker, 2.992f, 0.88f, 2.992f, 0.31f);

            // Maçanetas de puxar da cor do carro com o rebaixo embaixo.
            p.Ellipse(c.Darker, 1.12f, 0.823f, 0.05f, 0.025f);
            p.Rect(c.Dark, 1f, 0.828f, 1.217f, 0.857f);
            p.Rect(c.Lighter, 1f, 0.857f - px, 1.217f, 0.857f);
            p.Ellipse(c.Darker, 2.13f, 0.778f, 0.05f, 0.025f);
            p.Rect(c.Dark, 2.008f, 0.785f, 2.225f, 0.82f);
            p.Rect(c.Lighter, 2.008f, 0.82f - px, 2.225f, 0.82f);

            // Tampa do tanque redonda.
            p.Ellipse(c.Dark, 0.642f, 0.776f, 0.08f, 0.08f);
            p.Ellipse(c.Base, 0.642f, 0.776f, 0.08f - px, 0.08f - px);

            // Friso de proteção nas portas e a saia lateral.
            p.Poly(c.Dark, 1.275f, 0.517f, 2.958f, 0.512f, 2.958f, 0.468f, 1.275f, 0.473f);
            p.Rect(c.Light, 1.29f, 0.514f - px, 2.95f, 0.514f);
            p.Rect(c.Dark, 1.217f, 0f, 3.1f, 0.293f);
            p.Rect(c.Darker, 1.217f, 0.293f, 3.1f, 0.293f + px);

            // Para-choques da cor do carro: emendas, o friso preto na ponta, o refletor traseiro, o
            // farol de neblina e os lábios de baixo.
            p.Line(c.Darker, 0.05f, 0.631f, 0.58f, 0.631f);
            p.Rect(Black, 0f, 0.526f, 0.275f, 0.561f);
            p.Rect(LampRed, 0.02f, 0.457f, 0.06f, 0.483f);
            p.Rect(c.Dark, 0f, 0.29f, 0.55f, 0.362f);
            p.Line(c.Darker, 3.667f, 0.569f, 4.15f, 0.569f);
            p.Rect(Black, 3.967f, 0.474f, 4.199f, 0.509f);
            p.Ellipse(Black, 4.1f, 0.396f, 0.05f, 0.05f);
            p.Ellipse(LampSmoke, 4.1f, 0.396f, 0.05f - px, 0.05f - px);
            p.Rect(c.Darker, 3.75f, 0.228f, length, 0.31f);

            // Pisca lateral fumê no para-lama.
            p.Ellipse(LampSmoke, 3.125f, 0.771f, 0.058f, 0.014f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.3075f, 0.37f, 0.33f);
            p.Ellipse(Well, front, 0.3075f, 0.37f, 0.33f);

            // Lanterna em gota dobrando a quina e o farol caído.
            p.Poly(LampRedDark, 0.066f, 0.75f, 0.066f, 0.911f, 0.09f, 0.94f, 0.14f, 0.94f, 0.2f, 0.895f,
                0.235f, 0.838f, 0.205f, 0.785f, 0.13f, 0.745f);
            p.Poly(LampRed, 0.075f, 0.766f, 0.075f, 0.906f, 0.095f, 0.926f, 0.14f, 0.926f, 0.19f, 0.89f,
                0.22f, 0.838f, 0.195f, 0.797f, 0.13f, 0.761f);
            p.Poly(LampRedLight, 0.09f, 0.89f, 0.1f, 0.916f, 0.14f, 0.916f, 0.17f, 0.895f, 0.12f, 0.89f);
            p.Poly(LampClear, 3.99f, 0.585f, 3.985f, 0.662f, 4.02f, 0.683f, 4.12f, 0.647f, 4.125f, 0.585f);
            p.Line(Black, 3.985f, 0.683f, 4.12f, 0.652f);
            p.Rect(GlassMid, 4.01f, 0.611f, 4.1f, 0.621f);

            p.ClipToBody();

            // Ponteira do escapamento saindo por baixo do para-choque.
            p.Rect(Chrome, 0.083f, 0.233f, 0.217f, 0.285f);
            p.Rect(ChromeDark, 0.083f, 0.233f, 0.217f, 0.246f);
            p.Rect(Black, 0.083f, 0.233f, 0.083f + px, 0.285f);
        }
    }
}
