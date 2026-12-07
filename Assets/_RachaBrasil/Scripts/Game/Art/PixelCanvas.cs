using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Tela de pixels em memória para desenhar pixel art por código: retângulos, círculos,
    /// polígonos e números. Vira <see cref="Texture2D"/>/<see cref="Sprite"/> sem filtro (pixel
    /// "duro"). Origem no canto inferior esquerdo, como as texturas do Unity.
    /// </summary>
    public sealed class PixelCanvas
    {
        public readonly int Width;
        public readonly int Height;
        public readonly Color32[] Pixels;

        public PixelCanvas(int width, int height)
        {
            Width = Mathf.Max(1, width);
            Height = Mathf.Max(1, height);
            Pixels = new Color32[Width * Height];
        }

        public void Clear(Color32 color)
        {
            for (int i = 0; i < Pixels.Length; i++) Pixels[i] = color;
        }

        public void SetPixel(int x, int y, Color32 color)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return;
            Pixels[y * Width + x] = color;
        }

        public Color32 GetPixel(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return new Color32(0, 0, 0, 0);
            return Pixels[y * Width + x];
        }

        /// <summary>Pinta por cima misturando pela transparência da cor.</summary>
        public void Blend(int x, int y, Color32 color)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height || color.a == 0) return;
            int index = y * Width + x;
            if (color.a == 255)
            {
                Pixels[index] = color;
                return;
            }

            Color32 under = Pixels[index];
            int a = color.a;
            int inv = 255 - a;
            Pixels[index] = new Color32(
                (byte)((color.r * a + under.r * inv) / 255),
                (byte)((color.g * a + under.g * inv) / 255),
                (byte)((color.b * a + under.b * inv) / 255),
                (byte)Mathf.Max(under.a, a));
        }

        public void FillRect(int x, int y, int width, int height, Color32 color)
        {
            int x0 = Mathf.Max(0, x);
            int y0 = Mathf.Max(0, y);
            int x1 = Mathf.Min(Width, x + width);
            int y1 = Mathf.Min(Height, y + height);
            for (int py = y0; py < y1; py++)
            {
                int row = py * Width;
                for (int px = x0; px < x1; px++) Pixels[row + px] = color;
            }
        }

        public void BlendRect(int x, int y, int width, int height, Color32 color)
        {
            int x0 = Mathf.Max(0, x);
            int y0 = Mathf.Max(0, y);
            int x1 = Mathf.Min(Width, x + width);
            int y1 = Mathf.Min(Height, y + height);
            for (int py = y0; py < y1; py++)
                for (int px = x0; px < x1; px++) Blend(px, py, color);
        }

        public void Line(int x0, int y0, int x1, int y1, Color32 color)
        {
            int dx = Mathf.Abs(x1 - x0);
            int dy = -Mathf.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int error = dx + dy;
            for (int guard = 0; guard < 8192; guard++)
            {
                SetPixel(x0, y0, color);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * error;
                if (e2 >= dy)
                {
                    error += dy;
                    x0 += sx;
                }

                if (e2 <= dx)
                {
                    error += dx;
                    y0 += sy;
                }
            }
        }

        public void FillEllipse(float cx, float cy, float rx, float ry, Color32 color)
        {
            if (rx <= 0f || ry <= 0f) return;
            int y0 = Mathf.FloorToInt(cy - ry);
            int y1 = Mathf.CeilToInt(cy + ry);
            int x0 = Mathf.FloorToInt(cx - rx);
            int x1 = Mathf.CeilToInt(cx + rx);
            for (int py = y0; py <= y1; py++)
            {
                float ny = (py + 0.5f - cy) / ry;
                for (int px = x0; px <= x1; px++)
                {
                    float nx = (px + 0.5f - cx) / rx;
                    if (nx * nx + ny * ny <= 1f) Blend(px, py, color);
                }
            }
        }

        public void FillCircle(float cx, float cy, float radius, Color32 color)
        {
            FillEllipse(cx, cy, radius, radius, color);
        }

        /// <summary>Preenche um polígono (coordenadas em pixels, pares x,y em sequência).</summary>
        public void FillPolygon(Color32 color, params float[] points)
        {
            int count = points.Length / 2;
            if (count < 3) return;

            float minY = float.MaxValue;
            float maxY = float.MinValue;
            for (int i = 0; i < count; i++)
            {
                float y = points[i * 2 + 1];
                if (y < minY) minY = y;
                if (y > maxY) maxY = y;
            }

            int y0 = Mathf.Max(0, Mathf.FloorToInt(minY));
            int y1 = Mathf.Min(Height - 1, Mathf.CeilToInt(maxY));
            var crossings = new float[count];
            for (int py = y0; py <= y1; py++)
            {
                float scanY = py + 0.5f;
                int n = 0;
                for (int i = 0; i < count; i++)
                {
                    int j = (i + 1) % count;
                    float ax = points[i * 2];
                    float ay = points[i * 2 + 1];
                    float bx = points[j * 2];
                    float by = points[j * 2 + 1];
                    if ((ay <= scanY && by > scanY) || (by <= scanY && ay > scanY))
                        crossings[n++] = ax + (scanY - ay) / (by - ay) * (bx - ax);
                }

                // Ordenação simples (poucos cruzamentos por linha).
                for (int a = 1; a < n; a++)
                {
                    float key = crossings[a];
                    int b = a - 1;
                    while (b >= 0 && crossings[b] > key)
                    {
                        crossings[b + 1] = crossings[b];
                        b--;
                    }

                    crossings[b + 1] = key;
                }

                for (int k = 0; k + 1 < n; k += 2)
                {
                    int xa = Mathf.Max(0, Mathf.RoundToInt(crossings[k]));
                    int xb = Mathf.Min(Width, Mathf.RoundToInt(crossings[k + 1]));
                    int row = py * Width;
                    for (int px = xa; px < xb; px++) Pixels[row + px] = color;
                }
            }
        }

        /// <summary>Contorno de 1 pixel em volta de tudo que já foi pintado.</summary>
        public void Outline(Color32 color)
        {
            var copy = (Color32[])Pixels.Clone();
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (copy[y * Width + x].a != 0) continue;
                    bool touches =
                        (x > 0 && copy[y * Width + x - 1].a != 0) ||
                        (x < Width - 1 && copy[y * Width + x + 1].a != 0) ||
                        (y > 0 && copy[(y - 1) * Width + x].a != 0) ||
                        (y < Height - 1 && copy[(y + 1) * Width + x].a != 0);
                    if (touches) Pixels[y * Width + x] = color;
                }
            }
        }

        // ---------------------------------------------------------------- números

        // Dígitos 3x5, de cima para baixo, 3 bits por linha.
        private static readonly int[] DigitRows =
        {
            7, 5, 5, 5, 7, // 0
            2, 6, 2, 2, 7, // 1
            7, 1, 7, 4, 7, // 2
            7, 1, 7, 1, 7, // 3
            5, 5, 7, 1, 1, // 4
            7, 4, 7, 1, 7, // 5
            7, 4, 7, 5, 7, // 6
            7, 1, 1, 1, 1, // 7
            7, 5, 7, 5, 7, // 8
            7, 5, 7, 1, 7  // 9
        };

        /// <summary>Escreve um número com dígitos 3x5. <paramref name="scale"/> multiplica o tamanho.</summary>
        public void DrawNumber(int value, int x, int y, int scale, Color32 color)
        {
            string text = Mathf.Abs(value).ToString();
            for (int i = 0; i < text.Length; i++)
            {
                int digit = text[i] - '0';
                for (int row = 0; row < 5; row++)
                {
                    int bits = DigitRows[digit * 5 + row];
                    for (int col = 0; col < 3; col++)
                    {
                        if ((bits & (4 >> col)) == 0) continue;
                        FillRect(x + (i * 4 + col) * scale, y + (4 - row) * scale, scale, scale, color);
                    }
                }
            }
        }

        public static int NumberWidth(int value, int scale)
        {
            return Mathf.Abs(value).ToString().Length * 4 * scale - scale;
        }

        // ------------------------------------------------------------- exportação

        public Texture2D ToTexture(TextureWrapMode wrap = TextureWrapMode.Clamp)
        {
            var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = wrap;
            texture.SetPixels32(Pixels);
            texture.Apply(false, false);
            return texture;
        }

        /// <param name="pixelsPerUnit">Quantos pixels valem 1 unidade do mundo (1 m).</param>
        /// <param name="pivot">Pivô normalizado (0..1).</param>
        public Sprite ToSprite(float pixelsPerUnit, Vector2 pivot)
        {
            Texture2D texture = ToTexture();
            // FullRect: malha de um retângulo só (barata de criar e aceita o modo "Tiled" do SpriteRenderer).
            return Sprite.Create(texture, new Rect(0f, 0f, Width, Height), pivot, pixelsPerUnit, 0u,
                SpriteMeshType.FullRect);
        }
    }
}
