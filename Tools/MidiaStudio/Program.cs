using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using RachaBrasil.Data;
using RachaBrasil.Game;
using RachaBrasil.TrackStudio;
using UnityEngine;

namespace RachaBrasil.MidiaStudio
{
    /// <summary>
    /// Exporta a arte do jogo para o motor de divulgação (Tools/MidiaStudio/web):
    ///   carros.json, recortes/id.png (carro montado, fundo transparente, 4x), corpo_id.png e roda_id.png;
    ///   cena_*.json + cena_*.png (pistas e posto: camadas num atlas, sem os carros da corrida).
    /// Tudo sai do mesmo código que desenha o jogo.
    /// </summary>
    public static class Program
    {
        private const int CutoutZoom = 4;

        /// <summary>Quem estaciona no posto, da vaga de destaque para as outras (só carros de uso livre).</summary>
        private static readonly string[] PostoCars =
        {
            "fusqueta_1600", "chevettao_tubarao", "opalao_4100", "mavericao_v8", "golzera_quadrado_ap",
            "uninho_bota", "omegao_cd", "monzao_sr", "brasilinha_1600", "calibrao_16v"
        };

        private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
        };

        private static readonly JsonSerializerOptions JsonCompact = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static int Main(string[] args)
        {
            string outDir = args.Length > 0 ? args[0] : "midia-kit";
            Directory.CreateDirectory(Path.Combine(outDir, "recortes"));
            List<CarData> cars = StarterCatalog.CreateCars();
            ExportCars(outDir, cars);
            CleanTexts();

            foreach (TrackData track in StarterCatalog.CreateTracks())
            {
                var ctx = new SceneryContext { raceDistanceM = 201f, shutdownEndM = 420f, roadStartM = -60f, roadEndM = 440f };
                SceneryPlan plan = TrackScenery.Build(track, ctx);
                CleanFascia(plan);
                ExportScene(outDir, "cena_" + track.id, plan, track.displayName);
            }

            var parked = new List<CarData>();
            foreach (string id in PostoCars) parked.Add(cars.Find(c => c.id == id));
            foreach (PostoMood mood in (PostoMood[])Enum.GetValues(typeof(PostoMood)))
                ExportScene(outDir, "cena_posto_" + mood.ToString().ToLowerInvariant(),
                    PostoScenery.Build(mood, parked, PostoCars[0]), "Posto Racha Brasil");
            return 0;
        }

        // ------------------------------------------------------------ textos com nome real

        /// <summary>Troca, só na memória, textos do cenário que não podem ir para a divulgação.</summary>
        private static void CleanTexts()
        {
            var field = typeof(TrackScenery).GetField("Banners", BindingFlags.NonPublic | BindingFlags.Static);
            var banners = field != null ? field.GetValue(null) as string[] : null;
            if (banners == null) throw new InvalidOperationException("TrackScenery.Banners mudou: revise CleanTexts.");
            for (int i = 0; i < banners.Length; i++)
                if (banners[i].Contains("FUSCA")) banners[i] = "FUSQUETA É VIDA";

            // Telefone de placa pode ser de alguém de verdade: sai da divulgação.
            foreach (SponsorArt.Sponsor sponsor in SponsorArt.Sponsors)
            {
                int tel = sponsor.line2 != null ? sponsor.line2.IndexOf(" - TEL", StringComparison.Ordinal) : -1;
                if (tel >= 0) sponsor.line2 = sponsor.line2.Substring(0, tel);
                // "Leite Ninho" é marca de verdade.
                if (sponsor.line2 != null) sponsor.line2 = sponsor.line2.Replace("LEITE NINHO", "LEITE EM PÓ");
            }
        }

        /// <summary>A testeira da arquibancada só leva o nome do jogo.</summary>
        private static void CleanFascia(SceneryPlan plan)
        {
            foreach (SceneryStrip strip in plan.strips)
            {
                object closure = strip.draw.Target;
                if (closure == null) continue;
                foreach (FieldInfo field in closure.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    var spec = field.GetValue(closure) as StandsSpec;
                    if (spec != null && !string.IsNullOrEmpty(spec.fasciaText)) spec.fasciaText = "RACHA BRASIL";
                }
            }
        }

        // ------------------------------------------------------------ carros

