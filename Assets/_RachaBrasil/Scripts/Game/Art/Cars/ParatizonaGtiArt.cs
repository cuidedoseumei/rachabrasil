using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Paratizona GTI 16V: a Volkswagen Parati GTI 16V de 1998, a perua de 2 portas laterais e tampa traseira
    /// da segunda geração feita no Brasil. A forma foi traçada numa vista de lado sem perspectiva: a tampa
    /// traseira inclinada, os dois vidros laterais de trás com a coluna preta inclinada, o teto comprido com
    /// o bagageiro, a porta grande, o para-brisa inclinado e o capô curvo até a frente arredondada.
    /// Detalhes: os para-choques da cor do carro com o lábio preto, o friso lateral preto, as saias
    /// laterais, a coluna do meio preta, os vidros com a moldura preta, o retrovisor da cor do carro, a
    /// maçaneta preta, a tampa do tanque, as caixas de roda, a lanterna, o farol e as rodas de cinco raios.
    /// Medidas: 2,47 m de entre-eixos e 1,36 m de altura até o teto; o comprimento ficou o do traçado, 3,99 m.
    /// </summary>
    internal static class ParatizonaGtiArt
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
        private static readonly Color32 LampSmoke = new Color32(66, 60, 64, 255);
        private static readonly Color32 LampRed = new Color32(150, 26, 30, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "paratizona_gti",
                inspiration = "Volkswagen Parati GTI 16V 1998 (perua de 2 portas, segunda geração)",
                widthM = 1.64f,
                heightM = 1.45f,
                wheelbaseM = 2.468f,
                rearOverhangM = 0.805f,
                frontOverhangM = 0.720f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.PointerGtiFive
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,805
            float front = p.FrontAxleX; // 3,273

            // Lataria: tampa traseira inclinada, teto comprido, para-brisa inclinado e o capô curvo até a frente
            // arredondada; os para-choques entram no contorno.
            p.Poly(c.Base, 0.1f, 0.991f, 0.078f, 0.944f, 0.065f, 0.894f, 0.058f, 0.844f, 0.051f, 0.794f,
                0.048f, 0.744f, 0.048f, 0.694f, 0.041f, 0.644f, 0.003f, 0.594f, 0f, 0.544f, 0.003f, 0.494f, 0.017f, 0.444f, 0.027f, 0.394f, 0.054f, 0.344f,
                0.133f, 0.294f, 0.47f, 0.294f, 0.52f, 0.214f, 1f, 0.209f, 3f, 0.209f, 3.55f, 0.214f, 3.65f, 0.232f, 3.863f, 0.244f, 3.928f, 0.294f,
                3.945f, 0.344f, 3.958f, 0.394f, 3.993f, 0.444f, 3.989f, 0.494f, 3.986f, 0.544f, 3.952f, 0.594f, 3.945f, 0.644f, 3.931f, 0.694f, 3.914f, 0.744f,
                3.87f, 0.784f, 3.85f, 0.79f, 3.8f, 0.811f, 3.75f, 0.828f, 3.7f, 0.845f, 3.65f, 0.859f, 3.6f, 0.872f, 3.55f, 0.882f, 3.5f, 0.893f,
                3.45f, 0.903f, 3.4f, 0.913f, 3.35f, 0.92f, 3.3f, 0.927f, 3.25f, 0.933f, 3.2f, 0.94f, 3.15f, 0.947f, 3.1f, 0.95f, 3.05f, 0.957f,
                3f, 0.974f, 2.95f, 0.991f, 2.9f, 0.998f, 2.85f, 1.025f, 2.8f, 1.059f, 2.75f, 1.093f, 2.7f, 1.124f, 2.65f, 1.155f, 2.6f, 1.189f,
                2.55f, 1.223f, 2.5f, 1.253f, 2.45f, 1.284f, 2.4f, 1.315f, 2.35f, 1.332f, 2.3f, 1.342f, 2.25f, 1.35f, 2.1f, 1.356f, 1f, 1.356f,
                0.55f, 1.352f, 0.45f, 1.345f, 0.4f, 1.338f, 0.35f, 1.328f, 0.33f, 1.294f, 0.3f, 1.216f, 0.25f, 1.165f, 0.2f, 1.11f, 0.15f, 1.049f);
            p.SealBody();

            // Luz: acima da cintura mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.964f, 2.85f, 0.934f, 3.85f, 0.784f, 4.1f, 0.784f, 4.1f, 1.474f, 0f, 1.474f);
            p.TopLight(c.Lighter, 0.994f);
            p.Line(c.Lighter, 2.87f, 0.924f, 3.8f, 0.794f);
            p.Line(c.Light, 1.1f, 0.407f, 2.98f, 0.407f);

            // Recorte da tampa traseira.
            p.Line(c.Darker, 0.48f, 1.314f, 0.197f, 0.991f);
            p.Line(c.Darker, 0.197f, 0.991f, 0.18f, 0.944f);
            p.Line(c.Darker, 0.18f, 0.944f, 0.18f, 0.644f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Dark, rear, 0.288f, 0.385f, 0.37f);
            p.Ellipse(c.Dark, front, 0.288f, 0.385f, 0.37f);
            p.Ellipse(c.Base, rear, 0.288f, 0.375f, 0.362f);
            p.Ellipse(c.Base, front, 0.288f, 0.375f, 0.362f);

            // Vidros laterais de trás com a coluna preta inclinada, a coluna do meio preta e o vidro da porta.
            p.Poly(Frame, 0.28f, 0.969f, 1.65f, 0.924f, 1.65f, 1.329f, 0.55f, 1.324f, 0.52f, 1.309f);
            p.Poly(Glass, 0.32f, 0.987f, 0.83f, 0.979f, 1.01f, 1.294f, 0.54f, 1.294f);
            p.Poly(GlassLight, 0.42f, 0.989f, 0.82f, 0.984f, 0.99f, 1.284f, 0.58f, 1.284f);
            p.Poly(Glass, 0.92f, 0.969f, 1.565f, 0.946f, 1.565f, 1.294f, 1.12f, 1.294f);
            p.Poly(GlassLight, 0.94f, 0.971f, 1.555f, 0.951f, 1.555f, 1.284f, 1.125f, 1.284f);
            p.Poly(Frame, 1.65f, 0.919f, 2.6f, 0.919f, 2.17f, 1.324f, 1.65f, 1.324f);
            p.Poly(Glass, 1.7f, 0.934f, 2.52f, 0.934f, 2.14f, 1.304f, 1.7f, 1.304f);
            p.Poly(GlassLight, 1.71f, 0.944f, 2.495f, 0.944f, 2.135f, 1.294f, 1.71f, 1.294f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassLight, 2.33f, 1.329f, 2.93f, 0.989f, 2.88f, 0.984f, 2.3f, 1.319f);
            p.Line(Frame, 2.85f, 0.979f, 2.96f, 0.994f);

            // Retrovisor da cor do carro com o pé preto.
            p.Poly(Frame, 2.6f, 0.919f, 2.7f, 0.919f, 2.67f, 0.994f);
            p.Poly(c.Dark, 2.515f, 0.896f, 2.65f, 0.896f, 2.675f, 0.924f, 2.67f, 1.024f, 2.645f, 1.049f, 2.535f, 1.049f,
                2.515f, 1.024f);
            p.Poly(c.Base, 2.525f, 0.906f, 2.64f, 0.906f, 2.664f, 0.929f, 2.66f, 1.019f, 2.637f, 1.039f,
                2.54f, 1.039f, 2.525f, 1.019f);
            p.Line(c.Lighter, 2.54f, 1.03f, 2.635f, 1.03f);

            // Recortes da porta, a maçaneta preta e a tampa do tanque.
            p.Line(c.Darker, 1.615f, 0.924f, 1.615f, 0.334f);
            p.Line(c.Darker, 1.615f, 0.334f, 1.65f, 0.299f);
            p.Line(c.Darker, 1.65f, 0.299f, 2.85f, 0.299f);
            p.Line(c.Darker, 2.83f, 0.954f, 2.86f, 0.794f);
            p.Line(c.Darker, 2.86f, 0.794f, 2.855f, 0.299f);
            p.Rect(c.Darker, 1.65f, 0.741f, 1.84f, 0.791f);
            p.Rect(Frame, 1.66f, 0.751f, 1.83f, 0.781f);
            p.Ellipse(Chrome, 1.675f, 0.766f, 0.012f, 0.012f);
            p.Line(c.Darker, 0.53f, 0.882f, 0.69f, 0.882f);
            p.Line(c.Darker, 0.53f, 0.757f, 0.69f, 0.757f);
            p.Line(c.Darker, 0.522f, 0.872f, 0.522f, 0.767f);
            p.Line(c.Darker, 0.697f, 0.872f, 0.697f, 0.767f);

            // Lanterna e o farol.
            p.Rect(LampRed, 0.055f, 0.649f, 0.155f, 0.932f);
            p.Rect(LampSmoke, 0.06f, 0.694f, 0.15f, 0.774f);
            p.Poly(c.Dark, 3.79f, 0.634f, 3.81f, 0.599f, 3.95f, 0.599f, 3.95f, 0.674f, 3.92f, 0.719f, 3.84f, 0.724f,
                3.8f, 0.694f);
            p.Poly(LampLens, 3.8f, 0.634f, 3.818f, 0.607f, 3.942f, 0.607f, 3.942f, 0.671f, 3.915f, 0.711f, 3.845f, 0.716f,
                3.81f, 0.689f);

            // Friso lateral preto e as saias laterais.
            p.Rect(Trim, 1.07f, 0.567f, 3f, 0.599f);
            p.Line(TrimLight, 1.07f, 0.597f, 3f, 0.597f);
            p.Line(c.Darker, 1.615f, 0.567f, 1.615f, 0.599f);
            p.Line(c.Darker, 2.857f, 0.567f, 2.857f, 0.599f);
            p.Rect(c.Dark, 1f, 0.209f, 3f, 0.229f);
            p.Line(c.Lighter, 1.05f, 0.264f, 2.95f, 0.264f);

            // Para-choques da cor do carro com o lábio preto.
            p.Line(c.Darker, 0.05f, 0.641f, 0.55f, 0.641f);
            p.Poly(Trim, 0.054f, 0.341f, 0.47f, 0.341f, 0.47f, 0.294f, 0.133f, 0.294f);
            p.Line(c.Darker, 3.57f, 0.591f, 3.95f, 0.591f);
            p.Poly(Trim, 3.65f, 0.282f, 3.92f, 0.282f, 3.928f, 0.294f, 3.863f, 0.244f, 3.65f, 0.232f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.288f, 0.365f, 0.35f);
            p.Ellipse(Well, front, 0.288f, 0.365f, 0.35f);

            p.ClipToBody();

            // Bagageiro de teto: as duas pontas, o trilho de cima e a barra de baixo.
            p.Poly(Trim, 0.53f, 1.349f, 0.63f, 1.349f, 0.66f, 1.414f, 0.6f, 1.449f, 0.57f, 1.434f);
            p.Poly(Trim, 2.1f, 1.414f, 2.18f, 1.349f, 2.32f, 1.349f, 2.24f, 1.424f, 2.17f, 1.449f);
            p.Rect(Trim, 0.6f, 1.419f, 2.18f, 1.449f);
            p.Rect(Trim, 0.75f, 1.389f, 2.05f, 1.404f);
            p.Line(TrimLight, 0.62f, 1.446f, 2.16f, 1.446f);
        }
    }
}
