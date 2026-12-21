using UnityEngine;

namespace RachaBrasil.Game
{
    public enum RoadStyle
    {
        /// <summary>Pista de arrancada: borracha nos trilhos, faixas brancas.</summary>
        DragStrip,
        /// <summary>Avenida: asfalto velho, faixa amarela dupla, remendos e bueiros.</summary>
        Street,
        /// <summary>Pista de pouso: placas de concreto com juntas e mato nas frestas.</summary>
        Runway
    }

    public enum WallStyle
    {
        /// <summary>Mureta de concreto (barreira) com topo pintado.</summary>
        Barrier,
        /// <summary>Guia e calçada do outro lado da avenida.</summary>
        Curb,
        /// <summary>Beira de terra com guard-rail velho.</summary>
        Guardrail
    }

    public enum ApronStyle
    {
        Grass,
        Sidewalk,
        Dirt
    }

    /// <summary>Cores do chão de uma pista.</summary>
    public struct GroundColors
    {
        public Color32 asphalt;
        public Color32 rubber;
        public Color32 line;
        public Color32 wall;
        public Color32 wallTrimA;
        public Color32 wallTrimB;
        public Color32 apron;
        public Color32 apronDetail;
    }

    /// <summary>Chão da pista, mureta, beira e as marcas no asfalto (96 px/m).</summary>
    public static class GroundArt
    {
        /// <summary>Largura dos ladrilhos do chão (m).</summary>
        public const float TileM = 8f;

        private static int TileWidth
        {
            get { return SceneryArt.Px(TileM); }
        }

        /// <summary>Linha (pixel) do asfalto que corresponde a uma posição lateral (m) da pista.</summary>
        public static float RowOf(float lateralM, int heightPx, float roadHalfWidthM)
        {
            return (lateralM / (2f * roadHalfWidthM) + 0.5f) * heightPx;
        }

        // ================================================================ asfalto

        public static PixelCanvas DrawRoad(RoadStyle style, GroundColors colors, int heightPx, float roadHalfWidthM,
            float laneLateralM)
        {
            int width = TileWidth;
            var c = new PixelCanvas(width, heightPx);
            float pxPerM = heightPx / (2f * roadHalfWidthM);
            for (int y = 0; y < heightPx; y++)
            {
                float lateral = ((y + 0.5f) / heightPx - 0.5f) * 2f * roadHalfWidthM;
                for (int x = 0; x < width; x++)
                {
                    int grain = SceneryArt.Grain(x, y, 3);
                    int fine = PlaceholderArt.Hash(x + 7, y * 3 + 1);
                    Color32 color = PlaceholderArt.Shade(colors.asphalt, 0.93f + grain / 255f * 0.10f + (fine > 236 ? 0.08f : 0f));
                    if (fine < 10) color = PlaceholderArt.Shade(colors.asphalt, 0.80f);

                    switch (style)
                    {
                        case RoadStyle.DragStrip:
                        {
                            float fromLane = Mathf.Abs(Mathf.Abs(lateral) - laneLateralM);
                            // Dois trilhos de borracha por pista, mais escuros no meio do trilho.
                            float groove = Mathf.Abs(fromLane - 0.74f);
                            if (groove < 0.30f)
                            {
                                float t = 1f - groove / 0.30f;
                                int streak = PlaceholderArt.Hash(x / 23 + y * 5, 9);
                                color = PlaceholderArt.Mix(color, colors.rubber, 0.35f + t * 0.45f + (streak > 200 ? 0.1f : 0f));
                            }

                            if (Mathf.Abs(lateral) > roadHalfWidthM - 0.16f && Mathf.Abs(lateral) < roadHalfWidthM - 0.04f)
                                color = Worn(colors.line, x, y);
                            if (Mathf.Abs(lateral) < 0.06f) color = Worn(colors.line, x, y);
                            break;
                        }
                        case RoadStyle.Street:
                        {
                            // Faixa amarela dupla, gasta.
                            float d = Mathf.Abs(lateral);
                            if (d > 0.05f && d < 0.13f) color = Worn(colors.line, x, y, 0.45f);
                            // Bordas sujas junto da guia.
                            if (d > roadHalfWidthM - 0.25f) color = PlaceholderArt.Shade(color, 0.86f);
                            float fromLane = Mathf.Abs(d - laneLateralM);
                            if (Mathf.Abs(fromLane - 0.74f) < 0.2f) color = PlaceholderArt.Mix(color, colors.rubber, 0.12f);
                            break;
                        }
                        case RoadStyle.Runway:
                        {
                            // Placas de 4 m x 2,1 m; juntas escuras.
                            int slabX = x % SceneryArt.Px(4f);
                            float slabLat = Mathf.Repeat(lateral + roadHalfWidthM, roadHalfWidthM);
                            bool joint = slabX < 3 || slabLat * pxPerM < 3f;
                            int slab = PlaceholderArt.Hash(x / SceneryArt.Px(4f), Mathf.FloorToInt((lateral + roadHalfWidthM) / roadHalfWidthM));
                            color = PlaceholderArt.Shade(color, 0.94f + slab / 255f * 0.12f);
                            if (joint) color = PlaceholderArt.Shade(colors.asphalt, 0.55f);
                            if (joint && SceneryArt.Grain(x, y, 17) > 200) color = colors.apronDetail; // mato na fresta
                            if (Mathf.Abs(lateral) < 0.12f && x % SceneryArt.Px(8f) < SceneryArt.Px(4.5f))
                                color = Worn(colors.line, x, y, 0.55f);
                            float fromLane = Mathf.Abs(Mathf.Abs(lateral) - laneLateralM);
                            if (Mathf.Abs(fromLane - 0.74f) < 0.22f) color = PlaceholderArt.Mix(color, colors.rubber, 0.22f);
                            break;
                        }
                    }

                    c.Pixels[y * width + x] = color;
                }
            }

            if (style != RoadStyle.DragStrip) DrawCracks(c, colors.asphalt, style == RoadStyle.Runway ? 5 : 8, 21);
            else DrawCracks(c, colors.asphalt, 2, 5);
            return c;
        }

