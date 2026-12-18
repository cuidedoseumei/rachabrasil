using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Civiczão Si: o Civic sedã de oitava geração de 2007, com a cabine bem para a frente, o
    /// para-brisa enorme e deitado que começa quase no bico, o teto em arco, o porta-malas curto e
    /// alto com o aerofólio do kit Si, a saia lateral funda, o lábio preto, o emblema Si e os faróis
    /// puxados para trás. Medidas da ficha de fábrica: 4,50 m de comprimento, 2,70 m de entre-eixos, 1,43 m de altura.
    /// </summary>
    internal static class CiviczaoSiArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "civiczao_si",
                inspiration = "Honda Civic Si 2.0 i-VTEC 2007 (oitava geração, sedã)",
                widthM = 1.75f,
                heightM = 1.43f,
                wheelbaseM = 2.70f,
                rearOverhangM = 0.85f,
                frontOverhangM = 0.95f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.MultiSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.95f;   // 4,50
            float px = p.Pixel;

            // Lataria em arco de uma peça só: o capô continua a linha do para-brisa até o bico.
            p.Poly(c.Base,
                0.15f, 0.28f, 0.04f, 0.35f, 0.02f, 0.55f, 0.03f, 0.68f, 0.06f, 0.80f, 0.08f, 0.92f,
                0.12f, 0.97f, 0.42f, 1.00f, 0.50f, 1.02f, 0.75f, 1.20f, 1.00f, 1.33f, 1.30f, 1.41f,
                1.70f, 1.44f, 2.05f, 1.43f, 2.35f, 1.39f, 3.50f, 0.92f, 3.90f, 0.81f, 4.25f, 0.70f,
                4.40f, 0.63f, 4.47f, 0.57f, length, 0.48f, 4.48f, 0.38f, 4.40f, 0.30f, 4.20f, 0.24f,
                1.00f, 0.22f, 0.40f, 0.25f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.80f, length, 0.92f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.50f);
            p.TopLight(c.Lighter, 0.76f);

            p.Poly(K.Glass, 0.51f, 1.02f, 0.98f, 1.32f, 1.03f, 1.30f, 0.59f, 1.02f);

            // Moldura preta, com o triângulo preto na frente da porta onde fica o retrovisor.
            p.Poly(K.Black, 0.95f, 1.00f, 1.05f, 1.15f, 1.25f, 1.30f, 1.45f, 1.37f, 2.10f, 1.39f,
                2.28f, 1.37f, 3.36f, 0.93f);
            K.Pane(p, 1.02f, 1.98f, 0.99f, 1.36f, 0.07f, 0f, 0.36f);
            K.Pane(p, 2.08f, 3.00f, 0.96f, 1.355f, 0.07f, 0.64f);
            // Vidrinho fixo atrás da porta de trás, separado por um filete preto.
            p.Rect(K.Black, 1.17f, 0.99f, 1.17f + 2 * px, 1.25f);
            p.Poly(K.GlassMid, 3.50f, 0.92f, 2.37f, 1.39f, 2.32f, 1.39f, 3.43f, 0.92f); // para-brisa

            K.Door(p, c, 1.30f, 2.03f, 0.27f, 0.99f);
            K.Door(p, c, 2.03f, 3.30f, 0.27f, 0.95f);
            K.Handle(p, c, 1.40f, 0.86f, c.Lighter);
            K.Handle(p, c, 2.15f, 0.85f, c.Lighter);
            K.Mirror(p, c.Base, 3.14f, 0.94f);

            p.Line(c.Darker, 0.90f, 0.63f, 3.25f, 0.58f);
            // Saia lateral funda do kit Si.
            p.Rect(c.Dark, 1.15f, 0.22f, 3.18f, 0.32f);
            p.Rect(c.Darker, 1.15f, 0.32f, 3.18f, 0.32f + px);
            p.Line(c.Darker, 0.03f, 0.64f, 0.44f, 0.65f);
            p.Line(c.Darker, 4.02f, 0.56f, length, 0.54f);
            // Emblema "Si" (fundo cromado, letras vermelhas) no para-lama dianteiro.
            p.Rect(K.Chrome, 3.38f, 0.66f, 3.50f, 0.70f);
            p.Rect(new Color32(200, 24, 28, 255), 3.40f, 0.67f, 3.48f, 0.69f);

            K.Wells(p, 0.37f, 0.38f, 0.38f, 0.31f);

            p.Poly(K.LampRed, 0.05f, 0.76f, 0.08f, 0.93f, 0.34f, 0.97f, 0.40f, 0.90f, 0.30f, 0.80f);
            p.Rect(K.LampClear, 0.10f, 0.85f, 0.26f, 0.875f);
            p.Poly(K.LampClear, 3.98f, 0.79f, 4.25f, 0.71f, 4.40f, 0.645f, 4.45f, 0.58f, 4.30f, 0.60f,
                4.10f, 0.66f, 3.99f, 0.71f);
            p.Poly(K.LampAmber, 4.30f, 0.60f, 4.45f, 0.58f, 4.44f, 0.62f, 4.32f, 0.63f);
            p.Poly(K.GlassMid, 4.00f, 0.79f, 4.06f, 0.77f, 4.07f, 0.71f, 4.02f, 0.73f);

            p.ClipToBody();

            // Lábio do kit embaixo do para-choque dianteiro.
            p.Poly(K.BlackLight, 3.95f, 0.22f, 4.40f, 0.26f, 4.47f, 0.30f, 4.40f, 0.31f, 3.95f, 0.26f);

            // Aerofólio do kit Si, largo e alto, sobre dois pés pretos.
            p.Rect(K.Black, 0.12f, 0.99f, 0.15f, 1.08f);
            p.Rect(K.Black, 0.36f, 1.00f, 0.39f, 1.08f);
            p.Poly(c.Base, 0.03f, 1.08f, 0.04f, 1.12f, 0.44f, 1.13f, 0.47f, 1.08f);
            p.Rect(c.Lighter, 0.04f, 1.13f - px, 0.44f, 1.13f);
            K.Exhaust(p, 0.04f, 0.26f, 0.24f, 0.31f);
        }
    }
}
