using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Temprão Turbo: o sedã de 2 portas de 1994. A forma foi traçada numa vista de lado sem
    /// perspectiva: porta-malas alto e curto com o aerofólio da cor do carro, vidro traseiro deitado,
    /// vigia lateral comprida atrás da porta, teto reto, para-brisa deitado e o capô descendo até o bico
    /// baixo. Como na foto do Tempra Turbo nacional: para-choques com a faixa preta em cima e a parte de
    /// baixo da cor do carro, friso preto na lateral, retrovisor da cor do carro e rodas de cinco raios curvos.
    /// Medidas da ficha: 2,543 m de entre-eixos e 1,445 m de altura; o comprimento ficou o do traçado,
    /// 4,26 m.
    /// </summary>
    internal static class TempraoTurboArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 BlackLight = new Color32(56, 56, 62, 255);
        private static readonly Color32 LampRed = new Color32(150, 20, 24, 255);
        private static readonly Color32 LampRedDark = new Color32(96, 12, 16, 255);
        private static readonly Color32 LampAmber = new Color32(234, 122, 30, 255);
        private static readonly Color32 LampClear = new Color32(216, 224, 230, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "temprao_turbo",
                inspiration = "Fiat Tempra Turbo 1994 (sedã 2 portas)",
                widthM = 1.69f,
                heightM = 1.445f,
                wheelbaseM = 2.543f,
                rearOverhangM = 0.889f,
                frontOverhangM = 0.827f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.TempraFiveCurve
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,889
            float front = p.FrontAxleX; // 3,432
            float length = front + 0.827f;
            float px = p.Pixel;

            // Lataria: porta-malas alto e curto, vidro traseiro deitado subindo até o teto reto,
            // para-brisa deitado e o capô descendo até o bico baixo.
            p.Poly(c.Base,
                0.25f, 0.263f, 0.084f, 0.304f, 0.08f, 0.344f, 0.098f, 0.385f, 0.066f, 0.425f, 0.031f, 0.466f,
                0.01f, 0.506f, 0f, 0.547f, 0.007f, 0.588f, 0.049f, 0.628f, 0.063f, 0.669f, 0.06f, 0.75f,
                0.059f, 0.871f, 0.063f, 0.912f, 0.07f, 0.952f, 0.077f, 0.993f, 0.087f, 1.033f, 0.12f, 1.074f,
                0.3f, 1.094f, 0.45f, 1.106f, 0.54f, 1.129f, 0.6f, 1.161f, 0.66f, 1.196f, 0.72f, 1.225f,
                0.78f, 1.256f, 0.84f, 1.284f, 0.9f, 1.313f, 0.96f, 1.341f, 1.02f, 1.366f, 1.08f, 1.391f,
                1.14f, 1.408f, 1.2f, 1.422f, 1.26f, 1.429f, 1.32f, 1.433f, 1.44f, 1.44f, 1.62f, 1.444f,
                1.8f, 1.444f, 1.92f, 1.44f, 2.04f, 1.436f, 2.16f, 1.429f, 2.28f, 1.422f, 2.34f, 1.412f,
                2.4f, 1.401f, 2.46f, 1.387f, 2.52f, 1.362f, 2.58f, 1.324f, 2.64f, 1.289f, 2.7f, 1.253f,
                2.76f, 1.214f, 2.82f, 1.175f, 2.88f, 1.137f, 2.94f, 1.097f, 3f, 1.059f, 3.06f, 1.023f,
                3.12f, 1.003f, 3.18f, 0.992f, 3.24f, 0.978f, 3.3f, 0.966f, 3.36f, 0.956f, 3.48f, 0.938f,
                3.6f, 0.917f, 3.72f, 0.888f, 3.84f, 0.864f, 3.96f, 0.833f, 4.02f, 0.811f, 4.08f, 0.79f,
                4.137f, 0.75f, 4.158f, 0.709f, 4.175f, 0.669f, 4.186f, 0.628f, 4.2f, 0.588f, 4.255f, 0.547f,
                4.259f, 0.506f, 4.245f, 0.466f, 4.234f, 0.425f, 4.196f, 0.385f, 4.189f, 0.344f, 4.133f, 0.304f,
                4.154f, 0.263f, 4.116f, 0.223f, 3.8f, 0.203f, 1f, 0.203f, 0.48f, 0.223f);
            p.SealBody();

            // Luz: a lateral pega o céu logo abaixo dos vidros e escurece para baixo.
            p.Rect(c.Light, 0f, 0.81f, length, 0.962f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.466f);
            p.TopLight(c.Lighter, 0.75f);

            // Vidro traseiro deitado, visto de lado como uma faixa escura junto ao teto.
            p.Poly(Glass, 0.52f, 1.114f, 1.1f, 1.388f, 1.13f, 1.368f, 0.6f, 1.114f);

            // Moldura preta dos vidros: vigia lateral comprida, coluna do meio preta e o vidro da porta
            // até a coluna do para-brisa.
            p.Poly(Black, 0.76f, 0.962f, 0.765f, 1.013f, 0.8f, 1.074f, 1.1f, 1.337f, 1.22f, 1.373f,
                2.4f, 1.376f, 2.483f, 1.359f, 2.87f, 0.927f, 2.85f, 0.917f, 1.7f, 0.917f, 1.7f, 0.962f);
            p.Poly(Glass, 0.8f, 1.003f, 0.8f, 1.023f, 1.13f, 1.327f, 1.22f, 1.355f, 1.667f, 1.355f,
                1.667f, 1.003f);
            p.Poly(Glass, 1.8f, 0.962f, 1.8f, 1.35f, 2.383f, 1.334f, 2.664f, 0.962f);
            p.Poly(GlassMid, 1.04f, 1.276f, 1.13f, 1.327f, 1.22f, 1.355f, 1.667f, 1.355f, 1.667f, 1.276f);
            p.Poly(GlassMid, 1.8f, 1.276f, 1.8f, 1.35f, 2.383f, 1.334f, 2.435f, 1.276f);
            p.Poly(GlassLight, 1.18f, 1.003f, 1.29f, 1.352f, 1.34f, 1.352f, 1.23f, 1.003f);
            p.Poly(GlassLight, 2.08f, 0.962f, 2.2f, 1.342f, 2.25f, 1.339f, 2.13f, 0.962f);
            p.Poly(GlassMid, 2.49f, 1.368f, 2.52f, 1.362f, 2.64f, 1.289f, 2.82f, 1.175f, 3f, 1.059f,
                3.06f, 1.023f, 2.96f, 0.962f, 2.88f, 0.937f); // para-brisa

            // Grade preta do pé do para-brisa.
            p.Poly(Black, 2.95f, 0.952f, 3.06f, 1.023f, 3.2f, 0.988f, 3.2f, 0.97f);

            // Retrovisor da cor do carro.
            p.Poly(Black, 2.63f, 0.932f, 2.67f, 0.932f, 2.67f, 1.013f, 2.63f, 1.013f);
            p.Poly(c.Base, 2.667f, 0.912f, 2.667f, 1.033f, 2.8f, 1.038f, 2.825f, 0.993f, 2.81f, 0.912f);
            p.Rect(c.Lighter, 2.68f, 1.033f - px, 2.79f, 1.033f);
            p.Rect(c.Dark, 2.667f, 0.912f, 2.81f, 0.912f + px);

            // Recortes da porta grande, maçaneta preta e a tampa do tanque na lateral traseira.
            p.Rect(c.Darker, 1.71f, 0.304f, 1.71f + px, 0.917f);
            p.Rect(c.Darker, 2.99f, 0.304f, 2.99f + px, 0.942f);
            p.Rect(c.Darker, 1.71f, 0.304f, 2.99f, 0.304f + px);
            p.Rect(Black, 1.742f, 0.819f, 1.95f, 0.861f);
            p.Rect(BlackLight, 1.742f, 0.861f - px, 1.95f, 0.861f);
            p.Poly(c.Dark, 0.525f, 0.653f, 0.545f, 0.777f, 0.717f, 0.777f, 0.7f, 0.65f);
            p.Poly(c.Base, 0.535f, 0.66f, 0.552f, 0.768f, 0.707f, 0.768f, 0.692f, 0.658f);

            // Friso preto na lateral, pisca lateral âmbar e a linha da saia.
            p.Rect(Black, 0.7f, 0.524f, 3.7f, 0.591f);
            p.Rect(BlackLight, 0.7f, 0.591f - px, 3.7f, 0.591f);
            p.Rect(LampAmber, 3.047f, 0.641f, 3.108f, 0.667f);
            p.Rect(c.Dark, 1.2f, 0.304f, 3.1f, 0.304f + px);

            // Caixas de roda, a da frente mais alta.
            p.Ellipse(Well, rear, 0.295f, 0.335f, 0.335f);
            p.Ellipse(Well, front, 0.295f, 0.335f, 0.37f);

            // Lanterna traseira alta e o farol no bico.
            p.Rect(LampRed, 0.063f, 0.743f, 0.137f, 0.962f);
            p.Rect(LampRedDark, 0.063f, 0.851f, 0.137f, 0.851f + px);
            p.Rect(LampRedDark, 0.125f, 0.743f, 0.137f, 0.962f);
            p.Poly(LampClear, 4.017f, 0.582f, 4.017f, 0.709f, 4.05f, 0.734f, 4.15f, 0.739f, 4.183f, 0.709f,
                4.183f, 0.582f);
            p.Rect(GlassMid, 4.03f, 0.598f, 4.17f, 0.608f);

            p.ClipToBody();

            // Aerofólio da cor do carro na tampa do porta-malas.
            p.Poly(c.Base, 0.083f, 1.114f, 0.09f, 1.137f, 0.25f, 1.143f, 0.33f, 1.129f, 0.43f, 1.109f,
                0.3f, 1.099f, 0.2f, 1.084f, 0.11f, 1.072f);
            p.Rect(c.Lighter, 0.09f, 1.137f - px, 0.25f, 1.137f);
            p.Line(c.Darker, 0.11f, 1.072f, 0.3f, 1.099f);

            // Faixa preta em cima dos para-choques, envolvendo até as caixas de roda, e a parte de
            // baixo da cor do carro com o lábio.
            p.Poly(Black, 0.008f, 0.515f, 0.008f, 0.623f, 0.03f, 0.633f, 0.7f, 0.633f, 0.63f, 0.515f);
            p.Rect(BlackLight, 0.03f, 0.633f - px, 0.7f, 0.633f);
            p.Rect(c.Dark, 0.04f, 0.337f, 0.58f, 0.337f + px);
            p.Poly(Black, 3.66f, 0.582f, 4.24f, 0.582f, 4.255f, 0.557f, 4.25f, 0.448f, 3.74f, 0.448f);
            p.Rect(BlackLight, 3.66f, 0.582f - px, 4.24f, 0.582f);
            p.Rect(c.Dark, 3.76f, 0.263f, 4.15f, 0.263f + px);
        }
    }
}
