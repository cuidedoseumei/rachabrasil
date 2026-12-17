using System.Collections.Generic;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Race;

namespace RachaBrasil.Tests
{
    /// <summary>Testes do torneio eliminatório: classificação, chave, baterias simuladas e campeão.</summary>
    [TestFixture]
    public class TournamentTests
    {
        private static Tournament Create(int seed = 11, int size = 8, string trackId = null)
        {
            TrackData track = trackId != null ? TestGarage.Track(trackId) : TestGarage.Velopark;
            CarBuild player = TestGarage.Build("opalao_4100");
            return TournamentField.Create(TestGarage.Database, player, "Você", track, RaceDistance.M201, CarPrep.Mexido,
                0.6f, seed, size);
        }

        /// <summary>O resultado de uma bateria do jogador, como a pista devolveria.</summary>
        private static RaceResult PlayerResult(bool won)
        {
            var mine = new LaneResult { lane = 0, isPlayer = true, launched = true, finished = true, elapsedTime = 9f, reactionTime = 0.1f };
            var theirs = new LaneResult { lane = 1, launched = true, finished = true, elapsedTime = 9.5f, reactionTime = 0.2f };
            return new RaceResult { lanes = new[] { mine, theirs }, winnerLane = won ? 0 : 1, playerWon = won };
        }

        [Test]
        public void LadderOrder_PutsTheBestAgainstTheWorstAndSplitsTheTopTwo()
        {
            CollectionAssert.AreEqual(new[] { 1, 2 }, Tournament.LadderOrder(2));
            CollectionAssert.AreEqual(new[] { 1, 4, 2, 3 }, Tournament.LadderOrder(4));
            CollectionAssert.AreEqual(new[] { 1, 8, 4, 5, 2, 7, 3, 6 }, Tournament.LadderOrder(8));
            Assert.AreEqual(16, Tournament.LadderOrder(16).Length);
        }

        [Test]
        public void Field_HasOnePlayerAndRivalsWithQualifyingTimes()
        {
            Tournament tournament = Create();
            Assert.AreEqual(8, tournament.entries.Count);
            Assert.AreEqual(TournamentPhase.Qualifying, tournament.Phase);
            Assert.IsTrue(TestGarage.Velopark.enforcesCategories, "O teste precisa de uma pista tratada");
            Assert.IsNull(tournament.PlayerMatch);

            var names = new HashSet<string>();
            for (int i = 0; i < tournament.entries.Count; i++)
            {
                TournamentEntry entry = tournament.entries[i];
                Assert.IsTrue(names.Add(entry.name), "Nome repetido: " + entry.name);
                if (entry.isPlayer) continue;
                Assert.Greater(entry.qualifyTime, 0f, entry.name + " ficou sem tempo");
            }
        }

        [Test]
        public void Qualifying_SeedsByTimeAndBuildsTheLadder()
        {
            Tournament tournament = Create();
            tournament.SetPlayerQualifying(0.5f); // tempo impossível: o jogador é o primeiro
            Assert.AreEqual(TournamentPhase.Eliminations, tournament.Phase);
            Assert.AreEqual(1, tournament.entries[tournament.PlayerIndex].seed);
            Assert.AreEqual(3, tournament.rounds.Length);
            Assert.AreEqual(4, tournament.rounds[0].Length);
            Assert.AreEqual("Quartas de final", tournament.CurrentRoundName);

            List<TournamentEntry> order = tournament.Standings();
            for (int i = 1; i < order.Count; i++)
                Assert.LessOrEqual(order[i - 1].qualifyTime, order[i].qualifyTime);

            // 1 × 8, 4 × 5, 2 × 7, 3 × 6.
            int[] expected = { 1, 8, 4, 5, 2, 7, 3, 6 };
            for (int i = 0; i < 4; i++)
            {
                TournamentMatch match = tournament.rounds[0][i];
                Assert.AreEqual(expected[i * 2], tournament.entries[match.a].seed);
                Assert.AreEqual(expected[i * 2 + 1], tournament.entries[match.b].seed);
            }

            Assert.AreEqual(8, tournament.PlayerOpponent.seed);
        }

