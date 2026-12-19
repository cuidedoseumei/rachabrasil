using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Voyageira GL: o Volkswagen Voyage GL de 2 portas de 1987, feito no Brasil. A forma foi traçada
    /// numa vista de lado sem perspectiva: porta-malas reto e comprido, coluna traseira inclinada, teto
    /// reto, para-brisa deitado e o capô baixo e comprido até o bico reto. Detalhes: para-choques pretos
    /// grandes envolvendo as pontas com o filete cinza, lanterna de duas cores na traseira, pisca âmbar
    /// na quina da frente, vidro lateral traseiro fixo grande, porta comprida com o quebra-vento,
    /// coluna do meio preta, retrovisor preto, maçaneta preta com a fechadura, tampa do tanque
    /// quadrada, o vinco do ombro de ponta a ponta, o friso preto na lateral e as rodas de aço com
    /// oito furos e a calotinha da VW, da vista de lado. Medidas: 2,36 m de entre-eixos e 1,37 m de
    /// altura; o comprimento ficou o do traçado, 3,95 m.
    /// </summary>
    internal static class VoyageiraGlArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 Bumper = new Color32(46, 48, 52, 255);
        private static readonly Color32 BumperStrip = new Color32(120, 124, 130, 255);
        private static readonly Color32 LampRed = new Color32(150, 22, 28, 255);
        private static readonly Color32 LampAmber = new Color32(236, 132, 30, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "voyageira_gl",
                inspiration = "Volkswagen Voyage GL 1.6 1987 (2 portas)",
                widthM = 1.60f,
                heightM = 1.37f,
                wheelbaseM = 2.36f,
                rearOverhangM = 0.855f,
                frontOverhangM = 0.734f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.VoyageSteelCap
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,855
            float front = p.FrontAxleX; // 3,215
            float length = front + 0.734f;
            float px = p.Pixel;

            // Lataria: porta-malas reto e comprido, coluna traseira inclinada, teto reto, para-brisa
            // deitado e o capô baixo até o bico reto.
            p.Poly(c.Base,
                0f, 0.467f, 0f, 0.552f, 0.04f, 0.56f, 0.035f, 0.65f, 0.033f, 0.81f, 0.058f, 0.883f,
                0.083f, 0.9f, 0.12f, 0.916f, 0.18f, 0.933f, 0.24f, 0.943f, 0.3f, 0.953f, 0.36f, 0.963f,
                0.42f, 0.973f, 0.48f, 0.98f, 0.54f, 0.986f, 0.57f, 0.992f, 0.6f, 1.007f, 0.66f, 1.057f,
                0.72f, 1.108f, 0.78f, 1.158f, 0.84f, 1.209f, 0.9f, 1.256f, 0.96f, 1.303f, 1.02f, 1.32f,
                1.08f, 1.34f, 1.14f, 1.347f, 1.2f, 1.35f, 1.32f, 1.36f, 1.5f, 1.363f, 1.62f, 1.367f,
                1.86f, 1.367f, 1.98f, 1.363f, 2.1f, 1.357f, 2.16f, 1.35f, 2.22f, 1.347f, 2.28f, 1.337f,
                2.34f, 1.31f, 2.4f, 1.262f, 2.46f, 1.222f, 2.52f, 1.178f, 2.58f, 1.138f, 2.64f, 1.094f,
                2.7f, 1.05f, 2.76f, 1.007f, 2.82f, 0.975f, 2.88f, 0.96f, 2.94f, 0.946f, 3f, 0.943f,
                3.12f, 0.933f, 3.24f, 0.922f, 3.36f, 0.909f, 3.48f, 0.892f, 3.6f, 0.875f, 3.72f, 0.852f,
                3.78f, 0.835f, 3.84f, 0.815f, 3.88f, 0.78f, 3.905f, 0.733f, 3.91f, 0.55f, 3.945f, 0.538f,
                3.945f, 0.417f, 3.883f, 0.333f, 3.833f, 0.283f, 3.533f, 0.267f, 3.4f, 0.24f,
                1f, 0.24f, 0.55f, 0.283f, 0.183f, 0.317f, 0.067f, 0.383f);
            p.SealBody();

            // Luz: faixa clara entre os vidros e o vinco do ombro, e a parte de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.775f, length, 0.93f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.45f);
            p.TopLight(c.Lighter, 0.95f);

            // Vinco do ombro de ponta a ponta.
            p.Line(c.Lighter, 0.13f, 0.778f, 3.86f, 0.728f);
            p.Line(c.Dark, 0.13f, 0.768f - px, 3.86f, 0.718f - px);

            // Moldura preta: vidro lateral traseiro fixo, coluna do meio e a janela da porta com o
            // quebra-vento.
            p.Poly(Black, 0.81f, 0.95f, 1.02f, 1.297f, 1.6f, 1.302f, 1.62f, 1.27f, 1.62f, 0.93f,
                0.85f, 0.935f);
            p.Poly(Black, 1.62f, 0.92f, 1.62f, 1.302f, 2.3f, 1.307f, 2.72f, 0.905f);
            p.Poly(Glass, 0.86f, 0.955f, 1.035f, 1.27f, 1.54f, 1.275f, 1.55f, 0.955f);
            p.Poly(Glass, 1.655f, 0.935f, 1.655f, 1.28f, 2.235f, 1.28f, 2.235f, 0.935f);
            p.Poly(Glass, 2.31f, 0.935f, 2.31f, 1.268f, 2.645f, 0.935f);
            p.Poly(GlassMid, 1.035f, 1.2f, 1.035f, 1.27f, 1.54f, 1.275f, 1.545f, 1.2f);
            p.Poly(GlassMid, 1.655f, 1.2f, 1.655f, 1.28f, 2.235f, 1.28f, 2.235f, 1.2f);
            p.Poly(GlassLight, 1.15f, 0.96f, 1.25f, 1.27f, 1.3f, 1.27f, 1.2f, 0.96f);
            p.Poly(GlassLight, 1.85f, 0.94f, 1.95f, 1.275f, 2f, 1.275f, 1.9f, 0.94f);
            p.Poly(GlassMid, 2.3f, 1.337f, 2.34f, 1.31f, 2.4f, 1.262f, 2.52f, 1.178f, 2.64f, 1.094f,
                2.76f, 1.007f, 2.8f, 0.985f, 2.75f, 0.982f, 2.55f, 1.14f, 2.32f, 1.318f); // para-brisa

            // Calha do teto, palheta do limpador e o vinco do capô.
            p.Line(c.Dark, 0.98f, 1.312f, 2.27f, 1.322f);
            p.Line(Black, 2.77f, 1f, 2.9f, 0.955f);
            p.Line(c.Lighter, 2.95f, 0.925f, 3.75f, 0.835f);

            // Retrovisor preto no canto do quebra-vento.
            p.Poly(Black, 2.47f, 0.92f, 2.47f, 1.03f, 2.6f, 1.035f, 2.64f, 0.97f, 2.64f, 0.92f);

            // Recortes da porta comprida.
            p.Line(c.Darker, 1.583f, 0.93f, 1.583f, 0.36f);
            p.Line(c.Darker, 1.583f, 0.36f, 1.61f, 0.317f);
            p.Rect(c.Darker, 1.61f, 0.317f, 2.79f, 0.317f + px);
            p.Line(c.Darker, 2.8f, 0.905f, 2.79f, 0.317f);

            // Maçaneta preta com a fechadura.
            p.Rect(Black, 1.63f, 0.822f, 1.84f, 0.845f);
            p.Rect(Chrome, 1.64f, 0.826f, 1.655f, 0.841f);

            // Tampa do tanque quadrada no para-lama traseiro.
            p.Rect(c.Darker, 0.442f, 0.62f, 0.597f, 0.737f);
            p.Rect(c.Light, 0.442f + px, 0.62f + px, 0.597f - px, 0.737f - px);

            // Friso preto na lateral, de uma caixa de roda à outra.
            p.Rect(Bumper, 1.18f, 0.45f, 2.88f, 0.495f);
            p.Rect(BumperStrip, 1.18f, 0.495f - px, 2.88f, 0.495f);

            // Soleira preta embaixo das portas.
            p.Rect(Black, 0.6f, 0.24f, 3.5f, 0.3f);

            // Para-choques pretos envolvendo as pontas, com o filete cinza.
            p.Poly(Bumper, 0f, 0.552f, 0.585f, 0.552f, 0.55f, 0.283f, 0.183f, 0.317f, 0.067f, 0.383f,
                0f, 0.467f);
            p.Rect(BumperStrip, 0f, 0.508f, 0.57f, 0.52f);
            p.Poly(Bumper, 3.5f, 0.538f, 3.945f, 0.538f, 3.945f, 0.417f, 3.883f, 0.333f, 3.833f, 0.283f,
                3.533f, 0.267f);
            p.Rect(BumperStrip, 3.52f, 0.495f, 3.945f, 0.508f);

            // Caixas de roda com a borda do para-lama.
            p.Ellipse(c.Dark, rear, 0.2875f, 0.40f, 0.40f);
            p.Ellipse(Well, rear, 0.2875f, 0.375f, 0.378f);
            p.Ellipse(c.Dark, front, 0.2875f, 0.40f, 0.40f);
            p.Ellipse(Well, front, 0.2875f, 0.375f, 0.378f);

            // Lanterna de duas cores na traseira.
            p.Poly(LampAmber, 0.033f, 0.808f, 0.108f, 0.808f, 0.12f, 0.737f, 0.033f, 0.737f);
            p.Poly(LampRed, 0.033f, 0.737f, 0.12f, 0.737f, 0.133f, 0.65f, 0.035f, 0.65f);
            p.Line(Chrome, 0.108f, 0.808f, 0.133f, 0.65f);

            // Pisca âmbar na quina da frente com a moldura cromada.
            p.Rect(Chrome, 3.825f, 0.595f, 3.91f, 0.74f);
            p.Poly(LampAmber, 3.84f, 0.725f, 3.905f, 0.73f, 3.905f, 0.605f, 3.84f, 0.61f);

            p.ClipToBody();
        }
    }
}
