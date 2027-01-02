using System;
using System.Collections.Generic;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using RachaBrasil.Save;

namespace RachaBrasil.Tests
{
    /// <summary>Desafios do dia e da semana e as conquistas da carreira.</summary>
    public class CareerGoalsTests
    {
        private const int Monday = 18631; // 4/1/2021
        private Func<int> savedSource;
        private int today;

        [SetUp]
        public void UseFixedDay()
        {
            savedSource = CareerManager.DaySource;
            today = Monday;
            CareerManager.DaySource = () => today;
        }

        [TearDown]
        public void RestoreDay()
        {
            CareerManager.DaySource = savedSource;
        }

        private static RunFacts Win(bool street = true, RaceDistance distance = RaceDistance.M201, float reaction = 0.5f)
        {
            return new RunFacts { heat = true, won = true, street = street, distance = distance, finished = true, clean = true, reaction = reaction };
        }

        private static readonly RunFacts Loss = new RunFacts { heat = true, finished = true, clean = true, reaction = 0.5f };
        private static readonly RunFacts Broke = new RunFacts { heat = true, broke = true, reaction = 0.5f };

        private static Goal Of(GoalKind kind, int target, float limit = 0f)
        {
            return new Goal { kind = (int)kind, target = target, reward = 100, limit = limit };
        }

        private static GoalProgress With(params Goal[] daily)
        {
            var goals = new GoalProgress { day = Monday };
            goals.daily.AddRange(daily);
            return goals;
        }

        private static PlayerProfile ProfileWith(int money, params string[] cars)
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            profile.money = money;
            foreach (string id in cars)
                profile.garage.Add(CarBuild.CreateStock(TestGarage.Database.GetCar(id), TestGarage.Database));
            if (profile.garage.Count > 0) profile.activeCarInstanceId = profile.garage[0].instanceId;
            return profile;
        }

        [Test]
        public void Weeks_StartOnMonday()
        {
            Assert.AreEqual(Monday, CareerGoals.DayOf(new DateTime(2021, 1, 4, 23, 59, 0)));
            Assert.AreEqual(CareerGoals.WeekOf(Monday), CareerGoals.WeekOf(Monday + 6));
            Assert.AreEqual(CareerGoals.WeekOf(Monday) + 1, CareerGoals.WeekOf(Monday + 7));
            Assert.AreEqual(7, CareerGoals.DaysLeftInWeek(Monday));
            Assert.AreEqual(1, CareerGoals.DaysLeftInWeek(Monday + 6));
        }

        [Test]
        public void Daily_AreThreeDifferent_AndOnlyAskWhatIsOpen()
        {
            for (int day = Monday; day < Monday + 400; day++)
            {
                foreach (bool open in new[] { false, true })
                {
                    List<Goal> drawn = CareerGoals.DrawDaily(day, 1, open, open);
                    var kinds = new HashSet<int>();
                    foreach (Goal goal in drawn)
                    {
                        kinds.Add(goal.kind);
                        Assert.Greater(goal.reward, 0);
                        Assert.IsNotEmpty(CareerGoals.Title(goal));
                        if (open) continue;
                        Assert.AreNotEqual(GoalKind.OfficialWins, goal.Kind);
                        Assert.AreNotEqual(GoalKind.LongWins, goal.Kind);
                    }

                    Assert.AreEqual(CareerGoals.DailyCount, kinds.Count);
                }
            }
        }

        [Test]
        public void Renew_KeepsTheDay_ChangesTheNext_AndSurvivesAWrongClock()
        {
            var goals = new GoalProgress();
            Assert.IsTrue(CareerGoals.Renew(goals, Monday + 2, 1, false, false));
            goals.daily[0].progress = 1;
            goals.weekly[0].progress = 1;
            Assert.IsFalse(CareerGoals.Renew(goals, Monday + 2, 1, false, false));
            Assert.IsFalse(CareerGoals.Renew(goals, Monday + 1, 1, false, false), "Fuso atrás não troca");
            Assert.AreEqual(1, goals.daily[0].progress);

            Assert.IsTrue(CareerGoals.Renew(goals, Monday + 3, 1, false, false));
            Assert.AreEqual(0, goals.daily[0].progress);
            Assert.AreEqual(1, goals.weekly[0].progress, "A semana continua");

            Assert.IsTrue(CareerGoals.Renew(goals, Monday + 7, 1, false, false));
            Assert.AreEqual(0, goals.weekly[0].progress);

            CareerGoals.Renew(goals, Monday + 4000, 1, false, false);
            Assert.IsTrue(CareerGoals.Renew(goals, Monday + 8, 1, false, false), "Data corrigida não prende o jogador");
            Assert.AreEqual(Monday + 8, goals.day);
            Assert.AreEqual(CareerGoals.WeekOf(Monday + 8), goals.week);
        }

        [Test]
        public void EachKind_CountsOnlyItsRuns()
        {
            Goal streak = Of(GoalKind.WinStreak, 2), clean = Of(GoalKind.CleanRuns, 9), fast = Of(GoalKind.FastReactions, 9, 0.35f);
            Goal street = Of(GoalKind.StreetWins, 9), official = Of(GoalKind.OfficialWins, 9), far = Of(GoalKind.LongWins, 9);
            GoalProgress goals = With(streak, clean, fast, street, official, far);

            CareerGoals.Register(goals, Win());
            CareerGoals.Register(goals, Loss);
            Assert.AreEqual(0, streak.progress, "Derrota zera a sequência");
            CareerGoals.Register(goals, Win(false, RaceDistance.M402, 0.30f));
            CareerGoals.Register(goals, Broke);
            Assert.AreEqual(0, streak.progress, "Quebra zera a sequência");
            CareerGoals.Register(goals, new RunFacts { heat = true, reaction = -1f }); // queimou

            Assert.AreEqual(3, clean.progress);
            Assert.AreEqual(1, fast.progress);
            Assert.AreEqual(1, street.progress);
            Assert.AreEqual(1, official.progress);
            Assert.AreEqual(1, far.progress);
        }

