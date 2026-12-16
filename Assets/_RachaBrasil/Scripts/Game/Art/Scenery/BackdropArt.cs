using System.Collections.Generic;
using UnityEngine;

namespace RachaBrasil.Game
{
    public enum TreeKind
    {
        /// <summary>Árvore copada comum.</summary>
        Broadleaf,
        /// <summary>Eucalipto: tronco alto e copa estreita.</summary>
        Eucalyptus,
        /// <summary>Araucária (pinheiro-do-paraná), copa em candelabro.</summary>
        Araucaria,
        /// <summary>Árvore torta do cerrado.</summary>
        Cerrado,
        /// <summary>Ipê amarelo florido.</summary>
        Ipe,
        Palm
    }

    /// <summary>Como é a arquibancada de uma pista.</summary>
    public sealed class StandsSpec
    {
        public float tileM = 16f;
        public int rows = 6;
        /// <summary>Altura do assento da primeira fileira acima da base da faixa (m).</summary>
        public float firstRowM = 0.36f;
        public float rowStepM = 0.33f;
        /// <summary>Corredor com escada a cada tantos metros.</summary>
        public float aisleEveryM = 8f;
        public float aisleWidthM = 1.1f;
        public float seatSpacingM = 0.56f;
        /// <summary>Fração dos lugares ocupados.</summary>
        public float occupancy = 0.85f;
        public bool roof = true;
        /// <summary>Arquibancada de ferro (tábuas e estrutura aparente), sem concreto.</summary>
        public bool steel;
        public Color32 concrete = new Color32(150, 150, 146, 255);
        public Color32 seat = new Color32(200, 40, 44, 255);
        public Color32 seatAlt = new Color32(200, 40, 44, 255);
        public Color32 roofColor = new Color32(220, 220, 214, 255);
        public Color32 fascia = new Color32(200, 30, 36, 255);
        public string fasciaText = "";
        public string[] banners = new string[0];
        public Color32 light = new Color32(255, 255, 255, 255);

        public float SeatY(int row)
        {
            return firstRowM + row * rowStepM;
        }

        public float TopM
        {
            get { return SeatY(rows - 1) + 0.62f + (roof ? 0.42f : 0f); }
        }
    }

    /// <summary>Céu, horizonte, árvores e arquibancada (o que fica atrás da mureta).</summary>
    public static class BackdropArt
    {
        // ================================================================ céu

        public static PixelCanvas DrawSky(Color32 top, Color32 bottom)
        {
            const int height = 64;
            var c = new PixelCanvas(1, height);
            for (int y = 0; y < height; y++)
            {
                float t = Mathf.FloorToInt(y / 6f) / 10f;
                c.Pixels[y] = PlaceholderArt.Mix(bottom, top, t);
            }

            return c;
        }

        /// <summary>Nuvens (dia) ou estrelas e lua (noite). 24 m de largura.</summary>
        public static PixelCanvas DrawSkyDecor(bool night, Color32 cloud, int seed)
        {
            int width = SceneryArt.Px(24f);
            int height = SceneryArt.Px(5f);
            var c = new PixelCanvas(width, height);
            var dice = new SceneryArt.Dice(seed);
            if (night)
            {
                for (int i = 0; i < 260; i++)
                {
                    int x = dice.Range(0, width);
                    int y = dice.Range(30, height);
                    byte b = (byte)dice.Range(120, 255);
                    var star = new Color32(b, b, (byte)Mathf.Min(255, b + 20), 255);
                    c.SetPixel(x, y, star);
                    if (b > 235)
                    {
                        c.SetPixel(x + 1, y, star);
                        c.SetPixel(x, y + 1, star);
                        c.SetPixel(x + 1, y + 1, star);
                    }
                }

                // Lua.
                float mx = width * 0.3f;
                float my = height * 0.72f;
                for (int r = 60; r > 26; r -= 4)
                    c.FillCircle(mx, my, r, new Color32(200, 210, 255, (byte)(10 + (60 - r) / 2)));
                c.FillCircle(mx, my, 24f, new Color32(236, 236, 220, 255));
                c.FillCircle(mx + 6f, my + 4f, 6f, new Color32(210, 210, 196, 255));
                c.FillCircle(mx - 9f, my - 7f, 4f, new Color32(214, 214, 200, 255));
                c.FillCircle(mx - 2f, my - 14f, 3f, new Color32(214, 214, 200, 255));
                return c;
            }

            for (int i = 0; i < 6; i++)
            {
                float cx = dice.Range(0f, width);
                float cy = dice.Range(height * 0.35f, height * 0.9f);
                int puffs = dice.Range(5, 10);
                float spread = dice.Range(120f, 280f);
                for (int p = 0; p < puffs; p++)
                {
                    float px = cx + dice.Range(-spread * 0.5f, spread * 0.5f);
                    float py = cy + dice.Range(-8f, 18f);
                    float r = dice.Range(22f, 46f);
                    FillCircleWrapped(c, px, py - 4f, r, PlaceholderArt.Shade(cloud, 0.86f));
                    FillCircleWrapped(c, px - 4f, py + 2f, r - 4f, cloud);
                }

                // Base reta das nuvens de bom tempo: corta o que passou embaixo.
                int cut = (int)cy - 16;
                for (int x = (int)(cx - spread * 0.5f - 50f); x < cx + spread * 0.5f + 50f; x++)
                    for (int y = Mathf.Max(0, cut - 60); y < cut; y++)
                        c.SetPixel(((x % width) + width) % width, y, new Color32(0, 0, 0, 0));
                for (int x = (int)(cx - spread * 0.5f - 50f); x < cx + spread * 0.5f + 50f; x++)
                {
                    int tx = ((x % width) + width) % width;
                    if (c.GetPixel(tx, cut).a != 0) c.SetPixel(tx, cut, PlaceholderArt.Shade(cloud, 0.78f));
                }
            }

            return c;
        }

