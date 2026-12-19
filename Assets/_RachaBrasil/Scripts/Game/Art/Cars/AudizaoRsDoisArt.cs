using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Audizão RS-Dois: a perua RS2 Avant de 1994. A forma foi traçada numa vista de lado sem
    /// perspectiva: para-choque traseiro saltado, tampa deitada com a coluna larga, teto comprido com
    /// o rack preto, para-brisa deitado e o capô longo do cinco cilindros caindo até os faróis. Como
    /// nas fotos: para-choques e retrovisor arredondado da cor do carro, para-lamas com a borda
    /// saltada, faróis auxiliares no para-choque e as rodas "Cup" de cinco raios finos. Medidas: 2,597 m de
    /// entre-eixos da ficha e 1,42 m de altura com o rack; o comprimento ficou o do traçado, 4,31 m.
    /// </summary>
    internal static class AudizaoRsDoisArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 BlackLight = new Color32(56, 56, 62, 255);
        private static readonly Color32 LampRed = new Color32(170, 22, 26, 255);
        private static readonly Color32 LampRedDark = new Color32(120, 14, 18, 255);
        private static readonly Color32 LampAmber = new Color32(234, 122, 30, 255);
        private static readonly Color32 LampClear = new Color32(216, 224, 230, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "audizao_rs_dois",
                inspiration = "Audi RS2 Avant 1994",
                widthM = 1.70f,
                heightM = 1.42f,
                wheelbaseM = 2.597f,
                rearOverhangM = 0.861f,
                frontOverhangM = 0.85f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Rs2Cup
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,861
            float front = p.FrontAxleX; // 3,458
            float length = front + 0.85f;
            float px = p.Pixel;

            // Lataria: para-choque traseiro saltado, tampa deitada, teto comprido, para-brisa deitado e
            // o capô longo caindo até o bico.
            p.Poly(c.Base,
                0.3f, 0.22f, 0.132f, 0.26f, 0.054f, 0.3f, 0.032f, 0.34f, 0.025f, 0.42f, 0.007f, 0.5f,
                0.004f, 0.54f, 0.025f, 0.58f, 0.057f, 0.6f, 0.061f, 0.66f, 0.054f, 0.7f, 0.057f, 0.74f,
                0.064f, 0.78f, 0.075f, 0.82f, 0.086f, 0.86f, 0.1f, 0.9f, 0.121f, 0.94f, 0.168f, 0.98f,
                0.2f, 1.02f, 0.254f, 1.06f, 0.293f, 1.1f, 0.336f, 1.14f, 0.382f, 1.18f, 0.432f, 1.22f,
                0.479f, 1.26f, 0.522f, 1.3f, 0.56f, 1.325f, 0.66f, 1.336f, 1f, 1.34f, 2.1f, 1.34f,
                2.28f, 1.339f, 2.4f, 1.325f, 2.46f, 1.311f, 2.52f, 1.286f, 2.58f, 1.254f, 2.64f, 1.218f,
                2.7f, 1.186f, 2.76f, 1.154f, 2.82f, 1.118f, 2.88f, 1.082f, 2.94f, 1.046f, 3f, 1.011f,
                3.06f, 0.979f, 3.18f, 0.945f, 3.24f, 0.936f, 3.36f, 0.929f, 3.48f, 0.914f, 3.6f, 0.9f,
                3.72f, 0.886f, 3.84f, 0.868f, 3.96f, 0.843f, 4.08f, 0.811f, 4.14f, 0.789f, 4.198f, 0.74f,
                4.216f, 0.7f, 4.23f, 0.62f, 4.23f, 0.58f, 4.294f, 0.54f, 4.309f, 0.48f, 4.305f, 0.42f,
                4.284f, 0.34f, 4.262f, 0.26f, 4.216f, 0.22f, 4.1f, 0.19f, 0.5f, 0.19f);
            p.SealBody();

            // Luz: a lateral pega o céu logo abaixo dos vidros e escurece para baixo.
            p.Rect(c.Light, 0f, 0.8f, length, 0.955f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.46f);
            p.TopLight(c.Lighter, 0.74f);

            // Vincos: o do ombro sob os vidros, o da linha dos para-choques e o da soleira.
            p.Rect(c.Lighter, 0.1f, 0.958f - px, 2.95f, 0.958f);
            p.Rect(c.Lighter, 0f, 0.59f, length, 0.59f + px);
            p.Rect(c.Dark, 0f, 0.575f, length, 0.575f + px);
            p.Rect(c.Dark, 1.2f, 0.333f, 3.12f, 0.333f + px);

            // Vidro da tampa traseira visto de lado, atrás da coluna larga da cor do carro.
            p.Poly(Glass, 0.17f, 0.985f, 0.53f, 1.31f, 0.59f, 1.3f, 0.27f, 0.985f);
            p.Poly(GlassMid, 0.42f, 1.2f, 0.53f, 1.31f, 0.59f, 1.3f, 0.5f, 1.2f);

            // Moldura preta dos vidros: vigia traseira, coluna preta inclinada, vidro da porta de trás,
            // coluna do meio larga e o vidro da porta da frente até a coluna do para-brisa.
            p.Poly(Black, 0.4f, 0.965f, 0.6f, 1.31f, 0.63f, 1.318f, 2.34f, 1.318f, 2.88f, 0.925f,
                2.86f, 0.92f, 0.42f, 0.955f);
            p.Poly(Glass, 0.45f, 0.983f, 0.617f, 1.283f, 1.283f, 1.29f, 1.1f, 0.983f);
            p.Poly(Glass, 1.16f, 0.945f, 1.345f, 1.29f, 1.808f, 1.29f, 1.808f, 0.945f);
            p.Poly(Glass, 2f, 0.942f, 2f, 1.29f, 2.308f, 1.283f, 2.683f, 0.942f);
            p.Poly(GlassMid, 0.58f, 1.22f, 0.617f, 1.283f, 1.283f, 1.29f, 1.25f, 1.22f);
            p.Poly(GlassMid, 1.31f, 1.22f, 1.345f, 1.29f, 1.808f, 1.29f, 1.808f, 1.22f);
            p.Poly(GlassMid, 2f, 1.22f, 2f, 1.29f, 2.308f, 1.283f, 2.385f, 1.22f);
            p.Poly(GlassLight, 0.76f, 0.983f, 0.87f, 1.285f, 0.92f, 1.285f, 0.81f, 0.983f);
            p.Poly(GlassLight, 1.52f, 0.945f, 1.64f, 1.29f, 1.69f, 1.29f, 1.57f, 0.945f);
            p.Poly(GlassLight, 2.18f, 0.942f, 2.3f, 1.285f, 2.33f, 1.27f, 2.23f, 0.942f);
            p.Poly(GlassMid, 2.36f, 1.318f, 2.46f, 1.311f, 2.58f, 1.254f, 2.76f, 1.154f, 2.94f, 1.046f,
                3.06f, 0.979f, 3f, 0.94f, 2.9f, 0.93f); // para-brisa

            // Grade preta do pé do para-brisa.
            p.Poly(Black, 2.95f, 0.935f, 3.06f, 0.979f, 3.2f, 0.947f, 3.2f, 0.93f);

            // Retrovisor arredondado da cor do carro.
            p.Poly(c.Dark, 2.6f, 0.9f, 2.6f, 0.95f, 2.66f, 0.95f, 2.66f, 0.9f);
            p.Poly(c.Base, 2.633f, 0.95f, 2.66f, 1.02f, 2.74f, 1.033f, 2.82f, 1f, 2.842f, 0.94f,
                2.8f, 0.88f, 2.7f, 0.87f);
            p.Rect(c.Lighter, 2.68f, 1.02f - px, 2.78f, 1.02f);
            p.Rect(c.Dark, 2.7f, 0.87f, 2.8f, 0.87f + px);

            // Recortes das portas e as maçanetas pretas.
            p.Line(c.Darker, 1.1f, 0.95f, 1.06f, 0.78f);
            p.Line(c.Darker, 1.06f, 0.78f, 1.08f, 0.64f);
            p.Rect(c.Darker, 1.925f, 0.27f, 1.925f + px, 0.95f);
            p.Rect(c.Darker, 2.97f, 0.27f, 2.97f + px, 0.925f);
            p.Rect(c.Darker, 1.08f, 0.27f, 2.97f, 0.27f + px);
            p.Rect(Black, 1.15f, 0.825f, 1.308f, 0.867f);
            p.Rect(BlackLight, 1.15f, 0.867f - px, 1.308f, 0.867f);
            p.Rect(Black, 1.992f, 0.808f, 2.167f, 0.845f);
            p.Rect(BlackLight, 1.992f, 0.845f - px, 2.167f, 0.845f);

            // Tampa do tanque na lateral traseira e o pisca lateral no para-lama.
            p.Rect(c.Dark, 0.517f, 0.737f, 0.7f, 0.88f);
            p.Rect(c.Base, 0.517f + px, 0.737f + px, 0.7f - px, 0.88f - px);
            p.Rect(LampAmber, 3.042f, 0.717f, 3.1f, 0.742f);

            // Para-lamas com a borda saltada e caixas de roda.
            p.Ellipse(c.Light, rear, 0.314f, 0.37f, 0.36f);
            p.Ellipse(c.Light, front, 0.314f, 0.37f, 0.36f);
            p.Ellipse(Well, rear, 0.314f, 0.34f, 0.33f);
            p.Ellipse(Well, front, 0.314f, 0.34f, 0.33f);

            // Lanterna traseira vermelha dobrando o canto e o farol no bico.
            p.Poly(LampRed, 0.058f, 0.658f, 0.058f, 0.833f, 0.25f, 0.833f, 0.267f, 0.815f, 0.267f, 0.675f,
                0.25f, 0.658f);
            p.Rect(LampRedDark, 0.058f, 0.745f, 0.267f, 0.745f + px);
            p.Poly(LampClear, 4.05f, 0.575f, 4.05f, 0.7f, 4.08f, 0.717f, 4.19f, 0.73f, 4.208f, 0.7f,
                4.208f, 0.575f);
            p.Rect(GlassMid, 4.06f, 0.59f, 4.2f, 0.6f);

            p.ClipToBody();

            // Rack preto no teto.
            p.Poly(Black, 0.675f, 1.342f, 0.74f, 1.408f, 2.19f, 1.408f, 2.283f, 1.342f, 2.24f, 1.342f,
                2.17f, 1.375f, 0.76f, 1.375f, 0.72f, 1.342f);
            p.Rect(BlackLight, 0.75f, 1.408f - px, 2.18f, 1.408f);

            // Faróis auxiliares no para-choque dianteiro (pisca âmbar atrás da lente clara) e as fendas.
            p.Rect(LampClear, 4.058f, 0.433f, 4.3f, 0.5f);
            p.Rect(LampAmber, 4.08f, 0.445f, 4.12f, 0.488f);
            p.Rect(c.Dark, 4.058f, 0.433f, 4.3f, 0.433f + px);
            p.Rect(Black, 4.2f, 0.3f, 4.235f, 0.367f);
        }
    }
}
