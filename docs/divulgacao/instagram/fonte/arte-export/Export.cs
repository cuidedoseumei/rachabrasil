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
    public static partial class Program
    {
        // zoom usado pelas funções herdadas do estúdio de pistas
        public static PixelCanvas Zoom(PixelCanvas s, int f)
        {
            var c = new PixelCanvas(s.Width * f, s.Height * f);
            for (int y = 0; y < c.Height; y++)
                for (int x = 0; x < c.Width; x++)
                    c.Pixels[y * c.Width + x] = s.Pixels[(y / f) * s.Width + x / f];
            return c;
        }

        public static int Main(string[] args)
        {
            string dir = args.Length > 0 ? args[0] : "arte";
            Directory.CreateDirectory(Path.Combine(dir, "carros"));
            Directory.CreateDirectory(Path.Combine(dir, "cenas"));
            var ci = CultureInfo.InvariantCulture;
            var json = new StringBuilder("{");
            foreach (CarData car in StarterCatalog.CreateCars())
            {
                CarSideArt a = PlaceholderArt.CreateCarSide(car, false);
                PixelCanvas body = Rescale(FromTexture(a.body.texture), a.body.pixelsPerUnit);
                PixelCanvas wheel = Rescale(FromTexture(a.wheel.texture), a.wheel.pixelsPerUnit);
                Png.WritePng(Path.Combine(dir, "carros", car.id + "_corpo.png"), body);
                Png.WritePng(Path.Combine(dir, "carros", car.id + "_roda.png"), wheel);
                float p = SceneryArt.Ppu, px = a.body.normalizedPivot.x * body.Width, py = a.body.normalizedPivot.y * body.Height;
                if (json.Length > 1) json.Append(",\n");
                // coordenadas em pixels a partir do canto de cima à esquerda da carroceria; solo = linha do chão
                json.AppendFormat(ci, "\"{0}\":{{\"nome\":\"{1}\",\"w\":{2},\"h\":{3},\"solo\":{4:0.#},\"roda\":{5},\"tras\":[{6:0.#},{7:0.#}],\"frente\":[{8:0.#},{9:0.#}]}}",
                    car.id, car.displayName, body.Width, body.Height, body.Height - py, wheel.Width,
                    px + a.rearAxle.x * p, body.Height - py - a.rearAxle.y * p, px + a.frontAxle.x * p, body.Height - py - a.frontAxle.y * p);
            }
            File.WriteAllText(Path.Combine(dir, "carros.json"), json.Append("}").ToString());

            foreach (TrackData t in StarterCatalog.CreateTracks())
            {
                float d = t.supports402 ? 402f : 201f, s = t.shutdownLength201M;
                SceneryPlan plan = TrackScenery.Build(t, new SceneryContext
                { raceDistanceM = d, shutdownEndM = d + s, roadStartM = -60f, roadEndM = d + s + 80f });
                foreach (bool flag in new[] { true, false })
                {
                    string n = Path.Combine(dir, "cenas", t.id + (flag ? "" : "_semluz"));
                    Png.WritePng(n + "_largada.png", Cena(plan, 0f, 20f, 13f, flag, 0.4f));
                    if (!flag) continue;
                    Png.WritePng(n + "_reta.png", Cena(plan, 90f, 34f, 13f, false, 0.7f));
                }
                Console.WriteLine(t.id);
            }
            return 0;
        }

        /// <summary>A pista sem os carros: mesma montagem do jogo, largura e altura livres (m).</summary>
        private static PixelCanvas Cena(SceneryPlan plan, float camX, float wM, float hM, bool tree, float cheer)
        {
            float ppu = SceneryArt.Ppu;
            int w = Mathf.RoundToInt(wM * ppu), h = Mathf.RoundToInt(hM * ppu);
            float left = camX - wM / 2f, bottom = CameraCenterY - Ortho - 0.6f;
            var frame = new PixelCanvas(w, h);
            PixelCanvas sky = BackdropArt.DrawSky(plan.skyTop, plan.skyBottom);
            for (int y = 0; y < h; y++)
            {
                Color32 c = sky.Pixels[Mathf.Clamp(y * sky.Height / h, 0, sky.Height - 1)];
                for (int x = 0; x < w; x++) frame.Pixels[y * w + x] = c;
            }
            var list = new List<Drawable>();
            int seq = 0;
            foreach (SceneryStrip st in plan.strips)
            {
                PixelCanvas c = Get(plan.themeId + st.key, st.draw);
                float tile = c.Width / ppu, y = st.y - st.pivotY * c.Height / ppu;
                bool fix = st.parallax <= 0f, lim = fix && st.toM > st.fromM;
                float x0 = fix ? (lim ? st.fromM : left - tile) : Snap(camX, st.parallax, tile);
                int k0 = fix ? Mathf.Max(0, Mathf.FloorToInt((left - x0) / tile) - 1) : -6;
                for (int k = k0; x0 + k * tile < left + wM && (!lim || x0 + k * tile < st.toM); k++)
                    list.Add(new Drawable { canvas = c, x = x0 + k * tile, y = y, order = st.order, seq = seq++ });
            }
            foreach (SceneryProp pr in plan.props)
            {
                PixelCanvas c = Get(plan.themeId + pr.key, pr.frames[0]);
                float x = pr.along + pr.parallax * (camX - pr.along);
                list.Add(new Drawable { canvas = c, x = x - pr.pivot.x * c.Width / ppu, y = pr.y - pr.pivot.y * c.Height / ppu, order = pr.order, seq = seq++ });
            }
            var none = new[] { new CrowdCar { x = camX, speedMs = 30f, smoke01 = 0f } };
            float g = Snap(camX, plan.crowdParallax, Mathf.Max(1f, plan.crowdTileM));
            foreach (CrowdSpot sp in plan.crowd)
                for (int k = -4; k <= 4; k++) AddPerson(list, plan, sp, g + sp.x + k * plan.crowdTileM, none, cheer, ref seq);
            foreach (CrowdSpot sp in plan.people)
                if (sp.x > left - 1f && sp.x < left + wM + 1f) AddPerson(list, plan, sp, sp.x, none, cheer, ref seq);
            if (tree)
            {
                bool np = plan.themeId == "reta_011" || plan.themeId == "aeroporto_abandonado";
                PixelCanvas c = np ? PersonArt.DrawFlagman(PersonLook.Random(77).Lit(plan.light)) : PropArt.DrawChristmasTree();
                list.Add(new Drawable { canvas = c, x = TrackLayout.TreeAlongM - c.Width * 0.5f / ppu, y = 0f, order = 30, seq = seq++ });
            }
            list.Sort((a, b) => a.order != b.order ? a.order.CompareTo(b.order) : a.seq.CompareTo(b.seq));
            foreach (Drawable d in list)
                SceneryArt.Blit(frame, d.canvas, Mathf.RoundToInt((d.x - left) * ppu), Mathf.RoundToInt((d.y - bottom) * ppu));
            Cache.Clear();
            return frame;
        }
    }
}
