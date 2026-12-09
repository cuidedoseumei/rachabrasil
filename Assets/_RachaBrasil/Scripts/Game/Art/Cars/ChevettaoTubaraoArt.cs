using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Chevettão Tubarão: sedã compacto de duas portas de 1974, o da frente inclinada ("tubarão").
    /// Medidas tiradas de fotos de referência (perfil, traseira e três-quartos) e da ficha de fábrica:
    /// 4,12 m de comprimento, 1,57 m de largura, 1,32 m de altura, 2,39 m de entre-eixos.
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
        private static readonly Color32 LampRedLight = new Color32(232, 70, 56, 255);
        private static readonly Color32 LampClear = new Color32(236, 232, 214, 255);
        private static readonly Color32 LampAmber = new Color32(240, 150, 40, 255);
        private static readonly Color32 HeadLamp = new Color32(250, 240, 190, 255);
        private static readonly Color32 PlateYellow = new Color32(232, 196, 44, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "chevettao_tubarao",
                inspiration = "Chevrolet Chevette 1974 (frente \"Tubarão\")",
                widthM = 1.57f,
                heightM = 1.324f,
                wheelbaseM = 2.39f,
                rearOverhangM = 1.04f,
                frontOverhangM = 0.69f,
                rearSideMarginM = 0.08f,
                liveRearAxle = true,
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
            float rear = p.RearAxleX;   // 1,04
            float front = p.FrontAxleX; // 3,43
            float length = front + 0.69f;
            float px = p.Pixel;

            // Lataria: sobe pela traseira, tampa do porta-malas, vidro traseiro bem deitado, teto,
            // para-brisa, capô caindo até o bico inclinado para a frente, saia e soleira.
            p.Poly(c.Base,
                0.17f, 0.33f, 0.11f, 0.47f, 0.075f, 0.60f, 0.05f, 0.74f, 0.045f, 0.80f,
                0.07f, 0.825f, 0.12f, 0.835f,
                0.62f, 0.893f, 0.72f, 0.94f, 0.93f, 1.08f, 1.13f, 1.206f, 1.30f, 1.278f, 1.42f, 1.306f,
                1.80f, 1.322f, 2.10f, 1.324f, 2.30f, 1.312f, 2.38f, 1.296f, 2.43f, 1.268f,
                2.90f, 0.878f, 3.30f, 0.850f, 3.68f, 0.806f, 3.92f, 0.760f, 4.03f, 0.715f,
                4.085f, 0.675f, 4.085f, 0.64f, 4.06f, 0.56f, 4.02f, 0.49f, 4.00f, 0.42f,
                3.96f, 0.33f, 3.90f, 0.275f, 3.80f, 0.255f,
                3.05f, 0.225f, 1.42f, 0.225f, 0.68f, 0.245f, 0.40f, 0.275f);
            p.SealBody();

            // Luz: o ombro acima do vinco pega o céu; a parte de baixo entra para dentro e escurece.
            p.Rect(c.Light, 0f, 0.705f, length, 0.875f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.40f);
            p.Rect(c.Dark, 0f, 0f, length, 0.30f);
            p.Rect(c.Darker, 0f, 0f, length, 0.225f + px);
            p.Rect(c.Lighter, 0.05f, 0.705f - px, 4.07f, 0.705f); // vinco que corre o carro inteiro
            p.Rect(c.Light, 1.30f, 1.275f, 2.42f, 1.40f);         // teto
            p.TopLight(c.Lighter, 0.60f);

            // Vidro traseiro e para-brisa aparecem de lado como uma fatia junto ao contorno.
            p.Poly(GlassMid, 0.755f, 0.975f, 0.93f, 1.092f, 1.13f, 1.218f, 1.17f, 1.196f, 0.97f, 1.07f, 0.80f, 0.955f);
            p.Poly(GlassMid, 2.88f, 0.885f, 2.42f, 1.268f, 2.36f, 1.268f, 2.81f, 0.885f);

            // Vidro lateral traseiro (basculante) e vidro da porta.
            p.Poly(Glass, 1.01f, 0.87f, 1.00f, 0.91f, 1.26f, 1.20f, 1.30f, 1.228f, 1.36f, 1.24f, 1.685f, 1.24f, 1.685f, 0.87f);
            p.Poly(Glass, 1.77f, 0.87f, 1.77f, 1.24f, 2.325f, 1.24f, 2.72f, 0.87f);
            // Reflexos.
            p.Poly(GlassMid, 1.77f, 1.10f, 1.77f, 1.24f, 2.325f, 1.24f, 2.475f, 1.10f);
            p.Poly(GlassLight, 2.02f, 0.87f, 2.22f, 1.24f, 2.30f, 1.24f, 2.10f, 0.87f);
            p.Poly(GlassMid, 1.17f, 1.10f, 1.26f, 1.20f, 1.30f, 1.228f, 1.36f, 1.24f, 1.685f, 1.24f, 1.685f, 1.10f);
            p.Poly(GlassLight, 1.38f, 0.87f, 1.52f, 1.24f, 1.58f, 1.24f, 1.44f, 0.87f);

            // Friso cromado na base dos vidros.
            p.Rect(Chrome, 1.00f, 0.87f - px, 2.73f, 0.87f);

            // Calha do teto por cima das janelas.
            p.Rect(c.Dark, 1.34f, 1.266f, 2.40f, 1.266f + px);

            // Retrovisor cromado na porta, junto da coluna.
            p.Rect(Chrome, 2.56f, 0.87f, 2.65f, 0.955f);
            p.Rect(ChromeLight, 2.56f, 0.955f - px, 2.65f, 0.955f);

            // Recortes da porta.
            p.Rect(c.Darker, 1.735f, 0.27f, 1.735f + px, 0.86f);
            p.Rect(c.Darker, 2.89f, 0.30f, 2.89f + px, 0.86f);

            // Maçaneta.
            p.Rect(Chrome, 1.82f, 0.745f, 1.98f, 0.775f);
            p.Rect(c.Dark, 1.82f, 0.745f - px, 1.98f, 0.745f);

            // Friso cromado da soleira.
            p.Rect(Chrome, 1.40f, 0.245f, 3.08f, 0.275f);

            // Caixas de roda com o filete cromado na borda.
            float trim = Mathf.Max(0.022f, px);
            p.Ellipse(Chrome, rear, 0.289f, 0.345f + trim, 0.335f + trim);
            p.Ellipse(Chrome, front, 0.289f, 0.345f + trim, 0.335f + trim);
            p.Ellipse(Well, rear, 0.289f, 0.345f, 0.335f);
            p.Ellipse(Well, front, 0.289f, 0.345f, 0.335f);

            // Farol redondo embutido no bico, com aro cromado, e pisca na saia.
            p.Rect(Black, 3.99f, 0.50f, 4.10f, 0.655f);
            p.Rect(Chrome, 4.02f, 0.525f, 4.10f, 0.645f);
            p.Rect(HeadLamp, 4.045f, 0.545f, 4.10f, 0.625f);
            p.Rect(LampAmber, 3.94f, 0.345f, 4.00f, 0.395f);

            // Lanterna traseira (vista de canto).
            p.Rect(LampRed, 0.03f, 0.605f, 0.10f, 0.715f);

            p.ClipToBody();

            // Para-choques cromados que abraçam os cantos; garra na dianteira.
            p.Rect(Chrome, 0f, 0.47f, 0.30f, 0.545f);
            p.Rect(ChromeLight, 0f, 0.545f - px, 0.30f, 0.545f);
            p.Rect(ChromeDark, 0f, 0.47f, 0.30f, 0.47f + px);

            p.Rect(Chrome, 3.84f, 0.42f, length, 0.495f);
            p.Rect(ChromeLight, 3.84f, 0.495f - px, length, 0.495f);
            p.Rect(ChromeDark, 3.84f, 0.42f, length, 0.42f + px);
            p.Rect(Chrome, length - 0.045f, 0.385f, length, 0.54f); // garra

            // Ponteira do escapamento saindo por baixo, do lado direito.
            p.Rect(ChromeDark, 0.05f, 0.255f, 0.24f, 0.30f);
            p.Rect(Black, 0.05f, 0.255f, 0.05f + px, 0.30f);
        }

        // =====================================================================
        //  TRASEIRA
        // =====================================================================

        private static void DrawRear(BlueprintPainter p, CarPaint c)
        {
            float px = p.Pixel;

            // Para-lamas bojudos embaixo, ombro, cabine afinando para o teto abaulado.
            p.PolySym(c.Base,
                0.00f, 0.28f, 0.70f, 0.28f, 0.755f, 0.34f, 0.785f, 0.50f, 0.785f, 0.72f, 0.765f, 0.82f,
                0.735f, 0.875f, 0.715f, 0.90f, 0.56f, 1.275f, 0.50f, 1.312f, 0.30f, 1.324f, 0.00f, 1.324f);
            p.SealBody();

            // Teto, tampa do porta-malas (vista um pouco de cima) e painel traseiro.
            p.RectSym(c.Light, 0f, 1.27f, 0.80f, 1.40f);
            p.RectSym(c.Light, 0f, 0.82f, 0.80f, 0.925f);
            p.RectSym(c.Lighter, 0f, 0.80f, 0.80f, 0.82f + px);
            p.RectSym(c.Dark, 0f, 0.47f, 0.80f, 0.575f);
            p.RectSym(c.Darker, 0f, 0.575f - px, 0.72f, 0.575f); // vinco abaixo das lanternas
            p.RectSym(c.Dark, 0f, 0.28f, 0.80f, 0.47f);
            p.RectSym(c.Darker, 0f, 0.28f, 0.80f, 0.31f);
            p.TopLight(c.Lighter, 1.20f);

            // Vidro traseiro, com o topo refletindo o céu e o contorno dos dois bancos.
            p.PolySym(Glass, 0.00f, 0.935f, 0.655f, 0.935f, 0.53f, 1.262f, 0.00f, 1.262f);
            p.PolySym(GlassMid, 0.00f, 1.17f, 0.565f, 1.17f, 0.53f, 1.262f, 0.00f, 1.262f);
            p.PolySym(GlassLight, 0.00f, 1.235f, 0.54f, 1.235f, 0.53f, 1.262f, 0.00f, 1.262f);
            p.RectSym(Black, 0.12f, 0.935f, 0.44f, 1.03f);
            p.RectSym(Black, 0.16f, 1.03f, 0.40f, 1.06f);
            p.RectSym(Black, 0f, 1.13f, 0.09f, 1.17f); // retrovisor interno

            // Lanternas retangulares deitadas: vermelho por fora, luz de ré clara por dentro.
            p.RectSym(Black, 0.40f, 0.595f, 0.725f, 0.725f);
            p.RectSym(LampRed, 0.50f, 0.605f, 0.715f, 0.715f);
            p.RectSym(LampRedLight, 0.52f, 0.655f, 0.70f, 0.70f);
            p.RectSym(LampClear, 0.41f, 0.605f, 0.50f, 0.715f);

            // Miolo da fechadura do porta-malas.
            p.Ellipse(Chrome, 0f, 0.785f, Mathf.Max(0.022f, px), Mathf.Max(0.022f, px));

            // Placa amarela da época, pendurada abaixo do para-choque.
            p.RectSym(Black, 0f, 0.30f, 0.20f, 0.455f);
            p.RectSym(PlateYellow, 0f, 0.31f, 0.19f, 0.445f);
            for (int i = 0; i < 3; i++)
                p.RectSym(Black, 0.025f + i * 0.055f, 0.355f, 0.055f + i * 0.055f, 0.405f);

            p.ClipToBody();

            // Para-choque cromado de ponta a ponta.
            p.RectSym(Chrome, 0f, 0.47f, 0.815f, 0.545f);
            p.RectSym(ChromeLight, 0f, 0.545f - px, 0.815f, 0.545f);
            p.RectSym(ChromeDark, 0f, 0.47f, 0.815f, 0.47f + px);

            // Retrovisor do motorista e ponteira do escapamento à direita.
            p.Rect(Chrome, -0.835f, 0.895f, -0.72f, 0.965f);
            p.Rect(ChromeDark, -0.76f, 0.895f, -0.72f, 0.925f);
            p.Ellipse(ChromeDark, 0.40f, 0.235f, 0.042f, 0.042f);
            p.Ellipse(Black, 0.40f, 0.235f, 0.022f, 0.022f);
        }
    }
}
