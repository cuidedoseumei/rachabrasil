using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Corsinha GSi: o Corsa B de 3 portas de 1995, todo em ovo. A forma foi traçada numa vista de lado sem
    /// perspectiva: a traseira redonda quase em pé com a lanterna arredondada, o vidro de trás deitado até o
    /// aerofólio no fim do teto, o teto num arco só, o vidro lateral de trás de canto redondo, a porta com a
    /// moldura da cor do carro, o para-brisa deitado e o capô curto caindo até o farol oval.
    /// Detalhes: os para-choques e as saias da cor do carro, o vinco do ombro, o friso preto fino, a maçaneta
    /// e o retrovisor pretos, a tampa do tanque redonda, o farol de neblina e as rodas de cinco raios.
    /// Medidas: 2,443 m de entre-eixos e 1,42 m de altura; o comprimento ficou o do traçado, 3,67 m.
    /// </summary>
    internal static class CorsinhaGsiArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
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
                carId = "corsinha_gsi",
                inspiration = "Chevrolet Corsa GSi 1995 (Corsa B, 3 portas)",
                widthM = 1.61f,
                heightM = 1.43f,
                wheelbaseM = 2.443f,
                rearOverhangM = 0.535f,
                frontOverhangM = 0.693f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.CorsaGsiFive
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,535
            float front = p.FrontAxleX; // 2,978

            // Lataria: traseira redonda quase em pé, teto num arco só, para-brisa deitado e o capô curto até o
            // farol; os para-choques entram no contorno.
            p.Poly(c.Base, 0.075f, 0.931f, 0.059f, 0.889f, 0.05f, 0.835f, 0.043f, 0.814f, 0.046f, 0.76f,
                0.049f, 0.707f, 0.049f, 0.654f, 0.023f, 0.6f, 0.013f, 0.547f, 0f, 0.493f, 0.013f, 0.44f, 0.036f, 0.386f, 0.049f, 0.333f, 0.039f, 0.279f,
                0.08f, 0.226f, 0.2f, 0.21f, 0.24f, 0.183f, 0.95f, 0.172f, 2.62f, 0.172f, 3.28f, 0.178f, 3.566f, 0.172f, 3.622f, 0.226f, 3.645f, 0.279f,
                3.641f, 0.333f, 3.671f, 0.386f, 3.671f, 0.493f, 3.645f, 0.547f, 3.612f, 0.6f, 3.595f, 0.654f, 3.57f, 0.689f, 3.52f, 0.73f, 3.47f, 0.755f,
                3.42f, 0.78f, 3.37f, 0.798f, 3.32f, 0.815f, 3.27f, 0.829f, 3.22f, 0.843f, 3.17f, 0.853f, 3.12f, 0.864f, 3.07f, 0.875f, 3.02f, 0.886f,
                2.97f, 0.892f, 2.92f, 0.903f, 2.87f, 0.913f, 2.82f, 0.917f, 2.77f, 0.926f, 2.72f, 0.952f, 2.67f, 0.974f, 2.62f, 0.99f, 2.57f, 1.012f,
                2.52f, 1.044f, 2.47f, 1.075f, 2.42f, 1.11f, 2.37f, 1.142f, 2.32f, 1.174f, 2.27f, 1.205f, 2.22f, 1.237f, 2.17f, 1.268f, 2.12f, 1.3f,
                2.07f, 1.325f, 2.02f, 1.349f, 1.97f, 1.363f, 1.92f, 1.374f, 1.87f, 1.385f, 1.82f, 1.391f, 1.77f, 1.395f, 1.72f, 1.402f, 1.67f, 1.406f,
                1.57f, 1.413f, 1.47f, 1.42f, 1.22f, 1.42f, 1.07f, 1.416f, 0.97f, 1.413f, 0.87f, 1.406f, 0.77f, 1.395f, 0.67f, 1.385f, 0.62f, 1.377f,
                0.52f, 1.371f, 0.45f, 1.367f, 0.42f, 1.348f, 0.4f, 1.316f, 0.37f, 1.279f, 0.33f, 1.231f, 0.29f, 1.156f, 0.25f, 1.103f, 0.2f, 1.049f,
                0.15f, 0.996f, 0.1f, 0.958f);
            p.SealBody();

            // Luz: acima do vinco do ombro mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.819f, 1.2f, 0.803f, 2.55f, 0.814f, 3.2f, 0.792f, 3.7f, 0.707f, 3.7f, 1.509f,
                0f, 1.509f);
            p.TopLight(c.Lighter, 0.974f);
            p.Line(c.Lighter, 0.15f, 0.825f, 2.55f, 0.819f);
            p.Line(c.Lighter, 2.65f, 0.899f, 3.4f, 0.814f);

            // Vidro de trás deitado ao longo da tampa e o recorte da tampa.
            p.Poly(Glass, 0.104f, 0.954f, 0.154f, 0.991f, 0.204f, 1.045f, 0.254f, 1.098f, 0.294f, 1.152f,
                0.334f, 1.227f, 0.374f, 1.275f, 0.404f, 1.312f, 0.45f, 1.306f, 0.42f, 1.268f, 0.38f, 1.22f, 0.34f, 1.145f, 0.3f, 1.092f, 0.25f, 1.038f,
                0.2f, 0.985f, 0.15f, 0.948f);
            p.Line(c.Darker, 0.62f, 1.391f, 0.4f, 1.156f);
            p.Line(c.Darker, 0.4f, 1.156f, 0.22f, 0.953f);
            p.Line(c.Darker, 0.22f, 0.953f, 0.17f, 0.878f);
            p.Line(Frame, 0.05f, 0.921f, 0.12f, 0.974f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Dark, rear, 0.289f, 0.355f, 0.345f);
            p.Ellipse(c.Dark, front, 0.289f, 0.355f, 0.345f);
            p.Ellipse(c.Base, rear, 0.289f, 0.345f, 0.337f);
            p.Ellipse(c.Base, front, 0.289f, 0.345f, 0.337f);

            // Vidro lateral de trás de canto redondo e o vidro da porta com a moldura da cor do carro.
            p.Poly(Frame, 0.52f, 0.937f, 1.3f, 0.931f, 1.3f, 1.338f, 0.88f, 1.332f, 0.74f, 1.284f, 0.62f, 1.188f,
                0.54f, 1.06f);
            p.Poly(Glass, 0.56f, 0.958f, 1.275f, 0.953f, 1.275f, 1.311f, 0.89f, 1.308f, 0.76f, 1.265f, 0.645f, 1.177f,
                0.575f, 1.06f);
            p.Poly(GlassLight, 0.6f, 0.964f, 1.265f, 0.958f, 1.265f, 1.3f, 0.893f, 1.298f, 0.765f, 1.258f,
                0.655f, 1.174f, 0.59f, 1.065f);
            p.Poly(Frame, 1.385f, 0.926f, 2.28f, 0.926f, 2.08f, 1.167f, 1.9f, 1.295f, 1.7f, 1.338f, 1.385f, 1.343f);
            p.Poly(Glass, 1.405f, 0.948f, 2.235f, 0.948f, 2.06f, 1.156f, 1.89f, 1.276f, 1.7f, 1.318f, 1.405f, 1.324f);
            p.Poly(GlassLight, 1.415f, 0.953f, 2.215f, 0.953f, 2.05f, 1.151f, 1.885f, 1.268f, 1.7f, 1.311f,
                1.415f, 1.314f);

            // Para-brisa deitado e o limpador.
            p.Poly(GlassLight, 2.04f, 1.348f, 2.64f, 0.985f, 2.59f, 0.98f, 2.01f, 1.332f);
            p.Line(Frame, 2.62f, 0.958f, 2.75f, 0.99f);

            // Retrovisor preto com o pé.
            p.Poly(Frame, 2.22f, 0.883f, 2.44f, 0.883f, 2.44f, 0.98f, 2.4f, 1.017f, 2.29f, 1.022f, 2.24f, 0.985f);
            p.Poly(Trim, 2.25f, 0.899f, 2.42f, 0.899f, 2.42f, 0.972f, 2.39f, 1.004f, 2.3f, 1.008f, 2.26f, 0.98f);
            p.Line(TrimLight, 2.3f, 0.998f, 2.39f, 0.996f);

            // Recortes da porta, a maçaneta preta e a tampa do tanque.
            p.Line(c.Darker, 1.335f, 1.37f, 1.33f, 0.44f);
            p.Line(c.Darker, 1.33f, 0.44f, 1.36f, 0.279f);
            p.Line(c.Darker, 1.36f, 0.279f, 2.53f, 0.279f);
            p.Line(c.Darker, 2.55f, 0.974f, 2.535f, 0.279f);
            p.Rect(Frame, 1.38f, 0.76f, 1.54f, 0.809f);
            p.Rect(TrimLight, 1.4f, 0.787f, 1.52f, 0.798f);
            p.Ellipse(c.Darker, 0.37f, 0.792f, 0.07f, 0.068f);
            p.Ellipse(c.Base, 0.37f, 0.792f, 0.061f, 0.059f);

            // Lanterna arredondada: vermelha em cima e escura embaixo.
            p.Poly(Frame, 0.055f, 0.6f, 0.185f, 0.6f, 0.19f, 0.792f, 0.165f, 0.846f, 0.12f, 0.867f, 0.075f, 0.846f,
                0.055f, 0.792f);
            p.Poly(LampRed, 0.065f, 0.723f, 0.18f, 0.723f, 0.18f, 0.787f, 0.16f, 0.835f, 0.12f, 0.857f, 0.08f, 0.837f,
                0.065f, 0.792f);
            p.Poly(LampRedDark, 0.065f, 0.611f, 0.18f, 0.611f, 0.18f, 0.718f, 0.065f, 0.718f);

            // Farol oval, a junção do para-choque e o farol de neblina.
            p.Poly(c.Darker, 3.495f, 0.707f, 3.52f, 0.766f, 3.56f, 0.784f, 3.6f, 0.771f, 3.625f, 0.707f, 3.61f, 0.648f,
                3.55f, 0.634f, 3.505f, 0.654f);
            p.Poly(LampLens, 3.505f, 0.707f, 3.527f, 0.758f, 3.56f, 0.773f, 3.595f, 0.763f, 3.615f, 0.707f, 3.6f, 0.656f,
                3.55f, 0.645f, 3.512f, 0.66f);
            p.Line(c.Darker, 3.24f, 0.616f, 3.5f, 0.6f);
            p.Line(c.Darker, 0f, 0.6f, 0.23f, 0.6f);
            p.Poly(c.Darker, 3.505f, 0.263f, 3.585f, 0.263f, 3.59f, 0.338f, 3.51f, 0.338f);
            p.Poly(LampLens, 3.515f, 0.274f, 3.578f, 0.274f, 3.58f, 0.327f, 3.518f, 0.327f);
            p.Line(c.Dark, 3.28f, 0.194f, 3.6f, 0.205f);
            p.Line(c.Dark, 0.03f, 0.226f, 0.22f, 0.226f);

            // Friso preto fino pela lateral e a soleira.
            p.Poly(Trim, 0.93f, 0.525f, 2.58f, 0.525f, 2.6f, 0.538f, 2.58f, 0.552f, 0.93f, 0.552f, 0.915f, 0.538f);
            p.Line(c.Darker, 1.33f, 0.525f, 1.33f, 0.552f);
            p.Line(c.Darker, 2.54f, 0.525f, 2.54f, 0.552f);
            p.Line(c.Lighter, 0.95f, 0.263f, 2.62f, 0.263f);
            p.Rect(c.Dark, 0.95f, 0.172f, 2.62f, 0.199f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.289f, 0.335f, 0.33f);
            p.Ellipse(Well, front, 0.289f, 0.335f, 0.33f);

            p.ClipToBody();

            // Aerofólio no fim do teto.
            p.Poly(c.Dark, 0.4f, 1.364f, 0.43f, 1.394f, 0.62f, 1.4f, 0.64f, 1.38f, 0.58f, 1.359f, 0.44f, 1.343f);
            p.Poly(c.Light, 0.415f, 1.367f, 0.44f, 1.387f, 0.61f, 1.391f, 0.625f, 1.38f, 0.58f, 1.368f, 0.445f, 1.353f);
        }
    }
}