        private static void ExportCars(string outDir, List<CarData> cars)
        {
            var list = new List<object>();
            foreach (CarData car in cars)
            {
                CarSideArt art = PlaceholderArt.CreateCarSide(car, false);
                PixelCanvas body = FromTexture(art.body.texture);
                PixelCanvas wheel = FromTexture(art.wheel.texture);
                float ppu = art.body.pixelsPerUnit;
                float pivotX = art.body.normalizedPivot.x * body.Width;
                float pivotY = art.body.normalizedPivot.y * body.Height;
                Png.WritePng(Path.Combine(outDir, "corpo_" + car.id + ".png"), body);
                Png.WritePng(Path.Combine(outDir, "roda_" + car.id + ".png"), wheel);

                const int pad = 24;
                var whole = new PixelCanvas(body.Width + pad * 2, body.Height + pad * 2);
                SceneryArt.Blit(whole, body, pad, pad);
                foreach (Vector2 axle in new[] { art.rearAxle, art.frontAxle })
                    SceneryArt.Blit(whole, wheel, Mathf.RoundToInt(pad + pivotX + axle.x * ppu - wheel.Width * 0.5f),
                        Mathf.RoundToInt(pad + pivotY + axle.y * ppu - wheel.Height * 0.5f));
                var pivot = new Vector2(0.5f, 0f);
                PixelCanvas cut = Zoom(SceneryArt.Trim(whole, ref pivot), CutoutZoom);
                Png.WritePng(Path.Combine(outDir, "recortes", car.id + ".png"), cut);

                string uso = Uso.De(car.id, out string motivo);
                list.Add(new
                {
                    id = car.id, nome = car.displayName, ano = car.year, nomeComAno = car.NameWithYear,
                    divulgacao = uso, motivo,
                    comprimentoM = R(art.lengthM), alturaM = R(art.heightM),
                    recorte = new[] { cut.Width, cut.Height },
                    ppu, pivo = new[] { R(pivotX), R(pivotY) },
                    traseiro = new[] { R(art.rearAxle.x), R(art.rearAxle.y) },
                    dianteiro = new[] { R(art.frontAxle.x), R(art.frontAxle.y) },
                    raioRodaM = R(art.wheelRadiusM)
                });
            }

            File.WriteAllText(Path.Combine(outDir, "carros.json"), JsonSerializer.Serialize(list, Json));
            Console.WriteLine("{0} carros", list.Count);
        }

        private static double R(float v)
        {
            return Math.Round(v, 4);
        }

        private static PixelCanvas FromTexture(Texture2D texture)
        {
            var c = new PixelCanvas(texture.width, texture.height);
            Array.Copy(texture.pixels, c.Pixels, c.Pixels.Length);
            return c;
        }

        private static PixelCanvas Zoom(PixelCanvas source, int factor)
        {
            var c = new PixelCanvas(source.Width * factor, source.Height * factor);
            for (int y = 0; y < c.Height; y++)
                for (int x = 0; x < c.Width; x++)
                    c.Pixels[y * c.Width + x] = source.Pixels[(y / factor) * source.Width + x / factor];
            return c;
        }

        // ------------------------------------------------------------ cenas

        private sealed class Atlas
        {
            public readonly Dictionary<string, PixelCanvas> pieces = new Dictionary<string, PixelCanvas>();

            public PixelCanvas Get(string key, Func<PixelCanvas> draw)
            {
                if (!pieces.TryGetValue(key, out PixelCanvas canvas)) pieces[key] = canvas = draw();
                return canvas;
            }
        }

        private static void ExportScene(string outDir, string name, SceneryPlan plan, string title)
        {
            var atlas = new Atlas();
            var strips = new List<object>();
            foreach (SceneryStrip s in plan.strips)
            {
                PixelCanvas c = atlas.Get(s.key, s.draw);
                strips.Add(new
                {
                    k = s.key, p = s.parallax, y = R(s.y - s.pivotY * c.Height / SceneryArt.Ppu), o = s.order,
                    de = R(s.fromM), ate = R(s.toM)
                });
            }

            var props = new List<object>();
            foreach (SceneryProp prop in plan.props)
            {
                // Carro parado que não pode aparecer em divulgação fica de fora.
                if (prop.key.StartsWith("parado_"))
                {
                    string id = prop.key.Substring(7, prop.key.LastIndexOf('_') - 7);
                    if (Uso.De(id, out _) != "livre") continue;
                }

                var keys = new string[prop.frames.Length];
                PixelCanvas first = null;
                for (int i = 0; i < keys.Length; i++)
                {
                    keys[i] = prop.key + "#" + i;
                    PixelCanvas c = atlas.Get(keys[i], prop.frames[i]);
                    if (i == 0) first = c;
                }

                props.Add(new
                {
                    k = keys, x = R(prop.along), ox = R(-prop.pivot.x * first.Width / SceneryArt.Ppu),
                    y = R(prop.y - prop.pivot.y * first.Height / SceneryArt.Ppu), o = prop.order, p = prop.parallax,
                    m = prop.motion.ToString(), f = R(prop.phase), g = prop.group ?? ""
                });
            }

            List<object> crowd = People(plan, plan.crowd, atlas);
            List<object> people = People(plan, plan.people, atlas);
            atlas.Get("arvore", PropArt.DrawChristmasTree);
            atlas.Get("largador", () => PersonArt.DrawFlagman(PersonLook.Random(77).Lit(plan.light)));

            Dictionary<string, int[]> rects = Pack(atlas, Path.Combine(outDir, name + ".png"));
            var scene = new
            {
                titulo = title, noite = plan.night, ppu = SceneryArt.Ppu,
                ceuTopo = Rgb(plan.skyTop), ceuBase = Rgb(plan.skyBottom), luz = Rgb(plan.light),
                torcidaP = plan.crowdParallax, torcidaM = plan.crowdTileM,
                pessoaPe = PersonArt.NearFootY, torcedorX = PersonArt.CrowdCenterX, torcedorY = PersonArt.CrowdSeatY,
                pecas = rects, faixas = strips, objetos = props, torcida = crowd, pessoas = people
            };
            File.WriteAllText(Path.Combine(outDir, name + ".json"), JsonSerializer.Serialize(scene, JsonCompact));
            Console.WriteLine("{0}: {1} peças", name, rects.Count);
        }

