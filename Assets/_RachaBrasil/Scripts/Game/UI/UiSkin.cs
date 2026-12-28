using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Pincéis do visual "Noite de racha" (vidro escuro azulado, cantos redondos, brilho na borda),
    /// usados pelos menus (<see cref="Ui"/>) e pelo painel da corrida (<see cref="RaceHud"/>).
    ///
    /// Os cantos redondos são do próprio IMGUI (<c>GUI.DrawTexture</c> com raio de borda); o
    /// degradê, o brilho de fora e a seta são texturas pequenas geradas por código na primeira vez.
    /// Só pode ser chamado no evento Repaint.
    /// </summary>
    public static class UiSkin
    {
        /// <summary>Raio dos cantos de botões, cartões e painéis.</summary>
        public const float Radius = 8f;

        private const int GlowSize = 64;
        private const int GlowEdge = 22;
        private const float GlowCorner = 9f;

        private static Texture2D pixel;
        private static Texture2D fade;
        private static Texture2D glow;
        private static Texture2D halo;
        private static Texture2D chevron;
        private static GUIStyle glowStyle;

        public static Texture2D Pixel
        {
            get
            {
                if (pixel == null)
                {
                    pixel = Make(1, 1, FilterMode.Point);
                    pixel.SetPixel(0, 0, Color.white);
                    pixel.Apply();
                }

                return pixel;
            }
        }

        /// <summary>Retângulo de cor chapada, com cantos retos.</summary>
        public static void Flat(Rect rect, Color color)
        {
            if (rect.width <= 0f || rect.height <= 0f || color.a <= 0f) return;
            Color previous = GUI.color;
            GUI.color = color;
            long perf = PerfClock.Now();
            GUI.DrawTexture(rect, Pixel);
            PerfClock.Add(PerfSection.Formas, perf);
            GUI.color = previous;
        }

        /// <summary>Retângulo cheio com cantos redondos.</summary>
        public static void Fill(Rect rect, Color color, float radius)
        {
            Fill(rect, color, new Vector4(radius, radius, radius, radius));
        }

        /// <summary>Cantos na ordem: cima-esquerda, cima-direita, baixo-direita, baixo-esquerda.</summary>
        public static void Fill(Rect rect, Color color, Vector4 radii)
        {
            if (rect.width <= 0f || rect.height <= 0f || color.a <= 0f) return;
            long perf = PerfClock.Now();
            GUI.DrawTexture(rect, Pixel, ScaleMode.StretchToFill, true, 0f, color, Vector4.zero, Clamp(radii, rect));
            PerfClock.Add(PerfSection.Formas, perf);
        }

        /// <summary>Só o contorno, por dentro do retângulo.</summary>
        public static void Stroke(Rect rect, Color color, float width, float radius)
        {
            if (rect.width <= 0f || rect.height <= 0f || color.a <= 0f) return;
            long perf = PerfClock.Now();
            GUI.DrawTexture(rect, Pixel, ScaleMode.StretchToFill, true, 0f, color, new Vector4(width, width, width, width),
                Clamp(new Vector4(radius, radius, radius, radius), rect));
            PerfClock.Add(PerfSection.Formas, perf);
        }

        /// <summary>Degradê de cima para baixo com cantos redondos.</summary>
        public static void Gradient(Rect rect, Color top, Color bottom, float radius)
        {
            if (rect.width <= 0f || rect.height <= 0f) return;
            Vector4 radii = Clamp(new Vector4(radius, radius, radius, radius), rect);
            long perf = PerfClock.Now();
            GUI.DrawTexture(rect, Pixel, ScaleMode.StretchToFill, true, 0f, bottom, Vector4.zero, radii);
            PerfClock.Add(PerfSection.Formas, perf);
            perf = PerfClock.Now();
            GUI.DrawTexture(rect, Fade, ScaleMode.StretchToFill, true, 0f, top, Vector4.zero, radii);
            PerfClock.Add(PerfSection.Formas, perf);
        }

        /// <summary>
        /// Brilho (ou sombra, em preto) do lado de fora do retângulo. Não pinta por dentro, então
        /// serve também atrás de painéis translúcidos.
        /// </summary>
        public static void Glow(Rect rect, Color color, float spread = 14f)
        {
            if (rect.width <= 0f || rect.height <= 0f || color.a <= 0f) return;
            if (glowStyle == null || glowStyle.normal.background == null)
            {
                glowStyle = new GUIStyle();
                glowStyle.normal.background = GlowTexture;
                glowStyle.border = new RectOffset(GlowEdge + 10, GlowEdge + 10, GlowEdge + 10, GlowEdge + 10);
            }

            // A textura tem GlowEdge de brilho em volta de um retângulo de canto redondo; o desenho em
            // nove fatias mantém a borda do tamanho certo em qualquer retângulo.
            float scale = Mathf.Clamp(spread / GlowEdge, 0.3f, 1.2f);
            float needed = (GlowEdge + 10) * 2f;
            var outer = new Rect(rect.x - GlowEdge, rect.y - GlowEdge, rect.width + GlowEdge * 2f, rect.height + GlowEdge * 2f);
            if (outer.width < needed || outer.height < needed) return;
            Color previous = GUI.color;
            GUI.color = new Color(color.r, color.g, color.b, color.a * scale);
            long perf = PerfClock.Now();
            glowStyle.Draw(outer, false, false, false, false);
            PerfClock.Add(PerfSection.Formas, perf);
            GUI.color = previous;
        }

        /// <summary>Clarão redondo e macio (luz acesa, mancha de cor no fundo).</summary>
        public static void Halo(Rect rect, Color color)
        {
            if (color.a <= 0f) return;
            Color previous = GUI.color;
            GUI.color = color;
            long perf = PerfClock.Now();
            GUI.DrawTexture(rect, HaloTexture);
            PerfClock.Add(PerfSection.Formas, perf);
            GUI.color = previous;
        }

        /// <summary>Círculo cheio.</summary>
        public static void Disc(Vector2 center, float radius, Color color)
        {
            Fill(new Rect(center.x - radius, center.y - radius, radius * 2f, radius * 2f), color, radius);
        }

        /// <summary>Anel (círculo só com o contorno).</summary>
        public static void Ring(Vector2 center, float radius, float width, Color color)
        {
            Stroke(new Rect(center.x - radius, center.y - radius, radius * 2f, radius * 2f), color, width, radius);
        }

        /// <summary>Seta "^" grossa, apontando para cima.</summary>
        public static void Chevron(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            long perf = PerfClock.Now();
            GUI.DrawTexture(rect, ChevronTexture);
            PerfClock.Add(PerfSection.Formas, perf);
            GUI.color = previous;
        }

        /// <summary>
        /// Placa de vidro escuro do painel da corrida e das caixas por cima da pista: sombra, fundo
        /// translúcido em degradê, contorno azulado e um filete de luz em cima.
        /// </summary>
        public static void Glass(Rect rect, float radius, float alpha = 0.80f)
        {
            Glow(new Rect(rect.x, rect.y + 3f, rect.width, rect.height), new Color(0f, 0f, 0f, 0.45f), 12f);
            Gradient(rect, new Color(0.10f, 0.15f, 0.26f, alpha), new Color(0.02f, 0.04f, 0.09f, alpha + 0.06f), radius);
            Stroke(rect, UiTheme.Line, 1f, radius);
            Flat(new Rect(rect.x + radius, rect.y + 1f, rect.width - radius * 2f, 1f), new Color(1f, 1f, 1f, 0.10f));
        }

        private static Vector4 Clamp(Vector4 radii, Rect rect)
        {
            float max = Mathf.Min(rect.width, rect.height) * 0.5f;
            return new Vector4(Mathf.Min(radii.x, max), Mathf.Min(radii.y, max), Mathf.Min(radii.z, max), Mathf.Min(radii.w, max));
        }

        // =====================================================================
        //  TEXTURAS
        // =====================================================================

        /// <summary>Branco opaco em cima, transparente embaixo.</summary>
        private static Texture2D Fade
        {
            get
            {
                if (fade == null)
                {
                    const int height = 64;
                    fade = Make(2, height, FilterMode.Bilinear);
                    var pixels = new Color32[2 * height];
                    for (int y = 0; y < height; y++)
                    {
                        // A linha 0 da textura é a de baixo.
                        byte a = (byte)Mathf.RoundToInt(255f * y / (height - 1f));
                        pixels[y * 2] = pixels[y * 2 + 1] = new Color32(255, 255, 255, a);
                    }

                    fade.SetPixels32(pixels);
                    fade.Apply();
                }

                return fade;
            }
        }

        private static Texture2D GlowTexture
        {
            get
            {
                if (glow == null)
                {
                    glow = Make(GlowSize, GlowSize, FilterMode.Bilinear);
                    var pixels = new Color32[GlowSize * GlowSize];
                    float half = GlowSize * 0.5f - GlowEdge;
                    for (int y = 0; y < GlowSize; y++)
                    {
                        for (int x = 0; x < GlowSize; x++)
                        {
                            float d = RoundedDistance(x + 0.5f - GlowSize * 0.5f, y + 0.5f - GlowSize * 0.5f, half, half, GlowCorner);
                            // Por dentro some depressa (fica escondido atrás do retângulo); por fora cai macio.
                            float a = d <= 0f ? Mathf.Clamp01(1f + d / 1.5f) : Mathf.Pow(Mathf.Clamp01(1f - d / GlowEdge), 2.2f);
                            pixels[y * GlowSize + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(255f * a));
                        }
                    }

                    glow.SetPixels32(pixels);
                    glow.Apply();
                }

                return glow;
            }
        }

        private static Texture2D HaloTexture
        {
            get
            {
                if (halo == null)
                {
                    const int size = 64;
                    halo = Make(size, size, FilterMode.Bilinear);
                    var pixels = new Color32[size * size];
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            float u = (x + 0.5f) / size * 2f - 1f;
                            float v = (y + 0.5f) / size * 2f - 1f;
                            float a = Mathf.Pow(Mathf.Clamp01(1f - Mathf.Sqrt(u * u + v * v)), 1.8f);
                            pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(255f * a));
                        }
                    }

                    halo.SetPixels32(pixels);
                    halo.Apply();
                }

                return halo;
            }
        }

        private static Texture2D ChevronTexture
        {
            get
            {
                if (chevron == null)
                {
                    const int size = 64;
                    chevron = Make(size, size, FilterMode.Bilinear);
                    var pixels = new Color32[size * size];
                    var tip = new Vector2(0.5f, 0.30f);
                    var left = new Vector2(0.16f, 0.66f);
                    var right = new Vector2(0.84f, 0.66f);
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            // p.y cresce para baixo (como a tela); a linha 0 da textura é a de baixo.
                            var p = new Vector2((x + 0.5f) / size, 1f - (y + 0.5f) / size);
                            float d = Mathf.Min(SegmentDistance(p, tip, left), SegmentDistance(p, tip, right));
                            float a = Mathf.Clamp01((0.085f - d) * size * 0.5f + 0.5f);
                            pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(255f * a));
                        }
                    }

                    chevron.SetPixels32(pixels);
                    chevron.Apply();
                }

                return chevron;
            }
        }

        private static Texture2D Make(int width, int height, FilterMode filter)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = filter;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.hideFlags = HideFlags.HideAndDontSave;
            return texture;
        }

        /// <summary>Distância (com sinal) até um retângulo de cantos redondos centrado na origem.</summary>
        private static float RoundedDistance(float x, float y, float halfWidth, float halfHeight, float radius)
        {
            float qx = Mathf.Abs(x) - halfWidth + radius;
            float qy = Mathf.Abs(y) - halfHeight + radius;
            float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
            return outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
        }

        private static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(0.0001f, ab.sqrMagnitude));
            return Vector2.Distance(p, a + ab * t);
        }
    }
}
