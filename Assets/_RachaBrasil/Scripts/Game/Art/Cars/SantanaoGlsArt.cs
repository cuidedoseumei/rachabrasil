using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Santanão GLS 2000: o Volkswagen Santana GLS 2.0 de 1988, o sedã executivo feito no Brasil, aqui na
    /// carroceria de 2 portas da imagem. A forma foi traçada numa vista de lado sem perspectiva: o
    /// porta-malas comprido e reto, a coluna traseira inclinada, o teto comprido e reto, o para-brisa
    /// inclinado e o capô comprido até a frente reta. Detalhes: os para-choques pretos envolventes com o
    /// filete cromado, o friso preto da lateral, o vinco claro da cintura, o vidro lateral traseiro e o da
    /// porta com a moldura preta, a coluna preta, o quebra-vento, o retrovisor preto, a maçaneta preta, a
    /// tampa do tanque, as caixas de roda com a borda, a lanterna âmbar, o farol com a seta e as rodas de
    /// malha cruzada.
    /// Medidas: 2,55 m de entre-eixos e 1,40 m de altura; o comprimento ficou o do traçado, 4,38 m.
    /// </summary>
    internal static class SantanaoGlsArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 ChromeDark = new Color32(104, 108, 116, 255);
        private static readonly Color32 Well = new Color32(14, 14, 18, 255);
        private static readonly Color32 Frame = new Color32(22, 22, 26, 255);
        private static readonly Color32 Rubber = new Color32(34, 34, 40, 255);
        private static readonly Color32 RubberLight = new Color32(62, 62, 70, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampAmber = new Color32(222, 128, 36, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "santanao_2000",
                inspiration = "Volkswagen Santana GLS 2.0 1988 (2 portas)",
                widthM = 1.69f,
                heightM = 1.40f,
                wheelbaseM = 2.55f,
                rearOverhangM = 0.973f,
                frontOverhangM = 0.856f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.SantanaCrossLace
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,973
            float front = p.FrontAxleX; // 3,523
            float length = front + 0.856f;
            float px = p.Pixel;

            // Lataria: porta-malas comprido, coluna inclinada, teto comprido, para-brisa inclinado e o capô
            // comprido até a frente reta; os para-choques entram no contorno.
            p.Poly(c.Base, 0.09f, 0.946f, 0.075f, 0.906f, 0.074f, 0.805f, 0.078f, 0.755f, 0.074f, 0.705f,
                0.089f, 0.654f, 0.1f, 0.616f, 0.02f, 0.616f, 0f, 0.594f, 0f, 0.554f, 0.021f, 0.503f, 0.067f, 0.453f, 0.142f, 0.403f, 0.2f, 0.357f,
                0.7f, 0.322f, 0.75f, 0.252f, 1.3f, 0.242f, 3.18f, 0.242f, 3.82f, 0.272f, 4.25f, 0.282f, 4.3f, 0.322f, 4.3f, 0.423f, 4.355f, 0.453f,
                4.379f, 0.503f, 4.379f, 0.564f, 4.36f, 0.584f, 4.298f, 0.604f, 4.298f, 0.755f, 4.28f, 0.785f, 4.25f, 0.806f, 4.2f, 0.829f, 4.15f, 0.843f,
                4.1f, 0.854f, 4.05f, 0.868f, 4f, 0.875f, 3.95f, 0.885f, 3.9f, 0.893f, 3.85f, 0.9f, 3.8f, 0.907f, 3.75f, 0.914f, 3.7f, 0.921f,
                3.65f, 0.924f, 3.6f, 0.932f, 3.55f, 0.935f, 3.5f, 0.939f, 3.45f, 0.942f, 3.4f, 0.946f, 3.35f, 0.949f, 3.3f, 0.953f, 3.25f, 0.957f,
                3.2f, 0.961f, 3.12f, 0.977f, 3.05f, 1.018f, 3f, 1.053f, 2.95f, 1.085f, 2.9f, 1.121f, 2.85f, 1.153f, 2.8f, 1.185f, 2.75f, 1.221f,
                2.7f, 1.254f, 2.65f, 1.289f, 2.6f, 1.318f, 2.55f, 1.349f, 2.5f, 1.367f, 2.45f, 1.374f, 2.4f, 1.381f, 2.35f, 1.385f, 2.3f, 1.389f,
                2.2f, 1.393f, 2.1f, 1.397f, 2f, 1.4f, 1.7f, 1.4f, 1.6f, 1.397f, 1.5f, 1.393f, 1.4f, 1.389f, 1.35f, 1.385f, 1.3f, 1.381f,
                1.25f, 1.374f, 1.2f, 1.36f, 1.15f, 1.339f, 1.1f, 1.303f, 1.05f, 1.271f, 1f, 1.242f, 0.95f, 1.21f, 0.9f, 1.178f, 0.85f, 1.146f,
                0.8f, 1.111f, 0.75f, 1.078f, 0.7f, 1.046f, 0.65f, 1.032f, 0.6f, 1.025f, 0.55f, 1.021f, 0.5f, 1.018f, 0.45f, 1.014f, 0.4f, 1.011f,
                0.35f, 1.003f, 0.3f, 1f, 0.25f, 0.993f, 0.2f, 0.986f, 0.15f, 0.979f, 0.11f, 0.962f);
            p.SealBody();

            // Luz: acima da cintura mais claro e a parte de cima brilhando.
            p.Rect(c.Light, 0f, 0.74f, length, 1.46f);
            p.TopLight(c.Lighter, 0.957f);
            p.Line(c.Lighter, 0.07f, 0.735f, 3.05f, 0.735f);
            p.Line(c.Lighter, 3.05f, 0.735f, 4.28f, 0.695f);
            p.Line(c.Dark, 0.07f, 0.735f - px, 3.05f, 0.735f - px);
            p.Line(c.Darker, 0.68f, 1.037f, 1.16f, 1.339f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Lighter, rear, 0.2945f, 0.37f, 0.40f);
            p.Ellipse(c.Lighter, front, 0.2945f, 0.36f, 0.40f);
            p.Ellipse(c.Base, rear, 0.2945f, 0.355f, 0.38f);
            p.Ellipse(c.Base, front, 0.2945f, 0.345f, 0.38f);

            // Friso preto da lateral com o filete cromado.
            p.Rect(Rubber, 1.3f, 0.5f, 3.18f, 0.539f);
            p.Line(Chrome, 1.3f, 0.534f, 3.18f, 0.534f);

            // Lanterna âmbar na traseira.
            p.Rect(Frame, 0.075f, 0.762f, 0.177f, 0.898f);
            p.Rect(LampAmber, 0.08f, 0.767f, 0.172f, 0.893f);
            p.Rect(Shade(LampAmber, 1.15f), 0.08f, 0.856f, 0.172f, 0.893f);

            // Tampa do tanque.
            p.Rect(c.Darker, 0.647f, 0.772f, 0.81f, 0.901f);
            p.Rect(c.Light, 0.647f + px, 0.772f + px, 0.81f - px, 0.901f - px);

            // Vidros com a moldura preta: o lateral traseiro, a coluna preta, o da porta e o quebra-vento.
            p.Poly(Frame, 0.89f, 0.926f, 2.97f, 0.911f, 2.56f, 1.346f, 1.17f, 1.346f);
            p.Poly(Glass, 0.93f, 0.951f, 1.75f, 0.951f, 1.75f, 1.321f, 1.18f, 1.321f);
            p.Poly(GlassLight, 1.05f, 0.957f, 1.745f, 0.957f, 1.745f, 1.314f, 1.2f, 1.314f, 1.05f, 1.087f);
            p.Poly(Glass, 1.883f, 0.926f, 2.49f, 0.926f, 2.49f, 1.312f, 1.883f, 1.312f);
            p.Poly(GlassLight, 1.893f, 0.936f, 2.48f, 0.936f, 2.48f, 1.302f, 1.893f, 1.302f);
            p.Poly(GlassMid, 2.55f, 0.926f, 2.85f, 0.926f, 2.55f, 1.249f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassLight, 2.56f, 1.344f, 3.13f, 0.975f, 3.08f, 0.972f, 2.53f, 1.329f);
            p.Line(Frame, 3.05f, 0.982f, 3.18f, 1.007f);

            // Retrovisor preto.
            p.Rect(Frame, 2.7f, 0.909f, 2.933f, 1.035f);
            p.Rect(RubberLight, 2.71f, 1.012f, 2.92f, 1.027f);

            // Recorte da porta e a maçaneta preta.
            p.Line(c.Darker, 1.808f, 0.911f, 1.808f, 0.423f);
            p.Line(c.Darker, 1.808f, 0.423f, 1.842f, 0.33f);
            p.Line(c.Darker, 1.842f, 0.33f, 3.04f, 0.33f);
            p.Line(c.Darker, 3.02f, 0.911f, 3.045f, 0.805f);
            p.Line(c.Darker, 3.045f, 0.805f, 3.05f, 0.332f);
            p.Rect(Frame, 1.858f, 0.8f, 2.083f, 0.843f);
            p.Rect(Chrome, 1.9f, 0.783f, 2.06f, 0.805f);
            p.Ellipse(ChromeDark, 1.878f, 0.822f, 0.012f, 0.012f);

            // Farol com a seta embaixo.
            p.Rect(Frame, 4.22f, 0.602f, 4.298f, 0.755f);
            p.Rect(LampLens, 4.225f, 0.659f, 4.292f, 0.75f);
            p.Rect(LampAmber, 4.225f, 0.607f, 4.292f, 0.656f);

            // Para-choques pretos envolventes com o filete cromado.
            p.Poly(Rubber, 0f, 0.594f, 0.02f, 0.616f, 0.7f, 0.616f, 0.73f, 0.594f, 0.7f, 0.523f, 0.68f, 0.403f,
                0.62f, 0.372f, 0.2f, 0.357f, 0.142f, 0.403f, 0.067f, 0.453f, 0.021f, 0.503f, 0f, 0.554f);
            p.Line(Chrome, 0.03f, 0.564f, 0.69f, 0.564f);
            p.Poly(Rubber, 3.8f, 0.579f, 4.36f, 0.584f, 4.379f, 0.564f, 4.379f, 0.503f, 4.355f, 0.453f, 4.3f, 0.423f,
                4.3f, 0.322f, 4.25f, 0.282f, 3.82f, 0.272f);
            p.Line(Chrome, 3.83f, 0.559f, 4.36f, 0.562f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.2945f, 0.325f, 0.354f);
            p.Ellipse(Well, front, 0.2945f, 0.315f, 0.36f);

            p.ClipToBody();
        }

        private static Color32 Shade(Color32 color, float k)
        {
            return PlaceholderArt.Shade(color, k);
        }
    }
}
