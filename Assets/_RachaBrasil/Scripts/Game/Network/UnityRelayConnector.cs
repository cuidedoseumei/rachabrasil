// Só compila com o pacote com.unity.services.multiplayer instalado (define RB_UNITY_RELAY, no asmdef).
#if RB_UNITY_RELAY
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RachaBrasil.Network;
using Unity.Collections;
using Unity.Networking.Transport;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// A internet do x1 ao vivo: o Unity Relay, um servidor da Unity que repassa os pacotes entre os dois
    /// aparelhos (ninguém precisa abrir porta nem saber o endereço do outro). O código da sala é o código
    /// do próprio Relay. A região mais perto, São Paulo para quem está no Brasil, é escolhida pelo serviço.
    ///
    /// Precisa do projeto ligado a uma conta da Unity (Project Settings > Services) com o Relay ativado.
    /// </summary>
    public sealed class UnityRelayConnector : ILiveConnector
    {
#if UNITY_WEBGL
        private const string Protocol = "wss";
#else
        private const string Protocol = "dtls";
#endif

        public string UnavailableReason
        {
            get
            {
                return string.IsNullOrEmpty(Application.cloudProjectId)
                    ? "Falta ligar o projeto à conta da Unity para jogar pela internet (Project Settings > Services)."
                    : null;
            }
        }

        public async void CreateRoom(Action<NetworkResult<LiveInvite>> done)
        {
            NetworkResult<LiveInvite> reply;
            try
            {
                await SignIn();
                Allocation allocation = await RelayService.Instance.CreateAllocationAsync(1);
                string code = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
                var link = new UnityRelayLink(allocation.ToRelayServerData(Protocol), true);
                reply = NetworkResult<LiveInvite>.Success(new LiveInvite { code = code, link = link });
            }
            catch (Exception exception)
            {
                reply = NetworkResult<LiveInvite>.Failure(Describe(exception));
            }

            done(reply);
        }

        public async void JoinRoom(string code, Action<NetworkResult<ILiveLink>> done)
        {
            NetworkResult<ILiveLink> reply;
            try
            {
                await SignIn();
                JoinAllocation allocation = await RelayService.Instance.JoinAllocationAsync(code);
                reply = NetworkResult<ILiveLink>.Success(new UnityRelayLink(allocation.ToRelayServerData(Protocol), false));
            }
            catch (Exception exception)
            {
                reply = NetworkResult<ILiveLink>.Failure(Describe(exception));
            }

            done(reply);
        }

        /// <summary>Entrada anônima: o jogador não cria conta nem senha.</summary>
        private static async Task SignIn()
        {
            if (UnityServices.State != ServicesInitializationState.Initialized) await UnityServices.InitializeAsync();
            if (!AuthenticationService.Instance.IsSignedIn) await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }

        private static string Describe(Exception exception)
        {
            Debug.LogWarning("X1 ao vivo: " + exception);
            var relay = exception as RelayServiceException;
            if (relay != null)
            {
                switch (relay.Reason)
                {
                    case RelayExceptionReason.JoinCodeNotFound:
                    case RelayExceptionReason.AllocationNotFound:
                    case RelayExceptionReason.EntityNotFound:
                    case RelayExceptionReason.InvalidRequest:
                        return "Não achei essa sala. Confira o código; se ela já fechou, peça um novo.";
                    case RelayExceptionReason.RateLimited:
                        return "Muitas tentativas seguidas. Espere um minuto e tente de novo.";
                    case RelayExceptionReason.InactiveProject:
                        return "O Relay não está ativado na conta da Unity deste jogo.";
                }
            }

            return Application.internetReachability == NetworkReachability.NotReachable
                ? "Sem internet. Confira a conexão e tente de novo."
                : "Não deu para falar com o servidor. Tente de novo daqui a pouco.";
        }
    }

    /// <summary>O cano de verdade entre os dois aparelhos, pelo Relay, com entrega garantida e em ordem.</summary>
    internal sealed class UnityRelayLink : ILiveLink
    {
        private readonly bool isHost;
        private readonly NetworkPipeline pipeline;
        private readonly Queue<byte[]> inbox = new Queue<byte[]>();
        /// <summary>O que ainda não coube na janela de envio do transporte; sai nos próximos quadros, na ordem.</summary>
        private readonly Queue<byte[]> outbox = new Queue<byte[]>();
        private NetworkDriver driver;
        private NetworkConnection connection;

        public LiveLinkState State { get; private set; }

        public UnityRelayLink(RelayServerData server, bool isHost)
        {
            this.isHost = isHost;
            var settings = new NetworkSettings();
            settings.WithRelayParameters(ref server);
#if UNITY_WEBGL
            driver = NetworkDriver.Create(new WebSocketNetworkInterface(), settings);
#else
            driver = NetworkDriver.Create(settings);
#endif
            pipeline = driver.CreatePipeline(typeof(ReliableSequencedPipelineStage));
            State = LiveLinkState.Connecting;

            bool ok = driver.Bind(NetworkEndpoint.AnyIpv4) == 0;
            if (ok && isHost) ok = driver.Listen() == 0;
            if (ok && !isHost)
            {
                connection = driver.Connect(server.Endpoint);
                ok = connection.IsCreated;
            }

            if (ok) return;
            Dispose();
            throw new InvalidOperationException("O transporte não abriu a conexão com o Relay.");
        }

        public void Tick()
        {
            if (State == LiveLinkState.Closed) return;
            driver.ScheduleUpdate().Complete();

            if (isHost && !connection.IsCreated)
            {
                connection = driver.Accept();
                if (connection.IsCreated) State = LiveLinkState.Connected;
            }

            if (connection.IsCreated)
            {
                DataStreamReader reader;
                NetworkEvent.Type type;
                while ((type = driver.PopEventForConnection(connection, out reader)) != NetworkEvent.Type.Empty)
                {
                    if (type == NetworkEvent.Type.Connect)
                    {
                        State = LiveLinkState.Connected;
                    }
                    else if (type == NetworkEvent.Type.Data)
                    {
                        using (var data = new NativeArray<byte>(reader.Length, Allocator.Temp))
                        {
                            reader.ReadBytes(data);
                            inbox.Enqueue(data.ToArray());
                        }
                    }
                    else if (type == NetworkEvent.Type.Disconnect)
                    {
                        Dispose();
                        return;
                    }
                }
            }

            // O Relay esquece a sala de quem ficou muito tempo sem dar notícia (jogo em segundo plano no celular).
            if (driver.GetRelayConnectionStatus() == RelayConnectionStatus.AllocationInvalid)
            {
                Dispose();
                return;
            }

            Flush();
        }

        public void Send(byte[] data, int length)
        {
            if (State != LiveLinkState.Connected) return;
            var copy = new byte[length];
            Buffer.BlockCopy(data, 0, copy, 0, length);
            outbox.Enqueue(copy);
            Flush();
        }

        private void Flush()
        {
            while (State == LiveLinkState.Connected && outbox.Count > 0)
            {
                byte[] packet = outbox.Peek();
                DataStreamWriter writer;
                if (driver.BeginSend(pipeline, connection, out writer, packet.Length) != 0) return;
                using (var data = new NativeArray<byte>(packet, Allocator.Temp)) writer.WriteBytes(data);
                if (driver.EndSend(writer) < 0) return; // janela cheia: tenta de novo no próximo quadro
                outbox.Dequeue();
            }
        }

        public byte[] Receive()
        {
            return inbox.Count > 0 ? inbox.Dequeue() : null;
        }

        public void Close()
        {
            if (State == LiveLinkState.Closed) return;
            if (connection.IsCreated)
            {
                // A despedida que acabou de entrar na fila sai antes do aviso de desconexão.
                Flush();
                driver.ScheduleUpdate().Complete();
                driver.Disconnect(connection);
                driver.ScheduleUpdate().Complete();
            }

            Dispose();
        }

        private void Dispose()
        {
            State = LiveLinkState.Closed;
            if (driver.IsCreated) driver.Dispose();
            driver = default(NetworkDriver);
        }
    }
}
#endif
