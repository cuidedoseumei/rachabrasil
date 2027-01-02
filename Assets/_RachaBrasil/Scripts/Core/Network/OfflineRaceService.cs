using System;
using System.Collections.Generic;
using System.Diagnostics;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using RachaBrasil.Save;

namespace RachaBrasil.Network
{
    /// <summary>
    /// Serviço de exemplo que roda no próprio aparelho, sem internet. Serve para o jogo inteiro
    /// funcionar offline e para mostrar o fluxo do PvP assíncrono de ponta a ponta:
    ///
    ///   - os "outros pilotos" são fantasmas gerados aqui mesmo, correndo de verdade no motor de
    ///     física (não são tempos inventados);
    ///   - o fantasma do jogador (melhor tempo por pista e distância) fica no save;
    ///   - o placar de vitórias e derrotas também.
    /// </summary>
    public sealed class OfflineRaceService : INetworkRaceService
    {
        private struct BotSpec
        {
            public string name;
            public string carId;
            public CarPrep prep;
            public float skill;

            public BotSpec(string name, string carId, CarPrep prep, float skill)
            {
                this.name = name;
                this.carId = carId;
                this.prep = prep;
                this.skill = skill;
            }
        }

        private static readonly BotSpec[] Bots =
        {
            new BotSpec("Tonhão_SP", "voyageira_gl", CarPrep.Mexido, 0.45f),
            new BotSpec("xX_Opaleiro_Xx", "opalao_4100", CarPrep.Mexido, 0.55f),
            new BotSpec("Turbo_na_Veia", "golzera_quadrado_ap", CarPrep.TurboDeRua, 0.60f),
            new BotSpec("ChevettaoDoMal", "chevettao_tubarao", CarPrep.TurboForte, 0.70f),
            new BotSpec("Marimbondo_Kanjo", "civiczao_vti", CarPrep.TurboForte, 0.75f),
            new BotSpec("Rei_do_Metanol", "opalao_4100", CarPrep.Bolido, 0.85f)
        };

        private const float ResponseDelaySec = 0.35f;
        /// <summary>
        /// Quanto de cada quadro vai para preparar os pilotos da casa. A conta inteira leva segundos: feita de
        /// uma vez, congelava o jogo ao abrir o Multiplayer.
        /// </summary>
        private const double SliceMs = 8.0;

        private readonly GameDatabase database;
        private readonly List<GhostRun> localGhosts;
        private readonly SavedOnline score;
        private readonly Dictionary<string, List<GhostRun>> botCache = new Dictionary<string, List<GhostRun>>();
        private readonly List<PendingReply> pending = new List<PendingReply>();
        private readonly List<PendingFetch> fetches = new List<PendingFetch>();
        private BotWork work;
        private OnlinePlayer localPlayer = new OnlinePlayer { id = "local", displayName = "Você" };

        private sealed class PendingReply
        {
            public float delay;
            public Action deliver;
        }

        /// <summary>Um pedido de desafios ou ranking, à espera dos pilotos da casa daquela prova.</summary>
        private sealed class PendingFetch
        {
            public TrackData track;
            public RaceDistance distance;
            public Action<List<GhostRun>> ready;
        }

        /// <summary>Os pilotos da casa de uma prova, preparados aos pedaços.</summary>
        private sealed class BotWork
        {
            public string key;
            public IEnumerator<bool> steps;
            public int botsDone;
        }

        /// <param name="localGhosts">Lista do save com os fantasmas do jogador (é alterada aqui).</param>
        /// <param name="score">Placar do save (é alterado aqui).</param>
        public OfflineRaceService(GameDatabase database, List<GhostRun> localGhosts, SavedOnline score)
        {
            this.database = database;
            this.localGhosts = localGhosts ?? new List<GhostRun>();
            this.score = score ?? new SavedOnline();
        }

        public string ServiceName
        {
            get { return "Offline (serviço local de exemplo)"; }
        }

        public bool IsOnline
        {
            get { return false; }
        }

        public OnlinePlayer LocalPlayer
        {
            get { return localPlayer; }
        }

        public void SignIn(string displayName, Action<NetworkResult<OnlinePlayer>> done)
        {
            localPlayer = new OnlinePlayer { id = "local", displayName = string.IsNullOrEmpty(displayName) ? "Você" : displayName };
            Reply(done, NetworkResult<OnlinePlayer>.Success(localPlayer));
        }

        // =====================================================================
        //  ASSÍNCRONO
        // =====================================================================

        public void FetchChallenges(string trackId, RaceDistance distance, Action<NetworkResult<List<GhostChallenge>>> done)
        {
            TrackData track = database.GetTrack(trackId);
            if (track == null || !track.Supports(distance))
            {
                Reply(done, NetworkResult<List<GhostChallenge>>.Failure("Esta pista não realiza provas de " + distance.ToLabel() + "."));
                return;
            }

            fetches.Add(new PendingFetch
            {
                track = track,
                distance = distance,
                ready = bots => Reply(done, NetworkResult<List<GhostChallenge>>.Success(BuildChallenges(trackId, distance, bots)))
            });
        }

