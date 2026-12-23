using System;
using System.Collections.Generic;
using System.IO;
using RachaBrasil.Data;
using RachaBrasil.Game;
using UnityEngine;

namespace RachaBrasil.TrackStudio
{
    /// <summary>
    /// Monta a cena da câmera lateral como o jogo monta (mesmo <see cref="SceneryPlan"/>, mesma
    /// conta de parallax) e grava o quadro em PNG, a 96 px/m.
    /// </summary>
    public static partial class Program
    {
        private const float Ortho = 4.6f;
        private const float CameraCenterY = 1.0f;
        private const float Aspect = 16f / 9f;

        private sealed class Drawable
        {
            public PixelCanvas canvas;
            public float x;
            public float y;
            public int order;
            public int seq;
            public string key;
        }

        private static readonly Dictionary<string, PixelCanvas> Cache = new Dictionary<string, PixelCanvas>();

        private static PixelCanvas Get(string key, Func<PixelCanvas> draw)
        {
            PixelCanvas canvas;
            if (!Cache.TryGetValue(key, out canvas))
            {
                canvas = draw();
                Cache[key] = canvas;
            }

            return canvas;
        }

        private static int RenderTracks(string outDir, string only)
        {
            List<TrackData> tracks = StarterCatalog.CreateTracks();
            List<CarData> cars = StarterCatalog.CreateCars();
            CarData player = cars.Find(c => c.id == "fusqueta") ?? cars[0];
            CarData rival = cars.Find(c => c.id == "opalao") ?? cars[1];
            var sheets = new List<PixelCanvas>();
            foreach (TrackData track in tracks)
            {
                if (only != null && only != "todas" && track.id != only) continue;
                float distance = track.supports402 ? 402f : 201f;
                float shutdown = track.GetShutdownLengthM(distance > 300f ? RaceDistance.M402 : RaceDistance.M201);
                if (shutdown <= 0f) shutdown = track.shutdownLength201M;
                var ctx = new SceneryContext
                {
                    raceDistanceM = distance,
                    shutdownEndM = distance + shutdown,
                    roadStartM = -60f,
                    roadEndM = distance + shutdown + 80f,
                    // RACHA_NOITE=1: pista oficial à noite (refletores).
                    officialNight = Environment.GetEnvironmentVariable("RACHA_NOITE") == "1"
                };
                string style = Environment.GetEnvironmentVariable("RACHA_LUZ");
                if (!string.IsNullOrEmpty(style)) TrackScenery.NightStyle = (NightLightStyle)Enum.Parse(typeof(NightLightStyle), style);
                string place = Environment.GetEnvironmentVariable("RACHA_POSTE");
                if (!string.IsNullOrEmpty(place)) TrackScenery.PostPlace = (NightPostPlace)Enum.Parse(typeof(NightPostPlace), place);
                SceneryPlan plan = TrackScenery.Build(track, ctx);

                // Três quadros: alinhando na largada, passando pela plateia e chegando.
                PixelCanvas start = Frame(plan, player, rival, -1.2f, -1.0f, 0f, 0f, 0.1f, 0.5f, 3.2f);
                PixelCanvas middle = Frame(plan, player, rival, 60f, 61.5f, 34f, 35f, 0.7f, 0f, 3f);
                PixelCanvas finish = Frame(plan, player, rival, distance + 3f, distance - 2f, 50f, 48f, 0.9f, 0f, 2f);
                PixelCanvas wide = Frame(plan, player, rival, 30f, 31f, 25f, 25f, 0.5f, 0f, 2f, 6.6f);
                Png.WritePng(Path.Combine(outDir, track.id + "_aberto.png"), wide);
                // RACHA_POSTE_X: mais um quadro da câmera da corrida centrado nesse ponto da pista.
                string postX = Environment.GetEnvironmentVariable("RACHA_POSTE_X");
                if (!string.IsNullOrEmpty(postX))
                {
                    float at = float.Parse(postX, System.Globalization.CultureInfo.InvariantCulture);
                    Png.WritePng(Path.Combine(outDir, track.id + "_poste.png"),
                        Frame(plan, player, rival, at + 2f, at + 3f, 30f, 31f, 0.5f, 0f, 0f));
                }
                Png.WritePng(Path.Combine(outDir, track.id + "_largada.png"), start);
                Png.WritePng(Path.Combine(outDir, track.id + "_meio.png"), middle);
                Png.WritePng(Path.Combine(outDir, track.id + "_chegada.png"), finish);
                sheets.Add(start);
                Console.WriteLine("{0,-22} {1}", track.id, plan.themeId);
            }

            Cache.Clear();
            return 0;
        }

