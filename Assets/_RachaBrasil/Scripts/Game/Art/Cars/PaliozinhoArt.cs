using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Paliozinho 16V: o Fiat Palio 1.6 16V de 1997, hatch de 3 portas feito no Brasil. A forma foi traçada
    /// numa vista de lado sem perspectiva: a traseira curta com a tampa inclinada, o aerofólio no alto do
    /// teto, o teto alto e arredondado, o para-brisa bem inclinado e o capô curto e curvo até a frente
    /// baixa. Detalhes: os para-choques da cor do carro com o friso preto, o friso lateral preto, a
    /// soleira, a coluna do meio preta, os vidros com a moldura preta, o retrovisor da cor do carro, a
    /// maçaneta preta, a fechadura, a tampa do tanque, as caixas de roda, a lanterna alta com o âmbar e a
    /// ré, o farol, o farol de neblina, o lábio preto da frente e as rodas de oito pares de raios.
    /// Medidas: 2,37 m de entre-eixos e 1,44 m de altura; o comprimento ficou o do traçado, 3,56 m.
    /// </summary>
    internal static class PaliozinhoArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 Well = new Color32(12, 12, 16, 255);
        private static readonly Color32 Frame = new Color32(20, 20, 24, 255);
        private static readonly Color32 Trim = new Color32(40, 40, 44, 255);
        private static readonly Color32 TrimLight = new Color32(76, 76, 82, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampRed = new Color32(150, 26, 30, 255);
        private static readonly Color32 LampAmber = new Color32(222, 128, 36, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "paliozinho_16v",
                inspiration = "Fiat Palio 1.6 16V 1997 (hatch de 3 portas)",
                widthM = 1.61f,
                heightM = 1.44f,
                wheelbaseM = 2.37f,
                rearOverhangM = 0.535f,
                frontOverhangM = 0.653f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.PalioEightPair
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,535
            float front = p.FrontAxleX; // 2,905

            // Lataria: traseira curta com a tampa inclinada, aerofólio no alto, teto alto e arredondado,
            // para-brisa bem inclinado e o capô curto e curvo; os para-choques entram no contorno.
            p.Poly(c.Base, 0.085f, 1.054f, 0.083f, 1.004f, 0.053f, 0.954f, 0.047f, 0.904f, 0.044f, 0.854f,
                0.047f, 0.804f, 0.053f, 0.754f, 0.056f, 0.704f, 0.04f, 0.674f, 0f, 0.624f, 0f, 0.554f, 0.015f, 0.504f, 0.027f, 0.454f, 0.05f, 0.404f,
                0.055f, 0.354f, 0.09f, 0.304f, 0.15f, 0.289f, 0.25f, 0.284f, 0.8f, 0.244f, 2.7f, 0.244f, 3.18f, 0.242f, 3.4f, 0.254f, 3.48f, 0.274f,
                3.51f, 0.304f, 3.51f, 0.354f, 3.519f, 0.404f, 3.549f, 0.454f, 3.552f, 0.504f, 3.555f, 0.554f, 3.522f, 0.604f, 3.498f, 0.654f, 3.481f, 0.704f,
                3.454f, 0.754f, 3.42f, 0.784f, 3.4f, 0.797f, 3.35f, 0.821f, 3.3f, 0.844f, 3.25f, 0.862f, 3.2f, 0.88f, 3.15f, 0.898f, 3.1f, 0.913f,
                3.05f, 0.928f, 3f, 0.939f, 2.95f, 0.954f, 2.9f, 0.966f, 2.85f, 0.984f, 2.8f, 0.987f, 2.75f, 0.996f, 2.7f, 1.005f, 2.65f, 1.029f,
                2.55f, 1.058f, 2.5f, 1.088f, 2.45f, 1.12f, 2.4f, 1.15f, 2.35f, 1.18f, 2.3f, 1.209f, 2.25f, 1.239f, 2.2f, 1.268f, 2.15f, 1.295f,
                2.1f, 1.325f, 2.05f, 1.351f, 2f, 1.375f, 1.9f, 1.399f, 1.85f, 1.408f, 1.8f, 1.414f, 1.75f, 1.42f, 1.7f, 1.426f, 1.65f, 1.429f,
                1.6f, 1.432f, 1.5f, 1.434f, 1.4f, 1.437f, 1.15f, 1.437f, 1.05f, 1.434f, 0.95f, 1.429f, 0.85f, 1.426f, 0.75f, 1.417f, 0.65f, 1.408f,
                0.55f, 1.399f, 0.45f, 1.387f, 0.4f, 1.381f, 0.385f, 1.364f, 0.35f, 1.265f, 0.3f, 1.224f, 0.25f, 1.18f, 0.2f, 1.135f, 0.15f, 1.088f,
                0.1f, 1.076f);
            p.SealBody();

            // Luz: acima da cintura mais claro, a parte de cima brilhando e o vinco do capô.
            p.Poly(c.Light, 0f, 0.974f, 2.45f, 0.974f, 3.4f, 0.794f, 3.6f, 0.794f, 3.6f, 1.484f, 0f, 1.484f);
            p.TopLight(c.Lighter, 1.034f);
            p.Line(c.Lighter, 2.47f, 0.959f, 3.35f, 0.804f);
            p.Line(c.Dark, 0.62f, 1.409f, 1.86f, 1.404f);

            // Vidro traseiro ao longo da tampa inclinada.
            p.Poly(GlassMid, 0.15f, 1.104f, 0.18f, 1.154f, 0.23f, 1.204f, 0.28f, 1.249f, 0.33f, 1.294f, 0.38f, 1.339f,
                0.42f, 1.364f, 0.46f, 1.304f, 0.46f, 1.274f, 0.37f, 1.189f, 0.27f, 1.099f, 0.21f, 1.049f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Dark, rear, 0.2915f, 0.385f, 0.365f);
            p.Ellipse(c.Dark, front, 0.2915f, 0.385f, 0.365f);
            p.Ellipse(c.Base, rear, 0.2915f, 0.375f, 0.357f);
            p.Ellipse(c.Base, front, 0.2915f, 0.375f, 0.357f);

            // Vidro lateral traseiro com a moldura preta arredondada, a coluna do meio preta e o vidro da porta.
            p.Poly(Frame, 0.55f, 0.992f, 1.355f, 0.969f, 1.355f, 1.374f, 0.7f, 1.359f, 0.62f, 1.324f, 0.54f, 1.204f,
                0.53f, 1.064f);
            p.Poly(Glass, 0.575f, 1.009f, 1.2f, 0.999f, 1.2f, 1.339f, 0.705f, 1.339f, 0.64f, 1.309f, 0.565f, 1.194f,
                0.555f, 1.074f);
            p.Poly(GlassLight, 0.75f, 1.014f, 1.19f, 1.009f, 1.19f, 1.329f, 0.8f, 1.329f);
            p.Poly(Frame, 1.355f, 0.949f, 2.3f, 0.949f, 1.88f, 1.349f, 1.355f, 1.349f);
            p.Poly(Glass, 1.39f, 0.967f, 2.21f, 0.967f, 1.86f, 1.326f, 1.39f, 1.326f);
            p.Poly(GlassLight, 1.4f, 0.977f, 2.185f, 0.977f, 1.855f, 1.316f, 1.4f, 1.316f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassLight, 1.95f, 1.379f, 2.57f, 1.049f, 2.52f, 1.044f, 1.92f, 1.369f);
            p.Line(Frame, 2.55f, 1.024f, 2.68f, 1.039f);

            // Retrovisor da cor do carro com o pé preto.
            p.Poly(Frame, 2.04f, 0.949f, 2.11f, 0.949f, 2.11f, 1.034f);
            p.Poly(c.Dark, 2.1f, 0.942f, 2.27f, 0.942f, 2.3f, 0.974f, 2.29f, 1.039f, 2.26f, 1.059f, 2.12f, 1.059f,
                2.1f, 1.034f);
            p.Poly(c.Base, 2.11f, 0.952f, 2.26f, 0.952f, 2.288f, 0.979f, 2.28f, 1.034f, 2.255f, 1.049f, 2.125f, 1.049f,
                2.11f, 1.029f);
            p.Line(c.Lighter, 2.13f, 1.041f, 2.25f, 1.041f);

            // Recortes da porta, a maçaneta preta, a fechadura e a tampa do tanque.
            p.Line(c.Darker, 1.275f, 1.404f, 1.275f, 0.404f);
            p.Line(c.Darker, 1.275f, 0.404f, 1.32f, 0.351f);
            p.Line(c.Darker, 1.32f, 0.351f, 2.45f, 0.351f);
            p.Line(c.Darker, 2.45f, 1.004f, 2.463f, 0.804f);
            p.Line(c.Darker, 2.463f, 0.804f, 2.455f, 0.351f);
            p.Rect(c.Darker, 1.35f, 0.809f, 1.508f, 0.869f);
            p.Rect(Frame, 1.36f, 0.819f, 1.498f, 0.859f);
            p.Ellipse(Chrome, 1.342f, 0.759f, 0.013f, 0.013f);
            p.Line(c.Darker, 0.315f, 0.909f, 0.47f, 0.909f);
            p.Line(c.Darker, 0.315f, 0.776f, 0.47f, 0.776f);
            p.Line(c.Darker, 0.305f, 0.899f, 0.305f, 0.786f);
            p.Line(c.Darker, 0.48f, 0.899f, 0.48f, 0.786f);

            // Lanterna alta com o âmbar e a ré, o farol e o farol de neblina.
            p.Poly(LampRed, 0.1f, 1.069f, 0.165f, 1.064f, 0.17f, 1.034f, 0.14f, 0.904f, 0.1f, 0.767f, 0.06f, 0.767f,
                0.05f, 0.854f, 0.055f, 0.954f);
            p.Rect(LampAmber, 0.055f, 0.944f, 0.13f, 1.009f);
            p.Rect(LampLens, 0.058f, 0.914f, 0.122f, 0.944f);
            p.Poly(c.Dark, 3.288f, 0.664f, 3.31f, 0.614f, 3.49f, 0.609f, 3.497f, 0.664f, 3.47f, 0.704f, 3.4f, 0.726f,
                3.32f, 0.719f);
            p.Poly(LampLens, 3.298f, 0.664f, 3.318f, 0.622f, 3.482f, 0.618f, 3.487f, 0.662f, 3.463f, 0.696f, 3.4f, 0.716f,
                3.325f, 0.709f);
            p.Rect(c.Darker, 3.42f, 0.304f, 3.5f, 0.349f);
            p.Rect(LampLens, 3.428f, 0.312f, 3.492f, 0.341f);

            // Friso lateral preto e a soleira.
            p.Rect(Trim, 0.81f, 0.551f, 2.6f, 0.584f);
            p.Line(TrimLight, 0.81f, 0.582f, 2.6f, 0.582f);
            p.Line(c.Darker, 1.29f, 0.551f, 1.29f, 0.584f);
            p.Line(c.Darker, 2.457f, 0.551f, 2.457f, 0.584f);
            p.Line(c.Darker, 0.8f, 0.326f, 2.65f, 0.326f);
            p.Rect(c.Dark, 0.8f, 0.244f, 2.65f, 0.259f);

            // Para-choques da cor do carro com o friso preto e o lábio preto da frente.
            p.Line(c.Darker, 0.05f, 0.667f, 0.35f, 0.667f);
            p.Rect(Trim, 0f, 0.559f, 0.2f, 0.592f);
            p.Poly(Trim, 0.05f, 0.351f, 0.15f, 0.351f, 0.15f, 0.294f, 0.09f, 0.304f, 0.055f, 0.334f);
            p.Line(c.Darker, 3.1f, 0.626f, 3.29f, 0.626f);
            p.Rect(Trim, 3.18f, 0.526f, 3.555f, 0.559f);
            p.Poly(Trim, 3.18f, 0.242f, 3.4f, 0.254f, 3.48f, 0.274f, 3.48f, 0.267f, 3.18f, 0.267f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.2915f, 0.365f, 0.35f);
            p.Ellipse(Well, front, 0.2915f, 0.365f, 0.35f);

            p.ClipToBody();
        }
    }
}
