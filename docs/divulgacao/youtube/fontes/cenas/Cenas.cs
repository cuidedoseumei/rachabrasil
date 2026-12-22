using System;
using System.Collections.Generic;
using System.IO;
using RachaBrasil.Data;
using RachaBrasil.Game;
using UnityEngine;

namespace RachaBrasil.TrackStudio
{
    public static class CenasMain
    {
        public static int Main(string[] args)
        {
            return Program.Cenas(args.Length > 0 ? args[0] : "cenas");
        }
    }

    public static partial class Program
    {
        /// <summary>Quadros sem carro (os carros entram depois, na peça), a 96 px/m.</summary>
        public static int Cenas(string dir)
        {
            Directory.CreateDirectory(dir);
            var night = new Color32(92, 98, 150, 255);
            foreach (string id in new[] { "velopark", "curitiba_aic", "reta_011", "aeroporto_abandonado" })
            {
                Cache.Clear();
                bool official = id == "velopark" || id == "curitiba_aic";
                SceneryPlan plan = PlanOf(id);
                Save(dir, id + "_largada", SceneNoCars(plan, 2f, 1.6f, 1280, 720, 0.6f, official ? night : (Color32?)null));
                Save(dir, id + "_aberto", SceneNoCars(plan, 2f, 3.4f, 2560, 1440, 0.6f, official ? night : (Color32?)null));
                if (official) Save(dir, id + "_banner", SceneNoCars(plan, 0f, 0.3f, 2560, 1440, 0.7f, night));
                if (official) Save(dir, id + "_dia", SceneNoCars(plan, 40f, 1.6f, 1280, 720, 0.8f, null));
            }

            Cache.Clear();
            List<CarData> cars = StarterCatalog.CreateCars();
            SceneryPlan posto = PostoScenery.Build((PostoMood)Enum.Parse(typeof(PostoMood), "Noite", true), cars, "fusqueta_1600");
            List<PostoItem> items = PostoItems(posto);
            foreach (PostoShot shot in PostoScenery.Shots) Console.WriteLine("{0}: {1} {2} {3}", shot.id, shot.x, shot.y, shot.ortho);
            PostoShot menu = Array.Find(PostoScenery.Shots, s => s.id == "menu");
            Save(dir, "posto_aberto", PostoFrame(posto, items, menu.x, menu.y, 7.5f, 3f, 99999));
            Save(dir, "tree", PropArt.DrawChristmasTree());
            Save(dir, "smoke", PlaceholderArt.DrawSmokePuff());
            Save(dir, "flame", PlaceholderArt.DrawFlame());
            return 0;
        }

        private static void Save(string dir, string name, PixelCanvas canvas)
        {
            Png.WritePng(Path.Combine(dir, name + ".png"), canvas);
            Console.WriteLine("{0} {1}x{2}", name, canvas.Width, canvas.Height);
        }

        private static SceneryPlan PlanOf(string id)
        {
            TrackData track = StarterCatalog.CreateTracks().Find(t => t.id == id);
            float distance = track.supports402 ? 402f : 201f;
            float shutdown = track.GetShutdownLengthM(distance > 300f ? RaceDistance.M402 : RaceDistance.M201);
            if (shutdown <= 0f) shutdown = track.shutdownLength201M;
            return TrackScenery.Build(track, new SceneryContext
            {
                raceDistanceM = distance, shutdownEndM = distance + shutdown, roadStartM = -60f, roadEndM = distance + shutdown + 80f
            });
        }

        private static PixelCanvas SceneNoCars(SceneryPlan plan, float camX, float camY, int width, int height, float cheer, Color32? night)
        {
            float ppu = SceneryArt.Ppu;
            float wM = width / ppu, left = camX - wM * 0.5f, bottom = camY - height / ppu * 0.5f;
            var frame = new PixelCanvas(width, height);
            PixelCanvas sky = BackdropArt.DrawSky(plan.skyTop, plan.skyBottom);
            for (int y = 0; y < height; y++)
            {
                Color32 color = sky.Pixels[Mathf.Clamp(y * sky.Height / height, 0, sky.Height - 1)];
                if (night.HasValue) color = SceneryArt.Multiply(color, new Color32(20, 26, 62, 255));
                for (int x = 0; x < width; x++) frame.Pixels[y * width + x] = color;
            }

            var list = new List<Drawable>();
            int seq = 0;
            foreach (SceneryStrip strip in plan.strips)
            {
                PixelCanvas canvas = Get(strip.key, strip.draw);
                float tile = canvas.Width / ppu;
                float baseY = strip.y - strip.pivotY * canvas.Height / ppu;
                if (strip.parallax <= 0f)
                {
                    float from = strip.toM > strip.fromM ? strip.fromM : left - tile;
                    float to = strip.toM > strip.fromM ? strip.toM : left + wM + tile;
                    for (int k = Mathf.Max(0, Mathf.FloorToInt((left - from) / tile) - 1); from + k * tile < Mathf.Min(to, left + wM); k++)
                    {
                        float x = from + k * tile;
                        float clip = to - x;
                        PixelCanvas piece = clip < tile ? Crop(canvas, Mathf.RoundToInt(clip * ppu)) : canvas;
                        list.Add(new Drawable { canvas = piece, x = x, y = baseY, order = strip.order, seq = seq++ });
                    }
                }
                else
                {
                    float group = Snap(camX, strip.parallax, tile);
                    for (int k = -4; k <= 4; k++)
                        list.Add(new Drawable { canvas = canvas, x = group + k * tile, y = baseY, order = strip.order, seq = seq++ });
                }
            }

            foreach (SceneryProp prop in plan.props)
            {
                PixelCanvas canvas = Get(prop.key + "#0", prop.frames[0]);
                float x = prop.along + prop.parallax * (camX - prop.along);
                list.Add(new Drawable
                {
                    canvas = canvas, x = x - prop.pivot.x * canvas.Width / ppu, y = prop.y - prop.pivot.y * canvas.Height / ppu,
                    order = prop.order, seq = seq++, key = prop.key
                });
            }

            var seen = new[] { new CrowdCar { x = camX, speedMs = 0f, smoke01 = 0.6f } };
            if (plan.crowd.Count > 0)
            {
                float group = Snap(camX, plan.crowdParallax, plan.crowdTileM);
                for (int k = -4; k <= 4; k++)
                    foreach (CrowdSpot spot in plan.crowd)
                    {
                        float x = group + spot.x + k * plan.crowdTileM;
                        if (x > left - 1f && x < left + wM + 1f) AddPerson(list, plan, spot, x, seen, cheer, ref seq);
                    }
            }

            foreach (CrowdSpot spot in plan.people)
                if (spot.x > left - 1f && spot.x < left + wM + 1f) AddPerson(list, plan, spot, spot.x, seen, cheer, ref seq);

            list.Sort((a, b) => a.order != b.order ? a.order.CompareTo(b.order) : a.seq.CompareTo(b.seq));
            foreach (Drawable d in list)
            {
                int px = Mathf.RoundToInt((d.x - left) * ppu), py = Mathf.RoundToInt((d.y - bottom) * ppu);
                if (px > width || py > height || px + d.canvas.Width < 0 || py + d.canvas.Height < 0) continue;
                PixelCanvas canvas = d.canvas;
                if (night.HasValue)
                {
                    canvas = new PixelCanvas(d.canvas.Width, d.canvas.Height);
                    Array.Copy(d.canvas.Pixels, canvas.Pixels, canvas.Pixels.Length);
                    SceneryArt.Tint(canvas, night.Value);
                }

                SceneryArt.Blit(frame, canvas, px, py);
            }

            return frame;
        }
    }
}
