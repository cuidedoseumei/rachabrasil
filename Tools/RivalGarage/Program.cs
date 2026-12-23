using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;

namespace RachaBrasil.RivalGarageTool
{
    /// <summary>
    /// Gera e confere a garagem dos adversários (<see cref="RivalGarage"/>). Cada carro pronto é o mesmo que a
    /// procura do adversário montaria na hora (<see cref="BuildPresets.StartCreate"/> com o acerto grosso), e o
    /// carro do teto de cada modelo é o que o jogador recebe da preparação pronta (acerto fino).
    /// </summary>
    public static class Program
    {
        private const char PartSeparator = '\u001f';
        private const string DataFile = "Assets/_RachaBrasil/Scripts/Core/Career/RivalGarageData.cs";

        private sealed class Pair
        {
            public TrackData track;
            public RaceDistance distance;
            /// <summary>Alguma etapa da carreira corre esta pista com categoria (pista tratada).</summary>
            public bool official;
            public string Key { get { return track.id + "|" + (int)distance; } }
        }

        private sealed class Item
        {
            public bool ceiling;
            public Pair pair;
            public EventClass eventClass;
            public CarData car;
            public CarPrep prep;
        }

        private static readonly CarPrep[] AllPreps =
        {
            CarPrep.Original, CarPrep.Mexido, CarPrep.AspiradoForte, CarPrep.TurboDeRua, CarPrep.TurboForte,
            CarPrep.TurboDePista, CarPrep.Bolido
        };

        private static readonly EventClass[] OfficialClasses =
            { EventClass.Aspirado, EventClass.TurboC, EventClass.TurboB, EventClass.TurboA };

        public static int Main(string[] args)
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            GameDatabase db = StarterCatalog.CreateDatabase();
            if (args.Length > 0 && args[0] == "conferir") return Check(db, args.Length > 1 ? int.Parse(args[1]) : 1);
            if (args.Length > 0 && args[0] == "--parte")
                return Work(db, int.Parse(args[1]), int.Parse(args[2]), args[3]);
            if (args.Length > 0 && args[0] == "--juntar") return Merge(db, args[1], int.Parse(args[2]));
            if (args.Length > 0)
            {
                Console.WriteLine("Uso: RivalGarage            gera a tabela\n     RivalGarage conferir [passo]   mede quanto a tabela envelheceu");
                return 2;
            }

            return Generate(db);
        }

        // ------------------------------------------------------------------ o que entra na tabela

        /// <summary>As pistas e distâncias da carreira, na ordem do catálogo.</summary>
        private static List<Pair> Pairs(GameDatabase db)
        {
            var pairs = new List<Pair>();
            List<CareerEvent> events = CareerEvents.Create(db);
            foreach (TrackData track in db.tracks)
            foreach (RaceDistance distance in new[] { RaceDistance.M201, RaceDistance.M402 })
            {
                Pair pair = null;
                foreach (CareerEvent ev in events)
                {
                    if (ev.trackId != track.id || ev.distance != distance) continue;
                    if (pair == null) pair = new Pair { track = track, distance = distance };
                    if (!ev.street) pair.official = true;
                }

                if (pair != null) pairs.Add(pair);
            }

            return pairs;
        }

        private static List<Item> Items(GameDatabase db)
        {
            var items = new List<Item>();
            List<CarData> cars = db.AvailableCars;
            foreach (Pair pair in Pairs(db))
            {
                var classes = new List<EventClass> { EventClass.Livre };
                if (pair.official) classes.AddRange(OfficialClasses);
                foreach (EventClass eventClass in classes)
                foreach (CarData car in cars)
                foreach (CarPrep prep in AllPreps)
                {
                    // A preparação que não cabe na classe vira outra (bólido na Aspirado = aspirado forte): o mesmo carro.
                    if (BuildPresets.PrepForClass(prep, eventClass, car) != prep) continue;
                    // Tração integral não tem categoria oficial: só corre na regra livre.
                    if (eventClass != EventClass.Livre && car.Drivetrain == DrivetrainType.AWD) continue;
                    items.Add(new Item { pair = pair, eventClass = eventClass, car = car, prep = prep });
                }

                foreach (CarData car in cars) items.Add(new Item { ceiling = true, pair = pair, car = car });
            }

            return items;
        }

        // ------------------------------------------------------------------ gerar

