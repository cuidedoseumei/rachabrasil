using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Corsinha GSi: o Corsa B de 3 portas de 1995, todo em ovo. A forma foi traçada numa vista de
    /// lado sem perspectiva e conferida na foto do GSi: a traseira redonda quase em pé com a lanterna
    /// arredondada (vermelha em cima e âmbar embaixo), o vidro de trás deitado até o aerofólio no fim
    /// do teto, o teto num arco só, o para-brisa deitado e o capô curto caindo até o farol oval. A GSi
    /// tem para-choques e saias na cor do carro, a entrada de ar na saia, o farol de neblina, a tampa
    /// do tanque redonda e o letreiro GSi vermelho atrás. Medidas da ficha de fábrica: 2,443 m de
    /// entre-eixos e 1,42 m de altura; o comprimento ficou o do traçado, 3,67 m (a ficha diz 3,73 m).
    /// </summary>
    internal static class CorsinhaGsiArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "corsinha_gsi",
                inspiration = "Chevrolet Corsa GSi 1.6 16V 1995 (hatch 3 portas)",
                widthM = 1.61f,
                heightM = 1.42f,
                wheelbaseM = 2.443f,
                rearOverhangM = 0.534f,
                frontOverhangM = 0.692f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.CorsaGsiFan
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.692f;   // 3,669
            float px = p.Pixel;

            // Lataria: para-choque de trás redondo, traseira quase em pé, vidro de trás deitado até o
            // aerofólio, teto num arco só, para-brisa deitado e o capô curto até o bico redondo.
            p.Poly(c.Base,
                0.25f, 0.244f, 0.13f, 0.26f, 0.09f, 0.281f, 0.04f, 0.312f, 0.05f, 0.375f, 0.03f, 0.416f,
                0.01f, 0.468f, 0f, 0.531f, 0.01f, 0.588f, 0.02f, 0.614f, 0.05f, 0.635f, 0.048f, 0.728f,
                0.045f, 0.811f, 0.052f, 0.863f, 0.065f, 0.926f, 0.085f, 0.972f, 0.108f, 0.999f,
                0.13f, 1.03f, 0.197f, 1.054f, 0.253f, 1.108f, 0.312f, 1.163f, 0.375f, 1.218f,
                0.411f, 1.272f, 0.421f, 1.3f, 0.405f, 1.342f, 0.41f, 1.358f, 0.48f, 1.365f,
                0.615f, 1.375f, 0.81f, 1.399f, 1.01f, 1.413f, 1.27f, 1.42f, 1.535f, 1.413f,
                1.73f, 1.399f, 1.86f, 1.386f, 1.93f, 1.372f, 2f, 1.354f, 2.06f, 1.334f,
                2.13f, 1.296f, 2.26f, 1.218f, 2.39f, 1.132f, 2.52f, 1.051f, 2.59f, 1.009f,
                2.653f, 0.992f, 2.72f, 0.961f, 2.785f, 0.93f, 2.916f, 0.917f, 3.05f, 0.893f,
                3.18f, 0.866f, 3.31f, 0.831f, 3.443f, 0.783f, 3.508f, 0.752f, 3.548f, 0.725f,
                3.594f, 0.671f, 3.614f, 0.616f, 3.653f, 0.561f, 3.669f, 0.531f, 3.669f, 0.406f,
                3.637f, 0.369f, 3.643f, 0.302f, 3.62f, 0.26f, 3.57f, 0.226f, 3.3f, 0.218f,
                0.4f, 0.208f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.822f, length, 0.915f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.458f);
            p.TopLight(c.Lighter, 0.749f);

            // Vidro de trás deitado, entre a lanterna e o aerofólio.
            p.Poly(K.GlassMid, 0.108f, 0.999f, 0.13f, 1.03f, 0.197f, 1.054f, 0.253f, 1.108f,
                0.312f, 1.163f, 0.375f, 1.218f, 0.411f, 1.272f, 0.4f, 1.285f, 0.3f, 1.17f,
                0.18f, 1.046f, 0.12f, 0.993f);

            // Moldura preta dos vidros: o de trás grande em gota, a coluna do meio preta e o vidro da
            // porta até o canto do retrovisor.
            p.Poly(K.Black, 0.52f, 0.973f, 0.54f, 1.103f, 0.59f, 1.186f, 0.66f, 1.259f, 0.76f, 1.316f,
                0.88f, 1.347f, 1.3f, 1.352f, 1.9f, 1.342f, 1.97f, 1.316f, 2.12f, 1.165f, 2.26f, 1.009f,
                2.32f, 0.926f, 2.32f, 0.91f, 1.4f, 0.91f, 1.29f, 0.962f);
            p.Poly(K.Glass, 0.55f, 0.988f, 0.565f, 1.103f, 0.61f, 1.176f, 0.67f, 1.238f, 0.77f, 1.295f,
                0.88f, 1.323f, 1.27f, 1.326f, 1.27f, 0.988f);
            p.Poly(K.GlassMid, 0.75f, 1.285f, 0.77f, 1.295f, 0.88f, 1.323f, 1.27f, 1.326f,
                1.27f, 1.285f);
            p.Poly(K.GlassLight, 1f, 0.988f, 1.1f, 1.326f, 1.15f, 1.326f, 1.05f, 0.988f);
            p.Poly(K.Glass, 1.41f, 0.931f, 1.41f, 1.326f, 1.92f, 1.321f, 2.05f, 1.207f, 2.2f, 1.04f,
                2.2f, 0.931f);
            p.Poly(K.GlassMid, 1.41f, 1.285f, 1.41f, 1.326f, 1.92f, 1.321f, 1.96f, 1.285f);
            p.Poly(K.GlassLight, 1.68f, 0.931f, 1.8f, 1.321f, 1.85f, 1.321f, 1.73f, 0.931f);

            // Fatia do para-brisa entre a coluna e o contorno.
            p.Poly(K.GlassMid, 2f, 1.354f, 2.06f, 1.334f, 2.13f, 1.296f, 2.26f, 1.218f,
                2.39f, 1.132f, 2.52f, 1.051f, 2.59f, 1.009f, 2.653f, 0.992f, 2.62f, 0.978f,
                2.35f, 1.134f, 2.1f, 1.3f, 1.98f, 1.347f);

            // Porta comprida, maçaneta preta no fim da porta e retrovisor na cor do carro.
            K.Door(p, c, 1.33f, 2.53f, 0.302f, 0.91f);
            p.Rect(K.Black, 1.39f, 0.744f, 1.535f, 0.796f);
            p.Rect(c.Dark, 1.39f, 0.744f - px, 1.535f, 0.744f);
            K.Mirror(p, c.Base, 2.32f, 0.895f);

            // Tampa do tanque redonda na lateral de trás.
            p.Ellipse(c.Darker, 0.403f, 0.858f, 0.068f, 0.068f);
            p.Ellipse(c.Base, 0.403f, 0.858f, 0.068f - px, 0.068f - px);

            // Vinco da cintura descendo para a frente e as saias laterais da GSi com o vinco claro e a
            // entrada de ar perto da roda da frente.
            p.Line(c.Lighter, 0.06f, 0.843f, 3.38f, 0.801f);
            p.Rect(c.Dark, 0.9f, 0.208f, 2.62f, 0.302f);
            p.Rect(c.Lighter, 0.9f, 0.302f, 2.62f, 0.302f + px);
            p.Poly(K.ChromeDark, 2.3f, 0.25f, 2.34f, 0.27f, 2.5f, 0.27f, 2.53f, 0.25f, 2.5f, 0.234f,
                2.34f, 0.234f);
            p.Poly(c.Dark, 2.32f, 0.25f, 2.35f, 0.26f, 2.49f, 0.26f, 2.51f, 0.25f, 2.49f, 0.242f,
                2.35f, 0.242f);

            K.Wells(p, 0.33f, 0.343f, 0.385f, 0.281f);

            // Lanterna arredondada na quina, vermelha em cima e âmbar embaixo, com contorno.
            K.Lamp(p, 0.1f, 0.635f, 0.1f, 0.822f, 0.12f, 0.869f, 0.16f, 0.893f, 0.21f, 0.889f,
                0.24f, 0.853f, 0.245f, 0.666f, 0.23f, 0.624f);
            p.Rect(K.LampAmber, 0.115f, 0.685f, 0.232f, 0.763f);
            p.Rect(new Color32(236, 96, 96, 255), 0.13f, 0.848f, 0.2f, 0.869f);

            // Emenda do para-choque traseiro, na cor do carro.
            p.Line(c.Darker, 0.02f, 0.616f, 0.27f, 0.616f);

            // Farol oval e o letreiro GSi vermelho atrás.
            p.Poly(K.LampClear, 3.47f, 0.645f, 3.48f, 0.687f, 3.51f, 0.716f, 3.56f, 0.718f, 3.58f, 0.697f,
                3.6f, 0.645f, 3.595f, 0.598f, 3.56f, 0.574f, 3.5f, 0.577f, 3.475f, 0.603f);
            p.Rect(new Color32(214, 40, 40, 255), 0.28f, 0.702f, 0.43f, 0.733f);

            p.ClipToBody();

            // Sombra do aerofólio, palheta do vidro de trás.
            p.Line(K.Black, 0.41f, 1.342f, 0.6f, 1.363f);
            p.Line(K.Black, 0.08f, 0.988f, 0.15f, 1.04f);

            // Para-choque dianteiro na cor do carro com a fenda, o farol de neblina e a ponteira.
            K.FrontBumper(p, c.Base, 3.3f, length, 0.224f, 0.616f);
            p.Line(c.Darker, 3.3f, 0.616f, length - 0.01f, 0.616f);
            p.Line(c.Darker, 3.33f, 0.51f, 3.45f, 0.51f);
            p.Rect(K.LampClear, 3.53f, 0.312f, 3.6f, 0.385f);

            K.ExhaustTip(p, 0.15f, 0.244f);
        }
    }
}