        private static Color32 Worn(Color32 paint, int x, int y, float wear = 0.2f)
        {
            int g = SceneryArt.Grain(x, y, 11);
            if (g < wear * 255f) return PlaceholderArt.Shade(paint, 0.62f);
            return PlaceholderArt.Shade(paint, 0.94f + g / 255f * 0.06f);
        }

        private static void DrawCracks(PixelCanvas c, Color32 asphalt, int count, int salt)
        {
            var dice = new SceneryArt.Dice(salt);
            Color32 dark = PlaceholderArt.Shade(asphalt, 0.5f);
            for (int i = 0; i < count; i++)
            {
                float x = dice.Range(0f, c.Width);
                float y = dice.Range(10f, c.Height - 10f);
                float angle = dice.Range(-0.6f, 0.6f) + (dice.Chance(0.5f) ? Mathf.PI : 0f);
                int segments = dice.Range(6, 16);
                for (int s = 0; s < segments; s++)
                {
                    float length = dice.Range(6f, 16f);
                    float nx = x + Mathf.Cos(angle) * length;
                    float ny = y + Mathf.Sin(angle) * length * 0.6f;
                    Line2(c, x, y, nx, ny, dark);
                    if (dice.Chance(0.25f))
                        Line2(c, nx, ny, nx + dice.Range(-10f, 10f), ny + dice.Range(-6f, 6f), dark);
                    x = nx;
                    y = ny;
                    angle += dice.Range(-0.7f, 0.7f);
                }
            }
        }

        private static void Line2(PixelCanvas c, float x0, float y0, float x1, float y1, Color32 color)
        {
            int ax = Mathf.RoundToInt(Mathf.Repeat(x0, c.Width));
            int bx = ax + Mathf.RoundToInt(x1 - x0);
            c.Line(ax, Mathf.RoundToInt(y0), bx, Mathf.RoundToInt(y1), color);
            c.Line(ax + 1, Mathf.RoundToInt(y0), bx + 1, Mathf.RoundToInt(y1), color);
        }

        // ================================================================ marcas no asfalto