        private static void FillCircleWrapped(PixelCanvas c, float cx, float cy, float r, Color32 color)
        {
            c.FillCircle(cx, cy, r, color);
            if (cx - r < 0) c.FillCircle(cx + c.Width, cy, r, color);
            if (cx + r >= c.Width) c.FillCircle(cx - c.Width, cy, r, color);
        }

        // ================================================================ longe

        /// <summary>Morros (e cidade, se pedir) bem ao fundo. 24 m de largura, 3,2 m de altura.</summary>
        public static PixelCanvas DrawFar(Color32 hillBack, Color32 hillFront, int seed, int buildings, bool night,
            Color32 buildingColor, float hillHeight = 1f)
        {
            int width = SceneryArt.Px(24f);
            int height = SceneryArt.Px(3.2f);
            var c = new PixelCanvas(width, height);
            var dice = new SceneryArt.Dice(seed);
            float p1 = dice.Range(0f, 6f);
            float p2 = dice.Range(0f, 6f);
            for (int x = 0; x < width; x++)
            {
                float a = x / (float)width * Mathf.PI * 2f;
                int back = Mathf.RoundToInt((70f + 34f * Mathf.Sin(a * 2f + p1) + 18f * Mathf.Sin(a * 5f + p2)) * hillHeight);
                c.FillRect(x, 0, 1, back, hillBack);
            }

            if (buildings > 0) DrawCity(c, dice, buildings, night, buildingColor);

            for (int x = 0; x < width; x++)
            {
                float a = x / (float)width * Mathf.PI * 2f;
                int front = Mathf.RoundToInt((36f + 18f * Mathf.Sin(a * 3f + p2) + 9f * Mathf.Sin(a * 7f + p1)) * hillHeight);
                c.FillRect(x, 0, 1, front, hillFront);
                // Copas de árvore no topo do morro da frente.
                if (PlaceholderArt.Hash(x / 6, 3) > 150) c.FillRect(x, front, 1, 2 + PlaceholderArt.Hash(x / 6, 4) % 4, hillFront);
            }

            return c;
        }

