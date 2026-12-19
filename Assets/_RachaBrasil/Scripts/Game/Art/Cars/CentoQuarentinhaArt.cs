using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Cento e Quarentinha Rallye: o 147 de 2 portas de 1980 na versão Rallye. A forma foi traçada numa
    /// vista de lado sem perspectiva: curto e alto, traseira reta embaixo e tampa bem inclinada até o
    /// teto, saída de ar na coluna, vidro lateral traseiro, porta comprida com quebra-vento e o capô
    /// curto. Da versão Rallye ficam os para-choques pretos, o spoiler embaixo da frente, o farol
    /// auxiliar e a faixa preta lateral com o letreiro; rodas de aço com a fileira de furos redondos.
    /// Medidas da ficha: 2,225 m de entre-eixos e 1,35 m de altura; o comprimento ficou o do traçado,
    /// 3,58 m.
    /// </summary>
    internal static class CentoQuarentinhaArt
    {
        private static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        private static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        private static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        private static readonly Color32 Chrome = new Color32(178, 182, 190, 255);
        private static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        private static readonly Color32 Well = new Color32(16, 16, 20, 255);
        private static readonly Color32 Black = new Color32(24, 24, 28, 255);
        private static readonly Color32 BlackLight = new Color32(56, 56, 62, 255);
        private static readonly Color32 LampRed = new Color32(166, 20, 24, 255);
        private static readonly Color32 LampAmber = new Color32(232, 128, 36, 255);
        private static readonly Color32 LampClear = new Color32(214, 222, 228, 255);

        public static CarBlueprint Create()
        {
            return new CarBlueprint
            {
                carId = "cento_quarentinha_rallye",
                inspiration = "Fiat 147 Rallye 1980 (2 portas)",
                widthM = 1.545f,
                heightM = 1.35f,
                wheelbaseM = 2.225f,
                rearOverhangM = 0.705f,
                frontOverhangM = 0.653f,
                drawSide = DrawSide,
                drawWheel = CarWheelArt.SteelRoundHoles
            };
        }

        private static void DrawSide(BlueprintPainter p, CarPaint c)
        {
            float rear = p.RearAxleX;   // 0,705
            float front = p.FrontAxleX; // 2,93
            float length = front + 0.653f;
            float px = p.Pixel;

            // Lataria: traseira reta embaixo, tampa bem inclinada até o teto, teto reto, para-brisa
            // deitado e o capô curto caindo até o farol.
            p.Poly(c.Base,
                0.42f, 0.302f, 0.15f, 0.302f, 0.12f, 0.37f, 0.067f, 0.403f, 0.067f, 0.706f, 0.075f, 0.723f,
                0.117f, 0.773f, 0.3f, 0.924f, 0.5f, 1.076f, 0.7f, 1.245f, 0.75f, 1.277f, 0.817f, 1.31f,
                1f, 1.336f, 1.3f, 1.344f, 1.9f, 1.344f, 2f, 1.341f, 2.12f, 1.32f, 2.167f, 1.3f, 2.583f, 0.899f,
                2.633f, 0.882f, 2.9f, 0.865f, 3.233f, 0.832f, 3.4f, 0.798f, 3.483f, 0.764f, 3.533f, 0.723f,
                3.54f, 0.625f, 3.533f, 0.504f, 3.5f, 0.403f, 3.3f, 0.333f, 3.233f, 0.302f, 2.62f, 0.222f,
                1.05f, 0.222f, 1f, 0.302f);
            p.SealBody();

            // Luz: o ombro pega o céu, a parte de baixo entra para dentro e escurece.
            p.Rect(c.Light, 0f, 0.756f, length, 0.882f);
            p.Rect(PlaceholderArt.Shade(c.Base, 0.88f), 0f, 0f, length, 0.504f);
            p.Rect(c.Dark, 0f, 0f, length, 0.302f);
            p.Rect(c.Light, 0.85f, 1.28f, 2.15f, 1.411f); // teto
            p.TopLight(c.Lighter, 0.706f);
            p.Rect(c.Lighter, 0.10f, 0.867f - px, 3.50f, 0.867f);

            // Vidro traseiro inclinado aparece de lado como uma fatia junto ao contorno.
            p.Poly(GlassMid, 0.3f, 0.937f, 0.75f, 1.295f, 0.785f, 1.295f, 0.335f, 0.937f);

            // Vidro lateral traseiro, vidro da porta com quebra-vento e o para-brisa.
            p.Poly(Black, 0.665f, 0.882f, 0.665f, 0.927f, 0.93f, 1.25f, 1.455f, 1.25f, 1.455f, 0.882f);
            p.Poly(Glass, 0.69f, 0.897f, 0.69f, 0.927f, 0.945f, 1.235f, 1.44f, 1.235f, 1.44f, 0.897f);
            p.Poly(Black, 1.505f, 0.872f, 1.505f, 1.25f, 2.1f, 1.25f, 2.31f, 0.872f);
            p.Poly(Glass, 1.52f, 0.887f, 1.52f, 1.235f, 2.09f, 1.235f, 2.285f, 0.887f);
            // Reflexos.
            p.Poly(GlassMid, 0.86f, 1.129f, 0.945f, 1.235f, 1.44f, 1.235f, 1.44f, 1.129f);
            p.Poly(GlassMid, 1.52f, 1.129f, 1.52f, 1.235f, 2.09f, 1.235f, 2.18f, 1.129f);
            p.Poly(GlassLight, 1.05f, 0.897f, 1.17f, 1.235f, 1.22f, 1.235f, 1.1f, 0.897f);
            p.Poly(GlassLight, 1.7f, 0.887f, 1.82f, 1.235f, 1.87f, 1.235f, 1.75f, 0.887f);
            p.Rect(Black, 2.05f, 0.887f, 2.075f, 1.235f); // haste do quebra-vento
            p.Poly(GlassMid, 2.575f, 0.897f, 2.165f, 1.29f, 2.13f, 1.29f, 2.53f, 0.897f);
            p.Rect(c.Dark, 0.85f, 1.265f, 2.13f, 1.265f + px); // calha do teto

            // Saída de ar na coluna traseira.
            p.Poly(Black, 0.617f, 0.983f, 0.692f, 0.874f, 0.65f, 0.874f, 0.583f, 0.924f);
            p.Line(BlackLight, 0.60f, 0.937f, 0.665f, 0.882f);

            // Porta, maçaneta preta e retrovisor preto.
            p.Rect(c.Darker, 1.442f, 0.302f, 1.442f + px, 0.874f);
            p.Line(c.Darker, 2.467f, 0.857f, 2.508f, 0.739f);
            p.Line(c.Darker, 2.508f, 0.739f, 2.475f, 0.302f);
            p.Rect(c.Darker, 1.442f, 0.302f, 2.475f, 0.302f + px);
            p.Rect(Black, 1.475f, 0.759f, 1.633f, 0.803f);
            p.Rect(BlackLight, 1.475f, 0.803f - px, 1.633f, 0.803f);
            p.Rect(Black, 2.33f, 0.832f, 2.36f, 0.897f);
            p.Poly(Black, 2.3f, 0.897f, 2.375f, 0.897f, 2.375f, 0.975f, 2.31f, 0.975f);

            // Linha do capô que abraça o para-lama e pisca lateral âmbar.
            p.Line(c.Darker, 2.635f, 0.882f, 2.667f, 0.714f);
            p.Line(c.Darker, 2.667f, 0.714f, 3.417f, 0.672f);
            p.Rect(LampAmber, 2.558f, 0.642f, 2.617f, 0.672f);

            // Faixa preta lateral da versão Rallye, com o letreiro na frente.
            p.Rect(Black, 1.0f, 0.446f, 2.483f, 0.487f);
            p.Rect(Chrome, 2.38f, 0.456f, 2.465f, 0.477f);

            // Caixas de roda.
            p.Ellipse(Well, rear, 0.281f, 0.32f, 0.345f);
            p.Ellipse(Well, front, 0.281f, 0.315f, 0.345f);

            // Lanterna traseira vertical no canto e farol com pisca no bico.
            p.Rect(Black, 0.053f, 0.529f, 0.15f, 0.685f);
            p.Rect(LampAmber, 0.06f, 0.605f, 0.143f, 0.677f);
            p.Rect(LampRed, 0.06f, 0.537f, 0.143f, 0.605f);
            p.Rect(Chrome, 3.49f, 0.521f, 3.54f, 0.672f);
            p.Rect(LampClear, 3.50f, 0.585f, 3.54f, 0.662f);
            p.Rect(LampAmber, 3.50f, 0.531f, 3.54f, 0.58f);

            p.ClipToBody();

            // Para-choques pretos envolventes até as caixas de roda.
            p.Poly(Black, 0f, 0.37f, 0f, 0.474f, 0.04f, 0.504f, 0.42f, 0.504f, 0.45f, 0.444f, 0.43f, 0.37f);
            p.Rect(BlackLight, 0.04f, 0.504f - px, 0.42f, 0.504f);
            p.Poly(Black, 3.217f, 0.37f, 3.2f, 0.444f, 3.23f, 0.496f, 3.56f, 0.496f, 3.583f, 0.464f,
                3.583f, 0.393f, 3.55f, 0.37f);
            p.Rect(BlackLight, 3.23f, 0.496f - px, 3.56f, 0.496f);

            // Spoiler preto embaixo da frente e farol auxiliar da versão Rallye.
            p.Poly(Black, 3.3f, 0.37f, 3.33f, 0.252f, 3.4f, 0.227f, 3.467f, 0.237f, 3.467f, 0.37f);
            p.Rect(Black, 3.508f, 0.269f, 3.575f, 0.361f);
            p.Rect(LampClear, 3.56f, 0.282f, 3.583f, 0.348f);

            // Escapamento.
            p.Rect(ChromeDark, 0.083f, 0.255f, 0.283f, 0.285f);
            p.Rect(Black, 0.083f, 0.255f, 0.083f + px, 0.285f);
        }
    }
}
