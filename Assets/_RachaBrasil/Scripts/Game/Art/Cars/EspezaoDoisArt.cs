using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Espezão Dois: o Volkswagen SP2 de 1973, o esportivo feito pela VW do Brasil sobre a mecânica a
    /// ar. A forma foi traçada numa vista de lado sem perspectiva: traseira caindo comprida do teto
    /// baixo, vidro traseiro deitado, para-brisa bem inclinado e o capô longo e baixo terminando no bico
    /// em cunha. Detalhes: as aletas grandes da coluna, o vidro lateral traseiro de canto redondo, a
    /// janela da porta com a divisão do quebra-vento e moldura cromada, a porta de canto redondo atrás,
    /// a maçaneta e o retrovisor cromados, os para-choques pretos de lâmina envolvendo as pontas, a
    /// lanterna em cima do para-choque, a saia cinza embaixo da traseira com o escapamento, o farol no
    /// bico e as rodas de aço com dez furos compridos e o miolo estampado com quatro porcas, da vista de
    /// lado. Medidas: 2,40 m de entre-eixos e 1,16 m de altura; o comprimento ficou o do traçado, 4,03 m.
    /// </summary>
    internal static class EspezaoDoisArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 238, 242, 255);
        private static readonly Color32 ChromeDark = new Color32(104, 108, 116, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 Bumper = new Color32(34, 34, 38, 255);
        private static readonly Color32 BumperEdge = new Color32(70, 72, 78, 255);
        private static readonly Color32 Valance = new Color32(96, 98, 104, 255);
        private static readonly Color32 LampRed = new Color32(150, 22, 28, 255);
        private static readonly Color32 HeadLamp = new Color32(214, 220, 226, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "espezao_dois",
                inspiration = "Volkswagen SP2 1.7 1973",
                widthM = 1.61f,
                heightM = 1.16f,
                wheelbaseM = 2.40f,
                rearOverhangM = 0.885f,
                frontOverhangM = 0.74f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Sp2SteelHub
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,885
            float front = p.FrontAxleX; // 3,285
            float length = front + 0.74f;
            float px = p.Pixel;

            // Lataria: traseira comprida caindo do teto baixo, para-brisa deitado, capô longo e baixo até o
            // bico em cunha; para-choques, saia traseira e escapamento entram no contorno.
            p.Poly(c.Base,
                0.36f, 0.272f, 0.317f, 0.279f, 0.225f, 0.279f, 0.225f, 0.3f, 0.108f, 0.3f, 0.108f, 0.42f,
                0.04f, 0.42f, 0.039f, 0.453f, 0.025f, 0.482f, 0.011f, 0.51f, 0.004f, 0.539f, 0.004f, 0.568f,
                0.028f, 0.596f, 0.032f, 0.625f, 0.039f, 0.654f, 0.053f, 0.682f, 0.082f, 0.711f, 0.124f, 0.74f,
                0.178f, 0.768f, 0.242f, 0.797f, 0.309f, 0.826f, 0.384f, 0.854f, 0.448f, 0.883f, 0.523f, 0.912f,
                0.59f, 0.94f, 0.66f, 0.966f, 0.78f, 1.007f, 0.9f, 1.044f, 1.02f, 1.082f, 1.14f, 1.109f,
                1.26f, 1.129f, 1.38f, 1.143f, 1.5f, 1.153f, 1.62f, 1.16f, 1.74f, 1.164f, 1.86f, 1.16f,
                1.98f, 1.153f, 2.04f, 1.146f, 2.1f, 1.133f, 2.16f, 1.095f, 2.22f, 1.068f, 2.28f, 1.038f,
                2.34f, 1.007f, 2.4f, 0.976f, 2.46f, 0.942f, 2.52f, 0.912f, 2.58f, 0.885f, 2.64f, 0.856f,
                2.7f, 0.841f, 2.76f, 0.834f, 2.88f, 0.827f, 3f, 0.82f, 3.12f, 0.813f, 3.24f, 0.8f,
                3.36f, 0.789f, 3.48f, 0.776f, 3.6f, 0.756f, 3.72f, 0.728f, 3.84f, 0.691f, 3.9f, 0.671f,
                3.96f, 0.644f, 3.98f, 0.639f, 3.993f, 0.625f, 4.008f, 0.596f, 4.007f, 0.568f, 3.996f, 0.539f,
                3.989f, 0.51f, 3.985f, 0.482f, 4.018f, 0.46f, 4.025f, 0.424f, 4.014f, 0.396f, 3.993f, 0.377f,
                3.993f, 0.324f, 3.93f, 0.324f, 3.93f, 0.396f, 3.85f, 0.329f, 3.8f, 0.3f, 3.72f, 0.281f,
                3.6f, 0.272f, 3f, 0.221f, 1.45f, 0.221f, 1.25f, 0.243f, 0.6f, 0.262f);
            p.SealBody();

            // Luz: faixa clara no meio da lateral e a parte de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.644f, length, 0.778f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.415f);
            p.TopLight(c.Lighter, 0.835f);

            // Brilho do ombro traseiro e do para-lama da frente até o bico.
            p.Line(c.Lighter, 0.2f, 0.721f, 0.5f, 0.778f);
            p.Line(c.Lighter, 0.5f, 0.778f, 1f, 0.787f);
            p.Line(c.Lighter, 2.7f, 0.778f, 3.3f, 0.754f);
            p.Line(c.Lighter, 3.3f, 0.754f, 3.9f, 0.656f);

            // Vidro traseiro deitado acompanhando o teto.
            p.Poly(GlassMid, 0.7f, 0.95f, 0.9f, 1.024f, 1.02f, 1.061f, 1.12f, 1.085f, 1.12f, 1.064f,
                1.02f, 1.041f, 0.9f, 1.003f, 0.72f, 0.938f);

            // Aletas grandes da coluna.
            p.Poly(c.Darker, 0.533f, 0.768f, 0.56f, 0.802f, 0.97f, 0.907f, 0.985f, 0.892f, 0.975f, 0.738f,
                0.56f, 0.744f);
            p.Line(c.Base, 0.585f, 0.749f, 0.61f, 0.809f);
            p.Line(c.Base, 0.63f, 0.748f, 0.655f, 0.821f);
            p.Line(c.Base, 0.675f, 0.747f, 0.7f, 0.832f);
            p.Line(c.Base, 0.72f, 0.746f, 0.745f, 0.844f);
            p.Line(c.Base, 0.765f, 0.745f, 0.79f, 0.855f);
            p.Line(c.Base, 0.81f, 0.744f, 0.835f, 0.867f);
            p.Line(c.Base, 0.855f, 0.743f, 0.88f, 0.878f);
            p.Line(c.Base, 0.9f, 0.743f, 0.925f, 0.89f);
            p.Line(c.Base, 0.945f, 0.742f, 0.965f, 0.9f);

            // Vidro lateral traseiro de canto redondo, com a moldura cromada.
            p.Poly(Chrome, 1.06f, 0.802f, 1.032f, 0.845f, 1.024f, 0.921f, 1.04f, 0.997f, 1.09f, 1.043f,
                1.18f, 1.062f, 1.345f, 1.065f, 1.41f, 0.802f);
            p.Poly(Glass, 1.07f, 0.816f, 1.046f, 0.852f, 1.04f, 0.921f, 1.055f, 0.99f, 1.098f, 1.028f,
                1.18f, 1.047f, 1.33f, 1.05f, 1.39f, 0.816f);
            p.Poly(GlassMid, 1.098f, 1.028f, 1.18f, 1.047f, 1.33f, 1.05f, 1.34f, 1.007f, 1.08f, 1.007f);

            // Janela da porta com a moldura cromada e a divisão do quebra-vento.
            p.Poly(Chrome, 1.38f, 0.789f, 1.355f, 1.064f, 1.7f, 1.083f, 2.02f, 1.079f, 2.09f, 1.064f,
                2.5f, 0.778f);
            p.Poly(Glass, 1.395f, 0.803f, 1.374f, 1.05f, 1.7f, 1.068f, 2.01f, 1.063f, 2.075f, 1.051f,
                2.46f, 0.792f);
            p.Poly(GlassMid, 1.378f, 1.007f, 1.374f, 1.05f, 1.7f, 1.068f, 2.01f, 1.063f, 2.075f, 1.051f,
                2.135f, 1.007f);
            p.Poly(GlassLight, 1.62f, 0.806f, 1.71f, 1.064f, 1.76f, 1.064f, 1.67f, 0.806f);
            p.Line(Chrome, 2.02f, 1.06f, 2.11f, 0.797f);

            // Para-brisa bem deitado com a moldura cromada e o limpador.
            p.Poly(GlassMid, 2.1f, 1.126f, 2.16f, 1.088f, 2.4f, 0.969f, 2.63f, 0.859f, 2.61f, 0.845f,
                2.38f, 0.948f, 2.12f, 1.076f, 2.08f, 1.098f);
            p.Line(Chrome, 2.08f, 1.093f, 2.61f, 0.841f);
            p.Line(Black, 2.57f, 0.854f, 2.665f, 0.883f);

            // Recortes da porta, de canto redondo atrás.
            p.Line(c.Darker, 1.375f, 0.778f, 1.4f, 0.555f);
            p.Line(c.Darker, 1.4f, 0.555f, 1.492f, 0.396f);
            p.Line(c.Darker, 1.492f, 0.396f, 1.583f, 0.324f);
            p.Line(c.Darker, 1.583f, 0.324f, 1.65f, 0.3f);
            p.Rect(c.Darker, 1.65f, 0.3f, 2.6f, 0.3f + px);
            p.Line(c.Darker, 2.6f, 0.3f, 2.617f, 0.329f);
            p.Line(c.Darker, 2.617f, 0.329f, 2.617f, 0.714f);
            p.Line(c.Darker, 2.617f, 0.714f, 2.59f, 0.749f);
            p.Line(c.Darker, 2.59f, 0.749f, 2.517f, 0.762f);

            // Maçaneta cromada.
            p.Rect(c.Darker, 1.46f, 0.639f, 1.58f, 0.652f);
            p.Rect(Chrome, 1.433f, 0.652f, 1.617f, 0.682f);
            p.Rect(ChromeLight, 1.44f, 0.671f, 1.61f, 0.682f);

            // Retrovisor cromado na ponta da janela.
            p.Line(Chrome, 2.17f, 0.797f, 2.2f, 0.754f);
            p.Ellipse(ChromeDark, 2.15f, 0.84f, 0.032f, 0.048f);
            p.Ellipse(Chrome, 2.152f, 0.843f, 0.024f, 0.038f);

            // Ponto do macaco redondo atrás da porta.
            p.Ellipse(c.Darker, 1.3f, 0.253f, 0.03f, 0.03f);
            p.Ellipse(PlaceholderArt.Shade(c.Base, 0.88f), 1.3f, 0.253f, 0.022f, 0.022f);

            // Caixas de roda com a borda do para-lama.
            p.Ellipse(c.Dark, rear, 0.3075f, 0.385f, 0.375f);
            p.Ellipse(Well, rear, 0.3075f, 0.365f, 0.355f);
            p.Ellipse(c.Dark, front, 0.3075f, 0.375f, 0.335f);
            p.Ellipse(Well, front, 0.3075f, 0.355f, 0.318f);

            // Saia cinza embaixo da traseira e o escapamento.
            p.Rect(Valance, 0.108f, 0.3f, 0.308f, 0.42f);
            p.Rect(PlaceholderArt.Shade(Valance, 0.8f), 0.108f, 0.3f, 0.308f, 0.329f);
            p.Rect(ChromeDark, 0.225f, 0.279f, 0.317f, 0.3f);

            // Para-choque traseiro preto envolvendo a ponta, com a lanterna em cima.
            p.Poly(Bumper, 0.004f, 0.577f, 0.06f, 0.582f, 0.09f, 0.496f, 0.51f, 0.463f, 0.51f, 0.42f,
                0.04f, 0.42f, 0.004f, 0.463f);
            p.Rect(BumperEdge, 0.09f, 0.455f, 0.51f, 0.463f);
            p.Poly(LampRed, 0.07f, 0.579f, 0.2f, 0.575f, 0.205f, 0.503f, 0.092f, 0.503f);
            p.Line(c.Darker, 0.07f, 0.582f, 0.2f, 0.579f);

            // Farol no bico e o para-choque dianteiro preto com o suporte embaixo.
            p.Poly(ChromeDark, 3.948f, 0.484f, 3.986f, 0.48f, 4f, 0.539f, 4.006f, 0.587f, 3.992f, 0.623f,
                3.948f, 0.623f);
            p.Poly(HeadLamp, 3.958f, 0.491f, 3.982f, 0.489f, 3.993f, 0.539f, 3.997f, 0.587f, 3.986f, 0.614f,
                3.958f, 0.614f);
            p.Poly(Bumper, 3.667f, 0.46f, 4.018f, 0.46f, 4.025f, 0.424f, 4.014f, 0.396f, 3.993f, 0.377f,
                3.993f, 0.324f, 3.93f, 0.324f, 3.93f, 0.403f, 3.667f, 0.403f);
            p.Rect(BumperEdge, 3.667f, 0.452f, 4.015f, 0.46f);

            p.ClipToBody();
        }
    }
}
