using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Karmanguinha TC: o Volkswagen Karmann-Ghia TC de 1972, o fastback feito no Brasil sobre a
    /// mecânica do Fusca 1600. A forma foi traçada numa vista de lado sem perspectiva: traseira
    /// arredondada descendo do teto comprido, vidro traseiro deitado, teto em arco, para-brisa
    /// inclinado e o capô baixo caindo até o bico redondo. Detalhes: o para-lama traseiro saltado com
    /// a dobra que desce até a soleira, as aletas na coluna atrás do vidro lateral fixo, as fendas da
    /// tampa do motor, a porta comprida com a moldura cromada da janela, a maçaneta e o retrovisor
    /// redondo cromados, os dois frisos cromados embaixo das portas, o emblema oval atrás da roda da
    /// frente, a lanterna vermelha com moldura cromada, o farol redondo, o pisca âmbar em cima do
    /// para-choque, os para-choques cromados com as garras, o escapamento e as rodas de aço com dez
    /// furos compridos e a calota de cúpula da VW, da vista de lado. Medidas: 2,40 m de entre-eixos e
    /// 1,325 m de altura; o comprimento ficou o do traçado, 4,01 m.
    /// </summary>
    internal static class KarmanguinhaTcArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 238, 242, 255);
        private static readonly Color32 ChromeDark = new Color32(104, 108, 116, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 LampRed = new Color32(150, 22, 28, 255);
        private static readonly Color32 LampAmber = new Color32(236, 132, 30, 255);
        private static readonly Color32 HeadLamp = new Color32(214, 220, 226, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "karmanguinha_tc",
                inspiration = "Volkswagen Karmann-Ghia TC 1600 1972",
                widthM = 1.62f,
                heightM = 1.325f,
                wheelbaseM = 2.40f,
                rearOverhangM = 0.892f,
                frontOverhangM = 0.719f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.KarmannSteelDome
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,892
            float front = p.FrontAxleX; // 3,292
            float length = front + 0.719f;
            float px = p.Pixel;

            // Lataria: traseira arredondada, vidro traseiro deitado, teto em arco, para-brisa inclinado,
            // capô baixo até o bico redondo; os para-choques com as garras e o escapamento entram no
            // contorno.
            p.Poly(c.Base,
                0.3f, 0.271f, 0.2f, 0.29f, 0.2f, 0.303f, 0.083f, 0.303f, 0.083f, 0.337f, 0.1f, 0.349f,
                0.008f, 0.351f, 0.008f, 0.505f, 0.03f, 0.531f, 0.1f, 0.531f, 0.1f, 0.612f, 0.104f, 0.67f,
                0.118f, 0.709f, 0.135f, 0.739f, 0.198f, 0.768f, 0.247f, 0.797f, 0.3f, 0.826f, 0.347f, 0.856f,
                0.413f, 0.885f, 0.476f, 0.914f, 0.531f, 0.943f, 0.594f, 0.973f, 0.653f, 1.002f, 0.74f, 1.037f,
                0.86f, 1.091f, 0.98f, 1.142f, 1.1f, 1.19f, 1.22f, 1.237f, 1.34f, 1.271f, 1.46f, 1.291f,
                1.58f, 1.305f, 1.7f, 1.315f, 1.82f, 1.322f, 1.94f, 1.325f, 2.06f, 1.322f, 2.18f, 1.315f,
                2.24f, 1.308f, 2.3f, 1.298f, 2.36f, 1.275f, 2.42f, 1.23f, 2.48f, 1.186f, 2.54f, 1.139f,
                2.6f, 1.094f, 2.66f, 1.048f, 2.72f, 0.992f, 2.76f, 0.961f, 2.82f, 0.955f, 2.88f, 0.943f,
                2.94f, 0.929f, 3f, 0.919f, 3.12f, 0.909f, 3.24f, 0.895f, 3.36f, 0.882f, 3.48f, 0.877f,
                3.54f, 0.868f, 3.6f, 0.855f, 3.66f, 0.838f, 3.72f, 0.818f, 3.78f, 0.792f, 3.84f, 0.77f,
                3.88f, 0.753f, 3.906f, 0.739f, 3.92f, 0.709f, 3.931f, 0.67f, 3.925f, 0.612f, 3.912f, 0.573f,
                3.9f, 0.534f, 3.96f, 0.522f, 4.011f, 0.514f, 4.007f, 0.368f, 3.91f, 0.351f, 3.91f, 0.31f,
                3.84f, 0.31f, 3.84f, 0.353f, 3.75f, 0.319f, 3.7f, 0.287f, 3.6f, 0.28f, 3.5f, 0.271f,
                2.95f, 0.23f, 1.45f, 0.23f, 1.3f, 0.251f, 1.2f, 0.271f);
            p.SealBody();

            // Luz: faixa clara no ombro, abaixo das janelas, e a parte de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.807f, length, 0.909f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.446f);
            p.TopLight(c.Lighter, 0.953f);

            // Para-lama traseiro saltado: a borda de cima vem da traseira e a dobra desce até a soleira.
            p.Line(c.Lighter, 0.25f, 0.748f, 0.5f, 0.817f);
            p.Line(c.Lighter, 0.5f, 0.817f, 0.7f, 0.856f);
            p.Line(c.Lighter, 0.7f, 0.856f, 0.95f, 0.846f);
            p.Line(c.Lighter, 0.95f, 0.846f, 1.2f, 0.79f);
            p.Line(c.Lighter, 1.2f, 0.79f, 1.32f, 0.739f);
            p.Line(c.Lighter, 1.32f, 0.739f, 1.4f, 0.677f);
            p.Line(c.Lighter, 1.4f, 0.677f, 1.46f, 0.592f);
            p.Line(c.Lighter, 1.46f, 0.592f, 1.5f, 0.514f);
            p.Line(c.Lighter, 1.5f, 0.514f, 1.56f, 0.466f);
            p.Line(c.Lighter, 1.56f, 0.466f, 1.7f, 0.449f);
            p.Line(c.Dark, 1.42f, 0.677f, 1.48f, 0.592f);
            p.Line(c.Dark, 1.48f, 0.592f, 1.52f, 0.514f);
            p.Line(c.Dark, 1.52f, 0.514f, 1.58f, 0.47f);

            // Brilho do para-lama da frente, do retrovisor até o bico.
            p.Line(c.Lighter, 2.6f, 0.867f, 3.2f, 0.836f);
            p.Line(c.Lighter, 3.2f, 0.836f, 3.8f, 0.753f);

            // Vidro traseiro deitado acompanhando o teto, com o friso cromado do teto até a porta.
            p.Poly(GlassMid, 0.62f, 0.977f, 0.74f, 1.023f, 0.86f, 1.078f, 0.98f, 1.129f, 1.1f, 1.175f,
                1.22f, 1.222f, 1.22f, 1.193f, 1.1f, 1.148f, 0.98f, 1.101f, 0.86f, 1.052f, 0.74f, 1f,
                0.64f, 0.963f);
            p.Line(Chrome, 0.8f, 0.999f, 1.69f, 1.241f);

            // Vidro lateral fixo atrás da porta, com a moldura cromada.
            p.Poly(Chrome, 0.975f, 0.916f, 0.978f, 1.002f, 1.02f, 1.055f, 1.1f, 1.085f, 1.672f, 1.234f,
                1.672f, 0.916f);
            p.Poly(Glass, 0.995f, 0.934f, 1f, 0.997f, 1.04f, 1.046f, 1.1f, 1.07f, 1.66f, 1.214f, 1.66f, 0.934f);
            p.Poly(GlassMid, 1.1f, 1.07f, 1.66f, 1.214f, 1.66f, 1.168f, 1.13f, 1.041f);
            p.Poly(GlassLight, 1.28f, 0.934f, 1.38f, 1.138f, 1.43f, 1.151f, 1.33f, 0.934f);

            // Coluna do meio cromada e a janela da porta com a moldura cromada até o para-brisa.
            p.Rect(Chrome, 1.672f, 0.914f, 1.712f, 1.241f);
            p.Poly(Chrome, 1.712f, 0.916f, 1.712f, 1.246f, 2.1f, 1.25f, 2.3f, 1.241f, 2.345f, 1.231f,
                2.505f, 0.916f);
            p.Poly(Glass, 1.735f, 0.932f, 1.735f, 1.221f, 2.1f, 1.226f, 2.29f, 1.218f, 2.32f, 1.211f,
                2.47f, 0.932f);
            p.Poly(GlassMid, 1.735f, 1.168f, 1.735f, 1.221f, 2.1f, 1.226f, 2.29f, 1.218f, 2.32f, 1.211f,
                2.345f, 1.168f);
            p.Poly(GlassLight, 1.92f, 0.934f, 2.02f, 1.221f, 2.07f, 1.222f, 1.97f, 0.934f);

            // Para-brisa inclinado com a moldura cromada e a palheta do limpador.
            p.Poly(Chrome, 2.33f, 1.28f, 2.385f, 1.28f, 2.77f, 0.961f, 2.72f, 0.951f);
            p.Poly(GlassMid, 2.35f, 1.267f, 2.375f, 1.265f, 2.748f, 0.965f, 2.728f, 0.96f);
            p.Line(Black, 2.7f, 0.965f, 2.775f, 1.021f);

            // Aletas na coluna, atrás do vidro lateral.
            p.Poly(c.Dark, 0.82f, 0.919f, 0.84f, 1.002f, 0.975f, 1.002f, 0.965f, 0.919f);
            p.Line(Black, 0.835f, 0.929f, 0.86f, 0.992f);
            p.Line(Black, 0.862f, 0.929f, 0.887f, 0.992f);
            p.Line(Black, 0.889f, 0.929f, 0.914f, 0.992f);
            p.Line(Black, 0.916f, 0.929f, 0.941f, 0.992f);
            p.Line(Black, 0.943f, 0.929f, 0.966f, 0.992f);

            // Fendas da tampa do motor.
            p.Line(c.Darker, 0.26f, 0.807f, 0.285f, 0.856f);
            p.Line(c.Darker, 0.29f, 0.817f, 0.315f, 0.865f);
            p.Line(c.Darker, 0.32f, 0.826f, 0.345f, 0.873f);
            p.Line(c.Darker, 0.35f, 0.836f, 0.375f, 0.88f);

            // Recortes da porta comprida, de cantos redondos embaixo.
            p.Line(c.Darker, 1.69f, 0.909f, 1.69f, 0.358f);
            p.Line(c.Darker, 1.69f, 0.358f, 1.75f, 0.307f);
            p.Rect(c.Darker, 1.75f, 0.307f, 2.72f, 0.307f + px);
            p.Line(c.Darker, 2.72f, 0.307f, 2.755f, 0.339f);
            p.Line(c.Darker, 2.755f, 0.339f, 2.755f, 0.758f);
            p.Line(c.Darker, 2.755f, 0.758f, 2.7f, 0.856f);
            p.Line(c.Darker, 2.7f, 0.856f, 2.64f, 0.909f);

            // Maçaneta cromada.
            p.Rect(c.Darker, 1.73f, 0.734f, 1.79f, 0.753f);
            p.Rect(Chrome, 1.708f, 0.753f, 1.8f, 0.779f);
            p.Rect(ChromeLight, 1.715f, 0.77f, 1.79f, 0.779f);

            // Retrovisor redondo cromado na porta.
            p.Line(Chrome, 2.56f, 0.909f, 2.575f, 0.88f);
            p.Ellipse(ChromeDark, 2.533f, 0.945f, 0.044f, 0.038f);
            p.Ellipse(Chrome, 2.533f, 0.948f, 0.036f, 0.030f);

            // Dois frisos cromados embaixo das portas, de uma roda à outra.
            p.Rect(Chrome, 1.23f, 0.433f, 2.96f, 0.433f + px);
            p.Rect(c.Darker, 1.24f, 0.422f, 2.96f, 0.422f + px);
            p.Rect(Chrome, 1.25f, 0.407f, 2.96f, 0.407f + px);

            // Emblema oval atrás da roda da frente.
            p.Ellipse(Chrome, 2.879f, 0.468f, 0.050f, 0.021f);
            p.Ellipse(Black, 2.879f, 0.468f, 0.040f, 0.013f);

            // Ponto do macaco redondo atrás da porta.
            p.Ellipse(c.Darker, 1.308f, 0.31f, 0.034f, 0.034f);
            p.Ellipse(PlaceholderArt.Shade(c.Base, 0.88f), 1.308f, 0.31f, 0.026f, 0.026f);

            // Caixas de roda com a borda do para-lama.
            p.Ellipse(c.Dark, rear, 0.33f, 0.375f, 0.37f);
            p.Ellipse(Well, rear, 0.33f, 0.355f, 0.35f);
            p.Ellipse(c.Dark, front, 0.33f, 0.39f, 0.375f);
            p.Ellipse(Well, front, 0.33f, 0.37f, 0.355f);

            // Lanterna vermelha com a moldura cromada.
            p.Poly(Chrome, 0.1f, 0.536f, 0.212f, 0.536f, 0.218f, 0.666f, 0.104f, 0.666f);
            p.Poly(LampRed, 0.11f, 0.545f, 0.203f, 0.545f, 0.208f, 0.657f, 0.113f, 0.657f);
            p.Line(c.Darker, 0.1f, 0.531f, 0.2f, 0.531f);

            // Farol redondo no bico e o pisca âmbar em cima do para-choque.
            p.Poly(Chrome, 3.895f, 0.563f, 3.925f, 0.573f, 3.935f, 0.656f, 3.925f, 0.743f, 3.895f, 0.743f);
            p.Poly(HeadLamp, 3.905f, 0.578f, 3.92f, 0.583f, 3.927f, 0.656f, 3.918f, 0.731f, 3.905f, 0.731f);
            p.Poly(Chrome, 3.745f, 0.47f, 3.9f, 0.47f, 3.9f, 0.536f, 3.755f, 0.536f);
            p.Poly(LampAmber, 3.76f, 0.48f, 3.89f, 0.48f, 3.89f, 0.526f, 3.768f, 0.526f);

            // Para-choques cromados com as garras.
            p.Poly(Chrome, 0.02f, 0.378f, 0.53f, 0.378f, 0.545f, 0.397f, 0.535f, 0.456f, 0.02f, 0.456f);
            p.Rect(ChromeLight, 0.03f, 0.436f, 0.53f, 0.451f);
            p.Rect(ChromeDark, 0.03f, 0.378f, 0.53f, 0.392f);
            p.Rect(ChromeDark, 0.03f, 0.412f, 0.53f, 0.412f + px);
            p.Poly(Chrome, 0.008f, 0.351f, 0.09f, 0.351f, 0.09f, 0.531f, 0.03f, 0.531f, 0.008f, 0.505f);
            p.Rect(ChromeLight, 0.02f, 0.378f, 0.035f, 0.505f);
            p.Poly(Chrome, 3.705f, 0.417f, 3.72f, 0.466f, 4f, 0.466f, 4f, 0.368f, 3.72f, 0.368f);
            p.Rect(ChromeLight, 3.72f, 0.436f, 3.99f, 0.451f);
            p.Rect(ChromeDark, 3.72f, 0.368f, 3.99f, 0.383f);
            p.Rect(ChromeDark, 3.72f, 0.412f, 3.99f, 0.412f + px);
            p.Poly(Chrome, 3.92f, 0.351f, 4.007f, 0.368f, 4.011f, 0.514f, 3.96f, 0.522f, 3.92f, 0.505f);
            p.Rect(ChromeLight, 3.985f, 0.378f, 4f, 0.505f);
            p.Rect(ChromeDark, 3.84f, 0.31f, 3.91f, 0.353f);

            // Escapamento saindo embaixo do para-choque traseiro.
            p.Rect(Chrome, 0.083f, 0.303f, 0.2f, 0.337f);
            p.Rect(Black, 0.083f, 0.31f, 0.09f, 0.33f);

            p.ClipToBody();
        }
    }
}
