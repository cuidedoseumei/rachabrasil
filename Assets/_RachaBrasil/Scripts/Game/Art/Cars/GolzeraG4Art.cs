using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Golzera G4: o Volkswagen Gol G4 de 2 portas de 2006, feito no Brasil. A forma foi traçada numa
    /// vista de lado sem perspectiva: traseira curta com a tampa de vidro inclinada e o aerofólio no
    /// fim do teto, teto reto, para-brisa deitado e o capô comprido caindo até o farol. Detalhes:
    /// para-choques pretos grandes entrando nas caixas de roda, lanterna alta com a parte clara
    /// embaixo, tampa do tanque, vidro lateral traseiro fixo grande, coluna do meio da cor do carro,
    /// porta comprida, retrovisor e maçaneta pretos, farol com a lente clara, a tela e o vinco no
    /// para-choque da frente, a soleira saltada e as calotas de plástico com o emblema da VW, da vista
    /// de lado. Medidas: 2,47 m de entre-eixos e 1,42 m de altura; o comprimento ficou o do traçado,
    /// 3,75 m.
    /// </summary>
    internal static class GolzeraG4Art
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 Bumper = new Color32(46, 48, 52, 255);
        private static readonly Color32 BumperDark = new Color32(30, 32, 36, 255);
        private static readonly Color32 LampRed = new Color32(170, 24, 30, 255);
        private static readonly Color32 LampDarkRed = new Color32(110, 14, 20, 255);
        private static readonly Color32 LampClear = new Color32(214, 220, 226, 255);
        private static readonly Color32 LampLens = new Color32(236, 240, 244, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "golzera_g4",
                inspiration = "Volkswagen Gol G4 2006 (2 portas)",
                widthM = 1.66f,
                heightM = 1.42f,
                wheelbaseM = 2.47f,
                rearOverhangM = 0.543f,
                frontOverhangM = 0.732f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.GolG4Hubcap
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,543
            float front = p.FrontAxleX; // 3,013
            float length = front + 0.732f;
            float px = p.Pixel;

            // Lataria: traseira curta com a tampa inclinada, teto reto, para-brisa deitado e o capô
            // comprido caindo até o farol.
            p.Poly(c.Base,
                0f, 0.47f, 0.005f, 0.645f, 0.033f, 0.667f, 0.061f, 0.7f, 0.061f, 0.92f, 0.075f, 0.97f,
                0.108f, 1.023f, 0.12f, 1.074f, 0.18f, 1.096f, 0.24f, 1.147f, 0.3f, 1.195f, 0.36f, 1.24f,
                0.42f, 1.278f, 0.48f, 1.313f, 0.54f, 1.361f, 0.6f, 1.371f, 0.66f, 1.38f, 0.72f, 1.387f,
                0.84f, 1.396f, 0.96f, 1.406f, 1.08f, 1.409f, 1.26f, 1.416f, 1.5f, 1.416f, 1.62f, 1.412f,
                1.74f, 1.406f, 1.86f, 1.396f, 1.98f, 1.384f, 2.04f, 1.374f, 2.1f, 1.364f, 2.16f, 1.339f,
                2.22f, 1.304f, 2.28f, 1.265f, 2.34f, 1.227f, 2.4f, 1.189f, 2.46f, 1.147f, 2.52f, 1.106f,
                2.58f, 1.067f, 2.64f, 1.026f, 2.7f, 0.991f, 2.76f, 0.985f, 2.88f, 0.978f, 3f, 0.965f,
                3.12f, 0.946f, 3.24f, 0.927f, 3.36f, 0.901f, 3.48f, 0.872f, 3.54f, 0.85f, 3.6f, 0.821f,
                3.65f, 0.775f, 3.692f, 0.7f, 3.7f, 0.633f, 3.742f, 0.533f, 3.742f, 0.467f, 3.7f, 0.333f,
                3.567f, 0.292f, 3.367f, 0.25f, 3f, 0.22f, 0.6f, 0.22f, 0.217f, 0.292f, 0.033f, 0.367f);
            p.SealBody();

            // Luz: faixa clara entre os vidros e o vinco baixo, e a parte de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.8f, length, 0.94f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.62f);
            p.TopLight(c.Lighter, 0.96f);

            // Tampa traseira de vidro, vista de lado como uma faixa na quina.
            p.Poly(Glass, 0.115f, 1.06f, 0.24f, 1.147f, 0.36f, 1.24f, 0.48f, 1.313f, 0.55f, 1.35f,
                0.617f, 1.365f, 0.192f, 1.025f, 0.13f, 1.03f);

            // Moldura preta: vidro lateral traseiro fixo e a janela da porta até o retrovisor.
            p.Poly(Black, 0.433f, 0.985f, 0.633f, 1.333f, 1.29f, 1.347f, 1.32f, 1.32f, 1.32f, 0.95f,
                0.47f, 0.96f);
            p.Poly(Glass, 0.47f, 0.985f, 0.655f, 1.31f, 1.285f, 1.322f, 1.295f, 0.975f);
            p.Poly(Black, 1.425f, 0.94f, 1.425f, 1.347f, 2f, 1.345f, 2.1f, 1.33f, 2.55f, 0.97f,
                2.5f, 0.93f);
            p.Poly(Glass, 1.45f, 0.958f, 1.45f, 1.31f, 1.48f, 1.325f, 2f, 1.318f, 2.47f, 0.958f);
            p.Poly(GlassMid, 0.62f, 1.24f, 0.655f, 1.31f, 1.285f, 1.322f, 1.288f, 1.24f);
            p.Poly(GlassMid, 1.45f, 1.24f, 1.45f, 1.31f, 1.48f, 1.325f, 2f, 1.318f, 2.09f, 1.24f);
            p.Poly(GlassLight, 0.85f, 0.98f, 0.96f, 1.315f, 1.01f, 1.315f, 0.9f, 0.98f);
            p.Poly(GlassLight, 1.72f, 0.96f, 1.83f, 1.32f, 1.88f, 1.32f, 1.77f, 0.96f);
            p.Poly(GlassMid, 2.04f, 1.374f, 2.16f, 1.339f, 2.28f, 1.265f, 2.4f, 1.189f, 2.52f, 1.106f,
                2.64f, 1.026f, 2.7f, 0.991f, 2.62f, 0.99f, 2.3f, 1.22f, 2.08f, 1.355f); // para-brisa

            // Palheta do limpador e o vinco do capô.
            p.Line(Black, 2.7f, 1f, 2.82f, 0.975f);
            p.Line(c.Lighter, 2.85f, 0.94f, 3.55f, 0.81f);

            // Retrovisor preto.
            p.Poly(Black, 2.267f, 0.93f, 2.27f, 1.05f, 2.33f, 1.083f, 2.45f, 1.08f, 2.517f, 1f,
                2.5f, 0.9f);

            // Recortes da porta comprida, com a coluna do meio da cor do carro.
            p.Line(c.Darker, 1.358f, 1.383f, 1.35f, 0.917f);
            p.Line(c.Darker, 1.35f, 0.917f, 1.35f, 0.367f);
            p.Line(c.Darker, 1.35f, 0.367f, 1.4f, 0.333f);
            p.Rect(c.Darker, 1.4f, 0.333f, 2.57f, 0.333f + px);
            p.Line(c.Darker, 2.593f, 0.95f, 2.593f, 0.36f);
            p.Line(c.Darker, 2.593f, 0.36f, 2.57f, 0.333f);

            // Maçaneta preta com a concha.
            p.Rect(c.Dark, 1.4f, 0.757f, 1.57f, 0.772f);
            p.Rect(Black, 1.375f, 0.772f, 1.583f, 0.805f);

            // Tampa do tanque no para-lama traseiro.
            p.Rect(c.Darker, 0.292f, 0.78f, 0.475f, 0.917f);
            p.Rect(c.Light, 0.292f + px, 0.78f + px, 0.475f - px, 0.917f - px);

            // Soleira saltada embaixo das portas.
            p.Rect(c.Lighter, 0.86f, 0.3f - px, 2.66f, 0.3f);
            p.Rect(c.Dark, 0.86f, 0.22f, 2.66f, 0.245f);

            // Para-choques pretos grandes entrando nas caixas de roda.
            p.Poly(Bumper, 0f, 0.645f, 0.33f, 0.645f, 0.3f, 0.55f, 0.25f, 0.45f, 0.22f, 0.3f,
                0.033f, 0.367f, 0f, 0.47f);
            p.Rect(BumperDark, 0f, 0.52f, 0.28f, 0.53f);
            p.Poly(Bumper, 3.283f, 0.625f, 3.7f, 0.62f, 3.742f, 0.533f, 3.742f, 0.467f, 3.7f, 0.333f,
                3.567f, 0.292f, 3.367f, 0.25f, 3.358f, 0.25f);
            p.Rect(BumperDark, 3.5f, 0.5f, 3.742f, 0.533f);
            p.Ellipse(BumperDark, 3.62f, 0.39f, 0.08f, 0.06f);
            p.Rect(BumperDark, 3.6f, 0.36f, 3.742f, 0.37f);
            p.Rect(BumperDark, 3.6f, 0.4f, 3.742f, 0.41f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.289f, 0.36f, 0.38f);
            p.Ellipse(Well, front, 0.289f, 0.36f, 0.38f);

            // Lanterna alta com a parte clara embaixo.
            p.Poly(LampRed, 0.067f, 0.975f, 0.183f, 1f, 0.165f, 0.783f, 0.067f, 0.783f);
            p.Poly(LampClear, 0.067f, 0.783f, 0.165f, 0.783f, 0.15f, 0.708f, 0.067f, 0.708f);
            p.Rect(LampDarkRed, 0.067f, 0.86f, 0.17f, 0.875f);
            p.Line(c.Darker, 0.183f, 1f, 0.158f, 0.658f);

            // Farol com a lente clara e a moldura cromada.
            p.Poly(Chrome, 3.44f, 0.7f, 3.47f, 0.755f, 3.66f, 0.765f, 3.7f, 0.7f, 3.7f, 0.628f,
                3.47f, 0.628f);
            p.Poly(LampLens, 3.46f, 0.7f, 3.48f, 0.74f, 3.65f, 0.75f, 3.685f, 0.7f, 3.685f, 0.643f,
                3.48f, 0.643f);
            p.Ellipse(LampClear, 3.55f, 0.69f, 0.04f, 0.03f);

            p.ClipToBody();

            // Aerofólio no fim do teto.
            p.Poly(c.Base, 0.483f, 1.317f, 0.5f, 1.358f, 0.633f, 1.375f, 0.62f, 1.35f, 0.55f, 1.33f);
            p.Line(c.Lighter, 0.5f, 1.358f, 0.633f, 1.375f);
        }
    }
}