        private static PixelCanvas Frame(SceneryPlan plan, CarData playerCar, CarData rivalCar, float playerFront, float rivalFront,
            float playerSpeed, float rivalSpeed, float cheer, float smoke, float lead, float ortho = Ortho, Color32? night = null)
        {
            CarSideArt playerArt = PlaceholderArt.CreateCarSide(playerCar, false);
            CarSideArt rivalArt = PlaceholderArt.CreateCarSide(rivalCar, true);
            float playerCenter = playerFront - playerArt.lengthM * 0.5f;
            float rivalCenter = rivalFront - rivalArt.lengthM * 0.5f;
            float camX = playerCenter + lead;
            float camY = CameraCenterY + (ortho - Ortho) * 0.55f;
            float halfH = ortho;
            float halfW = ortho * Aspect;
            int width = Mathf.RoundToInt(halfW * 2f * SceneryArt.Ppu);
            int height = Mathf.RoundToInt(halfH * 2f * SceneryArt.Ppu);
            var frame = new PixelCanvas(width, height);
            float left = camX - halfW;
            float bottom = camY - halfH;

            // Céu.
            PixelCanvas sky = BackdropArt.DrawSky(plan.skyTop, plan.skyBottom);
            for (int y = 0; y < height; y++)
            {
                Color32 color = sky.Pixels[Mathf.Clamp(y * sky.Height / height, 0, sky.Height - 1)];
                if (night.HasValue) color = SceneryArt.Multiply(color, night.Value);
                for (int x = 0; x < width; x++) frame.Pixels[y * width + x] = color;
            }

            var list = new List<Drawable>();
            int seq = 0;

            foreach (SceneryStrip strip in plan.strips)
            {
                PixelCanvas canvas = Get(strip.key, strip.draw);
                float tile = canvas.Width / SceneryArt.Ppu;
                float baseY = strip.y - strip.pivotY * canvas.Height / SceneryArt.Ppu;
                if (strip.parallax <= 0f)
                {
                    float from = strip.toM > strip.fromM ? strip.fromM : left - tile;
                    float to = strip.toM > strip.fromM ? strip.toM : left + halfW * 2f + tile;
                    int first = Mathf.Max(0, Mathf.FloorToInt((left - from) / tile) - 1);
                    for (int k = first; from + k * tile < Mathf.Min(to, left + halfW * 2f); k++)
                    {
                        float x = from + k * tile;
                        float clip = to - x;
                        PixelCanvas piece = clip < tile ? Crop(canvas, Mathf.RoundToInt(clip * SceneryArt.Ppu)) : canvas;
                        list.Add(new Drawable { canvas = piece, x = x, y = baseY, order = strip.order, seq = seq++ });
                    }
                }
                else
                {
                    float group = Snap(camX, strip.parallax, tile);
                    for (int k = -3; k <= 3; k++)
                        list.Add(new Drawable { canvas = canvas, x = group + k * tile, y = baseY, order = strip.order, seq = seq++ });
                }
            }

            foreach (SceneryProp prop in plan.props)
            {
                int frameIndex = prop.motion == PropMotion.FlashOnPass
                    ? (Mathf.Abs(prop.along - playerCenter) < 6f ? 1 : 0)
                    : prop.frames.Length > 1 ? 1 % prop.frames.Length : 0;
                PixelCanvas canvas = Get(prop.key + "#" + frameIndex, prop.frames[frameIndex]);
                float x = prop.along + prop.parallax * (camX - prop.along);
                list.Add(new Drawable
                {
                    canvas = canvas,
                    x = x - prop.pivot.x * canvas.Width / SceneryArt.Ppu,
                    y = prop.y - prop.pivot.y * canvas.Height / SceneryArt.Ppu,
                    order = prop.order,
                    seq = seq++,
                    key = prop.key
                });
            }

            var carsSeen = new[]
            {
                new CrowdCar { x = playerCenter, speedMs = playerSpeed, smoke01 = smoke },
                new CrowdCar { x = rivalCenter, speedMs = rivalSpeed, smoke01 = smoke }
            };

            // Plateia em parallax.
            if (plan.crowd.Count > 0)
            {
                float group = Snap(camX, plan.crowdParallax, plan.crowdTileM);
                for (int k = -3; k <= 3; k++)
                {
                    foreach (CrowdSpot spot in plan.crowd)
                    {
                        float x = group + spot.x + k * plan.crowdTileM;
                        if (x < left - 1f || x > left + halfW * 2f + 1f) continue;
                        AddPerson(list, plan, spot, x, carsSeen, cheer, ref seq);
                    }
                }
            }

            foreach (CrowdSpot spot in plan.people)
            {
                if (spot.x < left - 1f || spot.x > left + halfW * 2f + 1f) continue;
                AddPerson(list, plan, spot, spot.x, carsSeen, cheer, ref seq);
            }

            // Pinheirinho e carros.
            PixelCanvas tree = Get("tree", PropArt.DrawChristmasTree);
            if (plan.themeId != "reta_011" && plan.themeId != "aeroporto_abandonado")
                list.Add(new Drawable { canvas = tree, x = TrackLayout.TreeAlongM - tree.Width * 0.5f / SceneryArt.Ppu, y = 0f, order = 30, seq = seq++ });
            else
            {
                PixelCanvas flagman = Get("flagman", () => PersonArt.DrawFlagman(PersonLook.Random(77).Lit(plan.light)));
                list.Add(new Drawable { canvas = flagman, x = TrackLayout.TreeAlongM - flagman.Width * 0.5f / SceneryArt.Ppu, y = -4f / SceneryArt.Ppu, order = 30, seq = seq++ });
            }

            AddCar(list, rivalArt, rivalCenter, TrackLayout.LaneLateralM * TrackScenery.DepthScale, 10, ref seq, plan);
            AddCar(list, playerArt, playerCenter, -TrackLayout.LaneLateralM * TrackScenery.DepthScale, 50, ref seq, plan);

            list.Sort((a, b) => a.order != b.order ? a.order.CompareTo(b.order) : a.seq.CompareTo(b.seq));
            foreach (Drawable d in list)
            {
                int px = Mathf.RoundToInt((d.x - left) * SceneryArt.Ppu);
                int py = Mathf.RoundToInt((d.y - bottom) * SceneryArt.Ppu);
                if (px > width || py > height || px + d.canvas.Width < 0 || py + d.canvas.Height < 0) continue;
                PixelCanvas canvas = d.canvas;
                // Prévia noturna: tudo escurece, menos as placas (que já vêm desenhadas acesas).
                if (night.HasValue && (d.key == null || !d.key.StartsWith("board_")))
                {
                    canvas = new PixelCanvas(d.canvas.Width, d.canvas.Height);
                    Array.Copy(d.canvas.Pixels, canvas.Pixels, canvas.Pixels.Length);
                    SceneryArt.Tint(canvas, night.Value);
                }

                SceneryArt.Blit(frame, canvas, px, py);
            }

            return frame;
        }

