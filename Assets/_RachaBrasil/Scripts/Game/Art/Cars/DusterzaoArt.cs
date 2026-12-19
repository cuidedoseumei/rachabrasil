using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Dusterzão 4x4: o Renault Duster de primeira geração de 2015, feito no Brasil. A forma foi traçada
    /// numa vista de lado sem perspectiva: traseira curta com a tampa inclinada e o lábio no teto, a
    /// lanterna alta e estreita, teto reto e alto com o rack preto, para-brisa inclinado e o capô alto e
    /// reto caindo na frente curta. Detalhes: vigia lateral de cantos redondos atrás da porta, tampa do
    /// tanque no para-lama, coluna do meio preta, retrovisor da cor do carro sobre o pé preto, maçanetas
    /// da cor do carro, pisca no para-lama, para-choques com a parte de baixo em plástico preto, soleira
    /// preta com o filete, refletor atrás e as rodas cinza de cinco raios da vista de
    /// lado. Medidas: 2,67 m de entre-eixos e 1,695 m de altura com o rack, da ficha; o comprimento
    /// ficou o do traçado, 4,14 m (a ficha diz 4,32 m).
    /// </summary>
    internal static class DusterzaoArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 Plastic = new Color32(40, 40, 46, 255);
        private static readonly Color32 PlasticLight = new Color32(62, 62, 70, 255);
        private static readonly Color32 LampRed = new Color32(176, 20, 26, 255);
        private static readonly Color32 LampDarkRed = new Color32(120, 12, 18, 255);
        private static readonly Color32 LampClear = new Color32(214, 220, 226, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "dusterzao_4x4",
                inspiration = "Renault Duster 2.0 16V 4x4 2015 (primeira geração)",
                widthM = 1.82f,
                heightM = 1.695f,
                wheelbaseM = 2.673f,
                rearOverhangM = 0.73f,
                frontOverhangM = 0.733f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.DusterFiveGrey
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,73
            float front = p.FrontAxleX; // 3,403
            float length = front + 0.733f;
            float px = p.Pixel;

            // Lataria: traseira curta com a tampa inclinada, teto reto e alto, para-brisa inclinado e o
            // capô alto caindo na frente curta.
            p.Poly(c.Base,
                0.4f, 0.318f, 0.3f, 0.368f, 0.15f, 0.378f, 0.099f, 0.437f, 0.061f, 0.477f, 0.027f, 0.517f,
                0.007f, 0.596f, 0f, 0.636f, 0f, 0.676f, 0.017f, 0.716f, 0.024f, 0.755f, 0.031f, 0.795f,
                0.051f, 0.835f, 0.055f, 0.895f, 0.044f, 0.954f, 0.044f, 0.994f, 0.06f, 1.054f, 0.075f, 1.113f,
                0.09f, 1.173f, 0.12f, 1.233f, 0.153f, 1.272f, 0.211f, 1.352f, 0.276f, 1.431f, 0.351f, 1.511f,
                0.375f, 1.551f, 0.4f, 1.575f, 0.52f, 1.585f, 0.6f, 1.6f, 2.2f, 1.6f, 2.28f, 1.575f,
                2.34f, 1.542f, 2.4f, 1.518f, 2.46f, 1.488f, 2.52f, 1.457f, 2.58f, 1.426f, 2.64f, 1.393f,
                2.7f, 1.356f, 2.76f, 1.318f, 2.82f, 1.281f, 2.88f, 1.243f, 2.94f, 1.203f, 3f, 1.162f,
                3.06f, 1.141f, 3.18f, 1.149f, 3.24f, 1.142f, 3.3f, 1.135f, 3.36f, 1.135f, 3.42f, 1.122f,
                3.48f, 1.115f, 3.54f, 1.108f, 3.6f, 1.098f, 3.66f, 1.087f, 3.72f, 1.075f, 3.78f, 1.061f,
                3.84f, 1.048f, 3.9f, 1.027f, 3.96f, 1.003f, 3.99f, 0.974f, 4.01f, 0.954f, 4.02f, 0.914f,
                4.044f, 0.835f, 4.061f, 0.755f, 4.102f, 0.716f, 4.122f, 0.636f, 4.125f, 0.596f, 4.108f, 0.557f,
                4.067f, 0.477f, 4.006f, 0.398f, 3.917f, 0.318f, 3.805f, 0.278f, 3.72f, 0.288f, 1f, 0.298f);
            p.SealBody();

            // Luz: faixa clara logo abaixo dos vidros e a parte de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.974f, length, 1.093f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.547f);
            p.TopLight(c.Lighter, 0.944f);

            // Vidro da tampa traseira, visto de lado como uma faixa na quina.
            p.Poly(GlassMid, 0.38f, 1.566f, 0.21f, 1.322f, 0.235f, 1.322f, 0.4f, 1.551f);

            // Vigia lateral de cantos redondos atrás da porta.
            p.Poly(Black, 0.62f, 1.521f, 1.03f, 1.526f, 1.04f, 1.491f, 0.95f, 1.173f, 0.92f, 1.158f,
                0.78f, 1.173f, 0.56f, 1.292f, 0.54f, 1.342f, 0.58f, 1.451f);
            p.Poly(Glass, 0.64f, 1.496f, 1.005f, 1.501f, 1.01f, 1.481f, 0.93f, 1.193f, 0.79f, 1.198f,
                0.59f, 1.302f, 0.575f, 1.342f, 0.605f, 1.441f);
            p.Poly(GlassMid, 0.64f, 1.496f, 1.005f, 1.501f, 1.01f, 1.481f, 0.99f, 1.411f, 0.62f, 1.411f);

            // Moldura preta das portas: vidro da porta de trás, coluna do meio preta e o vidro da
            // porta da frente até o canto do retrovisor.
            p.Poly(Black, 1.075f, 1.113f, 1.075f, 1.511f, 1.12f, 1.561f, 1.93f, 1.561f, 2.2f, 1.511f,
                2.47f, 1.411f, 2.66f, 1.272f, 2.75f, 1.163f, 2.77f, 1.064f, 2f, 1.054f, 1.78f, 1.113f);
            p.Poly(Glass, 1.11f, 1.133f, 1.1f, 1.491f, 1.13f, 1.526f, 1.765f, 1.526f, 1.765f, 1.133f);
            p.Poly(Glass, 2f, 1.078f, 1.93f, 1.491f, 2.183f, 1.458f, 2.467f, 1.359f, 2.633f, 1.242f,
                2.7f, 1.176f, 2.72f, 1.083f);
            p.Poly(GlassMid, 1.1f, 1.411f, 1.1f, 1.491f, 1.13f, 1.526f, 1.765f, 1.526f, 1.765f, 1.411f);
            p.Poly(GlassMid, 1.95f, 1.411f, 1.93f, 1.491f, 2.183f, 1.458f, 2.4f, 1.382f, 2.44f, 1.411f);
            p.Poly(GlassLight, 1.36f, 1.133f, 1.47f, 1.526f, 1.53f, 1.526f, 1.42f, 1.133f);
            p.Poly(GlassLight, 2.25f, 1.069f, 2.35f, 1.411f, 2.4f, 1.392f, 2.31f, 1.067f);
            p.Poly(GlassMid, 2.34f, 1.542f, 2.46f, 1.488f, 2.58f, 1.426f, 2.7f, 1.356f, 2.82f, 1.281f,
                2.94f, 1.203f, 3f, 1.162f, 2.95f, 1.158f, 2.8f, 1.252f, 2.6f, 1.392f, 2.38f, 1.511f); // para-brisa

            // Grade preta no pé do para-brisa com a palheta.
            p.Poly(Black, 2.98f, 1.153f, 3.02f, 1.178f, 3.14f, 1.143f, 3.12f, 1.128f, 3f, 1.143f);

            // Retrovisor da cor do carro sobre o pé preto.
            p.Poly(Black, 2.66f, 1.064f, 2.78f, 1.093f, 2.78f, 1.054f);
            p.Poly(c.Base, 2.7f, 1.064f, 2.7f, 1.183f, 2.74f, 1.208f, 2.8f, 1.208f, 2.85f, 1.143f,
                2.85f, 1.074f, 2.8f, 1.049f);
            p.Rect(c.Dark, 2.7f, 1.064f, 2.718f, 1.183f);
            p.Rect(c.Lighter, 2.74f, 1.208f - px, 2.8f, 1.208f);

            // Recortes das portas: a de trás descendo pela coluna e contornando a caixa de roda, a emenda
            // do meio e a da frente.
            p.Line(c.Darker, 1.158f, 1.582f, 1f, 1.16f);
            p.Line(c.Darker, 1f, 1.16f, 0.983f, 1.061f);
            p.Line(c.Darker, 0.983f, 1.061f, 1.033f, 0.927f);
            p.Line(c.Darker, 1.033f, 0.927f, 1.133f, 0.795f);
            p.Line(c.Darker, 1.133f, 0.795f, 1.217f, 0.646f);
            p.Line(c.Darker, 1.217f, 0.646f, 1.25f, 0.547f);
            p.Line(c.Darker, 1.25f, 0.547f, 1.3f, 0.464f);
            p.Line(c.Darker, 1.3f, 0.464f, 1.3f, 0.417f);
            p.Rect(c.Darker, 1.3f, 0.414f, 2.92f, 0.414f + px);
            p.Line(c.Darker, 1.892f, 1.093f, 1.933f, 0.895f);
            p.Line(c.Darker, 1.933f, 0.895f, 1.933f, 0.417f);
            p.Line(c.Darker, 2.9f, 1.176f, 2.942f, 0.895f);
            p.Line(c.Darker, 2.942f, 0.895f, 2.942f, 0.596f);
            p.Line(c.Darker, 2.942f, 0.596f, 2.9f, 0.417f);
            p.Line(c.Dark, 1.3f, 0.517f, 2.93f, 0.517f);

            // Maçanetas da cor do carro com o rebaixo atrás.
            p.Ellipse(c.Darker, 1.19f, 0.949f, 0.07f, 0.025f);
            p.Rect(c.Dark, 1.083f, 0.954f, 1.292f, 0.994f);
            p.Rect(c.Lighter, 1.083f, 0.994f - px, 1.292f, 0.994f);
            p.Ellipse(c.Darker, 2.07f, 0.91f, 0.07f, 0.025f);
            p.Rect(c.Dark, 1.967f, 0.911f, 2.175f, 0.952f);
            p.Rect(c.Lighter, 1.967f, 0.952f - px, 2.175f, 0.952f);

            // Tampa do tanque de cantos redondos no para-lama traseiro.
            p.Rect(c.Darker, 0.62f, 0.914f, 0.83f, 0.914f + px);
            p.Rect(c.Darker, 0.62f, 1.083f - px, 0.83f, 1.083f);
            p.Rect(c.Darker, 0.6f, 0.934f, 0.6f + px, 1.064f);
            p.Rect(c.Darker, 0.85f - px, 0.934f, 0.85f, 1.064f);
            p.Line(c.Darker, 0.6f, 0.934f, 0.62f, 0.914f);
            p.Line(c.Darker, 0.6f, 1.064f, 0.62f, 1.083f);
            p.Line(c.Darker, 0.85f, 0.934f, 0.83f, 0.914f);
            p.Line(c.Darker, 0.85f, 1.064f, 0.83f, 1.083f);

            // Vinco que desce da lanterna, emenda do para-lama dianteiro e o pisca no para-lama.
            p.Line(c.Darker, 0.183f, 0.936f, 0.367f, 0.911f);
            p.Line(c.Darker, 0.367f, 0.911f, 0.5f, 0.778f);
            p.Line(c.Darker, 3.933f, 0.803f, 3.683f, 0.795f);
            p.Line(c.Darker, 3.683f, 0.795f, 3.65f, 0.746f);
            p.Rect(LampClear, 2.958f, 0.957f, 3.025f, 0.977f);

            // Parte de baixo dos para-choques em plástico preto, com o refletor atrás e o farol de
            // neblina na frente, e a soleira preta com o filete entre as rodas.
            p.Poly(Plastic, 0f, 0.616f, 0.23f, 0.567f, 0.37f, 0.547f, 0.42f, 0.298f, 0.06f, 0.368f, 0f, 0.447f);
            p.Rect(LampDarkRed, 0.083f, 0.489f, 0.133f, 0.522f);
            p.Poly(Plastic, 3.76f, 0.577f, 4.14f, 0.641f, 4.12f, 0.547f, 4.05f, 0.417f, 3.95f, 0.338f,
                3.8f, 0.268f, 3.74f, 0.278f);
            p.Rect(PlasticLight, 3.95f, 0.398f, 4.02f, 0.527f);
            p.Ellipse(Black, 3.985f, 0.462f, 0.025f, 0.04f);
            p.Rect(Plastic, 1.15f, 0.288f, 3.1f, 0.403f);
            p.Rect(Chrome, 1.3f, 0.393f, 2.92f, 0.403f);

            // Caixas de roda grandes, com a folga alta de utilitário.
            p.Ellipse(Well, rear + 0.05f, 0.343f, 0.46f, 0.455f);
            p.Ellipse(Well, front + 0.02f, 0.343f, 0.40f, 0.462f);

            // Lanterna alta e estreita, com a luz de ré redonda.
            p.Poly(LampRed, 0.075f, 1.183f, 0.15f, 1.198f, 0.205f, 1.163f, 0.2f, 0.914f, 0.16f, 0.88f,
                0.09f, 0.885f, 0.065f, 0.944f, 0.06f, 1.093f);
            p.Line(Black, 0.15f, 1.198f, 0.205f, 1.163f);
            p.Line(Black, 0.205f, 1.163f, 0.2f, 0.914f);
            p.Line(Black, 0.2f, 0.914f, 0.16f, 0.88f);
            p.Rect(LampDarkRed, 0.15f, 1.093f, 0.19f, 1.163f);
            p.Ellipse(LampClear, 0.11f, 1.029f, 0.03f, 0.035f);

            // Farol alto no canto do capô.
            p.Poly(LampClear, 3.892f, 0.952f, 4.01f, 0.939f, 4.04f, 0.895f, 4.065f, 0.746f, 4f, 0.75f,
                3.91f, 0.885f);
            p.Ellipse(GlassMid, 3.98f, 0.855f, 0.03f, 0.04f);
            p.Line(Black, 3.892f, 0.952f, 4.01f, 0.939f);

            p.ClipToBody();

            // Rack preto no teto com a barra prateada e os pés nas pontas.
            p.Poly(Black, 0.58f, 1.59f, 0.62f, 1.65f, 0.72f, 1.68f, 0.8f, 1.695f, 2f, 1.695f,
                2.12f, 1.68f, 2.24f, 1.63f, 2.3f, 1.59f, 0.6f, 1.59f);
            p.Rect(Chrome, 1.1f, 1.642f, 1.98f, 1.654f);
            p.Poly(Black, 2.3f, 1.556f, 2.38f, 1.575f, 2.38f, 1.541f);

        }
    }
}
