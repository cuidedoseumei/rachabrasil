using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Fusqueta 1600: o besouro de 1974, motor a ar lá atrás. A forma foi traçada numa vista de lado
    /// sem perspectiva e conferida nas fotos de um Fusca brasileiro: a traseira com a lanterna "Fafá"
    /// no para-lama, a tampa do motor com as venezianas, a orelhinha de ventilação atrás do vidro
    /// traseiro, o teto redondo, o para-brisa quase em pé, o quebra-vento, o friso cromado na lateral,
    /// o capô descendo até o farol em pé no bico do para-lama (linha 1973 em diante), o pisca em cima
    /// do para-lama, o estribo com friso e os para-choques de lâmina com as garras.
    /// Medidas da ficha de fábrica: 2,40 m de entre-eixos e 1,50 m de altura; o comprimento ficou o do
    /// traçado, 3,875 m (a ficha diz 4,06 m).
    /// </summary>
    internal static class FusquetaArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 240, 244, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 Rubber = new Color32(34, 34, 38, 255);
        private static readonly Color32 LampRed = new Color32(176, 24, 26, 255);
        private static readonly Color32 LampRedLight = new Color32(232, 70, 56, 255);
        private static readonly Color32 LampAmber = new Color32(240, 150, 40, 255);
        private static readonly Color32 HeadLamp = new Color32(250, 240, 190, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "fusqueta_1600",
                inspiration = "Volkswagen Fusca 1600 1974",
                widthM = 1.54f,
                heightM = 1.50f,
                wheelbaseM = 2.40f,
                rearOverhangM = 0.83f,
                frontOverhangM = 0.645f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.VwDome
            };
        }

        // =====================================================================
        //  PERFIL
        // =====================================================================

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,83
            float front = p.FrontAxleX; // 3,23
            float length = front + 0.645f;
            float px = p.Pixel;

            // Lataria: para-lama traseiro com a lanterna, a aba da luz de placa, a tampa do motor subindo
            // em curva até o teto redondo, para-brisa quase em pé, capô descendo até o farol no bico do
            // para-lama dianteiro, e embaixo o estribo entre os para-lamas.
            p.Poly(c.Base,
                0.16f, 0.31f, 0.175f, 0.37f, 0.195f, 0.43f, 0.215f, 0.49f, 0.235f, 0.55f, 0.25f, 0.61f,
                0.258f, 0.67f, 0.262f, 0.73f, 0.268f, 0.775f, 0.29f, 0.805f, 0.335f, 0.815f,
                0.388f, 0.858f, 0.437f, 0.917f, 0.486f, 0.97f, 0.536f, 1.019f, 0.585f, 1.068f, 0.634f, 1.105f,
                0.684f, 1.144f, 0.733f, 1.184f, 0.782f, 1.223f, 0.832f, 1.259f, 0.881f, 1.292f, 0.93f, 1.332f,
                0.98f, 1.358f, 1.03f, 1.381f, 1.08f, 1.401f, 1.13f, 1.417f, 1.18f, 1.433f, 1.23f, 1.447f,
                1.28f, 1.46f, 1.33f, 1.468f, 1.40f, 1.477f, 1.47f, 1.485f, 1.55f, 1.49f, 1.62f, 1.496f,
                1.82f, 1.496f, 1.92f, 1.49f, 2.02f, 1.483f, 2.11f, 1.47f, 2.21f, 1.45f, 2.26f, 1.44f,
                2.31f, 1.424f, 2.36f, 1.40f, 2.41f, 1.345f, 2.46f, 1.269f, 2.51f, 1.19f, 2.555f, 1.12f,
                2.59f, 1.075f, 2.64f, 1.066f, 2.75f, 1.062f, 2.85f, 1.058f, 2.95f, 1.048f, 3.05f, 1.033f,
                3.14f, 1.019f, 3.24f, 0.993f, 3.31f, 0.95f, 3.40f, 0.90f, 3.48f, 0.845f, 3.53f, 0.79f,
                3.57f, 0.755f, 3.605f, 0.73f, 3.645f, 0.59f, 3.67f, 0.50f, 3.69f, 0.41f, 3.695f, 0.35f,
                3.69f, 0.32f, 3.57f, 0.32f,
                2.88f, 0.31f, 2.78f, 0.26f, 2.66f, 0.245f, 1.33f, 0.245f, 1.22f, 0.26f, 1.18f, 0.31f,
                0.49f, 0.31f);
            p.SealBody();

            // Luz: a carroceria é toda redonda, então o meio pega luz e a parte de baixo escurece.
            // Os para-lamas saltam para fora da carroceria e pegam mais luz que as portas.
            p.Rect(c.Light, 0f, 0.90f, length, 1.03f);
            p.Poly(c.Light,
                0.30f, 0.72f, 0.38f, 0.78f, 0.49f, 0.82f, 0.60f, 0.85f, 0.70f, 0.86f, 0.80f, 0.865f,
                0.90f, 0.855f, 1.00f, 0.82f, 1.08f, 0.77f, 1.15f, 0.71f, 1.22f, 0.64f, 1.27f, 0.55f,
                1.30f, 0.45f, 1.32f, 0.35f, 1.32f, 0.26f, 0.16f, 0.26f, 0.195f, 0.43f, 0.235f, 0.55f, 0.258f, 0.67f);
            p.Poly(c.Light,
                2.68f, 0.25f, 2.68f, 0.40f, 2.71f, 0.49f, 2.79f, 0.65f, 2.92f, 0.76f, 3.06f, 0.82f,
                3.20f, 0.83f, 3.34f, 0.83f, 3.46f, 0.80f, 3.56f, 0.74f, 3.61f, 0.65f, 3.66f, 0.53f,
                3.68f, 0.42f, 3.695f, 0.35f, 3.69f, 0.32f, 2.68f, 0.25f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.46f);
            p.Rect(c.Dark, 0f, 0f, length, 0.34f);
            p.Rect(c.Light, 1.10f, 1.36f, 2.36f, 1.50f); // teto
            p.TopLight(c.Lighter, 0.62f);

            // Para-lamas aparafusados: a emenda com a carroceria e o brilho na crista.
            FenderSeam(p, c,
                0.30f, 0.72f, 0.38f, 0.78f, 0.49f, 0.82f, 0.60f, 0.85f, 0.70f, 0.86f, 0.80f, 0.865f,
                0.90f, 0.855f, 1.00f, 0.82f, 1.08f, 0.77f, 1.15f, 0.71f, 1.22f, 0.64f, 1.27f, 0.55f,
                1.30f, 0.45f, 1.32f, 0.35f, 1.32f, 0.26f);
            FenderSeam(p, c,
                2.68f, 0.30f, 2.69f, 0.40f, 2.72f, 0.50f, 2.79f, 0.65f, 2.92f, 0.76f, 3.06f, 0.82f,
                3.20f, 0.83f, 3.34f, 0.83f, 3.46f, 0.80f, 3.56f, 0.74f, 3.605f, 0.70f);

            // Vidro de trás aparecendo numa fatia junto à tampa do motor, e o para-brisa junto à coluna.
            p.Poly(GlassMid, 0.60f, 1.052f, 0.75f, 1.205f, 0.925f, 1.328f, 0.945f, 1.29f, 0.78f, 1.17f, 0.655f, 1.04f);
            p.Poly(GlassMid, 2.59f, 1.075f, 2.40f, 1.37f, 2.365f, 1.37f, 2.55f, 1.075f);

            // Vidro lateral traseiro, com friso cromado em volta.
            p.Poly(Chrome, 1.017f, 1.008f, 1.00f, 1.05f, 1.017f, 1.133f, 1.067f, 1.217f, 1.15f, 1.283f,
                1.283f, 1.325f, 1.45f, 1.342f, 1.617f, 1.342f, 1.617f, 1.008f);
            p.Poly(Glass, 1.035f, 1.026f, 1.02f, 1.055f, 1.035f, 1.128f, 1.08f, 1.203f, 1.158f, 1.265f,
                1.288f, 1.306f, 1.45f, 1.323f, 1.599f, 1.323f, 1.599f, 1.026f);
            p.Poly(GlassMid, 1.04f, 1.20f, 1.08f, 1.203f, 1.158f, 1.265f, 1.288f, 1.306f, 1.45f, 1.323f,
                1.599f, 1.323f, 1.599f, 1.20f);
            p.Poly(GlassLight, 1.30f, 1.026f, 1.44f, 1.323f, 1.50f, 1.323f, 1.36f, 1.026f);

            // Vidro da porta com o quebra-vento na frente.
            p.Poly(Chrome, 1.733f, 1.008f, 1.733f, 1.325f, 2.37f, 1.33f, 2.43f, 1.30f, 2.49f, 1.008f);
            p.Poly(Glass, 1.751f, 1.026f, 1.751f, 1.307f, 2.36f, 1.312f, 2.412f, 1.287f, 2.465f, 1.026f);
            p.Poly(GlassMid, 1.751f, 1.20f, 1.751f, 1.307f, 2.36f, 1.312f, 2.412f, 1.287f, 2.435f, 1.20f);
            p.Poly(GlassLight, 1.95f, 1.026f, 2.07f, 1.307f, 2.13f, 1.307f, 2.01f, 1.026f);
            p.Rect(Chrome, 2.225f, 1.026f, 2.225f + px * 1.5f, 1.312f); // coluna do quebra-vento

            // Orelhinha de ventilação da cabine logo atrás do vidro traseiro.
            p.Poly(Black, 0.93f, 0.985f, 0.95f, 0.99f, 0.935f, 1.07f, 0.95f, 1.148f, 0.93f, 1.15f, 0.895f, 1.07f);

            // Calha do teto por cima das janelas.
            p.Rect(c.Dark, 0.99f, 1.39f, 2.38f, 1.39f + px);

            // Recortes da porta e a emenda do capô.
            p.Rect(c.Darker, 1.67f, 0.31f, 1.67f + px, 1.39f);
            p.Rect(c.Darker, 2.617f, 0.31f, 2.617f + px, 1.066f);
            p.Line(c.Darker, 2.69f, 1.062f, 2.70f, 1.00f);
            p.Line(c.Darker, 2.70f, 1.00f, 2.74f, 0.965f);
            p.Line(c.Darker, 2.74f, 0.965f, 3.10f, 0.94f);
            p.Line(c.Darker, 3.10f, 0.94f, 3.30f, 0.895f);
            p.Line(c.Darker, 3.30f, 0.895f, 3.45f, 0.83f);

            // Friso cromado da lateral, do para-lama traseiro até o para-lama dianteiro.
            p.Line(Chrome, 0.87f, 0.89f, 1.05f, 0.915f);
            p.Rect(Chrome, 1.05f, 0.915f, 2.75f, 0.915f + px);
            p.Line(Chrome, 2.75f, 0.915f, 3.18f, 0.865f);

            // Maçaneta.
            p.Rect(Chrome, 1.69f, 0.858f, 1.883f, 0.885f);
            p.Rect(c.Dark, 1.69f, 0.858f - px, 1.883f, 0.858f);

            // Estribo preto com friso cromado, e os protetores cromados nas pontas dos para-lamas.
            p.Rect(Rubber, 1.31f, 0.242f, 2.675f, 0.308f);
            p.Rect(Chrome, 1.36f, 0.26f, 2.64f, 0.275f);
            p.Rect(Chrome, 1.22f, 0.25f, 1.33f, 0.40f);
            p.Rect(ChromeLight, 1.24f, 0.29f, 1.28f, 0.38f);
            p.Poly(Chrome, 2.665f, 0.25f, 2.79f, 0.25f, 2.74f, 0.30f, 2.665f, 0.33f);
            p.Rect(ChromeLight, 2.68f, 0.265f, 2.72f, 0.285f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.32f, 0.35f, 0.37f);
            p.Ellipse(Well, front, 0.32f, 0.35f, 0.39f);

            // Pisca em cima do para-lama dianteiro.
            p.Poly(Chrome, 3.245f, 0.85f, 3.37f, 0.885f, 3.37f, 0.82f, 3.29f, 0.832f);
            p.Rect(LampAmber, 3.37f, 0.825f, 3.405f, 0.88f);

            // Lanterna traseira "Fafá" no para-lama.
            p.Rect(ChromeDark, 0.262f, 0.54f, 0.335f, 0.72f);
            p.Rect(LampRed, 0.262f, 0.555f, 0.318f, 0.705f);
            p.Rect(LampRedLight, 0.272f, 0.63f, 0.30f, 0.685f);

            // Venezianas da tampa do motor aparecendo na curva.
            for (int i = 0; i < 4; i++)
                p.Line(c.Darker, 0.385f + i * 0.022f, 0.825f + i * 0.026f, 0.41f + i * 0.022f, 0.865f + i * 0.026f);

            p.ClipToBody();

            // Farol em pé no bico do para-lama, com o aro cromado saltando um pouco para a frente.
            p.Poly(Chrome, 3.59f, 0.745f, 3.645f, 0.745f, 3.672f, 0.585f, 3.625f, 0.585f);
            p.Line(ChromeLight, 3.60f, 0.73f, 3.635f, 0.73f);
            p.Poly(HeadLamp, 3.648f, 0.73f, 3.66f, 0.73f, 3.684f, 0.60f, 3.672f, 0.60f);

            // Retrovisor redondo preso no pé da coluna.
            p.Line(Chrome, 2.555f, 1.04f, 2.59f, 1.085f);
            p.Rect(Chrome, 2.575f, 1.075f, 2.63f, 1.12f);
            p.Rect(ChromeLight, 2.585f, 1.105f, 2.62f, 1.115f);

            // Para-choques de lâmina cromada com as garras nas pontas.
            p.Rect(Chrome, 0.02f, 0.40f, 0.28f, 0.48f);
            p.Rect(ChromeLight, 0.02f, 0.48f - px, 0.28f, 0.48f);
            p.Rect(ChromeDark, 0.02f, 0.40f, 0.28f, 0.40f + px);
            p.Rect(Rubber, 0.02f, 0.432f, 0.28f, 0.448f);
            p.Rect(Black, 0f, 0.36f, 0.08f, 0.58f);
            p.Rect(Chrome, 0f, 0.42f, 0.08f, 0.46f);

            p.Rect(Chrome, 3.69f, 0.40f, length - 0.05f, 0.48f);
            p.Rect(ChromeLight, 3.69f, 0.48f - px, length - 0.05f, 0.48f);
            p.Rect(ChromeDark, 3.69f, 0.40f, length - 0.05f, 0.40f + px);
            p.Rect(Rubber, 3.69f, 0.432f, length - 0.05f, 0.448f);
            p.Rect(Black, length - 0.075f, 0.36f, length, 0.58f);
            p.Rect(Chrome, length - 0.075f, 0.42f, length, 0.46f);

            // Um dos dois canos do escapamento, saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.04f, 0.285f, 0.20f, 0.32f);
            p.Rect(Black, 0.04f, 0.285f, 0.04f + px, 0.32f);
        }

        /// <summary>Emenda escura do para-lama e um fio de luz logo acima dela.</summary>
        private static void FenderSeam(BlueprintPainter p, CarPaint c, params float[] pointsM)
        {
            float px = p.Pixel;
            for (int i = 0; i + 3 < pointsM.Length; i += 2)
            {
                p.Line(c.Lighter, pointsM[i], pointsM[i + 1] + px, pointsM[i + 2], pointsM[i + 3] + px);
                p.Line(c.Darker, pointsM[i], pointsM[i + 1], pointsM[i + 2], pointsM[i + 3]);
            }
        }
    }
}
