using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Cores e peças comuns aos projetos de carro de lado (vidros com reflexo, recorte de porta,
    /// maçaneta, caixa de roda, para-choque), para os carros novos não repetirem o mesmo código.
    /// Medidas sempre em metros, como no resto do <see cref="BlueprintPainter"/>.
    /// </summary>
    internal static class CarArtKit
    {
        public static readonly Color32 Glass = new Color32(38, 54, 70, 255);
        public static readonly Color32 GlassMid = new Color32(62, 86, 106, 255);
        public static readonly Color32 GlassLight = new Color32(118, 150, 168, 255);
        public static readonly Color32 Chrome = new Color32(186, 190, 198, 255);
        public static readonly Color32 ChromeDark = new Color32(98, 102, 112, 255);
        public static readonly Color32 Well = new Color32(16, 16, 20, 255);
        public static readonly Color32 Black = new Color32(24, 24, 28, 255);
        public static readonly Color32 BlackLight = new Color32(56, 56, 62, 255);
        public static readonly Color32 Grey = new Color32(84, 86, 92, 255);
        public static readonly Color32 GreyLight = new Color32(118, 120, 126, 255);
        public static readonly Color32 LampRed = new Color32(166, 20, 24, 255);
        public static readonly Color32 LampAmber = new Color32(232, 128, 36, 255);
        public static readonly Color32 LampClear = new Color32(214, 222, 228, 255);

        /// <summary>
        /// Vidro lateral: o polígono em <see cref="Glass"/>, uma faixa mais clara no alto (até
        /// <paramref name="topBandM"/> abaixo da linha de cima) e um risco de reflexo inclinado.
        /// </summary>
        public static void Pane(BlueprintPainter p, float x0, float x1, float y0, float y1, float topBandM,
            float frontSlopeM = 0f, float rearSlopeM = 0f)
        {
            // Polígono: base reta de x0 a x1; no alto, recua rearSlope atrás e frontSlope na frente.
            p.Poly(Glass, x0, y0, x0 + rearSlopeM, y1, x1 - frontSlopeM, y1, x1, y0);
            float band = y1 - topBandM;
            float k0 = rearSlopeM * (band - y0) / Mathf.Max(0.001f, y1 - y0);
            float k1 = frontSlopeM * (band - y0) / Mathf.Max(0.001f, y1 - y0);
            p.Poly(GlassMid, x0 + k0, band, x0 + rearSlopeM, y1, x1 - frontSlopeM, y1, x1 - k1, band);
            float w = x1 - x0;
            if (w < 0.25f) return;
            float sx = x0 + rearSlopeM + w * 0.28f;
            p.Poly(GlassLight, sx, y0, sx + 0.12f, y1, sx + 0.17f, y1, sx + 0.05f, y0);
        }

        /// <summary>Recorte de porta: as duas emendas verticais e a de baixo.</summary>
        public static void Door(BlueprintPainter p, CarPaint c, float rearX, float frontX, float bottomY, float topY)
        {
            float px = p.Pixel;
            p.Rect(c.Darker, rearX, bottomY, rearX + px, topY);
            p.Rect(c.Darker, frontX, bottomY, frontX + px, topY);
            p.Rect(c.Darker, rearX, bottomY, frontX, bottomY + px);
        }

        /// <summary>Maçaneta embutida, com a sombra embaixo.</summary>
        public static void Handle(BlueprintPainter p, CarPaint c, float x, float y, Color32 color)
        {
            p.Rect(color, x, y, x + 0.13f, y + 0.025f);
            p.Rect(c.Dark, x, y - p.Pixel, x + 0.13f, y);
        }

        /// <summary>Retrovisor de lado: base e espelho.</summary>
        public static void Mirror(BlueprintPainter p, Color32 color, float x, float y)
        {
            p.Poly(color, x - 0.07f, y, x + 0.07f, y, x + 0.06f, y + 0.09f, x - 0.05f, y + 0.10f);
            p.Rect(PlaceholderArt.Shade(color, 1.3f), x - 0.05f, y + 0.10f - p.Pixel, x + 0.05f, y + 0.10f);
        }

        /// <summary>Caixa de roda: elipse escura centrada um pouco acima do eixo.</summary>
        public static void Wells(BlueprintPainter p, float rx, float ryRear, float ryFront, float cy)
        {
            p.Ellipse(Well, p.RearAxleX, cy, rx, ryRear);
            p.Ellipse(Well, p.FrontAxleX, cy, rx, ryFront);
        }

        /// <summary>
        /// Arco da caixa de roda saltado (para-lama alargado): uma meia-lua de tom escuro em volta
        /// da caixa. Desenhar antes de <see cref="Wells"/>.
        /// </summary>
        public static void Flares(BlueprintPainter p, Color32 color, float rx, float ry, float cy)
        {
            p.Ellipse(color, p.RearAxleX, cy, rx, ry);
            p.Ellipse(color, p.FrontAxleX, cy, rx, ry);
        }

        /// <summary>Para-choque traseiro envolvente (polígono simples com o brilho em cima).</summary>
        public static void RearBumper(BlueprintPainter p, Color32 color, float depth, float y0, float y1)
        {
            p.Poly(color, 0f, y0 + 0.02f, 0f, y1 - 0.02f, 0.03f, y1, depth, y1, depth, y0, 0.04f, y0);
            p.Rect(PlaceholderArt.Shade(color, 1.35f), 0.03f, y1 - p.Pixel, depth, y1);
        }

        /// <summary>Para-choque dianteiro envolvente, de <paramref name="startX"/> até o bico.</summary>
        public static void FrontBumper(BlueprintPainter p, Color32 color, float startX, float length, float y0,
            float y1)
        {
            p.Poly(color, startX, y0, startX, y1, length - 0.03f, y1, length, y1 - 0.03f, length, y0 + 0.04f,
                length - 0.06f, y0);
            p.Rect(PlaceholderArt.Shade(color, 1.35f), startX, y1 - p.Pixel, length - 0.03f, y1);
        }

        /// <summary>
        /// Lanterna com contorno escuro: o polígono (pontos em metros) por fora e a lente um pixel do
        /// desenho para dentro.
        /// </summary>
        public static void Lamp(BlueprintPainter p, params float[] pts)
        {
            p.Poly(new Color32(40, 10, 12, 255), pts);
            float cx = 0f, cy = 0f;
            int n = pts.Length / 2;
            for (int i = 0; i < n; i++) { cx += pts[2 * i]; cy += pts[2 * i + 1]; }
            cx /= n;
            cy /= n;
            var inner = new float[pts.Length];
            for (int i = 0; i < n; i++)
            {
                inner[2 * i] = pts[2 * i] + System.Math.Sign(cx - pts[2 * i]) * p.Pixel;
                inner[2 * i + 1] = pts[2 * i + 1] + System.Math.Sign(cy - pts[2 * i + 1]) * p.Pixel;
            }
            p.Poly(LampRed, inner);
        }

        /// <summary>Ponteira redonda cromada saindo por baixo do para-choque.</summary>
        public static void ExhaustTip(BlueprintPainter p, float x, float y)
        {
            p.Ellipse(ChromeDark, x, y, 0.045f, 0.032f);
            p.Ellipse(Chrome, x + 0.005f, y + 0.005f, 0.032f, 0.022f);
            p.Ellipse(Black, x + 0.008f, y, 0.02f, 0.014f);
        }

        /// <summary>Ponteira do escapamento saindo por baixo da traseira.</summary>
        public static void Exhaust(BlueprintPainter p, float x0, float x1, float y0, float y1)
        {
            p.Rect(ChromeDark, x0, y0, x1, y1);
            p.Rect(Black, x0, y0, x0 + p.Pixel, y1);
        }
    }
}
