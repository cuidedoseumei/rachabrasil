using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Etiozinho: o Toyota Etios hatch de 2016, feito no Brasil. A forma foi traçada numa vista de lado
    /// sem perspectiva: traseira curtinha com a tampa inclinada e o aerofólio no alto, teto reto e alto,
    /// para-brisa comprido e deitado e o capô curto caindo até o bico. Detalhes: lanterna comprida
    /// descendo pela quina, limpador traseiro, porta traseira com a ponta preta atrás do vidro, coluna do
    /// meio preta, retrovisor da cor do carro sobre o pé preto, maçanetas da cor do carro com a
    /// fechadura, farol puxado para trás, a gradinha preta na ponta, o nicho embaixo do para-choque e as
    /// rodas de doze raios finos da vista de lado. Medidas: 2,46 m de entre-eixos e 1,51 m de altura da
    /// ficha; o comprimento ficou o do traçado, 3,62 m (a ficha diz 3,78 m).
    /// </summary>
    internal static class EtiozinhoArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 BlackLight = new Color32(54, 54, 60, 255);
        private static readonly Color32 LampRed = new Color32(176, 20, 26, 255);
        private static readonly Color32 LampClear = new Color32(214, 220, 226, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "etiozinho",
                inspiration = "Toyota Etios hatch 1.5 16V 2016",
                widthM = 1.70f,
                heightM = 1.51f,
                wheelbaseM = 2.46f,
                rearOverhangM = 0.502f,
                frontOverhangM = 0.657f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.EtiosTwelve
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,502
            float front = p.FrontAxleX; // 2,962
            float length = front + 0.657f;
            float px = p.Pixel;

            // Lataria: traseira curtinha com a tampa inclinada, teto reto e alto, para-brisa comprido e
            // deitado e o capô curto caindo até o bico.
            p.Poly(c.Base,
                0.26f, 0.24f, 0.133f, 0.251f, 0.069f, 0.292f, 0.044f, 0.334f, 0.025f, 0.376f, 0.016f, 0.459f,
                0.013f, 0.585f, 0.022f, 0.626f, 0.054f, 0.668f, 0.06f, 0.752f, 0.066f, 0.835f, 0.076f, 0.877f,
                0.088f, 0.919f, 0.098f, 0.96f, 0.104f, 1.002f, 0.123f, 1.044f, 0.13f, 1.096f, 0.16f, 1.138f,
                0.231f, 1.169f, 0.259f, 1.211f, 0.291f, 1.253f, 0.325f, 1.295f, 0.357f, 1.336f, 0.395f, 1.378f,
                0.42f, 1.409f, 0.48f, 1.446f, 0.54f, 1.461f, 0.6f, 1.467f, 0.66f, 1.474f, 0.72f, 1.48f,
                0.78f, 1.487f, 0.84f, 1.494f, 0.96f, 1.5f, 1.08f, 1.506f, 1.2f, 1.51f, 1.44f, 1.51f,
                1.56f, 1.503f, 1.68f, 1.497f, 1.8f, 1.484f, 1.86f, 1.474f, 1.98f, 1.467f, 2.04f, 1.427f,
                2.1f, 1.398f, 2.16f, 1.369f, 2.22f, 1.338f, 2.28f, 1.306f, 2.34f, 1.273f, 2.4f, 1.239f,
                2.46f, 1.204f, 2.52f, 1.17f, 2.58f, 1.134f, 2.64f, 1.098f, 2.7f, 1.075f, 2.76f, 1.055f,
                2.82f, 1.034f, 2.88f, 1.018f, 2.94f, 1.012f, 3f, 0.999f, 3.06f, 0.982f, 3.12f, 0.969f,
                3.18f, 0.953f, 3.24f, 0.933f, 3.3f, 0.917f, 3.36f, 0.894f, 3.42f, 0.868f, 3.48f, 0.835f,
                3.534f, 0.793f, 3.568f, 0.752f, 3.591f, 0.668f, 3.6f, 0.626f, 3.616f, 0.585f, 3.616f, 0.459f,
                3.587f, 0.418f, 3.578f, 0.334f, 3.59f, 0.292f, 3.546f, 0.251f, 3.489f, 0.209f, 3.2f, 0.224f,
                0.95f, 0.224f, 0.9f, 0.235f);
            p.SealBody();

            // Luz: faixa clara logo abaixo dos vidros e a parte de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.898f, length, 1.023f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.47f);
            p.TopLight(c.Lighter, 0.877f);

            // Vidro da tampa traseira, visto de lado como uma faixa na quina, e o limpador.
            p.Poly(GlassMid, 0.44f, 1.368f, 0.24f, 1.086f, 0.2f, 1.091f, 0.4f, 1.389f);
            p.Poly(Black, 0.125f, 1.075f, 0.15f, 1.157f, 0.21f, 1.148f, 0.2f, 1.117f, 0.16f, 1.122f,
                0.145f, 1.07f);

            // Moldura preta: a ponta preta da porta de trás, o vidro dela, a coluna do meio e o vidro da
            // porta da frente até o canto do retrovisor.
            p.Poly(Black, 0.65f, 1.078f, 0.66f, 1.221f, 0.7f, 1.326f, 0.767f, 1.378f, 0.867f, 1.415f,
                1.4f, 1.42f, 1.55f, 1.42f, 1.833f, 1.404f, 2.083f, 1.326f, 2.267f, 1.201f, 2.333f, 1.128f,
                2.55f, 0.957f, 2.5f, 0.955f, 2.3f, 0.987f, 1.56f, 1.018f, 1.4f, 1.054f);
            p.Poly(Glass, 0.817f, 1.081f, 0.83f, 1.326f, 0.867f, 1.378f, 1.39f, 1.389f, 1.39f, 1.075f);
            p.Poly(Glass, 1.57f, 1.028f, 1.55f, 1.394f, 1.833f, 1.378f, 2.083f, 1.3f, 2.267f, 1.18f,
                2.32f, 1.117f, 2.32f, 1.002f);
            p.Poly(GlassMid, 0.825f, 1.295f, 0.83f, 1.326f, 0.867f, 1.378f, 1.39f, 1.389f, 1.39f, 1.295f);
            p.Poly(GlassMid, 1.555f, 1.295f, 1.55f, 1.394f, 1.833f, 1.378f, 2.083f, 1.3f, 2.1f, 1.295f);
            p.Poly(GlassLight, 1.05f, 1.075f, 1.15f, 1.389f, 1.2f, 1.389f, 1.1f, 1.075f);
            p.Poly(GlassLight, 1.85f, 1.018f, 1.95f, 1.357f, 2f, 1.342f, 1.91f, 1.015f);
            p.Poly(GlassMid, 1.98f, 1.467f, 2.1f, 1.398f, 2.22f, 1.338f, 2.34f, 1.273f, 2.46f, 1.204f,
                2.58f, 1.134f, 2.66f, 1.091f, 2.6f, 1.086f, 2.4f, 1.211f, 2.15f, 1.357f, 2f, 1.441f); // para-brisa

            // Grade preta no pé do para-brisa com a palheta.
            p.Poly(Black, 2.65f, 1.086f, 2.7f, 1.107f, 2.88f, 1.034f, 2.86f, 1.018f, 2.68f, 1.07f);

            // Retrovisor da cor do carro sobre o pé preto.
            p.Poly(Black, 2.36f, 0.96f, 2.55f, 0.957f, 2.42f, 1.002f);
            p.Poly(c.Base, 2.283f, 1.023f, 2.29f, 1.107f, 2.32f, 1.122f, 2.42f, 1.122f, 2.467f, 1.075f,
                2.46f, 0.992f, 2.4f, 0.971f);
            p.Rect(c.Dark, 2.283f, 1.023f, 2.3f, 1.107f);
            p.Rect(c.Lighter, 2.32f, 1.122f - px, 2.42f, 1.122f);

            // Recortes das portas: a de trás contornando a caixa de roda, a emenda do meio e a da frente.
            p.Line(c.Darker, 0.717f, 1.453f, 0.567f, 1.287f);
            p.Line(c.Darker, 0.567f, 1.287f, 0.517f, 1.044f);
            p.Line(c.Darker, 0.517f, 1.044f, 0.533f, 0.905f);
            p.Line(c.Darker, 0.533f, 0.905f, 0.633f, 0.731f);
            p.Line(c.Darker, 0.633f, 0.731f, 0.767f, 0.574f);
            p.Line(c.Darker, 0.767f, 0.574f, 0.858f, 0.452f);
            p.Line(c.Darker, 0.858f, 0.452f, 0.933f, 0.313f);
            p.Rect(c.Darker, 0.933f, 0.305f, 2.5f, 0.305f + px);
            p.Line(c.Darker, 1.5f, 1.01f, 1.525f, 0.817f);
            p.Line(c.Darker, 1.525f, 0.817f, 1.525f, 0.305f);
            p.Line(c.Darker, 2.525f, 1.01f, 2.567f, 0.817f);
            p.Line(c.Darker, 2.567f, 0.817f, 2.55f, 0.556f);
            p.Line(c.Darker, 2.55f, 0.556f, 2.5f, 0.305f);
            p.Rect(c.Dark, 0.95f, 0.251f, 2.6f, 0.251f + px);

            // Maçanetas da cor do carro com o rebaixo, e a fechadura na porta da frente.
            p.Ellipse(c.Darker, 0.675f, 0.898f, 0.07f, 0.03f);
            p.Rect(c.Dark, 0.583f, 0.903f, 0.767f, 0.945f);
            p.Rect(c.Lighter, 0.583f, 0.945f - px, 0.767f, 0.945f);
            p.Ellipse(c.Darker, 1.66f, 0.835f, 0.07f, 0.03f);
            p.Rect(c.Dark, 1.567f, 0.84f, 1.758f, 0.882f);
            p.Rect(c.Lighter, 1.567f, 0.882f - px, 1.758f, 0.882f);
            p.Ellipse(c.Darker, 1.617f, 0.765f, 0.012f, 0.012f);

            // Emenda do para-choque traseiro saindo da lanterna e a do para-lama dianteiro.
            p.Line(c.Darker, 0.167f, 0.696f, 0.317f, 0.635f);
            p.Line(c.Darker, 3.35f, 0.661f, 3.1f, 0.653f);

            // Frente: gradinha preta na ponta e o nicho embaixo do para-choque.
            p.Rect(Black, 3.55f, 0.679f, length, 0.749f);
            p.Rect(BlackLight, 3.5f, 0.313f, length, 0.435f);
            p.Ellipse(Black, 3.55f, 0.376f, 0.025f, 0.03f);

            // Caixas de roda justas no pneu.
            p.Ellipse(Well, rear + 0.02f, 0.3015f, 0.35f, 0.35f);
            p.Ellipse(Well, front, 0.3015f, 0.36f, 0.37f);

            // Lanterna comprida descendo pela quina, com a parte clara em cima.
            p.Poly(LampRed, 0.117f, 1.039f, 0.267f, 1.065f, 0.255f, 1.002f, 0.15f, 0.71f, 0.11f, 0.71f,
                0.075f, 0.762f, 0.085f, 0.94f);
            p.Poly(LampClear, 0.11f, 1.002f, 0.2f, 1.007f, 0.165f, 0.835f, 0.1f, 0.835f);
            p.Line(Black, 0.267f, 1.065f, 0.255f, 1.002f);
            p.Line(Black, 0.255f, 1.002f, 0.15f, 0.71f);
            p.Line(Black, 0.15f, 0.71f, 0.11f, 0.71f);

            // Farol puxado para trás com o friso preto em cima.
            p.Poly(LampClear, 3.317f, 0.835f, 3.55f, 0.783f, 3.558f, 0.696f, 3.383f, 0.679f, 3.308f, 0.783f);
            p.Ellipse(GlassMid, 3.43f, 0.752f, 0.04f, 0.03f);
            p.Line(Black, 3.317f, 0.835f, 3.55f, 0.783f);

            p.ClipToBody();

            // Aerofólio no alto da tampa traseira.
            p.Poly(c.Base, 0.35f, 1.451f, 0.56f, 1.467f, 0.52f, 1.42f, 0.45f, 1.357f, 0.4f, 1.389f);
            p.Line(c.Lighter, 0.35f, 1.451f, 0.56f, 1.467f);
            p.Line(c.Darker, 0.4f, 1.389f, 0.45f, 1.357f);
        }
    }
}