        [Test]
        public void PlayerWithoutTime_StartsLast()
        {
            Tournament tournament = Create();
            tournament.SetPlayerQualifying(-1f);
            Assert.AreEqual(8, tournament.entries[tournament.PlayerIndex].seed);
            Assert.AreEqual(1, tournament.PlayerOpponent.seed);
        }

        [Test]
        public void PlayerWinningEveryHeat_IsChampion()
        {
            Tournament tournament = Create();
            tournament.SetPlayerQualifying(0.5f);
            string[] names = { "Quartas de final", "Semifinal", "Final" };
            for (int round = 0; round < 3; round++)
            {
                Assert.AreEqual(names[round], tournament.CurrentRoundName);
                Assert.IsNotNull(tournament.PlayerMatch);
                // As outras baterias correm antes ou depois da do jogador: tanto faz.
                if (round % 2 == 0) tournament.SimulateRound();
                tournament.ReportPlayerMatch(PlayerResult(true));
                if (round % 2 == 1) tournament.SimulateRound();
            }

            Assert.AreEqual(TournamentPhase.Finished, tournament.Phase);
            Assert.IsTrue(tournament.PlayerIsChampion);
            Assert.IsTrue(tournament.PlayerAlive);
            int alive = 0;
            for (int i = 0; i < tournament.entries.Count; i++)
                if (!tournament.entries[i].eliminated) alive++;
            Assert.AreEqual(1, alive);
        }

        [Test]
        public void PlayerLosingTheFirstHeat_TheRestIsSimulatedToAChampion()
        {
            Tournament tournament = Create();
            tournament.SetPlayerQualifying(-1f);
            tournament.ReportPlayerMatch(PlayerResult(false));
            Assert.IsFalse(tournament.PlayerAlive);
            Assert.IsNull(tournament.PlayerMatch);

            for (int i = 0; i < 5 && tournament.Phase != TournamentPhase.Finished; i++) tournament.SimulateRound();
            Assert.AreEqual(TournamentPhase.Finished, tournament.Phase);
            Assert.IsFalse(tournament.PlayerIsChampion);
            Assert.GreaterOrEqual(tournament.Champion, 0);

            // Toda bateria tem vencedor, que é um dos dois; e quem venceu aparece na rodada seguinte.
            for (int r = 0; r < tournament.rounds.Length; r++)
            {
                for (int i = 0; i < tournament.rounds[r].Length; i++)
                {
                    TournamentMatch match = tournament.rounds[r][i];
                    Assert.IsTrue(match.played);
                    Assert.IsTrue(match.winner == match.a || match.winner == match.b);
                    if (r + 1 < tournament.rounds.Length)
                        Assert.IsTrue(tournament.rounds[r + 1][i / 2].Has(match.winner));
                }
            }

            Assert.AreEqual(tournament.rounds[2][0].winner, tournament.Champion);
        }

        [Test]
        public void SameSeed_GivesTheSameTournament()
        {
            Tournament first = Create(23);
            Tournament second = Create(23);
            first.SetPlayerQualifying(-1f);
            second.SetPlayerQualifying(-1f);
            first.ReportPlayerMatch(PlayerResult(false));
            second.ReportPlayerMatch(PlayerResult(false));
            for (int i = 0; i < 5; i++)
            {
                first.SimulateRound();
                second.SimulateRound();
            }

            Assert.AreEqual(first.entries[first.Champion].name, second.entries[second.Champion].name);
            for (int i = 0; i < first.entries.Count; i++)
                Assert.AreEqual(first.entries[i].qualifyTime, second.entries[i].qualifyTime);
        }

