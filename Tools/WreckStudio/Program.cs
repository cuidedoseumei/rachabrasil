using System;
using System.Collections.Generic;
using System.IO;
using RachaBrasil.Audio;
using RachaBrasil.Data;
using RachaBrasil.Game;
using RachaBrasil.Race;
using RachaBrasil.TrackStudio;
using UnityEngine;

namespace RachaBrasil.WreckStudio
{
    /// <summary>
    /// Estúdio das quebras. Grava em WAV cada som de quebra (o instante, os avisos e o que fica
    /// soando depois) e desenha cenas paradas com a arte do jogo — o carro quebrado, fogo, fumaça
    /// colorida, óleo na pista e peças — para conferir sem abrir o Unity.
    ///
    ///   dotnet run --project Tools/WreckStudio -- [pasta de saída]
    /// </summary>
    public static class Program
    {
        private const float Ppu = 96f;
        private const float DepthScale = 0.5f;

        public static int Main(string[] args)
        {
            string outDir = args.Length > 0 ? args[0] : "wreck-studio";
            Directory.CreateDirectory(outDir);
            WriteSounds(Path.Combine(outDir, "sons"));
            WriteScenes(outDir);
            Console.WriteLine("Pronto em " + Path.GetFullPath(outDir));
            return 0;
        }

        // =====================================================================
        //  SONS
        // =====================================================================

        private static void WriteSounds(string dir)
        {
            Directory.CreateDirectory(dir);
            Sfx[] shots =
            {
                Sfx.RodThrough, Sfx.PistonHoled, Sfx.GasketBlown, Sfx.ValveDropped, Sfx.NitroExplosion, Sfx.GearboxGrenade,
                Sfx.AxleSnap, Sfx.TurboGrenade, Sfx.CrankSnap, Sfx.BlockCrack, Sfx.HeadCrack, Sfx.CrowdGasp, Sfx.FireWhoosh,
                Sfx.EngineBlow
            };
            foreach (Sfx id in shots) WriteWav(Path.Combine(dir, id + ".wav"), SoundSynth.Create(id));

            SoundLoop[] loops =
            {
                SoundLoop.SymptomKnock, SoundLoop.SymptomPing, SoundLoop.SymptomGearWhine, SoundLoop.SymptomTurboScreech,
                SoundLoop.SymptomHiss, SoundLoop.FireCrackle, SoundLoop.SteamHiss, SoundLoop.BrokenRattle
            };
            foreach (SoundLoop id in loops) WriteWav(Path.Combine(dir, id + ".wav"), Repeat(SoundSynth.Create(id), 3.5f));

            // O sintoma subindo de giro (como numa puxada): 2500 → 6500 rpm em 3 s.
            WriteWav(Path.Combine(dir, "SymptomKnock_puxada.wav"), Sweep(SoundSynth.Create(SoundLoop.SymptomKnock), 3f, 2500f / 3000f,
                6500f / 3000f));
            Console.WriteLine("Sons em " + dir);
        }

        private static float[] Repeat(float[] loop, float seconds)
        {
            int n = (int)(seconds * SoundSynth.SampleRate);
            var data = new float[n];
            for (int i = 0; i < n; i++) data[i] = loop[i % loop.Length];
            int edge = SoundSynth.SampleRate / 50;
            for (int i = 0; i < edge; i++)
            {
                data[i] *= (float)i / edge;
                data[n - 1 - i] *= (float)i / edge;
            }

            return data;
        }

        /// <summary>Toca o laço com a afinação subindo (como o jogo faz com o giro).</summary>
        private static float[] Sweep(float[] loop, float seconds, float fromPitch, float toPitch)
        {
            int n = (int)(seconds * SoundSynth.SampleRate);
            var data = new float[n];
            double position = 0.0;
            for (int i = 0; i < n; i++)
            {
                double pitch = fromPitch + (toPitch - fromPitch) * i / n;
                int a = (int)position % loop.Length;
                int b = (a + 1) % loop.Length;
                double frac = position - Math.Floor(position);
                data[i] = (float)(loop[a] * (1.0 - frac) + loop[b] * frac);
                position += pitch;
            }

            return data;
        }

