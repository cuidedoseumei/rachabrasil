using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Chevettão Tubarão: sedã compacto de duas portas de 1974, o da frente inclinada ("tubarão").
    /// A forma foi traçada numa vista de lado sem perspectiva: traseira curta e reta, porta-malas
    /// subindo de leve, vidro traseiro deitado, teto comprido, vidro lateral traseiro grande, porta
    /// comprida e o capô caindo até o bico, e as rodas de aço com calota. Frisos, vincos, garras e lanternas
    /// seguem as fotos de um Chevette 1974 nacional (a imagem trazia uma grade de ventilação na coluna
    /// e um pisca redondo no para-lama que as fotos não mostram).
    /// Medidas da ficha: 2,39 m de entre-eixos e 1,32 m de altura; o comprimento ficou o do traçado,
    /// 4,02 m.
    /// </summary>
    internal static class ChevettaoTubaraoArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 240, 244, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 LampRed = new Color32(176, 24, 26, 255);
        private static readonly Color32 LampAmber = new Color32(240, 150, 40, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "chevettao_tubarao",
                inspiration = "Chevrolet Chevette 1974 (frente \"Tubarão\")",
                widthM = 1.57f,
                heightM = 1.324f,
                wheelbaseM = 2.39f,
                rearOverhangM = 0.985f,
                frontOverhangM = 0.646f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.ChevetteSteelCap
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,985
            float front = p.FrontAxleX; // 3,375
            float length = front + 0.646f;
            float px = p.Pixel;

            // Lataria: traseira curta, porta-malas subindo de leve, vidro traseiro deitado, teto comprido,
            // para-brisa, capô caindo até o bico e a saia dianteira recuando por baixo.
            p.Poly(c.Base,
                0.14f, 0.337f, 0.108f, 0.41f, 0.07f, 0.482f, 0.06f, 0.578f, 0.058f, 0.675f, 0.062f, 0.762f,
                0.075f, 0.79f, 0.102f, 0.807f, 0.154f, 0.828f, 0.205f, 0.843f, 0.257f, 0.857f, 0.308f, 0.868f,
                0.359f, 0.878f, 0.411f, 0.885f, 0.462f, 0.896f, 0.514f, 0.903f, 0.565f, 0.914f, 0.642f, 0.924f,
                0.719f, 0.98f, 0.771f, 1.02f, 0.822f, 1.062f, 0.874f, 1.105f, 0.925f, 1.143f, 0.977f, 1.179f,
                1.028f, 1.218f, 1.079f, 1.253f, 1.131f, 1.272f, 1.182f, 1.282f, 1.285f, 1.299f, 1.388f, 1.31f,
                1.542f, 1.317f, 1.8f, 1.325f, 2.005f, 1.321f, 2.108f, 1.314f, 2.211f, 1.306f, 2.262f, 1.299f,
                2.314f, 1.289f, 2.365f, 1.253f, 2.416f, 1.226f, 2.468f, 1.19f, 2.519f, 1.152f, 2.571f, 1.113f,
                2.622f, 1.075f, 2.673f, 1.034f, 2.725f, 0.995f, 2.776f, 0.954f, 2.85f, 0.901f, 3.017f, 0.892f,
                3.188f, 0.882f, 3.342f, 0.868f, 3.496f, 0.85f, 3.599f, 0.839f, 3.702f, 0.817f, 3.805f, 0.796f,
                3.856f, 0.779f, 3.908f, 0.758f, 3.94f, 0.737f, 3.958f, 0.709f, 3.966f, 0.675f, 3.96f, 0.578f,
                3.945f, 0.482f, 3.92f, 0.415f, 3.86f, 0.347f, 3.805f, 0.308f, 3.77f, 0.26f,
                3.05f, 0.227f, 1.33f, 0.227f, 0.63f, 0.28f, 0.25f, 0.289f);
            p.SealBody();

            // Luz: o ombro acima do vinco pega o céu, a parte de baixo entra para dentro e escurece.
            p.Rect(c.Light, 0f, 0.728f, length, 0.872f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.434f);
            p.Rect(c.Dark, 0f, 0f, length, 0.308f);
            p.Rect(c.Light, 1.13f, 1.253f, 2.34f, 1.35f); // teto
            p.TopLight(c.Lighter, 0.771f);

            // Os dois vincos que correm o carro inteiro: o de cima na altura da maçaneta, o de baixo no
            // meio da porta.
            p.Rect(c.Lighter, 0.07f, 0.8f - px, 3.95f, 0.8f);
            p.Rect(c.Dark, 0.07f, 0.728f - px, 3.95f, 0.728f);

            // Vidro traseiro e para-brisa aparecem de lado como uma fatia junto ao contorno.
            p.Poly(GlassMid, 0.665f, 0.927f, 1.065f, 1.239f, 1.105f, 1.244f, 0.715f, 0.924f);
            p.Line(Chrome, 0.645f, 0.924f, 1.07f, 1.248f);
            p.Poly(GlassMid, 2.835f, 0.906f, 2.36f, 1.263f, 2.33f, 1.263f, 2.79f, 0.906f);

            // Vidro lateral traseiro grande e vidro da porta, com moldura de borracha.
            p.Poly(Black, 1.005f, 0.872f, 1.005f, 0.906f, 1.27f, 1.239f, 1.682f, 1.239f, 1.682f, 0.872f);
            p.Poly(Glass, 1.03f, 0.882f, 1.03f, 0.906f, 1.285f, 1.224f, 1.668f, 1.224f, 1.668f, 0.882f);
            p.Poly(Black, 1.72f, 0.872f, 1.72f, 1.239f, 2.34f, 1.239f, 2.66f, 0.872f);
            p.Poly(Glass, 1.735f, 0.882f, 1.735f, 1.224f, 2.33f, 1.224f, 2.64f, 0.882f);
            // Reflexos.
            p.Poly(GlassMid, 1.17f, 1.08f, 1.285f, 1.224f, 1.668f, 1.224f, 1.668f, 1.08f);
            p.Poly(GlassMid, 1.735f, 1.08f, 1.735f, 1.224f, 2.33f, 1.224f, 2.45f, 1.08f);
            p.Poly(GlassLight, 1.36f, 0.882f, 1.5f, 1.224f, 1.56f, 1.224f, 1.42f, 0.882f);
            p.Poly(GlassLight, 2f, 0.882f, 2.16f, 1.224f, 2.22f, 1.224f, 2.06f, 0.882f);

            // Friso cromado na base dos vidros e calha do teto.
            p.Rect(Chrome, 1.0f, 0.872f - px, 2.67f, 0.872f);
            p.Rect(c.Dark, 1.15f, 1.253f, 2.33f, 1.253f + px);

            // Recortes da porta e maçaneta com a fechadura.
            p.Rect(c.Darker, 1.692f, 0.289f, 1.692f + px, 0.872f);
            p.Line(c.Darker, 2.767f, 0.884f, 2.825f, 0.755f);
            p.Line(c.Darker, 2.825f, 0.755f, 2.833f, 0.562f);
            p.Line(c.Darker, 2.833f, 0.562f, 2.808f, 0.289f);
            p.Rect(c.Darker, 1.692f, 0.289f, 2.808f, 0.289f + px);
            p.Rect(Chrome, 1.767f, 0.768f, 1.90f, 0.8f);
            p.Rect(c.Dark, 1.767f, 0.768f - px, 1.90f, 0.768f);
            p.Rect(Chrome, 1.925f, 0.776f, 1.925f + px, 0.776f + px);

            // Retrovisor cromado quadrado na porta, junto do vidro.
            p.Rect(Chrome, 2.555f, 0.829f, 2.575f, 0.872f);
            p.Rect(Chrome, 2.50f, 0.872f, 2.60f, 0.94f);
            p.Rect(ChromeLight, 2.50f, 0.94f - px, 2.60f, 0.94f);

            // Friso cromado da soleira.
            p.Rect(Chrome, 1.36f, 0.265f, 3.0f, 0.284f);

            // Caixas de roda com o filete cromado na borda.
            float trim = Mathf.Max(0.02f, px);
            p.Ellipse(Chrome, rear, 0.289f, 0.355f + trim, 0.325f + trim);
            p.Ellipse(Chrome, front, 0.289f, 0.365f + trim, 0.325f + trim);
            p.Ellipse(Well, rear, 0.289f, 0.355f, 0.325f);
            p.Ellipse(Well, front, 0.289f, 0.365f, 0.325f);

            // Lanterna traseira e farol redondo vistos de canto; pisca âmbar embaixo do para-choque.
            p.Rect(LampRed, 0.058f, 0.617f, 0.08f, 0.704f);
            p.Rect(Chrome, 3.945f, 0.569f, 3.966f, 0.675f);
            p.Rect(LampAmber, 3.92f, 0.376f, 3.945f, 0.415f);

            p.ClipToBody();

            // Para-choques de lâmina cromada que dobram os cantos; garra vertical na frente.
            p.Poly(Chrome, 0f, 0.487f, 0f, 0.564f, 0.17f, 0.569f, 0.2f, 0.545f, 0.2f, 0.506f, 0.17f, 0.482f);
            p.Line(ChromeLight, 0.0f, 0.559f, 0.17f, 0.564f);
            p.Line(ChromeDark, 0.0f, 0.487f, 0.17f, 0.482f);

            p.Poly(Chrome, 3.83f, 0.439f, 3.83f, 0.525f, 3.99f, 0.538f, 4f, 0.434f);
            p.Line(ChromeLight, 3.83f, 0.525f, 3.99f, 0.535f);
            p.Line(ChromeDark, 3.83f, 0.439f, 4.0f, 0.434f);
            p.Rect(Chrome, length - 0.035f, 0.376f, length, 0.598f);
            p.Rect(ChromeLight, length - 0.035f, 0.376f, length - 0.035f + px, 0.598f);

            // Ponteira do escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.137f, 0.299f, 0.283f, 0.337f);
            p.Rect(Black, 0.137f, 0.299f, 0.137f + px, 0.337f);
        }
    }
}