        private List<GhostChallenge> BuildChallenges(string trackId, RaceDistance distance, List<GhostRun> bots)
        {
            var challenges = new List<GhostChallenge>();
            GhostRun own = FindLocalGhost(trackId, distance);
            if (own != null && own.IsUsable)
            {
                challenges.Add(new GhostChallenge
                {
                    id = "own_" + trackId + "_" + (int)distance,
                    title = "Seu melhor tempo",
                    ghost = own,
                    isOwnGhost = true
                });
            }

            for (int i = 0; i < bots.Count; i++)
            {
                string id = bots[i].id;
                challenges.Add(new GhostChallenge
                {
                    id = id,
                    title = bots[i].ownerName,
                    ghost = bots[i],
                    alreadyBeaten = score.beatenChallengeIds.Contains(id)
                });
            }

            return challenges;
        }

        public void UploadGhost(GhostRun ghost, Action<NetworkResult<string>> done)
        {
            if (ghost == null || !ghost.IsUsable)
            {
                Reply(done, NetworkResult<string>.Failure("A puxada não foi completada: não há fantasma para publicar."));
                return;
            }

            if (ghost.rulesVersion != NetworkRules.RulesVersion)
            {
                Reply(done, NetworkResult<string>.Failure("Fantasma gravado em outra versão do jogo."));
                return;
            }

            // Offline, "publicar" é guardar o melhor tempo do jogador naquela pista e distância.
            GhostRun current = FindLocalGhost(ghost.trackId, ghost.Distance);
            if (current != null && current.IsUsable && current.totalTime <= ghost.totalTime)
            {
                Reply(done, NetworkResult<string>.Success(current.id));
                return;
            }

            if (current != null) localGhosts.Remove(current);
            ghost.ownerId = localPlayer.id;
            ghost.ownerName = localPlayer.displayName;
            localGhosts.Add(ghost);
            Reply(done, NetworkResult<string>.Success(ghost.id));
        }

        public void SubmitChallengeResult(GhostChallenge challenge, GhostRun myRun, bool won, float marginSec,
            Action<NetworkResult<ChallengeOutcome>> done)
        {
            if (challenge == null)
            {
                Reply(done, NetworkResult<ChallengeOutcome>.Failure("Desafio inválido."));
                return;
            }

            if (!challenge.isOwnGhost)
            {
                if (won)
                {
                    score.wins++;
                    if (!score.beatenChallengeIds.Contains(challenge.id)) score.beatenChallengeIds.Add(challenge.id);
                }
                else
                {
                    score.losses++;
                }
            }

            Reply(done, NetworkResult<ChallengeOutcome>.Success(new ChallengeOutcome
            {
                won = won,
                marginSec = marginSec,
                totalWins = score.wins,
                totalLosses = score.losses
            }));
        }

        public void FetchLeaderboard(string trackId, RaceDistance distance, Action<NetworkResult<List<LeaderboardEntry>>> done)
        {
            TrackData track = database.GetTrack(trackId);
            if (track == null || !track.Supports(distance))
            {
                Reply(done, NetworkResult<List<LeaderboardEntry>>.Failure("Pista indisponível."));
                return;
            }

            fetches.Add(new PendingFetch
            {
                track = track,
                distance = distance,
                ready = bots => Reply(done, NetworkResult<List<LeaderboardEntry>>.Success(BuildLeaderboard(trackId, distance, bots)))
            });
        }

        private List<LeaderboardEntry> BuildLeaderboard(string trackId, RaceDistance distance, List<GhostRun> bots)
        {
            var runs = new List<GhostRun>(bots);
            GhostRun own = FindLocalGhost(trackId, distance);
            if (own != null && own.IsUsable) runs.Add(own);
            runs.Sort((a, b) => a.elapsedTime.CompareTo(b.elapsedTime));

            var entries = new List<LeaderboardEntry>();
            for (int i = 0; i < runs.Count; i++)
            {
                CarData car = database.GetCar(runs[i].car.carId);
                entries.Add(new LeaderboardEntry
                {
                    position = i + 1,
                    playerName = runs[i].ownerName,
                    carName = car != null ? car.displayName : runs[i].car.carId,
                    elapsedTime = runs[i].elapsedTime,
                    trapSpeedKmh = runs[i].trapSpeedKmh,
                    isLocalPlayer = !runs[i].isBot
                });
            }

            return entries;
        }

        public GhostRun FindLocalGhost(string trackId, RaceDistance distance)
        {
            for (int i = 0; i < localGhosts.Count; i++)
                if (localGhosts[i] != null && localGhosts[i].trackId == trackId && localGhosts[i].distance == (int)distance)
                    return localGhosts[i];
            return null;
        }

        // ---------------------------------------------------- fantasmas de exemplo

        public float FetchProgress
        {
            get { return fetches.Count == 0 ? 1f : (work == null ? 0f : work.botsDone / (float)Bots.Length); }
        }

        public void CancelFetches()
        {
            // O que já foi preparado continua em "work": o próximo pedido da mesma prova segue dali.
            fetches.Clear();
        }