        private static void WriteWav(string path, float[] data)
        {
            using (var file = File.Create(path))
            using (var writer = new BinaryWriter(file))
            {
                int bytes = data.Length * 2;
                writer.Write(new[] { 'R', 'I', 'F', 'F' });
                writer.Write(36 + bytes);
                writer.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(SoundSynth.SampleRate);
                writer.Write(SoundSynth.SampleRate * 2);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write(new[] { 'd', 'a', 't', 'a' });
                writer.Write(bytes);
                foreach (float sample in data)
                    writer.Write((short)Math.Round(Math.Max(-1f, Math.Min(1f, sample)) * 32000f));
            }
        }

        // =====================================================================
        //  CENAS
        // =====================================================================

        private sealed class Scene
        {
            public string title;
            public string carId;
            public FailureType failure;
            public bool fire;
            /// <summary>O carro já parou (poça) ou ainda está rolando (riscos de óleo atrás).</summary>
            public bool stopped;
        }

        private static void WriteScenes(string outDir)
        {
            var scenes = new[]
            {
                new Scene { title = "biela", carId = "opalao_4100", failure = FailureType.BielaQuebrada, fire = true, stopped = true },
                new Scene { title = "junta", carId = "chevettao_tubarao", failure = FailureType.JuntaQueimada, stopped = true },
                new Scene { title = "turbina", carId = "golzera_quadrado_ap", failure = FailureType.TurbinaEstourou, stopped = false },
                new Scene { title = "bloco_fusca", carId = "fusqueta_1600", failure = FailureType.BlocoRachado, stopped = true },
                new Scene { title = "cambio", carId = "mavericao_v8", failure = FailureType.CambioQuebrado, stopped = false },
                new Scene { title = "nitro", carId = "dodjao_charger", failure = FailureType.MotorExplodiu, fire = true, stopped = false }
            };

            List<CarData> cars = StarterCatalog.CreateCars();
            var panels = new List<PixelCanvas>();
            foreach (Scene scene in scenes)
            {
                CarData car = cars.Find(c => c.id == scene.carId);
                PixelCanvas panel = DrawScene(car, scene);
                PixelCanvas big = Scale(panel, 2);
                Png.WritePng(Path.Combine(outDir, "cena_" + scene.title + ".png"), big);
                panels.Add(panel);
            }

            Console.WriteLine(panels.Count + " cenas em " + outDir);
        }

        private const int SceneW = 864;  // 9 m
        private const int SceneH = 336;  // 3,5 m
        private const float GroundY = 0.55f; // pista do carro na tela (m)

