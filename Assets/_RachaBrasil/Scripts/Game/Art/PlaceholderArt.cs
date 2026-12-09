using System.Collections.Generic;
using RachaBrasil.Data;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>Medidas do desenho lateral de um carro, em pixels do próprio desenho.</summary>
    public struct CarSideMetrics
    {
        public float groundY;
        public float centerX;
        public float rearAxleX;
        public float frontAxleX;
        public float axleY;
        public float tireRadiusPx;
        public float rearEndX;
        public float lengthM;
        public float heightM;
    }

    /// <summary>Sprites da vista lateral de um carro e onde ficam os eixos (metros, a partir do pivô).</summary>
    public sealed class CarSideArt
    {
        public Sprite body;
        public Sprite wheel;
        /// <summary>Centro da roda traseira, em metros a partir do pivô (meio do carro, no chão).</summary>
        public Vector2 rearAxle;
        public Vector2 frontAxle;
        public float wheelRadiusM;
        public float lengthM;
        public float heightM;
    }

    /// <summary>Sprites da vista traseira de um carro.</summary>
    public sealed class CarRearArt
    {
        public Sprite body;
        public Sprite tires;
        public float widthM;
        public float heightM;
    }

    /// <summary>
    /// Arte provisória desenhada por código, para o jogo rodar antes de existir pixel art de
    /// verdade. Cada carro ganha uma silhueta conforme <see cref="CarBodyStyle"/> e a cor de
    /// <see cref="CarData.paintColor"/>. Quando o <see cref="CarData"/> tiver sprites próprios
    /// (<c>sideSprite</c>, <c>wheelSprite</c>, <c>rearSprite</c>), eles são usados no lugar.
    ///
    /// Convenção: 1 unidade do mundo = 1 metro. Vista lateral a 24 px/m; vista traseira a 40 px/m.
    /// Os métodos <c>Draw...</c> só pintam pixels (testáveis fora do Unity); os <c>Create...</c>
    /// transformam em sprites.
    /// </summary>
    public static class PlaceholderArt
    {
        public const float SidePpu = 24f;
        public const float RearPpu = 40f;

        private static readonly Color32 Clear = new Color32(0, 0, 0, 0);
        private static readonly Color32 OutlineColor = new Color32(14, 14, 20, 255);
        private static readonly Color32 Glass = new Color32(46, 66, 88, 255);
        private static readonly Color32 GlassLight = new Color32(96, 128, 152, 255);
        private static readonly Color32 Rubber = new Color32(26, 26, 30, 255);
        private static readonly Color32 Rim = new Color32(172, 172, 178, 255);
        private static readonly Color32 Chrome = new Color32(160, 162, 168, 255);

        private static readonly Dictionary<string, Sprite> SpriteCache = new Dictionary<string, Sprite>();

        // =====================================================================
        //  UTILIDADES DE COR
        // =====================================================================

        public static Color32 Shade(Color32 color, float factor)
        {
            return new Color32(
                (byte)Mathf.Clamp(Mathf.RoundToInt(color.r * factor), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(color.g * factor), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(color.b * factor), 0, 255),
                color.a);
        }

        public static Color32 Mix(Color32 a, Color32 b, float t)
        {
            t = Mathf.Clamp01(t);
            return new Color32(
                (byte)Mathf.RoundToInt(a.r + (b.r - a.r) * t),
                (byte)Mathf.RoundToInt(a.g + (b.g - a.g) * t),
                (byte)Mathf.RoundToInt(a.b + (b.b - a.b) * t),
                (byte)Mathf.RoundToInt(a.a + (b.a - a.a) * t));
        }

        /// <summary>Número pseudoaleatório estável (0..255) para texturas: mesmo (x, y) dá sempre o mesmo valor.</summary>
        public static int Hash(int x, int y)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                return (int)((h ^ (h >> 16)) & 255u);
            }
        }

        public static Color32 ToColor32(Color color)
        {
            return new Color32(
                (byte)Mathf.Clamp(Mathf.RoundToInt(color.r * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(color.g * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(color.b * 255f), 0, 255),
                255);
        }

        // =====================================================================
        //  CARRO — VISTA LATERAL
        // =====================================================================

        // Perfis da carroceria: pares (u, v). u = 0 na traseira, 1 na frente; v = 0 na soleira, 1 no teto.
        private static readonly float[] ProfileHatch =
        {
            0.00f, 0.00f, 0.00f, 0.34f, 0.02f, 0.62f, 0.07f, 0.66f, 0.17f, 1.00f, 0.56f, 1.00f,
            0.72f, 0.64f, 0.97f, 0.56f, 1.00f, 0.42f, 1.00f, 0.00f
        };

        private static readonly float[] ProfileSeda =
        {
            0.00f, 0.00f, 0.00f, 0.36f, 0.01f, 0.62f, 0.20f, 0.65f, 0.30f, 1.00f, 0.58f, 1.00f,
            0.72f, 0.65f, 0.97f, 0.57f, 1.00f, 0.42f, 1.00f, 0.00f
        };

        private static readonly float[] ProfileFastback =
        {
            0.00f, 0.00f, 0.00f, 0.38f, 0.02f, 0.64f, 0.10f, 0.70f, 0.38f, 1.00f, 0.57f, 1.00f,
            0.70f, 0.65f, 0.97f, 0.57f, 1.00f, 0.42f, 1.00f, 0.00f
        };

        private static readonly float[] ProfileBesouro =
        {
            0.00f, 0.00f, 0.00f, 0.22f, 0.03f, 0.44f, 0.10f, 0.62f, 0.20f, 0.84f, 0.30f, 0.96f,
            0.42f, 1.00f, 0.54f, 0.97f, 0.63f, 0.82f, 0.70f, 0.62f, 0.86f, 0.55f, 0.96f, 0.42f,
            1.00f, 0.24f, 1.00f, 0.00f
        };

        private static readonly float[] ProfileEsportivo =
        {
            0.00f, 0.00f, 0.00f, 0.40f, 0.01f, 0.66f, 0.08f, 0.72f, 0.30f, 1.00f, 0.50f, 1.00f,
            0.68f, 0.66f, 0.95f, 0.52f, 1.00f, 0.36f, 1.00f, 0.00f
        };

        private static void GetSideProportions(CarBodyStyle style, out float[] profile, out float rearOverhang,
            out float frontOverhang, out float roofM, out float clearanceM, out float belt)
        {
            switch (style)
            {
                case CarBodyStyle.Seda:
                    profile = ProfileSeda;
                    rearOverhang = 0.40f;
                    frontOverhang = 0.33f;
                    roofM = 1.38f;
                    clearanceM = 0.20f;
                    belt = 0.65f;
                    break;
                case CarBodyStyle.Fastback:
                    profile = ProfileFastback;
                    rearOverhang = 0.40f;
                    frontOverhang = 0.35f;
                    roofM = 1.34f;
                    clearanceM = 0.20f;
                    belt = 0.66f;
                    break;
                case CarBodyStyle.Besouro:
                    profile = ProfileBesouro;
                    rearOverhang = 0.36f;
                    frontOverhang = 0.30f;
                    roofM = 1.50f;
                    clearanceM = 0.22f;
                    belt = 0.62f;
                    break;
                case CarBodyStyle.Esportivo:
                    profile = ProfileEsportivo;
                    rearOverhang = 0.36f;
                    frontOverhang = 0.38f;
                    roofM = 1.26f;
                    clearanceM = 0.14f;
                    belt = 0.67f;
                    break;
                default:
                    profile = ProfileHatch;
                    rearOverhang = 0.27f;
                    frontOverhang = 0.34f;
                    roofM = 1.40f;
                    clearanceM = 0.20f;
                    belt = 0.65f;
                    break;
            }
        }

        /// <summary>Comprimento aproximado do carro (m), pela silhueta e pelo entre-eixos.</summary>
        public static float EstimateLengthM(CarBodyStyle style, float wheelbaseM)
        {
            float[] profile;
            float rear, front, roof, clearance, belt;
            GetSideProportions(style, out profile, out rear, out front, out roof, out clearance, out belt);
            return wheelbaseM * (1f + rear + front);
        }

        /// <summary>Desenha a carroceria de lado (sem as rodas), virada para a direita.</summary>
        public static PixelCanvas DrawCarSide(CarBodyStyle style, Color32 paint, float wheelbaseM,
            float tireDiameterM, out CarSideMetrics metrics)
        {
            float[] profile;
            float rearOverhang, frontOverhang, roofM, clearanceM, belt;
            GetSideProportions(style, out profile, out rearOverhang, out frontOverhang, out roofM, out clearanceM, out belt);

            const int margin = 2;
            const int ground = 1;
            int wheelbasePx = Mathf.RoundToInt(wheelbaseM * SidePpu);
            int rearPx = Mathf.RoundToInt(wheelbaseM * rearOverhang * SidePpu);
            int frontPx = Mathf.RoundToInt(wheelbaseM * frontOverhang * SidePpu);
            int lengthPx = rearPx + wheelbasePx + frontPx;
            int clearancePx = Mathf.RoundToInt(clearanceM * SidePpu);
            int roofPx = Mathf.RoundToInt(roofM * SidePpu);
            int bodyHeight = roofPx - clearancePx;
            int bodyY0 = ground + clearancePx;
            float tireRadius = Mathf.Max(4f, tireDiameterM * SidePpu * 0.5f);

            var canvas = new PixelCanvas(lengthPx + margin * 2, ground + roofPx + 3);
            int width = canvas.Width;
            int height = canvas.Height;

            var points = new float[profile.Length];
            for (int i = 0; i < profile.Length; i += 2)
            {
                points[i] = margin + profile[i] * lengthPx;
                points[i + 1] = bodyY0 + profile[i + 1] * bodyHeight;
            }

            canvas.FillPolygon(paint, points);

            var mask = new bool[width * height];
            for (int i = 0; i < mask.Length; i++) mask[i] = canvas.Pixels[i].a != 0;

            // Sombreado: saia escura, friso claro na linha de cintura, teto com brilho.
            int beltRow = bodyY0 + Mathf.RoundToInt((belt - 0.07f) * bodyHeight);
            for (int y = 0; y < height; y++)
            {
                float v = (y - bodyY0) / (float)bodyHeight;
                for (int x = 0; x < width; x++)
                {
                    if (!mask[y * width + x]) continue;
                    Color32 color = paint;
                    if (v < 0.16f) color = Shade(paint, 0.62f);
                    else if (v < 0.30f) color = Shade(paint, 0.82f);
                    else if (y == beltRow) color = Shade(paint, 1.30f);
                    else if (v > belt) color = Shade(paint, 0.92f);
                    bool topEdge = y + 1 >= height || !mask[(y + 1) * width + x];
                    if (topEdge && v > 0.5f) color = Mix(Shade(paint, 1.25f), new Color32(255, 255, 255, 255), 0.25f);
                    canvas.Pixels[y * width + x] = color;
                }
            }

            // Vidros: tudo que fica acima da cintura, recuado da borda da lataria.
            int windowY0 = bodyY0 + Mathf.RoundToInt((belt + 0.04f) * bodyHeight);
            int windowY1 = bodyY0 + Mathf.RoundToInt(0.92f * bodyHeight);
            int windowMinX = int.MaxValue;
            int windowMaxX = int.MinValue;
            for (int y = windowY0; y <= windowY1; y++)
            {
                for (int x = 3; x < width - 3; x++)
                {
                    if (!Inside(mask, width, height, x, y)) continue;
                    if (!Inside(mask, width, height, x - 3, y) || !Inside(mask, width, height, x + 3, y)) continue;
                    if (!Inside(mask, width, height, x, y + 2)) continue;
                    canvas.Pixels[y * width + x] = y >= windowY1 - 1 ? GlassLight : Glass;
                    if (x < windowMinX) windowMinX = x;
                    if (x > windowMaxX) windowMaxX = x;
                }
            }

            // Coluna central (B) e reflexo no vidro.
            if (windowMaxX > windowMinX)
            {
                int pillarX = windowMinX + Mathf.RoundToInt((windowMaxX - windowMinX) * 0.46f);
                for (int y = windowY0; y <= windowY1; y++)
                {
                    for (int x = pillarX; x < pillarX + 2; x++)
                        if (Inside(mask, width, height, x, y)) canvas.Pixels[y * width + x] = Shade(paint, 0.92f);
                    int glint = pillarX + 6 + (y - windowY0);
                    if (glint < width && canvas.Pixels[y * width + glint].Equals(Glass))
                        canvas.Pixels[y * width + glint] = GlassLight;
                }

                // Linha da porta.
                int doorX = pillarX - Mathf.RoundToInt(wheelbasePx * 0.02f);
                for (int y = bodyY0 + 3; y < windowY0 - 1; y++)
                    if (Inside(mask, width, height, doorX, y)) canvas.Pixels[y * width + doorX] = Shade(paint, 0.62f);
            }

            // Caixas de roda.
            float rearAxleX = margin + rearPx;
            float frontAxleX = rearAxleX + wheelbasePx;
            float axleY = ground + tireRadius;
            var wheelWell = new Color32(16, 16, 20, 255);
            FillMasked(canvas, mask, rearAxleX, axleY, tireRadius + 2.5f, wheelWell);
            FillMasked(canvas, mask, frontAxleX, axleY, tireRadius + 2.5f, wheelWell);

            // Para-choques, farol e lanterna.
            int bumperY0 = bodyY0 + Mathf.RoundToInt(0.10f * bodyHeight);
            int bumperY1 = bodyY0 + Mathf.RoundToInt(0.26f * bodyHeight);
            for (int y = bumperY0; y <= bumperY1; y++)
            {
                int rear = EdgeX(mask, width, y, false);
                int front = EdgeX(mask, width, y, true);
                if (rear >= 0)
                    for (int x = rear; x < rear + 3; x++) canvas.SetPixel(x, y, Chrome);
                if (front >= 0)
                    for (int x = front - 2; x <= front; x++) canvas.SetPixel(x, y, Chrome);
            }

            int lightY0 = bodyY0 + Mathf.RoundToInt(0.40f * bodyHeight);
            int lightY1 = bodyY0 + Mathf.RoundToInt(0.54f * bodyHeight);
            for (int y = lightY0; y <= lightY1; y++)
            {
                int rear = EdgeX(mask, width, y, false);
                int front = EdgeX(mask, width, y, true);
                if (rear >= 0)
                    for (int x = rear; x < rear + 2; x++) canvas.SetPixel(x, y, new Color32(214, 34, 30, 255));
                if (front >= 0)
                    for (int x = front - 1; x <= front; x++) canvas.SetPixel(x, y, new Color32(255, 236, 160, 255));
            }

            canvas.Outline(OutlineColor);

            metrics = new CarSideMetrics
            {
                groundY = ground,
                centerX = margin + lengthPx * 0.5f,
                rearAxleX = rearAxleX,
                frontAxleX = frontAxleX,
                axleY = axleY,
                tireRadiusPx = tireRadius,
                rearEndX = margin,
                lengthM = lengthPx / SidePpu,
                heightM = roofPx / SidePpu
            };
            return canvas;
        }

        private static bool Inside(bool[] mask, int width, int height, int x, int y)
        {
            return x >= 0 && y >= 0 && x < width && y < height && mask[y * width + x];
        }

        private static int EdgeX(bool[] mask, int width, int y, bool fromRight)
        {
            if (y < 0 || y * width >= mask.Length) return -1;
            if (fromRight)
            {
                for (int x = width - 1; x >= 0; x--)
                    if (mask[y * width + x]) return x;
            }
            else
            {
                for (int x = 0; x < width; x++)
                    if (mask[y * width + x]) return x;
            }

            return -1;
        }

        private static void FillMasked(PixelCanvas canvas, bool[] mask, float cx, float cy, float radius, Color32 color)
        {
            int x0 = Mathf.FloorToInt(cx - radius);
            int x1 = Mathf.CeilToInt(cx + radius);
            int y0 = Mathf.FloorToInt(cy - radius);
            int y1 = Mathf.CeilToInt(cy + radius);
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    if (!Inside(mask, canvas.Width, canvas.Height, x, y)) continue;
                    float dx = x + 0.5f - cx;
                    float dy = y + 0.5f - cy;
                    if (dx * dx + dy * dy <= radius * radius) canvas.Pixels[y * canvas.Width + x] = color;
                }
            }
        }

        /// <summary>Roda de lado. Os raios deixam a rotação visível.</summary>
        public static PixelCanvas DrawWheel(float tireDiameterM, bool slick)
        {
            int diameter = Mathf.Max(8, Mathf.RoundToInt(tireDiameterM * SidePpu));
            var canvas = new PixelCanvas(diameter + 2, diameter + 2);
            float center = (diameter + 2) * 0.5f;
            float radius = diameter * 0.5f;
            float rimRadius = radius * (slick ? 0.50f : 0.62f);

            canvas.FillCircle(center, center, radius, Rubber);
            canvas.FillCircle(center, center, rimRadius, Rim);
            var spoke = new Color32(70, 70, 78, 255);
            int reach = Mathf.Max(1, Mathf.FloorToInt(rimRadius - 0.5f));
            int c = Mathf.FloorToInt(center);
            canvas.Line(c - reach, c, c + reach, c, spoke);
            canvas.Line(c, c - reach, c, c + reach, spoke);
            canvas.FillCircle(center, center, 1.3f, new Color32(40, 40, 46, 255));
            // Marca de giz na lateral do pneu: ajuda a ver a roda girando.
            canvas.SetPixel(Mathf.FloorToInt(center + radius * 0.80f), c, new Color32(225, 225, 215, 255));
            if (slick) canvas.SetPixel(Mathf.FloorToInt(center - radius * 0.80f), c, new Color32(225, 225, 215, 255));
            return canvas;
        }

        // =====================================================================
        //  CARRO — VISTA TRASEIRA
        // =====================================================================

        public static void GetRearSize(CarBodyStyle style, out float widthM, out float heightM)
        {
            switch (style)
            {
                case CarBodyStyle.Seda:
                    widthM = 1.70f;
                    heightM = 1.38f;
                    break;
                case CarBodyStyle.Fastback:
                    widthM = 1.78f;
                    heightM = 1.34f;
                    break;
                case CarBodyStyle.Besouro:
                    widthM = 1.56f;
                    heightM = 1.50f;
                    break;
                case CarBodyStyle.Esportivo:
                    widthM = 1.88f;
                    heightM = 1.26f;
                    break;
                default:
                    widthM = 1.62f;
                    heightM = 1.40f;
                    break;
            }
        }

        /// <summary>Desenha a traseira do carro (sem os pneus).</summary>
        public static PixelCanvas DrawCarRear(CarBodyStyle style, Color32 paint)
        {
            float widthM, heightM;
            GetRearSize(style, out widthM, out heightM);
            int w = Mathf.RoundToInt(widthM * RearPpu);
            int h = Mathf.RoundToInt(heightM * RearPpu);
            var canvas = new PixelCanvas(w + 2, h + 2);

            int clearance = style == CarBodyStyle.Esportivo ? 6 : 8;
            float beltFraction = style == CarBodyStyle.Esportivo ? 0.62f : (style == CarBodyStyle.Besouro ? 0.50f : 0.57f);
            int belt = Mathf.RoundToInt(h * beltFraction);
            float left = 1f;
            float right = 1f + w;
            float mid = 1f + w * 0.5f;
            float bottom = 1f + clearance;
            float top = 1f + h;

            float topWidth;
            float windowBottom;
            switch (style)
            {
                case CarBodyStyle.Seda:
                    topWidth = 0.70f;
                    windowBottom = 0.30f;
                    break;
                case CarBodyStyle.Fastback:
                    topWidth = 0.66f;
                    windowBottom = 0.14f;
                    break;
                case CarBodyStyle.Esportivo:
                    topWidth = 0.58f;
                    windowBottom = 0.18f;
                    break;
                case CarBodyStyle.Besouro:
                    topWidth = 0.50f;
                    windowBottom = 0.42f;
                    break;
                default:
                    topWidth = 0.80f;
                    windowBottom = 0.10f;
                    break;
            }

            if (style == CarBodyStyle.Besouro)
            {
                // Para-lamas abaulados e teto em cúpula.
                canvas.FillEllipse(mid, bottom + (belt - clearance) * 0.55f, w * 0.50f, (belt - clearance) * 0.62f, paint);
                canvas.FillEllipse(mid, 1f + belt + (h - belt) * 0.25f, w * 0.36f, (h - belt) * 0.76f, paint);
                canvas.FillRect(Mathf.RoundToInt(left) + 4, Mathf.RoundToInt(bottom), w - 8, 6, paint);
            }
            else
            {
                canvas.FillPolygon(paint,
                    left + 2f, bottom, left, bottom + 3f, left, 1f + belt - 2f, left + 2f, 1f + belt,
                    right - 2f, 1f + belt, right, 1f + belt - 2f, right, bottom + 3f, right - 2f, bottom);
                float halfBottom = w * 0.47f;
                float halfTop = w * topWidth * 0.5f;
                canvas.FillPolygon(paint,
                    mid - halfBottom, 1f + belt, mid - halfTop, top - 2f, mid - halfTop + 3f, top,
                    mid + halfTop - 3f, top, mid + halfTop, top - 2f, mid + halfBottom, 1f + belt);
            }

            int width = canvas.Width;
            int height = canvas.Height;
            var mask = new bool[width * height];
            for (int i = 0; i < mask.Length; i++) mask[i] = canvas.Pixels[i].a != 0;

            // Sombreado.
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (!mask[y * width + x]) continue;
                    Color32 color = paint;
                    if (y < bottom + 5f) color = Shade(paint, 0.60f);
                    else if (y < bottom + 9f) color = Shade(paint, 0.80f);
                    else if (y == belt) color = Shade(paint, 1.28f);
                    else if (y > belt + 1) color = Shade(paint, 0.90f);
                    bool topEdge = y + 1 >= height || !mask[(y + 1) * width + x];
                    if (topEdge && y > belt) color = Mix(Shade(paint, 1.2f), new Color32(255, 255, 255, 255), 0.25f);
                    canvas.Pixels[y * width + x] = color;
                }
            }

            // Vidro traseiro.
            int glassY0 = 1 + belt + Mathf.RoundToInt((h - belt) * windowBottom) + 2;
            int glassY1 = 1 + h - 4;
            for (int y = glassY0; y <= glassY1; y++)
            {
                for (int x = 4; x < width - 4; x++)
                {
                    if (!Inside(mask, width, height, x, y)) continue;
                    if (!Inside(mask, width, height, x - 4, y) || !Inside(mask, width, height, x + 4, y)) continue;
                    if (!Inside(mask, width, height, x, y + 3)) continue;
                    canvas.Pixels[y * width + x] = y >= glassY1 - 1 ? GlassLight : Glass;
                }
            }

            // Lanternas.
            var red = new Color32(204, 28, 28, 255);
            var redLight = new Color32(255, 104, 72, 255);
            int lampY = Mathf.RoundToInt(bottom + (belt - clearance) * 0.58f);
            if (style == CarBodyStyle.Besouro)
            {
                canvas.FillCircle(left + 6f, lampY - 3f, 3f, red);
                canvas.FillCircle(right - 6f, lampY - 3f, 3f, red);
            }
            else
            {
                int lampWidth = style == CarBodyStyle.Esportivo ? 16 : 11;
                int lampHeight = style == CarBodyStyle.Fastback || style == CarBodyStyle.Esportivo ? 5 : 7;
                canvas.FillRect(Mathf.RoundToInt(left) + 2, lampY, lampWidth, lampHeight, red);
                canvas.FillRect(Mathf.RoundToInt(right) - 2 - lampWidth, lampY, lampWidth, lampHeight, red);
                canvas.FillRect(Mathf.RoundToInt(left) + 4, lampY + 2, lampWidth - 6, lampHeight - 4, redLight);
                canvas.FillRect(Mathf.RoundToInt(right) + 2 - lampWidth, lampY + 2, lampWidth - 6, lampHeight - 4, redLight);
            }

            // Para-choque (ou difusor nos esportivos) e placa.
            int bumperY = Mathf.RoundToInt(bottom) + 4;
            if (style == CarBodyStyle.Esportivo)
            {
                canvas.FillRect(Mathf.RoundToInt(left) + 6, Mathf.RoundToInt(bottom), w - 12, 5, new Color32(24, 24, 28, 255));
                // Aerofólio.
                canvas.FillRect(Mathf.RoundToInt(left) + 3, 1 + belt + 3, w - 6, 3, Shade(paint, 0.70f));
                canvas.FillRect(Mathf.RoundToInt(left) + 9, 1 + belt, 2, 4, Shade(paint, 0.55f));
                canvas.FillRect(Mathf.RoundToInt(right) - 11, 1 + belt, 2, 4, Shade(paint, 0.55f));
            }
            else
            {
                canvas.FillRect(Mathf.RoundToInt(left), bumperY, w, 4, Chrome);
                canvas.FillRect(Mathf.RoundToInt(left), bumperY + 3, w, 1, Shade(Chrome, 1.25f));
            }

            int plateY = bumperY + 6;
            canvas.FillRect(Mathf.RoundToInt(mid) - 9, plateY, 18, 6, new Color32(214, 214, 204, 255));
            for (int x = -6; x <= 6; x += 3)
                canvas.FillRect(Mathf.RoundToInt(mid) + x, plateY + 2, 2, 2, new Color32(40, 40, 46, 255));

            // Escapamento.
            canvas.FillCircle(mid + w * 0.26f, bottom + 1.5f, 2.5f, new Color32(120, 120, 126, 255));
            canvas.FillCircle(mid + w * 0.26f, bottom + 1.5f, 1.4f, new Color32(12, 12, 14, 255));

            canvas.Outline(OutlineColor);
            return canvas;
        }

        /// <summary>Pneus vistos por trás (ficam atrás da carroceria; pneu largo aparece mais).</summary>
        public static PixelCanvas DrawRearTires(float bodyWidthM, float tireWidthMm, float tireDiameterM, bool slick)
        {
            return DrawRearTires(bodyWidthM, tireWidthMm, tireDiameterM, slick, RearPpu, false);
        }

        /// <param name="ppu">Pixels por metro do desenho.</param>
        /// <param name="liveAxle">Desenha o eixo rígido e o diferencial entre os pneus.</param>
        public static PixelCanvas DrawRearTires(float bodyWidthM, float tireWidthMm, float tireDiameterM, bool slick,
            float ppu, bool liveAxle)
        {
            float k = ppu / RearPpu;
            int w = Mathf.RoundToInt(bodyWidthM * ppu);
            int tireWidth = Mathf.Clamp(Mathf.RoundToInt(tireWidthMm / 1000f * ppu), Mathf.RoundToInt(6 * k), Mathf.RoundToInt(18 * k));
            int tireHeight = Mathf.Max(Mathf.RoundToInt(10 * k), Mathf.RoundToInt(tireDiameterM * ppu * 0.72f));
            int overhang = slick ? Mathf.RoundToInt(2 * k) : 0;
            int groove = Mathf.Max(1, Mathf.RoundToInt(k));
            var canvas = new PixelCanvas(w + 2 + overhang * 2, tireHeight + 1);
            int leftX = 1;
            int rightX = canvas.Width - 1 - tireWidth;

            if (liveAxle)
            {
                var iron = new Color32(40, 40, 46, 255);
                var ironLight = new Color32(62, 62, 70, 255);
                float axleY = tireDiameterM * 0.5f * ppu;
                int tube = Mathf.Max(2, Mathf.RoundToInt(0.06f * ppu));
                canvas.FillRect(leftX, Mathf.RoundToInt(axleY) - tube / 2, canvas.Width - 2, tube, iron);
                canvas.FillEllipse(canvas.Width * 0.5f, axleY, 0.125f * ppu, 0.105f * ppu, iron);
                canvas.FillEllipse(canvas.Width * 0.5f, axleY, 0.075f * ppu, 0.06f * ppu, ironLight);
            }

            for (int side = 0; side < 2; side++)
            {
                int x = side == 0 ? leftX : rightX;
                canvas.FillRect(x, 0, tireWidth, tireHeight, Rubber);
                for (int corner = 0; corner < groove; corner++)
                {
                    canvas.FillRect(x, corner, groove - corner, 1, Clear);
                    canvas.FillRect(x + tireWidth - (groove - corner), corner, groove - corner, 1, Clear);
                }

                if (!slick)
                    for (int tx = x + 2 * groove; tx < x + tireWidth - groove; tx += 3 * groove)
                        canvas.FillRect(tx, 0, groove, tireHeight, new Color32(44, 44, 50, 255));
                canvas.FillRect(x, tireHeight - 2 * groove, tireWidth, groove, new Color32(48, 48, 54, 255));
            }

            return canvas;
        }

        // =====================================================================
        //  EFEITOS
        // =====================================================================

        public static PixelCanvas DrawSmokePuff()
        {
            var canvas = new PixelCanvas(16, 16);
            var white = new Color32(255, 255, 255, 255);
            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    float dx = x + 0.5f - 8f;
                    float dy = y + 0.5f - 8f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    if (distance < 5.2f) canvas.SetPixel(x, y, white);
                    else if (distance < 7.6f && ((x + y) & 1) == 0) canvas.SetPixel(x, y, white);
                }
            }

            return canvas;
        }

        public static PixelCanvas DrawFlame()
        {
            var canvas = new PixelCanvas(14, 7);
            canvas.FillPolygon(new Color32(255, 120, 20, 255), 14f, 1f, 14f, 6f, 6f, 7f, 0f, 3.5f, 6f, 0f);
            canvas.FillPolygon(new Color32(255, 226, 90, 255), 14f, 2.5f, 14f, 4.5f, 8f, 5f, 5f, 3.5f, 8f, 2f);
            return canvas;
        }

        /// <summary>Paraquedas de lado: a copa à esquerda, as cordas indo para o carro à direita.</summary>
        public static PixelCanvas DrawChuteSide()
        {
            var canvas = new PixelCanvas(44, 36);
            var red = new Color32(214, 40, 40, 255);
            var white = new Color32(236, 236, 228, 255);
            for (int y = 0; y < 36; y++)
            {
                for (int x = 0; x < 20; x++)
                {
                    float dx = (x - 19.5f) / 18f;
                    float dy = (y - 17.5f) / 17.5f;
                    float d = dx * dx + dy * dy;
                    if (d > 1f || d < 0.30f && x > 9) continue;
                    canvas.SetPixel(x, y, (y / 6) % 2 == 0 ? red : white);
                }
            }

            var cord = new Color32(210, 210, 200, 255);
            canvas.Line(19, 1, 43, 17, cord);
            canvas.Line(19, 34, 43, 18, cord);
            canvas.Line(15, 10, 43, 17, cord);
            canvas.Line(15, 25, 43, 18, cord);
            return canvas;
        }

        /// <summary>Paraquedas visto por trás: a copa redonda, em gomos.</summary>
        public static PixelCanvas DrawChuteRear()
        {
            var canvas = new PixelCanvas(48, 48);
            var red = new Color32(214, 40, 40, 255);
            var white = new Color32(236, 236, 228, 255);
            for (int y = 0; y < 48; y++)
            {
                for (int x = 0; x < 48; x++)
                {
                    float dx = x + 0.5f - 24f;
                    float dy = y + 0.5f - 24f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    if (distance > 23f) continue;
                    if (distance < 3.5f)
                    {
                        canvas.SetPixel(x, y, new Color32(30, 30, 36, 255));
                        continue;
                    }

                    float angle = Mathf.Atan2(dy, dx) / (Mathf.PI * 2f) + 0.5f;
                    int gore = Mathf.FloorToInt(angle * 8f);
                    Color32 color = gore % 2 == 0 ? red : white;
                    if (distance > 20f) color = Shade(color, 0.78f);
                    canvas.SetPixel(x, y, color);
                }
            }

            return canvas;
        }

        // =====================================================================
        //  PISTA — VISTA LATERAL
        // =====================================================================

        /// <summary>Trecho de 4 m do asfalto visto de lado/de cima (repete na horizontal).</summary>
        public static PixelCanvas DrawAsphaltTile(bool noPrep, int heightPx, float roadHalfWidthM, float laneLateralM)
        {
            const int width = 96;
            var canvas = new PixelCanvas(width, heightPx);
            Color32 baseColor = noPrep ? new Color32(72, 70, 66, 255) : new Color32(62, 62, 68, 255);
            var rubber = new Color32(38, 38, 42, 255);
            var white = new Color32(226, 226, 220, 255);
            var yellow = new Color32(196, 164, 50, 255);

            for (int y = 0; y < heightPx; y++)
            {
                float lateral = ((y + 0.5f) / heightPx - 0.5f) * 2f * roadHalfWidthM;
                float fromLane = Mathf.Abs(Mathf.Abs(lateral) - laneLateralM);
                for (int x = 0; x < width; x++)
                {
                    int noise = Hash(x, y);
                    Color32 color = Shade(baseColor, 0.94f + noise / 255f * 0.12f);

                    if (noPrep)
                    {
                        if (noise > 246) color = Shade(baseColor, 0.70f); // buracos e remendos
                        if (Hash(x / 9, y / 5) > 236) color = Shade(color, 0.86f);
                        if (Mathf.Abs(lateral) < 0.10f && x % 48 < 20 && noise > 60) color = Mix(color, yellow, 0.75f);
                    }
                    else
                    {
                        // Borracha dos pneus nos dois trilhos de cada pista.
                        if (Mathf.Abs(fromLane - 0.72f) < 0.22f) color = Mix(color, rubber, 0.55f + noise / 255f * 0.2f);
                        if (Mathf.Abs(lateral) > roadHalfWidthM - 0.22f) color = white;
                        if (Mathf.Abs(lateral) < 0.09f) color = white;
                    }

                    canvas.Pixels[y * width + x] = color;
                }
            }

            return canvas;
        }

        /// <summary>Mureta de 4 m (repete na horizontal).</summary>
        public static PixelCanvas DrawWallTile(bool noPrep)
        {
            const int width = 96;
            const int height = 24;
            var canvas = new PixelCanvas(width, height);
            Color32 concrete = noPrep ? new Color32(92, 90, 86, 255) : new Color32(156, 156, 152, 255);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int noise = Hash(x + 31, y + 7);
                    Color32 color = Shade(concrete, 0.92f + noise / 255f * 0.14f);
                    if (y < 3) color = Shade(concrete, 0.66f);
                    if (x % 48 == 0) color = Shade(concrete, 0.60f); // junta entre os blocos
                    if (!noPrep && y >= height - 7)
                        color = (x / 24) % 2 == 0 ? new Color32(204, 40, 40, 255) : new Color32(232, 232, 226, 255);
                    if (noPrep && noise > 250) color = Shade(concrete, 0.55f);
                    if (y == height - 1) color = Shade(color, 1.18f);
                    canvas.Pixels[y * width + x] = color;
                }
            }

            return canvas;
        }

        /// <summary>Faixa de 4 m entre a pista e a câmera: grama (oficial) ou terra (No Prep).</summary>
        public static PixelCanvas DrawApronTile(bool noPrep)
        {
            const int width = 96;
            const int height = 48;
            var canvas = new PixelCanvas(width, height);
            Color32 ground = noPrep ? new Color32(84, 72, 54, 255) : new Color32(58, 110, 52, 255);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int noise = Hash(x + 5, y + 91);
                    Color32 color = Shade(ground, 0.86f + noise / 255f * 0.26f);
                    if (noise > 244) color = Shade(ground, noPrep ? 0.62f : 1.30f);
                    if (y >= height - 2) color = Shade(ground, 0.60f);
                    canvas.Pixels[y * width + x] = color;
                }
            }

            return canvas;
        }

        /// <summary>Horizonte distante: morros e prédios (repete na horizontal).</summary>
        public static PixelCanvas DrawSkyline(bool night)
        {
            const int width = 240;
            const int height = 64;
            var canvas = new PixelCanvas(width, height);
            Color32 hills = night ? new Color32(18, 20, 36, 255) : new Color32(120, 150, 150, 255);
            Color32 buildings = night ? new Color32(26, 28, 46, 255) : new Color32(138, 150, 172, 255);
            var lit = new Color32(240, 208, 120, 255);

            for (int x = 0; x < width; x++)
            {
                float angle = x / (float)width * Mathf.PI * 2f;
                int hill = 16 + Mathf.RoundToInt(8f * Mathf.Sin(angle) + 5f * Mathf.Sin(angle * 3f + 1.3f));
                canvas.FillRect(x, 0, 1, hill, hills);
            }

            int cursor = 0;
            int index = 0;
            while (cursor < width)
            {
                int buildingWidth = 8 + Hash(index, 3) % 14;
                int buildingHeight = 14 + Hash(index, 11) % 40;
                int gap = Hash(index, 29) % 9;
                if (cursor + buildingWidth > width) buildingWidth = width - cursor;
                if (Hash(index, 51) > 70)
                {
                    canvas.FillRect(cursor, 0, buildingWidth, buildingHeight, buildings);
                    for (int wy = 4; wy < buildingHeight - 3; wy += 4)
                    {
                        for (int wx = cursor + 2; wx < cursor + buildingWidth - 2; wx += 3)
                        {
                            int roll = Hash(wx, wy + index * 7);
                            if (night && roll > 150) canvas.SetPixel(wx, wy, lit);
                            else if (!night && roll > 120) canvas.SetPixel(wx, wy, Shade(buildings, 0.80f));
                        }
                    }
                }

                cursor += buildingWidth + gap;
                index++;
            }

            return canvas;
        }

        /// <summary>
        /// Fundo próximo (repete na horizontal). Pista oficial: arquibancada cheia.
        /// No Prep: alambrado, árvores e a galera na beira da pista.
        /// </summary>
        public static PixelCanvas DrawStands(bool noPrep)
        {
            const int width = 192;
            const int height = 72;
            var canvas = new PixelCanvas(width, height);
            if (!noPrep)
            {
                var structure = new Color32(92, 96, 108, 255);
                var roof = new Color32(170, 40, 40, 255);
                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < 54; y++)
                    {
                        Color32 color = Shade(structure, 0.8f + (y / 6 % 2) * 0.2f);
                        if (y % 6 >= 2 && y > 4 && y < 50)
                        {
                            int person = Hash(x / 2, y / 6);
                            if (person > 60)
                            {
                                int tone = Hash(x / 2 + 17, y / 6 + 3);
                                color = new Color32((byte)(90 + tone % 150), (byte)(70 + (tone * 7) % 150),
                                    (byte)(70 + (tone * 13) % 150), 255);
                            }
                        }

                        if (x % 64 < 3) color = Shade(structure, 0.55f);
                        canvas.Pixels[y * width + x] = color;
                    }

                    for (int y = 60; y < 66; y++) canvas.Pixels[y * width + x] = y == 65 ? Shade(roof, 1.2f) : roof;
                    if (x % 64 < 3)
                        for (int y = 54; y < 60; y++) canvas.Pixels[y * width + x] = Shade(structure, 0.55f);
                }
            }
            else
            {
                var tree = new Color32(22, 34, 30, 255);
                var fence = new Color32(70, 72, 80, 255);
                for (int x = 0; x < width; x++)
                {
                    float angle = x / (float)width * Mathf.PI * 2f;
                    int treeTop = 44 + Mathf.RoundToInt(10f * Mathf.Sin(angle * 2f) + 7f * Mathf.Sin(angle * 5f + 0.7f)
                        + Hash(x / 3, 2) % 6);
                    canvas.FillRect(x, 0, 1, Mathf.Min(height, treeTop), tree);
                }

                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < 30; y++)
                    {
                        if ((x + y) % 4 == 0 || (x - y + 400) % 4 == 0) canvas.SetPixel(x, y, fence);
                    }

                    if (x % 48 < 2) canvas.FillRect(x, 0, 1, 34, Shade(fence, 1.3f));
                }

                canvas.FillRect(0, 30, width, 1, Shade(fence, 1.3f));
                // A galera assistindo.
                for (int i = 0; i < 26; i++)
                {
                    int px = (Hash(i, 71) * 3 + i * 7) % (width - 4);
                    int tone = Hash(i, 5);
                    var shirt = new Color32((byte)(60 + tone % 160), (byte)(50 + (tone * 5) % 140), (byte)(60 + (tone * 11) % 140), 255);
                    canvas.FillRect(px, 0, 3, 12, shirt);
                    canvas.FillRect(px, 12, 3, 3, new Color32(190, 150, 120, 255));
                }
            }

            return canvas;
        }

        /// <summary>Gradiente do céu (1 pixel de largura, esticado pela câmera).</summary>
        public static PixelCanvas DrawSky(bool night)
        {
            const int height = 64;
            var canvas = new PixelCanvas(1, height);
            Color32 top = night ? new Color32(8, 10, 28, 255) : new Color32(70, 138, 216, 255);
            Color32 bottom = night ? new Color32(44, 38, 72, 255) : new Color32(196, 224, 240, 255);
            for (int y = 0; y < height; y++)
            {
                // Em degraus, para parecer pixel art e não um gradiente liso.
                float t = Mathf.FloorToInt(y / 8f) / 7f;
                canvas.Pixels[y] = Mix(bottom, top, t);
            }

            return canvas;
        }

        /// <summary>Um quadrado branco de 1 px: vira linhas, faixas e luzes com escala e cor.</summary>
        public static PixelCanvas DrawWhite()
        {
            var canvas = new PixelCanvas(1, 1);
            canvas.Clear(new Color32(255, 255, 255, 255));
            return canvas;
        }

        /// <summary>Faixa quadriculada da chegada, vista de cima (1 m de largura).</summary>
        public static PixelCanvas DrawFinishStripe(int heightPx)
        {
            var canvas = new PixelCanvas(24, heightPx);
            for (int y = 0; y < heightPx; y++)
                for (int x = 0; x < 24; x++)
                    canvas.Pixels[y * 24 + x] = ((x / 6) + (y / 6)) % 2 == 0
                        ? new Color32(236, 236, 230, 255)
                        : new Color32(20, 20, 24, 255);
            return canvas;
        }

        /// <summary>Placa de distância ("100", "201", "402").</summary>
        public static PixelCanvas DrawSign(int number)
        {
            var canvas = new PixelCanvas(30, 44);
            canvas.FillRect(13, 0, 4, 26, new Color32(96, 96, 104, 255));
            canvas.FillRect(1, 24, 28, 19, new Color32(236, 236, 228, 255));
            canvas.FillRect(1, 24, 28, 2, new Color32(204, 40, 40, 255));
            int numberWidth = PixelCanvas.NumberWidth(number, 2);
            canvas.DrawNumber(number, 15 - numberWidth / 2, 29, 2, new Color32(20, 20, 26, 255));
            canvas.Outline(OutlineColor);
            return canvas;
        }

        /// <summary>Pórtico da chegada: dois postes e a faixa quadriculada (12 px por metro).</summary>
        public static PixelCanvas DrawGantry(float spanM)
        {
            int width = Mathf.RoundToInt(spanM * 12f);
            const int height = 66;
            var canvas = new PixelCanvas(width + 2, height + 2);
            var steel = new Color32(110, 112, 122, 255);
            canvas.FillRect(1, 1, 4, height, steel);
            canvas.FillRect(width - 3, 1, 4, height, steel);
            for (int y = 48; y < 64; y++)
                for (int x = 1; x <= width; x++)
                    canvas.SetPixel(x, y, ((x / 4) + (y / 4)) % 2 == 0
                        ? new Color32(236, 236, 230, 255)
                        : new Color32(20, 20, 24, 255));
            canvas.FillRect(1, 46, width, 2, steel);
            canvas.FillRect(1, 64, width, 2, steel);
            canvas.Outline(OutlineColor);
            return canvas;
        }

        /// <summary>Poça do box de burnout.</summary>
        public static PixelCanvas DrawWaterBox()
        {
            var canvas = new PixelCanvas(72, 30);
            for (int y = 0; y < 30; y++)
            {
                for (int x = 0; x < 72; x++)
                {
                    float dx = (x + 0.5f - 36f) / 36f;
                    float dy = (y + 0.5f - 15f) / 15f;
                    float d = dx * dx + dy * dy;
                    if (d > 1f) continue;
                    bool glint = Hash(x / 3, y) > 232;
                    canvas.SetPixel(x, y, glint ? new Color32(120, 150, 176, 200) : new Color32(22, 30, 44, 170));
                }
            }

            return canvas;
        }

        /// <summary>Caixa de brita no fim da área de escape (repete na horizontal).</summary>
        public static PixelCanvas DrawSandTile(int heightPx)
        {
            const int width = 96;
            var canvas = new PixelCanvas(width, heightPx);
            var sand = new Color32(196, 172, 118, 255);
            for (int y = 0; y < heightPx; y++)
                for (int x = 0; x < width; x++)
                    canvas.Pixels[y * width + x] = Shade(sand, 0.84f + Hash(x + 3, y + 57) / 255f * 0.30f);
            return canvas;
        }

        // =====================================================================
        //  PINHEIRINHO
        // =====================================================================

        /// <summary>Poste e caixa do pinheirinho (as luzes são sprites separados).</summary>
        public static PixelCanvas DrawTreePole()
        {
            var canvas = new PixelCanvas(30, 80);
            canvas.FillRect(13, 0, 4, 34, new Color32(120, 122, 130, 255));
            canvas.FillRect(9, 0, 12, 3, new Color32(90, 92, 100, 255));
            canvas.FillRect(2, 30, 26, 48, new Color32(26, 26, 32, 255));
            canvas.FillRect(14, 30, 2, 48, new Color32(50, 50, 58, 255));
            canvas.Outline(OutlineColor);
            return canvas;
        }

        public static PixelCanvas DrawBulb()
        {
            var canvas = new PixelCanvas(8, 8);
            canvas.FillCircle(4f, 4f, 3.6f, new Color32(255, 255, 255, 255));
            return canvas;
        }

        /// <summary>O cara da lanterna (largada de No Prep).</summary>
        public static PixelCanvas DrawFlagman()
        {
            var canvas = new PixelCanvas(16, 46);
            var jeans = new Color32(40, 52, 96, 255);
            var shirt = new Color32(200, 200, 60, 255);
            var skin = new Color32(190, 150, 120, 255);
            canvas.FillRect(4, 0, 3, 20, jeans);
            canvas.FillRect(9, 0, 3, 20, jeans);
            canvas.FillRect(3, 20, 10, 15, shirt);
            canvas.FillRect(1, 26, 2, 9, shirt);
            canvas.FillRect(13, 30, 2, 12, shirt); // braço erguido com a lanterna
            canvas.FillRect(5, 35, 6, 7, skin);
            canvas.FillRect(5, 41, 6, 2, new Color32(30, 30, 36, 255));
            canvas.FillRect(12, 42, 4, 3, new Color32(60, 60, 68, 255));
            canvas.Outline(OutlineColor);
            return canvas;
        }

        // =====================================================================
        //  SPRITES PRONTOS
        // =====================================================================

        /// <summary>Sprite com cache: o mesmo desenho só é gerado uma vez.</summary>
        public static Sprite Cached(string key, System.Func<PixelCanvas> draw, float pixelsPerUnit, Vector2 pivot)
        {
            Sprite sprite;
            if (SpriteCache.TryGetValue(key, out sprite) && sprite != null) return sprite;
            sprite = draw().ToSprite(pixelsPerUnit, pivot);
            sprite.name = key;
            SpriteCache[key] = sprite;
            return sprite;
        }

        public static Sprite White
        {
            get { return Cached("white", DrawWhite, 1f, new Vector2(0.5f, 0.5f)); }
        }

        public static Sprite WhiteBottom
        {
            get { return Cached("white_bottom", DrawWhite, 1f, new Vector2(0.5f, 0f)); }
        }

        public static Sprite SmokePuff
        {
            get { return Cached("smoke", DrawSmokePuff, 16f, new Vector2(0.5f, 0.5f)); }
        }

        public static Sprite Bulb
        {
            get { return Cached("bulb", DrawBulb, SidePpu, new Vector2(0.5f, 0.5f)); }
        }

        /// <summary>
        /// Arte lateral do carro. Usa os sprites do <see cref="CarData"/> se existirem; senão o
        /// projeto do carro em <see cref="CarBlueprints"/>; senão a silhueta genérica de <c>bodyStyle</c>.
        /// </summary>
        public static CarSideArt CreateCarSide(CarData car, bool slick)
        {
            CarBlueprint blueprint = CarBlueprints.Find(car.id);
            CarBodyStyle style = car.bodyStyle;
            float wheelbase = car.chassis.wheelbaseM;
            float tireDiameter = car.chassis.tireDiameterM;
            Color32 paint = ToColor32(car.paintColor);
            float ppu = blueprint != null ? CarBlueprints.SidePpu : SidePpu;
            string look = blueprint != null ? "bp_" + blueprint.carId : style.ToString();
            string key = "side_" + look + "_" + paint.r + "_" + paint.g + "_" + paint.b + "_" +
                         Mathf.RoundToInt(wheelbase * 100f) + "_" + Mathf.RoundToInt(tireDiameter * 100f);

            CarSideMetrics metrics = default(CarSideMetrics);
            PixelCanvas canvas = blueprint != null
                ? CarBlueprints.DrawSide(blueprint, paint, tireDiameter, ppu, out metrics)
                : DrawCarSide(style, paint, wheelbase, tireDiameter, out metrics);
            var art = new CarSideArt
            {
                rearAxle = new Vector2((metrics.rearAxleX - metrics.centerX) / ppu, (metrics.axleY - metrics.groundY) / ppu),
                frontAxle = new Vector2((metrics.frontAxleX - metrics.centerX) / ppu, (metrics.axleY - metrics.groundY) / ppu),
                wheelRadiusM = metrics.tireRadiusPx / ppu,
                lengthM = metrics.lengthM,
                heightM = metrics.heightM
            };

            if (car.sideSprite != null)
            {
                art.body = car.sideSprite;
                art.lengthM = car.sideSprite.bounds.size.x;
                art.heightM = car.sideSprite.bounds.size.y;
            }
            else
            {
                Sprite cached;
                if (!SpriteCache.TryGetValue(key, out cached) || cached == null)
                {
                    var pivot = new Vector2(metrics.centerX / canvas.Width, metrics.groundY / canvas.Height);
                    cached = canvas.ToSprite(ppu, pivot);
                    cached.name = key;
                    SpriteCache[key] = cached;
                }

                art.body = cached;
            }

            string wheelKey = Mathf.RoundToInt(tireDiameter * 100f) + (slick ? "_slick" : "_rua");
            if (car.wheelSprite != null)
                art.wheel = car.wheelSprite;
            else if (blueprint != null && blueprint.drawWheel != null)
                art.wheel = Cached("wheel_bp_" + blueprint.carId + "_" + wheelKey,
                    () => blueprint.drawWheel(tireDiameter, slick, ppu), ppu, new Vector2(0.5f, 0.5f));
            else
                art.wheel = Cached("wheel_" + wheelKey, () => DrawWheel(tireDiameter, slick), SidePpu, new Vector2(0.5f, 0.5f));
            return art;
        }

        /// <summary>
        /// Arte traseira do carro. Usa <see cref="CarData.rearSprite"/> se existir; senão o projeto do
        /// carro em <see cref="CarBlueprints"/>; senão a silhueta genérica de <c>bodyStyle</c>.
        /// </summary>
        public static CarRearArt CreateCarRear(CarData car, float tireWidthMm, bool slick)
        {
            CarBlueprint blueprint = CarBlueprints.Find(car.id);
            CarBodyStyle style = car.bodyStyle;
            Color32 paint = ToColor32(car.paintColor);
            float widthM, heightM;
            GetRearSize(style, out widthM, out heightM);
            float ppu = RearPpu;
            if (blueprint != null)
            {
                widthM = blueprint.widthM;
                heightM = blueprint.heightM;
                ppu = CarBlueprints.RearPpu;
            }

            float tireDiameter = car.chassis.tireDiameterM;

            var art = new CarRearArt { widthM = widthM, heightM = heightM };
            if (car.rearSprite != null)
            {
                art.body = car.rearSprite;
                art.widthM = car.rearSprite.bounds.size.x;
                art.heightM = car.rearSprite.bounds.size.y;
            }
            else if (blueprint != null)
            {
                string key = "rear_bp_" + blueprint.carId + "_" + paint.r + "_" + paint.g + "_" + paint.b;
                Sprite cached;
                if (!SpriteCache.TryGetValue(key, out cached) || cached == null)
                {
                    int groundRow;
                    PixelCanvas canvas = CarBlueprints.DrawRear(blueprint, paint, ppu, out groundRow);
                    cached = canvas.ToSprite(ppu, new Vector2(0.5f, groundRow / (float)canvas.Height));
                    cached.name = key;
                    SpriteCache[key] = cached;
                }

                art.body = cached;
            }
            else
            {
                art.body = Cached("rear_" + style + "_" + paint.r + "_" + paint.g + "_" + paint.b,
                    () => DrawCarRear(style, paint), RearPpu, new Vector2(0.5f, 1f / (heightM * RearPpu + 2f)));
            }

            float bodyWidth = art.widthM;
            bool liveAxle = blueprint != null && blueprint.liveRearAxle;
            art.tires = Cached("reartires_" + Mathf.RoundToInt(bodyWidth * 100f) + "_" + Mathf.RoundToInt(tireWidthMm) + "_" +
                               Mathf.RoundToInt(tireDiameter * 100f) + (slick ? "_s" : "_r") + "_" +
                               Mathf.RoundToInt(ppu) + (liveAxle ? "_eixo" : ""),
                () => DrawRearTires(bodyWidth, tireWidthMm, tireDiameter, slick, ppu, liveAxle), ppu, new Vector2(0.5f, 0f));
            return art;
        }
    }
}
