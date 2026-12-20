using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Paratizona GLS 1.8: a Volkswagen Parati GLS de 1988, a perua de 2 portas laterais e tampa traseira
    /// feita no Brasil sobre o Gol, com o motor AP 1.8. A forma foi traçada numa vista de lado sem
    /// perspectiva: a tampa traseira inclinada, o teto comprido e reto com o bagageiro, o vidro lateral
    /// traseiro comprido, a porta grande com o quebra-vento, o para-brisa inclinado e o capô curto até a
    /// frente reta. Detalhes: os para-choques pretos com o friso vermelho, o friso lateral preto com a
    /// linha vermelha, a soleira preta, o vinco do ombro, a tampa do tanque, a maçaneta preta, o
    /// retrovisor preto, as caixas de roda com a borda larga, a lanterna âmbar e vermelha, a lanterna de
    /// canto da frente e as rodas de oito pares de raios.
    /// Medidas: 2,36 m de entre-eixos e 1,35 m de altura até o teto; o comprimento ficou o do traçado, 3,96 m.
    /// </summary>
    internal static class ParatizonaGlsArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 Well = new Color32(12, 12, 16, 255);
        private static readonly Color32 Frame = new Color32(20, 20, 24, 255);
        private static readonly Color32 Trim = new Color32(44, 44, 48, 255);
        private static readonly Color32 TrimLight = new Color32(70, 70, 76, 255);
        private static readonly Color32 Stripe = new Color32(170, 34, 38, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampRed = new Color32(140, 24, 28, 255);
        private static readonly Color32 LampAmber = new Color32(222, 128, 36, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "paratizona_gls",
                inspiration = "Volkswagen Parati GLS 1.8 1988 (perua de 2 portas)",
                widthM = 1.60f,
                heightM = 1.46f,
                wheelbaseM = 2.358f,
                rearOverhangM = 0.878f,
                frontOverhangM = 0.721f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.ParatiEightPair
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,878
            float front = p.FrontAxleX; // 3,236

            // Lataria: tampa traseira inclinada, teto comprido e reto, para-brisa inclinado e o capô curto até
            // a frente reta; os para-choques entram no contorno.
            p.Poly(c.Base, 0.048f, 0.91f, 0.041f, 0.86f, 0.037f, 0.81f, 0.041f, 0.76f, 0.044f, 0.71f,
                0.054f, 0.66f, 0.06f, 0.571f, 0f, 0.555f, 0f, 0.51f, 0.012f, 0.45f, 0.04f, 0.42f, 0.13f, 0.38f, 0.62f, 0.37f, 0.65f, 0.26f,
                1.2f, 0.25f, 3f, 0.25f, 3.52f, 0.3f, 3.6f, 0.3f, 3.84f, 0.355f, 3.92f, 0.37f, 3.94f, 0.41f, 3.957f, 0.47f, 3.957f, 0.53f,
                3.93f, 0.555f, 3.91f, 0.571f, 3.92f, 0.61f, 3.918f, 0.71f, 3.91f, 0.76f, 3.888f, 0.795f, 3.85f, 0.814f, 3.8f, 0.83f, 3.75f, 0.844f,
                3.7f, 0.857f, 3.65f, 0.868f, 3.6f, 0.874f, 3.55f, 0.885f, 3.5f, 0.891f, 3.45f, 0.898f, 3.4f, 0.905f, 3.35f, 0.912f, 3.3f, 0.915f,
                3.25f, 0.922f, 3.2f, 0.925f, 3.15f, 0.929f, 3.1f, 0.936f, 3.05f, 0.94f, 3f, 0.943f, 2.95f, 0.947f, 2.9f, 0.96f, 2.85f, 0.985f,
                2.8f, 1f, 2.75f, 1.01f, 2.7f, 1.048f, 2.65f, 1.089f, 2.6f, 1.123f, 2.55f, 1.156f, 2.5f, 1.194f, 2.45f, 1.232f, 2.4f, 1.262f,
                2.35f, 1.307f, 2.3f, 1.327f, 2.25f, 1.337f, 2.2f, 1.344f, 2.15f, 1.351f, 2.1f, 1.353f, 2f, 1.357f, 1.5f, 1.361f, 1f, 1.363f,
                0.7f, 1.363f, 0.65f, 1.357f, 0.6f, 1.348f, 0.55f, 1.327f, 0.5f, 1.289f, 0.45f, 1.256f, 0.4f, 1.222f, 0.35f, 1.184f, 0.3f, 1.146f,
                0.25f, 1.113f, 0.2f, 1.071f, 0.15f, 1.031f, 0.1f, 0.987f, 0.05f, 0.932f);
            p.SealBody();

            // Luz: acima do vinco do ombro mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.8f, 2.8f, 0.795f, 3.95f, 0.735f, 4f, 0.735f, 4f, 1.51f, 0f, 1.51f);
            p.TopLight(c.Lighter, 1.01f);
            p.Line(c.Lighter, 0.04f, 0.8f, 2.8f, 0.795f);
            p.Line(c.Lighter, 2.8f, 0.795f, 3.91f, 0.735f);
            p.Line(c.Dark, 0.56f, 1.333f, 2.28f, 1.329f);

            // Bordas largas das caixas de roda.
            p.Ellipse(c.Lighter, rear, 0.2875f, 0.415f, 0.41f);
            p.Ellipse(c.Lighter, front, 0.2875f, 0.415f, 0.41f);
            p.Ellipse(c.Light, rear, 0.2875f, 0.39f, 0.385f);
            p.Ellipse(c.Light, front, 0.2875f, 0.39f, 0.385f);

            // Vidro lateral traseiro comprido com a moldura preta.
            p.Poly(Frame, 0.255f, 0.946f, 1.535f, 0.935f, 1.56f, 0.96f, 1.56f, 1.28f, 1.54f, 1.308f, 0.64f, 1.308f,
                0.6f, 1.297f, 0.26f, 0.98f);
            p.Poly(Glass, 0.3f, 0.962f, 1.53f, 0.953f, 1.54f, 0.97f, 1.54f, 1.275f, 1.53f, 1.288f, 0.645f, 1.288f,
                0.61f, 1.28f, 0.29f, 0.98f);
            p.Poly(GlassLight, 0.4f, 0.97f, 1.52f, 0.96f, 1.53f, 1.272f, 0.65f, 1.278f, 0.62f, 1.27f);

            // Vidro da porta com a moldura preta, a coluna do quebra-vento e o quebra-vento.
            p.Poly(Frame, 1.635f, 0.925f, 2.74f, 0.925f, 2.36f, 1.329f, 1.66f, 1.329f, 1.635f, 1.3f);
            p.Poly(Glass, 1.695f, 0.946f, 2.265f, 0.946f, 2.265f, 1.293f, 1.695f, 1.293f);
            p.Poly(GlassLight, 1.705f, 0.955f, 2.255f, 0.955f, 2.255f, 1.283f, 1.705f, 1.283f);
            p.Poly(GlassMid, 2.305f, 0.946f, 2.655f, 0.946f, 2.305f, 1.26f);
            p.Line(TrimLight, 1.64f, 0.925f, 2.74f, 0.925f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassLight, 2.38f, 1.311f, 2.79f, 1f, 2.75f, 0.995f, 2.35f, 1.3f);
            p.Line(Frame, 2.86f, 0.985f, 2.97f, 1f);

            // Retrovisor preto.
            p.Rect(Frame, 2.56f, 0.91f, 2.6f, 0.95f);
            p.Poly(Frame, 2.52f, 0.93f, 2.67f, 0.91f, 2.685f, 0.941f, 2.68f, 1.02f, 2.66f, 1.035f, 2.53f, 1.03f,
                2.515f, 1.01f);
            p.Line(TrimLight, 2.535f, 1.02f, 2.665f, 1.022f);

            // Recortes da porta, a maçaneta preta e a tampa do tanque.
            p.Line(c.Darker, 1.605f, 1.311f, 1.605f, 0.35f);
            p.Line(c.Darker, 1.605f, 0.35f, 1.63f, 0.325f);
            p.Line(c.Darker, 1.63f, 0.325f, 2.8f, 0.325f);
            p.Line(c.Darker, 2.78f, 0.98f, 2.8f, 0.941f);
            p.Line(c.Darker, 2.8f, 0.941f, 2.805f, 0.325f);
            p.Rect(c.Dark, 1.66f, 0.821f, 1.86f, 0.835f);
            p.Rect(Frame, 1.65f, 0.835f, 1.865f, 0.875f);
            p.Ellipse(Chrome, 1.672f, 0.855f, 0.012f, 0.012f);
            p.Line(c.Dark, 0.48f, 0.745f, 0.62f, 0.745f);
            p.Line(c.Dark, 0.48f, 0.63f, 0.62f, 0.63f);
            p.Line(c.Dark, 0.47f, 0.735f, 0.47f, 0.64f);
            p.Line(c.Dark, 0.63f, 0.735f, 0.63f, 0.64f);

            // Lanterna âmbar e vermelha.
            p.Poly(LampAmber, 0.035f, 0.85f, 0.09f, 0.85f, 0.098f, 0.74f, 0.04f, 0.74f);
            p.Poly(LampRed, 0.04f, 0.74f, 0.098f, 0.74f, 0.148f, 0.566f, 0.06f, 0.566f);

            // Lanterna de canto da frente.
            p.Rect(Chrome, 3.83f, 0.566f, 3.925f, 0.73f);
            p.Rect(LampLens, 3.838f, 0.573f, 3.918f, 0.722f);
            p.Rect(LampAmber, 3.85f, 0.595f, 3.885f, 0.71f);

            // Friso lateral preto com a linha vermelha e a soleira preta.
            p.Rect(Trim, 1.22f, 0.447f, 2.925f, 0.566f);
            p.Line(Stripe, 1.22f, 0.513f, 2.925f, 0.513f);
            p.Line(c.Darker, 1.605f, 0.447f, 1.605f, 0.566f);
            p.Line(c.Darker, 2.803f, 0.447f, 2.803f, 0.566f);
            p.Rect(Trim, 1.15f, 0.25f, 3f, 0.32f);

            // Para-choques pretos com o friso vermelho.
            p.Poly(Trim, 0f, 0.555f, 0.62f, 0.555f, 0.62f, 0.37f, 0.13f, 0.38f, 0.04f, 0.42f, 0.012f, 0.45f,
                0f, 0.51f);
            p.Line(Stripe, 0f, 0.497f, 0.62f, 0.497f);
            p.Line(TrimLight, 0f, 0.553f, 0.62f, 0.553f);
            p.Poly(Trim, 3.52f, 0.555f, 3.93f, 0.555f, 3.957f, 0.53f, 3.957f, 0.47f, 3.94f, 0.41f, 3.92f, 0.37f,
                3.84f, 0.355f, 3.6f, 0.3f, 3.52f, 0.3f);
            p.Line(Stripe, 3.52f, 0.507f, 3.955f, 0.507f);
            p.Line(TrimLight, 3.52f, 0.553f, 3.93f, 0.553f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.2875f, 0.36f, 0.34f);
            p.Ellipse(Well, front, 0.2875f, 0.36f, 0.34f);

            p.ClipToBody();

            // Bagageiro de teto: as duas pontas, o pé do meio, o trilho de cima e a barra de baixo.
            p.Poly(Trim, 0.68f, 1.356f, 0.76f, 1.356f, 0.79f, 1.425f, 0.75f, 1.458f, 0.72f, 1.45f);
            p.Poly(Trim, 1.8f, 1.425f, 1.83f, 1.356f, 1.9f, 1.356f, 1.87f, 1.45f, 1.84f, 1.458f);
            p.Rect(Trim, 0.74f, 1.425f, 1.85f, 1.458f);
            p.Rect(Trim, 1.255f, 1.356f, 1.285f, 1.425f);
            p.Rect(Trim, 0.85f, 1.39f, 1.75f, 1.405f);
            p.Line(TrimLight, 0.76f, 1.454f, 1.84f, 1.454f);
        }
    }
}