        /// <summary>Prepara os pilotos do primeiro pedido da fila por alguns milissegundos e responde quando ficam prontos.</summary>
        private void StepFetches()
        {
            if (fetches.Count == 0) return;
            long start = Stopwatch.GetTimestamp();
            double ticksPerMs = Stopwatch.Frequency / 1000.0;
            while (fetches.Count > 0)
            {
                PendingFetch fetch = fetches[0];
                string key = fetch.track.id + "_" + (int)fetch.distance;
                List<GhostRun> bots;
                if (botCache.TryGetValue(key, out bots))
                {
                    fetches.RemoveAt(0);
                    fetch.ready(bots);
                    continue;
                }

                if (work == null || work.key != key)
                {
                    work = new BotWork { key = key };
                    work.steps = PrepareBots(work, fetch.track, fetch.distance);
                }

                bool more = true;
                while (more && (Stopwatch.GetTimestamp() - start) / ticksPerMs < SliceMs) more = work.steps.MoveNext();
                if (more) return;
                work = null;
            }
        }

        /// <summary>
        /// Faz cada piloto de exemplo correr de verdade (uma corrida inteira, sem tela) e guarda as puxadas.
        /// A mesma pista, distância e piloto dão sempre o mesmo fantasma.
        /// </summary>
        private IEnumerator<bool> PrepareBots(BotWork owner, TrackData track, RaceDistance distance)
        {
            var bots = new List<GhostRun>();
            for (int i = 0; i < Bots.Length; i++)
            {
                BotSpec bot = Bots[i];
                CarData car = database.GetStandInCar(bot.carId);
                if (car != null)
                {
                    int seed = 4001 + i * 131 + (int)distance * 17 + StableHash(track.id);
                    PresetJob job = BuildPresets.StartCreate(database, car, bot.prep, EventClass.Livre, track, RaceDistance.M201, true);
                    while (job.Step()) yield return true;

                    DragRaceSession session = BotSession(database, car, job.Build, bot.skill, track, distance, seed, bot.name);
                    for (int tick = 0; tick < MaxBotTicks && !session.IsFinished; tick++)
                    {
                        session.Tick(BotWait);
                        if (tick % 60 == 59) yield return true;
                    }

                    GhostRun ghost = BotGhost(session, "bot_" + bot.name + "_" + track.id + "_" + (int)distance, bot.name);
                    if (ghost != null) bots.Add(ghost);
                }

                owner.botsDone = i + 1;
                yield return true;
            }

            bots.Sort((a, b) => b.totalTime.CompareTo(a.totalTime));
            botCache[owner.key] = bots;
        }

        private const int MaxBotTicks = 120 * 120;
        private static readonly PlayerCommand BotWait = new PlayerCommand { advance = true, clutchHeld = true };

        /// <summary>A corrida do piloto de exemplo: ele corre na pista 1; a pista 0 fica alinhada e não larga.</summary>
        private static DragRaceSession BotSession(GameDatabase database, CarData car, CarBuild build, float skill,
            TrackData track, RaceDistance distance, int seed, string ownerName)
        {
            return new DragRaceSession(new RaceSetup
            {
                track = track,
                distance = distance,
                playerBuild = CarBuild.CreateStock(car, database),
                opponentBuild = build,
                opponentDriver = DriverProfile.FromSkill(skill),
                opponentName = ownerName,
                seed = seed,
                // Contagem completa também em No Prep: o fantasma precisa de uma reação "de pinheirinho".
                treeMode = TreeMode.Completo,
                mode = GameMode.Multiplayer
            });
        }

        private static GhostRun BotGhost(DragRaceSession session, string id, string ownerName)
        {
            if (!session.IsFinished) return null;
            GhostRun ghost = GhostRun.FromLane(session, 1, "bot", ownerName);
            if (ghost == null || !ghost.IsUsable || ghost.reactionTime < 0f) return null;
            ghost.id = id;
            ghost.isBot = true;
            return ghost;
        }

        private static int StableHash(string text)
        {
            unchecked
            {
                int hash = 23;
                for (int i = 0; i < text.Length; i++) hash = hash * 31 + text[i];
                return hash & 0x7FFF;
            }
        }

        // =====================================================================
        //  ENTREGA DAS RESPOSTAS
        // =====================================================================

        private void Reply<T>(Action<NetworkResult<T>> done, NetworkResult<T> result)
        {
            if (done == null) return;
            pending.Add(new PendingReply { delay = ResponseDelaySec, deliver = () => done(result) });
        }

        public void Tick(float deltaTime)
        {
            StepFetches();
            for (int i = 0; i < pending.Count; i++) pending[i].delay -= deltaTime;
            // Entrega em ordem; a resposta pode pedir outra coisa ao serviço, então percorre uma cópia.
            for (int i = 0; i < pending.Count;)
            {
                if (pending[i].delay > 0f)
                {
                    i++;
                    continue;
                }

                Action deliver = pending[i].deliver;
                pending.RemoveAt(i);
                deliver();
            }
        }
    }
}
