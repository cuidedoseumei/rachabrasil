using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Race;

namespace RachaBrasil.Network
{
    /// <summary>
    /// Contrato do multiplayer. O jogo só fala com esta interface; trocar o serviço local de exemplo
    /// (<see cref="OfflineRaceService"/>) por um servidor de verdade não muda nenhuma tela.
    ///
    /// Todas as chamadas respondem por callback, sempre na thread principal, dentro de
    /// <see cref="Tick"/> ou depois dele (nunca dentro da própria chamada), para a tela poder
    /// mostrar "carregando" do mesmo jeito com serviço local ou remoto.
    ///
    /// PvP ASSÍNCRONO (fantasmas) — pronto para uso:
    ///   1. <see cref="FetchChallenges"/> traz fantasmas de outros pilotos para uma pista/distância.
    ///   2. O jogador corre contra o fantasma (<c>RaceSetup.opponentGhost</c>).
    ///   3. <see cref="SubmitChallengeResult"/> envia a puxada dele; <see cref="UploadGhost"/> publica
    ///      o melhor tempo para os outros enfrentarem.
    ///   O servidor deve conferir: versão das regras, carro válido para a categoria, e tempo coerente
    ///   com a potência do carro (o núcleo é determinístico: dá para refazer a previsão no servidor
    ///   com <c>CarPhysicsCalculator.Evaluate</c> e recusar tempo melhor que o do piloto ideal).
    ///
    /// TEMPO REAL — contrato reservado:
    ///   <see cref="FindMatch"/> pareia; os dois aparelhos criam a mesma <c>DragRaceSession</c> a
    ///   partir de <see cref="MatchInfo.seed"/>; cada um envia seus comandos com <see cref="SendInput"/>
    ///   e recebe os do outro por <see cref="MessageReceived"/>. A corrida de arrancada dura segundos
    ///   e os carros não se tocam, então basta atrasar a pista remota alguns passos; não é preciso
    ///   rollback.
    /// </summary>
    public interface INetworkRaceService
    {
        /// <summary>Nome do serviço para a tela ("Offline (local)", "Servidor Brasil"...).</summary>
        string ServiceName { get; }
        bool IsOnline { get; }
        OnlinePlayer LocalPlayer { get; }

        void SignIn(string displayName, Action<NetworkResult<OnlinePlayer>> done);

        // ---------------------------------------------------------- assíncrono

        void FetchChallenges(string trackId, RaceDistance distance, Action<NetworkResult<List<GhostChallenge>>> done);

        /// <summary>Publica uma puxada do jogador para os outros enfrentarem. Devolve o ID do fantasma.</summary>
        void UploadGhost(GhostRun ghost, Action<NetworkResult<string>> done);

        /// <summary>Informa o resultado de um desafio. <paramref name="myRun"/> pode ser null se o jogador não completou.</summary>
        void SubmitChallengeResult(GhostChallenge challenge, GhostRun myRun, bool won, float marginSec,
            Action<NetworkResult<ChallengeOutcome>> done);

        void FetchLeaderboard(string trackId, RaceDistance distance, Action<NetworkResult<List<LeaderboardEntry>>> done);

        // ----------------------------------------------------------- tempo real

        bool SupportsRealtime { get; }
        void FindMatch(MatchRequest request, Action<NetworkResult<MatchInfo>> done);
        void SendInput(int tick, PlayerCommand command);
        void LeaveMatch();
        event Action<RealtimeMessage> MessageReceived;

        /// <summary>Chame uma vez por quadro: é aqui que as respostas pendentes são entregues.</summary>
        void Tick(float deltaTime);
    }
}
