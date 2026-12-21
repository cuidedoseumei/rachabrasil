using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.Race
{
    /// <summary>Onde o jogador está no tutorial da primeira corrida.</summary>
    public enum TutorialStep
    {
        /// <summary>Pausa: a apresentação ("Ei corredor...").</summary>
        Intro = 0,
        /// <summary>Pausa: como fazer o burnout.</summary>
        BurnoutTips = 1,
        /// <summary>Esquentando o pneu até a Zona Ideal e indo alinhar.</summary>
        Burnout = 2,
        /// <summary>O carro rola sozinho até o Pre-Stage.</summary>
        Rolling = 3,
        /// <summary>Pausa: segurar o freio, subir o giro e soltar no verde.</summary>
        StagingTips = 4,
        /// <summary>Segurando o freio até entrar no Stage.</summary>
        Staging = 5,
        /// <summary>Alinhado, esperando o verde para soltar o freio.</summary>
        Launch = 6,
        /// <summary>Largou: o acelerador vai sozinho, esperando a primeira luz de troca.</summary>
        Run = 7,
        /// <summary>Pausa: a luz de troca acendeu pela primeira vez.</summary>
        ShiftTips = 8,
        /// <summary>Trocando as marchas a cada luz até a chegada.</summary>
        Shifting = 9,
        /// <summary>Passou a linha: freio (e paraquedas) automáticos.</summary>
        Braking = 10,
        /// <summary>A corrida terminou.</summary>
        Done = 11
    }

    /// <summary>
    /// O tutorial de uma corrida só, para quem vai começar a carreira: acompanha a corrida e diz em
    /// que passo o jogador está. Nos passos de dica (<see cref="WantsPause"/>) a corrida fica parada
    /// até o jogador continuar; nos outros ela corre e a tela só mostra o que fazer.
    ///
    /// Só regra: o desenho (cartões, luzes em volta dos botões) é da tela da corrida.
    /// </summary>
    public sealed class RaceTutorial
    {
        public const string TrackId = "velopark";
        public const string PlayerCarId = "fusqueta_1600";
        public const string RivalCarId = "chevettao_tubarao";
        /// <summary>Piloto novato: dá para ganhar na primeira tentativa.</summary>
        public const float RivalSkill = 0.15f;

        /// <summary>Corrida de novo: as dicas que param a corrida já foram lidas e não voltam.</summary>
        private bool repeat;

        public TutorialStep Step { get; private set; }

        public RaceTutorial()
        {
            Step = TutorialStep.Intro;
        }

        /// <summary>A corrida fica parada enquanto o jogador lê este passo.</summary>
        public bool WantsPause
        {
            get
            {
                return Step == TutorialStep.Intro || Step == TutorialStep.BurnoutTips || Step == TutorialStep.StagingTips ||
                       Step == TutorialStep.ShiftTips;
            }
        }

        /// <summary>O jogador leu a dica (botão do cartão): a corrida segue.</summary>
        public void Continue()
        {
            switch (Step)
            {
                case TutorialStep.Intro:
                    Step = TutorialStep.BurnoutTips;
                    break;
                case TutorialStep.BurnoutTips:
                    Step = TutorialStep.Burnout;
                    break;
                case TutorialStep.StagingTips:
                    Step = TutorialStep.Staging;
                    break;
                case TutorialStep.ShiftTips:
                    Step = TutorialStep.Shifting;
                    break;
            }
        }

        /// <summary>Correr de novo: sem a apresentação nem as pausas, só as instruções de cada fase.</summary>
        public void Restart()
        {
            repeat = true;
            Step = TutorialStep.Burnout;
        }

        /// <summary>Acompanha a corrida (chame a cada quadro). Nos passos de pausa não muda nada.</summary>
        public void Observe(DragRaceSession session)
        {
            if (session == null || WantsPause) return;
            if (session.IsFinished)
            {
                Step = TutorialStep.Done;
                return;
            }

            RaceLane player = session.Player;
            // Uma volta só pode passar por vários passos (o carro andou mais de um passo num quadro).
            for (int guard = 0; guard < 8; guard++)
            {
                TutorialStep before = Step;
                Advance(session, player);
                if (Step == before || WantsPause) return;
            }
        }

        private void Advance(DragRaceSession session, RaceLane player)
        {
            bool stopped = player.stage == LaneStage.Done || player.neverLaunched || player.redLight;
            switch (Step)
            {
                case TutorialStep.Burnout:
                    if (player.stage != LaneStage.Burnout) Step = TutorialStep.Rolling;
                    break;

                case TutorialStep.Rolling:
                    if (player.stage == LaneStage.RollingToLine) break;
                    Step = repeat ? TutorialStep.Staging : TutorialStep.StagingTips;
                    break;

                case TutorialStep.Staging:
                    if (player.stage == LaneStage.Staged || player.launched || stopped) Step = TutorialStep.Launch;
                    break;

                case TutorialStep.Launch:
                    if (player.redLight || player.neverLaunched) Step = TutorialStep.Braking;
                    else if (player.launched) Step = TutorialStep.Run;
                    break;

                case TutorialStep.Run:
                    if (PastTheLine(session, player)) Step = TutorialStep.Braking;
                    else if (player.Gear > 1 || session.Setup.autoShift) Step = TutorialStep.Shifting;
                    else if (player.ShiftLight) Step = repeat ? TutorialStep.Shifting : TutorialStep.ShiftTips;
                    break;

                case TutorialStep.Shifting:
                    if (PastTheLine(session, player)) Step = TutorialStep.Braking;
                    break;
            }
        }

        private static bool PastTheLine(DragRaceSession session, RaceLane player)
        {
            return session.Phase == RacePhase.Shutdown || player.stage == LaneStage.Done ||
                   (player.state != null && (player.state.finished || player.state.broken)) || player.gaveUp;
        }

        /// <summary>
        /// A corrida do tutorial: Fusqueta original contra um Chevettão original com piloto novato, no
        /// Velopark, 201 m, pinheirinho completo e câmbio manual. Não gasta nada e não guarda fantasma.
        /// </summary>
        public static RaceSetup CreateSetup(GameDatabase database, int seed)
        {
            TrackData track = database.GetTrack(TrackId);
            if (track == null || track.isNoPrep || !track.Supports(RaceDistance.M201))
                track = FirstOfficialTrack(database);

            CarBuild player = CarBuild.CreateStock(database.GetAvailableCar(PlayerCarId), database);
            CarBuild rival = BuildPresets.Create(database, database.GetAvailableCar(RivalCarId), CarPrep.Original,
                EventClass.Aspirado, track);

            RaceSetup setup = RaceSetup.Create(track, RaceDistance.M201, player, rival, DriverProfile.FromSkill(RivalSkill), seed);
            setup.mode = GameMode.CorridaRapida;
            setup.playerName = "Você";
            setup.opponentName = "Novato";
            setup.treeMode = TreeMode.Completo;
            setup.autoShift = false;
            setup.recordGhost = false;
            return setup;
        }

        private static TrackData FirstOfficialTrack(GameDatabase database)
        {
            for (int i = 0; i < database.tracks.Count; i++)
            {
                TrackData candidate = database.tracks[i];
                if (!candidate.isNoPrep && candidate.Supports(RaceDistance.M201)) return candidate;
            }

            return database.tracks[0];
        }
    }
}
