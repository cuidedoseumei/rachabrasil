using System;
using System.Collections.Generic;
using System.IO;
using RachaBrasil.Data;
using RachaBrasil.Game;
using UnityEngine;

namespace RachaBrasil.TrackStudio
{
    /// <summary>
    /// Prévia das placas de patrocinador: as 12 placas de cada estilo lado a lado e a cena do
    /// Velopark com cada estilo (a luminosa também de noite). Uso: dotnet run -- &lt;pasta&gt; placas
    /// </summary>
    public static partial class Program
    {
        private static readonly Color32 PreviewNight = new Color32(92, 100, 150, 255);

        private static int RenderBoards(string outDir)
        {
            SponsorLook chosen = TrackScenery.BoardLook;
            var looks = new[] { SponsorLook.Atual, SponsorLook.Nova, SponsorLook.Gasta, SponsorLook.Luminosa };
            List<TrackData> tracks = StarterCatalog.CreateTracks();
            List<CarData> cars = StarterCatalog.CreateCars();
            TrackData track = tracks.Find(t => t.id == "velopark");
            CarData player = cars.Find(c => c.id == "fusqueta") ?? cars[0];
            CarData rival = cars.Find(c => c.id == "opalao") ?? cars[1];

            foreach (SponsorLook look in looks)
            {
                // Folha com as 12 placas.
                var parts = new List<PixelCanvas>();
                for (int i = 0; i < SponsorArt.Sponsors.Length; i++)
                {
                    if (look == SponsorLook.Atual)
                    {
                        Color32 bg = SponsorArt.Sponsors[i].background;
                        parts.Add(PropArt.DrawSponsorBoard(TrackScenery.Sponsors[i], bg, SponsorArt.Sponsors[i].ink,
                            SponsorArt.Sponsors[i].accent, SponsorArt.WidthM, i));
                    }
                    else
                    {
                        parts.Add(SponsorArt.Draw(SponsorArt.Sponsors[i], look, i * 13 + 1, false, new Color32(255, 255, 255, 255)));
                    }
                }

                string name = look.ToString().ToLowerInvariant();
                Png.WritePng(Path.Combine(outDir, "placas_" + name + ".png"), Zoom(Grid(parts, 3, 16, new Color32(160, 156, 148, 255)), 2));

                if (look == SponsorLook.Luminosa)
                {
                    var lit = new List<PixelCanvas>();
                    for (int i = 0; i < SponsorArt.Sponsors.Length; i++)
                        lit.Add(SponsorArt.Draw(SponsorArt.Sponsors[i], look, i * 13 + 1, true, PreviewNight));
                    Png.WritePng(Path.Combine(outDir, "placas_luminosa_noite.png"),
                        Zoom(Grid(lit, 3, 16, SceneryArt.Multiply(new Color32(160, 156, 148, 255), PreviewNight)), 2));
                }

                // Cena do Velopark com o estilo.
                TrackScenery.BoardLook = look;
                Cache.Clear();
                var ctx = new SceneryContext { raceDistanceM = 402f, shutdownEndM = 402f + track.GetShutdownLengthM(RaceDistance.M402),
                    roadStartM = -60f };
                ctx.roadEndM = ctx.shutdownEndM + 80f;
                SceneryPlan plan = TrackScenery.Build(track, ctx);
                Png.WritePng(Path.Combine(outDir, "cena_" + name + ".png"),
                    Frame(plan, player, rival, 60f, 61.5f, 34f, 35f, 0.7f, 0f, 3f));
                Png.WritePng(Path.Combine(outDir, "cena_" + name + "_aberta.png"),
                    Frame(plan, player, rival, 30f, 31f, 25f, 25f, 0.5f, 0f, 2f, 6.6f));

                if (look == SponsorLook.Luminosa)
                {
                    plan.night = true;
                    plan.light = PreviewNight;
                    Cache.Clear();
                    Png.WritePng(Path.Combine(outDir, "cena_luminosa_noite.png"),
                        Frame(plan, player, rival, 60f, 61.5f, 34f, 35f, 0.7f, 0f, 3f, Ortho, PreviewNight));
                    Png.WritePng(Path.Combine(outDir, "cena_luminosa_noite_aberta.png"),
                        Frame(plan, player, rival, 30f, 31f, 25f, 25f, 0.5f, 0f, 2f, 6.6f, PreviewNight));
                }

                Console.WriteLine(name);
            }

            TrackScenery.BoardLook = chosen;
            Cache.Clear();
            return 0;
        }
    }
}
