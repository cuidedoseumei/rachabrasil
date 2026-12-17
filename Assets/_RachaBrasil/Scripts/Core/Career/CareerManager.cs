using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Career
{
    /// <summary>O "acordo da puxada" nas pistas No Prep: quem dá luz para quem.</summary>
    public enum PullDeal
    {
        /// <summary>Largam juntos.</summary>
        Igual = 0,
        /// <summary>Você pede um carro de luz: larga na frente e ganha menos.</summary>
        PedirLuz = 1,
        /// <summary>Você dá um carro de luz: o adversário larga na frente e a aposta paga mais.</summary>
        DarLuz = 2
    }

    /// <summary>Aposta combinada antes de uma puxada No Prep.</summary>
    public struct BetTerms
    {
        public int amount;
        public PullDeal deal;
    }

    /// <summary>Uma corrida da carreira já inscrita e paga, pronta para largar.</summary>
    public sealed class CareerRace
    {
        public CareerEvent careerEvent;
        public RivalSpec rival;
        public RaceSetup setup;
        public BetTerms bet;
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
        /// <summary>Resultado da aposta: positivo ganhou, negativo perdeu.</summary>
        public int betResult;
        /// <summary>Saldo da corrida: prêmio + aposta − inscrição − combustível.</summary>
        public int net;
        public int moneyAfter;
        public bool firstWin;
        public bool newBestTime;
        /// <summary>Degrau liberado por esta vitória (0 = nenhum).</summary>
        public int unlockedTier;
        public bool careerCompleted;

        public float[] conditionBefore = new float[GameEnumExtensions.PartSlotCount];
        public float[] conditionAfter = new float[GameEnumExtensions.PartSlotCount];
        public FailureType failure;
        public bool hasBrokenPart;
        public int repairCost;
    }

    /// <summary>
    /// Regras do modo Carreira: comprar e vender carro, degraus, inscrição, prêmio, aposta,
    /// desgaste e quebra depois de cada puxada. Não desenha nada e não grava em disco.
    /// </summary>
    public sealed class CareerManager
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
        //  DEGRAUS
        // =====================================================================

        /// <summary>Maior degrau liberado: 1 + desafios vencidos em sequência.</summary>
        public int CurrentTier
        {
            get
            {
                int tier = 1;
                while (tier < CareerEvents.MaxTier && BossWon(tier)) tier++;
                return tier;
            }
        }

        public bool CareerCompleted
        {
            get { return BossWon(CareerEvents.MaxTier); }
        }

        public CareerEvent GetEvent(string id)
        {
            for (int i = 0; i < events.Count; i++)
                if (events[i].id == id) return events[i];
            return null;
        }

        public List<CareerEvent> GetEvents(int tier)
        {
            var list = new List<CareerEvent>();
            for (int i = 0; i < events.Count; i++)
                if (events[i].tier == tier) list.Add(events[i]);
            return list;
        }

        private bool BossWon(int tier)
        {
            for (int i = 0; i < events.Count; i++)
                if (events[i].tier == tier && events[i].isBoss) return Profile.GetWins(events[i].id) > 0;
            return false;
        }

        /// <summary>Provas diferentes (fora o desafio) já vencidas no degrau.</summary>
        public int CountEventsWon(int tier)
        {
            int count = 0;
            for (int i = 0; i < events.Count; i++)
                if (events[i].tier == tier && !events[i].isBoss && Profile.GetWins(events[i].id) > 0) count++;
            return count;
        }

        public bool IsEventUnlocked(CareerEvent careerEvent, out string reason)
        {
            reason = null;
            if (careerEvent.tier > CurrentTier)
            {
                reason = "Vença o desafio do degrau " + (careerEvent.tier - 1) + " (" +
                         CareerEvents.TierName(careerEvent.tier - 1) + ") para liberar.";
                return false;
            }

            if (careerEvent.isBoss)
            {
                int won = CountEventsWon(careerEvent.tier);
                if (won < CareerEvents.WinsToUnlockBoss)
                {
                    reason = "Vença " + CareerEvents.WinsToUnlockBoss + " provas deste degrau para o desafio abrir (" +
                             won + " de " + CareerEvents.WinsToUnlockBoss + ").";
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
            return car != null && car.careerTier <= CurrentTier;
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
                reason = "Liberado no degrau " + car.careerTier + " (" + CareerEvents.TierName(car.careerTier) + ").";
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

        /// <summary>Pista e distância em que a loja de usados mede os carros: a primeira prova do degrau, em 201 m.</summary>
        public TrackData UsedLotReferenceTrack
        {
            get
            {
                List<CareerEvent> tierEvents = GetEvents(CurrentTier);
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
        /// quando o degrau sobe), sem os carros que o jogador já comprou dela. Monta na primeira consulta.
        /// </summary>
        public UsedCarLotStock GetUsedLot()
        {
            int batch = UsedCarLot.BatchFor(Profile.stats.races);
            int tier = CurrentTier;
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

        /// <summary>Categoria em que o carro corre neste evento (a classe do evento + a tração do carro).</summary>
        public static RaceCategory ResolveCategory(CareerEvent careerEvent, CarBuild build)
        {
            bool front = build.car.Drivetrain == DrivetrainType.FWD;
            switch (careerEvent.eventClass)
            {
                case EventClass.Aspirado: return front ? RaceCategory.DA : RaceCategory.TA;
                case EventClass.TurboRadial: return front ? RaceCategory.DTR : RaceCategory.TTR;
                case EventClass.TurboSlick: return front ? RaceCategory.DTS : RaceCategory.TTS;
                default: return RaceCategory.Livre;
            }
        }

        /// <summary>Adversário do evento para o carro do jogador: o de mesma tração, quando houver.</summary>
        public RivalSpec PickRival(CareerEvent careerEvent, CarBuild build)
        {
            RivalSpec[] rivals = careerEvent.rivals;
            if (build != null)
            {
                for (int i = 0; i < rivals.Length; i++)
                {
                    CarData car = database.GetCar(rivals[i].carId);
                    if (car != null && car.Drivetrain == build.car.Drivetrain) return rivals[i];
                }
            }

            return rivals[0];
        }

        public int GetRunCost(CareerEvent careerEvent, CarBuild build)
        {
            return careerEvent.entryFee + EconomyRules.RunConsumablesCost(build);
        }

        /// <summary>Prêmio que o evento paga agora: cheio na primeira vitória, reduzido nas revanches.</summary>
        public int GetPrize(CareerEvent careerEvent)
        {
            if (Profile.GetWins(careerEvent.id) == 0) return careerEvent.prize;
            return Mathf.RoundToInt(careerEvent.prize * EconomyRules.RematchPrizeFraction / 10f) * 10;
        }

        public int GetMaxBet(CareerEvent careerEvent, CarBuild build)
        {
            if (careerEvent.maxBet <= 0) return 0;
            int available = Profile.money - GetRunCost(careerEvent, build);
            return Mathf.Clamp(available, 0, careerEvent.maxBet);
        }

        /// <summary>O carro pode se inscrever? Confere degrau, dinheiro, peças inteiras e categoria.</summary>
        public bool CanEnter(CareerEvent careerEvent, CarBuild build, out string reason)
        {
            if (!IsEventUnlocked(careerEvent, out reason)) return false;
            if (build == null)
            {
                reason = "Você ainda não tem carro. Passe na concessionária.";
                return false;
            }

            TrackData track = database.GetTrack(careerEvent.trackId);
            RaceCategory category = ResolveCategory(careerEvent, build);
            if (track.enforcesCategories && !careerEvent.openRules && build.car.Drivetrain == DrivetrainType.AWD)
            {
                reason = "Tração integral não tem categoria nas pistas oficiais: só corre nas pistas No Prep.";
                return false;
            }

            bool fits = careerEvent.openRules
                ? CategoryRules.CanEnterOpen(build, track, careerEvent.distance, out reason)
                : CategoryRules.CanEnter(build, track, careerEvent.distance, category, out reason);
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
        /// Inscreve o carro selecionado, cobra inscrição e combustível e devolve a corrida pronta.
        /// Retorna null (com o motivo) se o carro não puder entrar.
        /// </summary>
        public CareerRace EnterEvent(CareerEvent careerEvent, BetTerms bet, int seed, bool autoShift, out string reason)
        {
            CarBuild build = Profile.ActiveCar;
            if (!CanEnter(careerEvent, build, out reason)) return null;

            TrackData track = database.GetTrack(careerEvent.trackId);
            RivalSpec rival = PickRival(careerEvent, build);
            CarData rivalCar = database.GetCar(rival.carId);
            if (rivalCar == null)
            {
                reason = "Adversário indisponível.";
                return null;
            }

            int moneyBefore = Profile.money;
            int fuelCost = EconomyRules.RunConsumablesCost(build);
            Spend(careerEvent.entryFee + fuelCost);

            bet.amount = Mathf.Clamp(bet.amount, 0, Mathf.Min(careerEvent.maxBet, Profile.money));
            // Luz só se combina valendo dinheiro, e só onde não há regra de pista.
            if (bet.amount <= 0 || !track.isNoPrep) bet.deal = PullDeal.Igual;

            CarBuild rivalBuild = BuildPresets.Create(database, rivalCar, rival.prep, careerEvent.eventClass, track, careerEvent.distance);
            RaceSetup setup = RaceSetup.Create(track, careerEvent.distance, build, rivalBuild,
                DriverProfile.FromSkill(rival.skill), seed);
            setup.category = ResolveCategory(careerEvent, build);
            if (careerEvent.openRules)
            {
                setup.openClass = true;
                setup.classLabel = "Evento especial — categoria livre";
            }
            setup.mode = GameMode.Carreira;
            setup.autoShift = autoShift;
            setup.playerName = Profile.playerName;
            setup.opponentName = rival.name;
            if (track.isNoPrep)
            {
                if (bet.deal == PullDeal.PedirLuz) setup.playerHeadStartM = EconomyRules.DealHeadStartM;
                else if (bet.deal == PullDeal.DarLuz) setup.opponentHeadStartM = EconomyRules.DealHeadStartM;
            }

            Profile.GetProgress(careerEvent.id, true).attempts++;
            return new CareerRace
            {
                careerEvent = careerEvent,
                rival = rival,
                setup = setup,
                bet = bet,
                entryFee = careerEvent.entryFee,
                fuelCost = fuelCost,
                moneyBefore = moneyBefore
            };
        }

        // =====================================================================
        //  DEPOIS DA CORRIDA
        // =====================================================================

        /// <summary>
        /// Fecha a corrida: paga prêmio e aposta, aplica desgaste e quebra no carro, atualiza
        /// estatísticas, recordes e degraus.
        /// </summary>
        public RaceOutcome CompleteRace(CareerRace race, RaceResult result)
        {
            CarBuild build = race.setup.playerBuild;
            LaneResult mine = result.Player;
            int tierBefore = CurrentTier;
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

            if (race.bet.amount > 0)
            {
                if (result.playerWon)
                {
                    outcome.betResult = Mathf.RoundToInt(race.bet.amount * EconomyRules.DealPayout(race.bet.deal) / 10f) * 10;
                    Earn(outcome.betResult);
                }
                else if (result.winnerLane >= 0 || result.Player.gaveUp)
                {
                    // Perdeu para alguém — ou desistiu, que perde a aposta sempre.
                    outcome.betResult = -Mathf.Min(race.bet.amount, Profile.money);
                    Spend(-outcome.betResult);
                }
            }

            outcome.net = outcome.prize + outcome.betResult - outcome.entryFee - outcome.fuelCost;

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

            int tierAfter = CurrentTier;
            if (tierAfter > tierBefore) outcome.unlockedTier = tierAfter;
            outcome.careerCompleted = !completedBefore && CareerCompleted;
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
