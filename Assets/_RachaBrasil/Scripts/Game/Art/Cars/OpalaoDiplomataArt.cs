using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Opalão Diplomata SE 4.1: o Chevrolet Opala Diplomata SE de 1988, o sedã de luxo de 4 portas feito
    /// no Brasil com o seis-em-linha 4.1. A forma foi traçada numa vista de lado sem perspectiva: o
    /// porta-malas comprido com a traseira arredondada, a coluna traseira larga com a grade de ventilação,
    /// o teto comprido e reto, o para-brisa inclinado e o capô comprido até a frente reta. Detalhes: os
    /// para-choques envolventes, as saias laterais cinza com o friso cromado, os vidros com a moldura
    /// cromada e preta, o quebra-vento, o retrovisor preto, as maçanetas embutidas, as caixas de roda com
    /// a borda, a lanterna vermelha e âmbar com o aro cromado, o farol com a lanterna de canto, o
    /// escapamento e as rodas de vinte raios.
    /// Medidas: 2,67 m de entre-eixos e 1,38 m de altura; o comprimento ficou o do traçado, 4,54 m.
    /// </summary>
    internal static class OpalaoDiplomataArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 ChromeDark = new Color32(104, 108, 116, 255);
        private static readonly Color32 Pipe = new Color32(150, 152, 158, 255);
        private static readonly Color32 Well = new Color32(12, 12, 16, 255);
        private static readonly Color32 Frame = new Color32(20, 20, 24, 255);
        private static readonly Color32 Skirt = new Color32(62, 62, 68, 255);
        private static readonly Color32 SkirtLight = new Color32(84, 84, 92, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampRed = new Color32(140, 24, 28, 255);
        private static readonly Color32 LampAmber = new Color32(222, 128, 36, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "opalao_diplomata",
                inspiration = "Chevrolet Opala Diplomata SE 4.1 1988 (sedã de 4 portas)",
                widthM = 1.76f,
                heightM = 1.38f,
                wheelbaseM = 2.667f,
                rearOverhangM = 1.137f,
                frontOverhangM = 0.731f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.DiplomataTwenty
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 1,137
            float front = p.FrontAxleX; // 3,804
            float length = front + 0.731f;
            float px = p.Pixel;

            // Lataria: porta-malas comprido, coluna larga, teto comprido, para-brisa inclinado e o capô
            // comprido até a frente reta; os para-choques e o escapamento entram no contorno.
            p.Poly(c.Base, 0.13f, 0.874f, 0.101f, 0.836f, 0.094f, 0.788f, 0.09f, 0.694f, 0.094f, 0.646f,
                0.1f, 0.599f, 0.02f, 0.599f, 0f, 0.58f, 0f, 0.504f, 0.015f, 0.476f, 0.15f, 0.457f, 0.195f, 0.41f, 0.12f, 0.4f, 0.113f, 0.353f,
                0.3f, 0.353f, 0.55f, 0.315f, 0.78f, 0.286f, 1.5f, 0.268f, 3.4f, 0.268f, 4.17f, 0.277f, 4.38f, 0.277f, 4.38f, 0.343f, 4.45f, 0.362f,
                4.45f, 0.41f, 4.52f, 0.447f, 4.536f, 0.485f, 4.53f, 0.533f, 4.49f, 0.556f, 4.453f, 0.599f, 4.449f, 0.646f, 4.446f, 0.694f, 4.438f, 0.741f,
                4.42f, 0.769f, 4.4f, 0.785f, 4.35f, 0.809f, 4.3f, 0.823f, 4.25f, 0.834f, 4.2f, 0.845f, 4.15f, 0.856f, 4.1f, 0.866f, 4.05f, 0.874f,
                4f, 0.88f, 3.95f, 0.891f, 3.9f, 0.898f, 3.85f, 0.905f, 3.8f, 0.909f, 3.75f, 0.915f, 3.7f, 0.923f, 3.65f, 0.929f, 3.6f, 0.933f,
                3.55f, 0.941f, 3.5f, 0.944f, 3.45f, 0.951f, 3.4f, 0.955f, 3.35f, 0.962f, 3.3f, 0.965f, 3.23f, 0.968f, 3.15f, 1.022f, 3.1f, 1.057f,
                3.05f, 1.096f, 3f, 1.136f, 2.95f, 1.171f, 2.9f, 1.21f, 2.85f, 1.246f, 2.8f, 1.281f, 2.75f, 1.32f, 2.7f, 1.341f, 2.65f, 1.352f,
                2.6f, 1.359f, 2.55f, 1.366f, 2.5f, 1.37f, 2.4f, 1.374f, 2.3f, 1.376f, 2.2f, 1.376f, 2.1f, 1.38f, 1.9f, 1.38f, 1.75f, 1.376f,
                1.65f, 1.374f, 1.6f, 1.37f, 1.55f, 1.366f, 1.5f, 1.359f, 1.45f, 1.356f, 1.4f, 1.345f, 1.35f, 1.334f, 1.3f, 1.313f, 1.25f, 1.281f,
                1.2f, 1.242f, 1.15f, 1.21f, 1.1f, 1.175f, 1.05f, 1.139f, 1f, 1.108f, 0.95f, 1.072f, 0.9f, 1.04f, 0.85f, 1.015f, 0.8f, 0.994f,
                0.75f, 0.983f, 0.7f, 0.976f, 0.65f, 0.969f, 0.6f, 0.965f, 0.55f, 0.962f, 0.5f, 0.955f, 0.45f, 0.951f, 0.4f, 0.944f, 0.35f, 0.937f,
                0.3f, 0.929f, 0.25f, 0.923f, 0.2f, 0.912f, 0.15f, 0.894f);
            p.SealBody();

            // Luz: acima do vinco do ombro mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.888f, 1.5f, 0.876f, 3f, 0.855f, 4.4f, 0.769f, 4.6f, 0.769f, 4.6f, 1.451f,
                0f, 1.451f);
            p.TopLight(c.Lighter, 0.968f);

            // Vidro traseiro ao longo da coluna e a grade de ventilação da coluna.
            p.Poly(GlassMid, 0.8f, 0.99f, 0.85f, 1.011f, 0.9f, 1.036f, 0.95f, 1.068f, 1f, 1.104f, 1.05f, 1.135f, 1.1f, 1.171f, 1.15f, 1.206f, 1.2f, 1.238f,
                1.25f, 1.277f, 1.3f, 1.309f, 1.35f, 1.33f, 1.4f, 1.341f, 1.4f, 1.317f, 1.35f, 1.305f, 1.3f, 1.285f, 1.25f, 1.252f, 1.2f, 1.214f,
                1.15f, 1.181f, 1.1f, 1.146f, 1.05f, 1.11f, 1f, 1.079f, 0.95f, 1.043f, 0.9f, 1.012f, 0.85f, 0.986f, 0.8f, 0.965f);
            p.Poly(Frame, 0.875f, 0.964f, 1.25f, 0.964f, 1.26f, 1.039f, 0.96f, 1.039f);
            p.Line(SkirtLight, 0.9f, 0.983f, 1.24f, 0.983f);
            p.Line(SkirtLight, 0.92f, 1.001f, 1.245f, 1.001f);
            p.Line(SkirtLight, 0.94f, 1.02f, 1.25f, 1.02f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Lighter, rear, 0.3145f, 0.375f, 0.355f);
            p.Ellipse(c.Lighter, front, 0.3145f, 0.375f, 0.355f);
            p.Ellipse(c.Base, rear, 0.3145f, 0.362f, 0.344f);
            p.Ellipse(c.Base, front, 0.3145f, 0.362f, 0.344f);

            // Saias laterais cinza com o friso cromado.
            p.Rect(Skirt, 0.31f, 0.367f, 4.13f, 0.566f);
            p.Line(Chrome, 0.33f, 0.537f, 4.1f, 0.537f);
            p.Line(SkirtLight, 0.31f, 0.564f, 4.13f, 0.564f);

            // Lanterna vermelha e âmbar com o aro cromado.
            p.Rect(Chrome, 0.093f, 0.625f, 0.197f, 0.817f);
            p.Rect(LampRed, 0.1f, 0.722f, 0.19f, 0.809f);
            p.Rect(LampAmber, 0.1f, 0.633f, 0.19f, 0.719f);

            // Vidros com a moldura cromada e preta: o fixo e o da porta de trás, a coluna, o da frente e o
            // quebra-vento.
            p.Poly(Chrome, 1.215f, 0.945f, 3.1f, 0.945f, 2.75f, 1.304f, 1.44f, 1.304f, 1.4f, 1.243f);
            p.Poly(Frame, 1.235f, 0.959f, 3.06f, 0.959f, 2.74f, 1.293f, 1.45f, 1.293f, 1.415f, 1.238f);
            p.Poly(Glass, 1.27f, 0.978f, 1.575f, 0.978f, 1.575f, 1.269f, 1.45f, 1.269f, 1.43f, 1.233f);
            p.Poly(GlassLight, 1.33f, 0.978f, 1.57f, 0.978f, 1.57f, 1.262f, 1.46f, 1.262f, 1.44f, 1.215f);
            p.Poly(Glass, 1.6f, 0.978f, 2.14f, 0.978f, 2.14f, 1.269f, 1.6f, 1.269f);
            p.Poly(GlassLight, 1.61f, 0.987f, 2.13f, 0.987f, 2.13f, 1.26f, 1.61f, 1.26f);
            p.Poly(Glass, 2.217f, 0.978f, 2.692f, 0.978f, 2.692f, 1.269f, 2.217f, 1.269f);
            p.Poly(GlassLight, 2.227f, 0.987f, 2.682f, 0.987f, 2.682f, 1.26f, 2.227f, 1.26f);
            p.Poly(GlassMid, 2.717f, 0.973f, 3f, 0.973f, 2.717f, 1.224f);
            p.Line(Chrome, 1.22f, 0.951f, 3.08f, 0.951f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassLight, 2.76f, 1.314f, 3.24f, 0.968f, 3.19f, 0.966f, 2.73f, 1.3f);
            p.Line(Frame, 3.12f, 0.978f, 3.27f, 1.006f);

            // Retrovisor preto.
            p.Rect(Frame, 2.7f, 0.883f, 2.76f, 0.959f);
            p.Rect(Frame, 2.61f, 0.959f, 2.817f, 1.049f);
            p.Rect(SkirtLight, 2.62f, 1.03f, 2.807f, 1.042f);

            // Recortes das portas e as maçanetas embutidas.
            p.Line(c.Darker, 1.23f, 0.945f, 1.23f, 0.694f);
            p.Line(c.Darker, 1.23f, 0.694f, 1.27f, 0.637f);
            p.Line(c.Darker, 1.27f, 0.637f, 1.363f, 0.585f);
            p.Line(c.Darker, 2.18f, 0.945f, 2.18f, 0.355f);
            p.Line(c.Darker, 1.5f, 0.355f, 3.13f, 0.355f);
            p.Line(c.Darker, 3.04f, 0.945f, 3.1f, 0.883f);
            p.Line(c.Darker, 3.1f, 0.883f, 3.125f, 0.788f);
            p.Line(c.Darker, 3.125f, 0.788f, 3.13f, 0.355f);
            p.Rect(ChromeDark, 1.297f, 0.796f, 1.447f, 0.859f);
            p.Rect(Frame, 1.305f, 0.803f, 1.44f, 0.853f);
            p.Rect(ChromeDark, 2.208f, 0.765f, 2.367f, 0.828f);
            p.Rect(Frame, 2.216f, 0.771f, 2.36f, 0.822f);
            p.Ellipse(Chrome, 2.235f, 0.798f, 0.012f, 0.012f);

            // Farol com a lanterna de canto.
            p.Rect(Chrome, 4.328f, 0.563f, 4.447f, 0.738f);
            p.Rect(LampLens, 4.338f, 0.572f, 4.44f, 0.73f);
            p.Rect(LampAmber, 4.37f, 0.623f, 4.4f, 0.656f);

            // Para-choques envolventes.
            p.Poly(Skirt, 0f, 0.58f, 0.02f, 0.599f, 0.3f, 0.599f, 0.31f, 0.585f, 0.31f, 0.466f, 0.29f, 0.457f,
                0.15f, 0.457f, 0.03f, 0.476f, 0f, 0.504f);
            p.Line(SkirtLight, 0.02f, 0.594f, 0.3f, 0.594f);
            p.Poly(Skirt, 4.13f, 0.556f, 4.49f, 0.556f, 4.53f, 0.533f, 4.536f, 0.485f, 4.52f, 0.447f, 4.45f, 0.41f,
                4.45f, 0.362f, 4.38f, 0.343f, 4.38f, 0.277f, 4.17f, 0.277f, 4.15f, 0.315f, 4.13f, 0.41f);
            p.Line(SkirtLight, 4.14f, 0.552f, 4.49f, 0.552f);

            // Escapamento saindo embaixo da traseira.
            p.Rect(Pipe, 0.113f, 0.353f, 0.3f, 0.4f);
            p.Rect(Shade(Pipe, 1.2f), 0.113f, 0.386f, 0.3f, 0.396f);
            p.Rect(Frame, 0.113f, 0.357f, 0.12f, 0.395f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.3145f, 0.35f, 0.336f);
            p.Ellipse(Well, front, 0.3145f, 0.35f, 0.336f);

            p.ClipToBody();
        }

        private static Color32 Shade(Color32 color, float k)
        {
            return PlaceholderArt.Shade(color, k);
        }
    }
}
