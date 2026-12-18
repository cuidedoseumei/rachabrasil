using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Civiczão Si: o Civic sedã de oitava geração de 2007, com a cabine bem para a frente, o
    /// para-brisa enorme e deitado que começa quase no bico, o teto em arco, o porta-malas curto e
    /// alto com o aerofólio do Si, a saia lateral e os faróis puxados para trás. Medidas da ficha de
    /// fábrica: 4,50 m de comprimento, 2,70 m de entre-eixos, 1,43 m de altura.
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
                drawWheel = CarWheelArt.Alloy5
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.95f;   // 4,50
            float px = p.Pixel;

            // Lataria: porta-malas curto e alto, teto em arco, para-brisa longo descendo até perto do
            // eixo dianteiro e o capô curto caindo até o bico.
            p.Poly(c.Base,
                0.15f, 0.28f, 0.04f, 0.35f, 0.02f, 0.55f, 0.03f, 0.68f, 0.06f, 0.80f, 0.08f, 0.92f,
                0.12f, 0.97f, 0.42f, 1.00f, 0.50f, 1.02f, 0.75f, 1.20f, 1.00f, 1.33f, 1.30f, 1.41f,
                1.80f, 1.43f, 2.20f, 1.42f, 2.45f, 1.38f, 3.45f, 0.93f, 3.80f, 0.86f, 4.15f, 0.77f,
                4.35f, 0.70f, 4.46f, 0.60f, length, 0.50f, 4.48f, 0.38f, 4.40f, 0.30f, 4.20f, 0.24f,
                1.00f, 0.22f, 0.40f, 0.25f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.80f, length, 0.92f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.50f);
            p.TopLight(c.Lighter, 0.76f);

            // Vigia traseira em arco vista de lado.
            p.Poly(K.Glass, 0.51f, 1.02f, 0.98f, 1.32f, 1.03f, 1.30f, 0.59f, 1.02f);

            // Moldura preta, vidros das portas, coluna do meio e o vidrinho fixo junto ao para-brisa.
            p.Poly(K.Black, 0.95f, 1.00f, 1.05f, 1.15f, 1.25f, 1.30f, 1.45f, 1.37f, 2.20f, 1.39f,
                2.40f, 1.355f, 3.32f, 0.93f);
            K.Pane(p, 1.02f, 1.98f, 0.99f, 1.36f, 0.07f, 0f, 0.36f);
            K.Pane(p, 2.08f, 2.98f, 0.96f, 1.355f, 0.07f, 0.56f);
            p.Poly(K.Glass, 3.03f, 0.955f, 3.03f, 1.12f, 3.26f, 0.94f);
            p.Poly(K.GlassMid, 3.45f, 0.93f, 2.47f, 1.38f, 2.42f, 1.38f, 3.38f, 0.93f); // para-brisa

            // Portas, maçanetas e retrovisor.
            K.Door(p, c, 1.30f, 2.03f, 0.27f, 0.99f);
            K.Door(p, c, 2.03f, 3.28f, 0.27f, 0.95f);
            K.Handle(p, c, 1.40f, 0.86f, c.Lighter);
            K.Handle(p, c, 2.15f, 0.85f, c.Lighter);
            K.Mirror(p, c.Base, 3.10f, 0.94f);

            // Vinco subindo para trás, saia lateral do Si e emendas dos para-choques.
            p.Line(c.Darker, 0.90f, 0.63f, 3.25f, 0.58f);
            p.Rect(c.Dark, 1.15f, 0.22f, 3.18f, 0.29f);
            p.Rect(c.Darker, 1.15f, 0.29f, 3.18f, 0.29f + px);
            p.Line(c.Darker, 0.03f, 0.64f, 0.44f, 0.65f);
            p.Line(c.Darker, 4.02f, 0.58f, length, 0.56f);

            K.Wells(p, 0.37f, 0.38f, 0.38f, 0.31f);

            // Lanternas grandes e altas enrolando na quina e o farol puxado para trás.
            p.Poly(K.LampRed, 0.05f, 0.76f, 0.08f, 0.93f, 0.34f, 0.97f, 0.40f, 0.90f, 0.30f, 0.80f);
            p.Rect(K.LampClear, 0.10f, 0.85f, 0.26f, 0.875f);
            p.Poly(K.LampClear, 3.95f, 0.83f, 4.20f, 0.76f, 4.40f, 0.69f, 4.44f, 0.64f, 4.15f, 0.70f,
                3.98f, 0.76f);
            p.Poly(K.GlassMid, 3.95f, 0.83f, 4.02f, 0.81f, 4.03f, 0.74f, 3.98f, 0.76f);

            p.ClipToBody();

            // Aerofólio do Si sobre a tampa do porta-malas e a ponteira cromada grossa.
            p.Rect(K.Black, 0.14f, 0.99f, 0.17f, 1.05f);
            p.Rect(K.Black, 0.33f, 1.00f, 0.36f, 1.05f);
            p.Poly(c.Base, 0.06f, 1.05f, 0.07f, 1.08f, 0.40f, 1.09f, 0.42f, 1.05f);
            p.Rect(c.Lighter, 0.07f, 1.09f - px, 0.40f, 1.09f);
            p.Rect(c.Darker, 0.06f, 1.05f, 0.42f, 1.05f + px);
            K.Exhaust(p, 0.04f, 0.26f, 0.24f, 0.31f);
        }
    }
}
