using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;

namespace RachaBrasil.Career
{
    /// <summary>O que um desafio do dia ou da semana pede. Os números vão para o save: não reordene.</summary>
    public enum GoalKind
    {
        /// <summary>Vencer N corridas.</summary>
        Wins = 0,
        /// <summary>Vencer N corridas seguidas: derrota ou quebra zera a conta.</summary>
        WinStreak = 1,
        /// <summary>Completar N puxadas sem queimar a largada nem quebrar.</summary>
        CleanRuns = 2,
        /// <summary>Largar N vezes com reação de até <see cref="Goal.limit"/> segundos.</summary>
        FastReactions = 3,
        /// <summary>Vencer N corridas na rua (No Prep).</summary>
        StreetWins = 4,
        /// <summary>Vencer N corridas em pista oficial.</summary>
        OfficialWins = 5,
        /// <summary>Vencer N corridas de 402 m.</summary>
        LongWins = 6,
        /// <summary>Fechar N desafios do dia (só na semana).</summary>
        DailyGoals = 7
    }

    /// <summary>Um desafio aceito: o que pede, quanto já foi feito e quanto paga.</summary>
    [Serializable]
    public sealed class Goal
    {
        public int kind;
        public int target = 1;
        public int progress;
        /// <summary>Reação máxima (s); só em <see cref="GoalKind.FastReactions"/>.</summary>
        public float limit;
        public int reward;

        public bool Done
        {
            get { return progress >= target; }
        }

        public GoalKind Kind
        {
            get { return (GoalKind)kind; }
        }
    }

    /// <summary>
    /// Desafios e conquistas de uma carreira. Vai inteiro para o save. Save antigo não tem: os campos
    /// ficam nos valores padrão e os primeiros desafios saem ao abrir a garagem.
    /// </summary>
    [Serializable]
    public sealed class GoalProgress
    {
        /// <summary>Dia (contado desde 1970, no relógio do jogador) dos desafios atuais; 0 = nenhum ainda.</summary>
        public int day;
        /// <summary>Semana (começa na segunda-feira) do desafio atual; 0 = nenhum ainda.</summary>
        public int week;
        public List<Goal> daily = new List<Goal>();
        /// <summary>O desafio da semana: lista de um, porque o JSON do Unity não guarda "nenhum".</summary>
        public List<Goal> weekly = new List<Goal>();
        /// <summary>O bônus por fechar os três do dia já foi pago.</summary>
        public bool dailyBonusPaid;
        /// <summary>Nível da carreira quando os desafios do dia saíram: é dele que vem o bônus.</summary>
        public int dailyLevel = 1;

        /// <summary>Conquistas já ganhas (ids de <see cref="Achievements"/>).</summary>
        public List<string> achievements = new List<string>();

        // ---- contadores que as estatísticas da carreira não guardam
        public int winStreak;
        public int bestWinStreak;
        /// <summary>Puxadas completas seguidas, sem queimar nem quebrar.</summary>
        public int cleanStreak;
        public int bestCleanStreak;
        public int stockWins;
        public int dailyDone;
        public float topSpeedKmh;
    }

    /// <summary>Um desafio fechado ou uma conquista nova, para a tela avisar.</summary>
    public sealed class GoalNews
    {
        public string text;
        public int reward;
        public bool achievement;
    }

    /// <summary>O que interessa de uma puxada da carreira para os desafios e as conquistas.</summary>
    public struct RunFacts
    {
        /// <summary>Teve adversário: conta vitória ou derrota.</summary>
        public bool heat;
        public bool won;
        public bool street;
        public RaceDistance distance;
        public bool finished;
        public bool clean;
        public bool broke;
        /// <summary>Reação válida (s); negativa = não largou ou queimou.</summary>
        public float reaction;
        public float speedKmh;
        /// <summary>Carro só com as peças de fábrica.</summary>
        public bool stockCar;

        /// <summary>
        /// Lê a puxada. Chame antes de o desgaste entrar no carro ou depois, tanto faz: só olha quais peças
        /// estão montadas.
        /// </summary>
        public static RunFacts From(CarBuild build, RaceResult result, TrackData track, RaceDistance distance, bool heat)
        {
            LaneResult mine = result.Player;
            bool broke = mine.failure != FailureType.None;
            bool valid = mine.launched && !mine.redLight && mine.reactionTime >= 0f;
            return new RunFacts
            {
                heat = heat,
                won = heat && result.playerWon,
                street = track != null && track.isNoPrep,
                distance = distance,
                finished = mine.finished && !mine.redLight,
                clean = mine.finished && !mine.redLight && !broke && mine.foul == LaneFoul.None,
                broke = broke,
                reaction = valid ? mine.reactionTime : -1f,
                speedKmh = mine.finished && !mine.redLight ? mine.trapSpeedKmh : 0f,
                stockCar = IsStock(build)
            };
        }

