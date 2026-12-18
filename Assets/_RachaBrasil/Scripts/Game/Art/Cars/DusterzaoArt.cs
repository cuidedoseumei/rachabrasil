using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Dusterzão 4x4: o Renault Duster de primeira geração de 2015, alto e quadrado, com a traseira
    /// reta, o rack no teto, as caixas de roda e a saia em plástico preto, a vigia lateral atrás da
    /// porta e o vão livre alto. Medidas da ficha de fábrica: 4,32 m de comprimento, 2,67 m de
    /// entre-eixos, 1,70 m de altura com o rack.
    /// </summary>
    internal static class DusterzaoArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "dusterzao_4x4",
                inspiration = "Renault Duster 2.0 16V 4x4 2015 (primeira geração)",
                widthM = 1.82f,
                heightM = 1.695f,
                wheelbaseM = 2.673f,
                rearOverhangM = 0.82f,
                frontOverhangM = 0.82f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.FourWindow
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.82f;   // 4,315
            float px = p.Pixel;

            // Lataria: traseira quase vertical, teto reto e alto, para-brisa inclinado e o capô alto
            // e curto caindo até a frente reta.
            p.Poly(c.Base,
                0.12f, 0.40f, 0.03f, 0.46f, 0.02f, 0.70f, 0.03f, 0.95f, 0.05f, 1.20f, 0.08f, 1.40f,
                0.12f, 1.52f, 0.22f, 1.60f, 0.50f, 1.625f, 2.10f, 1.625f, 2.30f, 1.59f, 2.42f, 1.54f,
                3.20f, 1.10f, 3.70f, 1.05f, 4.05f, 1.01f, 4.24f, 0.97f, 4.30f, 0.88f, length, 0.62f,
                4.28f, 0.45f, 4.18f, 0.40f, 4.00f, 0.36f, 0.50f, 0.34f, 0.30f, 0.37f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.94f, length, 1.07f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.62f);
            p.TopLight(c.Lighter, 0.90f);

            // Moldura preta: vigia lateral, vidro da porta de trás, coluna do meio e vidro da frente.
            p.Poly(K.Black, 0.40f, 1.11f, 0.42f, 1.46f, 0.50f, 1.555f, 2.26f, 1.555f, 3.10f, 1.08f);
            K.Pane(p, 0.46f, 1.02f, 1.12f, 1.52f, 0.07f, 0f, 0.06f);
            K.Pane(p, 1.12f, 1.96f, 1.11f, 1.53f, 0.07f);
            K.Pane(p, 2.06f, 3.04f, 1.10f, 1.52f, 0.07f, 0.70f);
            p.Poly(K.GlassMid, 3.20f, 1.10f, 2.44f, 1.54f, 2.39f, 1.54f, 3.13f, 1.10f); // para-brisa

            // Portas, maçanetas e retrovisor pretos.
            K.Door(p, c, 1.16f, 2.02f, 0.46f, 1.11f);
            K.Door(p, c, 2.02f, 3.12f, 0.46f, 1.09f);
            K.Handle(p, c, 1.26f, 0.98f, K.Black);
            K.Handle(p, c, 2.12f, 0.98f, K.Black);
            K.Mirror(p, K.Black, 3.00f, 1.10f);

            // Vinco alto e a saia de plástico preto com o friso de proteção.
            p.Line(c.Darker, 0.10f, 0.92f, 4.20f, 0.88f);
            p.Rect(K.BlackLight, 0.02f, 0.34f, length, 0.48f);
            p.Rect(K.Black, 0.02f, 0.48f - px, length, 0.48f);
            p.Rect(K.Grey, 4.06f, 0.38f, length, 0.44f);
            p.Rect(K.Grey, 0.02f, 0.40f, 0.30f, 0.45f);

            // Caixas de roda com o arco de plástico preto.
            K.Flares(p, K.BlackLight, 0.48f, 0.50f, 0.36f);
            K.Wells(p, 0.42f, 0.44f, 0.44f, 0.36f);

            // Lanterna vertical na quina e o farol grande.
            p.Poly(K.LampRed, 0.03f, 0.96f, 0.06f, 1.24f, 0.22f, 1.24f, 0.24f, 0.98f);
            p.Rect(K.LampAmber, 0.06f, 1.02f, 0.16f, 1.07f);
            p.Poly(K.LampClear, 3.95f, 1.00f, 4.20f, 0.94f, 4.27f, 0.86f, 4.00f, 0.88f);
            p.Poly(K.GlassMid, 3.95f, 1.00f, 4.02f, 0.99f, 4.03f, 0.88f, 4.00f, 0.88f);

            p.ClipToBody();

            // Rack no teto com os dois pés.
            p.Rect(K.Black, 0.30f, 1.66f, 2.12f, 1.69f);
            p.Rect(K.Black, 0.28f, 1.62f, 0.40f, 1.69f);
            p.Rect(K.Black, 2.00f, 1.62f, 2.14f, 1.69f);
            p.Rect(K.Grey, 0.40f, 1.69f - px, 2.00f, 1.69f);

            K.Exhaust(p, 0.10f, 0.30f, 0.33f, 0.38f);
        }
    }
}
