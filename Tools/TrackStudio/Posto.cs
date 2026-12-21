using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using RachaBrasil.Data;
using RachaBrasil.Game;
using UnityEngine;

namespace RachaBrasil.TrackStudio
{
    /// <summary>
    /// O posto do menu fora do Unity: um quadro em PNG por enquadramento e por hora do dia e, com
    /// "posto-web", as peças soltas (atlas + JSON) para a prévia animada no navegador.
    /// </summary>
    public static partial class Program
    {
        private sealed class PostoItem
        {
            public string[] keys;
            public PixelCanvas[] frames;
            public float x;
            public float y;
            /// <summary>Deslocamento do canto esquerdo em relação ao pivô (m).</summary>
            public float offsetX;
            public float parallax;
            public float tile;
            public int order;
            public int seq;
            public bool glow;
            public int motion;
            public float phase;
            public string group;
        }

        private static List<PostoItem> PostoItems(SceneryPlan plan)
        {
            var items = new List<PostoItem>();
            int seq = 0;
            foreach (SceneryStrip strip in plan.strips)
            {
                PixelCanvas canvas = Get(strip.key, strip.draw);
                float tile = canvas.Width / SceneryArt.Ppu;
                float baseY = strip.y - strip.pivotY * canvas.Height / SceneryArt.Ppu;
                if (strip.parallax <= 0f)
                {
                    for (float x = strip.fromM; x < strip.toM - 0.01f; x += tile)
                        items.Add(new PostoItem { keys = new[] { strip.key }, frames = new[] { canvas }, x = x, y = baseY, order = strip.order, seq = seq++ });
                }
                else
                {
                    items.Add(new PostoItem { keys = new[] { strip.key }, frames = new[] { canvas }, x = 0f, y = baseY, parallax = strip.parallax, tile = tile, order = strip.order, seq = seq++ });
                }
            }

            foreach (SceneryProp prop in plan.props)
            {
                var item = new PostoItem
                {
                    keys = new string[prop.frames.Length],
                    frames = new PixelCanvas[prop.frames.Length],
                    parallax = prop.parallax,
                    order = prop.order,
                    seq = seq++,
                    glow = prop.glow,
                    motion = (int)prop.motion,
                    phase = prop.phase,
                    group = prop.group
                };
                for (int i = 0; i < prop.frames.Length; i++)
                {
                    item.keys[i] = prop.frames.Length == 1 ? prop.key : prop.key + "#" + i;
                    item.frames[i] = Get(item.keys[i], prop.frames[i]);
                }

                item.x = prop.along;
                item.offsetX = -prop.pivot.x * item.frames[0].Width / SceneryArt.Ppu;
                item.y = prop.y - prop.pivot.y * item.frames[0].Height / SceneryArt.Ppu;
                items.Add(item);
            }

            items.Sort((a, b) => a.order != b.order ? a.order.CompareTo(b.order) : a.seq.CompareTo(b.seq));
            return items;
        }

        private static PixelCanvas PostoFrame(SceneryPlan plan, List<PostoItem> items, float camX, float camY, float ortho, float clock, int widthPx,
            bool hideLeaners = false)
        {
            float halfW = ortho * Aspect;
            float scale = widthPx / (halfW * 2f * SceneryArt.Ppu);
            int fullW = Mathf.RoundToInt(halfW * 2f * SceneryArt.Ppu);
            int fullH = Mathf.RoundToInt(ortho * 2f * SceneryArt.Ppu);
            var frame = new PixelCanvas(fullW, fullH);
            float left = camX - halfW;
            float bottom = camY - ortho;
            PixelCanvas sky = BackdropArt.DrawSky(plan.skyTop, plan.skyBottom);
            for (int y = 0; y < fullH; y++)
            {
                Color32 color = sky.Pixels[Mathf.Clamp(y * sky.Height / fullH, 0, sky.Height - 1)];
                for (int x = 0; x < fullW; x++) frame.Pixels[y * fullW + x] = color;
            }

            foreach (PostoItem item in items)
            {
                if (hideLeaners && item.group == PostoScenery.LeanGroup) continue;
                int index = item.motion == (int)PropMotion.Talk ? PostoScenery.TalkFrame(clock, item.phase, item.frames.Length) : 0;
                PixelCanvas canvas = item.frames[index];
                if (item.tile > 0f)
                {
                    float group = Snap(camX, item.parallax, item.tile);
                    for (int k = -3; k <= 3; k++)
                        SceneryArt.Blit(frame, canvas, Mathf.RoundToInt((group + k * item.tile - left) * SceneryArt.Ppu), Mathf.RoundToInt((item.y - bottom) * SceneryArt.Ppu));
                    continue;
                }

                float along = item.x;
                float x = along + item.parallax * (camX - along) + item.offsetX;
                int px = Mathf.RoundToInt((x - left) * SceneryArt.Ppu);
                int py = Mathf.RoundToInt((item.y - bottom) * SceneryArt.Ppu);
                if (px > fullW || py > fullH || px + canvas.Width < 0 || py + canvas.Height < 0) continue;
                SceneryArt.Blit(frame, canvas, px, py);
            }

            return scale < 0.99f && fullW >= widthPx * 2 ? SceneryArt.HalfSize(frame) : frame;
        }