        /// <summary>Cada lugar da plateia e todas as poses que a pessoa pode fazer.</summary>
        private static List<object> People(SceneryPlan plan, List<CrowdSpot> spots, Atlas atlas)
        {
            var list = new List<object>();
            foreach (CrowdSpot spot in spots)
            {
                int index = CrowdBehavior.LookIndex(spot);
                PersonLook look = CrowdBehavior.Look(index);
                string side = spot.front ? "_f" : "_b";
                if (spot.near)
                {
                    foreach (NearPose pose in (NearPose[])Enum.GetValues(typeof(NearPose)))
                        if (CrowdBehavior.MayUse(pose, look.prop))
                            atlas.Get("perto_" + index + "_" + pose + side,
                                () => PersonArt.DrawNear(look.Lit(plan.light), pose, plan.screenLight, spot.front));
                }
                else
                {
                    foreach (CrowdPose pose in (CrowdPose[])Enum.GetValues(typeof(CrowdPose)))
                        if (CrowdBehavior.MayUse(pose, spot.seated, look.prop))
                            atlas.Get("longe_" + index + "_" + pose,
                                () => PersonArt.DrawCrowd(look.Lit(plan.light), pose, plan.screenLight));
                }

                list.Add(new
                {
                    x = R(spot.x), y = R(spot.y), o = spot.order, s = spot.lookSeed, l = index, sent = spot.seated,
                    perto = spot.near, lado = side, t = R(spot.temper), prop = look.prop.ToString()
                });
            }

            return list;
        }

        private static int[] Rgb(Color32 c)
        {
            return new int[] { c.r, c.g, c.b };
        }

        /// <summary>Atlas em prateleiras, da peça mais alta para a mais baixa; cada retângulo é [x, y de cima, largura, altura].</summary>
        private static Dictionary<string, int[]> Pack(Atlas atlas, string path)
        {
            var keys = new List<string>(atlas.pieces.Keys);
            keys.Sort((a, b) =>
            {
                int byHeight = atlas.pieces[b].Height.CompareTo(atlas.pieces[a].Height);
                return byHeight != 0 ? byHeight : string.CompareOrdinal(a, b);
            });
            const int width = 8192;
            var rects = new Dictionary<string, int[]>();
            int x = 0, y = 0, row = 0;
            foreach (string key in keys)
            {
                PixelCanvas c = atlas.pieces[key];
                if (c.Width > width) throw new InvalidOperationException(key + " não cabe no atlas (" + c.Width + ")");
                if (x + c.Width + 2 > width)
                {
                    x = 0;
                    y += row + 2;
                    row = 0;
                }

                rects[key] = new[] { x, y, c.Width, c.Height };
                x += c.Width + 2;
                row = Mathf.Max(row, c.Height);
            }

            int height = y + row;
            var sheet = new PixelCanvas(width, height);
            foreach (string key in keys)
            {
                PixelCanvas c = atlas.pieces[key];
                int[] r = rects[key];
                for (int line = 0; line < c.Height; line++)
                    Array.Copy(c.Pixels, line * c.Width, sheet.Pixels, (height - r[1] - c.Height + line) * width + r[0], c.Width);
            }

            Png.WritePng(path, sheet);
            return rects;
        }
    }
}
