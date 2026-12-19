using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Corcelão GT: o Ford Corcel GT cupê de 1973, feito no Brasil. A forma foi traçada numa vista de
    /// lado sem perspectiva: porta-malas comprido e reto, coluna traseira inclinada, teto reto,
    /// para-brisa deitado e o capô comprido até o bico reto. Detalhes: o vinco na linha da cintura, o
    /// vidro lateral traseiro, a coluna do meio cromada, a janela da porta com o quebra-vento, a
    /// maçaneta, a fechadura e o retrovisor cromados, os para-lamas com a borda saltada nas caixas de
    /// roda, a lanterna na quina, os para-choques cromados de lâmina com as pontas grossas e as rodas
    /// esportivas de quatro raios, da vista de lado. A faixa preta lateral do GT, que corre na cintura e
    /// desce em gancho no para-lama da frente com as letras GT, segue as fotos do GT 1973 (a imagem foi
    /// pedida sem adesivos). Medidas: 2,438 m de entre-eixos, 1,36 m de altura e 4,27 m de comprimento.
    /// </summary>
    internal static class CorcelaoGtArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 238, 242, 255);
        private static readonly Color32 ChromeDark = new Color32(104, 108, 116, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 Stripe = new Color32(20, 20, 24, 255);
        private static readonly Color32 LampRed = new Color32(150, 22, 28, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "corcelao_gt",
                inspiration = "Ford Corcel GT 1.4 1973 (cupê)",
                widthM = 1.61f,
                heightM = 1.36f,
                wheelbaseM = 2.438f,
                rearOverhangM = 1.015f,
                frontOverhangM = 0.817f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.CorcelGtFourSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 1,015
            float front = p.FrontAxleX; // 3,453
            float length = front + 0.817f;
            float px = p.Pixel;

            // Lataria: porta-malas comprido e reto, coluna traseira inclinada, teto reto, para-brisa deitado e
            // o capô comprido até o bico reto; os para-choques entram no contorno.
            p.Poly(c.Base,
                0.6f, 0.298f, 0.35f, 0.341f, 0.2f, 0.358f, 0.1f, 0.397f, 0.1f, 0.424f, 0.008f, 0.436f,
                0.004f, 0.525f, 0.008f, 0.579f, 0.055f, 0.584f, 0.073f, 0.614f, 0.066f, 0.643f, 0.062f, 0.673f,
                0.07f, 0.703f, 0.073f, 0.732f, 0.073f, 0.762f, 0.088f, 0.791f, 0.11f, 0.821f, 0.147f, 0.85f,
                0.246f, 0.88f, 0.36f, 0.898f, 0.48f, 0.919f, 0.6f, 0.937f, 0.66f, 0.963f, 0.72f, 0.999f,
                0.78f, 1.028f, 0.84f, 1.064f, 0.9f, 1.1f, 0.96f, 1.132f, 1.02f, 1.165f, 1.08f, 1.201f,
                1.14f, 1.23f, 1.2f, 1.27f, 1.26f, 1.295f, 1.32f, 1.314f, 1.38f, 1.325f, 1.5f, 1.338f,
                1.62f, 1.346f, 1.74f, 1.353f, 1.86f, 1.357f, 1.98f, 1.36f, 2.16f, 1.36f, 2.28f, 1.353f,
                2.4f, 1.342f, 2.46f, 1.331f, 2.52f, 1.314f, 2.58f, 1.266f, 2.64f, 1.223f, 2.7f, 1.176f,
                2.76f, 1.129f, 2.82f, 1.086f, 2.88f, 1.043f, 2.94f, 1.003f, 3f, 0.969f, 3.06f, 0.945f,
                3.12f, 0.941f, 3.24f, 0.93f, 3.36f, 0.923f, 3.48f, 0.915f, 3.6f, 0.905f, 3.72f, 0.894f,
                3.84f, 0.88f, 3.96f, 0.861f, 4.02f, 0.85f, 4.08f, 0.837f, 4.14f, 0.807f, 4.18f, 0.791f,
                4.205f, 0.762f, 4.197f, 0.732f, 4.194f, 0.703f, 4.186f, 0.673f, 4.179f, 0.643f, 4.172f, 0.614f,
                4.183f, 0.587f, 4.275f, 0.584f, 4.275f, 0.42f, 4.14f, 0.407f, 4.14f, 0.325f, 4.09f, 0.325f,
                4.09f, 0.367f, 4f, 0.318f, 3.85f, 0.289f, 3.75f, 0.269f, 3f, 0.236f, 1.4f, 0.236f,
                1.3f, 0.279f);
            p.SealBody();

            // Luz: faixa clara no ombro, abaixo do vinco, e a parte de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.703f, length, 0.841f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.456f);
            p.TopLight(c.Lighter, 0.88f);

            // Vinco da cintura de ponta a ponta.
            p.Line(c.Lighter, 0.1f, 0.833f, 1.2f, 0.85f);
            p.Line(c.Lighter, 1.2f, 0.85f, 3f, 0.855f);
            p.Line(c.Lighter, 3f, 0.855f, 4.18f, 0.801f);

            // Faixa preta do GT: corre na cintura e desce em gancho no para-lama da frente, com o filete
            // fino por fora e as letras GT.
            p.Poly(Stripe, 0.14f, 0.86f, 0.4f, 0.875f, 1.2f, 0.893f, 3f, 0.9f, 4.11f, 0.862f,
                4.13f, 0.85f, 4.14f, 0.604f, 4.12f, 0.589f, 4.04f, 0.589f, 4.02f, 0.604f, 4.02f, 0.801f,
                3f, 0.836f, 1.2f, 0.829f, 0.4f, 0.811f, 0.14f, 0.801f, 0.12f, 0.831f);
            p.Line(Stripe, 0.14f, 0.786f, 0.4f, 0.796f);
            p.Line(Stripe, 0.4f, 0.796f, 1.2f, 0.814f);
            p.Line(Stripe, 1.2f, 0.814f, 3f, 0.821f);
            p.Line(Stripe, 3f, 0.821f, 4f, 0.787f);
            p.Line(Stripe, 4f, 0.787f, 4f, 0.574f);
            p.Line(Stripe, 4f, 0.574f, 4.15f, 0.574f);
            p.Rect(c.Lighter, 4.045f, 0.624f, 4.06f, 0.668f);
            p.Rect(c.Lighter, 4.045f, 0.624f, 4.075f, 0.632f);
            p.Rect(c.Lighter, 4.045f, 0.66f, 4.075f, 0.668f);
            p.Rect(c.Lighter, 4.068f, 0.624f, 4.075f, 0.643f);
            p.Rect(c.Lighter, 4.085f, 0.66f, 4.12f, 0.668f);
            p.Rect(c.Lighter, 4.098f, 0.624f, 4.107f, 0.668f);

            // Vidro traseiro visto de lado acompanhando a coluna.
            p.Poly(GlassMid, 0.74f, 0.993f, 0.96f, 1.117f, 1.2f, 1.255f, 1.24f, 1.257f, 1f, 1.117f,
                0.78f, 0.988f);

            // Vidro lateral traseiro com a moldura cromada e a coluna do meio cromada.
            p.Poly(Chrome, 1.225f, 0.949f, 1.54f, 1.25f, 1.855f, 1.255f, 1.855f, 0.939f);
            p.Poly(Glass, 1.26f, 0.961f, 1.55f, 1.235f, 1.835f, 1.239f, 1.835f, 0.955f);
            p.Poly(GlassMid, 1.5f, 1.191f, 1.55f, 1.235f, 1.835f, 1.239f, 1.835f, 1.191f);
            p.Poly(GlassLight, 1.52f, 0.961f, 1.62f, 1.237f, 1.67f, 1.237f, 1.57f, 0.961f);
            p.Rect(Chrome, 1.84f, 0.934f, 1.91f, 1.26f);
            p.Rect(ChromeLight, 1.85f, 0.934f, 1.86f, 1.26f);

            // Janela da porta com a moldura cromada, o quebra-vento e a ponta descendo pela coluna.
            p.Poly(Chrome, 1.91f, 0.934f, 1.91f, 1.243f, 2.56f, 1.243f, 2.94f, 0.934f);
            p.Poly(Glass, 1.925f, 0.947f, 1.925f, 1.227f, 2.555f, 1.227f, 2.905f, 0.947f);
            p.Poly(GlassMid, 1.925f, 1.186f, 1.925f, 1.227f, 2.555f, 1.227f, 2.605f, 1.186f);
            p.Poly(GlassLight, 2.1f, 0.949f, 2.2f, 1.225f, 2.25f, 1.225f, 2.15f, 0.949f);
            p.Line(Chrome, 2.575f, 1.227f, 2.575f, 0.947f);

            // Para-brisa deitado e o limpador.
            p.Poly(GlassMid, 2.6f, 1.26f, 2.64f, 1.223f, 2.88f, 1.043f, 3.05f, 0.951f, 3f, 0.949f,
                2.83f, 1.043f, 2.61f, 1.215f, 2.58f, 1.245f);
            p.Line(Chrome, 2.59f, 1.23f, 2.99f, 0.949f);
            p.Line(Chrome, 2.967f, 1.028f, 3.058f, 0.974f);

            // Retrovisor cromado de braço na porta.
            p.Rect(Chrome, 2.57f, 0.919f, 2.65f, 0.934f);
            p.Line(Chrome, 2.53f, 0.988f, 2.6f, 0.934f);
            p.Rect(ChromeDark, 2.488f, 0.961f, 2.532f, 1.03f);
            p.Rect(Chrome, 2.494f, 0.967f, 2.526f, 1.024f);

            // Recortes da porta.
            p.Line(c.Darker, 1.875f, 0.924f, 1.875f, 0.448f);
            p.Rect(c.Darker, 1.875f, 0.448f, 2.99f, 0.448f + px);
            p.Line(c.Darker, 2.99f, 0.448f, 3.033f, 0.703f);
            p.Line(c.Darker, 3.033f, 0.703f, 3.02f, 0.841f);
            p.Line(c.Darker, 3.02f, 0.841f, 2.975f, 0.929f);

            // Maçaneta e fechadura cromadas.
            p.Rect(Chrome, 1.9f, 0.786f, 2.09f, 0.806f);
            p.Rect(ChromeLight, 1.91f, 0.799f, 2.08f, 0.806f);
            p.Ellipse(Chrome, 1.928f, 0.693f, 0.014f, 0.014f);

            // Caixas de roda com a borda do para-lama saltada.
            p.Ellipse(c.Light, rear, 0.2945f, 0.36f, 0.36f);
            p.Ellipse(c.Dark, rear, 0.2945f, 0.345f, 0.345f);
            p.Ellipse(Well, rear, 0.2945f, 0.325f, 0.325f);
            p.Ellipse(c.Light, front, 0.2945f, 0.385f, 0.37f);
            p.Ellipse(c.Dark, front, 0.2945f, 0.37f, 0.355f);
            p.Ellipse(Well, front, 0.2945f, 0.35f, 0.335f);

            // Lanterna na quina traseira.
            p.Poly(LampRed, 0.058f, 0.604f, 0.078f, 0.609f, 0.082f, 0.703f, 0.064f, 0.703f);

            // Para-choques cromados de lâmina com as pontas grossas.
            p.Poly(Chrome, 0.008f, 0.436f, 0.1f, 0.424f, 0.1f, 0.473f, 0.35f, 0.481f, 0.36f, 0.505f,
                0.35f, 0.53f, 0.1f, 0.538f, 0.1f, 0.579f, 0.008f, 0.579f);
            p.Rect(ChromeLight, 0.1f, 0.51f, 0.35f, 0.525f);
            p.Rect(ChromeDark, 0.1f, 0.481f, 0.35f, 0.489f);
            p.Rect(ChromeDark, 0.008f, 0.436f, 0.03f, 0.579f);
            p.Poly(Chrome, 4.275f, 0.42f, 4.183f, 0.427f, 4.183f, 0.459f, 3.945f, 0.466f, 3.933f, 0.486f,
                3.945f, 0.51f, 4.183f, 0.515f, 4.183f, 0.587f, 4.275f, 0.584f);
            p.Rect(ChromeLight, 3.95f, 0.496f, 4.183f, 0.508f);
            p.Rect(ChromeDark, 3.95f, 0.466f, 4.183f, 0.474f);
            p.Rect(ChromeDark, 4.255f, 0.42f, 4.275f, 0.584f);
            p.Rect(Black, 4.09f, 0.325f, 4.14f, 0.407f);

            p.ClipToBody();
        }
    }
}
