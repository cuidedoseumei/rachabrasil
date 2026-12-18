using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Opalão 4100: o cupê de duas portas sem coluna central de 1975, seis-em-linha na frente.
    /// Medidas tiradas de fotos de referência (perfil, traseira e três-quartos) e da ficha de fábrica:
    /// 4,58 m de comprimento, 1,76 m de largura, 1,36 m de altura, 2,67 m de entre-eixos.
    /// </summary>
    internal static class OpalaoArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 240, 244, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 LampRed = new Color32(160, 20, 24, 255);
        private static readonly Color32 LampAmber = new Color32(240, 150, 40, 255);
        private static readonly Color32 HeadLamp = new Color32(250, 240, 190, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "opalao_4100",
                inspiration = "Chevrolet Opala Cupê 4100 1975",
                widthM = 1.76f,
                heightM = 1.37f,
                wheelbaseM = 2.67f,
                rearOverhangM = 1.22f,
                frontOverhangM = 0.69f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.FullDomeCap,
                drawPaintedWheel = CarWheelArt.FullDomeCap
            };
        }

        // =====================================================================
        //  PERFIL
        // =====================================================================

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 1,22
            float front = p.FrontAxleX; // 3,89
            float length = front + 0.69f;
            float px = p.Pixel;

            // Lataria: traseira reta e alta, tampa do porta-malas comprida, caída "fastback" até o
            // teto curto, para-brisa deitado e o capô longo e reto até a frente quase vertical.
            p.Poly(c.Base,
                0.03f, 0.38f, 0.025f, 0.60f, 0.03f, 0.86f, 0.05f, 0.89f, 0.20f, 0.91f, 0.50f, 0.95f,
                0.78f, 1.00f, 0.95f, 1.04f, 1.20f, 1.11f, 1.45f, 1.21f, 1.70f, 1.31f, 1.88f, 1.36f,
                2.55f, 1.365f, 2.64f, 1.345f, 2.72f, 1.30f, 3.20f, 0.985f, 3.80f, 0.975f, 4.33f, 0.96f,
                4.42f, 0.93f, 4.475f, 0.88f, 4.495f, 0.70f, 4.475f, 0.50f, 4.43f, 0.40f, 4.36f, 0.35f,
                4.20f, 0.33f, 0.40f, 0.33f, 0.15f, 0.355f);
            p.SealBody();

            // Luz: o vinco da cintura corre o carro inteiro; acima dele a lataria pega o céu.
            p.Rect(c.Light, 0f, 0.90f, length, 1.00f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.90f), 0f, 0f, length, 0.50f);
            p.Rect(c.Dark, 0f, 0f, length, 0.40f);
            p.Rect(c.Light, 1.60f, 1.30f, 2.70f, 1.40f); // teto
            p.TopLight(c.Lighter, 0.94f);
            p.Rect(c.Lighter, 0.03f, 0.90f, 4.45f, 0.90f + px);
            p.Rect(c.Darker, 0.03f, 0.90f - px, 4.45f, 0.90f);

            // Vidro traseiro bem deitado, visto de lado como uma fatia ao longo da caída.
            p.Poly(GlassMid, 1.88f, 1.345f, 1.70f, 1.295f, 1.45f, 1.195f, 1.22f, 1.10f, 1.26f, 1.10f,
                1.48f, 1.19f, 1.72f, 1.285f, 1.88f, 1.325f);
            // Para-brisa.
            p.Poly(GlassMid, 3.17f, 0.99f, 2.70f, 1.30f, 2.65f, 1.30f, 3.11f, 0.99f);

            // Vidros laterais sem coluna do meio (cupê "hardtop"), com friso cromado em volta.
            p.Poly(Chrome, 1.50f, 0.965f, 1.44f, 1.02f, 1.86f, 1.325f, 2.60f, 1.325f, 3.17f, 0.965f);
            p.Poly(Glass, 1.53f, 0.98f, 1.48f, 1.02f, 1.88f, 1.31f, 2.59f, 1.31f, 3.13f, 0.98f);
            p.Poly(GlassMid, 1.75f, 1.21f, 1.88f, 1.31f, 2.59f, 1.31f, 2.73f, 1.21f);
            p.Poly(GlassLight, 2.30f, 0.98f, 2.44f, 1.31f, 2.50f, 1.31f, 2.36f, 0.98f);
            p.Poly(GlassLight, 1.70f, 0.98f, 1.82f, 1.23f, 1.87f, 1.23f, 1.76f, 0.98f);
            p.Rect(Chrome, 2.06f, 0.98f, 2.06f + px, 1.31f);  // encontro do vidro da porta com o traseiro
            p.Rect(Chrome, 2.80f, 0.98f, 2.80f + px, 1.24f);  // quebra-vento

            // Retrovisor cromado na porta.
            p.Rect(Chrome, 2.88f, 0.95f, 2.97f, 1.02f);
            p.Rect(ChromeLight, 2.88f, 1.02f - px, 2.97f, 1.02f);

            // Recortes da porta e maçaneta perto da traseira da porta.
            p.Rect(c.Darker, 2.01f, 0.36f, 2.01f + px, 0.96f);
            p.Rect(c.Darker, 3.17f, 0.36f, 3.17f + px, 0.96f);
            p.Rect(Chrome, 2.05f, 0.80f, 2.22f, 0.83f);
            p.Rect(c.Dark, 2.05f, 0.80f - px, 2.22f, 0.80f);

            // Letreiro "Opala" no para-lama traseiro.
            p.Rect(Chrome, 0.18f, 0.68f, 0.33f, 0.70f);

            // Friso cromado da soleira.
            p.Rect(Chrome, 1.60f, 0.335f, 3.52f, 0.36f);

            // Caixas de roda com friso cromado na borda.
            float trim = Mathf.Max(0.022f, px);
            p.Ellipse(Chrome, rear, 0.31f, 0.38f + trim, 0.33f + trim);
            p.Ellipse(Chrome, front, 0.31f, 0.37f + trim, 0.37f + trim);
            p.Ellipse(Well, rear, 0.31f, 0.38f, 0.33f);
            p.Ellipse(Well, front, 0.31f, 0.37f, 0.37f);

            // Farol com aro cromado e a lanterna dianteira dobrando o canto do para-lama.
            p.Rect(Chrome, 4.42f, 0.66f, 4.50f, 0.84f);
            p.Rect(HeadLamp, 4.475f, 0.72f, 4.50f, 0.82f);
            p.Rect(LampAmber, 4.43f, 0.68f, 4.47f, 0.71f);

            // Lanterna traseira (vista de canto).
            p.Rect(LampRed, 0.025f, 0.63f, 0.06f, 0.77f);

            p.ClipToBody();

            // Para-choques cromados de lâmina que dobram nos cantos.
            p.Rect(Chrome, 0f, 0.45f, 0.30f, 0.53f);
            p.Rect(ChromeLight, 0f, 0.53f - px, 0.30f, 0.53f);
            p.Rect(ChromeDark, 0f, 0.45f, 0.30f, 0.45f + px);

            p.Rect(Chrome, 4.28f, 0.55f, length, 0.61f);
            p.Rect(ChromeLight, 4.28f, 0.61f - px, length, 0.61f);
            p.Rect(ChromeDark, 4.28f, 0.55f, length, 0.55f + px);

            // Ponteira do escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.05f, 0.26f, 0.28f, 0.30f);
            p.Rect(Black, 0.05f, 0.26f, 0.05f + px, 0.30f);
        }
    }
}