        /// <summary>Só peças de fábrica? As originais são as que não têm preço de loja.</summary>
        public static bool IsStock(CarBuild build)
        {
            if (build == null) return false;
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                PartData part = build.GetPart((PartSlot)i);
                if (part != null && part.basePriceBRL > 0) return false;
            }

            return true;
        }
    }

    /// <summary>
    /// Desafios do dia (três) e da semana (um). Saem de um sorteio com a data por semente, só com o que o
    /// jogador já pode fazer: quem está na rua do Estreante não recebe desafio de pista oficial. O prêmio
    /// acompanha o nível da carreira.
    /// </summary>
    public static class CareerGoals
    {
        public const int DailyCount = 3;

        /// <summary>Prêmios no Amador; os outros níveis seguem <see cref="CareerEvents.MoneyFactor"/>.</summary>
        public const int DailyBaseReward = 800;
        public const int DailyBonusBase = 1200;
        public const int WeeklyBaseReward = 5000;

        /// <summary>Reação pedida na rua, onde a lanterna acende de surpresa.</summary>
        public const float StreetReactionSec = 0.350f;
        /// <summary>Reação pedida a quem já corre com o pinheirinho, que tem contagem.</summary>
        public const float TreeReactionSec = 0.200f;

        private static readonly DateTime Epoch = new DateTime(1970, 1, 1);

        /// <summary>O dia de hoje no relógio do aparelho. No navegador o jogo troca pela data do JavaScript.</summary>
        public static int LocalDay()
        {
            return DayOf(DateTime.Now);
        }

        public static int DayOf(DateTime local)
        {
            return (int)(local.Date - Epoch).TotalDays;
        }

        /// <summary>Semana do dia, começando na segunda-feira (1/1/1970 foi uma quinta).</summary>
        public static int WeekOf(int day)
        {
            return (day + 3) / 7;
        }

        /// <summary>Dias que faltam para o desafio da semana trocar (1 a 7).</summary>
        public static int DaysLeftInWeek(int day)
        {
            return 7 - (day + 3) % 7;
        }

        /// <summary>
        /// Troca os desafios vencidos. Relógio um dia atrás não troca nada (viagem de fuso); mais que isso,
        /// troca, para quem corrigiu a data não ficar preso sem desafios.
        /// </summary>
        /// <returns>Verdadeiro se algum desafio trocou.</returns>
        public static bool Renew(GoalProgress goals, int today, int level, bool officialOpen, bool longOpen)
        {
            bool changed = false;
            if (goals.daily.Count == 0 || today > goals.day || today < goals.day - 1)
            {
                goals.day = today;
                goals.dailyLevel = CareerEvents.ClampLevel(level);
                goals.dailyBonusPaid = false;
                goals.daily.Clear();
                goals.daily.AddRange(DrawDaily(today, level, officialOpen, longOpen));
                changed = true;
            }

            int week = WeekOf(today);
            if (goals.weekly.Count == 0 || week > goals.week || week < goals.week - 1)
            {
                goals.week = week;
                goals.weekly.Clear();
                goals.weekly.Add(DrawWeekly(week, level));
                changed = true;
            }

            return changed;
        }

        public static List<Goal> DrawDaily(int day, int level, bool officialOpen, bool longOpen)
        {
            int reward = Reward(DailyBaseReward, level);
            var pool = new List<Goal>
            {
                Make(GoalKind.Wins, 3, reward),
                Make(GoalKind.WinStreak, 2, reward),
                Make(GoalKind.CleanRuns, 4, reward),
                Make(GoalKind.FastReactions, 2, reward, officialOpen ? TreeReactionSec : StreetReactionSec),
                Make(GoalKind.StreetWins, 2, reward)
            };
            if (officialOpen) pool.Add(Make(GoalKind.OfficialWins, 2, reward));
            if (longOpen) pool.Add(Make(GoalKind.LongWins, 1, reward));

            var random = new Random(day);
            var drawn = new List<Goal>();
            for (int i = 0; i < DailyCount; i++)
            {
                int pick = random.Next(pool.Count);
                drawn.Add(pool[pick]);
                pool.RemoveAt(pick);
            }

            return drawn;
        }

        public static Goal DrawWeekly(int week, int level)
        {
            int reward = Reward(WeeklyBaseReward, level);
            switch (((week % 4) + 4) % 4)
            {
                case 0: return Make(GoalKind.Wins, 15, reward);
                case 1: return Make(GoalKind.DailyGoals, 9, reward);
                case 2: return Make(GoalKind.CleanRuns, 20, reward);
                default: return Make(GoalKind.WinStreak, 5, reward);
            }
        }

        private static Goal Make(GoalKind kind, int target, int reward, float limit = 0f)
        {
            return new Goal { kind = (int)kind, target = target, reward = reward, limit = limit };
        }

        public static int Reward(int amateurValue, int level)
        {
            return (int)Math.Round(amateurValue * CareerEvents.MoneyFactor(level) / 50f) * 50;
        }

        public static int DailyBonus(GoalProgress goals)
        {
            return Reward(DailyBonusBase, goals.dailyLevel);
        }

        public static int CountDailyDone(GoalProgress goals)
        {
            int done = 0;
            for (int i = 0; i < goals.daily.Count; i++)
                if (goals.daily[i].Done) done++;
            return done;
        }

        /// <summary>Conta uma puxada nos contadores e nos desafios. Devolve o que fechou agora.</summary>
        public static List<GoalNews> Register(GoalProgress goals, RunFacts run)
        {
            if (run.broke || (run.heat && !run.won)) goals.winStreak = 0;
            else if (run.won) goals.winStreak++;
            goals.bestWinStreak = Math.Max(goals.bestWinStreak, goals.winStreak);
            goals.cleanStreak = run.clean ? goals.cleanStreak + 1 : 0;
            goals.bestCleanStreak = Math.Max(goals.bestCleanStreak, goals.cleanStreak);
            if (run.won && run.stockCar) goals.stockWins++;
            goals.topSpeedKmh = Math.Max(goals.topSpeedKmh, run.speedKmh);

            var news = new List<GoalNews>();
            int closed = 0;
            for (int i = 0; i < goals.daily.Count; i++)
            {
                if (!Advance(goals.daily[i], run)) continue;
                closed++;
                news.Add(new GoalNews { text = "Desafio do dia: " + Title(goals.daily[i]), reward = goals.daily[i].reward });
            }

            goals.dailyDone += closed;
            if (!goals.dailyBonusPaid && goals.daily.Count > 0 && CountDailyDone(goals) == goals.daily.Count)
            {
                goals.dailyBonusPaid = true;
                news.Add(new GoalNews { text = "Bônus: fechou todos os desafios do dia", reward = DailyBonus(goals) });
            }

            for (int i = 0; i < goals.weekly.Count; i++)
            {
                Goal goal = goals.weekly[i];
                bool finished = goal.Kind == GoalKind.DailyGoals ? Add(goal, closed) : Advance(goal, run);
                if (finished) news.Add(new GoalNews { text = "Desafio da semana: " + Title(goal), reward = goal.reward });
            }

            return news;
        }

        /// <summary>Verdadeiro se esta puxada fechou o desafio.</summary>
        private static bool Advance(Goal goal, RunFacts run)
        {
            if (goal.Done) return false;
            switch (goal.Kind)
            {
                case GoalKind.Wins: return Add(goal, run.won ? 1 : 0);
                case GoalKind.WinStreak:
                    if (run.broke || (run.heat && !run.won)) goal.progress = 0;
                    else if (run.won) return Add(goal, 1);
                    return false;
                case GoalKind.CleanRuns: return Add(goal, run.clean ? 1 : 0);
                case GoalKind.FastReactions: return Add(goal, run.reaction >= 0f && run.reaction <= goal.limit ? 1 : 0);
                case GoalKind.StreetWins: return Add(goal, run.won && run.street ? 1 : 0);
                case GoalKind.OfficialWins: return Add(goal, run.won && !run.street ? 1 : 0);
                case GoalKind.LongWins: return Add(goal, run.won && run.distance == RaceDistance.M402 ? 1 : 0);
                default: return false;
            }
        }

        private static bool Add(Goal goal, int amount)
        {
            if (goal.Done || amount <= 0) return false;
            goal.progress = Math.Min(goal.target, goal.progress + amount);
            return goal.Done;
        }

        /// <summary>O desafio numa linha.</summary>
        public static string Title(Goal goal)
        {
            string n = goal.target.ToString();
            bool one = goal.target == 1;
            switch (goal.Kind)
            {
                case GoalKind.Wins: return one ? "vença 1 corrida" : "vença " + n + " corridas";
                case GoalKind.WinStreak: return "vença " + n + " seguidas, sem perder nem quebrar";
                case GoalKind.CleanRuns: return "complete " + n + " puxadas sem queimar nem quebrar";
                case GoalKind.FastReactions:
                    return "largue " + n + " vezes com reação de até " +
                           goal.limit.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " s";
                case GoalKind.StreetWins: return "vença " + n + (one ? " corrida na rua" : " corridas na rua");
                case GoalKind.OfficialWins: return "vença " + n + (one ? " corrida" : " corridas") + " em pista oficial";
                case GoalKind.LongWins: return "vença " + n + (one ? " corrida" : " corridas") + " de 402 m";
                case GoalKind.DailyGoals: return "feche " + n + " desafios do dia";
                default: return "";
            }
        }
    }
}
