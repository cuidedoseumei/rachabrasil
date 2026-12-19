using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Kadettão GSi: o hatch de 3 portas de 1992. A forma foi traçada numa vista de lado sem
    /// perspectiva: traseira reta com o aerofólio da cor do carro no alto da tampa, vidro traseiro
    /// deitado subindo até o teto comprido, o triângulo preto com aletas na coluna, para-brisa deitado
    /// e o capô longo caindo até os faróis. Do GSi ficam os para-choques da cor do carro com a faixa
    /// preta, o friso lateral com o letreiro, a saia escura, a tampa do tanque redonda e as rodas de
    /// cinco raios da vista de lado. Medidas da ficha: 2,52 m de entre-eixos e 1,39 m de altura; o comprimento
    /// ficou o do traçado, 3,94 m.
    /// </summary>
    internal static class KadettaoGsiArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 BlackLight = new Color32(56, 56, 62, 255);
        private static readonly Color32 Letter = new Color32(200, 204, 210, 255);
        private static readonly Color32 LampRed = new Color32(166, 20, 24, 255);
        private static readonly Color32 LampAmber = new Color32(232, 128, 36, 255);
        private static readonly Color32 LampClear = new Color32(214, 222, 228, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "kadettao_gsi",
                inspiration = "Chevrolet Kadett GSi 2.0 1992 (hatch 3 portas)",
                widthM = 1.66f,
                heightM = 1.39f,
                wheelbaseM = 2.52f,
                rearOverhangM = 0.714f,
                frontOverhangM = 0.71f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.KadettFiveSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,714
            float front = p.FrontAxleX; // 3,234
            float length = front + 0.71f;
            float px = p.Pixel;

            // Lataria: traseira reta até a tampa, vidro traseiro deitado subindo até o teto comprido,
            // para-brisa deitado e o capô longo caindo até os faróis.
            p.Poly(c.Base,
                0.07f, 0.3f, 0.07f, 0.96f, 0.09f, 1f, 0.11f, 1.01f, 0.28f, 1.06f, 0.3f, 1.1f,
                0.36f, 1.125f, 0.42f, 1.155f, 0.48f, 1.182f, 0.54f, 1.213f, 0.6f, 1.24f, 0.66f, 1.263f,
                0.72f, 1.29f, 0.78f, 1.314f, 0.84f, 1.334f, 0.9f, 1.355f, 0.96f, 1.365f, 1.02f, 1.375f,
                1.14f, 1.385f, 1.26f, 1.392f, 1.38f, 1.395f, 1.62f, 1.395f, 1.74f, 1.392f, 1.86f, 1.385f,
                1.98f, 1.378f, 2.1f, 1.365f, 2.16f, 1.351f, 2.22f, 1.334f, 2.28f, 1.301f, 2.34f, 1.26f,
                2.4f, 1.226f, 2.46f, 1.185f, 2.52f, 1.145f, 2.58f, 1.104f, 2.64f, 1.067f, 2.7f, 1.026f,
                2.76f, 0.995f, 2.84f, 0.97f, 2.94f, 0.945f, 3f, 0.939f, 3.12f, 0.925f, 3.24f, 0.908f,
                3.36f, 0.888f, 3.48f, 0.867f, 3.6f, 0.84f, 3.66f, 0.82f, 3.72f, 0.8f, 3.78f, 0.773f,
                3.82f, 0.745f, 3.85f, 0.71f, 3.875f, 0.65f, 3.885f, 0.6f, 3.88f, 0.45f, 3.84f, 0.3f,
                3.6f, 0.22f, 1f, 0.21f, 0.45f, 0.3f);
            p.SealBody();

            // Luz: a lateral lisa pega o céu na linha da cintura e escurece para baixo.
            p.Rect(c.Light, 0f, 0.8f, length, 0.905f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.46f);
            p.TopLight(c.Lighter, 0.7f);

            // Vinco da cintura ao longo da lateral e o do para-lama descendo até o farol.
            p.Rect(c.Lighter, 0.07f, 0.855f - px, 2.72f, 0.855f);
            p.Line(c.Lighter, 2.72f, 0.82f, 3.8f, 0.72f);

            // Vidro traseiro deitado visto de lado e o recorte da coluna traseira.
            p.Poly(GlassMid, 0.3f, 1.098f, 0.87f, 1.338f, 0.88f, 1.318f, 0.32f, 1.078f);
            p.Line(c.Dark, 0.15f, 0.955f, 0.25f, 1.035f);
            p.Line(c.Dark, 0.25f, 1.035f, 0.82f, 1.3f);

            // Vidros com moldura preta: o lateral traseiro, a coluna do meio preta e o vidro da
            // porta até a coluna do para-brisa.
            p.Poly(Black, 0.81f, 0.905f, 0.81f, 1.31f, 0.835f, 1.325f, 2.09f, 1.325f, 2.15f, 1.3f,
                2.63f, 0.885f, 2.6f, 0.875f, 0.81f, 0.89f);
            p.Poly(Glass, 0.835f, 0.935f, 0.835f, 1.282f, 0.85f, 1.295f, 1.415f, 1.295f, 1.425f, 1.28f,
                1.425f, 0.935f);
            p.Poly(Glass, 1.567f, 0.91f, 1.567f, 1.29f, 2.083f, 1.29f, 2.5f, 0.91f);
            p.Poly(GlassMid, 0.835f, 1.22f, 0.835f, 1.282f, 0.85f, 1.295f, 1.415f, 1.295f, 1.425f, 1.28f,
                1.425f, 1.22f);
            p.Poly(GlassMid, 1.567f, 1.22f, 1.567f, 1.29f, 2.083f, 1.29f, 2.16f, 1.22f);
            p.Poly(GlassLight, 1.04f, 0.935f, 1.15f, 1.295f, 1.2f, 1.295f, 1.09f, 0.935f);
            p.Poly(GlassLight, 1.8f, 0.91f, 1.92f, 1.29f, 1.97f, 1.29f, 1.85f, 0.91f);
            p.Poly(GlassMid, 2.19f, 1.345f, 2.72f, 0.99f, 2.72f, 0.962f, 2.21f, 1.322f); // para-brisa

            // Triângulo preto com aletas na coluna traseira.
            p.Poly(Black, 0.5f, 1f, 0.53f, 0.95f, 0.81f, 0.95f, 0.81f, 1.19f);
            for (int i = 0; i < 4; i++)
            {
                float y = 0.975f + i * 0.045f;
                p.Rect(BlackLight, 0.56f + i * 0.07f, y, 0.8f, y + px);
            }

            // Grade preta do pé do para-brisa.
            p.Poly(Black, 2.7f, 0.965f, 2.7f, 0.995f, 2.92f, 0.945f, 2.92f, 0.928f);

            // Retrovisor preto na quina da porta.
            p.Poly(Black, 2.38f, 0.885f, 2.61f, 0.885f, 2.6f, 1.02f, 2.4f, 1.025f);
            p.Rect(BlackLight, 2.4f, 1.02f - px, 2.6f, 1.02f);

            // Recortes da porta, maçaneta preta com a fechadura embaixo.
            p.Rect(c.Darker, 1.49f, 0.3f, 1.49f + px, 0.905f);
            p.Rect(c.Darker, 2.708f, 0.33f, 2.708f + px, 0.92f);
            p.Rect(Black, 1.542f, 0.758f, 1.683f, 0.792f);
            p.Rect(BlackLight, 1.542f, 0.792f - px, 1.683f, 0.792f);
            p.Rect(ChromeDark, 1.565f, 0.695f, 1.585f, 0.71f);

            // Tampa do tanque redonda na lateral traseira.
            p.Ellipse(c.Dark, 0.4f, 0.75f, 0.058f, 0.058f);
            p.Ellipse(c.Base, 0.4f, 0.75f, 0.058f - px, 0.058f - px);

            // Friso lateral preto com o letreiro "Kadett GSi" na frente da porta.
            p.Rect(Black, 0.9f, 0.525f, 3f, 0.555f);
            p.Rect(Letter, 2.3f, 0.536f, 2.62f, 0.544f);

            // Saia escura entre as rodas, subindo junto à roda de trás.
            p.Rect(Black, 0f, 0f, length, 0.31f);
            p.Rect(BlackLight, 0.9f, 0.31f - px, 3f, 0.31f);
            p.Poly(Black, 0.95f, 0.31f, 0.99f, 0.52f, 1.09f, 0.31f);

            // Caixas de roda: a da frente mais alta, as duas justas no pneu.
            p.Ellipse(Well, rear, 0.289f, 0.32f, 0.315f);
            p.Ellipse(Well, front, 0.289f, 0.325f, 0.35f);

            // Lanterna traseira dobrando o canto (âmbar no meio) e farol no bico.
            p.Rect(LampRed, 0.07f, 0.79f, 0.17f, 0.9f);
            p.Rect(LampAmber, 0.07f, 0.735f, 0.17f, 0.79f);
            p.Rect(LampRed, 0.07f, 0.675f, 0.17f, 0.735f);
            p.Rect(LampClear, 3.767f, 0.567f, 3.875f, 0.708f);

            p.ClipToBody();

            // Aerofólio da cor do carro no alto da tampa traseira, saindo um pouco para trás.
            p.Poly(c.Base, 0.058f, 1.1f, 0.07f, 1.112f, 0.27f, 1.112f, 0.31f, 1.095f, 0.28f, 1.06f,
                0.11f, 1.01f, 0.07f, 1.06f);
            p.Rect(c.Lighter, 0.07f, 1.112f - px, 0.27f, 1.112f);
            p.Line(c.Darker, 0.07f, 1.06f, 0.11f, 1.01f);

            // Para-choques da cor do carro com a faixa preta e o lábio preto embaixo.
            p.Poly(c.Base, 0f, 0.36f, 0f, 0.59f, 0.03f, 0.6f, 0.42f, 0.6f, 0.43f, 0.45f,
                0.4f, 0.36f);
            p.Rect(c.Lighter, 0.03f, 0.6f - px, 0.42f, 0.6f);
            p.Poly(Black, 0f, 0.503f, 0f, 0.567f, 0.38f, 0.567f, 0.42f, 0.535f, 0.4f, 0.503f);
            p.Rect(Black, 0.02f, 0.35f, 0.4f, 0.392f);

            p.Poly(c.Base, 3.508f, 0.575f, 3.93f, 0.575f, 3.945f, 0.53f, 3.94f, 0.3f, 3.91f, 0.283f,
                3.56f, 0.283f, 3.55f, 0.371f, 3.53f, 0.434f, 3.51f, 0.48f);
            p.Rect(c.Lighter, 3.52f, 0.575f - px, 3.93f, 0.575f);
            p.Poly(Black, 3.53f, 0.453f, 3.54f, 0.517f, 3.942f, 0.517f, 3.945f, 0.453f);
            p.Poly(Black, 3.6f, 0.208f, 3.58f, 0.283f, 3.917f, 0.283f, 3.9f, 0.208f);
            p.Rect(LampClear, 3.867f, 0.325f, 3.917f, 0.417f); // farol de neblina

            // Ponteira do escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.108f, 0.292f, 0.225f, 0.325f);
            p.Rect(Black, 0.108f, 0.292f, 0.108f + px, 0.325f);
        }
    }
}
