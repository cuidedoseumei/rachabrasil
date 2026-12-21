using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Corollão XEi: o Corolla sedã de décima geração de 2008, feito no Brasil. A forma foi traçada numa
    /// vista de lado sem perspectiva: traseira curta com o para-choque arredondado, porta-malas curto e
    /// alto, vidro traseiro comprido e deitado, teto alto em arco, para-brisa deitado e o capô curto
    /// descendo até o bico. Detalhes: lanterna em ponta entrando no para-lama com a luz de ré redonda,
    /// quebra-vento fixo na porta traseira, coluna do meio preta, retrovisor da cor do carro com a seta,
    /// maçanetas da cor do carro, friso de proteção nas portas, farol grande puxado para trás, nicho do
    /// farol de neblina, refletor no para-choque traseiro e as rodas de dez raios da vista de lado.
    /// Medidas: 2,60 m de entre-eixos e 1,47 m de altura da ficha; o comprimento ficou o do traçado,
    /// 4,30 m (a ficha diz 4,54 m).
    /// </summary>
    internal static class CorollaoXeiArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 BlackLight = new Color32(54, 54, 60, 255);
        private static readonly Color32 PipeGrey = new Color32(86, 88, 94, 255);
        private static readonly Color32 LampRed = new Color32(176, 20, 26, 255);
        private static readonly Color32 LampDarkRed = new Color32(120, 12, 18, 255);
        private static readonly Color32 LampAmber = new Color32(234, 128, 34, 255);
        private static readonly Color32 LampClear = new Color32(214, 220, 226, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "corollao_xei",
                inspiration = "Toyota Corolla XEi 1.8 16V 2008 (décima geração, sedã)",
                widthM = 1.76f,
                heightM = 1.47f,
                wheelbaseM = 2.60f,
                rearOverhangM = 0.901f,
                frontOverhangM = 0.798f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.CorollaTenSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,901
            float front = p.FrontAxleX; // 3,501
            float length = front + 0.798f;
            float px = p.Pixel;

            // Lataria: para-choque traseiro arredondado, porta-malas curto e alto, vidro traseiro
            // deitado, teto alto em arco, para-brisa deitado e o capô curto descendo até o bico.
            p.Poly(c.Base,
                0.6f, 0.237f, 0.3f, 0.262f, 0.12f, 0.267f, 0.08f, 0.316f, 0.025f, 0.356f, 0.004f, 0.395f,
                0f, 0.474f, 0f, 0.573f, 0.004f, 0.632f, 0.025f, 0.672f, 0.079f, 0.711f, 0.1f, 0.751f,
                0.094f, 0.79f, 0.086f, 0.83f, 0.083f, 0.869f, 0.086f, 0.909f, 0.094f, 0.948f, 0.108f, 0.988f,
                0.119f, 1.028f, 0.137f, 1.067f, 0.18f, 1.079f, 0.3f, 1.09f, 0.42f, 1.101f, 0.48f, 1.108f,
                0.54f, 1.121f, 0.6f, 1.154f, 0.66f, 1.182f, 0.72f, 1.214f, 0.78f, 1.243f, 0.84f, 1.271f,
                0.9f, 1.299f, 0.96f, 1.325f, 1.02f, 1.35f, 1.08f, 1.374f, 1.14f, 1.399f, 1.2f, 1.417f,
                1.26f, 1.428f, 1.32f, 1.439f, 1.38f, 1.445f, 1.5f, 1.456f, 1.62f, 1.463f, 1.74f, 1.467f,
                1.86f, 1.47f, 1.98f, 1.467f, 2.1f, 1.463f, 2.22f, 1.456f, 2.34f, 1.445f, 2.4f, 1.435f,
                2.46f, 1.424f, 2.52f, 1.41f, 2.58f, 1.388f, 2.64f, 1.363f, 2.7f, 1.339f, 2.76f, 1.31f,
                2.82f, 1.278f, 2.88f, 1.25f, 2.94f, 1.217f, 3f, 1.186f, 3.06f, 1.154f, 3.12f, 1.118f,
                3.18f, 1.086f, 3.24f, 1.061f, 3.3f, 1.043f, 3.36f, 1.022f, 3.42f, 1.019f, 3.48f, 1.015f,
                3.54f, 1.004f, 3.6f, 0.993f, 3.66f, 0.983f, 3.72f, 0.968f, 3.78f, 0.957f, 3.84f, 0.944f,
                3.9f, 0.926f, 3.96f, 0.908f, 4.02f, 0.886f, 4.08f, 0.862f, 4.14f, 0.822f, 4.2f, 0.733f,
                4.24f, 0.652f, 4.26f, 0.593f, 4.285f, 0.514f, 4.299f, 0.435f, 4.285f, 0.356f, 4.267f, 0.277f,
                4.2f, 0.247f, 4.12f, 0.232f, 3.9f, 0.217f, 3.3f, 0.198f, 1.3f, 0.198f);
            p.SealBody();

            // Luz: faixa clara logo abaixo dos vidros e a parte de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.85f, length, 0.988f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.474f);
            p.TopLight(c.Lighter, 0.81f);

            // Vidro traseiro comprido e deitado, visto de lado como uma faixa junto ao teto.
            p.Poly(GlassMid, 0.52f, 1.116f, 0.6f, 1.154f, 0.84f, 1.271f, 1.02f, 1.35f, 1.15f, 1.403f,
                1.12f, 1.373f, 0.86f, 1.245f, 0.6f, 1.126f);

            // Moldura preta dos vidros: quebra-vento fixo e vidro da porta de trás, coluna do meio preta,
            // vidro da porta da frente e o canto preto do retrovisor.
            p.Poly(Black, 1.02f, 1.057f, 1.05f, 1.107f, 1.15f, 1.225f, 1.27f, 1.334f, 1.4f, 1.383f, 1.6f, 1.403f,
                1.95f, 1.408f, 2.3f, 1.393f, 2.62f, 1.304f, 2.87f, 1.156f, 3.15f, 0.963f, 3.1f, 0.953f,
                2.95f, 0.968f, 2.1f, 1.023f, 1.95f, 1.052f);
            p.Poly(Glass, 1.05f, 1.072f, 1.15f, 1.2f, 1.27f, 1.309f, 1.275f, 1.072f);
            p.Poly(Glass, 1.3f, 1.072f, 1.3f, 1.324f, 1.42f, 1.373f, 1.6f, 1.388f, 1.905f, 1.388f,
                1.935f, 1.062f);
            p.Poly(Glass, 2.1f, 1.037f, 2.035f, 1.373f, 2.37f, 1.354f, 2.62f, 1.284f, 2.87f, 1.131f,
                2.92f, 0.988f);
            p.Poly(GlassMid, 1.3f, 1.284f, 1.3f, 1.324f, 1.42f, 1.373f, 1.6f, 1.388f, 1.905f, 1.388f,
                1.91f, 1.284f);
            p.Poly(GlassMid, 2.05f, 1.284f, 2.035f, 1.373f, 2.37f, 1.354f, 2.62f, 1.284f);
            p.Poly(GlassLight, 1.55f, 1.067f, 1.67f, 1.383f, 1.73f, 1.383f, 1.61f, 1.065f);
            p.Poly(GlassLight, 2.4f, 1.008f, 2.52f, 1.329f, 2.57f, 1.319f, 2.46f, 1.005f);
            p.Poly(GlassMid, 2.46f, 1.424f, 2.58f, 1.388f, 2.7f, 1.339f, 2.82f, 1.278f, 2.94f, 1.217f,
                3.06f, 1.154f, 3.18f, 1.086f, 3.26f, 1.057f, 3.2f, 1.047f, 2.95f, 1.186f, 2.62f, 1.354f); // para-brisa

            // Grade preta no pé do para-brisa com a palheta, e a emenda do capô.
            p.Poly(Black, 3.2f, 1.057f, 3.24f, 1.072f, 3.4f, 1.023f, 3.38f, 1.013f, 3.22f, 1.042f);
            p.Line(c.Darker, 3.4f, 1.005f, 3.47f, 0.931f);
            p.Line(c.Darker, 3.47f, 0.931f, 3.87f, 0.872f);

            // Retrovisor da cor do carro com a seta embutida.
            p.Poly(c.Base, 2.833f, 0.988f, 2.835f, 1.107f, 2.86f, 1.128f, 2.96f, 1.128f, 3f, 1.087f,
                3f, 0.988f, 2.93f, 0.963f);
            p.Rect(c.Dark, 2.833f, 0.988f, 2.85f, 1.107f);
            p.Rect(c.Lighter, 2.87f, 1.128f - px, 2.95f, 1.128f);
            p.Rect(LampClear, 2.87f, 1.037f, 2.96f, 1.07f);
            p.Rect(LampAmber, 2.94f, 1.037f, 2.96f, 1.07f);

            // Recortes das portas: a de trás contornando a caixa de roda, a emenda do meio e a da frente.
            p.Line(c.Darker, 1.008f, 1.054f, 0.992f, 0.971f);
            p.Line(c.Darker, 0.992f, 0.971f, 1.008f, 0.857f);
            p.Line(c.Darker, 1.008f, 0.857f, 1.1f, 0.724f);
            p.Line(c.Darker, 1.1f, 0.724f, 1.233f, 0.593f);
            p.Line(c.Darker, 1.233f, 0.593f, 1.35f, 0.395f);
            p.Line(c.Darker, 1.35f, 0.395f, 1.433f, 0.329f);
            p.Line(c.Darker, 1.433f, 0.329f, 1.5f, 0.304f);
            p.Rect(c.Darker, 1.5f, 0.296f, 3f, 0.296f + px);
            p.Line(c.Darker, 2.008f, 1.037f, 2.008f, 0.296f);
            p.Line(c.Darker, 3.067f, 0.955f, 3.092f, 0.692f);
            p.Line(c.Darker, 3.092f, 0.692f, 3.075f, 0.378f);
            p.Line(c.Darker, 3.075f, 0.378f, 3.008f, 0.296f);

            // Maçanetas da cor do carro com o rebaixo atrás.
            p.Ellipse(c.Darker, 1.19f, 0.894f, 0.07f, 0.025f);
            p.Rect(c.Dark, 1.075f, 0.899f, 1.3f, 0.936f);
            p.Rect(c.Lighter, 1.075f, 0.936f - px, 1.3f, 0.936f);
            p.Ellipse(c.Darker, 2.17f, 0.86f, 0.07f, 0.025f);
            p.Rect(c.Dark, 2.058f, 0.865f, 2.283f, 0.914f);
            p.Rect(c.Lighter, 2.058f, 0.914f - px, 2.283f, 0.914f);

            // Friso de proteção nas portas.
            p.Rect(c.Light, 1.325f, 0.499f, 3.017f, 0.538f);
            p.Rect(c.Lighter, 1.325f, 0.538f - px, 3.017f, 0.538f);
            p.Rect(c.Darker, 1.325f, 0.499f, 3.017f, 0.499f + px);

            // Vinco do para-lama traseiro saindo da lanterna e a emenda do para-choque dianteiro.
            p.Line(c.Darker, 0.267f, 0.823f, 0.367f, 0.749f);
            p.Line(c.Darker, 0.367f, 0.749f, 0.75f, 0.707f);
            p.Line(c.Darker, 3.9f, 0.708f, 3.767f, 0.617f);

            // Refletor no canto do para-choque traseiro.
            p.Rect(LampDarkRed, 0.017f, 0.412f, 0.067f, 0.453f);

            // Para-choque dianteiro: canto da grade e o nicho do farol de neblina.
            p.Rect(Black, 4.275f, 0.494f, length, 0.563f);
            p.Rect(Black, 4.117f, 0.329f, 4.2f, 0.461f);
            p.Ellipse(BlackLight, 4.16f, 0.395f, 0.025f, 0.035f);

            // Caixas de roda justas no pneu.
            p.Ellipse(Well, rear, 0.316f, 0.355f, 0.38f);
            p.Ellipse(Well, front, 0.316f, 0.35f, 0.38f);

            // Lanterna em ponta entrando no para-lama, com a luz de ré redonda.
            p.Poly(LampRed, 0.09f, 0.948f, 0.2f, 0.953f, 0.3f, 0.939f, 0.337f, 0.914f, 0.3f, 0.86f,
                0.25f, 0.82f, 0.13f, 0.79f, 0.095f, 0.81f);
            p.Line(Black, 0.09f, 0.948f, 0.3f, 0.939f);
            p.Line(Black, 0.3f, 0.939f, 0.337f, 0.914f);
            p.Line(Black, 0.337f, 0.914f, 0.25f, 0.82f);
            p.Line(Black, 0.25f, 0.82f, 0.13f, 0.79f);
            p.Rect(LampDarkRed, 0.17f, 0.869f, 0.3f, 0.889f);
            p.Ellipse(LampClear, 0.135f, 0.874f, 0.025f, 0.035f);

            // Farol grande puxado para trás, com o âmbar e os refletores.
            p.Poly(LampClear, 3.808f, 0.815f, 4.1f, 0.807f, 4.183f, 0.758f, 4.2f, 0.642f, 4.1f, 0.659f,
                3.9f, 0.741f, 3.817f, 0.79f);
            p.Ellipse(LampAmber, 3.95f, 0.766f, 0.02f, 0.012f);
            p.Ellipse(GlassMid, 4.06f, 0.751f, 0.035f, 0.03f);
            p.Ellipse(GlassMid, 4.15f, 0.721f, 0.03f, 0.035f);
            p.Line(Black, 3.808f, 0.815f, 4.1f, 0.807f);

            p.ClipToBody();

            // Ponta do escapamento aparecendo embaixo do para-choque.
            p.Rect(PipeGrey, 0.117f, 0.255f, 0.217f, 0.296f);
            p.Rect(Black, 0.117f, 0.255f, 0.117f + px, 0.296f);
        }
    }
}
