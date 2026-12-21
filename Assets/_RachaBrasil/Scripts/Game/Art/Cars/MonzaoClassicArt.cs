using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Monzão Classic SE: o Chevrolet Monza Classic SE de 1991, o sedã de 4 portas feito no Brasil já com a
    /// frente reestilizada. A forma foi traçada numa vista de lado sem perspectiva: o porta-malas alto e
    /// curto, o vidro traseiro inclinado com a grade de ventilação na coluna, o teto comprido, o
    /// para-brisa inclinado e o capô em cunha até a frente baixa. Detalhes: os para-choques envolventes
    /// com os dois frisos cromados, o friso lateral preto com o filete cromado, a soleira preta, os vidros
    /// com a moldura preta e o vidro fixo da porta de trás, o retrovisor preto, as maçanetas pretas, a
    /// tampa redonda do tanque, as caixas de roda com a borda, a lanterna vermelha, a lanterna âmbar de
    /// canto e as rodas de dezesseis janelas.
    /// Medidas: 2,57 m de entre-eixos e 1,35 m de altura; o comprimento ficou o do traçado, 4,27 m.
    /// </summary>
    internal static class MonzaoClassicArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 Well = new Color32(12, 12, 16, 255);
        private static readonly Color32 Frame = new Color32(20, 20, 24, 255);
        private static readonly Color32 Trim = new Color32(44, 44, 48, 255);
        private static readonly Color32 TrimLight = new Color32(76, 76, 82, 255);
        private static readonly Color32 LampRed = new Color32(120, 22, 28, 255);
        private static readonly Color32 LampRedDark = new Color32(74, 16, 20, 255);
        private static readonly Color32 LampAmber = new Color32(222, 128, 36, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "monzao_classic",
                inspiration = "Chevrolet Monza Classic SE 1991 (sedã de 4 portas)",
                widthM = 1.67f,
                heightM = 1.35f,
                wheelbaseM = 2.574f,
                rearOverhangM = 0.940f,
                frontOverhangM = 0.757f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.MonzaClassicSixteen
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,940
            float front = p.FrontAxleX; // 3,514

            // Lataria: porta-malas alto e curto, vidro traseiro inclinado, teto comprido, para-brisa inclinado
            // e o capô em cunha até a frente baixa; os para-choques entram no contorno.
            p.Poly(c.Base, 0.1f, 0.864f, 0.09f, 0.827f, 0.083f, 0.779f, 0.079f, 0.731f, 0.076f, 0.683f,
                0.079f, 0.634f, 0.075f, 0.601f, 0.02f, 0.601f, 0f, 0.567f, 0f, 0.519f, 0.022f, 0.49f, 0.036f, 0.442f, 0.061f, 0.393f, 0.072f, 0.345f,
                0.12f, 0.307f, 0.64f, 0.287f, 0.7f, 0.23f, 1.2f, 0.23f, 3.05f, 0.23f, 3.2f, 0.268f, 3.83f, 0.297f, 3.88f, 0.283f, 4.18f, 0.297f,
                4.22f, 0.345f, 4.227f, 0.393f, 4.253f, 0.442f, 4.256f, 0.49f, 4.267f, 0.538f, 4.26f, 0.572f, 4.231f, 0.586f, 4.191f, 0.634f, 4.166f, 0.683f,
                4.13f, 0.731f, 4.1f, 0.753f, 4.05f, 0.78f, 4f, 0.801f, 3.95f, 0.819f, 3.9f, 0.833f, 3.85f, 0.843f, 3.8f, 0.853f, 3.75f, 0.864f,
                3.7f, 0.874f, 3.65f, 0.881f, 3.6f, 0.888f, 3.55f, 0.899f, 3.5f, 0.902f, 3.45f, 0.909f, 3.4f, 0.916f, 3.35f, 0.923f, 3.3f, 0.927f,
                3.25f, 0.93f, 3.2f, 0.937f, 3.15f, 0.941f, 3.1f, 0.948f, 3.05f, 0.967f, 2.95f, 1f, 2.9f, 1.034f, 2.85f, 1.069f, 2.8f, 1.104f,
                2.75f, 1.136f, 2.7f, 1.17f, 2.65f, 1.205f, 2.6f, 1.24f, 2.55f, 1.271f, 2.5f, 1.299f, 2.45f, 1.313f, 2.4f, 1.324f, 2.35f, 1.33f,
                2.3f, 1.333f, 2.25f, 1.341f, 2.1f, 1.344f, 2f, 1.348f, 1.7f, 1.348f, 1.6f, 1.344f, 1.5f, 1.337f, 1.4f, 1.333f, 1.35f, 1.327f,
                1.3f, 1.324f, 1.25f, 1.316f, 1.2f, 1.306f, 1.15f, 1.285f, 1.1f, 1.247f, 1.05f, 1.216f, 1f, 1.184f, 0.95f, 1.149f, 0.9f, 1.118f,
                0.85f, 1.084f, 0.8f, 1.048f, 0.75f, 1.013f, 0.7f, 0.982f, 0.65f, 0.972f, 0.6f, 0.968f, 0.55f, 0.965f, 0.5f, 0.961f, 0.45f, 0.958f,
                0.4f, 0.951f, 0.35f, 0.948f, 0.3f, 0.941f, 0.25f, 0.937f, 0.2f, 0.933f, 0.15f, 0.927f, 0.12f, 0.909f);
            p.SealBody();

            // Luz: acima do vinco do ombro mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.875f, 3f, 0.856f, 4.2f, 0.779f, 4.3f, 0.779f, 4.3f, 1.406f, 0f, 1.406f);
            p.TopLight(c.Lighter, 0.972f);
            p.Line(c.Lighter, 0.1f, 0.875f, 3f, 0.856f);
            p.Line(c.Dark, 1.25f, 1.295f, 2.42f, 1.295f);

            // Vidro traseiro inclinado e a grade de ventilação da coluna.
            p.Poly(GlassMid, 0.7f, 0.979f, 0.75f, 1.009f, 0.8f, 1.044f, 0.85f, 1.08f, 0.9f, 1.115f, 0.95f, 1.145f, 1f, 1.18f, 1.05f, 1.212f, 1.1f, 1.243f,
                1.15f, 1.281f, 1.2f, 1.302f, 1.2f, 1.277f, 1.15f, 1.256f, 1.1f, 1.218f, 1.05f, 1.187f, 1f, 1.155f, 0.95f, 1.12f, 0.9f, 1.089f,
                0.85f, 1.055f, 0.8f, 1.019f, 0.75f, 0.984f, 0.7f, 0.954f);
            p.Poly(Frame, 0.76f, 0.957f, 1.045f, 0.957f, 1.045f, 1.034f, 0.865f, 1.034f);
            p.Line(TrimLight, 0.8f, 0.977f, 1.04f, 0.977f);
            p.Line(TrimLight, 0.83f, 0.998f, 1.04f, 0.998f);
            p.Line(TrimLight, 0.85f, 1.018f, 1.04f, 1.018f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Lighter, rear, 0.298f, 0.44f, 0.418f);
            p.Ellipse(c.Lighter, front, 0.298f, 0.44f, 0.418f);
            p.Ellipse(c.Base, rear, 0.298f, 0.415f, 0.395f);
            p.Ellipse(c.Base, front, 0.298f, 0.415f, 0.395f);

            // Vidros com a moldura preta: o da porta de trás com o vidro fixo, a coluna do meio e o da frente.
            p.Poly(Frame, 1.04f, 0.909f, 2.8f, 0.909f, 2.48f, 1.261f, 1.28f, 1.261f, 1.25f, 1.251f);
            p.Poly(Glass, 1.09f, 0.924f, 1.375f, 0.924f, 1.375f, 1.237f, 1.27f, 1.237f);
            p.Poly(GlassLight, 1.13f, 0.933f, 1.365f, 0.933f, 1.365f, 1.227f, 1.28f, 1.227f);
            p.Poly(Glass, 1.405f, 0.924f, 1.92f, 0.924f, 1.92f, 1.237f, 1.405f, 1.237f);
            p.Poly(GlassLight, 1.415f, 0.933f, 1.91f, 0.933f, 1.91f, 1.227f, 1.415f, 1.227f);
            p.Poly(Glass, 2.02f, 0.924f, 2.73f, 0.924f, 2.45f, 1.234f, 2.02f, 1.234f);
            p.Poly(GlassLight, 2.03f, 0.933f, 2.7f, 0.933f, 2.44f, 1.224f, 2.03f, 1.224f);
            p.Line(TrimLight, 1.04f, 0.909f, 2.8f, 0.909f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassLight, 2.47f, 1.304f, 3.03f, 0.967f, 2.98f, 0.962f, 2.44f, 1.295f);
            p.Line(Frame, 3f, 0.972f, 3.1f, 0.967f);

            // Retrovisor preto.
            p.Rect(Frame, 2.72f, 0.866f, 2.76f, 0.914f);
            p.Poly(Frame, 2.7f, 0.875f, 2.86f, 0.861f, 2.88f, 0.885f, 2.875f, 0.972f, 2.85f, 0.989f, 2.72f, 0.986f,
                2.7f, 0.962f);
            p.Line(TrimLight, 2.72f, 0.977f, 2.85f, 0.98f);

            // Recortes das portas e as maçanetas pretas.
            p.Line(c.Darker, 1.045f, 0.909f, 1.045f, 0.702f);
            p.Line(c.Darker, 1.045f, 0.702f, 1.1f, 0.644f);
            p.Line(c.Darker, 1.1f, 0.644f, 1.22f, 0.577f);
            p.Line(c.Darker, 1.22f, 0.577f, 1.32f, 0.548f);
            p.Line(c.Darker, 2.005f, 1.261f, 2.015f, 0.297f);
            p.Line(c.Darker, 1.32f, 0.297f, 2.98f, 0.297f);
            p.Line(c.Darker, 3.02f, 0.914f, 2.98f, 0.731f);
            p.Line(c.Darker, 2.98f, 0.731f, 2.97f, 0.297f);
            p.Rect(Frame, 1.15f, 0.755f, 1.28f, 0.798f);
            p.Line(TrimLight, 1.16f, 0.796f, 1.27f, 0.796f);
            p.Rect(Frame, 2.09f, 0.745f, 2.225f, 0.793f);
            p.Line(TrimLight, 2.1f, 0.792f, 2.215f, 0.792f);
            p.Ellipse(c.Darker, 2.16f, 0.692f, 0.013f, 0.013f);

            // Tampa redonda do tanque.
            p.Ellipse(c.Darker, 0.64f, 0.743f, 0.07f, 0.068f);
            p.Ellipse(c.Base, 0.64f, 0.743f, 0.062f, 0.06f);

            // Lanterna vermelha e a âmbar de canto da frente.
            p.Poly(LampRedDark, 0.085f, 0.842f, 0.17f, 0.842f, 0.19f, 0.596f, 0.083f, 0.596f);
            p.Poly(LampRed, 0.088f, 0.779f, 0.175f, 0.779f, 0.188f, 0.606f, 0.086f, 0.606f);
            p.Poly(LampAmber, 4.03f, 0.586f, 4.2f, 0.586f, 4.205f, 0.615f, 4.17f, 0.683f, 4.12f, 0.704f, 4.03f, 0.704f);
            p.Line(Chrome, 4.03f, 0.704f, 4.12f, 0.704f);

            // Friso lateral preto com o filete cromado e a soleira preta.
            p.Rect(Trim, 1.3f, 0.454f, 3.2f, 0.551f);
            p.Line(Chrome, 1.32f, 0.522f, 3.19f, 0.522f);
            p.Line(c.Darker, 2.012f, 0.454f, 2.012f, 0.551f);
            p.Line(c.Darker, 2.975f, 0.454f, 2.975f, 0.551f);
            p.Rect(Trim, 1.3f, 0.23f, 3.05f, 0.295f);

            // Para-choques envolventes com os dois frisos cromados.
            p.Poly(Trim, 0.02f, 0.601f, 0.64f, 0.601f, 0.64f, 0.287f, 0.12f, 0.307f, 0.072f, 0.345f, 0.061f, 0.393f,
                0.036f, 0.442f, 0.022f, 0.49f, 0f, 0.519f, 0f, 0.567f);
            p.Rect(c.Base, 0.03f, 0.393f, 0.64f, 0.475f);
            p.Line(Chrome, 0.01f, 0.546f, 0.64f, 0.546f);
            p.Line(Chrome, 0.035f, 0.478f, 0.64f, 0.478f);
            p.Poly(Trim, 3.83f, 0.586f, 4.231f, 0.586f, 4.26f, 0.572f, 4.267f, 0.538f, 4.256f, 0.49f, 4.253f, 0.442f,
                4.227f, 0.393f, 4.22f, 0.345f, 4.18f, 0.297f, 3.88f, 0.283f, 3.83f, 0.297f);
            p.Poly(c.Base, 3.86f, 0.393f, 4.215f, 0.393f, 4.245f, 0.461f, 3.86f, 0.461f);
            p.Line(Chrome, 3.85f, 0.524f, 4.255f, 0.524f);
            p.Line(Chrome, 3.86f, 0.466f, 4.245f, 0.466f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.298f, 0.39f, 0.357f);
            p.Ellipse(Well, front, 0.298f, 0.39f, 0.357f);

            p.ClipToBody();
        }
    }
}
