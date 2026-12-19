using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Virtusão TSI: o Volkswagen Virtus sedã de 2023, feito no Brasil, já com a frente reestilizada. A
    /// forma foi traçada numa vista de lado sem perspectiva: porta-malas curto e alto com o lábio na
    /// tampa, teto descendo comprido em arco até ele, para-brisa deitado e o capô comprido caindo até o
    /// bico. Detalhes: lanterna em ponta com a seta vermelha e os filetes de LED, vigia na coluna
    /// traseira, quebra-vento fixo na porta de trás, coluna do meio preta, retrovisor da cor do carro,
    /// maçanetas com rebaixo, tampa do tanque, o vinco alto correndo de ponta a ponta e o vinco baixo nas
    /// portas, farol estreito com a faixa de LED, a entrada de ar preta com o farol de neblina e o filete
    /// cromado na frente, o refletor na moldura cromada e o difusor preto atrás, e as rodas diamantadas
    /// de cinco pares de raios, da vista de lado. Medidas: 2,65 m de entre-eixos e 1,47 m de altura;
    /// o comprimento ficou o do traçado, 4,39 m.
    /// </summary>
    internal static class VirtusaoTsiArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 BlackLight = new Color32(70, 72, 80, 255);
        private static readonly Color32 LampRed = new Color32(214, 40, 30, 255);
        private static readonly Color32 LampDarkRed = new Color32(120, 12, 18, 255);
        private static readonly Color32 LampClear = new Color32(214, 220, 226, 255);
        private static readonly Color32 LampLed = new Color32(240, 246, 250, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "virtusao_tsi",
                inspiration = "Volkswagen Virtus 1.0 TSI 2023 (sedã)",
                widthM = 1.75f,
                heightM = 1.47f,
                wheelbaseM = 2.651f,
                rearOverhangM = 0.952f,
                frontOverhangM = 0.785f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.VirtusFiveTwin
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,952
            float front = p.FrontAxleX; // 3,603
            float length = front + 0.785f;
            float px = p.Pixel;

            // Lataria: porta-malas curto e alto, teto descendo comprido em arco, para-brisa deitado e o
            // capô comprido caindo até o bico.
            p.Poly(c.Base,
                0.62f, 0.269f, 0.43f, 0.279f, 0.255f, 0.309f, 0.11f, 0.339f, 0.017f, 0.369f, 0.003f, 0.429f,
                0f, 0.508f, 0.01f, 0.598f, 0.042f, 0.648f, 0.08f, 0.738f, 0.088f, 0.798f, 0.075f, 0.864f,
                0.071f, 0.937f, 0.088f, 0.997f, 0.1f, 1.047f, 0.11f, 1.082f, 0.12f, 1.088f, 0.18f, 1.095f,
                0.24f, 1.099f, 0.3f, 1.109f, 0.36f, 1.123f, 0.42f, 1.134f, 0.48f, 1.145f, 0.54f, 1.163f,
                0.6f, 1.186f, 0.66f, 1.211f, 0.72f, 1.236f, 0.78f, 1.258f, 0.84f, 1.279f, 0.9f, 1.3f,
                0.96f, 1.325f, 1.02f, 1.343f, 1.08f, 1.364f, 1.14f, 1.385f, 1.2f, 1.4f, 1.26f, 1.418f,
                1.32f, 1.434f, 1.38f, 1.445f, 1.5f, 1.452f, 1.62f, 1.46f, 1.74f, 1.467f, 1.86f, 1.471f,
                1.98f, 1.471f, 2.1f, 1.467f, 2.22f, 1.46f, 2.34f, 1.449f, 2.46f, 1.435f, 2.52f, 1.425f,
                2.58f, 1.41f, 2.64f, 1.389f, 2.7f, 1.361f, 2.76f, 1.336f, 2.82f, 1.307f, 2.88f, 1.275f,
                2.94f, 1.247f, 3f, 1.215f, 3.06f, 1.183f, 3.12f, 1.148f, 3.18f, 1.116f, 3.24f, 1.081f,
                3.3f, 1.052f, 3.36f, 1.042f, 3.42f, 1.038f, 3.48f, 1.031f, 3.54f, 1.02f, 3.6f, 1.013f,
                3.66f, 1.003f, 3.72f, 0.992f, 3.78f, 0.981f, 3.84f, 0.967f, 3.9f, 0.953f, 3.96f, 0.939f,
                4.02f, 0.921f, 4.08f, 0.9f, 4.14f, 0.878f, 4.2f, 0.85f, 4.26f, 0.815f, 4.3f, 0.748f,
                4.32f, 0.698f, 4.36f, 0.658f, 4.385f, 0.598f, 4.388f, 0.449f, 4.385f, 0.299f, 4.34f, 0.254f,
                4.2f, 0.234f, 3.95f, 0.234f, 1f, 0.239f);
            p.SealBody();

            // Luz: faixa clara logo abaixo dos vidros e a parte de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.897f, length, 1.017f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.469f);
            p.TopLight(c.Lighter, 1.027f);

            // Vinco alto saindo da lanterna e correndo até o para-lama dianteiro.
            p.Line(c.Lighter, 0.47f, 0.992f, 2f, 0.972f);
            p.Line(c.Lighter, 2f, 0.972f, 2.67f, 0.922f);
            p.Line(c.Lighter, 2.67f, 0.922f, 3.35f, 0.832f);
            p.Line(c.Dark, 0.47f, 0.982f - px, 2f, 0.962f - px);
            p.Line(c.Dark, 2f, 0.962f - px, 2.67f, 0.912f - px);
            p.Line(c.Dark, 2.67f, 0.912f - px, 3.3f, 0.823f - px);

            // Moldura preta dos vidros: vigia na coluna, quebra-vento fixo e vidro da porta de trás,
            // coluna do meio e o vidro da porta da frente até o canto do retrovisor.
            p.Poly(Black, 0.875f, 1.137f, 1.183f, 1.326f, 1.383f, 1.374f, 1.733f, 1.391f, 2.07f, 1.391f,
                2.48f, 1.374f, 2.72f, 1.296f, 2.833f, 1.196f, 3f, 1.087f, 3.16f, 0.972f, 2.85f, 0.992f,
                2f, 1.032f, 1.22f, 1.072f);
            p.Poly(Glass, 0.93f, 1.13f, 1.195f, 1.296f, 1.21f, 1.087f);
            p.Poly(Glass, 1.25f, 1.085f, 1.24f, 1.311f, 1.37f, 1.348f, 1.37f, 1.08f);
            p.Poly(Glass, 1.4f, 1.079f, 1.4f, 1.354f, 1.74f, 1.368f, 1.93f, 1.368f, 1.945f, 1.045f);
            p.Poly(Glass, 2.1f, 1.039f, 2.1f, 1.331f, 2.13f, 1.366f, 2.48f, 1.353f, 2.7f, 1.286f,
                2.82f, 1.186f, 2.98f, 1.077f, 3.09f, 0.992f, 2.85f, 1.009f);
            p.Poly(GlassMid, 1.4f, 1.286f, 1.4f, 1.354f, 1.74f, 1.368f, 1.93f, 1.368f, 1.935f, 1.286f);
            p.Poly(GlassMid, 2.1f, 1.286f, 2.1f, 1.331f, 2.13f, 1.366f, 2.48f, 1.353f, 2.6f, 1.316f,
                2.65f, 1.286f);
            p.Poly(GlassLight, 1.55f, 1.047f, 1.65f, 1.356f, 1.7f, 1.356f, 1.6f, 1.047f);
            p.Poly(GlassLight, 2.3f, 1.027f, 2.42f, 1.351f, 2.47f, 1.351f, 2.35f, 1.025f);
            p.Poly(GlassMid, 2.46f, 1.428f, 2.58f, 1.403f, 2.7f, 1.354f, 2.82f, 1.3f, 2.94f, 1.24f,
                3.06f, 1.176f, 3.18f, 1.109f, 3.3f, 1.045f, 3.24f, 1.042f, 3.06f, 1.147f, 2.85f, 1.266f,
                2.6f, 1.386f); // para-brisa

            // Grade preta no pé do para-brisa com a palheta, e a emenda do capô até o farol.
            p.Poly(Black, 3.3f, 1.042f, 3.32f, 1.057f, 3.42f, 1.047f, 3.42f, 1.032f);
            p.Line(c.Darker, 3.42f, 1.017f, 3.9f, 0.907f);
            p.Line(c.Darker, 3.9f, 0.907f, 4.2f, 0.818f);

            // Retrovisor da cor do carro com a base preta e a seta embaixo.
            p.Poly(Black, 2.85f, 0.997f, 2.86f, 1.027f, 3.1f, 1.027f, 3.16f, 0.977f);
            p.Poly(c.Base, 2.825f, 1.064f, 2.835f, 1.027f, 3.01f, 1.022f, 3.025f, 1.047f, 3f, 1.107f,
                2.867f, 1.122f);
            p.Rect(c.Dark, 2.825f, 1.027f, 2.845f, 1.064f);
            p.Rect(c.Lighter, 2.87f, 1.117f - px, 2.99f, 1.117f);
            p.Rect(LampClear, 2.85f, 1.022f, 3f, 1.032f);

            // Recortes das portas: a de trás contornando a caixa de roda, a emenda do meio e a da frente.
            p.Line(c.Darker, 1.24f, 1.08f, 1.117f, 0.98f);
            p.Line(c.Darker, 1.117f, 0.98f, 1.1f, 0.93f);
            p.Line(c.Darker, 1.1f, 0.93f, 1.108f, 0.831f);
            p.Line(c.Darker, 1.108f, 0.831f, 1.158f, 0.731f);
            p.Line(c.Darker, 1.158f, 0.731f, 1.242f, 0.631f);
            p.Line(c.Darker, 1.242f, 0.631f, 1.317f, 0.548f);
            p.Line(c.Darker, 1.317f, 0.548f, 1.383f, 0.432f);
            p.Line(c.Darker, 1.383f, 0.432f, 1.442f, 0.344f);
            p.Rect(c.Darker, 1.442f, 0.329f, 3.125f, 0.329f + px);
            p.Line(c.Darker, 2.058f, 1.032f, 2.09f, 0.828f);
            p.Line(c.Darker, 2.09f, 0.828f, 2.1f, 0.329f);
            p.Line(c.Darker, 3.15f, 0.977f, 3.167f, 0.828f);
            p.Line(c.Darker, 3.167f, 0.828f, 3.167f, 0.598f);
            p.Line(c.Darker, 3.167f, 0.598f, 3.15f, 0.399f);
            p.Line(c.Darker, 3.15f, 0.399f, 3.125f, 0.329f);

            // Vinco baixo nas portas e a soleira.
            p.Line(c.Lighter, 1.4f, 0.469f, 3.14f, 0.469f);
            p.Rect(c.Dark, 1f, 0.289f, 3.25f, 0.289f + px);

            // Maçanetas com o rebaixo.
            p.Ellipse(c.Darker, 1.27f, 0.912f, 0.08f, 0.028f);
            p.Rect(c.Dark, 1.16f, 0.902f, 1.383f, 0.937f);
            p.Rect(c.Lighter, 1.16f, 0.937f - px, 1.383f, 0.937f);
            p.Ellipse(c.Darker, 2.24f, 0.857f, 0.08f, 0.028f);
            p.Rect(c.Dark, 2.125f, 0.847f, 2.35f, 0.882f);
            p.Rect(c.Lighter, 2.125f, 0.882f - px, 2.35f, 0.882f);

            // Tampa do tanque no para-lama traseiro.
            p.Rect(c.Darker, 0.8f, 0.857f, 1.03f, 0.997f);
            p.Rect(c.Base, 0.8f + px, 0.857f + px, 1.03f - px, 0.997f - px);
            p.Rect(c.Light, 0.8f + px, 0.927f, 1.03f - px, 0.997f - px);

            // Emenda do para-choque traseiro saindo da lanterna e a do para-lama dianteiro.
            p.Line(c.Darker, 0.358f, 0.798f, 0.433f, 0.723f);
            p.Line(c.Darker, 0.433f, 0.723f, 0.717f, 0.665f);
            p.Line(c.Darker, 3.77f, 0.665f, 3.92f, 0.798f);

            // Atrás: refletor na moldura cromada e o difusor preto embaixo.
            p.Poly(Black, 0.017f, 0.369f, 0.11f, 0.339f, 0.255f, 0.309f, 0.43f, 0.279f, 0.62f, 0.269f,
                0.62f, 0.299f, 0.4f, 0.309f, 0.22f, 0.344f, 0.1f, 0.374f, 0.02f, 0.389f);
            p.Poly(Chrome, 0.01f, 0.464f, 0.2f, 0.449f, 0.18f, 0.369f, 0.02f, 0.379f);
            p.Poly(LampDarkRed, 0.035f, 0.439f, 0.165f, 0.429f, 0.155f, 0.389f, 0.035f, 0.394f);

            // Na frente: entrada de ar preta com o farol de neblina e o filete cromado embaixo.
            p.Poly(Black, 4.233f, 0.565f, 4.39f, 0.543f, 4.39f, 0.291f, 4.133f, 0.291f, 4.117f, 0.366f,
                4.15f, 0.482f);
            p.Poly(Chrome, 4.15f, 0.324f, 4.39f, 0.329f, 4.39f, 0.304f, 4.14f, 0.304f);
            p.Ellipse(LampClear, 4.225f, 0.439f, 0.025f, 0.055f);
            p.Rect(BlackLight, 4.28f, 0.359f, 4.39f, 0.369f);
            p.Rect(BlackLight, 4.28f, 0.399f, 4.39f, 0.409f);

            // Caixas de roda justas no pneu, com a sombra da borda.
            p.Ellipse(c.Dark, rear + 0.01f, 0.3175f, 0.40f, 0.41f);
            p.Ellipse(Well, rear + 0.01f, 0.3175f, 0.375f, 0.385f);
            p.Ellipse(c.Dark, front, 0.3175f, 0.40f, 0.42f);
            p.Ellipse(Well, front, 0.3175f, 0.375f, 0.395f);

            // Lanterna em ponta com a seta vermelha e os filetes de LED.
            p.Poly(Black, 0.075f, 0.955f, 0.467f, 0.947f, 0.475f, 0.922f, 0.35f, 0.798f, 0.117f, 0.806f,
                0.083f, 0.847f);
            p.Poly(LampDarkRed, 0.09f, 0.937f, 0.3f, 0.932f, 0.24f, 0.828f, 0.12f, 0.823f, 0.095f, 0.852f);
            p.Poly(LampRed, 0.12f, 0.927f, 0.21f, 0.927f, 0.25f, 0.877f, 0.22f, 0.832f, 0.19f, 0.832f,
                0.21f, 0.877f, 0.185f, 0.902f, 0.12f, 0.902f);
            p.Rect(BlackLight, 0.33f, 0.902f, 0.43f, 0.909f);
            p.Rect(BlackLight, 0.32f, 0.885f, 0.41f, 0.892f);
            p.Rect(BlackLight, 0.31f, 0.868f, 0.39f, 0.875f);

            // Farol estreito com a faixa de LED em cima.
            p.Poly(Glass, 3.933f, 0.831f, 4.283f, 0.798f, 4.317f, 0.698f, 4.267f, 0.673f, 4.067f, 0.706f,
                3.95f, 0.798f);
            p.Poly(GlassMid, 4.1f, 0.768f, 4.25f, 0.758f, 4.26f, 0.708f, 4.1f, 0.723f);
            p.Line(LampLed, 3.933f, 0.826f, 4.283f, 0.793f);
            p.Line(LampLed, 4.283f, 0.793f, 4.31f, 0.718f);
            p.Ellipse(LampClear, 4.16f, 0.738f, 0.03f, 0.022f);

            p.ClipToBody();
        }
    }
}