        private static void AddPerson(List<Drawable> list, SceneryPlan plan, CrowdSpot spot, float x, CrowdCar[] cars,
            float cheer, ref int seq)
        {
            int lookIndex = CrowdBehavior.LookIndex(spot);
            PersonLook look = CrowdBehavior.Look(lookIndex);
            float excitement = CrowdBehavior.Target(x, spot.temper, cheer, cars, cars.Length);
            CrowdFrame pose = CrowdBehavior.Frame(excitement, 1.37f, spot.lookSeed, spot.seated, look.prop);
            if (spot.near)
            {
                string key = "near_" + lookIndex + "_" + pose.nearPose + (spot.front ? "_f" : "_b");
                PixelCanvas canvas = Get(key, () => PersonArt.DrawNear(look.Lit(plan.light), pose.nearPose, plan.screenLight, spot.front));
                list.Add(new Drawable
                {
                    canvas = canvas,
                    x = x - PersonArt.NearWidth * 0.5f / SceneryArt.Ppu,
                    y = spot.y - (PersonArt.NearFootY - pose.jumpPx) / SceneryArt.Ppu,
                    order = spot.order,
                    seq = seq++
                });
                return;
            }

            string crowdKey = "crowd_" + lookIndex + "_" + pose.pose;
            PixelCanvas person = Get(crowdKey, () => PersonArt.DrawCrowd(look.Lit(plan.light), pose.pose, plan.screenLight));
            list.Add(new Drawable
            {
                canvas = person,
                x = x - PersonArt.CrowdCenterX / SceneryArt.Ppu,
                y = spot.y - (PersonArt.CrowdSeatY - pose.jumpPx) / SceneryArt.Ppu,
                order = spot.order,
                seq = seq++
            });
        }