        /// <summary>
        /// Borracha do burnout e das largadas, mais grossa perto da linha e sumindo depois.
        /// Pivô à esquerda: começa em <paramref name="startM"/> e cobre <paramref name="lengthM"/>.
        /// </summary>
        public static PixelCanvas DrawLaunchRubber(int heightPx, float roadHalfWidthM, float laneLateralM, float lengthM,
            float startM, Color32 rubber, float amount)
        {
            int width = SceneryArt.Px(lengthM);
            var c = new PixelCanvas(width, heightPx);
            for (int lane = -1; lane <= 1; lane += 2)
            {
                for (int track = -1; track <= 1; track += 2)
                {
                    float lateral = lane * laneLateralM + track * 0.74f;
                    float row = RowOf(lateral, heightPx, roadHalfWidthM);
                    for (int x = 0; x < width; x++)
                    {
                        float along = startM + x / SceneryArt.Ppu;
                        // Mais borracha no box de burnout e nos primeiros metros da largada.
                        float strength = along < 0f
                            ? Mathf.InverseLerp(-18f, -11f, along)
                            : 1f - Mathf.InverseLerp(4f, lengthM + startM, along) * 0.95f;
                        strength *= amount;
                        if (strength <= 0.02f) continue;
                        float half = 11f + 4f * strength;
                        for (int dy = -Mathf.CeilToInt(half); dy <= Mathf.CeilToInt(half); dy++)
                        {
                            int y = Mathf.RoundToInt(row + dy);
                            float edge = 1f - Mathf.Abs(dy) / half;
                            if (edge <= 0f) continue;
                            int streak = PlaceholderArt.Hash(x / 37 + (int)(row * 3), y);
                            float a = strength * edge * (0.55f + streak / 255f * 0.45f);
                            if (SceneryArt.Grain(x, y, 29) < 60) a *= 0.5f;
                            byte alpha = (byte)Mathf.Clamp(Mathf.RoundToInt(a * 220f), 0, 255);
                            c.Blend(x, y, new Color32(rubber.r, rubber.g, rubber.b, alpha));
                        }
                    }
                }
            }

            return c;
        }

        /// <summary>Brilho da cola (VHT) nas pistas tratadas: faixa escura e lisa com reflexos.</summary>
        public static PixelCanvas DrawGlue(int heightPx, float roadHalfWidthM, float laneLateralM, bool fadeOut = false,
            bool fadeIn = false)
        {
            int width = TileWidth;
            var c = new PixelCanvas(width, heightPx);
            for (int lane = -1; lane <= 1; lane += 2)
            {
                float center = RowOf(lane * laneLateralM, heightPx, roadHalfWidthM);
                float half = 1.35f * heightPx / (2f * roadHalfWidthM);
                for (int y = Mathf.FloorToInt(center - half); y <= Mathf.CeilToInt(center + half); y++)
                {
                    float edge = 1f - Mathf.Abs(y - center) / half;
                    if (edge <= 0f) continue;
                    for (int x = 0; x < width; x++)
                    {
                        int g = SceneryArt.Grain(x, y, 41);
                        // Nas pontas do trecho tratado a cola vai rareando, em manchas.
                        float fade = fadeOut ? 1f - x / (float)width : fadeIn ? x / (float)width : 1f;
                        if ((fadeOut || fadeIn) && PlaceholderArt.Hash(x / 12, y / 6) / 255f > fade) continue;
                        var color = new Color32(14, 14, 18, (byte)(Mathf.Min(1f, edge * 2.2f) * 60f * Mathf.Max(0.4f, fade)));
                        c.Blend(x, y, color);
                        // Reflexo comprido do sol na cola.
                        if (PlaceholderArt.Hash(x / 90, y / 3) > 238 && g > 90)
                            c.Blend(x, y, new Color32(210, 220, 235, 46));
                    }
                }
            }

            return c;
        }

