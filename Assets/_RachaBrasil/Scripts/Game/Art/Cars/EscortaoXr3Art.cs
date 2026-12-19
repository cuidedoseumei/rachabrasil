using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Escortão XR3: o Ford Escort XR3 de 1984, o hatch de 3 portas feito no Brasil com o CHT 1.6. A forma
    /// foi traçada numa vista de lado sem perspectiva: a traseira reta com o aerofólio preto na tampa, a
    /// coluna traseira deitada com o vidro da tampa, o teto reto, o para-brisa inclinado e o capô em
    /// queda até a frente baixa. Detalhes: os para-choques pretos, o defletor preto embaixo da frente, as
    /// peças pretas no pé das caixas de roda, o friso preto da lateral, as caixas de roda saltadas, o
    /// vidro lateral traseiro pontudo e o da porta com a moldura preta, a coluna preta, o retrovisor
    /// preto, a maçaneta preta com a fechadura, a tampa do tanque redonda, a lanterna, a seta âmbar da
    /// frente e as rodas de liga de quatro furos.
    /// Medidas: 2,40 m de entre-eixos e 1,34 m de altura; o comprimento ficou o do traçado, 3,96 m.
    /// </summary>
    internal static class EscortaoXr3Art
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 ChromeDark = new Color32(104, 108, 116, 255);
        private static readonly Color32 Well = new Color32(14, 14, 18, 255);
        private static readonly Color32 Frame = new Color32(22, 22, 26, 255);
        private static readonly Color32 Rubber = new Color32(36, 36, 42, 255);
        private static readonly Color32 RubberLight = new Color32(64, 64, 72, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampAmber = new Color32(222, 128, 36, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "escortao_xr3",
                inspiration = "Ford Escort XR3 1.6 1984 (3 portas)",
                widthM = 1.59f,
                heightM = 1.336f,
                wheelbaseM = 2.40f,
                rearOverhangM = 0.858f,
                frontOverhangM = 0.705f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Xr3FourHole
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,858
            float front = p.FrontAxleX; // 3,258
            float length = front + 0.705f;
            float px = p.Pixel;

            // Lataria: traseira reta com o aerofólio, coluna deitada, teto reto, para-brisa inclinado e o
            // capô em queda; os para-choques, o defletor e as peças pretas entram no contorno.
            p.Poly(c.Base, 0.09f, 0.895f, 0.092f, 0.876f, 0.088f, 0.78f, 0.085f, 0.684f, 0.1f, 0.607f,
                0.11f, 0.588f, 0.1f, 0.567f, 0.02f, 0.567f, 0f, 0.559f, 0f, 0.453f, 0.02f, 0.439f, 0.1f, 0.434f, 0.11f, 0.376f, 0.15f, 0.319f,
                0.2f, 0.28f, 0.55f, 0.266f, 1.17f, 0.194f, 1.5f, 0.194f, 2.95f, 0.203f, 3.6f, 0.175f, 3.667f, 0.175f, 3.667f, 0.252f, 3.8f, 0.256f,
                3.85f, 0.3f, 3.86f, 0.328f, 3.86f, 0.415f, 3.95f, 0.434f, 3.965f, 0.444f, 3.965f, 0.53f, 3.95f, 0.545f, 3.895f, 0.549f, 3.88f, 0.684f,
                3.85f, 0.718f, 3.8f, 0.746f, 3.75f, 0.767f, 3.7f, 0.783f, 3.65f, 0.799f, 3.6f, 0.812f, 3.55f, 0.822f, 3.5f, 0.832f, 3.45f, 0.844f,
                3.4f, 0.851f, 3.35f, 0.861f, 3.3f, 0.871f, 3.25f, 0.877f, 3.2f, 0.884f, 3.15f, 0.891f, 3.1f, 0.897f, 3.05f, 0.904f, 3f, 0.91f,
                2.95f, 0.914f, 2.9f, 0.92f, 2.8f, 0.926f, 2.7f, 0.998f, 2.65f, 1.035f, 2.6f, 1.07f, 2.55f, 1.103f, 2.5f, 1.139f, 2.45f, 1.171f,
                2.4f, 1.208f, 2.35f, 1.24f, 2.3f, 1.283f, 2.25f, 1.303f, 2.2f, 1.311f, 2.15f, 1.315f, 2.1f, 1.322f, 2f, 1.325f, 1.9f, 1.332f,
                1.75f, 1.336f, 1.45f, 1.336f, 1.3f, 1.332f, 1.2f, 1.325f, 1.1f, 1.315f, 1.05f, 1.312f, 1f, 1.303f, 0.95f, 1.283f, 0.9f, 1.257f,
                0.85f, 1.227f, 0.8f, 1.201f, 0.75f, 1.175f, 0.7f, 1.145f, 0.65f, 1.116f, 0.6f, 1.087f, 0.55f, 1.057f, 0.5f, 1.028f, 0.45f, 0.995f,
                0.4f, 0.979f, 0.38f, 0.948f, 0.32f, 0.967f, 0.07f, 0.97f, 0.04f, 0.963f, 0.04f, 0.939f, 0.07f, 0.924f);
            p.SealBody();

            // Luz: acima da cintura mais claro e a parte de cima brilhando.
            p.Rect(c.Light, 0f, 0.722f, length, 1.357f);
            p.TopLight(c.Lighter, 0.924f);
            p.Line(c.Lighter, 0.11f, 0.78f, 0.66f, 0.78f);

            // Aerofólio preto na tampa traseira.
            p.Poly(Rubber, 0.04f, 0.963f, 0.07f, 0.97f, 0.32f, 0.967f, 0.38f, 0.948f, 0.36f, 0.929f, 0.3f, 0.919f,
                0.12f, 0.91f, 0.09f, 0.895f, 0.07f, 0.924f, 0.04f, 0.939f);
            p.Line(RubberLight, 0.06f, 0.966f, 0.32f, 0.963f);

            // Vidro da tampa, a faixa ao longo da coluna deitada.
            p.Poly(Glass, 0.38f, 0.955f, 0.4f, 0.975f, 0.45f, 0.991f, 0.5f, 1.024f, 0.55f, 1.053f,
                0.6f, 1.083f, 0.65f, 1.113f, 0.7f, 1.141f, 0.75f, 1.171f, 0.8f, 1.197f, 0.85f, 1.223f, 0.9f, 1.253f, 0.95f, 1.279f, 0.97f, 1.289f,
                0.96f, 1.27f);

            // Caixas de roda saltadas.
            p.Ellipse(c.Lighter, rear, 0.289f, 0.40f, 0.438f);
            p.Ellipse(c.Lighter, front, 0.289f, 0.40f, 0.438f);
            p.Ellipse(c.Base, rear, 0.289f, 0.385f, 0.41f);
            p.Ellipse(c.Base, front, 0.289f, 0.385f, 0.41f);

            // Friso preto da lateral.
            p.Rect(Rubber, 1.2f, 0.487f, 2.9f, 0.511f);
            p.Line(RubberLight, 1.2f, 0.509f, 2.9f, 0.509f);

            // Lanterna da traseira.
            p.Rect(Frame, 0.09f, 0.578f, 0.175f, 0.732f);
            p.Rect(LampAmber, 0.097f, 0.583f, 0.17f, 0.727f);
            p.Rect(Shade(LampAmber, 1.15f), 0.097f, 0.684f, 0.17f, 0.727f);

            // Tampa do tanque redonda.
            p.Ellipse(Frame, 0.455f, 0.662f, 0.042f, 0.042f);
            p.Ellipse(RubberLight, 0.455f, 0.662f, 0.012f, 0.012f);

            // Vidros com a moldura preta: o lateral traseiro pontudo, a coluna preta e o da porta.
            p.Poly(Frame, 0.63f, 0.888f, 2.69f, 0.888f, 2.18f, 1.285f, 1f, 1.285f);
            p.Poly(Glass, 0.67f, 0.905f, 1.5f, 0.905f, 1.5f, 1.232f, 1.03f, 1.232f);
            p.Poly(GlassLight, 0.9f, 0.91f, 1.495f, 0.91f, 1.495f, 1.217f, 1.05f, 1.217f, 0.9f, 1.059f);
            p.Poly(Glass, 1.65f, 0.905f, 2.55f, 0.905f, 2.2f, 1.215f, 1.65f, 1.215f);
            p.Poly(GlassLight, 1.66f, 0.915f, 2.5f, 0.915f, 2.18f, 1.203f, 1.66f, 1.203f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassLight, 2.25f, 1.294f, 2.78f, 0.929f, 2.74f, 0.929f, 2.22f, 1.289f);
            p.Line(Frame, 2.74f, 0.934f, 2.86f, 0.967f);

            // Retrovisor preto.
            p.Rect(Frame, 2.42f, 0.895f, 2.47f, 0.953f);
            p.Rect(Frame, 2.47f, 0.876f, 2.63f, 0.984f);
            p.Rect(RubberLight, 2.48f, 0.963f, 2.62f, 0.977f);
            p.Poly(c.Lighter, 2.45f, 0.847f, 2.55f, 0.847f, 2.53f, 0.78f, 2.46f, 0.78f);

            // Recorte da porta e a maçaneta preta com a fechadura.
            p.Line(c.Darker, 1.55f, 0.888f, 1.52f, 0.828f);
            p.Line(c.Darker, 1.52f, 0.828f, 1.517f, 0.732f);
            p.Line(c.Darker, 1.517f, 0.732f, 1.525f, 0.396f);
            p.Line(c.Darker, 1.525f, 0.396f, 1.56f, 0.287f);
            p.Line(c.Darker, 1.56f, 0.287f, 2.7f, 0.287f);
            p.Line(c.Darker, 2.733f, 0.867f, 2.725f, 0.684f);
            p.Line(c.Darker, 2.725f, 0.684f, 2.708f, 0.287f);
            p.Rect(Frame, 1.633f, 0.744f, 1.775f, 0.796f);
            p.Rect(RubberLight, 1.643f, 0.785f, 1.765f, 0.792f);
            p.Ellipse(ChromeDark, 1.6f, 0.737f, 0.012f, 0.012f);

            // Seta âmbar e a borda do farol na frente.
            p.Poly(LampLens, 3.76f, 0.543f, 3.88f, 0.543f, 3.895f, 0.703f, 3.86f, 0.722f);
            p.Poly(LampAmber, 3.767f, 0.549f, 3.875f, 0.549f, 3.885f, 0.684f, 3.85f, 0.703f, 3.78f, 0.646f);

            // Para-choques pretos e o defletor da frente.
            p.Poly(Rubber, 0f, 0.453f, 0f, 0.559f, 0.02f, 0.567f, 0.52f, 0.567f, 0.53f, 0.549f, 0.51f, 0.463f,
                0.48f, 0.439f, 0.02f, 0.439f);
            p.Rect(RubberLight, 0.02f, 0.551f, 0.51f, 0.561f);
            p.Poly(Rubber, 3.6f, 0.543f, 3.95f, 0.545f, 3.965f, 0.53f, 3.965f, 0.444f, 3.95f, 0.434f, 3.62f, 0.415f,
                3.6f, 0.434f);
            p.Rect(RubberLight, 3.62f, 0.528f, 3.95f, 0.538f);
            p.Poly(Rubber, 3.65f, 0.319f, 3.86f, 0.328f, 3.85f, 0.3f, 3.8f, 0.256f, 3.65f, 0.252f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.289f, 0.34f, 0.334f);
            p.Ellipse(Well, front, 0.289f, 0.34f, 0.334f);

            // Peças pretas no pé das caixas de roda.
            p.Poly(Rubber, 1.13f, 0.492f, 1.19f, 0.473f, 1.24f, 0.3f, 1.5f, 0.295f, 1.5f, 0.199f, 1.2f, 0.194f,
                1.17f, 0.213f, 1.2f, 0.3f, 1.17f, 0.415f);
            p.Poly(Rubber, 3.57f, 0.511f, 3.62f, 0.521f, 3.667f, 0.473f, 3.667f, 0.175f, 3.6f, 0.175f, 3.585f, 0.3f);

            p.ClipToBody();
        }

        private static Color32 Shade(Color32 color, float k)
        {
            return PlaceholderArt.Shade(color, k);
        }
    }
}
