using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Landauzão V8: o Ford Landau de 1976, o sedã de luxo de 4 portas feito no Brasil. A forma foi
    /// traçada numa vista de lado sem perspectiva: traseira comprida com a tampa do porta-malas quase
    /// reta, coluna traseira larga coberta de vinil preto com o "S" cromado, teto de vinil, para-brisa
    /// inclinado e o capô comprido até a frente reta. Detalhes: os vidros das quatro portas com as
    /// molduras cromadas e o quebra-vento, a coluna do meio de cromo duplo, as maçanetas com o miolo da
    /// chave, o pino da trava, o retrovisor cromado, o vinco claro da lateral, o friso cromado com o
    /// meio preto de ponta a ponta, a soleira escura, os arcos das rodas com o friso cromado, os
    /// para-choques cromados com a borracha preta na frente, o farol duplo de lado com a moldura, o
    /// enfeite do capô e as rodas com a calota cheia de aletas e o pneu de faixa branca. Medidas:
    /// 3,02 m de entre-eixos e 1,41 m de altura; o comprimento ficou o do traçado, 5,22 m.
    /// </summary>
    internal static class LandauzaoV8Art
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(196, 200, 208, 255);
        private static readonly Color32 ChromeLight = new Color32(236, 238, 242, 255);
        private static readonly Color32 ChromeDark = new Color32(104, 108, 116, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 Rubber = new Color32(34, 34, 38, 255);
        private static readonly Color32 Vinyl = new Color32(40, 42, 46, 255);
        private static readonly Color32 VinylLight = new Color32(66, 68, 74, 255);
        private static readonly Color32 LampLens = new Color32(222, 226, 222, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "landauzao_v8",
                inspiration = "Ford Landau 4.9 V8 1976 (4 portas)",
                widthM = 2.00f,
                heightM = 1.41f,
                wheelbaseM = 3.02f,
                rearOverhangM = 1.355f,
                frontOverhangM = 0.85f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.LandauFinCap
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 1,355
            float front = p.FrontAxleX; // 4,375
            float length = front + 0.85f;
            float px = p.Pixel;

            // Lataria: traseira comprida e reta, coluna larga até o teto, para-brisa inclinado e o capô
            // comprido até a frente reta; os para-choques e o enfeite do capô entram no contorno.
            p.Poly(c.Base, 0.95f, 0.377f, 0.22f, 0.382f, 0.2f, 0.386f, 0.06f, 0.386f, 0.02f, 0.423f,
                0f, 0.479f, 0f, 0.534f, 0.02f, 0.571f, 0.05f, 0.594f, 0.07f, 0.599f, 0.06f, 0.682f, 0.055f, 0.756f, 0.065f, 0.811f, 0.085f, 0.857f,
                0.11f, 0.889f, 0.15f, 0.901f, 0.2f, 0.913f, 0.3f, 0.929f, 0.4f, 0.946f, 0.5f, 0.959f, 0.6f, 0.967f, 0.7f, 0.975f, 0.8f, 0.979f,
                0.9f, 0.987f, 1f, 0.992f, 1.1f, 0.996f, 1.2f, 1.004f, 1.25f, 1.029f, 1.3f, 1.07f, 1.35f, 1.117f, 1.4f, 1.158f, 1.45f, 1.196f,
                1.5f, 1.233f, 1.55f, 1.271f, 1.6f, 1.316f, 1.65f, 1.349f, 1.7f, 1.362f, 1.8f, 1.379f, 1.9f, 1.387f, 2f, 1.395f, 2.15f, 1.404f,
                2.3f, 1.407f, 2.45f, 1.412f, 2.75f, 1.412f, 2.9f, 1.407f, 3f, 1.399f, 3.1f, 1.391f, 3.15f, 1.387f, 3.2f, 1.374f, 3.25f, 1.346f,
                3.3f, 1.312f, 3.35f, 1.279f, 3.4f, 1.25f, 3.45f, 1.213f, 3.5f, 1.179f, 3.55f, 1.142f, 3.6f, 1.104f, 3.65f, 1.067f, 3.7f, 1.042f,
                3.75f, 1.023f, 3.8f, 1.005f, 3.9f, 1f, 4.1f, 0.996f, 4.2f, 0.992f, 4.3f, 0.987f, 4.4f, 0.979f, 4.5f, 0.975f, 4.6f, 0.971f,
                4.7f, 0.962f, 4.8f, 0.954f, 4.9f, 0.947f, 4.925f, 0.945f, 4.928f, 0.991f, 4.948f, 0.991f, 4.95f, 0.943f, 5f, 0.929f, 5.05f, 0.917f,
                5.1f, 0.894f, 5.15f, 0.862f, 5.17f, 0.829f, 5.175f, 0.728f, 5.17f, 0.636f, 5.155f, 0.599f, 5.15f, 0.571f, 5.17f, 0.557f, 5.2f, 0.548f,
                5.225f, 0.525f, 5.225f, 0.479f, 5.2f, 0.451f, 5.17f, 0.423f, 5.14f, 0.386f, 5.11f, 0.363f, 5f, 0.359f, 4.95f, 0.34f, 4.75f, 0.34f,
                4f, 0.34f, 3.95f, 0.257f, 1.8f, 0.257f, 1.75f, 0.377f);
            p.SealBody();

            // Luz: a parte de cima mais clara e a de baixo do friso escurecendo.
            p.Rect(c.Light, 0f, 0.783f, length, 0.959f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.469f);
            p.TopLight(c.Lighter, 0.949f);

            // Vinco claro da lateral, da porta de trás até a frente.
            p.Line(c.Lighter, 1.62f, 0.774f, 5.12f, 0.774f);
            p.Line(c.Dark, 1.62f, 0.774f - px, 5.12f, 0.774f - px);

            // Soleira escura embaixo das portas.
            p.Rect(PlaceholderArt.Shade(c.Base, 0.62f), 1.75f, 0.257f, 3.97f, 0.354f);

            // Teto e coluna traseira de vinil preto, com o friso cromado embaixo.
            p.Poly(Vinyl, 1.18f, 0.991f, 1.2f, 1.004f, 1.25f, 1.029f, 1.3f, 1.07f, 1.35f, 1.117f,
                1.4f, 1.158f, 1.45f, 1.196f, 1.5f, 1.233f, 1.55f, 1.271f, 1.6f, 1.316f, 1.65f, 1.349f, 1.7f, 1.362f, 1.8f, 1.379f, 1.9f, 1.387f,
                2f, 1.395f, 2.15f, 1.404f, 2.3f, 1.407f, 2.45f, 1.412f, 2.75f, 1.412f, 2.9f, 1.407f, 3f, 1.399f, 3.1f, 1.391f, 3.15f, 1.387f,
                3.2f, 1.374f, 3.17f, 1.328f, 1.9f, 1.328f, 1.73f, 0.991f);
            p.Line(VinylLight, 1.66f, 1.356f, 3.18f, 1.379f);
            p.Rect(Chrome, 1.18f, 0.982f, 1.74f, 0.996f);
            p.Rect(ChromeLight, 1.18f, 0.989f, 1.74f, 0.996f);

            // "S" cromado da coluna traseira.
                        p.Line(Chrome, 1.635f, 1.051f, 1.655f, 1.058f);
            p.Line(Chrome, 1.655f, 1.058f, 1.668f, 1.074f);
            p.Line(Chrome, 1.668f, 1.074f, 1.675f, 1.097f);
            p.Line(Chrome, 1.675f, 1.097f, 1.683f, 1.12f);
            p.Line(Chrome, 1.683f, 1.12f, 1.695f, 1.148f);
            p.Line(Chrome, 1.695f, 1.148f, 1.71f, 1.176f);
            p.Line(Chrome, 1.71f, 1.176f, 1.728f, 1.197f);
            p.Line(Chrome, 1.728f, 1.197f, 1.748f, 1.21f);
            p.Line(Chrome, 1.748f, 1.21f, 1.765f, 1.213f);
            p.Line(ChromeDark, 1.635f, 1.04f, 1.655f, 1.047f);
            p.Line(ChromeDark, 1.655f, 1.047f, 1.668f, 1.063f);
            p.Line(ChromeDark, 1.668f, 1.063f, 1.675f, 1.086f);
            p.Line(ChromeDark, 1.675f, 1.086f, 1.683f, 1.109f);
            p.Line(ChromeDark, 1.683f, 1.109f, 1.695f, 1.137f);
            p.Line(ChromeDark, 1.695f, 1.137f, 1.71f, 1.165f);
            p.Line(ChromeDark, 1.71f, 1.165f, 1.728f, 1.186f);
            p.Line(ChromeDark, 1.728f, 1.186f, 1.748f, 1.199f);
            p.Line(ChromeDark, 1.748f, 1.199f, 1.765f, 1.202f);
            p.Ellipse(Chrome, 1.636f, 1.051f, 0.014f, 0.013f);
            p.Ellipse(Chrome, 1.765f, 1.213f, 0.014f, 0.013f);
            p.Ellipse(ChromeDark, 1.682f, 1.117f, 0.019f, 0.018f);
            p.Ellipse(ChromeLight, 1.682f, 1.117f, 0.012f, 0.011f);

            // Vidro da porta de trás com a moldura cromada.
            p.Poly(Chrome, 1.73f, 0.991f, 1.91f, 1.319f, 2.555f, 1.319f, 2.555f, 0.991f);
            p.Poly(Glass, 1.795f, 1.003f, 1.965f, 1.271f, 2.51f, 1.271f, 2.51f, 1.003f);
            p.Poly(GlassMid, 1.94f, 1.231f, 1.965f, 1.271f, 2.51f, 1.271f, 2.51f, 1.231f);
            p.Poly(GlassLight, 2.02f, 1.005f, 2.12f, 1.268f, 2.17f, 1.268f, 2.07f, 1.005f);

            // Vidro da porta da frente com a moldura, o quebra-vento e a coluna do meio de cromo duplo.
            p.Poly(Chrome, 2.56f, 0.991f, 2.56f, 1.321f, 3.05f, 1.321f, 3.16f, 1.296f, 3.545f, 0.991f);
            p.Poly(Glass, 2.6f, 1.003f, 2.6f, 1.291f, 3.04f, 1.291f, 3.125f, 1.271f, 3.49f, 1.003f);
            p.Poly(GlassMid, 2.6f, 1.25f, 2.6f, 1.291f, 3.04f, 1.291f, 3.125f, 1.271f, 3.15f, 1.25f);
            p.Poly(GlassLight, 2.74f, 1.005f, 2.84f, 1.288f, 2.89f, 1.288f, 2.79f, 1.005f);
            p.Rect(Chrome, 3.1f, 1.003f, 3.125f, 1.277f);
            p.Rect(Black, 2.553f, 0.996f, 2.562f, 1.319f);
            p.Rect(ChromeLight, 2.52f, 0.996f, 2.53f, 1.314f);
            p.Rect(ChromeLight, 2.572f, 0.996f, 2.582f, 1.314f);

            // Calha cromada do teto.
            p.Rect(Chrome, 1.9f, 1.323f, 3.14f, 1.333f);

            // Para-brisa inclinado, a coluna cromada, o friso do torpedo e o limpador.
            p.Poly(GlassMid, 3.175f, 1.346f, 3.2f, 1.374f, 3.25f, 1.346f, 3.35f, 1.279f, 3.45f, 1.213f,
                3.55f, 1.142f, 3.65f, 1.067f, 3.7f, 1.042f, 3.76f, 1.019f, 3.62f, 0.997f, 3.555f, 0.997f);
            p.Poly(GlassLight, 3.3f, 1.273f, 3.36f, 1.273f, 3.52f, 1.116f, 3.46f, 1.116f);
            p.Line(Chrome, 3.165f, 1.328f, 3.545f, 0.991f);
            p.Line(Chrome, 3.18f, 1.328f, 3.56f, 0.991f);
            p.Line(Chrome, 3.53f, 0.991f, 3.8f, 1.002f);
            p.Line(Black, 3.66f, 1f, 3.8f, 1.028f);

            // Retrovisor cromado no canto da janela.
            p.Line(Chrome, 3.08f, 1.019f, 3.17f, 0.961f);
            p.Rect(Chrome, 3.13f, 0.949f, 3.24f, 0.963f);
            p.Rect(ChromeDark, 3.025f, 0.991f, 3.08f, 1.069f);
            p.Rect(Chrome, 3.03f, 0.997f, 3.073f, 1.063f);

            // Recortes das portas.
                        p.Line(c.Darker, 1.64f, 0.986f, 1.635f, 0.866f);
            p.Line(c.Darker, 1.635f, 0.866f, 1.64f, 0.756f);
            p.Line(c.Darker, 1.64f, 0.756f, 1.665f, 0.645f);
            p.Line(c.Darker, 1.665f, 0.645f, 1.71f, 0.534f);
            p.Line(c.Darker, 1.71f, 0.534f, 1.76f, 0.442f);
            p.Line(c.Darker, 1.76f, 0.442f, 1.79f, 0.377f);
            p.Line(c.Darker, 1.79f, 0.377f, 1.82f, 0.354f);
            p.Line(c.Darker, 2.585f, 0.986f, 2.585f, 0.377f);
            p.Line(c.Darker, 2.585f, 0.377f, 2.56f, 0.351f);
            p.Line(c.Darker, 3.53f, 0.986f, 3.565f, 0.913f);
            p.Line(c.Darker, 3.565f, 0.913f, 3.57f, 0.377f);
            p.Line(c.Darker, 3.57f, 0.377f, 3.53f, 0.347f);
                        p.Line(c.Darker, 1.82f, 0.354f, 2.56f, 0.351f);
            p.Line(c.Darker, 2.56f, 0.351f, 2.61f, 0.351f);
            p.Line(c.Darker, 2.61f, 0.351f, 3.53f, 0.347f);

            // Maçanetas cromadas com o miolo da chave e o pino da trava.
            p.Rect(Chrome, 1.69f, 0.894f, 1.86f, 0.917f);
            p.Rect(ChromeDark, 1.7f, 0.894f, 1.85f, 0.9f);
            p.Ellipse(Chrome, 1.695f, 0.882f, 0.016f, 0.015f);
            p.Ellipse(ChromeDark, 1.695f, 0.882f, 0.008f, 0.008f);
            p.Rect(Chrome, 2.62f, 0.894f, 2.83f, 0.917f);
            p.Rect(ChromeDark, 2.63f, 0.894f, 2.82f, 0.9f);
            p.Ellipse(Chrome, 2.645f, 0.882f, 0.016f, 0.015f);
            p.Ellipse(ChromeDark, 2.645f, 0.882f, 0.008f, 0.008f);
            p.Ellipse(Chrome, 2.665f, 0.835f, 0.012f, 0.011f);

            // Friso cromado com o meio preto de ponta a ponta.
            p.Poly(Black, 0.2f, 0.516f, 0.3f, 0.511f, 0.6f, 0.494f, 0.9f, 0.478f, 1.3f, 0.468f,
                1.9f, 0.461f, 2.3f, 0.456f, 3f, 0.453f, 3.8f, 0.448f, 4.4f, 0.448f, 4.85f, 0.451f, 4.98f, 0.454f, 4.98f, 0.431f, 4.85f, 0.429f,
                4.4f, 0.426f, 3.8f, 0.426f, 3f, 0.431f, 2.3f, 0.434f, 1.9f, 0.439f, 1.3f, 0.446f, 0.9f, 0.455f, 0.6f, 0.472f, 0.3f, 0.489f,
                0.2f, 0.494f);
                        p.Line(Chrome, 0.2f, 0.526f, 0.3f, 0.52f);
            p.Line(Chrome, 0.3f, 0.52f, 0.6f, 0.504f);
            p.Line(Chrome, 0.6f, 0.504f, 0.9f, 0.487f);
            p.Line(Chrome, 0.9f, 0.487f, 1.3f, 0.478f);
            p.Line(Chrome, 1.3f, 0.478f, 1.9f, 0.47f);
            p.Line(Chrome, 1.9f, 0.47f, 2.3f, 0.466f);
            p.Line(Chrome, 2.3f, 0.466f, 3f, 0.462f);
            p.Line(Chrome, 3f, 0.462f, 3.8f, 0.457f);
            p.Line(Chrome, 3.8f, 0.457f, 4.4f, 0.457f);
            p.Line(Chrome, 4.4f, 0.457f, 4.85f, 0.46f);
            p.Line(Chrome, 4.85f, 0.46f, 4.98f, 0.463f);
                        p.Line(ChromeDark, 0.2f, 0.489f, 0.3f, 0.483f);
            p.Line(ChromeDark, 0.3f, 0.483f, 0.6f, 0.467f);
            p.Line(ChromeDark, 0.6f, 0.467f, 0.9f, 0.45f);
            p.Line(ChromeDark, 0.9f, 0.45f, 1.3f, 0.441f);
            p.Line(ChromeDark, 1.3f, 0.441f, 1.9f, 0.433f);
            p.Line(ChromeDark, 1.9f, 0.433f, 2.3f, 0.429f);
            p.Line(ChromeDark, 2.3f, 0.429f, 3f, 0.425f);
            p.Line(ChromeDark, 3f, 0.425f, 3.8f, 0.42f);
            p.Line(ChromeDark, 3.8f, 0.42f, 4.4f, 0.42f);
            p.Line(ChromeDark, 4.4f, 0.42f, 4.85f, 0.423f);
            p.Line(ChromeDark, 4.85f, 0.423f, 4.98f, 0.426f);

            // Beirada cromada da traseira.
                        p.Line(Chrome, 0.075f, 0.603f, 0.066f, 0.682f);
            p.Line(Chrome, 0.066f, 0.682f, 0.062f, 0.756f);
            p.Line(Chrome, 0.062f, 0.756f, 0.072f, 0.811f);
            p.Line(Chrome, 0.072f, 0.811f, 0.09f, 0.853f);
            p.Line(Chrome, 0.09f, 0.853f, 0.115f, 0.883f);

            // Caixas de roda com o friso cromado do arco.
            p.Ellipse(Chrome, rear, 0.341f, 0.435f, 0.383f);
            p.Ellipse(Well, rear, 0.341f, 0.42f, 0.369f);
            p.Ellipse(Chrome, front, 0.341f, 0.435f, 0.397f);
            p.Ellipse(Well, front, 0.341f, 0.42f, 0.383f);

            // Farol de lado com a moldura cromada.
            p.Poly(ChromeDark, 5.095f, 0.843f, 5.15f, 0.857f, 5.175f, 0.829f, 5.175f, 0.603f, 5.105f, 0.597f,
                5.088f, 0.682f);
            p.Poly(Chrome, 5.105f, 0.834f, 5.15f, 0.845f, 5.165f, 0.82f, 5.165f, 0.612f, 5.112f, 0.608f,
                5.098f, 0.682f);
            p.Rect(LampLens, 5.128f, 0.631f, 5.168f, 0.82f);

            // Enfeite do capô.
            p.Rect(Chrome, 4.93f, 0.945f, 4.948f, 0.991f);

            // Para-choques cromados; a borracha preta no da frente.
            p.Poly(Chrome, 0f, 0.479f, 0.02f, 0.571f, 0.05f, 0.594f, 0.16f, 0.594f, 0.2f, 0.571f,
                0.215f, 0.451f, 0.2f, 0.391f, 0.06f, 0.386f, 0.02f, 0.423f);
            p.Rect(ChromeLight, 0.04f, 0.557f, 0.17f, 0.58f);
            p.Rect(ChromeDark, 0.03f, 0.386f, 0.2f, 0.423f);
            p.Poly(Chrome, 4.985f, 0.552f, 5.17f, 0.557f, 5.2f, 0.548f, 5.225f, 0.525f, 5.225f, 0.479f,
                5.2f, 0.451f, 5.14f, 0.386f, 5.11f, 0.363f, 5f, 0.363f, 4.975f, 0.405f);
            p.Rect(ChromeLight, 5f, 0.529f, 5.17f, 0.548f);
            p.Rect(Rubber, 5.1f, 0.492f, 5.225f, 0.516f);
            p.Rect(ChromeDark, 4.98f, 0.368f, 5.12f, 0.405f);

            p.ClipToBody();
        }
    }
}
