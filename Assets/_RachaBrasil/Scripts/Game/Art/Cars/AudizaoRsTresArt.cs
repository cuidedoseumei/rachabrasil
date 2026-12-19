using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Audizão RS-Três: o Audi RS3 Sportback de 2022 (8Y), vendido no Brasil. A forma foi traçada numa
    /// vista de lado sem perspectiva: traseira curta com o aerofólio preto no fim do teto e o vidro
    /// traseiro deitado, teto comprido em arco, para-brisa deitado e o capô descendo até o bico. Detalhes:
    /// lanterna em ponta, para-choque traseiro com a saída de ar preta e o difusor, tampa do tanque, vidros
    /// escuros com a coluna do meio preta, retrovisor preto, maçanetas embutidas, a entrada de ar preta
    /// atrás da roda da frente, farol com o LED, a grade preta, a entrada de ar com a tela em colmeia, a
    /// saia preta e as rodas grafite de cinco pares de raios em V, da vista de lado. Medidas: 2,63 m de
    /// entre-eixos e 1,44 m de altura; o comprimento ficou o do traçado, 4,19 m.
    /// </summary>
    internal static class AudizaoRsTresArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 BlackLight = new Color32(70, 72, 80, 255);
        private static readonly Color32 LampRed = new Color32(186, 30, 34, 255);
        private static readonly Color32 LampDark = new Color32(70, 20, 24, 255);
        private static readonly Color32 LampLed = new Color32(230, 238, 246, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "audizao_rs_tres",
                inspiration = "Audi RS3 Sportback 2022 (8Y)",
                widthM = 1.85f,
                heightM = 1.44f,
                wheelbaseM = 2.631f,
                rearOverhangM = 0.749f,
                frontOverhangM = 0.809f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Rs3FiveV
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,749
            float front = p.FrontAxleX; // 3,380
            float length = front + 0.809f;
            float px = p.Pixel;

            // Lataria: traseira curta com o vidro deitado, teto comprido em arco, para-brisa deitado e o
            // capô descendo até o bico.
            p.Poly(c.Base,
                0.01f, 0.36f, 0.008f, 0.4f, 0.017f, 0.45f, 0.025f, 0.55f, 0.033f, 0.6f, 0.1f, 0.633f,
                0.125f, 0.767f, 0.11f, 0.833f, 0.113f, 0.917f, 0.13f, 0.95f, 0.18f, 1.015f, 0.24f, 1.044f,
                0.3f, 1.1f, 0.36f, 1.133f, 0.42f, 1.179f, 0.48f, 1.218f, 0.54f, 1.27f, 0.6f, 1.31f,
                0.7f, 1.36f, 0.78f, 1.395f, 0.9f, 1.41f, 1.02f, 1.417f, 1.2f, 1.417f, 1.32f, 1.427f,
                1.5f, 1.434f, 1.62f, 1.438f, 1.74f, 1.438f, 1.86f, 1.434f, 1.98f, 1.427f, 2.1f, 1.417f,
                2.22f, 1.399f, 2.34f, 1.371f, 2.4f, 1.349f, 2.46f, 1.324f, 2.52f, 1.296f, 2.58f, 1.264f,
                2.64f, 1.236f, 2.7f, 1.204f, 2.76f, 1.168f, 2.82f, 1.136f, 2.88f, 1.101f, 2.94f, 1.062f,
                3f, 1.026f, 3.06f, 1.015f, 3.18f, 1.005f, 3.3f, 0.991f, 3.42f, 0.976f, 3.54f, 0.955f,
                3.66f, 0.934f, 3.78f, 0.902f, 3.9f, 0.859f, 3.96f, 0.834f, 4.02f, 0.799f, 4.075f, 0.758f,
                4.12f, 0.72f, 4.16f, 0.67f, 4.183f, 0.6f, 4.185f, 0.45f, 4.18f, 0.3f, 4.19f, 0.25f,
                4.133f, 0.217f, 3.9f, 0.2f, 3f, 0.2f, 1.2f, 0.21f, 0.383f, 0.233f, 0.233f, 0.25f,
                0.1f, 0.267f, 0.033f, 0.317f);
            p.SealBody();

            // Luz: faixa clara abaixo dos vidros, a parte de baixo escurecendo e o vinco do ombro.
            p.Rect(c.Light, 0f, 0.9f, length, 1.02f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.55f);
            p.TopLight(c.Lighter, 1.03f);
            p.Line(c.Lighter, 0.4f, 0.96f, 3.05f, 0.95f);

            // Vidro traseiro deitado, visto de lado como uma faixa sob o aerofólio.
            p.Poly(Glass, 0.25f, 1.06f, 0.36f, 1.133f, 0.48f, 1.218f, 0.58f, 1.29f, 0.58f, 1.26f,
                0.45f, 1.17f, 0.3f, 1.07f);

            // Moldura preta dos vidros: o vidro fixo da coluna, a porta de trás, a coluna do meio e a
            // porta da frente até o para-brisa.
            p.Poly(Black, 0.717f, 1.05f, 0.967f, 1.3f, 1f, 1.367f, 1.867f, 1.375f, 2.367f, 1.35f,
                2.6f, 1.29f, 2.8f, 1.16f, 3.017f, 1.017f, 2.4f, 1.025f, 1.5f, 1.025f, 0.9f, 1.035f);
            p.Poly(Glass, 0.8f, 1.06f, 0.99f, 1.26f, 1.02f, 1.33f, 1.15f, 1.335f, 1.15f, 1.05f);
            p.Poly(Glass, 1.2f, 1.05f, 1.2f, 1.33f, 1.683f, 1.34f, 1.683f, 1.05f);
            p.Poly(Glass, 1.883f, 1.04f, 1.883f, 1.34f, 2.3f, 1.33f, 2.55f, 1.27f, 2.75f, 1.15f,
                2.94f, 1.035f);
            p.Poly(GlassLight, 1.25f, 1.07f, 1.25f, 1.29f, 1.64f, 1.3f, 1.64f, 1.07f);
            p.Poly(GlassLight, 1.93f, 1.06f, 1.93f, 1.29f, 2.3f, 1.28f, 2.46f, 1.24f, 2.46f, 1.06f);
            p.Poly(GlassMid, 2.367f, 1.35f, 2.52f, 1.296f, 2.64f, 1.236f, 2.76f, 1.168f, 2.88f, 1.101f,
                3f, 1.026f, 2.95f, 1.03f, 2.75f, 1.16f, 2.5f, 1.3f); // para-brisa

            // Grade no pé do para-brisa e a emenda do capô.
            p.Poly(Black, 2.98f, 1f, 3.02f, 1.02f, 3.1f, 1.012f, 3.1f, 0.995f);
            p.Line(c.Darker, 3.05f, 0.985f, 3.733f, 0.817f);
            p.Line(c.Darker, 3.4f, 0.867f, 3.717f, 0.8f);

            // Retrovisor preto.
            p.Poly(Black, 2.53f, 0.97f, 2.52f, 1.12f, 2.55f, 1.18f, 2.6f, 1.197f, 2.7f, 1.133f,
                2.708f, 1.03f, 2.65f, 0.967f, 2.633f, 0.933f, 2.6f, 0.933f);
            p.Rect(BlackLight, 2.56f, 1.17f, 2.66f, 1.18f);

            // Recortes das portas: a de trás contornando a caixa de roda e a da frente.
            p.Line(c.Darker, 0.9f, 1.017f, 0.967f, 0.75f);
            p.Line(c.Darker, 0.967f, 0.75f, 1.117f, 0.5f);
            p.Line(c.Darker, 1.117f, 0.5f, 1.233f, 0.333f);
            p.Line(c.Darker, 1.233f, 0.333f, 1.3f, 0.3f);
            p.Rect(c.Darker, 1.3f, 0.3f, 2.91f, 0.3f + px);
            p.Line(c.Darker, 1.825f, 1.02f, 1.825f, 0.3f);
            p.Line(c.Darker, 2.9f, 0.983f, 2.933f, 0.867f);
            p.Line(c.Darker, 2.933f, 0.867f, 2.925f, 0.533f);
            p.Line(c.Darker, 2.925f, 0.533f, 2.908f, 0.3f);

            // Maçanetas embutidas.
            p.Ellipse(c.Darker, 1.07f, 0.892f, 0.11f, 0.026f);
            p.Ellipse(c.Lighter, 1.07f, 0.897f, 0.10f, 0.014f);
            p.Ellipse(c.Darker, 1.987f, 0.871f, 0.11f, 0.026f);
            p.Ellipse(c.Lighter, 1.987f, 0.876f, 0.10f, 0.014f);

            // Tampa do tanque no para-lama traseiro.
            p.Rect(c.Darker, 0.533f, 0.86f, 0.773f, 0.99f);
            p.Rect(c.Light, 0.533f + px, 0.86f + px, 0.773f - px, 0.99f - px);

            // Vinco do para-choque traseiro saindo da lanterna.
            p.Line(c.Darker, 0.233f, 0.783f, 0.3f, 0.66f);
            p.Line(c.Darker, 0.3f, 0.66f, 0.42f, 0.62f);

            // Saída de ar preta no para-choque traseiro e o difusor embaixo.
            p.Poly(Black, 0.033f, 0.592f, 0.2f, 0.57f, 0.225f, 0.45f, 0.2f, 0.367f, 0.06f, 0.4f,
                0.025f, 0.5f);
            p.Line(BlackLight, 0.06f, 0.52f, 0.19f, 0.5f);
            p.Line(BlackLight, 0.06f, 0.46f, 0.19f, 0.44f);
            p.Poly(Black, 0.01f, 0.36f, 0.033f, 0.317f, 0.1f, 0.267f, 0.233f, 0.25f, 0.383f, 0.233f,
                0.4f, 0.27f, 0.12f, 0.3f, 0.03f, 0.37f);

            // Entrada de ar preta atrás da roda da frente.
            p.Poly(Black, 2.967f, 0.65f, 3.042f, 0.617f, 2.958f, 0.367f, 2.917f, 0.367f, 2.92f, 0.55f);
            p.Line(BlackLight, 2.94f, 0.56f, 3f, 0.55f);
            p.Line(BlackLight, 2.93f, 0.47f, 2.975f, 0.46f);

            // Saia preta.
            p.Rect(Black, 1.2f, 0.21f, 3f, 0.262f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.327f, 0.385f, 0.375f);
            p.Ellipse(Well, front, 0.327f, 0.385f, 0.375f);

            // Lanterna em ponta.
            p.Poly(LampDark, 0.113f, 0.917f, 0.408f, 0.892f, 0.3f, 0.8f, 0.233f, 0.783f, 0.133f, 0.8f);
            p.Poly(LampRed, 0.12f, 0.905f, 0.38f, 0.888f, 0.3f, 0.82f, 0.12f, 0.83f);

            // Farol com o LED em cima, a grade preta, a entrada de ar com a tela em colmeia e o lábio.
            p.Poly(Black, 3.725f, 0.783f, 4.075f, 0.758f, 4f, 0.64f, 3.983f, 0.617f, 3.9f, 0.625f,
                3.833f, 0.7f);
            p.Line(LampLed, 3.74f, 0.775f, 4.06f, 0.752f);
            p.Line(LampLed, 3.86f, 0.68f, 3.97f, 0.64f);
            p.Poly(Black, 4.075f, 0.758f, 4.12f, 0.72f, 4.16f, 0.67f, 4.183f, 0.6f, 4.185f, 0.45f,
                4.18f, 0.3f, 4.15f, 0.3f, 4.15f, 0.6f, 4.067f, 0.72f);
            p.Poly(Black, 3.9f, 0.533f, 4.1f, 0.533f, 4.1f, 0.267f, 3.95f, 0.267f, 3.9f, 0.36f);
            p.Line(BlackLight, 3.93f, 0.48f, 4.07f, 0.48f);
            p.Line(BlackLight, 3.93f, 0.4f, 4.07f, 0.4f);
            p.Line(BlackLight, 3.95f, 0.32f, 4.07f, 0.32f);
            p.Poly(Black, 4.1f, 0.283f, 4.19f, 0.25f, 4.133f, 0.217f, 3.9f, 0.2f, 3.9f, 0.225f);

            p.ClipToBody();

            // Aerofólio preto no fim do teto.
            p.Poly(Black, 0.517f, 1.36f, 0.53f, 1.39f, 0.62f, 1.405f, 0.783f, 1.43f, 0.8f, 1.405f,
                0.7f, 1.37f, 0.58f, 1.33f);
        }
    }
}
