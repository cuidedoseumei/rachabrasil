using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Race;

namespace RachaBrasil.Career
{
    /// <summary>A parte da carreira que cuida dos desafios do dia, do da semana e das conquistas.</summary>
    public sealed partial class CareerManager
    {
        /// <summary>De onde vem o dia de hoje. O jogo troca no navegador, onde o C# só sabe a data UTC.</summary>
        public static Func<int> DaySource = CareerGoals.LocalDay;

        private readonly List<GoalNews> unseenNews = new List<GoalNews>();

        /// <summary>
        /// Troca os desafios vencidos e paga as conquistas que não dependem de corrida (carro comprado,
        /// título de evento, save antigo). Chame ao mostrar a garagem e ao se inscrever.
        /// </summary>
        /// <returns>Verdadeiro se algo mudou e vale gravar.</returns>
        public bool RefreshGoals()
        {
            bool renewed = CareerGoals.Renew(Profile.goals, DaySource(), CurrentLevel,
                IsStageOpen(CareerEvents.StreetStages + 1), IsStageOpen(CareerEvents.StreetStages));
            List<GoalNews> news = Achievements.Collect(Profile);
            Pay(news);
            unseenNews.AddRange(news);
            return renewed || news.Count > 0;
        }

        /// <summary>O que fechou e ainda não apareceu em tela nenhuma. Pegar esvazia a lista.</summary>
        public List<GoalNews> TakeGoalNews()
        {
            var news = new List<GoalNews>(unseenNews);
            unseenNews.Clear();
            return news;
        }

        /// <summary>A etapa está aberta no nível 1 (e, portanto, para quem já passou dele)?</summary>
        private bool IsStageOpen(int stage)
        {
            string reason;
            CareerEvent careerEvent = GetStage(1, stage);
            return careerEvent != null && IsEventUnlocked(careerEvent, out reason);
        }

        /// <summary>Conta a puxada nos desafios e nas conquistas e paga o que fechou.</summary>
        private List<GoalNews> RegisterGoals(CarBuild build, RaceResult result, string trackId, RaceDistance distance, bool heat)
        {
            RunFacts run = RunFacts.From(build, result, database.GetTrack(trackId), distance, heat);
            List<GoalNews> news = CareerGoals.Register(Profile.goals, run);
            news.AddRange(Achievements.Collect(Profile));
            Pay(news);
            return news;
        }

        private void Pay(List<GoalNews> news)
        {
            for (int i = 0; i < news.Count; i++) Earn(news[i].reward);
        }
    }
}