        [Test]
        public void SoloPasses_DoNotBreakTheStreak()
        {
            GoalProgress goals = With(Of(GoalKind.WinStreak, 2));
            CareerGoals.Register(goals, Win());
            CareerGoals.Register(goals, new RunFacts { finished = true, clean = true, reaction = 0.4f });
            CareerGoals.Register(goals, Win());
            Assert.IsTrue(goals.daily[0].Done);
            Assert.AreEqual(2, goals.bestWinStreak);
        }

        [Test]
        public void ClosingAll_PaysTheBonusOnce_AndCountsForTheWeek()
        {
            GoalProgress goals = With(Of(GoalKind.Wins, 1), Of(GoalKind.StreetWins, 1));
            goals.weekly.Add(Of(GoalKind.DailyGoals, 2));

            List<GoalNews> news = CareerGoals.Register(goals, Win());
            Assert.AreEqual(4, news.Count, "Dois do dia, o bônus e o da semana");
            Assert.AreEqual(2, goals.dailyDone);
            Assert.IsEmpty(CareerGoals.Register(goals, Win()), "Nada paga duas vezes");
            Assert.AreEqual(2, goals.dailyDone);
        }

        [Test]
        public void Achievements_HaveUniqueIds_AndANewCareerHasNone()
        {
            var ids = new HashSet<string>();
            foreach (Achievement item in Achievements.All)
            {
                Assert.IsTrue(ids.Add(item.id), item.id);
                Assert.Greater(item.reward, 0);
            }

            Assert.IsEmpty(Achievements.Collect(ProfileWith(1000, "uninho_bota")));
        }

        [Test]
        public void OldSave_GetsWhatItAlreadyDid_OnlyOnce()
        {
            PlayerProfile profile = ProfileWith(1000, "uninho_bota");
            profile.stats.wins = 12;
            profile.goals = null;
            SavedCareer saved = SaveMapper.ToSaved(profile);
            PlayerProfile loaded = SaveMapper.ToProfile(saved, TestGarage.Database);
            Assert.IsNotNull(loaded.goals);

            var career = new CareerManager(TestGarage.Database, loaded);
            Assert.IsTrue(career.RefreshGoals());
            Assert.AreEqual(1000 + 300 + 1000, loaded.money);
            Assert.AreEqual(2, career.TakeGoalNews().Count);
            Assert.IsEmpty(career.TakeGoalNews());
            Assert.AreEqual(CareerGoals.DailyCount, loaded.goals.daily.Count);

            Assert.IsFalse(career.RefreshGoals());
            Assert.AreEqual(2300, loaded.money);
        }

        [Test]
        public void Progress_SurvivesSaveAndLoad()
        {
            PlayerProfile profile = ProfileWith(1000, "uninho_bota");
            var career = new CareerManager(TestGarage.Database, profile);
            career.RefreshGoals();
            profile.goals.daily[1].progress = 1;
            profile.goals.achievements.Add("vitoria_1");

            PlayerProfile loaded = SaveMapper.ToProfile(SaveMapper.ToSaved(profile), TestGarage.Database);
            Assert.AreEqual(1, loaded.goals.daily[1].progress);
            Assert.IsTrue(Achievements.Has(loaded, "vitoria_1"));
            Assert.IsFalse(new CareerManager(TestGarage.Database, loaded).RefreshGoals(), "Mesmo dia: nada troca");
        }

        [Test]
        public void SpecialRuns_CountToo_AndWaitForTheGarage()
        {
            PlayerProfile profile = ProfileWith(1000, "uninho_bota");
            var career = new CareerManager(TestGarage.Database, profile);
            var mine = new LaneResult { launched = true, finished = true, reactionTime = 0.05f, elapsedTime = 14f, trapSpeedKmh = 155f };
            career.RecordSpecialRun(profile.ActiveCar, new RaceResult { lanes = new[] { mine }, winnerLane = 0, playerWon = true },
                SpecialEvents.ApocalipseTrackId, RaceDistance.M201, true);

            Assert.IsTrue(Achievements.Has(profile, "vitoria_1"));
            Assert.IsTrue(Achievements.Has(profile, "original"));
            Assert.IsTrue(Achievements.Has(profile, "reacao_100"));
            Assert.IsTrue(Achievements.Has(profile, "km_150"));
            int paid = 0;
            foreach (GoalNews news in career.TakeGoalNews()) paid += news.reward;
            Assert.AreEqual(1000 + paid, profile.money);
        }

        [Test]
        public void StockCar_IsOnlyFactoryParts()
        {
            CarBuild build = CarBuild.CreateStock(TestGarage.Database.GetCar("uninho_bota"), TestGarage.Database);
            Assert.IsTrue(RunFacts.IsStock(build));
            CarBuild prepared = BuildPresets.Create(TestGarage.Database, build.car, CarPrep.Mexido, EventClass.Livre,
                TestGarage.Database.GetTrack("velopark"), RaceDistance.M201);
            Assert.IsFalse(RunFacts.IsStock(prepared));
        }

        [Test]
        public void MidnightWithTheStagesOpen_RenewsAtTheEntry()
        {
            PlayerProfile profile = ProfileWith(5000, "uninho_bota");
            var career = new CareerManager(TestGarage.Database, profile);
            career.RefreshGoals();
            today = Monday + 1;
            string reason;
            Assert.IsNotNull(career.EnterEvent(career.GetStage(1, 1), 3, true, out reason), reason);
            Assert.AreEqual(today, profile.goals.day);
        }
    }
}
