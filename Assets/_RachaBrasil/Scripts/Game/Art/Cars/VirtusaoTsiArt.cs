using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Virtusão TSI: o Volkswagen Virtus sedã de 2023, com o teto descendo comprido até o porta-malas
    /// curto, a vigia pequena na coluna traseira, o friso cromado na base dos vidros, o vinco marcado
    /// correndo de ponta a ponta na altura das maçanetas e as lanternas compridas enrolando na
    /// lateral. Medidas da ficha de fábrica: 4,48 m de comprimento, 2,65 m de entre-eixos, 1,47 m de altura.
    /// </summary>
    internal static class VirtusaoTsiArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "virtusao_tsi",
                inspiration = "Volkswagen Virtus 1.0 TSI 2023 (sedã)",
                widthM = 1.75f,
                heightM = 1.47f,
                wheelbaseM = 2.651f,
                rearOverhangM = 0.95f,
                frontOverhangM = 0.88f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.MultiSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.88f;   // 4,48
            float px = p.Pixel;

            // Lataria: porta-malas curto e alto, teto descendo comprido, para-brisa deitado e o capô
            // reto até o bico.
            p.Poly(c.Base,
                0.18f, 0.30f, 0.05f, 0.36f, 0.02f, 0.55f, 0.03f, 0.72f, 0.05f, 0.88f, 0.08f, 0.99f,
                0.12f, 1.03f, 0.45f, 1.06f, 0.55f, 1.08f, 0.85f, 1.25f, 1.15f, 1.38f, 1.45f, 1.45f,
                2.25f, 1.47f, 2.55f, 1.43f, 2.70f, 1.37f, 3.45f, 0.98f, 3.85f, 0.92f, 4.20f, 0.84f,
                4.40f, 0.74f, 4.47f, 0.62f, length, 0.50f, 4.45f, 0.38f, 4.35f, 0.30f, 4.10f, 0.26f,
                1.20f, 0.23f, 0.45f, 0.27f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.82f, length, 0.95f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.50f);
            p.TopLight(c.Lighter, 0.78f);

            // Vigia traseira vista de lado.
            p.Poly(K.Glass, 0.56f, 1.08f, 1.12f, 1.37f, 1.17f, 1.35f, 0.64f, 1.08f);

            // Moldura preta: vigia na coluna traseira, vidros das portas e coluna do meio.
            p.Poly(K.Black, 0.92f, 1.04f, 1.05f, 1.22f, 1.25f, 1.36f, 1.50f, 1.43f, 2.25f, 1.44f,
                2.52f, 1.41f, 3.32f, 0.98f);
            p.Poly(K.Glass, 0.99f, 1.045f, 1.08f, 1.20f, 1.22f, 1.31f, 1.22f, 1.045f);
            K.Pane(p, 1.28f, 2.08f, 1.02f, 1.42f, 0.07f, 0f, 0.16f);
            K.Pane(p, 2.17f, 3.22f, 0.99f, 1.42f, 0.07f, 0.66f);
            p.Poly(K.GlassMid, 3.45f, 0.98f, 2.72f, 1.37f, 2.67f, 1.37f, 3.38f, 0.98f); // para-brisa

            // Friso cromado na base dos vidros.
            p.Rect(K.Chrome, 0.95f, 1.02f, 1.25f, 1.035f);
            p.Line(K.Chrome, 1.25f, 1.025f, 3.33f, 0.975f);
            p.Line(K.ChromeDark, 1.25f, 1.025f - px, 3.33f, 0.975f - px);

            // Portas, maçanetas e retrovisor.
            K.Door(p, c, 1.34f, 2.12f, 0.27f, 1.02f);
            K.Door(p, c, 2.12f, 3.40f, 0.27f, 0.99f);
            K.Handle(p, c, 1.45f, 0.86f, c.Lighter);
            K.Handle(p, c, 2.28f, 0.85f, c.Lighter);
            K.Mirror(p, c.Base, 3.18f, 0.99f);

            // Vinco marcado de ponta a ponta (claro em cima, sombra embaixo) e o vinco baixo.
            p.Line(c.Lighter, 0.06f, 0.885f, 4.30f, 0.845f);
            p.Line(c.Lighter, 0.06f, 0.885f + px, 4.30f, 0.845f + px);
            p.Line(c.Darker, 0.06f, 0.875f - px, 4.30f, 0.835f - px);
            p.Line(c.Dark, 0.06f, 0.875f - 2 * px, 4.30f, 0.835f - 2 * px);
            p.Line(c.Darker, 1.30f, 0.43f, 3.25f, 0.42f);
            p.Rect(c.Dark, 0.45f, 0.23f, 4.10f, 0.27f);
            p.Line(c.Darker, 0.03f, 0.62f, 0.46f, 0.63f);
            p.Line(c.Darker, 4.05f, 0.60f, length, 0.58f);

            K.Wells(p, 0.37f, 0.38f, 0.38f, 0.32f);

            // Lanterna comprida enrolando na lateral e o farol fino.
            p.Poly(K.LampRed, 0.05f, 0.88f, 0.08f, 0.99f, 0.55f, 1.03f, 0.60f, 0.95f, 0.30f, 0.89f);
            p.Rect(K.LampClear, 0.12f, 0.93f, 0.40f, 0.95f);
            p.Poly(K.LampClear, 3.95f, 0.90f, 4.25f, 0.83f, 4.42f, 0.74f, 4.12f, 0.78f, 3.97f, 0.84f);
            p.Poly(K.GlassMid, 3.95f, 0.90f, 4.02f, 0.89f, 4.03f, 0.82f, 3.97f, 0.84f);

            p.ClipToBody();
        }
    }
}