        [Test]
        public void Apocalipse_IsSixteenDriversWithEveryDrivetrainOnAPreppedTrack()
        {
            Tournament tournament = TournamentField.Create(TestGarage.Database, TestGarage.Build("opalao_4100"), "Você",
                TestGarage.Velopark, RaceDistance.M201, CarPrep.TurboForte, 0.6f, 3);
            Assert.AreEqual(16, tournament.entries.Count);
            tournament.SetPlayerQualifying(-1f);
            Assert.AreEqual(4, tournament.rounds.Length);
            Assert.AreEqual("Oitavas de final", tournament.CurrentRoundName);

            // Em alguma semente o sorteio traz tração integral: ela é aceita mesmo em pista oficial.
            bool awd = false;
            for (int seed = 1; seed <= 6 && !awd; seed++)
            {
                Tournament other = TournamentField.Create(TestGarage.Database, TestGarage.Build("opalao_4100"), "Você",
                    TestGarage.Velopark, RaceDistance.M201, CarPrep.Original, 0.6f, seed);
                for (int i = 0; i < other.entries.Count; i++)
                    awd |= other.entries[i].build.car.Drivetrain == DrivetrainType.AWD;
            }

            Assert.IsTrue(awd, "Nenhum carro de tração integral em seis sorteios de 15 rivais");
        }

        [Test]
        public void Apocalipse_OnlyHappensOnPreppedTracks()
        {
            Assert.IsNull(TournamentField.TrackBlock(TestGarage.Velopark));
            TrackData noPrep = TestGarage.Database.tracks.Find(t => t.isNoPrep);
            Assert.IsNotNull(noPrep);
            Assert.IsNotNull(TournamentField.TrackBlock(noPrep));
        }

        [Test]
        public void OpenClass_LetsAllWheelDriveRaceOnAnOfficialTrack()
        {
            CarData awdCar = TestGarage.Database.cars.Find(c => c.Drivetrain == DrivetrainType.AWD);
            Assert.IsNotNull(awdCar);
            CarBuild awd = TestGarage.Build(awdCar.id);
            RaceSetup setup = RaceSetup.Create(TestGarage.Velopark, RaceDistance.M201, awd, null, null, 1);
            string reason;
            Assert.IsFalse(setup.Validate(out reason), "Sem a categoria aberta a pista oficial recusa tração integral");

            setup.openClass = true;
            setup.category = RaceCategory.Livre;
            Assert.IsTrue(setup.Validate(out reason), reason);

            // Sem conserto: com peça quebrada o carro não alinha nem na categoria aberta.
            awd.SetCondition(PartSlot.Pistoes, 0f);
            Assert.IsFalse(setup.Validate(out reason));
        }

        [Test]
        public void TournamentRun_KeepsTheWearOnTheCar()
        {
            RaceSetup setup = RaceSetup.Create(TestGarage.Velopark, RaceDistance.M201, TestGarage.Build("opalao_4100"), null, null, 1);
            setup.mode = GameMode.CorridaRapida;
            Assert.IsFalse(setup.AppliesWear);
            setup.wearsCar = true;
            Assert.IsTrue(setup.AppliesWear);
        }

        [Test]
        public void BrokenCar_LosesTheHeatByWalkover()
        {
            Tournament tournament = Create();
            tournament.SetPlayerQualifying(0.5f);
            TournamentMatch match = tournament.PlayerMatch;
            TournamentEntry opponent = tournament.PlayerOpponent;
            tournament.ForfeitPlayerMatch();

            Assert.IsTrue(match.played);
            Assert.AreEqual(tournament.entries.IndexOf(opponent), match.winner);
            Assert.AreEqual(LaneFoul.NaoLargou, match.a == tournament.PlayerIndex ? match.foulA : match.foulB);
            Assert.IsFalse(tournament.PlayerAlive);
            Assert.IsNull(tournament.PlayerMatch);
        }

        [Test]
        public void FourCarTournament_HasTwoRounds()
        {
            Tournament tournament = Create(5, 4);
            tournament.SetPlayerQualifying(0.5f);
            Assert.AreEqual(2, tournament.rounds.Length);
            Assert.AreEqual("Semifinal", tournament.CurrentRoundName);
        }
    }
}
