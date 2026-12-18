using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Golzera Bola GTI 16V: o Gol de segunda geração ("bola") de duas portas feito no Brasil em
    /// 1996, medido numa foto de lado do GTI 16V: a coluna do meio preta e larga atrás da porta
    /// comprida, o vidro de trás grande, a traseira arredondada com o aerofólio no fim do teto, o
    /// capô com a bolha do motor de duplo comando, o vinco que passa pela lateral e pelos
    /// para-choques, o logotipo GTI 16V atrás da caixa de roda, a parte de baixo da saia e dos
    /// para-choques em preto fosco e a ponteira cromada. Medidas da ficha de fábrica: 3,84 m de
    /// comprimento, 2,47 m de entre-eixos, 1,38 m de altura.
    /// </summary>
    internal static class GolzeraBolaGtiArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "golzera_bola_gti",
                inspiration = "Volkswagen Gol GTI 2.0 16V 1996 (segunda geração, 2 portas, feito no Brasil)",
                widthM = 1.64f,
                heightM = 1.38f,
                wheelbaseM = 2.47f,
                rearOverhangM = 0.63f,
                frontOverhangM = 0.74f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.GolGtiFive
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.74f;   // 3,84
            float px = p.Pixel;

            // Lataria medida na foto do GTI 16V: traseira arredondada com o aerofólio no fim do teto,
            // teto reto, para-brisa deitado e o capô comprido caindo até o farol.
            p.Poly(c.Base,
                0.18f, 0.22f, 0.07f, 0.25f, 0.02f, 0.30f, 0.005f, 0.40f, 0.005f, 0.60f, 0.03f, 0.63f,
                0.06f, 0.74f, 0.07f, 0.97f, 0.12f, 1.07f, 0.26f, 1.19f, 0.38f, 1.27f, 0.40f, 1.30f,
                0.55f, 1.34f, 0.72f, 1.36f, 0.95f, 1.37f, 1.65f, 1.37f, 1.90f, 1.355f, 2.07f, 1.32f,
                2.31f, 1.21f, 2.51f, 1.07f, 2.64f, 0.945f, 2.75f, 0.925f, 3.00f, 0.905f, 3.33f, 0.84f,
                3.60f, 0.78f, 3.73f, 0.72f, 3.80f, 0.66f, 3.83f, 0.58f, length, 0.50f, 3.83f, 0.33f,
                3.76f, 0.26f, 3.50f, 0.24f, 0.34f, 0.24f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.80f, length, 0.92f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.46f);
            p.TopLight(c.Lighter, 0.72f);

            // Vidros com a moldura preta: o de trás grande até a coluna do meio larga e preta (atrás da
            // porta comprida das duas portas) e o vidro da porta.
            p.Poly(K.Black, 0.50f, 0.935f, 0.60f, 1.10f, 0.74f, 1.25f, 0.88f, 1.31f, 1.95f, 1.315f,
                2.04f, 1.29f, 2.58f, 0.935f);
            p.Poly(K.Glass, 0.555f, 0.955f, 0.64f, 1.10f, 0.77f, 1.235f, 0.90f, 1.285f, 1.40f, 1.285f,
                1.40f, 0.955f);
            p.Poly(K.GlassMid, 0.77f, 1.235f, 0.90f, 1.285f, 1.40f, 1.285f, 1.40f, 1.235f);
            p.Poly(K.GlassLight, 1.06f, 0.955f, 1.18f, 1.285f, 1.23f, 1.285f, 1.11f, 0.955f);
            K.Pane(p, 1.54f, 2.52f, 0.945f, 1.285f, 0.07f, 0.56f);
            p.Poly(K.GlassMid, 2.66f, 0.94f, 2.08f, 1.325f, 2.04f, 1.325f, 2.60f, 0.94f); // para-brisa

            // Porta comprida, maçaneta e retrovisor na cor do carro.
            K.Door(p, c, 1.46f, 2.70f, 0.30f, 0.935f);
            K.Handle(p, c, 1.52f, 0.77f, K.Black);
            K.Mirror(p, c.Base, 2.46f, 0.93f);

            // Bolha do capô: a sombra embaixo do ressalto.
            p.Line(c.Dark, 2.88f, 0.895f, 3.30f, 0.835f);

            // Vinco da lateral, que passa pelos para-choques, o vinco de baixo e a saia na cor do carro.
            p.Line(c.Darker, 0.01f, 0.60f, 3.83f, 0.60f);
            p.Line(c.Lighter, 0.01f, 0.60f + px, 3.83f, 0.60f + px);
            p.Line(c.Dark, 0.95f, 0.42f, 2.80f, 0.42f);
            p.Line(c.Lighter, 0.95f, 0.30f, 2.80f, 0.30f);

            // Saia e para-choques com a parte de baixo em preto fosco.
            p.Rect(K.BlackLight, 0f, 0.24f, length, 0.31f);

            K.Wells(p, 0.35f, 0.37f, 0.38f, 0.29f);

            // Lanterna em pé na quina, vermelho escuro, com contorno e a luz de ré embaixo.
            K.Lamp(p, 0.035f, 0.64f, 0.05f, 0.97f, 0.10f, 1.03f, 0.17f, 1.00f, 0.17f, 0.66f, 0.14f, 0.63f);
            p.Rect(new Color32(214, 70, 70, 255), 0.07f, 0.92f, 0.14f, 0.94f);
            p.Rect(K.LampClear, 0.06f, 0.67f, 0.14f, 0.70f);

            // Logotipo GTI 16V escuro no vinco, atrás da caixa de roda.
            p.Rect(new Color32(58, 58, 64, 255), 0.98f, 0.62f, 1.08f, 0.645f);
            p.Rect(K.Chrome, 0.98f, 0.645f - px, 1.08f, 0.645f);

            // Farol e a lanterninha da frente.
            p.Poly(K.LampClear, 3.64f, 0.70f, 3.73f, 0.72f, 3.80f, 0.66f, 3.81f, 0.61f, 3.64f, 0.61f);
            p.Rect(K.LampAmber, 3.58f, 0.62f, 3.63f, 0.68f);

            p.ClipToBody();

            // Sombra do aerofólio em cima do vidro de trás e a antena deitada no teto.
            p.Line(K.Black, 0.40f, 1.29f, 0.56f, 1.325f);
            p.Line(K.Black, 0.98f, 1.37f, 0.86f, 1.50f);

            // Para-choque dianteiro na cor do carro, com o vinco e o defletor preto embaixo; o de trás
            // com a borda preta e a ponteira cromada.
            K.FrontBumper(p, c.Base, 3.44f, length, 0.26f, 0.60f);
            p.Line(c.Darker, 3.44f, 0.60f, length - 0.01f, 0.60f);
            p.Rect(K.Black, 3.46f, 0.20f, 3.74f, 0.27f);
            p.Rect(K.Black, 0.04f, 0.24f, 0.30f, 0.28f);

            K.ExhaustTip(p, 0.16f, 0.215f);
        }
    }
}
