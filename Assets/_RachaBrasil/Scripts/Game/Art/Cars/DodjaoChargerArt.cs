using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Dodjão Charger: o cupê R/T de 1975 sobre a carroceria do Dart, com teto de vinil preto,
    /// colunas traseiras compridas e a faixa preta correndo a lateral. A lataria foi traçada numa
    /// vista de lado sem perspectiva (traseira reta, porta-malas comprido, capô enorme com as tomadas
    /// de ar, para-choques que dobram os cantos, caixas de roda com friso); a imagem trouxe a coluna
    /// traseira curta do Dart, então o teto de vinil, a coluna comprida até o porta-malas, o vidro
    /// lateral traseiro pequeno, a faixa, a tampa do tanque e o letreiro seguem a foto de um Charger
    /// R/T nacional.
    /// Medidas da ficha de fábrica: 2,82 m de entre-eixos e 1,31 m de altura; o comprimento ficou o
    /// do traçado, 4,91 m.
    /// </summary>
    internal static class DodjaoChargerArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 240, 244, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 Vinyl = new Color32(30, 30, 34, 255);
        private static readonly Color32 VinylLight = new Color32(58, 58, 66, 255);
        private static readonly Color32 LampRed = new Color32(166, 20, 24, 255);
        private static readonly Color32 LampAmber = new Color32(240, 150, 40, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "dodjao_charger",
                inspiration = "Dodge Charger R/T 1975 (nacional, base Dart)",
                widthM = 1.86f,
                heightM = 1.31f,
                wheelbaseM = 2.82f,
                rearOverhangM = 1.238f,
                frontOverhangM = 0.849f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.ChargerSteel
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 1,238
            float front = p.FrontAxleX; // 4,058
            float length = front + 0.849f;
            float px = p.Pixel;

            // Lataria: traseira reta, porta-malas comprido, coluna traseira caindo até ele, teto baixo,
            // para-brisa deitado e o capô enorme e reto até a frente.
            p.Poly(c.Base,
                0.02f, 0.548f, 0.018f, 0.73f, 0.025f, 0.785f, 0.045f, 0.811f, 0.108f, 0.84f, 0.163f, 0.855f,
                0.217f, 0.867f, 0.272f, 0.882f, 0.326f, 0.89f, 0.38f, 0.897f, 0.435f, 0.901f, 0.489f, 0.906f,
                0.543f, 0.909f, 0.606f, 0.913f,
                0.8f, 0.962f, 0.995f, 1.019f, 1.19f, 1.079f, 1.384f, 1.144f, 1.578f, 1.211f, 1.773f, 1.261f,
                1.9f, 1.294f, 2.094f, 1.308f, 2.4f, 1.31f, 2.61f, 1.307f, 2.774f, 1.303f, 2.828f, 1.299f,
                2.882f, 1.291f, 2.937f, 1.284f, 2.991f, 1.261f, 3.045f, 1.211f, 3.1f, 1.169f, 3.154f, 1.127f,
                3.209f, 1.081f, 3.263f, 1.039f, 3.317f, 0.993f, 3.35f, 0.95f, 3.4f, 0.931f, 3.481f, 0.929f,
                3.644f, 0.925f, 3.7f, 0.932f, 3.807f, 0.929f, 3.916f, 0.925f, 4.025f, 0.92f, 4.133f, 0.913f,
                4.242f, 0.906f, 4.296f, 0.89f, 4.405f, 0.878f, 4.514f, 0.855f, 4.623f, 0.84f, 4.677f, 0.822f,
                4.732f, 0.806f, 4.786f, 0.783f, 4.84f, 0.756f, 4.88f, 0.721f, 4.895f, 0.639f, 4.895f, 0.53f,
                4.88f, 0.457f, 4.83f, 0.393f, 4.75f, 0.338f, 4.6f, 0.31f, 4.436f, 0.299f,
                3.6f, 0.265f, 1.6f, 0.265f, 0.76f, 0.326f, 0.45f, 0.338f, 0.2f, 0.374f, 0.12f, 0.402f,
                0.05f, 0.457f);
            p.SealBody();

            // Luz: o ombro reto pega o céu, a lateral escurece para baixo.
            p.Rect(c.Light, 0f, 0.785f, length, 0.913f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.475f);
            p.Rect(c.Dark, 0f, 0f, length, 0.347f);
            p.TopLight(c.Lighter, 0.694f);
            p.Line(c.Lighter, 0.05f, 0.872f, 4.86f, 0.872f); // vinco do ombro

            // Faixa preta lateral, caindo de leve da traseira para a frente.
            p.Poly(Black, 0.02f, 0.689f, 0.02f, 0.721f, 4.89f, 0.656f, 4.89f, 0.624f);

            // Teto de vinil preto: cobre o teto e a coluna traseira inteira até o porta-malas.
            p.Poly(Vinyl, 0.606f, 0.913f, 0.8f, 0.962f, 0.995f, 1.019f, 1.19f, 1.079f, 1.384f, 1.144f,
                1.578f, 1.211f, 1.773f, 1.261f, 1.9f, 1.294f, 2.094f, 1.308f, 2.4f, 1.31f, 2.61f, 1.307f,
                2.774f, 1.303f, 2.828f, 1.299f, 2.882f, 1.291f, 2.937f, 1.284f, 2.96f, 1.269f, 2.92f, 1.255f,
                2.21f, 1.255f, 2.1f, 1.242f, 1.93f, 1.15f, 1.77f, 1.041f, 1.578f, 0.913f);
            p.Line(VinylLight, 0.75f, 0.94f, 1.85f, 1.242f);
            p.Line(VinylLight, 2.0f, 1.301f, 2.85f, 1.296f);
            p.Rect(Chrome, 0.606f, 0.913f, 1.578f, 0.913f + px); // friso na borda do vinil

            // Vidros laterais sem coluna do meio: o traseiro pequeno junto à coluna e o da porta, com
            // quebra-vento.
            p.Poly(Chrome, 1.578f, 0.913f, 1.77f, 1.041f, 1.93f, 1.15f, 2.1f, 1.242f, 2.21f, 1.255f,
                2.92f, 1.255f, 3.3f, 0.913f);
            p.Poly(Glass, 1.625f, 0.927f, 1.79f, 1.036f, 1.945f, 1.139f, 2.105f, 1.226f, 2.21f, 1.239f,
                2.905f, 1.239f, 3.26f, 0.927f);
            p.Poly(GlassMid, 1.92f, 1.123f, 1.945f, 1.139f, 2.105f, 1.226f, 2.21f, 1.239f, 2.905f, 1.239f,
                3.03f, 1.123f);
            p.Poly(GlassLight, 2.5f, 0.927f, 2.62f, 1.239f, 2.68f, 1.239f, 2.56f, 0.927f);
            p.Poly(GlassLight, 1.86f, 0.94f, 1.93f, 1.096f, 1.97f, 1.105f, 1.9f, 0.94f);
            p.Rect(Chrome, 2.16f, 0.913f, 2.20f, 1.255f);  // encontro dos dois vidros
            p.Rect(Chrome, 2.88f, 0.913f, 2.88f + px, 1.242f); // quebra-vento
            p.Poly(GlassMid, 3.33f, 0.94f, 2.975f, 1.269f, 2.935f, 1.269f, 3.28f, 0.94f); // para-brisa
            p.Rect(Chrome, 1.578f, 0.913f, 3.30f, 0.913f + px); // friso da cintura

            // Recortes da porta e maçaneta.
            p.Rect(c.Darker, 2.123f, 0.329f, 2.123f + px, 0.913f);
            p.Line(c.Darker, 3.40f, 0.908f, 3.426f, 0.73f);
            p.Line(c.Darker, 3.426f, 0.73f, 3.418f, 0.408f);
            p.Line(c.Darker, 3.418f, 0.408f, 3.356f, 0.274f);
            p.Rect(Chrome, 2.158f, 0.792f, 2.342f, 0.813f);
            p.Rect(c.Dark, 2.158f, 0.792f - px, 2.342f, 0.792f);

            // Tampa do tanque redonda na coluna e letreiro "Charger R/T" sobre a faixa.
            p.Ellipse(ChromeDark, 0.83f, 0.794f, 0.045f, 0.045f);
            p.Ellipse(Chrome, 0.83f, 0.794f, 0.032f, 0.032f);
            p.Rect(Chrome, 1.55f, 0.73f, 1.85f, 0.744f);

            // Tomadas de ar do capô.
            p.Line(ChromeDark, 3.82f, 0.904f, 4.42f, 0.867f);
            p.Line(Black, 3.84f, 0.89f, 4.40f, 0.855f);

            // Friso cromado da soleira entre as rodas.
            p.Rect(Chrome, 1.65f, 0.274f, 3.62f, 0.297f);

            // Caixas de roda com friso cromado na borda.
            float trim = Mathf.Max(0.022f, px);
            p.Ellipse(Chrome, rear, 0.31f, 0.40f + trim, 0.345f + trim);
            p.Ellipse(Chrome, front, 0.31f, 0.38f + trim, 0.345f + trim);
            p.Ellipse(Well, rear, 0.31f, 0.40f, 0.345f);
            p.Ellipse(Well, front, 0.31f, 0.38f, 0.345f);

            // Lanternas laterais: vermelha atrás, âmbar na frente; a grade vista de canto.
            p.Rect(LampRed, 0.29f, 0.466f, 0.39f, 0.493f);
            p.Rect(LampAmber, 4.535f, 0.43f, 4.64f, 0.457f);
            p.Rect(Chrome, 4.88f, 0.548f, 4.895f, 0.73f);

            p.ClipToBody();

            // Retrovisor cromado na porta.
            p.Rect(Chrome, 2.87f, 0.876f, 2.90f, 0.913f);
            p.Rect(Chrome, 2.82f, 0.913f, 2.94f, 0.986f);
            p.Rect(ChromeLight, 2.83f, 0.968f, 2.93f, 0.981f);

            // Para-choques cromados que dobram os cantos.
            p.Poly(Chrome, 0f, 0.561f, 0.07f, 0.548f, 0.2f, 0.393f, 0.18f, 0.374f, 0.02f, 0.383f, 0f, 0.42f);
            p.Line(ChromeLight, 0.0f, 0.557f, 0.07f, 0.543f);
            p.Poly(Chrome, 4.83f, 0.52f, 4.906f, 0.493f, 4.906f, 0.438f, 4.75f, 0.32f, 4.7f, 0.329f,
                4.72f, 0.411f);
            p.Line(ChromeLight, 4.83f, 0.516f, 4.90f, 0.49f);

            // Ponteira do escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.18f, 0.329f, 0.485f, 0.361f);
            p.Rect(Black, 0.18f, 0.329f, 0.18f + px, 0.361f);
        }
    }
}
