using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Astrão GSi: o Astra belga de 3 portas de 1995 (importado da Bélgica pela Chevrolet), em cunha:
    /// o bico baixo, o capô comprido com a entrada de ar, o teto reto e a tampa traseira bem deitada
    /// com o aerofólio em cima, o vidro de trás em triângulo acompanhando a tampa, saias e
    /// para-choques na cor do carro e a lanterna larga na quina. Medidas da ficha de fábrica: 4,05 m de
    /// comprimento, 2,517 m de entre-eixos, 1,40 m de altura.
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
                rearOverhangM = 0.73f,
                frontOverhangM = 0.80f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.AstraFan
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.80f;   // 4,05
            float px = p.Pixel;

            // Lataria em cunha: tampa traseira deitada, teto reto, para-brisa deitado e o capô comprido
            // descendo até o bico baixo.
            p.Poly(c.Base,
                0.18f, 0.23f, 0.07f, 0.28f, 0.025f, 0.38f, 0.02f, 0.58f, 0.04f, 0.605f, 0.05f, 0.84f,
                0.10f, 0.92f, 0.36f, 1.14f, 0.56f, 1.28f, 0.54f, 1.315f, 0.68f, 1.355f, 0.86f, 1.38f, 1.20f, 1.40f, 1.90f, 1.40f, 2.06f, 1.37f, 2.84f, 0.95f,
                3.20f, 0.89f, 3.60f, 0.81f, 3.88f, 0.74f, 4.00f, 0.66f, length, 0.52f, 4.03f, 0.36f,
                3.94f, 0.27f, 3.70f, 0.24f, 0.36f, 0.24f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.80f, length, 0.93f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.46f);
            p.TopLight(c.Lighter, 0.72f);

            // Vidros: o de trás em triângulo acompanhando a tampa e o vidro grande da porta.
            p.Poly(K.Black, 0.60f, 0.965f, 0.92f, 1.31f, 1.12f, 1.365f, 1.90f, 1.37f, 2.04f, 1.34f,
                2.76f, 0.965f);
            p.Poly(K.Glass, 0.70f, 0.985f, 0.96f, 1.29f, 1.12f, 1.335f, 1.22f, 1.335f, 1.22f, 0.985f);
            p.Poly(K.GlassMid, 0.98f, 1.27f, 1.12f, 1.335f, 1.22f, 1.335f, 1.22f, 1.27f);
            K.Pane(p, 1.30f, 2.66f, 0.985f, 1.335f, 0.07f, 0.56f);
            p.Poly(K.GlassMid, 2.84f, 0.95f, 2.10f, 1.385f, 2.06f, 1.385f, 2.78f, 0.95f); // para-brisa

            // Porta comprida, maçaneta e retrovisor na cor do carro.
            K.Door(p, c, 1.25f, 2.76f, 0.30f, 0.965f);
            K.Handle(p, c, 1.33f, 0.84f, K.Black);
            K.Mirror(p, c.Base, 2.62f, 0.96f);

            // Vinco reto da cintura, de ponta a ponta.
            p.Rect(c.Lighter, 0.06f, 0.93f - px, 2.84f, 0.93f);

            // Friso preto fino de proteção.
            p.Rect(K.Black, 0.02f, 0.50f, 3.98f, 0.53f);

            // Saia lateral da GSi na cor do carro.
            p.Rect(c.Dark, 0.40f, 0.24f, 3.50f, 0.32f);
            p.Rect(c.Lighter, 0.40f, 0.32f, 3.50f, 0.32f + px);

            K.Wells(p, 0.36f, 0.37f, 0.38f, 0.30f);

            // Entrada de ar no capô.
            p.Poly(K.Black, 3.12f, 0.865f, 3.36f, 0.83f, 3.36f, 0.845f, 3.16f, 0.88f);

            // Lanterna larga na quina, dobrando para a lateral acima do para-choque, com contorno,
            // brilho e a faixa clara da ré; emenda do para-choque e a sombra do aerofólio.
            K.Lamp(p, 0.045f, 0.62f, 0.055f, 0.84f, 0.10f, 0.915f, 0.27f, 0.915f, 0.29f, 0.66f, 0.26f, 0.62f);
            p.Rect(new Color32(236, 96, 96, 255), 0.09f, 0.87f, 0.25f, 0.89f);
            p.Rect(K.LampClear, 0.08f, 0.70f, 0.24f, 0.73f);
            p.Line(c.Darker, 0.03f, 0.605f, 0.36f, 0.605f);
            p.Line(K.Black, 0.56f, 1.30f, 0.68f, 1.335f);
            p.Poly(K.LampClear, 3.74f, 0.77f, 3.90f, 0.73f, 4.00f, 0.66f, 4.02f, 0.60f, 3.82f, 0.62f,
                3.72f, 0.68f);
            p.Rect(K.LampAmber, 3.64f, 0.62f, 3.72f, 0.68f);

            p.ClipToBody();

            // Para-choque dianteiro na cor do carro com o friso preto e o farol de neblina.
            K.FrontBumper(p, c.Base, 3.62f, length, 0.24f, 0.58f);
            p.Rect(K.Black, 3.62f, 0.50f, length, 0.53f);
            p.Rect(K.LampClear, 3.94f, 0.32f, 4.02f, 0.38f);

            K.ExhaustTip(p, 0.18f, 0.215f);
        }
    }
}