        private static void DrawCity(PixelCanvas c, SceneryArt.Dice dice, int count, bool night, Color32 color)
        {
            var lit = new Color32(250, 214, 120, 255);
            for (int i = 0; i < count; i++)
            {
                int w = dice.Range(26, 70);
                int h = dice.Range(60, c.Height - 20);
                if (dice.Chance(0.35f)) h = dice.Range(40, 110);
                int x = dice.Range(0, c.Width);
                Color32 body = PlaceholderArt.Shade(color, dice.Range(0.84f, 1.08f));
                for (int px = 0; px < w; px++)
                {
                    int tx = (x + px) % c.Width;
                    for (int py = 0; py < h; py++)
                    {
                        Color32 shade = px > w - 6 ? PlaceholderArt.Shade(body, 0.86f) : body;
                        c.SetPixel(tx, py, shade);
                    }
                }

                // Janelas.
                for (int wy = 8; wy < h - 6; wy += 7)
                {
                    for (int wx = 4; wx < w - 5; wx += 6)
                    {
                        int tx = (x + wx) % c.Width;
                        int roll = dice.Range(0, 100);
                        if (night)
                        {
                            if (roll < 34) c.FillRect(tx, wy, 3, 3, lit);
                        }
                        else if (roll < 70)
                        {
                            c.FillRect(tx, wy, 3, 3, PlaceholderArt.Shade(body, 0.78f));
                        }
                    }
                }

                // Antena ou caixa d'água no topo.
                if (dice.Chance(0.4f))
                {
                    int tx = (x + w / 2) % c.Width;
                    c.FillRect(tx, h, 2, dice.Range(8, 22), PlaceholderArt.Shade(body, 0.8f));
                    if (night) c.FillRect(tx - 1, h + 18, 4, 3, new Color32(255, 60, 50, 255));
                }
                else if (dice.Chance(0.4f))
                {
                    c.FillRect((x + 6) % c.Width, h, 14, 10, PlaceholderArt.Shade(body, 0.9f));
                }
            }
        }

        // ================================================================ árvores