        private static int Generate(GameDatabase db)
        {
            string root = RepoRoot();
            if (root == null)
            {
                Console.Error.WriteLine("Rode na pasta do repositório (não achei " + DataFile + ").");
                return 1;
            }

            int workers = Math.Max(1, Environment.ProcessorCount);
            string temp = Path.Combine(Path.GetTempPath(), "rival-garage-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(temp);
            int total = Items(db).Count;
            Console.WriteLine(total + " carros para montar, " + workers + " processos. Pode levar de 15 a 30 minutos.");

            var clock = Stopwatch.StartNew();
            var running = new List<Process>();
            for (int i = 0; i < workers; i++)
                running.Add(Start("--parte " + i + " " + workers + " \"" + temp + "\""));
            bool failed = false;
            foreach (Process process in running)
            {
                process.WaitForExit();
                if (process.ExitCode != 0) failed = true;
            }

            if (failed)
            {
                Console.Error.WriteLine("Um dos processos falhou: a tabela não foi trocada.");
                return 1;
            }

            Console.WriteLine("Montados em " + clock.Elapsed.TotalMinutes.ToString("F1") + " min. Juntando...");
            int result = Merge(db, temp, workers);
            try { Directory.Delete(temp, true); } catch (IOException) { }
            return result;
        }

        private static Process Start(string arguments)
        {
            string exe = Environment.ProcessPath;
            string dll = Environment.GetCommandLineArgs()[0];
            bool viaDotnet = Path.GetFileNameWithoutExtension(exe) == "dotnet";
            var info = new ProcessStartInfo(exe, viaDotnet ? "\"" + dll + "\" " + arguments : arguments) { UseShellExecute = false };
            return Process.Start(info);
        }

        private static string RepoRoot()
        {
            foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            {
                var dir = new DirectoryInfo(start);
                while (dir != null)
                {
                    if (File.Exists(Path.Combine(dir.FullName, DataFile))) return dir.FullName;
                    dir = dir.Parent;
                }
            }

            return null;
        }

        /// <summary>Um processo: monta a fatia dele e grava uma linha por carro.</summary>
        private static int Work(GameDatabase db, int part, int parts, string folder)
        {
            List<Item> items = Items(db);
            var local = new List<string>();
            var lines = new StringBuilder();
            int errors = 0;
            var clock = Stopwatch.StartNew();
            int mine = 0, done = 0;
            for (int i = part; i < items.Count; i += parts) mine++;
            for (int i = part; i < items.Count; i += parts)
            {
                Item item = items[i];
                TrackData track = item.pair.track;
                RaceDistance distance = item.pair.distance;
                // índice \t tipo \t carro \t preparação \t categoria \t tempo \t carro em texto
                if (item.ceiling)
                {
                    int prep = -1;
                    string payload = "";
                    for (int p = RivalGarage.CeilingPreps.Length - 1; p >= 0 && prep < 0; p--)
                    {
                        CarBuild build = BuildPresets.Create(db, item.car, RivalGarage.CeilingPreps[p], EventClass.Livre, track, distance);
                        float time = RivalMatcher.PredictTime(build, track, distance);
                        if (time <= 0f) continue;
                        string text = Portable(db, build, RivalGarage.CeilingPreps[p], EventClass.Livre, track, distance, time, local);
                        if (text == null)
                        {
                            errors++;
                            Console.Error.WriteLine("NÃO FECHA (teto): " + item.car.id + " " + RivalGarage.CeilingPreps[p] + " " + item.pair.Key);
                            continue;
                        }

                        prep = (int)RivalGarage.CeilingPreps[p];
                        payload = text;
                    }

                    lines.Append(i).Append("\tC\t").Append(item.car.id).Append('\t').Append(prep).Append("\t0\t0\t").Append(payload).Append('\n');
                }
                else
                {
                    PresetJob job = BuildPresets.StartCreate(db, item.car, item.prep, item.eventClass, track, distance, true);
                    job.RunToEnd();
                    CarBuild build = job.Build;
                    float time;
                    RaceCategory category = CategoryRules.Classify(build);
                    bool fits = RivalMatcher.Qualifies(build, item.eventClass, track, distance, out time) &&
                                (item.eventClass == EventClass.Livre ||
                                 category == item.eventClass.CategoryFor(item.car.Drivetrain));
                    if (fits)
                    {
                        string text = Portable(db, build, item.prep, item.eventClass, track, distance, time, local);
                        if (text == null)
                        {
                            errors++;
                            Console.Error.WriteLine("NÃO FECHA: " + item.car.id + " " + item.prep + " " + item.eventClass + " " + item.pair.Key);
                        }
                        else
                        {
                            lines.Append(i).Append("\tE\t").Append(item.car.id).Append('\t').Append((int)item.prep).Append('\t')
                                .Append((int)category).Append('\t').Append(time.ToString("R", CultureInfo.InvariantCulture)).Append('\t')
                                .Append(text).Append('\n');
                        }
                    }
                }

                done++;
                if (part == 0 && done % 100 == 0)
                {
                    double left = clock.Elapsed.TotalMinutes / done * (mine - done);
                    Console.WriteLine("  " + (100 * done / mine) + "%  (faltam uns " + left.ToString("F0") + " min)");
                }
            }

            File.WriteAllText(Path.Combine(folder, "parte" + part + ".txt"), lines.ToString());
            return errors == 0 ? 0 : 1;
        }

        /// <summary>
        /// O carro em texto com as peças pelo nome (cada processo tem a lista dele; os índices saem em
        /// <see cref="Merge"/>). Confere que o texto remonta o mesmo carro; null se não remonta.
        /// </summary>
        private static string Portable(GameDatabase db, CarBuild build, CarPrep prep, EventClass eventClass, TrackData track,
            RaceDistance distance, float time, List<string> local)
        {
            string payload = RivalGarage.Encode(db, build, prep, eventClass, local);
            if (payload == null) return null;
            CarBuild again = RivalGarage.Decode(db, build.car, prep, eventClass, payload, local);
            if (again == null || RivalMatcher.PredictTime(again, track, distance) != time ||
                CategoryRules.Classify(again) != CategoryRules.Classify(build)) return null;

            int slash = payload.IndexOf('/');
            string parts = payload.Substring(0, slash);
            if (parts.Length == 0) return payload;
            string[] tokens = parts.Split('.');
            for (int i = 0; i < tokens.Length; i++)
                if (tokens[i][0] != '-') tokens[i] = local[int.Parse(tokens[i], CultureInfo.InvariantCulture)];
            return string.Join(PartSeparator.ToString(), tokens) + payload.Substring(slash);
        }

        // ------------------------------------------------------------------ juntar e gravar

        private sealed class Row
        {
            public int index;
            public string carId;
            public int prep;
            public int category;
            public string time;
            public string payload;
        }

        private static int Merge(GameDatabase db, string folder, int parts)
        {
            string root = RepoRoot();
            List<Item> items = Items(db);
            var rows = new Dictionary<int, Row>();
            var partSet = new SortedSet<string>(StringComparer.Ordinal);
            for (int part = 0; part < parts; part++)
            {
                foreach (string line in File.ReadAllLines(Path.Combine(folder, "parte" + part + ".txt")))
                {
                    string[] f = line.Split('\t');
                    if (f.Length < 7) continue;
                    var row = new Row
                    {
                        index = int.Parse(f[0], CultureInfo.InvariantCulture), carId = f[2],
                        prep = int.Parse(f[3], CultureInfo.InvariantCulture),
                        category = int.Parse(f[4], CultureInfo.InvariantCulture), time = f[5], payload = f[6]
                    };
                    rows[row.index] = row;
                    int slash = row.payload.IndexOf('/');
                    if (slash > 0)
                        foreach (string token in row.payload.Substring(0, slash).Split(PartSeparator))
                            if (token[0] != '-') partSet.Add(token);
                }
            }

            var partIds = new List<string>(partSet);
            var partIndex = new Dictionary<string, int>();
            for (int i = 0; i < partIds.Count; i++) partIndex[partIds[i]] = i;
            List<CarData> cars = db.AvailableCars;
            var carIndex = new Dictionary<string, int>();
            for (int i = 0; i < cars.Count; i++) carIndex[cars[i].id] = i;

            var text = new StringBuilder();
            text.Append("// <auto-generated>\n");
            text.Append("// Gerado por Tools/RivalGarage (na raiz: dotnet run -c Release --project Tools/RivalGarage). Não editar à mão.\n");
            text.Append("// Os carros prontos dos adversários da carreira; o formato está em RivalGarage.cs.\n");
            text.Append("// </auto-generated>\n");
            text.Append("namespace RachaBrasil.Career\n{\n    public static partial class RivalGarage\n    {\n");

            text.Append("        private static readonly string[] CarIds =\n        {\n");
            foreach (CarData car in cars) text.Append("            \"").Append(car.id).Append("\",\n");
            text.Append("        };\n\n");

            text.Append("        private static readonly string[] PartIds =\n        {\n");
            foreach (string id in partIds) text.Append("            \"").Append(Escape(id)).Append("\",\n");
            text.Append("        };\n\n");

            // Os carros do meio de cada tração (o ritmo da etapa sai deles).
            text.Append("        private static readonly string[] PaceCars =\n        {\n");
            List<Pair> pairs = Pairs(db);
            foreach (Pair pair in pairs)
            foreach (DrivetrainType drivetrain in (DrivetrainType[])Enum.GetValues(typeof(DrivetrainType)))
            {
                string original = Middle(db, cars, drivetrain, CarPrep.Original, pair);
                string bolido = Middle(db, cars, drivetrain, CarPrep.Bolido, pair);
                if (original == null || bolido == null) continue;
                text.Append("            \"").Append(pair.Key).Append('|').Append((int)drivetrain).Append(' ').Append(original).Append(' ')
                    .Append(bolido).Append("\",\n");
            }

            text.Append("        };\n\n");

            int ceilingCount = 0, entryCount = 0, sectionCount = 0;
            text.Append("        private static readonly string[] Ceilings =\n        {\n");
            foreach (Pair pair in pairs)
            {
                text.Append("            \"@").Append(pair.Key).Append("\",\n");
                for (int i = 0; i < items.Count; i++)
                {
                    Row row;
                    if (!items[i].ceiling || items[i].pair.Key != pair.Key || !rows.TryGetValue(i, out row)) continue;
                    text.Append("            \"").Append(carIndex[row.carId]).Append(' ').Append(row.prep).Append(' ')
                        .Append(row.prep < 0 ? "-" : Indexed(row.payload, partIndex)).Append("\",\n");
                    ceilingCount++;
                }
            }

            text.Append("        };\n\n");

            text.Append("        private static readonly string[] Sections =\n        {\n");
            foreach (Pair pair in pairs)
            foreach (EventClass eventClass in (EventClass[])Enum.GetValues(typeof(EventClass)))
            {
                var lines = new List<string>();
                for (int i = 0; i < items.Count; i++)
                {
                    Row row;
                    Item item = items[i];
                    if (item.ceiling || item.pair.Key != pair.Key || item.eventClass != eventClass || !rows.TryGetValue(i, out row)) continue;
                    lines.Add(carIndex[row.carId] + " " + row.prep + " " + row.category + " " + row.time + " " + Indexed(row.payload, partIndex));
                }

                if (lines.Count == 0) continue;
                sectionCount++;
                entryCount += lines.Count;
                text.Append("            \"").Append(pair.Key).Append('|').Append((int)eventClass).Append("\\n\" +\n");
                for (int i = 0; i < lines.Count; i++)
                    text.Append("            \"").Append(lines[i]).Append(i < lines.Count - 1 ? "\\n\" +\n" : "\",\n");
            }

            text.Append("        };\n    }\n}\n");

            string path = Path.Combine(root, DataFile);
            File.WriteAllText(path, text.ToString(), new UTF8Encoding(false));
            Console.WriteLine("Gravado " + DataFile + ": " + entryCount + " carros prontos em " + sectionCount +
                              " combinações de pista, distância e classe; " + ceilingCount + " tetos; " + partIds.Count +
                              " peças; " + (text.Length / 1024) + " KB.");
            return 0;
        }

        private static string Escape(string text)
        {
            return text.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static string Indexed(string portable, Dictionary<string, int> partIndex)
        {
            int slash = portable.IndexOf('/');
            if (slash <= 0) return portable;
            string[] tokens = portable.Substring(0, slash).Split(PartSeparator);
            for (int i = 0; i < tokens.Length; i++)
                if (tokens[i][0] != '-') tokens[i] = partIndex[tokens[i]].ToString(CultureInfo.InvariantCulture);
            return string.Join(".", tokens) + portable.Substring(slash);
        }

        /// <summary>O carro do meio (ou os dois do meio) da tração na conta rápida, como <see cref="RivalMatcher.StageTime"/> mede.</summary>
        private static string Middle(GameDatabase db, List<CarData> cars, DrivetrainType drivetrain, CarPrep prep, Pair pair)
        {
            var times = new List<KeyValuePair<float, int>>();
            for (int c = 0; c < cars.Count; c++)
            {
                if (cars[c].Drivetrain != drivetrain) continue;
                CarBuild build = CarBuild.CreateStock(cars[c], db);
                BuildPresets.Apply(db, build, prep, EventClass.Livre);
                float time = RivalMatcher.PredictTime(build, pair.track, pair.distance);
                if (time > 0f) times.Add(new KeyValuePair<float, int>(time, c));
            }

            if (times.Count == 0) return null;
            times.Sort((a, b) => a.Key != b.Key ? a.Key.CompareTo(b.Key) : a.Value.CompareTo(b.Value));
            int mid = times.Count / 2;
            return times.Count % 2 == 1
                ? times[mid].Value.ToString(CultureInfo.InvariantCulture)
                : times[mid - 1].Value.ToString(CultureInfo.InvariantCulture) + "," + times[mid].Value.ToString(CultureInfo.InvariantCulture);
        }

        // ------------------------------------------------------------------ conferir

        /// <summary>
        /// Quanto a tabela envelheceu: remonta um carro a cada <paramref name="step"/> e compara a puxada de agora
        /// com o tempo guardado. Não remonta do zero (isso é gerar de novo): mede só o que a física mudou.
        /// </summary>
        private static int Check(GameDatabase db, int step)
        {
            if (step < 1) step = 1;
            int seen = 0, broken = 0, unfit = 0, over1 = 0, over3 = 0;
            double sum = 0, worst = 0;
            string worstName = "";
            for (int s = 0; s < RivalGarage.SectionCount; s++)
            {
                string[] key = RivalGarage.SectionKey(s).Split('|');
                TrackData track = db.GetTrack(key[0]);
                var distance = (RaceDistance)int.Parse(key[1], CultureInfo.InvariantCulture);
                var eventClass = (EventClass)int.Parse(key[2], CultureInfo.InvariantCulture);
                List<RivalGarage.Entry> entries;
                if (track == null || !RivalGarage.TryGetEntries(db, eventClass, track, distance, out entries))
                {
                    Console.WriteLine("Combinação sem pista: " + RivalGarage.SectionKey(s));
                    continue;
                }

                for (int i = 0; i < entries.Count; i += step)
                {
                    seen++;
                    CarBuild build = RivalGarage.Build(db, entries[i]);
                    float time;
                    if (build == null)
                    {
                        broken++;
                        continue;
                    }

                    if (!RivalMatcher.Qualifies(build, eventClass, track, distance, out time))
                    {
                        unfit++;
                        continue;
                    }

                    double drift = Math.Abs(time - entries[i].time) / entries[i].time;
                    sum += drift;
                    if (drift > 0.01) over1++;
                    if (drift > 0.03) over3++;
                    if (drift > worst)
                    {
                        worst = drift;
                        worstName = entries[i].car.id + " " + entries[i].prep + " " + RivalGarage.SectionKey(s);
                    }
                }
            }

            if (seen == 0)
            {
                Console.WriteLine("A tabela está vazia: gere com  dotnet run -c Release --project Tools/RivalGarage");
                return 1;
            }

            int fine = seen - broken - unfit;
            Console.WriteLine("Conferidos " + seen + " carros prontos.");
            Console.WriteLine("  não remontam (peça que saiu): " + broken);
            Console.WriteLine("  não servem mais (regra, quebra ou não completam): " + unfit);
            Console.WriteLine("  diferença média do tempo: " + (fine > 0 ? (100 * sum / fine).ToString("F2") : "-") + "%; maior " +
                              (100 * worst).ToString("F2") + "% (" + worstName + ")");
            Console.WriteLine("  mais de 1% fora: " + over1 + "; mais de 3% fora: " + over3);
            bool stale = broken + unfit > seen / 20 || over3 > seen / 10;
            Console.WriteLine(stale
                ? "A tabela envelheceu: gere de novo com  dotnet run -c Release --project Tools/RivalGarage"
                : "A tabela está em dia.");
            return stale ? 1 : 0;
        }
    }
}
