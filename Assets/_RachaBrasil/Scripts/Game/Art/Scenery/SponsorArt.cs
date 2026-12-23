using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>Como as placas de patrocinador da mureta são desenhadas.</summary>
    public enum SponsorLook
    {
        /// <summary>A placa de antes: cor chapada, uma letra só, contorno preto.</summary>
        Atual,
        /// <summary>Chapas, lonas e pinturas novas, com letras variadas e sombra que puxa para o azul.</summary>
        Nova,
        /// <summary>As mesmas placas depois de anos no sol: desbotadas, descascando, com ferrugem e sujeira.</summary>
        Gasta,
        /// <summary>Caixas de acrílico e letreiros de neon, que acendem quando a pista é de noite.</summary>
        Luminosa
    }

    /// <summary>
    /// Placas de patrocinador (todos inventados) a 96 px/m. Cada patrocinador tem as suas cores, a
    /// sua letra, o seu ícone e o seu formato (chapa, lona ou pintura na mureta), como numa pista
    /// de verdade, onde nenhuma placa é igual à outra.
    /// </summary>
    public static class SponsorArt
    {
        public const float HeightM = 0.62f;
        public const float WidthM = 3.2f;

        /// <summary>Folga em volta da caixa para o brilho (só na <see cref="SponsorLook.Luminosa"/>).</summary>
        public const int GlowPad = 12;

        public enum Face { Bloco, Condensada, Larga, Italica, Pincel }

        public enum Icon { Nenhum, Turbo, Pneu, Gota, Pistao, Raio, Chama, Chip, Xadrez, Gancho, Tigela, Relogio, Engrenagem }

        public enum Format { Chapa, Lona, Pintura }

        public sealed class Sponsor
        {
            public string name;
            public string line2;
            public Icon icon;
            public Face face;
            /// <summary>0 ícone à esquerda, 1 bloco dividido, 2 faixas de corrida, 3 risco de velocidade.</summary>
            public int layout;
            public Format format;
            /// <summary>Luminosa: letreiro de neon em vez de caixa de acrílico.</summary>
            public bool neon;
            public Color32 background;
            public Color32 ink;
            public Color32 accent;
        }

        private static Color32 C(int r, int g, int b)
        {
            return new Color32((byte)r, (byte)g, (byte)b, 255);
        }

        /// <summary>Na mesma ordem de <see cref="TrackScenery.Sponsors"/>.</summary>
        public static readonly Sponsor[] Sponsors =
        {
            new Sponsor { name = "TURBÃO PEÇAS", line2 = "AUTO PEÇAS - TEL 41 3333-0402", icon = Icon.Turbo, face = Face.Larga, layout = 0,
                format = Format.Chapa, background = C(250, 204, 30), ink = C(26, 26, 32), accent = C(206, 32, 38) },
            new Sponsor { name = "PNEUS RODÃO", line2 = "NOVOS E REMOLD", icon = Icon.Pneu, face = Face.Condensada, layout = 1,
                format = Format.Lona, background = C(26, 26, 32), ink = C(250, 214, 40), accent = C(240, 120, 30) },
            new Sponsor { name = "ÓLEO BRAVO", line2 = "LUBRIFICANTES", icon = Icon.Gota, face = Face.Italica, layout = 3,
                format = Format.Chapa, neon = true, background = C(24, 110, 60), ink = C(250, 250, 240), accent = C(250, 214, 40) },
            new Sponsor { name = "RETÍFICA SÃO JORGE", line2 = "DESDE 1979", icon = Icon.Pistao, face = Face.Pincel, layout = 0,
                format = Format.Pintura, background = C(240, 236, 226), ink = C(30, 60, 140), accent = C(200, 30, 36) },
            new Sponsor { name = "NITRO SUL", line2 = "MAIS 150 CV NA HORA", icon = Icon.Raio, face = Face.Italica, layout = 3,
                format = Format.Lona, neon = true, background = C(30, 60, 150), ink = C(250, 250, 244), accent = C(70, 190, 235) },
            new Sponsor { name = "ESCAPES TORNADO", line2 = "INOX SOB MEDIDA", icon = Icon.Chama, face = Face.Condensada, layout = 2,
                format = Format.Chapa, background = C(200, 30, 36), ink = C(250, 250, 244), accent = C(26, 26, 32) },
            new Sponsor { name = "INJEÇÃO PRO", line2 = "PROGRAMÁVEL - DINAMÔMETRO", icon = Icon.Chip, face = Face.Larga, layout = 1,
                format = Format.Chapa, neon = true, background = C(36, 38, 46), ink = C(250, 250, 244), accent = C(130, 220, 60) },
            new Sponsor { name = "RACHA BRASIL", line2 = "402 METROS DE EMOÇÃO", icon = Icon.Xadrez, face = Face.Italica, layout = 2,
                format = Format.Lona, background = C(24, 130, 70), ink = C(250, 214, 40), accent = C(30, 60, 150) },
            new Sponsor { name = "GUINCHO JÁ", line2 = "24 HORAS - TEL 41 3333-0911", icon = Icon.Gancho, face = Face.Bloco, layout = 0,
                format = Format.Pintura, background = C(250, 140, 20), ink = C(26, 26, 32), accent = C(250, 250, 244) },
            new Sponsor { name = "AÇAÍ DO PISTÃO", line2 = "COM GRANOLA E LEITE EM PÓ", icon = Icon.Tigela, face = Face.Pincel, layout = 0,
                format = Format.Pintura, neon = true, background = C(90, 30, 110), ink = C(250, 250, 240), accent = C(120, 200, 60) },
            new Sponsor { name = "BORRACHARIA 24H", line2 = "ABERTO DIA E NOITE", icon = Icon.Relogio, face = Face.Pincel, layout = 1,
                format = Format.Chapa, background = C(230, 226, 214), ink = C(200, 30, 36), accent = C(26, 26, 32) },
            new Sponsor { name = "CÂMBIO BRUTO", line2 = "AUTOMÁTICO E MANUAL", icon = Icon.Engrenagem, face = Face.Condensada, layout = 0,
                format = Format.Lona, background = C(240, 240, 234), ink = C(26, 26, 32), accent = C(240, 120, 30) }
        };

        // =====================================================================
        //  CORES
        // =====================================================================

        private static readonly Color32 CoolShadow = C(34, 30, 78);
        private static readonly Color32 WarmLight = C(255, 246, 206);
        private static readonly Color32 SunFade = C(226, 224, 214);
        private static readonly Color32 Dirt = C(92, 80, 64);
        private static readonly Color32 Rust = C(150, 72, 30);
        private static readonly Color32 Galvanized = C(168, 172, 170);
        private static readonly Color32 Concrete = C(150, 146, 138);
        private static readonly Color32 Aluminum = C(150, 154, 160);
        private static readonly Color32 White = C(255, 255, 255);

        public static Color32 Mix(Color32 a, Color32 b, float t)
        {
            t = Mathf.Clamp(t, 0f, 1f);
            return new Color32(
                (byte)Mathf.RoundToInt(a.r + (b.r - a.r) * t),
                (byte)Mathf.RoundToInt(a.g + (b.g - a.g) * t),
                (byte)Mathf.RoundToInt(a.b + (b.b - a.b) * t),
                a.a);
        }

        /// <summary>Sombra que esfria: escurece e puxa para o azul-arroxeado, em vez de só escurecer.</summary>
        public static Color32 Dark(Color32 color, float amount)
        {
            return Mix(PlaceholderArt.Shade(color, 1f - amount * 0.55f), CoolShadow, amount * 0.35f);
        }

        /// <summary>Luz que esquenta: clareia puxando para o amarelo.</summary>
        public static Color32 Light(Color32 color, float amount)
        {
            return Mix(color, WarmLight, amount);
        }

        private static bool Bright(Color32 c)
        {
            return c.r * 3 + c.g * 6 + c.b > 1500;
        }

        // Pontilhado ordenado 4x4 em blocos de 2 px (o grão do cenário).
        private static readonly int[] Bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

        private static float Dither(int x, int y)
        {
            return (Bayer[((y / 2) % 4) * 4 + (x / 2) % 4] + 0.5f) / 16f;
        }

        // =====================================================================
        //  LETRAS
        // =====================================================================

        /// <summary>Máscara do texto (branco no transparente) já no tamanho final e com o estilo da letra.</summary>
        public static PixelCanvas TextMask(string text, Face face, int sx, int sy, int seed, out int baseline)
        {
            const int sourceBase = 3;
            int mw = Mathf.Max(1, PixelFont.Measure(text, 1));
            var source = new PixelCanvas(mw, 14);
            PixelFont.Draw(source, text, 0, sourceBase, White, 1);

            float shear = face == Face.Italica ? 0.28f : 0f;
            int bold = face == Face.Larga ? Mathf.Max(1, sx / 2) : 0;
            int h = 14 * sy;
            int extra = Mathf.CeilToInt(shear * h) + bold + (face == Face.Pincel ? 4 : 0);
            int w = mw * sx + extra;
            var mask = new PixelCanvas(w, h);
            baseline = sourceBase * sy;

            int letters = text.Length + 1;
            var lift = new int[letters];
            var tilt = new float[letters];
            if (face == Face.Pincel)
            {
                var dice = new SceneryArt.Dice(seed * 31 + 7);
                for (int i = 0; i < letters; i++)
                {
                    lift[i] = dice.Range(-1, 2) * Mathf.Max(1, sy / 2);
                    tilt[i] = dice.Range(-0.08f, 0.1f);
                }
            }

            for (int oy = 0; oy < h; oy++)
            {
                for (int ox = 0; ox < w; ox++)
                {
                    int fx = ox - Mathf.RoundToInt(shear * (oy - baseline));
                    if (fx < 0) continue;
                    int letter = Mathf.Min(letters - 1, fx / sx / (PixelFont.GlyphWidth + 1));
                    int ly = oy - lift[letter];
                    fx -= Mathf.RoundToInt(tilt[letter] * (ly - baseline));
                    if (fx < 0 || ly < 0) continue;
                    int srcX = fx / sx;
                    int srcY = ly / sy;
                    if (srcX >= mw || srcY >= 14) continue;
                    if (source.Pixels[srcY * mw + srcX].a == 0)
                    {
                        // Acentos e cedilha: liga os degraus na diagonal (o til vira onda, não dois pontos).
                        bool accentRow = srcY >= sourceBase + PixelFont.GlyphHeight || srcY < sourceBase;
                        if (!accentRow || sx < 2) continue;
                        int qx = fx % sx < sx / 2 ? -1 : 1;
                        int qy = ly % sy < sy / 2 ? -1 : 1;
                        if (source.GetPixel(srcX + qx, srcY).a == 0 || source.GetPixel(srcX, srcY + qy).a == 0) continue;
                        mask.Pixels[oy * w + ox] = White;
                        continue;
                    }

                    // Pincel: cantos de cada bloco arredondados, como tinta.
                    if (face == Face.Pincel && sx > 2 && sy > 2)
                    {
                        int cx = fx % sx;
                        int cy = ly % sy;
                        bool corner = (cx == 0 || cx == sx - 1) && (cy == 0 || cy == sy - 1);
                        if (corner && !Neighbor(source, srcX, srcY, cx == 0 ? -1 : 1, cy == 0 ? -1 : 1)) continue;
                    }

                    mask.Pixels[oy * w + ox] = White;
                }
            }

            if (bold > 0)
            {
                var copy = (Color32[])mask.Pixels.Clone();
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        if (copy[y * w + x].a == 0) continue;
                        for (int b = 1; b <= bold && x + b < w; b++) mask.Pixels[y * w + x + b] = White;
                    }
            }

            return mask;
        }

        private static bool Neighbor(PixelCanvas source, int x, int y, int dx, int dy)
        {
            return source.GetPixel(x + dx, y).a > 0 || source.GetPixel(x, y + dy).a > 0;
        }

        /// <summary>Largura útil da máscara (sem a folga da direita).</summary>
        private static int MaskWidth(PixelCanvas mask)
        {
            for (int x = mask.Width - 1; x >= 0; x--)
                for (int y = 0; y < mask.Height; y++)
                    if (mask.Pixels[y * mask.Width + x].a > 0) return x + 1;
            return 0;
        }

        private static bool On(PixelCanvas mask, int x, int y)
        {
            return x >= 0 && y >= 0 && x < mask.Width && y < mask.Height && mask.Pixels[y * mask.Width + x].a > 0;
        }

        /// <summary>
        /// Pinta a máscara: sombra projetada, contorno, e o recheio em dois tons (claro em cima,
        /// mais fechado embaixo, como letreiro pintado).
        /// </summary>
        private static void Paint(PixelCanvas canvas, PixelCanvas mask, int x0, int y0, Color32 fill, Color32 fillLow,
            Color32 outline, int outlineSize, Color32 shadow, int shadowOffset, int splitRow)
        {
            if (shadowOffset > 0)
            {
                for (int y = 0; y < mask.Height; y++)
                    for (int x = 0; x < mask.Width; x++)
                        if (On(mask, x, y)) canvas.SetPixel(x0 + x + shadowOffset, y0 + y - shadowOffset, shadow);
            }

            if (outlineSize > 0)
            {
                for (int y = -outlineSize; y < mask.Height + outlineSize; y++)
                {
                    for (int x = -outlineSize; x < mask.Width + outlineSize; x++)
                    {
                        if (On(mask, x, y)) continue;
                        bool near = false;
                        for (int dy = -outlineSize; dy <= outlineSize && !near; dy++)
                            for (int dx = -outlineSize; dx <= outlineSize && !near; dx++)
                                if (Mathf.Abs(dx) + Mathf.Abs(dy) <= outlineSize + 1 && On(mask, x + dx, y + dy)) near = true;
                        if (near) canvas.SetPixel(x0 + x, y0 + y, outline);
                    }
                }
            }

            for (int y = 0; y < mask.Height; y++)
                for (int x = 0; x < mask.Width; x++)
                    if (On(mask, x, y)) canvas.SetPixel(x0 + x, y0 + y, y < splitRow ? fillLow : fill);
        }

        private struct TextBlock
        {
            public PixelCanvas name;
            public int nameBase;
            public int nameWidth;
            public int nameHeight;
            public PixelCanvas line2;
            public int line2Base;
            public int line2Width;
            public int sy;
        }

        private static bool HasAccent(string text)
        {
            foreach (char ch in text)
                if ("ÁÀÂÃÉÊÍÓÔÕÚ".IndexOf(ch) >= 0) return true;
            return false;
        }

        /// <summary>Altura do nome da linha de base até o alto do acento.</summary>
        public static int NameTop(string text, int sy)
        {
            return (HasAccent(text) ? PixelFont.GlyphHeight + 3 : PixelFont.GlyphHeight) * sy;
        }

        /// <summary>Acha o maior tamanho de letra que cabe na largura e na altura.</summary>
        private static TextBlock Fit(Sponsor s, int room, int maxHeight, bool line2Inside, int seed)
        {
            var block = new TextBlock();
            if (!string.IsNullOrEmpty(s.line2)) FitLine2(s, room, seed, ref block);
            int below = block.line2 != null && !line2Inside ? PixelFont.GlyphHeight * 2 + 3 : 0;
            int[] heights = s.face == Face.Condensada ? new[] { 5, 4, 3, 2 } : new[] { 4, 3, 2 };
            foreach (int sy in heights)
            {
                if (sy > 2 && NameTop(s.name, sy) + below > maxHeight) continue;
                int[] widths = s.face == Face.Condensada ? new[] { sy - 1, sy - 2 } : new[] { sy + 1, sy, sy - 1 };
                foreach (int sx in widths)
                {
                    if (sx < 1) continue;
                    block.name = TextMask(s.name, s.face, sx, sy, seed, out block.nameBase);
                    block.nameWidth = MaskWidth(block.name);
                    block.sy = sy;
                    if (block.nameWidth <= room) break;
                }

                if (block.nameWidth <= room) break;
            }

            block.nameHeight = PixelFont.GlyphHeight * block.sy;
            return block;
        }

        private static void FitLine2(Sponsor s, int room, int seed, ref TextBlock block)
        {
            if (!string.IsNullOrEmpty(s.line2))
            {
                Face small = s.face == Face.Pincel ? Face.Bloco : s.face == Face.Larga ? Face.Bloco : s.face;
                block.line2 = TextMask(s.line2, small, 2, 2, seed + 1, out block.line2Base);
                block.line2Width = MaskWidth(block.line2);
                if (block.line2Width > room)
                {
                    block.line2 = TextMask(s.line2, Face.Bloco, 1, 2, seed + 1, out block.line2Base);
                    block.line2Width = MaskWidth(block.line2);
                }

                if (block.line2Width > room) block.line2 = null;
            }
        }

        // =====================================================================
        //  ÍCONES
        // =====================================================================

        /// <summary>Ícone do patrocinador num quadrado de <paramref name="size"/> px com o canto de baixo em (x, y).</summary>
        public static void DrawIcon(PixelCanvas c, Icon icon, int x, int y, int size, Color32 main, Color32 detail, Color32 back)
        {
            float cx = x + size * 0.5f;
            float cy = y + size * 0.5f;
            float r = size * 0.5f;
            Color32 mainDark = Dark(main, 0.45f);
            Color32 mainLight = Light(main, 0.35f);
            switch (icon)
            {
                case Icon.Turbo:
                    c.FillRect(Mathf.RoundToInt(cx), Mathf.RoundToInt(cy + r * 0.35f), Mathf.RoundToInt(r * 0.95f),
                        Mathf.RoundToInt(r * 0.55f), mainDark);
                    c.FillCircle(cx, cy, r * 0.9f, mainDark);
                    c.FillCircle(cx, cy, r * 0.78f, main);
                    c.FillCircle(cx - r * 0.08f, cy + r * 0.08f, r * 0.55f, mainDark);
                    c.FillCircle(cx - r * 0.12f, cy + r * 0.12f, r * 0.42f, main);
                    c.FillCircle(cx, cy, r * 0.22f, detail);
                    c.FillCircle(cx - r * 0.3f, cy + r * 0.35f, r * 0.12f, mainLight);
                    break;
                case Icon.Pneu:
                    c.FillCircle(cx, cy, r * 0.95f, C(30, 30, 34));
                    for (int i = 0; i < 16; i++)
                    {
                        float a = i * Mathf.PI / 8f;
                        c.FillCircle(cx + Mathf.Cos(a) * r * 0.9f, cy + Mathf.Sin(a) * r * 0.9f, r * 0.09f, C(14, 14, 18));
                    }

                    c.FillCircle(cx, cy, r * 0.58f, C(54, 54, 60));
                    c.FillCircle(cx, cy, r * 0.5f, detail);
                    c.FillCircle(cx - r * 0.1f, cy + r * 0.1f, r * 0.32f, Light(detail, 0.4f));
                    c.FillCircle(cx, cy, r * 0.14f, Dark(detail, 0.5f));
                    break;
                case Icon.Gota:
                    c.FillCircle(cx, cy - r * 0.25f, r * 0.6f, main);
                    c.FillPolygon(main, cx - r * 0.52f, cy - r * 0.05f, cx, cy + r * 0.95f, cx + r * 0.52f, cy - r * 0.05f);
                    c.FillCircle(cx + r * 0.12f, cy - r * 0.45f, r * 0.3f, mainDark);
                    c.FillCircle(cx - r * 0.22f, cy - r * 0.12f, r * 0.14f, mainLight);
                    c.FillRect(Mathf.RoundToInt(cx - r * 0.3f), Mathf.RoundToInt(cy + r * 0.1f), 2, Mathf.RoundToInt(r * 0.3f), mainLight);
                    break;
                case Icon.Pistao:
                {
                    int pw = Mathf.RoundToInt(size * 0.62f);
                    int px = Mathf.RoundToInt(cx - pw * 0.5f);
                    int top = y + size - 2;
                    c.FillRect(px, top - Mathf.RoundToInt(size * 0.5f), pw, Mathf.RoundToInt(size * 0.5f), main);
                    for (int i = 1; i <= 3; i++) c.FillRect(px, top - i * 4, pw, 1, mainDark);
                    c.FillRect(px, top - Mathf.RoundToInt(size * 0.5f), 3, Mathf.RoundToInt(size * 0.5f), mainLight);
                    int rodW = Mathf.Max(4, pw / 4);
                    c.FillRect(Mathf.RoundToInt(cx - rodW * 0.5f), y + 4, rodW, Mathf.RoundToInt(size * 0.45f), mainDark);
                    c.FillCircle(cx, y + 5, rodW * 0.9f, mainDark);
                    c.FillCircle(cx, top - size * 0.32f, rodW * 0.45f, detail);
                    break;
                }
                case Icon.Raio:
                    c.FillPolygon(mainDark, cx + r * 0.25f, cy + r, cx - r * 0.55f, cy - r * 0.05f, cx - r * 0.02f, cy - r * 0.05f,
                        cx - r * 0.3f, cy - r, cx + r * 0.6f, cy + r * 0.12f, cx + r * 0.05f, cy + r * 0.12f);
                    c.FillPolygon(main, cx + r * 0.18f, cy + r * 0.92f, cx - r * 0.45f, cy - r * 0.0f, cx - r * 0.05f, cy - r * 0.0f,
                        cx - r * 0.24f, cy - r * 0.86f, cx + r * 0.5f, cy + r * 0.1f, cx + r * 0.02f, cy + r * 0.1f);
                    break;
                case Icon.Chama:
                    c.FillPolygon(C(200, 40, 20), cx - r * 0.7f, cy - r * 0.8f, cx + r * 0.7f, cy - r * 0.8f, cx + r * 0.55f, cy + r * 0.2f,
                        cx + r * 0.2f, cy + r * 0.95f, cx + r * 0.05f, cy + r * 0.35f, cx - r * 0.3f, cy + r * 0.8f, cx - r * 0.55f, cy + r * 0.1f);
                    c.FillPolygon(C(250, 140, 30), cx - r * 0.45f, cy - r * 0.8f, cx + r * 0.45f, cy - r * 0.8f, cx + r * 0.32f, cy + r * 0.05f,
                        cx + r * 0.08f, cy + r * 0.5f, cx - r * 0.1f, cy + r * 0.1f, cx - r * 0.35f, cy + r * 0.35f);
                    c.FillPolygon(C(255, 230, 120), cx - r * 0.2f, cy - r * 0.8f, cx + r * 0.22f, cy - r * 0.8f, cx + r * 0.12f, cy - r * 0.2f,
                        cx - r * 0.05f, cy + r * 0.05f, cx - r * 0.18f, cy - r * 0.3f);
                    break;
                case Icon.Chip:
                {
                    int body = Mathf.RoundToInt(size * 0.6f);
                    int bx = Mathf.RoundToInt(cx - body * 0.5f);
                    int by = Mathf.RoundToInt(cy - body * 0.5f);
                    for (int i = 0; i < 4; i++)
                    {
                        int o = bx + 3 + i * (body - 6) / 3;
                        c.FillRect(o, by - 5, 3, body + 10, Light(detail, 0.3f));
                        c.FillRect(bx - 5, by + 3 + i * (body - 6) / 3, body + 10, 3, Light(detail, 0.3f));
                    }

                    c.FillRect(bx, by, body, body, C(30, 32, 38));
                    c.FillRect(bx + 1, by + body - 3, body - 2, 2, C(70, 74, 84));
                    c.FillRect(bx + body / 4, by + body / 4, body / 2, body / 2, main);
                    break;
                }
                case Icon.Xadrez:
                {
                    int pole = Mathf.RoundToInt(cx - r * 0.7f);
                    c.FillRect(pole, y + 2, 3, size - 4, C(210, 210, 206));
                    int fw = Mathf.RoundToInt(size * 0.75f);
                    int fh = Mathf.RoundToInt(size * 0.5f);
                    int sq = Mathf.Max(3, fw / 5);
                    for (int fx = 0; fx < fw; fx++)
                    {
                        int wave = Mathf.RoundToInt(Mathf.Sin(fx * 0.25f) * 2f);
                        for (int fy = 0; fy < fh; fy++)
                        {
                            bool dark = ((fx / sq) + (fy / sq)) % 2 == 0;
                            Color32 col = dark ? C(20, 20, 24) : C(244, 244, 238);
                            if (Mathf.Sin(fx * 0.25f) < -0.3f) col = dark ? C(10, 10, 14) : C(200, 200, 204);
                            c.SetPixel(pole + 3 + fx, y + size - 3 - fh + fy + wave, col);
                        }
                    }

                    break;
                }
                case Icon.Gancho:
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float ly = y + size - 4 - i * size * 0.14f;
                        c.FillEllipse(cx, ly, r * 0.12f, r * 0.16f, mainDark);
                        c.FillEllipse(cx, ly, r * 0.05f, r * 0.08f, back);
                    }

                    c.FillCircle(cx, cy - r * 0.25f, r * 0.55f, main);
                    c.FillCircle(cx, cy - r * 0.25f, r * 0.32f, back);
                    c.FillRect(Mathf.RoundToInt(cx), Mathf.RoundToInt(cy - r * 0.3f), Mathf.RoundToInt(r * 0.6f), Mathf.RoundToInt(r * 0.6f), back);
                    c.FillRect(Mathf.RoundToInt(cx - r * 0.12f), Mathf.RoundToInt(cy - r * 0.05f), Mathf.RoundToInt(r * 0.24f),
                        Mathf.RoundToInt(r * 0.5f), main);
                    c.FillCircle(cx + r * 0.42f, cy - r * 0.02f, r * 0.12f, main);
                    break;
                }
                case Icon.Tigela:
                    for (int i = 0; i < 9; i++)
                        c.FillCircle(cx - r * 0.55f + i * r * 0.14f, cy + r * 0.05f + (i % 2) * 2, r * 0.14f, i % 3 == 0 ? C(210, 170, 90) : C(70, 20, 80));
                    c.FillEllipse(cx, cy - r * 0.05f, r * 0.85f, r * 0.12f, C(60, 16, 70));
                    for (int yy = 0; yy < Mathf.RoundToInt(r * 0.7f); yy++)
                    {
                        float half = r * 0.85f * Mathf.Sqrt(1f - (yy / (r * 0.7f)) * (yy / (r * 0.7f)));
                        c.FillRect(Mathf.RoundToInt(cx - half), Mathf.RoundToInt(cy - r * 0.1f - yy), Mathf.RoundToInt(half * 2f), 1, detail);
                    }

                    c.FillRect(Mathf.RoundToInt(cx - r * 0.5f), Mathf.RoundToInt(cy - r * 0.35f), Mathf.RoundToInt(r * 0.25f), 2, Light(detail, 0.4f));
                    c.Line(Mathf.RoundToInt(cx + r * 0.3f), Mathf.RoundToInt(cy), Mathf.RoundToInt(cx + r * 0.75f), Mathf.RoundToInt(cy + r * 0.8f), C(220, 220, 214));
                    break;
                case Icon.Relogio:
                    c.FillCircle(cx, cy, r * 0.92f, main);
                    c.FillCircle(cx, cy, r * 0.76f, C(250, 250, 244));
                    for (int i = 0; i < 12; i++)
                    {
                        float a = i * Mathf.PI / 6f;
                        c.FillRect(Mathf.RoundToInt(cx + Mathf.Cos(a) * r * 0.62f), Mathf.RoundToInt(cy + Mathf.Sin(a) * r * 0.62f), 2, 2, detail);
                    }

                    c.Line(Mathf.RoundToInt(cx), Mathf.RoundToInt(cy), Mathf.RoundToInt(cx), Mathf.RoundToInt(cy + r * 0.55f), detail);
                    c.Line(Mathf.RoundToInt(cx + 1), Mathf.RoundToInt(cy), Mathf.RoundToInt(cx + 1), Mathf.RoundToInt(cy + r * 0.55f), detail);
                    c.Line(Mathf.RoundToInt(cx), Mathf.RoundToInt(cy), Mathf.RoundToInt(cx + r * 0.4f), Mathf.RoundToInt(cy - r * 0.1f), main);
                    c.Line(Mathf.RoundToInt(cx), Mathf.RoundToInt(cy + 1), Mathf.RoundToInt(cx + r * 0.4f), Mathf.RoundToInt(cy - r * 0.1f + 1), main);
                    break;
                case Icon.Engrenagem:
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i * Mathf.PI / 4f;
                        SceneryArt.Capsule(c, cx, cy, cx + Mathf.Cos(a) * r * 0.85f, cy + Mathf.Sin(a) * r * 0.85f, r * 0.16f, mainDark);
                    }

                    c.FillCircle(cx, cy, r * 0.68f, mainDark);
                    c.FillCircle(cx, cy, r * 0.6f, main);
                    c.FillCircle(cx - r * 0.12f, cy + r * 0.12f, r * 0.4f, mainLight);
                    c.FillCircle(cx, cy, r * 0.36f, main);
                    c.FillCircle(cx, cy, r * 0.2f, back);
                    break;
            }
        }

        // =====================================================================
        //  PLACA
        // =====================================================================

        /// <summary>
        /// Desenha a placa. Pivô embaixo no meio da placa: na <see cref="SponsorLook.Luminosa"/> a tela
        /// tem <see cref="GlowPad"/> px de folga em volta (use <see cref="Pivot"/>). <paramref name="lit"/>
        /// acende a luminosa (pista de noite); <paramref name="nightLight"/> tinge o resto à noite.
        /// </summary>
        public static PixelCanvas Draw(Sponsor s, SponsorLook look, int seed, bool lit, Color32 nightLight, float widthM = WidthM)
        {
            int w = SceneryArt.Px(widthM);
            int h = SceneryArt.Px(HeightM);
            if (look == SponsorLook.Luminosa) return DrawLuminous(s, w, h, seed, lit, nightLight);

            var board = new PixelCanvas(w, h);
            Format format = s.format;
            DrawBase(board, s, format, seed);
            DrawContent(board, s, seed, format, false);
            if (format == Format.Chapa) DrawSheen(board, s.background);
            if (look == SponsorLook.Gasta) Weather(board, s, format, seed);
            Finish(board, s, format, look, seed);

            // Lona: as cordas sobem até o alambrado.
            if (format == Format.Lona)
            {
                var withRopes = new PixelCanvas(w, h + 8);
                SceneryArt.Blit(withRopes, board, 0, 0);
                var rope = C(226, 224, 214);
                for (int x = 6; x < w; x += (w - 13) / 4)
                {
                    withRopes.FillRect(x + 1, h - 3, 2, 11, rope);
                    withRopes.FillRect(x + 2, h - 3, 1, 11, Dark(rope, 0.3f));
                }

                board = withRopes;
            }

            return board;
        }

        public static Vector2 Pivot(SponsorLook look)
        {
            if (look != SponsorLook.Luminosa) return new Vector2(0.5f, 0f);
            return new Vector2(0.5f, GlowPad / (float)(SceneryArt.Px(HeightM) + GlowPad * 2));
        }

        private static void DrawBase(PixelCanvas c, Sponsor s, Format format, int seed)
        {
            int w = c.Width;
            int h = c.Height;
            Color32 bg = s.background;
            switch (format)
            {
                case Format.Chapa:
                    // Chapa com degradê em faixas (posterizado) e moldura de alumínio com chanfro.
                    for (int y = 0; y < h; y++)
                    {
                        float t = y / (float)(h - 1);
                        int band = Mathf.FloorToInt(t * 4f);
                        Color32 color = band >= 3 ? Light(bg, 0.1f) : band == 0 ? Dark(bg, 0.12f) : bg;
                        c.FillRect(0, y, w, 1, color);
                    }

                    c.FillRect(0, 0, w, 4, Aluminum);
                    c.FillRect(0, h - 4, w, 4, Aluminum);
                    c.FillRect(0, 0, 4, h, Aluminum);
                    c.FillRect(w - 4, 0, 4, h, Aluminum);
                    c.FillRect(0, h - 2, w, 1, Light(Aluminum, 0.5f));
                    c.FillRect(1, 0, 1, h, Light(Aluminum, 0.35f));
                    c.FillRect(0, 1, w, 1, Dark(Aluminum, 0.35f));
                    c.FillRect(w - 2, 0, 1, h, Dark(Aluminum, 0.3f));
                    c.FillRect(4, h - 5, w - 8, 1, Dark(bg, 0.35f));
                    c.FillRect(4, 4, 1, h - 9, Dark(bg, 0.2f));
                    break;
                case Format.Lona:
                    // Lona esticada: dobras verticais suaves e a bainha mais escura.
                    for (int x = 0; x < w; x++)
                    {
                        float fold = Mathf.Sin(x * 0.11f + seed) * 0.5f + Mathf.Sin(x * 0.037f + seed * 3f) * 0.5f;
                        Color32 col = fold > 0.55f ? Light(bg, 0.07f) : fold < -0.55f ? Dark(bg, 0.08f) : bg;
                        c.FillRect(x, 0, 1, h, col);
                    }

                    c.FillRect(0, 0, w, 3, Dark(bg, 0.25f));
                    c.FillRect(0, h - 3, w, 3, Dark(bg, 0.18f));
                    c.FillRect(0, 0, 3, h, Dark(bg, 0.22f));
                    c.FillRect(w - 3, 0, 3, h, Dark(bg, 0.22f));
                    break;
                default:
                    // Pintura direto no reboco da mureta: o grão do cimento aparece pela tinta.
                    for (int y = 0; y < h; y++)
                    {
                        for (int x = 0; x < w; x++)
                        {
                            int g = SceneryArt.Grain(x, y, 37 + seed);
                            Color32 col = g > 220 ? Dark(bg, 0.1f) : g < 24 ? Light(bg, 0.08f) : bg;
                            c.Pixels[y * w + x] = col;
                        }
                    }

                    // Borda de pincel: a tinta não chega reta até o canto.
                    for (int x = 0; x < w; x++)
                    {
                        int top = SceneryArt.Grain(x, 1, seed) % 3;
                        int bottom = SceneryArt.Grain(x, 5, seed) % 3;
                        for (int k = 0; k < top; k++) c.SetPixel(x, h - 1 - k, SceneryArt.Clear);
                        for (int k = 0; k < bottom; k++) c.SetPixel(x, k, SceneryArt.Clear);
                    }

                    break;
            }
        }

        /// <summary>Ícone, nome e segunda linha conforme o layout do patrocinador.</summary>
        private static void DrawContent(PixelCanvas c, Sponsor s, int seed, Format format, bool neonPreview)
        {
            int w = c.Width;
            int h = c.Height;
            int frame = format == Format.Chapa ? 6 : 5;
            Color32 bg = s.background;
            Color32 ink = s.ink;
            Color32 accent = s.accent;
            int iconSize = h - frame * 2 - 2;
            int textLeft = frame + 4;
            int textRight = w - frame - 4;

            switch (s.layout)
            {
                case 0:
                {
                    int iconX = frame + 6;
                    DrawIcon(c, s.icon, iconX, frame + 1, iconSize, accent, ink, bg);
                    textLeft = iconX + iconSize + 6;
                    break;
                }
                case 1:
                {
                    // Bloco da cor de destaque à esquerda, cortado na diagonal.
                    int split = Mathf.RoundToInt(w * 0.27f);
                    c.FillPolygon(accent, frame, frame, split + 10, frame, split - 6, h - frame, frame, h - frame);
                    c.FillPolygon(Light(accent, 0.15f), frame, h - frame - 4, split - 5, h - frame - 4, split - 6, h - frame, frame, h - frame);
                    c.FillPolygon(Dark(accent, 0.3f), split + 7, frame, split + 10, frame, split - 6, h - frame, split - 9, h - frame);
                    Color32 iconMain = Bright(accent) ? ink : bg;
                    DrawIcon(c, s.icon, Mathf.RoundToInt(split * 0.5f - iconSize * 0.5f + frame * 0.5f), frame + 1, iconSize, iconMain,
                        Bright(accent) ? bg : ink, accent);
                    textLeft = split + 12;
                    break;
                }
                case 2:
                {
                    // Faixas de corrida em cima e embaixo; segunda linha numa tarja.
                    c.FillRect(frame, h - frame - 3, w - frame * 2, 2, accent);
                    c.FillRect(frame, h - frame - 6, w - frame * 2, 1, accent);
                    c.FillRect(frame, frame, w - frame * 2, 18, accent);
                    c.FillRect(frame, frame + 18, w - frame * 2, 1, Dark(accent, 0.3f));
                    int iconX = frame + 4;
                    DrawIcon(c, s.icon, iconX, frame + 20, iconSize - 24, Bright(ink) ? ink : accent, ink, bg);
                    textLeft = iconX + iconSize - 20;
                    break;
                }
                default:
                {
                    // Risco de velocidade: paralelogramo atrás do nome e linhas de vento à esquerda.
                    int left = Mathf.RoundToInt(w * 0.2f);
                    c.FillPolygon(accent, left + 16, h - frame - 6, w - frame - 4, h - frame - 6, w - frame - 20, frame + 4, left, frame + 4);
                    c.FillPolygon(Dark(accent, 0.3f), left, frame + 4, left + 6, frame + 4, left + 22, h - frame - 6, left + 16, h - frame - 6);
                    for (int i = 0; i < 4; i++)
                    {
                        int ly = frame + 10 + i * 9;
                        int len = 26 + (i % 2) * 18;
                        c.FillRect(left - len - 6 + i * 4, ly, len, 3, accent);
                    }

                    DrawIcon(c, s.icon, frame + 4, frame + 2, iconSize - 6, ink, accent, bg);
                    textLeft = left + 14;
                    textRight = w - frame - 14;
                    break;
                }
            }

            int room = textRight - textLeft;
            int inner = h - frame * 2;
            int gap = 3;
            int center = (textLeft + textRight) / 2;
            TextBlock block;
            int bottom;
            int nameY;
            int line2H;
            if (s.layout == 2)
            {
                // Nome entre a tarja de baixo e as faixas de cima; segunda linha dentro da tarja.
                int floor = frame + 20;
                int ceiling = h - frame - 7;
                block = Fit(s, room, ceiling - floor, true, seed);
                line2H = 0;
                bottom = frame + 2;
                nameY = floor + Mathf.Max(0, (ceiling - floor - NameTop(s.name, block.sy)) / 2);
            }
            else
            {
                block = Fit(s, room, inner, false, seed);
                line2H = block.line2 != null ? PixelFont.GlyphHeight * 2 : 0;
                int total = NameTop(s.name, block.sy) + (line2H > 0 ? gap + line2H : 0);
                bottom = frame + Mathf.Max(0, (inner - total) / 2);
                nameY = bottom + line2H + (line2H > 0 ? gap : 0);
            }


            Color32 nameInk = ink;
            Color32 nameLow = Dark(ink, Bright(ink) ? 0.12f : 0.0f);
            Color32 outline = Dark(bg, 0.55f);
            int outlineSize = 0;
            Color32 shadow = Dark(bg, 0.4f);
            int shadowOffset = 0;
            switch (s.face)
            {
                case Face.Larga:
                    shadowOffset = 2;
                    shadow = Bright(bg) ? Dark(bg, 0.45f) : C(10, 10, 14);
                    break;
                case Face.Italica:
                    outlineSize = 1;
                    outline = s.layout == 3 ? Dark(accent, 0.6f) : Dark(bg, 0.6f);
                    shadowOffset = 2;
                    shadow = Dark(s.layout == 3 ? accent : bg, 0.5f);
                    break;
                case Face.Condensada:
                    nameLow = Bright(ink) ? Light(ink, 0.0f) : ink;
                    if (Bright(ink)) nameLow = Mix(ink, accent, 0.25f);
                    break;
                case Face.Pincel:
                    shadowOffset = 1;
                    shadow = Dark(bg, 0.35f);
                    break;
            }

            if (s.layout == 3 && !Bright(ink) == !Bright(accent)) nameInk = Bright(accent) ? C(20, 20, 24) : ink;
            Paint(c, block.name, center - block.nameWidth / 2, nameY - block.nameBase, nameInk, nameLow, outline, outlineSize,
                shadow, shadowOffset, block.nameBase + block.nameHeight / 2 - (block.sy > 2 ? block.sy : 0));

            if (block.line2 != null)
            {
                int ly = s.layout == 2 ? frame + 2 : bottom;
                Color32 lineInk = s.layout == 2 ? (Bright(accent) ? C(20, 20, 24) : C(250, 250, 244)) : s.layout == 1 ? Mix(ink, bg, 0.2f) : accent;
                if (s.layout == 0 && Mathf.Abs((lineInk.r + lineInk.g + lineInk.b) - (bg.r + bg.g + bg.b)) < 200) lineInk = ink;
                if (s.layout == 3) lineInk = Bright(bg) ? C(20, 20, 24) : C(250, 250, 244);
                int lx = s.layout == 3 ? textRight - block.line2Width - 2 : center - block.line2Width / 2;
                if (s.layout == 3) ly = frame + 1;
                Paint(c, block.line2, lx, ly - block.line2Base, lineInk, lineInk, lineInk, 0, lineInk, 0, 0);
            }
        }

        /// <summary>Brilho da chapa nova: duas faixas diagonais mais claras.</summary>
        private static void DrawSheen(PixelCanvas c, Color32 bg)
        {
            int w = c.Width;
            int h = c.Height;
            int start = Mathf.RoundToInt(w * 0.62f);
            for (int y = 5; y < h - 5; y++)
            {
                for (int x = 5; x < w - 5; x++)
                {
                    int d = x - start - (y - h / 2);
                    bool wide = d >= 0 && d < 9;
                    bool thin = d >= 13 && d < 16;
                    if (!wide && !thin) continue;
                    Color32 under = c.Pixels[y * w + x];
                    c.Pixels[y * w + x] = Light(under, wide ? 0.13f : 0.2f);
                }
            }
        }

        private static void Finish(PixelCanvas c, Sponsor s, Format format, SponsorLook look, int seed)
        {
            int w = c.Width;
            int h = c.Height;
            if (format == Format.Chapa)
            {
                // Parafusos (com ferrugem escorrendo na gasta).
                foreach (int sx in new[] { 8, w - 11 })
                {
                    foreach (int sy in new[] { 7, h - 10 })
                    {
                        c.FillRect(sx, sy, 3, 3, Dark(Aluminum, 0.5f));
                        c.SetPixel(sx, sy + 2, Light(Aluminum, 0.6f));
                    }
                }
            }
            else if (format == Format.Lona)
            {
                // Ilhoses nas pontas e no meio.
                for (int x = 6; x < w; x += (w - 13) / 4)
                {
                    foreach (int y in new[] { 3, h - 7 })
                    {
                        c.FillRect(x - 1, y, 5, 4, C(190, 192, 196));
                        c.FillRect(x, y + 1, 3, 2, Dark(s.background, 0.6f));
                    }
                }
            }

            // Contorno da cor do próprio objeto (selout), não preto.
            Color32 rim = format == Format.Chapa ? Dark(Aluminum, 0.75f) : format == Format.Lona ? Dark(s.background, 0.7f) : SceneryArt.Clear;
            if (rim.a > 0) c.Outline(rim);
        }

        // =====================================================================
        //  DESGASTE
        // =====================================================================

        private static void Weather(PixelCanvas c, Sponsor s, Format format, int seed)
        {
            int w = c.Width;
            int h = c.Height;
            var dice = new SceneryArt.Dice(seed * 977 + 13);

            // Sol: tudo desbota, mais em cima (vermelho vira rosa, preto vira cinza).
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    Color32 col = c.Pixels[i];
                    if (col.a == 0) continue;
                    float fade = 0.2f + 0.16f * (y / (float)h) + (SceneryArt.Grain(x / 6, y / 6, seed) - 128) / 128f * 0.05f;
                    c.Pixels[i] = Mix(col, SunFade, fade);
                }
            }

            // Escorrido de chuva: listras mais escuras descendo da borda de cima.
            int streaks = dice.Range(3, 7);
            for (int k = 0; k < streaks; k++)
            {
                int x = dice.Range(6, w - 6);
                int len = dice.Range(10, h - 8);
                int width = dice.Range(1, 4);
                for (int y = h - 5; y > h - 5 - len; y--)
                    for (int dx = 0; dx < width; dx++)
                    {
                        float t = (h - 5 - y) / (float)len;
                        if (Dither(x + dx, y) < 1f - t) Darken(c, x + dx, y, 0.12f);
                    }
            }

            // Tinta descascando: manchas de borda irregular mostrando o fundo.
            Color32 under = format == Format.Chapa ? Galvanized : format == Format.Pintura ? Concrete : SceneryArt.Clear;
            // Descasca mais nas bordas, onde a água entra; o nome continua dando para ler.
            int peels = format == Format.Lona ? 0 : format == Format.Pintura ? dice.Range(2, 5) : dice.Range(1, 4);
            for (int k = 0; k < peels; k++)
            {
                bool top = dice.Chance(0.5f);
                float px = dice.Chance(0.5f) ? dice.Range(8f, w * 0.25f) : dice.Range(w * 0.7f, w - 8f);
                float py = top ? dice.Range(h - 12f, h - 5f) : dice.Range(5f, 12f);
                float pr = dice.Range(2f, format == Format.Pintura ? 6f : 4.5f);
                float stretch = dice.Range(1.4f, 3f);
                Peel(c, px, py, pr * stretch, pr, under, seed + k, format == Format.Chapa);
            }

            // Ferrugem escorrendo dos parafusos e da borda de baixo da chapa.
            if (format == Format.Chapa)
            {
                foreach (int sx in new[] { 9, w - 10 })
                {
                    foreach (int sy in new[] { h - 9, 8 })
                    {
                        int len = dice.Range(6, sy == 8 ? 8 : 26);
                        for (int y = sy; y > sy - len && y > 0; y--)
                        {
                            float t = (sy - y) / (float)len;
                            Color32 at = c.GetPixel(sx, y);
                            if (at.a == 0) continue;
                            c.SetPixel(sx, y, Mix(at, Rust, 0.75f - t * 0.6f));
                            if (t < 0.4f) c.SetPixel(sx + 1, y, Mix(c.GetPixel(sx + 1, y), Rust, 0.4f - t));
                        }
                    }
                }

                for (int x = 4; x < w - 4; x++)
                {
                    int g = SceneryArt.Grain(x, 0, seed + 5);
                    if (g < 150) continue;
                    int len = (g - 150) / 14;
                    for (int y = 4; y < 4 + len; y++) c.SetPixel(x, y, Mix(c.GetPixel(x, y), Rust, 0.55f - (y - 4) * 0.06f));
                }

                // Canto amassado.
                if (dice.Chance(0.6f))
                {
                    int cx = dice.Chance(0.5f) ? w - 1 : 0;
                    int dir = cx == 0 ? 1 : -1;
                    for (int k = 0; k < 9; k++)
                        for (int j = 0; j < 9 - k; j++)
                            Darken(c, cx + dir * j, h - 1 - k, 0.25f);
                }
            }

            // Lona: rasgo remendado com fita prata.
            if (format == Format.Lona)
            {
                int tx = dice.Chance(0.5f) ? dice.Range(20, w / 4) : dice.Range(w * 3 / 4, w - 20);
                int ty = dice.Chance(0.5f) ? dice.Range(9, 13) : dice.Range(h - 14, h - 10);
                for (int y = -5; y <= 5; y++)
                    for (int x = -10; x <= 10; x++)
                        if (x * x / 100f + y * y / 25f < 1f && SceneryArt.Grain(tx + x, ty + y, seed) > 40)
                            c.SetPixel(tx + x, ty + y, SceneryArt.Clear);
                var tape = C(186, 190, 194);
                for (int k = -1; k <= 1; k += 2)
                {
                    for (int x = -13; x <= 13; x++)
                    {
                        int y0 = ty + k * 2 + x / 5;
                        for (int t = 0; t < 5; t++) c.SetPixel(tx + x, y0 + t, t == 4 ? Light(tape, 0.3f) : t == 0 ? Dark(tape, 0.2f) : tape);
                    }
                }
            }

            // Sujeira de borracha e poeira subindo de baixo, pontilhada.
            int dirtH = Mathf.RoundToInt(h * 0.45f);
            for (int y = 0; y < dirtH; y++)
            {
                float t = 1f - y / (float)dirtH;
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    if (c.Pixels[i].a == 0) continue;
                    float amount = t * t * 0.85f + (SceneryArt.Grain(x, y, seed + 9) - 128) / 1024f;
                    if (amount > Dither(x, y)) c.Pixels[i] = Mix(c.Pixels[i], Dirt, 0.38f);
                }
            }

            // Cartaz lambe-lambe ou adesivo colado por cima, e às vezes uma pichação.
            int extra = (seed + s.name.Length) % 4;
            if (extra == 0) Poster(c, ref dice, seed);
            else if (extra == 1) Tag(c, ref dice);
        }

        private static void Darken(PixelCanvas c, int x, int y, float amount)
        {
            Color32 col = c.GetPixel(x, y);
            if (col.a == 0) return;
            c.SetPixel(x, y, Dark(col, amount));
        }

        private static void Peel(PixelCanvas c, float cx, float cy, float rx, float ry, Color32 under, int seed, bool rusty)
        {
            int x0 = Mathf.FloorToInt(cx - rx - 2);
            int x1 = Mathf.CeilToInt(cx + rx + 2);
            int y0 = Mathf.FloorToInt(cy - ry - 2);
            int y1 = Mathf.CeilToInt(cy + ry + 2);
            var inside = new bool[(x1 - x0 + 1) * (y1 - y0 + 1)];
            int bw = x1 - x0 + 1;
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float dx = (x - cx) / rx;
                    float dy = (y - cy) / ry;
                    float edge = 1f + (SceneryArt.Grain(x, y, seed + 21) - 128) / 300f;
                    inside[(y - y0) * bw + (x - x0)] = dx * dx + dy * dy < edge * edge && c.GetPixel(x, y).a > 0;
                }
            }

            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    if (!inside[(y - y0) * bw + (x - x0)]) continue;
                    bool lipTop = y + 1 <= y1 && !inside[(y + 1 - y0) * bw + (x - x0)];
                    bool lipBottom = y - 1 >= y0 && !inside[(y - 1 - y0) * bw + (x - x0)];
                    if (under.a == 0)
                    {
                        c.SetPixel(x, y, SceneryArt.Clear);
                        continue;
                    }

                    int g = SceneryArt.Grain(x, y, seed + 3);
                    Color32 col = g > 200 ? Dark(under, 0.12f) : g < 40 ? Light(under, 0.1f) : under;
                    if (rusty && g > 170) col = Mix(under, Rust, 0.6f);
                    if (lipTop) col = Dark(under, 0.35f);
                    c.SetPixel(x, y, col);
                    // Borda da tinta levantada: clara em cima, sombra embaixo.
                    if (lipBottom) c.SetPixel(x, y - 1, Light(c.GetPixel(x, y - 1), 0.25f));
                }
            }
        }

        private static readonly string[] Posters = { "SOM AUTOMOTIVO", "VENDE-SE", "PAREDÃO SÁBADO", "COMPRO SUCATA" };

        private static void Poster(PixelCanvas c, ref SceneryArt.Dice dice, int seed)
        {
            string text = Posters[(seed & 0x7FFF) % Posters.Length];
            int pw = PixelFont.Measure(text, 1) + 10;
            int ph = 20;
            int px = c.Width - pw - dice.Range(6, 14);
            int py = dice.Range(4, 9);
            var paper = C(236, 232, 214);
            for (int y = 0; y < ph; y++)
            {
                for (int x = 0; x < pw; x++)
                {
                    // Papel rasgado embaixo e no canto.
                    if (y < 4 && SceneryArt.Grain(px + x, y, seed) % 5 < 4 - y) continue;
                    if (x > pw - 8 && y > ph - 8 && x - (pw - 8) > (ph - y) - 1) continue;
                    Color32 col = SceneryArt.Grain(px + x, py + y, seed + 2) > 230 ? Dark(paper, 0.08f) : paper;
                    c.SetPixel(px + x, py + y, col);
                }
            }

            var red = C(200, 30, 36);
            c.FillRect(px + 2, py + ph - 6, pw - 12, 4, red);
            PixelFont.Draw(c, text, px + 5, py + 5, C(26, 26, 32), 1);
        }

        private static void Tag(PixelCanvas c, ref SceneryArt.Dice dice)
        {
            // Pichação rápida: um rabisco de spray com volta.
            int x0 = dice.Range(12, c.Width / 4);
            int y0 = dice.Range(10, 14);
            Color32 spray = dice.Chance(0.5f) ? C(24, 24, 30) : C(40, 70, 180);
            int px = x0;
            int py = y0;
            for (int t = 0; t < 34; t++)
            {
                int nx = x0 + t;
                int ny = y0 + Mathf.RoundToInt(Mathf.Sin(t * 0.55f) * 4f + Mathf.Sin(t * 0.17f) * 2f);
                c.Line(px, py, nx, ny, spray);
                px = nx;
                py = ny;
            }

            c.Line(x0 + 2, y0 - 6, x0 + 36, y0 - 7, spray);
        }

        // =====================================================================
        //  LUMINOSA
        // =====================================================================

        private static PixelCanvas DrawLuminous(Sponsor s, int w, int h, int seed, bool lit, Color32 nightLight)
        {
            int pad = GlowPad;
            var c = new PixelCanvas(w + pad * 2, h + pad * 2);
            var box = new PixelCanvas(w, h);
            Color32 frame = C(58, 62, 70);

            if (s.neon)
            {
                // Letreiro de neon: chapa escura com os tubos acompanhando o desenho das letras.
                var back = C(28, 28, 34);
                box.Clear(back);
                var neonSponsor = new Sponsor
                {
                    name = s.name, line2 = s.line2, icon = s.icon, face = s.face, layout = 0, format = Format.Chapa,
                    background = back, ink = s.accent, accent = s.ink
                };
                DrawContent(box, neonSponsor, seed, Format.Chapa, true);
                Tubes(box, back, lit);
            }
            else
            {
                // Caixa de acrílico iluminada por dentro: mais clara no meio e nas lâmpadas.
                var inner = new Sponsor
                {
                    name = s.name, line2 = s.line2, icon = s.icon, face = s.face, layout = s.layout, format = Format.Chapa,
                    background = s.background, ink = s.ink, accent = s.accent
                };
                box.Clear(s.background);
                DrawContent(box, inner, seed, Format.Chapa, false);
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        int i = y * w + x;
                        float dx = (x - w * 0.5f) / (w * 0.5f);
                        float dy = (y - h * 0.5f) / (h * 0.5f);
                        float center = 1f - Mathf.Clamp(dx * dx * 0.5f + dy * dy * 0.6f, 0f, 1f);
                        bool tube = Mathf.Abs(y - h * 0.33f) < 2.5f || Mathf.Abs(y - h * 0.67f) < 2.5f;
                        Color32 col = box.Pixels[i];
                        if (lit)
                        {
                            float glow = center * 0.28f + (tube ? 0.1f : 0f);
                            if (glow > Dither(x, y) * 0.3f) col = Light(col, glow);
                        }
                        else
                        {
                            col = Dark(col, 0.08f + (1f - center) * 0.08f);
                        }

                        box.Pixels[i] = col;
                    }
                }
            }

            // Moldura de alumínio escuro.
            for (int k = 0; k < 5; k++)
            {
                Color32 col = k == 0 ? Dark(frame, 0.5f) : k == 4 ? Light(frame, 0.2f) : frame;
                box.FillRect(k, k, w - k * 2, 1, col);
                box.FillRect(k, h - 1 - k, w - k * 2, 1, k == 4 ? Dark(frame, 0.2f) : col);
                box.FillRect(k, k, 1, h - k * 2, col);
                box.FillRect(w - 1 - k, k, 1, h - k * 2, col);
            }

            box.FillRect(6, h - 2, w - 12, 1, Light(frame, 0.5f));

            if (!lit)
            {
                SceneryArt.Blit(c, box, pad, pad);
                SceneryArt.Tint(c, nightLight);
                return c;
            }

            // Brilho em volta (anéis de transparência em degraus, nada de borrão).
            Color32 halo = s.neon ? s.accent : Light(s.background, 0.3f);
            for (int y = 0; y < c.Height; y++)
            {
                for (int x = 0; x < c.Width; x++)
                {
                    int bx = x - pad;
                    int by = y - pad;
                    int ddx = bx < 0 ? -bx : bx >= w ? bx - w + 1 : 0;
                    int ddy = by < 0 ? -by : by >= h ? by - h + 1 : 0;
                    if (ddx == 0 && ddy == 0) continue;
                    float d = Mathf.Sqrt(ddx * ddx + ddy * ddy) / pad;
                    if (d >= 1f) continue;
                    float a = (1f - d) * (1f - d) * (by < 0 ? 0.75f : 0.5f);
                    int step = Mathf.FloorToInt(a * 4f + Dither(x, y) * 0.9f);
                    if (step <= 0) continue;
                    c.Pixels[y * c.Width + x] = new Color32(halo.r, halo.g, halo.b, (byte)Mathf.Min(170, step * 42));
                }
            }

            // A moldura não brilha: fica do tom da noite.
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    bool rim = x < 5 || y < 5 || x >= w - 5 || y >= h - 5;
                    if (rim) box.Pixels[y * w + x] = SceneryArt.Multiply(box.Pixels[y * w + x], Light(nightLight, 0.35f));
                }

            SceneryArt.Blit(c, box, pad, pad);
            return c;
        }

        /// <summary>Transforma o que foi pintado sobre a chapa escura em tubo de neon (núcleo claro, borda colorida).</summary>
        private static void Tubes(PixelCanvas box, Color32 back, bool lit)
        {
            int w = box.Width;
            int h = box.Height;
            var src = (Color32[])box.Pixels.Clone();
            bool IsBack(int x, int y)
            {
                if (x < 0 || y < 0 || x >= w || y >= h) return true;
                Color32 p = src[y * w + x];
                return p.r == back.r && p.g == back.g && p.b == back.b;
            }

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (IsBack(x, y)) continue;
                    Color32 col = src[y * w + x];
                    bool edge = IsBack(x - 1, y) || IsBack(x + 1, y) || IsBack(x, y - 1) || IsBack(x, y + 1);
                    if (lit)
                        box.Pixels[y * w + x] = edge ? Light(col, 0.15f) : Light(col, 0.75f);
                    else
                        box.Pixels[y * w + x] = edge ? Dark(col, 0.45f) : Mix(Dark(col, 0.25f), C(190, 196, 200), 0.35f);
                }
            }

            if (!lit) return;
            // Respingo de luz do neon na chapa em volta das letras.
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (!IsBack(x, y)) continue;
                    Color32 near = default;
                    bool found = false;
                    for (int dy = -1; dy <= 1 && !found; dy++)
                        for (int dx = -1; dx <= 1 && !found; dx++)
                            if (!IsBack(x + dx, y + dy))
                            {
                                near = src[(y + dy) * w + (x + dx)];
                                found = true;
                            }

                    if (found) box.Pixels[y * w + x] = Mix(back, near, 0.2f);
                }
            }
        }
    }
}
