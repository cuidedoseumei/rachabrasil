using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Omegão CD 4.1: o sedã grande de 4 portas de 1995. A forma foi traçada numa vista de lado sem
    /// perspectiva: porta-malas comprido e quase reto, vidro traseiro inclinado, teto longo, para-brisa
    /// deitado e o capô comprido descendo até o farol fino. Nos vidros, a vigia fixa na coluna de trás,
    /// o quebra-vento fixo da porta traseira com a barrinha preta e a coluna do meio preta. Como nas
    /// fotos: o friso cinza-escuro com o filete cromado correndo dos para-choques pela lateral, a parte
    /// de baixo dos para-choques na cor do carro com o lábio escuro, a soleira escura, o retrovisor da
    /// cor do carro, a tampa do tanque redonda e as rodas de quinze raios finos da CD. Medidas: 2,73 m de
    /// entre-eixos e 1,45 m de altura da ficha; o comprimento ficou o do traçado, 4,54 m.
    /// </summary>
    internal static class OmegaoCdArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(206, 210, 214, 255);
        private static readonly Color32 ChromeDark = new Color32(150, 154, 162, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 Strip = new Color32(50, 52, 56, 255);
        private static readonly Color32 StripLight = new Color32(74, 76, 82, 255);
        private static readonly Color32 LampRed = new Color32(150, 20, 24, 255);
        private static readonly Color32 LampRedDark = new Color32(96, 14, 18, 255);
        private static readonly Color32 LampClear = new Color32(216, 224, 230, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "omegao_cd",
                inspiration = "Chevrolet Omega CD 4.1 1995 (sedã 4 portas)",
                widthM = 1.77f,
                heightM = 1.45f,
                wheelbaseM = 2.73f,
                rearOverhangM = 1.021f,
                frontOverhangM = 0.792f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.OmegaFifteen
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 1,021
            float front = p.FrontAxleX; // 3,751
            float length = front + 0.792f;
            float px = p.Pixel;

            // Lataria: para-choque traseiro saliente, traseira alta e reta, porta-malas comprido, vidro
            // traseiro inclinado, teto longo, para-brisa deitado e o capô comprido até o bico.
            p.Poly(c.Base,
                0.7f, 0.22f, 0.7f, 0.3f, 0.15f, 0.325f, 0.08f, 0.35f, 0.05f, 0.4f, 0.045f, 0.44f,
                0.025f, 0.48f, 0.008f, 0.52f, 0f, 0.56f, 0f, 0.6f, 0.02f, 0.63f, 0.05f, 0.645f,
                0.058f, 0.68f, 0.056f, 0.84f, 0.062f, 0.92f, 0.08f, 0.96f, 0.09f, 1f, 0.11f, 1.03f,
                0.14f, 1.045f, 0.24f, 1.055f, 0.36f, 1.063f, 0.48f, 1.07f, 0.6f, 1.078f, 0.63f, 1.09f,
                0.66f, 1.108f, 0.72f, 1.142f, 0.78f, 1.175f, 0.84f, 1.205f, 0.9f, 1.239f, 0.96f, 1.269f,
                1.02f, 1.299f, 1.08f, 1.326f, 1.14f, 1.352f, 1.2f, 1.378f, 1.26f, 1.397f, 1.32f, 1.408f,
                1.38f, 1.416f, 1.44f, 1.423f, 1.5f, 1.431f, 1.62f, 1.438f, 1.74f, 1.442f, 1.86f, 1.446f,
                2.04f, 1.446f, 2.22f, 1.442f, 2.34f, 1.434f, 2.46f, 1.423f, 2.52f, 1.416f, 2.58f, 1.401f,
                2.64f, 1.382f, 2.7f, 1.352f, 2.76f, 1.318f, 2.82f, 1.281f, 2.88f, 1.243f, 2.94f, 1.205f,
                3f, 1.164f, 3.06f, 1.127f, 3.12f, 1.085f, 3.18f, 1.048f, 3.24f, 1.025f, 3.3f, 1.018f,
                3.36f, 1.006f, 3.48f, 0.991f, 3.6f, 0.976f, 3.72f, 0.958f, 3.84f, 0.939f, 3.96f, 0.916f,
                4.08f, 0.89f, 4.2f, 0.86f, 4.26f, 0.837f, 4.32f, 0.815f, 4.38f, 0.774f, 4.42f, 0.74f,
                4.44f, 0.695f, 4.467f, 0.62f, 4.5f, 0.59f, 4.535f, 0.565f, 4.543f, 0.5f, 4.536f, 0.44f,
                4.5f, 0.4f, 4.495f, 0.36f, 4.5f, 0.32f, 4.487f, 0.28f, 4.44f, 0.25f, 4.39f, 0.235f,
                4.05f, 0.22f);
            p.SealBody();

            // Luz: o ombro da lateral pega o céu e a parte de baixo escurece.
            p.Rect(c.Light, 0f, 0.8f, length, 0.96f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.48f);
            p.TopLight(c.Lighter, 0.86f);

            // Vidro traseiro inclinado, visto de lado como uma faixa junto ao teto.
            p.Poly(GlassMid, 0.62f, 1.078f, 0.66f, 1.108f, 0.96f, 1.269f, 1.2f, 1.378f, 1.32f, 1.408f,
                1.3f, 1.385f, 1f, 1.24f, 0.7f, 1.088f);

            // Moldura preta dos vidros: vigia da coluna, quebra-vento fixo e vidro da porta de trás, coluna
            // do meio e vidro da porta da frente até o pé do para-brisa.
            p.Poly(Black, 0.8f, 0.968f, 0.98f, 1.16f, 1.14f, 1.32f, 1.24f, 1.37f, 1.45f, 1.395f,
                2.6f, 1.395f, 2.66f, 1.372f, 3.19f, 0.935f, 3.12f, 0.918f, 2.1f, 0.94f, 1f, 0.962f);
            p.Poly(Glass, 0.85f, 0.972f, 1f, 1.14f, 1.145f, 1.29f, 1.145f, 0.965f);
            p.Poly(Glass, 1.19f, 0.965f, 1.19f, 1.32f, 1.25f, 1.36f, 1.44f, 1.378f, 1.44f, 0.96f);
            p.Poly(Glass, 1.48f, 0.958f, 1.48f, 1.378f, 2f, 1.378f, 2.025f, 0.95f);
            p.Poly(Glass, 2.12f, 0.948f, 2.085f, 1.378f, 2.6f, 1.378f, 3.12f, 0.93f);
            p.Poly(GlassMid, 1.19f, 1.3f, 1.25f, 1.36f, 1.44f, 1.378f, 1.44f, 1.3f);
            p.Poly(GlassMid, 1.48f, 1.3f, 1.48f, 1.378f, 2f, 1.378f, 2.004f, 1.3f);
            p.Poly(GlassMid, 2.09f, 1.3f, 2.085f, 1.378f, 2.6f, 1.378f, 2.7f, 1.3f);
            p.Poly(GlassLight, 1.62f, 0.955f, 1.75f, 1.37f, 1.8f, 1.37f, 1.67f, 0.954f);
            p.Poly(GlassLight, 2.4f, 0.942f, 2.55f, 1.37f, 2.6f, 1.37f, 2.45f, 0.94f);
            p.Poly(GlassMid, 2.6f, 1.405f, 2.7f, 1.352f, 2.82f, 1.281f, 3f, 1.164f, 3.18f, 1.048f,
                3.24f, 1.025f, 3.2f, 0.995f, 3f, 1.12f, 2.7f, 1.33f, 2.64f, 1.37f); // para-brisa

            // Filete cromado na base dos vidros e a grade preta no pé do para-brisa.
            p.Line(ChromeDark, 0.84f, 0.967f, 3.12f, 0.922f);
            p.Poly(Black, 3.2f, 0.995f, 3.24f, 1.025f, 3.33f, 1.017f, 3.33f, 1.003f);

            // Retrovisor da cor do carro com a base preta no canto do vidro.
            p.Poly(Black, 2.95f, 0.925f, 3.1f, 0.925f, 3.02f, 1f);
            p.Poly(c.Dark, 2.78f, 0.93f, 2.78f, 1.04f, 2.81f, 1.04f, 2.81f, 0.93f);
            p.Poly(c.Base, 2.8f, 0.92f, 2.8f, 1.045f, 2.84f, 1.067f, 3f, 1.06f, 3.05f, 0.99f,
                3.02f, 0.92f);
            p.Rect(c.Lighter, 2.84f, 1.06f - px, 2.98f, 1.06f);
            p.Rect(c.Dark, 2.8f, 0.92f, 3.02f, 0.92f + px);

            // Recortes das portas: a de trás contornando a caixa de roda, a emenda do meio e a da frente.
            p.Line(c.Darker, 1.16f, 0.96f, 1.165f, 0.8f);
            p.Line(c.Darker, 1.165f, 0.8f, 1.2f, 0.7f);
            p.Line(c.Darker, 1.2f, 0.7f, 1.27f, 0.62f);
            p.Line(c.Darker, 1.27f, 0.62f, 1.37f, 0.5f);
            p.Line(c.Darker, 1.37f, 0.5f, 1.41f, 0.33f);
            p.Rect(c.Darker, 1.41f, 0.325f, 3.21f, 0.325f + px);
            p.Line(c.Darker, 2.1f, 0.945f, 2.12f, 0.33f);
            p.Line(c.Darker, 3.167f, 0.933f, 3.2f, 0.8f);
            p.Line(c.Darker, 3.2f, 0.8f, 3.208f, 0.33f);

            // Maçanetas de puxar na cor do carro com o rebaixo escuro.
            p.Rect(c.Dark, 1.258f, 0.8f, 1.425f, 0.883f);
            p.Rect(c.Base, 1.258f + px, 0.8f + px, 1.425f - px, 0.883f - px);
            p.Rect(Black, 1.27f, 0.805f, 1.413f, 0.835f);
            p.Rect(c.Dark, 2.167f, 0.775f, 2.333f, 0.858f);
            p.Rect(c.Base, 2.167f + px, 0.775f + px, 2.333f - px, 0.858f - px);
            p.Rect(Black, 2.18f, 0.78f, 2.32f, 0.81f);

            // Tampa do tanque redonda na lateral traseira.
            p.Ellipse(c.Dark, 0.642f, 0.742f, 0.07f, 0.07f);
            p.Ellipse(c.Base, 0.642f, 0.742f, 0.07f - px, 0.07f - px);

            // Friso cinza-escuro com o filete cromado, correndo dos para-choques pela lateral toda.
            p.Poly(Strip, 0f, 0.633f, 4.55f, 0.585f, 4.55f, 0.5f, 0f, 0.525f);
            p.Poly(StripLight, 0f, 0.62f, 4.55f, 0.572f, 4.55f, 0.56f, 0f, 0.608f);
            p.Line(Chrome, 0f, 0.633f, 4.55f, 0.585f);

            // Parte de baixo dos para-choques: emendas, o lábio escuro e a luz do para-choque dianteiro.
            p.Line(c.Darker, 0.717f, 0.525f, 0.717f, 0.333f);
            p.Line(c.Darker, 4.067f, 0.505f, 4.09f, 0.233f);
            p.Rect(Strip, 0f, 0.29f, 0.717f, 0.4f);
            p.Rect(Strip, 4.07f, 0.2f, length, 0.35f);
            p.Rect(LampClear, 4.45f, 0.367f, 4.5f, 0.433f);

            // Soleira escura entre as rodas.
            p.Rect(Strip, 1.4f, 0f, 3.38f, 0.317f);

            // Caixas de roda, a da frente mais alta.
            p.Ellipse(Well, rear, 0.3135f, 0.36f, 0.31f);
            p.Ellipse(Well, front, 0.3135f, 0.36f, 0.40f);

            // Lanterna traseira alta com a parte clara embaixo e o farol fino no bico.
            p.Poly(LampRed, 0.04f, 0.7f, 0.04f, 0.958f, 0.16f, 0.958f, 0.167f, 0.7f);
            p.Poly(LampRedDark, 0.04f, 0.7f, 0.04f, 0.8f, 0.165f, 0.8f, 0.167f, 0.7f);
            p.Rect(LampClear, 0.04f, 0.65f, 0.167f, 0.695f);
            p.Poly(LampClear, 4.31f, 0.6f, 4.31f, 0.73f, 4.36f, 0.75f, 4.43f, 0.75f, 4.47f, 0.62f,
                4.46f, 0.6f);
            p.Rect(GlassMid, 4.33f, 0.635f, 4.44f, 0.645f);

            p.ClipToBody();

            // Ponteira do escapamento saindo por baixo do para-choque.
            p.Rect(ChromeDark, 0.117f, 0.29f, 0.183f, 0.325f);
            p.Rect(Black, 0.117f, 0.29f, 0.117f + px, 0.325f);
        }
    }
}
