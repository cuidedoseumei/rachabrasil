using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Astrinha GSi: o Chevrolet Astra GSi de 2003, o hatch de 3 portas da segunda geração (Astra G) feito no
    /// Brasil. A forma foi traçada numa vista de lado sem perspectiva: a traseira curta com a tampa inclinada e o
    /// aerofólio, o teto em arco comprido, o vidro lateral de trás com a ponta deitada, a porta grande, o
    /// para-brisa bem deitado e o capô curto caindo até a frente arredondada.
    /// Detalhes: os para-choques da cor do carro com o lábio, as saias laterais, o friso preto nas portas, as
    /// molduras pretas dos vidros, a coluna do meio preta, o retrovisor da cor do carro, a maçaneta, a tampa do
    /// tanque redonda, as caixas de roda com a borda saltada, a lanterna alta, o pisca no para-lama, o farol e o
    /// farol de neblina, e as rodas de cinco raios.
    /// Medidas: 2,61 m de entre-eixos e 1,43 m de altura; o comprimento ficou o do traçado, 4,05 m.
    /// </summary>
    internal static class AstrinhaGsiArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 Well = new Color32(12, 12, 16, 255);
        private static readonly Color32 Frame = new Color32(20, 20, 24, 255);
        private static readonly Color32 Trim = new Color32(40, 40, 44, 255);
        private static readonly Color32 TrimLight = new Color32(76, 76, 82, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampSmoke = new Color32(150, 150, 156, 255);
        private static readonly Color32 LampRed = new Color32(140, 22, 30, 255);
        private static readonly Color32 LampRedDark = new Color32(92, 18, 24, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "astrinha_gsi",
                inspiration = "Chevrolet Astra GSi 2003 (hatch de 3 portas, Astra G nacional)",
                widthM = 1.71f,
                heightM = 1.45f,
                wheelbaseM = 2.614f,
                rearOverhangM = 0.655f,
                frontOverhangM = 0.781f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.AstraGsiFive
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,655
            float front = p.FrontAxleX; // 3,269

            // Lataria: tampa traseira inclinada, teto em arco, para-brisa deitado e o capô curto até a frente
            // arredondada; os para-choques entram no contorno.
            p.Poly(c.Base, 0.073f, 1f, 0.055f, 0.95f, 0.052f, 0.851f, 0.059f, 0.75f, 0.066f, 0.7f,
                0.055f, 0.651f, 0.01f, 0.601f, 0.01f, 0.5f, 0.017f, 0.451f, 0.014f, 0.401f, 0.007f, 0.35f, 0.048f, 0.3f, 0.1f, 0.261f, 0.28f, 0.24f,
                0.33f, 0.221f, 1f, 0.205f, 2.93f, 0.205f, 3.62f, 0.221f, 3.7f, 0.226f, 3.9f, 0.231f, 4f, 0.245f, 4.049f, 0.3f, 4.021f, 0.35f,
                4.018f, 0.401f, 4.025f, 0.451f, 4.014f, 0.5f, 4.004f, 0.55f, 3.99f, 0.601f, 3.952f, 0.651f, 3.931f, 0.7f, 3.9f, 0.75f, 3.86f, 0.78f,
                3.88f, 0.78f, 3.83f, 0.808f, 3.78f, 0.829f, 3.73f, 0.847f, 3.68f, 0.861f, 3.63f, 0.875f, 3.58f, 0.885f, 3.53f, 0.895f, 3.48f, 0.905f,
                3.43f, 0.915f, 3.38f, 0.923f, 3.33f, 0.929f, 3.28f, 0.937f, 3.23f, 0.944f, 3.18f, 0.95f, 3.13f, 0.964f, 3.08f, 0.978f, 3.03f, 0.988f,
                2.98f, 1f, 2.93f, 1.009f, 2.88f, 1.037f, 2.83f, 1.069f, 2.78f, 1.097f, 2.73f, 1.123f, 2.68f, 1.154f, 2.63f, 1.179f, 2.58f, 1.21f,
                2.53f, 1.234f, 2.48f, 1.262f, 2.43f, 1.29f, 2.38f, 1.315f, 2.33f, 1.339f, 2.28f, 1.363f, 2.23f, 1.376f, 2.18f, 1.391f, 2.13f, 1.402f,
                2.08f, 1.408f, 2.03f, 1.415f, 1.98f, 1.419f, 1.93f, 1.426f, 1.83f, 1.428f, 1.68f, 1.432f, 1.58f, 1.434f, 1.48f, 1.432f, 1.38f, 1.431f,
                1.28f, 1.427f, 1.18f, 1.42f, 1.08f, 1.414f, 0.98f, 1.403f, 0.88f, 1.383f, 0.83f, 1.374f, 0.78f, 1.357f, 0.73f, 1.339f, 0.68f, 1.318f,
                0.63f, 1.297f, 0.58f, 1.272f, 0.53f, 1.252f, 0.48f, 1.228f, 0.43f, 1.2f, 0.38f, 1.172f, 0.33f, 1.144f, 0.28f, 1.128f, 0.2f, 1.095f,
                0.12f, 1.069f, 0.08f, 1.05f);
            p.SealBody();

            // Luz: acima da cintura mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.99f, 2.85f, 0.95f, 3.8f, 0.81f, 4.1f, 0.81f, 4.1f, 1.48f, 0f, 1.48f);
            p.TopLight(c.Lighter, 1f);
            p.Line(c.Lighter, 2.95f, 0.931f, 3.8f, 0.821f);
            p.Line(c.Light, 1.05f, 0.331f, 2.92f, 0.331f);

            // Vidro traseiro: a faixa estreita ao longo da tampa.
            p.Poly(Glass, 0.88f, 1.378f, 0.83f, 1.367f, 0.78f, 1.351f, 0.73f, 1.333f, 0.68f, 1.311f,
                0.63f, 1.291f, 0.58f, 1.266f, 0.53f, 1.246f, 0.48f, 1.222f, 0.43f, 1.194f, 0.38f, 1.166f, 0.33f, 1.138f, 0.33f, 1.099f, 0.38f, 1.127f,
                0.43f, 1.155f, 0.48f, 1.182f, 0.53f, 1.208f, 0.58f, 1.228f, 0.63f, 1.252f, 0.68f, 1.272f, 0.73f, 1.293f, 0.78f, 1.311f, 0.83f, 1.329f,
                0.88f, 1.339f);

            // Bordas saltadas das caixas de roda.
            p.Ellipse(c.Dark, rear, 0.316f, 0.415f, 0.395f);
            p.Ellipse(c.Dark, front, 0.316f, 0.415f, 0.395f);
            p.Ellipse(c.Lighter, rear, 0.316f, 0.405f, 0.387f);
            p.Ellipse(c.Lighter, front, 0.316f, 0.405f, 0.387f);
            p.Ellipse(c.Base, rear, 0.316f, 0.397f, 0.379f);
            p.Ellipse(c.Base, front, 0.316f, 0.397f, 0.379f);

            // Vidro lateral de trás com a ponta deitada, a coluna do meio preta e o vidro da porta.
            p.Poly(Frame, 0.54f, 0.996f, 1.52f, 0.976f, 1.52f, 1.375f, 0.98f, 1.355f, 0.8f, 1.285f, 0.66f, 1.17f);
            p.Poly(Glass, 0.6f, 1.012f, 1.37f, 0.996f, 1.37f, 1.315f, 0.97f, 1.315f, 0.81f, 1.255f, 0.69f, 1.16f);
            p.Poly(GlassLight, 0.66f, 1.018f, 1.355f, 1f, 1.355f, 1.305f, 0.975f, 1.305f, 0.82f, 1.248f, 0.71f, 1.158f);
            p.Poly(Frame, 1.52f, 0.966f, 2.66f, 0.956f, 2.18f, 1.331f, 1.95f, 1.371f, 1.52f, 1.386f);
            p.Poly(Glass, 1.54f, 0.99f, 2.58f, 0.976f, 2.16f, 1.3f, 1.95f, 1.335f, 1.54f, 1.346f);
            p.Poly(GlassLight, 1.55f, 0.998f, 2.555f, 0.984f, 2.15f, 1.29f, 1.95f, 1.326f, 1.55f, 1.335f);

            // Para-brisa deitado e o limpador.
            p.Poly(GlassLight, 2.25f, 1.371f, 2.95f, 1.002f, 2.88f, 0.998f, 2.22f, 1.355f);
            p.Line(Frame, 2.92f, 1.005f, 3.06f, 0.99f);

            // Retrovisor da cor do carro com o pé preto.
            p.Poly(Frame, 2.4f, 0.94f, 2.62f, 0.94f, 2.56f, 1.03f, 2.4f, 1.06f);
            p.Poly(c.Dark, 2.43f, 0.95f, 2.56f, 0.95f, 2.58f, 0.98f, 2.56f, 1.065f, 2.46f, 1.071f, 2.43f, 1.04f);
            p.Poly(c.Base, 2.44f, 0.96f, 2.55f, 0.96f, 2.567f, 0.986f, 2.55f, 1.055f, 2.465f, 1.06f, 2.44f, 1.035f);
            p.Line(c.Lighter, 2.46f, 1.05f, 2.545f, 1.05f);

            // Recortes da porta, a maçaneta e a tampa do tanque.
            p.Line(c.Darker, 1.51f, 0.96f, 1.505f, 0.601f);
            p.Line(c.Darker, 1.505f, 0.601f, 1.53f, 0.36f);
            p.Line(c.Darker, 1.53f, 0.36f, 1.56f, 0.31f);
            p.Line(c.Darker, 1.56f, 0.31f, 2.85f, 0.31f);
            p.Line(c.Darker, 2.79f, 0.95f, 2.84f, 0.821f);
            p.Line(c.Darker, 2.84f, 0.821f, 2.86f, 0.31f);
            p.Rect(c.Dark, 1.57f, 0.766f, 1.76f, 0.825f);
            p.Rect(c.Lighter, 1.58f, 0.776f, 1.75f, 0.815f);
            p.Rect(Frame, 1.6f, 0.786f, 1.73f, 0.8f);
            p.Ellipse(c.Darker, 0.345f, 0.841f, 0.075f, 0.072f);
            p.Ellipse(c.Base, 0.345f, 0.841f, 0.066f, 0.063f);
            p.Line(c.Lighter, 0.3f, 0.891f, 0.38f, 0.895f);

            // Lanterna alta e o pisca no para-lama.
            p.Poly(LampRedDark, 0.05f, 0.7f, 0.175f, 0.7f, 0.175f, 0.861f, 0.13f, 0.931f, 0.08f, 0.99f, 0.06f, 0.986f,
                0.05f, 0.861f);
            p.Poly(LampRed, 0.06f, 0.71f, 0.165f, 0.71f, 0.165f, 0.851f, 0.125f, 0.921f, 0.08f, 0.976f, 0.065f, 0.97f);
            p.Rect(LampSmoke, 0.07f, 0.8f, 0.11f, 0.901f);
            p.Line(c.Darker, 0.05f, 0.7f, 0.36f, 0.7f);
            p.Ellipse(c.Dark, 3.045f, 0.736f, 0.05f, 0.022f);
            p.Ellipse(Chrome, 3.045f, 0.736f, 0.04f, 0.014f);

            // Farol e o farol de neblina.
            p.Poly(c.Darker, 3.72f, 0.671f, 3.75f, 0.625f, 3.97f, 0.621f, 3.99f, 0.661f, 3.93f, 0.726f, 3.85f, 0.74f,
                3.75f, 0.73f);
            p.Poly(LampLens, 3.735f, 0.671f, 3.76f, 0.635f, 3.96f, 0.631f, 3.975f, 0.661f, 3.92f, 0.716f, 3.85f, 0.73f,
                3.76f, 0.72f);
            p.Ellipse(Chrome, 3.8f, 0.681f, 0.035f, 0.035f);
            p.Line(c.Darker, 3.66f, 0.605f, 4.03f, 0.601f);
            p.Poly(Trim, 3.92f, 0.3f, 4f, 0.3f, 4.01f, 0.401f, 3.92f, 0.401f);
            p.Rect(TrimLight, 3.935f, 0.331f, 3.995f, 0.37f);

            // Friso preto nas portas, as saias laterais e os lábios dos para-choques.
            p.Poly(Trim, 1.06f, 0.522f, 2.8f, 0.522f, 2.82f, 0.538f, 2.8f, 0.556f, 1.06f, 0.556f, 1.045f, 0.538f);
            p.Line(TrimLight, 1.07f, 0.554f, 2.8f, 0.554f);
            p.Line(c.Darker, 1f, 0.3f, 2.92f, 0.3f);
            p.Rect(c.Dark, 1f, 0.215f, 2.93f, 0.235f);
            p.Line(c.Darker, 0.02f, 0.42f, 0.3f, 0.42f);
            p.Line(c.Darker, 3.65f, 0.271f, 4.03f, 0.281f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.316f, 0.375f, 0.36f);
            p.Ellipse(Well, front, 0.316f, 0.375f, 0.36f);

            p.ClipToBody();

            // Aerofólio no alto da tampa traseira.
            p.Poly(c.Darker, 0f, 1.13f, 0.03f, 1.163f, 0.12f, 1.16f, 0.26f, 1.125f, 0.26f, 1.101f, 0.2f, 1.071f,
                0.08f, 1.06f, 0.02f, 1.081f);
            p.Poly(c.Light, 0.012f, 1.13f, 0.035f, 1.153f, 0.12f, 1.15f, 0.25f, 1.119f, 0.25f, 1.103f, 0.2f, 1.081f,
                0.08f, 1.071f, 0.03f, 1.089f);
            p.Line(c.Lighter, 0.035f, 1.15f, 0.12f, 1.148f);
            p.Line(c.Dark, 0.08f, 1.075f, 0.2f, 1.085f);
        }
    }
}
