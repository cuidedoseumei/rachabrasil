using System.Collections.Generic;
using System.Globalization;
using System.Text;
using RachaBrasil.Data;
using RachaBrasil.Garage;

namespace RachaBrasil.Career
{
    /// <summary>
    /// A garagem dos adversários: os carros prontos (peças sob medida escolhidas e largada acertada) de cada
    /// modelo, preparação e classe em cada pista da carreira, com o tempo previsto de cada um. Montar e acertar
    /// um carro na hora custa de meio segundo a alguns segundos; aqui ele já vem pronto, e a procura do
    /// adversário (<see cref="RivalMatcher"/>) só escolhe pelo tempo de pista e confere o escolhido com uma puxada.
    ///
    /// A tabela (<c>RivalGarageData.cs</c>) é gerada por <c>Tools/RivalGarage</c>. Ela não é a verdade: o tempo
    /// guardado serve para escolher, e o tempo que vale é o da puxada conferida com a física de agora. Tabela
    /// velha (a física mudou e ninguém gerou de novo) só escolhe um pouco pior; sem tabela para a pista, a
    /// procura monta os carros na hora, como antes.
    /// </summary>
    public static partial class RivalGarage
    {
        /// <summary>Desligada, a procura monta os carros na hora (os testes usam para conferir esse caminho).</summary>
        public static bool Enabled = true;

        /// <summary>Um carro pronto da tabela: ainda só os números; o carro mesmo sai de <see cref="Build"/>.</summary>
        public sealed class Entry
        {
            public CarData car;
            public CarPrep prep;
            public EventClass eventClass;
            /// <summary>Categoria do carro pronto, quando a tabela foi gerada.</summary>
            public RaceCategory category;
            /// <summary>Tempo previsto quando a tabela foi gerada (s): serve para escolher, não para a corrida.</summary>
            public float time;
            internal string payload;
        }

        private sealed class Ceiling
        {
            /// <summary>Preparação do teto; -1 se nenhuma completa a puxada.</summary>
            public int prep;
            public string payload;
        }

        private static GameDatabase parsedFor;
        /// <summary>O carro de cada índice da tabela (null: saiu do catálogo ou ainda não foi liberado).</summary>
        private static CarData[] tableCars;
        private static Dictionary<string, int> sectionIndex;
        private static readonly Dictionary<string, List<Entry>> ParsedSections = new Dictionary<string, List<Entry>>();
        private static Dictionary<string, Ceiling> ceilings;
        private static Dictionary<string, string[][]> paceCars;

        /// <summary>Esquece o que foi lido da tabela (os testes trocam de catálogo).</summary>
        public static void Reset()
        {
            parsedFor = null;
            tableCars = null;
            sectionIndex = null;
            ParsedSections.Clear();
            ceilings = null;
            paceCars = null;
        }

        private static void Use(GameDatabase database)
        {
            if (ReferenceEquals(parsedFor, database)) return;
            Reset();
            parsedFor = database;
            tableCars = new CarData[CarIds.Length];
            List<CarData> cars = database.AvailableCars;
            for (int i = 0; i < CarIds.Length; i++)
            for (int c = 0; c < cars.Count; c++)
                if (cars[c].id == CarIds[i]) tableCars[i] = cars[c];
        }

        private static string Key(string trackId, RaceDistance distance)
        {
            return trackId + "|" + (int)distance;
        }

        /// <summary>
        /// Os carros prontos da classe naquela pista e distância. False se a tabela não tem essa combinação
        /// (pista nova, por exemplo): aí a procura monta os carros na hora.
        /// </summary>
        public static bool TryGetEntries(GameDatabase database, EventClass eventClass, TrackData track, RaceDistance distance,
            out List<Entry> entries)
        {
            entries = null;
            if (!Enabled || database == null || track == null) return false;
            Use(database);
            string key = Key(track.id, distance) + "|" + (int)eventClass;
            if (ParsedSections.TryGetValue(key, out entries)) return entries != null;

            if (sectionIndex == null)
            {
                sectionIndex = new Dictionary<string, int>();
                for (int i = 0; i < Sections.Length; i++)
                {
                    int end = Sections[i].IndexOf('\n');
                    sectionIndex[end < 0 ? Sections[i] : Sections[i].Substring(0, end)] = i;
                }
            }

            int index;
            if (sectionIndex.TryGetValue(key, out index)) entries = ParseSection(database, Sections[index], eventClass);
            ParsedSections[key] = entries;
            return entries != null;
        }

