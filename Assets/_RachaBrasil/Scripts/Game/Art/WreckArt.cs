using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Desenhos das quebras, a 96 px/m como os carros: língua de fogo, pedaços de metal, faísca,
    /// pingo e poça de óleo (ou de água, ou de borra). Os <c>Draw...</c> só pintam pixels (dá para
    /// conferir em PNG fora do Unity, no CarStudio); os sprites saem pelo <see cref="Sprites"/>.
    /// </summary>
    public static class WreckArt
    {
        public const float Ppu = 96f;

        private static readonly Color32 Clear = new Color32(0, 0, 0, 0);

        // =====================================================================
        //  FOGO
        // =====================================================================

        public const int FlameWidth = 26;
        public const int FlameHeight = 44;

        /// <summary>
        /// Uma língua de fogo (pé embaixo, ponta em cima): borda vermelha, miolo laranja, centro
        /// amarelo e a base quase branca. <paramref name="variant"/> muda a curva da ponta.
        /// </summary>
        public static PixelCanvas DrawFlame(int variant)
        {
            var canvas = new PixelCanvas(FlameWidth, FlameHeight);
            var red = new Color32(214, 52, 22, 255);
            var orange = new Color32(255, 128, 26, 255);
            var yellow = new Color32(255, 214, 84, 255);
            var core = new Color32(255, 248, 196, 255);
            float curl = variant % 2 == 0 ? 1f : -1f;
            float bend = 2.5f + variant % 3;
            for (int y = 0; y < FlameHeight; y++)
            {
                float t = (y + 0.5f) / FlameHeight;
                float base01 = Mathf.Min(1f, (t + 0.2f) / 0.32f);
                float half = FlameWidth * 0.5f * Mathf.Pow(1f - t, 0.75f) * base01;
                float center = FlameWidth * 0.5f + curl * Mathf.Sin(t * Mathf.PI * 1.25f) * bend * t;
                for (int x = 0; x < FlameWidth; x++)
                {
                    float d = Mathf.Abs(x + 0.5f - center);
                    if (d > half) continue;
                    float r = half > 0f ? d / half : 1f;
                    Color32 color = red;
                    if (r < 0.72f && t < 0.82f) color = orange;
                    if (r < 0.45f && t < 0.58f) color = yellow;
                    if (r < 0.22f && t < 0.32f) color = core;
                    // Ponta rasgada: alguns pixels da borda alta somem.
                    if (t > 0.6f && r > 0.8f && ((x * 7 + y * 3 + variant) % 5) == 0) continue;
                    canvas.SetPixel(x, y, color);
                }
            }

            return canvas;
        }

        // =====================================================================
        //  PEÇAS E FAÍSCAS
        // =====================================================================

        public const int DebrisVariants = 4;

        /// <summary>
        /// Pedaços de motor na pista: lasca de bloco, pedaço de biela, porca/arruela e um caco
        /// escuro de cárter.
        /// </summary>
        public static PixelCanvas DrawDebris(int variant)
        {
            var steel = new Color32(128, 132, 140, 255);
            var dark = new Color32(66, 68, 76, 255);
            var light = new Color32(196, 200, 208, 255);
            var outline = new Color32(28, 28, 32, 255);
            PixelCanvas canvas;
            switch (variant % DebrisVariants)
            {
                case 0: // lasca de bloco (ferro fundido)
                    canvas = new PixelCanvas(12, 8);
                    canvas.FillPolygon(dark, 0f, 1f, 7f, 0f, 12f, 3f, 9f, 8f, 2f, 6f);
                    canvas.FillPolygon(steel, 2f, 2f, 7f, 1.5f, 10f, 3.5f, 8f, 6.5f, 3f, 5f);
                    canvas.SetPixel(5, 5, light);
                    canvas.SetPixel(6, 5, light);
                    break;
                case 1: // pedaço de biela
                    canvas = new PixelCanvas(16, 6);
                    canvas.FillRect(2, 2, 10, 2, steel);
                    canvas.FillCircle(13f, 3f, 2.6f, steel);
                    canvas.FillCircle(13f, 3f, 1.1f, dark);
                    canvas.FillRect(3, 3, 8, 1, light);
                    break;
                case 2: // porca / arruela
                    canvas = new PixelCanvas(7, 7);
                    canvas.FillCircle(3.5f, 3.5f, 3.3f, steel);
                    canvas.FillCircle(3.5f, 3.5f, 1.3f, Clear);
                    canvas.SetPixel(2, 5, light);
                    break;
                default: // caco do cárter (chapa pintada de preto)
                    canvas = new PixelCanvas(11, 6);
                    canvas.FillPolygon(new Color32(40, 40, 44, 255), 0f, 0f, 11f, 1f, 9f, 6f, 1f, 4f);
                    canvas.SetPixel(4, 3, dark);
                    canvas.SetPixel(5, 3, dark);
                    break;
            }

            canvas.Outline(outline);
            return canvas;
        }

        /// <summary>Faísca: um risco curto e claro (a câmera espicha na direção em que ela voa).</summary>
        public static PixelCanvas DrawSpark()
        {
            var canvas = new PixelCanvas(6, 2);
            canvas.FillRect(0, 0, 6, 2, new Color32(255, 196, 90, 255));
            canvas.FillRect(2, 0, 4, 2, new Color32(255, 240, 170, 255));
            canvas.FillRect(4, 0, 2, 2, new Color32(255, 255, 236, 255));
            return canvas;
        }

        // =====================================================================
        //  MANCHAS NO CHÃO
        // =====================================================================

        private struct FluidColors
        {
            public Color32 body;
            public Color32 rim;
            public Color32 sheen;
            public Color32 sheen2;
        }

        private static FluidColors ColorsOf(FluidKind fluid)
        {
            switch (fluid)
            {
                case FluidKind.Coolant:
                    return new FluidColors
                    {
                        body = new Color32(66, 176, 104, 150), rim = new Color32(44, 132, 80, 175),
                        sheen = new Color32(186, 242, 206, 190), sheen2 = new Color32(120, 210, 160, 170)
                    };
                case FluidKind.Sludge:
                    return new FluidColors
                    {
                        body = new Color32(142, 112, 74, 225), rim = new Color32(104, 80, 54, 235),
                        sheen = new Color32(214, 194, 152, 230), sheen2 = new Color32(176, 150, 110, 230)
                    };
                default:
                    // Óleo: quase preto, com o brilho do arco-íris do óleo no asfalto.
                    return new FluidColors
                    {
                        body = new Color32(20, 17, 16, 238), rim = new Color32(38, 33, 31, 240),
                        sheen = new Color32(92, 74, 126, 230), sheen2 = new Color32(62, 112, 124, 230)
                    };
            }
        }

        public const int DropWidth = 10;
        public const int DropHeight = 4;

        /// <summary>Um pingo no asfalto (achatado: o chão está deitado na câmera lateral).</summary>
        public static PixelCanvas DrawDrop(FluidKind fluid)
        {
            FluidColors colors = ColorsOf(fluid);
            var canvas = new PixelCanvas(DropWidth, DropHeight);
            for (int y = 0; y < DropHeight; y++)
            {
                for (int x = 0; x < DropWidth; x++)
                {
                    float nx = (x + 0.5f - DropWidth * 0.5f) / (DropWidth * 0.5f);
                    float ny = (y + 0.5f - DropHeight * 0.5f) / (DropHeight * 0.5f);
                    if (nx * nx + ny * ny <= 1f) canvas.SetPixel(x, y, colors.body);
                }
            }

            canvas.SetPixel(3, 2, colors.sheen);
            return canvas;
        }

        public const int PuddleWidth = 128;
        public const int PuddleHeight = 40;

        /// <summary>Raio (m) da poça desenhada em escala 1 (a câmera aumenta conforme ela cresce).</summary>
        public const float PuddleRadiusM = PuddleWidth * 0.5f / Ppu;

        /// <summary>
        /// Poça embaixo do carro: várias manchas redondas sobrepostas (borda irregular), a borda
        /// um pouco mais clara e reflexos do céu.
        /// </summary>
        public static PixelCanvas DrawPuddle(FluidKind fluid)
        {
            FluidColors colors = ColorsOf(fluid);
            var canvas = new PixelCanvas(PuddleWidth, PuddleHeight);
            float cx = PuddleWidth * 0.5f;
            float cy = PuddleHeight * 0.5f;
            // Manchas fixas (sem sorteio): a poça é sempre a mesma.
            float[] blobs =
            {
                0f, 0f, 1f, 1f,
                -0.45f, 0.15f, 0.55f, 0.7f,
                0.5f, -0.1f, 0.5f, 0.75f,
                -0.2f, -0.35f, 0.45f, 0.5f,
                0.25f, 0.35f, 0.4f, 0.5f,
                -0.75f, -0.15f, 0.25f, 0.45f,
                0.78f, 0.2f, 0.2f, 0.4f
            };
            float rx = PuddleWidth * 0.36f;
            float ry = PuddleHeight * 0.36f;
            // Pinta pixel a pixel (sem somar transparências onde as manchas se cruzam).
            for (int y = 0; y < PuddleHeight; y++)
            {
                for (int x = 0; x < PuddleWidth; x++)
                {
                    bool inBody = false;
                    bool inRim = false;
                    for (int i = 0; i < blobs.Length; i += 4)
                    {
                        float bx = cx + blobs[i] * rx;
                        float by = cy + blobs[i + 1] * ry;
                        float ex = blobs[i + 2] * rx * 0.75f;
                        float ey = blobs[i + 3] * ry;
                        float dx = (x + 0.5f - bx);
                        float dy = (y + 0.5f - by);
                        if ((dx * dx) / (ex * ex) + (dy * dy) / (ey * ey) <= 1f) inBody = true;
                        float ox = ex + 1.5f;
                        float oy = ey + 1.5f;
                        if ((dx * dx) / (ox * ox) + (dy * dy) / (oy * oy) <= 1f) inRim = true;
                    }

                    if (inBody) canvas.SetPixel(x, y, colors.body);
                    else if (inRim) canvas.SetPixel(x, y, colors.rim);
                }
            }

            // Reflexos: riscos horizontais no alto da poça.
            canvas.FillRect((int)(cx - rx * 0.45f), (int)(cy + ry * 0.35f), (int)(rx * 0.5f), 1, colors.sheen);
            canvas.FillRect((int)(cx - rx * 0.30f), (int)(cy + ry * 0.35f) - 2, (int)(rx * 0.25f), 1, colors.sheen2);
            canvas.FillRect((int)(cx + rx * 0.20f), (int)(cy - ry * 0.05f), (int)(rx * 0.35f), 1, colors.sheen2);
            canvas.FillRect((int)(cx + rx * 0.30f), (int)(cy - ry * 0.05f) - 2, (int)(rx * 0.15f), 1, colors.sheen);
            return canvas;
        }

        // =====================================================================
        //  SPRITES
        // =====================================================================

        public const int FlameVariants = 4;

        /// <summary>Os sprites das quebras, guardados no primeiro uso.</summary>
        public static class Sprites
        {
            public static Sprite Flame(int variant)
            {
                int v = ((variant % FlameVariants) + FlameVariants) % FlameVariants;
                return PlaceholderArt.Cached("wreck_flame" + v, () => DrawFlame(v), Ppu, new Vector2(0.5f, 0f));
            }

            public static Sprite Debris(int variant)
            {
                int v = ((variant % DebrisVariants) + DebrisVariants) % DebrisVariants;
                return PlaceholderArt.Cached("wreck_debris" + v, () => DrawDebris(v), Ppu, new Vector2(0.5f, 0.5f));
            }

            public static Sprite Spark
            {
                get { return PlaceholderArt.Cached("wreck_spark", DrawSpark, Ppu, new Vector2(1f, 0.5f)); }
            }

            public static Sprite Drop(FluidKind fluid)
            {
                return PlaceholderArt.Cached("wreck_drop" + (int)fluid, () => DrawDrop(fluid), Ppu, new Vector2(0.5f, 0.5f));
            }

            public static Sprite Puddle(FluidKind fluid)
            {
                return PlaceholderArt.Cached("wreck_puddle" + (int)fluid, () => DrawPuddle(fluid), Ppu, new Vector2(0.5f, 0.5f));
            }
        }
    }
}
