using System;

namespace RachaBrasil.Network
{
    public enum LiveLinkState
    {
        /// <summary>Esperando o outro jogador entrar (ou terminando de conectar).</summary>
        Connecting = 0,
        Connected = 1,
        Closed = 2
    }

    /// <summary>
    /// O cano entre os dois aparelhos: entrega pacotes inteiros, na ordem e sem perder nenhum. Quem
    /// entende o que vai dentro é a <see cref="LiveRoom"/>.
    /// </summary>
    public interface ILiveLink
    {
        LiveLinkState State { get; }
        /// <summary>Chame uma vez por quadro.</summary>
        void Tick();
        /// <summary>Envia um pacote de até <see cref="LiveProtocol.MaxPacketBytes"/>. O vetor é copiado.</summary>
        void Send(byte[] data, int length);
        /// <summary>O próximo pacote recebido, ou nulo.</summary>
        byte[] Receive();
        void Close();
    }

    /// <summary>A sala aberta: o código para passar ao amigo e o cano por onde ele vai chegar.</summary>
    public sealed class LiveInvite
    {
        public string code;
        public ILiveLink link;
    }

    /// <summary>
    /// Quem abre a conexão pela internet. As respostas chegam por callback, na thread principal, com a
    /// mensagem de erro já em pt-BR.
    /// </summary>
    public interface ILiveConnector
    {
        /// <summary>Por que não dá para jogar ao vivo neste jogo montado assim. Nulo = dá.</summary>
        string UnavailableReason { get; }
        void CreateRoom(Action<NetworkResult<LiveInvite>> done);
        void JoinRoom(string code, Action<NetworkResult<ILiveLink>> done);
    }

    /// <summary>Jogo montado sem o serviço de conexão: a aba explica que não está disponível.</summary>
    public sealed class UnavailableLiveConnector : ILiveConnector
    {
        public string UnavailableReason
        {
            get { return "A corrida ao vivo ainda não está ligada nesta versão do jogo."; }
        }

        public void CreateRoom(Action<NetworkResult<LiveInvite>> done)
        {
            done(NetworkResult<LiveInvite>.Failure(UnavailableReason));
        }

        public void JoinRoom(string code, Action<NetworkResult<ILiveLink>> done)
        {
            done(NetworkResult<ILiveLink>.Failure(UnavailableReason));
        }
    }

    /// <summary>O código da sala como o jogador digita: letras e números, sem espaço, em maiúsculas.</summary>
    public static class RoomCode
    {
        public const int MaxLength = 12;
        public const int MinLength = 6;

        public static string Clean(string typed)
        {
            if (string.IsNullOrEmpty(typed)) return "";
            var text = new System.Text.StringBuilder(MaxLength);
            for (int i = 0; i < typed.Length && text.Length < MaxLength; i++)
            {
                char c = char.ToUpperInvariant(typed[i]);
                if ((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9')) text.Append(c);
            }

            return text.ToString();
        }

        public static bool LooksComplete(string code)
        {
            return code != null && code.Length >= MinLength;
        }
    }
}
