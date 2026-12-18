using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Chevettinho S/R: o Chevette hatch de 2 portas de 1981 na versão esportiva S/R, com a tampa
    /// traseira caindo direto do teto, o vidro lateral traseiro comprido, o quebra-vento na porta,
    /// para-choques pretos e a faixa lateral da versão. Medidas tiradas de uma foto de perfil de um
    /// hatch brasileiro, na escala do entre-eixos de fábrica (2,395 m).
    /// </summary>
    internal static class ChevettinhoSrArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 BlackLight = new Color32(56, 56, 62, 255);
        private static readonly Color32 Stripe = new Color32(224, 150, 34, 255);
        private static readonly Color32 StripeDark = new Color32(176, 52, 30, 255);
        private static readonly Color32 LampRed = new Color32(166, 20, 24, 255);
        private static readonly Color32 LampAmber = new Color32(232, 128, 36, 255);
        private static readonly Color32 LampClear = new Color32(214, 222, 228, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "chevettinho_sr",
                inspiration = "Chevrolet Chevette S/R 1.6 1981 (hatch 2 portas)",
                widthM = 1.57f,
                heightM = 1.30f,
                wheelbaseM = 2.395f,
                rearOverhangM = 0.74f,
                frontOverhangM = 0.67f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.Rally
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,74
            float front = p.FrontAxleX; // 3,135
            float length = front + 0.67f;
            float px = p.Pixel;

            // Lataria: traseira alta, tampa inclinada até o teto reto, para-brisa deitado e o capô
            // longo e baixo descendo até o bico.
            p.Poly(c.Base,
                0.02f, 0.40f, 0.021f, 0.70f, 0.053f, 0.885f, 0.10f, 0.964f, 0.288f, 1.121f, 0.508f, 1.215f,
                0.696f, 1.255f, 0.884f, 1.268f, 2.077f, 1.268f, 2.171f, 1.237f, 2.391f, 1.073f, 2.579f, 0.885f,
                3.019f, 0.829f, 3.49f, 0.766f, 3.646f, 0.734f, 3.709f, 0.659f, 3.747f, 0.54f, 3.756f, 0.446f,
                3.69f, 0.26f, 3.458f, 0.23f, 0.445f, 0.23f, 0.068f, 0.30f);
            p.SealBody();

            p.Rect(c.Light, 0f, 0.80f, length, 0.90f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.44f);
            p.TopLight(c.Lighter, 0.72f);
            p.Rect(c.Lighter, 0.06f, 0.885f - px, 2.58f, 0.885f); // vinco embaixo dos vidros

            // Vidros: lateral traseiro comprido, coluna do meio, vidro da porta e quebra-vento.
            p.Poly(Black, 0.50f, 0.96f, 0.66f, 1.13f, 0.86f, 1.215f, 2.06f, 1.22f, 2.15f, 1.19f,
                2.38f, 1.02f, 2.50f, 0.93f, 0.60f, 0.93f);
            p.Poly(Glass, 0.60f, 0.965f, 0.74f, 1.11f, 0.90f, 1.19f, 1.45f, 1.19f, 1.45f, 0.965f);
            p.Poly(Glass, 1.53f, 0.965f, 1.53f, 1.195f, 2.05f, 1.195f, 2.05f, 0.965f);
            p.Poly(Glass, 2.10f, 0.965f, 2.10f, 1.18f, 2.14f, 1.18f, 2.36f, 1.015f, 2.42f, 0.965f);
            p.Poly(GlassMid, 0.86f, 1.13f, 0.90f, 1.19f, 1.45f, 1.19f, 1.45f, 1.13f);
            p.Poly(GlassMid, 1.53f, 1.13f, 1.53f, 1.195f, 2.05f, 1.195f, 2.05f, 1.13f);
            p.Poly(GlassLight, 0.98f, 0.965f, 1.10f, 1.19f, 1.15f, 1.19f, 1.03f, 0.965f);
            p.Poly(GlassLight, 1.70f, 0.965f, 1.82f, 1.195f, 1.87f, 1.195f, 1.75f, 0.965f);
            p.Rect(Black, 2.05f, 0.965f, 2.10f, 1.19f); // haste do quebra-vento
            p.Poly(GlassMid, 2.62f, 0.89f, 2.20f, 1.225f, 2.16f, 1.225f, 2.56f, 0.89f); // para-brisa

            // Retrovisor preto na quina do quebra-vento.
            p.Poly(Black, 2.30f, 0.93f, 2.44f, 0.93f, 2.42f, 1.03f, 2.32f, 1.035f);
            p.Rect(BlackLight, 2.32f, 1.03f - px, 2.41f, 1.03f);

            // Recortes da porta (frente reta, atrás reta até o vidro), maçaneta embutida.
            p.Rect(c.Darker, 1.465f, 0.25f, 1.465f + px, 0.965f);
            p.Poly(c.Darker, 2.61f, 0.30f, 2.61f + px, 0.30f, 2.60f + px, 0.885f, 2.60f, 0.885f);
            p.Rect(c.Darker, 1.465f, 0.25f, 2.61f, 0.25f + px);
            p.Rect(ChromeDark, 1.56f, 0.88f, 1.685f, 0.905f);
            p.Rect(c.Dark, 1.56f, 0.88f - px, 1.685f, 0.88f);

            // Tampa do tanque redonda na lateral traseira.
            p.Ellipse(ChromeDark, 0.40f, 0.79f, 0.05f, 0.05f);
            p.Ellipse(Chrome, 0.40f, 0.79f, 0.05f - px, 0.05f - px);

            // Faixa lateral da S/R: dois filetes acompanhando a parte de baixo, com o letreiro na porta.
            p.Rect(Stripe, 0.10f, 0.40f, 3.70f, 0.42f);
            p.Rect(StripeDark, 0.10f, 0.37f, 3.70f, 0.385f);
            p.Rect(Stripe, 2.25f, 0.43f, 2.50f, 0.47f);

            // Caixas de roda justas no pneu.
            p.Ellipse(Well, rear, 0.28f, 0.36f, 0.38f);
            p.Ellipse(Well, front, 0.28f, 0.36f, 0.40f);

            // Lanterna alta na traseira e farol retangular no bico.
            p.Rect(LampRed, 0.021f, 0.72f, 0.09f, 0.86f);
            p.Rect(LampAmber, 0.021f, 0.69f, 0.09f, 0.72f);
            p.Rect(LampClear, 3.70f, 0.56f, 3.75f, 0.66f);
            p.Rect(LampAmber, 3.66f, 0.47f, 3.74f, 0.52f);

            p.ClipToBody();

            // Para-choques pretos com ponteira de borracha.
            p.Poly(Black, 0f, 0.40f, 0f, 0.57f, 0.30f, 0.57f, 0.34f, 0.53f, 0.34f, 0.43f, 0.30f, 0.40f);
            p.Rect(BlackLight, 0f, 0.57f - px, 0.30f, 0.57f);
            p.Poly(Black, 3.46f, 0.45f, 3.46f, 0.59f, 3.78f, 0.59f, length, 0.55f, length, 0.46f,
                3.76f, 0.43f);
            p.Rect(BlackLight, 3.46f, 0.59f - px, 3.78f, 0.59f);

            // Escapamento saindo por baixo da traseira.
            p.Rect(ChromeDark, 0.14f, 0.25f, 0.32f, 0.29f);
            p.Rect(Black, 0.14f, 0.25f, 0.14f + px, 0.29f);
        }
    }
}
