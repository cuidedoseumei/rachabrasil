using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Mavericão V8: o cupê fastback de 1974 com o V8 302 e as faixas pretas na lateral.
    /// Medidas tiradas de fotos de referência (perfil, traseira e três-quartos) e da ficha de fábrica:
    /// 4,56 m de comprimento, 1,79 m de largura, 1,33 m de altura, 2,62 m de entre-eixos.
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
        private static readonly Color32 Panel = new Color32(30, 30, 34, 255);
        private static readonly Color32 LampRed = new Color32(166, 20, 24, 255);
        private static readonly Color32 LampRedLight = new Color32(228, 62, 52, 255);
        private static readonly Color32 LampClear = new Color32(236, 232, 214, 255);
        private static readonly Color32 PlateYellow = new Color32(232, 196, 44, 255);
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
                rearOverhangM = 1.14f,
                frontOverhangM = 0.80f,
                rearSideMarginM = 0.05f,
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
            float rear = p.RearAxleX;   // 1,14
            float front = p.FrontAxleX; // 3,76
            float length = front + 0.80f;
            float px = p.Pixel;

            // Lataria: rabo curto e alto, caída fastback comprida desde o teto, para-brisa deitado
            // e o capô longo descendo até o bico.
            p.Poly(c.Base,
                0.06f, 0.47f, 0.055f, 0.65f, 0.06f, 0.85f, 0.09f, 0.87f, 0.28f, 0.89f, 0.40f, 0.913f,
                0.53f, 0.946f, 0.66f, 0.982f, 0.79f, 1.018f, 0.91f, 1.062f, 1.04f, 1.105f, 1.16f, 1.149f,
                1.27f, 1.203f, 1.38f, 1.228f, 1.43f, 1.254f, 1.65f, 1.275f, 1.87f, 1.304f, 1.97f, 1.322f,
                2.14f, 1.33f, 2.30f, 1.318f, 2.42f, 1.298f, 2.49f, 1.275f, 2.95f, 0.945f, 3.27f, 0.922f,
                3.55f, 0.906f, 3.76f, 0.895f, 4.02f, 0.873f, 4.14f, 0.86f, 4.27f, 0.83f, 4.40f, 0.80f,
                4.50f, 0.77f, 4.53f, 0.75f, 4.535f, 0.62f, 4.50f, 0.52f, 4.46f, 0.50f, 4.40f, 0.43f,
                4.33f, 0.39f, 4.21f, 0.33f, 4.10f, 0.29f, 3.40f, 0.28f, 1.55f, 0.28f, 0.80f, 0.35f,
                0.40f, 0.385f, 0.22f, 0.42f, 0.15f, 0.47f);
            p.SealBody();

            // Luz: o ombro e o capô pegam o céu; a parte de baixo entra para dentro e escurece.
            p.Rect(c.Light, 0f, 0.72f, length, 0.95f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.46f);
            p.Rect(c.Dark, 0f, 0f, length, 0.33f);
            p.Rect(c.Light, 1.50f, 1.27f, 2.45f, 1.40f); // teto
            p.TopLight(c.Lighter, 0.80f);
            p.Rect(c.Lighter, 0.10f, 0.72f - px, 4.45f, 0.72f); // vinco do ombro

            // Faixa preta "GT" correndo a lateral, com o friso fino da cor do carro no meio.
            p.Rect(Black, 0.08f, 0.51f, 4.18f, 0.565f);
            p.Rect(c.Dark, 0.08f, 0.535f, 4.18f, 0.535f + px);

            // Vidro traseiro deitado, visto de lado como uma fatia ao longo da caída.
            p.Poly(GlassMid, 1.40f, 1.23f, 1.16f, 1.135f, 0.92f, 1.05f, 0.96f, 1.05f, 1.18f, 1.125f, 1.40f, 1.21f);
            // Para-brisa.
            p.Poly(GlassMid, 2.93f, 0.955f, 2.50f, 1.265f, 2.45f, 1.265f, 2.88f, 0.955f);

            // Vidro traseiro lateral (triangular, acompanha a caída) e vidro da porta, com friso cromado.
            p.Poly(Chrome, 1.20f, 0.96f, 1.56f, 1.265f, 2.47f, 1.265f, 2.96f, 0.91f, 2.96f, 0.90f, 1.20f, 0.90f);
            p.Poly(Glass, 1.25f, 0.975f, 1.58f, 1.25f, 1.725f, 1.25f, 1.725f, 0.975f);
            p.Poly(Glass, 1.755f, 0.92f, 1.755f, 1.25f, 2.45f, 1.25f, 2.90f, 0.92f);
            p.Poly(GlassMid, 1.47f, 1.16f, 1.58f, 1.25f, 1.725f, 1.25f, 1.725f, 1.16f);
            p.Poly(GlassMid, 1.755f, 1.16f, 1.755f, 1.25f, 2.45f, 1.25f, 2.57f, 1.16f);
            p.Poly(GlassLight, 2.05f, 0.92f, 2.18f, 1.25f, 2.24f, 1.25f, 2.11f, 0.92f);
            p.Poly(GlassLight, 1.45f, 0.975f, 1.55f, 1.20f, 1.59f, 1.20f, 1.50f, 0.975f);
            p.Rect(c.Base, 1.20f, 0.90f, 1.75f, 0.975f - px);  // a lataria sobe atrás da porta
            p.Rect(c.Base, 1.725f, 0.90f, 2.96f, 0.92f - px);
            p.Rect(Chrome, 1.725f, 0.92f, 1.755f, 1.25f);       // coluna cromada entre os vidros

            // Retrovisor "bala" preto no canto da porta.
            p.Rect(Black, 2.47f, 0.92f, 2.50f, 0.95f);
            p.Rect(Black, 2.45f, 0.95f, 2.62f, 1.00f);

            // Recortes da porta e maçaneta.
            p.Rect(c.Darker, 1.74f, 0.29f, 1.74f + px, 0.90f);
            p.Rect(c.Darker, 2.96f, 0.29f, 2.96f + px, 0.90f);
            p.Rect(Chrome, 1.78f, 0.84f, 1.94f, 0.865f);
            p.Rect(c.Dark, 1.78f, 0.84f - px, 1.94f, 0.84f);

            // Emblemas: "MAVERICK" no para-lama dianteiro e a plaquinha "302-V8" na frente da roda.
            p.Rect(Chrome, 3.11f, 0.60f, 3.29f, 0.62f);
            p.Rect(Black, 3.93f, 0.47f, 4.18f, 0.54f);
            p.Rect(BadgeRed, 3.95f, 0.49f, 4.16f, 0.52f);

            // Caixas de roda, bem justas no pneu.
            p.Ellipse(Well, rear, 0.315f, 0.36f, 0.34f);
            p.Ellipse(Well, front, 0.315f, 0.38f, 0.335f);

            // Lanterna traseira (vista de canto).
            p.Rect(LampRed, 0.055f, 0.66f, 0.085f, 0.76f);

            p.ClipToBody();

            // Para-choques cromados: o de trás dobra o canto bem alto, o da frente é uma lâmina fina.
            p.Rect(Chrome, 0f, 0.50f, 0.26f, 0.62f);
            p.Rect(ChromeLight, 0f, 0.62f - px, 0.26f, 0.62f);
            p.Rect(ChromeDark, 0f, 0.50f, 0.26f, 0.50f + px);

            p.Rect(Chrome, 4.30f, 0.47f, length, 0.52f);
            p.Rect(ChromeLight, 4.30f, 0.52f - px, length, 0.52f);
            p.Rect(ChromeDark, 4.30f, 0.47f, length, 0.47f + px);

            // Ponteira do escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.08f, 0.30f, 0.30f, 0.345f);
            p.Rect(Black, 0.08f, 0.30f, 0.08f + px, 0.345f);
        }

        // =====================================================================
        //  TRASEIRA
        // =====================================================================

        private static void DrawRear(BlueprintPainter p, CarPaint c)
        {
            float px = p.Pixel;

            // Traseira larga e reta, colunas largas do fastback afinando até o teto.
            p.PolySym(c.Base,
                0.00f, 0.36f, 0.70f, 0.36f, 0.80f, 0.40f, 0.86f, 0.46f, 0.895f, 0.55f, 0.895f, 0.80f,
                0.88f, 0.86f, 0.84f, 0.89f, 0.70f, 0.91f, 0.66f, 0.94f, 0.62f, 1.05f, 0.57f, 1.17f,
                0.50f, 1.27f, 0.40f, 1.32f, 0.25f, 1.33f, 0.00f, 1.335f);
            p.SealBody();

            // Teto e tampa do porta-malas (vista um pouco de cima) na luz; embaixo na sombra.
            p.RectSym(c.Light, 0f, 1.26f, 0.90f, 1.40f);
            p.RectSym(c.Light, 0f, 0.865f, 0.90f, 0.95f);
            p.RectSym(c.Dark, 0f, 0.36f, 0.90f, 0.47f);
            p.RectSym(c.Darker, 0f, 0.36f, 0.90f, 0.39f);
            p.TopLight(c.Lighter, 0.86f);

            // Vidro traseiro grande e deitado, com friso cromado e os bancos lá dentro.
            p.PolySym(Chrome, 0.00f, 0.935f, 0.60f, 0.935f, 0.56f, 1.06f, 0.49f, 1.18f, 0.42f, 1.27f, 0.00f, 1.27f);
            p.PolySym(Glass, 0.00f, 0.95f, 0.58f, 0.95f, 0.545f, 1.06f, 0.48f, 1.17f, 0.41f, 1.255f, 0.00f, 1.255f);
            p.PolySym(GlassMid, 0.00f, 1.17f, 0.48f, 1.17f, 0.41f, 1.255f, 0.00f, 1.255f);
            p.PolySym(GlassLight, 0.00f, 1.23f, 0.43f, 1.23f, 0.41f, 1.255f, 0.00f, 1.255f);
            p.RectSym(Black, 0.12f, 0.95f, 0.44f, 1.03f);
            p.RectSym(Black, 0f, 1.15f, 0.08f, 1.18f); // retrovisor interno

            // Painel preto entre as lanternas com o letreiro FORD em cima.
            p.RectSym(Panel, 0f, 0.63f, 0.865f, 0.84f);
            p.RectSym(c.Darker, 0f, 0.84f, 0.865f, 0.84f + px);
            for (int i = 0; i < 4; i++)
                p.Rect(c.Base, -0.13f + i * 0.07f, 0.805f, -0.09f + i * 0.07f, 0.825f);

            // Três lanternas retangulares de cada lado: a de dentro é a luz de ré.
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = 0; i < 3; i++)
                {
                    float x0 = 0.40f + i * 0.145f;
                    float x1 = x0 + 0.13f;
                    p.Rect(ChromeDark, s * x0, 0.665f, s * x1, 0.785f);
                    p.Rect(i == 0 ? LampClear : LampRed, s * (x0 + 0.012f), 0.677f, s * (x1 - 0.012f), 0.773f);
                    if (i > 0)
                        p.Rect(LampRedLight, s * (x0 + 0.03f), 0.73f, s * (x1 - 0.03f), 0.76f);
                }
            }

            // Emblema redondo no meio do painel.
            p.Ellipse(ChromeDark, 0f, 0.72f, 0.062f, 0.062f);
            p.Ellipse(Chrome, 0f, 0.72f, 0.048f, 0.048f);
            p.Ellipse(ChromeLight, -0.014f, 0.735f, 0.016f, 0.016f);

            p.ClipToBody();

            // Para-choque cromado de ponta a ponta, logo abaixo das lanternas.
            p.RectSym(Chrome, 0f, 0.52f, 0.91f, 0.62f);
            p.RectSym(ChromeLight, 0f, 0.62f - px, 0.91f, 0.62f);
            p.RectSym(ChromeDark, 0f, 0.52f, 0.91f, 0.52f + px);

            // Placa amarela da época abaixo do para-choque.
            p.RectSym(Black, 0f, 0.35f, 0.21f, 0.50f);
            p.RectSym(PlateYellow, 0f, 0.36f, 0.20f, 0.49f);
            for (int i = 0; i < 3; i++)
                p.RectSym(Black, 0.025f + i * 0.055f, 0.405f, 0.055f + i * 0.055f, 0.455f);

            // Duas ponteiras de escapamento, uma de cada lado.
            for (int s = -1; s <= 1; s += 2)
            {
                p.Ellipse(ChromeDark, s * 0.68f, 0.31f, 0.045f, 0.045f);
                p.Ellipse(Black, s * 0.68f, 0.31f, 0.026f, 0.026f);
            }
        }
    }
}
