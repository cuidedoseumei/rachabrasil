using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Chevettinho S/R: o Chevette hatch de 2 portas de 1981 na versão esportiva S/R. A forma foi
    /// traçada numa vista de lado sem perspectiva: traseira curta com a tampa inclinada até o teto,
    /// vidro lateral traseiro comprido, porta com quebra-vento, molduras pretas nos vidros, a tampa do
    /// tanque redonda atrás e o capô longo até o bico. Da versão S/R ficam o aerofólio discreto na
    /// tampa, os para-choques pretos, o spoiler dianteiro com os faróis de neblina, as faixas laterais
    /// em degradê preto e cinza e as rodas esportivas de cinco raios sobre o fundo escuro.
    /// Medidas: 2,395 m de entre-eixos e 1,30 m de altura; o comprimento ficou o do traçado, 3,97 m.
    /// </summary>
    internal static class ChevettinhoSrArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 BlackLight = new Color32(56, 56, 62, 255);
        private static readonly Color32 StripeGrey = new Color32(88, 90, 98, 255);
        private static readonly Color32 StripeLight = new Color32(150, 152, 160, 255);
        private static readonly Color32 LampRed = new Color32(166, 20, 24, 255);
        private static readonly Color32 LampAmber = new Color32(232, 128, 36, 255);
        private static readonly Color32 LampClear = new Color32(214, 222, 228, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "chevettinho_sr",
                inspiration = "Chevrolet Chevette S/R 1.6 1981 (hatch 2 portas)",
                widthM = 1.57f,
                heightM = 1.30f,
                wheelbaseM = 2.395f,
                rearOverhangM = 0.875f,
                frontOverhangM = 0.704f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.SrFiveSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,875
            float front = p.FrontAxleX; // 3,27
            float length = front + 0.704f;
            float px = p.Pixel;

            // Lataria: traseira curta, tampa inclinada até o teto reto, para-brisa deitado e o capô
            // longo descendo até o bico.
            p.Poly(c.Base,
                0.55f, 0.282f, 0.35f, 0.282f, 0.2f, 0.298f, 0.117f, 0.36f, 0.08f, 0.441f, 0.07f, 0.563f,
                0.075f, 0.751f, 0.08f, 0.845f, 0.15f, 0.869f, 0.257f, 0.892f, 0.308f, 0.92f, 0.411f, 0.978f,
                0.514f, 1.036f, 0.616f, 1.091f, 0.719f, 1.142f, 0.822f, 1.193f, 0.925f, 1.245f,
                0.976f, 1.258f, 1.027f, 1.268f, 1.13f, 1.277f, 1.284f, 1.29f, 1.541f, 1.3f, 1.85f, 1.3f,
                2.004f, 1.293f, 2.107f, 1.284f, 2.21f, 1.268f, 2.261f, 1.255f, 2.312f, 1.216f, 2.364f, 1.18f,
                2.415f, 1.146f, 2.467f, 1.107f, 2.518f, 1.071f, 2.569f, 1.033f, 2.621f, 0.994f, 2.672f, 0.956f,
                2.75f, 0.901f, 2.85f, 0.876f, 3.1f, 0.869f, 3.35f, 0.845f, 3.6f, 0.798f, 3.767f, 0.759f,
                3.842f, 0.728f, 3.858f, 0.697f, 3.87f, 0.61f, 3.87f, 0.516f, 3.85f, 0.404f, 3.7f, 0.282f,
                3.62f, 0.254f, 2.92f, 0.204f, 1.25f, 0.204f, 1.217f, 0.282f);
            p.SealBody();

            // Luz: o ombro pega o céu, a parte de baixo entra para dentro e escurece.
            p.Rect(c.Light, 0f, 0.714f, length, 0.854f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.441f);
            p.Rect(c.Dark, 0f, 0f, length, 0.282f);
            p.Rect(c.Light, 0.95f, 1.23f, 2.27f, 1.315f); // teto
            p.TopLight(c.Lighter, 0.676f);
            p.Rect(c.Lighter, 0.08f, 0.732f - px, 3.84f, 0.732f); // vinco do ombro

            // Vidro lateral traseiro comprido, coluna do meio preta, vidro da porta com quebra-vento.
            p.Poly(Black, 0.645f, 0.854f, 0.645f, 0.897f, 0.93f, 1.225f, 1.633f, 1.225f, 1.633f, 0.854f);
            p.Poly(Glass, 0.675f, 0.869f, 0.675f, 0.897f, 0.945f, 1.211f, 1.558f, 1.211f, 1.558f, 0.869f);
            p.Poly(Black, 1.633f, 0.854f, 1.633f, 1.225f, 2.27f, 1.225f, 2.58f, 0.854f);
            p.Poly(Glass, 1.642f, 0.869f, 1.642f, 1.211f, 2.26f, 1.211f, 2.555f, 0.869f);
            // Reflexos.
            p.Poly(GlassMid, 0.83f, 1.099f, 0.945f, 1.211f, 1.558f, 1.211f, 1.558f, 1.099f);
            p.Poly(GlassMid, 1.642f, 1.099f, 1.642f, 1.211f, 2.26f, 1.211f, 2.355f, 1.099f);
            p.Poly(GlassLight, 1.1f, 0.869f, 1.23f, 1.211f, 1.28f, 1.211f, 1.15f, 0.869f);
            p.Poly(GlassLight, 1.82f, 0.869f, 1.95f, 1.211f, 2f, 1.211f, 1.87f, 0.869f);
            p.Rect(Black, 2.30f, 0.869f, 2.33f, 1.211f); // haste do quebra-vento
            p.Poly(GlassMid, 2.76f, 0.892f, 2.28f, 1.239f, 2.245f, 1.239f, 2.715f, 0.892f);

            // Porta, maçaneta preta embutida e retrovisor preto.
            p.Rect(c.Darker, 1.60f, 0.282f, 1.60f + px, 0.854f);
            p.Line(c.Darker, 2.692f, 0.845f, 2.742f, 0.704f);
            p.Line(c.Darker, 2.742f, 0.704f, 2.725f, 0.282f);
            p.Rect(c.Darker, 1.60f, 0.282f, 2.725f, 0.282f + px);
            p.Rect(Black, 1.667f, 0.751f, 1.808f, 0.791f);
            p.Rect(BlackLight, 1.667f, 0.791f - px, 1.808f, 0.791f);
            p.Rect(Black, 1.83f, 0.77f, 1.83f + px, 0.77f + px);
            p.Rect(Black, 2.45f, 0.798f, 2.517f, 0.873f);
            p.Poly(Black, 2.39f, 0.873f, 2.49f, 0.873f, 2.49f, 0.955f, 2.4f, 0.955f);
            p.Rect(BlackLight, 2.40f, 0.955f - px, 2.49f, 0.955f);

            // Tampa do tanque redonda na lateral traseira.
            p.Ellipse(c.Darker, 0.467f, 0.665f, 0.058f, 0.058f);
            p.Ellipse(c.Base, 0.467f, 0.665f, 0.058f - px, 0.058f - px);

            // Faixas laterais da S/R em degradê, do preto para o cinza, com o letreiro na porta.
            p.Rect(Black, 0.10f, 0.38f, 3.86f, 0.408f);
            p.Rect(StripeGrey, 0.10f, 0.357f, 3.86f, 0.38f);
            p.Rect(StripeLight, 0.10f, 0.338f, 3.86f, 0.357f);
            p.Rect(Black, 2.28f, 0.418f, 2.50f, 0.451f);

            // Caixas de roda justas no pneu.
            p.Ellipse(Well, rear, 0.2875f, 0.33f, 0.32f);
            p.Ellipse(Well, front, 0.2875f, 0.345f, 0.325f);

            // Lanterna traseira que dobra o canto e pisca dianteiro na quina.
            p.Rect(Black, 0.058f, 0.587f, 0.175f, 0.712f);
            p.Rect(LampAmber, 0.065f, 0.657f, 0.168f, 0.704f);
            p.Rect(LampRed, 0.065f, 0.594f, 0.168f, 0.657f);
            p.Rect(LampAmber, 3.808f, 0.532f, 3.87f, 0.688f);
            p.Rect(LampClear, 3.85f, 0.582f, 3.87f, 0.657f);

            p.ClipToBody();

            // Aerofólio discreto na tampa traseira.
            p.Poly(Black, 0.058f, 0.873f, 0.25f, 0.892f, 0.21f, 0.864f, 0.12f, 0.817f, 0.075f, 0.761f);
            p.Line(BlackLight, 0.06f, 0.873f, 0.24f, 0.889f);

            // Para-choques pretos envolventes e spoiler dianteiro com os faróis de neblina.
            p.Poly(Black, 0f, 0.446f, 0f, 0.549f, 0.02f, 0.563f, 0.25f, 0.563f, 0.275f, 0.549f,
                0.275f, 0.446f);
            p.Rect(BlackLight, 0.02f, 0.563f - px, 0.25f, 0.563f);
            p.Poly(Black, 3.658f, 0.399f, 3.658f, 0.512f, 3.68f, 0.524f, 3.96f, 0.524f, 3.974f, 0.507f,
                3.974f, 0.413f, 3.95f, 0.399f);
            p.Rect(BlackLight, 3.68f, 0.524f - px, 3.96f, 0.524f);
            p.Poly(Black, 3.617f, 0.399f, 3.62f, 0.282f, 3.65f, 0.235f, 3.85f, 0.219f, 3.88f, 0.282f,
                3.9f, 0.399f);
            p.Rect(LampClear, 3.875f, 0.31f, 3.90f, 0.366f);

            // Escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.108f, 0.282f, 0.283f, 0.321f);
            p.Rect(Black, 0.108f, 0.282f, 0.108f + px, 0.321f);
        }
    }
}