        private static void AddCar(List<Drawable> list, CarSideArt art, float center, float laneY, int order, ref int seq,
            SceneryPlan plan)
        {
            // À noite o carro pega a luz do lugar e a dos postes perto dele (como no jogo).
            Color tint = plan.CarLightAt(center);
            Func<PixelCanvas, PixelCanvas> lit = c =>
            {
                if (!plan.night) return c;
                var copy = new PixelCanvas(c.Width, c.Height);
                Array.Copy(c.Pixels, copy.Pixels, c.Pixels.Length);
                SceneryArt.Tint(copy, new Color32((byte)(tint.r * 255f), (byte)(tint.g * 255f), (byte)(tint.b * 255f), 255));
                return copy;
            };
            Sprite body = art.body;
            var bodyCanvas = FromTexture(body.texture);
            float ppu = body.pixelsPerUnit;
            list.Add(new Drawable
            {
                canvas = lit(Rescale(bodyCanvas, ppu)),
                x = center - body.normalizedPivot.x * body.texture.width / ppu,
                y = laneY - body.normalizedPivot.y * body.texture.height / ppu,
                order = order + 2,
                seq = seq++
            });
            var wheel = lit(Rescale(FromTexture(art.wheel.texture), art.wheel.pixelsPerUnit));
            foreach (Vector2 axle in new[] { art.rearAxle, art.frontAxle })
            {
                list.Add(new Drawable
                {
                    canvas = wheel,
                    x = center + axle.x - wheel.Width * 0.5f / SceneryArt.Ppu,
                    y = laneY + axle.y - wheel.Height * 0.5f / SceneryArt.Ppu,
                    order = order + 3,
                    seq = seq++
                });
            }
        }

        private static PixelCanvas FromTexture(Texture2D texture)
        {
            var c = new PixelCanvas(texture.width, texture.height);
            Array.Copy(texture.pixels, c.Pixels, c.Pixels.Length);
            return c;
        }

        /// <summary>Leva um desenho de outra resolução para 96 px/m (só múltiplos inteiros).</summary>
        private static PixelCanvas Rescale(PixelCanvas canvas, float ppu)
        {
            int factor = Mathf.RoundToInt(SceneryArt.Ppu / ppu);
            return factor <= 1 ? canvas : Zoom(canvas, factor);
        }

        private static PixelCanvas Crop(PixelCanvas canvas, int width)
        {
            width = Mathf.Clamp(width, 1, canvas.Width);
            var c = new PixelCanvas(width, canvas.Height);
            for (int y = 0; y < canvas.Height; y++)
                Array.Copy(canvas.Pixels, y * canvas.Width, c.Pixels, y * width, width);
            return c;
        }

        /// <summary>Mesma conta da câmera do jogo: a faixa anda com a câmera numa fração e pula um ladrilho inteiro.</summary>
        public static float Snap(float cameraX, float factor, float tile)
        {
            float anchor = cameraX * factor;
            return anchor + Mathf.Round((cameraX - anchor) / tile) * tile;
        }
    }
}
