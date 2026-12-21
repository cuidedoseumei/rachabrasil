using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>Objetos do cenário (postes, placas, veículos, tendas, luzes), a 96 px/m.</summary>
    public static class PropArt
    {
        private static readonly Color32 White = new Color32(240, 240, 234, 255);
        private static readonly Color32 Ink = new Color32(26, 26, 32, 255);
        private static readonly Color32 Steel = new Color32(150, 152, 160, 255);
        private static readonly Color32 Glass = new Color32(46, 66, 88, 255);
        private static readonly Color32 Tire = new Color32(28, 28, 32, 255);

        // ================================================================ luz

        /// <summary>Brilho macio redondo (lâmpadas, faróis). Pivô no meio.</summary>
        public static PixelCanvas DrawGlow(int radiusPx, Color32 color, float strength = 1f)
        {
            int size = radiusPx * 2;
            var c = new PixelCanvas(size, size);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - radiusPx) / radiusPx;
                    float dy = (y + 0.5f - radiusPx) / radiusPx;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d >= 1f) continue;
                    // Em degraus, para combinar com a pixel art.
                    float t = Mathf.Floor((1f - d) * 6f) / 6f;
                    float a = t * t * 0.75f * strength;
                    c.Pixels[y * size + x] = new Color32(color.r, color.g, color.b, (byte)Mathf.Clamp(a * 255f, 0f, 255f));
                }
            }

            return c;
        }

        /// <summary>Mancha de luz no chão (poste de rua, farol), achatada. Pivô no meio.</summary>
        public static PixelCanvas DrawLightPool(int widthPx, int heightPx, Color32 color, float strength)
        {
            var c = new PixelCanvas(widthPx, heightPx);
            for (int y = 0; y < heightPx; y++)
            {
                for (int x = 0; x < widthPx; x++)
                {
                    float dx = (x + 0.5f) / widthPx * 2f - 1f;
                    float dy = (y + 0.5f) / heightPx * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d >= 1f) continue;
                    float t = Mathf.Floor((1f - d) * 5f) / 5f;
                    c.Pixels[y * widthPx + x] = new Color32(color.r, color.g, color.b, (byte)(t * strength * 255f));
                }
            }

            return c;
        }

        /// <summary>Facho de farol (cone de luz para a direita). Pivô à esquerda, no meio.</summary>
        public static PixelCanvas DrawBeam(int lengthPx, int spreadPx, Color32 color, float strength)
        {
            var c = new PixelCanvas(lengthPx, spreadPx * 2);
            for (int x = 0; x < lengthPx; x++)
            {
                float t = x / (float)lengthPx;
                float half = 6f + spreadPx * t;
                for (int y = 0; y < spreadPx * 2; y++)
                {
                    float d = Mathf.Abs(y + 0.5f - spreadPx) / half;
                    if (d >= 1f) continue;
                    float a = (1f - t) * (1f - d * d) * strength;
                    a = Mathf.Floor(a * 6f) / 6f;
                    c.Pixels[y * lengthPx + x] = new Color32(color.r, color.g, color.b, (byte)(a * 255f));
                }
            }

            return c;
        }

        /// <summary>
        /// Feixe de luz descendo da lâmpada até o chão (o ar da noite pega a luz). Estreito em cima e
        /// largo embaixo; some antes do chão. Pivô em cima, no meio.
        /// </summary>
        public static PixelCanvas DrawLightCone(int topWidthPx, int bottomWidthPx, int heightPx, Color32 color, float strength)
        {
            var c = new PixelCanvas(bottomWidthPx, heightPx);
            for (int y = 0; y < heightPx; y++)
            {
                float t = 1f - (y + 0.5f) / heightPx; // 0 em cima (lâmpada), 1 embaixo
                float half = (topWidthPx + (bottomWidthPx - topWidthPx) * t) * 0.5f;
                float fade = (1f - t * 0.85f);
                for (int x = 0; x < bottomWidthPx; x++)
                {
                    float d = Mathf.Abs(x + 0.5f - bottomWidthPx * 0.5f) / half;
                    if (d >= 1f) continue;
                    float a = fade * (1f - d * d) * strength;
                    a = Mathf.Floor(a * 8f) / 8f;
                    c.Pixels[y * bottomWidthPx + x] = new Color32(color.r, color.g, color.b, (byte)Mathf.Clamp(a * 255f, 0f, 255f));
                }
            }

            return c;
        }

        // ================================================================ postes

        /// <summary>Poste de iluminação de autódromo (refletores no alto). Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawFloodlightPole(float heightM, bool lit, Color32 light)
        {
            int h = SceneryArt.Px(heightM);
            var c = new PixelCanvas(120, h + 40);
            int cx = 60;
            c.FillRect(cx - 5, 0, 10, h, Steel);
            c.FillRect(cx + 2, 0, 3, h, PlaceholderArt.Shade(Steel, 0.7f));
            c.FillRect(cx - 9, 0, 18, 10, PlaceholderArt.Shade(Steel, 0.8f));
            // Escadinha de manutenção.
            for (int y = 20; y < h - 40; y += 14) c.FillRect(cx - 9, y, 4, 2, PlaceholderArt.Shade(Steel, 0.6f));
            // Grade com 6 refletores.
            int top = h;
            c.FillRect(cx - 44, top, 88, 6, PlaceholderArt.Shade(Steel, 0.8f));
            for (int row = 0; row < 2; row++)
            {
                for (int i = 0; i < 3; i++)
                {
                    int lx = cx - 40 + i * 28;
                    int ly = top + 6 + row * 16;
                    c.FillRect(lx, ly, 24, 14, new Color32(60, 62, 70, 255));
                    c.FillRect(lx + 3, ly + 3, 18, 8, lit ? light : new Color32(170, 176, 186, 255));
                }
            }

            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Poste de rua com braço e luminária (luz de sódio). Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawStreetLamp(float heightM, Color32 concrete, Color32 lamp)
        {
            int h = SceneryArt.Px(heightM);
            var c = new PixelCanvas(200, h + 30);
            int cx = 40;
            c.FillRect(cx - 7, 0, 14, h, concrete);
            c.FillRect(cx + 3, 0, 4, h, PlaceholderArt.Shade(concrete, 0.75f));
            for (int y = 30; y < h; y += 50) c.FillRect(cx - 7, y, 14, 2, PlaceholderArt.Shade(concrete, 0.7f));
            // Braço curvo para o lado da pista.
            SceneryArt.Capsule(c, cx, h - 10, cx + 70, h + 12, 3f, PlaceholderArt.Shade(concrete, 0.6f));
            SceneryArt.Capsule(c, cx + 70, h + 12, cx + 120, h + 14, 3f, PlaceholderArt.Shade(concrete, 0.6f));
            c.FillRect(cx + 104, h + 4, 40, 12, new Color32(60, 60, 66, 255));
            c.FillRect(cx + 108, h + 2, 32, 4, lamp);
            // Placa com o nome da rua e o transformador (gambiarra de fios).
            c.FillRect(cx - 20, h - 90, 26, 30, new Color32(70, 72, 78, 255));
            c.FillRect(cx - 18, h - 88, 22, 26, new Color32(92, 96, 104, 255));
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>
        /// Fios entre dois postes, com a barriga caindo no meio (ladrilho do tamanho do vão).
        /// Pivô embaixo à esquerda (na altura do topo do poste menos a barriga).
        /// </summary>
        public static PixelCanvas DrawWires(float spanM, Color32 wire, int seed)
        {
            int w = SceneryArt.Px(spanM);
            int h = SceneryArt.Px(1.3f);
            var c = new PixelCanvas(w, h);
            var dice = new SceneryArt.Dice(seed);
            int wires = 4;
            for (int i = 0; i < wires; i++)
            {
                float top = h - 6 - i * 12;
                float sag = dice.Range(40f, 70f);
                int prev = -1;
                for (int x = 0; x < w; x++)
                {
                    float t = x / (float)w;
                    int y = Mathf.RoundToInt(top - sag * 4f * t * (1f - t));
                    if (prev >= 0 && Mathf.Abs(prev - y) > 1) c.FillRect(x, Mathf.Min(prev, y), 1, Mathf.Abs(prev - y), wire);
                    c.SetPixel(x, y, wire);
                    c.SetPixel(x, y + 1, wire);
                    prev = y;
                }
            }

            // Tênis pendurado no fio (clássico).
            if (dice.Chance(0.6f))
            {
                int sx = dice.Range(w / 4, w * 3 / 4);
                float t = sx / (float)w;
                int y = Mathf.RoundToInt(h - 6 - 55f * 4f * t * (1f - t));
                c.FillRect(sx, y - 20, 1, 20, wire);
                c.FillRect(sx - 6, y - 30, 12, 9, new Color32(220, 220, 214, 255));
                c.FillRect(sx - 6, y - 32, 12, 3, new Color32(200, 40, 44, 255));
            }

            return c;
        }

        /// <summary>Poste de madeira/concreto de fiação com transformador. Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawUtilityPole(float heightM, Color32 concrete)
        {
            int h = SceneryArt.Px(heightM);
            var c = new PixelCanvas(90, h + 10);
            int cx = 45;
            c.FillRect(cx - 6, 0, 12, h, concrete);
            c.FillRect(cx + 2, 0, 4, h, PlaceholderArt.Shade(concrete, 0.75f));
            // Cruzetas.
            for (int i = 0; i < 2; i++)
            {
                int y = h - 10 - i * 30;
                c.FillRect(cx - 36, y, 72, 6, new Color32(110, 84, 60, 255));
                for (int k = -1; k <= 1; k++) c.FillRect(cx + k * 30 - 2, y + 6, 4, 6, new Color32(220, 220, 214, 255));
            }

            // Transformador.
            c.FillRect(cx + 8, h - 120, 26, 40, new Color32(110, 116, 120, 255));
            c.FillRect(cx + 10, h - 116, 6, 32, new Color32(90, 96, 100, 255));
            // Cartazes colados no poste.
            c.FillRect(cx - 6, 110, 12, 16, new Color32(250, 214, 40, 255));
            c.FillRect(cx - 6, 140, 12, 12, White);
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        // ================================================================ estruturas

        /// <summary>Torre de cronometragem (cabine envidraçada no alto). Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawTimingTower(Color32 body, Color32 trim, string label)
        {
            int w = SceneryArt.Px(4.2f);
            int h = SceneryArt.Px(4.2f);
            var c = new PixelCanvas(w, h);
            int cabinY = SceneryArt.Px(2.0f);
            int cabinH = SceneryArt.Px(1.45f);
            // Pilares e escada.
            c.FillRect(30, 0, 22, cabinY, PlaceholderArt.Shade(body, 0.85f));
            c.FillRect(w - 52, 0, 22, cabinY, PlaceholderArt.Shade(body, 0.85f));
            for (int y = 0; y < cabinY; y += 22) SceneryArt.Capsule(c, 60, y, w - 60, y + 22, 1.5f, Steel);
            c.FillRect(52, SceneryArt.Px(1.0f), w - 104, 10, PlaceholderArt.Shade(body, 0.7f));
            // Cabine.
            c.FillRect(10, cabinY, w - 20, cabinH, body);
            c.FillRect(24, cabinY + 26, w - 48, cabinH - 46, Glass);
            for (int x = 24; x < w - 24; x += 60) c.FillRect(x, cabinY + 26, 6, cabinH - 46, PlaceholderArt.Shade(body, 0.8f));
            c.FillRect(30, cabinY + cabinH - 40, 30, 10, new Color32(120, 150, 176, 255));
            // Gente lá dentro (silhueta).
            c.FillCircle(110, cabinY + 70, 9f, new Color32(30, 36, 46, 255));
            c.FillRect(100, cabinY + 26, 20, 40, new Color32(30, 36, 46, 255));
            c.FillCircle(w - 140, cabinY + 66, 9f, new Color32(30, 36, 46, 255));
            c.FillRect(w - 150, cabinY + 26, 20, 36, new Color32(30, 36, 46, 255));
            // Telhado e placa.
            c.FillRect(0, cabinY + cabinH, w, 16, trim);
            c.FillRect(0, cabinY + cabinH + 16, w, 6, PlaceholderArt.Shade(trim, 0.7f));
            c.FillRect(30, cabinY + 4, w - 60, 20, trim);
            PixelFont.DrawCentered(c, label, w / 2, cabinY + 7, White, 2);
            // Antena e sirene.
            c.FillRect(w - 40, cabinY + cabinH + 22, 4, 40, Steel);
            c.FillRect(30, cabinY + cabinH + 22, 18, 12, new Color32(250, 140, 20, 255));
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>
        /// Moldura do placar da chegada (os números são sprites à parte): dois lados, o tempo em
        /// segundos (SEG) e a velocidade (KM/H), cada letreiro centrado em cima da sua coluna.
        /// Pivô embaixo no meio.
        /// </summary>
        public static PixelCanvas DrawScoreboard(Color32 frame, string timeLabel, string speedLabel)
        {
            int w = SceneryArt.Px(5.2f);
            int h = SceneryArt.Px(3.3f);
            var c = new PixelCanvas(w, h);
            int boardY = SceneryArt.Px(1.1f);
            c.FillRect(w / 2 - 70, 0, 18, boardY, Steel);
            c.FillRect(w / 2 + 52, 0, 18, boardY, Steel);
            c.FillRect(0, boardY, w, h - boardY, frame);
            c.FillRect(10, boardY + 10, w - 20, h - boardY - 52, new Color32(16, 16, 20, 255));
            c.FillRect(0, h - 40, w, 40, PlaceholderArt.Shade(frame, 1.1f));
            int half = (w - 20) / 2;
            PixelFont.DrawCentered(c, timeLabel, 10 + half / 2, h - 32, White, 2);
            PixelFont.DrawCentered(c, speedLabel, 10 + half + half / 2, h - 32, White, 2);
            // Divisória entre as duas pistas.
            c.FillRect(w / 2 - 2, boardY + 10, 4, h - boardY - 52, PlaceholderArt.Shade(frame, 0.8f));
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Um dígito de LED do placar (0-9, '.' = 10, vazio = 11). Pivô embaixo à esquerda.</summary>
        public static PixelCanvas DrawLedDigit(int digit, Color32 on)
        {
            var c = new PixelCanvas(24, 36);
            var off = new Color32(40, 30, 26, 255);
            if (digit == 10)
            {
                c.FillRect(8, 0, 6, 6, on);
                return c;
            }

            // LED apagado: o 8 fantasma dos placares de verdade, e o dígito aceso por cima.
            var glyph = new PixelCanvas(5, 7);
            PixelFont.Draw(glyph, "8", 0, 0, off);
            if (digit >= 0 && digit <= 9) PixelFont.Draw(glyph, digit.ToString(), 0, 0, on);
            for (int y = 0; y < 7; y++)
            {
                for (int x = 0; x < 5; x++)
                {
                    Color32 p = glyph.Pixels[y * 5 + x];
                    if (p.a != 0) c.FillRect(x * 5, y * 5, 4, 4, p);
                }
            }

            return c;
        }

        /// <summary>Placa de patrocinador na mureta (inventado). Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawSponsorBoard(string text, Color32 background, Color32 ink, Color32 accent, float widthM,
            int style)
        {
            int w = SceneryArt.Px(widthM);
            int h = SceneryArt.Px(0.62f);
            var c = new PixelCanvas(w, h);
            c.FillRect(0, 0, w, h, background);
            switch (style % 4)
            {
                case 0:
                    c.FillRect(0, 0, w, 8, accent);
                    c.FillRect(0, h - 8, w, 8, accent);
                    break;
                case 1:
                    c.FillPolygon(accent, 0, 0, 70, 0, 40, h, 0, h);
                    c.FillPolygon(accent, w - 40, 0, w, 0, w, h, w - 70, h);
                    break;
                case 2:
                    for (int x = 0; x < w; x += 36) c.FillPolygon(accent, x, 0, x + 14, 0, x + 6, 10, x - 8, 10);
                    c.FillRect(0, 0, w, 10, PlaceholderArt.Shade(background, 0.8f));
                    for (int x = 0; x < w; x += 24) c.FillRect(x, 0, 12, 10, accent);
                    break;
                default:
                    c.FillCircle(36, h * 0.5f, 22f, accent);
                    c.FillCircle(36, h * 0.5f, 12f, background);
                    break;
            }

            int scale = PixelFont.Measure(text, 4) < w - 90 ? 4 : PixelFont.Measure(text, 3) < w - 70 ? 3 : 2;
            int offset = style % 4 == 3 ? 28 : 0;
            PixelFont.DrawCentered(c, text, w / 2 + offset, (h - 7 * scale) / 2, ink, scale);
            // Parafusos e brilho.
            for (int x = 6; x < w; x += w - 14)
            {
                c.FillRect(x, 4, 3, 3, PlaceholderArt.Shade(background, 0.6f));
                c.FillRect(x, h - 7, 3, 3, PlaceholderArt.Shade(background, 0.6f));
            }

            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Bandeira num mastro (3 quadros de vento). Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawFlagPole(Color32 a, Color32 b, bool checker, int frame, float heightM)
        {
            int h = SceneryArt.Px(heightM);
            var c = new PixelCanvas(150, h + 10);
            int poleX = 20;
            c.FillRect(poleX - 2, 0, 5, h, new Color32(210, 210, 206, 255));
            c.FillCircle(poleX, h + 2, 4f, new Color32(230, 200, 60, 255));
            int fw = 110;
            int fh = 66;
            for (int x = 0; x < fw; x++)
            {
                float t = x / (float)fw;
                float phase = t * Mathf.PI * 2.4f - frame * 2.1f;
                int wave = Mathf.RoundToInt(Mathf.Sin(phase) * 7f * t);
                float shade = 0.9f + 0.14f * Mathf.Cos(phase);
                int droop = Mathf.RoundToInt(t * 8f);
                for (int y = 0; y < fh - droop / 2; y++)
                {
                    Color32 color = checker ? (((x / 14) + (y / 14)) % 2 == 0 ? a : b) : (y < fh / 2 ? a : b);
                    c.SetPixel(poleX + 3 + x, h - fh + y + wave - droop, PlaceholderArt.Shade(color, shade));
                }
            }

            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Placa de distância ("100", "201", "402"), a 96 px/m. Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawDistanceSign(int number)
        {
            var c = new PixelCanvas(130, 186);
            c.FillRect(56, 0, 14, 110, Steel);
            c.FillRect(64, 0, 4, 110, PlaceholderArt.Shade(Steel, 0.7f));
            c.FillRect(4, 104, 122, 78, White);
            c.FillRect(4, 104, 122, 10, new Color32(204, 40, 40, 255));
            c.FillRect(4, 172, 122, 10, new Color32(204, 40, 40, 255));
            string text = number.ToString();
            PixelFont.DrawCentered(c, text, 65, 125, Ink, 5);
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Faixa de chegada pendurada entre os postes (quadriculada, com "CHEGADA").</summary>
        public static PixelCanvas DrawFinishBanner()
        {
            int w = SceneryArt.Px(2.6f);
            int h = SceneryArt.Px(0.7f);
            var c = new PixelCanvas(w, h);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    c.Pixels[y * w + x] = ((x / 16) + (y / 16)) % 2 == 0 ? White : Ink;
            c.FillRect(30, h / 2 - 16, w - 60, 32, new Color32(200, 30, 36, 255));
            PixelFont.DrawCentered(c, "CHEGADA", w / 2, h / 2 - 7, White, 2);
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>
        /// Pinheirinho (poste e caixa das luzes) a 96 px/m: mesmas medidas do antigo de 24 px/m, só
        /// que 4 vezes mais detalhado. Pivô embaixo no meio; as lâmpadas são sprites à parte.
        /// </summary>
        public static PixelCanvas DrawChristmasTree()
        {
            var c = new PixelCanvas(120, 320);
            var pole = new Color32(120, 122, 130, 255);
            var box = new Color32(26, 26, 32, 255);
            c.FillRect(52, 0, 16, 136, pole);
            c.FillRect(62, 0, 4, 136, PlaceholderArt.Shade(pole, 0.7f));
            c.FillRect(36, 0, 48, 12, PlaceholderArt.Shade(pole, 0.75f));
            c.FillRect(30, 8, 60, 6, PlaceholderArt.Shade(pole, 0.6f));
            // Caixa das luzes, com a divisória no meio e a placa "PISTA ESQ / DIR".
            c.FillRect(8, 120, 104, 192, box);
            c.FillRect(56, 120, 8, 192, new Color32(50, 50, 58, 255));
            c.FillRect(8, 300, 104, 12, new Color32(250, 210, 30, 255));
            c.FillRect(8, 120, 104, 6, new Color32(50, 50, 58, 255));
            // Viseiras em cima de cada lâmpada.
            float[] rows = { 296f, 274f, 244f, 214f, 184f, 154f, 132f };
            foreach (float row in rows)
            {
                int y = Mathf.RoundToInt(row) + 12;
                c.FillRect(12, y, 40, 3, new Color32(54, 54, 62, 255));
                c.FillRect(68, y, 40, 3, new Color32(54, 54, 62, 255));
            }

            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Lâmpada branca (a cor vem do SpriteRenderer), 32 px.</summary>
        public static PixelCanvas DrawBulb()
        {
            var c = new PixelCanvas(32, 32);
            c.FillCircle(16f, 16f, 14.5f, new Color32(255, 255, 255, 255));
            c.FillCircle(12f, 20f, 4f, new Color32(255, 255, 255, 255));
            return c;
        }

        // ================================================================ veículos

        /// <summary>Furgão (ambulância ou resgate) de lado, virado para a esquerda. Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawRescueVan(Color32 body, Color32 stripe, string label, bool beaconOn)
        {
            int w = SceneryArt.Px(5.4f);
            int h = SceneryArt.Px(2.7f);
            var c = new PixelCanvas(w, h);
            int ground = 0;
            int wheelR = 34;
            int bodyBottom = ground + 30;
            c.FillPolygon(body, 10, bodyBottom, w - 10, bodyBottom, w - 10, h - 34, 150, h - 34, 110, h - 90, 30, h - 120,
                10, h - 130);
            c.FillPolygon(Glass, 40, h - 128, 112, h - 98, 144, h - 46, 40, h - 46);
            c.FillRect(160, h - 100, 70, 50, Glass);
            c.FillRect(10, bodyBottom + 60, w - 20, 22, stripe);
            PixelFont.DrawCentered(c, label, w / 2 + 70, bodyBottom + 64, White, 2);
            // Cruz/estrela de resgate.
            c.FillRect(w - 150, h - 110, 50, 16, stripe);
            c.FillRect(w - 133, h - 127, 16, 50, stripe);
            // Giroflex.
            c.FillRect(170, h - 34, 90, 18, beaconOn ? new Color32(255, 50, 40, 255) : new Color32(140, 30, 30, 255));
            c.FillRect(260, h - 34, 90, 18, beaconOn ? new Color32(70, 120, 255, 255) : new Color32(40, 50, 120, 255));
            // Rodas.
            DrawWheel(c, 100, wheelR, wheelR);
            DrawWheel(c, w - 110, wheelR, wheelR);
            c.FillRect(4, bodyBottom + 10, 20, 12, new Color32(250, 220, 140, 255));
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Caminhão de bombeiro curto, virado para a esquerda. Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawFireTruck()
        {
            int w = SceneryArt.Px(6.6f);
            int h = SceneryArt.Px(3.0f);
            var c = new PixelCanvas(w, h);
            var red = new Color32(200, 28, 30, 255);
            int bodyBottom = 36;
            c.FillPolygon(red, 10, bodyBottom, w - 10, bodyBottom, w - 10, h - 70, 200, h - 70, 190, h - 24, 20, h - 24,
                10, h - 60);
            c.FillRect(30, h - 110, 150, 70, Glass);
            c.FillRect(100, h - 110, 6, 70, red);
            // Compartimentos e escada.
            for (int x = 220; x < w - 30; x += 110)
            {
                c.FillRect(x, bodyBottom + 20, 100, h - bodyBottom - 110, PlaceholderArt.Shade(red, 0.85f));
                c.FillRect(x + 4, bodyBottom + 24, 4, h - bodyBottom - 118, PlaceholderArt.Shade(red, 1.2f));
            }

            c.FillRect(10, bodyBottom + 6, w - 20, 10, new Color32(240, 210, 40, 255));
            c.FillRect(220, h - 60, w - 260, 10, Steel);
            for (int x = 230; x < w - 40; x += 30) c.FillRect(x, h - 64, 4, 18, Steel);
            c.FillRect(220, h - 50, w - 260, 6, Steel);
            c.FillRect(40, h - 24, 120, 14, new Color32(255, 50, 40, 255));
            DrawWheel(c, 110, 36, 36);
            DrawWheel(c, w - 170, 36, 36);
            DrawWheel(c, w - 96, 36, 36);
            PixelFont.DrawCentered(c, "BOMBEIROS", w / 2 + 80, h / 2 - 10, White, 2);
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Picape/guincho de apoio, virada para a esquerda. Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawPickup(Color32 paint, bool tow, bool headlightOn)
        {
            int w = SceneryArt.Px(5.0f);
            int h = SceneryArt.Px(2.4f);
            var c = new PixelCanvas(w, h);
            int bodyBottom = 30;
            int cabinTop = SceneryArt.Px(1.75f);
            c.FillPolygon(paint, 8, bodyBottom, w - 8, bodyBottom, w - 8, SceneryArt.Px(1.0f), 230, SceneryArt.Px(1.0f),
                210, cabinTop, 120, cabinTop, 90, SceneryArt.Px(1.05f), 8, SceneryArt.Px(0.98f));
            c.FillPolygon(Glass, 120, cabinTop - 8, 202, cabinTop - 8, 220, SceneryArt.Px(1.06f), 100, SceneryArt.Px(1.06f));
            c.FillRect(158, SceneryArt.Px(1.06f), 6, cabinTop - SceneryArt.Px(1.06f) - 8, paint);
            c.FillRect(8, bodyBottom + 30, w - 16, 4, PlaceholderArt.Shade(paint, 0.7f));
            // Para-choque e farol.
            c.FillRect(0, bodyBottom, 24, 18, Steel);
            c.FillRect(4, SceneryArt.Px(0.78f), 14, 12, headlightOn ? new Color32(255, 250, 220, 255) : new Color32(220, 220, 200, 255));
            c.FillRect(w - 14, SceneryArt.Px(0.8f), 8, 14, new Color32(200, 30, 30, 255));
            if (tow)
            {
                // Lança do guincho.
                SceneryArt.Capsule(c, w - 160, SceneryArt.Px(1.0f), w - 40, SceneryArt.Px(1.9f), 5f, new Color32(240, 180, 20, 255));
                SceneryArt.Capsule(c, w - 40, SceneryArt.Px(1.9f), w - 20, SceneryArt.Px(1.2f), 1.5f, Ink);
                c.FillRect(w - 26, SceneryArt.Px(1.1f), 12, 12, Ink);
                c.FillRect(170, cabinTop, 40, 10, new Color32(250, 140, 20, 255));
            }

            DrawWheel(c, 80, 33, 33);
            DrawWheel(c, w - 90, 33, 33);
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        private static void DrawWheel(PixelCanvas c, int cx, int cy, int r)
        {
            c.FillCircle(cx, cy, r, Tire);
            c.FillCircle(cx, cy, r * 0.55f, new Color32(170, 172, 178, 255));
            c.FillCircle(cx, cy, r * 0.22f, new Color32(90, 92, 100, 255));
        }

        // ================================================================ pequenos

        public static PixelCanvas DrawTireStack(int count, Color32 paint)
        {
            var c = new PixelCanvas(96, count * 24 + 8);
            for (int i = 0; i < count; i++)
            {
                int y = i * 24;
                c.FillRect(6, y, 84, 24, Tire);
                c.FillRect(6, y + 20, 84, 4, PlaceholderArt.Shade(Tire, 1.6f));
                if (i % 2 == 0) c.FillRect(6, y + 8, 84, 8, paint);
            }

            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        public static PixelCanvas DrawCone()
        {
            var c = new PixelCanvas(40, 64);
            var orange = new Color32(250, 110, 20, 255);
            c.FillRect(2, 0, 36, 6, orange);
            c.FillPolygon(orange, 8, 6, 32, 6, 22, 60, 18, 60);
            c.FillPolygon(White, 12, 22, 28, 22, 26, 34, 14, 34);
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        public static PixelCanvas DrawBarrel(Color32 paint)
        {
            var c = new PixelCanvas(60, 90);
            c.FillRect(4, 0, 52, 86, paint);
            c.FillRect(4, 18, 52, 4, PlaceholderArt.Shade(paint, 0.7f));
            c.FillRect(4, 62, 52, 4, PlaceholderArt.Shade(paint, 0.7f));
            c.FillRect(40, 0, 10, 86, PlaceholderArt.Shade(paint, 0.82f));
            c.FillRect(12, 0, 6, 86, PlaceholderArt.Shade(paint, 1.15f));
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        public static PixelCanvas DrawExtinguisher()
        {
            var c = new PixelCanvas(30, 64);
            var red = new Color32(210, 30, 30, 255);
            c.FillRect(6, 0, 18, 48, red);
            c.FillRect(9, 4, 4, 40, PlaceholderArt.Shade(red, 1.3f));
            c.FillRect(10, 48, 10, 6, Ink);
            c.FillRect(12, 54, 14, 4, Ink);
            c.FillRect(2, 30, 4, 22, Ink);
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>
        /// Tenda de lona (barraca de comida ou de equipe) com placa. Pivô embaixo no meio.
        /// <paramref name="size"/> menor que 1 desenha a tenda lá no fundo, na escala da plateia.
        /// </summary>
        public static PixelCanvas DrawTent(Color32 canvas, Color32 stripe, string sign, bool counter, bool lit, float size = 1f)
        {
            bool small = size < 0.75f;
            int S(float v) => Mathf.Max(1, Mathf.RoundToInt(v * size));
            int w = SceneryArt.Px(3.4f * size);
            int h = SceneryArt.Px(2.9f * size);
            var c = new PixelCanvas(w, h);
            int roofY = SceneryArt.Px(2.1f * size);
            int scallop = S(40f);
            int flap = S(22f);
            int leg = S(10f);
            int legW = Mathf.Max(3, S(8f));
            int inset = S(18f);
            // Pés.
            c.FillRect(leg, 0, legW, roofY, Steel);
            c.FillRect(w - leg - legW, 0, legW, roofY, Steel);
            // Fundo da tenda na sombra.
            c.FillRect(inset, 0, w - inset * 2, roofY, PlaceholderArt.Shade(canvas, 0.45f));
            // Lona com abas.
            c.FillPolygon(canvas, 0, roofY, w, roofY, w - scallop, h - S(6f), scallop, h - S(6f));
            c.FillRect(0, roofY - flap, w, flap, new Color32(0, 0, 0, 0));
            for (int x = 0; x < w; x += scallop)
            {
                Color32 col = (x / scallop) % 2 == 0 ? canvas : stripe;
                for (int px = 0; px < scallop && x + px < w; px++)
                {
                    float d = (px - scallop * 0.5f) / (scallop * 0.5f);
                    int bottom = Mathf.RoundToInt(roofY - flap * 0.8f + flap * 0.64f * (1f - d * d));
                    c.FillRect(x + px, bottom, 1, roofY - bottom + 2, col);
                }
            }

            if (counter)
            {
                int top = SceneryArt.Px(0.95f * size);
                c.FillRect(inset, 0, w - inset * 2, top, new Color32(200, 190, 170, 255));
                c.FillRect(inset, top, w - inset * 2, S(6f), PlaceholderArt.Shade(new Color32(200, 190, 170, 255), 1.15f));
            }

            if (!string.IsNullOrEmpty(sign))
            {
                int scale = small ? 1 : 2;
                int sw = PixelFont.Measure(sign, scale) + (small ? 6 : 20);
                int boxH = small ? 11 : 28;
                int sx = (w - sw) / 2;
                int top = h - S(6f) - (small ? 2 : 4);
                c.FillRect(sx, top - boxH, sw, boxH, White);
                PixelFont.DrawCentered(c, sign, w / 2, top - boxH + (small ? 2 : 4), new Color32(200, 30, 36, 255), scale);
            }

            if (lit)
            {
                // Lâmpada pendurada.
                c.FillRect(w / 2 - 1, roofY - S(40f), 2, S(20f), Ink);
                c.FillCircle(w / 2, roofY - S(44f), S(6f), new Color32(255, 230, 150, 255));
            }

            SceneryArt.OutlineAll(c, small ? 1 : 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Caixa de som de paredão, na carroceria. Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawSpeakerWall()
        {
            var c = new PixelCanvas(SceneryArt.Px(1.6f), SceneryArt.Px(1.2f));
            c.FillRect(0, 0, c.Width, c.Height, new Color32(30, 30, 34, 255));
            for (int i = 0; i < 4; i++)
            {
                int cx = 38 + (i % 2) * 78;
                int cy = 30 + (i / 2) * 54;
                c.FillCircle(cx, cy, 24f, new Color32(60, 60, 66, 255));
                c.FillCircle(cx, cy, 10f, new Color32(20, 20, 22, 255));
            }

            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        // ================================================================ construções

        /// <summary>
        /// Fachadas de loja e casa de periferia com portas de aço, pichação, bar aceso (noite).
        /// Ladrilho de 24 m, 4,2 m de altura. <paramref name="lit"/> pinta luzes por cima.
        /// </summary>
        public static PixelCanvas DrawStorefronts(int seed, Color32 light, bool night)
        {
            int width = SceneryArt.Px(24f);
            int height = SceneryArt.Px(4.4f);
            var c = new PixelCanvas(width, height);
            var dice = new SceneryArt.Dice(seed);
            Color32[] walls =
            {
                new Color32(196, 180, 150, 255), new Color32(170, 186, 170, 255), new Color32(210, 160, 120, 255),
                new Color32(150, 160, 180, 255), new Color32(200, 196, 186, 255), new Color32(180, 120, 110, 255)
            };
            string[] shops = { "BAR DO ZÉ", "LAVA-RÁPIDO", "BORRACHARIA", "PADARIA", "AUTO PEÇAS", "ADEGA", "OFICINA" };
            int x = 0;
            int index = 0;
            var lamps = new System.Collections.Generic.List<int>();
            while (x < width)
            {
                int w = SceneryArt.Px(dice.Range(4.2f, 6.4f));
                if (x + w > width) w = width - x;
                int h = SceneryArt.Px(dice.Range(2.9f, 4.3f));
                Color32 wall = walls[dice.Range(0, walls.Length)];
                for (int y = 0; y < h; y++)
                {
                    for (int px = 0; px < w; px++)
                    {
                        Color32 color = PlaceholderArt.Shade(wall, 0.9f + SceneryArt.Grain(x + px, y, 89) / 255f * 0.1f);
                        // Reboco descascado mostrando o tijolo.
                        if (PlaceholderArt.Hash((x + px) / 9, y / 7 + index) > 246)
                            color = new Color32(170, 90, 60, 255);
                        c.SetPixel(x + px, y, color);
                    }
                }

                // Laje/platibanda.
                c.FillRect(x, h - 10, w, 10, PlaceholderArt.Shade(wall, 0.8f));
                // Porta de aço de enrolar.
                int doorW = Mathf.Min(w - 40, SceneryArt.Px(3f));
                int doorX = x + 20;
                int doorH = SceneryArt.Px(2.3f);
                bool open = night && dice.Chance(0.35f);
                if (open)
                {
                    c.FillRect(doorX, 0, doorW, doorH, new Color32(255, 214, 140, 255));
                    c.FillRect(doorX + 6, 0, doorW - 12, SceneryArt.Px(0.95f), new Color32(120, 80, 50, 255));
                    c.FillRect(doorX, doorH - 18, doorW, 18, new Color32(120, 120, 126, 255));
                    lamps.Add(doorX + doorW / 2);
                }
                else
                {
                    for (int y = 0; y < doorH; y++)
                    {
                        Color32 color = y % 8 < 2 ? new Color32(100, 104, 110, 255) : new Color32(140, 144, 150, 255);
                        c.FillRect(doorX, y, doorW, 1, color);
                    }
                }

                // Placa da loja.
                string shop = shops[(index + seed) % shops.Length];
                int signW = Mathf.Min(doorW, PixelFont.Measure(shop, 2) + 24);
                Color32 signColor = dice.Pick(new[] { new Color32(200, 30, 36, 255), new Color32(30, 80, 170, 255),
                    new Color32(250, 214, 40, 255), new Color32(30, 140, 70, 255) });
                int signY = doorH + 12;
                c.FillRect(doorX, signY, signW, 30, signColor);
                Color32 signInk = signColor.r > 240 && signColor.g > 200 ? Ink : White;
                PixelFont.DrawCentered(c, shop, doorX + signW / 2, signY + 8, signInk, 2);
                // Janela em cima (sobrado) ou caixa d'água.
                if (h > SceneryArt.Px(3.6f))
                {
                    int wx = x + w - 120;
                    c.FillRect(wx, doorH + 60, 90, 70, night && dice.Chance(0.5f) ? new Color32(250, 214, 140, 255) : Glass);
                    c.FillRect(wx, doorH + 60, 90, 6, PlaceholderArt.Shade(wall, 0.7f));
                    c.FillRect(wx + 43, doorH + 60, 4, 70, PlaceholderArt.Shade(wall, 0.7f));
                }
                else
                {
                    c.FillRect(x + w - 90, h, 60, 40, new Color32(70, 110, 170, 255));
                    c.FillRect(x + w - 94, h + 38, 68, 6, new Color32(60, 96, 150, 255));
                }

                DrawGraffiti(c, ref dice, x + 10, 40, w - 20, doorH - 50);
                c.FillRect(x + w - 4, 0, 4, h, PlaceholderArt.Shade(wall, 0.7f));
                x += w;
                index++;
            }

            if (night)
            {
                SceneryArt.Tint(c, light);
                foreach (int lx in lamps)
                {
                    // Luz saindo da porta aberta.
                    for (int y = 0; y < SceneryArt.Px(2.2f); y++)
                        for (int px = -80; px < 80; px++)
                            if (Mathf.Abs(px) < 60 + y / 4) c.Blend(lx + px, y, new Color32(255, 210, 130, 26));
                }
            }

            return c;
        }

        private static void DrawGraffiti(PixelCanvas c, ref SceneryArt.Dice dice, int x, int y, int w, int h)
        {
            Color32[] inks =
            {
                new Color32(30, 30, 36, 255), new Color32(30, 30, 36, 255), new Color32(200, 30, 60, 255),
                new Color32(40, 90, 200, 255), new Color32(240, 240, 240, 255)
            };
            int tags = dice.Range(1, 4);
            for (int t = 0; t < tags; t++)
            {
                Color32 ink = dice.Pick(inks);
                int tx = x + dice.Range(0, Mathf.Max(1, w - 120));
                int ty = y + dice.Range(0, Mathf.Max(1, h - 50));
                // Letras retas e compridas (estilo pixo): traços verticais com pontas.
                int letters = dice.Range(4, 8);
                for (int l = 0; l < letters; l++)
                {
                    int lx = tx + l * 14;
                    int lh = dice.Range(26, 44);
                    c.FillRect(lx, ty, 3, lh, ink);
                    if (dice.Chance(0.5f)) c.FillRect(lx, ty + lh - 3, 10, 3, ink);
                    if (dice.Chance(0.4f)) c.FillRect(lx + 7, ty, 3, lh / 2, ink);
                    if (dice.Chance(0.3f)) c.Line(lx, ty + lh, lx + 10, ty + lh - 12, ink);
                }

                c.FillRect(tx - 4, ty - 6, letters * 14 + 4, 2, ink);
            }
        }

        /// <summary>Hangar velho de teto curvo, com a porta aberta e escura. Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawHangar(Color32 metal, bool night, Color32 light)
        {
            int w = SceneryArt.Px(18f);
            int h = SceneryArt.Px(6f);
            var c = new PixelCanvas(w, h);
            for (int x = 0; x < w; x++)
            {
                float t = x / (float)w * 2f - 1f;
                int top = Mathf.RoundToInt(SceneryArt.Px(3.4f) + SceneryArt.Px(2.4f) * (1f - t * t));
                for (int y = 0; y < top; y++)
                {
                    Color32 color = PlaceholderArt.Shade(metal, 0.86f + ((x / 12) % 2) * 0.08f);
                    if (PlaceholderArt.Hash(x / 6, y / 6 + 3) > 240) color = new Color32(130, 80, 50, 255); // ferrugem
                    c.SetPixel(x, y, color);
                }
            }

            // Porta grande aberta, escura.
            int dw = SceneryArt.Px(10f);
            c.FillRect((w - dw) / 2, 0, dw, SceneryArt.Px(3.6f), new Color32(18, 18, 22, 255));
            for (int x = (w - dw) / 2; x < (w + dw) / 2; x += 70) c.FillRect(x, 0, 4, SceneryArt.Px(3.6f), new Color32(40, 40, 46, 255));
            // Painéis faltando no teto.
            for (int i = 0; i < 4; i++) c.FillRect(w / 5 + i * 230, SceneryArt.Px(4.4f) + (i % 2) * 40, 50, 30, new Color32(0, 0, 0, 0));
            PixelFont.DrawCentered(c, "HANGAR 2", w / 2, SceneryArt.Px(3.9f), PlaceholderArt.Shade(White, 0.8f), 4);
            if (night) SceneryArt.Tint(c, light);
            return c;
        }

        /// <summary>Torre de controle abandonada. Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawControlTower(Color32 concrete, bool night, Color32 light)
        {
            int w = SceneryArt.Px(3.2f);
            int h = SceneryArt.Px(9f);
            var c = new PixelCanvas(w, h);
            int cx = w / 2;
            c.FillRect(cx - 50, 0, 100, SceneryArt.Px(7f), concrete);
            c.FillRect(cx + 30, 0, 20, SceneryArt.Px(7f), PlaceholderArt.Shade(concrete, 0.8f));
            for (int y = 60; y < SceneryArt.Px(6.6f); y += 90) c.FillRect(cx - 20, y, 30, 40, new Color32(30, 34, 40, 255));
            c.FillRect(cx - 140, SceneryArt.Px(7f), 280, 14, PlaceholderArt.Shade(concrete, 0.7f));
            c.FillPolygon(Glass, cx - 130, SceneryArt.Px(7f) + 14, cx + 130, SceneryArt.Px(7f) + 14, cx + 110,
                SceneryArt.Px(8.3f), cx - 110, SceneryArt.Px(8.3f));
            // Vidros quebrados.
            c.FillPolygon(new Color32(20, 22, 28, 255), cx - 60, SceneryArt.Px(7f) + 14, cx - 10, SceneryArt.Px(7f) + 14,
                cx - 30, SceneryArt.Px(7.8f));
            c.FillRect(cx - 120, SceneryArt.Px(8.3f), 240, 16, PlaceholderArt.Shade(concrete, 0.7f));
            c.FillRect(cx - 2, SceneryArt.Px(8.3f) + 16, 4, 50, Steel);
            if (night)
            {
                SceneryArt.Tint(c, light);
                c.FillCircle(cx, SceneryArt.Px(8.3f) + 68, 4f, new Color32(255, 60, 50, 255));
            }

            return c;
        }

        /// <summary>Torre de iluminação com gerador (de aluguel). Pivô embaixo no meio.</summary>
        public static PixelCanvas DrawLightTower(Color32 paint, Color32 lamp, float heightM = 7.4f)
        {
            int w = SceneryArt.Px(2.4f);
            int h = SceneryArt.Px(heightM);
            var c = new PixelCanvas(w, h);
            int cx = w / 2;
            // Carreta do gerador.
            c.FillRect(cx - 100, 24, 200, 90, paint);
            c.FillRect(cx - 100, 90, 200, 6, PlaceholderArt.Shade(paint, 0.7f));
            for (int x = cx - 90; x < cx + 90; x += 16) c.FillRect(x, 40, 8, 40, PlaceholderArt.Shade(paint, 0.75f));
            DrawWheel(c, cx - 50, 24, 24);
            DrawWheel(c, cx + 50, 24, 24);
            // Mastro e refletores.
            c.FillRect(cx - 6, 114, 12, h - 180, Steel);
            int top = h - 66;
            c.FillRect(cx - 80, top, 160, 8, Steel);
            for (int i = 0; i < 4; i++)
            {
                int lx = cx - 76 + i * 38;
                c.FillRect(lx, top + 8, 34, 26, new Color32(60, 62, 70, 255));
                c.FillRect(lx + 4, top + 12, 26, 18, lamp);
            }

            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }
    }
}
