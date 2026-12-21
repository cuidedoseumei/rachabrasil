using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Porschão Nove-Onze Turbo: o Porsche 911 Turbo cupê de 2023 (992), vendido no Brasil. A forma foi
    /// traçada numa vista de lado sem perspectiva: traseira caindo em curva desde o teto até o motor, com
    /// o aerofólio levantado, teto baixo, para-brisa deitado e o capô curto descendo até o farol em pé.
    /// Detalhes: a faixa de luz traseira, o refletor e a saída de ar preta no para-choque, as ponteiras, o
    /// difusor preto, a entrada de ar do Turbo na frente da roda traseira, o vidro lateral em gota com a
    /// divisão, a porta sem moldura com a maçaneta embutida, o retrovisor de pé preto, o farol oval, a
    /// entrada de ar com as aletas no para-choque da frente, a soleira preta e as rodas de cinco pares de
    /// raios abertos em V, da vista de lado. Medidas: 2,45 m de entre-eixos e 1,30 m de altura; o
    /// comprimento ficou o do traçado, 4,30 m.
    /// </summary>
    internal static class PorschaoNoveOnzeTurboArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 BlackLight = new Color32(70, 72, 80, 255);
        private static readonly Color32 Tip = new Color32(120, 124, 132, 255);
        private static readonly Color32 LampRed = new Color32(196, 30, 36, 255);
        private static readonly Color32 LampDark = new Color32(52, 30, 34, 255);
        private static readonly Color32 LampLed = new Color32(230, 238, 246, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "porschao_nove_onze_turbo",
                inspiration = "Porsche 911 Turbo 2023 (992, cupê)",
                widthM = 1.90f,
                heightM = 1.31f,
                wheelbaseM = 2.45f,
                rearOverhangM = 0.951f,
                frontOverhangM = 0.896f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Turbo992Split
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,951
            float front = p.FrontAxleX; // 3,401
            float length = front + 0.896f;
            float px = p.Pixel;

            // Lataria: traseira caindo em curva do teto até o motor, teto baixo, para-brisa deitado e o
            // capô curto descendo até o farol.
            p.Poly(c.Base,
                0.008f, 0.322f, 0.011f, 0.366f, 0.017f, 0.39f, 0.042f, 0.44f, 0.033f, 0.508f,
                0.033f, 0.627f, 0.05f, 0.695f, 0.1f, 0.745f, 0.133f, 0.814f, 0.2f, 0.844f, 0.3f, 0.875f,
                0.4f, 0.905f, 0.48f, 0.951f, 0.54f, 0.982f, 0.6f, 1.005f, 0.66f, 1.024f, 0.72f, 1.048f,
                0.78f, 1.067f, 0.84f, 1.086f, 0.9f, 1.109f, 0.96f, 1.124f, 1.02f, 1.143f, 1.08f, 1.162f,
                1.14f, 1.178f, 1.2f, 1.193f, 1.26f, 1.208f, 1.32f, 1.223f, 1.38f, 1.239f, 1.44f, 1.251f,
                1.5f, 1.262f, 1.56f, 1.27f, 1.62f, 1.277f, 1.68f, 1.285f, 1.74f, 1.293f, 1.8f, 1.297f,
                1.86f, 1.301f, 2.04f, 1.301f, 2.1f, 1.297f, 2.16f, 1.289f, 2.22f, 1.281f, 2.28f, 1.27f,
                2.34f, 1.254f, 2.4f, 1.232f, 2.46f, 1.204f, 2.52f, 1.174f, 2.58f, 1.147f, 2.64f, 1.117f,
                2.7f, 1.086f, 2.76f, 1.052f, 2.82f, 1.02f, 2.88f, 0.99f, 2.94f, 0.951f, 3f, 0.917f,
                3.06f, 0.909f, 3.12f, 0.909f, 3.18f, 0.901f, 3.3f, 0.886f, 3.42f, 0.868f, 3.54f, 0.859f,
                3.66f, 0.844f, 3.72f, 0.836f, 3.78f, 0.821f, 3.84f, 0.798f, 3.9f, 0.76f, 3.96f, 0.714f,
                4.02f, 0.686f, 4.08f, 0.656f, 4.14f, 0.621f, 4.2f, 0.591f, 4.233f, 0.559f, 4.283f, 0.508f,
                4.3f, 0.407f, 4.292f, 0.272f, 4.25f, 0.221f, 4.15f, 0.193f, 3.78f, 0.142f, 3f, 0.147f,
                1.35f, 0.153f, 0.567f, 0.178f, 0.267f, 0.203f, 0.067f, 0.237f);
            p.SealBody();

            // Luz: faixa clara no ombro, a parte de baixo escurecendo e o vinco da porta.
            p.Rect(c.Light, 0f, 0.814f, length, 0.895f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.458f);
            p.TopLight(c.Lighter, 0.915f);
            p.Line(c.Lighter, 1.7f, 0.793f, 2.9f, 0.814f);

            // Moldura preta do vidro lateral em gota, o vidro de trás fixo, a divisão e o vidro da porta.
            p.Poly(Black, 1f, 0.992f, 1.2f, 1.085f, 1.617f, 1.195f, 1.8f, 1.22f, 2.133f, 1.195f,
                2.35f, 1.136f, 2.55f, 1f, 2.7f, 0.898f, 2.4f, 0.907f, 1.867f, 0.915f, 1.4f, 0.946f);
            p.Poly(Glass, 1.06f, 0.997f, 1.22f, 1.078f, 1.6f, 1.175f, 1.6f, 0.931f, 1.3f, 0.951f);
            p.Poly(Glass, 1.68f, 0.925f, 1.68f, 1.19f, 1.8f, 1.203f, 2.13f, 1.18f, 2.33f, 1.124f,
                2.54f, 0.986f, 2.64f, 0.912f);
            p.Poly(GlassLight, 1.25f, 0.966f, 1.3f, 1.098f, 1.55f, 1.159f, 1.55f, 0.966f);
            p.Poly(GlassLight, 1.75f, 0.936f, 1.75f, 1.18f, 2.1f, 1.17f, 2.1f, 0.925f);
            p.Poly(GlassMid, 2.34f, 1.254f, 2.46f, 1.204f, 2.58f, 1.147f, 2.7f, 1.086f, 2.82f, 1.02f,
                2.94f, 0.951f, 3f, 0.917f, 2.94f, 0.915f, 2.75f, 1.007f, 2.55f, 1.119f, 2.38f, 1.21f); // para-brisa

            // Pé do para-brisa preto e a emenda do capô.
            p.Rect(Black, 2.75f, 0.899f, 3.07f, 0.913f);
            p.Line(c.Darker, 3.07f, 0.905f, 3.7f, 0.834f);

            // Retrovisor: a concha da cor do carro em cima do pé preto.
            p.Poly(Black, 2.533f, 0.933f, 2.54f, 0.854f, 2.57f, 0.814f, 2.658f, 0.814f, 2.66f, 0.933f);
            p.Poly(c.Base, 2.375f, 0.956f, 2.39f, 0.992f, 2.45f, 1f, 2.6f, 0.986f, 2.633f, 0.946f,
                2.6f, 0.89f, 2.4f, 0.882f);
            p.Rect(c.Lighter, 2.42f, 0.981f, 2.58f, 0.992f);

            // Recortes da porta, sem moldura, contornando a entrada de ar e a caixa de roda.
            p.Line(c.Darker, 1.65f, 0.907f, 1.617f, 0.712f);
            p.Line(c.Darker, 1.617f, 0.712f, 1.65f, 0.542f);
            p.Line(c.Darker, 1.65f, 0.542f, 1.75f, 0.39f);
            p.Line(c.Darker, 1.75f, 0.39f, 1.933f, 0.297f);
            p.Rect(c.Darker, 1.933f, 0.288f, 2.875f, 0.288f + px);
            p.Line(c.Darker, 2.783f, 0.882f, 2.867f, 0.712f);
            p.Line(c.Darker, 2.867f, 0.712f, 2.875f, 0.542f);
            p.Line(c.Darker, 2.875f, 0.542f, 2.875f, 0.288f);

            // Maçaneta embutida.
            p.Ellipse(c.Darker, 1.78f, 0.712f, 0.11f, 0.024f);
            p.Ellipse(c.Lighter, 1.78f, 0.717f, 0.10f, 0.013f);

            // Entrada de ar do Turbo na frente da roda traseira.
            p.Poly(Black, 1.255f, 0.814f, 1.3f, 0.824f, 1.47f, 0.59f, 1.44f, 0.575f, 1.4f, 0.6f,
                1.26f, 0.783f);
            p.Line(BlackLight, 1.3f, 0.793f, 1.43f, 0.61f);

            // Faixa de luz traseira, o refletor, a saída de ar preta, as ponteiras e o difusor.
            p.Poly(LampDark, 0.108f, 0.796f, 0.4f, 0.788f, 0.533f, 0.771f, 0.45f, 0.732f, 0.3f, 0.712f,
                0.12f, 0.712f);
            p.Poly(LampRed, 0.11f, 0.793f, 0.4f, 0.785f, 0.42f, 0.773f, 0.11f, 0.775f);
            p.Rect(LampRed, 0.075f, 0.381f, 0.367f, 0.432f);
            p.Poly(Black, 0.183f, 0.39f, 0.433f, 0.39f, 0.433f, 0.254f, 0.2f, 0.254f);
            p.Line(BlackLight, 0.2f, 0.336f, 0.42f, 0.336f);
            p.Rect(Tip, 0.008f, 0.272f, 0.05f, 0.39f);
            p.Poly(Black, 0.008f, 0.322f, 0.067f, 0.237f, 0.267f, 0.203f, 0.567f, 0.178f, 0.6f, 0.203f,
                0.3f, 0.229f, 0.1f, 0.264f, 0.03f, 0.336f);

            // Soleira preta.
            p.Rect(Black, 1.35f, 0.144f, 3.008f, 0.183f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.361f, 0.41f, 0.40f);
            p.Ellipse(Well, front, 0.361f, 0.40f, 0.39f);

            // Farol oval em pé com o LED, o filete preto no para-lama e a entrada de ar com as aletas.
            p.Poly(Black, 3.725f, 0.831f, 3.8f, 0.814f, 3.933f, 0.712f, 4.033f, 0.61f, 3.983f, 0.618f,
                3.867f, 0.678f, 3.767f, 0.763f);
            p.Line(LampLed, 3.76f, 0.803f, 3.98f, 0.651f);
            p.Rect(Black, 3.683f, 0.585f, 3.883f, 0.618f);
            p.Poly(Black, 4.067f, 0.491f, 4.292f, 0.491f, 4.292f, 0.254f, 4.1f, 0.254f, 4.067f, 0.336f);
            p.Rect(Tip, 4.08f, 0.437f, 4.292f, 0.463f);
            p.Line(BlackLight, 4.1f, 0.376f, 4.28f, 0.376f);
            p.Line(BlackLight, 4.1f, 0.315f, 4.28f, 0.315f);
            p.Poly(Black, 4.25f, 0.221f, 4.15f, 0.193f, 3.78f, 0.142f, 3.8f, 0.173f, 4.1f, 0.208f,
                4.25f, 0.239f);

            p.ClipToBody();

            // Aerofólio levantado com o pé curvo.
            p.Poly(c.Base, 0.133f, 0.966f, 0.408f, 0.946f, 0.383f, 0.907f, 0.167f, 0.918f, 0.13f, 0.936f);
            p.Poly(c.Dark, 0.15f, 0.915f, 0.25f, 0.912f, 0.24f, 0.854f, 0.2f, 0.844f, 0.17f, 0.875f);
            p.Rect(Black, 0.36f, 0.915f, 0.408f, 0.946f);
        }
    }
}
