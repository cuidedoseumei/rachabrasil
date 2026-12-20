using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Veronão 2.0i GLX: o Ford Verona GLX de 1993, o sedã de 4 portas feito no Brasil com o motor AP 2.0
    /// de injeção. A forma foi traçada numa vista de lado sem perspectiva: o porta-malas curto, o vidro
    /// traseiro inclinado, a porta de trás com o recorte inclinado da coluna, o teto arredondado, o
    /// para-brisa inclinado e o capô curvo até a frente baixa. Detalhes: os para-choques da cor do carro
    /// com os frisos escuros, o friso lateral escuro, a soleira, o vinco do ombro, a coluna do meio preta,
    /// os vidros com a moldura preta, o retrovisor da cor do carro, as maçanetas pretas, a tampa redonda
    /// do tanque, as caixas de roda, a lanterna âmbar e vermelha, o farol envolvente, o escapamento e as
    /// rodas de dezoito raios.
    /// Medidas: 2,52 m de entre-eixos e 1,39 m de altura; o comprimento ficou o do traçado, 4,00 m.
    /// </summary>
    internal static class VeronaoGlxArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Pipe = new Color32(150, 152, 158, 255);
        private static readonly Color32 Well = new Color32(12, 12, 16, 255);
        private static readonly Color32 Frame = new Color32(20, 20, 24, 255);
        private static readonly Color32 Trim = new Color32(44, 44, 48, 255);
        private static readonly Color32 TrimLight = new Color32(76, 76, 82, 255);
        private static readonly Color32 LampLens = new Color32(222, 220, 206, 255);
        private static readonly Color32 LampRed = new Color32(140, 24, 28, 255);
        private static readonly Color32 LampAmber = new Color32(222, 128, 36, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "veronao_glx",
                inspiration = "Ford Verona 2.0i GLX 1993 (sedã de 4 portas)",
                widthM = 1.69f,
                heightM = 1.39f,
                wheelbaseM = 2.52f,
                rearOverhangM = 0.835f,
                frontOverhangM = 0.647f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.VeronaEighteen
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,835
            float front = p.FrontAxleX; // 3,355

            // Lataria: porta-malas curto, vidro traseiro inclinado, teto arredondado, para-brisa inclinado e o
            // capô curvo até a frente baixa; os para-choques entram no contorno.
            p.Poly(c.Base, 0.07f, 0.957f, 0.055f, 0.898f, 0.058f, 0.848f, 0.062f, 0.797f, 0.055f, 0.748f,
                0.058f, 0.698f, 0.058f, 0.647f, 0.007f, 0.597f, 0.003f, 0.548f, 0.003f, 0.497f, 0.021f, 0.448f, 0.072f, 0.398f, 0.096f, 0.347f, 0.144f, 0.297f,
                0.25f, 0.287f, 0.55f, 0.297f, 0.6f, 0.217f, 1.1f, 0.207f, 3.05f, 0.207f, 3.64f, 0.207f, 3.9f, 0.232f, 3.951f, 0.247f, 3.971f, 0.297f,
                3.975f, 0.347f, 3.975f, 0.448f, 4.002f, 0.497f, 3.995f, 0.548f, 3.944f, 0.597f, 3.926f, 0.647f, 3.906f, 0.698f, 3.861f, 0.748f, 3.85f, 0.754f,
                3.8f, 0.776f, 3.75f, 0.797f, 3.7f, 0.814f, 3.65f, 0.828f, 3.6f, 0.84f, 3.55f, 0.854f, 3.5f, 0.868f, 3.45f, 0.878f, 3.4f, 0.888f,
                3.35f, 0.896f, 3.3f, 0.906f, 3.25f, 0.912f, 3.2f, 0.92f, 3.15f, 0.926f, 3.1f, 0.934f, 3.05f, 0.943f, 3f, 0.957f, 2.95f, 0.985f,
                2.9f, 0.995f, 2.85f, 1.026f, 2.8f, 1.058f, 2.75f, 1.088f, 2.7f, 1.119f, 2.65f, 1.151f, 2.6f, 1.177f, 2.55f, 1.208f, 2.5f, 1.236f,
                2.45f, 1.266f, 2.4f, 1.294f, 2.35f, 1.321f, 2.3f, 1.349f, 2.25f, 1.353f, 2.2f, 1.36f, 2.15f, 1.364f, 2.1f, 1.366f, 2.05f, 1.369f,
                2f, 1.373f, 1.95f, 1.377f, 1.9f, 1.381f, 1.8f, 1.383f, 1.5f, 1.383f, 1.4f, 1.381f, 1.35f, 1.377f, 1.3f, 1.373f, 1.25f, 1.369f,
                1.2f, 1.364f, 1.15f, 1.357f, 1.1f, 1.345f, 1.05f, 1.321f, 1f, 1.297f, 0.95f, 1.27f, 0.9f, 1.243f, 0.85f, 1.212f, 0.8f, 1.18f,
                0.75f, 1.151f, 0.7f, 1.123f, 0.65f, 1.088f, 0.6f, 1.058f, 0.55f, 1.022f, 0.5f, 1.016f, 0.45f, 1.012f, 0.4f, 1.01f, 0.35f, 1.006f,
                0.3f, 1.002f, 0.25f, 0.998f, 0.2f, 0.995f, 0.15f, 0.989f, 0.1f, 0.979f);
            p.SealBody();

            // Luz: acima do vinco do ombro mais claro e a parte de cima brilhando.
            p.Poly(c.Light, 0f, 0.807f, 2.9f, 0.797f, 3.85f, 0.732f, 4.1f, 0.732f, 4.1f, 1.447f, 0f, 1.447f);
            p.TopLight(c.Lighter, 1.018f);
            p.Line(c.Lighter, 0.06f, 0.807f, 2.9f, 0.797f);
            p.Line(c.Lighter, 2.9f, 0.797f, 3.8f, 0.732f);
            p.Line(c.Dark, 1.15f, 1.353f, 2.32f, 1.342f);

            // Vidro traseiro inclinado.
            p.Poly(GlassMid, 0.6f, 1.054f, 0.65f, 1.084f, 0.7f, 1.119f, 0.75f, 1.147f, 0.8f, 1.176f, 0.85f, 1.208f, 0.9f, 1.239f, 0.95f, 1.266f, 1f, 1.293f,
                1.05f, 1.317f, 1.1f, 1.341f, 1.1f, 1.27f, 1.05f, 1.247f, 1f, 1.223f, 0.95f, 1.196f, 0.9f, 1.167f, 0.85f, 1.136f, 0.8f, 1.106f,
                0.75f, 1.075f, 0.7f, 1.047f, 0.65f, 1.014f, 0.6f, 0.983f);

            // Bordas das caixas de roda.
            p.Ellipse(c.Dark, rear, 0.2875f, 0.385f, 0.362f);
            p.Ellipse(c.Dark, front, 0.2875f, 0.385f, 0.362f);
            p.Ellipse(c.Base, rear, 0.2875f, 0.375f, 0.354f);
            p.Ellipse(c.Base, front, 0.2875f, 0.375f, 0.354f);

            // Vidros com a moldura preta: o da porta de trás com o recorte inclinado, a coluna do meio preta e o
            // da frente.
            p.Poly(Frame, 0.985f, 0.922f, 1.775f, 0.922f, 1.75f, 1.312f, 1.26f, 1.312f);
            p.Poly(Glass, 1.04f, 0.943f, 1.755f, 0.943f, 1.735f, 1.292f, 1.275f, 1.292f);
            p.Poly(GlassLight, 1.1f, 0.953f, 1.745f, 0.953f, 1.725f, 1.282f, 1.285f, 1.282f);
            p.Poly(Frame, 1.75f, 1.312f, 1.895f, 1.312f, 1.935f, 0.922f, 1.775f, 0.922f);
            p.Poly(Frame, 1.895f, 1.312f, 2.4f, 1.312f, 2.78f, 0.922f, 1.935f, 0.922f);
            p.Poly(Glass, 1.94f, 0.937f, 2.7f, 0.937f, 2.4f, 1.285f, 1.905f, 1.285f);
            p.Poly(GlassLight, 1.95f, 0.947f, 2.675f, 0.947f, 2.395f, 1.276f, 1.915f, 1.276f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassLight, 2.37f, 1.312f, 2.92f, 0.987f, 2.87f, 0.983f, 2.34f, 1.302f);
            p.Line(Frame, 2.9f, 0.973f, 3.02f, 0.987f);

            // Retrovisor da cor do carro com o pé preto.
            p.Poly(Frame, 2.48f, 0.922f, 2.57f, 0.922f, 2.57f, 1.018f);
            p.Poly(c.Dark, 2.545f, 0.902f, 2.7f, 0.902f, 2.725f, 0.928f, 2.72f, 1.027f, 2.7f, 1.043f, 2.56f, 1.043f,
                2.545f, 1.027f);
            p.Poly(c.Base, 2.555f, 0.912f, 2.695f, 0.912f, 2.712f, 0.932f, 2.708f, 1.022f, 2.692f, 1.034f,
                2.565f, 1.034f, 2.555f, 1.022f);
            p.Line(c.Lighter, 2.57f, 1.026f, 2.69f, 1.026f);

            // Recortes das portas, as maçanetas pretas e a tampa redonda do tanque.
            p.Line(c.Darker, 1.27f, 1.368f, 0.93f, 0.977f);
            p.Line(c.Darker, 0.93f, 0.977f, 0.92f, 0.748f);
            p.Line(c.Darker, 0.92f, 0.748f, 0.96f, 0.657f);
            p.Line(c.Darker, 0.96f, 0.657f, 1.1f, 0.558f);
            p.Line(c.Darker, 1.1f, 0.558f, 1.2f, 0.448f);
            p.Line(c.Darker, 1.2f, 0.448f, 1.225f, 0.297f);
            p.Line(c.Darker, 1.225f, 0.29f, 2.86f, 0.29f);
            p.Line(c.Darker, 1.858f, 0.922f, 1.867f, 0.297f);
            p.Line(c.Darker, 2.89f, 0.922f, 2.905f, 0.698f);
            p.Line(c.Darker, 2.905f, 0.698f, 2.86f, 0.29f);
            p.Rect(Frame, 1.015f, 0.762f, 1.155f, 0.809f);
            p.Line(TrimLight, 1.025f, 0.805f, 1.145f, 0.805f);
            p.Rect(Frame, 1.97f, 0.75f, 2.105f, 0.797f);
            p.Line(TrimLight, 1.98f, 0.793f, 2.095f, 0.793f);
            p.Ellipse(c.Darker, 1.975f, 0.694f, 0.012f, 0.012f);
            p.Ellipse(c.Darker, 0.472f, 0.694f, 0.057f, 0.057f);
            p.Ellipse(c.Base, 0.472f, 0.694f, 0.05f, 0.05f);

            // Lanterna âmbar e vermelha.
            p.Poly(LampAmber, 0.058f, 0.852f, 0.15f, 0.852f, 0.152f, 0.797f, 0.056f, 0.797f);
            p.Poly(LampRed, 0.056f, 0.797f, 0.152f, 0.797f, 0.16f, 0.685f, 0.062f, 0.685f);
            p.Line(c.Dark, 0.06f, 0.685f, 0.16f, 0.685f);

            // Farol envolvente.
            p.Poly(c.Dark, 3.755f, 0.552f, 3.945f, 0.552f, 3.935f, 0.623f, 3.895f, 0.71f, 3.785f, 0.71f,
                3.758f, 0.683f);
            p.Poly(LampLens, 3.765f, 0.562f, 3.935f, 0.562f, 3.925f, 0.619f, 3.89f, 0.7f, 3.79f, 0.7f,
                3.768f, 0.677f);

            // Friso lateral escuro e a soleira.
            p.Rect(Trim, 1.17f, 0.512f, 3.05f, 0.565f);
            p.Line(TrimLight, 1.17f, 0.562f, 3.05f, 0.562f);
            p.Line(c.Darker, 1.866f, 0.512f, 1.866f, 0.565f);
            p.Line(c.Darker, 2.9f, 0.512f, 2.9f, 0.565f);
            p.Rect(c.Dark, 1.1f, 0.212f, 3.05f, 0.287f);
            p.Line(c.Base, 1.1f, 0.263f, 3.05f, 0.263f);

            // Frisos escuros dos para-choques da cor do carro.
            p.Line(c.Darker, 0f, 0.619f, 0.6f, 0.619f);
            p.Rect(Trim, 0f, 0.536f, 0.53f, 0.56f);
            p.Line(c.Dark, 0.02f, 0.467f, 0.48f, 0.467f);
            p.Line(c.Darker, 3.64f, 0.552f, 3.99f, 0.552f);
            p.Rect(Trim, 3.67f, 0.502f, 3.995f, 0.52f);
            p.Line(c.Dark, 3.67f, 0.427f, 3.965f, 0.427f);

            // Escapamento saindo embaixo da traseira.
            p.Rect(Pipe, 0.147f, 0.285f, 0.213f, 0.302f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.2875f, 0.365f, 0.345f);
            p.Ellipse(Well, front, 0.2875f, 0.365f, 0.345f);

            p.ClipToBody();
        }
    }
}
