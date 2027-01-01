using System;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// O controlador da corrida na cena. Cria a <see cref="DragRaceSession"/> (onde moram as
    /// regras das 4 fases: burnout, alinhamento/pinheirinho, puxada e frenagem), entrega a ela os
    /// comandos do jogador em passo fixo de 1/120 s e avisa câmeras, HUD e som do que aconteceu.
    ///
    /// Não desenha nada e não lê teclado direto: os comandos vêm de um <see cref="RaceInput"/> e
    /// a imagem é do <see cref="CameraManager"/>.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class DragRaceManager : MonoBehaviour
    {
        [SerializeField] private RaceInput input;

        [Tooltip("Limite de passos de física por quadro (evita travar se o jogo engasgar).")]
        [SerializeField] private int maxStepsPerFrame = 16;

        [Range(0.1f, 2f)]
        [Tooltip("Velocidade do tempo da corrida (1 = normal). Útil para testar em câmera lenta.")]
        public float timeScale = 1f;

        [Header("Pedal antes da largada")]
        [Tooltip("Alinhado, o acelerador sobe aos poucos enquanto o botão fica apertado (fração do pedal por segundo). " +
                 "É o que deixa escolher o giro de largada num botão que só liga e desliga.")]
        [SerializeField] private float stagedPedalUpPerSec = 0.45f;

        [Tooltip("Alinhado, o quanto o pedal volta por segundo quando o botão é solto.")]
        [SerializeField] private float stagedPedalDownPerSec = 0.70f;

        private float accumulator;
        private bool pendingShift;
        private bool pendingLift;
        private bool pendingAdvance;

        public DragRaceSession Session { get; private set; }
        public bool Paused { get; set; }

        /// <summary>
        /// Verdadeiro enquanto <see cref="SkipToResult"/> roda o resto da corrida de uma vez: os
        /// acontecimentos chegam todos no mesmo quadro, e som e efeitos não devem reagir a cada um.
        /// </summary>
        public bool Skipping { get; private set; }

        /// <summary>Posição do acelerador que está indo para o carro, 0..1 (o pedal é progressivo antes da largada).</summary>
        public float Pedal { get; private set; }

        /// <summary>Por que a última corrida não pôde começar (ou nulo).</summary>
        public string LastError { get; private set; }

        public RaceInput Input
        {
            get { return input; }
            set { input = value; }
        }

        public bool IsRacing
        {
            get { return Session != null && !Session.IsFinished; }
        }

        /// <summary>O carro do jogador já parou e a corrida ainda não acabou: dá para pular a espera.</summary>
        public bool CanSkip
        {
            get
            {
                // No x1 ao vivo só dá para pular quando o resultado do outro já chegou.
                return IsRacing && Session.Player.stage == LaneStage.Done &&
                       (!Session.IsLive || Session.Setup.liveOpponent.IsComplete);
            }
        }

        /// <summary>Uma corrida nova foi criada (as câmeras remontam a pista aqui).</summary>
        public event Action<DragRaceSession> RaceStarted;
        public event Action<RacePhase> PhaseChanged;
        public event Action<RaceEvent> RaceEventRaised;
        public event Action<RaceResult> RaceFinished;

        /// <summary>
        /// Começa uma corrida. Devolve falso (com o motivo em <see cref="LastError"/>) se o carro não
        /// pode entrar: categoria errada, peça quebrada, pista sem aquela distância...
        /// </summary>
        public bool StartRace(RaceSetup setup)
        {
            StopRace();
            LastError = null;

            if (setup == null)
            {
                LastError = "Corrida sem configuração.";
                return false;
            }

            string reason;
            if (!setup.Validate(out reason))
            {
                LastError = reason;
                return false;
            }

            Session = new DragRaceSession(setup);
            Session.PhaseChanged += OnPhaseChanged;
            Session.EventRaised += OnEventRaised;
            accumulator = 0f;
            pendingShift = pendingAdvance = pendingLift = false;
            Pedal = 0f;
            Paused = false;

            if (RaceStarted != null) RaceStarted(Session);
            return true;
        }

        public void StopRace()
        {
            if (Session == null) return;
            Session.PhaseChanged -= OnPhaseChanged;
            Session.EventRaised -= OnEventRaised;
            Session = null;
        }

        /// <summary>Roda o resto da corrida de uma vez (o jogador já parou; falta o adversário).</summary>
        public void SkipToResult()
        {
            if (!IsRacing) return;
            Skipping = true;
            try
            {
                Session.RunToEnd();
            }
            finally
            {
                Skipping = false;
            }

            accumulator = 0f;
        }

        /// <summary>O jogador desistiu: a corrida roda até o fim sem ele e conta como derrota.</summary>
        public void GiveUp()
        {
            if (!IsRacing) return;
            Session.GiveUp();
            accumulator = 0f;
        }

        /// <summary>
        /// Pede uma troca de marcha como se o jogador tivesse apertado o botão (vale no próximo passo
        /// da física). O tutorial usa no botão "TROCAR AGORA" do cartão.
        /// </summary>
        public void RequestShift()
        {
            pendingShift = true;
        }

        /// <summary>
        /// Posição do carro para desenhar (m). A física anda em passos de 1/120 s; isto soma o
        /// pedacinho de tempo que ainda não virou passo, para a imagem não dar soquinhos.
        /// </summary>
        public float GetVisualPositionM(RaceLane lane)
        {
            if (lane == null) return 0f;
            float position = lane.TrackPositionM;
            if (IsRacing && !Paused && lane.stage == LaneStage.Running) position += lane.SpeedMs * accumulator;
            return position;
        }

        private void Update()
        {
            if (Session == null || Session.IsFinished || Paused) return;

            RaceInputFrame frame = input != null ? input.Frame : default(RaceInputFrame);
            pendingShift |= frame.shiftUp;
            pendingLift |= frame.liftToSave;
            pendingAdvance |= frame.advance;
            if (frame.skip && CanSkip)
            {
                SkipToResult();
                return;
            }

            float frameTime = Mathf.Min(Time.deltaTime, 0.1f) * timeScale;

            // Alinhado e ainda sem largar, o pedal é progressivo: segurar o acelerador sobe o giro
            // aos poucos, soltar deixa cair. Assim dá para escolher o giro de largada no teclado e
            // no toque. Depois da largada (e no burnout) o pedal responde na hora.
            RaceLane player = Session.Player;
            bool holdingAtLine = !player.launched &&
                                 (player.stage == LaneStage.PreStaged || player.stage == LaneStage.Staged);
            if (holdingAtLine)
            {
                float rate = frame.throttle > Pedal ? stagedPedalUpPerSec : stagedPedalDownPerSec;
                Pedal = Mathf.MoveTowards(Pedal, frame.throttle, rate * frameTime);
            }
            else
            {
                Pedal = player.stage == LaneStage.RollingToLine ? 0f : frame.throttle;
            }

            accumulator += frameTime;
            float dt = PhysicsConstants.FixedDt;
            int steps = 0;
            while (accumulator >= dt && steps < maxStepsPerFrame && !Session.IsFinished)
            {
                var command = new PlayerCommand
                {
                    throttle = Pedal,
                    clutchHeld = frame.brake,
                    twoStep = frame.twoStep,
                    shiftUp = pendingShift,
                    advance = pendingAdvance,
                    liftToSave = pendingLift
                };
                pendingShift = pendingAdvance = pendingLift = false;

                Session.Tick(command);
                accumulator -= dt;
                steps++;
            }

            if (steps >= maxStepsPerFrame) accumulator = 0f;
        }

        private void OnPhaseChanged(RacePhase phase)
        {
            if (PhaseChanged != null) PhaseChanged(phase);
            if (phase == RacePhase.Finished && RaceFinished != null) RaceFinished(Session.Result);
        }

        private void OnEventRaised(RaceEvent raceEvent)
        {
            if (RaceEventRaised != null) RaceEventRaised(raceEvent);
        }

        private void OnDestroy()
        {
            StopRace();
        }
    }
}
