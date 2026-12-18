using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Calibrão 16V: o cupê de 1994 que era o carro de série mais aerodinâmico do mundo (Cx 0,26),
    /// baixo e liso, com o bico fino, para-brisa muito deitado, o vidro traseiro comprido caindo até a
    /// traseira curta com o lábio no alto e um vidro lateral só, sem moldura. Medidas da ficha de
    /// fábrica: 4,49 m de comprimento, 2,60 m de entre-eixos, 1,32 m de altura.
    /// </summary>
    internal static class CalibraoArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "calibrao_16v",
                inspiration = "Opel/Chevrolet Calibra 2.0 16V 1994 (cupê)",
                widthM = 1.69f,
                heightM = 1.32f,
                wheelbaseM = 2.60f,
                rearOverhangM = 1.00f,
                frontOverhangM = 0.89f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Turbine
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.89f;   // 4,49
            float px = p.Pixel;

            // Lataria: traseira curta com o lábio, vidro traseiro comprido até o teto curto, para-brisa
            // muito deitado e o capô baixo e fino.
            p.Poly(c.Base,
                0.03f, 0.32f, 0.02f, 0.80f, 0.04f, 0.90f, 0.10f, 0.95f, 0.30f, 0.97f, 0.60f, 1.08f,
                1.10f, 1.25f, 1.40f, 1.31f, 2.10f, 1.32f, 2.32f, 1.28f, 3.30f, 0.88f, 3.45f, 0.84f,
                4.25f, 0.70f, 4.42f, 0.62f, length, 0.50f, 4.47f, 0.34f, 4.34f, 0.24f, 0.16f, 0.24f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.76f, length, 0.88f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.44f);
            p.TopLight(c.Lighter, 0.70f);

            // Vidro lateral único (sem moldura na porta) afinando até a coluna traseira.
            p.Poly(K.Black, 0.70f, 0.92f, 1.16f, 1.20f, 1.44f, 1.27f, 2.10f, 1.28f, 2.30f, 1.24f,
                3.10f, 0.92f);
            p.Poly(K.Glass, 0.86f, 0.94f, 1.20f, 1.17f, 1.46f, 1.24f, 1.84f, 1.25f, 1.84f, 0.94f);
            K.Pane(p, 1.90f, 3.02f, 0.93f, 1.25f, 0.06f, 0.70f);
            p.Poly(K.GlassMid, 0.86f, 0.94f, 1.02f, 1.06f, 1.84f, 1.06f, 1.84f, 0.94f);
            p.Poly(K.GlassLight, 1.30f, 0.94f, 1.42f, 1.22f, 1.47f, 1.22f, 1.35f, 0.94f);
            p.Poly(K.GlassMid, 3.24f, 0.89f, 2.38f, 1.27f, 2.34f, 1.27f, 3.18f, 0.89f); // para-brisa

            // Vinco que sobe da frente até a traseira.
            p.Poly(c.Lighter, 0.10f, 0.90f, 3.30f, 0.86f, 3.30f, 0.86f - px, 0.10f, 0.90f - px);

            // Porta comprida de cupê, maçaneta e retrovisor na cor do carro.
            K.Door(p, c, 1.86f, 3.16f, 0.30f, 0.92f);
            K.Handle(p, c, 1.94f, 0.80f, K.Black);
            K.Mirror(p, c.Base, 3.02f, 0.90f);

            // Saia lateral escura entre as rodas.
            p.Rect(c.Dark, 0.40f, 0.24f, 4.00f, 0.32f);
            p.Rect(c.Darker, 0.40f, 0.32f, 4.00f, 0.32f + px);

            K.Wells(p, 0.37f, 0.38f, 0.39f, 0.30f);

            // Lanterna em faixa na traseira e o farol estreito no bico.
            p.Rect(K.LampRed, 0.02f, 0.70f, 0.18f, 0.84f);
            p.Rect(K.LampAmber, 0.02f, 0.66f, 0.10f, 0.70f);
            p.Rect(K.LampClear, 4.30f, 0.56f, length, 0.64f);
            p.Rect(K.LampAmber, 4.20f, 0.58f, 4.30f, 0.64f);

            p.ClipToBody();

            // Lábio no alto da traseira.
            p.Poly(c.Base, 0.0f, 0.92f, 0.02f, 0.97f, 0.30f, 0.99f, 0.30f, 0.96f);
            p.Rect(c.Dark, 0.0f, 0.92f, 0.30f, 0.92f + px);

            // Para-choques na cor do carro.
            K.RearBumper(p, c.Base, 0.40f, 0.30f, 0.56f);
            p.Rect(c.Darker, 0f, 0.44f, 0.40f, 0.44f + px);
            K.FrontBumper(p, c.Base, 4.10f, length, 0.24f, 0.52f);
            p.Rect(K.Black, 4.26f, 0.28f, 4.46f, 0.36f);

            K.Exhaust(p, 0.06f, 0.30f, 0.20f, 0.26f);
        }
    }
}
