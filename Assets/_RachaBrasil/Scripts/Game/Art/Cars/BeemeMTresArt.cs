using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Bêeme M-Três: o BMW M3 Competition sedã de 2022 (G80), vendido no Brasil. A forma foi traçada
    /// numa vista de lado sem perspectiva: porta-malas curto com o aerofólio de fibra de carbono, teto
    /// em arco comprido com a calha de carbono, para-brisa deitado e o capô comprido e reto até o bico
    /// baixo. Detalhes: lanterna em L, difusor preto com as aletas, tampa do tanque, vidro da coluna
    /// com a dobra na ponta, coluna do meio preta, retrovisor preto, maçanetas embutidas, a entrada de
    /// ar preta no para-lama dianteiro, farol escuro com os filetes azuis, a saia preta, o lábio preto
    /// embaixo do bico e as rodas de raios em Y diamantadas, da vista de lado. Medidas: 2,86 m de
    /// entre-eixos e 1,43 m de altura; o comprimento ficou o do traçado, 4,58 m.
    /// </summary>
    internal static class BeemeMTresArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 Carbon = new Color32(40, 42, 46, 255);
        private static readonly Color32 BlackLight = new Color32(70, 72, 80, 255);
        private static readonly Color32 LampRed = new Color32(214, 36, 36, 255);
        private static readonly Color32 LampDark = new Color32(60, 24, 28, 255);
        private static readonly Color32 LampBlue = new Color32(70, 130, 230, 255);
        private static readonly Color32 LampLed = new Color32(230, 238, 246, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "beeme_m_tres",
                inspiration = "BMW M3 Competition 2022 (G80, sedã)",
                widthM = 1.90f,
                heightM = 1.43f,
                wheelbaseM = 2.857f,
                rearOverhangM = 0.974f,
                frontOverhangM = 0.746f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.M3YSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,974
            float front = p.FrontAxleX; // 3,831
            float length = front + 0.746f;
            float px = p.Pixel;

            // Lataria: porta-malas curto, teto em arco comprido, para-brisa deitado e o capô comprido
            // até o bico baixo.
            p.Poly(c.Base,
                0f, 0.45f, 0.012f, 0.543f, 0.025f, 0.575f, 0.05f, 0.61f, 0.083f, 0.65f, 0.105f, 0.7f,
                0.125f, 0.783f, 0.11f, 0.85f, 0.105f, 0.93f, 0.108f, 1f, 0.125f, 1.03f, 0.2f, 1.035f,
                0.3f, 1.05f, 0.4f, 1.06f, 0.48f, 1.069f, 0.54f, 1.077f, 0.6f, 1.105f, 0.66f, 1.133f,
                0.72f, 1.161f, 0.78f, 1.189f, 0.84f, 1.217f, 0.9f, 1.245f, 0.96f, 1.269f, 1.02f, 1.293f,
                1.08f, 1.317f, 1.14f, 1.337f, 1.2f, 1.357f, 1.26f, 1.38f, 1.38f, 1.4f, 1.5f, 1.409f,
                1.62f, 1.421f, 1.74f, 1.425f, 1.98f, 1.425f, 2.1f, 1.421f, 2.22f, 1.413f, 2.34f, 1.401f,
                2.46f, 1.381f, 2.52f, 1.361f, 2.58f, 1.345f, 2.64f, 1.313f, 2.7f, 1.281f, 2.76f, 1.249f,
                2.82f, 1.213f, 2.88f, 1.181f, 2.94f, 1.145f, 3f, 1.109f, 3.06f, 1.069f, 3.12f, 1.029f,
                3.18f, 1.006f, 3.3f, 0.998f, 3.42f, 0.99f, 3.54f, 0.982f, 3.66f, 0.974f, 3.78f, 0.962f,
                3.9f, 0.946f, 4.02f, 0.93f, 4.14f, 0.902f, 4.26f, 0.866f, 4.32f, 0.838f, 4.38f, 0.814f,
                4.44f, 0.786f, 4.5f, 0.75f, 4.55f, 0.7f, 4.575f, 0.667f, 4.577f, 0.54f, 4.575f, 0.467f,
                4.55f, 0.383f, 4.575f, 0.25f, 4.51f, 0.19f, 4.44f, 0.16f, 4.2f, 0.17f, 3.4f, 0.2f,
                1.3f, 0.2f, 0.55f, 0.21f, 0.252f, 0.223f, 0.188f, 0.255f, 0.044f, 0.287f);
            p.SealBody();

            // Luz: faixa clara abaixo dos vidros, a parte de baixo escurecendo e o vinco sob os vidros.
            p.Rect(c.Light, 0f, 0.86f, length, 0.97f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.55f);
            p.TopLight(c.Lighter, 0.98f);
            p.Line(c.Lighter, 0.6f, 0.95f, 3.1f, 0.91f);

            // Calha de fibra de carbono no teto.
            p.Poly(Carbon, 1.26f, 1.38f, 1.38f, 1.4f, 1.5f, 1.409f, 1.62f, 1.421f, 1.74f, 1.425f,
                1.98f, 1.425f, 2.1f, 1.421f, 2.22f, 1.413f, 2.34f, 1.401f, 2.46f, 1.381f, 2.58f, 1.345f,
                2.58f, 1.325f, 2.46f, 1.361f, 2.22f, 1.393f, 1.98f, 1.405f, 1.62f, 1.401f, 1.38f, 1.38f,
                1.26f, 1.36f);

            // Vidro traseiro, visto de lado como uma faixa na coluna.
            p.Poly(Glass, 0.53f, 1.075f, 0.66f, 1.133f, 0.78f, 1.189f, 0.95f, 1.262f, 0.95f, 1.24f,
                0.7f, 1.13f, 0.56f, 1.07f);

            // Moldura preta: vidro da coluna com a dobra, porta de trás, coluna do meio e a porta da
            // frente até o retrovisor.
            p.Poly(Black, 0.917f, 1.09f, 1f, 1.2f, 1.167f, 1.283f, 1.367f, 1.3f, 1.9f, 1.335f,
                2.2f, 1.33f, 2.5f, 1.27f, 2.733f, 1.1f, 2.967f, 0.95f, 2.4f, 0.967f, 1.9f, 0.983f,
                1.05f, 1f, 0.95f, 1.04f);
            p.Poly(Glass, 0.96f, 1.085f, 1.03f, 1.19f, 1.17f, 1.262f, 1.345f, 1.278f, 1.345f, 1.02f,
                1.06f, 1.022f, 0.98f, 1.05f);
            p.Poly(Glass, 1.46f, 1.005f, 1.46f, 1.29f, 1.88f, 1.31f, 1.88f, 1.003f);
            p.Poly(Glass, 2.05f, 0.998f, 2.05f, 1.31f, 2.2f, 1.31f, 2.48f, 1.255f, 2.7f, 1.1f,
                2.9f, 0.968f, 2.4f, 0.985f);
            p.Poly(GlassMid, 1.46f, 1.22f, 1.46f, 1.29f, 1.88f, 1.31f, 1.88f, 1.22f);
            p.Poly(GlassMid, 2.05f, 1.22f, 2.05f, 1.31f, 2.2f, 1.31f, 2.48f, 1.255f, 2.53f, 1.22f);
            p.Poly(GlassLight, 1.1f, 1.03f, 1.18f, 1.26f, 1.22f, 1.265f, 1.14f, 1.03f);
            p.Poly(GlassLight, 1.6f, 1.01f, 1.7f, 1.3f, 1.75f, 1.3f, 1.65f, 1.008f);
            p.Poly(GlassLight, 2.25f, 0.99f, 2.36f, 1.3f, 2.41f, 1.29f, 2.3f, 0.988f);
            p.Poly(GlassMid, 2.58f, 1.345f, 2.7f, 1.281f, 2.82f, 1.213f, 2.94f, 1.145f, 3.06f, 1.069f,
                3.12f, 1.029f, 3.05f, 1.03f, 2.8f, 1.19f, 2.6f, 1.32f); // para-brisa

            // Grade no pé do para-brisa com a palheta e a emenda do capô.
            p.Poly(Black, 3.03f, 1f, 3.06f, 1.02f, 3.2f, 1.01f, 3.2f, 0.99f);
            p.Line(c.Darker, 3.283f, 0.933f, 3.733f, 0.875f);
            p.Line(c.Darker, 3.733f, 0.875f, 4.4f, 0.79f);

            // Retrovisor preto.
            p.Poly(Black, 2.733f, 0.95f, 2.74f, 1.07f, 2.76f, 1.09f, 2.92f, 1.085f, 2.958f, 1.03f,
                2.95f, 0.945f);
            p.Rect(BlackLight, 2.76f, 1.08f, 2.91f, 1.087f);

            // Recortes das portas: a de trás contornando a caixa de roda e a da frente.
            p.Line(c.Darker, 1.05f, 1f, 1.15f, 0.833f);
            p.Line(c.Darker, 1.15f, 0.833f, 1.25f, 0.7f);
            p.Line(c.Darker, 1.25f, 0.7f, 1.35f, 0.533f);
            p.Line(c.Darker, 1.35f, 0.533f, 1.4f, 0.4f);
            p.Line(c.Darker, 1.4f, 0.4f, 1.45f, 0.3f);
            p.Rect(c.Darker, 1.45f, 0.3f, 3.15f, 0.3f + px);
            p.Line(c.Darker, 1.94f, 0.983f, 1.95f, 0.3f);
            p.Line(c.Darker, 3.067f, 0.917f, 3.15f, 0.833f);
            p.Line(c.Darker, 3.15f, 0.833f, 3.175f, 0.533f);
            p.Line(c.Darker, 3.175f, 0.533f, 3.167f, 0.3f);

            // Maçanetas embutidas.
            p.Ellipse(c.Darker, 1.295f, 0.883f, 0.11f, 0.026f);
            p.Ellipse(c.Lighter, 1.295f, 0.888f, 0.10f, 0.014f);
            p.Ellipse(c.Darker, 2.36f, 0.858f, 0.11f, 0.026f);
            p.Ellipse(c.Lighter, 2.36f, 0.863f, 0.10f, 0.014f);

            // Tampa do tanque no para-lama traseiro.
            p.Rect(c.Darker, 0.725f, 0.84f, 0.975f, 0.975f);
            p.Rect(c.Light, 0.725f + px, 0.84f + px, 0.975f - px, 0.975f - px);

            // Emenda do para-choque traseiro saindo da lanterna.
            p.Line(c.Darker, 0.3f, 0.8f, 0.43f, 0.7f);
            p.Line(c.Darker, 0.43f, 0.7f, 0.68f, 0.62f);

            // Entrada de ar preta no para-lama dianteiro.
            p.Poly(Black, 3.21f, 0.8f, 3.31f, 0.795f, 3.42f, 0.67f, 3.39f, 0.59f, 3.36f, 0.62f,
                3.3f, 0.72f);
            p.Rect(BlackLight, 3.29f, 0.7f, 3.36f, 0.71f);

            // Difusor preto com as aletas, a saia e o lábio embaixo do bico.
            p.Poly(Black, 0f, 0.47f, 0.03f, 0.4f, 0.12f, 0.36f, 0.4f, 0.3f, 0.62f, 0.26f,
                0.62f, 0.21f, 0.252f, 0.223f, 0.188f, 0.255f, 0.044f, 0.287f, 0f, 0.4f);
            p.Line(BlackLight, 0.05f, 0.37f, 0.4f, 0.28f);
            p.Line(BlackLight, 0.06f, 0.33f, 0.35f, 0.26f);
            p.Rect(Black, 1.3f, 0.2f, 3.45f, 0.245f);
            p.Poly(Black, 4.2f, 0.17f, 4.44f, 0.16f, 4.51f, 0.19f, 4.575f, 0.25f, 4.5f, 0.24f,
                4.2f, 0.22f);
            p.Rect(Black, 4.5f, 0.3f, length, 0.45f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.3395f, 0.40f, 0.36f);
            p.Ellipse(Well, front, 0.3395f, 0.40f, 0.36f);

            // Lanterna em L.
            p.Poly(LampDark, 0.117f, 0.917f, 0.4f, 0.92f, 0.417f, 0.9f, 0.33f, 0.82f, 0.12f, 0.8f);
            p.Poly(LampRed, 0.22f, 0.905f, 0.4f, 0.91f, 0.33f, 0.83f, 0.12f, 0.815f, 0.12f, 0.85f,
                0.28f, 0.86f);

            // Farol escuro com os filetes azuis e o LED em cima.
            p.Poly(Black, 4.14f, 0.735f, 4.33f, 0.75f, 4.5f, 0.71f, 4.5f, 0.63f, 4.4f, 0.615f,
                4.22f, 0.665f);
            p.Line(LampLed, 4.16f, 0.735f, 4.33f, 0.745f);
            p.Rect(LampBlue, 4.31f, 0.67f, 4.35f, 0.69f);
            p.Rect(LampBlue, 4.4f, 0.665f, 4.44f, 0.685f);

            p.ClipToBody();

            // Aerofólio de fibra de carbono no porta-malas e a aleta no fim do teto.
            p.Poly(Carbon, 0.125f, 1.05f, 0.2f, 1.065f, 0.32f, 1.075f, 0.33f, 1.05f, 0.18f, 1.03f);
            p.Poly(Carbon, 1.22f, 1.38f, 1.24f, 1.405f, 1.34f, 1.41f, 1.33f, 1.39f);
        }
    }
}