        private static List<Entry> ParseSection(GameDatabase database, string text, EventClass eventClass)
        {
            var entries = new List<Entry>();
            string[] lines = text.Split('\n');
            // A primeira linha é a chave da seção.
            for (int i = 1; i < lines.Length; i++)
            {
                // carro preparação categoria tempo peças-e-acerto
                string[] f = lines[i].Split(' ');
                if (f.Length < 5) continue;
                int carIndex, prep, category;
                float time;
                if (!int.TryParse(f[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out carIndex) ||
                    !int.TryParse(f[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out prep) ||
                    !int.TryParse(f[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out category) ||
                    !float.TryParse(f[3], NumberStyles.Float, CultureInfo.InvariantCulture, out time)) continue;
                if (carIndex < 0 || carIndex >= CarIds.Length || !System.Enum.IsDefined(typeof(CarPrep), prep) ||
                    !System.Enum.IsDefined(typeof(RaceCategory), category)) continue;
                // Carro que saiu do catálogo, ou que ainda não foi liberado: fica de fora.
                CarData car = tableCars[carIndex];
                if (car == null) continue;
                entries.Add(new Entry
                {
                    car = car,
                    prep = (CarPrep)prep,
                    eventClass = eventClass,
                    category = (RaceCategory)category,
                    time = time,
                    payload = f[4]
                });
            }

            return entries;
        }

        /// <summary>O carro pronto da entrada, montado agora (um carro novo a cada chamada). Null se alguma peça não existe mais.</summary>
        public static CarBuild Build(GameDatabase database, Entry entry)
        {
            return entry != null ? Decode(database, entry.car, entry.prep, entry.eventClass, entry.payload) : null;
        }

        /// <summary>
        /// O carro do teto do modelo (a preparação pronta mais forte que completa a puxada, com o acerto fino que
        /// o jogador recebe) naquela pista. False se a tabela não tem a combinação. Com true e
        /// <paramref name="build"/> nulo, nenhuma preparação de turbo do carro completa a puxada.
        /// </summary>
        public static bool TryGetCeiling(GameDatabase database, CarData car, TrackData track, RaceDistance distance,
            out CarBuild build)
        {
            build = null;
            Ceiling ceiling = FindCeiling(database, car, track, distance);
            if (ceiling == null) return false;
            if (ceiling.prep < 0) return true;
            build = Decode(database, car, (CarPrep)ceiling.prep, EventClass.Livre, ceiling.payload);
            // Peça que não existe mais: melhor montar o teto na hora que errar o teto.
            return build != null;
        }

        /// <summary>A tabela tem o carro do teto do modelo naquela pista (sem montar o carro).</summary>
        public static bool HasCeiling(GameDatabase database, CarData car, TrackData track, RaceDistance distance)
        {
            return FindCeiling(database, car, track, distance) != null;
        }

        private static Ceiling FindCeiling(GameDatabase database, CarData car, TrackData track, RaceDistance distance)
        {
            if (!Enabled || database == null || car == null || track == null) return null;
            Use(database);
            if (ceilings == null)
            {
                ceilings = new Dictionary<string, Ceiling>();
                string pair = null;
                for (int i = 0; i < Ceilings.Length; i++)
                {
                    string line = Ceilings[i];
                    if (line.Length > 0 && line[0] == '@')
                    {
                        pair = line.Substring(1);
                        continue;
                    }

                    // carro preparação peças-e-acerto
                    string[] f = line.Split(' ');
                    int carIndex, prep;
                    if (pair == null || f.Length < 3 ||
                        !int.TryParse(f[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out carIndex) ||
                        !int.TryParse(f[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out prep) ||
                        carIndex < 0 || carIndex >= CarIds.Length) continue;
                    ceilings[pair + "|" + CarIds[carIndex]] = new Ceiling { prep = prep, payload = f[2] };
                }
            }

            Ceiling ceiling;
            if (!ceilings.TryGetValue(Key(track.id, distance) + "|" + car.id, out ceiling)) return null;
            return ceiling.prep < 0 || System.Enum.IsDefined(typeof(CarPrep), ceiling.prep) ? ceiling : null;
        }

        /// <summary>
        /// Os carros do meio (a mediana: um, ou dois quando a conta é par) da tração naquela pista, nas preparações
        /// original (índice 0) e bólido (1): é com eles que <see cref="RivalMatcher.StageTime"/> mede o ritmo da
        /// etapa sem passar por todos os carros. False se a tabela não tem a combinação.
        /// </summary>
        public static bool TryGetPaceCars(GameDatabase database, DrivetrainType drivetrain, TrackData track, RaceDistance distance,
            bool bolido, out List<CarData> cars)
        {
            cars = null;
            if (!Enabled || database == null || track == null) return false;
            Use(database);
            if (paceCars == null)
            {
                paceCars = new Dictionary<string, string[][]>();
                for (int i = 0; i < PaceCars.Length; i++)
                {
                    // pista|distância|tração originais bólidos (índices dos carros separados por vírgula)
                    string[] f = PaceCars[i].Split(' ');
                    if (f.Length < 3) continue;
                    paceCars[f[0]] = new[] { f[1].Split(','), f[2].Split(',') };
                }
            }

            string[][] found;
            if (!paceCars.TryGetValue(Key(track.id, distance) + "|" + (int)drivetrain, out found)) return false;
            string[] indexes = found[bolido ? 1 : 0];
            cars = new List<CarData>();
            for (int i = 0; i < indexes.Length; i++)
            {
                int carIndex;
                if (!int.TryParse(indexes[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out carIndex) ||
                    carIndex < 0 || carIndex >= CarIds.Length) return false;
                CarData car = tableCars[carIndex];
                // Sem um dos carros do meio a mediana seria outra: mede com todos.
                if (car == null) return false;
                cars.Add(car);
            }

            return cars.Count > 0;
        }

        // =====================================================================
        //  O CARRO EM TEXTO
        // =====================================================================
        // Só o que o carro pronto tem de diferente do pacote da preparação (BuildPresets.Apply, que é barato):
        // as peças trocadas (sob medida, gaiola, bicos...), o combustível e o acerto.
        //   peças/combustível/acerto
        //   peças: índices em PartIds separados por '.'; "-T" e "-P" tiram a turbina e o paraquedas
        //   acerto: os campos de GetTune na ordem, separados por ','; vazio (ou faltando no fim) = igual ao do
        //           pacote; ";r1:r2:..." no fim se as marchas mudaram

        private const int TuneFieldCount = 15;

        private static float GetTune(TuneSetup tune, int field)
        {
            switch (field)
            {
                case 0: return tune.boostBar;
                case 1: return tune.revLimitRpm;
                case 2: return tune.twoStepRpm;
                case 3: return tune.launchBoostBar;
                case 4: return tune.launchBoostRampSec;
                case 5: return tune.clutchBasePct;
                case 6: return tune.clutchCounterweightG;
                case 7: return tune.ignitionTimingDeg;
                case 8: return tune.finalDrive;
                case 9: return tune.tirePressurePsi;
                case 10: return tune.nitroShotPct;
                case 11: return tune.nitroDelaySec;
                case 12: return tune.antiSquatPct;
                case 13: return tune.damperFront;
                default: return tune.damperRear;
            }
        }

        private static void SetTune(TuneSetup tune, int field, float value)
        {
            switch (field)
            {
                case 0: tune.boostBar = value; break;
                case 1: tune.revLimitRpm = value; break;
                case 2: tune.twoStepRpm = value; break;
                case 3: tune.launchBoostBar = value; break;
                case 4: tune.launchBoostRampSec = value; break;
                case 5: tune.clutchBasePct = value; break;
                case 6: tune.clutchCounterweightG = value; break;
                case 7: tune.ignitionTimingDeg = value; break;
                case 8: tune.finalDrive = value; break;
                case 9: tune.tirePressurePsi = value; break;
                case 10: tune.nitroShotPct = value; break;
                case 11: tune.nitroDelaySec = value; break;
                case 12: tune.antiSquatPct = value; break;
                case 13: tune.damperFront = value; break;
                default: tune.damperRear = value; break;
            }
        }

        private static string Number(float value)
        {
            return value.ToString("R", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// O carro pronto em texto, para a tabela (<paramref name="partIds"/> ganha as peças novas que aparecerem).
        /// Null se o carro tem algo que o texto não guarda (mapa de injeção acertado à mão).
        /// </summary>
        public static string Encode(GameDatabase database, CarBuild tuned, CarPrep prep, EventClass eventClass, List<string> partIds)
        {
            // Carro pronto sai com o mapa da injeção zerado e sem mapa base, como o pacote: é o que o texto remonta.
            EcuMap ecu = tuned.tune.ecu;
            if (ecu != null && (!ecu.IsDefault || ecu.HasBaseMap)) return null;
            CarBuild package = CarBuild.CreateStock(tuned.car, database);
            BuildPresets.Apply(database, package, prep, eventClass);

            var text = new StringBuilder();
            bool first = true;
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                var slot = (PartSlot)i;
                PartData now = tuned.GetPart(slot);
                PartData before = package.GetPart(slot);
                if (ReferenceEquals(now, before) || (now != null && before != null && now.id == before.id)) continue;
                string token;
                if (now == null)
                {
                    if (slot == PartSlot.Turbina) token = "-T";
                    else if (slot == PartSlot.Paraquedas) token = "-P";
                    else return null;
                }
                else
                {
                    int index = partIds.IndexOf(now.id);
                    if (index < 0)
                    {
                        index = partIds.Count;
                        partIds.Add(now.id);
                    }

                    token = index.ToString(CultureInfo.InvariantCulture);
                }

                if (!first) text.Append('.');
                text.Append(token);
                first = false;
            }

            text.Append('/');
            if (tuned.fuel != package.fuel) text.Append((int)tuned.fuel);
            text.Append('/');
            var tuneText = new StringBuilder();
            for (int field = 0; field < TuneFieldCount; field++)
            {
                if (field > 0) tuneText.Append(',');
                float value = GetTune(tuned.tune, field);
                if (value != GetTune(package.tune, field)) tuneText.Append(Number(value));
            }

            // Os campos do fim iguais aos do pacote ficam de fora.
            text.Append(tuneText.ToString().TrimEnd(','));

            float[] ratios = tuned.tune.gearRatios;
            if (ratios != null && !SameRatios(ratios, package.tune.gearRatios))
            {
                text.Append(';');
                for (int i = 0; i < ratios.Length; i++)
                {
                    if (i > 0) text.Append(':');
                    text.Append(Number(ratios[i]));
                }
            }

            return text.ToString();
        }

        private static bool SameRatios(float[] a, float[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i]) return false;
            return true;
        }

        /// <summary>O carro do texto de <see cref="Encode"/>. Null se o texto não fecha (peça que saiu do catálogo).</summary>
        /// <param name="partIds">A lista de peças dos índices do texto; null = a da tabela.</param>
        public static CarBuild Decode(GameDatabase database, CarData car, CarPrep prep, EventClass eventClass, string payload,
            IReadOnlyList<string> partIds = null)
        {
            if (partIds == null) partIds = PartIds;
            if (database == null || car == null || payload == null) return null;
            string[] sections = payload.Split('/');
            if (sections.Length != 3) return null;

            CarBuild build = CarBuild.CreateStock(car, database);
            BuildPresets.Apply(database, build, prep, eventClass);

            if (sections[0].Length > 0)
            {
                string[] parts = sections[0].Split('.');
                for (int i = 0; i < parts.Length; i++)
                {
                    if (parts[i] == "-T")
                    {
                        build.RemoveTurbo();
                        continue;
                    }

                    if (parts[i] == "-P")
                    {
                        build.RemoveParachute();
                        continue;
                    }

                    int index;
                    if (!int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out index) ||
                        index < 0 || index >= partIds.Count) return null;
                    PartData part = database.GetPart(partIds[index]);
                    if (part == null || !build.Install(part)) return null;
                }
            }

            if (sections[1].Length > 0)
            {
                int fuel;
                if (!int.TryParse(sections[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out fuel) ||
                    !System.Enum.IsDefined(typeof(FuelType), fuel)) return null;
                build.fuel = (FuelType)fuel;
            }

            string tuneText = sections[2];
            string ratioText = null;
            int ratioStart = tuneText.IndexOf(';');
            if (ratioStart >= 0)
            {
                ratioText = tuneText.Substring(ratioStart + 1);
                tuneText = tuneText.Substring(0, ratioStart);
            }

            string[] fields = tuneText.Split(',');
            if (fields.Length > TuneFieldCount) return null;
            for (int field = 0; field < fields.Length; field++)
            {
                if (fields[field].Length == 0) continue;
                float value;
                if (!float.TryParse(fields[field], NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return null;
                SetTune(build.tune, field, value);
            }

            if (ratioText != null)
            {
                string[] ratios = ratioText.Split(':');
                if (ratios.Length != build.GearCount) return null;
                var values = new float[ratios.Length];
                for (int i = 0; i < ratios.Length; i++)
                    if (!float.TryParse(ratios[i], NumberStyles.Float, CultureInfo.InvariantCulture, out values[i])) return null;
                build.tune.gearRatios = values;
            }

            TuningRules.ClampTune(build);
            return build;
        }

        // =====================================================================
        //  O QUE A FERRAMENTA USA PARA GERAR E CONFERIR A TABELA
        // =====================================================================

        /// <summary>As preparações do teto do carro, da mais fraca à mais forte (a mais forte que completa vale).</summary>
        public static readonly CarPrep[] CeilingPreps = { CarPrep.TurboForte, CarPrep.TurboDePista, CarPrep.Bolido };

        /// <summary>Os modelos da tabela, na ordem dos índices dela.</summary>
        public static IReadOnlyList<string> TableCarIds { get { return CarIds; } }

        /// <summary>As peças da tabela, na ordem dos índices dela.</summary>
        public static IReadOnlyList<string> TablePartIds { get { return PartIds; } }

        /// <summary>Quantas combinações de pista, distância e classe a tabela tem.</summary>
        public static int SectionCount { get { return Sections.Length; } }

        /// <summary>A chave ("pista|distância|classe") de cada combinação da tabela.</summary>
        public static string SectionKey(int index)
        {
            int end = Sections[index].IndexOf('\n');
            return end < 0 ? Sections[index] : Sections[index].Substring(0, end);
        }
    }
}
