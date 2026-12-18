using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Corsinha GSi: o Corsa de 3 portas de 1995, todo em curva, com a traseira redonda quase em pé,
    /// o teto em arco, o vidro traseiro lateral em gota, o capô curto e redondo e a GSi com
    /// para-choques e saias na cor do carro e o aerofólio na tampa. Medidas da ficha de fábrica:
    /// 3,73 m de comprimento, 2,443 m de entre-eixos, 1,42 m de altura.
    /// </summary>
    internal static class CorsinhaGsiArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "corsinha_gsi",
                inspiration = "Chevrolet Corsa GSi 1.6 16V 1995 (hatch 3 portas)",
                widthM = 1.61f,
                heightM = 1.42f,
                wheelbaseM = 2.443f,
                rearOverhangM = 0.58f,
                frontOverhangM = 0.71f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Alloy5
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.71f;   // 3,73
            float px = p.Pixel;

            // Lataria em bolha: traseira redonda, teto em arco, para-brisa deitado e capô redondo.
            p.Poly(c.Base,
                0.04f, 0.30f, 0.02f, 0.84f, 0.05f, 1.00f, 0.12f, 1.15f, 0.26f, 1.30f, 0.46f, 1.39f,
                0.80f, 1.42f, 1.70f, 1.42f, 1.92f, 1.38f, 2.66f, 0.93f, 2.80f, 0.89f, 3.36f, 0.81f,
                3.58f, 0.73f, 3.69f, 0.60f, length, 0.46f, 3.70f, 0.32f, 3.58f, 0.24f, 0.16f, 0.24f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.80f, length, 0.93f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.46f);
            p.TopLight(c.Lighter, 0.72f);

            // Vidros: traseiro lateral em gota, coluna grossa e o vidro da porta.
            p.Poly(K.Black, 0.30f, 0.96f, 0.30f, 1.18f, 0.48f, 1.34f, 0.82f, 1.38f, 1.72f, 1.38f,
                1.90f, 1.33f, 2.56f, 0.94f);
            p.Poly(K.Glass, 0.40f, 0.98f, 0.42f, 1.17f, 0.56f, 1.30f, 0.84f, 1.34f, 1.08f, 1.34f,
                1.08f, 0.98f);
            p.Poly(K.GlassMid, 0.50f, 1.26f, 0.56f, 1.30f, 0.84f, 1.34f, 1.08f, 1.34f, 1.08f, 1.26f);
            K.Pane(p, 1.18f, 2.50f, 0.96f, 1.34f, 0.07f, 0.58f);
            p.Poly(K.GlassMid, 2.66f, 0.92f, 1.96f, 1.40f, 1.92f, 1.40f, 2.60f, 0.92f); // para-brisa

            // Porta, maçaneta e retrovisor na cor do carro.
            K.Door(p, c, 1.14f, 2.62f, 0.30f, 0.96f);
            K.Handle(p, c, 1.22f, 0.84f, K.Black);
            K.Mirror(p, c.Base, 2.46f, 0.94f);

            // Friso fino de proteção e a saia da GSi.
            p.Rect(K.Black, 0.08f, 0.56f, 3.65f, 0.60f);
            p.Rect(c.Dark, 0.36f, 0.24f, 3.20f, 0.32f);
            p.Rect(c.Lighter, 0.36f, 0.32f, 3.20f, 0.32f + px);

            K.Wells(p, 0.35f, 0.37f, 0.38f, 0.29f);

            // Lanterna traseira alta e o farol redondo-oval no bico.
            p.Rect(K.LampRed, 0.02f, 0.66f, 0.10f, 0.88f);
            p.Rect(K.LampAmber, 0.02f, 0.62f, 0.08f, 0.66f);
            p.Ellipse(K.LampClear, 3.66f, 0.64f, 0.07f, 0.07f);
            p.Rect(K.LampAmber, 3.50f, 0.62f, 3.58f, 0.68f);

            p.ClipToBody();

            // Aerofólio no alto da tampa traseira.
            p.Poly(c.Base, 0.08f, 1.10f, 0.06f, 1.15f, 0.26f, 1.26f, 0.30f, 1.22f);
            p.Rect(c.Dark, 0.08f, 1.10f, 0.26f, 1.10f + px);

            // Para-choques na cor do carro.
            K.RearBumper(p, c.Base, 0.34f, 0.28f, 0.56f);
            p.Rect(c.Darker, 0f, 0.46f, 0.34f, 0.46f + px);
            K.FrontBumper(p, c.Base, 3.36f, length, 0.24f, 0.56f);
            p.Rect(c.Darker, 3.36f, 0.46f, length, 0.46f + px);
            p.Rect(K.LampClear, 3.60f, 0.30f, 3.68f, 0.36f); // farol de neblina

            K.Exhaust(p, 0.05f, 0.26f, 0.20f, 0.26f);
        }
    }
}
