using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Upzinho TSI: o Volkswagen up! de 4 portas de 2017, feito no Brasil. A forma foi traçada numa vista
    /// de lado sem perspectiva: um cubinho de cantos redondos com as rodas nas pontas, a tampa traseira
    /// de vidro preto inclinada com o lábio no teto, teto reto e alto, para-brisa deitado e o capô curto
    /// caindo até o bico. Detalhes: lanterna estreita na quina, limpador traseiro, tampa do tanque
    /// redonda, quebra-vento fixo na porta traseira, coluna do meio preta, retrovisor da cor do carro com
    /// a seta, maçanetas da cor do carro, emenda do capô, farol puxado para trás, a tela preta com o
    /// farol de neblina cromado na frente, o refletor atrás e as rodas de seis pares de raios com a
    /// tampa grande da VW, da vista de lado. Medidas: 2,42 m de entre-eixos e 1,50 m de altura da ficha;
    /// o comprimento ficou o do traçado, 3,55 m (a ficha diz 3,61 m).
    /// </summary>
    internal static class UpzinhoTsiArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 BlackLight = new Color32(54, 54, 60, 255);
        private static readonly Color32 LampRed = new Color32(176, 20, 26, 255);
        private static readonly Color32 LampDarkRed = new Color32(120, 12, 18, 255);
        private static readonly Color32 LampClear = new Color32(214, 220, 226, 255);
        private static readonly Color32 LampAmber = new Color32(234, 128, 34, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "upzinho_tsi",
                inspiration = "Volkswagen up! TSI 1.0 2017 (4 portas)",
                widthM = 1.65f,
                heightM = 1.50f,
                wheelbaseM = 2.421f,
                rearOverhangM = 0.558f,
                frontOverhangM = 0.565f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.UpSixTwin
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,558
            float front = p.FrontAxleX; // 2,979
            float length = front + 0.565f;
            float px = p.Pixel;

            // Lataria: cubinho de cantos redondos, tampa traseira inclinada, teto reto e alto, para-brisa
            // deitado e o capô curto caindo até o bico.
            p.Poly(c.Base,
                0.27f, 0.247f, 0.08f, 0.268f, 0.05f, 0.323f, 0.023f, 0.364f, 0.023f, 0.444f, 0.037f, 0.485f,
                0.027f, 0.566f, 0.027f, 0.646f, 0.033f, 0.687f, 0.064f, 0.727f, 0.104f, 0.768f, 0.11f, 0.848f,
                0.117f, 0.889f, 0.12f, 0.929f, 0.13f, 0.97f, 0.137f, 1.01f, 0.15f, 1.05f, 0.15f, 1.091f,
                0.184f, 1.131f, 0.204f, 1.172f, 0.224f, 1.212f, 0.251f, 1.252f, 0.278f, 1.293f, 0.308f, 1.333f,
                0.338f, 1.374f, 0.36f, 1.414f, 0.42f, 1.435f, 0.48f, 1.445f, 0.54f, 1.452f, 0.6f, 1.462f,
                0.72f, 1.473f, 0.84f, 1.483f, 0.96f, 1.49f, 1.08f, 1.493f, 1.26f, 1.5f, 1.38f, 1.5f,
                1.5f, 1.496f, 1.62f, 1.493f, 1.74f, 1.483f, 1.86f, 1.473f, 1.92f, 1.462f, 1.98f, 1.452f,
                2.04f, 1.439f, 2.1f, 1.422f, 2.16f, 1.395f, 2.22f, 1.368f, 2.28f, 1.337f, 2.34f, 1.304f,
                2.4f, 1.274f, 2.46f, 1.236f, 2.52f, 1.202f, 2.58f, 1.166f, 2.64f, 1.131f, 2.7f, 1.094f,
                2.76f, 1.053f, 2.82f, 1.035f, 2.88f, 1.023f, 2.94f, 1.01f, 3f, 0.996f, 3.06f, 0.976f,
                3.12f, 0.959f, 3.18f, 0.939f, 3.24f, 0.915f, 3.3f, 0.888f, 3.36f, 0.851f, 3.42f, 0.797f,
                3.448f, 0.768f, 3.468f, 0.727f, 3.481f, 0.687f, 3.508f, 0.646f, 3.521f, 0.606f, 3.541f, 0.525f,
                3.538f, 0.444f, 3.521f, 0.364f, 3.545f, 0.283f, 3.504f, 0.242f, 3.421f, 0.202f, 3.2f, 0.207f,
                1f, 0.202f, 0.9f, 0.212f);
            p.SealBody();

            // Luz: faixa clara logo abaixo dos vidros e a parte de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.889f, length, 1f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.455f);
            p.TopLight(c.Lighter, 0.869f);

            // Tampa traseira de vidro preto, vista de lado como uma faixa na quina, e o limpador.
            p.Poly(Glass, 0.317f, 1.374f, 0.25f, 1.283f, 0.2f, 1.161f, 0.17f, 1.091f, 0.2f, 1.091f,
                0.24f, 1.192f, 0.29f, 1.283f, 0.35f, 1.364f);
            p.Poly(Black, 0.125f, 1.06f, 0.13f, 1.101f, 0.17f, 1.101f, 0.167f, 1.06f);

            // Moldura preta: vidro da porta de trás com o quebra-vento fixo, coluna do meio e o vidro da
            // porta da frente até o canto do retrovisor.
            p.Poly(Black, 0.6f, 1.01f, 0.61f, 1.313f, 0.65f, 1.374f, 0.72f, 1.404f, 1.5f, 1.414f, 2f, 1.381f,
                2.367f, 1.212f, 2.7f, 0.993f, 2.65f, 0.934f, 1.55f, 0.985f, 1.4f, 1.01f);
            p.Poly(Glass, 0.625f, 1.03f, 0.63f, 1.303f, 0.66f, 1.358f, 0.72f, 1.379f, 0.815f, 1.379f,
                0.815f, 1.03f);
            p.Poly(Glass, 0.85f, 1.03f, 0.85f, 1.379f, 1.39f, 1.384f, 1.39f, 1.025f);
            p.Poly(Glass, 1.575f, 1f, 1.567f, 1.338f, 2f, 1.296f, 2.267f, 1.195f, 2.367f, 1.111f,
                2.36f, 0.97f);
            p.Poly(GlassMid, 0.85f, 1.293f, 0.85f, 1.379f, 1.39f, 1.384f, 1.39f, 1.293f);
            p.Poly(GlassMid, 1.57f, 1.293f, 1.567f, 1.338f, 2f, 1.296f, 2.01f, 1.293f);
            p.Poly(GlassLight, 1.05f, 1.03f, 1.15f, 1.379f, 1.2f, 1.379f, 1.1f, 1.03f);
            p.Poly(GlassLight, 1.88f, 0.99f, 1.98f, 1.283f, 2.03f, 1.273f, 1.94f, 0.987f);
            p.Poly(GlassMid, 1.98f, 1.452f, 2.1f, 1.422f, 2.22f, 1.368f, 2.34f, 1.304f, 2.46f, 1.236f,
                2.58f, 1.166f, 2.7f, 1.094f, 2.78f, 1.05f, 2.72f, 1.045f, 2.5f, 1.182f, 2.2f, 1.353f,
                2f, 1.434f); // para-brisa

            // Grade preta no pé do para-brisa com a palheta, e a emenda do capô.
            p.Poly(Black, 2.767f, 1.03f, 2.8f, 1.052f, 2.9f, 1.022f, 2.88f, 1.01f, 2.78f, 1.02f);
            p.Line(c.Darker, 2.85f, 1.01f, 2.9f, 0.968f);
            p.Line(c.Darker, 2.9f, 0.968f, 3.15f, 0.909f);

            // Retrovisor da cor do carro com a seta embaixo.
            p.Poly(Black, 2.36f, 0.959f, 2.45f, 1f, 2.45f, 0.959f);
            p.Poly(c.Base, 2.283f, 1.005f, 2.285f, 1.081f, 2.31f, 1.103f, 2.43f, 1.103f, 2.483f, 1.06f,
                2.48f, 0.993f, 2.3f, 0.993f);
            p.Rect(c.Dark, 2.283f, 1.005f, 2.3f, 1.081f);
            p.Rect(c.Lighter, 2.31f, 1.103f - px, 2.43f, 1.103f);
            p.Rect(LampClear, 2.3f, 0.995f, 2.42f, 1.01f);
            p.Rect(LampAmber, 2.4f, 0.995f, 2.42f, 1.01f);

            // Recortes das portas: a de trás contornando a caixa de roda, a emenda do meio e a da frente.
            p.Line(c.Darker, 0.6f, 1.381f, 0.592f, 1.212f);
            p.Line(c.Darker, 0.592f, 1.212f, 0.6f, 0.993f);
            p.Line(c.Darker, 0.6f, 0.993f, 0.633f, 0.876f);
            p.Line(c.Darker, 0.633f, 0.876f, 0.717f, 0.74f);
            p.Line(c.Darker, 0.717f, 0.74f, 0.833f, 0.589f);
            p.Line(c.Darker, 0.833f, 0.589f, 0.933f, 0.455f);
            p.Line(c.Darker, 0.933f, 0.455f, 1f, 0.336f);
            p.Line(c.Darker, 1f, 0.336f, 1.05f, 0.311f);
            p.Rect(c.Darker, 1.05f, 0.303f, 2.53f, 0.303f + px);
            p.Line(c.Darker, 1.492f, 1.01f, 1.517f, 0.791f);
            p.Line(c.Darker, 1.517f, 0.791f, 1.517f, 0.303f);
            p.Line(c.Darker, 2.517f, 1.094f, 2.558f, 0.841f);
            p.Line(c.Darker, 2.558f, 0.841f, 2.567f, 0.538f);
            p.Line(c.Darker, 2.567f, 0.538f, 2.533f, 0.295f);
            p.Rect(c.Dark, 1.05f, 0.242f, 2.65f, 0.242f + px);

            // Maçanetas da cor do carro com o rebaixo.
            p.Ellipse(c.Darker, 0.8f, 0.879f, 0.07f, 0.03f);
            p.Rect(c.Dark, 0.7f, 0.874f, 0.892f, 0.909f);
            p.Rect(c.Lighter, 0.7f, 0.909f - px, 0.892f, 0.909f);
            p.Ellipse(c.Darker, 1.65f, 0.843f, 0.07f, 0.03f);
            p.Rect(c.Dark, 1.55f, 0.838f, 1.742f, 0.876f);
            p.Rect(c.Lighter, 1.55f, 0.876f - px, 1.742f, 0.876f);

            // Tampa do tanque redonda no para-lama traseiro.
            p.Ellipse(c.Darker, 0.463f, 0.867f, 0.08f, 0.08f);
            p.Ellipse(c.Base, 0.463f, 0.867f, 0.08f - px, 0.08f - px);
            p.Rect(c.Dark, 0.39f, 0.858f, 0.41f, 0.879f);

            // Emenda do para-choque traseiro saindo da lanterna e a do para-lama dianteiro.
            p.Line(c.Darker, 0.183f, 0.791f, 0.35f, 0.623f);
            p.Line(c.Darker, 3.267f, 0.724f, 3.2f, 0.631f);

            // Refletor atrás; na frente, a tela preta com o farol de neblina na moldura cromada.
            p.Rect(LampDarkRed, 0.042f, 0.437f, 0.125f, 0.488f);
            p.Rect(Black, 3.408f, 0.32f, length, 0.589f);
            p.Rect(Chrome, 3.425f, 0.421f, length, 0.547f);
            p.Ellipse(LampClear, 3.475f, 0.485f, 0.03f, 0.04f);

            // Caixas de roda justas no pneu.
            p.Ellipse(Well, rear + 0.02f, 0.3015f, 0.35f, 0.363f);
            p.Ellipse(Well, front + 0.02f, 0.3015f, 0.32f, 0.363f);

            // Lanterna estreita na quina.
            p.Poly(LampRed, 0.14f, 1.081f, 0.2f, 1.091f, 0.19f, 0.959f, 0.16f, 0.808f, 0.12f, 0.742f,
                0.1f, 0.758f, 0.105f, 0.959f);
            p.Line(Black, 0.2f, 1.091f, 0.19f, 0.959f);
            p.Line(Black, 0.19f, 0.959f, 0.16f, 0.808f);
            p.Line(Black, 0.16f, 0.808f, 0.12f, 0.742f);

            // Farol puxado para trás com a moldura escura em cima.
            p.Poly(LampClear, 3.158f, 0.858f, 3.333f, 0.841f, 3.45f, 0.758f, 3.458f, 0.682f, 3.317f, 0.699f,
                3.167f, 0.808f);
            p.Ellipse(GlassMid, 3.36f, 0.747f, 0.04f, 0.03f);
            p.Line(Black, 3.158f, 0.858f, 3.333f, 0.841f);
            p.Line(Black, 3.333f, 0.841f, 3.45f, 0.758f);

            p.ClipToBody();

            // Lábio no fim do teto.
            p.Poly(c.Base, 0.317f, 1.414f, 0.433f, 1.434f, 0.43f, 1.404f, 0.36f, 1.364f);
            p.Line(c.Lighter, 0.317f, 1.414f, 0.433f, 1.434f);
        }
    }
}
