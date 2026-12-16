using System;
using System.Collections.Generic;
using System.Diagnostics;
using RachaBrasil.Data;
using RachaBrasil.Game;

namespace RachaBrasil.TrackStudio
{
    /// <summary>
    /// Quanto custa montar o cenário de cada pista no jogo: tempo de desenho e memória de textura
    /// (as mesmas contas do SceneryView, sem o Unity).
    /// </summary>
    public static partial class Program
    {
        private static void TopItems(SceneryPlan plan)
        {
            var list = new List<KeyValuePair<string, long>>();
            foreach (SceneryStrip strip in plan.strips)
            {
                PixelCanvas c = strip.draw();
                int opaqueRows = 0;
                for (int y = 0; y < c.Height; y++)
                    for (int x = 0; x < c.Width; x++)
                        if (c.Pixels[y * c.Width + x].a != 0) { opaqueRows++; break; }
                list.Add(new KeyValuePair<string, long>("faixa " + strip.key + " " + c.Width + "x" + c.Height + " linhas usadas " + opaqueRows, (long)c.Width * c.Height));
            }
            foreach (SceneryProp prop in plan.props)
            {
                var pivot = prop.pivot;
                PixelCanvas c = SceneryArt.Trim(prop.frames[0](), ref pivot);
                list.Add(new KeyValuePair<string, long>("obj " + prop.key + " " + c.Width + "x" + c.Height, (long)c.Width * c.Height));
            }
            list.Sort((a, b) => b.Value.CompareTo(a.Value));
            var shown = new HashSet<string>();
            foreach (var e in list)
            {
                if (!shown.Add(e.Key)) continue;
                Console.WriteLine("   {0,6:0.00}MB {1}", e.Value * 4.0 / 1048576, e.Key);
                if (shown.Count > 16) break;
            }
        }

        private static int Measure()
        {
            foreach (TrackData track in StarterCatalog.CreateTracks())
            {
                float distance = track.supports402 ? 402f : 201f;
                float shutdown = track.GetShutdownLengthM(distance > 300f ? RaceDistance.M402 : RaceDistance.M201);
                if (shutdown <= 0f) shutdown = track.shutdownLength201M;
                var ctx = new SceneryContext
                {
                    raceDistanceM = distance,
                    shutdownEndM = distance + shutdown,
                    roadStartM = -60f,
                    roadEndM = distance + shutdown + 80f
                };

                var watch = Stopwatch.StartNew();
                SceneryPlan plan = TrackScenery.Build(track, ctx);
                long stripPx = 0, smallPx = 0, bigPx = 0;
                int small = 0, big = 0;
                var seen = new HashSet<string>();
                foreach (SceneryStrip strip in plan.strips)
                {
                    if (!seen.Add("s" + strip.key)) continue;
                    float pivotY = strip.pivotY;
                    PixelCanvas c = SceneryArt.TrimRows(strip.draw(), ref pivotY);
                    stripPx += (long)c.Width * c.Height;
                }

                double stripMs = watch.Elapsed.TotalMilliseconds;
                foreach (SceneryProp prop in plan.props)
                {
                    for (int i = 0; i < prop.frames.Length; i++)
                    {
                        if (!seen.Add("p" + prop.key + "#" + i)) continue;
                        var pivot = prop.pivot;
                        PixelCanvas c = prop.frames[i]();
                        if (SceneryArt.WantsHalfSize(c, prop.glow)) c = SceneryArt.HalfSize(c);
                        c = SceneryArt.Trim(c, ref pivot);
                        if (c.Width > 600 || c.Height > 600) { big++; bigPx += (long)c.Width * c.Height; }
                        else { small++; smallPx += (long)(c.Width + 4) * (c.Height + 4); }
                    }
                }

                double propMs = watch.Elapsed.TotalMilliseconds - stripMs;
                int crowdSprites = 0, nearSprites = 0;
                var spots = new List<CrowdSpot>(plan.crowd);
                spots.AddRange(plan.people);
                foreach (CrowdSpot spot in spots)
                {
                    int lookIndex = CrowdBehavior.LookIndex(spot);
                    PersonLook look = CrowdBehavior.Look(lookIndex);
                    PersonLook lit = look.Lit(plan.light);
                    if (spot.near)
                    {
                        foreach (NearPose pose in Enum.GetValues(typeof(NearPose)))
                        {
                            if (!CrowdBehavior.MayUse(pose, look.prop)) continue;
                            if (!seen.Add("n" + lookIndex + pose + spot.front)) continue;
                            var pivot = new UnityEngine.Vector2(0f, 0f);
                            PixelCanvas c = SceneryArt.Trim(PersonArt.DrawNear(lit, pose, plan.screenLight, spot.front), ref pivot);
                            nearSprites++;
                            smallPx += (long)(c.Width + 4) * (c.Height + 4);
                        }

                        continue;
                    }

                    foreach (CrowdPose pose in Enum.GetValues(typeof(CrowdPose)))
                    {
                        if (!CrowdBehavior.MayUse(pose, spot.seated, look.prop)) continue;
                        if (!seen.Add("c" + lookIndex + pose)) continue;
                        var pivot = new UnityEngine.Vector2(0f, 0f);
                        PixelCanvas c = SceneryArt.Trim(PersonArt.DrawCrowd(lit, pose, plan.screenLight), ref pivot);
                        crowdSprites++;
                        smallPx += (long)(c.Width + 4) * (c.Height + 4);
                    }
                }

                if (Environment.GetEnvironmentVariable("TOP") == track.id) TopItems(plan);
                double peopleMs = watch.Elapsed.TotalMilliseconds - stripMs - propMs;
                double mb = (stripPx + smallPx + bigPx) * 4.0 / (1024 * 1024);
                Console.WriteLine(
                    "{0,-22} faixas {1,5:0}ms {2,5:0.0}MB | objetos {3,3}+{4,2} grandes {5,5:0}ms {6,5:0.0}MB | plateia {7} lugares {8} desenhos, perto {9} lugares {10} desenhos {11,5:0}ms | total {12,5:0}ms {13,5:0.0}MB",
                    track.id, stripMs, stripPx * 4.0 / 1048576, small, big, propMs, (smallPx + bigPx) * 4.0 / 1048576,
                    plan.crowd.Count, crowdSprites, plan.people.Count, nearSprites, peopleMs, watch.Elapsed.TotalMilliseconds, mb);
            }

            return 0;
        }
    }
}
