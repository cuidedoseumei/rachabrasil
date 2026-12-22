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

    public static class FbArte
    {
        public static void Main(string[] args)
        {
            string dir = args[0];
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
