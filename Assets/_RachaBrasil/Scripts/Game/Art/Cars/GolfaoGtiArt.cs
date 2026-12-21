using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Golfão GTI: o Golf de quarta geração feito em São José dos Pinhais (PR) em 2003, de 4 portas como
    /// todo Golf nacional. A forma foi traçada numa vista de lado sem perspectiva: a traseira quase em pé com
    /// o vidro de trás estreito e o aerofólio no fim do teto, a coluna de trás grossa, o teto alto e reto, o
    /// para-brisa deitado e o capô comprido descendo até o farol.
    /// Detalhes: as quatro portas com o recorte curvo da porta de trás, a coluna do meio preta, a divisão do
    /// vidro da porta de trás, os frisos da cor do carro nas portas e no para-choque, a lanterna em ponta, a
    /// tampa do tanque redonda, as maçanetas, o retrovisor, o pisca no para-lama, o farol, a parte de baixo
    /// preta dos para-choques com a ponteira, e as rodas de raios cruzados.
    /// Medidas: 2,515 m de entre-eixos e 1,44 m de altura; o comprimento ficou o do traçado, 4,04 m.
    /// </summary>
    internal static class GolfaoGtiArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 Well = new Color32(12, 12, 16, 255);
        private static readonly Color32 Frame = new Color32(20, 20, 24, 255);
        private static readonly Color32 Trim = new Color32(40, 40, 44, 255);
        private static readonly Color32 TrimLight = new Color32(76, 76, 82, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampRed = new Color32(150, 26, 34, 255);
        private static readonly Color32 LampRedDark = new Color32(96, 20, 28, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "golfao_gti",
                inspiration = "Volkswagen Golf GTI 1.8 20V Turbo 2003 (quarta geração, 4 portas, feito no Brasil)",
                widthM = 1.74f,
                heightM = 1.45f,
                wheelbaseM = 2.515f,
                rearOverhangM = 0.731f,
                frontOverhangM = 0.797f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.GolfGtiCross
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,731
            float front = p.FrontAxleX; // 3,246

            // Lataria: traseira quase em pé, teto alto e reto, para-brisa deitado e o capô comprido até o
            // farol; os para-choques entram no contorno.
            p.Poly(c.Base, 0.149f, 0.99f, 0.118f, 0.939f, 0.104f, 0.887f, 0.097f, 0.836f, 0.094f, 0.784f,
                0.094f, 0.733f, 0.094f, 0.681f, 0.048f, 0.63f, 0f, 0.578f, 0.003f, 0.527f, 0.007f, 0.475f, 0.014f, 0.424f, 0.031f, 0.373f, 0.048f, 0.321f,
                0.045f, 0.27f, 0.066f, 0.218f, 0.33f, 0.213f, 0.37f, 0.187f, 1.1f, 0.172f, 2.92f, 0.172f, 3.45f, 0.187f, 3.62f, 0.187f, 3.834f, 0.193f,
                3.945f, 0.218f, 3.973f, 0.27f, 3.994f, 0.321f, 4.015f, 0.373f, 4.042f, 0.424f, 4.042f, 0.527f, 4.011f, 0.578f, 3.97f, 0.63f, 3.949f, 0.681f,
                3.911f, 0.733f, 3.87f, 0.774f, 3.87f, 0.774f, 3.82f, 0.796f, 3.77f, 0.813f, 3.72f, 0.831f, 3.67f, 0.842f, 3.62f, 0.855f, 3.57f, 0.87f,
                3.52f, 0.881f, 3.47f, 0.891f, 3.42f, 0.902f, 3.37f, 0.913f, 3.32f, 0.92f, 3.27f, 0.93f, 3.22f, 0.938f, 3.17f, 0.945f, 3.12f, 0.955f,
                3.07f, 0.962f, 3.02f, 0.966f, 2.97f, 0.981f, 2.92f, 0.988f, 2.87f, 1.02f, 2.82f, 1.055f, 2.77f, 1.088f, 2.72f, 1.12f, 2.67f, 1.152f,
                2.62f, 1.183f, 2.57f, 1.212f, 2.52f, 1.241f, 2.47f, 1.273f, 2.42f, 1.298f, 2.37f, 1.322f, 2.32f, 1.351f, 2.27f, 1.373f, 2.22f, 1.387f,
                2.17f, 1.401f, 2.12f, 1.408f, 2.07f, 1.415f, 2.02f, 1.422f, 1.97f, 1.426f, 1.92f, 1.429f, 1.82f, 1.437f, 1.67f, 1.44f, 1.37f, 1.44f,
                1.22f, 1.437f, 1.07f, 1.429f, 0.97f, 1.426f, 0.87f, 1.419f, 0.77f, 1.412f, 0.67f, 1.405f, 0.57f, 1.397f, 0.47f, 1.387f, 0.42f, 1.38f,
                0.4f, 1.36f, 0.37f, 1.33f, 0.32f, 1.268f, 0.27f, 1.208f, 0.22f, 1.147f, 0.17f, 1.088f, 0.14f, 1.041f);
            p.SealBody();

            // Luz: acima da cintura mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.944f, 2.8f, 0.923f, 3.8f, 0.8f, 4.1f, 0.8f, 4.1f, 1.484f, 0f, 1.484f);
            p.TopLight(c.Lighter, 0.99f);
            p.Line(c.Lighter, 2.9f, 0.908f, 3.8f, 0.805f);

            // Vidro de trás estreito ao longo da tampa e o recorte da tampa.
            p.Poly(Glass, 0.118f, 1.021f, 0.41f, 1.376f, 0.455f, 1.371f, 0.17f, 1.011f);
            p.Line(GlassLight, 0.15f, 1.026f, 0.43f, 1.366f);
            p.Line(c.Darker, 0.555f, 1.386f, 0.32f, 1.113f);
            p.Line(c.Darker, 0.32f, 1.113f, 0.24f, 0.964f);
            p.Line(Frame, 0.07f, 1.026f, 0.12f, 1.036f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Dark, rear, 0.316f, 0.39f, 0.375f);
            p.Ellipse(c.Dark, front, 0.316f, 0.39f, 0.375f);
            p.Ellipse(c.Lighter, rear, 0.316f, 0.38f, 0.367f);
            p.Ellipse(c.Lighter, front, 0.316f, 0.38f, 0.367f);
            p.Ellipse(c.Base, rear, 0.316f, 0.372f, 0.36f);
            p.Ellipse(c.Base, front, 0.316f, 0.372f, 0.36f);

            // Vidros: o da porta de trás com a divisão, a coluna do meio preta e o da porta da frente.
            p.Poly(Frame, 0.8f, 0.928f, 2.7f, 0.913f, 2.62f, 0.99f, 2.42f, 1.196f, 2.25f, 1.314f, 1.9f, 1.355f,
                0.95f, 1.36f, 0.84f, 1.33f, 0.79f, 1.247f, 0.775f, 1.041f);
            p.Poly(Glass, 0.83f, 0.964f, 1.625f, 0.957f, 1.625f, 1.321f, 0.95f, 1.33f, 0.86f, 1.299f, 0.82f, 1.216f,
                0.815f, 1.041f);
            p.Poly(GlassLight, 0.84f, 0.969f, 1.615f, 0.963f, 1.615f, 1.311f, 0.955f, 1.319f, 0.87f, 1.291f,
                0.83f, 1.214f, 0.825f, 1.041f);
            p.Rect(Frame, 1.1f, 0.964f, 1.135f, 1.33f);
            p.Poly(Glass, 1.8f, 0.951f, 2.6f, 0.941f, 2.55f, 1.031f, 2.4f, 1.186f, 2.22f, 1.294f, 1.92f, 1.328f,
                1.8f, 1.33f);
            p.Poly(GlassLight, 1.81f, 0.957f, 2.58f, 0.947f, 2.535f, 1.031f, 2.39f, 1.178f, 2.215f, 1.283f,
                1.92f, 1.317f, 1.81f, 1.319f);

            // Para-brisa deitado e o limpador.
            p.Poly(GlassLight, 2.18f, 1.386f, 2.95f, 0.986f, 2.88f, 0.982f, 2.15f, 1.373f);
            p.Line(Frame, 2.88f, 0.99f, 2.99f, 0.985f);

            // Retrovisor da cor do carro com o pé preto.
            p.Poly(Frame, 2.58f, 0.908f, 2.83f, 0.908f, 2.76f, 0.99f, 2.6f, 1.011f);
            p.Poly(c.Dark, 2.62f, 0.913f, 2.77f, 0.913f, 2.79f, 0.944f, 2.78f, 1.041f, 2.75f, 1.067f, 2.65f, 1.067f,
                2.62f, 1.041f);
            p.Poly(c.Base, 2.63f, 0.923f, 2.76f, 0.923f, 2.78f, 0.949f, 2.77f, 1.036f, 2.745f, 1.057f, 2.655f, 1.057f,
                2.63f, 1.036f);
            p.Line(c.Lighter, 2.65f, 1.047f, 2.745f, 1.047f);

            // Recortes das portas: a porta de trás com o recorte curvo na coluna e a porta da frente.
            p.Line(c.Darker, 0.87f, 1.386f, 0.78f, 1.247f);
            p.Line(c.Darker, 0.78f, 1.247f, 0.745f, 1.072f);
            p.Line(c.Darker, 0.745f, 1.072f, 0.79f, 0.939f);
            p.Line(c.Darker, 0.79f, 0.939f, 0.95f, 0.784f);
            p.Line(c.Darker, 0.95f, 0.784f, 1.05f, 0.599f);
            p.Line(c.Darker, 1.05f, 0.599f, 1.11f, 0.373f);
            p.Line(c.Darker, 1.11f, 0.373f, 1.18f, 0.27f);
            p.Line(c.Darker, 1.18f, 0.27f, 2.8f, 0.27f);
            p.Line(c.Darker, 1.735f, 0.918f, 1.74f, 0.27f);
            p.Line(c.Darker, 2.765f, 0.959f, 2.8f, 0.887f);
            p.Line(c.Darker, 2.8f, 0.887f, 2.8f, 0.27f);

            // Maçanetas e a tampa do tanque.
            p.Rect(c.Dark, 0.91f, 0.784f, 1.1f, 0.831f);
            p.Rect(c.Lighter, 0.92f, 0.794f, 1.09f, 0.82f);
            p.Rect(c.Dark, 1.8f, 0.784f, 1.98f, 0.831f);
            p.Rect(c.Lighter, 1.81f, 0.794f, 1.97f, 0.82f);
            p.Ellipse(c.Darker, 0.52f, 0.846f, 0.075f, 0.072f);
            p.Ellipse(c.Base, 0.52f, 0.846f, 0.066f, 0.063f);

            // Lanterna em ponta, o pisca no para-lama e o farol.
            p.Poly(LampRedDark, 0.085f, 0.702f, 0.275f, 0.702f, 0.205f, 0.861f, 0.18f, 0.918f, 0.1f, 0.913f, 0.085f, 0.825f);
            p.Poly(LampRed, 0.095f, 0.805f, 0.23f, 0.805f, 0.2f, 0.856f, 0.177f, 0.906f, 0.105f, 0.903f);
            p.Ellipse(c.Dark, 2.97f, 0.748f, 0.05f, 0.022f);
            p.Ellipse(Chrome, 2.97f, 0.748f, 0.04f, 0.014f);
            p.Poly(c.Darker, 3.875f, 0.681f, 3.91f, 0.728f, 3.95f, 0.717f, 3.99f, 0.671f, 4.005f, 0.62f, 3.97f, 0.604f,
                3.9f, 0.625f);
            p.Poly(LampLens, 3.885f, 0.681f, 3.915f, 0.717f, 3.948f, 0.708f, 3.983f, 0.668f, 3.995f, 0.625f,
                3.968f, 0.614f, 3.905f, 0.632f);

            // Frisos da cor do carro nas portas e no para-choque de trás, a soleira e as junções dos para-choques.
            p.Line(c.Lighter, 1.12f, 0.55f, 2.78f, 0.55f);
            p.Line(c.Dark, 1.12f, 0.532f, 2.78f, 0.532f);
            p.Line(c.Lighter, 0.02f, 0.55f, 0.3f, 0.55f);
            p.Line(c.Dark, 0.02f, 0.532f, 0.3f, 0.532f);
            p.Line(c.Lighter, 2.86f, 0.532f, 2.9f, 0.532f);
            p.Line(c.Lighter, 1.15f, 0.256f, 2.88f, 0.256f);
            p.Rect(c.Dark, 1.1f, 0.182f, 2.9f, 0.208f);
            p.Line(c.Darker, 0.03f, 0.635f, 0.36f, 0.635f);
            p.Line(c.Darker, 3.62f, 0.599f, 3.99f, 0.594f);

            // Parte de baixo preta dos para-choques, a ponteira e a entrada de ar da frente.
            p.Poly(Trim, 0.045f, 0.342f, 0.32f, 0.342f, 0.33f, 0.218f, 0.065f, 0.218f);
            p.Rect(Chrome, 0f, 0.239f, 0.12f, 0.27f);
            p.Rect(TrimLight, 0f, 0.247f, 0.12f, 0.254f);
            p.Poly(Trim, 3.62f, 0.187f, 3.97f, 0.203f, 3.99f, 0.249f, 3.62f, 0.249f);
            p.Poly(Trim, 3.86f, 0.28f, 4.02f, 0.28f, 4.03f, 0.403f, 3.88f, 0.403f);
            p.Line(TrimLight, 3.89f, 0.342f, 4.02f, 0.342f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.316f, 0.355f, 0.345f);
            p.Ellipse(Well, front, 0.316f, 0.355f, 0.345f);

            p.ClipToBody();

            // Aerofólio no fim do teto.
            p.Poly(c.Dark, 0.395f, 1.389f, 0.44f, 1.407f, 0.6f, 1.412f, 0.6f, 1.386f, 0.5f, 1.376f, 0.44f, 1.36f);
            p.Poly(c.Light, 0.41f, 1.389f, 0.445f, 1.402f, 0.59f, 1.405f, 0.59f, 1.391f, 0.5f, 1.383f, 0.445f, 1.369f);
        }
    }
}
