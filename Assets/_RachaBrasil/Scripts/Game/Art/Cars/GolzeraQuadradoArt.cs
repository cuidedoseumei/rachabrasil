using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Golzera Quadrado: o Gol GTS de 1989 com a tampa traseira inclinada, o aerofólio preto
    /// sobre o vidro traseiro, as caixas de roda alargadas e a saia preta com o filete vermelho
    /// ligando os para-choques. Medidas tiradas da foto de perfil e da ficha de fábrica:
    /// 3,81 m de comprimento, 1,36 m de altura, 2,36 m de entre-eixos.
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
                rearOverhangM = 0.69f,
                frontOverhangM = 0.76f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Orbital
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,69
            float front = p.FrontAxleX; // 3,05
            float length = front + 0.76f;
            float px = p.Pixel;

            // Lataria: traseira curta e reta, tampa traseira inclinada subindo até o teto reto,
            // para-brisa deitado e o capô caindo em linha reta até o bico quadrado.
            p.Poly(c.Base,
                0.03f, 0.46f, 0.036f, 0.80f, 0.05f, 0.93f, 0.083f, 0.98f, 0.40f, 1.13f, 0.71f, 1.269f,
                0.99f, 1.324f, 1.40f, 1.363f, 2.13f, 1.341f, 2.21f, 1.30f, 2.63f, 1.018f, 2.66f, 1.02f,
                3.11f, 0.952f, 3.55f, 0.879f, 3.70f, 0.824f, 3.77f, 0.796f, 3.80f, 0.74f, 3.81f, 0.63f,
                3.80f, 0.46f, 3.65f, 0.33f, 3.35f, 0.31f, 0.40f, 0.30f, 0.10f, 0.33f);
            p.SealBody();

            // Luz: a lateral reta pega o céu no ombro e escurece para baixo.
            p.Rect(c.Light, 0f, 0.77f, length, 0.96f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.60f);
            p.TopLight(c.Lighter, 0.70f);
            p.Rect(c.Lighter, 0.05f, 0.768f - px, 3.78f, 0.768f); // vinco da lateral

            // Vidros: vidro traseiro fixo em cunha, coluna do meio preta, vidro da porta com o
            // quebra-vento na frente, tudo emoldurado de preto.
            p.Poly(Black, 0.40f, 0.965f, 0.44f, 1.065f, 0.71f, 1.21f, 0.99f, 1.305f, 1.40f, 1.325f,
                2.12f, 1.315f, 2.60f, 0.98f, 2.60f, 0.963f);
            p.Poly(Glass, 0.45f, 0.985f, 0.48f, 1.055f, 0.72f, 1.18f, 0.99f, 1.27f, 1.33f, 1.285f,
                1.33f, 0.985f);
            p.Poly(Glass, 1.50f, 0.985f, 1.50f, 1.29f, 2.11f, 1.29f, 2.54f, 0.985f);
            p.Poly(GlassMid, 0.86f, 1.22f, 0.99f, 1.27f, 1.33f, 1.285f, 1.33f, 1.22f);
            p.Poly(GlassMid, 1.50f, 1.22f, 1.50f, 1.29f, 2.11f, 1.29f, 2.21f, 1.22f);
            p.Poly(GlassLight, 0.98f, 0.985f, 1.10f, 1.27f, 1.15f, 1.27f, 1.03f, 0.985f);
            p.Poly(GlassLight, 1.72f, 0.985f, 1.84f, 1.29f, 1.89f, 1.29f, 1.77f, 0.985f);
            p.Rect(Black, 2.03f, 0.985f, 2.07f, 1.29f); // coluna do quebra-vento
            p.Rect(Chrome, 0.40f, 0.963f, 2.60f, 0.963f + px); // filete na base dos vidros
            p.Poly(GlassMid, 2.62f, 1.02f, 2.20f, 1.32f, 2.16f, 1.32f, 2.57f, 1.02f); // para-brisa

            // Retrovisor preto na quina da porta.
            p.Poly(Black, 2.32f, 0.92f, 2.49f, 0.91f, 2.47f, 1.04f, 2.34f, 1.05f);
            p.Rect(BlackLight, 2.34f, 1.04f - px, 2.46f, 1.04f);

            // Recortes da porta e maçaneta preta.
            p.Rect(c.Darker, 1.416f, 0.30f, 1.416f + px, 0.963f);
            p.Rect(c.Darker, 2.635f, 0.30f, 2.635f + px, 0.91f);
            p.Rect(Black, 1.47f, 0.815f, 1.68f, 0.85f);

            // Tampa do tanque redonda atrás da roda e emblema GTS na coluna.
            p.Ellipse(Black, 0.30f, 0.69f, 0.056f, 0.056f);
            p.Ellipse(BlackLight, 0.30f, 0.69f, 0.02f, 0.02f);
            p.Rect(ChromeDark, 1.24f, 0.935f, 1.34f, 0.95f);

            // Caixas de roda alargadas: a aba na cor do carro termina na saia preta.
            p.Ellipse(c.Lighter, rear, 0.28f, 0.42f, 0.41f);
            p.Ellipse(c.Base, rear, 0.28f, 0.40f, 0.385f);
            p.Ellipse(c.Lighter, front, 0.28f, 0.42f, 0.43f);
            p.Ellipse(c.Base, front, 0.28f, 0.40f, 0.405f);

            // Saia preta com o filete vermelho do GTS ligando os para-choques.
            p.Rect(Black, 0f, 0f, length, 0.573f);
            p.Rect(Stripe, 0f, 0.518f, length, 0.518f + px);

            p.Ellipse(Well, rear, 0.28f, 0.34f, 0.32f);
            p.Ellipse(Well, front, 0.28f, 0.34f, 0.35f);

            // Lanterna traseira dobrando o canto e pisca âmbar no bico.
            p.Rect(LampRed, 0.03f, 0.62f, 0.125f, 0.77f);
            p.Rect(Black, 0.03f, 0.695f, 0.125f, 0.695f + px);
            p.Rect(LampAmber, 3.70f, 0.63f, 3.81f, 0.77f);

            p.ClipToBody();

            // Para-choques pretos que dobram os cantos.
            p.Poly(Black, 0f, 0.33f, 0f, 0.56f, 0.02f, 0.573f, 0.40f, 0.573f, 0.40f, 0.33f, 0.36f, 0.32f);
            p.Rect(BlackLight, 0.02f, 0.573f - px, 0.40f, 0.573f);
            p.Rect(Stripe, 0f, 0.518f, 0.40f, 0.518f + px);
            p.Poly(Black, 3.34f, 0.31f, 3.34f, 0.59f, length, 0.59f, length, 0.40f, 3.74f, 0.31f);
            p.Rect(BlackLight, 3.34f, 0.59f - px, length, 0.59f);
            p.Rect(Stripe, 3.34f, 0.518f, length, 0.518f + px);

            // Aerofólio preto sobre o vidro traseiro, com o pé apoiado na tampa.
            p.Poly(Black, 0.03f, 1.065f, 0.04f, 1.10f, 0.32f, 1.11f, 0.32f, 1.075f);
            p.Rect(Black, 0.13f, 0.99f, 0.18f, 1.07f);
            p.Rect(BlackLight, 0.04f, 1.10f - px, 0.30f, 1.10f);

            // Ponteira dupla do escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.10f, 0.25f, 0.30f, 0.29f);
            p.Rect(Black, 0.10f, 0.25f, 0.10f + px, 0.29f);
        }
    }
}
