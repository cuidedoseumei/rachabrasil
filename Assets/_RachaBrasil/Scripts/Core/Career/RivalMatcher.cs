using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.Career
{
    /// <summary>O adversário de uma etapa, já montado para o carro do jogador.</summary>
    public sealed class CareerRival
    {
        public string name;
        public CarData car;
        public CarPrep prep;
        public float skill;
        /// <summary>O carro do adversário, pronto para a pista da etapa (não mexer: é a cópia guardada).</summary>
        public CarBuild build;
        /// <summary>Tempo previsto do carro dele com piloto perfeito (s; negativo = não completa).</summary>
        public float predictedTime;
        /// <summary>Tempo previsto do carro do jogador com piloto perfeito, na mesma conta.</summary>
        public float playerTime;
        /// <summary>O carro veio cansado (peças gastas) para andar no tempo da etapa.</summary>
        public bool worn;
        /// <summary>Ritmo da etapa: o tempo previsto que o carro do adversário faz, no máximo (s).</summary>
        public float stageTime;
        /// <summary>O carro do jogador anda menos que o ritmo da etapa: o adversário vem no ritmo, não na folga.</summary>
        public bool playerBelowPace;
    }

    /// <summary>
    /// Monta o adversário de uma etapa da carreira: outro carro, da mesma tração (e da mesma
    /// categoria nas pistas tratadas), com a preparação que deixa o tempo previsto mais perto do alvo
    /// da etapa. O alvo é o tempo previsto do carro do jogador mais a folga dele
    /// (<see cref="CareerEvent.playerEdge"/>), mas nunca mais lento que o ritmo da etapa
    /// (<see cref="StageTime"/>): carro fraco demais para a etapa enfrenta um adversário no ritmo.
    /// Entre os modelos que devem chegar no alvo (pela conta rápida, sem acerto), cada tentativa sorteia um,
    /// com uma cor sorteada; só o sorteado recebe o acerto completo de pista, que é a conta demorada.
    /// Se o carro sorteado ainda anda mais que o alvo, ele vem cansado (peças gastas) até chegar lá.
    /// Os tempos são de piloto perfeito: na pista, conta também a experiência de cada um.
    /// </summary>
    /// <summary>
    /// A procura do adversário (<see cref="RivalMatcher.StartMatch"/>) feita aos pedaços: a tela chama
    /// <see cref="Step"/> uns milissegundos por quadro e mostra <see cref="Progress"/>; quando ele devolve
    /// false, <see cref="Rival"/> é o mesmo que <see cref="RivalMatcher.Match"/> daria.
    /// </summary>
    public sealed class RivalSearch
    {
        private readonly System.Func<RivalSearch, bool> step;

        internal RivalSearch(System.Func<RivalSearch, bool> step)
        {
            this.step = step;
        }

        /// <summary>O adversário achado (pode ser null: nenhum carro serve). Só vale depois de <see cref="Done"/>.</summary>
        public CareerRival Rival { get; internal set; }
        public bool Done { get; internal set; }
        /// <summary>Quanto da procura já foi (0 a 1, aproximado).</summary>
        public float Progress { get; internal set; }
        /// <summary>Carros com o acerto completo já prontos nesta procura.</summary>
        internal int Tuned;

        /// <summary>Faz mais um pedaço da procura. Devolve false quando terminou.</summary>
        public bool Step()
        {
            return !Done && step(this);
        }

        public void RunToEnd()
        {
            while (Step()) { }
        }
    }

    public static class RivalMatcher
    {
        /// <summary>Quanto mais lento que o alvo o carro pode ser e ainda entrar no sorteio (fração do alvo).</summary>
        public const float CloseEnough = 0.02f;
        /// <summary>Adversário que quebra demais vira vitória de graça: fica de fora.</summary>
        public const float MaxRivalRisk = 0.15f;

        private struct Candidate
        {
            public CarData car;
            public CarPrep prep;
            public CarBuild build;
            public float time;
        }

        /// <summary>Carros prontos por carro + preparação + classe + pista + distância (não dependem do jogador).</summary>
        private static readonly Dictionary<string, Candidate?> Cache = new Dictionary<string, Candidate?>();

        public static void ClearCache()
        {
            Cache.Clear();
            RoughCache.Clear();
            CeilingCache.Clear();
            PaceCache.Clear();
            Jobs.Clear();
            Builds.Clear();
        }

        // ---- procura aos pedaços: a mesma conta de Match, repetida até não faltar nada no que já está guardado
        /// <summary>Carros com a montagem pela metade, por chave de <see cref="Cache"/>.</summary>
        private static readonly Dictionary<string, PresetJob> Jobs = new Dictionary<string, PresetJob>();
        /// <summary>A procura em andamento neste pedaço (null: a conta vai até o fim, como sempre).</summary>
        private static RivalSearch stepping;
        /// <summary>Faltou conta neste pedaço: o resultado dele não vale e nada dele é guardado.</summary>
        private static bool starved;
        private static bool presetStepUsed;
        private static long roughDeadline;

        /// <summary>Tempo de contas rápidas (carros sem acerto) por pedaço da procura.</summary>
        private const double RoughSliceSec = 0.008;

        /// <summary>
        /// Começa a procura de <see cref="Match"/> aos pedaços, para a tela não travar: cada
        /// <see cref="RivalSearch.Step"/> faz algumas contas rápidas ou um pedaço da montagem de um carro.
        /// O adversário achado é o mesmo de <see cref="Match"/>.
        /// </summary>
        public static RivalSearch StartMatch(GameDatabase database, CareerEvent careerEvent, CarBuild player, RaceCategory category,
            int attempt = 0)
        {
            return new RivalSearch(search =>
            {
                stepping = search;
                starved = false;
                presetStepUsed = false;
                roughDeadline = System.Diagnostics.Stopwatch.GetTimestamp() +
                                (long)(RoughSliceSec * System.Diagnostics.Stopwatch.Frequency);
                CareerRival rival;
                try
                {
                    rival = Match(database, careerEvent, player, category, attempt);
                }
                finally
                {
                    stepping = null;
                }

                if (starved)
                {
                    starved = false;
                    return true;
                }

                search.Rival = rival;
                search.Progress = 1f;
                search.Done = true;
                return false;
            });
        }

        /// <summary>A classe de preparação que cabe na categoria (Livre fora das categorias oficiais).</summary>
        public static EventClass ClassFor(RaceCategory category)
        {
            switch (category)
            {
                case RaceCategory.DA:
                case RaceCategory.TA:
                    return EventClass.Aspirado;
                case RaceCategory.DTC:
                case RaceCategory.TTC:
                    return EventClass.TurboC;
                case RaceCategory.DTB:
                case RaceCategory.TTB:
                    return EventClass.TurboB;
                case RaceCategory.DTA:
                case RaceCategory.TTA:
                    return EventClass.TurboA;
                default:
                    return EventClass.Livre;
            }
        }

        private static readonly CarPrep[] AllPreps =
            { CarPrep.Original, CarPrep.Mexido, CarPrep.AspiradoForte, CarPrep.TurboDeRua, CarPrep.TurboForte, CarPrep.TurboDePista, CarPrep.Bolido };

        /// <summary>
        /// Tempo previsto (piloto perfeito, sem quebra) do carro na pista. Negativo se não completa.
        /// </summary>
        public static float PredictTime(CarBuild build, TrackData track, RaceDistance distance)
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            RunResult run = CarPhysicsCalculator.SimulateRun(spec, distance, DriverProfile.Ideal(), RunOptions.Prediction());
            return run.finished ? run.elapsedTime : -1f;
        }

        /// <param name="category">Categoria em que o jogador corre a etapa (<see cref="RaceCategory.Livre"/> na rua ou sem categoria oficial).</param>
        /// <param name="attempt">Quantas vezes o jogador já correu a etapa: cada tentativa sorteia outro carro e outra cor.</param>
        public static CareerRival Match(GameDatabase database, CareerEvent careerEvent, CarBuild player, RaceCategory category,
            int attempt = 0)
        {
            TrackData track = database.GetTrack(careerEvent.trackId);
            if (track == null || player == null) return null;

            RaceDistance distance = careerEvent.distance;
            float playerTime = PredictTime(player, track, distance);
            EventClass eventClass = ClassFor(category);
            float stageTime = StageTime(database, player.car.Drivetrain, track, distance, careerEvent.pace);
            if (starved) return null; // procura aos pedaços: falta conta, continua no próximo

            // O alvo: a folga do jogador, mas nunca abaixo do ritmo da etapa (nem acima do teto do carro dele).
            // Carro do jogador que não completa: o adversário mais lento que houver.
            float target = playerTime > 0f ? playerTime * (1f + careerEvent.playerEdge) : float.MaxValue;
            if (playerTime > 0f && stageTime > 0f && stageTime < target)
            {
                // O teto só muda o alvo quando o ritmo passa da folga: só então vale a conta do teto.
                stageTime = CapToCeiling(database, player.car, track, distance, stageTime);
                if (starved) return null;
            }

            bool belowPace = playerTime > 0f && stageTime > 0f && stageTime < target;
            if (belowPace) target = stageTime;

            // Sorteio da etapa e da tentativa: a mesma tentativa dá o mesmo adversário; correu de novo, vem outro carro.
            uint seed = Mix((uint)(careerEvent.level * 7919 + careerEvent.stage * 104729) ^ Mix((uint)(attempt + 1)));
            bool hasTarget = playerTime > 0f;

            // Só o carro sorteado recebe o acerto completo de pista (a conta cara). Quem entra no sorteio sai da
            // conta rápida; se, acertado, ele não chega no alvo nem cansado, tenta o próximo.
            Candidate chosen = default(Candidate);
            CarBuild build = null;
            float time = 0f;
            bool worn = false;
            Candidate closest = default(Candidate);
            bool anyTuned = false;
            bool fitted = false;

            List<RoughPick> others = RankRough(database, player, track, distance, category, eventClass, true, target, seed);
            if (starved) return null;
            for (int pass = 0; pass < 2 && !fitted; pass++)
            {
                // Nenhum outro carro da mesma tração chega no alvo (o mais lento de todos, original, por exemplo):
                // o mesmo modelo do jogador entra.
                List<RoughPick> picks = pass == 0
                    ? others
                    : RankRough(database, player, track, distance, category, eventClass, false, target, seed);
                if (starved) return null;
                int tuned = 0;
                for (int i = 0; i < picks.Count && tuned < TunedPerMatch && !fitted; i++)
                {
                    Candidate? candidate = Get(database, picks[i].car, picks[i].prep, eventClass, track, distance);
                    if (starved) return null;
                    if (!candidate.HasValue) continue;
                    // Na pista tratada o adversário corre na mesma categoria do jogador.
                    if (category != RaceCategory.Livre && CategoryRules.Classify(candidate.Value.build) != category) continue;
                    tuned++;
                    if (!anyTuned || Gap(candidate.Value.time, target) < Gap(closest.time, target)) closest = candidate.Value;
                    anyTuned = true;
                    if (!InWindow(candidate.Value.time, target)) continue;
                    chosen = candidate.Value;
                    fitted = Fit(chosen, track, distance, target, hasTarget, out build, out time, out worn);
                }
            }

            if (!anyTuned) return null;
            // Nenhum chega no alvo nem cansado: vai o mais perto.
            if (!fitted)
            {
                chosen = closest;
                Fit(chosen, track, distance, target, hasTarget, out build, out time, out worn);
            }

            // A cor do carro dele: sorteada, nunca a mesma do carro do jogador (a de fábrica entra no sorteio).
            if (build == chosen.build) build = build.Clone(); // a cópia guardada não muda
            build.paintId = PickPaint(Mix(seed ^ 0x9E3779B9u), player.PaintColor, chosen.car);

            return new CareerRival
            {
                name = careerEvent.rivalNickname + " do " + ShortCarName(chosen.car),
                car = chosen.car,
                prep = chosen.prep,
                skill = careerEvent.rivalSkill,
                build = build,
                predictedTime = time,
                playerTime = playerTime,
                worn = worn,
                stageTime = stageTime,
                playerBelowPace = belowPace
            };
        }

        /// <summary>Quanto mais rápido que o alvo o carro pode ser e ainda entrar no sorteio (vem cansado).</summary>
        public const float FasterForWear = 0.12f;

        /// <summary>O tempo pode chegar no alvo: até um pouco mais lento, ou mais rápido (o carro vem cansado).</summary>
        private static bool InWindow(float time, float target)
        {
            return target == float.MaxValue || (time <= target * (1f + CloseEnough) && time >= target * (1f - FasterForWear));
        }

        /// <summary>
        /// O carro do candidato no alvo: como está, ou cansado se anda mais. False se, nem cansado (no
        /// limite de risco), ele chega perto do alvo.
        /// </summary>
        private static bool Fit(Candidate candidate, TrackData track, RaceDistance distance, float target, bool hasTarget,
            out CarBuild build, out float time, out bool worn)
        {
            build = candidate.build;
            time = candidate.time;
            worn = false;
            if (!hasTarget || time >= target * (1f - WearTolerance)) return true;

            CarBuild tired = WearDown(build, track, distance, target);
            float tiredTime = tired != null ? PredictTime(tired, track, distance) : -1f;
            if (tiredTime > time)
            {
                build = tired;
                time = tiredTime;
                worn = true;
            }

            return time >= target * (1f - FitTolerance);
        }

        /// <summary>Quanto o adversário pode andar a mais que o alvo, depois de cansado, e ainda servir.</summary>
        public const float FitTolerance = 0.015f;

        private static uint Mix(uint x)
        {
            x ^= x >> 16;
            x *= 0x7feb352du;
            x ^= x >> 15;
            x *= 0x846ca68bu;
            x ^= x >> 16;
            return x;
        }

        /// <summary>Cor sorteada para o adversário ("" = a de fábrica), diferente da cor do carro do jogador.</summary>
        private static string PickPaint(uint seed, UnityEngine.Color playerColor, CarData car)
        {
            var choices = new List<string> { "" };
            for (int i = 0; i < CarPaints.All.Count; i++) choices.Add(CarPaints.All[i].id);
            for (int tries = 0; tries < choices.Count; tries++)
            {
                string id = choices[(int)((seed + (uint)tries) % (uint)choices.Count)];
                UnityEngine.Color color = PaintOf(id, car);
                if (System.Math.Abs(color.r - playerColor.r) + System.Math.Abs(color.g - playerColor.g) +
                    System.Math.Abs(color.b - playerColor.b) > 0.15f) return id;
            }

            return "";
        }

        private static UnityEngine.Color PaintOf(string paintId, CarData car)
        {
            PaintChoice paint = CarPaints.Find(paintId);
            return paint != null ? paint.color : car.paintColor;
        }

        private static readonly Dictionary<string, float[]> PaceCache = new Dictionary<string, float[]>();

        /// <summary>
        /// Ritmo da etapa, em tempo previsto (s): entre o carro original típico da tração (o do meio dos
        /// originais, <paramref name="pace"/> 0) e o bólido típico (1), em escala logarítmica, já com o ganho
        /// do acerto de pista. Negativo se não há carros da tração para medir.
        /// </summary>
        public static float StageTime(GameDatabase database, DrivetrainType drivetrain, TrackData track, RaceDistance distance,
            float pace)
        {
            string key = (int)drivetrain + "|" + track.id + "|" + (int)distance;
            float[] ends;
            if (!PaceCache.TryGetValue(key, out ends))
            {
                ends = new[]
                {
                    TypicalTime(database, drivetrain, CarPrep.Original, track, distance),
                    TypicalTime(database, drivetrain, CarPrep.Bolido, track, distance)
                };
                if (starved) return -1f;
                PaceCache[key] = ends;
            }

            if (ends[0] <= 0f || ends[1] <= 0f) return -1f;
            double log = System.Math.Log(ends[0]) + pace * (System.Math.Log(ends[1]) - System.Math.Log(ends[0]));
            return (float)System.Math.Exp(log) * (1f - TypicalTuneGain);
        }

        /// <summary>
        /// Folga sobre o teto do carro do jogador (fração do tempo): o ritmo da etapa nunca pede mais que a melhor
        /// preparação pronta do próprio carro, e ainda deixa esta folga para dar para vencer.
        /// </summary>
        public const float CeilingMargin = 0.02f;

        /// <summary>
        /// Com o melhor pacote do carro, ainda sem acerto, andando esta folga a mais que o ritmo da etapa, o teto
        /// não chega a limitar o ritmo (o acerto de pista não deixa o carro 10% mais lento).
        /// </summary>
        private const float CeilingClearlyFaster = 1.10f;

        private static readonly CarPrep[] CeilingPreps = { CarPrep.TurboForte, CarPrep.TurboDePista, CarPrep.Bolido };

        /// <summary>
        /// Ritmo da etapa para o carro do jogador: o da tração (<see cref="StageTime(GameDatabase, DrivetrainType, TrackData, RaceDistance, float)"/>),
        /// mas nunca mais rápido que o teto do próprio carro (<see cref="CarCeilingTime"/>) mais a <see cref="CeilingMargin"/>.
        /// Assim todo carro termina a carreira: o mais fraco pode ter de juntar dinheiro, mas sempre há uma preparação
        /// que alcança a etapa. Negativo se não há como medir.
        /// </summary>
        public static float StageTime(GameDatabase database, CarData car, TrackData track, RaceDistance distance, float pace)
        {
            float stage = StageTime(database, car.Drivetrain, track, distance, pace);
            if (starved) return -1f;
            return CapToCeiling(database, car, track, distance, stage);
        }

        private static float CapToCeiling(GameDatabase database, CarData car, TrackData track, RaceDistance distance, float stage)
        {
            // O teto só muda o ritmo quando o melhor do carro fica perto dele. A conta rápida (pacote sem acerto)
            // já diz quando o carro passa do ritmo com sobra: aí não é preciso montar e acertar o carro do teto.
            if (stage > 0f)
            {
                float rough = -1f;
                for (int i = 0; i < CeilingPreps.Length; i++)
                {
                    float time = RoughTime(database, car, CeilingPreps[i], EventClass.Livre, track, distance, RaceCategory.Livre);
                    if (starved) return -1f;
                    if (time > 0f && (rough < 0f || time < rough)) rough = time;
                }

                if (rough > 0f && rough * CeilingClearlyFaster <= stage) return stage;
            }

            float ceiling = CarCeilingTime(database, car, track, distance);
            if (starved) return -1f;
            if (stage > 0f && ceiling > 0f) stage = System.Math.Max(stage, ceiling * (1f + CeilingMargin));
            return stage;
        }

        private static readonly Dictionary<string, float> CeilingCache = new Dictionary<string, float>();

        /// <summary>
        /// Um tempo que o carro alcança com uma preparação pronta, acertada para a pista como o jogador a recebe:
        /// a mais forte que completa a puxada (bólido, senão turbo de pista, senão turbo forte). Negativo se nenhuma
        /// completa. Guardado por carro, pista e distância; na procura aos pedaços, monta um pedaço por vez.
        /// </summary>
        public static float CarCeilingTime(GameDatabase database, CarData car, TrackData track, RaceDistance distance)
        {
            string key = car.id + "|" + track.id + "|" + (int)distance;
            float best;
            if (CeilingCache.TryGetValue(key, out best)) return best;

            best = -1f;
            for (int i = CeilingPreps.Length - 1; i >= 0 && best < 0f; i--)
            {
                // Com o acerto fino, como o jogador recebe o carro pronto: o grosso do adversário às vezes anda mais
                // (Fusqueta bólido na Reta 011: 6,84 s contra 7,02) e pediria um tempo que o pacote pronto não faz.
                // Do mais forte ao mais fraco, o primeiro que completa: um carro só para montar, quase sempre.
                CarBuild ready = ReadyBuild("teto|" + ReadyKey(car, CeilingPreps[i], EventClass.Livre, track, distance), database,
                    car, CeilingPreps[i], EventClass.Livre, track, distance, false);
                if (ready == null) return -1f;
                best = PredictTime(ready, track, distance);
            }

            CeilingCache[key] = best;
            return best;
        }

        /// <summary>O tempo da conta rápida do carro do meio (mediana) da tração naquela preparação.</summary>
        private static float TypicalTime(GameDatabase database, DrivetrainType drivetrain, CarPrep prep, TrackData track,
            RaceDistance distance)
        {
            var times = new List<float>();
            List<CarData> cars = database.AvailableCars;
            for (int c = 0; c < cars.Count; c++)
            {
                if (cars[c].Drivetrain != drivetrain) continue;
                float time = RoughTime(database, cars[c], prep, EventClass.Livre, track, distance, RaceCategory.Livre);
                if (time > 0f) times.Add(time);
            }

            if (times.Count == 0) return -1f;
            times.Sort();
            int mid = times.Count / 2;
            return times.Count % 2 == 1 ? times[mid] : (times[mid - 1] + times[mid]) * 0.5f;
        }

        /// <summary>Acima desta diferença (fração do alvo), o mesmo modelo do jogador pode ser o adversário.</summary>
        public const float SameModelAbove = CloseEnough;

        private static float Gap(float time, float target)
        {
            if (target == float.MaxValue) return -time; // o mais lento ganha
            // Mais rápido que o alvo dá para cansar o carro até ele; mais lento não tem volta.
            return time < target ? (target - time) * FasterGapWeight : time - target;
        }

        /// <summary>Peso de quem anda mais que o alvo na escolha (o desgaste chega até o alvo).</summary>
        private const float FasterGapWeight = 0.5f;

        /// <summary>Abaixo desta diferença (fração do alvo) o carro não precisa vir cansado.</summary>
        public const float WearTolerance = 0.005f;

        /// <summary>Pior estado de uma peça do carro cansado (como na loja de usados).</summary>
        private const float WornMinCondition = 0.20f;

        /// <summary>
        /// Cópia do carro com as peças gastas por igual até o tempo previsto chegar ao alvo, sem passar do
        /// risco de quebra de <see cref="MaxRivalRisk"/>. Busca binária: tempo e risco só pioram com o desgaste.
        /// </summary>
        private static CarBuild WearDown(CarBuild build, TrackData track, RaceDistance distance, float target)
        {
            float low = 0f;
            float high = 1f;
            CarBuild best = null;
            for (int step = 0; step < 9; step++)
            {
                float mid = (low + high) * 0.5f;
                CarBuild probe = Worn(build, mid);
                PerformanceSummary summary = CarPhysicsCalculator.Evaluate(probe, track, distance, CategoryRules.Classify(probe));
                bool safe = summary.predictedRun.finished && summary.breakdown.totalRisk < MaxRivalRisk;
                if (safe && summary.predictedRun.elapsedTime <= target)
                {
                    best = probe;
                    low = mid;
                }
                else high = mid;
            }

            return best;
        }

        private static CarBuild Worn(CarBuild build, float severity)
        {
            CarBuild probe = build.Clone();
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                var slot = (PartSlot)i;
                if (!probe.HasTurbo && slot.Group() == PartGroup.Turbo) continue;
                InstalledPart installed = probe.GetInstalled(slot);
                if (installed == null || installed.part.GetReferenceValue(probe.car) <= 0) continue;
                float condition = System.Math.Max(WornMinCondition, 1f - severity);
                probe.SetCondition(slot, (float)System.Math.Round(condition * 100f) / 100f);
            }

            return probe;
        }

        /// <summary>
        /// No máximo quantos modelos recebem o acerto completo de pista numa procura (quando os sorteados não
        /// servem depois de acertados). O normal é um só.
        /// </summary>
        public const int TunedPerMatch = 8;

        private struct RoughPick
        {
            public CarData car;
            public CarPrep prep;
            public float estimate;
        }

        /// <summary>
        /// A fila de carros a tentar, pela conta rápida (só o pacote da preparação, sem encomendas nem acerto:
        /// milissegundos cada): um de cada modelo, na preparação mais perto do alvo. Na frente, sorteados pela
        /// <paramref name="seed"/>, os que devem chegar no alvo depois de acertados; atrás, os outros, do mais
        /// perto para o mais longe.
        /// </summary>
        private static List<RoughPick> RankRough(GameDatabase database, CarBuild player, TrackData track, RaceDistance distance,
            RaceCategory category, EventClass eventClass, bool otherModel, float target, uint seed)
        {
            var rough = new List<RoughPick>();
            List<CarData> cars = database.AvailableCars;
            for (int c = 0; c < cars.Count; c++)
            {
                CarData car = cars[c];
                if (car.Drivetrain != player.car.Drivetrain) continue;
                if (otherModel == (car.id == player.car.id)) continue;

                // A preparação mais perto do alvo deste modelo.
                bool found = false;
                var best = new RoughPick();
                for (int p = 0; p < AllPreps.Length; p++)
                {
                    float estimate = RoughTime(database, car, AllPreps[p], eventClass, track, distance, category);
                    if (starved) return rough;
                    if (estimate == -1f) continue;
                    if (found && RoughGap(estimate, target) >= RoughGap(best.estimate, target)) continue;
                    best = new RoughPick { car = car, prep = AllPreps[p], estimate = estimate };
                    found = true;
                }

                if (found) rough.Add(best);
            }

            // Ordem fixa (pelo id) antes de tudo: o resultado não depende da ordem do catálogo.
            rough.Sort((a, b) => string.CompareOrdinal(a.car.id, b.car.id));
            var likely = new List<RoughPick>();
            var rest = new List<RoughPick>();
            for (int i = 0; i < rough.Count; i++)
            {
                bool inWindow = target != float.MaxValue && rough[i].estimate > 0f &&
                                InWindow(rough[i].estimate * (1f - TypicalTuneGain), target);
                (inWindow ? likely : rest).Add(rough[i]);
            }

            var queue = new List<RoughPick>();
            for (int n = 0; n < likely.Count; n++)
                queue.Add(likely[(int)((seed + (uint)n) % (uint)likely.Count)]);
            // Ordenação estável: empate na distância fica na ordem do id.
            var order = new List<int>();
            for (int i = 0; i < rest.Count; i++) order.Add(i);
            order.Sort((a, b) =>
            {
                int byGap = RoughGap(rest[a].estimate, target).CompareTo(RoughGap(rest[b].estimate, target));
                return byGap != 0 ? byGap : a.CompareTo(b);
            });
            for (int i = 0; i < order.Count; i++) queue.Add(rest[order[i]]);
            return queue;
        }

        /// <summary>Quanto o acerto de pista costuma tirar do tempo da conta rápida.</summary>
        private const float TypicalTuneGain = 0.04f;

        private static float RoughGap(float estimate, float target)
        {
            float penalty = 0f;
            if (estimate < 0f)
            {
                estimate = -estimate;
                penalty = 1000f;
            }
            if (target == float.MaxValue) return penalty - estimate; // jogador que não completa: o mais lento primeiro
            return penalty + Gap(estimate * (1f - TypicalTuneGain), target);
        }

        private static readonly Dictionary<string, float> RoughCache = new Dictionary<string, float>();

        private static float RoughTime(GameDatabase database, CarData car, CarPrep prep, EventClass eventClass, TrackData track,
            RaceDistance distance, RaceCategory category)
        {
            string key = car.id + "|" + (int)prep + "|" + (int)eventClass + "|" + track.id + "|" + (int)distance + "|" + (int)category;
            float cached;
            if (RoughCache.TryGetValue(key, out cached)) return cached;
            if (stepping != null && (starved || System.Diagnostics.Stopwatch.GetTimestamp() > roughDeadline))
            {
                starved = true;
                return -1f;
            }

            CarBuild build = CarBuild.CreateStock(car, database);
            BuildPresets.Apply(database, build, prep, eventClass);
            float time = PredictTime(build, track, distance);
            // Categoria diferente na conta rápida vai para o fim da fila (o acerto pode mudar, mas é raro).
            if (time > 0f && category != RaceCategory.Livre && CategoryRules.Classify(build) != category) time = -time;
            RoughCache[key] = time;
            return time;
        }

        /// <summary>Carros prontos (montados e acertados) por chave de <see cref="Cache"/>, sirvam ou não de adversário.</summary>
        private static readonly Dictionary<string, CarBuild> Builds = new Dictionary<string, CarBuild>();

        /// <summary>
        /// O carro pronto da chave, com o acerto grosso (ele é levado ao tempo da etapa depois, cansado se preciso).
        /// Na procura aos pedaços faz um pedaço da montagem por vez e devolve null (com <see cref="starved"/>) enquanto
        /// o carro não fica pronto.
        /// </summary>
        private static CarBuild ReadyBuild(string key, GameDatabase database, CarData car, CarPrep prep, EventClass eventClass,
            TrackData track, RaceDistance distance, bool quick = true)
        {
            CarBuild build;
            if (Builds.TryGetValue(key, out build)) return build;

            PresetJob job;
            if (!Jobs.TryGetValue(key, out job))
                Jobs[key] = job = BuildPresets.StartCreate(database, car, prep, eventClass, track, distance, quick);
            if (stepping != null)
            {
                // Um pedaço da montagem por pedaço da procura; o carro só segue adiante quando fica pronto.
                bool more = presetStepUsed || job.Step();
                presetStepUsed = true;
                if (more)
                {
                    starved = true;
                    // Quase sempre são poucos carros; se um não servir e vier outro, a barra não volta.
                    stepping.Progress = System.Math.Max(stepping.Progress,
                        1f - (1f - 0.95f * job.Progress) / (stepping.Tuned + 1f));
                    return null;
                }

                stepping.Tuned++;
            }
            else
            {
                job.RunToEnd();
            }

            Jobs.Remove(key);
            Builds[key] = job.Build;
            return job.Build;
        }

        private static string ReadyKey(CarData car, CarPrep prep, EventClass eventClass, TrackData track, RaceDistance distance)
        {
            return car.id + "|" + (int)prep + "|" + (int)eventClass + "|" + track.id + "|" + (int)distance;
        }

        private static Candidate? Get(GameDatabase database, CarData car, CarPrep prep, EventClass eventClass, TrackData track,
            RaceDistance distance)
        {
            string key = ReadyKey(car, prep, eventClass, track, distance);
            Candidate? cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            Candidate? result = null;
            CarBuild build = ReadyBuild(key, database, car, prep, eventClass, track, distance);
            if (build == null) return null; // procura aos pedaços: o carro ainda não ficou pronto

            RaceCategory category = CategoryRules.Classify(build);
            string reason;
            bool fits = eventClass == EventClass.Livre
                ? CategoryRules.CanEnterOpen(build, track, distance, out reason)
                : CategoryRules.CanEnter(build, track, distance, category, out reason);
            if (fits)
            {
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
                RunResult run = CarPhysicsCalculator.SimulateRun(spec, distance, DriverProfile.Ideal(), RunOptions.Prediction());
                if (run.finished && CarPhysicsCalculator.EstimateBreakdown(run.state).totalRisk < MaxRivalRisk)
                    result = new Candidate { car = car, prep = prep, build = build, time = run.elapsedTime };
            }

            Cache[key] = result;
            return result;
        }

        /// <summary>Primeiras palavras que não dizem o carro sozinhas: o nome curto leva também a segunda.</summary>
        private static readonly HashSet<string> TwoWordNames = new HashSet<string> { "Boi", "Dona", "Perua" };

        /// <summary>O nome curto do carro para o apelido do piloto ("Opalão 4.1" → "Opalão", "Boi Bravo 1.8" → "Boi Bravo").</summary>
        public static string ShortCarName(CarData car)
        {
            string name = car.displayName;
            int space = name.IndexOf(' ');
            if (space > 0 && TwoWordNames.Contains(name.Substring(0, space)))
                space = name.IndexOf(' ', space + 1);
            return space > 0 ? name.Substring(0, space) : name;
        }
    }
}
