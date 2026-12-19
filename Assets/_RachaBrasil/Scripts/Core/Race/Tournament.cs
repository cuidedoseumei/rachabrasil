using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.Race
{
    /// <summary>Um inscrito no torneio (o jogador ou um rival).</summary>
    public sealed class TournamentEntry
    {
        public string name;
        public CarBuild build;
        public DriverProfile driver;
        public bool isPlayer;

        /// <summary>Tempo da tomada de tempo (ET). -1 = sem tempo.</summary>
        public float qualifyTime = -1f;
        /// <summary>Posição na classificação, de 1 (o mais rápido) em diante. 0 = ainda não classificado.</summary>
        public int seed;
        /// <summary>Caiu numa bateria.</summary>
        public bool eliminated;
    }

    /// <summary>Uma bateria da chave: dois inscritos, um passa.</summary>
    public sealed class TournamentMatch
    {
        public int round;
        public int slot;
        /// <summary>Índices dos inscritos. -1 = ainda esperando o vencedor da bateria anterior.</summary>
        public int a = -1;
        public int b = -1;
        public bool played;
        /// <summary>Índice do inscrito que passou. -1 = ainda não correu.</summary>
        public int winner = -1;
        /// <summary>Tempo de pista de cada lado. -1 = não completou.</summary>
        public float timeA = -1f;
        public float timeB = -1f;
        public float reactionA;
        public float reactionB;
        public LaneFoul foulA;
        public LaneFoul foulB;

        public bool Ready
        {
            get { return a >= 0 && b >= 0; }
        }

        public bool Has(int entry)
        {
            return entry >= 0 && (a == entry || b == entry);
        }
    }

    public enum TournamentPhase
    {
        /// <summary>Os rivais já têm tempo; falta a tomada de tempo do jogador.</summary>
        Qualifying = 0,
        Eliminations = 1,
        Finished = 2
    }

    /// <summary>
    /// O torneio Apocalipse: mata-mata de 16 pilotos em pista tratada, com todo tipo de tração e sem
    /// conserto nem troca de peças até o fim (só acerto). Aqui ficam a classificação, a chave e as
    /// baterias; quem monta os inscritos é <c>TournamentField</c> e quem aplica o desgaste é a tela.
    ///
    /// Eliminatório como num evento de arrancada: todo mundo faz uma tomada de tempo, a chave
    /// é montada pela classificação (o 1º contra o último, o 2º contra o penúltimo...) e quem perde uma
    /// bateria está fora, até sobrar o campeão.
    ///
    /// O jogador corre as baterias dele na pista; as outras são simuladas aqui com a mesma física
    /// (reação do piloto, tempo do carro, queimada e quebra). Sem Unity, sem dinheiro e sem desgaste:
    /// quem chama decide o que o torneio vale.
    /// </summary>
    public sealed class Tournament
    {
        public const string Name = "Apocalipse";
        /// <summary>Classe que aparece no painel e na papeleta das puxadas do torneio.</summary>
        public const string ClassLabel = "Apocalipse — categoria aberta";

        /// <summary>Quanto o tempo de um rival varia de uma puxada para a outra (fração do ET).</summary>
        public const float AiTimeSpread = 0.006f;

        public readonly TrackData track;
        public readonly RaceDistance distance;
        public readonly List<TournamentEntry> entries;
        /// <summary>As rodadas da chave, da primeira à final. Vazio até a classificação fechar.</summary>
        public TournamentMatch[][] rounds = new TournamentMatch[0][];
        public int currentRound;

        private readonly Random random;
        private readonly VehicleSpec[] specs;

        public TournamentPhase Phase { get; private set; }

        /// <summary>Índice do campeão. -1 enquanto o torneio não acaba.</summary>
        public int Champion { get; private set; }

        /// <param name="entries">Os inscritos: 4, 8 ou 16, com exatamente um jogador.</param>
        public Tournament(TrackData track, RaceDistance distance, List<TournamentEntry> entries, int seed)
        {
            if (entries == null || entries.Count < 2 || (entries.Count & (entries.Count - 1)) != 0)
                throw new ArgumentException("O torneio precisa de 2, 4, 8 ou 16 inscritos.");

            this.track = track;
            this.distance = distance;
            this.entries = entries;
            random = new Random(seed);
            specs = new VehicleSpec[entries.Count];
            Champion = -1;
            Phase = TournamentPhase.Qualifying;

            int players = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].isPlayer)
                {
                    players++;
                    continue;
                }

                RunResult run = SimulateRival(i, false);
                entries[i].qualifyTime = run.finished ? run.elapsedTime : -1f;
            }

            if (players != 1) throw new ArgumentException("O torneio precisa de exatamente um jogador.");
        }

        public int PlayerIndex
        {
            get
            {
                for (int i = 0; i < entries.Count; i++)
                    if (entries[i].isPlayer) return i;
                return -1;
            }
        }

        public bool PlayerAlive
        {
            get { return !entries[PlayerIndex].eliminated; }
        }

        public bool PlayerIsChampion
        {
            get { return Champion >= 0 && entries[Champion].isPlayer; }
        }

        /// <summary>A bateria que o jogador tem para correr agora. Nulo se não há (classificação, eliminado ou fim).</summary>
        public TournamentMatch PlayerMatch
        {
            get
            {
                if (Phase != TournamentPhase.Eliminations) return null;
                int player = PlayerIndex;
                TournamentMatch[] round = rounds[currentRound];
                for (int i = 0; i < round.Length; i++)
                    if (!round[i].played && round[i].Has(player)) return round[i];
                return null;
            }
        }

        /// <summary>O adversário do jogador na bateria de agora.</summary>
        public TournamentEntry PlayerOpponent
        {
            get
            {
                TournamentMatch match = PlayerMatch;
                if (match == null) return null;
                return entries[match.a == PlayerIndex ? match.b : match.a];
            }
        }

        /// <summary>Os inscritos na ordem da classificação (quem ainda não tem posição vai pelo tempo).</summary>
        public List<TournamentEntry> Standings()
        {
            var order = new List<TournamentEntry>(entries);
            order.Sort(CompareQualifying);
            return order;
        }

        private int CompareQualifying(TournamentEntry x, TournamentEntry y)
        {
            bool hasX = x.qualifyTime >= 0f;
            bool hasY = y.qualifyTime >= 0f;
            if (hasX != hasY) return hasX ? -1 : 1;
            if (hasX && x.qualifyTime != y.qualifyTime) return x.qualifyTime < y.qualifyTime ? -1 : 1;
            return entries.IndexOf(x).CompareTo(entries.IndexOf(y));
        }

        // =====================================================================
        //  CLASSIFICAÇÃO E CHAVE
        // =====================================================================

        /// <summary>
        /// Fecha a classificação com a tomada de tempo do jogador e monta a chave.
        /// </summary>
        /// <param name="elapsedTime">Tempo de pista do jogador. Negativo = sem tempo (larga em último).</param>
        public void SetPlayerQualifying(float elapsedTime)
        {
            if (Phase != TournamentPhase.Qualifying) return;
            entries[PlayerIndex].qualifyTime = elapsedTime >= 0f ? elapsedTime : -1f;

            List<TournamentEntry> order = Standings();
            for (int i = 0; i < order.Count; i++) order[i].seed = i + 1;

            int count = entries.Count;
            int roundCount = 0;
            for (int size = count; size > 1; size /= 2) roundCount++;
            rounds = new TournamentMatch[roundCount][];
            for (int r = 0, matches = count / 2; r < roundCount; r++, matches /= 2)
            {
                rounds[r] = new TournamentMatch[matches];
                for (int i = 0; i < matches; i++) rounds[r][i] = new TournamentMatch { round = r, slot = i };
            }

            int[] ladder = LadderOrder(count);
            for (int i = 0; i < count / 2; i++)
            {
                rounds[0][i].a = entries.IndexOf(order[ladder[i * 2] - 1]);
                rounds[0][i].b = entries.IndexOf(order[ladder[i * 2 + 1] - 1]);
            }

            currentRound = 0;
            Phase = TournamentPhase.Eliminations;
        }

        /// <summary>
        /// Ordem das posições na chave: 1 × último, e os dois melhores só se encontram na final.
        /// Para 8: 1, 8, 4, 5, 2, 7, 3, 6.
        /// </summary>
        public static int[] LadderOrder(int count)
        {
            var order = new List<int> { 1 };
            while (order.Count < count)
            {
                int size = order.Count * 2;
                var next = new List<int>(size);
                for (int i = 0; i < order.Count; i++)
                {
                    next.Add(order[i]);
                    next.Add(size + 1 - order[i]);
                }

                order = next;
            }

            return order.ToArray();
        }

        /// <summary>"Final", "Semifinal", "Quartas de final"... pela quantidade de baterias da rodada.</summary>
        public static string RoundName(int matches)
        {
            switch (matches)
            {
                case 1: return "Final";
                case 2: return "Semifinal";
                case 4: return "Quartas de final";
                case 8: return "Oitavas de final";
                default: return "Rodada de " + matches * 2;
            }
        }

        public string CurrentRoundName
        {
            get { return rounds.Length == 0 ? "Classificação" : RoundName(rounds[Math.Min(currentRound, rounds.Length - 1)].Length); }
        }

        // =====================================================================
        //  BATERIAS
        // =====================================================================

        /// <summary>Registra a bateria que o jogador acabou de correr na pista.</summary>
        public void ReportPlayerMatch(RaceResult result)
        {
            TournamentMatch match = PlayerMatch;
            if (match == null || result == null) return;

            LaneResult mine = result.Player;
            LaneResult theirs = result.Opponent;
            bool playerIsA = match.a == PlayerIndex;
            Fill(match, playerIsA, mine);
            if (theirs != null) Fill(match, !playerIsA, theirs);
            Close(match, result.playerWon == playerIsA ? match.a : match.b);
            AdvanceIfRoundDone();
        }

        /// <summary>
        /// O jogador não tem como alinhar (carro quebrado, e no torneio não há conserto): o adversário
        /// passa sem correr.
        /// </summary>
        public void ForfeitPlayerMatch()
        {
            TournamentMatch match = PlayerMatch;
            if (match == null) return;
            bool playerIsA = match.a == PlayerIndex;
            if (playerIsA) match.foulA = LaneFoul.NaoLargou;
            else match.foulB = LaneFoul.NaoLargou;
            Close(match, playerIsA ? match.b : match.a);
            AdvanceIfRoundDone();
        }

        private static void Fill(TournamentMatch match, bool sideA, LaneResult lane)
        {
            float time = lane.finished ? lane.elapsedTime : -1f;
            if (sideA)
            {
                match.timeA = time;
                match.reactionA = lane.reactionTime;
                match.foulA = lane.foul;
            }
            else
            {
                match.timeB = time;
                match.reactionB = lane.reactionTime;
                match.foulB = lane.foul;
            }
        }

        /// <summary>
        /// Simula as baterias da rodada atual que não são do jogador. Devolve quantas correram.
        /// Com o jogador eliminado (ou campeão decidido sem ele), chamar de novo a cada rodada leva o
        /// torneio até o fim.
        /// </summary>
        public int SimulateRound()
        {
            if (Phase != TournamentPhase.Eliminations) return 0;
            int player = PlayerIndex;
            int ran = 0;
            TournamentMatch[] round = rounds[currentRound];
            for (int i = 0; i < round.Length; i++)
            {
                TournamentMatch match = round[i];
                if (match.played || !match.Ready || match.Has(player)) continue;
                SimulateMatch(match);
                ran++;
            }

            AdvanceIfRoundDone();
            return ran;
        }

        private void SimulateMatch(TournamentMatch match)
        {
            bool redA, redB;
            RunResult runA = SimulateRival(match.a, true);
            RunResult runB = SimulateRival(match.b, true);
            match.reactionA = Reaction(match.a, out redA);
            match.reactionB = Reaction(match.b, out redB);
            // Só o primeiro a queimar é desclassificado, como no pinheirinho de verdade.
            if (redA && redB)
            {
                if (match.reactionA <= match.reactionB) redB = false;
                else redA = false;
            }

            match.timeA = runA.finished ? runA.elapsedTime : -1f;
            match.timeB = runB.finished ? runB.elapsedTime : -1f;
            match.foulA = redA ? LaneFoul.Queimou : (runA.finished ? LaneFoul.None : LaneFoul.Quebrou);
            match.foulB = redB ? LaneFoul.Queimou : (runB.finished ? LaneFoul.None : LaneFoul.Quebrou);

            bool cleanA = match.foulA == LaneFoul.None;
            bool cleanB = match.foulB == LaneFoul.None;
            int winner;
            if (cleanA != cleanB) winner = cleanA ? match.a : match.b;
            else if (!cleanA) winner = entries[match.a].seed <= entries[match.b].seed ? match.a : match.b;
            else
            {
                float totalA = Math.Max(0f, match.reactionA) + runA.timeFromLaunch;
                float totalB = Math.Max(0f, match.reactionB) + runB.timeFromLaunch;
                winner = totalA <= totalB ? match.a : match.b;
            }

            Close(match, winner);
        }

        private void Close(TournamentMatch match, int winner)
        {
            match.played = true;
            match.winner = winner;
            entries[winner == match.a ? match.b : match.a].eliminated = true;
        }

        private void AdvanceIfRoundDone()
        {
            TournamentMatch[] round = rounds[currentRound];
            for (int i = 0; i < round.Length; i++)
                if (!round[i].played) return;

            if (currentRound == rounds.Length - 1)
            {
                Champion = round[0].winner;
                Phase = TournamentPhase.Finished;
                return;
            }

            TournamentMatch[] next = rounds[currentRound + 1];
            for (int i = 0; i < next.Length; i++)
            {
                next[i].a = round[i * 2].winner;
                next[i].b = round[i * 2 + 1].winner;
            }

            currentRound++;
        }

        // =====================================================================
        //  RIVAIS SIMULADOS
        // =====================================================================

        /// <summary>Uma puxada de um rival: a mesma física da pista, com o piloto dele e um pouco de variação.</summary>
        private RunResult SimulateRival(int index, bool allowFailures)
        {
            TournamentEntry entry = entries[index];
            if (specs[index] == null) specs[index] = CarPhysicsCalculator.BuildSpec(entry.build, track);
            RunOptions options = allowFailures ? RunOptions.Race(random.Next(1, int.MaxValue), -1f) : RunOptions.Prediction();
            RunResult run = CarPhysicsCalculator.SimulateRun(specs[index], distance, entry.driver ?? DriverProfile.Ideal(), options);
            if (run.finished)
            {
                float factor = 1f + AiTimeSpread * Signed();
                run.elapsedTime *= factor;
                run.timeFromLaunch *= factor;
            }

            return run;
        }

        private float Reaction(int index, out bool redLight)
        {
            DriverProfile driver = entries[index].driver ?? DriverProfile.Ideal();
            float reaction = RaceConstants.AiReaction(driver.reactionTimeSec + RaceConstants.AiReactionJitterSec * Signed(),
                track != null && track.isNoPrep, random.NextDouble());
            redLight = track != null && track.redLightDisqualifies && !track.isNoPrep &&
                       random.NextDouble() < RaceConstants.AiRedLightChance;
            if (redLight) reaction = -(0.01f + 0.08f * (float)random.NextDouble());
            return reaction;
        }

        private float Signed()
        {
            return (float)(random.NextDouble() * 2.0 - 1.0);
        }
    }
}