        /// <summary>Mancha de óleo no asfalto.</summary>
        public static PixelCanvas DrawOilStain(int seed)
        {
            var dice = new SceneryArt.Dice(seed);
            int w = dice.Range(50, 110);
            int h = dice.Range(18, 34);
            var c = new PixelCanvas(w, h);
            for (int i = 0; i < 5; i++)
            {
                float cx = dice.Range(w * 0.3f, w * 0.7f);
                float cy = dice.Range(h * 0.35f, h * 0.65f);
                float rx = dice.Range(w * 0.15f, w * 0.42f);
                float ry = dice.Range(h * 0.2f, h * 0.45f);
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        float dx = (x - cx) / rx;
                        float dy = (y - cy) / ry;
                        if (dx * dx + dy * dy > 1f) continue;
                        c.Blend(x, y, new Color32(10, 10, 14, 60));
                        if (SceneryArt.Grain(x, y, seed) > 246) c.Blend(x, y, new Color32(120, 90, 160, 70));
                    }
                }
            }

            return c;
        }

        /// <summary>Remendo de asfalto (mais escuro, com borda).</summary>
        public static PixelCanvas DrawPatch(int seed, Color32 asphalt)
        {
            var dice = new SceneryArt.Dice(seed);
            int w = dice.Range(90, 220);
            int h = dice.Range(40, 90);
            var c = new PixelCanvas(w, h);
            Color32 patch = PlaceholderArt.Shade(asphalt, 0.78f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool border = x < 3 || y < 3 || x >= w - 3 || y >= h - 3;
                    Color32 color = border ? PlaceholderArt.Shade(asphalt, 0.62f)
                        : PlaceholderArt.Shade(patch, 0.94f + SceneryArt.Grain(x, y, seed) / 255f * 0.1f);
                    c.SetPixel(x, y, color);
                }
            }

            return c;
        }

        /// <summary>Buraco no asfalto (No Prep).</summary>
        public static PixelCanvas DrawPothole(int seed, Color32 asphalt)
        {
            var dice = new SceneryArt.Dice(seed);
            int w = dice.Range(36, 64);
            int h = dice.Range(14, 22);
            var c = new PixelCanvas(w, h);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - w * 0.5f) / (w * 0.5f);
                    float dy = (y - h * 0.5f) / (h * 0.5f);
                    float d = dx * dx + dy * dy + (SceneryArt.Grain(x, y, seed) - 128) / 900f;
                    if (d > 1f) continue;
                    Color32 color = d > 0.7f ? PlaceholderArt.Shade(asphalt, 0.7f) : PlaceholderArt.Shade(asphalt, 0.42f);
                    if (d < 0.7f && y > h * 0.55f) color = PlaceholderArt.Shade(asphalt, 0.32f);
                    if (d < 0.5f && SceneryArt.Grain(x, y, seed + 3) > 230) color = new Color32(120, 110, 96, 255);
                    c.SetPixel(x, y, color);
                }
            }

            return c;
        }

        /// <summary>Tampa de bueiro.</summary>
        public static PixelCanvas DrawManhole()
        {
            var c = new PixelCanvas(64, 26);
            var iron = new Color32(70, 68, 66, 255);
            c.FillEllipse(32f, 13f, 30f, 12f, PlaceholderArt.Shade(iron, 0.7f));
            c.FillEllipse(32f, 13f, 27f, 10f, iron);
            for (int x = 10; x < 56; x += 6) c.FillRect(x, 6, 2, 14, PlaceholderArt.Shade(iron, 0.75f));
            return c;
        }

        /// <summary>Caixa de brita no fim da área de escape (ladrilho de 2 m, repete na horizontal).</summary>
        public static PixelCanvas DrawGravel(int heightPx, Color32 light)
        {
            int w = SceneryArt.Px(2f);
            var c = new PixelCanvas(w, heightPx);
            var sand = new Color32(190, 168, 118, 255);
            for (int y = 0; y < heightPx; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float grain = SceneryArt.Grain(x, y, 57) / 255f;
                    c.Pixels[y * w + x] = PlaceholderArt.Shade(sand, 0.86f + grain * 0.22f);
                }
            }

            // Pedrinhas com sombra embaixo; as marcas de pneu de quem passou do ponto.
            var dice = new SceneryArt.Dice(911);
            for (int i = 0; i < w * heightPx / 90; i++)
            {
                int x = dice.Range(0, w - 4);
                int y = dice.Range(2, heightPx - 4);
                Color32 stone = PlaceholderArt.Shade(new Color32(150, 140, 122, 255), dice.Range(0.75f, 1.2f));
                c.FillRect(x, y, 4, 2, PlaceholderArt.Shade(stone, 0.6f));
                c.FillRect(x, y + 2, 4, 2, stone);
            }

            for (int y = 0; y < heightPx; y++)
            {
                int row = (int)(heightPx * 0.24f);
                bool track = Mathf.Abs(y - row) < 8 || Mathf.Abs(y - (heightPx - row)) < 8;
                if (!track) continue;
                for (int x = 0; x < w; x++)
                    if (SceneryArt.Grain(x / 2, y, 5) > 120) c.Pixels[y * w + x] = PlaceholderArt.Shade(c.Pixels[y * w + x], 0.86f);
            }

            SceneryArt.Tint(c, light);
            return c;
        }

        /// <summary>Poça do box de burnout (3 m × 1,2 m). Pivô no meio.</summary>
        public static PixelCanvas DrawWaterBox(Color32 sky)
        {
            int w = SceneryArt.Px(3f);
            int h = SceneryArt.Px(1.2f);
            var c = new PixelCanvas(w, h);
            Color32 shine = PlaceholderArt.Mix(sky, new Color32(255, 255, 255, 255), 0.45f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x + 0.5f - w * 0.5f) / (w * 0.5f);
                    float dy = (y + 0.5f - h * 0.5f) / (h * 0.5f);
                    // Borda irregular, como água espalhada no chão.
                    float wobble = (SceneryArt.Grain(x / 14, y / 10, 33) - 128) / 900f;
                    float d = dx * dx + dy * dy + wobble;
                    if (d > 1f) continue;
                    // Asfalto molhado: mais escuro e azulado, mais fundo no meio.
                    byte alpha = (byte)(d > 0.85f ? 90 : 120 + (1f - d) * 40f);
                    c.SetPixel(x, y, new Color32(18, 24, 36, alpha));
                }
            }

            // Reflexos: poucos traços finos e compridos do céu, mais fortes no meio da poça.
            var dice = new SceneryArt.Dice(4242);
            for (int i = 0; i < 26; i++)
            {
                int y = dice.Range(6, h - 8);
                float dy = (y - h * 0.5f) / (h * 0.5f);
                float span = Mathf.Sqrt(Mathf.Max(0f, 1f - dy * dy)) * w * 0.42f;
                int length = dice.Range(18, 70);
                int x0 = Mathf.RoundToInt(w * 0.5f + dice.Range(-span, span - length));
                byte alpha = (byte)dice.Range(60, 130);
                for (int x = x0; x < x0 + length; x++)
                {
                    if (c.GetPixel(x, y).a == 0) continue;
                    c.Blend(x, y, new Color32(shine.r, shine.g, shine.b, alpha));
                    c.Blend(x, y + 1, new Color32(shine.r, shine.g, shine.b, (byte)(alpha / 3)));
                }
            }

            return c;
        }

        // ================================================================ mureta

        /// <summary>Mureta ou guia do lado de lá da pista (1 m de altura na tela). Pivô embaixo.</summary>
        public static PixelCanvas DrawWall(WallStyle style, GroundColors colors)
        {
            int width = TileWidth;
            int height = SceneryArt.Px(1f);
            var c = new PixelCanvas(width, height);
            switch (style)
            {
                case WallStyle.Barrier:
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            int g = SceneryArt.Grain(x, y, 13);
                            Color32 color = PlaceholderArt.Shade(colors.wall, 0.92f + g / 255f * 0.10f);
                            // Perfil New Jersey: base mais larga e escura.
                            if (y < 30) color = PlaceholderArt.Shade(color, 0.86f);
                            if (y >= 30 && y < 34) color = PlaceholderArt.Shade(colors.wall, 0.74f);
                            if (y < 6) color = PlaceholderArt.Shade(colors.wall, 0.6f);
                            // Sujeira de pneu e respingo na base.
                            if (y < 26 && PlaceholderArt.Hash(x / 5, y / 4 + 9) > 236) color = PlaceholderArt.Shade(color, 0.6f);
                            // Faixa pintada no topo.
                            if (y >= height - 16 && y < height - 3)
                                color = (x / SceneryArt.Px(1f)) % 2 == 0 ? colors.wallTrimA : colors.wallTrimB;
                            if (y >= height - 3) color = PlaceholderArt.Shade(colors.wall, 1.12f);
                            // Junta entre os blocos de 4 m.
                            int joint = x % SceneryArt.Px(4f);
                            if (joint < 3) color = PlaceholderArt.Shade(colors.wall, 0.5f);
                            if (joint == 3) color = PlaceholderArt.Shade(colors.wall, 1.1f);
                            c.Pixels[y * width + x] = color;
                        }
                    }

                    break;

                case WallStyle.Curb:
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            int g = SceneryArt.Grain(x, y, 19);
                            Color32 color;
                            if (y < 12)
                            {
                                // Sarjeta.
                                color = PlaceholderArt.Shade(colors.asphalt, 0.7f + g / 255f * 0.1f);
                            }
                            else if (y < 26)
                            {
                                // Guia pintada (meio apagada).
                                color = (x / 48) % 2 == 0 ? colors.wallTrimA : colors.wallTrimB;
                                if (g < 90) color = PlaceholderArt.Shade(colors.wall, 0.9f);
                                if (y >= 23) color = PlaceholderArt.Shade(color, 1.12f);
                            }
                            else
                            {
                                // Calçada de concreto com juntas.
                                color = PlaceholderArt.Shade(colors.wall, 0.86f + g / 255f * 0.12f);
                                if (x % 96 < 2 || (y - 26) % 34 < 2) color = PlaceholderArt.Shade(colors.wall, 0.62f);
                                if (PlaceholderArt.Hash(x / 3, y / 3) > 250) color = PlaceholderArt.Shade(colors.wall, 0.45f);
                            }

                            c.Pixels[y * width + x] = color;
                        }
                    }

                    DrawCracks(c, colors.wall, 3, 77);
                    break;

                case WallStyle.Guardrail:
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            int g = SceneryArt.Grain(x, y, 23);
                            Color32 color = PlaceholderArt.Shade(colors.apron, 0.8f + g / 255f * 0.25f);
                            if (y < 10) color = PlaceholderArt.Shade(colors.asphalt, 0.8f + g / 255f * 0.1f);
                            if (y > 14 && SceneryArt.Grain(x, y, 31) > 214) color = colors.apronDetail;
                            c.Pixels[y * width + x] = color;
                        }
                    }

                    // Postes e a lâmina ondulada, com ferrugem.
                    var steel = colors.wall;
                    for (int x = 0; x < width; x += SceneryArt.Px(2f))
                    {
                        c.FillRect(x + 20, 14, 8, 52, PlaceholderArt.Shade(steel, 0.7f));
                        c.FillRect(x + 20, 14, 2, 52, PlaceholderArt.Shade(steel, 0.5f));
                    }

                    for (int x = 0; x < width; x++)
                    {
                        int sag = (x / 300) % 3 == 1 ? 2 : 0;
                        for (int y = 44 - sag; y < 68 - sag; y++)
                        {
                            float band = Mathf.Sin((y - 44 + sag) / 24f * Mathf.PI * 2f);
                            Color32 color = PlaceholderArt.Shade(steel, 0.85f + band * 0.2f);
                            if (SceneryArt.Grain(x, y, 37) > 226) color = new Color32(130, 74, 40, 255);
                            c.SetPixel(x, y, color);
                        }
                    }

                    break;
            }

            return c;
        }

        // ================================================================ beira (frente)

        /// <summary>Faixa entre a pista e a câmera (4 m de altura na tela). Pivô em cima (encosta na pista).</summary>
        public static PixelCanvas DrawApron(ApronStyle style, GroundColors colors)
        {
            int width = TileWidth;
            int height = SceneryArt.Px(4f);
            var c = new PixelCanvas(width, height);
            for (int y = 0; y < height; y++)
            {
                int fromTop = height - 1 - y;
                for (int x = 0; x < width; x++)
                {
                    int g = SceneryArt.Grain(x, y, 47);
                    Color32 color;
                    switch (style)
                    {
                        case ApronStyle.Grass:
                        {
                            // Grama aparada em faixas, com tufos e florzinhas.
                            bool stripe = (x / SceneryArt.Px(2f)) % 2 == 0;
                            color = PlaceholderArt.Shade(colors.apron, (stripe ? 1.04f : 0.94f) + g / 255f * 0.10f - 0.05f);
                            int blade = PlaceholderArt.Hash(x, y / 3 + 400);
                            if (blade > 225) color = PlaceholderArt.Shade(colors.apron, 1.28f);
                            else if (blade < 22) color = PlaceholderArt.Shade(colors.apron, 0.72f);
                            if (PlaceholderArt.Hash(x / 4, y / 4 + 911) > 253 && PlaceholderArt.Hash(x / 40, y / 40) > 150)
                                color = colors.apronDetail;
                            // Beirada de concreto colada na pista.
                            if (fromTop < 14) color = PlaceholderArt.Shade(colors.wall, 0.82f + g / 255f * 0.1f);
                            if (fromTop >= 14 && fromTop < 17) color = PlaceholderArt.Shade(colors.apron, 0.6f);
                            break;
                        }
                        case ApronStyle.Sidewalk:
                        {
                            if (fromTop < 10) color = PlaceholderArt.Shade(colors.asphalt, 0.68f + g / 255f * 0.1f);
                            else if (fromTop < 24)
                            {
                                color = (x / 48) % 2 == 0 ? colors.wallTrimA : colors.wallTrimB;
                                if (g < 90) color = PlaceholderArt.Shade(colors.wall, 0.9f);
                                if (fromTop < 13) color = PlaceholderArt.Shade(color, 1.12f);
                            }
                            else
                            {
                                color = PlaceholderArt.Shade(colors.wall, 0.86f + g / 255f * 0.12f);
                                if (x % 120 < 2 || (fromTop - 24) % 60 < 2) color = PlaceholderArt.Shade(colors.wall, 0.62f);
                                if (PlaceholderArt.Hash(x / 3, y / 3 + 51) > 251) color = PlaceholderArt.Shade(colors.wall, 0.45f);
                            }

                            break;
                        }
                        default:
                        {
                            color = PlaceholderArt.Shade(colors.apron, 0.86f + g / 255f * 0.22f);
                            int tuft = PlaceholderArt.Hash(x / 3, y / 2 + 77);
                            if (tuft > 236) color = colors.apronDetail;
                            if (PlaceholderArt.Hash(x / 6, y / 6 + 5) > 250) color = PlaceholderArt.Shade(colors.apron, 0.6f);
                            if (fromTop < 8) color = PlaceholderArt.Shade(colors.asphalt, 0.85f + g / 255f * 0.1f);
                            break;
                        }
                    }

                    c.Pixels[y * width + x] = color;
                }
            }

            if (style == ApronStyle.Grass || style == ApronStyle.Dirt) DrawTufts(c, colors, style == ApronStyle.Dirt);
            if (style == ApronStyle.Sidewalk) DrawCracks(c, colors.wall, 3, 61);
            return c;
        }

        private static void DrawTufts(PixelCanvas c, GroundColors colors, bool dry)
        {
            var dice = new SceneryArt.Dice(dry ? 9 : 4);
            int count = dry ? 70 : 40;
            for (int i = 0; i < count; i++)
            {
                int x = dice.Range(0, c.Width);
                int y = dice.Range(0, c.Height - 30);
                Color32 blade = dry ? PlaceholderArt.Shade(colors.apronDetail, dice.Range(0.8f, 1.15f))
                    : PlaceholderArt.Shade(colors.apron, dice.Range(1.1f, 1.35f));
                int blades = dice.Range(3, 7);
                for (int b = 0; b < blades; b++)
                {
                    int bx = x + dice.Range(-6, 7);
                    int height = dice.Range(6, 16);
                    int lean = dice.Range(-4, 5);
                    c.Line(bx, y, bx + lean, y + height, blade);
                    c.Line(bx + 1, y, bx + 1 + lean, y + height, PlaceholderArt.Shade(blade, 0.8f));
                }

                if (!dry && dice.Chance(0.3f)) c.FillRect(x, y + 10, 3, 3, colors.apronDetail);
            }
        }
    }
}
