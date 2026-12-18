using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Astrão GSi: o Astra belga de 3 portas de 1995 (importado da Bélgica pela Chevrolet), em cunha.
    /// A forma foi traçada numa vista de lado sem perspectiva e conferida nas fotos do GSi: a traseira
    /// curta com a lanterna escura na quina, o vidro de trás deitado até o aerofólio em cunha no fim do
    /// teto, o teto reto, o para-brisa deitado, o capô comprido com a entrada de ar caindo até o bico
    /// baixo, a coluna do meio preta, o retrovisor na cor do carro, a tampa do tanque redonda, os vincos
    /// da lateral com o friso preto fino, saias e para-choques na cor do carro e o farol de neblina.
    /// Medidas da ficha de fábrica: 2,517 m de entre-eixos e 1,40 m de altura; o comprimento ficou o do
    /// traçado, 3,91 m (a ficha diz 4,05 m).
    /// </summary>
    internal static class AstraoGsiArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "astrao_gsi",
                inspiration = "Opel/Chevrolet Astra GSi 2.0 16V 1995 (hatch 3 portas importado da Bélgica)",
                widthM = 1.69f,
                heightM = 1.40f,
                wheelbaseM = 2.517f,
                rearOverhangM = 0.682f,
                frontOverhangM = 0.709f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.AstraFan
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.709f;   // 3,908
            float px = p.Pixel;

            // Lataria em cunha: para-choque de trás, traseira curta, vidro deitado até o aerofólio,
            // teto reto, para-brisa deitado e o capô comprido descendo até o bico baixo.
            p.Poly(c.Base,
                0.37f, 0.239f, 0.145f, 0.245f, 0.072f, 0.267f, 0.048f, 0.306f, 0.035f, 0.336f,
                0.011f, 0.364f, 0.024f, 0.418f, 0.028f, 0.476f, 0.011f, 0.53f, 0f, 0.588f,
                0.024f, 0.615f, 0.05f, 0.644f, 0.059f, 0.7f, 0.045f, 0.756f, 0.048f, 0.812f,
                0.052f, 0.866f, 0.062f, 0.896f, 0.079f, 0.952f, 0.1f, 0.98f, 0.127f, 1.035f,
                0.213f, 1.064f, 0.254f, 1.091f, 0.296f, 1.12f, 0.34f, 1.147f, 0.388f, 1.176f,
                0.436f, 1.203f, 0.461f, 1.232f, 0.467f, 1.315f, 0.725f, 1.338f, 0.914f, 1.372f,
                1.12f, 1.386f, 1.326f, 1.396f, 1.532f, 1.4f, 1.738f, 1.393f, 1.944f, 1.382f,
                2.081f, 1.364f, 2.15f, 1.351f, 2.219f, 1.33f, 2.287f, 1.291f, 2.425f, 1.203f,
                2.562f, 1.113f, 2.7f, 1.018f, 2.768f, 0.99f, 2.837f, 0.966f, 2.906f, 0.937f,
                2.974f, 0.927f, 3.112f, 0.906f, 3.249f, 0.881f, 3.386f, 0.857f, 3.524f, 0.822f,
                3.661f, 0.784f, 3.73f, 0.752f, 3.771f, 0.728f, 3.819f, 0.672f, 3.84f, 0.615f,
                3.85f, 0.559f, 3.884f, 0.532f, 3.908f, 0.476f, 3.908f, 0.392f, 3.895f, 0.336f,
                3.874f, 0.28f, 3.816f, 0.224f, 3.785f, 0.196f, 3.6f, 0.189f, 0.45f, 0.183f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.815f, length, 0.917f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.448f);
            p.TopLight(c.Lighter, 0.734f);

            // Vidro de trás deitado, entre a lanterna e o aerofólio.
            p.Poly(K.GlassMid, 0.1f, 0.98f, 0.127f, 1.035f, 0.213f, 1.064f, 0.254f, 1.091f,
                0.296f, 1.12f, 0.34f, 1.147f, 0.388f, 1.176f, 0.436f, 1.203f, 0.45f, 1.182f,
                0.3f, 1.095f, 0.16f, 1.009f, 0.11f, 0.963f);

            // Moldura preta dos vidros: o de trás em triângulo, a coluna do meio preta e larga, o vidro
            // da porta e o canto preto do retrovisor.
            p.Poly(K.Black, 0.383f, 0.973f, 0.733f, 1.317f, 0.9f, 1.325f, 2.08f, 1.325f,
                2.16f, 1.294f, 2.36f, 1.08f, 2.5f, 0.937f, 2.5f, 0.922f, 0.4f, 0.948f);
            p.Poly(K.Glass, 0.43f, 0.983f, 0.755f, 1.296f, 0.9f, 1.3f, 1.39f, 1.3f,
                1.39f, 0.963f);
            p.Poly(K.GlassMid, 0.71f, 1.253f, 0.755f, 1.296f, 0.9f, 1.3f, 1.39f, 1.3f,
                1.39f, 1.253f);
            p.Poly(K.GlassLight, 0.95f, 0.968f, 1.06f, 1.3f, 1.11f, 1.3f, 1f, 0.968f);
            p.Poly(K.Glass, 1.58f, 0.943f, 1.58f, 1.274f, 2.13f, 1.274f, 2.3f, 1.101f, 2.35f, 1.044f,
                2.35f, 0.943f);
            p.Poly(K.GlassMid, 1.58f, 1.233f, 1.58f, 1.274f, 2.13f, 1.274f, 2.17f, 1.233f);
            p.Poly(K.GlassLight, 1.85f, 0.943f, 1.97f, 1.274f, 2.02f, 1.274f, 1.9f, 0.943f);

            // Fatia do para-brisa entre a coluna e o contorno.
            p.Poly(K.GlassMid, 2.15f, 1.351f, 2.219f, 1.33f, 2.287f, 1.291f, 2.425f, 1.203f,
                2.562f, 1.113f, 2.7f, 1.018f, 2.768f, 0.99f, 2.74f, 0.973f, 2.5f, 1.131f,
                2.24f, 1.304f, 2.12f, 1.345f);

            // Porta comprida, maçaneta preta no fim da porta e retrovisor na cor do carro.
            K.Door(p, c, 1.475f, 2.72f, 0.288f, 0.922f);
            p.Rect(K.Black, 1.525f, 0.713f, 1.683f, 0.78f);
            p.Rect(c.Dark, 1.525f, 0.713f - px, 1.683f, 0.713f);
            K.Mirror(p, c.Base, 2.45f, 0.922f);

            // Tampa do tanque redonda na lateral de trás.
            p.Ellipse(c.Darker, 0.4f, 0.756f, 0.068f, 0.068f);
            p.Ellipse(c.Base, 0.4f, 0.756f, 0.068f - px, 0.068f - px);

            // Vinco reto da cintura, o friso preto fino de proteção e o vinco de baixo, que passam
            // pelos para-choques.
            p.Line(c.Lighter, 0.07f, 0.917f, 2.9f, 0.917f);
            p.Rect(K.Black, 0.02f, 0.555f, 3.88f, 0.583f);
            p.Line(c.Darker, 0.03f, 0.39f, 3.89f, 0.39f);

            // Saia lateral da GSi na cor do carro.
            p.Rect(c.Dark, 0.95f, 0.183f, 2.9f, 0.288f);
            p.Rect(c.Lighter, 0.95f, 0.288f, 2.9f, 0.288f + px);

            K.Wells(p, 0.33f, 0.336f, 0.336f, 0.31f);

            // Entrada de ar no capô.
            p.Poly(K.Black, 3.15f, 0.869f, 3.4f, 0.836f, 3.4f, 0.851f, 3.18f, 0.881f);

            // Lanterna escura na quina, com contorno, brilho e a faixa clara da ré; emenda do
            // para-choque.
            K.Lamp(p, 0.058f, 0.713f, 0.058f, 0.866f, 0.075f, 0.874f, 0.215f, 0.874f, 0.225f, 0.856f,
                0.225f, 0.723f, 0.215f, 0.705f, 0.07f, 0.705f);
            p.Rect(new Color32(236, 96, 96, 255), 0.08f, 0.841f, 0.21f, 0.856f);
            p.Rect(K.LampClear, 0.08f, 0.729f, 0.21f, 0.754f);
            p.Line(c.Darker, 0.03f, 0.62f, 0.37f, 0.62f);

            // Farol baixo e comprido seguindo o capô.
            p.Poly(K.LampClear, 3.667f, 0.622f, 3.68f, 0.667f, 3.73f, 0.688f, 3.79f, 0.685f,
                3.835f, 0.652f, 3.842f, 0.596f, 3.8f, 0.578f, 3.7f, 0.578f);
            p.Rect(K.Grey, 3.67f, 0.578f, 3.84f, 0.578f + px);

            // Para-choque dianteiro na cor do carro, com a emenda embaixo do farol e o farol de
            // neblina na quina.
            K.FrontBumper(p, c.Base, 3.45f, length, 0.194f, 0.543f);
            p.Line(c.Darker, 3.45f, 0.543f, length - 0.01f, 0.543f);
            p.Rect(K.Black, 3.45f, 0.555f, length, 0.583f);
            p.Line(c.Darker, 3.45f, 0.39f, length - 0.01f, 0.39f);
            p.Rect(K.LampClear, 3.825f, 0.314f, 3.875f, 0.374f);

            p.ClipToBody();

            // Sombra embaixo do aerofólio e a antena no fim do teto.
            p.Line(K.Black, 0.45f, 1.223f, 0.72f, 1.325f);
            p.Line(K.Black, 0.87f, 1.371f, 0.78f, 1.498f);

            K.ExhaustTip(p, 0.18f, 0.219f);
        }
    }
}
