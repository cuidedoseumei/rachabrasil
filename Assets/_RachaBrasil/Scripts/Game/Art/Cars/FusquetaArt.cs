using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Fusqueta 1600: o besouro de 1974, motor a ar lá atrás. Medidas tiradas de fotos de
    /// referência (perfil, traseira e três-quartos) e da ficha de fábrica: 4,06 m de comprimento,
    /// 1,54 m de largura, 1,50 m de altura, 2,40 m de entre-eixos.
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
        private static readonly Color32 PlateYellow = new Color32(232, 196, 44, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "fusqueta_1600",
                inspiration = "Volkswagen Fusca 1600 1974",
                widthM = 1.54f,
                heightM = 1.50f,
                wheelbaseM = 2.40f,
                rearOverhangM = 0.87f,
                frontOverhangM = 0.79f,
                rearSideMarginM = 0.07f,
                liveRearAxle = false, // semieixos oscilantes: nada de diferencial pendurado
                drawSide = DrawSide,
                drawRear = DrawRear,
                drawWheel = CarWheelArt.Hubcap
            };
        }

        // =====================================================================
        //  PERFIL
        // =====================================================================

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,87
            float front = p.FrontAxleX; // 3,27
            float length = front + 0.79f;
            float px = p.Pixel;

            // Lataria: lanterna no para-lama traseiro, tampa do motor subindo em curva até o teto
            // redondo, para-brisa quase em pé, capô descendo até o farol no para-lama, e embaixo
            // o estribo entre os para-lamas.
            p.Poly(c.Base,
                0.20f, 0.32f, 0.21f, 0.45f, 0.235f, 0.60f, 0.26f, 0.70f, 0.29f, 0.80f,
                0.38f, 0.85f, 0.48f, 0.875f, 0.56f, 0.92f, 0.64f, 0.995f, 0.74f, 1.06f, 0.84f, 1.13f,
                0.92f, 1.20f, 1.00f, 1.28f, 1.10f, 1.35f, 1.20f, 1.395f, 1.32f, 1.435f, 1.45f, 1.477f,
                1.60f, 1.495f, 1.80f, 1.50f, 1.95f, 1.496f, 2.08f, 1.485f, 2.20f, 1.464f, 2.30f, 1.438f,
                2.38f, 1.405f, 2.44f, 1.355f, 2.50f, 1.26f, 2.56f, 1.16f, 2.61f, 1.095f, 2.68f, 1.077f,
                2.90f, 1.058f, 3.05f, 1.024f, 3.18f, 0.995f, 3.28f, 0.96f, 3.38f, 0.895f, 3.48f, 0.845f,
                3.58f, 0.79f, 3.66f, 0.745f, 3.74f, 0.705f, 3.80f, 0.69f, 3.845f, 0.665f, 3.855f, 0.57f,
                3.835f, 0.48f, 3.80f, 0.40f, 3.76f, 0.34f, 3.70f, 0.30f,
                2.90f, 0.30f, 2.84f, 0.27f, 2.79f, 0.21f, 1.22f, 0.21f, 1.21f, 0.30f,
                0.50f, 0.30f, 0.30f, 0.31f);
            p.SealBody();

            // Luz: a carroceria é toda redonda, então o meio pega luz e a parte de baixo escurece.
            // Os para-lamas saltam para fora da carroceria e pegam mais luz que as portas.
            p.Rect(c.Light, 0f, 0.90f, length, 1.03f);
            p.Poly(c.Light,
                0.29f, 0.80f, 0.45f, 0.83f, 0.65f, 0.86f, 0.85f, 0.865f, 0.98f, 0.835f, 1.12f, 0.735f,
                1.22f, 0.58f, 1.29f, 0.43f, 1.33f, 0.30f, 0.20f, 0.30f, 0.21f, 0.45f, 0.235f, 0.60f, 0.26f, 0.70f);
            p.Poly(c.Light,
                2.70f, 0.30f, 2.67f, 0.55f, 2.68f, 0.74f, 2.75f, 0.82f, 2.95f, 0.858f, 3.20f, 0.866f,
                3.45f, 0.832f, 3.65f, 0.762f, 3.79f, 0.69f, 3.855f, 0.57f, 3.835f, 0.48f, 3.80f, 0.40f,
                3.76f, 0.34f, 3.70f, 0.30f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.46f);
            p.Rect(c.Dark, 0f, 0f, length, 0.34f);
            p.Rect(c.Light, 1.10f, 1.36f, 2.40f, 1.50f); // teto
            p.TopLight(c.Lighter, 0.62f);

            // Para-lamas aparafusados: a emenda com a carroceria e o brilho na crista.
            FenderSeam(p, c,
                0.29f, 0.80f, 0.45f, 0.83f, 0.65f, 0.86f, 0.85f, 0.865f, 0.98f, 0.835f, 1.12f, 0.735f,
                1.22f, 0.58f, 1.29f, 0.43f, 1.33f, 0.30f);
            FenderSeam(p, c,
                2.70f, 0.30f, 2.67f, 0.55f, 2.68f, 0.74f, 2.75f, 0.82f, 2.95f, 0.858f, 3.20f, 0.866f,
                3.45f, 0.832f, 3.65f, 0.762f, 3.79f, 0.69f);

            // Para-brisa visto de lado: uma fatia junto à coluna.
            p.Poly(GlassMid, 2.615f, 1.09f, 2.445f, 1.352f, 2.405f, 1.352f, 2.575f, 1.09f);

            // Vidro lateral traseiro, com friso cromado em volta.
            p.Poly(Chrome, 1.07f, 0.99f, 1.03f, 1.06f, 1.05f, 1.16f, 1.10f, 1.255f, 1.19f, 1.315f,
                1.30f, 1.347f, 1.69f, 1.347f, 1.69f, 0.99f);
            p.Poly(Glass, 1.09f, 1.009f, 1.055f, 1.06f, 1.072f, 1.15f, 1.12f, 1.24f, 1.20f, 1.295f,
                1.30f, 1.327f, 1.673f, 1.327f, 1.673f, 1.009f);
            p.Poly(GlassMid, 1.10f, 1.20f, 1.12f, 1.24f, 1.20f, 1.295f, 1.30f, 1.327f, 1.673f, 1.327f, 1.673f, 1.20f);
            p.Poly(GlassLight, 1.36f, 1.009f, 1.50f, 1.327f, 1.56f, 1.327f, 1.42f, 1.009f);

            // Vidro da porta com o quebra-vento na frente.
            p.Poly(Chrome, 1.75f, 0.99f, 1.75f, 1.347f, 2.37f, 1.347f, 2.435f, 1.31f, 2.545f, 0.99f);
            p.Poly(Glass, 1.77f, 1.009f, 1.77f, 1.327f, 2.36f, 1.327f, 2.415f, 1.30f, 2.52f, 1.009f);
            p.Poly(GlassMid, 1.77f, 1.20f, 1.77f, 1.327f, 2.36f, 1.327f, 2.415f, 1.30f, 2.45f, 1.20f);
            p.Poly(GlassLight, 1.98f, 1.009f, 2.10f, 1.327f, 2.16f, 1.327f, 2.04f, 1.009f);
            p.Rect(Chrome, 2.265f, 1.009f, 2.265f + px * 1.5f, 1.327f); // coluna do quebra-vento

            // Respiro da cabine logo atrás do vidro traseiro.
            p.Poly(Black, 0.975f, 1.07f, 0.995f, 1.07f, 1.005f, 1.21f, 0.985f, 1.21f);

            // Calha do teto por cima das janelas.
            p.Rect(c.Dark, 1.06f, 1.395f, 2.42f, 1.395f + px);

            // Recortes da porta.
            p.Rect(c.Darker, 1.714f, 0.30f, 1.714f + px, 1.39f);
            p.Rect(c.Darker, 2.655f, 0.30f, 2.655f + px, 1.08f);

            // Maçaneta.
            p.Rect(Chrome, 1.74f, 0.85f, 1.91f, 0.875f);
            p.Rect(c.Dark, 1.74f, 0.85f - px, 1.91f, 0.85f);

            // Estribo preto com friso cromado, e o protetor cromado na ponta do para-lama traseiro.
            p.Rect(Rubber, 1.22f, 0.21f, 2.80f, 0.29f);
            p.Rect(Chrome, 1.34f, 0.235f, 2.72f, 0.255f);
            p.Rect(Chrome, 1.22f, 0.235f, 1.335f, 0.42f);
            p.Rect(ChromeLight, 1.24f, 0.30f, 1.28f, 0.40f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.31f, 0.42f, 0.36f);
            p.Ellipse(Well, front, 0.31f, 0.44f, 0.355f);

            // Farol no bico do para-lama, com aro cromado; pisca em cima do para-lama.
            p.Rect(Chrome, 3.79f, 0.56f, 3.86f, 0.685f);
            p.Rect(ChromeLight, 3.80f, 0.655f, 3.84f, 0.675f);
            p.Rect(HeadLamp, 3.835f, 0.575f, 3.86f, 0.665f);
            p.Rect(Chrome, 3.33f, 0.80f, 3.46f, 0.83f);
            p.Rect(LampAmber, 3.44f, 0.80f, 3.47f, 0.83f);

            // Lanterna traseira "Fafá" no para-lama.
            p.Rect(ChromeDark, 0.235f, 0.64f, 0.32f, 0.80f);
            p.Rect(LampRed, 0.235f, 0.655f, 0.30f, 0.79f);
            p.Rect(LampRedLight, 0.245f, 0.72f, 0.28f, 0.77f);

            // Venezianas da tampa do motor aparecendo na curva.
            for (int i = 0; i < 3; i++)
                p.Line(c.Darker, 0.44f + i * 0.045f, 0.83f + i * 0.02f, 0.47f + i * 0.045f, 0.86f + i * 0.02f);

            p.ClipToBody();

            // Para-choques de lâmina cromada com as garras emborrachadas nas pontas.
            p.Rect(Chrome, 0f, 0.38f, 0.36f, 0.47f);
            p.Rect(ChromeLight, 0f, 0.47f - px, 0.36f, 0.47f);
            p.Rect(ChromeDark, 0f, 0.38f, 0.36f, 0.38f + px);
            p.Rect(Black, 0f, 0.31f, 0.11f, 0.55f);
            p.Rect(Chrome, 0f, 0.40f, 0.11f, 0.44f);

            p.Rect(Chrome, 3.80f, 0.345f, length - 0.06f, 0.42f);
            p.Rect(ChromeLight, 3.80f, 0.42f - px, length - 0.06f, 0.42f);
            p.Rect(ChromeDark, 3.80f, 0.345f, length - 0.06f, 0.345f + px);
            p.Rect(Black, length - 0.12f, 0.31f, length, 0.49f);
            p.Rect(Chrome, length - 0.12f, 0.37f, length, 0.41f);

            // Um dos dois canos do escapamento, saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.06f, 0.235f, 0.26f, 0.275f);
            p.Rect(Black, 0.06f, 0.235f, 0.06f + px, 0.275f);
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

        // =====================================================================
        //  TRASEIRA
        // =====================================================================

        private static void DrawRear(BlueprintPainter p, CarPaint c)
        {
            float px = p.Pixel;

            // Teto redondo, cabine estreita e os para-lamas saltando dos lados lá embaixo.
            p.PolySym(c.Base,
                0.00f, 0.28f, 0.45f, 0.28f, 0.50f, 0.36f, 0.56f, 0.41f, 0.745f, 0.41f, 0.765f, 0.46f,
                0.772f, 0.56f, 0.765f, 0.66f, 0.74f, 0.74f, 0.69f, 0.81f, 0.62f, 0.86f, 0.575f, 0.885f,
                0.565f, 0.96f, 0.56f, 1.06f, 0.545f, 1.17f, 0.515f, 1.27f, 0.47f, 1.355f, 0.41f, 1.425f,
                0.32f, 1.47f, 0.20f, 1.494f, 0.00f, 1.50f);
            p.SealBody();

            // Teto e ombros na luz, painel de baixo na sombra.
            p.RectSym(c.Light, 0f, 1.20f, 0.80f, 1.50f);
            p.RectSym(c.Light, 0.58f, 0.58f, 0.80f, 0.80f); // bojo dos para-lamas
            p.RectSym(c.Dark, 0f, 0.28f, 0.80f, 0.50f);
            p.RectSym(c.Darker, 0f, 0.28f, 0.80f, 0.31f);
            p.TopLight(c.Lighter, 0.70f);

            // Emendas dos para-lamas.
            for (int s = -1; s <= 1; s += 2)
            {
                p.Line(c.Darker, s * 0.575f, 0.885f, s * 0.545f, 0.70f);
                p.Line(c.Darker, s * 0.545f, 0.70f, s * 0.53f, 0.42f);
            }

            // Vidro traseiro com borracha e friso, os encostos dos bancos e o retrovisor interno.
            p.PolySym(Chrome, 0.00f, 1.115f, 0.475f, 1.115f, 0.485f, 1.17f, 0.465f, 1.30f, 0.40f, 1.375f, 0.00f, 1.375f);
            p.PolySym(Glass, 0.00f, 1.13f, 0.46f, 1.13f, 0.47f, 1.17f, 0.45f, 1.295f, 0.39f, 1.36f, 0.00f, 1.36f);
            p.PolySym(GlassMid, 0.00f, 1.27f, 0.455f, 1.27f, 0.45f, 1.295f, 0.39f, 1.36f, 0.00f, 1.36f);
            p.PolySym(GlassLight, 0.00f, 1.335f, 0.41f, 1.335f, 0.39f, 1.36f, 0.00f, 1.36f);
            p.RectSym(Black, 0.10f, 1.13f, 0.38f, 1.20f);
            p.RectSym(Black, 0.14f, 1.20f, 0.34f, 1.225f);
            p.RectSym(Black, 0f, 1.28f, 0.07f, 1.31f);

            // Grade de ventilação logo abaixo do vidro.
            p.RectSym(c.Darker, 0f, 1.04f, 0.40f, 1.105f);
            for (float x = 0.0125f; x < 0.40f; x += 0.025f)
                p.RectSym(c.Light, x, 1.045f, x + px, 1.10f);

            // Venezianas da tampa do motor, em dois blocos.
            for (int i = 0; i < 4; i++)
            {
                float y = 0.915f + i * 0.028f;
                p.RectSym(c.Darker, 0.08f, y, 0.33f, y + px);
                p.RectSym(c.Lighter, 0.08f, y + px, 0.33f, y + 2f * px);
            }

            // Emblema "1600" e a maçaneta cromada da tampa, com a luz da placa.
            p.Rect(Chrome, -0.33f, 0.865f, -0.20f, 0.885f);
            p.RectSym(Chrome, 0f, 0.80f, 0.17f, 0.855f);
            p.RectSym(ChromeLight, 0f, 0.84f, 0.15f, 0.855f);
            p.RectSym(ChromeDark, 0f, 0.80f, 0.17f, 0.80f + px);

            // Placa amarela da época, entre a maçaneta e o para-choque.
            p.RectSym(Black, 0f, 0.60f, 0.21f, 0.76f);
            p.RectSym(PlateYellow, 0f, 0.61f, 0.20f, 0.75f);
            for (int i = 0; i < 3; i++)
                p.RectSym(Black, 0.025f + i * 0.055f, 0.655f, 0.055f + i * 0.055f, 0.705f);

            // Lanternas "Fafá" na traseira dos para-lamas: aro cromado, lente vermelha com o pisca embaixo.
            for (int s = -1; s <= 1; s += 2)
            {
                p.Poly(ChromeDark, s * 0.575f, 0.52f, s * 0.745f, 0.52f, s * 0.745f, 0.72f, s * 0.72f, 0.77f,
                    s * 0.66f, 0.79f, s * 0.60f, 0.77f, s * 0.575f, 0.72f);
                p.Poly(LampRed, s * 0.59f, 0.59f, s * 0.73f, 0.59f, s * 0.73f, 0.715f, s * 0.71f, 0.755f,
                    s * 0.66f, 0.772f, s * 0.61f, 0.755f, s * 0.59f, 0.715f);
                p.Poly(LampRedLight, s * 0.61f, 0.68f, s * 0.71f, 0.68f, s * 0.70f, 0.735f, s * 0.66f, 0.75f,
                    s * 0.62f, 0.735f);
            }
            p.RectSym(LampAmber, 0.59f, 0.535f, 0.73f, 0.585f);

            p.ClipToBody();

            // Lâmina cromada do para-choque que dobra nos cantos, com as duas garras.
            p.RectSym(Chrome, 0f, 0.38f, 0.80f, 0.48f);
            p.RectSym(ChromeLight, 0f, 0.48f - px, 0.80f, 0.48f);
            p.RectSym(ChromeDark, 0f, 0.38f, 0.80f, 0.38f + px);
            p.RectSym(Chrome, 0.44f, 0.31f, 0.52f, 0.55f);
            p.RectSym(ChromeLight, 0.45f, 0.53f, 0.51f, 0.55f);
            p.RectSym(Black, 0.44f, 0.40f, 0.52f, 0.445f);

            // Motor e câmbio aparecendo por baixo, e os dois canos do escapamento.
            p.RectSym(Well, 0f, 0.17f, 0.40f, 0.28f);
            for (int s = -1; s <= 1; s += 2)
            {
                p.Ellipse(ChromeDark, s * 0.24f, 0.225f, 0.042f, 0.042f);
                p.Ellipse(Black, s * 0.24f, 0.225f, 0.024f, 0.024f);
            }
        }
    }
}
