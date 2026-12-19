using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Calibrão 16V: o cupê de 1994 que era o carro de série mais aerodinâmico do mundo (Cx 0,26). A
    /// forma foi traçada numa vista de lado sem perspectiva: traseira curta com o lábio no alto da
    /// tampa, vidro traseiro comprido e deitado subindo até o teto curto, vigia lateral fixa atrás da
    /// porta, porta grande com o vidro sem moldura e a barrinha preta na frente, para-brisa muito
    /// deitado e o capô baixo e fino. Como nas fotos: para-choques da cor do carro com o friso preto
    /// que corre a lateral, retrovisor da cor do carro e tampa do tanque redonda. Medidas: 2,60 m de
    /// entre-eixos e 1,32 m de altura da ficha; o comprimento ficou o do traçado, 4,29 m.
    /// </summary>
    internal static class CalibraoArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 ChromeDark = new Color32(150, 154, 162, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 BlackLight = new Color32(56, 56, 62, 255);
        private static readonly Color32 LampRed = new Color32(150, 20, 24, 255);
        private static readonly Color32 LampRedDark = new Color32(90, 14, 18, 255);
        private static readonly Color32 LampAmber = new Color32(234, 122, 30, 255);
        private static readonly Color32 LampClear = new Color32(216, 224, 230, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "calibrao_16v",
                inspiration = "Opel/Chevrolet Calibra 2.0 16V 1994 (cupê)",
                widthM = 1.69f,
                heightM = 1.32f,
                wheelbaseM = 2.60f,
                rearOverhangM = 0.882f,
                frontOverhangM = 0.81f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.CalibraFiveCurve
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,882
            float front = p.FrontAxleX; // 3,482
            float length = front + 0.81f;
            float px = p.Pixel;

            // Lataria: traseira curta com o lábio, vidro traseiro comprido até o teto curto, para-brisa
            // muito deitado e o capô baixo e fino.
            p.Poly(c.Base,
                0.3f, 0.212f, 0.094f, 0.27f, 0.053f, 0.347f, 0.034f, 0.425f, 0.011f, 0.502f, 0f, 0.54f,
                0.019f, 0.579f, 0.045f, 0.618f, 0.087f, 0.656f, 0.087f, 0.772f, 0.09f, 0.811f, 0.098f, 0.849f,
                0.098f, 0.926f, 0.1f, 0.955f, 0.18f, 0.967f, 0.42f, 0.982f, 0.48f, 0.989f, 0.54f, 1.014f,
                0.6f, 1.04f, 0.66f, 1.065f, 0.72f, 1.088f, 0.78f, 1.113f, 0.84f, 1.135f, 0.9f, 1.153f,
                0.96f, 1.174f, 1.02f, 1.193f, 1.08f, 1.211f, 1.14f, 1.229f, 1.2f, 1.244f, 1.26f, 1.254f,
                1.32f, 1.269f, 1.38f, 1.283f, 1.44f, 1.291f, 1.5f, 1.298f, 1.56f, 1.306f, 1.62f, 1.31f,
                1.68f, 1.312f, 1.74f, 1.316f, 1.86f, 1.32f, 2.04f, 1.316f, 2.1f, 1.312f, 2.16f, 1.31f,
                2.22f, 1.306f, 2.28f, 1.298f, 2.34f, 1.287f, 2.4f, 1.273f, 2.46f, 1.251f, 2.52f, 1.226f,
                2.58f, 1.197f, 2.64f, 1.168f, 2.7f, 1.139f, 2.76f, 1.109f, 2.82f, 1.08f, 2.88f, 1.051f,
                2.94f, 1.018f, 3f, 0.989f, 3.06f, 0.967f, 3.12f, 0.95f, 3.18f, 0.935f, 3.24f, 0.924f,
                3.3f, 0.917f, 3.36f, 0.905f, 3.42f, 0.898f, 3.48f, 0.888f, 3.54f, 0.876f, 3.6f, 0.869f,
                3.66f, 0.858f, 3.72f, 0.847f, 3.78f, 0.833f, 3.84f, 0.818f, 3.9f, 0.804f, 3.96f, 0.786f,
                4.02f, 0.767f, 4.08f, 0.742f, 4.14f, 0.709f, 4.16f, 0.695f, 4.186f, 0.656f, 4.209f, 0.618f,
                4.243f, 0.579f, 4.273f, 0.54f, 4.292f, 0.502f, 4.292f, 0.425f, 4.258f, 0.386f, 4.243f, 0.347f,
                4.235f, 0.309f, 4.197f, 0.27f, 4.115f, 0.232f, 4.047f, 0.193f, 0.6f, 0.193f);
            p.SealBody();

            // Luz: a lateral lisa pega o céu logo abaixo dos vidros e escurece para baixo.
            p.Rect(c.Light, 0f, 0.753f, length, 0.897f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.444f);
            p.TopLight(c.Lighter, 0.695f);

            // Vidro traseiro comprido e deitado, visto de lado como uma faixa escura junto ao teto.
            p.Poly(Glass, 0.47f, 0.975f, 0.54f, 1.014f, 0.84f, 1.135f, 1.14f, 1.229f, 1.29f, 1.259f,
                1.28f, 1.235f, 0.55f, 0.977f);

            // Moldura preta dos vidros: vigia lateral fixa, coluna preta, vidro da porta sem moldura com a
            // barrinha preta na frente e o vidrinho junto ao para-brisa.
            p.Poly(Black, 0.8f, 0.951f, 0.82f, 0.984f, 1.1f, 1.139f, 1.45f, 1.235f, 1.6f, 1.254f,
                2.38f, 1.254f, 2.44f, 1.235f, 2.74f, 0.897f, 2.72f, 0.873f, 1.7f, 0.888f, 0.85f, 0.931f);
            p.Poly(Glass, 0.86f, 0.946f, 1.12f, 1.129f, 1.46f, 1.221f, 1.642f, 1.23f, 1.642f, 0.917f);
            p.Poly(Glass, 1.717f, 0.902f, 1.717f, 1.233f, 2.32f, 1.235f, 2.465f, 0.893f);
            p.Poly(Glass, 2.39f, 1.226f, 2.43f, 1.226f, 2.7f, 0.902f, 2.52f, 0.893f);
            p.Poly(GlassMid, 1.2f, 1.177f, 1.46f, 1.221f, 1.642f, 1.23f, 1.642f, 1.177f);
            p.Poly(GlassMid, 1.717f, 1.177f, 1.717f, 1.233f, 2.32f, 1.235f, 2.345f, 1.177f);
            p.Poly(GlassLight, 1.3f, 0.917f, 1.4f, 1.206f, 1.45f, 1.216f, 1.35f, 0.917f);
            p.Poly(GlassLight, 1.98f, 0.897f, 2.1f, 1.23f, 2.15f, 1.23f, 2.03f, 0.897f);
            p.Poly(GlassMid, 2.42f, 1.254f, 2.46f, 1.251f, 2.64f, 1.168f, 2.82f, 1.08f, 2.94f, 1.018f,
                3f, 0.989f, 2.95f, 0.936f, 2.76f, 0.897f); // para-brisa

            // Grade preta do pé do para-brisa.
            p.Poly(Black, 2.95f, 0.936f, 3f, 0.965f, 3.167f, 0.931f, 3.167f, 0.917f, 2.98f, 0.917f);

            // Retrovisor da cor do carro.
            p.Poly(c.Dark, 2.68f, 0.888f, 2.72f, 0.888f, 2.72f, 0.955f, 2.68f, 0.955f);
            p.Poly(c.Base, 2.7f, 0.852f, 2.7f, 0.955f, 2.8f, 0.973f, 2.88f, 0.936f, 2.883f, 0.868f);
            p.Rect(c.Lighter, 2.72f, 0.965f - px, 2.84f, 0.965f);
            p.Rect(c.Dark, 2.7f, 0.852f, 2.88f, 0.852f + px);

            // Recorte da porta grande com o canto de trás arredondado embaixo e a maçaneta embutida.
            p.Line(c.Darker, 1.708f, 0.917f, 1.7f, 0.579f);
            p.Line(c.Darker, 1.7f, 0.579f, 1.75f, 0.386f);
            p.Line(c.Darker, 1.75f, 0.386f, 1.85f, 0.299f);
            p.Rect(c.Darker, 1.85f, 0.297f, 2.95f, 0.297f + px);
            p.Line(c.Darker, 2.917f, 0.9f, 2.95f, 0.579f);
            p.Rect(c.Darker, 2.95f, 0.297f, 2.95f + px, 0.579f);
            p.Rect(Black, 1.775f, 0.716f, 1.942f, 0.796f);
            p.Rect(BlackLight, 1.79f, 0.733f, 1.925f, 0.782f);

            // Tampa do tanque redonda na lateral traseira.
            p.Ellipse(c.Dark, 0.567f, 0.753f, 0.067f, 0.067f);
            p.Ellipse(c.Base, 0.567f, 0.753f, 0.067f - px, 0.067f - px);

            // Friso preto correndo dos para-choques pelas portas, emendas dos para-choques e o pisca
            // lateral âmbar.
            p.Rect(Black, 0.008f, 0.507f, 0.5f, 0.563f);
            p.Rect(Black, 1.2f, 0.49f, 3.2f, 0.531f);
            p.Rect(Black, 3.883f, 0.458f, 4.292f, 0.499f);
            p.Rect(c.Dark, 0.05f, 0.635f, 0.683f, 0.635f + px);
            p.Rect(c.Dark, 3.83f, 0.579f, 4.2f, 0.579f + px);
            p.Rect(LampAmber, 3.108f, 0.704f, 3.15f, 0.731f);

            // Soleira preta e o lábio preto embaixo do para-choque dianteiro.
            p.Rect(Black, 1f, 0f, 3.2f, 0.225f);
            p.Rect(Black, 3.833f, 0f, 4.058f, 0.227f);

            // Caixas de roda, a da frente mais alta.
            p.Ellipse(Well, rear, 0.3035f, 0.33f, 0.35f);
            p.Ellipse(Well, front, 0.3035f, 0.34f, 0.37f);

            // Lanterna traseira escurecida com o canto inclinado e o farol fino no bico.
            p.Poly(LampRed, 0.1f, 0.644f, 0.1f, 0.84f, 0.12f, 0.852f, 0.15f, 0.84f, 0.242f, 0.644f);
            p.Poly(LampRedDark, 0.1f, 0.644f, 0.1f, 0.714f, 0.209f, 0.714f, 0.242f, 0.644f);
            p.Poly(LampClear, 4.067f, 0.587f, 4.067f, 0.656f, 4.1f, 0.668f, 4.175f, 0.666f, 4.192f, 0.627f,
                4.18f, 0.587f);
            p.Rect(GlassMid, 4.08f, 0.598f, 4.17f, 0.608f);

            p.ClipToBody();

            // Lábio no alto da tampa traseira.
            p.Rect(c.Lighter, 0.1f, 0.955f, 0.48f, 0.955f + px);

            // Ponteira do escapamento saindo por baixo do para-choque.
            p.Rect(ChromeDark, 0.092f, 0.249f, 0.275f, 0.297f);
            p.Rect(Black, 0.092f, 0.249f, 0.092f + px, 0.297f);
        }
    }
}
