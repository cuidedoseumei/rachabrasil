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
    }

    /// <summary>
    /// Monta o adversário de uma etapa da carreira: outro carro, da mesma tração (e da mesma
    /// categoria nas pistas tratadas), com a preparação que deixa o tempo previsto mais perto do alvo
    /// da etapa: o tempo previsto do carro do jogador mais a folga dele (<see cref="CareerEvent.playerEdge"/>).
    /// Se o carro mais perto ainda anda mais que o alvo, ele vem cansado (peças gastas) até chegar lá.
    /// Os dois tempos são de piloto perfeito: na pista, conta também a experiência de cada um.
    /// </summary>
    public static class RivalMatcher
    {
        /// <summary>Folga, em fração do tempo do jogador, para sortear entre os carros mais parelhos.</summary>
        public const float CloseEnough = 0.015f;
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
        }

        /// <summary>A classe de preparação que cabe na categoria (Livre fora das categorias oficiais).</summary>
        public static EventClass ClassFor(RaceCategory category)
        {
            switch (category)
            {
                case RaceCategory.DA:
                case RaceCategory.TA:
                    return EventClass.Aspirado;
                case RaceCategory.DTR:
                case RaceCategory.TTR:
                    return EventClass.TurboRadial;
                case RaceCategory.DTS:
                case RaceCategory.TTS:
                    return EventClass.TurboSlick;
                default:
                    return EventClass.Livre;
            }
        }

        private static readonly CarPrep[] AllPreps =
            { CarPrep.Original, CarPrep.Mexido, CarPrep.AspiradoForte, CarPrep.TurboDeRua, CarPrep.TurboForte, CarPrep.Bolido };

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
        public static CareerRival Match(GameDatabase database, CareerEvent careerEvent, CarBuild player, RaceCategory category)
        {
            TrackData track = database.GetTrack(careerEvent.trackId);
            if (track == null || player == null) return null;

            RaceDistance distance = careerEvent.distance;
            float playerTime = PredictTime(player, track, distance);
            EventClass eventClass = ClassFor(category);

            // Carro do jogador que não completa: o adversário mais lento que houver.
            float target = playerTime > 0f ? playerTime * (1f + careerEvent.playerEdge) : float.MaxValue;

            var options = new List<Candidate>();
            CollectCandidates(database, player, track, distance, category, eventClass, true, target, options);
            float bestGap = BestGap(options, target);
            // Nenhum outro carro da mesma tração fica parelho (o mais lento de todos, original, por exemplo):
            // o mesmo modelo do jogador entra se chegar mais perto.
            if (options.Count == 0 || (playerTime > 0f && bestGap > target * SameModelAbove))
            {
                var same = new List<Candidate>();
                CollectCandidates(database, player, track, distance, category, eventClass, false, target, same);
                if (same.Count > 0 && BestGap(same, target) < bestGap)
                {
                    options = same;
                    bestGap = BestGap(options, target);
                }
            }

            if (options.Count == 0) return null;

            // Entre os mais parelhos, o sorteio fixo da etapa escolhe (a mesma etapa dá o mesmo adversário).
            float tolerance = playerTime > 0f ? bestGap + target * CloseEnough : bestGap;
            var close = new List<Candidate>();
            for (int i = 0; i < options.Count; i++)
                if (Gap(options[i].time, target) <= tolerance + 1e-4f) close.Add(options[i]);
            Candidate chosen = close[(careerEvent.level * 31 + careerEvent.stage * 17) % close.Count];

            // Anda mais que o alvo: o carro vem cansado até chegar nele (a cópia guardada não muda).
            CarBuild build = chosen.build;
            float time = chosen.time;
            bool worn = false;
            if (playerTime > 0f && time < target * (1f - WearTolerance))
            {
                CarBuild tired = WearDown(build, track, distance, target);
                float tiredTime = tired != null ? PredictTime(tired, track, distance) : -1f;
                if (tiredTime > time)
                {
                    build = tired;
                    time = tiredTime;
                    worn = true;
                }
            }

            return new CareerRival
            {
                name = careerEvent.rivalNickname + " do " + ShortCarName(chosen.car),
                car = chosen.car,
                prep = chosen.prep,
                skill = careerEvent.rivalSkill,
                build = build,
                predictedTime = time,
                playerTime = playerTime,
                worn = worn
            };
        }

        /// <summary>Acima desta diferença (fração do tempo do jogador), o mesmo modelo do jogador pode ser o adversário.</summary>
        public const float SameModelAbove = 0.02f;

        private static float BestGap(List<Candidate> options, float target)
        {
            float best = float.MaxValue;
            for (int i = 0; i < options.Count; i++)
                best = System.Math.Min(best, Gap(options[i].time, target));
            return best;
        }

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

        /// <summary>Quantas montagens, das mais promissoras pela conta rápida, recebem o acerto completo de pista.</summary>
        public const int TunedPerMatch = 6;

        private static void CollectCandidates(GameDatabase database, CarBuild player, TrackData track, RaceDistance distance,
            RaceCategory category, EventClass eventClass, bool otherModel, float target, List<Candidate> options)
        {
            // 1) Conta rápida: só o pacote da preparação, sem encomendas nem acerto (milissegundos cada).
            var rough = new List<KeyValuePair<float, CarData>>();
            var roughPrep = new List<CarPrep>();
            List<CarData> cars = database.AvailableCars;
            for (int c = 0; c < cars.Count; c++)
            {
                CarData car = cars[c];
                if (car.Drivetrain != player.car.Drivetrain) continue;
                if (otherModel == (car.id == player.car.id)) continue;

                for (int p = 0; p < AllPreps.Length; p++)
                {
                    float estimate = RoughTime(database, car, AllPreps[p], eventClass, track, distance, category);
                    if (estimate == -1f) continue;
                    // A classe pode igualar pacotes (Bólido vira Aspirado Forte na DA): uma vez só.
                    bool same = false;
                    for (int r = rough.Count - 1; r >= 0 && rough[r].Value == car; r--)
                        if (rough[r].Key == estimate) same = true;
                    if (same) continue;
                    rough.Add(new KeyValuePair<float, CarData>(estimate, car));
                    roughPrep.Add(AllPreps[p]);
                }
            }

            // 2) Acerto completo só nas mais perto (o acerto costuma tirar alguns por cento do tempo).
            var order = new List<int>();
            for (int i = 0; i < rough.Count; i++) order.Add(i);
            order.Sort((a, b) => RoughGap(rough[a].Key, target).CompareTo(RoughGap(rough[b].Key, target)));

            for (int i = 0; i < order.Count && options.Count < TunedPerMatch; i++)
            {
                int k = order[i];
                Candidate? candidate = Get(database, rough[k].Value, roughPrep[k], eventClass, track, distance);
                if (!candidate.HasValue) continue;
                // Na pista tratada o adversário corre na mesma categoria do jogador.
                if (category != RaceCategory.Livre && CategoryRules.Classify(candidate.Value.build) != category) continue;
                options.Add(candidate.Value);
            }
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

            CarBuild build = CarBuild.CreateStock(car, database);
            BuildPresets.Apply(database, build, prep, eventClass);
            float time = PredictTime(build, track, distance);
            // Categoria diferente na conta rápida vai para o fim da fila (o acerto pode mudar, mas é raro).
            if (time > 0f && category != RaceCategory.Livre && CategoryRules.Classify(build) != category) time = -time;
            RoughCache[key] = time;
            return time;
        }

        private static Candidate? Get(GameDatabase database, CarData car, CarPrep prep, EventClass eventClass, TrackData track,
            RaceDistance distance)
        {
            string key = car.id + "|" + (int)prep + "|" + (int)eventClass + "|" + track.id + "|" + (int)distance;
            Candidate? cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            Candidate? result = null;
            CarBuild build = BuildPresets.Create(database, car, prep, eventClass, track, distance);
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

        /// <summary>O nome curto do carro para o apelido do piloto ("Opalão 4100" → "Opalão").</summary>
        public static string ShortCarName(CarData car)
        {
            string name = car.displayName;
            int space = name.IndexOf(' ');
            return space > 0 ? name.Substring(0, space) : name;
        }
    }
}
