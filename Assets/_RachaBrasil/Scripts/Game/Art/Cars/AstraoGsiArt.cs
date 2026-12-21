using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Astrão GSi: o Astra belga de 3 portas de 1995 (importado da Bélgica pela Chevrolet), em cunha. A forma
    /// foi traçada numa vista de lado sem perspectiva: a traseira curta com a lanterna escura na quina, o
    /// vidro de trás deitado até o aerofólio em cunha no fim do teto, o teto reto, o vidro lateral de trás
    /// com a ponta inclinada, a porta comprida, o para-brisa deitado e o capô comprido com a entrada de ar
    /// caindo até o bico baixo.
    /// Detalhes: os para-choques e as saias da cor do carro, o vinco do ombro, os vincos baixos com o friso
    /// fino, a coluna do meio preta, o retrovisor da cor do carro, a maçaneta, a tampa do tanque redonda, o
    /// farol, o farol de neblina e as rodas de cinco raios.
    /// Medidas: 2,517 m de entre-eixos e 1,40 m de altura; o comprimento ficou o do traçado, 3,92 m.
    /// </summary>
    internal static class AstraoGsiArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Well = new Color32(12, 12, 16, 255);
        private static readonly Color32 Frame = new Color32(20, 20, 24, 255);
        private static readonly Color32 Trim = new Color32(40, 40, 44, 255);
        private static readonly Color32 TrimLight = new Color32(76, 76, 82, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampRed = new Color32(150, 30, 38, 255);
        private static readonly Color32 LampSmoke = new Color32(70, 40, 46, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "astrao_gsi",
                inspiration = "Chevrolet Astra GSi 1995 (Astra F belga de 3 portas, importado)",
                widthM = 1.69f,
                heightM = 1.41f,
                wheelbaseM = 2.517f,
                rearOverhangM = 0.704f,
                frontOverhangM = 0.704f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.AstraFCurveFive
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,704
            float front = p.FrontAxleX; // 3,221

            // Lataria: traseira curta, teto reto, para-brisa deitado e o capô comprido até o bico baixo; os
            // para-choques entram no contorno.
            p.Poly(c.Base, 0.106f, 0.969f, 0.089f, 0.919f, 0.072f, 0.868f, 0.072f, 0.818f, 0.068f, 0.768f,
                0.086f, 0.717f, 0.075f, 0.667f, 0.034f, 0.617f, 0.027f, 0.566f, 0.045f, 0.516f, 0.048f, 0.466f, 0.045f, 0.415f, 0.045f, 0.365f, 0.079f, 0.315f,
                0.14f, 0.264f, 0.32f, 0.249f, 0.36f, 0.224f, 1.05f, 0.214f, 2.8f, 0.214f, 3.45f, 0.224f, 3.55f, 0.229f, 3.798f, 0.234f, 3.863f, 0.264f,
                3.904f, 0.315f, 3.911f, 0.365f, 3.921f, 0.415f, 3.921f, 0.466f, 3.918f, 0.516f, 3.866f, 0.566f, 3.856f, 0.617f, 3.839f, 0.667f, 3.82f, 0.703f,
                3.77f, 0.748f, 3.72f, 0.776f, 3.67f, 0.793f, 3.62f, 0.81f, 3.57f, 0.827f, 3.52f, 0.838f, 3.47f, 0.851f, 3.42f, 0.861f, 3.37f, 0.872f,
                3.32f, 0.882f, 3.27f, 0.89f, 3.22f, 0.9f, 3.17f, 0.907f, 3.12f, 0.917f, 3.07f, 0.924f, 3.02f, 0.931f, 2.97f, 0.938f, 2.92f, 0.948f,
                2.87f, 0.959f, 2.82f, 0.965f, 2.77f, 0.996f, 2.72f, 1.023f, 2.67f, 1.059f, 2.62f, 1.093f, 2.57f, 1.127f, 2.52f, 1.158f, 2.47f, 1.19f,
                2.42f, 1.221f, 2.37f, 1.255f, 2.32f, 1.286f, 2.27f, 1.313f, 2.22f, 1.338f, 2.17f, 1.352f, 2.12f, 1.362f, 2.07f, 1.372f, 2.02f, 1.379f,
                1.92f, 1.386f, 1.82f, 1.393f, 1.67f, 1.4f, 1.37f, 1.4f, 1.22f, 1.393f, 1.12f, 1.389f, 1.02f, 1.379f, 0.92f, 1.376f, 0.82f, 1.359f,
                0.77f, 1.352f, 0.72f, 1.348f, 0.62f, 1.335f, 0.52f, 1.328f, 0.49f, 1.322f, 0.47f, 1.221f, 0.42f, 1.186f, 0.37f, 1.158f, 0.32f, 1.124f,
                0.27f, 1.093f, 0.22f, 1.065f, 0.17f, 1.048f, 0.14f, 1.019f);
            p.SealBody();

            // Luz: acima do vinco do ombro mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.889f, 2.75f, 0.878f, 3.8f, 0.727f, 3.95f, 0.727f, 3.95f, 1.473f, 0f, 1.473f);
            p.TopLight(c.Lighter, 1.019f);
            p.Line(c.Lighter, 0.22f, 0.894f, 2.7f, 0.883f);
            p.Line(c.Lighter, 2.75f, 0.818f, 3.75f, 0.737f);
            p.Line(c.Lighter, 0.05f, 0.466f, 3.88f, 0.466f);
            p.Line(c.Dark, 0.05f, 0.452f, 3.88f, 0.452f);

            // Vidro de trás deitado sob o aerofólio e o recorte da tampa.
            p.Poly(Glass, 0.14f, 1.035f, 0.47f, 1.236f, 0.49f, 1.211f, 0.19f, 1.024f);
            p.Line(GlassLight, 0.17f, 1.038f, 0.47f, 1.221f);
            p.Line(c.Darker, 0.48f, 1.191f, 0.27f, 1.009f);
            p.Line(c.Darker, 0.27f, 1.009f, 0.22f, 0.949f);
            p.Line(c.Darker, 0.22f, 0.949f, 0.22f, 0.863f);
            p.Line(Frame, 0.07f, 1.019f, 0.13f, 1.045f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Dark, rear, 0.298f, 0.37f, 0.36f);
            p.Ellipse(c.Dark, front, 0.298f, 0.37f, 0.36f);
            p.Ellipse(c.Base, rear, 0.298f, 0.36f, 0.352f);
            p.Ellipse(c.Base, front, 0.298f, 0.36f, 0.352f);

            // Vidro lateral de trás com a ponta inclinada, a coluna do meio preta e o vidro da porta.
            p.Poly(Frame, 0.52f, 0.984f, 1.52f, 0.954f, 1.52f, 1.322f, 0.84f, 1.316f);
            p.Poly(Glass, 0.57f, 0.999f, 1.4f, 0.974f, 1.4f, 1.296f, 0.85f, 1.296f);
            p.Poly(GlassLight, 0.61f, 1.002f, 1.39f, 0.979f, 1.39f, 1.286f, 0.855f, 1.286f);
            p.Poly(Frame, 1.52f, 0.929f, 2.46f, 0.924f, 2.36f, 1.04f, 2.15f, 1.221f, 2f, 1.296f, 1.52f, 1.322f);
            p.Poly(Glass, 1.55f, 0.944f, 2.4f, 0.939f, 2.33f, 1.029f, 2.13f, 1.201f, 1.99f, 1.276f, 1.55f, 1.293f);
            p.Poly(GlassLight, 1.56f, 0.949f, 2.38f, 0.945f, 2.32f, 1.024f, 2.125f, 1.194f, 1.985f, 1.268f,
                1.56f, 1.284f);

            // Para-brisa deitado e o limpador.
            p.Poly(GlassLight, 2.1f, 1.357f, 2.8f, 0.969f, 2.75f, 0.964f, 2.07f, 1.342f);
            p.Line(Frame, 2.75f, 0.949f, 2.85f, 0.969f);

            // Retrovisor da cor do carro com o pé preto.
            p.Poly(Frame, 2.33f, 0.919f, 2.56f, 0.919f, 2.5f, 0.989f, 2.36f, 1.009f);
            p.Poly(c.Dark, 2.37f, 0.944f, 2.5f, 0.944f, 2.53f, 0.974f, 2.52f, 1.045f, 2.49f, 1.065f, 2.4f, 1.065f,
                2.37f, 1.04f);
            p.Poly(c.Base, 2.38f, 0.954f, 2.49f, 0.954f, 2.517f, 0.979f, 2.51f, 1.04f, 2.485f, 1.055f, 2.405f, 1.055f,
                2.38f, 1.035f);
            p.Line(c.Lighter, 2.4f, 1.047f, 2.48f, 1.047f);

            // Recortes da porta, a maçaneta e a tampa do tanque.
            p.Line(c.Darker, 1.5f, 0.949f, 1.48f, 0.435f);
            p.Line(c.Darker, 1.48f, 0.435f, 1.52f, 0.315f);
            p.Line(c.Darker, 1.52f, 0.315f, 2.67f, 0.315f);
            p.Line(c.Darker, 2.7f, 0.969f, 2.67f, 0.315f);
            p.Rect(Frame, 1.58f, 0.748f, 1.74f, 0.798f);
            p.Rect(TrimLight, 1.6f, 0.778f, 1.72f, 0.788f);
            p.Ellipse(c.Darker, 0.47f, 0.758f, 0.07f, 0.068f);
            p.Ellipse(c.Base, 0.47f, 0.758f, 0.061f, 0.059f);

            // Lanterna escura na quina.
            p.Poly(Frame, 0.065f, 0.697f, 0.235f, 0.697f, 0.235f, 0.858f, 0.22f, 0.868f, 0.075f, 0.868f, 0.065f, 0.858f);
            p.Poly(LampSmoke, 0.075f, 0.707f, 0.225f, 0.707f, 0.225f, 0.853f, 0.075f, 0.853f);
            p.Poly(LampRed, 0.08f, 0.778f, 0.22f, 0.778f, 0.22f, 0.848f, 0.08f, 0.848f);

            // Entrada de ar no capô, o farol, a junção dos para-choques e o farol de neblina.
            p.Poly(Frame, 3.1f, 0.863f, 3.3f, 0.853f, 3.31f, 0.868f, 3.12f, 0.88f);
            p.Poly(c.Darker, 3.67f, 0.677f, 3.7f, 0.717f, 3.78f, 0.732f, 3.86f, 0.727f, 3.87f, 0.642f, 3.72f, 0.637f);
            p.Poly(LampLens, 3.68f, 0.677f, 3.705f, 0.71f, 3.78f, 0.723f, 3.855f, 0.717f, 3.862f, 0.649f, 3.725f, 0.645f);
            p.Line(c.Darker, 3.5f, 0.612f, 3.88f, 0.607f);
            p.Line(c.Darker, 0.05f, 0.647f, 0.33f, 0.647f);
            p.Poly(c.Darker, 3.795f, 0.309f, 3.875f, 0.309f, 3.88f, 0.385f, 3.8f, 0.385f);
            p.Poly(LampLens, 3.805f, 0.32f, 3.868f, 0.32f, 3.87f, 0.375f, 3.81f, 0.375f);
            p.Line(c.Dark, 3.55f, 0.239f, 3.86f, 0.249f);
            p.Line(c.Dark, 0.06f, 0.249f, 0.32f, 0.244f);

            // Friso fino pela lateral e a soleira.
            p.Rect(Trim, 1f, 0.571f, 3f, 0.586f);
            p.Line(c.Lighter, 1f, 0.591f, 3f, 0.591f);
            p.Line(c.Lighter, 1.05f, 0.304f, 2.75f, 0.304f);
            p.Rect(c.Dark, 1.05f, 0.219f, 2.8f, 0.239f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.298f, 0.35f, 0.345f);
            p.Ellipse(Well, front, 0.298f, 0.35f, 0.345f);

            p.ClipToBody();

            // Aerofólio em cunha no fim do teto.
            p.Poly(c.Dark, 0.47f, 1.226f, 0.475f, 1.332f, 0.76f, 1.337f, 0.77f, 1.311f, 0.6f, 1.271f);
            p.Poly(c.Light, 0.485f, 1.241f, 0.488f, 1.322f, 0.74f, 1.327f, 0.745f, 1.314f, 0.6f, 1.279f);
            p.Line(c.Lighter, 0.49f, 1.324f, 0.74f, 1.329f);
        }
    }
}