        /// <summary>Uma árvore (pivô no pé do tronco, no meio).</summary>
        public static PixelCanvas DrawTree(TreeKind kind, int heightPx, int seed, Color32 leaf, Color32 trunk)
        {
            var dice = new SceneryArt.Dice(seed);
            int width = heightPx;
            var c = new PixelCanvas(width, heightPx + 4);
            float cx = width * 0.5f;
            Color32 leafDark = PlaceholderArt.Shade(leaf, 0.78f);
            Color32 leafLight = PlaceholderArt.Shade(leaf, 1.18f);
            switch (kind)
            {
                case TreeKind.Araucaria:
                {
                    // Tronco reto e alto; a copa em taça, com galhos subindo e tufos escuros nas pontas.
                    float crownBase = heightPx * 0.62f;
                    c.FillRect(Mathf.RoundToInt(cx - 3), 0, 6, Mathf.RoundToInt(heightPx * 0.86f), trunk);
                    float spread = heightPx * dice.Range(0.32f, 0.42f);
                    int branches = dice.Range(9, 13);
                    for (int b = 0; b < branches; b++)
                    {
                        float t = b / (float)(branches - 1);
                        float side = t * 2f - 1f;
                        float startY = crownBase + (1f - Mathf.Abs(side)) * heightPx * 0.12f + dice.Range(-4f, 4f);
                        float ex = cx + side * spread;
                        float ey = heightPx * (0.86f + 0.08f * Mathf.Abs(side)) + dice.Range(-5f, 3f) - (1f - Mathf.Abs(side)) * 6f;
                        SceneryArt.Capsule(c, cx, startY, (cx + ex) * 0.5f, startY + (ey - startY) * 0.35f, 1.4f, trunk);
                        SceneryArt.Capsule(c, (cx + ex) * 0.5f, startY + (ey - startY) * 0.35f, ex, ey, 1.2f, trunk);
                        float tuft = heightPx * 0.07f + 4f;
                        c.FillEllipse(ex, ey + 2f, tuft, tuft * 0.55f, leafDark);
                        c.FillEllipse(ex - 1f, ey + 4f, tuft * 0.8f, tuft * 0.38f, leaf);
                    }

                    break;
                }
                case TreeKind.Eucalyptus:
                {
                    c.FillRect(Mathf.RoundToInt(cx - 3), 0, 5, Mathf.RoundToInt(heightPx * 0.7f), new Color32(200, 196, 180, 255));
                    for (int i = 0; i < 16; i++)
                    {
                        float y = heightPx * dice.Range(0.45f, 0.95f);
                        float x = cx + dice.Range(-heightPx * 0.14f, heightPx * 0.14f);
                        c.FillEllipse(x, y, dice.Range(6f, 12f), dice.Range(5f, 9f), dice.Chance(0.5f) ? leaf : leafDark);
                    }

                    break;
                }
                case TreeKind.Cerrado:
                {
                    float x = cx;
                    float y = 0f;
                    float angle = dice.Range(1.2f, 1.9f);
                    for (int s = 0; s < 6; s++)
                    {
                        float nx = x + Mathf.Cos(angle) * heightPx * 0.1f;
                        float ny = y + Mathf.Sin(angle) * heightPx * 0.1f;
                        SceneryArt.Capsule(c, x, y, nx, ny, 3.2f - s * 0.3f, trunk);
                        x = nx;
                        y = ny;
                        angle += dice.Range(-0.6f, 0.6f);
                    }

                    for (int i = 0; i < 9; i++)
                    {
                        float px = x + dice.Range(-heightPx * 0.32f, heightPx * 0.32f);
                        float py = y + dice.Range(-heightPx * 0.06f, heightPx * 0.1f);
                        SceneryArt.Capsule(c, x, y - 6, px, py, 1.4f, trunk);
                        c.FillEllipse(px, py + 3, dice.Range(10f, 18f), dice.Range(5f, 9f), dice.Chance(0.5f) ? leaf : leafDark);
                    }

                    break;
                }
                case TreeKind.Palm:
                {
                    float x = cx;
                    for (int y = 0; y < heightPx * 0.78f; y++)
                    {
                        x += Mathf.Sin(y * 0.02f) * 0.15f;
                        c.FillRect(Mathf.RoundToInt(x - 3), y, 6, 1, y % 6 == 0 ? PlaceholderArt.Shade(trunk, 0.8f) : trunk);
                    }

                    float top = heightPx * 0.78f;
                    for (int f = 0; f < 8; f++)
                    {
                        float a = f / 8f * Mathf.PI * 2f;
                        float ex = x + Mathf.Cos(a) * heightPx * 0.24f;
                        float ey = top + Mathf.Sin(a) * heightPx * 0.12f - Mathf.Abs(Mathf.Cos(a)) * 6f;
                        SceneryArt.Capsule(c, x, top, ex, ey, 2.4f, f % 2 == 0 ? leaf : leafDark);
                    }

                    break;
                }
                default:
                {
                    float trunkTop = heightPx * 0.45f;
                    SceneryArt.Capsule(c, cx, 0, cx + dice.Range(-4f, 4f), trunkTop, 4f, trunk);
                    Color32 bloom = kind == TreeKind.Ipe ? new Color32(250, 210, 40, 255) : leaf;
                    Color32 bloomDark = kind == TreeKind.Ipe ? new Color32(214, 160, 30, 255) : leafDark;
                    Color32 bloomLight = kind == TreeKind.Ipe ? new Color32(255, 236, 120, 255) : leafLight;
                    for (int i = 0; i < 14; i++)
                    {
                        float px = cx + dice.Range(-heightPx * 0.3f, heightPx * 0.3f);
                        float py = trunkTop + dice.Range(0f, heightPx * 0.42f);
                        float r = dice.Range(heightPx * 0.1f, heightPx * 0.18f);
                        c.FillCircle(px, py, r, bloomDark);
                    }

                    for (int i = 0; i < 10; i++)
                    {
                        float px = cx + dice.Range(-heightPx * 0.24f, heightPx * 0.2f);
                        float py = trunkTop + dice.Range(heightPx * 0.1f, heightPx * 0.46f);
                        c.FillCircle(px, py, dice.Range(heightPx * 0.07f, heightPx * 0.12f), bloom);
                    }

                    for (int i = 0; i < 6; i++)
                    {
                        float px = cx + dice.Range(-heightPx * 0.2f, heightPx * 0.1f);
                        float py = trunkTop + dice.Range(heightPx * 0.25f, heightPx * 0.5f);
                        c.FillCircle(px, py, dice.Range(3f, 7f), bloomLight);
                    }

                    break;
                }
            }

            return c;
        }

        /// <summary>
        /// Fileira de árvores (ladrilho que dá a volta). <paramref name="kinds"/> sorteia as espécies;
        /// <paramref name="density"/> = árvores por 10 m.
        /// </summary>
        public static PixelCanvas DrawTreeRow(float widthM, float heightM, TreeKind[] kinds, float density, int seed,
            Color32 leaf, Color32 trunk, float minScale = 0.6f)
        {
            int width = SceneryArt.Px(widthM);
            int height = SceneryArt.Px(heightM);
            var c = new PixelCanvas(width, height);
            var dice = new SceneryArt.Dice(seed);
            int count = Mathf.Max(1, Mathf.RoundToInt(widthM / 10f * density));
            for (int i = 0; i < count; i++)
            {
                TreeKind kind = dice.Pick(kinds);
                int h = Mathf.RoundToInt(height * dice.Range(minScale, 0.98f));
                Color32 tint = PlaceholderArt.Shade(leaf, dice.Range(0.85f, 1.1f));
                PixelCanvas tree = DrawTree(kind, h, seed * 31 + i, tint, trunk);
                int x = Mathf.RoundToInt((i + dice.Range(0.1f, 0.9f)) / count * width) - tree.Width / 2;
                SceneryArt.BlitWrapped(c, tree, x, 0);
            }

            return c;
        }