        private static PixelCanvas DrawScene(CarData car, Scene scene)
        {
            var rng = new System.Random(scene.title.GetHashCode() & 0x7fffffff);
            var canvas = new PixelCanvas(SceneW, SceneH);
            canvas.Clear(new Color32(120, 152, 186, 255));
            // Mureta e asfalto.
            canvas.FillRect(0, (int)((GroundY + 0.55f) * Ppu), SceneW, 26, new Color32(150, 150, 146, 255));
            canvas.FillRect(0, 0, SceneW, (int)((GroundY + 0.55f) * Ppu), new Color32(64, 66, 70, 255));
            for (int x = 0; x < SceneW; x += 7)
                for (int y = 0; y < (GroundY + 0.55f) * Ppu; y += 5)
                    if (((x * 13 + y * 7) % 11) == 0) canvas.SetPixel(x, y, new Color32(74, 76, 80, 255));

            CarSideArt art = PlaceholderArt.CreateCarSide(car, false);
            float carX = scene.stopped ? 5.2f : 5.6f;
            bool rearEngine = car.bodyStyle == CarBodyStyle.Besouro;
            float engineX = rearEngine ? art.rearAxle.x - 0.30f : art.frontAxle.x - 0.15f;
            float hoodY = art.heightM * (rearEngine ? 0.58f : 0.62f);
            BreakdownProfile profile = BreakdownEffects.For(scene.failure);
            float leakX = profile.leakFrom == LeakSource.Gearbox
                ? (rearEngine ? art.rearAxle.x + 0.15f : engineX - 0.95f)
                : (profile.leakFrom == LeakSource.Differential ? art.rearAxle.x : engineX);

            // ---- chão: riscos de óleo atrás (rolando) ou poça embaixo (parado)
            if (profile.fluid != FluidKind.None)
            {
                PixelCanvas drop = WreckArt.DrawDrop(profile.fluid);
                int drops = scene.stopped ? 26 : 40;
                for (int i = 0; i < drops; i++)
                {
                    float back = (float)rng.NextDouble() * (scene.stopped ? 4.5f : 5.4f) + (scene.stopped ? 0.6f : 0f);
                    float smear = scene.stopped ? 0.12f : 0.32f;
                    DrawSprite(canvas, drop, 0.5f, 0.5f, carX + leakX - back, GroundY + R(rng, -0.35f, 0.35f) * DepthScale,
                        smear / (WreckArt.DropWidth / Ppu), 0.07f * DepthScale / (WreckArt.DropHeight / Ppu), White, 0f);
                }

                if (scene.stopped)
                {
                    float radius = BreakdownEffects.PuddleRadiusM(profile, 6f);
                    float s = radius / WreckArt.PuddleRadiusM;
                    DrawSprite(canvas, WreckArt.DrawPuddle(profile.fluid), 0.5f, 0.5f, carX + leakX, GroundY, s, s, White, 0f);
                }
            }

            // ---- peças no chão
            for (int i = 0; i < profile.debris; i++)
                DrawSprite(canvas, WreckArt.DrawDebris(i), 0.5f, 0.5f, carX + leakX - R(rng, 0.3f, 4.5f),
                    GroundY + R(rng, -0.5f, 0.4f) * DepthScale, 1f, 1f, White, 0f);

            // ---- carro (chamuscado com fogo)
            Color tint = scene.fire ? new Color(0.62f, 0.62f, 0.62f, 1f) : White;
            DrawSprite(canvas, art.body, carX, GroundY, tint);
            DrawSprite(canvas, art.wheel, carX + art.rearAxle.x, GroundY + art.rearAxle.y, White);
            DrawSprite(canvas, art.wheel, carX + art.frontAxle.x, GroundY + art.frontAxle.y, White);

            // ---- fumaça do escape
            PixelCanvas puff = PlaceholderArt.DrawSmokePuff();
            float tail = Math.Min(art.rearAxle.x, art.frontAxle.x) - 0.8f;
            if (profile.exhaustSmoke01 > 0f)
            {
                Color smoke = TintOf(profile.exhaustSmoke);
                int count = (int)(18 * profile.exhaustSmoke01);
                for (int i = 0; i < count; i++)
                {
                    float t = (float)i / count;
                    float size = 0.35f + t * 1.1f;
                    DrawSprite(canvas, puff, 0.5f, 0.5f, carX + tail - t * (scene.stopped ? 1.2f : 4f) + R(rng, -0.2f, 0.2f),
                        GroundY + 0.25f + t * (scene.stopped ? 1.6f : 0.9f) + R(rng, -0.1f, 0.1f), size / 1f, size / 1f,
                        Fade(smoke, 0.55f * (1f - t * 0.7f)), 0f, 16f);
                }
            }

            // ---- fumaça (ou vapor) do cofre
            float hoodAmount = Math.Max(profile.hoodSmoke01, scene.fire ? 0.9f : 0f);
            if (hoodAmount > 0f)
            {
                Color smoke = scene.fire ? TintOf(SmokeTint.Black) : TintOf(profile.hoodSmoke);
                int count = (int)(22 * hoodAmount);
                for (int i = 0; i < count; i++)
                {
                    float t = (float)i / count;
                    float size = 0.35f + t * 1.2f;
                    float drift = scene.stopped ? R(rng, -0.4f, 0.6f) * t : -t * 2.8f;
                    DrawSprite(canvas, puff, 0.5f, 0.5f, carX + engineX + drift + R(rng, -0.3f, 0.3f),
                        GroundY + hoodY + 0.15f + t * 1.9f, size, size, Fade(smoke, 0.6f * (1f - t * 0.6f)), 0f, 16f);
                }
            }

            // ---- fogo no cofre
            if (scene.fire)
            {
                DrawSprite(canvas, puff, 0.5f, 0.5f, carX + engineX, GroundY + hoodY + 0.25f, 2.4f, 2.0f, new Color(1f, 0.55f, 0.18f, 0.06f), 0f, 16f);
                for (int i = 0; i < 14; i++)
                {
                    float x = carX + engineX + R(rng, -0.45f, 0.45f);
                    float lift = R(rng, -0.05f, 0.35f);
                    float s = R(rng, 0.7f, 1.3f);
                    float age = R(rng, 0f, 0.8f);
                    var color = new Color(1f, 1f - 0.45f * age, 1f - 0.6f * age, 1f - age * 0.5f);
                    DrawSprite(canvas, WreckArt.DrawFlame(i), 0.5f, 0f, x, GroundY + hoodY - 0.06f + lift, s, s, color, 0f);
                }
            }

            // ---- faíscas (câmbio arrastando, explosão)
            if (profile.sparks > 0 && !scene.stopped)
            {
                PixelCanvas spark = WreckArt.DrawSpark();
                for (int i = 0; i < profile.sparks; i++)
                    DrawSprite(canvas, spark, 1f, 0.5f, carX + leakX - R(rng, 0.2f, 1.8f), GroundY + R(rng, 0.02f, 0.6f),
                        R(rng, 1.2f, 2.4f), 1f, White, R(rng, 10f, 40f));
            }

            return canvas;
        }

