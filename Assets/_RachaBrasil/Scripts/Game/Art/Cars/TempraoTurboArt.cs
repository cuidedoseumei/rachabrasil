using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Temprão Turbo: o sedã de 4 portas de 1994 em cunha, com a traseira alta e curta, o vidro
    /// traseiro inclinado, a janelinha atrás da porta traseira, a faixa larga de proteção cinza na
    /// lateral e o capô baixo. Medidas da ficha de fábrica: 4,35 m de comprimento, 2,54 m de
    /// entre-eixos, 1,445 m de altura.
    /// </summary>
    internal static class TempraoTurboArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "temprao_turbo",
                inspiration = "Fiat Tempra Turbo 1994 (sedã 4 portas)",
                widthM = 1.69f,
                heightM = 1.45f,
                wheelbaseM = 2.543f,
                rearOverhangM = 0.95f,
                frontOverhangM = 0.86f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.MultiSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.86f;   // 4,35
            float px = p.Pixel;

            // Lataria em cunha: porta-malas alto e curto, vidro traseiro inclinado, teto reto,
            // para-brisa deitado e o capô descendo até o bico baixo.
            p.Poly(c.Base,
                0.04f, 0.32f, 0.03f, 0.92f, 0.06f, 1.00f, 0.12f, 1.02f, 0.70f, 1.04f, 0.80f, 1.07f,
                1.20f, 1.38f, 1.34f, 1.43f, 2.40f, 1.43f, 2.50f, 1.40f, 3.08f, 0.96f, 3.20f, 0.93f,
                4.15f, 0.80f, 4.30f, 0.73f, length, 0.58f, 4.34f, 0.34f, 4.22f, 0.26f, 0.16f, 0.26f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.82f, length, 0.96f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.46f);
            p.TopLight(c.Lighter, 0.74f);

            // Vidros: moldura preta, janelinha traseira, porta de trás, porta da frente.
            p.Poly(K.Black, 0.86f, 1.00f, 1.22f, 1.36f, 1.34f, 1.40f, 2.40f, 1.40f, 2.48f, 1.37f,
                2.98f, 0.99f, 2.98f, 0.96f, 0.86f, 0.98f);
            p.Poly(K.Glass, 0.96f, 1.01f, 1.24f, 1.30f, 1.30f, 1.30f, 1.30f, 1.01f);
            K.Pane(p, 1.36f, 2.04f, 1.00f, 1.37f, 0.07f);
            K.Pane(p, 2.12f, 2.92f, 0.99f, 1.37f, 0.07f, 0.40f);
            p.Poly(K.GlassMid, 3.06f, 0.96f, 2.54f, 1.40f, 2.50f, 1.40f, 3.00f, 0.96f); // para-brisa

            // Portas, maçanetas e retrovisor preto.
            K.Door(p, c, 1.33f, 2.08f, 0.30f, 1.00f);
            K.Door(p, c, 2.08f, 3.04f, 0.30f, 0.97f);
            K.Handle(p, c, 1.40f, 0.88f, K.Black);
            K.Handle(p, c, 2.16f, 0.88f, K.Black);
            K.Mirror(p, K.Black, 2.90f, 0.98f);

            // Faixa larga cinza de proteção na lateral, com o filete escuro.
            p.Rect(K.Grey, 0f, 0.46f, length, 0.60f);
            p.Rect(K.GreyLight, 0f, 0.60f - px, length, 0.60f);
            p.Rect(K.BlackLight, 0f, 0.46f, length, 0.46f + px);

            K.Wells(p, 0.37f, 0.39f, 0.40f, 0.29f);

            // Lanterna traseira alta e o farol estreito no bico.
            p.Rect(K.LampRed, 0.03f, 0.76f, 0.14f, 0.96f);
            p.Rect(K.LampAmber, 0.03f, 0.70f, 0.10f, 0.76f);
            p.Rect(K.LampClear, 4.24f, 0.64f, length, 0.74f);
            p.Rect(K.LampAmber, 4.14f, 0.64f, 4.24f, 0.72f);

            p.ClipToBody();

            // Para-choques cinza-escuros envolventes.
            K.RearBumper(p, K.Grey, 0.36f, 0.30f, 0.60f);
            K.FrontBumper(p, K.Grey, 4.10f, length, 0.26f, 0.60f);
            p.Rect(K.Black, 4.22f, 0.32f, 4.33f, 0.40f);

            K.Exhaust(p, 0.06f, 0.30f, 0.22f, 0.28f);
        }
    }
}
