using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Lancerão Evo: o Lancer Evolution IX de 2006. A forma foi traçada numa vista de lado sem
    /// perspectiva: traseira curta com o para-choque saltado, porta-malas curto com o aerofólio enorme
    /// da cor do carro, vidro traseiro deitado, cabine alta, para-brisa deitado e o capô comprido
    /// baixando até o bico. Detalhes: quebra-vento fixo na porta traseira, vinco baixo nas portas,
    /// saia lateral, pisca âmbar no para-lama, farol comprido com a parte âmbar embaixo, entrada de ar
    /// com tela e o lábio dianteiro, difusor e a ponteira grossa atrás, antena no teto e as rodas Enkei de
    /// cinco pares de raios em V. Medidas: 2,625 m de entre-eixos e 1,45 m de altura da ficha; o comprimento ficou
    /// o do traçado, 4,32 m.
    /// </summary>
    internal static class LanceraoEvoArt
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
        private static readonly Color32 LampAmber = new Color32(234, 128, 34, 255);
        private static readonly Color32 LampClear = new Color32(214, 220, 226, 255);
        private static readonly Color32 LampBlue = new Color32(120, 150, 176, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "lancerao_evo",
                inspiration = "Mitsubishi Lancer Evolution IX 2006 (sedã)",
                widthM = 1.77f,
                heightM = 1.45f,
                wheelbaseM = 2.625f,
                rearOverhangM = 0.877f,
                frontOverhangM = 0.821f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.EvoTwinV
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,877
            float front = p.FrontAxleX; // 3,502
            float length = front + 0.821f;
            float px = p.Pixel;

            // Lataria: para-choque traseiro saltado, traseira curta, porta-malas curto, vidro traseiro
            // deitado, cabine alta, para-brisa deitado e o capô comprido baixando até o bico.
            p.Poly(c.Base,
                0.58f, 0.199f, 0.55f, 0.249f, 0.18f, 0.254f, 0.04f, 0.269f, 0.025f, 0.298f, 0.012f, 0.358f,
                0.012f, 0.418f, 0.018f, 0.478f, 0.006f, 0.517f, 0f, 0.597f, 0.012f, 0.637f, 0.04f, 0.662f,
                0.066f, 0.687f, 0.068f, 0.796f, 0.072f, 0.836f, 0.079f, 0.876f, 0.093f, 0.915f, 0.104f, 0.955f,
                0.11f, 0.985f, 0.12f, 1.003f, 0.25f, 1.04f, 0.4f, 1.063f, 0.58f, 1.073f, 0.66f, 1.114f,
                0.72f, 1.161f, 0.78f, 1.2f, 0.84f, 1.239f, 0.9f, 1.272f, 0.96f, 1.306f, 1.02f, 1.342f,
                1.08f, 1.373f, 1.14f, 1.398f, 1.2f, 1.418f, 1.26f, 1.428f, 1.32f, 1.432f, 1.44f, 1.442f,
                1.56f, 1.446f, 1.68f, 1.45f, 1.8f, 1.446f, 1.92f, 1.446f, 2.04f, 1.439f, 2.16f, 1.432f,
                2.28f, 1.417f, 2.4f, 1.399f, 2.46f, 1.385f, 2.52f, 1.367f, 2.58f, 1.335f, 2.64f, 1.303f,
                2.7f, 1.275f, 2.76f, 1.239f, 2.82f, 1.207f, 2.88f, 1.171f, 2.94f, 1.132f, 3f, 1.1f,
                3.06f, 1.061f, 3.12f, 1.022f, 3.18f, 0.997f, 3.24f, 0.979f, 3.3f, 0.968f, 3.36f, 0.961f,
                3.42f, 0.951f, 3.48f, 0.94f, 3.54f, 0.933f, 3.6f, 0.922f, 3.66f, 0.911f, 3.72f, 0.9f,
                3.78f, 0.887f, 3.84f, 0.876f, 3.9f, 0.866f, 3.96f, 0.851f, 4.02f, 0.833f, 4.08f, 0.798f,
                4.14f, 0.762f, 4.2f, 0.715f, 4.235f, 0.657f, 4.26f, 0.597f, 4.309f, 0.557f, 4.32f, 0.478f,
                4.287f, 0.438f, 4.287f, 0.398f, 4.294f, 0.358f, 4.3f, 0.298f, 4.32f, 0.239f, 4.273f, 0.199f,
                3.87f, 0.199f);
            p.SealBody();

            // Luz: faixa clara logo abaixo dos vidros e a parte de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.796f, length, 0.925f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.448f);
            p.TopLight(c.Lighter, 0.756f);

            // Vidro traseiro deitado, visto de lado como uma faixa junto ao teto.
            p.Poly(GlassMid, 0.58f, 1.073f, 0.66f, 1.114f, 0.9f, 1.272f, 1.08f, 1.373f, 1.14f, 1.398f,
                1.12f, 1.373f, 0.92f, 1.244f, 0.66f, 1.085f);

            // Moldura preta dos vidros: quebra-vento fixo e vidro da porta de trás, coluna do meio e
            // vidro da porta da frente até o pé do para-brisa.
            p.Poly(Black, 1f, 0.985f, 1f, 1.055f, 1.033f, 1.161f, 1.133f, 1.277f, 1.25f, 1.363f,
                1.4f, 1.383f, 2.4f, 1.378f, 2.52f, 1.323f, 3.07f, 0.91f, 3f, 0.9f, 1.96f, 0.96f,
                1f, 0.98f);
            p.Poly(Glass, 1.033f, 0.99f, 1.033f, 1.154f, 1.12f, 1.264f, 1.208f, 1.323f, 1.208f, 0.988f);
            p.Poly(Glass, 1.233f, 0.988f, 1.233f, 1.338f, 1.3f, 1.358f, 1.867f, 1.358f, 1.905f, 0.985f);
            p.Poly(Glass, 2f, 0.96f, 1.955f, 1.358f, 2.4f, 1.358f, 3f, 0.915f);
            p.Poly(GlassMid, 1.13f, 1.284f, 1.208f, 1.323f, 1.208f, 1.284f);
            p.Poly(GlassMid, 1.233f, 1.284f, 1.233f, 1.338f, 1.3f, 1.358f, 1.867f, 1.358f, 1.875f, 1.284f);
            p.Poly(GlassMid, 1.964f, 1.284f, 1.955f, 1.358f, 2.4f, 1.358f, 2.5f, 1.284f);
            p.Poly(GlassLight, 1.45f, 0.985f, 1.58f, 1.353f, 1.64f, 1.353f, 1.51f, 0.985f);
            p.Poly(GlassLight, 2.3f, 0.945f, 2.44f, 1.353f, 2.49f, 1.343f, 2.35f, 0.943f);
            p.Poly(GlassMid, 2.4f, 1.399f, 2.52f, 1.367f, 2.7f, 1.275f, 2.88f, 1.171f, 3.06f, 1.061f,
                3.18f, 0.997f, 3.13f, 0.97f, 2.8f, 1.174f, 2.52f, 1.333f); // para-brisa

            // Grade preta no pé do para-brisa com a palheta.
            p.Poly(Black, 3.1f, 0.965f, 3.18f, 0.997f, 3.3f, 0.97f, 3.3f, 0.953f, 3.133f, 0.953f);

            // Retrovisor da cor do carro sobre o pé preto no canto do vidro.
            p.Poly(Black, 2.833f, 0.903f, 3.067f, 0.903f, 2.9f, 0.962f);
            p.Poly(c.Base, 2.767f, 0.935f, 2.767f, 1.045f, 2.8f, 1.07f, 2.9f, 1.07f, 2.925f, 1.015f,
                2.915f, 0.928f);
            p.Rect(c.Dark, 2.767f, 0.935f, 2.785f, 1.045f);
            p.Rect(c.Lighter, 2.8f, 1.07f - px, 2.89f, 1.07f);

            // Recortes das portas: a de trás contornando a caixa de roda, a emenda do meio e a da frente.
            p.Line(c.Darker, 1f, 0.985f, 1.017f, 0.829f);
            p.Line(c.Darker, 1.017f, 0.829f, 1.083f, 0.697f);
            p.Line(c.Darker, 1.083f, 0.697f, 1.183f, 0.53f);
            p.Line(c.Darker, 1.183f, 0.53f, 1.233f, 0.431f);
            p.Line(c.Darker, 1.233f, 0.431f, 1.25f, 0.331f);
            p.Rect(c.Darker, 1.25f, 0.331f, 3.03f, 0.331f + px);
            p.Line(c.Darker, 1.942f, 0.96f, 1.958f, 0.331f);
            p.Line(c.Darker, 3f, 0.9f, 3.042f, 0.746f);
            p.Line(c.Darker, 3.042f, 0.746f, 3.017f, 0.331f);

            // Maçanetas de puxar da cor do carro com o rebaixo embaixo.
            p.Ellipse(c.Darker, 1.18f, 0.866f, 0.06f, 0.025f);
            p.Rect(c.Dark, 1.058f, 0.871f, 1.3f, 0.907f);
            p.Rect(c.Lighter, 1.058f, 0.907f - px, 1.3f, 0.907f);
            p.Ellipse(c.Darker, 2.13f, 0.824f, 0.06f, 0.025f);
            p.Rect(c.Dark, 2.008f, 0.829f, 2.258f, 0.866f);
            p.Rect(c.Lighter, 2.008f, 0.866f - px, 2.258f, 0.866f);

            // Tampa do tanque quadrada no para-lama traseiro.
            p.Rect(c.Darker, 0.58f, 0.796f, 0.72f, 0.796f + px);
            p.Rect(c.Darker, 0.58f, 0.866f, 0.72f, 0.866f + px);
            p.Rect(c.Darker, 0.58f, 0.796f, 0.58f + px, 0.866f);
            p.Rect(c.Darker, 0.72f, 0.796f, 0.72f + px, 0.866f);

            // Vinco do para-lama traseiro, vinco baixo das portas e a saia lateral.
            p.Line(c.Lighter, 0.07f, 0.687f, 0.62f, 0.637f);
            p.Line(c.Dark, 0.07f, 0.677f, 0.62f, 0.627f);
            p.Rect(c.Lighter, 1.24f, 0.539f, 3.18f, 0.539f + px);
            p.Rect(c.Dark, 1.24f, 0.539f - px, 3.18f, 0.539f);
            p.Rect(c.Lighter, 1.25f, 0.315f - px, 3.13f, 0.315f);

            // Pisca âmbar no para-lama dianteiro.
            p.Ellipse(LampAmber, 3.12f, 0.685f, 0.04f, 0.014f);

            // Para-choque dianteiro: emenda, entrada de ar com tela, farol de neblina e o lábio.
            p.Line(c.Darker, 3.867f, 0.547f, 3.867f, 0.282f);
            p.Rect(Black, 4.108f, 0.331f, 4.208f, 0.44f);
            p.Rect(BlackLight, 4.108f, 0.388f, 4.208f, 0.388f + px);
            p.Ellipse(c.Darker, 4.25f, 0.338f, 0.05f, 0.04f);
            p.Ellipse(c.Base, 4.25f, 0.338f, 0.05f - px, 0.04f - px);
            p.Rect(c.Darker, 3.87f, 0.282f, length, 0.282f + px);
            p.Rect(c.Dark, 3.87f, 0.199f, length, 0.234f);

            // Difusor escuro embaixo do para-choque traseiro.
            p.Rect(BlackLight, 0.1f, 0.249f, 0.55f, 0.289f);

            // Caixas de roda grandes, com folga acima do pneu.
            p.Ellipse(Well, rear, 0.3215f, 0.38f, 0.37f);
            p.Ellipse(Well, front, 0.3215f, 0.38f, 0.38f);

            // Lanterna traseira dobrando a quina: vermelha, a parte clara de dentro e o âmbar embaixo.
            p.Poly(LampRed, 0.068f, 0.713f, 0.075f, 0.895f, 0.1f, 0.895f, 0.225f, 0.829f, 0.225f, 0.713f);
            p.Poly(LampClear, 0.1f, 0.796f, 0.1f, 0.856f, 0.17f, 0.826f, 0.17f, 0.796f);
            p.Rect(LampAmber, 0.068f, 0.713f, 0.225f, 0.761f);

            // Farol comprido acompanhando o capô, com a parte âmbar embaixo.
            p.Poly(LampClear, 3.875f, 0.697f, 4.2f, 0.697f, 4.233f, 0.647f, 4.225f, 0.564f, 3.96f, 0.555f);
            p.Poly(LampAmber, 3.93f, 0.597f, 3.96f, 0.555f, 4.1f, 0.559f, 4.1f, 0.597f);
            p.Ellipse(LampBlue, 4.15f, 0.637f, 0.04f, 0.03f);
            p.Line(Black, 3.875f, 0.697f, 4.2f, 0.697f);

            p.ClipToBody();

            // Antena curta no teto.
            p.Line(Black, 1.15f, 1.433f, 1.05f, 1.542f);

            // Aerofólio grande da cor do carro: a lâmina e o apoio do outro lado mais escuros atrás, a
            // lâmina e o apoio deste lado na frente.
            p.Poly(c.Dark, 0.25f, 1.269f, 0.383f, 1.261f, 0.567f, 1.073f, 0.417f, 1.073f);
            p.Poly(c.Base, 0.05f, 1.286f, 0.217f, 1.277f, 0.417f, 1.07f, 0.4f, 1.045f, 0.1f, 1.012f,
                0.067f, 1.127f);
            p.Line(c.Lighter, 0.05f, 1.286f, 0.217f, 1.277f);
            p.Line(c.Darker, 0.1f, 1.012f, 0.4f, 1.045f);

            // Ponteira grossa do escapamento saindo debaixo do difusor.
            p.Rect(Chrome, 0.017f, 0.266f, 0.183f, 0.331f);
            p.Rect(ChromeDark, 0.017f, 0.266f, 0.183f, 0.284f);
            p.Rect(Black, 0.017f, 0.266f, 0.017f + px, 0.331f);
        }
    }
}
