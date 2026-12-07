using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Race;
using RachaBrasil.Save;

namespace RachaBrasil.Network
{
    /// <summary>
    /// Uma puxada gravada com tudo que outro aparelho precisa para correr contra ela: quem fez,
    /// onde, com que carro (só IDs e acerto) e a gravação. É o pacote do PvP assíncrono e também
    /// o que fica no save como "meu melhor tempo".
    /// </summary>
    [Serializable]
    public sealed class GhostRun
    {
        public string id;
        public string ownerId;
        public string ownerName;
        public bool isBot;
        public string trackId;
        public int distance;
        public int category;
        public SavedCar car;
        public GhostTrace trace;
        /// <summary>Tempo de pista (s).</summary>
        public float elapsedTime;
        public float trapSpeedKmh;
        public float reactionTime;
        /// <summary>Reação + pista: o número a bater.</summary>
        public float totalTime;
        public string createdAtUtc;
        /// <summary>Versão das regras em que foi gravado (<see cref="INetworkRaceService"/> recusa versões diferentes).</summary>
        public int rulesVersion = NetworkRules.RulesVersion;

        public RaceDistance Distance
        {
            get { return (RaceDistance)distance; }
        }

        public bool IsUsable
        {
            get { return trace != null && trace.IsValid && trace.finished && car != null && !string.IsNullOrEmpty(trackId); }
        }

        /// <summary>Empacota a puxada do jogador depois de uma corrida.</summary>
        public static GhostRun FromLane(DragRaceSession session, int lane, string ownerId, string ownerName)
        {
            GhostTrace trace = session.GetGhost(lane);
            if (trace == null || session.Result == null) return null;
            LaneResult result = session.Result.lanes[lane];
            RaceSetup setup = session.Setup;
            return new GhostRun
            {
                id = Guid.NewGuid().ToString("N"),
                ownerId = ownerId,
                ownerName = ownerName,
                trackId = setup.track.id,
                distance = (int)setup.distance,
                category = (int)CategoryRules.Classify(session.Lanes[lane].build),
                car = SaveMapper.ToSaved(session.Lanes[lane].build),
                trace = trace,
                elapsedTime = result.elapsedTime,
                trapSpeedKmh = result.trapSpeedKmh,
                reactionTime = result.reactionTime,
                totalTime = result.totalTime,
                createdAtUtc = DateTime.UtcNow.ToString("o", System.Globalization.CultureInfo.InvariantCulture)
            };
        }

        public CarBuild BuildCar(GameDatabase database)
        {
            return SaveMapper.ToBuild(car, database);
        }
    }

    public static class NetworkRules
    {
        /// <summary>Aumente quando a física ou as regras mudarem a ponto de os tempos antigos não valerem mais.</summary>
        public const int RulesVersion = 1;
    }

    /// <summary>Resposta de uma chamada ao serviço: deu certo com um valor, ou falhou com uma mensagem.</summary>
    public struct NetworkResult<T>
    {
        public bool ok;
        public T value;
        /// <summary>Mensagem em pt-BR para mostrar ao jogador.</summary>
        public string error;

        public static NetworkResult<T> Success(T value)
        {
            return new NetworkResult<T> { ok = true, value = value };
        }

        public static NetworkResult<T> Failure(string error)
        {
            return new NetworkResult<T> { ok = false, error = error };
        }
    }

    public sealed class OnlinePlayer
    {
        public string id;
        public string displayName;
    }

    /// <summary>Um desafio assíncrono: um fantasma para bater.</summary>
    public sealed class GhostChallenge
    {
        public string id;
        public string title;
        public GhostRun ghost;
        /// <summary>É o fantasma do próprio jogador (correr contra o seu melhor tempo).</summary>
        public bool isOwnGhost;
        public bool alreadyBeaten;
    }

    public sealed class ChallengeOutcome
    {
        public bool won;
        /// <summary>Diferença de reação + pista (s). Negativo = você foi mais rápido.</summary>
        public float marginSec;
        public int totalWins;
        public int totalLosses;
    }

    public sealed class LeaderboardEntry
    {
        public int position;
        public string playerName;
        public string carName;
        public float elapsedTime;
        public float trapSpeedKmh;
        public bool isLocalPlayer;
    }

    // ------------------------------------------------------------- tempo real

    public sealed class MatchRequest
    {
        public string trackId;
        public RaceDistance distance;
        public RaceCategory category;
        public SavedCar car;
    }

    public sealed class MatchInfo
    {
        public string matchId;
        public OnlinePlayer opponent;
        public SavedCar opponentCar;
        public string trackId;
        public RaceDistance distance;
        /// <summary>Semente comum: os dois aparelhos sorteiam o mesmo pinheirinho.</summary>
        public int seed;
        /// <summary>0 ou 1: em qual pista o jogador local corre.</summary>
        public int localLane;
    }

    public enum RealtimeMessageType
    {
        /// <summary>Comandos do adversário em um passo da corrida.</summary>
        Input = 0,
        /// <summary>Estado resumido para corrigir diferença entre os aparelhos.</summary>
        Snapshot = 1,
        OpponentLeft = 2,
        MatchEnded = 3
    }

    public struct RealtimeMessage
    {
        public RealtimeMessageType type;
        /// <summary>Passo da corrida (1/120 s) a que a mensagem se refere.</summary>
        public int tick;
        public PlayerCommand command;
        public float positionM;
        public float speedMs;
    }
}
