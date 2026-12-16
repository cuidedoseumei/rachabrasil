using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Base do desenho do cenário: mesma resolução dos carros com projeto (96 px/m, contorno de
    /// 2 px) e ferramentas de traço que a <see cref="PixelCanvas"/> não tem.
    /// </summary>
    public static class SceneryArt
    {
        /// <summary>Pixels por metro do cenário, igual aos carros com projeto.</summary>
        public const float Ppu = 96f;

        public static readonly Color32 Outline = new Color32(14, 14, 20, 255);
        public static readonly Color32 Clear = new Color32(0, 0, 0, 0);

        public static int Px(float meters)
        {
            return Mathf.RoundToInt(meters * Ppu);
        }

        /// <summary>
        /// Corta a sobra transparente em volta do desenho (pessoas e placas têm muita) e acerta o
        /// pivô para o sprite continuar no mesmo lugar da tela.
        /// </summary>
        public static PixelCanvas Trim(PixelCanvas canvas, ref Vector2 pivot)
        {
            int minX = canvas.Width, minY = canvas.Height, maxX = -1, maxY = -1;
            Color32[] pixels = canvas.Pixels;
            for (int y = 0; y < canvas.Height; y++)
            {
                int row = y * canvas.Width;
                for (int x = 0; x < canvas.Width; x++)
                {
                    if (pixels[row + x].a == 0) continue;
                    if (x < minX) minX = x;
                    if (x > maxX) maxX = x;
                    if (y < minY) minY = y;
                    if (y > maxY) maxY = y;
                }
            }

            // Vazio: guarda 1 pixel (o sprite precisa existir).
            if (maxX < 0) { minX = minY = 0; maxX = maxY = 0; }
            int width = maxX - minX + 1;
            int height = maxY - minY + 1;
            if (width == canvas.Width && height == canvas.Height) return canvas;

            var trimmed = new PixelCanvas(width, height);
            for (int y = 0; y < height; y++)
                System.Array.Copy(pixels, (y + minY) * canvas.Width + minX, trimmed.Pixels, y * width, width);
            pivot = new Vector2((pivot.x * canvas.Width - minX) / width, (pivot.y * canvas.Height - minY) / height);
            return trimmed;
        }

        /// <summary>
        /// Só corta as linhas vazias de cima e de baixo (faixas repetidas precisam da largura
        /// inteira). Acerta o pivô vertical.
        /// </summary>
        public static PixelCanvas TrimRows(PixelCanvas canvas, ref float pivotY)
        {
            int minY = canvas.Height, maxY = -1;
            for (int y = 0; y < canvas.Height; y++)
            {
                int row = y * canvas.Width;
                for (int x = 0; x < canvas.Width; x++)
                {
                    if (canvas.Pixels[row + x].a == 0) continue;
                    if (y < minY) minY = y;
                    maxY = y;
                    break;
                }
            }

            if (maxY < 0 || (minY == 0 && maxY == canvas.Height - 1)) return canvas;
            int height = maxY - minY + 1;
            var trimmed = new PixelCanvas(canvas.Width, height);
            System.Array.Copy(canvas.Pixels, minY * canvas.Width, trimmed.Pixels, 0, height * canvas.Width);
            pivotY = (pivotY * canvas.Height - minY) / height;
            return trimmed;
        }

        /// <summary>
        /// Metade da resolução (média de 2x2, pesando pela transparência). Para desenhos macios e
        /// enormes (brilho de luz, marcas de pneu), mostrados com metade dos pixels por metro.
        /// </summary>
        public static PixelCanvas HalfSize(PixelCanvas canvas)
        {
            int width = (canvas.Width + 1) / 2;
            int height = (canvas.Height + 1) / 2;
            var half = new PixelCanvas(width, height);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int r = 0, g = 0, b = 0, a = 0;
                    for (int dy = 0; dy < 2; dy++)
                    {
                        for (int dx = 0; dx < 2; dx++)
                        {
                            int sx = Mathf.Min(x * 2 + dx, canvas.Width - 1);
                            int sy = Mathf.Min(y * 2 + dy, canvas.Height - 1);
                            Color32 p = canvas.Pixels[sy * canvas.Width + sx];
                            r += p.r * p.a;
                            g += p.g * p.a;
                            b += p.b * p.a;
                            a += p.a;
                        }
                    }

                    if (a == 0) continue;
                    half.Pixels[y * width + x] = new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), (byte)(a / 4));
                }
            }

            return half;
        }

        /// <summary>Se o objeto vai em meia resolução (luz macia ou desenho largo demais para uma textura).</summary>
        public static bool WantsHalfSize(PixelCanvas canvas, bool glow)
        {
            return glow || canvas.Width > 2048 || canvas.Height > 2048;
        }

        /// <summary>Traço grosso de ponta redonda entre dois pontos (braços, postes, mastros).</summary>
        public static void Capsule(PixelCanvas canvas, float x0, float y0, float x1, float y1, float radius, Color32 color)
        {
            float dx = x1 - x0;
            float dy = y1 - y0;
            float length = Mathf.Sqrt(dx * dx + dy * dy);
            int steps = Mathf.Max(1, Mathf.CeilToInt(length * 2f));
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                canvas.FillCircle(x0 + dx * t, y0 + dy * t, radius, color);
            }
        }

        /// <summary>Contorno com <paramref name="thickness"/> pixels em volta do que já foi pintado.</summary>
        public static void OutlineAll(PixelCanvas canvas, int thickness, Color32 color)
        {
            for (int i = 0; i < thickness; i++) canvas.Outline(color);
        }

        /// <summary>Escurece (ou clareia) o que já foi pintado num retângulo, sem mexer no transparente.</summary>
        public static void ShadeRect(PixelCanvas canvas, int x, int y, int width, int height, float factor)
        {
            for (int py = Mathf.Max(0, y); py < Mathf.Min(canvas.Height, y + height); py++)
            {
                for (int px = Mathf.Max(0, x); px < Mathf.Min(canvas.Width, x + width); px++)
                {
                    int index = py * canvas.Width + px;
                    Color32 color = canvas.Pixels[index];
                    if (color.a == 0) continue;
                    canvas.Pixels[index] = PlaceholderArt.Shade(color, factor);
                }
            }
        }

        /// <summary>Troca uma cor por outra em toda a tela (usado para tingir o desenho pronto).</summary>
        public static void Tint(PixelCanvas canvas, Color32 multiply)
        {
            for (int i = 0; i < canvas.Pixels.Length; i++)
            {
                Color32 color = canvas.Pixels[i];
                if (color.a == 0) continue;
                canvas.Pixels[i] = Multiply(color, multiply);
            }
        }

        public static Color32 Multiply(Color32 color, Color32 by)
        {
            return new Color32((byte)(color.r * by.r / 255), (byte)(color.g * by.g / 255), (byte)(color.b * by.b / 255),
                color.a);
        }

        /// <summary>Copia uma tela sobre outra (misturando pela transparência).</summary>
        public static void Blit(PixelCanvas target, PixelCanvas source, int x0, int y0)
        {
            for (int y = 0; y < source.Height; y++)
            {
                int ty = y0 + y;
                if (ty < 0 || ty >= target.Height) continue;
                for (int x = 0; x < source.Width; x++)
                {
                    Color32 color = source.Pixels[y * source.Width + x];
                    if (color.a == 0) continue;
                    target.Blend(x0 + x, ty, color);
                }
            }
        }

        /// <summary>Como <see cref="Blit"/>, mas repetindo na horizontal (para ladrilhos que dão a volta).</summary>
        public static void BlitWrapped(PixelCanvas target, PixelCanvas source, int x0, int y0)
        {
            for (int y = 0; y < source.Height; y++)
            {
                int ty = y0 + y;
                if (ty < 0 || ty >= target.Height) continue;
                for (int x = 0; x < source.Width; x++)
                {
                    Color32 color = source.Pixels[y * source.Width + x];
                    if (color.a == 0) continue;
                    int tx = ((x0 + x) % target.Width + target.Width) % target.Width;
                    target.Blend(tx, ty, color);
                }
            }
        }

        /// <summary>Ruído em blocos de 2 px (o "grão" do cenário tem o tamanho do traço dos carros).</summary>
        public static int Grain(int x, int y, int salt)
        {
            return PlaceholderArt.Hash(x / 2 + salt * 131, y / 2 + salt * 71);
        }

        /// <summary>Gera números pseudoaleatórios estáveis a partir de uma semente.</summary>
        public struct Dice
        {
            private uint state;

            public Dice(int seed)
            {
                state = (uint)(seed * 747796405 + 2891336453u);
                if (state == 0) state = 1;
            }

            public int Next()
            {
                unchecked
                {
                    state ^= state << 13;
                    state ^= state >> 17;
                    state ^= state << 5;
                    return (int)(state & 0x7FFFFFFF);
                }
            }

            public int Range(int min, int maxExclusive)
            {
                if (maxExclusive <= min) return min;
                return min + Next() % (maxExclusive - min);
            }

            public float Value()
            {
                return (Next() % 10000) / 10000f;
            }

            public float Range(float min, float max)
            {
                return min + (max - min) * Value();
            }

            public bool Chance(float probability)
            {
                return Value() < probability;
            }

            public T Pick<T>(T[] options)
            {
                return options[Range(0, options.Length)];
            }
        }
    }
}
