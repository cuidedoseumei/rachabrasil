using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Etiozinho: o Toyota Etios hatch de 2016, alto e curtinho, com a tampa traseira quase de pé, o
    /// teto arredondado, o para-brisa comprido, o capô curto e a coluna traseira larga na cor do carro.
    /// Medidas da ficha de fábrica: 3,78 m de comprimento, 2,46 m de entre-eixos, 1,51 m de altura.
    /// </summary>
    internal static class EtiozinhoArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "etiozinho",
                inspiration = "Toyota Etios hatch 1.5 16V 2016",
                widthM = 1.70f,
                heightM = 1.51f,
                wheelbaseM = 2.46f,
                rearOverhangM = 0.585f,
                frontOverhangM = 0.73f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Hubcap
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.73f;   // 3,775
            float px = p.Pixel;

            // Lataria: tampa traseira quase vertical, aerofolinho na ponta do teto, teto redondo,
            // para-brisa comprido e capô curto.
            p.Poly(c.Base,
                0.10f, 0.26f, 0.02f, 0.32f, 0.01f, 0.55f, 0.03f, 0.75f, 0.06f, 0.95f, 0.10f, 1.15f,
                0.13f, 1.30f, 0.18f, 1.42f, 0.35f, 1.49f, 0.60f, 1.51f, 1.60f, 1.51f, 1.85f, 1.48f,
                2.00f, 1.42f, 2.75f, 0.98f, 3.10f, 0.92f, 3.45f, 0.83f, 3.65f, 0.74f, 3.75f, 0.62f,
                length, 0.50f, 3.75f, 0.36f, 3.65f, 0.28f, 3.40f, 0.24f, 0.40f, 0.23f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.82f, length, 0.95f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.50f);
            p.TopLight(c.Lighter, 0.78f);

            // Vidro traseiro visto de lado, sob o aerofolinho.
            p.Poly(K.Glass, 0.12f, 1.20f, 0.18f, 1.41f, 0.22f, 1.41f, 0.17f, 1.20f);

            // Moldura preta, vidros das portas e coluna do meio.
            p.Poly(K.Black, 0.42f, 1.02f, 0.45f, 1.30f, 0.58f, 1.44f, 1.70f, 1.46f, 1.92f, 1.42f,
                2.62f, 0.97f);
            K.Pane(p, 0.48f, 1.40f, 1.01f, 1.43f, 0.07f, 0f, 0.10f);
            K.Pane(p, 1.50f, 2.55f, 0.98f, 1.43f, 0.07f, 0.66f);
            p.Poly(K.GlassMid, 2.75f, 0.98f, 2.02f, 1.42f, 1.97f, 1.42f, 2.68f, 0.98f); // para-brisa

            // Portas, maçanetas e retrovisor.
            K.Door(p, c, 0.95f, 1.45f, 0.25f, 1.01f);
            K.Door(p, c, 1.45f, 2.78f, 0.25f, 0.98f);
            K.Handle(p, c, 1.04f, 0.86f, c.Lighter);
            K.Handle(p, c, 1.55f, 0.85f, c.Lighter);
            K.Mirror(p, c.Base, 2.60f, 0.98f);

            // Vinco baixo, soleira e emendas dos para-choques.
            p.Line(c.Darker, 0.95f, 0.50f, 2.70f, 0.49f);
            p.Rect(c.Dark, 0.40f, 0.23f, 3.40f, 0.27f);
            p.Line(c.Darker, 0.02f, 0.60f, 0.30f, 0.61f);
            p.Line(c.Darker, 3.40f, 0.58f, length, 0.56f);

            K.Wells(p, 0.35f, 0.36f, 0.36f, 0.30f);

            // Lanterna alta na quina e o farol puxado para trás.
            p.Poly(K.LampRed, 0.04f, 0.92f, 0.08f, 1.14f, 0.24f, 1.14f, 0.22f, 0.95f);
            p.Rect(K.LampAmber, 0.06f, 0.98f, 0.16f, 1.03f);
            p.Poly(K.LampClear, 3.28f, 0.87f, 3.55f, 0.80f, 3.70f, 0.71f, 3.40f, 0.75f, 3.30f, 0.80f);
            p.Poly(K.GlassMid, 3.28f, 0.87f, 3.34f, 0.85f, 3.35f, 0.78f, 3.30f, 0.80f);

            p.ClipToBody();

            K.Exhaust(p, 0.08f, 0.24f, 0.22f, 0.26f);
        }
    }
}
