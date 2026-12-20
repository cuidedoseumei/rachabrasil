using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Focão 2.0 16V 2008: o Focus hatch de 4 portas de primeira geração, feito na Argentina. A forma foi
    /// traçada numa vista de lado sem perspectiva: a traseira em pé com a lanterna alta em triângulo na
    /// coluna, o aerofólio pequeno no fim do teto, o vidro de trás em triângulo com a moldura escura, o teto
    /// em arco, o para-brisa deitado e o farol triangular puxado para trás no para-lama.
    /// Detalhes: o vinco do ombro caindo para a frente, as duas portas com a maçaneta de alça e o friso da
    /// cor do carro, a coluna do meio preta, o retrovisor escuro, a tampa do tanque redonda, o para-choque
    /// de trás com a faixa escura e o refletor, o friso preto no para-choque da frente, o farol de neblina
    /// redondo na moldura preta e as rodas de dezesseis raios em quatro leques.
    /// Medidas: 2,615 m de entre-eixos e 1,481 m de altura; o comprimento ficou o do traçado, 4,00 m.
    /// </summary>
    internal static class FocaoGlxArt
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
                carId = "focao_glx",
                inspiration = "Ford Focus 2.0 16V 2008 (primeira geração, hatch de 4 portas, feito na Argentina)",
                widthM = 1.70f,
                heightM = 1.481f,
                wheelbaseM = 2.615f,
                rearOverhangM = 0.626f,
                frontOverhangM = 0.758f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.FocusFourFans
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,626
            float front = p.FrontAxleX; // 3,241

            // Lataria: traseira em pé, teto em arco com o aerofólio, para-brisa deitado e o capô descendo até o
            // farol; os para-choques entram no contorno.
            p.Poly(c.Base, 0.066f, 0.834f, 0.067f, 0.736f, 0.065f, 0.676f, 0.02f, 0.652f, 0.005f, 0.608f,
                0.005f, 0.539f, 0.01f, 0.46f, 0.04f, 0.421f, 0.15f, 0.352f, 0.27f, 0.283f, 0.31f, 0.244f, 0.35f, 0.209f, 1f, 0.202f, 2.95f, 0.202f,
                3.61f, 0.211f, 3.8f, 0.229f, 3.907f, 0.244f, 3.934f, 0.293f, 3.948f, 0.342f, 3.969f, 0.391f, 3.983f, 0.44f, 3.997f, 0.49f, 3.998f, 0.568f,
                3.99f, 0.598f, 3.95f, 0.631f, 3.9f, 0.723f, 3.85f, 0.76f, 3.8f, 0.795f, 3.75f, 0.818f, 3.7f, 0.842f, 3.65f, 0.862f, 3.6f, 0.879f,
                3.55f, 0.893f, 3.5f, 0.91f, 3.45f, 0.923f, 3.4f, 0.934f, 3.35f, 0.947f, 3.3f, 0.958f, 3.25f, 0.968f, 3.2f, 0.979f, 3.15f, 0.988f,
                3.1f, 0.996f, 3.05f, 1.005f, 3f, 1.026f, 2.95f, 1.046f, 2.9f, 1.056f, 2.85f, 1.087f, 2.8f, 1.117f, 2.75f, 1.145f, 2.7f, 1.175f,
                2.65f, 1.203f, 2.6f, 1.23f, 2.55f, 1.257f, 2.5f, 1.285f, 2.45f, 1.312f, 2.4f, 1.336f, 2.35f, 1.359f, 2.3f, 1.383f, 2.25f, 1.408f,
                2.2f, 1.42f, 2.15f, 1.434f, 2.1f, 1.441f, 2.05f, 1.452f, 2f, 1.458f, 1.95f, 1.462f, 1.9f, 1.469f, 1.8f, 1.472f, 1.7f, 1.476f,
                1.65f, 1.478f, 1.5f, 1.478f, 1.35f, 1.476f, 1.3f, 1.472f, 1.2f, 1.469f, 1.1f, 1.462f, 1f, 1.455f, 0.9f, 1.445f, 0.8f, 1.434f,
                0.7f, 1.424f, 0.66f, 1.42f, 0.6f, 1.411f, 0.52f, 1.403f, 0.49f, 1.375f, 0.45f, 1.326f, 0.4f, 1.292f, 0.35f, 1.254f, 0.3f, 1.217f,
                0.25f, 1.168f, 0.2f, 1.119f, 0.15f, 1.085f, 0.12f, 1.046f, 0.1f, 1.016f, 0.085f, 0.982f, 0.07f, 0.932f);
            p.SealBody();

            // Luz: acima do vinco do ombro, que cai para a frente, mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.947f, 1f, 0.918f, 1.72f, 0.873f, 2.78f, 0.799f, 3.55f, 0.785f, 4.1f, 0.765f,
                4.1f, 1.572f, 0f, 1.572f);
            p.TopLight(c.Lighter, 1.021f);
            p.Line(c.Lighter, 0.07f, 0.949f, 1f, 0.924f);
            p.Line(c.Lighter, 1f, 0.924f, 1.72f, 0.88f);
            p.Line(c.Lighter, 1.72f, 0.88f, 2.78f, 0.806f);
            p.Line(c.Dark, 0.07f, 0.934f, 1f, 0.91f);
            p.Line(c.Dark, 1f, 0.91f, 1.72f, 0.865f);
            p.Line(c.Dark, 1.72f, 0.865f, 2.78f, 0.792f);
            p.Line(c.Dark, 2.8f, 0.785f, 3.2f, 0.78f);
            p.Line(c.Dark, 3.2f, 0.78f, 3.58f, 0.804f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Dark, rear, 0.3075f, 0.375f, 0.38f);
            p.Ellipse(c.Dark, front, 0.3075f, 0.375f, 0.38f);
            p.Ellipse(c.Base, rear, 0.3075f, 0.365f, 0.37f);
            p.Ellipse(c.Base, front, 0.3075f, 0.365f, 0.37f);

            // Vidro de trás em triângulo com a moldura escura e a coluna preta.
            p.Poly(Trim, 0.3f, 1.097f, 0.65f, 1.272f, 0.97f, 1.365f, 0.83f, 1.026f);
            p.Poly(Glass, 0.46f, 1.131f, 0.57f, 1.245f, 0.87f, 1.289f, 0.765f, 1.068f, 0.48f, 1.085f);
            p.Poly(GlassLight, 0.485f, 1.129f, 0.58f, 1.232f, 0.85f, 1.275f, 0.755f, 1.08f, 0.5f, 1.095f);
            p.Poly(Frame, 0.83f, 1.026f, 0.965f, 1.365f, 1.01f, 1.37f, 0.875f, 1.026f);

            // Vidro da porta de trás, a coluna do meio preta e o vidro da porta da frente até o triângulo preto
            // do retrovisor.
            p.Poly(Frame, 0.875f, 1.011f, 1.7f, 0.996f, 1.7f, 1.424f, 1.01f, 1.395f);
            p.Poly(Glass, 0.92f, 1.031f, 1.597f, 1.021f, 1.597f, 1.351f, 1.02f, 1.36f);
            p.Poly(GlassLight, 1.1f, 1.036f, 1.59f, 1.026f, 1.59f, 1.341f, 1.1f, 1.346f);
            p.Poly(Frame, 1.7f, 0.996f, 2.76f, 0.972f, 2.8f, 0.982f, 2.55f, 1.178f, 2.3f, 1.326f, 2.05f, 1.385f,
                1.7f, 1.405f);
            p.Poly(Glass, 1.755f, 1.011f, 2.5f, 1.006f, 2.5f, 1.075f, 2.4f, 1.129f, 2.22f, 1.247f, 2.02f, 1.316f,
                1.755f, 1.341f);
            p.Poly(GlassLight, 1.765f, 1.016f, 2.49f, 1.011f, 2.49f, 1.07f, 2.395f, 1.124f, 2.215f, 1.239f,
                2.015f, 1.308f, 1.765f, 1.331f);

            // Para-brisa deitado e o limpador.
            p.Poly(GlassLight, 2.25f, 1.405f, 2.3f, 1.38f, 2.9f, 1.053f, 3.02f, 1.016f, 2.9f, 1.011f, 2.82f, 1.031f, 2.55f, 1.208f, 2.25f, 1.385f);
            p.Line(Frame, 2.86f, 0.982f, 3.1f, 0.991f);
            p.Line(Frame, 2.9f, 1.001f, 2.97f, 1.039f);

            // Retrovisor escuro.
            p.Poly(Frame, 2.45f, 1.021f, 2.47f, 1.065f, 2.55f, 1.075f, 2.64f, 1.041f, 2.665f, 0.962f, 2.6f, 0.927f,
                2.5f, 0.942f);
            p.Poly(Trim, 2.47f, 1.021f, 2.485f, 1.055f, 2.55f, 1.063f, 2.625f, 1.036f, 2.645f, 0.967f,
                2.595f, 0.94f, 2.51f, 0.952f);
            p.Line(TrimLight, 2.49f, 1.05f, 2.6f, 1.048f);

            // Recortes das portas, as maçanetas de alça e a tampa do tanque redonda.
            p.Line(c.Darker, 1.01f, 1.375f, 0.783f, 1.006f);
            p.Line(c.Darker, 0.783f, 1.006f, 0.758f, 0.908f);
            p.Line(c.Darker, 0.758f, 0.908f, 0.767f, 0.775f);
            p.Line(c.Darker, 0.767f, 0.775f, 0.8f, 0.676f);
            p.Line(c.Darker, 0.8f, 0.676f, 0.883f, 0.596f);
            p.Line(c.Darker, 0.883f, 0.596f, 0.967f, 0.482f);
            p.Line(c.Darker, 0.967f, 0.482f, 0.99f, 0.381f);
            p.Line(c.Darker, 0.99f, 0.381f, 1f, 0.312f);
            p.Line(c.Darker, 1f, 0.312f, 2.74f, 0.309f);
            p.Line(c.Darker, 1.705f, 0.991f, 1.73f, 0.312f);
            p.Line(c.Darker, 2.78f, 0.962f, 2.79f, 0.647f);
            p.Line(c.Darker, 2.79f, 0.647f, 2.765f, 0.416f);
            p.Line(c.Darker, 2.765f, 0.416f, 2.74f, 0.309f);
            p.Rect(Trim, 0.89f, 0.888f, 1.13f, 0.927f);
            p.Rect(Chrome, 0.9f, 0.908f, 1.12f, 0.921f);
            p.Rect(Trim, 1.815f, 0.829f, 2.06f, 0.868f);
            p.Rect(Chrome, 1.825f, 0.849f, 2.05f, 0.861f);
            p.Ellipse(c.Darker, 0.345f, 0.842f, 0.08f, 0.078f);
            p.Ellipse(c.Base, 0.345f, 0.842f, 0.071f, 0.069f);

            // Friso de proteção da cor do carro nas duas portas.
            p.Rect(c.Dark, 1.08f, 0.566f, 1.7f, 0.59f);
            p.Line(c.Lighter, 1.08f, 0.593f, 1.7f, 0.59f);
            p.Rect(c.Dark, 1.74f, 0.549f, 2.68f, 0.578f);
            p.Line(c.Lighter, 1.74f, 0.582f, 2.68f, 0.57f);

            // Lanterna alta em triângulo na coluna, vermelha com a ponta de baixo âmbar, e o limpador de trás.
            p.Poly(LampRed, 0.2f, 1.07f, 0.32f, 1.188f, 0.43f, 1.287f, 0.5f, 1.351f, 0.65f, 1.269f, 0.3f, 1.097f);
            p.Poly(LampAmber, 0.2f, 1.07f, 0.3f, 1.168f, 0.36f, 1.151f, 0.3f, 1.097f);
            p.Line(LampRedLight, 0.33f, 1.183f, 0.49f, 1.321f);
            p.Ellipse(Frame, 0.15f, 1.08f, 0.02f, 0.02f);

            // Para-choque de trás: a junção, a faixa escura, o refletor e a parte de baixo.
            p.Line(c.Darker, 0.05f, 0.67f, 0.267f, 0.645f);
            p.Line(c.Darker, 0.267f, 0.645f, 0.4f, 0.596f);
            p.Poly(Trim, 0.008f, 0.58f, 0.15f, 0.588f, 0.167f, 0.608f, 0.15f, 0.629f, 0.01f, 0.629f);
            p.Rect(LampRed, 0.058f, 0.374f, 0.142f, 0.416f);
            p.Line(c.Dark, 0.02f, 0.44f, 0.26f, 0.303f);

            // Farol triangular puxado para trás, a junção do para-choque, o friso preto e o farol de neblina.
            p.Poly(c.Darker, 3.57f, 0.814f, 3.72f, 0.809f, 3.855f, 0.765f, 3.945f, 0.659f, 3.82f, 0.637f, 3.715f, 0.75f,
                3.615f, 0.785f);
            p.Poly(LampLens, 3.59f, 0.806f, 3.72f, 0.801f, 3.848f, 0.76f, 3.93f, 0.662f, 3.825f, 0.647f, 3.72f, 0.757f,
                3.625f, 0.79f);
            p.Ellipse(Chrome, 3.83f, 0.696f, 0.035f, 0.03f);
            p.Line(c.Darker, 3.48f, 0.62f, 3.7f, 0.645f);
            p.Poly(Frame, 3.7f, 0.573f, 3.995f, 0.568f, 3.995f, 0.529f, 3.72f, 0.534f);
            p.Poly(Frame, 3.82f, 0.317f, 3.82f, 0.432f, 3.94f, 0.432f, 3.95f, 0.317f);
            p.Ellipse(Chrome, 3.865f, 0.374f, 0.03f, 0.03f);
            p.Poly(Trim, 3.615f, 0.211f, 3.62f, 0.278f, 3.9f, 0.283f, 3.93f, 0.248f);

            // Soleira.
            p.Line(c.Lighter, 1f, 0.303f, 2.74f, 0.3f);
            p.Rect(c.Dark, 0.98f, 0.202f, 2.95f, 0.229f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.3075f, 0.355f, 0.36f);
            p.Ellipse(Well, front, 0.3075f, 0.355f, 0.36f);

            p.ClipToBody();

            // Linha de baixo do aerofólio no fim do teto.
            p.Line(c.Darker, 0.5f, 1.365f, 0.66f, 1.38f);
        }
    }
}
