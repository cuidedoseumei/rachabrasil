using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Astrão GSi: o Astra belga de 3 portas de 1995, arredondado, com a traseira inclinada e o
    /// aerofólio no alto da tampa, saias e para-choques na cor do carro, a entrada de ar no capô e as
    /// rodas da GSi. Medidas da ficha de fábrica: 4,05 m de comprimento, 2,517 m de entre-eixos,
    /// 1,40 m de altura.
    /// </summary>
    internal static class AstraoGsiArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "astrao_gsi",
                inspiration = "Opel/Chevrolet Astra GSi 2.0 16V 1995 (hatch 3 portas)",
                widthM = 1.69f,
                heightM = 1.40f,
                wheelbaseM = 2.517f,
                rearOverhangM = 0.73f,
                frontOverhangM = 0.80f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.MultiSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.80f;   // 4,05
            float px = p.Pixel;

            // Lataria arredondada: tampa traseira inclinada, teto curvo, para-brisa deitado e o capô
            // curto descendo até o bico baixo.
            p.Poly(c.Base,
                0.05f, 0.30f, 0.04f, 0.88f, 0.07f, 1.00f, 0.20f, 1.16f, 0.42f, 1.32f, 0.64f, 1.38f,
                0.90f, 1.40f, 1.96f, 1.40f, 2.12f, 1.36f, 2.80f, 0.95f, 2.92f, 0.92f, 3.72f, 0.80f,
                3.92f, 0.72f, 4.02f, 0.60f, length, 0.46f, 4.00f, 0.32f, 3.88f, 0.24f, 0.18f, 0.24f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.80f, length, 0.93f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.46f);
            p.TopLight(c.Lighter, 0.72f);
            p.Rect(c.Lighter, 0.08f, 0.93f - px, 2.82f, 0.93f);

            // Vidros: lateral traseiro em gota e o vidro grande da porta.
            p.Poly(K.Black, 0.40f, 0.96f, 0.46f, 1.22f, 0.66f, 1.35f, 0.92f, 1.37f, 1.96f, 1.37f,
                2.10f, 1.33f, 2.70f, 0.96f);
            p.Poly(K.Glass, 0.52f, 0.98f, 0.56f, 1.20f, 0.70f, 1.32f, 0.94f, 1.34f, 1.22f, 1.34f,
                1.22f, 0.98f);
            p.Poly(K.GlassMid, 0.66f, 1.28f, 0.70f, 1.32f, 0.94f, 1.34f, 1.22f, 1.34f, 1.22f, 1.28f);
            K.Pane(p, 1.30f, 2.64f, 0.97f, 1.34f, 0.07f, 0.52f);
            p.Poly(K.GlassMid, 2.80f, 0.94f, 2.16f, 1.38f, 2.12f, 1.38f, 2.74f, 0.94f); // para-brisa

            // Porta comprida, maçaneta e retrovisor na cor do carro.
            K.Door(p, c, 1.26f, 2.74f, 0.30f, 0.97f);
            K.Handle(p, c, 1.34f, 0.84f, K.Black);
            K.Mirror(p, c.Base, 2.60f, 0.96f);

            // Friso fino de proteção e a saia lateral da GSi, com o letreiro na porta.
            p.Rect(K.Black, 0.10f, 0.54f, 3.95f, 0.58f);
            p.Rect(c.Dark, 0.40f, 0.24f, 3.50f, 0.32f);
            p.Rect(c.Lighter, 0.40f, 0.32f, 3.50f, 0.32f + px);
            p.Rect(K.Chrome, 2.36f, 0.62f, 2.62f, 0.64f);

            K.Wells(p, 0.36f, 0.37f, 0.38f, 0.30f);

            // Entrada de ar no capô.
            p.Rect(K.Black, 3.10f, 0.875f, 3.34f, 0.89f);

            // Lanterna traseira e farol no bico.
            p.Rect(K.LampRed, 0.04f, 0.68f, 0.12f, 0.86f);
            p.Rect(K.LampAmber, 0.04f, 0.64f, 0.10f, 0.68f);
            p.Rect(K.LampClear, 3.92f, 0.58f, length, 0.68f);
            p.Rect(K.LampAmber, 3.84f, 0.58f, 3.92f, 0.66f);

            p.ClipToBody();

            // Aerofólio no alto da tampa traseira.
            p.Poly(c.Base, 0.12f, 1.08f, 0.10f, 1.13f, 0.30f, 1.20f, 0.34f, 1.16f);
            p.Rect(c.Dark, 0.12f, 1.08f, 0.30f, 1.08f + px);

            // Para-choques na cor do carro com o friso preto.
            K.RearBumper(p, c.Base, 0.40f, 0.28f, 0.58f);
            p.Rect(K.Black, 0f, 0.48f, 0.40f, 0.52f);
            K.FrontBumper(p, c.Base, 3.62f, length, 0.24f, 0.56f);
            p.Rect(K.Black, 3.62f, 0.48f, length, 0.52f);
            p.Rect(K.LampClear, 3.94f, 0.30f, 4.02f, 0.36f); // farol de neblina

            K.Exhaust(p, 0.06f, 0.30f, 0.20f, 0.26f);
        }
    }
}
