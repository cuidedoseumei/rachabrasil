using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Focão II 2.0 16V: o Focus hatch de 4 portas de segunda geração, feito na Argentina e lançado no Brasil
    /// em setembro de 2008 como modelo 2009, já com a frente reestilizada. A forma foi traçada numa vista
    /// de lado sem perspectiva: a traseira em pé com a lanterna comprida subindo pela coluna até o
    /// aerofólio, o vidro de trás em triângulo com a moldura preta, o teto alto em arco, o para-brisa
    /// deitado e o capô comprido até o farol puxado para trás.
    /// Detalhes: o vinco do ombro caindo para a frente, as duas portas com a maçaneta de alça e o friso
    /// da cor do carro, a coluna do meio preta, o retrovisor com a seta, a tampa do tanque redonda, o
    /// para-choque de trás com o refletor e a parte de baixo escura, o farol de neblina na moldura preta e
    /// as rodas de sete pares de raios.
    /// Medidas: 2,64 m de entre-eixos e 1,497 m de altura; o comprimento ficou o do traçado, 4,05 m.
    /// </summary>
    internal static class FocaoDoisArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Well = new Color32(12, 12, 16, 255);
        private static readonly Color32 Frame = new Color32(20, 20, 24, 255);
        private static readonly Color32 Trim = new Color32(40, 40, 44, 255);
        private static readonly Color32 TrimLight = new Color32(76, 76, 82, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 206, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampAmber = new Color32(226, 140, 40, 255);
        private static readonly Color32 LampRed = new Color32(196, 36, 40, 255);
        private static readonly Color32 LampRedLight = new Color32(236, 96, 92, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "focao_dois",
                inspiration = "Ford Focus 2.0 16V 2009 (segunda geração, hatch de 4 portas, feito na Argentina)",
                widthM = 1.84f,
                heightM = 1.497f,
                wheelbaseM = 2.64f,
                rearOverhangM = 0.647f,
                frontOverhangM = 0.763f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.FocusSevenTwin
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,647
            float front = p.FrontAxleX; // 3,287

            // Lataria: traseira em pé, teto alto em arco, para-brisa deitado e o capô comprido até o bico; os
            // para-choques entram no contorno.
            p.Poly(c.Base, 0.07f, 0.84f, 0.07f, 0.791f, 0.07f, 0.742f, 0.065f, 0.693f, 0.005f, 0.644f,
                0f, 0.594f, 0.008f, 0.545f, 0f, 0.496f, 0.01f, 0.447f, 0.03f, 0.398f, 0.07f, 0.348f, 0.19f, 0.299f, 0.3f, 0.255f, 0.34f, 0.221f,
                1f, 0.216f, 3f, 0.216f, 3.6f, 0.225f, 3.8f, 0.25f, 3.9f, 0.262f, 3.98f, 0.28f, 4.03f, 0.299f, 4.03f, 0.348f, 4.02f, 0.398f,
                4.03f, 0.447f, 4.05f, 0.496f, 4.05f, 0.594f, 4.03f, 0.644f, 4.01f, 0.693f, 3.98f, 0.742f, 3.95f, 0.781f, 3.9f, 0.812f, 3.85f, 0.836f,
                3.8f, 0.856f, 3.75f, 0.876f, 3.7f, 0.89f, 3.65f, 0.9f, 3.6f, 0.913f, 3.55f, 0.927f, 3.5f, 0.937f, 3.45f, 0.948f, 3.4f, 0.958f,
                3.35f, 0.967f, 3.3f, 0.981f, 3.25f, 0.985f, 3.2f, 0.991f, 3.15f, 0.998f, 3.1f, 1.002f, 3.05f, 1.013f, 3f, 1.032f, 2.95f, 1.056f,
                2.9f, 1.084f, 2.85f, 1.114f, 2.8f, 1.141f, 2.75f, 1.171f, 2.7f, 1.199f, 2.65f, 1.222f, 2.6f, 1.253f, 2.55f, 1.28f, 2.5f, 1.307f,
                2.45f, 1.331f, 2.4f, 1.354f, 2.35f, 1.38f, 2.3f, 1.403f, 2.25f, 1.421f, 2.2f, 1.436f, 2.15f, 1.45f, 2.1f, 1.463f, 2.05f, 1.47f,
                2f, 1.477f, 1.95f, 1.483f, 1.9f, 1.487f, 1.85f, 1.49f, 1.8f, 1.494f, 1.75f, 1.497f, 1.65f, 1.501f, 1.45f, 1.501f, 1.35f, 1.497f,
                1.25f, 1.49f, 1.15f, 1.483f, 1.05f, 1.473f, 0.95f, 1.459f, 0.85f, 1.443f, 0.75f, 1.421f, 0.7f, 1.401f, 0.65f, 1.377f, 0.6f, 1.352f,
                0.55f, 1.328f, 0.5f, 1.3f, 0.47f, 1.283f, 0.38f, 1.234f, 0.29f, 1.185f, 0.22f, 1.136f, 0.13f, 1.086f, 0.09f, 1.037f, 0.08f, 0.988f,
                0.065f, 0.939f, 0.07f, 0.89f);
            p.SealBody();

            // Luz: acima do vinco do ombro, que cai para a frente, mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.919f, 1.4f, 0.895f, 2.7f, 0.836f, 3.6f, 0.791f, 4.1f, 0.772f, 4.1f, 1.578f,
                0f, 1.578f);
            p.TopLight(c.Lighter, 1.037f);
            p.Line(c.Lighter, 0.08f, 0.921f, 1.4f, 0.901f);
            p.Line(c.Lighter, 1.4f, 0.901f, 2.7f, 0.842f);
            p.Line(c.Lighter, 2.7f, 0.842f, 3.58f, 0.797f);
            p.Line(c.Dark, 0.08f, 0.907f, 1.4f, 0.888f);
            p.Line(c.Dark, 1.4f, 0.888f, 2.7f, 0.829f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Dark, rear, 0.316f, 0.375f, 0.39f);
            p.Ellipse(c.Dark, front, 0.316f, 0.365f, 0.385f);
            p.Ellipse(c.Base, rear, 0.316f, 0.365f, 0.38f);
            p.Ellipse(c.Base, front, 0.316f, 0.355f, 0.375f);

            // Vidro de trás em triângulo com a moldura preta, a coluna preta e o vidro da porta de trás.
            p.Poly(Frame, 0.53f, 1.19f, 0.57f, 1.116f, 0.63f, 1.077f, 0.8f, 1.047f, 1.1f, 1.042f, 1.1f, 1.428f,
                1f, 1.413f, 0.9f, 1.382f, 0.75f, 1.323f, 0.62f, 1.254f);
            p.Poly(Glass, 0.565f, 1.18f, 0.6f, 1.116f, 0.66f, 1.086f, 0.8f, 1.062f, 0.955f, 1.367f, 0.85f, 1.332f,
                0.7f, 1.264f);
            p.Poly(GlassLight, 0.585f, 1.175f, 0.615f, 1.121f, 0.665f, 1.096f, 0.79f, 1.075f, 0.935f, 1.352f,
                0.85f, 1.321f, 0.7f, 1.256f);
            p.Line(Trim, 0.8f, 1.047f, 0.97f, 1.392f);
            p.Poly(Glass, 1.05f, 1.055f, 1.645f, 1.039f, 1.645f, 1.411f, 1.1f, 1.411f);
            p.Poly(GlassLight, 1.065f, 1.062f, 1.64f, 1.047f, 1.64f, 1.401f, 1.11f, 1.401f);

            // Coluna do meio preta e o vidro da porta da frente até o triângulo preto do retrovisor.
            p.Poly(Frame, 1.645f, 1.018f, 2.76f, 0.949f, 2.92f, 0.949f, 2.62f, 1.219f, 2.3f, 1.406f, 2.1f, 1.443f,
                1.645f, 1.446f);
            p.Poly(Glass, 1.8f, 1.023f, 2.62f, 0.988f, 2.62f, 1.155f, 2.45f, 1.254f, 2.2f, 1.352f, 1.82f, 1.357f,
                1.8f, 1.332f);
            p.Poly(GlassLight, 1.815f, 1.032f, 2.61f, 0.998f, 2.61f, 1.146f, 2.44f, 1.244f, 2.2f, 1.342f, 1.83f, 1.347f,
                1.815f, 1.328f);

            // Para-brisa deitado e o limpador.
            p.Poly(GlassLight, 2.25f, 1.426f, 2.3f, 1.401f, 2.95f, 1.054f, 3.06f, 1.01f, 2.96f, 1.008f, 2.88f, 1.032f, 2.6f, 1.229f, 2.25f, 1.411f);
            p.Line(Frame, 2.98f, 1.018f, 3.12f, 1.042f);

            // Retrovisor da cor do carro com a seta e o pé preto.
            p.Poly(Frame, 2.58f, 0.954f, 2.7f, 0.954f, 2.72f, 0.988f, 2.6f, 0.988f);
            p.Poly(c.Dark, 2.535f, 0.988f, 2.555f, 1.086f, 2.615f, 1.111f, 2.705f, 1.101f, 2.72f, 1.008f, 2.69f, 0.968f,
                2.57f, 0.968f);
            p.Poly(c.Base, 2.545f, 0.993f, 2.565f, 1.082f, 2.62f, 1.101f, 2.7f, 1.091f, 2.71f, 1.013f, 2.685f, 0.978f,
                2.575f, 0.978f);
            p.Line(c.Lighter, 2.575f, 1.091f, 2.69f, 1.086f);
            p.Rect(LampAmber, 2.555f, 1.008f, 2.625f, 1.023f);

            // Recortes das portas, as maçanetas de alça e a tampa do tanque redonda.
            p.Line(c.Darker, 0.8f, 1.042f, 0.785f, 0.732f);
            p.Line(c.Darker, 0.785f, 0.732f, 0.86f, 0.658f);
            p.Line(c.Darker, 0.86f, 0.658f, 1f, 0.545f);
            p.Line(c.Darker, 1f, 0.545f, 1.05f, 0.427f);
            p.Line(c.Darker, 1.05f, 0.427f, 1.07f, 0.348f);
            p.Line(c.Darker, 1.07f, 0.348f, 1.12f, 0.319f);
            p.Line(c.Darker, 1.12f, 0.319f, 2.75f, 0.314f);
            p.Line(c.Darker, 1.725f, 1.018f, 1.73f, 0.319f);
            p.Line(c.Darker, 2.81f, 0.939f, 2.825f, 0.368f);
            p.Line(c.Darker, 2.825f, 0.368f, 2.75f, 0.314f);
            p.Rect(Trim, 0.89f, 0.875f, 1.1f, 0.914f);
            p.Rect(Chrome, 0.9f, 0.895f, 1.09f, 0.907f);
            p.Rect(Trim, 1.835f, 0.84f, 2.06f, 0.88f);
            p.Rect(Chrome, 1.845f, 0.86f, 2.05f, 0.873f);
            p.Ellipse(c.Darker, 0.358f, 0.873f, 0.077f, 0.076f);
            p.Ellipse(c.Base, 0.358f, 0.873f, 0.068f, 0.067f);

            // Friso de proteção da cor do carro nas duas portas.
            p.Rect(c.Dark, 1.1f, 0.602f, 1.715f, 0.626f);
            p.Line(c.Lighter, 1.1f, 0.629f, 1.715f, 0.626f);
            p.Rect(c.Dark, 1.77f, 0.583f, 2.78f, 0.612f);
            p.Line(c.Lighter, 1.77f, 0.616f, 2.78f, 0.606f);

            // Lanterna comprida subindo pela coluna, o limpador de trás, a junção do para-choque, o friso preto,
            // o refletor e a parte de baixo escura.
            p.Poly(LampRed, 0.142f, 1.086f, 0.683f, 1.374f, 0.708f, 1.342f, 0.158f, 1.062f);
            p.Line(LampRedLight, 0.16f, 1.081f, 0.68f, 1.36f);
            p.Ellipse(Frame, 0.155f, 1.104f, 0.018f, 0.018f);
            p.Line(c.Darker, 0.1f, 0.727f, 0.3f, 0.703f);
            p.Line(c.Darker, 0.3f, 0.703f, 0.4f, 0.629f);
            p.Poly(Trim, 0.008f, 0.604f, 0.11f, 0.604f, 0.118f, 0.629f, 0.1f, 0.652f, 0.01f, 0.652f);
            p.Rect(LampRed, 0.017f, 0.43f, 0.117f, 0.455f);
            p.Poly(Trim, 0.1f, 0.417f, 0.27f, 0.417f, 0.3f, 0.398f, 0.3f, 0.27f, 0.22f, 0.262f, 0.12f, 0.329f);

            // Farol puxado para trás com o pisca, a junção do para-choque e o farol de neblina na moldura preta.
            p.Poly(c.Darker, 3.555f, 0.839f, 3.75f, 0.806f, 3.945f, 0.772f, 3.995f, 0.717f, 3.99f, 0.654f, 3.8f, 0.678f,
                3.7f, 0.698f, 3.61f, 0.781f);
            p.Poly(LampLens, 3.575f, 0.831f, 3.75f, 0.799f, 3.94f, 0.765f, 3.985f, 0.715f, 3.98f, 0.663f, 3.8f, 0.686f,
                3.705f, 0.706f, 3.62f, 0.781f);
            p.Ellipse(Chrome, 3.8f, 0.742f, 0.04f, 0.035f);
            p.Poly(LampAmber, 3.87f, 0.732f, 3.975f, 0.713f, 3.975f, 0.671f, 3.87f, 0.685f);
            p.Line(c.Darker, 3.53f, 0.611f, 3.75f, 0.685f);
            p.Poly(Frame, 3.78f, 0.412f, 3.83f, 0.486f, 4.005f, 0.496f, 4f, 0.398f);
            p.Ellipse(Chrome, 3.935f, 0.447f, 0.022f, 0.024f);
            p.Line(c.Dark, 3.62f, 0.24f, 4f, 0.285f);

            // Soleira.
            p.Line(c.Lighter, 1.12f, 0.309f, 2.75f, 0.304f);
            p.Rect(c.Dark, 1.04f, 0.216f, 2.95f, 0.235f);

            // Caixas de roda e o defletor preto na frente da roda dianteira.
            p.Ellipse(Well, rear, 0.316f, 0.355f, 0.37f);
            p.Ellipse(Well, front, 0.316f, 0.345f, 0.365f);
            p.Poly(Trim, 3.615f, 0.27f, 3.66f, 0.27f, 3.665f, 0.196f, 3.62f, 0.201f);

            p.ClipToBody();

            // Aerofólio cinza-escuro no fim do teto.
            p.Poly(Trim, 0.54f, 1.406f, 0.72f, 1.416f, 0.73f, 1.382f, 0.59f, 1.372f);
            p.Line(TrimLight, 0.56f, 1.404f, 0.72f, 1.413f);
        }
    }
}
