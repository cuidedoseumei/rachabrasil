using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Monzão S/R: o Chevrolet Monza S/R de 1987, o hatch de 3 portas esportivo feito no Brasil. A forma
    /// foi traçada numa vista de lado sem perspectiva: a traseira curta com o aerofólio preto na tampa, a
    /// coluna traseira deitada com o vidro da tampa, o teto reto, o para-brisa inclinado e o capô em queda
    /// até a frente baixa. Detalhes: a parte de baixo cinza-escura de ponta a ponta com os para-choques e
    /// as saias, o filete vermelho do S/R, a coluna central preta com as aletas, o vidro lateral traseiro
    /// e o da porta com a moldura preta, o quebra-vento, o retrovisor preto, a maçaneta preta com a
    /// fechadura, a tampa do tanque redonda, as caixas de roda com a borda, a lanterna âmbar e vermelha, o
    /// farol, o farol de neblina e as rodas de disco com os rasgos em X.
    /// Medidas: 2,57 m de entre-eixos e 1,35 m de altura; o comprimento ficou o do traçado, 4,14 m.
    /// </summary>
    internal static class MonzaoSrArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 ChromeDark = new Color32(104, 108, 116, 255);
        private static readonly Color32 Well = new Color32(14, 14, 18, 255);
        private static readonly Color32 Frame = new Color32(22, 22, 26, 255);
        private static readonly Color32 Lower = new Color32(48, 48, 54, 255);
        private static readonly Color32 LowerLight = new Color32(72, 72, 80, 255);
        private static readonly Color32 Rubber = new Color32(32, 32, 38, 255);
        private static readonly Color32 StripeRed = new Color32(176, 40, 40, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampRed = new Color32(140, 24, 28, 255);
        private static readonly Color32 LampAmber = new Color32(222, 128, 36, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "monzao_sr",
                inspiration = "Chevrolet Monza S/R 1.8 1987 (hatch de 3 portas)",
                widthM = 1.66f,
                heightM = 1.35f,
                wheelbaseM = 2.574f,
                rearOverhangM = 0.837f,
                frontOverhangM = 0.730f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.MonzaSrX
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,837
            float front = p.FrontAxleX; // 3,411
            float length = front + 0.730f;
            float px = p.Pixel;

            // Lataria: traseira curta com o aerofólio, coluna deitada, teto reto, para-brisa inclinado e o
            // capô em queda; os para-choques e as saias entram no contorno.
            p.Poly(c.Base, 0.08f, 0.9f, 0.072f, 0.846f, 0.065f, 0.797f, 0.058f, 0.748f, 0.058f, 0.65f,
                0.072f, 0.601f, 0.075f, 0.576f, 0.005f, 0.576f, 0f, 0.562f, 0f, 0.454f, 0.03f, 0.444f, 0.11f, 0.405f, 0.155f, 0.356f, 0.2f, 0.327f,
                0.5f, 0.307f, 0.55f, 0.288f, 0.6f, 0.226f, 3f, 0.226f, 3.75f, 0.258f, 4.06f, 0.258f, 4.08f, 0.307f, 4.12f, 0.307f, 4.12f, 0.388f,
                4.128f, 0.405f, 4.131f, 0.454f, 4.141f, 0.503f, 4.141f, 0.542f, 4.114f, 0.552f, 4.1f, 0.557f, 4.05f, 0.684f, 4f, 0.748f, 3.95f, 0.785f,
                3.9f, 0.806f, 3.85f, 0.822f, 3.8f, 0.832f, 3.75f, 0.842f, 3.7f, 0.853f, 3.65f, 0.862f, 3.6f, 0.869f, 3.55f, 0.879f, 3.5f, 0.886f,
                3.45f, 0.893f, 3.4f, 0.896f, 3.35f, 0.902f, 3.3f, 0.909f, 3.25f, 0.916f, 3.2f, 0.919f, 3.15f, 0.926f, 3.1f, 0.93f, 3.05f, 0.933f,
                3f, 0.937f, 2.92f, 0.946f, 2.85f, 0.991f, 2.8f, 1.024f, 2.75f, 1.057f, 2.7f, 1.094f, 2.65f, 1.125f, 2.6f, 1.162f, 2.55f, 1.195f,
                2.5f, 1.228f, 2.45f, 1.266f, 2.4f, 1.3f, 2.35f, 1.313f, 2.3f, 1.323f, 2.25f, 1.333f, 2.2f, 1.336f, 2.15f, 1.34f, 2.1f, 1.343f,
                2f, 1.347f, 1.9f, 1.35f, 1.6f, 1.35f, 1.5f, 1.347f, 1.4f, 1.343f, 1.35f, 1.34f, 1.3f, 1.336f, 1.25f, 1.333f, 1.2f, 1.329f,
                1.15f, 1.323f, 1.1f, 1.317f, 1.05f, 1.306f, 1f, 1.3f, 0.95f, 1.273f, 0.9f, 1.249f, 0.85f, 1.228f, 0.8f, 1.209f, 0.75f, 1.199f,
                0.7f, 1.185f, 0.65f, 1.165f, 0.6f, 1.148f, 0.55f, 1.132f, 0.5f, 1.115f, 0.45f, 1.091f, 0.4f, 1.071f, 0.35f, 1.05f, 0.3f, 1.031f,
                0.28f, 1.012f, 0.06f, 1.009f, 0.035f, 0.997f, 0.04f, 0.983f, 0.06f, 0.934f);
            p.SealBody();

            // Luz: acima da cintura mais claro e a parte de cima brilhando.
            p.Rect(c.Light, 0f, 0.748f, length, 1.384f);
            p.TopLight(c.Lighter, 0.944f);

            // Aerofólio preto na tampa traseira e a junta da tampa.
            p.Poly(Rubber, 0.035f, 0.997f, 0.06f, 1.009f, 0.28f, 1.012f, 0.3f, 1.002f, 0.2f, 0.983f, 0.12f, 0.958f,
                0.09f, 0.924f, 0.08f, 0.9f, 0.06f, 0.934f, 0.04f, 0.983f);
            p.Line(LowerLight, 0.06f, 1.004f, 0.28f, 1.007f);
            p.Line(c.Darker, 0.11f, 0.855f, 0.15f, 0.9f);
            p.Line(c.Darker, 0.15f, 0.9f, 0.53f, 1.041f);

            // Vidro da tampa, a faixa ao longo da coluna deitada.
            p.Poly(Glass, 0.3f, 1.027f, 0.35f, 1.046f, 0.4f, 1.067f, 0.45f, 1.088f, 0.5f, 1.111f,
                0.55f, 1.128f, 0.6f, 1.144f, 0.65f, 1.161f, 0.7f, 1.181f, 0.75f, 1.195f, 0.8f, 1.205f, 0.85f, 1.225f, 0.9f, 1.245f, 0.95f, 1.269f,
                1f, 1.296f, 1f, 1.253f, 0.3f, 0.997f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Lighter, rear, 0.295f, 0.38f, 0.40f);
            p.Ellipse(c.Lighter, front, 0.295f, 0.38f, 0.40f);
            p.Ellipse(c.Base, rear, 0.295f, 0.36f, 0.375f);
            p.Ellipse(c.Base, front, 0.295f, 0.36f, 0.375f);

            // Parte de baixo cinza-escura de ponta a ponta, com o filete vermelho.
            p.Poly(Lower, 0f, 0.014f, 0f, 0.576f, 0.53f, 0.576f, 0.56f, 0.55f, 4.15f, 0.55f, 4.15f, 0.014f);
            p.Rect(Rubber, 0f, 0.537f, length, 0.55f);
            p.Rect(StripeRed, 0f, 0.523f, length, 0.532f);
            p.Rect(LowerLight, 0f, 0.503f, length, 0.508f);
            p.Rect(LowerLight, 0f, 0.483f, length, 0.488f);
            p.Rect(Rubber, 0f, 0.562f, 0.53f, 0.576f);

            // Lanterna âmbar e vermelha na traseira.
            p.Rect(Frame, 0.058f, 0.613f, 0.11f, 0.785f);
            p.Rect(LampAmber, 0.063f, 0.699f, 0.105f, 0.78f);
            p.Rect(LampRed, 0.063f, 0.618f, 0.105f, 0.696f);

            // Tampa do tanque redonda.
            p.Ellipse(c.Darker, 0.547f, 0.74f, 0.067f, 0.066f);
            p.Ellipse(c.Base, 0.547f, 0.74f, 0.062f, 0.061f);
            p.Ellipse(c.Darker, 0.495f, 0.733f, 0.008f, 0.008f);

            // Vidros com a moldura preta: o lateral traseiro, a coluna com as aletas, o da porta e o
            // quebra-vento.
            p.Poly(Frame, 0.53f, 1.037f, 0.63f, 0.88f, 2.72f, 0.87f, 2.32f, 1.286f, 1.07f, 1.286f);
            p.Poly(Glass, 0.585f, 1.032f, 0.65f, 0.9f, 1.455f, 0.9f, 1.455f, 1.245f, 1.07f, 1.257f);
            p.Poly(GlassLight, 0.75f, 0.904f, 1.45f, 0.904f, 1.45f, 1.239f, 1.07f, 1.249f, 0.75f, 1.11f);
            p.Line(LowerLight, 1.48f, 0.895f, 1.48f, 1.276f);
            p.Line(LowerLight, 1.51f, 0.895f, 1.51f, 1.276f);
            p.Line(LowerLight, 1.54f, 0.895f, 1.54f, 1.276f);
            p.Line(LowerLight, 1.57f, 0.895f, 1.57f, 1.276f);
            p.Poly(Glass, 1.645f, 0.89f, 2.36f, 0.89f, 2.3f, 1.242f, 1.645f, 1.242f);
            p.Poly(GlassLight, 1.655f, 0.9f, 2.35f, 0.9f, 2.295f, 1.232f, 1.655f, 1.232f);
            p.Poly(GlassMid, 2.4f, 0.89f, 2.65f, 0.89f, 2.37f, 1.169f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassLight, 2.33f, 1.316f, 2.93f, 0.948f, 2.88f, 0.948f, 2.3f, 1.296f);
            p.Line(Frame, 2.86f, 0.953f, 2.96f, 0.993f);

            // Retrovisor preto.
            p.Rect(Frame, 2.533f, 0.862f, 2.742f, 0.993f);
            p.Rect(LowerLight, 2.545f, 0.968f, 2.73f, 0.983f);

            // Recorte da porta e a maçaneta preta com a fechadura.
            p.Line(c.Darker, 1.633f, 0.88f, 1.617f, 0.699f);
            p.Line(c.Darker, 1.617f, 0.699f, 1.617f, 0.552f);
            p.Line(Frame, 1.617f, 0.552f, 1.633f, 0.307f);
            p.Line(Frame, 1.633f, 0.307f, 2.9f, 0.307f);
            p.Line(c.Darker, 2.8f, 0.87f, 2.87f, 0.826f);
            p.Line(c.Darker, 2.87f, 0.826f, 2.91f, 0.699f);
            p.Line(c.Darker, 2.91f, 0.699f, 2.915f, 0.552f);
            p.Line(Frame, 2.915f, 0.552f, 2.9f, 0.307f);
            p.Rect(Frame, 1.733f, 0.748f, 1.867f, 0.789f);
            p.Rect(LowerLight, 1.743f, 0.779f, 1.857f, 0.785f);
            p.Ellipse(ChromeDark, 1.79f, 0.699f, 0.012f, 0.012f);

            // Farol e o farol de neblina na frente.
            p.Rect(Frame, 3.975f, 0.547f, 4.075f, 0.753f);
            p.Rect(LampLens, 3.983f, 0.552f, 4.067f, 0.748f);
            p.Rect(Frame, 4.06f, 0.302f, 4.122f, 0.393f);
            p.Rect(LampLens, 4.067f, 0.307f, 4.117f, 0.388f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.295f, 0.335f, 0.348f);
            p.Ellipse(Well, front, 0.295f, 0.335f, 0.348f);

            p.ClipToBody();
        }
    }
}
