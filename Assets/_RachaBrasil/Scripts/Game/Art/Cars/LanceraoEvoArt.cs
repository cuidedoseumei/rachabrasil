using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Lancerão Evo: o sedã de rali de 2006 em cunha, com o capô comprido baixando até o bico,
    /// a cabine curta e alta, a tampa do porta-malas curta e o aerofólio enorme da cor do carro
    /// apoiado nas pontas. Para-choques grandes com a entrada de ar escura na frente e rodas de
    /// liga cinza-chumbo de muitos raios. Medidas tiradas da foto de perfil e da ficha de
    /// fábrica: 4,49 m de comprimento, 1,45 m de altura, 2,625 m de entre-eixos.
    /// </summary>
    internal static class LanceraoEvoArt
    {
        private static readonly Color32 Glass = new Color32(36, 46, 58, 255);
        private static readonly Color32 GlassMid = new Color32(58, 74, 90, 255);
        private static readonly Color32 GlassLight = new Color32(112, 136, 152, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(22, 22, 26, 255);
        private static readonly Color32 BlackLight = new Color32(54, 54, 60, 255);
        private static readonly Color32 LampRed = new Color32(176, 20, 26, 255);
        private static readonly Color32 LampClear = new Color32(214, 220, 226, 255);
        private static readonly Color32 LampBlue = new Color32(120, 150, 176, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "lancerao_evo",
                inspiration = "Mitsubishi Lancer Evolution IX 2006 (sedã)",
                widthM = 1.77f,
                heightM = 1.45f,
                wheelbaseM = 2.625f,
                rearOverhangM = 0.965f,
                frontOverhangM = 0.90f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.MultiSpoke
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,965
            float front = p.FrontAxleX; // 3,59
            float length = front + 0.90f;
            float px = p.Pixel;

            // Lataria em cunha: para-choque traseiro saltado, tampa curta do porta-malas, vigia
            // deitada até o teto alto, para-brisa deitado e o capô longo baixando até o bico.
            p.Poly(c.Base,
                0.30f, 0.27f, 0.06f, 0.29f, 0f, 0.36f, 0f, 0.60f, 0.03f, 0.66f, 0.08f, 0.73f,
                0.10f, 0.78f, 0.12f, 0.92f, 0.14f, 1.03f, 0.16f, 1.05f, 0.40f, 1.06f, 0.63f, 1.07f,
                0.90f, 1.25f, 1.10f, 1.39f, 1.215f, 1.438f, 1.40f, 1.452f, 1.60f, 1.458f, 2.00f, 1.458f,
                2.20f, 1.44f, 2.42f, 1.41f, 2.575f, 1.37f, 2.73f, 1.283f, 2.886f, 1.205f, 3.042f, 1.108f,
                3.16f, 0.99f, 3.35f, 0.952f, 3.66f, 0.914f, 3.90f, 0.87f, 4.05f, 0.826f, 4.21f, 0.797f,
                4.29f, 0.768f, 4.36f, 0.72f, 4.44f, 0.62f, length, 0.53f, length, 0.40f, 4.47f, 0.26f,
                4.40f, 0.214f, 3.95f, 0.214f, 1.10f, 0.205f, 0.80f, 0.26f);
            p.SealBody();

            // Luz: faixa clara logo abaixo dos vidros, outra no vinco baixo das portas e a saia
            // escurecendo embaixo.
            p.Rect(c.Light, 0f, 0.80f, length, 0.92f);
            p.Rect(c.Light, 1.30f, 0.54f, 3.30f, 0.60f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.40f);
            p.TopLight(c.Lighter, 0.70f);
            p.Rect(c.Lighter, 1.20f, 0.29f, 3.15f, 0.29f + px); // quina da saia lateral

            // Vigia traseira deitada, vista de lado como uma faixa escura.
            p.Poly(Glass, 0.66f, 1.07f, 1.22f, 1.44f, 1.30f, 1.44f, 0.75f, 1.07f);

            // Moldura preta dos vidros das duas portas e o para-brisa deitado.
            p.Poly(Black, 1.00f, 1.03f, 1.30f, 1.385f, 1.45f, 1.42f, 2.45f, 1.415f, 2.62f, 1.335f,
                2.92f, 1.13f, 3.10f, 0.995f, 3.05f, 0.93f, 2.00f, 0.965f, 1.05f, 1.00f);
            p.Poly(Glass, 1.08f, 1.03f, 1.34f, 1.365f, 1.47f, 1.395f, 2.00f, 1.395f, 2.00f, 0.98f,
                1.12f, 1.005f);
            p.Poly(Glass, 2.09f, 0.975f, 2.09f, 1.395f, 2.44f, 1.395f, 2.61f, 1.315f, 2.89f, 1.13f,
                3.03f, 1.02f, 3.03f, 0.945f);
            p.Poly(GlassMid, 1.25f, 1.32f, 1.34f, 1.365f, 1.47f, 1.395f, 2.00f, 1.395f, 2.00f, 1.32f);
            p.Poly(GlassMid, 2.09f, 1.32f, 2.09f, 1.395f, 2.44f, 1.395f, 2.61f, 1.315f, 2.62f, 1.32f);
            p.Poly(GlassLight, 1.42f, 1.00f, 1.56f, 1.39f, 1.62f, 1.39f, 1.48f, 1.00f);
            p.Poly(GlassLight, 2.30f, 0.97f, 2.44f, 1.39f, 2.50f, 1.39f, 2.36f, 0.97f);
            p.Poly(GlassMid, 3.16f, 0.99f, 2.52f, 1.415f, 2.46f, 1.415f, 3.10f, 0.995f); // para-brisa

            // Retrovisor da cor do carro sobre o pé preto.
            p.Poly(Black, 2.84f, 0.93f, 2.98f, 0.93f, 2.96f, 0.99f, 2.86f, 1.00f);
            p.Poly(c.Base, 2.86f, 0.90f, 3.03f, 0.92f, 3.02f, 1.04f, 2.89f, 1.05f);
            p.Rect(c.Lighter, 2.90f, 1.04f - px, 3.01f, 1.04f);

            // Recortes das duas portas e do para-lama, com as maçanetas logo à frente das bordas
            // de trás.
            p.Rect(c.Darker, 1.07f, 0.70f, 1.07f + px, 1.00f);
            p.Rect(c.Darker, 2.045f, 0.28f, 2.045f + px, 0.965f);
            p.Poly(c.Darker, 3.10f, 0.30f, 3.10f + px, 0.30f, 3.12f + px, 0.99f, 3.12f, 0.99f);
            p.Rect(c.Darker, 1.15f, 0.30f, 3.10f, 0.30f + px);
            p.Rect(c.Dark, 1.12f, 0.93f, 1.30f, 0.955f);
            p.Rect(c.Darker, 1.12f, 0.93f, 1.30f, 0.93f + px);
            p.Rect(c.Dark, 2.09f, 0.915f, 2.25f, 0.94f);
            p.Rect(c.Darker, 2.09f, 0.915f, 2.25f, 0.915f + px);

            // Tampa do tanque quadrada no paralama traseiro.
            p.Rect(c.Darker, 0.58f, 0.80f, 0.72f, 0.80f + px);
            p.Rect(c.Darker, 0.58f, 0.87f, 0.72f, 0.87f + px);
            p.Rect(c.Darker, 0.58f, 0.80f, 0.58f + px, 0.87f);
            p.Rect(c.Darker, 0.72f, 0.80f, 0.72f + px, 0.87f);

            // Emendas dos para-choques.
            p.Line(c.Darker, 0.10f, 0.75f, 0.78f, 0.74f);
            p.Line(c.Darker, 3.98f, 0.56f, length, 0.55f);

            // Caixas de roda grandes, com folga acima do pneu.
            p.Ellipse(Well, rear, 0.30f, 0.40f, 0.42f);
            p.Ellipse(Well, front, 0.30f, 0.39f, 0.40f);

            // Lanterna traseira dobrando o canto: vermelha com a parte clara de dentro.
            p.Poly(LampRed, 0.09f, 0.76f, 0.115f, 0.90f, 0.34f, 0.90f, 0.31f, 0.78f);
            p.Poly(LampClear, 0.12f, 0.80f, 0.13f, 0.87f, 0.22f, 0.87f, 0.21f, 0.80f);
            p.Rect(c.Darker, 0.09f, 0.76f - px, 0.31f, 0.76f);

            // Farol comprido acompanhando o capô e a entrada de ar escura no para-choque.
            p.Poly(LampClear, 3.99f, 0.70f, 4.30f, 0.665f, 4.40f, 0.60f, 4.05f, 0.58f);
            p.Poly(LampBlue, 4.12f, 0.66f, 4.26f, 0.645f, 4.28f, 0.61f, 4.14f, 0.60f);
            p.Poly(Black, 4.23f, 0.35f, 4.23f, 0.46f, 4.38f, 0.47f, 4.42f, 0.40f, 4.38f, 0.34f);
            p.Rect(BlackLight, 4.25f, 0.46f - px, 4.37f, 0.46f);

            // Difusor escuro embaixo do para-choque traseiro.
            p.Rect(Black, 0.04f, 0.27f, 0.62f, 0.33f);

            p.ClipToBody();

            // Aerofólio grande da cor do carro: lâmina no alto, presa nas pontas da tampa.
            p.Poly(c.Base, 0.04f, 1.24f, 0.04f, 1.30f, 0.07f, 1.322f, 0.26f, 1.292f, 0.60f, 1.075f,
                0.16f, 1.05f);
            p.Poly(c.Dark, 0.12f, 1.24f, 0.26f, 1.255f, 0.56f, 1.08f, 0.30f, 1.075f);
            p.Line(c.Lighter, 0.07f, 1.318f, 0.26f, 1.29f);
            p.Line(c.Darker, 0.04f, 1.255f, 0.24f, 1.265f);

            // Ponteira grossa do escapamento saindo debaixo do difusor.
            p.Rect(Chrome, 0.12f, 0.23f, 0.30f, 0.285f);
            p.Rect(Black, 0.12f, 0.23f, 0.12f + px, 0.285f);
        }
    }
}
