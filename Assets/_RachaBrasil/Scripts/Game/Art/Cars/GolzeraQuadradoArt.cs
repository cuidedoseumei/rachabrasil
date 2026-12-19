using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Golzera Quadrado: o Gol GTS de 1989. A forma foi traçada numa vista de lado sem perspectiva:
    /// traseira curta, tampa inclinada subindo até o teto reto, vidro lateral traseiro com a coluna do
    /// meio preta, porta com quebra-vento, para-brisa deitado e o capô reto até o bico quadrado. Do GTS
    /// ficam o aerofólio preto na tampa, as caixas de roda alargadas, a saia escura com o filete
    /// vermelho ligando os para-choques, a tampa do tanque redonda e as rodas de raios cruzados.
    /// Medidas da ficha: 2,36 m de entre-eixos e 1,36 m de altura; o comprimento ficou o do traçado,
    /// 3,78 m.
    /// </summary>
    internal static class GolzeraQuadradoArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 BlackLight = new Color32(56, 56, 62, 255);
        private static readonly Color32 Stripe = new Color32(176, 30, 36, 255);
        private static readonly Color32 LampRed = new Color32(166, 20, 24, 255);
        private static readonly Color32 LampAmber = new Color32(240, 150, 40, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "golzera_quadrado_ap",
                inspiration = "Volkswagen Gol GTS 1.8 1989 (quadrado, 3 portas)",
                widthM = 1.60f,
                heightM = 1.36f,
                wheelbaseM = 2.36f,
                rearOverhangM = 0.656f,
                frontOverhangM = 0.763f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.GtsCrossSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,656
            float front = p.FrontAxleX; // 3,016
            float length = front + 0.763f;
            float px = p.Pixel;

            // Lataria: traseira curta e reta, tampa inclinada subindo até o teto reto, para-brisa
            // deitado e o capô reto caindo até o bico quadrado.
            p.Poly(c.Base,
                0.06f, 0.32f, 0.04f, 0.45f, 0.042f, 0.8f, 0.05f, 0.92f, 0.06f, 0.95f, 0.1f, 0.985f,
                0.2f, 1.03f, 0.3f, 1.075f, 0.396f, 1.12f, 0.472f, 1.16f, 0.559f, 1.2f, 0.645f, 1.24f,
                0.712f, 1.28f, 0.77f, 1.305f, 0.824f, 1.32f, 0.91f, 1.331f, 1.1f, 1.347f, 1.44f, 1.356f,
                1.72f, 1.353f, 1.92f, 1.344f, 2.06f, 1.328f, 2.11f, 1.318f, 2.154f, 1.292f, 2.202f, 1.254f,
                2.25f, 1.219f, 2.298f, 1.184f, 2.346f, 1.152f, 2.394f, 1.117f, 2.442f, 1.082f, 2.489f, 1.047f,
                2.537f, 1.008f, 2.6f, 0.96f, 2.64f, 0.94f, 2.73f, 0.932f, 2.825f, 0.925f, 2.968f, 0.913f,
                3.112f, 0.9f, 3.255f, 0.881f, 3.399f, 0.862f, 3.495f, 0.843f, 3.59f, 0.82f, 3.638f, 0.801f,
                3.67f, 0.78f, 3.7f, 0.75f, 3.7f, 0.4f, 3.6f, 0.3f, 2.6f, 0.217f, 1f, 0.217f,
                0.4f, 0.3f);
            p.SealBody();

            // Luz: a lateral reta pega o céu no ombro e escurece para baixo.
            p.Rect(c.Light, 0f, 0.775f, length, 0.925f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.62f);
            p.Rect(c.Light, 0.85f, 1.3f, 2.12f, 1.4f); // teto
            p.TopLight(c.Lighter, 0.7f);
            p.Rect(c.Lighter, 0.05f, 0.775f - px, 3.69f, 0.775f); // vinco da lateral

            // Vidro lateral traseiro, coluna do meio preta, vidro da porta com quebra-vento, tudo
            // emoldurado de preto.
            p.Poly(Black, 0.4f, 0.925f, 0.4f, 0.99f, 0.7f, 1.275f, 1.425f, 1.29f, 1.425f, 0.925f);
            p.Poly(Glass, 0.45f, 0.945f, 0.45f, 0.99f, 0.72f, 1.255f, 1.333f, 1.265f, 1.333f, 0.945f);
            p.Poly(Black, 1.425f, 0.925f, 1.425f, 1.29f, 2.16f, 1.29f, 2.5f, 0.915f);
            p.Poly(Glass, 1.483f, 0.94f, 1.483f, 1.275f, 2.15f, 1.275f, 2.47f, 0.94f);
            // Reflexos.
            p.Poly(GlassMid, 0.62f, 1.16f, 0.72f, 1.255f, 1.333f, 1.265f, 1.333f, 1.16f);
            p.Poly(GlassMid, 1.483f, 1.16f, 1.483f, 1.275f, 2.15f, 1.275f, 2.25f, 1.16f);
            p.Poly(GlassLight, 0.88f, 0.945f, 1.01f, 1.26f, 1.06f, 1.26f, 0.93f, 0.945f);
            p.Poly(GlassLight, 1.7f, 0.94f, 1.83f, 1.275f, 1.88f, 1.275f, 1.75f, 0.94f);
            p.Rect(Black, 2.075f, 0.94f, 2.10f, 1.275f); // coluna do quebra-vento
            p.Poly(GlassMid, 2.59f, 0.93f, 2.16f, 1.3f, 2.125f, 1.3f, 2.545f, 0.93f); // para-brisa
            p.Rect(c.Dark, 0.85f, 1.3f, 2.13f, 1.3f + px); // calha do teto

            // Emblema GTS na coluna do meio.
            p.Rect(ChromeDark, 1.30f, 0.93f, 1.383f, 0.95f);

            // Retrovisor preto na quina da porta.
            p.Rect(Black, 2.36f, 0.885f, 2.40f, 0.915f);
            p.Poly(Black, 2.308f, 0.915f, 2.433f, 0.905f, 2.433f, 1.02f, 2.318f, 1.025f);
            p.Rect(BlackLight, 2.318f, 1.02f - px, 2.43f, 1.02f);

            // Recortes da porta e maçaneta preta.
            p.Rect(c.Darker, 1.392f, 0.3f, 1.392f + px, 0.917f);
            p.Line(c.Darker, 2.583f, 0.9f, 2.60f, 0.7f);
            p.Line(c.Darker, 2.60f, 0.7f, 2.575f, 0.3f);
            p.Rect(Black, 1.425f, 0.808f, 1.642f, 0.842f);
            p.Rect(BlackLight, 1.425f, 0.842f - px, 1.642f, 0.842f);

            // Tampa do tanque redonda atrás da roda.
            p.Ellipse(Black, 0.313f, 0.683f, 0.05f, 0.05f);
            p.Ellipse(BlackLight, 0.313f, 0.683f, 0.018f, 0.018f);

            // Caixas de roda alargadas: a aba na cor do carro termina na saia escura.
            p.Ellipse(c.Lighter, rear, 0.289f, 0.32f, 0.405f);
            p.Ellipse(c.Base, rear, 0.289f, 0.305f, 0.385f);
            p.Ellipse(c.Lighter, front, 0.289f, 0.32f, 0.405f);
            p.Ellipse(c.Base, front, 0.289f, 0.305f, 0.385f);

            // Saia escura com o filete vermelho do GTS ligando os para-choques.
            p.Rect(Black, 0f, 0f, length, 0.545f);
            p.Rect(BlackLight, 0f, 0.545f - px, length, 0.545f);
            p.Rect(Stripe, 0f, 0.5f, length, 0.5f + px);

            p.Ellipse(Well, rear, 0.289f, 0.30f, 0.345f);
            p.Ellipse(Well, front, 0.289f, 0.30f, 0.34f);

            // Lanterna traseira dobrando o canto e farol com o pisca no bico.
            p.Rect(LampAmber, 0.042f, 0.708f, 0.142f, 0.767f);
            p.Rect(LampRed, 0.042f, 0.617f, 0.142f, 0.708f);
            p.Rect(Black, 0.042f, 0.708f, 0.142f, 0.708f + px);
            p.Rect(Chrome, 3.608f, 0.6f, 3.70f, 0.733f);
            p.Rect(LampAmber, 3.62f, 0.615f, 3.70f, 0.72f);

            p.ClipToBody();

            // Para-choques escuros que dobram os cantos, com o filete vermelho.
            p.Poly(Black, 0f, 0.3f, 0f, 0.545f, 0.02f, 0.558f, 0.4f, 0.558f, 0.4f, 0.3f);
            p.Rect(BlackLight, 0.02f, 0.558f - px, 0.40f, 0.558f);
            p.Rect(Stripe, 0f, 0.5f, 0.40f, 0.5f + px);
            p.Poly(Black, 3.3f, 0.3f, 3.3f, 0.558f, 3.76f, 0.558f, 3.779f, 0.53f, 3.779f, 0.4f,
                3.72f, 0.3f);
            p.Rect(BlackLight, 3.30f, 0.558f - px, 3.76f, 0.558f);
            p.Rect(Stripe, 3.30f, 0.5f, length, 0.5f + px);

            // Aerofólio preto na tampa traseira.
            p.Poly(Black, 0.058f, 1.09f, 0.333f, 1.095f, 0.3f, 1.075f, 0.17f, 1.06f, 0.12f, 1f,
                0.09f, 0.99f, 0.06f, 1.04f);
            p.Line(BlackLight, 0.06f, 1.09f, 0.33f, 1.094f);

            // Ponteira do escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.10f, 0.25f, 0.30f, 0.29f);
            p.Rect(Black, 0.10f, 0.25f, 0.10f + px, 0.29f);
        }
    }
}
