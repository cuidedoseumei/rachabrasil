using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Golfão GTI: o Golf de quarta geração feito em São José dos Pinhais (PR) em 2003, de 4 portas como
    /// todo Golf nacional. Traçado de uma vista lateral do GTI sem distorção de câmera e conferido
    /// com uma foto: teto alto e reto até o aerofólio, traseira quase em pé, coluna de trás grossa,
    /// friso das portas na cor do carro, saia lateral, a lanterna com a faixa clara e o capô comprido.
    /// Mede 4,06 m no desenho (a ficha diz 4,15 m), 2,515 m de entre-eixos e 1,44 m de altura.
    /// </summary>
    internal static class GolfaoGtiArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "golfao_gti",
                inspiration = "Volkswagen Golf GTI 1.8 20V Turbo 2003 (quarta geração, 4 portas, feito no Brasil)",
                widthM = 1.74f,
                heightM = 1.44f,
                wheelbaseM = 2.515f,
                rearOverhangM = 0.74f,
                frontOverhangM = 0.805f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.GolfGtiTwin
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.805f;   // 4,06
            float px = p.Pixel;
            var lowerTrim = new Color32(70, 74, 82, 255);

            // Lataria traçada da vista lateral: traseira quase em pé com o vidro de trás deitado, o
            // aerofólio na ponta do teto, teto alto e reto, para-brisa deitado e o capô comprido
            // descendo até o farol.
            p.Poly(c.Base,
                0.4f, 0.20f, 0.08f, 0.21f, 0.04f, 0.30f, 0.01f, 0.42f, 0.002f, 0.55f, 0.013f, 0.63f,
                0.07f, 0.69f, 0.095f, 0.75f, 0.1f, 0.93f, 0.124f, 1.04f, 0.224f, 1.156f, 0.336f, 1.267f,
                0.4f, 1.345f, 0.385f, 1.37f, 0.42f, 1.40f, 0.6f, 1.415f, 0.76f, 1.43f, 1.08f, 1.44f,
                1.88f, 1.44f, 2.03f, 1.425f, 2.2f, 1.39f, 2.58f, 1.19f, 2.98f, 0.99f, 3.31f, 0.93f,
                3.65f, 0.86f, 3.82f, 0.79f, 3.9f, 0.73f, 3.96f, 0.66f, 4.02f, 0.60f, 4.055f, 0.53f,
                length, 0.44f, 4.03f, 0.30f, 3.98f, 0.20f, 3.62f, 0.18f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.84f, length, 0.97f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.46f);
            p.TopLight(c.Lighter, 0.74f);

            // Vidro de trás visto de lado, rente à quina, e a emenda da tampa traseira.
            p.Poly(K.Glass, 0.13f, 1.035f, 0.395f, 1.33f, 0.435f, 1.33f, 0.185f, 1.035f);
            p.Line(c.Darker, 0.58f, 1.39f, 0.31f, 0.95f);

            // Quatro portas, como todo Golf nacional: coluna de trás grossa, o vidrinho fixo atrás
            // do vidro da porta de trás, a coluna do meio preta e o vidro da porta da frente.
            p.Poly(K.Black, 0.82f, 0.95f, 0.88f, 1.20f, 0.96f, 1.31f, 1.04f, 1.355f, 2.14f, 1.355f,
                2.28f, 1.31f, 2.74f, 0.92f);
            p.Poly(K.Glass, 0.865f, 0.97f, 0.915f, 1.19f, 0.99f, 1.30f, 1.05f, 1.335f, 1.09f, 1.335f,
                1.09f, 0.965f);
            K.Pane(p, 1.13f, 1.91f, 0.945f, 1.335f, 0.07f);
            p.Rect(K.Black, 1.91f, 0.92f, 2.01f, 1.355f);
            K.Pane(p, 2.01f, 2.69f, 0.935f, 1.335f, 0.07f, 0.42f);
            K.Door(p, c, 1.1f, 1.96f, 0.30f, 0.92f);
            K.Door(p, c, 1.96f, 2.82f, 0.30f, 0.92f);
            K.Handle(p, c, 1.17f, 0.80f, c.Lighter);
            K.Handle(p, c, 2.03f, 0.80f, c.Lighter);
            p.Poly(K.GlassMid, 2.96f, 0.99f, 2.22f, 1.385f, 2.17f, 1.385f, 2.9f, 0.99f); // para-brisa
            K.Mirror(p, c.Base, 2.54f, 0.94f);

            // Friso de proteção nas portas, na cor do carro como no GTI da foto.
            p.Rect(c.Base, 1.19f, 0.555f, 2.80f, 0.58f);
            p.Line(c.Lighter, 1.19f, 0.58f, 2.80f, 0.58f);
            p.Line(c.Darker, 1.19f, 0.55f, 2.80f, 0.55f);

            // Saia lateral com o vinco claro e a sombra embaixo.
            p.Line(c.Lighter, 1.1f, 0.30f, 2.89f, 0.30f);
            p.Rect(c.Dark, 1.1f, 0.18f, 2.89f, 0.22f);

            // Tampa do tanque redonda.
            p.Ellipse(c.Darker, 0.5f, 0.87f, 0.075f, 0.075f);
            p.Ellipse(c.Base, 0.5f, 0.87f, 0.075f - px, 0.075f - px);

            K.Wells(p, 0.35f, 0.39f, 0.35f, 0.316f);

            // Lanterna na quina: vermelha com a faixa clara em cima e a parte de baixo mais escura.
            p.Poly(new Color32(40, 10, 12, 255), 0.095f, 0.71f, 0.1f, 0.935f, 0.29f, 0.935f, 0.38f, 0.71f);
            p.Poly(K.LampRed, 0.11f, 0.72f, 0.115f, 0.92f, 0.28f, 0.92f, 0.365f, 0.72f);
            p.Poly(new Color32(226, 92, 86, 255), 0.115f, 0.87f, 0.115f, 0.92f, 0.28f, 0.92f, 0.3f, 0.87f);
            p.Poly(new Color32(110, 16, 22, 255), 0.11f, 0.72f, 0.11f, 0.78f, 0.34f, 0.78f, 0.365f, 0.72f);

            // Para-choque traseiro: friso claro e a parte de baixo cinza escura.
            p.Rect(c.Lighter, 0.01f, 0.555f, 0.35f, 0.59f);
            p.Line(c.Darker, 0.01f, 0.55f, 0.35f, 0.55f);
            p.Rect(lowerTrim, 0.03f, 0.22f, 0.4f, 0.35f);

            // Pisca no para-lama e o farol.
            p.Rect(K.LampAmber, 2.88f, 0.78f, 2.96f, 0.80f);
            p.Poly(K.LampClear, 3.83f, 0.74f, 3.91f, 0.735f, 3.96f, 0.66f, 3.97f, 0.60f, 3.84f, 0.60f);
            p.Ellipse(K.GreyLight, 3.91f, 0.67f, 0.025f, 0.03f);

            p.ClipToBody();

            // Sombra do aerofólio em cima do vidro de trás.
            p.Line(K.Black, 0.4f, 1.345f, 0.58f, 1.385f);

            // Para-choque dianteiro na cor do carro com o friso claro, a parte de baixo escura e a
            // grade do farol de neblina.
            K.FrontBumper(p, c.Base, 3.62f, length, 0.27f, 0.62f);
            p.Rect(c.Lighter, 3.7f, 0.50f, length - 0.01f, 0.53f);
            p.Line(c.Darker, 3.7f, 0.495f, length - 0.01f, 0.495f);
            p.Poly(lowerTrim, 3.62f, 0.18f, 3.62f, 0.29f, 4.03f, 0.29f, 3.98f, 0.18f);
            p.Rect(K.Black, 3.93f, 0.30f, 4.01f, 0.36f);

            K.ExhaustTip(p, 0.2f, 0.19f);
        }
    }
}
