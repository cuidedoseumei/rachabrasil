using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>De onde a câmera traseira está olhando, neste quadro.</summary>
    public struct RoadView
    {
        /// <summary>Linha do horizonte, em pixels a partir de baixo.</summary>
        public float horizonY;
        /// <summary>Distância focal em pixels (quanto menor, mais "grande angular").</summary>
        public float focalPx;
        public float cameraHeightM;
        public float cameraLateralM;
        /// <summary>Posição da câmera ao longo da pista (m).</summary>
        public float cameraAlongM;
        public float raceDistanceM;
        /// <summary>Onde termina a área de escape (m): dali em diante é caixa de brita.</summary>
        public float shutdownEndM;
        public bool noPrep;
        public bool night;
    }

    /// <summary>
    /// Desenha a pista em pseudo-3D para a visão traseira, pixel a pixel, numa tela de baixa
    /// resolução. Para cada pixel, traça uma reta saindo da câmera e vê onde ela bate: no asfalto,
    /// na mureta, na arquibancada ou no céu. Como a reta é sempre reta (é arrancada!), a conta é
    /// direta e barata.
    ///
    /// Não usa nada de cena: só pinta um <see cref="PixelCanvas"/>. Os carros, o pinheirinho e a
    /// fumaça são sprites colocados por cima pelo <c>RearViewRig</c>, com a mesma projeção
    /// (<see cref="Project"/>).
    /// </summary>
    public sealed class RearRoadRenderer
    {
        private static readonly Color32 White = new Color32(228, 228, 222, 255);
        private static readonly Color32 Black = new Color32(20, 20, 24, 255);
        private static readonly Color32 RubberColor = new Color32(36, 36, 40, 255);
        private static readonly Color32 Sand = new Color32(196, 172, 118, 255);
        private static readonly Color32 Wet = new Color32(22, 30, 44, 255);

        public PixelCanvas Canvas { get; private set; }

        public RearRoadRenderer(int width, int height)
        {
            Canvas = new PixelCanvas(width, height);
        }

        public void Resize(int width, int height)
        {
            if (Canvas.Width == width && Canvas.Height == height) return;
            Canvas = new PixelCanvas(width, height);
        }

        /// <summary>
        /// Projeta um ponto da pista na tela. Devolve falso se estiver atrás da câmera.
        /// <paramref name="pixelsPerMeter"/> é a escala naquele ponto: use para dimensionar o sprite.
        /// </summary>
        public static bool Project(RoadView view, int canvasWidth, float alongM, float lateralM, float heightM,
            out float x, out float y, out float pixelsPerMeter)
        {
            float z = alongM - view.cameraAlongM;
            if (z < 0.4f)
            {
                x = 0f;
                y = 0f;
                pixelsPerMeter = 0f;
                return false;
            }

            pixelsPerMeter = view.focalPx / z;
            x = canvasWidth * 0.5f + (lateralM - view.cameraLateralM) * pixelsPerMeter;
            y = view.horizonY - (view.cameraHeightM - heightM) * pixelsPerMeter;
            return true;
        }

        public void Render(RoadView view)
        {
            PixelCanvas canvas = Canvas;
            int width = canvas.Width;
            int height = canvas.Height;
            Color32[] pixels = canvas.Pixels;
            float cx = width * 0.5f;
            float f = view.focalPx;
            float camH = view.cameraHeightM;
            float camLat = view.cameraLateralM;
            Color32 haze = view.night ? new Color32(40, 36, 66, 255) : new Color32(190, 214, 230, 255);

            for (int y = 0; y < height; y++)
            {
                float dy = y + 0.5f - view.horizonY;
                int row = y * width;
                for (int x = 0; x < width; x++)
                {
                    float dx = x + 0.5f - cx;
                    Color32 color;

                    if (Mathf.Abs(dx) < 0.25f)
                    {
                        // Bem no ponto de fuga: asfalto abaixo do horizonte, céu acima.
                        color = dy < 0f
                            ? Ground(view, camLat, view.cameraAlongM + camH * f / -dy, camH * f / -dy, haze)
                            : Sky(view, x, dy);
                        pixels[row + x] = color;
                        continue;
                    }

                    float side = dx > 0f ? 1f : -1f;
                    float wallZ = (side * TrackLayout.WallLateralM - camLat) * f / dx;
                    float wallH = camH + dy * wallZ / f;

                    if (wallH < 0f)
                    {
                        // A reta bate no chão antes de chegar à mureta.
                        float groundZ = camH * f / -dy;
                        color = Ground(view, camLat + dx * groundZ / f, view.cameraAlongM + groundZ, groundZ, haze);
                    }
                    else if (wallH <= TrackLayout.WallHeightM)
                    {
                        color = Wall(view, view.cameraAlongM + wallZ, wallH, wallZ, haze);
                    }
                    else
                    {
                        float backZ = (side * TrackLayout.BackdropLateralM - camLat) * f / dx;
                        float backH = camH + dy * backZ / f;
                        if (backH < 0f)
                        {
                            float groundZ = camH * f / -dy;
                            color = Ground(view, camLat + dx * groundZ / f, view.cameraAlongM + groundZ, groundZ, haze);
                        }
                        else if (backZ < 1400f && backH <= BackdropTop(view, view.cameraAlongM + backZ))
                        {
                            color = Backdrop(view, view.cameraAlongM + backZ, backH, backZ, haze);
                        }
                        else
                        {
                            color = Sky(view, x, dy);
                        }
                    }

                    pixels[row + x] = color;
                }
            }
        }

        // ------------------------------------------------------------------ chão

        private static Color32 Ground(RoadView view, float lateral, float along, float z, Color32 haze)
        {
            float a = Mathf.Abs(lateral);
            bool band = (Mathf.FloorToInt(along / 4f) & 1) == 0;
            Color32 color;

            if (a <= TrackLayout.RoadHalfWidthM)
            {
                if (along > view.shutdownEndM)
                {
                    color = PlaceholderArt.Shade(Sand, band ? 1f : 0.90f);
                }
                else
                {
                    Color32 asphalt = view.noPrep ? new Color32(72, 70, 66, 255) : new Color32(62, 62, 68, 255);
                    color = PlaceholderArt.Shade(asphalt, band ? 1f : 0.90f);
                    float fromLane = Mathf.Abs(a - TrackLayout.LaneLateralM);

                    if (view.noPrep)
                    {
                        float dash = along / 8f - Mathf.Floor(along / 8f);
                        if (a < 0.10f && dash < 0.4f) color = new Color32(180, 150, 50, 255);
                        // Remendos no asfalto.
                        if (PlaceholderArt.Hash(Mathf.FloorToInt(along / 3f), Mathf.FloorToInt(lateral * 1.5f)) > 236)
                            color = PlaceholderArt.Shade(color, 0.80f);
                    }
                    else
                    {
                        float rubber = along < 90f ? 0.60f : 0.30f;
                        if (Mathf.Abs(fromLane - 0.72f) < 0.22f) color = PlaceholderArt.Mix(color, RubberColor, rubber);
                        if (a > TrackLayout.RoadHalfWidthM - 0.22f || a < 0.09f) color = White;
                    }

                    // Box de burnout molhado.
                    if (along > TrackLayout.WaterBoxStartM && along < TrackLayout.WaterBoxEndM && fromLane < 1.3f)
                        color = PlaceholderArt.Mix(color, Wet, 0.6f);

                    if (Mathf.Abs(along) < 0.2f) color = White;

                    float fromFinish = along - view.raceDistanceM;
                    if (Mathf.Abs(fromFinish) < 0.6f)
                    {
                        int check = Mathf.FloorToInt(lateral / 0.6f) + Mathf.FloorToInt((fromFinish + 0.6f) / 0.6f);
                        color = (check & 1) == 0 ? White : Black;
                    }
                }
            }
            else if (a <= TrackLayout.WallLateralM)
            {
                Color32 shoulder = view.noPrep ? new Color32(84, 72, 54, 255) : new Color32(124, 124, 120, 255);
                color = PlaceholderArt.Shade(shoulder, band ? 1f : 0.92f);
            }
            else
            {
                Color32 outside = view.noPrep ? new Color32(70, 62, 46, 255) : new Color32(58, 110, 52, 255);
                color = PlaceholderArt.Shade(outside, band ? 1f : 0.88f);
            }

            return Light(view, color, z, haze, 900f);
        }

        // ---------------------------------------------------------------- mureta

        private static Color32 Wall(RoadView view, float along, float h, float z, Color32 haze)
        {
            Color32 color;
            if (view.noPrep)
            {
                color = new Color32(92, 90, 86, 255);
                int tag = PlaceholderArt.Hash(Mathf.FloorToInt(along / 2.5f), Mathf.FloorToInt(h * 2.5f));
                if (tag > 228)
                    color = PlaceholderArt.Mix(color,
                        new Color32((byte)(90 + tag % 140), (byte)(60 + (tag * 7) % 150), (byte)(70 + (tag * 13) % 150), 255), 0.45f);
            }
            else
            {
                color = new Color32(156, 156, 152, 255);
                if (h > 0.70f)
                    color = (Mathf.FloorToInt(along / 2f) & 1) == 0 ? new Color32(204, 40, 40, 255) : White;
            }

            float joint = along / 4f - Mathf.Floor(along / 4f);
            if (joint < 0.03f) color = PlaceholderArt.Shade(color, 0.65f);
            if (h < 0.10f) color = PlaceholderArt.Shade(color, 0.70f);
            return Light(view, color, z, haze, 700f);
        }

        // ------------------------------------------------- arquibancada / árvores

        private static bool HasStands(RoadView view, float along)
        {
            return !view.noPrep && along > -60f && along < view.raceDistanceM + 40f;
        }

        private static float BackdropTop(RoadView view, float along)
        {
            if (HasStands(view, along)) return TrackLayout.BackdropHeightM;
            // Linha de árvores: altura irregular.
            int cell = Mathf.FloorToInt(along / 3f);
            return 3.2f + PlaceholderArt.Hash(cell, 9) / 255f * 2.6f;
        }

        private static Color32 Backdrop(RoadView view, float along, float h, float z, Color32 haze)
        {
            Color32 color;
            if (HasStands(view, along))
            {
                if (h > TrackLayout.BackdropHeightM - 0.9f)
                {
                    color = new Color32(170, 40, 40, 255); // cobertura
                }
                else if (h < 0.8f)
                {
                    color = new Color32(70, 72, 82, 255);
                }
                else
                {
                    int rowIndex = Mathf.FloorToInt(h * 2.2f);
                    int seat = Mathf.FloorToInt(along * 1.6f);
                    int person = PlaceholderArt.Hash(seat, rowIndex);
                    if (person > 70)
                    {
                        int tone = PlaceholderArt.Hash(seat + 17, rowIndex + 3);
                        color = new Color32((byte)(90 + tone % 150), (byte)(70 + (tone * 7) % 150), (byte)(70 + (tone * 13) % 150), 255);
                        color = PlaceholderArt.Mix(color, new Color32(110, 112, 122, 255), 0.35f);
                    }
                    else
                    {
                        color = new Color32(96, 100, 112, 255);
                    }
                }

                float pillar = along / 16f - Mathf.Floor(along / 16f);
                if (pillar < 0.02f) color = new Color32(50, 52, 60, 255);
            }
            else
            {
                color = view.night ? new Color32(18, 30, 26, 255) : new Color32(44, 84, 46, 255);
                int leaf = PlaceholderArt.Hash(Mathf.FloorToInt(along * 0.9f), Mathf.FloorToInt(h * 1.4f));
                color = PlaceholderArt.Shade(color, 0.80f + leaf / 255f * 0.45f);
                if (view.noPrep && h < 1.6f)
                {
                    // A galera encostada no alambrado, com farol e celular acesos.
                    int who = PlaceholderArt.Hash(Mathf.FloorToInt(along * 1.8f), 44);
                    if (who > 120) color = new Color32((byte)(40 + who % 90), (byte)(36 + (who * 5) % 80), (byte)(44 + (who * 11) % 80), 255);
                    if (who > 246 && h > 0.8f && h < 1.3f) return new Color32(250, 236, 170, 255);
                }
            }

            return Light(view, color, z, haze, 520f);
        }

        // -------------------------------------------------------------------- céu

        private static Color32 Sky(RoadView view, int x, float dy)
        {
            // Prédios ao longe, grudados no horizonte.
            int block = x / 7;
            int roll = PlaceholderArt.Hash(block, 77);
            float buildingTop = roll > 90 ? 3f + (roll % 17) : 1.5f;
            if (dy < buildingTop)
            {
                Color32 building = view.night ? new Color32(24, 26, 44, 255) : new Color32(150, 168, 190, 255);
                if (view.night && dy > 1f && PlaceholderArt.Hash(x / 2, Mathf.FloorToInt(dy / 2f)) > 216)
                    return new Color32(236, 204, 120, 255);
                return building;
            }

            Color32 top = view.night ? new Color32(8, 10, 28, 255) : new Color32(70, 138, 216, 255);
            Color32 bottom = view.night ? new Color32(44, 38, 72, 255) : new Color32(196, 224, 240, 255);
            float t = Mathf.Floor(Mathf.Clamp01(dy / 90f) * 7f) / 7f;
            Color32 color = PlaceholderArt.Mix(bottom, top, t);
            if (view.night && dy > 12f && PlaceholderArt.Hash(x, Mathf.FloorToInt(dy)) > 253)
                color = new Color32(230, 230, 240, 255);
            return color;
        }

        // -------------------------------------------------------------------- luz

        /// <summary>De dia, névoa com a distância. De noite, só o que o farol alcança fica claro.</summary>
        private static Color32 Light(RoadView view, Color32 color, float z, Color32 haze, float hazeDistance)
        {
            if (view.night)
            {
                float headlight = 0.34f + 0.66f * Mathf.Clamp01(1f - z / 75f);
                color = PlaceholderArt.Shade(color, headlight);
                return PlaceholderArt.Mix(color, haze, Mathf.Clamp01(z / 1500f) * 0.5f);
            }

            return PlaceholderArt.Mix(color, haze, Mathf.Clamp01(z / hazeDistance) * 0.75f);
        }
    }
}
