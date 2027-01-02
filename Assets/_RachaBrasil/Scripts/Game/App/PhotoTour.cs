#if UNITY_EDITOR || RB_TEST_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Network;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Só nos builds de teste: "-rbFotos pasta" na linha de comando abre o jogo, passa pelas telas do
    /// multiplayer, grava uma foto de cada uma e fecha. Serve para conferir o desenho sem ninguém clicar. Usa um
    /// save próprio dentro da pasta (o do jogador não é lido nem gravado) e um adversário de mentira, sem internet.
    /// </summary>
    public sealed class PhotoTour : MonoBehaviour
    {
        private GameApp app;
        private string folder;
        private LiveRoom friend;

        /// <summary>A pasta pedida na linha de comando, ou nulo.</summary>
        public static string Folder
        {
            get
            {
                string[] args = Environment.GetCommandLineArgs();
                int i = Array.IndexOf(args, "-rbFotos");
                return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
            }
        }

        public void Begin(GameApp game, string photos)
        {
            app = game;
            folder = photos;
            Application.runInBackground = true;
            StartCoroutine(Tour());
        }

        private void Update()
        {
            if (friend != null) friend.Tick(Time.unscaledDeltaTime);
        }

        private IEnumerator Tour()
        {
            yield return new WaitForSecondsRealtime(3f);
            app.Push(CarPickScreen.ForOpening(app));
            yield return Photo("1-escolher-sem-carreira");

            app.GoHome();
            app.StartNewCareer("Fotos");
            yield return null;
            AddCar("golzera_quadrado_ap", CarPrep.TurboDeRua);
            AddCar("opalao_4100", CarPrep.Mexido);
            AddCar("chevettao_tubarao", CarPrep.Original);
            AddCar("uninho_bota", CarPrep.Original);
            app.Profile.garage[3].SetCondition(PartSlot.Pistoes, 0f);
            app.Push(CarPickScreen.ForOpening(app));
            yield return Photo("2-escolher-da-carreira");

            app.Replace(new MultiplayerScreen());
            yield return Photo("3-multiplayer");

            var connector = new LoopConnector();
            app.LiveConnector = connector;
            app.Push(new LiveRoomScreen(null));
            yield return Photo("4-codigo");

            connector.Connect();
            friend = new LiveRoom(connector.Friend, false, null, "Amigo", app.Database);
            friend.SetCar(CarBuild.CreateStock(app.Database.GetStandInCar("civiczao_vti"), app.Database));
            yield return Photo("5-sala");

            friend.SetReady(true);
            yield return Photo("6-sala-amigo-pronto");

            app.Push(new CarPickScreen(false));
            yield return Photo("7-trocar-na-sala");
            app.Back();
            yield return null;
            app.CloseLiveRoom();
            app.Back();
            yield return null;

            app.Push(new ChallengesScreen());
            yield return Photo("8-desafios-preparando");
            yield return new WaitForSecondsRealtime(25f);
            yield return Photo("9-desafios");
            Application.Quit();
        }

        private void AddCar(string carId, CarPrep prep)
        {
            CarData car = app.Database.GetStandInCar(carId);
            app.Profile.garage.Add(BuildPresets.Create(app.Database, car, prep));
        }

        private IEnumerator Photo(string name)
        {
            yield return new WaitForSecondsRealtime(1.5f);
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, name + ".png"));
            yield return new WaitForSecondsRealtime(0.5f);
        }

        /// <summary>Uma sala sem internet: os dois lados no mesmo aparelho.</summary>
        private sealed class LoopConnector : ILiveConnector
        {
            private readonly End host = new End();
            public readonly End Friend = new End();

            public LoopConnector()
            {
                host.other = Friend;
                Friend.other = host;
            }

            public string UnavailableReason
            {
                get { return null; }
            }

            public void Connect()
            {
                host.State = Friend.State = LiveLinkState.Connected;
            }

            public void CreateRoom(Action<NetworkResult<LiveInvite>> done)
            {
                done(NetworkResult<LiveInvite>.Success(new LiveInvite { code = "6789BC", link = host }));
            }

            public void JoinRoom(string code, Action<NetworkResult<ILiveLink>> done)
            {
                done(NetworkResult<ILiveLink>.Failure("Só para as fotos."));
            }
        }

        private sealed class End : ILiveLink
        {
            public End other;
            private readonly Queue<byte[]> inbox = new Queue<byte[]>();

            public LiveLinkState State { get; set; }

            public void Tick()
            {
            }

            public void Send(byte[] data, int length)
            {
                var copy = new byte[length];
                Buffer.BlockCopy(data, 0, copy, 0, length);
                other.inbox.Enqueue(copy);
            }

            public byte[] Receive()
            {
                return inbox.Count > 0 ? inbox.Dequeue() : null;
            }

            public void Close()
            {
                State = LiveLinkState.Closed;
            }
        }
    }
}
#endif
