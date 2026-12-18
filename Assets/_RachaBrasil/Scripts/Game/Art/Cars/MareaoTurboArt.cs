using UnityEngine;
using K = RachaBrasil.Game.CarArtKit;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Mareão Turbo: o Fiat Marea sedã de 2005, com a linha de cintura subindo para trás, o porta-malas
    /// alto e curto, o friso escuro de proteção correndo de ponta a ponta, os faróis ovais caídos e a
    /// lanterna em gota da reestilização brasileira.
    /// Medido de uma foto de lado e ajustado à ficha de fábrica: 4,39 m de comprimento, 2,54 m de
    /// entre-eixos, 1,43 m de altura.
    /// </summary>
    internal static class MareaoTurboArt
    {
        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "mareao_turbo",
                inspiration = "Fiat Marea Turbo 2.0 20V 2005 (sedã)",
                widthM = 1.74f,
                heightM = 1.43f,
                wheelbaseM = 2.54f,
                rearOverhangM = 0.96f,
                frontOverhangM = 0.89f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Alloy5
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float length = p.FrontAxleX + 0.89f;   // 4,39
            float px = p.Pixel;

            // Lataria: porta-malas alto e comprido, vigia em pé, teto curto, para-brisa deitado e o
            // capô descendo até o bico redondo.
            p.Poly(c.Base,
                0.18f, 0.30f, 0.08f, 0.36f, 0.07f, 0.41f, 0.065f, 0.62f, 0.08f, 0.72f, 0.10f, 0.93f,
                0.11f, 1.02f, 0.14f, 1.05f, 0.50f, 1.075f, 0.83f, 1.09f, 1.00f, 1.25f, 1.18f, 1.38f,
                1.40f, 1.41f, 1.80f, 1.415f, 2.30f, 1.40f, 2.52f, 1.37f, 3.19f, 0.955f, 3.80f, 0.83f,
                4.22f, 0.70f, 4.35f, 0.62f, length, 0.50f, 4.38f, 0.39f, 4.30f, 0.31f, 4.10f, 0.26f,
                3.85f, 0.24f, 0.60f, 0.24f, 0.40f, 0.27f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.80f, length, 0.92f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.50f);
            p.TopLight(c.Lighter, 0.74f);

            // Vigia traseira vista de lado: uma faixa escura acompanhando a coluna.
            p.Poly(K.Glass, 0.84f, 1.09f, 1.17f, 1.37f, 1.21f, 1.36f, 0.90f, 1.09f);

            // Moldura preta e os vidros das duas portas, com a coluna do meio preta.
            p.Poly(K.Black, 1.01f, 0.98f, 1.18f, 1.35f, 2.30f, 1.355f, 2.46f, 1.33f, 3.06f, 0.95f);
            K.Pane(p, 1.07f, 1.93f, 0.98f, 1.33f, 0.07f, 0f, 0.13f);
            K.Pane(p, 2.00f, 2.98f, 0.955f, 1.33f, 0.07f, 0.56f);
            p.Poly(K.GlassMid, 3.19f, 0.955f, 2.53f, 1.37f, 2.48f, 1.37f, 3.12f, 0.955f); // para-brisa

            // Porta de trás contornando a caixa de roda, porta da frente, maçanetas e retrovisor.
            p.Rect(c.Darker, 1.05f, 0.68f, 1.05f + px, 0.98f);
            p.Line(c.Darker, 1.05f, 0.68f, 1.30f, 0.44f);
            p.Rect(c.Darker, 1.30f, 0.27f, 1.30f + px, 0.44f);
            p.Rect(c.Darker, 1.30f, 0.27f, 2.03f, 0.27f + px);
            K.Door(p, c, 2.03f, 3.09f, 0.27f, 0.95f);
            K.Handle(p, c, 1.12f, 0.84f, c.Lighter);
            K.Handle(p, c, 2.12f, 0.82f, c.Lighter);
            K.Mirror(p, c.Base, 2.95f, 0.95f);

            // Friso escuro de proteção de ponta a ponta e a soleira.
            p.Rect(K.BlackLight, 0.07f, 0.50f, length - 0.02f, 0.535f);
            p.Rect(K.Black, 0.07f, 0.50f, length - 0.02f, 0.50f + px);
            p.Rect(c.Dark, 0.40f, 0.24f, 3.85f, 0.28f);
            p.Line(c.Darker, 0.07f, 0.64f, 0.42f, 0.65f);
            p.Line(c.Darker, 3.95f, 0.62f, length, 0.60f);

            K.Wells(p, 0.36f, 0.37f, 0.37f, 0.31f);

            // Lanterna em gota da reestilização brasileira, dobrando a quina, e a ponta do friso
            // cromado da tampa do porta-malas.
            p.Poly(K.LampRed, 0.075f, 0.79f, 0.085f, 0.91f, 0.13f, 0.955f, 0.24f, 0.955f, 0.32f, 0.91f,
                0.30f, 0.84f, 0.22f, 0.78f, 0.12f, 0.76f);
            p.Poly(new Color32(255, 110, 110, 255), 0.12f, 0.93f, 0.23f, 0.935f, 0.27f, 0.91f, 0.14f, 0.905f);
            p.Rect(K.Chrome, 0.065f, 0.98f, 0.10f, 0.995f);

            // Farol oval caído e a seta no para-choque.
            p.Poly(K.LampClear, 4.12f, 0.72f, 4.22f, 0.70f, 4.35f, 0.62f, 4.30f, 0.60f, 4.16f, 0.64f);
            p.Poly(K.GlassMid, 4.12f, 0.72f, 4.16f, 0.71f, 4.17f, 0.645f, 4.16f, 0.64f);
            p.Rect(K.LampAmber, 4.28f, 0.44f, 4.37f, 0.47f);

            p.ClipToBody();

            K.Exhaust(p, 0.12f, 0.32f, 0.26f, 0.31f);
        }
    }
}
