using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Career
{
    /// <summary>Uma corrida da carreira já inscrita e paga, pronta para largar.</summary>
    public sealed class CareerRace
    {
        public CareerEvent careerEvent;
        public CareerRival rival;
        public RaceSetup setup;
        public int entryFee;
        public int fuelCost;
        public int moneyBefore;
    }

    /// <summary>O que uma corrida da carreira rendeu e custou: é o que a tela pós-corrida mostra.</summary>
    public sealed class RaceOutcome
    {
        public bool won;
        public string headline;
        public int entryFee;
        public int fuelCost;
        public int prize;
        /// <summary>Saldo da corrida: prêmio − inscrição − combustível.</summary>
        public int net;
        public int moneyAfter;
        public bool firstWin;
        public bool newBestTime;
        /// <summary>Esta vitória passou de etapa (a primeira vitória nela).</summary>
        public bool stageCleared;
        /// <summary>Nível liberado por esta vitória (0 = nenhum).</summary>
        public int unlockedLevel;
        public bool careerCompleted;

        public float[] conditionBefore = new float[GameEnumExtensions.PartSlotCount];
        public float[] conditionAfter = new float[GameEnumExtensions.PartSlotCount];
        public FailureType failure;
        public bool hasBrokenPart;
        public int repairCost;

        /// <summary>Desafios e conquistas que esta corrida fechou (já pagos, fora do <see cref="net"/>).</summary>
        public List<GoalNews> goalNews = new List<GoalNews>();
    }

    /// <summary>
    /// Regras do modo Carreira: comprar e vender carro, níveis e etapas, inscrição, prêmio,
    /// desgaste e quebra depois de cada puxada. Não desenha nada e não grava em disco. Na carreira
    /// não tem aposta: ela fica para o multiplayer online.
    /// </summary>
    public sealed partial class CareerManager
    {
        private readonly GameDatabase database;
        private readonly List<CareerEvent> events;

        public PlayerProfile Profile { get; private set; }

        public IList<CareerEvent> Events
        {
            get { return events; }
        }

        public CareerManager(GameDatabase database, PlayerProfile profile)
        {
            this.database = database;
            Profile = profile;
            events = CareerEvents.Create(database);
        }

        public static PlayerProfile CreateNewProfile(string playerName)
        {
            return new PlayerProfile
            {
                playerName = string.IsNullOrEmpty(playerName) ? "Piloto" : playerName,
                money = EconomyRules.StartingMoney
            };
        }

        // =====================================================================
        //  NÍVEIS E ETAPAS
        // =====================================================================

        /// <summary>Nível em que o jogador está: 1 + níveis fechados (final vencida) em sequência.</summary>
        public int CurrentLevel
        {
            get
            {
                int level = 1;
                while (level < CareerEvents.MaxLevel && IsLevelComplete(level)) level++;
                return level;
            }
        }

        public bool CareerCompleted
        {
            get { return IsLevelComplete(CareerEvents.MaxLevel); }
        }

        /// <summary>O nível fecha quando a última etapa é vencida (as etapas abrem em ordem).</summary>
        public bool IsLevelComplete(int level)
        {
            CareerEvent final = GetStage(level, CareerEvents.StagesPerLevel);
            return final != null && Profile.GetWins(final.id) > 0;
        }

        public CareerEvent GetEvent(string id)
        {
            for (int i = 0; i < events.Count; i++)
                if (events[i].id == id) return events[i];
            return null;
        }

        public CareerEvent GetStage(int level, int stage)
        {
            return GetEvent(CareerEvents.Id(level, stage));
        }

        public List<CareerEvent> GetEvents(int level)
        {
            var list = new List<CareerEvent>();
            for (int i = 0; i < events.Count; i++)
                if (events[i].level == level) list.Add(events[i]);
            return list;
        }

        /// <summary>Etapas vencidas no nível.</summary>
        public int CountStagesWon(int level)
        {
            int count = 0;
            for (int i = 0; i < events.Count; i++)
                if (events[i].level == level && Profile.GetWins(events[i].id) > 0) count++;
            return count;
        }

        /// <summary>A próxima etapa a correr: a primeira ainda não vencida do nível atual (a final, com a carreira completa).</summary>
        public CareerEvent NextEvent
        {
            get
            {
                int level = CurrentLevel;
                for (int stage = 1; stage <= CareerEvents.StagesPerLevel; stage++)
                {
                    CareerEvent careerEvent = GetStage(level, stage);
                    if (careerEvent != null && Profile.GetWins(careerEvent.id) == 0) return careerEvent;
                }

                return GetStage(level, CareerEvents.StagesPerLevel);
            }
        }

        public bool IsEventUnlocked(CareerEvent careerEvent, out string reason)
        {
            reason = null;
            if (careerEvent.level > CurrentLevel)
            {
                reason = "Vença a final do nível " + (careerEvent.level - 1) + " (" +
                         CareerEvents.LevelName(careerEvent.level - 1) + ") para liberar.";
                return false;
            }

            if (careerEvent.stage > 1)
            {
                CareerEvent previous = GetStage(careerEvent.level, careerEvent.stage - 1);
                if (previous != null && Profile.GetWins(previous.id) == 0)
                {
                    reason = "Vença a etapa " + previous.stage + " (" + previous.name + ") para liberar.";
                    return false;
                }
            }

            return true;
        }

        // =====================================================================
        //  CARROS
        // =====================================================================

        public bool IsCarUnlocked(CarData car)
        {
            return car != null && car.careerTier <= CurrentLevel;
        }

        public bool CanBuyCar(CarData car, out string reason)
        {
            reason = null;
            if (car == null)
            {
                reason = "Carro inválido.";
                return false;
            }

            if (car.locked)
            {
                reason = "Carro bloqueado por enquanto.";
                return false;
            }

            if (!IsCarUnlocked(car))
            {
                reason = "Liberado no nível " + car.careerTier + " (" + CareerEvents.LevelName(car.careerTier) + ").";
                return false;
            }

            if (Profile.money < car.priceBRL)
            {
                reason = "Faltam " + EconomyRules.Money(car.priceBRL - Profile.money) + ".";
                return false;
            }

            return true;
        }

        /// <summary>Compra o carro original de fábrica e já o seleciona.</summary>
        public CarBuild BuyCar(CarData car, out string reason)
        {
            if (!CanBuyCar(car, out reason)) return null;
            Spend(car.priceBRL);
            CarBuild build = CarBuild.CreateStock(car, database);
            Profile.garage.Add(build);
            Profile.activeCarInstanceId = build.instanceId;
            return build;
        }

        public int GetSaleValue(CarBuild build)
        {
            int value = EconomyRules.CarResale(build);
            for (int i = 0; i < Profile.storedParts.Count; i++)
            {
                StoredPart stored = Profile.storedParts[i];
                if (stored.carInstanceId == build.instanceId)
                    value += EconomyRules.PartResale(stored.part, build.car, stored.condition);
            }

            return value;
        }

        public bool CanSellCar(CarBuild build, out string reason)
        {
            reason = null;
            if (build == null || !Profile.garage.Contains(build))
            {
                reason = "Este carro não está na sua garagem.";
                return false;
            }

            if (Profile.garage.Count <= 1)
            {
                reason = "É o seu único carro: compre outro antes de vender este.";
                return false;
            }

            return true;
        }

        /// <summary>Vende o carro com as peças montadas e as guardadas dele.</summary>
        public bool SellCar(CarBuild build, out string reason)
        {
            if (!CanSellCar(build, out reason)) return false;
            Earn(GetSaleValue(build));
            Profile.garage.Remove(build);
            Profile.RemoveStoredOf(build.instanceId);
            if (Profile.activeCarInstanceId == build.instanceId)
                Profile.activeCarInstanceId = Profile.garage[0].instanceId;
            return true;
        }

        public void SelectCar(CarBuild build)
        {
            if (build != null && Profile.garage.Contains(build)) Profile.activeCarInstanceId = build.instanceId;
        }

        // =====================================================================
        //  LOJA DE USADOS
        // =====================================================================

        private UsedCarLotStock usedLot;

        /// <summary>Pista e distância em que a loja de usados mede os carros: a primeira etapa do nível, em 201 m.</summary>
        public TrackData UsedLotReferenceTrack
        {
            get
            {
                List<CareerEvent> tierEvents = GetEvents(CurrentLevel);
                TrackData track = tierEvents.Count > 0 ? database.GetTrack(tierEvents[0].trackId) : null;
                return track ?? database.tracks[0];
            }
        }

        /// <summary>Corridas até a loja de usados trocar os carros.</summary>
        public int UsedLotRacesUntilRefresh
        {
            get { return UsedCarLot.RacesUntilRefresh(Profile.stats.races); }
        }

        /// <summary>
        /// A leva atual da loja de usados (troca a cada <see cref="UsedCarLot.RacesPerRefresh"/> corridas e
        /// quando o nível sobe), sem os carros que o jogador já comprou dela. Monta na primeira consulta.
        /// </summary>
        public UsedCarLotStock GetUsedLot()
        {
            int batch = UsedCarLot.BatchFor(Profile.stats.races);
            int tier = CurrentLevel;
            if (Profile.usedLotBatch != batch)
            {
                Profile.usedLotBatch = batch;
                Profile.usedLotSold.Clear();
            }

            if (usedLot == null || usedLot.batch != batch || usedLot.tier != tier)
                usedLot = UsedCarLot.Generate(database, tier, batch, UsedCarLot.StableHash(Profile.playerName),
                    UsedLotReferenceTrack);

            var available = new UsedCarLotStock
            {
                batch = usedLot.batch,
                tier = usedLot.tier,
                track = usedLot.track,
                distance = usedLot.distance,
                newFastest = usedLot.newFastest,
                newSlowest = usedLot.newSlowest
            };
            for (int i = 0; i < usedLot.listings.Count; i++)
                if (!Profile.usedLotSold.Contains(usedLot.listings[i].index)) available.listings.Add(usedLot.listings[i]);
            return available;
        }

        public bool CanBuyUsed(UsedCarListing listing, out string reason)
        {
            reason = null;
            if (listing == null || listing.build == null)
            {
                reason = "Carro inválido.";
                return false;
            }

            if (Profile.usedLotSold.Contains(listing.index))
            {
                reason = "Este carro já foi vendido.";
                return false;
            }

            if (Profile.money < listing.price)
            {
                reason = "Faltam " + EconomyRules.Money(listing.price - Profile.money) + ".";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Compra o usado como está (peças, desgaste e peça quebrada incluídos) e já o seleciona. A trava de
        /// degrau da concessionária não vale aqui: o carro de cima vem gasto, andando como os novos do degrau.
        /// </summary>
        public CarBuild BuyUsed(UsedCarListing listing, out string reason)
        {
            if (!CanBuyUsed(listing, out reason)) return null;
            Spend(listing.price);
            CarBuild build = listing.build.Clone();
            build.instanceId = System.Guid.NewGuid().ToString("N");
            Profile.garage.Add(build);
            Profile.activeCarInstanceId = build.instanceId;
            Profile.usedLotSold.Add(listing.index);
            return build;
        }

        // =====================================================================
        //  INSCRIÇÃO
        // =====================================================================

        /// <summary>
        /// Categoria em que o carro corre a etapa: na rua não tem categoria (Livre); na pista tratada
        /// é a categoria oficial do carro do jeito que está montado. Carro sem categoria oficial
        /// (tração integral, aspirado com nitrometano) corre a pista tratada pela regra livre.
        /// </summary>
        public static RaceCategory ResolveCategory(CareerEvent careerEvent, CarBuild build)
        {
            if (careerEvent.street || build == null) return RaceCategory.Livre;
            return CategoryRules.Classify(build);
        }

        /// <summary>Pista tratada corrida pela regra livre, porque o carro não tem categoria oficial.</summary>
        public static bool RunsOpenRules(CareerEvent careerEvent, CarBuild build)
        {
            return !careerEvent.street && build != null && !CategoryRules.HasOfficialCategory(build);
        }

        private CareerRival cachedRival;
        private string cachedRivalKey;

        /// <summary>
        /// O adversário da etapa para o carro do jogador: outro carro da mesma tração (e categoria), um pouco
        /// mais lento que o dele mas nunca abaixo do ritmo da etapa. Guardado enquanto o carro e a tentativa
        /// não mudam; <paramref name="refresh"/> refaz a conta.
        /// </summary>
        public CareerRival GetRival(CareerEvent careerEvent, CarBuild build, bool refresh = false)
        {
            RaceCategory category;
            int attempt;
            float playerTime;
            string key = RivalKey(careerEvent, build, out category, out attempt, out playerTime);
            if (key == null) return null;
            if (!refresh && cachedRival != null && cachedRivalKey == key) return cachedRival;

            cachedRival = RivalMatcher.Match(database, careerEvent, build, category, attempt);
            cachedRivalKey = key;
            return cachedRival;
        }

        /// <summary>
        /// O mesmo adversário de <see cref="GetRival"/>, procurado aos pedaços para a tela não travar: chame
        /// <see cref="RivalSearch.Step"/> uns milissegundos por quadro. Quando termina, o adversário fica guardado e
        /// <see cref="GetRival"/> (e a inscrição na etapa) o devolve na hora. Null se não há o que procurar.
        /// </summary>
        public RivalSearch StartRivalSearch(CareerEvent careerEvent, CarBuild build)
        {
            RaceCategory category;
            int attempt;
            float playerTime;
            string key = RivalKey(careerEvent, build, out category, out attempt, out playerTime);
            if (key == null) return null;
            if (cachedRival != null && cachedRivalKey == key)
            {
                var ready = new RivalSearch(search => false) { Rival = cachedRival, Progress = 1f, Done = true };
                return ready;
            }

            RivalSearch inner = RivalMatcher.StartMatch(database, careerEvent, build, category, attempt, playerTime);
            return new RivalSearch(search =>
            {
                bool more = inner.Step();
                search.Progress = inner.Progress;
                if (more) return true;
                cachedRival = inner.Rival;
                cachedRivalKey = key;
                search.Rival = inner.Rival;
                search.Done = true;
                return false;
            });
        }

        /// <summary>A chave do adversário guardado (null se não há etapa, carro ou pista), com a categoria e a tentativa.</summary>
        private string RivalKey(CareerEvent careerEvent, CarBuild build, out RaceCategory category, out int attempt,
            out float playerTime)
        {
            category = RaceCategory.Livre;
            attempt = 0;
            playerTime = -1f;
            if (careerEvent == null || build == null) return null;
            TrackData track = database.GetTrack(careerEvent.trackId);
            if (track == null) return null;

            // O tempo previsto do carro do jogador entra na chave: mexeu no carro, o adversário é refeito.
            playerTime = RivalMatcher.PredictTime(build, track, careerEvent.distance);
            category = ResolveCategory(careerEvent, build);
            // Cada tentativa traz outro adversário (outro carro, outra cor) no mesmo ritmo.
            EventProgress progress = Profile.GetProgress(careerEvent.id, false);
            attempt = progress != null ? progress.attempts : 0;
            return careerEvent.id + "|" + build.instanceId + "|" + build.car.id + "|" + (int)category + "|" +
                   Mathf.RoundToInt(playerTime * 1000f) + "|" + attempt + "|" + build.paintId;
        }

        public int GetRunCost(CareerEvent careerEvent, CarBuild build)
        {
            return careerEvent.entryFee + EconomyRules.RunConsumablesCost(build);
        }

        /// <summary>Prêmio que a etapa paga agora: cheio na primeira vitória, reduzido quando se corre de novo uma etapa já vencida.</summary>
        public int GetPrize(CareerEvent careerEvent)
        {
            if (Profile.GetWins(careerEvent.id) == 0) return careerEvent.prize;
            return Mathf.RoundToInt(careerEvent.prize * EconomyRules.RematchPrizeFraction / 10f) * 10;
        }

        /// <summary>O carro pode se inscrever? Confere a ordem das etapas, dinheiro, peças inteiras e categoria.</summary>
        public bool CanEnter(CareerEvent careerEvent, CarBuild build, out string reason)
        {
            if (!IsEventUnlocked(careerEvent, out reason)) return false;
            if (build == null)
            {
                reason = "Você ainda não tem carro. Passe na concessionária.";
                return false;
            }

            TrackData track = database.GetTrack(careerEvent.trackId);
            bool fits = careerEvent.street || RunsOpenRules(careerEvent, build)
                ? CategoryRules.CanEnterOpen(build, track, careerEvent.distance, out reason)
                : CategoryRules.CanEnter(build, track, careerEvent.distance, ResolveCategory(careerEvent, build), out reason);
            if (!fits) return false;

            int cost = GetRunCost(careerEvent, build);
            if (Profile.money < cost)
            {
                reason = "Inscrição e combustível custam " + EconomyRules.Money(cost) + ". Faltam " +
                         EconomyRules.Money(cost - Profile.money) + ".";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Inscreve o carro selecionado, cobra inscrição e combustível e devolve a corrida pronta, com
        /// o adversário montado para o carro do jogador. Retorna null (com o motivo) se não puder entrar.
        /// </summary>
        public CareerRace EnterEvent(CareerEvent careerEvent, int seed, bool autoShift, out string reason)
        {
            CarBuild build = Profile.ActiveCar;
            if (!CanEnter(careerEvent, build, out reason)) return null;

            TrackData track = database.GetTrack(careerEvent.trackId);
            CareerRival rival = GetRival(careerEvent, build);
            if (rival == null)
            {
                reason = "Nenhum adversário disponível para este carro.";
                return null;
            }

            RefreshGoals(); // virou o dia com a tela de etapas aberta: a corrida já vale para os desafios novos
            int moneyBefore = Profile.money;
            int fuelCost = EconomyRules.RunConsumablesCost(build);
            Spend(careerEvent.entryFee + fuelCost);

            RaceSetup setup = RaceSetup.Create(track, careerEvent.distance, build, rival.build.Clone(),
                DriverProfile.FromSkill(rival.skill), seed);
            setup.category = ResolveCategory(careerEvent, build);
            if (RunsOpenRules(careerEvent, build))
            {
                setup.openClass = true;
                setup.classLabel = "Sem categoria oficial — regra livre";
            }
            setup.mode = GameMode.Carreira;
            setup.autoShift = autoShift;
            setup.playerName = Profile.playerName;
            setup.opponentName = rival.name;

            Profile.GetProgress(careerEvent.id, true).attempts++;
            return new CareerRace
            {
                careerEvent = careerEvent,
                rival = rival,
                setup = setup,
                entryFee = careerEvent.entryFee,
                fuelCost = fuelCost,
                moneyBefore = moneyBefore
            };
        }

        // =====================================================================
        //  DEPOIS DA CORRIDA
        // =====================================================================

        /// <summary>
        /// Fecha a corrida: paga o prêmio, aplica desgaste e quebra no carro, atualiza
        /// estatísticas, recordes, etapas e níveis.
        /// </summary>
        public RaceOutcome CompleteRace(CareerRace race, RaceResult result)
        {
            CarBuild build = race.setup.playerBuild;
            LaneResult mine = result.Player;
            int levelBefore = CurrentLevel;
            bool completedBefore = CareerCompleted;

            var outcome = new RaceOutcome
            {
                won = result.playerWon,
                headline = result.headline,
                entryFee = race.entryFee,
                fuelCost = race.fuelCost,
                failure = mine.failure
            };

            // ---- dinheiro
            if (result.playerWon)
            {
                outcome.firstWin = Profile.GetWins(race.careerEvent.id) == 0;
                outcome.prize = GetPrize(race.careerEvent);
                Earn(outcome.prize);
                Profile.GetProgress(race.careerEvent.id, true).wins++;
            }

            outcome.stageCleared = outcome.firstWin;
            outcome.net = outcome.prize - outcome.entryFee - outcome.fuelCost;

            // ---- carro
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                outcome.conditionBefore[i] = build.GetCondition((PartSlot)i);
            if (mine.wear != null) build.ApplyWear(mine.wear.wearBySlot, mine.wear.failure);
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                outcome.conditionAfter[i] = build.GetCondition((PartSlot)i);
            outcome.hasBrokenPart = build.HasBrokenPart;
            outcome.repairCost = build.GetTotalRepairCost();

            // ---- estatísticas
            CareerStats stats = Profile.stats;
            stats.races++;
            if (result.playerWon) stats.wins++;
            else stats.losses++;
            if (mine.redLight) stats.redLights++;
            if (mine.failure != FailureType.None) stats.breakdowns++;
            if (mine.launched && !mine.redLight && mine.reactionTime >= 0f &&
                (stats.bestReaction < 0f || mine.reactionTime < stats.bestReaction))
                stats.bestReaction = mine.reactionTime;

            if (mine.finished && !mine.redLight)
                outcome.newBestTime = Profile.RegisterTime(race.careerEvent.trackId, race.careerEvent.distance,
                    build.car.id, mine.elapsedTime, mine.trapSpeedKmh, mine.reactionTime);

            int levelAfter = CurrentLevel;
            if (levelAfter > levelBefore) outcome.unlockedLevel = levelAfter;
            outcome.careerCompleted = !completedBefore && CareerCompleted;
            outcome.goalNews = RegisterGoals(build, result, race.careerEvent.trackId, race.careerEvent.distance, true);
            outcome.moneyAfter = Profile.money;
            return outcome;
        }

        // =====================================================================
        //  EVENTOS ESPECIAIS (Apocalipse e Meia Milha)
        // =====================================================================

        /// <summary>O carro selecionado pode se inscrever num evento especial? Confere carro inteiro, pista e dinheiro.</summary>
        public bool CanEnterSpecial(TrackData track, RaceDistance distance, int entryFee, out string reason)
        {
            CarBuild build = Profile.ActiveCar;
            if (build == null)
            {
                reason = "Você ainda não tem carro. Passe na concessionária.";
                return false;
            }

            if (!CategoryRules.CanEnterOpen(build, track, distance, out reason)) return false;
            if (Profile.money < entryFee)
            {
                reason = "A inscrição custa " + EconomyRules.Money(entryFee) + ". Faltam " +
                         EconomyRules.Money(entryFee - Profile.money) + ".";
                return false;
            }

            return true;
        }

        /// <summary>Cobra a inscrição do evento especial e conta a participação.</summary>
        public void EnterSpecial(string eventId, int entryFee)
        {
            RefreshGoals();
            Spend(entryFee);
            Profile.GetProgress(eventId, true).attempts++;
        }

        /// <summary>
        /// Fecha uma puxada de evento especial: o desgaste e a quebra ficam no carro, e a puxada entra
        /// nas estatísticas e nos recordes. O dinheiro só sai no fim do evento.
        /// </summary>
        /// <param name="heat">Puxada contra adversário (conta vitória ou derrota); falso para passada solo.</param>
        public void RecordSpecialRun(CarBuild build, RaceResult result, string trackId, RaceDistance distance, bool heat)
        {
            LaneResult mine = result.Player;
            if (mine.wear != null) build.ApplyWear(mine.wear.wearBySlot, mine.wear.failure);

            CareerStats stats = Profile.stats;
            stats.races++;
            if (heat)
            {
                if (result.playerWon) stats.wins++;
                else stats.losses++;
            }

            if (mine.redLight) stats.redLights++;
            if (mine.failure != FailureType.None) stats.breakdowns++;
            if (mine.launched && !mine.redLight && mine.reactionTime >= 0f &&
                (stats.bestReaction < 0f || mine.reactionTime < stats.bestReaction))
                stats.bestReaction = mine.reactionTime;
            if (mine.finished && !mine.redLight)
                Profile.RegisterTime(trackId, distance, build.car.id, mine.elapsedTime, mine.trapSpeedKmh, mine.reactionTime);
            unseenNews.AddRange(RegisterGoals(build, result, trackId, distance, heat));
        }

        /// <summary>Paga o prêmio do evento especial. <paramref name="won"/> = ficou em primeiro (campeão ou 1º geral).</summary>
        public void PaySpecialPrize(string eventId, int prize, bool won)
        {
            Earn(prize);
            if (won) Profile.GetProgress(eventId, true).wins++;
        }

        // =====================================================================
        //  REDE DE SEGURANÇA
        // =====================================================================

        /// <summary>Sem dinheiro: dá para fazer um bico na oficina.</summary>
        public bool CanDoOddJob
        {
            get { return Profile.money < EconomyRules.OddJobMoneyLimit; }
        }

        public int DoOddJob()
        {
            if (!CanDoOddJob) return 0;
            Earn(EconomyRules.OddJobPay);
            Profile.oddJobs++;
            return EconomyRules.OddJobPay;
        }

        /// <summary>Carro quebrado e sem dinheiro para consertar: o Seu Zé conserta fiado (mal e mal).</summary>
        public bool CanAskHelp(CarBuild build)
        {
            if (build == null || !build.HasBrokenPart) return false;
            int cost = 0;
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                if (build.GetCondition((PartSlot)i) <= 0f) cost += build.GetRepairCost((PartSlot)i);
            return Profile.money < cost;
        }

        public bool AskHelp(CarBuild build)
        {
            if (!CanAskHelp(build)) return false;
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                var slot = (PartSlot)i;
                if (build.GetInstalled(slot) != null && build.GetCondition(slot) <= 0f)
                    build.SetCondition(slot, EconomyRules.HelpRepairCondition);
            }

            Profile.helpCount++;
            return true;
        }

        // ---------------------------------------------------------------- dinheiro

        public void Spend(int amount)
        {
            if (amount <= 0) return;
            Profile.money -= amount;
            if (Profile.money < 0) Profile.money = 0;
            Profile.stats.moneySpent += amount;
        }

        public void Earn(int amount)
        {
            if (amount <= 0) return;
            Profile.money += amount;
            Profile.stats.moneyEarned += amount;
        }
    }
}
