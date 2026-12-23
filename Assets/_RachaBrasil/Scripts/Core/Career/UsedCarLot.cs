using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Career
{
    /// <summary>Um carro à venda na loja de usados: como está, quanto custa e o que rende consertado.</summary>
    public sealed class UsedCarListing
    {
        /// <summary>Posição na leva da loja (o save marca as vendidas por ela).</summary>
        public int index;
        /// <summary>O carro como está: peças do dono anterior, gastas, talvez com uma quebrada.</summary>
        public CarBuild build;
        /// <summary>O que o dono anterior mexeu.</summary>
        public CarPrep prep;
        public string sellerName;
        /// <summary>O que mais pesa no estado do carro ("motor cansado", "câmbio quebrado"...).</summary>
        public string conditionNote;
        public int price;
        /// <summary>Revisão completa do carro (todas as peças a 100%).</summary>
        public int repairCost;
        /// <summary>
        /// As poucas peças com problema (a quebrada entra aqui também). O resto do carro vem em bom estado,
        /// só com o uso normal.
        /// </summary>
        public readonly List<PartSlot> problemSlots = new List<PartSlot>();
        /// <summary>Conserto só das peças com problema: o que deixa o carro pronto para disputar.</summary>
        public int problemRepairCost;
        /// <summary>Tempo previsto na pista de referência como está (com a peça quebrada consertada).</summary>
        public float predictedTime;
        /// <summary>Tempo previsto com as peças com problema consertadas: o que o carro rende depois do conserto.</summary>
        public float repairedTime;
        public float riskPerRun;
        /// <summary>Peça quebrada: o carro não anda até consertá-la. Só vale com <see cref="hasBrokenPart"/>.</summary>
        public PartSlot brokenSlot;
        public bool hasBrokenPart;
        public int brokenRepairCost;

        public CarData Car
        {
            get { return build.car; }
        }
    }

    /// <summary>A loja de usados de uma vez: a leva de carros e a faixa de tempo dos carros novos do degrau.</summary>
    public sealed class UsedCarLotStock
    {
        public int batch;
        public int tier;
        public TrackData track;
        public RaceDistance distance;
        /// <summary>Faixa de tempo dos carros novos do degrau (originais de fábrica) na pista de referência.</summary>
        public float newFastest;
        public float newSlowest;
        public readonly List<UsedCarListing> listings = new List<UsedCarListing>();
    }

    /// <summary>
    /// Loja de usados da carreira. Vende carros de até um degrau acima, sem a trava de degrau da
    /// concessionária, mas cansados: cada um vem com o que o dono anterior montou e com problema em
    /// poucas peças (2 ou 3), gastas para andar na faixa de tempo dos carros novos do degrau; o resto
    /// vem em bom estado. O conserto dessas peças cabe no dinheiro que sobra da compra e leva o carro
    /// ao que ele rende de verdade; depois, com mais dinheiro, se prepara na oficina como qualquer outro.
    /// A leva troca a cada <see cref="RacesPerRefresh"/> corridas e sai sempre igual para a mesma
    /// carreira, leva e degrau (não precisa ir para o save, só as vendidas).
    /// </summary>
    public static class UsedCarLot
    {
        public const int ListingsPerBatch = 12;
        /// <summary>Destes, quantos são de carros do degrau de cima (os que a concessionária ainda não vende).</summary>
        public const int UpperTierListings = 5;
        public const int RacesPerRefresh = 3;
        /// <summary>
        /// A loja vende pelo mesmo valor que paga num usado (<see cref="EconomyRules.CarResale"/>, que já desconta
        /// o conserto das peças originais), vezes isto. Comprar e vender de volta não dá lucro: o conserto só
        /// volta 60% no valor do carro.
        /// </summary>
        public const float DealerMargin = 1.0f;
        /// <summary>A primeira vaga de cada leva é um carro do degrau de cima que caiba no bolso: sobra isto do orçamento.</summary>
        public const int OpportunityReserve = 1500;
        /// <summary>Nenhuma peça vem abaixo disto (a quebrada é à parte).</summary>
        public const float MinCondition = 0.20f;
        /// <summary>Um usado anda pelo menos isto mais devagar que o mesmo carro novo.</summary>
        public const float MinLossSec = 0.15f;
        /// <summary>Quanto o usado pode ficar mais rápido que o tempo sorteado na faixa dos novos.</summary>
        public const float FitToleranceSec = 0.25f;
        /// <summary>Risco de quebra por puxada máximo de um usado à venda: gasto, mas não uma bomba-relógio.</summary>
        public const float MaxRiskPerRun = 0.02f;
        /// <summary>Peças com problema num usado (a quebrada conta): o resto vem só com o uso normal.</summary>
        public const int MinProblemParts = 2;
        public const int MaxProblemParts = 3;
        /// <summary>Estado das peças sem problema: uso normal, nada que precise de conserto para correr.</summary>
        public const float HealthyMinCondition = 0.85f;
        /// <summary>
        /// O conserto das peças com problema custa no máximo isto do preço do carro, para caber no que sobra
        /// de quem comprou o carro com folga.
        /// </summary>
        public const float MaxProblemRepairShare = 0.30f;
        /// <summary>Chance de cada peça do dono anterior já ter sido vendida antes do carro (volta a original).</summary>
        public const float ModSoldChance = 0.35f;
        /// <summary>Chance de o carro vir parado, com uma peça quebrada.</summary>
        public const float BrokenChance = 0.2f;
        /// <summary>Tentativas de montar um anúncio que caiba na faixa antes de desistir da vaga.</summary>
        private const int MaxAttempts = 8;

        private static readonly string[] Sellers =
        {
            "Seu Jairo", "Dona Cida", "Bira da Funilaria", "Tiozinho da Feira", "Neguinho do Som", "Seu Osvaldo",
            "Paulão Mecânico", "Dona Marlene", "Zé Ruela", "Cabeça do Lava-Rápido", "Seu Tião", "Rose da Auto-Escola"
        };

        /// <summary>Lugares que vêm quebrados num carro parado (só os que têm conserto com preço).</summary>
        private static readonly PartSlot[] BreakableSlots =
        {
            PartSlot.Cambio, PartSlot.Embreagem, PartSlot.Junta, PartSlot.Bomba, PartSlot.Diferencial
        };

        /// <summary>Peças do dono anterior que podem ter sido vendidas antes do carro.</summary>
        private static readonly PartSlot[] RemovableMods =
        {
            PartSlot.Pneus, PartSlot.Suspensao, PartSlot.Amortecedores, PartSlot.Comando, PartSlot.Admissao,
            PartSlot.ColetorEscape, PartSlot.Escape, PartSlot.Carter
        };

        private enum WearStory
        {
            Geral = 0,
            Motor = 1,
            Transmissao = 2,
            Chassi = 3
        }

        /// <summary>Leva da loja para o número de corridas feitas.</summary>
        public static int BatchFor(int racesDone)
        {
            return Mathf.Max(0, racesDone) / RacesPerRefresh;
        }

        /// <summary>Corridas até a loja trocar os carros.</summary>
        public static int RacesUntilRefresh(int racesDone)
        {
            return RacesPerRefresh - Mathf.Max(0, racesDone) % RacesPerRefresh;
        }

        /// <summary>Monta a leva da loja. <paramref name="salt"/> separa uma carreira da outra.</summary>
        public static UsedCarLotStock Generate(GameDatabase database, int tier, int batch, int salt, TrackData track,
            RaceDistance distance = RaceDistance.M201)
        {
            var stock = new UsedCarLotStock { batch = batch, tier = tier, track = track, distance = distance };
            NewCarBand(database, tier, track, distance, out stock.newFastest, out stock.newSlowest);

            List<CarData> upper = new List<CarData>();
            List<CarData> lower = new List<CarData>();
            List<CarData> available = database.AvailableCars;
            for (int i = 0; i < available.Count; i++)
            {
                CarData car = available[i];
                if (car.careerTier == tier + 1) upper.Add(car);
                else if (car.careerTier <= tier && car.careerTier >= tier - 1) lower.Add(car);
            }

            if (upper.Count == 0) upper = lower;
            if (lower.Count == 0) lower = upper;
            if (upper.Count == 0) return stock;

            // Orçamento da "oportunidade" (a primeira vaga): o dinheiro do começo da carreira ou o carro novo
            // mais caro do degrau, menos uma sobra para as primeiras corridas.
            int priciestNew = 0;
            for (int i = 0; i < available.Count; i++)
                if (available[i].careerTier == tier) priciestNew = Mathf.Max(priciestNew, available[i].priceBRL);
            int opportunityBudget = Mathf.Max(EconomyRules.StartingMoney, priciestNew) - OpportunityReserve;

            var used = new Dictionary<string, int>();
            for (int i = 0; i < ListingsPerBatch; i++)
            {
                var random = new System.Random(Hash(salt, batch, tier, i));
                UsedCarListing listing = null;
                for (int attempt = 0; attempt < MaxAttempts && listing == null; attempt++)
                {
                    // Carro do degrau de cima que não cabe na faixa (bom demais até gasto): a vaga vai para um de baixo.
                    int upperAttempts = i == 0 ? MaxAttempts - 2 : MaxAttempts / 2;
                    List<CarData> pool = i < UpperTierListings && attempt < upperAttempts ? upper : lower;
                    // Até dois do mesmo modelo: com o degrau de cima de um modelo só, a vaga vai para um de baixo.
                    CarData car = PickCar(pool, used, random) ?? PickCar(lower, used, random) ?? PickCar(upper, used, random);
                    if (car == null) break;
                    listing = TryCreateListing(database, car, tier, i, random, track, distance, stock.newFastest, stock.newSlowest);
                    // A oportunidade cabe no bolso já com o conserto do que tem problema.
                    if (listing != null && i == 0 && listing.price + listing.problemRepairCost > opportunityBudget) listing = null;
                }

                if (listing == null) continue;
                int count;
                used.TryGetValue(listing.Car.id, out count);
                used[listing.Car.id] = count + 1;
                stock.listings.Add(listing);
            }

            return stock;
        }

        /// <summary>Um carro do grupo, no máximo dois do mesmo modelo numa leva; null se o grupo já deu os dele.</summary>
        private static CarData PickCar(List<CarData> pool, Dictionary<string, int> used, System.Random random)
        {
            if (pool.Count == 0) return null;
            int start = random.Next(pool.Count);
            for (int k = 0; k < pool.Count; k++)
            {
                CarData car = pool[(start + k) % pool.Count];
                int count;
                used.TryGetValue(car.id, out count);
                if (count < 2) return car;
            }

            return null;
        }

        /// <summary>Faixa de tempo dos carros novos (originais) do degrau, ou do degrau mais alto abaixo dele que tenha carro.</summary>
        public static void NewCarBand(GameDatabase database, int tier, TrackData track, RaceDistance distance,
            out float fastest, out float slowest)
        {
            fastest = float.MaxValue;
            slowest = 0f;
            List<CarData> available = database.AvailableCars;
            for (int t = tier; t >= 1 && slowest <= 0f; t--)
            {
                for (int i = 0; i < available.Count; i++)
                {
                    if (available[i].careerTier != t) continue;
                    CarBuild stock = CarBuild.CreateStock(available[i], database);
                    float time = PredictTime(stock, track, distance);
                    if (time <= 0f) continue;
                    fastest = Mathf.Min(fastest, time);
                    slowest = Mathf.Max(slowest, time);
                }
            }

            if (slowest <= 0f)
            {
                fastest = 0f;
                slowest = 0f;
            }
        }

        /// <summary>Tempo previsto (s) do carro como está; -1 se não completa.</summary>
        public static float PredictTime(CarBuild build, TrackData track, RaceDistance distance)
        {
            PerformanceSummary summary = CarPhysicsCalculator.Evaluate(build, track, distance, CategoryRules.Classify(build));
            return summary.predictedRun.finished ? summary.predictedRun.elapsedTime : -1f;
        }

        /// <summary>
        /// Monta um anúncio do carro, ou null se ele não cabe na faixa de tempo dos novos nem gasto e sem
        /// as peças do dono anterior.
        /// </summary>
        private static UsedCarListing TryCreateListing(GameDatabase database, CarData car, int tier, int index, System.Random random,
            TrackData track, RaceDistance distance, float bandFastest, float bandSlowest)
        {
            CarPrep prep = PickPrep(tier, random);
            CarBuild build = CarBuild.CreateStock(car, database);
            BuildPresets.Apply(database, build, prep);

            // Parte das peças do dono anterior já foi vendida antes do carro: volta a original.
            List<PartSlot> mods = ModdedSlots(database, build);
            for (int i = mods.Count - 1; i >= 0; i--)
            {
                if (random.NextDouble() >= ModSoldChance) continue;
                RevertToStock(database, build, mods[i]);
                mods.RemoveAt(i);
            }

            // O mapa do dono anterior não vale para o motor gasto: a injeção programável volta ao mapa padrão.
            CarPhysicsCalculator.GenerateDefaultEcuMap(build);

            // A história do carro diz onde estão os problemas: só 2 ou 3 peças (a quebrada conta). O resto
            // vem com o uso normal, sem precisar de conserto para correr.
            var story = (WearStory)random.Next(4);
            bool broken = random.NextDouble() < BrokenChance;
            PartSlot brokenSlot = BreakableSlots[random.Next(BreakableSlots.Length)];
            if (!Repairable(build, brokenSlot)) broken = false;
            int problemCount = MinProblemParts + random.Next(MaxProblemParts - MinProblemParts + 1);
            List<PartSlot> problems = PickProblems(build, story, broken ? problemCount - 1 : problemCount, random,
                broken ? brokenSlot : (PartSlot?)null);
            if (problems.Count == 0) return null;

            var weights = new float[GameEnumExtensions.PartSlotCount];
            var healthy = new float[GameEnumExtensions.PartSlotCount];
            for (int i = 0; i < weights.Length; i++)
            {
                // A quebrada não entra na calibragem: o tempo e o risco do anúncio valem com ela consertada.
                bool worn = problems.Contains((PartSlot)i) && !(broken && (PartSlot)i == brokenSlot);
                weights[i] = worn ? Range(random, 0.80f, 1.00f) : 0f;
                healthy[i] = Mathf.Round(Range(random, HealthyMinCondition, 1f) * 100f) / 100f;
            }

            float bandPick = (float)random.NextDouble();
            float extraLoss = Range(random, 0f, 0.30f);
            string seller = Sellers[random.Next(Sellers.Length)];

            // Alvo: um tempo dentro da faixa dos carros novos do degrau, e sempre mais lento que o mesmo carro novo.
            // Se nem gasto o carro chega lá, sai a peça do dono anterior que mais anda (o pneu primeiro).
            float repairedTime;
            float target;
            float severity;
            float predicted;
            while (true)
            {
                ApplyHealthy(build, healthy, problems);
                CarBuild fixedProbe = build.Clone();
                repairedTime = PredictTime(fixedProbe, track, distance);
                if (repairedTime <= 0f) return null;
                target = bandSlowest > 0f ? Mathf.Lerp(bandFastest, bandSlowest, bandPick) : repairedTime;
                if (target < repairedTime + MinLossSec) target = repairedTime + MinLossSec + extraLoss;

                float[] slotWeights = WeightsFor(build, weights);
                severity = CalibrateWear(build, slotWeights, track, distance, target);
                CarBuild probe = build.Clone();
                ApplyWear(probe, slotWeights, severity);
                predicted = PredictTime(probe, track, distance);
                if (predicted <= 0f) return null;
                // As peças com problema quase não pesam no tempo (câmbio, diferencial): fica para outra história.
                if (predicted < repairedTime + MinLossSec * 0.5f) return null;
                if (predicted >= target - FitToleranceSec) break;
                if (mods.Count == 0) return null;

                int pick = mods.IndexOf(PartSlot.Pneus);
                if (pick < 0) pick = random.Next(mods.Count);
                RevertToStock(database, build, mods[pick]);
                mods.RemoveAt(pick);
                CarPhysicsCalculator.GenerateDefaultEcuMap(build);
            }

            ApplyWear(build, WeightsFor(build, weights), severity);

            var listing = new UsedCarListing
            {
                index = index,
                build = build,
                prep = mods.Count > 0 ? prep : CarPrep.Original,
                sellerName = seller,
                predictedTime = predicted,
                repairedTime = repairedTime
            };

            listing.riskPerRun = RiskPerRun(build, track, distance);
            for (int i = 0; i < problems.Count; i++)
                if (build.GetCondition(problems[i]) < 0.999f) listing.problemSlots.Add(problems[i]);
            if (broken)
            {
                build.SetCondition(brokenSlot, 0f);
                listing.hasBrokenPart = true;
                listing.brokenSlot = brokenSlot;
                listing.brokenRepairCost = build.GetRepairCost(brokenSlot);
                listing.problemSlots.Insert(0, brokenSlot);
            }

            if (listing.problemSlots.Count == 0) return null;
            for (int i = 0; i < listing.problemSlots.Count; i++)
                listing.problemRepairCost += build.GetRepairCost(listing.problemSlots[i]);

            listing.conditionNote = Note(story, listing);
            listing.repairCost = build.GetTotalRepairCost();
            // Arredonda para cima: revender na hora nunca dá lucro.
            listing.price = Mathf.Max(100, Mathf.CeilToInt(EconomyRules.CarResale(build) * DealerMargin / 100f) * 100);
            if (listing.problemRepairCost > listing.price * MaxProblemRepairShare) return null;
            return listing;
        }

        /// <summary>
        /// Quanto gastar o carro (0 = como está, 1 = cada peça no máximo do peso dela) para andar no
        /// <paramref name="target"/> sem passar de <see cref="MaxRiskPerRun"/>. Busca binária: tempo e
        /// risco só pioram com o desgaste.
        /// </summary>
        private static float CalibrateWear(CarBuild build, float[] weights, TrackData track, RaceDistance distance, float target)
        {
            if (Fits(build, weights, 1f, track, distance, target)) return 1f;

            float low = 0f;
            float high = 1f;
            for (int step = 0; step < 10; step++)
            {
                float mid = (low + high) * 0.5f;
                if (Fits(build, weights, mid, track, distance, target)) low = mid;
                else high = mid;
            }

            return low;
        }

        private static bool Fits(CarBuild build, float[] weights, float severity, TrackData track, RaceDistance distance, float target)
        {
            CarBuild probe = build.Clone();
            ApplyWear(probe, weights, severity);
            PerformanceSummary summary = CarPhysicsCalculator.Evaluate(probe, track, distance, CategoryRules.Classify(probe));
            return summary.predictedRun.finished && summary.predictedRun.elapsedTime <= target &&
                   summary.breakdown.totalRisk <= MaxRiskPerRun;
        }

        private static float RiskPerRun(CarBuild build, TrackData track, RaceDistance distance)
        {
            return CarPhysicsCalculator.Evaluate(build, track, distance, CategoryRules.Classify(build)).breakdown.totalRisk;
        }

        /// <summary>
        /// Os pesos só valem nas peças que gastam e têm conserto com preço. Carro aspirado não gasta o grupo
        /// do turbo (wastegate, intercooler, blow-off "de série" não existem nele).
        /// </summary>
        private static float[] WeightsFor(CarBuild build, float[] weights)
        {
            var result = new float[weights.Length];
            for (int i = 0; i < weights.Length; i++)
            {
                var slot = (PartSlot)i;
                if (!build.HasTurbo && slot.Group() == PartGroup.Turbo) continue;
                InstalledPart installed = build.GetInstalled(slot);
                if (installed != null && installed.part.GetReferenceValue(build.car) > 0) result[i] = weights[i];
            }

            return result;
        }

        /// <summary>
        /// Lugares em que o carro tem peça do dono anterior que dá para tirar sem desmontar o pacote (o
        /// turbo segue com a injeção, o miolo e o câmbio dele): pneu, suspensão, comando e afins.
        /// </summary>
        private static List<PartSlot> ModdedSlots(GameDatabase database, CarBuild build)
        {
            var slots = new List<PartSlot>();
            for (int i = 0; i < RemovableMods.Length; i++)
            {
                PartSlot slot = RemovableMods[i];
                PartData part = build.GetPart(slot);
                if (part != null && part != database.GetStockPart(slot, build.car)) slots.Add(slot);
            }

            return slots;
        }

        private static void RevertToStock(GameDatabase database, CarBuild build, PartSlot slot)
        {
            PartData stock = database.GetStockPart(slot, build.car);
            if (stock != null) build.Install(stock);
        }

        private static void ApplyWear(CarBuild build, float[] weights, float severity)
        {
            for (int i = 0; i < weights.Length; i++)
            {
                if (weights[i] <= 0f) continue;
                float condition = Mathf.Clamp(1f - severity * weights[i], MinCondition, 1f);
                build.SetCondition((PartSlot)i, Mathf.Round(condition * 100f) / 100f);
            }
        }

        /// <summary>Onde costuma estar o problema em cada história: o primeiro de cada lista sempre entra.</summary>
        private static PartSlot[] StorySlots(WearStory story)
        {
            switch (story)
            {
                case WearStory.Motor: return new[] { PartSlot.Pistoes, PartSlot.Cabecote, PartSlot.Bicos, PartSlot.Molas };
                case WearStory.Transmissao: return new[] { PartSlot.Embreagem, PartSlot.Cambio, PartSlot.Diferencial };
                case WearStory.Chassi: return new[] { PartSlot.Pneus, PartSlot.Suspensao, PartSlot.Amortecedores };
                default: return new[] { PartSlot.Pneus, PartSlot.Embreagem, PartSlot.Cabecote, PartSlot.Pistoes };
            }
        }

        /// <summary>
        /// As peças com problema: a principal da história e mais umas sorteadas dela, até <paramref name="count"/>.
        /// A quebrada (se tem) já é uma das peças com problema e não se repete aqui.
        /// </summary>
        private static List<PartSlot> PickProblems(CarBuild build, WearStory story, int count, System.Random random, PartSlot? broken)
        {
            var result = new List<PartSlot>();
            PartSlot[] slots = StorySlots(story);
            var rest = new List<PartSlot>();
            for (int i = 0; i < slots.Length; i++)
            {
                if (!Repairable(build, slots[i]) || (broken.HasValue && slots[i] == broken.Value)) continue;
                if (result.Count == 0) result.Add(slots[i]);
                else rest.Add(slots[i]);
            }

            while (result.Count < count && rest.Count > 0)
            {
                int pick = random.Next(rest.Count);
                result.Add(rest[pick]);
                rest.RemoveAt(pick);
            }

            if (broken.HasValue) result.Add(broken.Value);
            return result;
        }

        /// <summary>A peça gasta e tem conserto com preço (o grupo do turbo só conta em carro turbo).</summary>
        private static bool Repairable(CarBuild build, PartSlot slot)
        {
            if (!build.HasTurbo && slot.Group() == PartGroup.Turbo) return false;
            InstalledPart installed = build.GetInstalled(slot);
            return installed != null && installed.part.GetReferenceValue(build.car) > 0;
        }

        /// <summary>O uso normal nas peças sem problema (o grupo do turbo de um aspirado fica inteiro).</summary>
        private static void ApplyHealthy(CarBuild build, float[] healthy, List<PartSlot> problems)
        {
            for (int i = 0; i < healthy.Length; i++)
            {
                var slot = (PartSlot)i;
                if (problems.Contains(slot)) continue;
                build.SetCondition(slot, Repairable(build, slot) ? healthy[i] : 1f);
            }
        }

        private static string Note(WearStory story, UsedCarListing listing)
        {
            string note;
            switch (story)
            {
                case WearStory.Motor: note = "Motor cansado, fumacinha na partida"; break;
                case WearStory.Transmissao: note = "Embreagem e câmbio no fim"; break;
                case WearStory.Chassi: note = "Suspensão batida e pneus carecas"; break;
                default: note = "Gasto por igual, precisa de revisão"; break;
            }

            if (listing.hasBrokenPart)
                note = "Parado: " + BrokenLabel(listing.brokenSlot) + ". " + note;
            return note;
        }

        /// <summary>As peças com problema, por extenso: "pistões, cabeçote e embreagem".</summary>
        public static string ProblemList(UsedCarListing listing)
        {
            var text = new System.Text.StringBuilder();
            for (int i = 0; i < listing.problemSlots.Count; i++)
            {
                if (i > 0) text.Append(i == listing.problemSlots.Count - 1 ? " e " : ", ");
                text.Append(listing.problemSlots[i].ToLabel().ToLowerInvariant());
            }

            return text.ToString();
        }

        public static string BrokenLabel(PartSlot slot)
        {
            switch (slot)
            {
                case PartSlot.Cambio: return "câmbio quebrado";
                case PartSlot.Embreagem: return "embreagem queimada";
                case PartSlot.Junta: return "junta do cabeçote queimada";
                case PartSlot.Bomba: return "bomba de combustível morta";
                case PartSlot.Diferencial: return "diferencial estourado";
                default: return "peça quebrada";
            }
        }

        /// <summary>O que o dono anterior fez no carro, para a ficha do anúncio.</summary>
        public static string PrepLabel(CarPrep prep)
        {
            switch (prep)
            {
                case CarPrep.Original: return "Original de fábrica";
                case CarPrep.Mexido: return "Mexido: comando, suspensão de rosca e radial";
                case CarPrep.AspiradoForte: return "Aspirado forte: cabeçote, injeção programável e álcool";
                case CarPrep.TurboDeRua: return "Turbo de rua: turbina, miolo forjado e injeção programável";
                case CarPrep.TurboForte: return "Turbo forte: cabeçote, miolo forjado e turbina";
                case CarPrep.TurboDePista: return "Turbo de pista: miolo de competição, turbina grande e drag radial";
                default: return prep.ToLabel();
            }
        }

        /// <summary>O que os donos anteriores costumam ter montado, conforme o degrau do jogador.</summary>
        private static CarPrep PickPrep(int tier, System.Random random)
        {
            double roll = random.NextDouble();
            switch (tier)
            {
                case 1: return roll < 0.60 ? CarPrep.Original : CarPrep.Mexido;
                case 2: return roll < 0.40 ? CarPrep.Original : roll < 0.75 ? CarPrep.Mexido : CarPrep.AspiradoForte;
                case 3:
                    return roll < 0.25 ? CarPrep.Original : roll < 0.50 ? CarPrep.Mexido :
                        roll < 0.75 ? CarPrep.AspiradoForte : CarPrep.TurboDeRua;
                default:
                    return roll < 0.20 ? CarPrep.Mexido : roll < 0.40 ? CarPrep.AspiradoForte :
                        roll < 0.75 ? CarPrep.TurboDeRua : CarPrep.TurboForte;
            }
        }

        private static float Range(System.Random random, float min, float max)
        {
            return min + (max - min) * (float)random.NextDouble();
        }

        /// <summary>Semente estável (não usa string.GetHashCode, que muda entre execuções fora do Unity).</summary>
        private static int Hash(int salt, int batch, int tier, int index)
        {
            unchecked
            {
                uint h = 2166136261u;
                h = (h ^ (uint)salt) * 16777619u;
                h = (h ^ (uint)batch) * 16777619u;
                h = (h ^ (uint)tier) * 16777619u;
                h = (h ^ (uint)index) * 16777619u;
                h ^= h >> 15;
                return (int)(h & 0x7fffffff);
            }
        }

        /// <summary>Número estável de um texto (o nome do piloto separa uma carreira da outra).</summary>
        public static int StableHash(string text)
        {
            unchecked
            {
                uint h = 2166136261u;
                if (text != null)
                    for (int i = 0; i < text.Length; i++)
                        h = (h ^ text[i]) * 16777619u;
                return (int)(h & 0x7fffffff);
            }
        }
    }
}
