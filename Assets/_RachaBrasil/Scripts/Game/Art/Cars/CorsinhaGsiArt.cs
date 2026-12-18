using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Corsinha GSi: o Corsa B de 3 portas de 1995, todo em ovo: o teto num arco só, a traseira
    /// redonda quase em pé com a lanterna alta e arredondada, o vidro de trás subindo no fim como uma
    /// gota, o capô curto caindo até o bico redondo e a GSi com para-choques e saias na cor do carro,
    /// o aerofólio no fim do teto e o letreiro GSi vermelho atrás. Portas, vidros, tampa do tanque e
    /// lanterna medidos numa foto de lado do GSi. Medidas da ficha de fábrica: 3,73 m de comprimento, 2,443 m de
    /// entre-eixos, 1,42 m de altura.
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
                drawWheel = CarWheelArt.CorsaGsiFan
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.71f;   // 3,73
            float px = p.Pixel;

            // Lataria medida na foto do GSi: traseira redonda com o aerofólio no fim do teto, teto num
            // arco só, para-brisa deitado e o capô curto caindo até o bico redondo.
            p.Poly(c.Base,
                0.17f, 0.23f, 0.06f, 0.26f, 0.02f, 0.32f, 0.01f, 0.46f, 0.015f, 0.62f, 0.04f, 0.66f,
                0.05f, 0.80f, 0.08f, 0.95f, 0.13f, 1.02f, 0.22f, 1.15f, 0.32f, 1.27f, 0.33f, 1.31f,
                0.42f, 1.345f, 0.60f, 1.37f, 0.80f, 1.385f, 1.50f, 1.40f, 1.70f, 1.38f, 1.85f, 1.35f,
                2.00f, 1.30f, 2.30f, 1.10f, 2.60f, 0.915f, 2.76f, 0.895f, 3.00f, 0.84f, 3.29f, 0.78f,
                3.48f, 0.72f, 3.59f, 0.68f, 3.69f, 0.57f, length, 0.47f, 3.71f, 0.30f, 3.66f, 0.22f,
                3.40f, 0.21f, 0.36f, 0.22f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.80f, length, 0.92f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.46f);
            p.TopLight(c.Lighter, 0.74f);

            // Vidros com a moldura preta: o de trás grande em gota com o filete claro em volta, a coluna
            // do meio preta atrás da porta comprida e o vidro da porta.
            p.Poly(K.Black, 0.56f, 0.95f, 0.59f, 1.10f, 0.67f, 1.23f, 0.81f, 1.315f, 0.96f, 1.35f,
                1.60f, 1.355f, 1.85f, 1.325f, 2.00f, 1.28f, 2.56f, 0.915f, 1.45f, 0.915f, 0.90f, 0.945f);
            p.Poly(K.Glass, 0.61f, 0.97f, 0.645f, 1.10f, 0.72f, 1.215f, 0.84f, 1.29f, 0.96f, 1.32f,
                1.39f, 1.32f, 1.39f, 0.935f, 0.90f, 0.955f);
            p.Poly(K.GlassMid, 0.79f, 1.265f, 0.84f, 1.29f, 0.96f, 1.32f, 1.39f, 1.32f, 1.39f, 1.265f);
            p.Poly(K.GlassLight, 1.05f, 0.95f, 1.16f, 1.32f, 1.21f, 1.32f, 1.10f, 0.95f);
            p.Line(K.ChromeDark, 0.60f, 0.96f, 0.64f, 1.11f);
            p.Line(K.ChromeDark, 0.72f, 1.235f, 0.95f, 1.335f);
            K.Pane(p, 1.53f, 2.50f, 0.925f, 1.32f, 0.07f, 0.58f);
            p.Poly(K.GlassMid, 2.62f, 0.915f, 2.02f, 1.31f, 1.98f, 1.31f, 2.56f, 0.915f); // para-brisa

            // Porta comprida, maçaneta e retrovisor na cor do carro.
            K.Door(p, c, 1.42f, 2.60f, 0.30f, 0.915f);
            K.Handle(p, c, 1.48f, 0.80f, K.Black);
            K.Mirror(p, c.Base, 2.62f, 0.89f);

            // Tampa do tanque redonda na lateral de trás.
            p.Ellipse(c.Darker, 0.44f, 0.89f, 0.065f, 0.065f);
            p.Ellipse(c.Base, 0.44f, 0.89f, 0.065f - px, 0.065f - px);

            // Vinco da cintura descendo para a frente e as saias laterais da GSi com o vinco claro.
            p.Line(c.Lighter, 0.08f, 0.88f, 3.40f, 0.80f);
            p.Rect(c.Dark, 0.95f, 0.22f, 2.66f, 0.32f);
            p.Rect(c.Lighter, 0.95f, 0.32f, 2.66f, 0.32f + px);
            p.Poly(K.ChromeDark, 2.36f, 0.25f, 2.40f, 0.27f, 2.58f, 0.27f, 2.60f, 0.25f, 2.58f, 0.235f,
                2.40f, 0.235f);
            p.Poly(c.Dark, 2.38f, 0.25f, 2.41f, 0.26f, 2.57f, 0.26f, 2.58f, 0.25f, 2.57f, 0.245f,
                2.41f, 0.245f);

            K.Wells(p, 0.35f, 0.37f, 0.38f, 0.29f);

            // Lanterna alta e redonda na quina, vermelha em cima e âmbar embaixo, com contorno.
            K.Lamp(p, 0.03f, 0.64f, 0.035f, 0.86f, 0.07f, 0.95f, 0.12f, 0.975f, 0.17f, 0.94f, 0.18f, 0.68f,
                0.15f, 0.64f);
            p.Rect(K.LampAmber, 0.05f, 0.67f, 0.16f, 0.73f);
            p.Rect(new Color32(236, 96, 96, 255), 0.06f, 0.89f, 0.13f, 0.91f);

            // Emenda do para-choque traseiro, na cor do carro.
            p.Line(c.Darker, 0.015f, 0.62f, 0.24f, 0.62f);
            p.Line(c.Darker, 0.015f, 0.40f, 0.26f, 0.40f);

            // Farol oval, pisca no para-lama e o letreiro GSi vermelho atrás.
            p.Poly(K.LampClear, 3.56f, 0.69f, 3.65f, 0.66f, 3.70f, 0.57f, 3.60f, 0.55f, 3.54f, 0.60f);
            p.Rect(K.LampAmber, 3.12f, 0.74f, 3.17f, 0.76f);
            p.Rect(new Color32(214, 40, 40, 255), 0.26f, 0.70f, 0.42f, 0.73f);

            p.ClipToBody();

            // Sombra do aerofólio em cima do vidro de trás.
            p.Line(K.Black, 0.31f, 1.26f, 0.44f, 1.31f);

            // Para-choque dianteiro na cor do carro com a fenda, o farol de neblina e a ponteira.
            K.FrontBumper(p, c.Base, 3.40f, length, 0.22f, 0.52f);
            p.Line(c.Darker, 3.45f, 0.49f, length - 0.01f, 0.49f);
            p.Rect(K.LampClear, 3.64f, 0.28f, 3.71f, 0.37f);

            K.ExhaustTip(p, 0.16f, 0.215f);
        }
    }
}