        private static int RenderPosto(string outDir, bool web)
        {
            List<CarData> cars = StarterCatalog.CreateCars();
            foreach (PostoMood mood in (PostoMood[])Enum.GetValues(typeof(PostoMood)))
            {
                Cache.Clear();
                SceneryPlan plan = PostoScenery.Build(mood, cars, "fusqueta");
                List<PostoItem> items = PostoItems(plan);
                string name = mood.ToString().ToLowerInvariant();
                if (!web)
                {
                    foreach (PostoShot shot in PostoScenery.Shots)
                    {
                        PixelCanvas frame = PostoFrame(plan, items, shot.x, shot.y, shot.ortho, 3f, 1280, PostoScenery.HidesLeaners(shot.id));
                        Png.WritePng(Path.Combine(outDir, "posto_" + name + "_" + shot.id + ".png"), frame);
                    }

                    Console.WriteLine("posto {0}: {1} peças", name, items.Count);
                    continue;
                }

                ExportWeb(outDir, name, plan, items);
            }

            Cache.Clear();
            return 0;
        }

        // ------------------------------------------------------------ prévia no navegador

        private static void ExportWeb(string outDir, string name, SceneryPlan plan, List<PostoItem> items)
        {
            // Peças únicas, da mais alta para a mais baixa, em prateleiras.
            var unique = new Dictionary<string, PixelCanvas>();
            foreach (PostoItem item in items)
                for (int i = 0; i < item.keys.Length; i++)
                    unique[item.keys[i]] = item.frames[i];
            var keys = new List<string>(unique.Keys);
            keys.Sort((a, b) => unique[b].Height != unique[a].Height ? unique[b].Height.CompareTo(unique[a].Height) : string.CompareOrdinal(a, b));

            const int atlasW = 4096;
            var rects = new Dictionary<string, int[]>();
            int cx = 0, cy = 0, rowH = 0;
            foreach (string key in keys)
            {
                PixelCanvas canvas = unique[key];
                if (cx + canvas.Width + 2 > atlasW)
                {
                    cx = 0;
                    cy += rowH + 2;
                    rowH = 0;
                }

                rects[key] = new[] { cx, cy, canvas.Width, canvas.Height };
                cx += canvas.Width + 2;
                rowH = Mathf.Max(rowH, canvas.Height);
            }

            int atlasH = cy + rowH;
            var atlas = new PixelCanvas(atlasW, atlasH);
            foreach (string key in keys)
            {
                int[] r = rects[key];
                // O PNG tem a origem em cima: a peça fica na linha r[1] contada de cima.
                SceneryArt.Blit(atlas, unique[key], r[0], atlasH - r[1] - r[3]);
            }

            Png.WritePng(Path.Combine(outDir, "posto_" + name + ".png"), atlas);

            CultureInfo inv = CultureInfo.InvariantCulture;
            var json = new StringBuilder();
            json.Append("{\"skyTop\":").Append(Rgb(plan.skyTop)).Append(",\"skyBottom\":").Append(Rgb(plan.skyBottom));
            json.Append(",\"ppu\":").Append(SceneryArt.Ppu.ToString(inv)).Append(",\"items\":[");
            for (int n = 0; n < items.Count; n++)
            {
                PostoItem item = items[n];
                if (n > 0) json.Append(',');
                json.Append("{\"x\":").Append(item.x.ToString("0.###", inv)).Append(",\"y\":").Append(item.y.ToString("0.###", inv));
                if (item.offsetX != 0f) json.Append(",\"ox\":").Append(item.offsetX.ToString("0.###", inv));
                if (item.parallax != 0f) json.Append(",\"p\":").Append(item.parallax.ToString("0.###", inv));
                if (item.tile > 0f) json.Append(",\"tile\":").Append(item.tile.ToString("0.###", inv));
                if (item.motion == (int)PropMotion.Talk) json.Append(",\"talk\":").Append(item.phase.ToString("0.##", inv));
                json.Append(",\"f\":[");
                for (int i = 0; i < item.keys.Length; i++)
                {
                    int[] r = rects[item.keys[i]];
                    if (i > 0) json.Append(',');
                    json.Append('[').Append(r[0]).Append(',').Append(r[1]).Append(',').Append(r[2]).Append(',').Append(r[3]).Append(']');
                }

                json.Append("]}");
            }

            json.Append("]}");
            File.WriteAllText(Path.Combine(outDir, "posto_" + name + ".json"), json.ToString());
            Console.WriteLine("posto {0}: {1} peças, atlas {2}x{3}", name, items.Count, atlasW, atlasH);
        }

        private static string Rgb(Color32 c)
        {
            return "[" + c.r + "," + c.g + "," + c.b + "]";
        }
    }
}
