using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Golzera Bola GTI 16V: o Gol de segunda geração ("bola") de duas portas feito no Brasil em 1996. A forma
    /// foi traçada numa vista de lado sem perspectiva: a traseira curta com a tampa inclinada e o aerofólio
    /// no fim do teto, a lanterna em pé na quina, o teto reto, o vidro lateral de trás com a ponta inclinada,
    /// a porta comprida, o para-brisa deitado e o capô com a bolha caindo até o farol.
    /// Detalhes: os para-choques e as saias da cor do carro com o vinco baixo que corre pela lateral, o friso
    /// preto, a coluna do meio preta, as molduras pretas dos vidros, o retrovisor da cor do carro, a maçaneta
    /// preta, a tampa do tanque, o farol, o farol de neblina e as rodas de cinco raios.
    /// Medidas: 2,47 m de entre-eixos e 1,38 m de altura; o comprimento ficou o do traçado, 3,86 m.
    /// </summary>
    internal static class GolzeraBolaGtiArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 Well = new Color32(12, 12, 16, 255);
        private static readonly Color32 Frame = new Color32(20, 20, 24, 255);
        private static readonly Color32 Trim = new Color32(40, 40, 44, 255);
        private static readonly Color32 TrimLight = new Color32(76, 76, 82, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampRed = new Color32(176, 30, 38, 255);
        private static readonly Color32 LampRedDark = new Color32(90, 34, 40, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "golzera_bola_gti",
                inspiration = "Volkswagen Gol GTI 16V 1996 (segunda geração, 2 portas, feito no Brasil)",
                widthM = 1.64f,
                heightM = 1.40f,
                wheelbaseM = 2.47f,
                rearOverhangM = 0.613f,
                frontOverhangM = 0.774f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.GolBolaFive
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,613
            float front = p.FrontAxleX; // 3,083

            // Lataria: tampa traseira inclinada, teto reto, para-brisa deitado e o capô com a bolha até o farol;
            // os para-choques entram no contorno.
            p.Poly(c.Base, 0.054f, 0.915f, 0.054f, 0.865f, 0.037f, 0.814f, 0.037f, 0.763f, 0.044f, 0.712f,
                0.041f, 0.661f, 0.034f, 0.61f, 0.02f, 0.56f, 0f, 0.509f, 0f, 0.458f, 0.01f, 0.407f, 0.02f, 0.356f, 0.037f, 0.305f, 0.037f, 0.204f,
                0.1f, 0.173f, 0.26f, 0.168f, 0.3f, 0.153f, 1f, 0.153f, 2.7f, 0.153f, 3.3f, 0.158f, 3.45f, 0.168f, 3.795f, 0.173f, 3.816f, 0.204f,
                3.812f, 0.254f, 3.823f, 0.305f, 3.857f, 0.356f, 3.857f, 0.407f, 3.853f, 0.458f, 3.846f, 0.509f, 3.812f, 0.56f, 3.809f, 0.61f, 3.795f, 0.661f,
                3.761f, 0.712f, 3.72f, 0.741f, 3.67f, 0.768f, 3.62f, 0.789f, 3.57f, 0.803f, 3.52f, 0.82f, 3.47f, 0.841f, 3.42f, 0.862f, 3.37f, 0.879f,
                3.32f, 0.889f, 3.27f, 0.896f, 3.22f, 0.899f, 3.17f, 0.903f, 3.12f, 0.906f, 3.07f, 0.903f, 3.02f, 0.906f, 2.97f, 0.913f, 2.92f, 0.921f,
                2.87f, 0.924f, 2.82f, 0.941f, 2.77f, 0.965f, 2.72f, 0.975f, 2.67f, 1.01f, 2.62f, 1.045f, 2.57f, 1.079f, 2.52f, 1.114f, 2.47f, 1.148f,
                2.42f, 1.18f, 2.37f, 1.214f, 2.32f, 1.245f, 2.27f, 1.277f, 2.22f, 1.307f, 2.17f, 1.324f, 2.12f, 1.336f, 2.07f, 1.346f, 2.02f, 1.353f,
                1.97f, 1.356f, 1.92f, 1.363f, 1.82f, 1.37f, 1.67f, 1.376f, 1.52f, 1.38f, 1.27f, 1.38f, 1.12f, 1.376f, 0.97f, 1.37f, 0.87f, 1.363f,
                0.72f, 1.349f, 0.62f, 1.336f, 0.52f, 1.324f, 0.47f, 1.314f, 0.44f, 1.302f, 0.42f, 1.221f, 0.37f, 1.186f, 0.32f, 1.148f, 0.27f, 1.111f,
                0.22f, 1.072f, 0.17f, 1.027f, 0.12f, 0.98f, 0.07f, 0.975f, 0.061f, 0.966f);
            p.SealBody();

            // Luz: acima da cintura mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.895f, 2.7f, 0.885f, 3.6f, 0.783f, 3.9f, 0.783f, 3.9f, 1.454f, 0f, 1.454f);
            p.TopLight(c.Lighter, 0.966f);
            p.Line(c.Lighter, 2.8f, 0.895f, 3.6f, 0.804f);
            p.Line(c.Lighter, 0.02f, 0.376f, 3.82f, 0.376f);
            p.Line(c.Dark, 0.02f, 0.361f, 3.82f, 0.361f);

            // Vidro de trás estreito ao longo da tampa e o recorte da tampa.
            p.Poly(Glass, 0.07f, 0.971f, 0.43f, 1.297f, 0.475f, 1.287f, 0.12f, 0.961f);
            p.Line(GlassLight, 0.1f, 0.974f, 0.45f, 1.287f);
            p.Line(c.Darker, 0.62f, 1.332f, 0.22f, 0.941f);
            p.Line(c.Darker, 0.22f, 0.941f, 0.15f, 0.885f);
            p.Line(Frame, 0.02f, 0.966f, 0.1f, 0.997f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Dark, rear, 0.288f, 0.405f, 0.39f);
            p.Ellipse(c.Dark, front, 0.288f, 0.405f, 0.39f);
            p.Ellipse(c.Base, rear, 0.288f, 0.395f, 0.382f);
            p.Ellipse(c.Base, front, 0.288f, 0.395f, 0.382f);

            // Vidro lateral de trás com a ponta inclinada, a coluna do meio preta e o vidro da porta.
            p.Poly(Frame, 0.45f, 0.956f, 1.43f, 0.9f, 1.43f, 1.343f, 0.79f, 1.312f, 0.72f, 1.282f);
            p.Poly(Glass, 0.5f, 0.971f, 1.32f, 0.941f, 1.32f, 1.287f, 0.8f, 1.287f, 0.75f, 1.261f);
            p.Poly(GlassLight, 0.55f, 0.974f, 1.31f, 0.946f, 1.31f, 1.277f, 0.805f, 1.277f, 0.76f, 1.256f);
            p.Poly(Frame, 1.43f, 0.89f, 2.48f, 0.885f, 2.44f, 0.966f, 2.28f, 1.17f, 2.13f, 1.307f, 1.43f, 1.317f);
            p.Poly(Glass, 1.46f, 0.91f, 2.42f, 0.905f, 2.39f, 0.966f, 2.24f, 1.16f, 2.1f, 1.277f, 1.46f, 1.282f);
            p.Poly(GlassLight, 1.47f, 0.918f, 2.4f, 0.912f, 2.375f, 0.966f, 2.23f, 1.152f, 2.095f, 1.268f, 1.47f, 1.271f);

            // Para-brisa deitado e o limpador.
            p.Poly(GlassLight, 2.14f, 1.332f, 2.82f, 0.941f, 2.77f, 0.936f, 2.11f, 1.317f);
            p.Line(Frame, 2.79f, 0.941f, 2.88f, 0.961f);

            // Retrovisor da cor do carro com o pé preto.
            p.Poly(Frame, 2.36f, 0.844f, 2.64f, 0.844f, 2.56f, 0.926f, 2.4f, 0.936f);
            p.Ellipse(c.Dark, 2.465f, 0.921f, 0.072f, 0.072f);
            p.Ellipse(c.Base, 2.465f, 0.921f, 0.062f, 0.062f);
            p.Line(c.Lighter, 2.43f, 0.966f, 2.49f, 0.971f);

            // Recortes da porta, a maçaneta preta e a tampa do tanque.
            p.Line(c.Darker, 1.405f, 0.895f, 1.39f, 0.56f);
            p.Line(c.Darker, 1.39f, 0.56f, 1.4f, 0.295f);
            p.Line(c.Darker, 1.4f, 0.295f, 1.43f, 0.265f);
            p.Line(c.Darker, 1.43f, 0.265f, 2.66f, 0.265f);
            p.Line(c.Darker, 2.66f, 0.905f, 2.665f, 0.265f);
            p.Rect(Frame, 1.43f, 0.712f, 1.63f, 0.753f);
            p.Rect(TrimLight, 1.45f, 0.738f, 1.61f, 0.748f);
            p.Poly(c.Darker, 0.29f, 0.727f, 0.3f, 0.712f, 0.46f, 0.712f, 0.47f, 0.727f, 0.47f, 0.829f, 0.46f, 0.844f,
                0.3f, 0.844f, 0.29f, 0.829f);
            p.Poly(c.Base, 0.3f, 0.732f, 0.31f, 0.722f, 0.45f, 0.722f, 0.46f, 0.732f, 0.46f, 0.824f, 0.45f, 0.834f,
                0.31f, 0.834f, 0.3f, 0.824f);

            // Lanterna em pé na quina.
            p.Poly(Frame, 0.04f, 0.661f, 0.145f, 0.661f, 0.145f, 0.895f, 0.05f, 0.885f, 0.04f, 0.814f);
            p.Poly(LampRed, 0.05f, 0.72f, 0.135f, 0.72f, 0.135f, 0.885f, 0.055f, 0.877f, 0.05f, 0.824f);
            p.Poly(LampRedDark, 0.05f, 0.671f, 0.135f, 0.671f, 0.135f, 0.715f, 0.05f, 0.715f);

            // Farol, as junções dos para-choques e o farol de neblina.
            p.Poly(c.Darker, 3.635f, 0.666f, 3.665f, 0.697f, 3.785f, 0.697f, 3.795f, 0.621f, 3.65f, 0.605f);
            p.Poly(LampLens, 3.645f, 0.661f, 3.67f, 0.687f, 3.775f, 0.687f, 3.783f, 0.628f, 3.655f, 0.615f);
            p.Rect(Frame, 3.765f, 0.621f, 3.79f, 0.687f);
            p.Line(c.Darker, 3.56f, 0.6f, 3.81f, 0.6f);
            p.Line(c.Darker, 0.01f, 0.58f, 0.36f, 0.58f);
            p.Poly(c.Darker, 3.725f, 0.249f, 3.8f, 0.249f, 3.805f, 0.321f, 3.725f, 0.321f);
            p.Poly(LampLens, 3.735f, 0.26f, 3.795f, 0.26f, 3.795f, 0.31f, 3.735f, 0.31f);
            p.Line(c.Dark, 3.45f, 0.209f, 3.82f, 0.214f);
            p.Line(c.Dark, 0.03f, 0.214f, 0.25f, 0.214f);

            // Friso preto pela lateral.
            p.Poly(Trim, 0.84f, 0.493f, 2.78f, 0.493f, 2.8f, 0.511f, 2.78f, 0.529f, 0.84f, 0.529f, 0.825f, 0.511f);
            p.Line(TrimLight, 0.85f, 0.526f, 2.78f, 0.526f);
            p.Line(c.Darker, 1.395f, 0.493f, 1.395f, 0.529f);
            p.Line(c.Darker, 2.663f, 0.493f, 2.663f, 0.529f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.288f, 0.385f, 0.373f);
            p.Ellipse(Well, front, 0.288f, 0.385f, 0.373f);

            p.ClipToBody();

            // Aerofólio no fim do teto.
            p.Poly(c.Dark, 0.43f, 1.327f, 0.45f, 1.348f, 0.66f, 1.363f, 0.67f, 1.343f, 0.62f, 1.322f, 0.47f, 1.297f);
            p.Poly(c.Light, 0.445f, 1.329f, 0.46f, 1.341f, 0.65f, 1.355f, 0.655f, 1.345f, 0.62f, 1.329f, 0.47f, 1.307f);
        }
    }
}
