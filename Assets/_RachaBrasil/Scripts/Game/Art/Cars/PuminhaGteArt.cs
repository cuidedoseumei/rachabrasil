using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Puminha GTE: o Puma GTE de 1976, o cupê de fibra de vidro feito no Brasil sobre a mecânica VW. A
    /// forma foi traçada numa vista de lado sem perspectiva: traseira curta e arredondada, o teto descendo
    /// em fastback comprido até a ponta, para-brisa inclinado e o capô baixo e comprido caindo até o bico
    /// arredondado. Detalhes: os vidros laterais com a moldura preta, o vidro fixo atrás da porta e o
    /// quebra-vento, o retrovisor cromado em bala, a maçaneta cromada, a entrada de ar com aletas atrás da
    /// porta, a emenda da tampa do motor, o farol carenado com a cobertura de acrílico, os para-choques
    /// de lâmina cromada, as fendas embaixo do bico, o escapamento à mostra e as rodas de liga de seis raios
    /// pretos com a borda prateada e o miolo com as quatro porcas. Medidas: 2,15 m de entre-eixos e
    /// 1,18 m de altura; o comprimento ficou o do traçado, 3,79 m.
    /// </summary>
    internal static class PuminhaGteArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 238, 242, 255);
        private static readonly Color32 ChromeDark = new Color32(104, 108, 116, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 Frame = new Color32(30, 30, 34, 255);
        private static readonly Color32 LampLens = new Color32(206, 214, 218, 255);
        private static readonly Color32 LampRed = new Color32(150, 22, 28, 255);
        private static readonly Color32 LampAmber = new Color32(236, 132, 30, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "puminha_gte",
                inspiration = "Puma GTE 1600 1976 (cupê de fibra)",
                widthM = 1.60f,
                heightM = 1.18f,
                wheelbaseM = 2.15f,
                rearOverhangM = 0.828f,
                frontOverhangM = 0.809f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.PumaSixSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,828
            float front = p.FrontAxleX; // 2,978
            float length = front + 0.809f;
            float px = p.Pixel;

            // Lataria: traseira curta e arredondada, fastback comprido, para-brisa inclinado e o capô baixo até
            // o bico redondo; os para-choques de lâmina e o escapamento entram no contorno.
            p.Poly(c.Base, 0.5f, 0.227f, 0.3f, 0.237f, 0.25f, 0.247f, 0.25f, 0.282f, 0.06f, 0.282f,
                0.05f, 0.302f, 0.06f, 0.321f, 0.11f, 0.321f, 0.11f, 0.341f, 0.1f, 0.411f, 0.09f, 0.443f, 0.01f, 0.446f, 0f, 0.471f, 0.01f, 0.498f,
                0.04f, 0.501f, 0.036f, 0.561f, 0.035f, 0.66f, 0.04f, 0.74f, 0.06f, 0.755f, 0.1f, 0.766f, 0.2f, 0.775f, 0.25f, 0.795f, 0.3f, 0.817f,
                0.35f, 0.84f, 0.4f, 0.86f, 0.45f, 0.876f, 0.5f, 0.895f, 0.55f, 0.915f, 0.6f, 0.934f, 0.65f, 0.95f, 0.7f, 0.97f, 0.75f, 0.985f,
                0.8f, 1.004f, 0.85f, 1.021f, 0.9f, 1.04f, 0.95f, 1.056f, 1f, 1.073f, 1.05f, 1.089f, 1.1f, 1.102f, 1.15f, 1.121f, 1.2f, 1.131f,
                1.25f, 1.141f, 1.3f, 1.15f, 1.35f, 1.157f, 1.4f, 1.163f, 1.5f, 1.17f, 1.6f, 1.176f, 1.7f, 1.18f, 1.8f, 1.176f, 1.9f, 1.17f,
                1.95f, 1.167f, 2f, 1.157f, 2.05f, 1.147f, 2.1f, 1.124f, 2.15f, 1.098f, 2.2f, 1.076f, 2.25f, 1.047f, 2.3f, 1.017f, 2.35f, 0.988f,
                2.4f, 0.963f, 2.45f, 0.931f, 2.5f, 0.895f, 2.55f, 0.86f, 2.6f, 0.85f, 2.7f, 0.843f, 2.8f, 0.83f, 2.9f, 0.817f, 3f, 0.804f,
                3.1f, 0.788f, 3.2f, 0.766f, 3.3f, 0.743f, 3.4f, 0.717f, 3.45f, 0.695f, 3.5f, 0.665f, 3.55f, 0.626f, 3.6f, 0.586f, 3.64f, 0.556f,
                3.67f, 0.531f, 3.7f, 0.501f, 3.72f, 0.486f, 3.78f, 0.481f, 3.787f, 0.461f, 3.77f, 0.441f, 3.725f, 0.441f, 3.725f, 0.411f, 3.722f, 0.312f,
                3.66f, 0.287f, 3.58f, 0.262f, 3.45f, 0.237f, 3.3f, 0.222f, 2.65f, 0.212f, 1.2f, 0.21f, 1.15f, 0.222f);
            p.SealBody();

            // Luz: o ombro claro, a parte de cima brilhando e a de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.67f, length, 0.8f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.431f);
            p.TopLight(c.Lighter, 0.81f);

            // Emenda da tampa do motor pela traseira e as aletas no fim do teto.
            p.Line(c.Dark, 0.1f, 0.768f, 0.6f, 0.94f);
            p.Line(c.Dark, 0.6f, 0.94f, 0.92f, 1.044f);
            p.Line(c.Darker, 0.3f, 0.86f, 0.34f, 0.875f);
            p.Line(c.Darker, 0.42f, 0.89f, 0.46f, 0.905f);

            // Escapamento cromado.
            p.Rect(ChromeDark, 0.06f, 0.282f, 0.25f, 0.321f);
            p.Rect(Chrome, 0.06f, 0.302f, 0.25f, 0.321f);

            // Lanterna pequena na traseira.
            p.Rect(LampRed, 0.036f, 0.591f, 0.055f, 0.67f);

            // Vidros com a moldura preta: o fixo atrás da porta, o da porta e o quebra-vento.
            p.Poly(Frame, 0.885f, 0.915f, 0.92f, 0.84f, 2.21f, 0.83f, 1.99f, 1.104f, 1.6f, 1.124f,
                1.3f, 1.109f, 1.1f, 1.084f, 0.95f, 0.999f);
            p.Poly(Glass, 0.91f, 0.91f, 0.94f, 0.855f, 1.155f, 0.855f, 1.155f, 1.071f, 1.1f, 1.065f,
                0.96f, 0.989f);
            p.Poly(GlassLight, 1f, 0.86f, 1.07f, 1.049f, 1.11f, 1.054f, 1.04f, 0.86f);
            p.Poly(Glass, 1.245f, 0.855f, 1.925f, 0.855f, 1.91f, 1.087f, 1.6f, 1.102f, 1.3f, 1.092f,
                1.245f, 1.087f);
            p.Poly(GlassMid, 1.245f, 1.049f, 1.912f, 1.049f, 1.91f, 1.087f, 1.6f, 1.102f, 1.3f, 1.092f,
                1.245f, 1.087f);
            p.Poly(GlassLight, 1.4f, 0.86f, 1.48f, 1.089f, 1.53f, 1.089f, 1.45f, 0.86f);
            p.Poly(Glass, 1.965f, 0.855f, 2.165f, 0.855f, 1.985f, 1.081f, 1.95f, 1.081f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassMid, 1.99f, 1.109f, 2.05f, 1.147f, 2.1f, 1.124f, 2.15f, 1.098f, 2.2f, 1.076f, 2.25f, 1.047f, 2.3f, 1.017f, 2.35f, 0.988f, 2.4f, 0.963f,
                2.45f, 0.931f, 2.5f, 0.895f, 2.55f, 0.86f, 2.52f, 0.88f, 2.4f, 0.87f, 2.22f, 0.845f);
            p.Line(Chrome, 2f, 1.134f, 2.51f, 0.88f);
            p.Line(Black, 2.48f, 0.87f, 2.6f, 0.9f);

            // Retrovisor cromado em bala.
            p.Line(Chrome, 2.03f, 0.81f, 2.06f, 0.78f);
            p.Rect(ChromeDark, 2.03f, 0.775f, 2.1f, 0.785f);
            p.Ellipse(ChromeDark, 2f, 0.84f, 0.05f, 0.035f);
            p.Ellipse(Chrome, 2f, 0.843f, 0.043f, 0.028f);
            p.Ellipse(ChromeLight, 1.99f, 0.855f, 0.025f, 0.01f);

            // Recorte da porta.
            p.Line(c.Darker, 1.21f, 0.82f, 2.22f, 0.82f);
            p.Line(c.Darker, 1.21f, 0.82f, 1.21f, 0.561f);
            p.Line(c.Darker, 1.21f, 0.561f, 1.26f, 0.341f);
            p.Line(c.Darker, 1.26f, 0.341f, 1.3f, 0.312f);
            p.Line(c.Darker, 1.3f, 0.312f, 2.44f, 0.312f);
            p.Line(c.Darker, 2.44f, 0.312f, 2.475f, 0.341f);
            p.Line(c.Darker, 2.475f, 0.341f, 2.475f, 0.77f);
            p.Line(c.Darker, 2.475f, 0.77f, 2.44f, 0.805f);
            p.Line(c.Darker, 2.44f, 0.805f, 2.22f, 0.82f);

            // Maçaneta cromada.
            p.Rect(Chrome, 1.43f, 0.72f, 1.6f, 0.738f);
            p.Ellipse(Chrome, 1.44f, 0.725f, 0.018f, 0.016f);
            p.Ellipse(ChromeDark, 1.44f, 0.725f, 0.008f, 0.007f);

            // Entrada de ar com aletas atrás da porta.
            p.Poly(c.Dark, 1.1f, 0.745f, 1.35f, 0.745f, 1.2f, 0.726f, 1.16f, 0.71f, 1.155f, 0.675f,
                1.38f, 0.655f, 1.12f, 0.655f, 1.1f, 0.68f);
            p.Rect(Black, 1.113f, 0.675f, 1.15f, 0.722f);
            p.Line(c.Dark, 1.125f, 0.675f, 1.125f, 0.722f);
            p.Line(c.Dark, 1.138f, 0.675f, 1.138f, 0.722f);

            // Soleira mais escura.
            p.Rect(PlaceholderArt.Shade(c.Base, 0.72f), 1.15f, 0.21f, 2.66f, 0.247f);

            // Caixas de roda com a borda do para-lama.
            p.Ellipse(c.Light, rear, 0.3145f, 0.377f, 0.37f);
            p.Ellipse(Well, rear, 0.3145f, 0.365f, 0.358f);
            p.Ellipse(c.Light, front, 0.3145f, 0.372f, 0.357f);
            p.Ellipse(Well, front, 0.3145f, 0.36f, 0.345f);

            // Farol carenado com a cobertura de acrílico e o pisca.
            p.Poly(ChromeDark, 3.42f, 0.71f, 3.47f, 0.7f, 3.55f, 0.631f, 3.61f, 0.551f, 3.625f, 0.506f,
                3.57f, 0.506f, 3.5f, 0.591f, 3.44f, 0.67f);
            p.Poly(LampLens, 3.435f, 0.7f, 3.47f, 0.692f, 3.545f, 0.626f, 3.6f, 0.551f, 3.61f, 0.516f,
                3.575f, 0.516f, 3.505f, 0.596f, 3.45f, 0.67f);
            p.Rect(LampAmber, 3.6f, 0.488f, 3.635f, 0.501f);

            // Para-choques de lâmina cromada.
            p.Poly(Chrome, 0f, 0.471f, 0.01f, 0.496f, 0.3f, 0.493f, 0.31f, 0.471f, 0.3f, 0.448f,
                0.01f, 0.446f);
            p.Rect(ChromeLight, 0.02f, 0.481f, 0.29f, 0.489f);
            p.Poly(Chrome, 3.4f, 0.471f, 3.42f, 0.486f, 3.78f, 0.481f, 3.787f, 0.461f, 3.77f, 0.443f,
                3.42f, 0.443f);
            p.Rect(ChromeLight, 3.43f, 0.471f, 3.77f, 0.479f);

            // Fendas embaixo do bico.
            p.Line(c.Darker, 3.68f, 0.341f, 3.7f, 0.411f);
            p.Line(c.Darker, 3.7f, 0.341f, 3.715f, 0.411f);

            p.ClipToBody();
        }
    }
}
