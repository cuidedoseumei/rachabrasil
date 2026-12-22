using System;
using System.Collections.Generic;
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
    ///
    /// Tempo real não existe offline: <see cref="FindMatch"/> responde com erro.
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

        private readonly GameDatabase database;
        private readonly List<GhostRun> localGhosts;
        private readonly SavedOnline score;
        private readonly Dictionary<string, List<GhostRun>> botCache = new Dictionary<string, List<GhostRun>>();
        private readonly List<PendingReply> pending = new List<PendingReply>();
        private OnlinePlayer localPlayer = new OnlinePlayer { id = "local", displayName = "Você" };

        private sealed class PendingReply
        {
            public float delay;
            public Action deliver;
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

        public bool SupportsRealtime
        {
            get { return false; }
        }

        /// <summary>Offline não há partida em tempo real: ninguém nunca dispara este evento.</summary>
        public event Action<RealtimeMessage> MessageReceived
        {
            add { }
            remove { }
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

            List<GhostRun> bots = GetBots(track, distance);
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

            Reply(done, NetworkResult<List<GhostChallenge>>.Success(challenges));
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

            var runs = new List<GhostRun>(GetBots(track, distance));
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

            Reply(done, NetworkResult<List<LeaderboardEntry>>.Success(entries));
        }

        public GhostRun FindLocalGhost(string trackId, RaceDistance distance)
        {
            for (int i = 0; i < localGhosts.Count; i++)
                if (localGhosts[i] != null && localGhosts[i].trackId == trackId && localGhosts[i].distance == (int)distance)
                    return localGhosts[i];
            return null;
        }

        // ---------------------------------------------------- fantasmas de exemplo

        private List<GhostRun> GetBots(TrackData track, RaceDistance distance)
        {
            string key = track.id + "_" + (int)distance;
            List<GhostRun> bots;
            if (botCache.TryGetValue(key, out bots)) return bots;

            bots = new List<GhostRun>();
            for (int i = 0; i < Bots.Length; i++)
            {
                GhostRun ghost = SimulateBot(Bots[i], track, distance, i);
                if (ghost != null) bots.Add(ghost);
            }

            bots.Sort((a, b) => b.totalTime.CompareTo(a.totalTime));
            botCache[key] = bots;
            return bots;
        }

        /// <summary>
        /// Faz o piloto de exemplo correr de verdade (uma corrida inteira, sem tela) e grava a
        /// puxada. A mesma pista, distância e piloto dão sempre o mesmo fantasma.
        /// </summary>
        private GhostRun SimulateBot(BotSpec bot, TrackData track, RaceDistance distance, int index)
        {
            CarData car = database.GetStandInCar(bot.carId);
            if (car == null) return null;

            int seed = 4001 + index * 131 + (int)distance * 17 + StableHash(track.id);
            return SimulateGhost(database, car, bot.prep, bot.skill, track, distance, seed,
                "bot_" + bot.name + "_" + track.id + "_" + (int)distance, bot.name);
        }

        /// <summary>Gera um fantasma correndo uma corrida inteira sem tela com a IA no volante.</summary>
        public static GhostRun SimulateGhost(GameDatabase database, CarData car, CarPrep prep, float skill,
            TrackData track, RaceDistance distance, int seed, string id, string ownerName)
        {
            // A IA corre na pista 1; a pista 0 fica alinhada e não larga.
            CarBuild build = BuildPresets.Create(database, car, prep, EventClass.Livre, track);
            CarBuild dummy = CarBuild.CreateStock(car, database);
            var setup = new RaceSetup
            {
                track = track,
                distance = distance,
                playerBuild = dummy,
                opponentBuild = build,
                opponentDriver = DriverProfile.FromSkill(skill),
                opponentName = ownerName,
                seed = seed,
                // Contagem completa também em No Prep: o fantasma precisa de uma reação "de pinheirinho".
                treeMode = TreeMode.Completo,
                mode = GameMode.Multiplayer
            };

            var session = new DragRaceSession(setup);
            var wait = new PlayerCommand { advance = true, clutchHeld = true };
            for (int i = 0; i < 120 * 120 && !session.IsFinished; i++)
                session.Tick(wait);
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
        //  TEMPO REAL
        // =====================================================================

        public void FindMatch(MatchRequest request, Action<NetworkResult<MatchInfo>> done)
        {
            Reply(done, NetworkResult<MatchInfo>.Failure("Corrida em tempo real precisa de conexão. Este serviço é o de exemplo, offline."));
        }

        public void SendInput(int tick, PlayerCommand command)
        {
        }

        public void LeaveMatch()
        {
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
