using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Letras em pixel (5x7, maiúsculas, números e acentos do português) para placas de
    /// patrocinador, faixas de torcida e o placar. Escreve numa <see cref="PixelCanvas"/>.
    /// </summary>
    public static class PixelFont
    {
        public const int GlyphWidth = 5;
        public const int GlyphHeight = 7;
        /// <summary>Altura de uma linha contando o espaço dos acentos.</summary>
        public const int LineHeight = 10;

        // Cada letra: 7 linhas de cima para baixo, 5 bits por linha (bit 4 = coluna da esquerda).
        private static int[] Glyph(char c)
        {
            switch (c)
            {
                case 'A': return new[] { 14, 17, 17, 31, 17, 17, 17 };
                case 'B': return new[] { 30, 17, 17, 30, 17, 17, 30 };
                case 'C': return new[] { 14, 17, 16, 16, 16, 17, 14 };
                case 'D': return new[] { 30, 17, 17, 17, 17, 17, 30 };
                case 'E': return new[] { 31, 16, 16, 30, 16, 16, 31 };
                case 'F': return new[] { 31, 16, 16, 30, 16, 16, 16 };
                case 'G': return new[] { 14, 17, 16, 23, 17, 17, 15 };
                case 'H': return new[] { 17, 17, 17, 31, 17, 17, 17 };
                case 'I': return new[] { 14, 4, 4, 4, 4, 4, 14 };
                case 'J': return new[] { 7, 2, 2, 2, 2, 18, 12 };
                case 'K': return new[] { 17, 18, 20, 24, 20, 18, 17 };
                case 'L': return new[] { 16, 16, 16, 16, 16, 16, 31 };
                case 'M': return new[] { 17, 27, 21, 21, 17, 17, 17 };
                case 'N': return new[] { 17, 25, 21, 19, 17, 17, 17 };
                case 'O': return new[] { 14, 17, 17, 17, 17, 17, 14 };
                case 'P': return new[] { 30, 17, 17, 30, 16, 16, 16 };
                case 'Q': return new[] { 14, 17, 17, 17, 21, 18, 13 };
                case 'R': return new[] { 30, 17, 17, 30, 20, 18, 17 };
                case 'S': return new[] { 15, 16, 16, 14, 1, 1, 30 };
                case 'T': return new[] { 31, 4, 4, 4, 4, 4, 4 };
                case 'U': return new[] { 17, 17, 17, 17, 17, 17, 14 };
                case 'V': return new[] { 17, 17, 17, 17, 17, 10, 4 };
                case 'W': return new[] { 17, 17, 17, 21, 21, 21, 10 };
                case 'X': return new[] { 17, 17, 10, 4, 10, 17, 17 };
                case 'Y': return new[] { 17, 17, 10, 4, 4, 4, 4 };
                case 'Z': return new[] { 31, 1, 2, 4, 8, 16, 31 };
                case '0': return new[] { 14, 17, 19, 21, 25, 17, 14 };
                case '1': return new[] { 4, 12, 4, 4, 4, 4, 14 };
                case '2': return new[] { 14, 17, 1, 2, 4, 8, 31 };
                case '3': return new[] { 30, 1, 1, 14, 1, 1, 30 };
                case '4': return new[] { 2, 6, 10, 18, 31, 2, 2 };
                case '5': return new[] { 31, 16, 30, 1, 1, 17, 14 };
                case '6': return new[] { 6, 8, 16, 30, 17, 17, 14 };
                case '7': return new[] { 31, 1, 2, 4, 8, 8, 8 };
                case '8': return new[] { 14, 17, 17, 14, 17, 17, 14 };
                case '9': return new[] { 14, 17, 17, 15, 1, 2, 12 };
                case '.': return new[] { 0, 0, 0, 0, 0, 12, 12 };
                case ',': return new[] { 0, 0, 0, 0, 12, 4, 8 };
                case ':': return new[] { 0, 12, 12, 0, 12, 12, 0 };
                case '!': return new[] { 4, 4, 4, 4, 4, 0, 4 };
                case '?': return new[] { 14, 17, 1, 2, 4, 0, 4 };
                case '-': return new[] { 0, 0, 0, 14, 0, 0, 0 };
                case '+': return new[] { 0, 4, 4, 31, 4, 4, 0 };
                case '/': return new[] { 1, 1, 2, 4, 8, 16, 16 };
                case '\'': return new[] { 4, 4, 8, 0, 0, 0, 0 };
                case '#': return new[] { 10, 10, 31, 10, 31, 10, 10 };
                case '&': return new[] { 12, 18, 20, 8, 21, 18, 13 };
                case '°': return new[] { 12, 18, 12, 0, 0, 0, 0 };
                default: return null;
            }
        }

        /// <summary>Letra sem acento e o acento que vai em cima (0 = nenhum).</summary>
        private static char Split(char c, out char accent)
        {
            accent = '\0';
            switch (c)
            {
                case 'Á': accent = '´'; return 'A';
                case 'À': accent = '`'; return 'A';
                case 'Â': accent = '^'; return 'A';
                case 'Ã': accent = '~'; return 'A';
                case 'É': accent = '´'; return 'E';
                case 'Ê': accent = '^'; return 'E';
                case 'Í': accent = '´'; return 'I';
                case 'Ó': accent = '´'; return 'O';
                case 'Ô': accent = '^'; return 'O';
                case 'Õ': accent = '~'; return 'O';
                case 'Ú': accent = '´'; return 'U';
                case 'Ç': accent = ','; return 'C';
                default: return c;
            }
        }

        public static int Measure(string text, int scale = 1, int spacing = 1)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            return (text.Length * (GlyphWidth + spacing) - spacing) * scale;
        }

        /// <summary>Escreve <paramref name="text"/> (maiúsculas) com o canto de baixo da linha em (x, y).</summary>
        public static void Draw(PixelCanvas canvas, string text, int x, int y, Color32 color, int scale = 1, int spacing = 1)
        {
            if (string.IsNullOrEmpty(text)) return;
            text = text.ToUpperInvariant();
            int cursor = x;
            for (int i = 0; i < text.Length; i++)
            {
                char accent;
                char letter = Split(text[i], out accent);
                int[] rows = Glyph(letter);
                if (rows != null)
                {
                    for (int row = 0; row < GlyphHeight; row++)
                    {
                        int bits = rows[row];
                        for (int col = 0; col < GlyphWidth; col++)
                        {
                            if ((bits & (16 >> col)) == 0) continue;
                            canvas.FillRect(cursor + col * scale, y + (GlyphHeight - 1 - row) * scale, scale, scale, color);
                        }
                    }
                }

                DrawAccent(canvas, accent, cursor, y, color, scale);
                cursor += (GlyphWidth + spacing) * scale;
            }
        }

        /// <summary>Escreve centralizado em <paramref name="centerX"/>.</summary>
        public static void DrawCentered(PixelCanvas canvas, string text, int centerX, int y, Color32 color, int scale = 1,
            int spacing = 1)
        {
            Draw(canvas, text, centerX - Measure(text, scale, spacing) / 2, y, color, scale, spacing);
        }

        private static void DrawAccent(PixelCanvas canvas, char accent, int x, int y, Color32 color, int scale)
        {
            int top = y + GlyphHeight * scale + scale;
            switch (accent)
            {
                case '´':
                    canvas.FillRect(x + 2 * scale, top, scale, scale, color);
                    canvas.FillRect(x + 3 * scale, top + scale, scale, scale, color);
                    break;
                case '`':
                    canvas.FillRect(x + 2 * scale, top, scale, scale, color);
                    canvas.FillRect(x + 1 * scale, top + scale, scale, scale, color);
                    break;
                case '^':
                    canvas.FillRect(x + 1 * scale, top, scale, scale, color);
                    canvas.FillRect(x + 2 * scale, top + scale, scale, scale, color);
                    canvas.FillRect(x + 3 * scale, top, scale, scale, color);
                    break;
                case '~':
                    canvas.FillRect(x + 0 * scale, top, scale, scale, color);
                    canvas.FillRect(x + 1 * scale, top + scale, scale, scale, color);
                    canvas.FillRect(x + 2 * scale, top, scale, scale, color);
                    canvas.FillRect(x + 3 * scale, top + scale, scale, scale, color);
                    break;
                case ',':
                    // Cedilha embaixo da letra.
                    canvas.FillRect(x + 2 * scale, y - scale, scale, scale, color);
                    canvas.FillRect(x + 1 * scale, y - 2 * scale, 2 * scale, scale, color);
                    break;
            }
        }
    }
}
