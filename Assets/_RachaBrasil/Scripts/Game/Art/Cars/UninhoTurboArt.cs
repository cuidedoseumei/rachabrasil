using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Uninho Turbo: o Fiat Uno 1.4 Turbo i.e. de 1994, o primeiro turbo de fábrica feito no Brasil, hatch de
    /// 3 portas. A forma foi traçada numa vista de lado sem perspectiva: a traseira quase reta com a tampa
    /// inclinada e o aerofólio no alto, o teto comprido e reto, o para-brisa inclinado e o capô curto em
    /// cunha até a frente baixa. Detalhes: os para-choques pretos com a saia da cor do carro, os
    /// alargadores pretos das caixas de roda, a saia lateral preta, o vinco lateral, a coluna do meio
    /// preta, os vidros com a moldura preta, o retrovisor preto, a maçaneta e a fechadura, a lanterna fumê,
    /// o farol e as rodas de cinco raios curvos.
    /// Medidas: 2,36 m de entre-eixos e 1,33 m de altura; o comprimento ficou o do traçado, 3,56 m.
    /// </summary>
    internal static class UninhoTurboArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 Well = new Color32(12, 12, 16, 255);
        private static readonly Color32 Frame = new Color32(20, 20, 24, 255);
        private static readonly Color32 Trim = new Color32(40, 40, 44, 255);
        private static readonly Color32 TrimLight = new Color32(72, 72, 78, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampSmoke = new Color32(70, 66, 70, 255);
        private static readonly Color32 LampRed = new Color32(96, 22, 26, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "uninho_turbo",
                inspiration = "Fiat Uno 1.4 Turbo i.e. 1994 (hatch de 3 portas)",
                widthM = 1.55f,
                heightM = 1.34f,
                wheelbaseM = 2.361f,
                rearOverhangM = 0.557f,
                frontOverhangM = 0.638f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.UnoTurboFiveCurve
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,557
            float front = p.FrontAxleX; // 2,918

            // Lataria: traseira quase reta com a tampa inclinada, teto comprido e reto, para-brisa inclinado e o
            // capô curto em cunha; os para-choques entram no contorno.
            p.Poly(c.Base, 0.09f, 0.859f, 0.084f, 0.798f, 0.084f, 0.748f, 0.081f, 0.698f, 0.084f, 0.649f,
                0.09f, 0.599f, 0.068f, 0.558f, 0.03f, 0.554f, 0.028f, 0.498f, 0.034f, 0.449f, 0.053f, 0.399f, 0.081f, 0.348f, 0.081f, 0.298f, 0.096f, 0.259f,
                0.25f, 0.229f, 0.8f, 0.199f, 3.22f, 0.199f, 3.481f, 0.199f, 3.484f, 0.248f, 3.484f, 0.298f, 3.515f, 0.348f, 3.546f, 0.399f, 3.553f, 0.449f,
                3.546f, 0.498f, 3.503f, 0.548f, 3.5f, 0.599f, 3.487f, 0.649f, 3.466f, 0.698f, 3.43f, 0.724f, 3.4f, 0.736f, 3.35f, 0.756f, 3.3f, 0.772f,
                3.25f, 0.786f, 3.2f, 0.798f, 3.15f, 0.811f, 3.1f, 0.821f, 3.05f, 0.831f, 3f, 0.843f, 2.95f, 0.851f, 2.9f, 0.861f, 2.85f, 0.871f,
                2.8f, 0.879f, 2.75f, 0.893f, 2.7f, 0.895f, 2.65f, 0.905f, 2.6f, 0.929f, 2.55f, 0.964f, 2.5f, 0.982f, 2.45f, 1.003f, 2.4f, 1.037f,
                2.35f, 1.075f, 2.3f, 1.109f, 2.25f, 1.14f, 2.2f, 1.174f, 2.15f, 1.206f, 2.1f, 1.24f, 2.05f, 1.273f, 2f, 1.292f, 1.95f, 1.301f,
                1.9f, 1.307f, 1.85f, 1.315f, 1.8f, 1.317f, 1.7f, 1.321f, 1.6f, 1.327f, 1.4f, 1.329f, 1.2f, 1.333f, 0.95f, 1.333f, 0.85f, 1.329f,
                0.75f, 1.327f, 0.65f, 1.321f, 0.55f, 1.315f, 0.5f, 1.304f, 0.45f, 1.288f, 0.4f, 1.253f, 0.35f, 1.198f, 0.3f, 1.14f, 0.25f, 1.081f,
                0.2f, 1.016f, 0.15f, 0.964f, 0.1f, 0.883f);
            p.SealBody();

            // Luz: acima do vinco da cintura mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.869f, 2.45f, 0.869f, 3.4f, 0.758f, 3.6f, 0.758f, 3.6f, 1.398f, 0f, 1.398f);
            p.TopLight(c.Lighter, 0.948f);
            p.Line(c.Light, 0.09f, 0.508f, 3.2f, 0.508f);
            p.Line(c.Lighter, 2.46f, 0.798f, 3.38f, 0.698f);

            // Recorte da tampa traseira.
            p.Line(c.Darker, 0.48f, 1.298f, 0.205f, 0.974f);
            p.Line(c.Darker, 0.205f, 0.974f, 0.17f, 0.899f);
            p.Line(c.Darker, 0.17f, 0.899f, 0.17f, 0.558f);

            // Vidro lateral traseiro com a moldura preta, a coluna do meio preta e o vidro da porta.
            p.Poly(Frame, 0.43f, 0.903f, 1.235f, 0.903f, 1.235f, 1.293f, 0.62f, 1.293f, 0.58f, 1.268f, 0.4f, 0.948f);
            p.Poly(Glass, 0.45f, 0.923f, 1.215f, 0.923f, 1.215f, 1.273f, 0.625f, 1.273f, 0.595f, 1.253f,
                0.425f, 0.948f);
            p.Poly(GlassLight, 0.64f, 0.933f, 1.205f, 0.933f, 1.205f, 1.263f, 0.7f, 1.263f);
            p.Rect(Frame, 1.235f, 0.903f, 1.32f, 1.303f);
            p.Poly(Frame, 1.32f, 0.899f, 2.3f, 0.899f, 1.98f, 1.298f, 1.32f, 1.298f);
            p.Poly(Glass, 1.37f, 0.913f, 2.215f, 0.913f, 1.95f, 1.266f, 1.37f, 1.266f);
            p.Poly(GlassLight, 1.38f, 0.923f, 2.19f, 0.923f, 1.945f, 1.256f, 1.38f, 1.256f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassLight, 2.01f, 1.288f, 2.53f, 0.974f, 2.48f, 0.968f, 1.98f, 1.278f);
            p.Line(Frame, 2.37f, 0.954f, 2.52f, 0.978f);

            // Retrovisor preto.
            p.Poly(Frame, 2.19f, 0.899f, 2.23f, 0.859f, 2.33f, 0.859f, 2.355f, 0.883f, 2.35f, 0.958f, 2.32f, 0.982f,
                2.22f, 0.982f, 2.2f, 0.958f);
            p.Line(TrimLight, 2.225f, 0.974f, 2.32f, 0.974f);

            // Recortes da porta, a maçaneta e a fechadura.
            p.Line(c.Darker, 1.31f, 0.899f, 1.31f, 0.339f);
            p.Line(c.Darker, 1.31f, 0.339f, 1.35f, 0.308f);
            p.Line(c.Darker, 1.35f, 0.308f, 2.44f, 0.308f);
            p.Line(c.Darker, 2.445f, 0.899f, 2.44f, 0.308f);
            p.Rect(Frame, 1.275f, 0.716f, 1.3f, 0.744f);
            p.Ellipse(Chrome, 1.35f, 0.815f, 0.012f, 0.012f);

            // Lanterna fumê e o farol.
            p.Rect(LampSmoke, 0.075f, 0.548f, 0.163f, 0.782f);
            p.Rect(LampRed, 0.08f, 0.554f, 0.16f, 0.669f);
            p.Line(Frame, 0.08f, 0.669f, 0.16f, 0.669f);
            p.Rect(c.Dark, 3.405f, 0.546f, 3.503f, 0.675f);
            p.Rect(LampLens, 3.413f, 0.554f, 3.495f, 0.667f);

            // Alargadores pretos das caixas de roda.
            p.Ellipse(Trim, rear, 0.27f, 0.37f, 0.365f);
            p.Ellipse(Trim, front, 0.27f, 0.37f, 0.365f);

            // Saia lateral preta.
            p.Rect(Trim, 0.8f, 0.199f, 3f, 0.306f);
            p.Line(TrimLight, 0.8f, 0.303f, 3f, 0.303f);

            // Para-choques pretos e a saia da frente com o lábio preto.
            p.Poly(Trim, 0.03f, 0.554f, 0.32f, 0.554f, 0.32f, 0.415f, 0.053f, 0.415f, 0.034f, 0.449f, 0.028f, 0.498f);
            p.Line(TrimLight, 0.04f, 0.55f, 0.32f, 0.55f);
            p.Poly(Trim, 0.2f, 0.415f, 0.25f, 0.415f, 0.25f, 0.229f, 0.2f, 0.233f);
            p.Poly(Trim, 3.2f, 0.498f, 3.546f, 0.498f, 3.553f, 0.449f, 3.546f, 0.399f, 3.2f, 0.399f);
            p.Line(TrimLight, 3.21f, 0.495f, 3.54f, 0.495f);
            p.Poly(Trim, 3.22f, 0.199f, 3.481f, 0.199f, 3.484f, 0.248f, 3.47f, 0.279f, 3.22f, 0.269f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.27f, 0.335f, 0.33f);
            p.Ellipse(Well, front, 0.27f, 0.335f, 0.33f);

            p.ClipToBody();

            // Aerofólio no alto da tampa traseira.
            p.Poly(Trim, 0.335f, 1.198f, 0.355f, 1.288f, 0.38f, 1.303f, 0.455f, 1.308f, 0.455f, 1.288f, 0.4f, 1.234f);
        }
    }
}
