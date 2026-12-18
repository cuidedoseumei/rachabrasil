using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Golfão GTI: o Golf de quarta geração de 3 portas de 2003, com o teto comprido e reto, a coluna
    /// traseira bem grossa, a tampa traseira curta com o aerofólio na ponta do teto, para-choques
    /// lisos na cor do carro e o capô baixo caindo até os faróis. Medido de uma foto de lado e ajustado
    /// à ficha de fábrica: 4,15 m de comprimento, 2,52 m de entre-eixos, 1,44 m de altura.
    /// </summary>
    internal static class GolfaoGtiArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "golfao_gti",
                inspiration = "Volkswagen Golf GTI 1.8 20V Turbo 2003 (quarta geração, 3 portas)",
                widthM = 1.74f,
                heightM = 1.44f,
                wheelbaseM = 2.515f,
                rearOverhangM = 0.76f,
                frontOverhangM = 0.87f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.MultiSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.87f;   // 4,145
            float px = p.Pixel;

            // Lataria: traseira curta e quase reta, aerofólio na ponta do teto, teto longo, para-brisa
            // deitado e o capô baixo descendo até o bico arredondado.
            p.Poly(c.Base,
                0.12f, 0.25f, 0.03f, 0.32f, 0.02f, 0.50f, 0.03f, 0.61f, 0.06f, 0.67f, 0.10f, 0.78f,
                0.13f, 0.92f, 0.17f, 1.05f, 0.21f, 1.11f, 0.36f, 1.30f, 0.50f, 1.39f, 0.70f, 1.425f,
                1.10f, 1.44f, 1.90f, 1.435f, 2.18f, 1.41f, 2.30f, 1.37f, 2.96f, 0.985f, 3.20f, 0.95f,
                3.50f, 0.88f, 3.93f, 0.795f, 4.03f, 0.73f, 4.10f, 0.64f, length, 0.50f, 4.13f, 0.38f,
                4.06f, 0.30f, 3.90f, 0.25f, 3.70f, 0.21f, 0.50f, 0.21f, 0.30f, 0.24f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.82f, length, 0.95f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.50f);
            p.TopLight(c.Lighter, 0.76f);

            // Vidro traseiro deitado, visto de lado como uma faixa escura sob o aerofólio.
            p.Poly(K.Glass, 0.21f, 1.11f, 0.37f, 1.29f, 0.42f, 1.29f, 0.27f, 1.11f);

            // Moldura preta: vigia traseira atrás da coluna grossa, coluna do meio e o vidro da porta.
            p.Poly(K.Black, 0.80f, 1.00f, 0.82f, 1.28f, 0.92f, 1.35f, 1.10f, 1.375f, 1.90f, 1.37f,
                2.16f, 1.35f, 2.22f, 1.335f, 2.88f, 0.985f);
            p.Poly(K.Glass, 0.86f, 1.02f, 0.87f, 1.26f, 0.95f, 1.32f, 1.10f, 1.345f, 1.44f, 1.345f,
                1.44f, 1.02f);
            p.Poly(K.GlassMid, 0.88f, 1.275f, 0.95f, 1.32f, 1.10f, 1.345f, 1.44f, 1.345f, 1.44f, 1.275f);
            p.Poly(K.GlassLight, 1.02f, 1.02f, 1.13f, 1.35f, 1.18f, 1.35f, 1.07f, 1.02f);
            K.Pane(p, 1.58f, 2.82f, 1.00f, 1.33f, 0.07f, 0.54f);
            p.Poly(K.GlassMid, 2.96f, 0.985f, 2.32f, 1.37f, 2.27f, 1.37f, 2.90f, 0.985f); // para-brisa

            // Porta comprida, maçaneta na cor do carro e retrovisor.
            K.Door(p, c, 1.60f, 2.94f, 0.22f, 0.99f);
            K.Handle(p, c, 1.68f, 0.84f, c.Lighter);
            K.Mirror(p, c.Base, 2.74f, 0.99f);

            // Vinco baixo entre as rodas, soleira escura e a repetidora de pisca no para-lama.
            p.Rect(c.Darker, 1.14f, 0.55f, 2.90f, 0.55f + px);
            p.Rect(c.Dark, 0.40f, 0.21f, 3.70f, 0.26f);
            p.Rect(K.LampAmber, 3.02f, 0.79f, 3.09f, 0.81f);

            // Emendas dos para-choques lisos.
            p.Line(c.Darker, 0f, 0.62f, 0.34f, 0.63f);
            p.Line(c.Darker, 3.82f, 0.60f, length, 0.58f);

            K.Wells(p, 0.36f, 0.37f, 0.37f, 0.316f);

            // Lanterna traseira na quina, com a faixa clara no meio, e o farol comprido.
            p.Poly(K.LampRed, 0.07f, 0.78f, 0.11f, 0.93f, 0.40f, 0.93f, 0.42f, 0.82f, 0.30f, 0.78f);
            p.Rect(K.LampClear, 0.12f, 0.845f, 0.34f, 0.865f);
            p.Poly(K.LampClear, 3.86f, 0.81f, 3.95f, 0.80f, 4.05f, 0.72f, 4.11f, 0.64f, 3.96f, 0.66f,
                3.86f, 0.72f);
            p.Poly(K.GlassMid, 3.86f, 0.81f, 3.92f, 0.80f, 3.92f, 0.70f, 3.86f, 0.72f);

            p.ClipToBody();

            K.Exhaust(p, 0.06f, 0.26f, 0.20f, 0.25f);
        }
    }
}