        /// <summary>Canavial (Piracicaba): faixa de cana alta, verde-amarelada.</summary>
        public static PixelCanvas DrawCaneField(float widthM, float heightM, Color32 cane)
        {
            int width = SceneryArt.Px(widthM);
            int height = SceneryArt.Px(heightM);
            var c = new PixelCanvas(width, height);
            for (int x = 0; x < width; x++)
            {
                int top = height - 6 - PlaceholderArt.Hash(x / 2, 5) % 14;
                for (int y = 0; y < top; y++)
                {
                    int g = PlaceholderArt.Hash(x, y / 4 + 300);
                    Color32 color = PlaceholderArt.Shade(cane, 0.82f + g / 255f * 0.3f);
                    if ((x + y / 3) % 9 == 0) color = PlaceholderArt.Shade(cane, 0.68f);
                    c.SetPixel(x, y, color);
                }

                // Folhas soltas no topo.
                if (PlaceholderArt.Hash(x / 3, 9) > 170) c.Line(x, top, x + 4, top + 7, PlaceholderArt.Shade(cane, 1.15f));
            }

            return c;
        }

        /// <summary>Cafezal em terra roxa (Londrina): fileiras de pés de café sobre a terra vermelha.</summary>
        public static PixelCanvas DrawCoffeeRows(float widthM, float heightM, Color32 soil, Color32 leaf)
        {
            int width = SceneryArt.Px(widthM);
            int height = SceneryArt.Px(heightM);
            var c = new PixelCanvas(width, height);
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    c.Pixels[y * width + x] = PlaceholderArt.Shade(soil, 0.88f + SceneryArt.Grain(x, y, 61) / 255f * 0.2f);
            int rows = 4;
            for (int r = rows - 1; r >= 0; r--)
            {
                float baseY = height * (0.15f + r * 0.2f);
                float bush = 9f - r * 1.4f;
                Color32 tone = PlaceholderArt.Shade(leaf, 1f - r * 0.07f);
                for (float x = (r % 2) * bush; x < width; x += bush * 1.7f)
                {
                    c.FillEllipse(x, baseY + bush * 0.7f, bush, bush * 0.9f, PlaceholderArt.Shade(tone, 0.8f));
                    c.FillEllipse(x - 1, baseY + bush, bush * 0.7f, bush * 0.6f, tone);
                }
            }

            return c;
        }

        // ================================================================ arquibancada

        /// <summary>Estrutura de trás da arquibancada (degraus, cadeiras, cobertura). Pivô embaixo à esquerda.</summary>
        public static PixelCanvas DrawStandsBack(StandsSpec spec)
        {
            int width = SceneryArt.Px(spec.tileM);
            int height = SceneryArt.Px(spec.TopM + 0.2f);
            var c = new PixelCanvas(width, height);
            int step = SceneryArt.Px(spec.rowStepM);
            int topRow = SceneryArt.Px(spec.SeatY(spec.rows - 1));
            int backTop = topRow + SceneryArt.Px(0.55f);
            Color32 concrete = spec.concrete;

            if (spec.steel)
            {
                DrawSteelBleacher(c, spec, backTop);
            }
            else
            {
                // Degraus de concreto.
                for (int y = 0; y < backTop; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        int g = SceneryArt.Grain(x, y, 71);
                        int inStep = (y - SceneryArt.Px(spec.firstRowM) + step * 10) % step;
                        Color32 color = PlaceholderArt.Shade(concrete, 0.9f + g / 255f * 0.1f);
                        if (inStep < 5) color = PlaceholderArt.Shade(concrete, 1.08f); // espelho do degrau, no sol
                        if (inStep >= step - 3) color = PlaceholderArt.Shade(concrete, 0.7f);
                        if (y > topRow) color = PlaceholderArt.Shade(concrete, 0.82f + g / 255f * 0.08f);
                        c.Pixels[y * width + x] = color;
                    }
                }

                // Cadeiras de plástico (encosto aparece atrás de quem senta).
                for (int r = 0; r < spec.rows; r++)
                {
                    int seatY = SceneryArt.Px(spec.SeatY(r));
                    float offset = (r % 2) * spec.seatSpacingM * 0.5f;
                    for (float m = offset; m < spec.tileM; m += spec.seatSpacingM)
                    {
                        if (InAisle(spec, m)) continue;
                        int sx = SceneryArt.Px(m);
                        Color32 seat = (PlaceholderArt.Hash(sx, r) % 3 == 0) ? spec.seatAlt : spec.seat;
                        c.FillRect(sx - 10, seatY, 20, 16, seat);
                        c.FillRect(sx - 10, seatY + 14, 20, 2, PlaceholderArt.Shade(seat, 1.2f));
                        c.FillRect(sx - 10, seatY, 20, 3, PlaceholderArt.Shade(seat, 0.7f));
                        c.FillRect(sx + 7, seatY, 3, 16, PlaceholderArt.Shade(seat, 0.8f));
                    }
                }
            }

