using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Golzera Bola GTI 16V: o Gol de segunda geração ("bola") de 3 portas de 1996, arredondado, com a
    /// tampa traseira inclinada, a coluna traseira grossa, para-choques na cor do carro e o friso
    /// vermelho da GTI, com as rodas de liga. Medidas da ficha de fábrica: 3,84 m de comprimento,
    /// 2,47 m de entre-eixos, 1,38 m de altura.
    /// </summary>
    internal static class GolzeraBolaGtiArt
    {
        private static readonly Color32 GtiRed = new Color32(196, 26, 30, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "golzera_bola_gti",
                inspiration = "Volkswagen Gol GTI 2.0 16V 1996 (segunda geração, 3 portas)",
                widthM = 1.64f,
                heightM = 1.38f,
                wheelbaseM = 2.47f,
                rearOverhangM = 0.63f,
                frontOverhangM = 0.74f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Alloy5
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.74f;   // 3,84
            float px = p.Pixel;

            // Lataria arredondada: tampa traseira inclinada, teto curvo, para-brisa deitado e capô curto.
            p.Poly(c.Base,
                0.04f, 0.30f, 0.03f, 0.86f, 0.06f, 0.98f, 0.18f, 1.14f, 0.36f, 1.30f, 0.56f, 1.36f,
                0.82f, 1.38f, 1.86f, 1.38f, 2.02f, 1.34f, 2.72f, 0.93f, 2.86f, 0.90f, 3.52f, 0.80f,
                3.72f, 0.72f, 3.81f, 0.60f, length, 0.46f, 3.80f, 0.32f, 3.66f, 0.24f, 0.16f, 0.24f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.80f, length, 0.92f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.46f);
            p.TopLight(c.Lighter, 0.72f);

            // Vidros: traseiro lateral pequeno atrás da coluna grossa e o vidro da porta.
            p.Poly(K.Black, 0.40f, 0.95f, 0.44f, 1.20f, 0.58f, 1.32f, 0.84f, 1.35f, 1.86f, 1.35f,
                2.00f, 1.31f, 2.62f, 0.95f);
            p.Poly(K.Glass, 0.62f, 0.97f, 0.64f, 1.20f, 0.74f, 1.29f, 0.86f, 1.32f, 1.12f, 1.32f,
                1.12f, 0.97f);
            p.Poly(K.GlassMid, 0.70f, 1.26f, 0.74f, 1.29f, 0.86f, 1.32f, 1.12f, 1.32f, 1.12f, 1.26f);
            K.Pane(p, 1.20f, 2.56f, 0.96f, 1.32f, 0.07f, 0.58f);
            p.Poly(K.GlassMid, 2.72f, 0.92f, 2.06f, 1.36f, 2.02f, 1.36f, 2.66f, 0.92f); // para-brisa

            // Porta, maçaneta e retrovisor na cor do carro.
            K.Door(p, c, 1.16f, 2.66f, 0.30f, 0.96f);
            K.Handle(p, c, 1.24f, 0.84f, K.Black);
            K.Mirror(p, c.Base, 2.52f, 0.95f);

            // Friso preto de proteção com o filete vermelho da GTI.
            p.Rect(K.Black, 0.06f, 0.50f, 3.78f, 0.57f);
            p.Rect(GtiRed, 0.06f, 0.53f, 3.78f, 0.53f + px);
            p.Rect(c.Dark, 0.40f, 0.24f, 3.30f, 0.30f);

            K.Wells(p, 0.35f, 0.37f, 0.38f, 0.29f);

            // Lanterna traseira e farol com o filete vermelho da grade.
            p.Rect(K.LampRed, 0.03f, 0.66f, 0.12f, 0.86f);
            p.Rect(K.LampAmber, 0.03f, 0.62f, 0.09f, 0.66f);
            p.Rect(K.LampClear, 3.72f, 0.58f, length, 0.68f);
            p.Rect(K.LampAmber, 3.64f, 0.58f, 3.72f, 0.66f);
            p.Rect(GtiRed, 3.74f, 0.70f, 3.81f, 0.71f);

            p.ClipToBody();

            // Para-choques na cor do carro com o friso preto.
            K.RearBumper(p, c.Base, 0.36f, 0.28f, 0.57f);
            p.Rect(K.Black, 0f, 0.50f, 0.36f, 0.54f);
            K.FrontBumper(p, c.Base, 3.48f, length, 0.24f, 0.57f);
            p.Rect(K.Black, 3.48f, 0.50f, length, 0.54f);

            K.Exhaust(p, 0.05f, 0.28f, 0.20f, 0.26f);
        }
    }
}
