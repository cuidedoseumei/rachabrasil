using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Upzinho TSI: o Volkswagen up! de 4 portas de 2017, um cubinho de cantos redondos com as rodas
    /// nas pontas, a tampa traseira toda de vidro preto com as lanternas dentro, o para-brisa deitado
    /// e a grade preta baixa. Medidas da ficha de fábrica: 3,61 m de comprimento, 2,42 m de
    /// entre-eixos, 1,50 m de altura.
    /// </summary>
    internal static class UpzinhoTsiArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "upzinho_tsi",
                inspiration = "Volkswagen up! TSI 1.0 2017 (4 portas)",
                widthM = 1.65f,
                heightM = 1.50f,
                wheelbaseM = 2.421f,
                rearOverhangM = 0.565f,
                frontOverhangM = 0.62f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Turbine
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.62f;   // 3,606
            float px = p.Pixel;

            // Lataria: traseira de pé com cantos redondos, teto reto, para-brisa deitado e o capô
            // curtinho caindo até a frente.
            p.Poly(c.Base,
                0.10f, 0.26f, 0.02f, 0.32f, 0.01f, 0.55f, 0.02f, 0.80f, 0.03f, 1.05f, 0.05f, 1.25f,
                0.08f, 1.38f, 0.14f, 1.46f, 0.30f, 1.50f, 1.50f, 1.50f, 1.72f, 1.47f, 1.85f, 1.42f,
                2.55f, 0.98f, 2.85f, 0.94f, 3.20f, 0.88f, 3.45f, 0.80f, 3.56f, 0.70f, length, 0.55f,
                3.58f, 0.38f, 3.50f, 0.30f, 3.30f, 0.25f, 0.40f, 0.23f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.82f, length, 0.95f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.50f);
            p.TopLight(c.Lighter, 0.78f);

            // Tampa traseira de vidro preto com as lanternas dentro.
            p.Poly(K.Black, 0.02f, 0.80f, 0.03f, 1.05f, 0.05f, 1.25f, 0.08f, 1.38f, 0.14f, 1.46f,
                0.22f, 1.47f, 0.13f, 1.30f, 0.11f, 0.80f);
            p.Rect(K.LampRed, 0.02f, 0.84f, 0.11f, 1.00f);
            p.Rect(K.LampClear, 0.03f, 0.90f, 0.10f, 0.93f);

            // Moldura preta, vidros das portas e coluna do meio.
            p.Poly(K.Black, 0.32f, 1.04f, 0.33f, 1.36f, 0.42f, 1.45f, 1.60f, 1.46f, 1.80f, 1.42f,
                2.45f, 0.98f);
            K.Pane(p, 0.38f, 1.25f, 1.02f, 1.43f, 0.07f, 0f, 0.06f);
            K.Pane(p, 1.34f, 2.40f, 0.98f, 1.43f, 0.07f, 0.62f);
            p.Poly(K.GlassMid, 2.55f, 0.98f, 1.87f, 1.42f, 1.82f, 1.42f, 2.48f, 0.98f); // para-brisa

            // Portas, maçanetas e retrovisor.
            K.Door(p, c, 0.85f, 1.30f, 0.25f, 1.01f);
            K.Door(p, c, 1.30f, 2.62f, 0.25f, 0.98f);
            K.Handle(p, c, 0.92f, 0.88f, c.Lighter);
            K.Handle(p, c, 1.40f, 0.87f, c.Lighter);
            K.Mirror(p, c.Base, 2.44f, 0.98f);

            // Vinco da lateral, soleira e a grade preta baixa da frente.
            p.Line(c.Darker, 0.20f, 0.80f, 3.40f, 0.78f);
            p.Rect(c.Dark, 0.40f, 0.23f, 3.30f, 0.27f);
            p.Rect(K.Black, 3.40f, 0.32f, length, 0.48f);
            p.Line(c.Darker, 0.02f, 0.58f, 0.26f, 0.59f);

            K.Wells(p, 0.35f, 0.36f, 0.36f, 0.30f);

            // Farol pequeno no alto da frente.
            p.Poly(K.LampClear, 3.10f, 0.89f, 3.40f, 0.82f, 3.52f, 0.74f, 3.30f, 0.76f, 3.12f, 0.82f);
            p.Poly(K.GlassMid, 3.10f, 0.89f, 3.16f, 0.88f, 3.17f, 0.81f, 3.12f, 0.82f);

            p.ClipToBody();

            K.Exhaust(p, 0.08f, 0.24f, 0.22f, 0.26f);
        }
    }
}
