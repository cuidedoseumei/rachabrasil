using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Golzera Bola GTI 16V: o Gol de segunda geração ("bola") de duas portas feito no Brasil em
    /// 1996. A forma foi traçada numa vista de lado sem perspectiva e conferida na foto do GTI 16V:
    /// a traseira com a tampa inclinada e o aerofólio no fim do teto, a lanterna em pé na quina, o
    /// teto reto, o para-brisa deitado, o capô com a bolha do motor de duplo comando caindo até o
    /// farol, a coluna do meio preta e larga atrás da porta comprida, o vinco que passa pela lateral e
    /// pelos para-choques, o logotipo GTI 16V atrás da porta, a tampa do tanque do lado direito, a
    /// parte de baixo em preto fosco e a ponteira cromada. Medidas da ficha de fábrica: 3,84 m de
    /// comprimento, 2,47 m de entre-eixos, 1,38 m de altura.
    /// </summary>
    internal static class GolzeraBolaGtiArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "golzera_bola_gti",
                inspiration = "Volkswagen Gol GTI 2.0 16V 1996 (segunda geração, 2 portas, feito no Brasil)",
                widthM = 1.64f,
                heightM = 1.38f,
                wheelbaseM = 2.47f,
                rearOverhangM = 0.61f,
                frontOverhangM = 0.765f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.GolGtiFive
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.765f;   // 3,845
            float px = p.Pixel;

            // Lataria: para-choque de trás, tampa inclinada até o aerofólio, teto reto, para-brisa
            // deitado, capô com a bolha e o bico arredondado até o para-choque da frente.
            p.Poly(c.Base,
                0.3f, 0.211f, 0.15f, 0.206f, 0.08f, 0.216f, 0.045f, 0.231f, 0.035f, 0.295f,
                0.02f, 0.373f, 0f, 0.452f, 0f, 0.55f, 0.015f, 0.589f, 0.03f, 0.638f, 0.036f, 0.786f,
                0.045f, 0.864f, 0.055f, 0.933f, 0.065f, 0.987f, 0.1f, 1.016f, 0.17f, 1.041f,
                0.233f, 1.094f, 0.304f, 1.147f, 0.382f, 1.2f, 0.44f, 1.239f, 0.43f, 1.306f,
                0.46f, 1.321f, 0.62f, 1.336f, 0.86f, 1.364f, 1.13f, 1.375f, 1.4f, 1.381f,
                1.68f, 1.375f, 1.95f, 1.357f, 2.08f, 1.343f, 2.15f, 1.331f, 2.22f, 1.307f,
                2.29f, 1.267f, 2.42f, 1.183f, 2.56f, 1.094f, 2.7f, 1.004f, 2.83f, 0.954f,
                2.97f, 0.93f, 3.05f, 0.921f, 3.2f, 0.918f, 3.31f, 0.907f, 3.37f, 0.894f,
                3.44f, 0.87f, 3.51f, 0.841f, 3.65f, 0.797f, 3.71f, 0.767f, 3.75f, 0.741f,
                3.79f, 0.692f, 3.805f, 0.638f, 3.81f, 0.589f, 3.825f, 0.56f, 3.84f, 0.53f,
                3.845f, 0.452f, 3.845f, 0.403f, 3.82f, 0.373f, 3.81f, 0.295f, 3.82f, 0.216f,
                3.75f, 0.196f, 3.55f, 0.187f, 0.4f, 0.187f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.766f, length, 0.874f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.442f);
            p.TopLight(c.Lighter, 0.727f);

            // Vidro de trás deitado, entre a lanterna e o aerofólio.
            p.Poly(K.GlassMid, 0.065f, 0.987f, 0.1f, 1.016f, 0.17f, 1.041f, 0.233f, 1.094f,
                0.304f, 1.147f, 0.382f, 1.2f, 0.44f, 1.239f, 0.45f, 1.213f, 0.3f, 1.11f,
                0.17f, 1.016f, 0.08f, 0.967f);

            // Moldura preta dos vidros: o vidro de trás grande, a coluna do meio larga e preta, o
            // vidro da porta e o canto preto do retrovisor; a linha de baixo desce para a frente.
            p.Poly(K.Black, 0.47f, 0.933f, 0.56f, 1.051f, 0.67f, 1.198f, 0.75f, 1.267f, 0.84f, 1.286f,
                1.95f, 1.291f, 2.1f, 1.277f, 2.22f, 1.218f, 2.36f, 1.08f, 2.51f, 0.96f,
                2.6f, 0.884f, 2.6f, 0.869f, 1.4f, 0.899f);
            p.Poly(K.Glass, 0.53f, 0.943f, 0.62f, 1.061f, 0.72f, 1.208f, 0.79f, 1.257f, 0.86f, 1.267f,
                1.38f, 1.267f, 1.38f, 0.913f);
            p.Poly(K.GlassMid, 0.75f, 1.228f, 0.79f, 1.257f, 0.86f, 1.267f, 1.38f, 1.267f, 1.38f, 1.228f);
            p.Poly(K.GlassLight, 1.02f, 0.923f, 1.14f, 1.267f, 1.19f, 1.267f, 1.07f, 0.923f);
            p.Poly(K.Glass, 1.5f, 0.908f, 1.5f, 1.267f, 2.08f, 1.267f, 2.22f, 1.178f, 2.36f, 1.061f,
                2.36f, 0.899f);
            p.Poly(K.GlassMid, 1.5f, 1.228f, 1.5f, 1.267f, 2.08f, 1.267f, 2.14f, 1.228f);
            p.Poly(K.GlassLight, 1.8f, 0.903f, 1.92f, 1.267f, 1.97f, 1.267f, 1.85f, 0.903f);

            // Fatia do para-brisa entre a coluna e o contorno.
            p.Poly(K.GlassMid, 2.15f, 1.331f, 2.22f, 1.307f, 2.29f, 1.267f, 2.42f, 1.183f,
                2.56f, 1.094f, 2.7f, 1.004f, 2.83f, 0.954f, 2.8f, 0.938f, 2.4f, 1.169f,
                2.2f, 1.296f);

            // Porta comprida, maçaneta preta comprida no fim da porta e retrovisor na cor do carro.
            K.Door(p, c, 1.41f, 2.66f, 0.373f, 0.894f);
            p.Rect(K.Black, 1.45f, 0.722f, 1.64f, 0.746f);
            p.Rect(c.Dark, 1.45f, 0.722f - px, 1.64f, 0.722f);
            K.Mirror(p, c.Base, 2.42f, 0.889f);

            // Linha do capô com o para-lama, por cima da bolha.
            p.Line(c.Dark, 2.87f, 0.884f, 3.63f, 0.761f);

            // Vinco da lateral, que passa pelos para-choques, e a linha de cima da saia.
            p.Line(c.Darker, 0.01f, 0.574f, 3.83f, 0.574f);
            p.Line(c.Lighter, 0.01f, 0.574f - px, 3.83f, 0.574f - px);
            p.Line(c.Dark, 0.92f, 0.373f, 2.75f, 0.373f);

            // Tampa do tanque, do lado direito, atrás do vidro de trás.
            p.Rect(c.Darker, 0.335f, 0.736f, 0.51f, 0.864f);
            p.Rect(c.Base, 0.335f + px, 0.736f + px, 0.51f - px, 0.864f - px);

            // Parte de baixo da saia e dos para-choques em preto fosco.
            p.Rect(K.BlackLight, 0f, 0f, length, 0.26f);

            K.Wells(p, 0.33f, 0.334f, 0.334f, 0.29f);

            // Lanterna em pé na quina, vermelho escuro, com contorno e a luz de ré embaixo.
            K.Lamp(p, 0.07f, 0.687f, 0.072f, 0.903f, 0.09f, 0.928f, 0.19f, 0.928f, 0.2f, 0.908f,
                0.2f, 0.707f, 0.185f, 0.687f);
            p.Rect(new Color32(214, 70, 70, 255), 0.09f, 0.884f, 0.185f, 0.903f);
            p.Rect(K.LampClear, 0.085f, 0.707f, 0.185f, 0.736f);

            // Logotipo GTI 16V escuro no vinco, atrás da porta.
            p.Rect(new Color32(58, 58, 64, 255), 0.95f, 0.584f, 1.05f, 0.609f);
            p.Rect(K.Chrome, 0.95f, 0.609f - px, 1.05f, 0.609f);

            // Farol transparente, com o alto seguindo o capô.
            p.Poly(K.LampClear, 3.6f, 0.589f, 3.595f, 0.687f, 3.62f, 0.704f, 3.77f, 0.699f,
                3.8f, 0.668f, 3.8f, 0.589f);
            p.Rect(K.Grey, 3.6f, 0.589f, 3.8f, 0.589f + px);

            p.ClipToBody();

            // Sombra embaixo do aerofólio, palheta do vidro de trás e a antena no fim do teto.
            p.Line(c.Darker, 0.44f, 1.239f, 0.66f, 1.286f);
            p.Line(K.Black, 0.05f, 0.982f, 0.13f, 1.021f);
            p.Line(K.Black, 0.85f, 1.365f, 0.74f, 1.493f);

            // Para-choque dianteiro na cor do carro até o vinco, com a parte de baixo preta.
            K.FrontBumper(p, c.Base, 3.42f, length, 0.26f, 0.574f);
            p.Line(c.Darker, 3.42f, 0.574f, length - 0.01f, 0.574f);
            p.Rect(K.BlackLight, 3.42f, 0.196f, 3.82f, 0.26f);

            K.ExhaustTip(p, 0.15f, 0.196f);
        }
    }
}