            // Corredores com escada e corrimão.
            for (float m = spec.aisleEveryM * 0.5f; m < spec.tileM; m += spec.aisleEveryM)
            {
                int ax = SceneryArt.Px(m - spec.aisleWidthM * 0.5f);
                int aw = SceneryArt.Px(spec.aisleWidthM);
                if (!spec.steel)
                {
                    for (int y = 0; y < backTop; y++)
                    {
                        int inStair = y % (step / 2);
                        Color32 color = PlaceholderArt.Shade(concrete, inStair < 4 ? 1.1f : 0.92f);
                        if (inStair >= step / 2 - 2) color = PlaceholderArt.Shade(concrete, 0.72f);
                        c.FillRect(ax, y, aw, 1, color);
                    }
                }

                var rail = new Color32(214, 214, 210, 255);
                c.FillRect(ax + aw / 2 - 1, 0, 3, backTop + 24, rail);
                for (int r = 0; r < spec.rows; r++)
                    c.FillRect(ax + aw / 2 - 1, SceneryArt.Px(spec.SeatY(r)) + 26, 3, 3, PlaceholderArt.Shade(rail, 0.7f));
            }

            if (spec.roof) DrawRoof(c, spec, backTop);
            SceneryArt.Tint(c, spec.light);
            return c;
        }

        private static void DrawSteelBleacher(PixelCanvas c, StandsSpec spec, int backTop)
        {
            var steel = new Color32(120, 124, 132, 255);
            var plank = new Color32(186, 190, 196, 255);
            int width = c.Width;
            // Estrutura: pés e travessas em X.
            for (float m = 0f; m < spec.tileM; m += 2f)
            {
                int x = SceneryArt.Px(m);
                c.FillRect(x, 0, 5, backTop, steel);
                int next = SceneryArt.Px(m + 2f);
                for (int r = 0; r < spec.rows - 1; r++)
                {
                    int y0 = SceneryArt.Px(spec.SeatY(r)) - 4;
                    int y1 = SceneryArt.Px(spec.SeatY(r + 1)) - 4;
                    c.Line(x, y0, next, y1, PlaceholderArt.Shade(steel, 0.8f));
                    c.Line(x, y1, next, y0, PlaceholderArt.Shade(steel, 0.8f));
                }
            }

            // Tábuas de alumínio (assento e degrau) em cada fileira.
            for (int r = 0; r < spec.rows; r++)
            {
                int y = SceneryArt.Px(spec.SeatY(r));
                c.FillRect(0, y - 6, width, 7, plank);
                c.FillRect(0, y - 6, width, 2, PlaceholderArt.Shade(plank, 0.7f));
                c.FillRect(0, y - 18, width, 5, PlaceholderArt.Shade(plank, 0.86f));
            }

            // Grade de trás.
            c.FillRect(0, backTop, width, 3, steel);
            for (int x = 0; x < width; x += 24) c.FillRect(x, backTop - 30, 2, 30, steel);
        }

