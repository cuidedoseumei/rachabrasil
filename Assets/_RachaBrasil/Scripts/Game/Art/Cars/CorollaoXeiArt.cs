using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Corollão XEi: o Corolla sedã de décima geração (2008), com o teto alto em arco, a vigia
    /// deitada caindo num porta-malas curto e alto, o vinco de ombro correndo da lanterna até o
    /// para-lama dianteiro, o vidrinho fixo na porta de trás, o farol grande puxado para trás e as
    /// rodas de liga de cinco pares de raios finos.
    /// Medido de uma foto de lado e ajustado à ficha de fábrica: 4,54 m de comprimento, 2,60 m de
    /// entre-eixos, 1,47 m de altura.
    /// </summary>
    internal static class CorollaoXeiArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "corollao_xei",
                inspiration = "Toyota Corolla XEi 1.8 16V 2008 (décima geração, sedã)",
                widthM = 1.76f,
                heightM = 1.47f,
                wheelbaseM = 2.60f,
                rearOverhangM = 1.00f,
                frontOverhangM = 0.94f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.CorollaFiveDouble
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.94f;   // 4,54
            float px = p.Pixel;

            // Lataria: porta-malas curto e alto, vigia comprida e deitada, teto alto em arco,
            // para-brisa menos deitado que o do Civic e o capô curto descendo até o bico.
            p.Poly(c.Base,
                0.20f, 0.30f, 0.06f, 0.34f, 0.02f, 0.45f, 0.015f, 0.60f, 0.03f, 0.76f, 0.07f, 0.95f,
                0.10f, 1.04f, 0.14f, 1.075f, 0.50f, 1.10f, 0.86f, 1.13f, 1.10f, 1.27f, 1.35f, 1.385f,
                1.65f, 1.45f, 2.00f, 1.47f, 2.40f, 1.465f, 2.70f, 1.435f, 2.88f, 1.39f, 3.74f, 1.065f,
                4.05f, 1.00f, 4.30f, 0.90f, 4.45f, 0.80f, 4.52f, 0.70f, length, 0.58f, 4.53f, 0.42f,
                4.46f, 0.33f, 4.30f, 0.28f, 3.95f, 0.26f, 1.30f, 0.25f, 0.45f, 0.28f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.88f, length, 1.00f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.52f);
            p.TopLight(c.Lighter, 0.84f);

            // Vigia traseira vista de lado.
            p.Poly(K.Glass, 0.88f, 1.13f, 1.33f, 1.37f, 1.38f, 1.35f, 0.96f, 1.13f);


            // Moldura preta, vidros das portas, vidrinho fixo da porta de trás e a coluna do meio.
            p.Poly(K.Black, 1.15f, 1.06f, 1.30f, 1.24f, 1.55f, 1.40f, 2.00f, 1.425f, 2.40f, 1.42f,
                2.68f, 1.395f, 3.36f, 1.04f);
            K.Pane(p, 1.22f, 2.13f, 1.06f, 1.39f, 0.07f, 0f, 0.36f);
            p.Rect(K.Black, 1.42f, 1.06f, 1.42f + 2 * px, 1.36f);
            K.Pane(p, 2.23f, 3.25f, 1.045f, 1.39f, 0.07f, 0.56f);
            p.Poly(K.GlassMid, 3.74f, 1.065f, 2.90f, 1.39f, 2.85f, 1.39f, 3.67f, 1.065f); // para-brisa

            // Portas, maçanetas e retrovisor.
            K.Door(p, c, 1.24f, 2.20f, 0.27f, 1.05f);
            K.Door(p, c, 2.20f, 3.36f, 0.27f, 1.04f);
            K.Handle(p, c, 1.40f, 0.92f, c.Lighter);
            K.Handle(p, c, 2.36f, 0.91f, c.Lighter);
            K.Mirror(p, c.Base, 3.26f, 1.04f);

            // Vinco de ombro da lanterna até o para-lama da frente e o vinco baixo das portas.
            p.Line(c.Lighter, 0.40f, 0.885f, 3.70f, 0.855f);
            p.Line(c.Darker, 0.40f, 0.875f - px, 3.70f, 0.845f - px);
            p.Line(c.Darker, 1.40f, 0.46f, 3.30f, 0.45f);
            p.Rect(c.Dark, 0.45f, 0.25f, 3.95f, 0.29f);
            p.Line(c.Darker, 0.02f, 0.70f, 0.46f, 0.70f);
            p.Line(c.Darker, 4.05f, 0.64f, length, 0.62f);

            K.Wells(p, 0.37f, 0.38f, 0.38f, 0.32f);

            // Lanterna grande dobrando a quina, seguindo o vinco, com a ponta do friso cromado da
            // tampa do porta-malas.
            p.Poly(K.LampRed, 0.05f, 0.87f, 0.08f, 1.00f, 0.13f, 1.06f, 0.40f, 1.085f, 0.46f, 1.05f,
                0.34f, 0.93f, 0.12f, 0.87f);
            p.Rect(K.LampClear, 0.10f, 0.94f, 0.26f, 0.96f);
            p.Rect(K.Chrome, 0.10f, 1.065f, 0.14f, 1.08f);

            // Farol grande puxado para trás (com contorno escuro) e a grade baixa.
            p.Poly(K.ChromeDark, 3.84f, 0.95f, 4.10f, 0.93f, 4.31f, 0.88f, 4.48f, 0.80f, 4.51f, 0.715f,
                4.30f, 0.745f, 4.05f, 0.815f, 3.86f, 0.855f);
            p.Poly(K.LampClear, 3.86f, 0.935f, 4.10f, 0.915f, 4.30f, 0.865f, 4.46f, 0.79f, 4.49f, 0.73f,
                4.30f, 0.76f, 4.05f, 0.83f, 3.88f, 0.87f);
            p.Poly(K.LampAmber, 3.86f, 0.935f, 3.94f, 0.93f, 3.95f, 0.86f, 3.88f, 0.87f);
            p.Poly(K.GlassMid, 4.30f, 0.865f, 4.46f, 0.79f, 4.44f, 0.765f, 4.30f, 0.80f);
            p.Rect(K.BlackLight, 4.40f, 0.34f, length, 0.44f);

            p.ClipToBody();

            K.Exhaust(p, 0.15f, 0.33f, 0.27f, 0.31f);
        }
    }
}
