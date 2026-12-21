using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Santa Matildona 4.1: a Santa Matilde SM 4.1 de 1978, o cupê de fibra feito no Brasil com o seis-em-
    /// linha do Opala. A forma foi traçada numa vista de lado sem perspectiva: traseira curta e reta, teto
    /// descendo em fastback comprido, para-brisa inclinado e o capô comprido caindo até a frente baixa.
    /// Detalhes: a grade de aletas na coluna traseira, o vidro de trás de canto redondo, a coluna preta, o
    /// quebra-vento, os vidros com a moldura preta, o retrovisor quadrado, a maçaneta embutida, o vinco
    /// do ombro, a faixa preta de proteção de ponta a ponta, os para-choques pretos com o filete cromado,
    /// a lanterna âmbar e vermelha, o farol retangular, o escapamento e as rodas de liga de quinze raios
    /// finos com o miolo de cinco porcas. Medidas: 2,37 m de entre-eixos e 1,32 m de altura; o comprimento
    /// ficou o do traçado, 4,08 m.
    /// </summary>
    internal static class SantaMatildonaArt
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
        private static readonly Color32 LampLens = new Color32(214, 220, 222, 255);
        private static readonly Color32 LampRed = new Color32(150, 22, 28, 255);
        private static readonly Color32 LampAmber = new Color32(222, 128, 36, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "santa_matildona",
                inspiration = "Santa Matilde SM 4.1 1978 (cupê de fibra)",
                widthM = 1.71f,
                heightM = 1.32f,
                wheelbaseM = 2.37f,
                rearOverhangM = 0.941f,
                frontOverhangM = 0.769f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.SantaMatildeFifteen
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,941
            float front = p.FrontAxleX; // 3,311
            float length = front + 0.769f;
            float px = p.Pixel;

            // Lataria: traseira curta e reta, fastback comprido, para-brisa inclinado e o capô comprido até a
            // frente baixa; os para-choques e o escapamento entram no contorno.
            p.Poly(c.Base, 0.6f, 0.283f, 0.3f, 0.31f, 0.2f, 0.326f, 0.2f, 0.347f, 0.07f, 0.347f,
                0.06f, 0.364f, 0.07f, 0.38f, 0.09f, 0.38f, 0.07f, 0.434f, 0.05f, 0.466f, 0.01f, 0.468f, 0f, 0.504f, 0.005f, 0.541f, 0.03f, 0.547f,
                0.05f, 0.552f, 0.05f, 0.595f, 0.048f, 0.757f, 0.05f, 0.837f, 0.07f, 0.859f, 0.1f, 0.864f, 0.15f, 0.876f, 0.2f, 0.888f, 0.25f, 0.906f,
                0.3f, 0.93f, 0.35f, 0.948f, 0.4f, 0.971f, 0.45f, 0.994f, 0.5f, 1.02f, 0.55f, 1.036f, 0.6f, 1.055f, 0.65f, 1.073f, 0.7f, 1.096f,
                0.75f, 1.115f, 0.8f, 1.135f, 0.85f, 1.15f, 0.9f, 1.168f, 0.95f, 1.187f, 1f, 1.207f, 1.05f, 1.229f, 1.1f, 1.248f, 1.15f, 1.26f,
                1.2f, 1.27f, 1.25f, 1.282f, 1.3f, 1.29f, 1.35f, 1.297f, 1.4f, 1.305f, 1.45f, 1.309f, 1.5f, 1.312f, 1.55f, 1.317f, 1.65f, 1.32f,
                1.9f, 1.32f, 1.95f, 1.317f, 2.05f, 1.312f, 2.1f, 1.305f, 2.15f, 1.302f, 2.2f, 1.294f, 2.25f, 1.278f, 2.3f, 1.237f, 2.35f, 1.202f,
                2.4f, 1.172f, 2.45f, 1.138f, 2.5f, 1.104f, 2.55f, 1.073f, 2.6f, 1.036f, 2.65f, 1.001f, 2.7f, 0.972f, 2.75f, 0.956f, 2.8f, 0.941f,
                2.9f, 0.938f, 2.95f, 0.933f, 3f, 0.93f, 3.1f, 0.926f, 3.15f, 0.922f, 3.2f, 0.918f, 3.25f, 0.911f, 3.3f, 0.906f, 3.35f, 0.899f,
                3.4f, 0.891f, 3.45f, 0.884f, 3.5f, 0.876f, 3.55f, 0.865f, 3.6f, 0.854f, 3.65f, 0.843f, 3.7f, 0.831f, 3.75f, 0.816f, 3.8f, 0.801f,
                3.85f, 0.786f, 3.9f, 0.766f, 3.95f, 0.751f, 4f, 0.725f, 4.025f, 0.703f, 4.03f, 0.66f, 4.01f, 0.595f, 4f, 0.547f, 4.06f, 0.541f,
                4.08f, 0.52f, 4.08f, 0.477f, 4.06f, 0.466f, 4.025f, 0.466f, 4.02f, 0.434f, 4.02f, 0.347f, 4f, 0.326f, 3.87f, 0.299f, 3.7f, 0.293f,
                2.95f, 0.234f, 1.3f, 0.231f, 1.25f, 0.25f);
            p.SealBody();

            // Luz: acima do vinco do ombro mais claro, a parte de cima brilhando e a de baixo escurecendo.
            p.Rect(c.Light, 0f, 0.767f, length, 0.929f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.477f);
            p.TopLight(c.Lighter, 0.94f);

            // Vinco do ombro de ponta a ponta e a quina do rabo subindo pela coluna.
            p.Line(c.Lighter, 0.05f, 0.773f, 1.4f, 0.762f);
            p.Line(c.Lighter, 1.4f, 0.762f, 4f, 0.719f);
            p.Line(c.Dark, 0.05f, 0.773f - px, 1.4f, 0.762f - px);
            p.Line(c.Dark, 1.4f, 0.762f - px, 4f, 0.719f - px);
            p.Line(c.Lighter, 0.07f, 0.864f, 0.7f, 0.913f);
            p.Line(c.Lighter, 0.7f, 0.913f, 1f, 0.934f);
            p.Line(c.Lighter, 2.85f, 0.924f, 3.9f, 0.757f);

            // Escapamento e a saia preta atrás.
            p.Rect(ChromeDark, 0.07f, 0.347f, 0.2f, 0.38f);
            p.Rect(Chrome, 0.07f, 0.364f, 0.2f, 0.38f);
            p.Rect(Black, 0.3f, 0.283f, 0.6f, 0.326f);

            // Lanterna âmbar e vermelha na traseira.
            p.Rect(ChromeDark, 0.035f, 0.606f, 0.085f, 0.762f);
            p.Rect(LampAmber, 0.04f, 0.687f, 0.08f, 0.757f);
            p.Rect(LampRed, 0.04f, 0.611f, 0.08f, 0.683f);

            // Grade de aletas na coluna traseira.
            p.Poly(Black, 0.75f, 1.026f, 0.8f, 0.95f, 1f, 0.961f, 0.955f, 1.112f, 0.77f, 1.064f);
            p.Line(ChromeDark, 0.8f, 0.967f, 0.812f, 1.059f);
            p.Line(ChromeDark, 0.833f, 0.967f, 0.845f, 1.069f);
            p.Line(ChromeDark, 0.866f, 0.967f, 0.878f, 1.079f);
            p.Line(ChromeDark, 0.899f, 0.967f, 0.911f, 1.088f);
            p.Line(ChromeDark, 0.932f, 0.967f, 0.944f, 1.098f);
            p.Line(ChromeDark, 0.965f, 0.967f, 0.977f, 1.101f);

            // Vidros com a moldura preta: o de trás de canto redondo, a coluna preta, o da porta e o
            // quebra-vento.
            p.Poly(Black, 0.995f, 1.134f, 1.005f, 1.015f, 1.055f, 0.918f, 2.43f, 0.902f, 2.17f, 1.263f,
                1.8f, 1.263f, 1.5f, 1.252f, 1.25f, 1.225f, 1.05f, 1.182f);
            p.Poly(Glass, 1.02f, 1.134f, 1.03f, 1.02f, 1.075f, 0.938f, 1.43f, 0.927f, 1.43f, 1.209f,
                1.25f, 1.2f, 1.06f, 1.166f);
            p.Poly(GlassLight, 1.15f, 0.934f, 1.23f, 1.193f, 1.27f, 1.196f, 1.19f, 0.931f);
            p.Poly(Glass, 1.525f, 0.918f, 2.13f, 0.913f, 2.11f, 1.225f, 1.525f, 1.23f);
            p.Poly(GlassMid, 1.525f, 1.182f, 2.115f, 1.182f, 2.11f, 1.225f, 1.525f, 1.23f);
            p.Poly(GlassLight, 1.68f, 0.918f, 1.76f, 1.225f, 1.81f, 1.225f, 1.73f, 0.918f);
            p.Line(Chrome, 2.135f, 1.22f, 2.155f, 0.918f);
            p.Poly(Glass, 2.175f, 0.918f, 2.385f, 0.916f, 2.16f, 1.187f);
            p.Line(Chrome, 1.02f, 0.907f, 2.42f, 0.902f);

            // Para-brisa inclinado e o limpador.
            p.Poly(GlassMid, 2.17f, 1.295f, 2.25f, 1.278f, 2.3f, 1.237f, 2.35f, 1.202f, 2.4f, 1.172f, 2.45f, 1.138f, 2.5f, 1.104f, 2.55f, 1.073f, 2.6f, 1.036f,
                2.65f, 1.001f, 2.7f, 0.972f, 2.75f, 0.956f, 2.8f, 0.941f, 2.66f, 0.929f, 2.57f, 0.927f);
            p.Line(Black, 2.7f, 0.945f, 2.82f, 0.977f);

            // Retrovisor quadrado.
            p.Rect(ChromeDark, 2.27f, 0.864f, 2.37f, 0.88f);
            p.Line(ChromeDark, 2.31f, 0.929f, 2.33f, 0.88f);
            p.Rect(ChromeDark, 2.265f, 0.924f, 2.335f, 0.999f);
            p.Rect(Chrome, 2.272f, 0.931f, 2.328f, 0.991f);

            // Recorte da porta.
            p.Line(c.Darker, 1.505f, 0.907f, 1.485f, 0.832f);
            p.Line(c.Darker, 1.485f, 0.832f, 1.48f, 0.757f);
            p.Line(c.Darker, 1.48f, 0.757f, 1.49f, 0.595f);
            p.Line(c.Darker, 1.49f, 0.595f, 1.51f, 0.455f);
            p.Line(c.Darker, 1.51f, 0.455f, 1.55f, 0.358f);
            p.Line(c.Darker, 1.55f, 0.358f, 1.6f, 0.331f);
            p.Line(c.Darker, 1.6f, 0.331f, 2.58f, 0.326f);
            p.Line(c.Darker, 2.58f, 0.326f, 2.625f, 0.347f);
            p.Line(c.Darker, 2.625f, 0.347f, 2.645f, 0.434f);
            p.Line(c.Darker, 2.645f, 0.434f, 2.645f, 0.821f);
            p.Line(c.Darker, 2.645f, 0.821f, 2.62f, 0.875f);
            p.Line(c.Darker, 2.62f, 0.875f, 2.55f, 0.902f);

            // Maçaneta embutida com a moldura cromada.
            p.Rect(Chrome, 1.55f, 0.746f, 1.74f, 0.78f);
            p.Rect(Black, 1.56f, 0.753f, 1.73f, 0.773f);

            // Faixa preta de proteção na lateral.
            p.Rect(Black, 1.28f, 0.482f, 2.97f, 0.536f);

            // Caixas de roda com a borda do para-lama.
            p.Ellipse(c.Light, rear, 0.3215f, 0.372f, 0.40f);
            p.Ellipse(Well, rear, 0.3215f, 0.36f, 0.388f);
            p.Ellipse(c.Light, front, 0.3215f, 0.372f, 0.40f);
            p.Ellipse(Well, front, 0.3215f, 0.36f, 0.388f);

            // Farol retangular.
            p.Poly(ChromeDark, 3.93f, 0.565f, 3.96f, 0.654f, 4.03f, 0.662f, 4.02f, 0.565f);
            p.Poly(LampLens, 3.945f, 0.574f, 3.968f, 0.646f, 4.02f, 0.651f, 4.012f, 0.574f);

            // Para-choques pretos com o filete cromado em cima.
            p.Poly(Rubber, 0f, 0.504f, 0.005f, 0.536f, 0.58f, 0.536f, 0.595f, 0.504f, 0.58f, 0.468f,
                0.01f, 0.468f);
            p.Rect(Chrome, 0.03f, 0.536f, 0.58f, 0.547f);
            p.Poly(Rubber, 3.67f, 0.536f, 4.06f, 0.536f, 4.08f, 0.52f, 4.08f, 0.477f, 4.06f, 0.466f,
                3.7f, 0.466f);
            p.Rect(Chrome, 3.68f, 0.536f, 4.06f, 0.547f);
            p.Rect(Black, 3.97f, 0.347f, 4.02f, 0.434f);

            p.ClipToBody();
        }
    }
}
