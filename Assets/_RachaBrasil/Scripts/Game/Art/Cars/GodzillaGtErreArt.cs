using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Godzilla GT-Erre: o Nissan GT-R cupê de 2020 (R35), vendido no Brasil. A forma foi traçada numa
    /// vista de lado sem perspectiva: traseira alta e curta com o aerofólio em cima do porta-malas, teto
    /// em arco caindo até a traseira, para-brisa deitado e o capô comprido descendo até o bico. Detalhes:
    /// as lanternas redondas, o filete cromado na coluna, a tampa do tanque redonda, as ponteiras, o
    /// difusor preto com as aletas, o vidro lateral com a coluna preta, a porta com a maçaneta, o
    /// retrovisor, a saída de ar do para-lama da frente com a barra cromada, o farol puxado para trás, o
    /// refletor claro, a luz de dia no bico, o lábio preto, a soleira preta e as rodas grafite de cinco
    /// raios que se abrem em quinze pontas, da vista de lado. Medidas: 2,78 m de entre-eixos e 1,37 m de
    /// altura; o comprimento ficou o do traçado, 4,51 m.
    /// </summary>
    internal static class GodzillaGtErreArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 BlackLight = new Color32(70, 72, 80, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 Tip = new Color32(120, 124, 132, 255);
        private static readonly Color32 LampRed = new Color32(196, 30, 36, 255);
        private static readonly Color32 LampDark = new Color32(70, 24, 28, 255);
        private static readonly Color32 LampHousing = new Color32(150, 156, 166, 255);
        private static readonly Color32 LampClear = new Color32(204, 208, 214, 255);
        private static readonly Color32 LampLed = new Color32(230, 238, 246, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "godzilla_gt_erre",
                inspiration = "Nissan GT-R 2020 (R35)",
                widthM = 1.895f,
                heightM = 1.38f,
                wheelbaseM = 2.78f,
                rearOverhangM = 0.909f,
                frontOverhangM = 0.823f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.GtrFifteen
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,909
            float front = p.FrontAxleX; // 3,689
            float length = front + 0.823f;
            float px = p.Pixel;

            // Lataria: traseira alta e curta, teto em arco caindo até a traseira, para-brisa deitado e o
            // capô comprido descendo até o bico.
            p.Poly(c.Base,
                0.008f, 0.377f, 0.004f, 0.433f, 0.008f, 0.525f, 0.011f, 0.591f, 0.033f, 0.69f, 0.064f, 0.788f,
                0.105f, 0.867f, 0.138f, 0.946f, 0.15f, 0.977f, 0.2f, 0.985f, 0.3f, 1f, 0.483f, 1.018f,
                0.633f, 1.051f, 0.72f, 1.087f, 0.78f, 1.113f, 0.84f, 1.139f, 0.9f, 1.161f, 0.96f, 1.183f,
                1.02f, 1.205f, 1.08f, 1.223f, 1.14f, 1.242f, 1.2f, 1.257f, 1.26f, 1.272f, 1.32f, 1.286f,
                1.38f, 1.301f, 1.44f, 1.312f, 1.56f, 1.334f, 1.62f, 1.338f, 1.68f, 1.348f, 1.74f, 1.352f,
                1.8f, 1.36f, 1.86f, 1.363f, 1.92f, 1.367f, 1.98f, 1.371f, 2.1f, 1.371f, 2.16f, 1.367f,
                2.22f, 1.363f, 2.28f, 1.356f, 2.34f, 1.348f, 2.4f, 1.334f, 2.46f, 1.319f, 2.52f, 1.293f,
                2.58f, 1.268f, 2.64f, 1.238f, 2.7f, 1.209f, 2.76f, 1.179f, 2.82f, 1.149f, 2.88f, 1.117f,
                2.94f, 1.084f, 3f, 1.05f, 3.06f, 1.018f, 3.12f, 1.006f, 3.18f, 0.999f, 3.3f, 0.988f,
                3.42f, 0.977f, 3.54f, 0.965f, 3.66f, 0.948f, 3.78f, 0.929f, 3.9f, 0.903f, 4.02f, 0.874f,
                4.08f, 0.855f, 4.14f, 0.833f, 4.2f, 0.811f, 4.26f, 0.781f, 4.32f, 0.749f, 4.38f, 0.709f,
                4.44f, 0.63f, 4.464f, 0.591f, 4.49f, 0.512f, 4.492f, 0.46f, 4.475f, 0.361f, 4.458f, 0.295f,
                4.5f, 0.23f, 4.517f, 0.197f, 4.367f, 0.172f, 4.1f, 0.148f, 3.3f, 0.133f, 1.3f, 0.138f,
                0.508f, 0.148f, 0.117f, 0.214f, 0.067f, 0.263f, 0.03f, 0.325f);
            p.SealBody();

            // Luz: faixa clara do ombro, a parte de baixo escurecendo e o vinco que desce para a frente.
            p.Rect(c.Light, 0f, 0.872f, length, 0.985f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.492f);
            p.TopLight(c.Lighter, 0.995f);
            p.Line(c.Darker, 1.9f, 0.87f, 3.6f, 0.788f);

            // Moldura preta: o vidro de trás fixo, a coluna preta e o vidro da porta até o para-brisa.
            p.Poly(Black, 1.2f, 1.018f, 1.3f, 1.165f, 1.533f, 1.239f, 1.642f, 1.28f, 1.8f, 1.288f,
                2.283f, 1.297f, 2.4f, 1.271f, 2.6f, 1.152f, 2.8f, 1.034f, 2.88f, 0.985f, 2.4f, 0.99f,
                1.7f, 0.993f);
            p.Poly(Glass, 1.25f, 1.024f, 1.32f, 1.152f, 1.53f, 1.216f, 1.62f, 1.251f, 1.62f, 1.015f);
            p.Poly(GlassLight, 1.367f, 1.054f, 1.4f, 1.148f, 1.567f, 1.157f, 1.567f, 1.054f);
            p.Poly(Glass, 1.68f, 1.005f, 1.68f, 1.261f, 1.8f, 1.248f, 2.28f, 1.251f, 2.45f, 1.192f,
                2.62f, 1.084f, 2.76f, 1.005f);
            p.Poly(GlassLight, 1.75f, 1.024f, 1.75f, 1.221f, 2.25f, 1.221f, 2.5f, 1.084f, 2.55f, 1.024f);
            p.Poly(GlassMid, 2.34f, 1.348f, 2.46f, 1.319f, 2.58f, 1.268f, 2.7f, 1.209f, 2.82f, 1.149f,
                2.94f, 1.084f, 3.06f, 1.018f, 3.083f, 0.985f, 2.95f, 1.005f, 2.75f, 1.113f, 2.5f, 1.251f,
                2.34f, 1.33f); // para-brisa

            // Pé do para-brisa preto com a palheta e a emenda do capô.
            p.Rect(Black, 2.9f, 0.98f, 3.1f, 0.997f);
            p.Line(BlackLight, 2.98f, 0.995f, 3.2f, 1.001f);
            p.Line(c.Darker, 3.117f, 0.944f, 3.7f, 0.877f);

            // Retrovisor: a concha da cor do carro em cima da base preta.
            p.Poly(Black, 2.53f, 0.955f, 2.53f, 1.015f, 2.717f, 1.015f, 2.717f, 0.906f, 2.66f, 0.862f,
                2.62f, 0.862f, 2.6f, 0.926f);
            p.Poly(c.Base, 2.525f, 1.015f, 2.53f, 1.054f, 2.58f, 1.067f, 2.7f, 1.054f, 2.717f, 1.015f);
            p.Rect(c.Lighter, 2.55f, 1.049f, 2.69f, 1.059f);

            // Recortes da porta.
            p.Line(c.Darker, 1.7f, 0.993f, 1.633f, 0.903f);
            p.Line(c.Darker, 1.633f, 0.903f, 1.65f, 0.805f);
            p.Line(c.Darker, 1.65f, 0.805f, 1.75f, 0.558f);
            p.Line(c.Darker, 1.75f, 0.558f, 1.867f, 0.328f);
            p.Line(c.Darker, 1.867f, 0.328f, 1.9f, 0.238f);
            p.Rect(c.Darker, 1.9f, 0.238f, 2.9f, 0.238f + px);
            p.Line(c.Darker, 2.883f, 0.944f, 2.95f, 0.805f);
            p.Line(c.Darker, 2.95f, 0.805f, 2.95f, 0.525f);
            p.Line(c.Darker, 2.95f, 0.525f, 2.9f, 0.23f);

            // Maçaneta.
            p.Ellipse(c.Darker, 1.785f, 0.847f, 0.095f, 0.022f);
            p.Ellipse(Chrome, 1.785f, 0.851f, 0.085f, 0.012f);

            // Tampa do tanque redonda e o filete cromado na coluna.
            p.Ellipse(c.Darker, 0.558f, 0.829f, 0.092f, 0.092f);
            p.Ellipse(c.Base, 0.558f, 0.829f, 0.085f, 0.085f);
            p.Poly(Chrome, 0.33f, 0.896f, 0.35f, 0.891f, 0.29f, 0.709f, 0.27f, 0.714f);

            // Lanternas redondas.
            p.Ellipse(LampDark, 0.125f, 0.842f, 0.025f, 0.07f);
            p.Ellipse(LampDark, 0.195f, 0.87f, 0.04f, 0.085f);
            p.Ellipse(LampRed, 0.198f, 0.87f, 0.03f, 0.075f);

            // Difusor preto com as aletas e as ponteiras.
            p.Poly(Black, 0.03f, 0.394f, 0.517f, 0.295f, 0.517f, 0.148f, 0.508f, 0.148f, 0.117f, 0.214f,
                0.067f, 0.263f, 0.03f, 0.325f);
            p.Line(BlackLight, 0.22f, 0.266f, 0.25f, 0.236f);
            p.Line(BlackLight, 0.27f, 0.256f, 0.3f, 0.227f);
            p.Line(BlackLight, 0.32f, 0.246f, 0.35f, 0.217f);
            p.Line(BlackLight, 0.37f, 0.236f, 0.4f, 0.207f);
            p.Rect(Tip, 0.03f, 0.276f, 0.1f, 0.374f);
            p.Rect(Black, 0.045f, 0.295f, 0.085f, 0.355f);

            // Soleira preta.
            p.Rect(Black, 1.3f, 0.133f, 3.3f, 0.197f);

            // Saída de ar do para-lama da frente com a barra cromada e o emblema.
            p.Poly(Black, 3.13f, 0.749f, 3.2f, 0.749f, 3f, 0.374f, 2.93f, 0.384f);
            p.Line(BlackLight, 3.09f, 0.65f, 3.13f, 0.65f);
            p.Line(BlackLight, 3.04f, 0.552f, 3.08f, 0.552f);
            p.Line(BlackLight, 2.99f, 0.453f, 3.03f, 0.453f);
            p.Poly(Chrome, 2.967f, 0.78f, 3.208f, 0.778f, 3.208f, 0.755f, 2.98f, 0.758f);
            p.Rect(BlackLight, 3.14f, 0.758f, 3.18f, 0.778f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.354f, 0.40f, 0.39f);
            p.Ellipse(Well, front, 0.354f, 0.40f, 0.39f);

            // Farol puxado para trás com o LED, o refletor claro, a luz de dia no bico e o lábio preto.
            p.Poly(LampHousing, 3.95f, 0.821f, 4.3f, 0.739f, 4.358f, 0.624f, 4.233f, 0.657f, 4.033f, 0.771f);
            p.Poly(Black, 4.05f, 0.778f, 4.28f, 0.729f, 4.33f, 0.65f, 4.22f, 0.68f);
            p.Line(LampLed, 4.1f, 0.719f, 4.33f, 0.65f);
            p.Rect(LampClear, 3.95f, 0.616f, 4.117f, 0.64f);
            p.Rect(Black, 4.325f, 0.263f, 4.375f, 0.525f);
            p.Rect(LampLed, 4.33f, 0.483f, 4.37f, 0.502f);
            p.Poly(Black, 4.1f, 0.148f, 4.367f, 0.172f, 4.517f, 0.197f, 4.5f, 0.23f, 4.3f, 0.217f,
                4.1f, 0.197f);

            p.ClipToBody();

            // Aerofólio em cima do porta-malas, com o pé.
            p.Poly(c.Dark, 0.17f, 1.084f, 0.21f, 1.084f, 0.22f, 0.985f, 0.18f, 0.985f);
            p.Poly(c.Base, 0.117f, 1.125f, 0.517f, 1.116f, 0.625f, 1.076f, 0.483f, 1.034f, 0.217f, 1.044f,
                0.12f, 1.103f);
            p.Poly(c.Dark, 0.217f, 1.044f, 0.483f, 1.034f, 0.5f, 1.019f, 0.22f, 1.029f);
            p.Rect(c.Lighter, 0.13f, 1.113f, 0.5f, 1.121f);
        }
    }
}