        // =====================================================================
        //  DESENHO
        // =====================================================================

        private static readonly Color White = new Color(1f, 1f, 1f, 1f);

        private static float R(System.Random rng, float min, float max)
        {
            return min + (float)rng.NextDouble() * (max - min);
        }

        private static Color Fade(Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }

        private static Color TintOf(SmokeTint tint)
        {
            switch (tint)
            {
                case SmokeTint.White: return new Color(1f, 1f, 1f, 1f);
                case SmokeTint.Blue: return new Color(0.66f, 0.74f, 0.92f, 1f);
                case SmokeTint.Grey: return new Color(0.58f, 0.58f, 0.60f, 1f);
                case SmokeTint.Black: return new Color(0.17f, 0.16f, 0.16f, 1f);
                default: return new Color(0.8f, 0.8f, 0.8f, 1f);
            }
        }

        private static void DrawSprite(PixelCanvas target, Sprite sprite, float worldX, float worldY, Color tint)
        {
            var source = new PixelCanvas(sprite.texture.width, sprite.texture.height);
            Array.Copy(sprite.texture.pixels, source.Pixels, source.Pixels.Length);
            DrawSprite(target, source, sprite.normalizedPivot.x, sprite.normalizedPivot.y, worldX, worldY, 1f, 1f, tint, 0f,
                sprite.pixelsPerUnit);
        }

        /// <summary>
        /// Desenha um sprite (desenhado a 96 px/m, ou a <paramref name="spritePpu"/>) com pivô,
        /// escala, cor e rotação, como o SpriteRenderer faria.
        /// </summary>
        private static void DrawSprite(PixelCanvas target, PixelCanvas source, float pivotX, float pivotY, float worldX,
            float worldY, float scaleX, float scaleY, Color tint, float rotationDeg, float spritePpu = Ppu)
        {
            float sx = scaleX * Ppu / spritePpu;
            float sy = scaleY * Ppu / spritePpu;
            float cx = worldX * Ppu;
            float cy = worldY * Ppu;
            float rad = rotationDeg * Mathf.PI / 180f;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            float halfDiag = (source.Width * Math.Abs(sx) + source.Height * Math.Abs(sy));
            int x0 = (int)(cx - halfDiag), x1 = (int)(cx + halfDiag);
            int y0 = (int)(cy - halfDiag), y1 = (int)(cy + halfDiag);
            for (int py = Math.Max(0, y0); py <= Math.Min(target.Height - 1, y1); py++)
            {
                for (int px = Math.Max(0, x0); px <= Math.Min(target.Width - 1, x1); px++)
                {
                    float dx = px + 0.5f - cx;
                    float dy = py + 0.5f - cy;
                    float lx = (dx * cos + dy * sin) / sx + pivotX * source.Width;
                    float ly = (-dx * sin + dy * cos) / sy + pivotY * source.Height;
                    int ix = (int)Math.Floor(lx);
                    int iy = (int)Math.Floor(ly);
                    if (ix < 0 || iy < 0 || ix >= source.Width || iy >= source.Height) continue;
                    Color32 c = source.Pixels[iy * source.Width + ix];
                    if (c.a == 0) continue;
                    float a = c.a / 255f * tint.a;
                    Color32 under = target.Pixels[py * target.Width + px];
                    target.Pixels[py * target.Width + px] = new Color32(
                        (byte)(c.r * tint.r * a + under.r * (1f - a)),
                        (byte)(c.g * tint.g * a + under.g * (1f - a)),
                        (byte)(c.b * tint.b * a + under.b * (1f - a)),
                        255);
                }
            }
        }

        private static PixelCanvas Scale(PixelCanvas source, int factor)
        {
            var canvas = new PixelCanvas(source.Width * factor, source.Height * factor);
            for (int y = 0; y < canvas.Height; y++)
                for (int x = 0; x < canvas.Width; x++)
                    canvas.Pixels[y * canvas.Width + x] = source.Pixels[(y / factor) * source.Width + x / factor];
            return canvas;
        }
    }
}
