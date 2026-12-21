using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Miurão Saga: o Miura Saga de 1986, o cupê 2+2 de fibra feito em Porto Alegre com a mecânica do
    /// Santana. A forma foi traçada numa vista de lado sem perspectiva: o porta-malas curto e reto, o vidro
    /// traseiro deitado na coluna comprida, o teto reto, o para-brisa bem inclinado e o capô comprido em
    /// cunha até a frente baixa com os faróis escamoteáveis fechados. Detalhes: os para-choques na cor da
    /// carroceria com as faixas pretas, o friso preto da lateral, o vidro lateral traseiro pontudo e o da
    /// porta com a moldura preta, a porta comprida com o recorte arredondado, a maçaneta, o retrovisor na
    /// cor da carroceria, a lanterna vermelha, a seta da frente, o escapamento e as rodas de vinte raios.
    /// Medidas: 2,58 m de entre-eixos e 1,28 m de altura; o comprimento ficou o do traçado, 4,39 m.
    /// </summary>
    internal static class MiuraoSagaArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Pipe = new Color32(150, 152, 158, 255);
        private static readonly Color32 Well = new Color32(14, 14, 18, 255);
        private static readonly Color32 Frame = new Color32(22, 22, 26, 255);
        private static readonly Color32 Rubber = new Color32(36, 36, 42, 255);
        private static readonly Color32 LampRed = new Color32(150, 26, 28, 255);
        private static readonly Color32 LampAmber = new Color32(176, 96, 40, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "miurao_saga",
                inspiration = "Miura Saga 1.8 1986 (cupê 2+2 de fibra)",
                widthM = 1.70f,
                heightM = 1.28f,
                wheelbaseM = 2.58f,
                rearOverhangM = 0.869f,
                frontOverhangM = 0.942f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.SagaTwentySpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,869
            float front = p.FrontAxleX; // 3,449
            float length = front + 0.942f;
            float px = p.Pixel;

            // Lataria: porta-malas curto, coluna comprida, teto reto, para-brisa inclinado e o capô em
            // cunha; os para-choques e o escapamento entram no contorno.
            p.Poly(c.Base, 0.152f, 0.856f, 0.126f, 0.806f, 0.1f, 0.756f, 0.081f, 0.706f, 0.074f, 0.656f,
                0.07f, 0.606f, 0.06f, 0.586f, 0.02f, 0.561f, 0f, 0.536f, 0f, 0.476f, 0.02f, 0.456f, 0.04f, 0.426f, 0.06f, 0.406f, 0.105f, 0.386f,
                0.105f, 0.326f, 0.3f, 0.326f, 0.4f, 0.306f, 0.55f, 0.276f, 0.62f, 0.221f, 3f, 0.221f, 3.82f, 0.256f, 3.91f, 0.256f, 4.26f, 0.306f,
                4.28f, 0.356f, 4.34f, 0.406f, 4.391f, 0.456f, 4.391f, 0.506f, 4.34f, 0.556f, 4.317f, 0.606f, 4.273f, 0.656f, 4.25f, 0.666f, 4.2f, 0.692f,
                4.15f, 0.714f, 4.1f, 0.733f, 4.05f, 0.751f, 4f, 0.77f, 3.95f, 0.785f, 3.9f, 0.8f, 3.85f, 0.814f, 3.8f, 0.825f, 3.75f, 0.837f,
                3.7f, 0.848f, 3.65f, 0.855f, 3.6f, 0.866f, 3.55f, 0.874f, 3.5f, 0.881f, 3.45f, 0.885f, 3.4f, 0.892f, 3.35f, 0.896f, 3.3f, 0.903f,
                3.25f, 0.907f, 3.2f, 0.911f, 3.15f, 0.914f, 3.1f, 0.918f, 3.05f, 0.922f, 3f, 0.922f, 2.95f, 0.933f, 2.9f, 0.933f, 2.85f, 0.941f,
                2.78f, 0.964f, 2.7f, 0.996f, 2.65f, 1.025f, 2.6f, 1.051f, 2.55f, 1.081f, 2.5f, 1.107f, 2.45f, 1.133f, 2.4f, 1.158f, 2.35f, 1.188f,
                2.3f, 1.21f, 2.25f, 1.244f, 2.2f, 1.255f, 2.15f, 1.262f, 2.1f, 1.266f, 2.05f, 1.273f, 2f, 1.277f, 1.95f, 1.281f, 1.75f, 1.284f,
                1.65f, 1.281f, 1.55f, 1.277f, 1.5f, 1.273f, 1.45f, 1.269f, 1.4f, 1.266f, 1.35f, 1.262f, 1.3f, 1.255f, 1.25f, 1.247f, 1.2f, 1.207f,
                1.15f, 1.184f, 1.1f, 1.162f, 1.05f, 1.14f, 1f, 1.118f, 0.95f, 1.092f, 0.9f, 1.066f, 0.85f, 1.044f, 0.8f, 1.018f, 0.75f, 0.996f,
                0.7f, 0.97f, 0.65f, 0.955f, 0.6f, 0.933f, 0.55f, 0.929f, 0.5f, 0.925f, 0.45f, 0.925f, 0.4f, 0.929f, 0.35f, 0.929f, 0.3f, 0.922f,
                0.25f, 0.914f, 0.2f, 0.903f, 0.172f, 0.889f);
            p.SealBody();

            // Luz: acima da cintura mais claro e a parte de cima brilhando.
            p.Rect(c.Light, 0f, 0.756f, length, 1.406f);
            p.TopLight(c.Lighter, 0.906f);
            p.Line(c.Dark, 0.07f, 0.593f, 0.52f, 0.593f);

            // Vidro traseiro deitado na coluna.
            p.Poly(GlassMid, 0.6f, 0.929f, 0.65f, 0.951f, 0.7f, 0.966f, 0.75f, 0.992f, 0.8f, 1.014f, 0.85f, 1.04f, 0.9f, 1.062f, 0.95f, 1.088f, 1f, 1.114f,
                1.05f, 1.136f, 1.1f, 1.158f, 1.15f, 1.18f, 1.2f, 1.203f, 1.25f, 1.243f, 1.25f, 1.237f, 0.95f, 1.092f, 0.62f, 0.932f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Light, rear, 0.3075f, 0.362f, 0.405f);
            p.Ellipse(c.Light, front, 0.3075f, 0.362f, 0.405f);

            // Faixas pretas dos para-choques e o friso preto da lateral.
            p.Rect(Rubber, 0.06f, 0.543f, 0.5f, 0.568f);
            p.Rect(Rubber, 0f, 0.468f, 0.48f, 0.518f);
            p.Rect(Rubber, 1.21f, 0.511f, 3.08f, 0.544f);
            p.Rect(Rubber, 3.825f, 0.526f, 4.33f, 0.551f);
            p.Rect(Rubber, 3.85f, 0.451f, 4.39f, 0.501f);

            // Lanterna vermelha na traseira.
            p.Rect(Frame, 0.068f, 0.604f, 0.15f, 0.738f);
            p.Rect(LampRed, 0.072f, 0.609f, 0.147f, 0.734f);
            p.Rect(Shade(LampRed, 1.3f), 0.072f, 0.696f, 0.147f, 0.734f);

            // Seta na frente.
            p.Rect(Frame, 4.152f, 0.559f, 4.338f, 0.603f);
            p.Rect(LampAmber, 4.158f, 0.564f, 4.333f, 0.598f);

            // Vidros com a moldura preta: o lateral traseiro pontudo, a coluna e o da porta.
            p.Poly(Frame, 0.845f, 0.901f, 2.58f, 0.876f, 2.22f, 1.228f, 1.26f, 1.228f);
            p.Poly(Glass, 0.9f, 0.911f, 1.515f, 0.911f, 1.515f, 1.201f, 1.26f, 1.201f);
            p.Poly(GlassLight, 1f, 0.916f, 1.51f, 0.916f, 1.51f, 1.196f, 1.27f, 1.196f, 1.1f, 1.066f);
            p.Rect(c.Light, 1.533f, 0.886f, 1.6f, 1.228f);
            p.Poly(Glass, 1.6f, 0.884f, 2.4f, 0.884f, 2.183f, 1.184f, 1.6f, 1.184f);
            p.Poly(GlassLight, 1.61f, 0.894f, 2.38f, 0.894f, 2.17f, 1.174f, 1.61f, 1.174f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassMid, 2.24f, 1.244f, 2.78f, 0.964f, 2.7f, 0.951f, 2.22f, 1.216f);
            p.Line(Frame, 2.76f, 0.956f, 2.86f, 0.981f);

            // Retrovisor na cor da carroceria.
            p.Poly(c.Darker, 2.383f, 0.876f, 2.4f, 1.001f, 2.56f, 1.001f, 2.6f, 0.956f, 2.6f, 0.859f, 2.45f, 0.859f);
            p.Poly(c.Base, 2.392f, 0.883f, 2.407f, 0.992f, 2.555f, 0.992f, 2.592f, 0.953f, 2.592f, 0.866f, 2.452f, 0.866f);
            p.Rect(c.Light, 2.41f, 0.961f, 2.55f, 0.984f);

            // Recorte arredondado da porta e a maçaneta.
            p.Line(c.Darker, 1.56f, 0.886f, 1.565f, 0.706f);
            p.Line(c.Darker, 1.565f, 0.706f, 1.58f, 0.456f);
            p.Line(c.Darker, 1.58f, 0.456f, 1.61f, 0.376f);
            p.Line(c.Darker, 1.61f, 0.376f, 1.66f, 0.326f);
            p.Line(c.Darker, 1.66f, 0.326f, 1.72f, 0.309f);
            p.Line(c.Darker, 1.72f, 0.309f, 2.75f, 0.309f);
            p.Line(c.Darker, 2.75f, 0.309f, 2.81f, 0.326f);
            p.Line(c.Darker, 2.81f, 0.326f, 2.835f, 0.386f);
            p.Line(c.Darker, 2.835f, 0.386f, 2.837f, 0.706f);
            p.Line(c.Darker, 2.837f, 0.706f, 2.82f, 0.786f);
            p.Line(c.Darker, 2.82f, 0.786f, 2.78f, 0.836f);
            p.Line(c.Darker, 2.78f, 0.836f, 2.7f, 0.868f);
            p.Rect(c.Darker, 1.59f, 0.734f, 1.77f, 0.793f);
            p.Rect(c.Lighter, 1.6f, 0.771f, 1.76f, 0.786f);

            // Escapamento saindo embaixo da traseira.
            p.Rect(Pipe, 0.105f, 0.326f, 0.3f, 0.384f);
            p.Rect(Shade(Pipe, 1.2f), 0.105f, 0.366f, 0.3f, 0.378f);
            p.Rect(Frame, 0.105f, 0.331f, 0.112f, 0.378f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.3075f, 0.35f, 0.394f);
            p.Ellipse(Well, front, 0.3075f, 0.35f, 0.394f);

            p.ClipToBody();
        }

        private static Color32 Shade(Color32 color, float k)
        {
            return PlaceholderArt.Shade(color, k);
        }
    }
}