        private static void DrawRoof(PixelCanvas c, StandsSpec spec, int backTop)
        {
            int width = c.Width;
            int roofY = backTop + SceneryArt.Px(0.12f);
            int fasciaH = SceneryArt.Px(0.3f);
            // Sombra da cobertura nas fileiras de cima.
            for (int y = SceneryArt.Px(spec.SeatY(spec.rows - 3)); y < roofY; y++)
            {
                float t = Mathf.InverseLerp(SceneryArt.Px(spec.SeatY(spec.rows - 3)), roofY, y);
                SceneryArt.ShadeRect(c, 0, y, width, 1, 1f - t * 0.35f);
            }

            // Colunas.
            var column = new Color32(176, 176, 180, 255);
            for (float m = spec.aisleEveryM * 0.5f; m < spec.tileM; m += spec.aisleEveryM)
            {
                int x = SceneryArt.Px(m) - 4;
                c.FillRect(x, 0, 8, roofY, column);
                c.FillRect(x + 6, 0, 2, roofY, PlaceholderArt.Shade(column, 0.7f));
            }

            // Telhado visto por baixo e a testeira com o nome.
            c.FillRect(0, roofY, width, fasciaH, spec.fascia);
            c.FillRect(0, roofY, width, 3, PlaceholderArt.Shade(spec.fascia, 0.6f));
            c.FillRect(0, roofY + fasciaH - 3, width, 3, PlaceholderArt.Shade(spec.fascia, 1.25f));
            c.FillRect(0, roofY + fasciaH, width, 8, spec.roofColor);
            c.FillRect(0, roofY + fasciaH + 8, width, 3, PlaceholderArt.Shade(spec.roofColor, 0.7f));
            if (!string.IsNullOrEmpty(spec.fasciaText))
            {
                for (float m = spec.aisleEveryM; m < spec.tileM + 0.1f; m += spec.aisleEveryM)
                {
                    int cx = SceneryArt.Px(m - spec.aisleEveryM * 0.5f);
                    PixelFont.DrawCentered(c, spec.fasciaText, cx, roofY + (fasciaH - 14) / 2, new Color32(250, 250, 244, 255), 2);
                }
            }
        }

