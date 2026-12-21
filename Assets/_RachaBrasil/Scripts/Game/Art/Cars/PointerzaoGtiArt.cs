using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Pointerzão GTI: o Volkswagen Pointer GTI 2.0 de 1994, o hatch de 5 portas feito no Brasil. A forma foi
    /// traçada numa vista de lado sem perspectiva: a tampa traseira bem inclinada com o aerofólio, o vidro
    /// em triângulo na coluna de trás, o teto arredondado, o para-brisa inclinado e o capô longo e baixo
    /// até a frente em cunha. Detalhes: os para-choques da cor do carro com o friso vermelho, o friso
    /// lateral preto com a linha vermelha, as saias laterais, a coluna do meio preta, os vidros com a
    /// moldura preta, o retrovisor da cor do carro, as maçanetas pretas, a tampa do tanque, as caixas de
    /// roda, a lanterna, o farol, o farol de neblina, o lábio preto da frente, o escapamento e as rodas de
    /// cinco raios.
    /// Medidas: 2,53 m de entre-eixos e 1,35 m de altura; o comprimento ficou o do traçado, 3,98 m.
    /// </summary>
    internal static class PointerzaoGtiArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 Pipe = new Color32(150, 152, 158, 255);
        private static readonly Color32 Well = new Color32(12, 12, 16, 255);
        private static readonly Color32 Frame = new Color32(20, 20, 24, 255);
        private static readonly Color32 Trim = new Color32(40, 40, 44, 255);
        private static readonly Color32 TrimLight = new Color32(76, 76, 82, 255);
        private static readonly Color32 Stripe = new Color32(170, 34, 38, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampSmoke = new Color32(66, 60, 64, 255);
        private static readonly Color32 LampRed = new Color32(130, 22, 28, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "pointerzao_gti",
                inspiration = "Volkswagen Pointer GTI 2.0 1994 (hatch de 5 portas)",
                widthM = 1.69f,
                heightM = 1.35f,
                wheelbaseM = 2.525f,
                rearOverhangM = 0.778f,
                frontOverhangM = 0.676f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.PointerGtiFive
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,778
            float front = p.FrontAxleX; // 3,303

            // Lataria: tampa traseira bem inclinada, teto arredondado, para-brisa inclinado e o capô longo e
            // baixo até a frente em cunha; os para-choques entram no contorno.
            p.Poly(c.Base, 0.25f, 1.005f, 0.15f, 0.98f, 0.09f, 0.96f, 0.067f, 0.905f, 0.057f, 0.855f,
                0.047f, 0.805f, 0.047f, 0.655f, 0.043f, 0.605f, 0f, 0.555f, 0f, 0.505f, 0.007f, 0.455f, 0.037f, 0.405f, 0.033f, 0.355f, 0.04f, 0.305f,
                0.13f, 0.27f, 0.32f, 0.255f, 0.44f, 0.255f, 0.5f, 0.205f, 1.1f, 0.195f, 2.95f, 0.195f, 3.62f, 0.185f, 3.842f, 0.205f, 3.932f, 0.255f,
                3.935f, 0.305f, 3.939f, 0.355f, 3.975f, 0.405f, 3.979f, 0.455f, 3.979f, 0.505f, 3.939f, 0.555f, 3.929f, 0.605f, 3.912f, 0.655f, 3.879f, 0.705f,
                3.85f, 0.725f, 3.8f, 0.752f, 3.75f, 0.772f, 3.7f, 0.792f, 3.65f, 0.805f, 3.6f, 0.822f, 3.55f, 0.835f, 3.5f, 0.848f, 3.45f, 0.858f,
                3.4f, 0.868f, 3.35f, 0.878f, 3.3f, 0.888f, 3.25f, 0.898f, 3.2f, 0.905f, 3.15f, 0.915f, 3.1f, 0.922f, 3.05f, 0.928f, 3f, 0.931f,
                2.95f, 0.948f, 2.9f, 0.968f, 2.85f, 0.975f, 2.8f, 1.005f, 2.75f, 1.035f, 2.7f, 1.065f, 2.65f, 1.091f, 2.6f, 1.121f, 2.55f, 1.148f,
                2.5f, 1.181f, 2.45f, 1.208f, 2.4f, 1.234f, 2.35f, 1.261f, 2.3f, 1.291f, 2.25f, 1.304f, 2.2f, 1.317f, 2.1f, 1.327f, 2f, 1.334f,
                1.9f, 1.341f, 1.75f, 1.347f, 1.45f, 1.347f, 1.35f, 1.344f, 1.25f, 1.337f, 1.15f, 1.331f, 1.1f, 1.324f, 1.05f, 1.317f, 1f, 1.311f,
                0.95f, 1.297f, 0.9f, 1.284f, 0.85f, 1.271f, 0.8f, 1.251f, 0.75f, 1.231f, 0.7f, 1.211f, 0.65f, 1.191f, 0.6f, 1.168f, 0.55f, 1.148f,
                0.5f, 1.124f, 0.45f, 1.101f, 0.4f, 1.078f, 0.33f, 1.035f);
            p.SealBody();

            // Luz: acima do vinco da cintura mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.865f, 2.85f, 0.865f, 3.9f, 0.735f, 4.1f, 0.735f, 4.1f, 1.405f, 0f, 1.405f);
            p.TopLight(c.Lighter, 0.975f);
            p.Line(c.Lighter, 0.06f, 0.865f, 2.85f, 0.865f);
            p.Line(c.Lighter, 2.85f, 0.865f, 3.85f, 0.735f);
            p.Line(c.Dark, 1.15f, 1.325f, 2.22f, 1.32f);

            // Vidro traseiro inclinado.
            p.Poly(GlassMid, 0.4f, 1.074f, 0.45f, 1.097f, 0.5f, 1.12f, 0.55f, 1.144f, 0.6f, 1.164f, 0.65f, 1.187f, 0.7f, 1.207f, 0.75f, 1.227f, 0.8f, 1.247f,
                0.85f, 1.267f, 0.9f, 1.28f, 0.95f, 1.293f, 1f, 1.307f, 1.05f, 1.313f, 1.05f, 1.247f, 1f, 1.241f, 0.95f, 1.227f, 0.9f, 1.214f,
                0.85f, 1.201f, 0.8f, 1.181f, 0.75f, 1.161f, 0.7f, 1.141f, 0.65f, 1.121f, 0.6f, 1.098f, 0.55f, 1.078f, 0.5f, 1.054f, 0.45f, 1.031f,
                0.4f, 1.008f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Dark, rear, 0.289f, 0.38f, 0.345f);
            p.Ellipse(c.Dark, front, 0.289f, 0.38f, 0.345f);
            p.Ellipse(c.Base, rear, 0.289f, 0.37f, 0.337f);
            p.Ellipse(c.Base, front, 0.289f, 0.37f, 0.337f);

            // Vidros com a moldura preta: o triângulo da coluna, o da porta de trás, a coluna do meio e o da
            // frente.
            p.Poly(Frame, 0.46f, 0.96f, 1.73f, 0.92f, 1.73f, 1.295f, 1.15f, 1.305f, 1.08f, 1.265f);
            p.Poly(Glass, 0.5f, 0.96f, 0.85f, 0.942f, 1.03f, 1.23f);
            p.Poly(GlassMid, 0.58f, 0.96f, 0.84f, 0.947f, 1f, 1.195f);
            p.Poly(Glass, 1.17f, 0.94f, 1.705f, 0.94f, 1.705f, 1.275f, 1.2f, 1.275f, 1.17f, 1.245f);
            p.Poly(GlassLight, 1.18f, 0.95f, 1.695f, 0.95f, 1.695f, 1.265f, 1.205f, 1.265f, 1.18f, 1.24f);
            p.Poly(Frame, 1.715f, 1.315f, 1.79f, 1.315f, 1.84f, 0.91f, 1.745f, 0.91f);
            p.Poly(Frame, 1.79f, 1.3f, 2.26f, 1.3f, 2.58f, 0.91f, 1.84f, 0.91f);
            p.Poly(Glass, 1.845f, 0.925f, 2.53f, 0.925f, 2.25f, 1.275f, 1.805f, 1.275f);
            p.Poly(GlassLight, 1.855f, 0.935f, 2.505f, 0.935f, 2.245f, 1.265f, 1.815f, 1.265f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassLight, 2.33f, 1.285f, 2.88f, 0.97f, 2.83f, 0.965f, 2.3f, 1.275f);
            p.Line(Frame, 2.85f, 0.94f, 2.97f, 0.957f);

            // Retrovisor da cor do carro com o pé preto.
            p.Poly(Frame, 2.46f, 0.91f, 2.54f, 0.91f, 2.54f, 0.995f);
            p.Poly(c.Dark, 2.528f, 0.852f, 2.71f, 0.852f, 2.735f, 0.88f, 2.73f, 0.99f, 2.7f, 1.018f, 2.55f, 1.018f,
                2.528f, 0.995f);
            p.Poly(c.Base, 2.538f, 0.862f, 2.7f, 0.862f, 2.724f, 0.885f, 2.72f, 0.985f, 2.693f, 1.008f, 2.556f, 1.008f,
                2.538f, 0.99f);
            p.Line(c.Lighter, 2.56f, 1f, 2.69f, 1f);

            // Recortes das portas, as maçanetas pretas, a fechadura e a tampa do tanque.
            p.Line(c.Darker, 1.16f, 1.315f, 0.885f, 0.9f);
            p.Line(c.Darker, 0.885f, 0.9f, 0.87f, 0.735f);
            p.Line(c.Darker, 0.87f, 0.735f, 0.93f, 0.625f);
            p.Line(c.Darker, 0.93f, 0.625f, 1.05f, 0.555f);
            p.Line(c.Darker, 1.05f, 0.555f, 1.13f, 0.425f);
            p.Line(c.Darker, 1.13f, 0.425f, 1.14f, 0.285f);
            p.Line(c.Darker, 1.14f, 0.283f, 2.85f, 0.283f);
            p.Line(c.Darker, 1.81f, 0.91f, 1.82f, 0.285f);
            p.Line(c.Darker, 2.835f, 0.935f, 2.86f, 0.705f);
            p.Line(c.Darker, 2.86f, 0.705f, 2.85f, 0.285f);
            p.Rect(c.Darker, 0.947f, 0.733f, 1.097f, 0.775f);
            p.Rect(Frame, 0.955f, 0.74f, 1.089f, 0.768f);
            p.Rect(c.Darker, 1.905f, 0.692f, 2.05f, 0.75f);
            p.Rect(Frame, 1.913f, 0.7f, 2.042f, 0.742f);
            p.Ellipse(c.Darker, 1.92f, 0.66f, 0.013f, 0.013f);
            p.Line(c.Darker, 0.36f, 0.767f, 0.51f, 0.767f);
            p.Line(c.Darker, 0.36f, 0.625f, 0.51f, 0.625f);
            p.Line(c.Darker, 0.347f, 0.755f, 0.347f, 0.637f);
            p.Line(c.Darker, 0.522f, 0.755f, 0.522f, 0.637f);

            // Lanterna e o farol com o farol de neblina.
            p.Poly(LampSmoke, 0.055f, 0.9f, 0.15f, 0.9f, 0.18f, 0.865f, 0.188f, 0.765f, 0.17f, 0.705f, 0.14f, 0.692f,
                0.055f, 0.692f);
            p.Poly(LampRed, 0.06f, 0.845f, 0.165f, 0.845f, 0.178f, 0.765f, 0.163f, 0.71f, 0.14f, 0.7f, 0.06f, 0.7f);
            p.Poly(c.Dark, 3.743f, 0.605f, 3.765f, 0.57f, 3.927f, 0.567f, 3.92f, 0.625f, 3.88f, 0.683f, 3.79f, 0.683f,
                3.755f, 0.655f);
            p.Poly(LampLens, 3.755f, 0.605f, 3.773f, 0.578f, 3.915f, 0.576f, 3.91f, 0.622f, 3.874f, 0.673f, 3.795f, 0.673f,
                3.765f, 0.65f);
            p.Rect(c.Darker, 3.868f, 0.308f, 3.935f, 0.375f);
            p.Rect(LampLens, 3.876f, 0.316f, 3.927f, 0.367f);

            // Friso lateral preto com a linha vermelha.
            p.Rect(Trim, 1.11f, 0.492f, 2.96f, 0.55f);
            p.Line(Stripe, 1.11f, 0.512f, 2.96f, 0.512f);
            p.Line(c.Darker, 1.815f, 0.492f, 1.815f, 0.55f);
            p.Line(c.Darker, 2.852f, 0.492f, 2.852f, 0.55f);

            // Saias laterais.
            p.Rect(c.Dark, 1.05f, 0.195f, 2.95f, 0.215f);
            p.Line(c.Lighter, 1.1f, 0.25f, 2.92f, 0.25f);

            // Para-choques da cor do carro com o friso vermelho e o lábio preto da frente.
            p.Line(c.Darker, 0.03f, 0.608f, 0.45f, 0.608f);
            p.Line(Stripe, 0f, 0.525f, 0.48f, 0.525f);
            p.Rect(Trim, 3.6f, 0.47f, 3.979f, 0.54f);
            p.Line(Stripe, 3.63f, 0.483f, 3.95f, 0.483f);
            p.Poly(Trim, 3.62f, 0.185f, 3.842f, 0.205f, 3.92f, 0.245f, 3.93f, 0.258f, 3.62f, 0.258f);

            // Escapamento saindo embaixo da traseira.
            p.Rect(Pipe, 0.047f, 0.275f, 0.13f, 0.295f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.289f, 0.36f, 0.325f);
            p.Ellipse(Well, front, 0.289f, 0.36f, 0.325f);

            p.ClipToBody();

            // Aerofólio no alto da tampa traseira.
            p.Poly(c.Darker, 0.05f, 1.015f, 0.065f, 1.05f, 0.23f, 1.055f, 0.33f, 1.04f, 0.32f, 1.005f, 0.24f, 0.995f,
                0.15f, 0.967f, 0.09f, 0.97f);
            p.Poly(c.Base, 0.06f, 1.017f, 0.072f, 1.042f, 0.23f, 1.047f, 0.318f, 1.035f, 0.31f, 1.01f, 0.235f, 1.002f,
                0.148f, 0.975f, 0.095f, 0.978f);
            p.Line(c.Lighter, 0.08f, 1.04f, 0.23f, 1.045f);
        }
    }
}
