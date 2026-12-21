using System;
using System.Collections.Generic;
using System.IO;
using RachaBrasil.Game;
using UnityEngine;

namespace RachaBrasil.TrackStudio
{
    public static partial class Program
    {
        public static int Main(string[] args)
        {
            string outDir = args.Length > 0 ? args[0] : "track-studio";
            string only = args.Length > 1 ? args[1] : null;
            Directory.CreateDirectory(outDir);

            if (only == "pessoas")
            {
                Png.WritePng(Path.Combine(outDir, "pessoas.png"), PeopleSheet());
                Console.WriteLine("pessoas.png");
                return 0;
            }

            if (only == "medir") return Measure();
            if (only == "placas") return RenderBoards(outDir);
            if (only == "posto" || only == "posto-web") return RenderPosto(outDir, only == "posto-web");

            return RenderTracks(outDir, only);
        }

        private static PixelCanvas PeopleSheet()
        {
            var light = new Color32(255, 255, 255, 255);
            var screen = new Color32(170, 220, 255, 255);
            var poses = (CrowdPose[])Enum.GetValues(typeof(CrowdPose));
            var parts = new List<PixelCanvas>();
            for (int seed = 0; seed < 8; seed++)
            {
                PersonLook look = PersonLook.Random(seed * 7 + 3);
                look.prop = PersonProp.Flag;
                foreach (CrowdPose pose in poses) parts.Add(Zoom(PersonArt.DrawCrowd(look, pose, screen), 3));
            }

            var near = new List<PixelCanvas>();
            var nearPoses = (NearPose[])Enum.GetValues(typeof(NearPose));
            for (int seed = 0; seed < 3; seed++)
            {
                PersonLook look = PersonLook.Random(seed * 13 + 1);
                foreach (NearPose pose in nearPoses) near.Add(PersonArt.DrawNear(look, pose, screen));
            }

            near.Add(PersonArt.DrawNear(PersonLook.Staff(4, new Color32(250, 120, 20, 255), "FISCAL"), NearPose.Idle, screen));
            near.Add(PersonArt.DrawNear(PersonLook.Staff(9, new Color32(200, 30, 30, 255), "BOMBEIRO"), NearPose.HandsOnHips, screen));
            near.Add(PersonArt.DrawPhotographer(PersonLook.Staff(5, new Color32(40, 40, 46, 255), "FOTO"), true));
            near.Add(PersonArt.DrawFlagman(PersonLook.Random(77)));

            PixelCanvas top = Grid(parts, poses.Length, 6, new Color32(92, 96, 108, 255));
            PixelCanvas bottom = Grid(near, nearPoses.Length + 1, 10, new Color32(70, 120, 62, 255));
            var sheet = new PixelCanvas(Mathf.Max(top.Width, bottom.Width), top.Height + bottom.Height);
            sheet.Clear(new Color32(40, 40, 44, 255));
            SceneryArt.Blit(sheet, bottom, 0, 0);
            SceneryArt.Blit(sheet, top, 0, bottom.Height);
            return sheet;
        }

        public static PixelCanvas Zoom(PixelCanvas source, int factor)
        {
            var canvas = new PixelCanvas(source.Width * factor, source.Height * factor);
            for (int y = 0; y < canvas.Height; y++)
                for (int x = 0; x < canvas.Width; x++)
                    canvas.Pixels[y * canvas.Width + x] = source.Pixels[(y / factor) * source.Width + x / factor];
            return canvas;
        }

        public static PixelCanvas Grid(List<PixelCanvas> parts, int columns, int gap, Color32 background)
        {
            int cellW = 0;
            int cellH = 0;
            foreach (PixelCanvas part in parts)
            {
                cellW = Mathf.Max(cellW, part.Width);
                cellH = Mathf.Max(cellH, part.Height);
            }

            int rows = (parts.Count + columns - 1) / columns;
            var canvas = new PixelCanvas(columns * (cellW + gap) + gap, rows * (cellH + gap) + gap);
            canvas.Clear(background);
            for (int i = 0; i < parts.Count; i++)
            {
                int column = i % columns;
                int row = i / columns;
                int x = gap + column * (cellW + gap) + (cellW - parts[i].Width) / 2;
                int y = canvas.Height - (row + 1) * (cellH + gap);
                SceneryArt.Blit(canvas, parts[i], x, y);
            }

            return canvas;
        }
    }
}
