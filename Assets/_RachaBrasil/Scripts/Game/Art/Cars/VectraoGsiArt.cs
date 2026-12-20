using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Vectrão GSi: o Chevrolet Vectra GSi 2.0 16V de 1994, o sedã de 4 portas da primeira geração feita no
    /// Brasil. A forma foi traçada numa vista de lado sem perspectiva: o porta-malas com o aerofólio, o
    /// vidro traseiro inclinado, o vidro pequeno na coluna de trás, o teto arredondado, o para-brisa
    /// inclinado e o capô longo e baixo até a frente em cunha. Detalhes: os para-choques da cor do carro
    /// com o friso preto, o friso lateral preto, as saias laterais, a coluna do meio preta inclinada, os
    /// vidros com a moldura preta, o retrovisor da cor do carro, as maçanetas pretas embutidas, a tampa
    /// redonda do tanque, as caixas de roda, a lanterna escura, o farol estreito, o escapamento e as rodas
    /// em leque de oito janelas.
    /// Medidas: 2,60 m de entre-eixos e 1,40 m de altura; o comprimento ficou o do traçado, 4,25 m.
    /// </summary>
    internal static class VectraoGsiArt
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
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampSmoke = new Color32(66, 60, 64, 255);
        private static readonly Color32 LampRed = new Color32(110, 20, 26, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "vectrao_gsi",
                inspiration = "Chevrolet Vectra GSi 2.0 16V 1994 (sedã de 4 portas)",
                widthM = 1.70f,
                heightM = 1.40f,
                wheelbaseM = 2.60f,
                rearOverhangM = 0.893f,
                frontOverhangM = 0.756f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.VectraGsiEight
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,893
            float front = p.FrontAxleX; // 3,493

            // Lataria: porta-malas, vidro traseiro inclinado, teto arredondado, para-brisa inclinado e o capô
            // longo e baixo até a frente em cunha; os para-choques entram no contorno.
            p.Poly(c.Base, 0.085f, 1.004f, 0.078f, 0.954f, 0.067f, 0.904f, 0.06f, 0.854f, 0.053f, 0.804f,
                0.053f, 0.704f, 0.06f, 0.654f, 0.03f, 0.634f, 0f, 0.604f, 0f, 0.554f, 0.007f, 0.504f, 0.032f, 0.454f, 0.036f, 0.354f, 0.071f, 0.304f,
                0.55f, 0.294f, 0.6f, 0.224f, 1.2f, 0.214f, 3.15f, 0.214f, 3.8f, 0.219f, 3.975f, 0.214f, 4.171f, 0.254f, 4.217f, 0.304f, 4.213f, 0.404f,
                4.245f, 0.454f, 4.245f, 0.504f, 4.242f, 0.554f, 4.185f, 0.604f, 4.178f, 0.654f, 4.16f, 0.704f, 4.121f, 0.754f, 4.08f, 0.789f, 4.05f, 0.8f,
                4f, 0.821f, 3.95f, 0.839f, 3.9f, 0.853f, 3.85f, 0.864f, 3.8f, 0.878f, 3.75f, 0.889f, 3.7f, 0.896f, 3.65f, 0.906f, 3.6f, 0.913f,
                3.55f, 0.921f, 3.5f, 0.928f, 3.45f, 0.935f, 3.4f, 0.942f, 3.35f, 0.949f, 3.3f, 0.956f, 3.25f, 0.96f, 3.2f, 0.963f, 3.15f, 0.97f,
                3.1f, 0.984f, 3.05f, 1.009f, 3f, 1.02f, 2.95f, 1.052f, 2.9f, 1.084f, 2.85f, 1.116f, 2.8f, 1.148f, 2.75f, 1.18f, 2.7f, 1.212f,
                2.65f, 1.244f, 2.6f, 1.276f, 2.55f, 1.304f, 2.5f, 1.333f, 2.45f, 1.35f, 2.4f, 1.365f, 2.35f, 1.375f, 2.3f, 1.382f, 2.2f, 1.386f,
                2.1f, 1.393f, 2f, 1.397f, 1.65f, 1.397f, 1.55f, 1.393f, 1.5f, 1.389f, 1.45f, 1.386f, 1.4f, 1.382f, 1.35f, 1.379f, 1.3f, 1.372f,
                1.25f, 1.365f, 1.2f, 1.354f, 1.15f, 1.34f, 1.1f, 1.318f, 1.05f, 1.301f, 1f, 1.276f, 0.95f, 1.251f, 0.9f, 1.226f, 0.85f, 1.201f,
                0.8f, 1.173f, 0.75f, 1.148f, 0.7f, 1.119f, 0.65f, 1.091f, 0.6f, 1.063f, 0.55f, 1.041f, 0.45f, 1.034f, 0.4f, 1.032f, 0.3f, 1.028f,
                0.2f, 1.024f, 0.12f, 1.016f);
            p.SealBody();

            // Luz: acima do vinco da cintura mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.894f, 3.05f, 0.874f, 4.1f, 0.784f, 4.3f, 0.784f, 4.3f, 1.454f, 0f, 1.454f);
            p.TopLight(c.Lighter, 1.004f);
            p.Line(c.Lighter, 0.07f, 0.894f, 3.05f, 0.874f);
            p.Line(c.Light, 1.25f, 0.417f, 3.15f, 0.417f);
            p.Line(c.Dark, 1.2f, 1.374f, 2.38f, 1.369f);

            // Vidro traseiro inclinado.
            p.Poly(GlassMid, 0.6f, 1.059f, 0.65f, 1.087f, 0.7f, 1.115f, 0.75f, 1.144f, 0.8f, 1.169f, 0.85f, 1.197f, 0.9f, 1.222f, 0.95f, 1.247f, 1f, 1.272f,
                1.05f, 1.297f, 1.1f, 1.314f, 1.15f, 1.336f, 1.2f, 1.35f, 1.2f, 1.284f, 1.15f, 1.27f, 1.1f, 1.248f, 1.05f, 1.231f, 1f, 1.206f,
                0.95f, 1.181f, 0.9f, 1.156f, 0.85f, 1.131f, 0.8f, 1.103f, 0.75f, 1.078f, 0.7f, 1.049f, 0.65f, 1.021f, 0.6f, 0.993f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Dark, rear, 0.3075f, 0.40f, 0.355f);
            p.Ellipse(c.Dark, front, 0.3075f, 0.40f, 0.355f);
            p.Ellipse(c.Base, rear, 0.3075f, 0.39f, 0.347f);
            p.Ellipse(c.Base, front, 0.3075f, 0.39f, 0.347f);

            // Vidros com a moldura preta: o pequeno da coluna, o da porta de trás, a coluna do meio inclinada e o
            // da frente.
            p.Poly(Frame, 0.78f, 0.964f, 1.87f, 0.934f, 1.87f, 1.319f, 1.33f, 1.324f, 1.27f, 1.319f);
            p.Poly(Glass, 0.85f, 0.982f, 1.235f, 0.976f, 1.235f, 1.259f);
            p.Poly(GlassMid, 0.92f, 0.986f, 1.225f, 0.982f, 1.225f, 1.224f);
            p.Poly(Glass, 1.31f, 0.954f, 1.845f, 0.949f, 1.845f, 1.294f, 1.31f, 1.294f);
            p.Poly(GlassLight, 1.32f, 0.964f, 1.835f, 0.959f, 1.835f, 1.284f, 1.32f, 1.284f);
            p.Poly(Frame, 1.85f, 1.329f, 1.905f, 1.329f, 1.99f, 0.934f, 1.86f, 0.934f);
            p.Poly(Frame, 1.905f, 1.314f, 2.4f, 1.314f, 2.79f, 0.929f, 1.99f, 0.929f);
            p.Poly(Glass, 1.995f, 0.949f, 2.73f, 0.949f, 2.4f, 1.292f, 1.92f, 1.292f);
            p.Poly(GlassLight, 2.005f, 0.959f, 2.705f, 0.959f, 2.395f, 1.282f, 1.93f, 1.282f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassLight, 2.42f, 1.339f, 3.04f, 0.999f, 2.99f, 0.994f, 2.39f, 1.329f);
            p.Line(Frame, 3f, 0.989f, 3.1f, 1.004f);

            // Retrovisor da cor do carro com o pé preto.
            p.Poly(Frame, 2.62f, 0.929f, 2.7f, 0.929f, 2.7f, 1.024f);
            p.Poly(c.Dark, 2.67f, 0.884f, 2.87f, 0.884f, 2.9f, 0.914f, 2.89f, 1.004f, 2.86f, 1.034f, 2.69f, 1.034f,
                2.668f, 1.004f);
            p.Poly(c.Base, 2.68f, 0.894f, 2.86f, 0.894f, 2.888f, 0.919f, 2.878f, 0.999f, 2.852f, 1.024f,
                2.695f, 1.024f, 2.678f, 0.999f);
            p.Line(c.Lighter, 2.7f, 1.014f, 2.85f, 1.014f);

            // Recortes das portas, as maçanetas pretas embutidas e a tampa redonda do tanque.
            p.Line(c.Darker, 1.3f, 1.334f, 1.045f, 0.934f);
            p.Line(c.Darker, 1.045f, 0.934f, 1.04f, 0.754f);
            p.Line(c.Darker, 1.04f, 0.754f, 1.08f, 0.664f);
            p.Line(c.Darker, 1.08f, 0.664f, 1.18f, 0.554f);
            p.Line(c.Darker, 1.18f, 0.554f, 1.24f, 0.424f);
            p.Line(c.Darker, 1.24f, 0.424f, 1.26f, 0.309f);
            p.Line(c.Darker, 1.26f, 0.307f, 3.02f, 0.307f);
            p.Line(c.Darker, 1.97f, 0.934f, 1.97f, 0.309f);
            p.Line(c.Darker, 2.98f, 0.984f, 3.04f, 0.854f);
            p.Line(c.Darker, 3.04f, 0.854f, 3.05f, 0.604f);
            p.Line(c.Darker, 3.05f, 0.604f, 3.04f, 0.404f);
            p.Line(c.Darker, 3.04f, 0.404f, 3.02f, 0.309f);
            p.Rect(c.Darker, 1.158f, 0.743f, 1.325f, 0.832f);
            p.Rect(Frame, 1.17f, 0.754f, 1.313f, 0.821f);
            p.Rect(c.Darker, 2.03f, 0.743f, 2.19f, 0.832f);
            p.Rect(Frame, 2.042f, 0.754f, 2.178f, 0.821f);
            p.Ellipse(Chrome, 2.06f, 0.789f, 0.012f, 0.012f);
            p.Ellipse(c.Darker, 0.58f, 0.776f, 0.07f, 0.07f);
            p.Ellipse(c.Base, 0.58f, 0.776f, 0.062f, 0.062f);

            // Lanterna escura e o farol estreito.
            p.Rect(LampSmoke, 0.055f, 0.651f, 0.138f, 0.876f);
            p.Rect(LampRed, 0.06f, 0.659f, 0.132f, 0.824f);
            p.Poly(c.Dark, 4.025f, 0.607f, 4.185f, 0.607f, 4.175f, 0.664f, 4.14f, 0.716f, 4.05f, 0.737f, 4.03f, 0.704f);
            p.Poly(LampLens, 4.035f, 0.616f, 4.175f, 0.616f, 4.165f, 0.66f, 4.135f, 0.707f, 4.055f, 0.726f,
                4.04f, 0.704f);

            // Friso lateral preto.
            p.Rect(Trim, 1.25f, 0.557f, 3.15f, 0.602f);
            p.Line(TrimLight, 1.25f, 0.6f, 3.15f, 0.6f);
            p.Line(c.Darker, 1.97f, 0.557f, 1.97f, 0.602f);
            p.Line(c.Darker, 3.05f, 0.557f, 3.05f, 0.602f);

            // Saias laterais.
            p.Rect(c.Dark, 1.2f, 0.214f, 3.15f, 0.239f);
            p.Line(c.Lighter, 1.25f, 0.274f, 3.1f, 0.274f);

            // Frisos pretos dos para-choques da cor do carro e as linhas de baixo.
            p.Poly(Trim, 0f, 0.604f, 0.03f, 0.634f, 0.62f, 0.634f, 0.62f, 0.601f, 0f, 0.601f);
            p.Line(c.Dark, 0.02f, 0.367f, 0.55f, 0.367f);
            p.Poly(Trim, 3.8f, 0.576f, 4.21f, 0.576f, 4.242f, 0.559f, 4.242f, 0.551f, 3.8f, 0.551f);
            p.Line(c.Dark, 3.8f, 0.417f, 4.22f, 0.417f);
            p.Rect(c.Darker, 4.15f, 0.304f, 4.205f, 0.384f);

            // Escapamento saindo embaixo da traseira.
            p.Rect(Pipe, 0.05f, 0.309f, 0.12f, 0.334f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.3075f, 0.38f, 0.337f);
            p.Ellipse(Well, front, 0.3075f, 0.38f, 0.337f);

            p.ClipToBody();

            // Aerofólio sobre a tampa do porta-malas.
            p.Poly(c.Darker, 0.08f, 0.999f, 0.085f, 1.039f, 0.13f, 1.064f, 0.36f, 1.059f, 0.405f, 1.04f,
                0.36f, 1.026f, 0.15f, 1.024f, 0.12f, 0.994f);
            p.Poly(c.Base, 0.088f, 1.004f, 0.092f, 1.034f, 0.132f, 1.056f, 0.355f, 1.051f, 0.39f, 1.038f,
                0.355f, 1.032f, 0.148f, 1.03f, 0.118f, 1.002f);
            p.Line(c.Lighter, 0.13f, 1.052f, 0.35f, 1.048f);
        }
    }
}
