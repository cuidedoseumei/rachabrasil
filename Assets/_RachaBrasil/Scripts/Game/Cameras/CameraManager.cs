using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    public enum CameraViewMode
    {
        /// <summary>Visão Lateral: os dois carros lado a lado, parallax, pinheirinho e fumaça.</summary>
        Lateral = 0,
        /// <summary>Visão Traseira: pseudo-3D atrás do carro do jogador.</summary>
        Traseira = 1
    }

    /// <summary>
    /// Alterna em tempo real entre as duas câmeras da corrida e mantém as duas cenas sincronizadas
    /// com a <see cref="DragRaceSession"/>.
    ///
    /// As duas vistas existem ao mesmo tempo (cada uma num canto do mundo); trocar de câmera é só
    /// ligar uma e desligar a outra, então a troca é instantânea em qualquer fase da corrida.
    /// Tudo que é comum às duas — giro das rodas, agachamento, paraquedas, fumaça — é calculado
    /// aqui uma vez por quadro (<see cref="LaneVisual"/>).
    /// </summary>
    public sealed class CameraManager : MonoBehaviour
    {
        [SerializeField] private DragRaceManager raceManager;
        [SerializeField] private RaceInput input;
        [SerializeField] private CameraViewMode startMode = CameraViewMode.Lateral;

        private readonly List<LaneVisual> visuals = new List<LaneVisual>();
        private readonly SmokeSystem smoke = new SmokeSystem();
        private DragRaceManager boundManager;
        private DragRaceSession session;

        public CameraViewMode Mode { get; private set; }
        public SideViewRig Side { get; private set; }
        public RearViewRig Rear { get; private set; }

        public event Action<CameraViewMode> ModeChanged;

        /// <summary>Câmera ligada no momento.</summary>
        public Camera ActiveCamera
        {
            get { return Mode == CameraViewMode.Lateral ? Side.Camera : Rear.Camera; }
        }

        public IList<LaneVisual> Visuals
        {
            get { return visuals; }
        }

        private void Awake()
        {
            EnsureRigs();
            Mode = startMode;
            ApplyMode();
        }

        private void EnsureRigs()
        {
            if (Side != null) return;

            var sideObject = new GameObject("Visão Lateral");
            sideObject.transform.SetParent(transform, false);
            Side = sideObject.AddComponent<SideViewRig>();

            // A cena da visão traseira fica longe da lateral, para uma câmera nunca enxergar a outra.
            var rearObject = new GameObject("Visão Traseira");
            rearObject.transform.SetParent(transform, false);
            rearObject.transform.localPosition = new Vector3(0f, 2000f, 0f);
            Rear = rearObject.AddComponent<RearViewRig>();
        }

        private void OnEnable()
        {
            if (raceManager != null) Bind(raceManager, input);
        }

        private void OnDisable()
        {
            Unbind();
        }

        /// <summary>Liga as câmeras a um controlador de corrida (e, opcionalmente, ao botão de trocar câmera).</summary>
        public void Bind(DragRaceManager manager, RaceInput raceInput)
        {
            Unbind();
            EnsureRigs();
            raceManager = manager;
            input = raceInput;
            boundManager = manager;
            if (boundManager == null) return;

            boundManager.RaceStarted += OnRaceStarted;
            boundManager.RaceEventRaised += OnRaceEvent;
            if (boundManager.Session != null) OnRaceStarted(boundManager.Session);
        }

        private void Unbind()
        {
            if (boundManager == null) return;
            boundManager.RaceStarted -= OnRaceStarted;
            boundManager.RaceEventRaised -= OnRaceEvent;
            boundManager = null;
        }

        // =====================================================================
        //  TROCA DE CÂMERA
        // =====================================================================

        public void Toggle()
        {
            SetMode(Mode == CameraViewMode.Lateral ? CameraViewMode.Traseira : CameraViewMode.Lateral);
        }

        public void SetMode(CameraViewMode mode)
        {
            if (Mode == mode) return;
            Mode = mode;
            ApplyMode();
            if (ModeChanged != null) ModeChanged(mode);
        }

        private void ApplyMode()
        {
            Side.Camera.enabled = Mode == CameraViewMode.Lateral;
            Rear.Camera.enabled = Mode == CameraViewMode.Traseira;
        }

        // =====================================================================
        //  CORRIDA
        // =====================================================================

        private void OnRaceStarted(DragRaceSession newSession)
        {
            session = newSession;
            visuals.Clear();
            smoke.Clear();

            for (int i = 0; i < session.Lanes.Length; i++)
            {
                RaceLane lane = session.Lanes[i];
                VehicleSpec spec = lane.spec;
                bool slick = spec.tireType == TireType.Slick;
                var visual = new LaneVisual
                {
                    lane = lane,
                    lateralM = TrackLayout.LaneLateral(i),
                    slick = slick,
                    rearDriven = spec.drivetrain != DrivetrainType.FWD,
                    frontDriven = spec.drivetrain != DrivetrainType.RWD,
                    sideArt = PlaceholderArt.CreateCarSide(lane.build.car, slick),
                    rearArt = PlaceholderArt.CreateCarRear(lane.build.car, spec.tireWidthMm, slick)
                };
                visual.positionM = lane.TrackPositionM;
                visual.lastPositionM = visual.positionM;
                visuals.Add(visual);
            }

            Side.Build(session, visuals);
            Rear.Build(session, visuals);
            ApplyMode();
        }

        private void OnRaceEvent(RaceEvent raceEvent)
        {
            if (raceEvent.lane < 0 || raceEvent.lane >= visuals.Count) return;
            LaneVisual visual = visuals[raceEvent.lane];
            // Carro turbo cospe fogo na troca de marcha.
            if (raceEvent.type == RaceEventType.Shifted && visual.lane.spec.hasTurbo) visual.flame01 = 1f;
        }

        private void LateUpdate()
        {
            if (input != null && input.Frame.toggleCamera) Toggle();
            if (session == null || visuals.Count == 0) return;

            float dt = Time.deltaTime;
            for (int i = 0; i < visuals.Count; i++)
                UpdateVisual(visuals[i], dt);

            smoke.Update(dt);

            if (Mode == CameraViewMode.Lateral) Side.Render(session, visuals, smoke, dt);
            else Rear.Render(session, visuals, smoke, dt);
        }

        private void UpdateVisual(LaneVisual visual, float dt)
        {
            RaceLane lane = visual.lane;
            RunState state = lane.state;
            VehicleSpec spec = lane.spec;

            visual.positionM = boundManager != null ? boundManager.GetVisualPositionM(lane) : lane.TrackPositionM;
            float rolledSpeed = dt > 0f ? (visual.positionM - visual.lastPositionM) / dt : 0f;
            visual.lastPositionM = visual.positionM;
            visual.speedMs = lane.launched ? lane.SpeedMs : Mathf.Max(0f, rolledSpeed);

            // ---- rodas
            float radius = Mathf.Max(0.2f, spec.tireRadiusM);
            float freeSpeed = visual.speedMs;
            float drivenSpeed = freeSpeed;
            if (lane.stage == LaneStage.Burnout) drivenSpeed = lane.burnoutThrottle * 45f;
            else if (lane.launched && state != null && !state.broken) drivenSpeed = Mathf.Max(freeSpeed, state.wheelSpeedMs);
            visual.freeAngleDeg = Mathf.Repeat(visual.freeAngleDeg + freeSpeed / radius * Mathf.Rad2Deg * dt, 360f);
            visual.drivenAngleDeg = Mathf.Repeat(visual.drivenAngleDeg + drivenSpeed / radius * Mathf.Rad2Deg * dt, 360f);

            // ---- carroceria
            float targetPitch = 0f;
            float targetWheelie = 0f;
            float targetShake = 0f;
            if (lane.launched && state != null)
            {
                targetPitch = Mathf.Clamp(state.AccelG * 2.4f, -2.5f, 5f);
                if (state.frontLifting)
                {
                    targetPitch += 5f;
                    targetWheelie = 1f;
                }

                // Motor batendo: a carroceria vibra.
                if (state.symptomLevel >= 2 && !state.broken) targetShake = 0.35f;
            }
            else
            {
                // Parado e acelerando: o carro treme.
                float revs = Mathf.InverseLerp(spec.idleRpm, spec.revLimitRpm, lane.Rpm);
                targetShake = Mathf.Clamp01(revs * 1.3f);
                if (lane.stage == LaneStage.Burnout && lane.burnoutThrottle > 0.25f) targetPitch = 0.8f;
            }

            float blend = 1f - Mathf.Exp(-10f * dt);
            visual.pitchDeg = Mathf.Lerp(visual.pitchDeg, targetPitch, blend);
            visual.wheelie01 = Mathf.Lerp(visual.wheelie01, targetWheelie, blend);
            visual.shake01 = Mathf.Lerp(visual.shake01, targetShake, blend);

            // ---- paraquedas e fogo
            bool chute = state != null && state.parachuteDeployed;
            visual.chuteOpen01 = Mathf.MoveTowards(visual.chuteOpen01, chute ? 1f : 0f, dt / 0.45f);

            visual.flame01 = Mathf.Max(0f, visual.flame01 - dt * 5f);
            if (state != null && state.twoStepActive && UnityEngine.Random.value < 0.35f) visual.flame01 = 1f;

            // ---- fumaça nos pneus de tração
            float intensity = lane.Smoke;
            if (intensity > 0.05f)
            {
                visual.smokeDebt += intensity * 42f * dt;
                while (visual.smokeDebt >= 1f)
                {
                    visual.smokeDebt -= 1f;
                    bool rear = visual.rearDriven && (!visual.frontDriven || UnityEngine.Random.value < 0.5f);
                    float axle = rear ? visual.sideArt.rearAxle.x : visual.sideArt.frontAxle.x;
                    float sideOffset = UnityEngine.Random.value < 0.5f ? -0.7f : 0.7f;
                    smoke.Emit(lane.index, visual.CenterM + axle, visual.lateralM + sideOffset, visual.speedMs, intensity);
                }
            }
            else
            {
                visual.smokeDebt = 0f;
            }

            // ---- fumaça do escape: sintoma de quebra (aviso, crítico) e motor quebrado
            float exhaust = 0f;
            if (state != null && lane.launched)
            {
                if (state.broken) exhaust = 0.9f;
                else if (state.symptomLevel >= 2) exhaust = 0.6f;
                else if (state.symptomLevel >= 1) exhaust = 0.3f;
            }

            if (exhaust > 0f)
            {
                visual.exhaustDebt += exhaust * 18f * dt;
                float tail = Mathf.Min(visual.sideArt.rearAxle.x, visual.sideArt.frontAxle.x) - 0.8f;
                while (visual.exhaustDebt >= 1f)
                {
                    visual.exhaustDebt -= 1f;
                    smoke.Emit(lane.index, visual.CenterM + tail, visual.lateralM + (UnityEngine.Random.value - 0.5f) * 0.4f,
                        visual.speedMs, exhaust);
                }
            }
            else
            {
                visual.exhaustDebt = 0f;
            }
        }
    }
}