        /// <summary>Mureta da frente da arquibancada, com as faixas da torcida. Desenhada por cima da plateia.</summary>
        public static PixelCanvas DrawStandsFront(StandsSpec spec, int seed)
        {
            int width = SceneryArt.Px(spec.tileM);
            int height = SceneryArt.Px(spec.firstRowM + 0.05f);
            var c = new PixelCanvas(width, height);
            Color32 wall = spec.steel ? new Color32(120, 124, 132, 255) : PlaceholderArt.Shade(spec.concrete, 1.05f);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color32 color = PlaceholderArt.Shade(wall, 0.9f + SceneryArt.Grain(x, y, 83) / 255f * 0.12f);
                    if (y >= height - 4) color = PlaceholderArt.Shade(wall, 1.15f);
                    if (y < 4) color = PlaceholderArt.Shade(wall, 0.7f);
                    if (spec.steel && y < height - 4) color = (x % 24 < 2 || y % 16 < 2) ? wall : new Color32(0, 0, 0, 0);
                    c.Pixels[y * width + x] = color;
                }
            }

            // Grade (alambrado baixo) em cima da mureta.
            if (!spec.steel)
            {
                var rail = new Color32(200, 200, 196, 255);
                c.FillRect(0, height - 6, width, 2, rail);
            }

            var dice = new SceneryArt.Dice(seed);
            if (spec.banners != null && spec.banners.Length > 0)
            {
                Color32[] cloths =
                {
                    new Color32(250, 214, 40, 255), new Color32(28, 140, 70, 255), new Color32(240, 240, 232, 255),
                    new Color32(200, 40, 44, 255), new Color32(30, 30, 36, 255)
                };
                float spacing = spec.tileM / spec.banners.Length;
                for (int i = 0; i < spec.banners.Length; i++)
                {
                    string text = spec.banners[i];
                    int scale = 2;
                    int textW = PixelFont.Measure(text, scale);
                    int bw = textW + 24;
                    int bh = Mathf.Min(height - 6, 30);
                    int bx = SceneryArt.Px(i * spacing + dice.Range(0.4f, spacing - 0.4f)) - bw / 2;
                    if (InAisle(spec, (bx + bw / 2) / SceneryArt.Ppu)) bx += SceneryArt.Px(spec.aisleWidthM);
                    int by = height - 6 - bh;
                    Color32 cloth = cloths[dice.Range(0, cloths.Length)];
                    Color32 ink = cloth.r + cloth.g + cloth.b > 420 ? new Color32(30, 30, 36, 255) : new Color32(250, 250, 244, 255);
                    for (int x = 0; x < bw; x++)
                    {
                        int sag = Mathf.RoundToInt(Mathf.Sin(x / (float)bw * Mathf.PI) * 3f);
                        for (int y = 0; y < bh; y++)
                        {
                            float fold = Mathf.Sin(x * 0.13f) * 0.06f;
                            int tx = ((bx + x) % width + width) % width;
                            c.SetPixel(tx, by + y - sag, PlaceholderArt.Shade(cloth, 0.95f + fold));
                        }
                    }

                    var text1 = new PixelCanvas(bw, bh);
                    PixelFont.DrawCentered(text1, text, bw / 2, (bh - 14) / 2, ink, scale);
                    for (int x = 0; x < bw; x++)
                    {
                        int sag = Mathf.RoundToInt(Mathf.Sin(x / (float)bw * Mathf.PI) * 3f);
                        for (int y = 0; y < bh; y++)
                        {
                            Color32 p = text1.Pixels[y * bw + x];
                            if (p.a == 0) continue;
                            int tx = ((bx + x) % width + width) % width;
                            c.SetPixel(tx, by + y - sag, p);
                        }
                    }

                    // Amarras nas pontas.
                    c.FillRect(((bx) % width + width) % width, by + bh - 4, 3, 6, new Color32(240, 240, 240, 255));
                    c.FillRect(((bx + bw - 3) % width + width) % width, by + bh - 4, 3, 6, new Color32(240, 240, 240, 255));
                }
            }

            SceneryArt.Tint(c, spec.light);
            return c;
        }

        public static bool InAisle(StandsSpec spec, float m)
        {
            float local = Mathf.Repeat(m, spec.aisleEveryM) - spec.aisleEveryM * 0.5f;
            return Mathf.Abs(local) < spec.aisleWidthM * 0.5f + 0.18f;
        }

        /// <summary>Lugares da plateia de um ladrilho da arquibancada.</summary>
        public static void FillStands(SceneryPlan plan, StandsSpec spec, float baseY, int seed)
        {
            var dice = new SceneryArt.Dice(seed);
            plan.crowdTileM = spec.tileM;
            for (int r = spec.rows - 1; r >= 0; r--)
            {
                float offset = (r % 2) * spec.seatSpacingM * 0.5f;
                for (float m = offset; m < spec.tileM; m += spec.seatSpacingM)
                {
                    if (InAisle(spec, m)) continue;
                    // Mais gente perto do meio do ladrilho (perto da largada, na prática todo lugar).
                    if (!dice.Chance(spec.occupancy)) continue;
                    plan.crowd.Add(new CrowdSpot
                    {
                        x = m + dice.Range(-0.04f, 0.04f),
                        y = baseY + spec.SeatY(r),
                        order = SceneryOrder.CrowdFirstRow + (spec.rows - 1 - r),
                        lookSeed = dice.Range(0, 100000),
                        seated = !spec.steel || dice.Chance(0.7f),
                        temper = dice.Range(0.5f, 1.35f)
                    });
                }
            }
        }

        /// <summary>Gente de pé em grupo (No Prep), em faixa contínua, com fileiras irregulares.</summary>
        public static void FillStandingCrowd(SceneryPlan plan, float tileM, float baseY, int rows, float spacingM,
            float occupancy, int seed, int firstOrder)
        {
            var dice = new SceneryArt.Dice(seed);
            plan.crowdTileM = tileM;
            for (int r = rows - 1; r >= 0; r--)
            {
                for (float m = dice.Range(0f, spacingM); m < tileM; m += spacingM * dice.Range(0.7f, 1.3f))
                {
                    // Em grupinhos, com buracos.
                    float cluster = Mathf.Sin(m * 0.9f + seed) + Mathf.Sin(m * 0.37f + r);
                    if (cluster < -0.6f || !dice.Chance(occupancy)) continue;
                    plan.crowd.Add(new CrowdSpot
                    {
                        x = m,
                        y = baseY + r * 0.16f + dice.Range(-0.02f, 0.03f) - PersonArt.StandRise / SceneryArt.Ppu,
                        order = firstOrder + (rows - 1 - r),
                        lookSeed = dice.Range(0, 100000),
                        seated = false,
                        temper = dice.Range(0.6f, 1.4f)
                    });
                }
            }
        }
    }
}
