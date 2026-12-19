using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Civiczão Si: o Civic sedã de oitava geração de 2007. A forma foi traçada numa vista de lado sem
    /// perspectiva: traseira curta com o para-choque saltado, porta-malas curto com o aerofólio do Si,
    /// vidro traseiro comprido e deitado, teto em arco, para-brisa enorme e deitado que começa no pé do
    /// capô e o capô curto caindo até o bico. Detalhes: lanterna em triângulo entrando no para-lama,
    /// quebra-vento fixo na porta traseira, coluna do meio preta, vigia na frente da porta dianteira,
    /// retrovisor e maçanetas da cor do carro, friso baixo nas portas, saia, farol puxado para trás,
    /// nicho do farol de neblina, lábio preto embaixo do para-choque, ponteira cromada e as rodas de
    /// cinco pares de raios largos da vista de lado. Medidas: 2,70 m de entre-eixos e 1,43 m de altura da
    /// ficha; o comprimento ficou o do traçado, 4,42 m (a ficha diz 4,50 m).
    /// </summary>
    internal static class CiviczaoSiArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeDark = new Color32(130, 134, 142, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 BlackLight = new Color32(54, 54, 60, 255);
        private static readonly Color32 LampRed = new Color32(176, 20, 26, 255);
        private static readonly Color32 LampClear = new Color32(214, 220, 226, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "civiczao_si",
                inspiration = "Honda Civic Si 2.0 i-VTEC 2007 (oitava geração, sedã)",
                widthM = 1.75f,
                heightM = 1.43f,
                wheelbaseM = 2.70f,
                rearOverhangM = 0.905f,
                frontOverhangM = 0.818f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.CivicSiTwin
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,905
            float front = p.FrontAxleX; // 3,605
            float length = front + 0.818f;
            float px = p.Pixel;

            // Lataria: para-choque traseiro saltado, porta-malas curto, vidro traseiro comprido e deitado,
            // teto em arco, para-brisa deitado e o capô curto caindo até o bico.
            p.Poly(c.Base,
                0.55f, 0.23f, 0.2f, 0.24f, 0.08f, 0.254f, 0.06f, 0.288f, 0.065f, 0.346f, 0.03f, 0.384f,
                0.015f, 0.422f, 0.007f, 0.499f, 0f, 0.538f, 0f, 0.576f, 0.011f, 0.614f, 0.059f, 0.653f,
                0.063f, 0.73f, 0.074f, 0.806f, 0.082f, 0.845f, 0.075f, 0.902f, 0.074f, 0.96f, 0.075f, 1.008f,
                0.09f, 1.046f, 0.12f, 1.066f, 0.3f, 1.075f, 0.48f, 1.081f, 0.54f, 1.102f, 0.6f, 1.131f,
                0.66f, 1.16f, 0.72f, 1.188f, 0.78f, 1.213f, 0.84f, 1.238f, 0.9f, 1.263f, 0.96f, 1.288f,
                1.02f, 1.309f, 1.08f, 1.334f, 1.14f, 1.353f, 1.2f, 1.37f, 1.26f, 1.38f, 1.32f, 1.395f,
                1.44f, 1.409f, 1.56f, 1.42f, 1.68f, 1.428f, 1.8f, 1.43f, 1.92f, 1.43f, 2.04f, 1.428f,
                2.16f, 1.42f, 2.28f, 1.409f, 2.4f, 1.395f, 2.46f, 1.384f, 2.52f, 1.37f, 2.58f, 1.359f,
                2.64f, 1.341f, 2.7f, 1.316f, 2.76f, 1.291f, 2.82f, 1.266f, 2.88f, 1.241f, 2.94f, 1.216f,
                3f, 1.188f, 3.06f, 1.164f, 3.12f, 1.131f, 3.18f, 1.106f, 3.24f, 1.077f, 3.3f, 1.045f,
                3.36f, 1.02f, 3.42f, 0.994f, 3.5f, 0.965f, 3.6f, 0.952f, 3.66f, 0.938f, 3.72f, 0.924f,
                3.78f, 0.913f, 3.84f, 0.9f, 3.9f, 0.885f, 3.96f, 0.871f, 4.02f, 0.85f, 4.08f, 0.831f,
                4.14f, 0.803f, 4.2f, 0.771f, 4.26f, 0.721f, 4.32f, 0.649f, 4.34f, 0.595f, 4.38f, 0.538f,
                4.41f, 0.499f, 4.423f, 0.461f, 4.423f, 0.422f, 4.419f, 0.384f, 4.382f, 0.346f, 4.374f, 0.307f,
                4.382f, 0.269f, 4.33f, 0.23f, 4.255f, 0.192f, 4.1f, 0.163f, 3.98f, 0.168f, 3.25f, 0.192f,
                1.25f, 0.192f, 0.6f, 0.23f);
            p.SealBody();

            // Luz: faixa clara logo abaixo dos vidros e a parte de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.787f, length, 0.912f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.432f);
            p.TopLight(c.Lighter, 0.749f);

            // Vidro traseiro comprido e deitado, visto de lado como uma faixa junto ao teto.
            p.Poly(GlassMid, 0.5f, 1.085f, 0.6f, 1.131f, 0.84f, 1.238f, 1.02f, 1.309f, 1.14f, 1.353f,
                1.1f, 1.315f, 0.86f, 1.214f, 0.6f, 1.104f);

            // Moldura preta dos vidros: quebra-vento fixo e vidro da porta de trás, coluna do meio preta,
            // vidro da porta da frente e a vigia na frente dela, até o pé do para-brisa.
            p.Poly(Black, 1.015f, 0.989f, 1.02f, 1.085f, 1.07f, 1.19f, 1.16f, 1.277f, 1.3f, 1.33f,
                1.45f, 1.354f, 2f, 1.354f, 2.4f, 1.344f, 2.6f, 1.277f, 2.92f, 1.128f, 3.28f, 0.92f,
                3.24f, 0.91f, 2.1f, 0.955f, 1.98f, 0.984f);
            p.Poly(Glass, 1.035f, 1.003f, 1.04f, 1.085f, 1.09f, 1.171f, 1.17f, 1.248f, 1.175f, 1.003f);
            p.Poly(Glass, 1.205f, 1.003f, 1.2f, 1.258f, 1.3f, 1.306f, 1.45f, 1.33f, 1.915f, 1.334f,
                1.975f, 1.003f);
            p.Poly(Glass, 2.09f, 0.965f, 2.005f, 1.33f, 2.4f, 1.325f, 2.6f, 1.258f, 2.8f, 1.162f,
                2.92f, 1.094f, 2.93f, 0.946f);
            p.Poly(Glass, 2.96f, 0.941f, 2.955f, 1.075f, 3.24f, 0.926f);
            p.Poly(GlassMid, 1.205f, 1.238f, 1.2f, 1.258f, 1.3f, 1.306f, 1.45f, 1.33f, 1.915f, 1.334f,
                1.92f, 1.238f);
            p.Poly(GlassMid, 2.03f, 1.238f, 2.005f, 1.33f, 2.4f, 1.325f, 2.6f, 1.258f, 2.64f, 1.238f);
            p.Poly(GlassLight, 1.5f, 1.003f, 1.62f, 1.33f, 1.68f, 1.33f, 1.56f, 1.003f);
            p.Poly(GlassLight, 2.4f, 0.95f, 2.52f, 1.277f, 2.57f, 1.267f, 2.46f, 0.948f);
            p.Poly(GlassMid, 2.46f, 1.384f, 2.58f, 1.359f, 2.7f, 1.316f, 2.82f, 1.266f, 2.94f, 1.216f,
                3.06f, 1.164f, 3.18f, 1.106f, 3.3f, 1.045f, 3.4f, 0.998f, 3.34f, 0.989f, 3f, 1.142f,
                2.62f, 1.315f); // para-brisa

            // Grade preta no pé do para-brisa com a palheta.
            p.Poly(Black, 3.36f, 0.989f, 3.44f, 1.013f, 3.58f, 0.965f, 3.62f, 0.95f, 3.44f, 0.965f);

            // Retrovisor da cor do carro, com o pé descendo até a porta.
            p.Poly(c.Base, 2.92f, 0.922f, 2.93f, 0.835f, 3.02f, 0.84f, 3.03f, 0.922f);
            p.Poly(c.Base, 2.84f, 0.931f, 2.845f, 1.037f, 2.87f, 1.066f, 2.97f, 1.066f, 3.01f, 1.027f,
                3.015f, 0.931f, 2.95f, 0.912f);
            p.Rect(c.Dark, 2.84f, 0.931f, 2.858f, 1.037f);
            p.Rect(c.Lighter, 2.88f, 1.066f - px, 2.96f, 1.066f);
            p.Rect(c.Dark, 2.92f, 0.835f, 3.03f, 0.835f + px);

            // Recortes das portas: a de trás contornando a caixa de roda, a emenda do meio e a da frente.
            p.Line(c.Darker, 1.008f, 0.989f, 1.033f, 0.8f);
            p.Line(c.Darker, 1.033f, 0.8f, 1.117f, 0.624f);
            p.Line(c.Darker, 1.117f, 0.624f, 1.233f, 0.48f);
            p.Line(c.Darker, 1.233f, 0.48f, 1.35f, 0.368f);
            p.Line(c.Darker, 1.35f, 0.368f, 1.467f, 0.304f);
            p.Rect(c.Darker, 1.467f, 0.288f, 3.1f, 0.288f + px);
            p.Line(c.Darker, 2.008f, 0.979f, 2.033f, 0.288f);
            p.Line(c.Darker, 3.117f, 0.912f, 3.158f, 0.672f);
            p.Line(c.Darker, 3.158f, 0.672f, 3.142f, 0.352f);
            p.Line(c.Darker, 3.142f, 0.352f, 3.1f, 0.288f);

            // Maçanetas da cor do carro com o rebaixo atrás.
            p.Ellipse(c.Darker, 1.27f, 0.84f, 0.07f, 0.025f);
            p.Rect(c.Dark, 1.13f, 0.845f, 1.42f, 0.878f);
            p.Rect(c.Lighter, 1.13f, 0.878f - px, 1.42f, 0.878f);
            p.Ellipse(c.Darker, 2.21f, 0.806f, 0.07f, 0.025f);
            p.Rect(c.Dark, 2.08f, 0.811f, 2.36f, 0.845f);
            p.Rect(c.Lighter, 2.08f, 0.845f - px, 2.36f, 0.845f);

            // Vinco do para-lama traseiro, friso baixo nas portas e a saia.
            p.Line(c.Darker, 0.3f, 0.72f, 0.36f, 0.648f);
            p.Line(c.Darker, 0.36f, 0.648f, 0.56f, 0.638f);
            p.Line(c.Lighter, 0.13f, 0.518f, 0.55f, 0.509f);
            p.Rect(c.Lighter, 1.28f, 0.432f, 3.12f, 0.432f + px);
            p.Rect(c.Dark, 1.28f, 0.432f - px, 3.12f, 0.432f);
            p.Rect(c.Dark, 1.3f, 0.202f, 3.2f, 0.202f + px);

            // Para-choque dianteiro: vinco de baixo e o nicho do farol de neblina.
            p.Line(c.Darker, 4f, 0.37f, 4.36f, 0.365f);
            p.Rect(Black, 4.27f, 0.278f, 4.35f, 0.394f);
            p.Ellipse(BlackLight, 4.31f, 0.336f, 0.025f, 0.03f);

            // Faixa escura embaixo do para-choque traseiro.
            p.Rect(BlackLight, 0.18f, 0.235f, 0.55f, 0.259f);

            // Caixas de roda justas no pneu.
            p.Ellipse(Well, rear, 0.3125f, 0.375f, 0.365f);
            p.Ellipse(Well, front, 0.3125f, 0.372f, 0.365f);

            // Lanterna em triângulo entrando no para-lama, com a parte clara embaixo.
            p.Poly(LampRed, 0.075f, 0.95f, 0.14f, 0.946f, 0.295f, 0.744f, 0.1f, 0.739f, 0.085f, 0.797f);
            p.Poly(LampClear, 0.1f, 0.816f, 0.2f, 0.816f, 0.215f, 0.768f, 0.1f, 0.758f);
            p.Line(Black, 0.075f, 0.95f, 0.14f, 0.946f);
            p.Line(Black, 0.14f, 0.946f, 0.295f, 0.744f);
            p.Line(Black, 0.295f, 0.744f, 0.1f, 0.739f);
            p.Rect(new Color32(120, 12, 18, 255), 0.09f, 0.864f, 0.17f, 0.893f);

            // Farol comprido puxado para trás, com o projetor e a moldura escura em cima.
            p.Poly(LampClear, 3.93f, 0.728f, 4f, 0.732f, 4.27f, 0.696f, 4.325f, 0.595f, 4.2f, 0.614f,
                4.03f, 0.648f, 3.94f, 0.704f);
            p.Ellipse(GlassMid, 4.08f, 0.682f, 0.04f, 0.025f);
            p.Ellipse(GlassMid, 4.22f, 0.658f, 0.035f, 0.025f);
            p.Line(Black, 3.93f, 0.728f, 4.27f, 0.696f);

            p.ClipToBody();

            // Aerofólio do Si sobre a tampa do porta-malas.
            p.Poly(c.Base, 0.067f, 1.09f, 0.42f, 1.09f, 0.43f, 1.075f, 0.39f, 1.018f, 0.13f, 1.032f,
                0.07f, 1.066f);
            p.Line(c.Lighter, 0.067f, 1.09f, 0.42f, 1.09f);
            p.Line(c.Darker, 0.13f, 1.032f, 0.39f, 1.018f);
            p.Line(Black, 0.15f, 1.025f, 0.38f, 1.013f);

            // Lábio preto embaixo do para-choque dianteiro.
            p.Poly(Black, 4f, 0.158f, 4.27f, 0.173f, 4.3f, 0.202f, 4.02f, 0.202f);

            // Ponteira cromada do escapamento.
            p.Rect(Chrome, 0.06f, 0.259f, 0.18f, 0.317f);
            p.Rect(ChromeDark, 0.06f, 0.259f, 0.18f, 0.276f);
            p.Rect(Black, 0.06f, 0.259f, 0.06f + px, 0.317f);
        }
    }
}
