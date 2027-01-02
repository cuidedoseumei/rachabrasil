using System;
using System.Collections.Generic;

namespace RachaBrasil.Career
{
    /// <summary>Uma conquista: fica ganha para sempre na carreira e paga uma vez.</summary>
    public sealed class Achievement
    {
        /// <summary>Vai para o save: não mude depois de publicada.</summary>
        public string id;
        public string name;
        public string description;
        public int reward;
        public int target;
        /// <summary>Quanto já foi feito, na mesma unidade do alvo.</summary>
        public Func<PlayerProfile, int> progress;

        public bool Reached(PlayerProfile profile)
        {
            return progress(profile) >= target;
        }
    }

    /// <summary>
    /// A lista de conquistas. Quase todas leem o que a carreira já guardava, então quem tem save antigo
    /// recebe na hora as que já fez.
    /// </summary>
    public static class Achievements
    {
        public static readonly IList<Achievement> All = new List<Achievement>
        {
            Make("vitoria_1", "Primeira vitória", "Vença uma corrida da carreira.", 300, 1, p => p.stats.wins),
            Make("vitorias_10", "Pegou gosto", "Vença 10 corridas.", 1000, 10, p => p.stats.wins),
            Make("vitorias_50", "Nome conhecido", "Vença 50 corridas.", 5000, 50, p => p.stats.wins),
            Make("vitorias_150", "Dono da reta", "Vença 150 corridas.", 20000, 150, p => p.stats.wins),
            Make("seguidas_5", "Embalado", "Vença 5 seguidas, sem perder nem quebrar.", 1500, 5, p => p.goals.bestWinStreak),
            Make("seguidas_12", "Ninguém segura", "Vença 12 seguidas, sem perder nem quebrar.", 8000, 12, p => p.goals.bestWinStreak),
            Make("original", "Do jeito que saiu da fábrica", "Vença com um carro só de peças originais.", 500, 1, p => p.goals.stockWins),

            Make("nivel_2", "Amador", "Chegue ao nível 2.", 500, 2, Level),
            Make("nivel_3", "Regional", "Chegue ao nível 3.", 1500, 3, Level),
            Make("nivel_4", "Nacional", "Chegue ao nível 4.", 4000, 4, Level),
            Make("nivel_5", "Elite", "Chegue ao nível 5.", 8000, 5, Level),
            Make("nivel_6", "Lenda", "Chegue ao nível 6.", 15000, 6, Level),
            Make("rei_da_reta", "Rei da Reta", "Vença a última etapa da carreira.", 30000, 1,
                p => Math.Min(1, p.GetWins(CareerEvents.Id(CareerEvents.MaxLevel, CareerEvents.StagesPerLevel)))),

            Make("apocalipse", "Sobrevivente", "Ganhe o Apocalipse.", 5000, 1, p => p.GetWins(SpecialEvents.ApocalipseId)),
            Make("meia_milha", "Voando baixo", "Ganhe a geral da Meia Milha.", 5000, 1, p => p.GetWins(SpecialEvents.HalfMileId)),

            Make("reacao_300", "Acordado", "Largue com reação de até 0,300 s.", 300, 1, p => Reaction(p, 0.300f)),
            Make("reacao_100", "Pé ligeiro", "Largue com reação de até 0,100 s.", 1500, 1, p => Reaction(p, 0.100f)),
            Make("reacao_020", "No olho do verde", "Largue com reação de até 0,020 s.", 6000, 1, p => Reaction(p, 0.020f)),

            Make("km_150", "Passou dos 150", "Cruze a linha a 150 km/h.", 500, 150, Speed),
            Make("km_250", "Passou dos 250", "Cruze a linha a 250 km/h.", 5000, 250, Speed),
            Make("km_300", "Passou dos 300", "Cruze a linha a 300 km/h.", 15000, 300, Speed),

            Make("limpas_20", "Mecânica em dia", "Complete 20 puxadas seguidas sem queimar nem quebrar.", 4000, 20, p => p.goals.bestCleanStreak),
            Make("quebra_1", "Faz parte", "Quebre o carro pela primeira vez.", 300, 1, p => p.stats.breakdowns),
            Make("garagem_3", "Coleção", "Tenha 3 carros na garagem.", 2000, 3, p => p.garage.Count),
            Make("garagem_6", "Galpão cheio", "Tenha 6 carros na garagem.", 10000, 6, p => p.garage.Count),

            Make("desafios_10", "Figurinha carimbada", "Feche 10 desafios do dia.", 2000, 10, p => p.goals.dailyDone),
            Make("desafios_60", "Todo dia na pista", "Feche 60 desafios do dia.", 15000, 60, p => p.goals.dailyDone)
        };

        public static bool Has(PlayerProfile profile, string id)
        {
            return profile.goals.achievements.Contains(id);
        }

        /// <summary>Quantas da lista atual o jogador já tem.</summary>
        public static int CountWon(PlayerProfile profile)
        {
            int count = 0;
            for (int i = 0; i < All.Count; i++)
                if (Has(profile, All[i].id)) count++;
            return count;
        }

        /// <summary>Marca como ganhas as conquistas que o jogador acabou de alcançar e as devolve. Não paga.</summary>
        public static List<GoalNews> Collect(PlayerProfile profile)
        {
            var news = new List<GoalNews>();
            for (int i = 0; i < All.Count; i++)
            {
                Achievement achievement = All[i];
                if (Has(profile, achievement.id) || !achievement.Reached(profile)) continue;
                profile.goals.achievements.Add(achievement.id);
                news.Add(new GoalNews { text = "Conquista: " + achievement.name, reward = achievement.reward, achievement = true });
            }

            return news;
        }

        private static Achievement Make(string id, string name, string description, int reward, int target,
            Func<PlayerProfile, int> progress)
        {
            return new Achievement { id = id, name = name, description = description, reward = reward, target = target, progress = progress };
        }

        /// <summary>Nível da carreira: a final de cada nível vencida abre o seguinte.</summary>
        private static int Level(PlayerProfile profile)
        {
            int level = 1;
            while (level < CareerEvents.MaxLevel && profile.GetWins(CareerEvents.Id(level, CareerEvents.StagesPerLevel)) > 0) level++;
            return level;
        }

        private static int Reaction(PlayerProfile profile, float limit)
        {
            return profile.stats.bestReaction >= 0f && profile.stats.bestReaction <= limit ? 1 : 0;
        }

        private static int Speed(PlayerProfile profile)
        {
            float top = profile.goals.topSpeedKmh;
            for (int i = 0; i < profile.bestTimes.Count; i++) top = Math.Max(top, profile.bestTimes[i].trapSpeedKmh);
            return (int)top;
        }
    }
}
