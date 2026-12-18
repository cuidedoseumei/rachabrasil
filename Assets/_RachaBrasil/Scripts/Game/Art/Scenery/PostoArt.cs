using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// O posto de gasolina do menu, desenhado por código a 96 px/m: cobertura, ilhas de bombas,
    /// loja de conveniência, troca de óleo, totem de preços e o pátio. As cores são as de posto
    /// brasileiro (amarelo, azul e um filete laranja); o nome na testeira é inventado.
    /// </summary>
    public static class PostoArt
    {
        public static readonly Color32 Yellow = new Color32(255, 206, 10, 255);
        public static readonly Color32 Blue = new Color32(14, 64, 152, 255);
        public static readonly Color32 Orange = new Color32(238, 96, 32, 255);
        public static readonly Color32 White = new Color32(238, 238, 232, 255);
        private static readonly Color32 Concrete = new Color32(168, 168, 162, 255);
        private static readonly Color32 Steel = new Color32(150, 152, 160, 255);
        private static readonly Color32 Ink = new Color32(22, 22, 28, 255);
        private static readonly Color32 Led = new Color32(255, 196, 60, 255);
        private static readonly Color32 Lamp = new Color32(244, 248, 255, 255);

        /// <summary>Altura (m) da parte de baixo da cobertura.</summary>
        public const float CanopyClearM = 4.5f;
        public const float CanopyWidthM = 28f;
        public const float TileM = 8f;

        private static int P(float meters)
        {
            return SceneryArt.Px(meters);
        }

        private static void Tint(PixelCanvas c, Color32 light)
        {
            if (light.r < 255 || light.g < 255 || light.b < 255) SceneryArt.Tint(c, light);
        }

        // ================================================================ cobertura

        /// <summary>
        /// Cobertura das bombas vista de lado: o forro (com as luminárias) e a testeira amarela e
        /// azul. Pivô embaixo no meio; a base fica em <see cref="CanopyClearM"/>.
        /// </summary>
        public static PixelCanvas DrawCanopy(Color32 light, bool lit, string name)
        {
            int w = P(CanopyWidthM);
            int under = P(0.42f);
            int fascia = P(1.0f);
            var c = new PixelCanvas(w + 8, under + fascia + 12);
            int x0 = 4;

            // Forro: visto de baixo, mais estreito que a testeira.
            int inset = P(0.5f);
            c.FillPolygon(new Color32(206, 208, 212, 255), x0 + inset, 2, x0 + w - inset, 2, x0 + w, 2 + under, x0, 2 + under);
            for (int x = x0 + inset; x < x0 + w - inset; x += P(0.8f)) c.FillRect(x, 2, 2, under, new Color32(176, 178, 184, 255));
            SceneryArt.ShadeRect(c, 0, 2, c.Width, under / 3, 0.86f);

            // Testeira: azul embaixo, filete laranja, amarelo em cima.
            int y = 2 + under;
            int blueH = P(0.36f);
            int orangeH = P(0.07f);
            c.FillRect(x0, y, w, fascia, Yellow);
            c.FillRect(x0, y, w, blueH, Blue);
            c.FillRect(x0, y + blueH, w, orangeH, Orange);
            c.FillRect(x0, y + fascia - 6, w, 6, PlaceholderArt.Shade(Yellow, 1.08f));
            c.FillRect(x0, y + blueH + orangeH, w, 4, PlaceholderArt.Shade(Yellow, 0.86f));
            // Emendas das chapas.
            for (int x = x0 + P(2f); x < x0 + w; x += P(2f)) SceneryArt.ShadeRect(c, x, y, 2, fascia, 0.9f);
            // Calha no topo.
            c.FillRect(x0 - 2, y + fascia, w + 4, 6, new Color32(120, 122, 130, 255));

            if (!string.IsNullOrEmpty(name))
            {
                int scale = 5;
                int ty = y + blueH + orangeH + (fascia - blueH - orangeH - PixelFont.GlyphHeight * scale) / 2;
                PixelFont.DrawCentered(c, name, x0 + w / 2, ty, Blue, scale, 2);
            }

            Tint(c, light);

            // Luminárias de LED no forro: acesas, não pegam a luz do ambiente.
            for (int x = x0 + inset + P(1.1f); x < x0 + w - inset - P(1f); x += P(2.75f))
            {
                Color32 panel = lit ? Lamp : SceneryArt.Multiply(new Color32(232, 234, 238, 255), light);
                c.FillRect(x, 2 + under / 3, P(1.0f), under / 3, panel);
                if (lit) c.FillRect(x - 3, 2 + under / 3 - 3, P(1.0f) + 6, 3, new Color32(200, 220, 255, 255));
            }

            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>
        /// Ilha com duas bombas, o pilar da cobertura, lixeira e balde do rodo. Pivô embaixo no
        /// meio; o pilar sobe até a cobertura.
        /// </summary>
        public static PixelCanvas DrawIsland(Color32 light, bool lit, int number)
        {
            int w = P(3.6f);
            int h = P(CanopyClearM) + 6;
            var c = new PixelCanvas(w, h);
            int cx = w / 2;

            // Base de concreto com a borda pintada.
            int baseH = P(0.17f);
            c.FillRect(8, 0, w - 16, baseH, Concrete);
            c.FillCircle(10, baseH / 2f, baseH / 2f, Concrete);
            c.FillCircle(w - 10, baseH / 2f, baseH / 2f, Concrete);
            c.FillRect(8, baseH - 6, w - 16, 6, Yellow);
            for (int x = 8; x < w - 16; x += 40) c.FillRect(x, baseH - 6, 20, 6, Ink);

            // Pilar: branco, com a base azul e um anel amarelo.
            int pillarW = P(0.34f);
            c.FillRect(cx - pillarW / 2, baseH, pillarW, h - baseH, White);
            c.FillRect(cx + pillarW / 2 - 8, baseH, 8, h - baseH, PlaceholderArt.Shade(White, 0.84f));
            c.FillRect(cx - pillarW / 2, baseH, pillarW, P(1.1f), Blue);
            c.FillRect(cx - pillarW / 2, baseH + P(1.1f), pillarW, P(0.1f), Yellow);
            // Número da ilha.
            int plateY = baseH + P(2.2f);
            c.FillRect(cx - 20, plateY, 40, 44, Blue);
            PixelFont.DrawCentered(c, number.ToString(), cx, plateY + 8, White, 4);
            // Extintor preso ao pilar.
            c.FillRect(cx - 9, baseH + P(1.3f), 18, 44, new Color32(200, 30, 36, 255));
            c.FillRect(cx - 4, baseH + P(1.3f) + 44, 8, 8, Ink);

            DrawPump(c, cx - P(1.05f), baseH, "GASOLINA", new Color32(200, 30, 36, 255), lit);
            DrawPump(c, cx + P(1.05f), baseH, "ETANOL", new Color32(40, 150, 70, 255), lit);

            // Lixeira e balde com rodo.
            int bx = cx - P(0.38f);
            c.FillRect(bx - 12, baseH, 24, 50, new Color32(60, 62, 70, 255));
            c.FillRect(bx - 14, baseH + 50, 28, 6, Ink);
            int kx = cx + P(0.42f);
            c.FillRect(kx - 13, baseH, 26, 26, Blue);
            c.FillRect(kx - 13, baseH + 22, 26, 4, PlaceholderArt.Shade(Blue, 1.3f));
            SceneryArt.Capsule(c, kx + 4, baseH + 20, kx + 12, baseH + 84, 2f, new Color32(150, 110, 60, 255));

            Tint(c, light);
            if (lit) LightPumps(c, cx, baseH);
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        private static void DrawPump(PixelCanvas c, int cx, int y0, string fuel, Color32 fuelColor, bool lit)
        {
            int w = P(0.62f);
            int h = P(1.72f);
            int x = cx - w / 2;
            // Corpo: cinza embaixo, amarelo no painel, azul no topo.
            c.FillRect(x, y0, w, h, new Color32(214, 216, 220, 255));
            c.FillRect(x, y0, w, P(0.12f), new Color32(70, 72, 80, 255));
            c.FillRect(x, y0 + P(0.62f), w, P(0.78f), Yellow);
            c.FillRect(x, y0 + P(1.4f), w, h - P(1.4f), Blue);
            c.FillRect(x, y0 + P(1.36f), w, P(0.045f), Orange);
            c.FillRect(x + w - 8, y0, 8, h, new Color32(0, 0, 0, 40));
            // Faixa do combustível.
            c.FillRect(x + 6, y0 + P(0.44f), w - 12, P(0.14f), fuelColor);
            PixelFont.DrawCentered(c, fuel, cx, y0 + P(0.44f) + 3, White, 1);
            // Visor.
            c.FillRect(x + 8, y0 + P(0.92f), w - 16, P(0.38f), Ink);
            // Mangueiras e bicos, um de cada lado.
            for (int side = -1; side <= 1; side += 2)
            {
                int hx = side < 0 ? x - 7 : x + w + 1;
                c.FillRect(hx, y0 + P(0.72f), 6, P(0.42f), Ink);
                c.FillRect(hx + (side < 0 ? -5 : 5), y0 + P(1.02f), 6, 10, fuelColor);
                // Mangueira em laço.
                int top = y0 + P(1.5f);
                for (int i = 0; i <= 40; i++)
                {
                    float t = i / 40f;
                    float px = hx + 3 + side * Mathf.Sin(t * Mathf.PI) * 16f;
                    float py = Mathf.Lerp(top, y0 + P(0.74f), t) - Mathf.Sin(t * Mathf.PI) * P(0.5f);
                    c.FillCircle(px, py, 2f, Ink);
                }
            }
        }

        /// <summary>Visores acesos (depois da luz do ambiente).</summary>
        private static void LightPumps(PixelCanvas c, int cx, int y0)
        {
            foreach (int px in new[] { cx - P(1.05f), cx + P(1.05f) })
            {
                int w = P(0.62f);
                int x = px - w / 2;
                c.FillRect(x + 8, y0 + P(0.92f), w - 16, P(0.38f), new Color32(18, 30, 24, 255));
                c.DrawNumber(5 + (px & 3), x + 12, y0 + P(0.92f) + 20, 2, new Color32(120, 255, 150, 255));
                c.DrawNumber(89, x + 24, y0 + P(0.92f) + 20, 2, new Color32(120, 255, 150, 255));
                c.DrawNumber(402, x + 12, y0 + P(0.92f) + 5, 2, new Color32(120, 255, 150, 255));
            }
        }

        // ================================================================ construções

        /// <summary>
        /// Loja de conveniência: vitrine acesa com prateleiras, porta de vidro, freezer de gelo e
        /// gaiola de botijões. 13 m por 3,55 m; pivô embaixo no meio.
        /// </summary>
        public static PixelCanvas DrawStore(Color32 light, bool lit)
        {
            int w = P(13f);
            int h = P(3.55f);
            var c = new PixelCanvas(w, h);
            int wallH = P(2.75f);
            c.FillRect(0, 0, w, wallH, White);
            c.FillRect(0, 0, w, P(0.3f), Blue);
            // Testeira da loja.
            c.FillRect(0, wallH, w, h - wallH - 4, Yellow);
            c.FillRect(0, wallH, w, P(0.2f), Blue);
            c.FillRect(0, wallH + P(0.2f), w, P(0.05f), Orange);
            c.FillRect(0, h - 4, w, 4, new Color32(120, 122, 130, 255));
            PixelFont.DrawCentered(c, "CONVENIÊNCIA 24H", w / 2, wallH + P(0.32f), Blue, 4, 2);

            // Marquise.
            c.FillRect(0, wallH - 10, w, 10, new Color32(190, 192, 198, 255));

            Tint(c, light);

            // Vitrines e porta: por dentro é claro.
            Color32 inside = lit ? new Color32(255, 240, 200, 255) : SceneryArt.Multiply(new Color32(150, 176, 190, 255), light);
            Color32 frame = SceneryArt.Multiply(new Color32(60, 64, 74, 255), lit ? new Color32(140, 140, 150, 255) : light);
            int glassY = P(0.42f);
            int glassH = P(2.0f);
            int[] panes = { P(0.5f), P(3.5f), P(8.2f), P(10.6f) };
            int[] widths = { P(2.8f), P(2.4f), P(2.2f), P(1.9f) };
            for (int i = 0; i < panes.Length; i++)
            {
                int x = panes[i];
                int pw = widths[i];
                c.FillRect(x - 5, glassY - 5, pw + 10, glassH + 10, frame);
                c.FillRect(x, glassY, pw, glassH, inside);
                Shelves(c, x, glassY, pw, glassH, 31 + i * 17, lit);
                // Reflexo em diagonal.
                for (int k = 0; k < 3; k++)
                    c.Line(x + pw / 4 + k * 10, glassY + 6, x + pw / 4 + k * 10 + glassH / 3, glassY + glassH - 6,
                        new Color32(255, 255, 255, lit ? (byte)40 : (byte)90));
            }

            // Porta dupla de vidro.
            int dx = P(6.15f);
            int dw = P(1.8f);
            int dh = P(2.3f);
            c.FillRect(dx - 5, P(0.02f), dw + 10, dh + 6, frame);
            c.FillRect(dx, P(0.02f), dw, dh, inside);
            c.FillRect(dx + dw / 2 - 2, P(0.02f), 4, dh, frame);
            c.FillRect(dx + dw / 2 - 16, P(1.0f), 6, 40, Steel);
            c.FillRect(dx + dw / 2 + 10, P(1.0f), 6, 40, Steel);
            if (lit)
            {
                // Balcão e caixa lá dentro.
                c.FillRect(dx + 8, P(0.02f), dw - 16, P(0.9f), new Color32(190, 150, 96, 255));
                c.FillRect(dx + 30, P(0.92f), 40, 28, new Color32(70, 72, 84, 255));
            }

            // Freezer de gelo e gaiola de botijões, do lado de fora.
            int fx = P(11.4f) + P(1.15f);
            Color32 freezer = SceneryArt.Multiply(new Color32(226, 232, 240, 255), light);
            c.FillRect(fx - P(0.55f), 0, P(1.1f), P(0.95f), freezer);
            c.FillRect(fx - P(0.55f), P(0.95f) - 8, P(1.1f), 8, SceneryArt.Multiply(Blue, light));
            PixelFont.DrawCentered(c, "GELO", fx, P(0.4f), SceneryArt.Multiply(Blue, light), 3);

            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        private static void Shelves(PixelCanvas c, int x, int y, int w, int h, int seed, bool lit)
        {
            var dice = new SceneryArt.Dice(seed);
            Color32[] goods =
            {
                new Color32(220, 50, 50, 255), new Color32(250, 200, 50, 255), new Color32(60, 140, 220, 255),
                new Color32(70, 180, 90, 255), new Color32(240, 240, 236, 255), new Color32(230, 120, 40, 255)
            };
            float dim = lit ? 1f : 0.55f;
            for (int row = 0; row < 4; row++)
            {
                int sy = y + 14 + row * (h - 30) / 4;
                c.FillRect(x + 8, sy, w - 16, 4, PlaceholderArt.Shade(new Color32(170, 150, 120, 255), dim));
                for (int px = x + 12; px < x + w - 22; px += dice.Range(10, 18))
                {
                    int gh = dice.Range(14, 30);
                    c.FillRect(px, sy + 4, 8, gh, PlaceholderArt.Shade(dice.Pick(goods), dim));
                }
            }
        }

        /// <summary>Troca de óleo: box aberto com elevador, prateleira de óleo e pilha de pneus. 8,5 m por 4,2 m.</summary>
        public static PixelCanvas DrawOilBay(Color32 light, bool lit)
        {
            int w = P(8.5f);
            int h = P(4.2f);
            var c = new PixelCanvas(w, h);
            int wallH = P(3.3f);
            c.FillRect(0, 0, w, wallH, White);
            c.FillRect(0, 0, w, P(1.0f), Blue);
            c.FillRect(0, P(1.0f), w, P(0.08f), Yellow);
            c.FillRect(0, wallH, w, h - wallH - 4, Blue);
            c.FillRect(0, wallH, w, P(0.07f), Orange);
            c.FillRect(0, h - 4, w, 4, new Color32(120, 122, 130, 255));
            PixelFont.DrawCentered(c, "TROCA DE ÓLEO", w / 2, wallH + P(0.3f), Yellow, 5, 2);
            Tint(c, light);

            // Dois boxes abertos.
            for (int i = 0; i < 2; i++)
            {
                int x = P(0.5f) + i * P(4.0f);
                int bw = P(3.5f);
                int bh = P(2.8f);
                Color32 dark = lit ? new Color32(84, 80, 74, 255) : SceneryArt.Multiply(new Color32(50, 50, 56, 255), light);
                c.FillRect(x, 0, bw, bh, dark);
                // Porta de enrolar recolhida.
                Color32 door = SceneryArt.Multiply(new Color32(176, 178, 186, 255), lit ? new Color32(220, 220, 220, 255) : light);
                c.FillRect(x, bh - P(0.4f), bw, P(0.4f), door);
                for (int k = 0; k < 4; k++) c.FillRect(x, bh - P(0.4f) + k * 9, bw, 2, PlaceholderArt.Shade(door, 0.75f));
                float dim = lit ? 1f : 0.5f;
                if (i == 0)
                {
                    // Prateleira com latas de óleo.
                    for (int row = 0; row < 3; row++)
                    {
                        int sy = P(0.7f) + row * P(0.5f);
                        c.FillRect(x + 14, sy, P(1.3f), 5, PlaceholderArt.Shade(Steel, dim));
                        for (int k = 0; k < 6; k++)
                            c.FillRect(x + 20 + k * 19, sy + 5, 13, 26,
                                PlaceholderArt.Shade(k % 3 == 0 ? Yellow : k % 3 == 1 ? Blue : new Color32(200, 30, 36, 255), dim));
                    }

                    // Pilha de pneus.
                    for (int k = 0; k < 4; k++)
                    {
                        c.FillRect(x + bw - P(0.9f), k * 22, P(0.66f), 20, PlaceholderArt.Shade(new Color32(34, 34, 38, 255), lit ? 1f : 0.7f));
                        c.FillRect(x + bw - P(0.9f) + 6, k * 22 + 8, P(0.66f) - 12, 4, PlaceholderArt.Shade(new Color32(70, 70, 76, 255), dim));
                    }
                }
                else
                {
                    // Elevador de duas colunas e carrinho de ferramentas.
                    Color32 lift = PlaceholderArt.Shade(new Color32(200, 40, 44, 255), dim);
                    c.FillRect(x + P(0.5f), 0, 14, P(2.0f), lift);
                    c.FillRect(x + bw - P(0.5f) - 14, 0, 14, P(2.0f), lift);
                    c.FillRect(x + P(0.5f), P(0.5f), bw - P(1.0f), 8, PlaceholderArt.Shade(new Color32(60, 60, 66, 255), dim));
                    c.FillRect(x + P(1.3f), 0, P(0.7f), P(0.8f), PlaceholderArt.Shade(new Color32(200, 40, 44, 255), dim * 0.9f));
                    c.FillRect(x + P(1.3f), P(0.8f), P(0.7f), 6, PlaceholderArt.Shade(Steel, dim));
                }

                if (lit)
                {
                    // Lâmpada fluorescente no teto do box.
                    c.FillRect(x + bw / 2 - P(0.6f), bh - P(0.4f) - 10, P(1.2f), 6, Lamp);
                }
            }

            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Muro do fundo do pátio: ladrilho de 8 m, 2,3 m de altura, com a faixa azul e amarela.</summary>
        public static PixelCanvas DrawBackWall(Color32 light)
        {
            int w = P(TileM);
            int h = P(2.3f);
            var c = new PixelCanvas(w, h);
            c.FillRect(0, 0, w, h, White);
            c.FillRect(0, 0, w, P(0.7f), Blue);
            c.FillRect(0, P(0.7f), w, P(0.07f), Yellow);
            c.FillRect(0, h - 8, w, 8, new Color32(150, 150, 146, 255));
            c.FillRect(0, h - 10, w, 2, SceneryArt.Outline);
            // Pilares do muro e manchas de tempo.
            for (int x = 0; x < w; x += P(4f))
            {
                c.FillRect(x, 0, 14, h - 8, PlaceholderArt.Shade(White, 0.9f));
                c.FillRect(x, 0, 14, P(0.7f), PlaceholderArt.Shade(Blue, 0.85f));
            }

            for (int y = 0; y < h - 10; y += 2)
            {
                for (int x = 0; x < w; x += 2)
                {
                    int n = SceneryArt.Grain(x, y, 61);
                    if (n < 10) SceneryArt.ShadeRect(c, x, y, 2, 2, 0.92f);
                    else if (n > 250 && y > P(1.6f)) SceneryArt.ShadeRect(c, x, y, 2, 6, 0.88f);
                }
            }

            Tint(c, light);
            return c;
        }

        // ================================================================ totem e miudezas

        /// <summary>Totem de preços: 2,3 m por 7,2 m, pivô embaixo no meio. Os preços são de LED.</summary>
        public static PixelCanvas DrawTotem(Color32 light, bool lit)
        {
            int w = P(2.3f);
            int h = P(7.2f);
            var c = new PixelCanvas(w + 8, h + 4);
            int x0 = 4;
            int legW = P(0.26f);
            int panelY = P(2.3f);
            c.FillRect(x0 + P(0.3f), 0, legW, panelY, Steel);
            c.FillRect(x0 + w - P(0.3f) - legW, 0, legW, panelY, Steel);
            c.FillRect(x0 + P(0.1f), 0, w - P(0.2f), 10, Concrete);

            // Cabeça amarela com o emblema (uma gota, sem marca).
            int headY = P(5.4f);
            c.FillRect(x0, panelY, w, h - panelY, Blue);
            c.FillRect(x0, headY, w, h - headY, Yellow);
            c.FillRect(x0, headY - P(0.08f), w, P(0.08f), Orange);
            float dropX = x0 + w / 2f;
            float dropY = headY + (h - headY) * 0.42f;
            c.FillCircle(dropX, dropY, P(0.42f), Blue);
            c.FillPolygon(Blue, dropX - P(0.36f), dropY + P(0.2f), dropX + P(0.36f), dropY + P(0.2f), dropX, dropY + P(0.95f));
            c.FillCircle(dropX - P(0.12f), dropY - P(0.05f), P(0.12f), Yellow);
            Tint(c, light);

            // Painéis de preço.
            string[] fuels = { "GASOLINA", "ETANOL", "DIESEL S10", "GNV" };
            int[] prices = { 589, 399, 609, 449 };
            int rowH = (headY - P(0.08f) - panelY - 16) / fuels.Length;
            for (int i = 0; i < fuels.Length; i++)
            {
                int y = headY - P(0.08f) - 8 - (i + 1) * rowH;
                c.FillRect(x0 + 10, y + 4, w - 20, rowH - 8, new Color32(16, 16, 22, 255));
                Color32 label = lit ? White : SceneryArt.Multiply(White, light);
                PixelFont.Draw(c, fuels[i], x0 + 18, y + rowH - 24, label, 2);
                Color32 on = lit ? Led : SceneryArt.Multiply(new Color32(200, 150, 60, 255), light);
                string price = (prices[i] / 100) + "," + (prices[i] % 100).ToString("00");
                PixelFont.Draw(c, price, x0 + w - 20 - PixelFont.Measure(price, 4, 2), y + 11, on, 4, 2);
            }

            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Calibrador de pneus com a placa "AR · ÁGUA". Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawAirTower(Color32 light, bool lit)
        {
            var c = new PixelCanvas(P(1.0f), P(2.5f));
            int cx = c.Width / 2;
            c.FillRect(cx - 5, 0, 10, P(2.1f), Steel);
            c.FillRect(cx - P(0.22f), P(0.75f), P(0.44f), P(0.6f), Yellow);
            c.FillRect(cx - P(0.22f), P(0.75f), P(0.44f), 10, Blue);
            c.FillRect(cx - P(0.4f), P(1.9f), P(0.8f), P(0.42f), Blue);
            PixelFont.DrawCentered(c, "AR", cx, P(2.12f), White, 2);
            PixelFont.DrawCentered(c, "ÁGUA", cx, P(1.94f), Yellow, 2);
            // Mangueira enrolada.
            for (int i = 0; i < 28; i++)
            {
                float a = i / 28f * Mathf.PI * 2f;
                c.FillCircle(cx + P(0.3f) + Mathf.Cos(a) * 13f, P(0.55f) + Mathf.Sin(a) * 15f, 2f, Ink);
            }

            Tint(c, light);
            if (lit) c.FillRect(cx - P(0.14f), P(1.0f), P(0.28f), P(0.2f), new Color32(120, 255, 150, 255));
            else c.FillRect(cx - P(0.14f), P(1.0f), P(0.28f), P(0.2f), SceneryArt.Multiply(new Color32(40, 60, 50, 255), light));
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Caixa térmica com latinhas em cima. Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawCooler(Color32 light)
        {
            var c = new PixelCanvas(P(0.8f), P(0.62f));
            c.FillRect(4, 0, c.Width - 8, P(0.36f), new Color32(40, 110, 200, 255));
            c.FillRect(2, P(0.36f), c.Width - 4, P(0.08f), White);
            c.FillRect(c.Width / 2 - 14, P(0.44f), 28, 5, Steel);
            c.FillRect(12, P(0.44f), 8, 13, new Color32(200, 30, 36, 255));
            c.FillRect(c.Width - 22, P(0.44f), 8, 13, new Color32(60, 160, 80, 255));
            Tint(c, light);
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Cadeira de praia dobrável, vista de lado. Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawBeachChair(Color32 light, Color32 cloth, bool mirror)
        {
            var c = new PixelCanvas(P(0.8f), P(0.9f));
            SceneryArt.Capsule(c, 8, 2, 52, 38, 2f, Steel);
            SceneryArt.Capsule(c, 52, 2, 14, 38, 2f, Steel);
            SceneryArt.Capsule(c, 10, 38, 56, 38, 3f, cloth);
            SceneryArt.Capsule(c, 14, 38, 4, 80, 3f, cloth);
            Tint(c, light);
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            if (!mirror) return c;
            var m = new PixelCanvas(c.Width, c.Height);
            for (int y = 0; y < c.Height; y++)
                for (int x = 0; x < c.Width; x++)
                    m.Pixels[y * c.Width + x] = c.Pixels[y * c.Width + c.Width - 1 - x];
            return m;
        }

        /// <summary>Banco de praça visto de frente (ripas de madeira, pés de ferro). Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawBench(Color32 light, float widthM)
        {
            var c = new PixelCanvas(P(widthM), P(0.86f));
            var wood = new Color32(150, 104, 62, 255);
            int seat = PersonArt.SeatPx;
            c.FillRect(6, 0, 6, c.Height - 4, Steel);
            c.FillRect(c.Width - 12, 0, 6, c.Height - 4, Steel);
            for (int i = 0; i < 3; i++) c.FillRect(0, seat + 16 + i * 10, c.Width, 7, i == 1 ? PlaceholderArt.Shade(wood, 0.9f) : wood);
            c.FillRect(0, seat - 6, c.Width, 8, PlaceholderArt.Shade(wood, 1.1f));
            c.FillRect(0, seat - 9, c.Width, 3, PlaceholderArt.Shade(wood, 0.7f));
            Tint(c, light);
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        // ================================================================ chão

        /// <summary>Altura (m de tela) de cada faixa do chão, de trás para a frente.</summary>
        public const float ForecourtM = 5.3f;
        public const float SidewalkM = 0.55f;
        public const float StreetM = 2.2f;

        /// <summary>
        /// Chão do posto: pátio de concreto em placas, calçada com a guia pintada e a rua. Ladrilho
        /// de 8 m; o topo é o pé do muro do fundo.
        /// </summary>
        public static PixelCanvas DrawGround(Color32 light, bool wet)
        {
            int w = P(TileM);
            int street = P(StreetM);
            int walk = P(SidewalkM);
            int court = P(ForecourtM);
            var c = new PixelCanvas(w, street + walk + court);
            Color32 asphalt = new Color32(62, 62, 68, 255);
            Color32 slab = new Color32(158, 158, 152, 255);

            // Rua.
            c.FillRect(0, 0, w, street, asphalt);
            for (int x = 0; x < w; x += P(4f)) c.FillRect(x + P(0.6f), street / 2 - 4, P(2.2f), 8, new Color32(226, 196, 60, 255));
            // Calçada e guia amarela.
            c.FillRect(0, street, w, walk, new Color32(176, 174, 166, 255));
            c.FillRect(0, street, w, 12, Yellow);
            c.FillRect(0, street + 12, w, 2, SceneryArt.Outline);
            for (int x = 0; x < w; x += P(1f)) c.FillRect(x, street + 14, 2, walk - 14, new Color32(140, 138, 132, 255));
            // Pátio em placas de concreto.
            int cy = street + walk;
            c.FillRect(0, cy, w, court, slab);
            c.FillRect(0, cy, w, 3, new Color32(120, 120, 116, 255));
            for (int row = 1; row < 5; row++) c.FillRect(0, cy + row * court / 5, w, 2, new Color32(124, 124, 120, 255));
            for (int row = 0; row < 5; row++)
            {
                int offset = row % 2 == 0 ? 0 : P(2f);
                for (int x = offset; x < w; x += P(4f)) c.FillRect(x, cy + row * court / 5, 2, court / 5, new Color32(124, 124, 120, 255));
            }

            // Grão, manchas de óleo e marcas de pneu.
            for (int y = 0; y < c.Height; y += 2)
            {
                for (int x = 0; x < w; x += 2)
                {
                    int n = SceneryArt.Grain(x, y, 17);
                    if (n < 16) SceneryArt.ShadeRect(c, x, y, 2, 2, 0.9f);
                    else if (n > 244) SceneryArt.ShadeRect(c, x, y, 2, 2, 1.08f);
                }
            }

            var dice = new SceneryArt.Dice(4021);
            for (int i = 0; i < 7; i++)
            {
                int sx = dice.Range(20, w - 120);
                int sy = cy + dice.Range(30, court - 60);
                int sw = dice.Range(30, 110);
                for (int k = 0; k < 3; k++)
                {
                    int inset = k * sw / 8;
                    SceneryArt.ShadeRect(c, sx + inset, sy + k * 3, sw - inset * 2, Mathf.Max(4, sw / 4 - k * 6), 0.9f);
                }
            }

            for (int i = 0; i < 3; i++)
            {
                int sx = dice.Range(0, w - P(2.6f));
                int sy = cy + dice.Range(40, court - 40);
                SceneryArt.ShadeRect(c, sx, sy, P(2.4f), 8, 0.82f);
                SceneryArt.ShadeRect(c, sx + 12, sy + 26, P(2.4f), 8, 0.82f);
            }

            Tint(c, light);
            if (wet)
            {
                // Piso lavado: faixas de reflexo claras no pátio.
                for (int i = 0; i < 10; i++)
                {
                    int sx = dice.Range(0, w - 200);
                    int sy = cy + dice.Range(20, court - 30);
                    c.BlendRect(sx, sy, dice.Range(80, 220), 4, new Color32(200, 220, 255, 26));
                }
            }

            return c;
        }

        /// <summary>Faixa amarela pintada no chão em volta da ilha (zona de abastecimento).</summary>
        public static PixelCanvas DrawBayPaint(Color32 light)
        {
            int w = P(5.2f);
            int h = P(1.3f);
            var c = new PixelCanvas(w, h);
            Color32 paint = new Color32(236, 196, 30, 220);
            c.FillRect(0, 0, w, 6, paint);
            c.FillRect(0, h - 6, w, 6, paint);
            c.FillRect(0, 0, 6, h, paint);
            c.FillRect(w - 6, 0, 6, h, paint);
            Tint(c, light);
            return c;
        }
    }
}
