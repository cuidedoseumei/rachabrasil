using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Audizão RS-Dois: a perua RS2 Avant de 1994, com o teto comprido e reto até a tampa traseira
    /// quase em pé, rack no teto, para-lamas levemente saltados, a frente comprida do cinco cilindros e
    /// as rodas de cinco raios. Medidas da ficha de fábrica: 4,50 m de comprimento, 2,597 m de
    /// entre-eixos, 1,40 m de altura.
    /// </summary>
    internal static class AudizaoRsDoisArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "audizao_rs_dois",
                inspiration = "Audi RS2 Avant 1994",
                widthM = 1.70f,
                heightM = 1.42f,
                wheelbaseM = 2.597f,
                rearOverhangM = 0.93f,
                frontOverhangM = 0.97f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Alloy5
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.97f;   // 4,50
            float px = p.Pixel;

            // Lataria: tampa traseira quase vertical, teto longo e reto, para-brisa deitado e o capô
            // comprido descendo até o bico baixo.
            p.Poly(c.Base,
                0.04f, 0.30f, 0.03f, 0.92f, 0.05f, 1.06f, 0.10f, 1.30f, 0.18f, 1.37f, 0.30f, 1.39f,
                2.55f, 1.39f, 2.66f, 1.36f, 3.18f, 0.97f, 3.30f, 0.94f, 4.18f, 0.82f, 4.38f, 0.76f,
                4.46f, 0.66f, length, 0.50f, 4.48f, 0.32f, 4.35f, 0.24f, 0.18f, 0.24f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.80f, length, 0.94f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.46f);
            p.TopLight(c.Lighter, 0.74f);
            p.Rect(c.Lighter, 0.05f, 0.94f - px, 3.20f, 0.94f);

            // Molduras pretas dos vidros e os vidros: traseiro lateral, porta de trás, porta da frente.
            p.Poly(K.Black, 0.12f, 0.97f, 0.12f, 1.25f, 0.24f, 1.35f, 2.56f, 1.35f, 2.66f, 1.31f,
                3.06f, 0.99f, 3.06f, 0.97f);
            K.Pane(p, 0.20f, 0.92f, 1.00f, 1.32f, 0.07f, 0f, 0.08f);
            K.Pane(p, 1.00f, 1.78f, 1.00f, 1.32f, 0.07f);
            K.Pane(p, 1.86f, 2.98f, 1.00f, 1.32f, 0.07f, 0.38f);
            p.Poly(K.GlassMid, 3.16f, 0.97f, 2.70f, 1.36f, 2.66f, 1.36f, 3.10f, 0.97f); // para-brisa

            // Rack no teto.
            p.Rect(K.Black, 0.30f, 1.39f, 2.40f, 1.42f);
            p.Rect(K.BlackLight, 0.30f, 1.42f - px, 2.40f, 1.42f);

            // Portas, maçanetas e retrovisor na cor do carro.
            K.Door(p, c, 0.96f, 1.82f, 0.30f, 0.97f);
            K.Door(p, c, 1.82f, 3.10f, 0.30f, 0.97f);
            K.Handle(p, c, 1.00f, 0.84f, K.Black);
            K.Handle(p, c, 1.88f, 0.84f, K.Black);
            K.Mirror(p, c.Base, 2.96f, 0.98f);

            // Friso preto de proteção na porta e a saia escura embaixo.
            p.Rect(K.Black, 0.10f, 0.50f, 4.40f, 0.56f);
            p.Rect(K.BlackLight, 0.10f, 0.56f, 4.40f, 0.56f + px);
            p.Rect(c.Dark, 0.40f, 0.24f, 4.10f, 0.30f);

            // Para-lamas saltados e caixas de roda.
            K.Flares(p, c.Dark, 0.41f, 0.43f, 0.30f);
            K.Wells(p, 0.38f, 0.40f, 0.40f, 0.30f);

            // Lanterna traseira (o friso vermelho dobra a quina) e farol baixo no bico.
            p.Rect(K.LampRed, 0.03f, 0.70f, 0.14f, 0.88f);
            p.Rect(K.LampAmber, 0.03f, 0.66f, 0.10f, 0.70f);
            p.Rect(K.LampClear, 4.40f, 0.60f, 4.48f, 0.72f);
            p.Rect(K.LampAmber, 4.30f, 0.62f, 4.40f, 0.70f);

            p.ClipToBody();

            // Para-choques na cor do carro com o friso preto e as entradas de ar da frente.
            K.RearBumper(p, c.Base, 0.34f, 0.30f, 0.58f);
            p.Rect(K.Black, 0f, 0.42f, 0.34f, 0.46f);
            K.FrontBumper(p, c.Base, 4.15f, length, 0.24f, 0.56f);
            p.Rect(K.Black, 4.15f, 0.42f, length, 0.46f);
            p.Rect(K.Black, 4.30f, 0.28f, 4.46f, 0.36f);
            p.Rect(K.LampClear, 4.40f, 0.30f, 4.46f, 0.34f); // farol de neblina

            K.Exhaust(p, 0.06f, 0.30f, 0.20f, 0.26f);
        }
    }
}
