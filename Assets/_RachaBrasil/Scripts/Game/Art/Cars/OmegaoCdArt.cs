using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Omegão CD 4.1: o sedã grande de 4 portas de 1995, comprido e baixo, com o porta-malas reto,
    /// a janelinha atrás da porta traseira, as molduras cromadas dos vidros, o friso cromado na
    /// lateral e as rodas de liga da CD. Medidas da ficha de fábrica: 4,69 m de comprimento, 2,73 m de
    /// entre-eixos, 1,45 m de altura.
    /// </summary>
    internal static class OmegaoCdArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "omegao_cd",
                inspiration = "Chevrolet Omega CD 4.1 1995 (sedã 4 portas)",
                widthM = 1.77f,
                heightM = 1.45f,
                wheelbaseM = 2.73f,
                rearOverhangM = 1.04f,
                frontOverhangM = 0.92f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.MultiSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.92f;   // 4,69
            float px = p.Pixel;

            // Lataria: porta-malas comprido e reto, vidro traseiro inclinado, teto longo, para-brisa
            // deitado e o capô comprido até o bico baixo.
            p.Poly(c.Base,
                0.04f, 0.32f, 0.03f, 0.90f, 0.06f, 0.99f, 0.14f, 1.01f, 0.86f, 1.03f, 0.96f, 1.06f,
                1.38f, 1.39f, 1.52f, 1.44f, 2.68f, 1.44f, 2.80f, 1.40f, 3.40f, 0.98f, 3.52f, 0.95f,
                4.46f, 0.84f, 4.62f, 0.76f, length, 0.60f, 4.67f, 0.34f, 4.54f, 0.26f, 0.18f, 0.26f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.84f, length, 0.97f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.48f);
            p.TopLight(c.Lighter, 0.76f);

            // Vidros com moldura cromada: janelinha traseira, porta de trás e porta da frente.
            p.Poly(K.Chrome, 1.00f, 0.98f, 1.40f, 1.37f, 1.52f, 1.41f, 2.68f, 1.41f, 2.78f, 1.37f,
                3.30f, 0.99f, 3.30f, 0.97f);
            p.Poly(K.Black, 1.03f, 1.00f, 1.41f, 1.35f, 1.52f, 1.39f, 2.67f, 1.39f, 2.76f, 1.36f,
                3.26f, 1.00f);
            p.Poly(K.Glass, 1.12f, 1.01f, 1.42f, 1.30f, 1.50f, 1.30f, 1.50f, 1.01f);
            K.Pane(p, 1.56f, 2.30f, 1.01f, 1.37f, 0.07f);
            K.Pane(p, 2.38f, 3.20f, 1.01f, 1.37f, 0.07f, 0.42f);
            p.Poly(K.GlassMid, 3.38f, 0.97f, 2.84f, 1.42f, 2.80f, 1.42f, 3.32f, 0.97f); // para-brisa

            // Portas, maçanetas cromadas e retrovisor na cor do carro.
            K.Door(p, c, 1.54f, 2.34f, 0.32f, 1.00f);
            K.Door(p, c, 2.34f, 3.36f, 0.32f, 0.98f);
            K.Handle(p, c, 1.62f, 0.90f, K.Chrome);
            K.Handle(p, c, 2.42f, 0.90f, K.Chrome);
            K.Mirror(p, c.Base, 3.22f, 0.99f);

            // Friso de proteção com o filete cromado.
            p.Rect(K.Black, 0f, 0.52f, length, 0.60f);
            p.Rect(K.Chrome, 0f, 0.555f, length, 0.555f + px);

            K.Wells(p, 0.38f, 0.40f, 0.41f, 0.30f);

            // Lanterna traseira larga e o farol fino no bico.
            p.Rect(K.LampRed, 0.03f, 0.72f, 0.16f, 0.94f);
            p.Rect(K.LampAmber, 0.03f, 0.66f, 0.12f, 0.72f);
            p.Rect(K.LampClear, 4.52f, 0.66f, length, 0.76f);
            p.Rect(K.LampAmber, 4.42f, 0.66f, 4.52f, 0.74f);

            p.ClipToBody();

            // Para-choques escuros com o filete cromado.
            K.RearBumper(p, K.Grey, 0.42f, 0.30f, 0.62f);
            p.Rect(K.Chrome, 0f, 0.52f, 0.42f, 0.52f + px);
            K.FrontBumper(p, K.Grey, 4.36f, length, 0.26f, 0.62f);
            p.Rect(K.Chrome, 4.36f, 0.52f, length - 0.03f, 0.52f + px);

            K.Exhaust(p, 0.06f, 0.32f, 0.22f, 0.28f);
        }
    }
}
