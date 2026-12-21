using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Mavericão V8: o cupê fastback de 1974 com o V8 302 e as faixas pretas na lateral.
    /// A forma foi traçada numa vista de lado sem perspectiva e conferida nas fotos de um Maverick GT
    /// brasileiro: rabo curto e alto com o para-choque dobrando no canto, a caída fastback comprida
    /// desde o teto, o vidro lateral traseiro em gota, a porta sem quebra-vento, o para-brisa
    /// deitado, o capô longo descendo até o bico, a faixa preta baixa interrompida pelas caixas de
    /// roda, o emblema no para-lama dianteiro, a plaquinha "302-V8" na frente da roda e o retrovisor
    /// "bala" preto.
    /// Medidas da ficha de fábrica: 2,62 m de entre-eixos e 1,34 m de altura; o comprimento ficou o
    /// do traçado, 4,46 m (a ficha diz 4,56 m).
    /// </summary>
    internal static class MavericaoArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 240, 244, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 BadgeRed = new Color32(200, 40, 36, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "mavericao_v8",
                inspiration = "Ford Maverick GT V8 302 1974",
                widthM = 1.79f,
                heightM = 1.34f,
                wheelbaseM = 2.62f,
                rearOverhangM = 1.043f,
                frontOverhangM = 0.798f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.MaverickSteelCap
            };
        }

        // =====================================================================
        //  PERFIL
        // =====================================================================

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 1,043
            float front = p.FrontAxleX; // 3,663
            float length = front + 0.798f;
            float px = p.Pixel;

            // Lataria: rabo curto e alto, caída fastback comprida desde o teto, para-brisa deitado
            // e o capô longo descendo até o bico.
            p.Poly(c.Base,
                0.21f, 0.36f, 0.14f, 0.421f, 0.1f, 0.462f, 0.06f, 0.517f, 0.045f, 0.572f, 0.045f, 0.831f,
                0.05f, 0.868f, 0.11f, 0.889f, 0.148f, 0.898f, 0.198f, 0.908f, 0.247f, 0.912f, 0.296f, 0.922f,
                0.346f, 0.933f, 0.395f, 0.943f, 0.445f, 0.954f, 0.494f, 0.965f, 0.543f, 0.982f, 0.593f, 1f,
                0.642f, 1.017f, 0.692f, 1.038f, 0.741f, 1.06f, 0.79f, 1.08f, 0.84f, 1.101f, 0.889f, 1.122f,
                0.939f, 1.144f, 0.988f, 1.165f, 1.037f, 1.182f, 1.087f, 1.2f, 1.136f, 1.22f, 1.185f, 1.238f,
                1.235f, 1.249f, 1.284f, 1.263f, 1.334f, 1.273f, 1.383f, 1.28f, 1.432f, 1.29f, 1.482f, 1.298f,
                1.581f, 1.308f, 1.679f, 1.319f, 1.778f, 1.325f, 1.877f, 1.333f, 2.025f, 1.337f, 2.124f, 1.34f,
                2.272f, 1.337f, 2.322f, 1.333f, 2.371f, 1.325f, 2.42f, 1.323f, 2.47f, 1.308f, 2.519f, 1.294f,
                2.569f, 1.266f, 2.618f, 1.224f, 2.667f, 1.189f, 2.717f, 1.154f, 2.766f, 1.119f, 2.816f, 1.084f,
                2.865f, 1.049f, 2.914f, 1.01f, 3f, 0.947f, 3.06f, 0.943f, 3.507f, 0.943f, 3.606f, 0.94f,
                3.655f, 0.926f, 3.754f, 0.919f, 3.853f, 0.908f, 3.952f, 0.898f, 4.051f, 0.884f, 4.149f, 0.867f,
                4.199f, 0.845f, 4.248f, 0.824f, 4.298f, 0.803f, 4.347f, 0.779f, 4.4f, 0.748f, 4.395f, 0.646f,
                4.386f, 0.567f, 4.37f, 0.48f, 4.358f, 0.413f, 4.3f, 0.369f, 4.247f, 0.336f, 4.15f, 0.309f,
                4.04f, 0.277f, 0.67f, 0.277f, 0.42f, 0.318f);
            p.SealBody();

            // Luz: o ombro e o capô pegam o céu; a parte de baixo entra para dentro e escurece.
            p.Rect(c.Light, 0f, 0.72f, length, 0.951f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.462f);
            p.Rect(c.Dark, 0f, 0f, length, 0.332f);
            p.Rect(c.Light, 1.45f, 1.274f, 2.45f, 1.348f); // teto
            p.TopLight(c.Lighter, 0.794f);
            p.Line(c.Lighter, 0.06f, 0.72f, 4.39f, 0.729f); // vinco do ombro

            // Faixa preta "GT" correndo baixa na lateral, com o friso fino da cor do carro no meio.
            p.Rect(Black, 0.12f, 0.48f, 4.0f, 0.535f);
            p.Rect(c.Dark, 0.12f, 0.505f, 4.0f, 0.505f + px);

            // Friso do vidro de trás correndo pela caída, e a fatia do vidro acima dele.
            p.Poly(GlassMid, 0.62f, 1.029f, 0.9f, 1.149f, 1.117f, 1.223f, 1.15f, 1.232f, 1.117f, 1.207f,
                0.9f, 1.138f, 0.62f, 1.013f);
            p.Line(Chrome, 0.62f, 1.013f, 0.90f, 1.138f);
            p.Line(Chrome, 0.90f, 1.138f, 1.117f, 1.207f);
            // Para-brisa.
            p.Poly(GlassMid, 3f, 0.947f, 2.53f, 1.283f, 2.48f, 1.283f, 2.94f, 0.947f);

            // Vidro traseiro lateral em gota e vidro da porta, com friso cromado em volta.
            p.Poly(Chrome, 1.12f, 0.955f, 1.15f, 1.034f, 1.233f, 1.103f, 1.32f, 1.149f, 1.42f, 1.177f,
                1.55f, 1.197f, 1.7f, 1.214f, 2.2f, 1.233f, 2.46f, 1.233f, 2.85f, 0.907f, 1.683f, 0.907f);
            p.Poly(Glass, 1.145f, 0.951f, 1.172f, 1.023f, 1.248f, 1.085f, 1.332f, 1.131f, 1.428f, 1.158f,
                1.555f, 1.179f, 1.7f, 1.195f, 2.2f, 1.215f, 2.44f, 1.215f, 2.8f, 0.924f, 1.683f, 0.924f);
            p.Poly(GlassMid, 1.2f, 1.061f, 1.248f, 1.085f, 1.332f, 1.131f, 1.428f, 1.158f, 1.555f, 1.179f,
                1.7f, 1.195f, 2.2f, 1.215f, 2.44f, 1.215f, 2.59f, 1.098f, 1.24f, 1.098f);
            p.Poly(GlassLight, 1.4f, 0.928f, 1.5f, 1.163f, 1.56f, 1.172f, 1.46f, 0.928f);
            p.Poly(GlassLight, 2.05f, 0.924f, 2.17f, 1.215f, 2.23f, 1.215f, 2.11f, 0.924f);
            p.Rect(Chrome, 1.648f, 0.914f, 1.698f, 1.209f); // coluna cromada entre os vidros
            p.Rect(Chrome, 1.12f, 0.907f, 2.85f, 0.907f + px); // friso da cintura

            // Calha do teto.
            p.Line(c.Dark, 1.25f, 1.246f, 2.47f, 1.251f);

            // Recortes da porta e maçaneta com a fechadura embaixo.
            p.Rect(c.Darker, 1.66f, 0.323f, 1.66f + px, 0.905f);
            p.Line(c.Darker, 2.917f, 0.907f, 2.983f, 0.769f);
            p.Line(c.Darker, 2.983f, 0.769f, 3.0f, 0.538f);
            p.Line(c.Darker, 3.0f, 0.538f, 2.967f, 0.323f);
            p.Rect(c.Darker, 1.66f, 0.323f, 2.967f, 0.323f + px);
            p.Rect(Chrome, 1.69f, 0.8f, 1.875f, 0.833f);
            p.Rect(c.Dark, 1.69f, 0.8f - px, 1.875f, 0.8f);
            p.Rect(Chrome, 1.725f, 0.748f, 1.745f, 0.766f);

            // Emblema no para-lama dianteiro.
            p.Rect(Chrome, 3.08f, 0.595f, 3.26f, 0.618f);

            // Caixas de roda, bem justas no pneu.
            p.Ellipse(Well, rear, 0.315f, 0.39f, 0.345f);
            p.Ellipse(Well, front, 0.315f, 0.39f, 0.35f);

            // Plaquinha "302-V8" na frente da roda dianteira, no fim da faixa.
            p.Rect(Black, 4.04f, 0.45f, 4.245f, 0.515f);
            p.Rect(BadgeRed, 4.06f, 0.47f, 4.225f, 0.495f);

            p.ClipToBody();

            // Retrovisor "bala" preto no canto da porta.
            p.Rect(Black, 2.50f, 0.877f, 2.53f, 0.923f);
            p.Poly(Black, 2.45f, 0.923f, 2.6f, 0.923f, 2.63f, 0.951f, 2.6f, 0.978f, 2.45f, 0.978f);

            // Para-choques cromados: o de trás dobra o canto bem alto, o da frente é uma lâmina fina
            // com a ponta dobrando para baixo do farol.
            p.Rect(Chrome, 0f, 0.489f, 0.13f, 0.628f);
            p.Rect(ChromeLight, 0f, 0.628f - px, 0.13f, 0.628f);
            p.Rect(ChromeDark, 0f, 0.489f, 0.13f, 0.489f + px);

            p.Rect(Chrome, 4.233f, 0.464f, length, 0.508f);
            p.Rect(ChromeLight, 4.233f, 0.508f - px, length, 0.508f);
            p.Rect(Chrome, 4.37f, 0.4f, length, 0.572f);
            p.Rect(ChromeDark, 4.37f, 0.4f, length, 0.4f + px);

            // Ponteira do escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.19f, 0.323f, 0.375f, 0.36f);
            p.Rect(Black, 0.19f, 0.323f, 0.19f + px, 0.36f);
        }
    }
}
