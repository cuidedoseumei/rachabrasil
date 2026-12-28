using System;
using System.Collections.Generic;
using System.IO;
using RachaBrasil.Data;
using RachaBrasil.Game;
using UnityEngine;

namespace RachaBrasil.TrackStudio
{
    public static partial class Program
    {
        /// <summary>Carro de perfil, montado com as rodas, sem fundo, na resolução do desenho.</summary>
        public static PixelCanvas CarCutout(CarData car, bool slick)
        {
            CarSideArt art = PlaceholderArt.CreateCarSide(car, slick);
            float ppu = art.body.pixelsPerUnit;
            var canvas = new PixelCanvas(art.body.texture.width + 8, art.body.texture.height + 8);
            float px = 4 + art.body.normalizedPivot.x * art.body.texture.width;
            SceneryArt.Blit(canvas, FromTexture(art.body.texture), 4,
                Mathf.RoundToInt(2f - art.body.normalizedPivot.y * art.body.texture.height));
            PixelCanvas wheel = FromTexture(art.wheel.texture);
            foreach (Vector2 axle in new[] { art.rearAxle, art.frontAxle })
                SceneryArt.Blit(canvas, wheel, Mathf.RoundToInt(px + axle.x * ppu - wheel.Width * 0.5f),
                    Mathf.RoundToInt(2f + axle.y * ppu - wheel.Height * 0.5f));
            return canvas;
        }

        public static void Scene(string file, string trackId, string near, string far, float nearFront, float farFront, float lead, float ortho)
        {
            Cache.Clear();
            TrackData track = StarterCatalog.CreateTracks().Find(t => t.id == trackId);
            List<CarData> cars = StarterCatalog.CreateCars();
            float distance = track.supports402 ? 402f : 201f;
            var ctx = new SceneryContext
            {
                raceDistanceM = distance, shutdownEndM = distance + 500f, roadStartM = -60f, roadEndM = distance + 580f
            };
            float speed = nearFront > 5f ? 34f : 0f;
            Png.WritePng(file, Frame(TrackScenery.Build(track, ctx), cars.Find(c => c.id == near), cars.Find(c => c.id == far),
                nearFront, farFront, speed, speed, 0.8f, 0f, lead, ortho));
        }

        public static void PostoWide(string dir, PostoMood mood, float x, float y, float ortho, string suffix)
        {
            Cache.Clear();
            SceneryPlan plan = PostoScenery.Build(mood, StarterCatalog.CreateCars(), "fusqueta");
            Png.WritePng(Path.Combine(dir, "posto_" + mood.ToString().ToLowerInvariant() + "_" + suffix + ".png"),
                PostoFrame(plan, PostoItems(plan), x, y, ortho, 3f, 99999, true));
        }
    }

    public static partial class Program
    {
        /// <summary>
        /// Quadros da pista passando, sem carros, para os vídeos: o carro é desenhado depois, com a roda girando.
        /// Um quadro por posição (m); a câmera segue o carro. Escreve também a altura do chão da raia de perto.
        /// </summary>
        public static void Corrida(string dir, string trackId, float[] fronts, int de, int ate)
        {
            Directory.CreateDirectory(dir);
            TrackData track = StarterCatalog.CreateTracks().Find(t => t.id == trackId);
            CarData car = StarterCatalog.CreateCars()[0];
            var ctx = new SceneryContext { raceDistanceM = 402f, shutdownEndM = 902f, roadStartM = -60f, roadEndM = 982f };
            SceneryPlan plan = TrackScenery.Build(track, ctx);
            const float away = 40f;
            for (int i = de; i < Math.Min(ate, fronts.Length); i++)
                Png.WritePng(Path.Combine(dir, i.ToString("000") + ".png"),
                    Crop(Frame(plan, car, car, fronts[i] - away, fronts[i] - away, 30f, 30f, 0.9f, 0f, away), 1570));
            float ground = (-TrackLayout.LaneLateralM * TrackScenery.DepthScale - (CameraCenterY - Ortho)) * SceneryArt.Ppu;
            File.WriteAllText(Path.Combine(dir, "chao.txt"), ground.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
    }

    public static class FbArte
    {
        public static void Main(string[] args)
        {
            string dir = args[0];
            if (args.Length > 4 && args[1] == "corrida")
            {
                // <pasta> corrida <pista> <aceleração m/s²> <quadros> [velocidade máxima m/s] [do quadro] [até o quadro]
                var inv = System.Globalization.CultureInfo.InvariantCulture;
                float a = float.Parse(args[3], inv), max = args.Length > 5 ? float.Parse(args[5], inv) : 999f, v = 0f;
                var fronts = new float[int.Parse(args[4])];
                for (int i = 1; i < fronts.Length; i++)
                {
                    float antes = v;
                    v = Math.Min(max, v + a / 30f);
                    fronts[i] = fronts[i - 1] + (antes + v) / 60f;
                }
                Program.Corrida(dir, args[2], fronts, args.Length > 6 ? int.Parse(args[6]) : 0, args.Length > 7 ? int.Parse(args[7]) : fronts.Length);
                return;
            }

            string cars = Path.Combine(dir, "carros");
            Directory.CreateDirectory(cars);
            foreach (CarData car in StarterCatalog.CreateCars())
                Png.WritePng(Path.Combine(cars, car.id + ".png"), Program.CarCutout(car, false));

            foreach (PostoMood mood in (PostoMood[])Enum.GetValues(typeof(PostoMood)))
                foreach (PostoShot s in PostoScenery.Shots)
                    if (s.id == "menu") Program.PostoWide(dir, mood, s.x, s.y, 8.6f, "largo");

            Program.Scene(Path.Combine(dir, "dia_opalao_mavericao.png"), "velopark", "opalao_4100", "mavericao_v8", -1.0f, -0.6f, 3.4f, 5.4f);
            Program.Scene(Path.Combine(dir, "dia_correndo.png"), "velopark", "chevettao_tubarao", "brasilinha_1600", 60f, 61.5f, 1.5f, 5.4f);
            Program.Scene(Path.Combine(dir, "passo_burnout.png"), "velopark", "chevettao_tubarao", "brasilinha_1600", -6.0f, -7.0f, 0.4f, 4.6f);
            Program.Scene(Path.Combine(dir, "passo_largada.png"), "velopark", "chevettao_tubarao", "brasilinha_1600", -0.2f, -0.2f, 3.6f, 4.6f);
            Program.Scene(Path.Combine(dir, "passo_puxada.png"), "velopark", "chevettao_tubarao", "brasilinha_1600", 60f, 57.5f, 0.5f, 4.6f);
            Program.Scene(Path.Combine(dir, "passo_chegada.png"), "velopark", "chevettao_tubarao", "brasilinha_1600", 403.5f, 400.2f, 0.2f, 4.6f);
            Program.Scene(Path.Combine(dir, "aeroporto_noite.png"), "aeroporto_abandonado", "mavericao_v8", "opalao_4100", -1.0f, -0.6f, 3.4f, 5.4f);
        }
    }
}
