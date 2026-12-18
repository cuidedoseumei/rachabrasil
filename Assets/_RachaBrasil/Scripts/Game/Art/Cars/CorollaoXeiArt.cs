using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Corollão XEi: o Corolla sedã de nona geração, com a cabine alta, o teto arredondado, o
    /// porta-malas alto, o friso de proteção na cor do carro e os faróis grandes subindo pelo
    /// para-lama. Medidas da ficha de fábrica: 4,53 m de comprimento, 2,60 m de entre-eixos,
    /// 1,48 m de altura.
    /// </summary>
    internal static class CorollaoXeiArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "corollao_xei",
                inspiration = "Toyota Corolla XEi 1.8 16V 2008 (nona geração, sedã)",
                widthM = 1.71f,
                heightM = 1.48f,
                wheelbaseM = 2.60f,
                rearOverhangM = 1.01f,
                frontOverhangM = 0.92f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Orbital
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.92f;   // 4,53
            float px = p.Pixel;

            // Lataria: porta-malas alto, cabine alta e arredondada, capô curto e redondo.
            p.Poly(c.Base,
                0.18f, 0.29f, 0.05f, 0.36f, 0.03f, 0.55f, 0.04f, 0.70f, 0.07f, 0.85f, 0.10f, 0.98f,
                0.14f, 1.01f, 0.50f, 1.05f, 0.60f, 1.07f, 0.90f, 1.27f, 1.20f, 1.42f, 1.50f, 1.47f,
                2.30f, 1.48f, 2.60f, 1.44f, 2.75f, 1.38f, 3.45f, 0.99f, 3.90f, 0.92f, 4.25f, 0.83f,
                4.43f, 0.74f, 4.51f, 0.62f, length, 0.50f, 4.50f, 0.38f, 4.40f, 0.31f, 4.20f, 0.26f,
                1.20f, 0.24f, 0.45f, 0.27f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.84f, length, 0.97f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.52f);
            p.TopLight(c.Lighter, 0.80f);

            // Vigia traseira vista de lado.
            p.Poly(K.Glass, 0.61f, 1.07f, 1.17f, 1.41f, 1.22f, 1.39f, 0.69f, 1.07f);

            // Moldura preta, vidros das portas e coluna do meio.
            p.Poly(K.Black, 1.08f, 1.03f, 1.22f, 1.27f, 1.40f, 1.40f, 1.60f, 1.44f, 2.30f, 1.45f,
                2.58f, 1.41f, 3.32f, 1.00f);
            K.Pane(p, 1.14f, 2.08f, 1.03f, 1.42f, 0.07f, 0f, 0.34f);
            K.Pane(p, 2.17f, 3.22f, 1.00f, 1.42f, 0.07f, 0.62f);
            p.Poly(K.GlassMid, 3.45f, 0.99f, 2.77f, 1.38f, 2.72f, 1.38f, 3.38f, 0.99f); // para-brisa

            // Portas, maçanetas, retrovisor e o friso de proteção na cor do carro.
            K.Door(p, c, 1.35f, 2.12f, 0.27f, 1.02f);
            K.Door(p, c, 2.12f, 3.36f, 0.27f, 1.00f);
            K.Handle(p, c, 1.45f, 0.88f, c.Lighter);
            K.Handle(p, c, 2.25f, 0.87f, c.Lighter);
            K.Mirror(p, c.Base, 3.18f, 1.00f);
            p.Rect(c.Dark, 1.38f, 0.47f, 3.30f, 0.52f);
            p.Rect(c.Lighter, 1.38f, 0.52f - px, 3.30f, 0.52f);

            p.Rect(c.Dark, 0.45f, 0.24f, 4.20f, 0.28f);
            p.Line(c.Darker, 0.03f, 0.66f, 0.46f, 0.67f);
            p.Line(c.Darker, 4.05f, 0.62f, length, 0.60f);

            K.Wells(p, 0.37f, 0.38f, 0.38f, 0.31f);

            // Lanterna alta enrolando na quina e o farol grande subindo pelo para-lama.
            p.Poly(K.LampRed, 0.06f, 0.80f, 0.10f, 0.98f, 0.38f, 1.02f, 0.42f, 0.88f);
            p.Rect(K.LampAmber, 0.08f, 0.84f, 0.20f, 0.89f);
            p.Poly(K.LampClear, 4.02f, 0.90f, 4.25f, 0.83f, 4.43f, 0.74f, 4.48f, 0.68f, 4.22f, 0.74f,
                4.04f, 0.80f);
            p.Poly(K.GlassMid, 4.02f, 0.90f, 4.10f, 0.88f, 4.10f, 0.78f, 4.04f, 0.80f);

            p.ClipToBody();

            K.Exhaust(p, 0.15f, 0.33f, 0.26f, 0.30f);
        }
    }
}
