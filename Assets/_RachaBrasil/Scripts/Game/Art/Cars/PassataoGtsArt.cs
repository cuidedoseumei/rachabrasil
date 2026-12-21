using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Passatão GTS Pointer: o Volkswagen Passat GTS Pointer de 1984, o fastback de 3 portas feito no
    /// Brasil com o AP 1.8. A forma foi traçada numa vista de lado sem perspectiva: a traseira curta com
    /// o aerofólio na ponta da tampa, a coluna traseira comprida e deitada com o vidro da tampa, o teto
    /// reto, o para-brisa inclinado e o capô comprido até a frente baixa. Detalhes: os para-choques
    /// pretos envolventes, a saia preta entre as rodas, o vidro lateral traseiro pontudo e o da porta com
    /// a moldura preta, o quebra-vento, o retrovisor preto, a maçaneta preta com a fechadura, a tampa do
    /// tanque, o friso de baixo, as caixas de roda com a borda, a lanterna âmbar e vermelha, a seta âmbar
    /// da frente, o escapamento e as rodas de liga de dez raios.
    /// Medidas: 2,47 m de entre-eixos e 1,37 m de altura; o comprimento ficou o do traçado, 4,07 m.
    /// </summary>
    internal static class PassataoGtsArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 ChromeDark = new Color32(104, 108, 116, 255);
        private static readonly Color32 Pipe = new Color32(132, 134, 140, 255);
        private static readonly Color32 Well = new Color32(14, 14, 18, 255);
        private static readonly Color32 Frame = new Color32(22, 22, 26, 255);
        private static readonly Color32 Rubber = new Color32(38, 38, 44, 255);
        private static readonly Color32 RubberLight = new Color32(64, 64, 72, 255);
        private static readonly Color32 LampRed = new Color32(156, 26, 30, 255);
        private static readonly Color32 LampAmber = new Color32(222, 128, 36, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "passatao_gts",
                inspiration = "Volkswagen Passat GTS Pointer 1.8 1984 (3 portas)",
                widthM = 1.60f,
                heightM = 1.37f,
                wheelbaseM = 2.47f,
                rearOverhangM = 0.863f,
                frontOverhangM = 0.732f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.PointerTenSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,863
            float front = p.FrontAxleX; // 3,333
            float length = front + 0.732f;
            float px = p.Pixel;

            // Lataria: traseira curta com o aerofólio, coluna comprida e deitada, teto reto, para-brisa
            // inclinado e o capô comprido; os para-choques e o escapamento entram no contorno.
            p.Poly(c.Base, 0.09f, 0.907f, 0.075f, 0.873f, 0.06f, 0.814f, 0.05f, 0.744f, 0.055f, 0.646f,
                0.07f, 0.596f, 0.09f, 0.569f, 0.01f, 0.569f, 0f, 0.557f, 0f, 0.468f, 0.02f, 0.438f, 0.06f, 0.418f, 0.09f, 0.418f, 0.09f, 0.379f,
                0.11f, 0.354f, 0.11f, 0.31f, 0.6f, 0.31f, 0.75f, 0.234f, 3f, 0.234f, 3.4f, 0.27f, 3.94f, 0.27f, 3.96f, 0.3f, 4f, 0.349f,
                4f, 0.418f, 4.07f, 0.428f, 4.07f, 0.537f, 4.06f, 0.55f, 4.012f, 0.55f, 4.012f, 0.744f, 3.99f, 0.774f, 3.95f, 0.803f, 3.9f, 0.82f,
                3.85f, 0.833f, 3.8f, 0.847f, 3.75f, 0.857f, 3.7f, 0.864f, 3.65f, 0.874f, 3.6f, 0.881f, 3.55f, 0.888f, 3.5f, 0.895f, 3.45f, 0.898f,
                3.4f, 0.905f, 3.35f, 0.908f, 3.3f, 0.911f, 3.25f, 0.918f, 3.2f, 0.922f, 3.15f, 0.925f, 3.1f, 0.929f, 3.05f, 0.929f, 3f, 0.932f,
                2.95f, 0.936f, 2.9f, 0.938f, 2.75f, 1.045f, 2.7f, 1.079f, 2.65f, 1.121f, 2.6f, 1.154f, 2.55f, 1.192f, 2.5f, 1.23f, 2.45f, 1.264f,
                2.4f, 1.306f, 2.35f, 1.329f, 2.3f, 1.339f, 2.25f, 1.346f, 2.2f, 1.353f, 2.15f, 1.356f, 2.1f, 1.36f, 2f, 1.363f, 1.9f, 1.367f,
                1.8f, 1.367f, 1.7f, 1.37f, 1.6f, 1.37f, 1.5f, 1.367f, 1.4f, 1.363f, 1.3f, 1.36f, 1.25f, 1.356f, 1.2f, 1.353f, 1.15f, 1.346f,
                1.1f, 1.336f, 1.05f, 1.318f, 1f, 1.295f, 0.95f, 1.271f, 0.9f, 1.254f, 0.85f, 1.23f, 0.8f, 1.213f, 0.75f, 1.192f, 0.7f, 1.171f,
                0.65f, 1.152f, 0.6f, 1.131f, 0.55f, 1.11f, 0.5f, 1.086f, 0.45f, 1.066f, 0.4f, 1.045f, 0.35f, 1.021f, 0.3f, 1f, 0.26f, 0.989f,
                0.25f, 0.987f, 0.063f, 0.977f, 0.065f, 0.942f);
            p.SealBody();

            // Luz: acima da cintura mais claro e a parte de cima brilhando.
            p.Rect(c.Light, 0f, 0.732f, length, 1.387f);
            p.TopLight(c.Lighter, 0.942f);
            p.Line(c.Lighter, 1.22f, 0.46f, 2.98f, 0.46f);
            p.Line(c.Dark, 1.22f, 0.46f - px, 2.98f, 0.46f - px);

            // Aerofólio preto na ponta da tampa.
            p.Poly(Rubber, 0.063f, 0.977f, 0.25f, 0.987f, 0.26f, 0.982f, 0.13f, 0.922f, 0.09f, 0.907f,
                0.065f, 0.942f);
            p.Line(RubberLight, 0.07f, 0.977f, 0.25f, 0.985f);

            // Vidro da tampa traseira, a faixa ao longo da coluna deitada.
            p.Poly(GlassMid, 0.2f, 0.927f, 0.26f, 0.984f, 0.3f, 0.994f, 0.35f, 1.015f, 0.4f, 1.039f, 0.45f, 1.06f, 0.5f, 1.08f, 0.55f, 1.104f, 0.6f, 1.125f,
                0.65f, 1.146f, 0.7f, 1.165f, 0.75f, 1.186f, 0.8f, 1.207f, 0.85f, 1.224f, 0.9f, 1.248f, 0.95f, 1.265f, 1f, 1.289f, 1.05f, 1.313f,
                1.1f, 1.33f, 1.1f, 1.305f);
            p.Line(Frame, 0.13f, 0.898f, 1.1f, 1.305f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Lighter, rear, 0.289f, 0.375f, 0.393f);
            p.Ellipse(c.Lighter, front, 0.289f, 0.375f, 0.393f);
            p.Ellipse(c.Base, rear, 0.289f, 0.36f, 0.37f);
            p.Ellipse(c.Base, front, 0.289f, 0.36f, 0.37f);

            // Saia preta entre as rodas.
            p.Rect(Rubber, 1.18f, 0.234f, 3f, 0.339f);
            p.Line(RubberLight, 1.18f, 0.337f, 3f, 0.337f);

            // Lanterna âmbar e vermelha na traseira.
            p.Rect(Frame, 0.05f, 0.594f, 0.15f, 0.737f);
            p.Rect(LampAmber, 0.055f, 0.665f, 0.145f, 0.732f);
            p.Rect(LampRed, 0.055f, 0.599f, 0.145f, 0.662f);

            // Tampa do tanque.
            p.Rect(c.Darker, 0.43f, 0.599f, 0.577f, 0.744f);
            p.Rect(c.Base, 0.43f + px, 0.599f + px, 0.577f - px, 0.744f - px);

            // Vidros com a moldura preta: o lateral traseiro pontudo, a coluna, o da porta e o quebra-vento.
            p.Poly(Frame, 0.745f, 1.036f, 0.835f, 0.907f, 2.69f, 0.907f, 2.317f, 1.305f, 1.13f, 1.305f);
            p.Poly(Glass, 0.78f, 1.026f, 0.855f, 0.927f, 1.69f, 0.927f, 1.69f, 1.283f, 1.15f, 1.283f);
            p.Poly(GlassLight, 0.96f, 0.927f, 1.69f, 0.927f, 1.69f, 1.283f, 1.15f, 1.283f, 0.96f, 1.15f);
            p.Rect(c.Light, 1.7f, 0.907f, 1.73f, 1.305f);
            p.Poly(Glass, 1.785f, 0.927f, 2.3f, 0.927f, 2.3f, 1.278f, 1.785f, 1.278f);
            p.Poly(GlassLight, 1.8f, 0.937f, 2.29f, 0.937f, 2.29f, 1.268f, 1.8f, 1.268f);
            p.Poly(Glass, 2.335f, 0.927f, 2.65f, 0.927f, 2.335f, 1.253f);
            p.Poly(GlassMid, 2.345f, 0.937f, 2.62f, 0.937f, 2.345f, 1.224f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassLight, 2.36f, 1.322f, 2.9f, 0.944f, 2.86f, 0.944f, 2.33f, 1.308f);
            p.Line(Frame, 2.82f, 0.942f, 2.9f, 1.001f);

            // Retrovisor preto.
            p.Rect(Frame, 2.62f, 0.863f, 2.66f, 0.922f);
            p.Rect(Frame, 2.58f, 0.912f, 2.683f, 1.019f);
            p.Rect(RubberLight, 2.59f, 0.996f, 2.675f, 1.011f);

            // Recorte da porta e a maçaneta preta com a fechadura.
            p.Line(c.Darker, 1.735f, 0.907f, 1.7f, 0.853f);
            p.Line(c.Darker, 1.7f, 0.853f, 1.687f, 0.747f);
            p.Line(c.Darker, 1.687f, 0.747f, 1.7f, 0.485f);
            p.Line(c.Darker, 1.7f, 0.485f, 1.75f, 0.344f);
            p.Line(c.Darker, 2.758f, 0.907f, 2.8f, 0.853f);
            p.Line(c.Darker, 2.8f, 0.853f, 2.842f, 0.747f);
            p.Line(c.Darker, 2.842f, 0.747f, 2.833f, 0.344f);
            p.Rect(Frame, 1.745f, 0.809f, 1.95f, 0.838f);
            p.Rect(RubberLight, 1.8f, 0.831f, 1.94f, 0.836f);
            p.Ellipse(ChromeDark, 1.765f, 0.824f, 0.012f, 0.012f);

            // Seta âmbar na ponta da frente.
            p.Rect(Frame, 3.9f, 0.583f, 4.012f, 0.747f);
            p.Rect(LampAmber, 3.917f, 0.599f, 4f, 0.723f);

            // Para-choques pretos envolventes e a saia de baixo da traseira.
            p.Poly(Rubber, 0f, 0.557f, 0.01f, 0.569f, 0.6f, 0.569f, 0.6f, 0.418f, 0.3f, 0.413f,
                0.06f, 0.418f, 0.02f, 0.438f, 0f, 0.468f);
            p.Rect(RubberLight, 0.02f, 0.552f, 0.58f, 0.562f);
            p.Poly(Shade(Rubber, 0.8f), 0.09f, 0.418f, 0.6f, 0.418f, 0.6f, 0.31f, 0.4f, 0.31f, 0.2f, 0.359f,
                0.09f, 0.379f);
            p.Poly(Rubber, 3.583f, 0.55f, 4.06f, 0.55f, 4.07f, 0.537f, 4.07f, 0.428f, 4f, 0.418f, 4f, 0.349f,
                3.96f, 0.3f, 3.94f, 0.27f, 3.64f, 0.27f, 3.62f, 0.3f);
            p.Rect(RubberLight, 3.6f, 0.533f, 4.06f, 0.543f);

            // Escapamento saindo embaixo da traseira.
            p.Rect(Pipe, 0.11f, 0.312f, 0.3f, 0.352f);
            p.Rect(Shade(Pipe, 1.25f), 0.11f, 0.339f, 0.3f, 0.349f);
            p.Rect(Frame, 0.11f, 0.316f, 0.117f, 0.348f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.289f, 0.35f, 0.35f);
            p.Ellipse(Well, front, 0.289f, 0.35f, 0.35f);

            p.ClipToBody();
        }

        private static Color32 Shade(Color32 color, float k)
        {
            return PlaceholderArt.Shade(color, k);
        }
    }
}
