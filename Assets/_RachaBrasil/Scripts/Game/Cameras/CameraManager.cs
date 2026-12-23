using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Mantém a câmera da corrida (visão lateral: os dois carros lado a lado, parallax, pinheirinho
    /// e fumaça) sincronizada com a <see cref="DragRaceSession"/>.
    ///
    /// O que a cena precisa de cada carro — giro das rodas, agachamento, paraquedas, fumaça — é
    /// calculado aqui uma vez por quadro (<see cref="LaneVisual"/>) e desenhado pelo <see cref="SideViewRig"/>.
    /// </summary>
    public sealed class CameraManager : MonoBehaviour
    {
        [SerializeField] private DragRaceManager raceManager;
        [SerializeField] private RaceInput input;

        private readonly List<LaneVisual> visuals = new List<LaneVisual>();
        private readonly SmokeSystem smoke = new SmokeSystem();
        private readonly WreckFx wreck = new WreckFx();
        private DragRaceManager boundManager;
        private DragRaceSession session;

        public SideViewRig Side { get; private set; }

        public IList<LaneVisual> Visuals
        {
            get { return visuals; }
        }

        private void Awake()
        {
            EnsureRig();
        }

        private void EnsureRig()
        {
            if (Side != null) return;

            var sideObject = new GameObject("Visão Lateral");
            sideObject.transform.SetParent(transform, false);
            Side = sideObject.AddComponent<SideViewRig>();
        }

        private void OnEnable()
        {
            if (raceManager != null) Bind(raceManager, input);
        }

        private void OnDisable()
        {
            Unbind();
        }

        /// <summary>Liga a câmera a um controlador de corrida.</summary>
        public void Bind(DragRaceManager manager, RaceInput raceInput)
        {
            Unbind();
            EnsureRig();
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
        //  CORRIDA
        // =====================================================================

        private void OnRaceStarted(DragRaceSession newSession)
        {
            session = newSession;
            visuals.Clear();
            smoke.Clear();
            wreck.Clear();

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
                    rearEngine = lane.build.car.bodyStyle == CarBodyStyle.Besouro,
                    sideArt = PlaceholderArt.CreateCarSide(lane.build.car, slick, lane.build.PaintColor)
                };
                visual.positionM = lane.TrackPositionM;
                visual.lastPositionM = visual.positionM;
                visuals.Add(visual);
            }

            Side.Build(session, visuals);
        }

        private void OnRaceEvent(RaceEvent raceEvent)
        {
            if (raceEvent.lane < 0 || raceEvent.lane >= visuals.Count) return;
            LaneVisual visual = visuals[raceEvent.lane];
            // Carro turbo cospe fogo na troca de marcha.
            if (raceEvent.type == RaceEventType.Shifted && visual.lane.spec.hasTurbo) visual.flame01 = 1f;
            if (raceEvent.type == RaceEventType.Broke && !visual.wrecked) StartWreck(visual, (FailureType)raceEvent.value);
        }

        private void LateUpdate()
        {
            long perf = PerfClock.Now();
            RenderFrame();
            PerfClock.Add(PerfSection.Cameras, perf);
        }

        private void RenderFrame()
        {
            if (session == null || visuals.Count == 0) return;

            float dt = Time.deltaTime;
            for (int i = 0; i < visuals.Count; i++)
                UpdateVisual(visuals[i], dt);

            smoke.Update(dt);
            wreck.Update(dt);
            Side.Render(session, visuals, smoke, wreck, dt);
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
            if (visual.flameHold > 0f)
            {
                visual.flameHold -= dt;
                visual.flame01 = 1f;
            }

            UpdateNitro(visual, lane, dt);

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
            Color exhaustTint = Color.white;
            if (state != null && state.broken && !visual.wrecked) StartWreck(visual, state.failure);
            if (visual.wrecked)
            {
                BreakdownProfile profile = visual.wreck.profile;
                exhaust = profile.exhaustSmoke01 * (0.3f + 0.7f * Mathf.Exp(-visual.wreckSec / 2.5f));
                if (visual.stoppedSec >= 0f) exhaust *= Mathf.Exp(-visual.stoppedSec / 3f);
                exhaustTint = TintOf(profile.exhaustSmoke);
            }
            else if (state != null && lane.launched && state.symptomLevel > 0)
            {
                SymptomSound symptom = BreakdownEffects.Symptom(state.symptomCause);
                exhaust = BreakdownEffects.SymptomExhaustSmoke(symptom, state.symptomLevel);
                exhaustTint = TintOf(symptom.smoke);
            }

            if (exhaust > 0.02f)
            {
                visual.exhaustDebt += exhaust * 18f * dt;
                float tail = Mathf.Min(visual.sideArt.rearAxle.x, visual.sideArt.frontAxle.x) - 0.8f;
                while (visual.exhaustDebt >= 1f)
                {
                    visual.exhaustDebt -= 1f;
                    smoke.Emit(lane.index, visual.CenterM + tail + UnityEngine.Random.Range(-0.15f, 0.15f),
                        visual.lateralM + (UnityEngine.Random.value - 0.5f) * 0.4f, 0.25f,
                        -UnityEngine.Random.Range(0.6f, 2.2f) + visual.speedMs * 0.12f, UnityEngine.Random.Range(0.4f, 1.1f),
                        UnityEngine.Random.Range(0.9f, 1.8f) * (0.7f + 0.5f * exhaust), UnityEngine.Random.Range(0.30f, 0.55f),
                        UnityEngine.Random.Range(0.6f, 1.2f), exhaustTint, 1f);
                }
            }
            else
            {
                visual.exhaustDebt = 0f;
            }

            if (visual.wrecked) UpdateWreck(visual, dt);
        }

        /// <summary>Duração da purga da garrafa (s). O som da purga usa o mesmo momento e a mesma duração.</summary>
        public const float NitroPurgeSec = RachaBrasil.Audio.NitroSoundModel.PurgeSec;

        /// <summary>
        /// Nitro na arte: a purga da garrafa quando o carro com kit chega ao alinhamento (um esguicho só,
        /// rápido e denso, de vapor branco saindo do capô para a frente e para cima, que some logo: não
        /// pode parecer fumaça de carro quebrado) e a chama azul no escape enquanto o nitro está aberto.
        /// </summary>
        private void UpdateNitro(LaneVisual visual, RaceLane lane, float dt)
        {
            visual.nitro01 = Mathf.MoveTowards(visual.nitro01, lane.NitroOpen ? 1f : 0f, dt / 0.10f);

            if (lane.stage == LaneStage.Burnout) visual.purged = false;
            bool atLine = lane.stage == LaneStage.PreStaged || lane.stage == LaneStage.Staged;
            if (lane.HasNitro && atLine && !lane.launched && !visual.purged)
            {
                visual.purged = true;
                visual.purgeSec = NitroPurgeSec;
            }

            if (visual.purgeSec <= 0f)
            {
                visual.purgeDebt = 0f;
                return;
            }

            visual.purgeSec -= dt;
            visual.purgeDebt += 210f * dt;
            float hoodX = visual.CenterM + visual.EngineX;
            while (visual.purgeDebt >= 1f)
            {
                visual.purgeDebt -= 1f;
                // Um bico só. As partículas vivem pouco: o esguicho abre em leque e se desfaz em meio segundo.
                smoke.Emit(lane.index, hoodX + UnityEngine.Random.Range(-0.04f, 0.04f),
                    visual.lateralM, visual.HoodHeightM,
                    UnityEngine.Random.Range(2.5f, 6.5f), UnityEngine.Random.Range(4.5f, 8.5f),
                    UnityEngine.Random.Range(0.26f, 0.46f), UnityEngine.Random.Range(0.12f, 0.20f),
                    UnityEngine.Random.Range(1.8f, 2.8f), Color.white, 3f, 0.9f);
            }
        }

        // =====================================================================
        //  QUEBRA
        // =====================================================================

        private static Color TintOf(SmokeTint tint)
        {
            switch (tint)
            {
                case SmokeTint.White: return new Color(1f, 1f, 1f, 1f);
                case SmokeTint.Blue: return new Color(0.66f, 0.74f, 0.92f, 1f);
                case SmokeTint.Grey: return new Color(0.58f, 0.58f, 0.60f, 1f);
                case SmokeTint.Black: return new Color(0.17f, 0.16f, 0.16f, 1f);
                default: return new Color(0.8f, 0.8f, 0.8f, 1f);
            }
        }

        /// <summary>Onde o fluido pinga, em metros a partir do meio do carro.</summary>
        private static float LeakX(LaneVisual visual, LeakSource source)
        {
            CarSideArt art = visual.sideArt;
            switch (source)
            {
                case LeakSource.Gearbox:
                    if (visual.rearEngine) return art.rearAxle.x + 0.15f;
                    // Tração dianteira: câmbio colado no motor; traseira: logo atrás dele.
                    return visual.EngineX - (visual.rearDriven ? 0.95f : 0.2f);
                case LeakSource.Differential:
                    return visual.rearDriven ? art.rearAxle.x : art.frontAxle.x - 0.1f;
                default:
                    return visual.EngineX;
            }
        }

        /// <summary>
        /// O instante da quebra: sorteia o fogo (a mesma conta do som), dá o tranco na carroceria e
        /// solta peças, faíscas e a bola de fogo pelo escape.
        /// </summary>
        private void StartWreck(LaneVisual visual, FailureType failure)
        {
            RaceLane lane = visual.lane;
            float distance = lane.state != null ? lane.state.failureDistanceM : 0f;
            visual.wrecked = true;
            visual.wreck = BreakdownEffects.Roll(failure, BreakdownEffects.SeedFor(lane.index, distance));
            visual.wreckSec = 0f;
            visual.stoppedSec = -1f;
            BreakdownProfile profile = visual.wreck.profile;

            visual.shake01 = Mathf.Max(visual.shake01, profile.jolt01);
            visual.pitchDeg -= 3f * profile.jolt01;
            if (profile.exhaustFireball) visual.flameHold = failure == FailureType.MotorExplodiu ? 0.7f : 0.35f;

            float baseX = visual.CenterM + (profile.InEngine ? visual.EngineX : LeakX(visual, profile.leakFrom));
            float carSpeed = visual.speedMs;
            for (int i = 0; i < profile.debris; i++)
            {
                bool blast = failure == FailureType.MotorExplodiu;
                wreck.EmitPiece(lane.index, baseX + UnityEngine.Random.Range(-0.3f, 0.3f),
                    visual.lateralM + UnityEngine.Random.Range(-0.6f, 0.6f), UnityEngine.Random.Range(0.15f, 0.5f),
                    carSpeed * UnityEngine.Random.Range(0.45f, 0.8f) + UnityEngine.Random.Range(-3f, 3f),
                    UnityEngine.Random.Range(1.2f, blast ? 6.5f : 3.8f));
            }

            for (int i = 0; i < profile.sparks; i++)
                wreck.EmitSpark(lane.index, baseX + UnityEngine.Random.Range(-0.3f, 0.3f), visual.lateralM + UnityEngine.Random.Range(-0.5f, 0.5f),
                    0.12f, carSpeed * 0.85f + UnityEngine.Random.Range(-5f, 2f), UnityEngine.Random.Range(0.6f, 3.6f));

            if (failure == FailureType.MotorExplodiu)
            {
                // Bola de fogo saindo de baixo do capô e uma nuvem preta.
                float hoodX = visual.CenterM + visual.EngineX;
                for (int i = 0; i < 26; i++)
                    wreck.EmitFlame(lane.index, hoodX + UnityEngine.Random.Range(-0.7f, 0.7f), visual.lateralM + UnityEngine.Random.Range(-0.4f, 0.4f),
                        visual.HoodHeightM * UnityEngine.Random.Range(0.4f, 1f), carSpeed * 0.9f + UnityEngine.Random.Range(-1.5f, 1.5f),
                        UnityEngine.Random.Range(1.5f, 4f), UnityEngine.Random.Range(0.35f, 0.7f), UnityEngine.Random.Range(1.4f, 2.4f));
                for (int i = 0; i < 16; i++)
                    smoke.Emit(lane.index, hoodX + UnityEngine.Random.Range(-0.8f, 0.8f), visual.lateralM + UnityEngine.Random.Range(-0.5f, 0.5f),
                        visual.HoodHeightM + UnityEngine.Random.Range(0f, 0.5f), carSpeed * 0.6f, UnityEngine.Random.Range(1f, 2.5f),
                        UnityEngine.Random.Range(1.6f, 2.6f), UnityEngine.Random.Range(0.6f, 1f), UnityEngine.Random.Range(1f, 1.8f),
                        TintOf(SmokeTint.Black), 1.25f);
            }
        }

        /// <summary>Depois da quebra: fogo, fumaça do cofre, óleo pingando e a poça quando o carro para.</summary>
        private void UpdateWreck(LaneVisual visual, float dt)
        {
            RaceLane lane = visual.lane;
            BreakdownOutcome outcome = visual.wreck;
            BreakdownProfile profile = outcome.profile;
            float speed = visual.speedMs;

            visual.wreckSec += dt;
            if (visual.stoppedSec >= 0f) visual.stoppedSec += dt;
            else if (speed < 0.3f && visual.wreckSec > 0.2f) visual.stoppedSec = 0f;

            float hoodX = visual.CenterM + visual.EngineX;
            float hoodY = visual.HoodHeightM;

            // ---- fogo no cofre
            visual.fire01 = BreakdownEffects.FireLevel(outcome, visual.wreckSec, visual.stoppedSec);
            if (visual.fire01 > 0f)
            {
                visual.char01 = Mathf.Min(1f, visual.char01 + visual.fire01 * dt / 6f);
                visual.flameDebt += visual.fire01 * 40f * dt;
                float bay = visual.BayLengthM;
                while (visual.flameDebt >= 1f)
                {
                    visual.flameDebt -= 1f;
                    // Andando, o vento deita as chamas para trás.
                    wreck.EmitFlame(lane.index, hoodX + UnityEngine.Random.Range(-0.5f, 0.5f) * bay,
                        visual.lateralM + UnityEngine.Random.Range(-0.35f, 0.35f), hoodY - 0.06f,
                        speed * 0.93f + UnityEngine.Random.Range(-0.3f, 0.3f),
                        UnityEngine.Random.Range(0.8f, 1.7f) * (0.7f + 0.3f * visual.fire01),
                        UnityEngine.Random.Range(0.28f, 0.55f), UnityEngine.Random.Range(0.7f, 1.25f) * (0.55f + 0.6f * visual.fire01));
                }
            }
            else
            {
                visual.flameDebt = 0f;
            }

            // ---- fumaça (ou vapor) saindo do cofre
            float hood = BreakdownEffects.HoodSmoke(profile, speed, visual.fire01);
            if (BreakdownEffects.FireOut(outcome, visual.stoppedSec))
                hood = Mathf.Max(hood, 0.6f * Mathf.Exp(-(visual.stoppedSec - BreakdownEffects.FireBurnSec) / 6f));
            if (visual.stoppedSec > 0f && visual.fire01 <= 0f) hood *= 0.45f + 0.55f * Mathf.Exp(-visual.stoppedSec / 8f);
            if (hood > 0.02f)
            {
                Color tint = visual.fire01 > 0.1f ? TintOf(SmokeTint.Black) : TintOf(profile.hoodSmoke == SmokeTint.None ? SmokeTint.Grey : profile.hoodSmoke);
                visual.hoodDebt += hood * 20f * dt;
                while (visual.hoodDebt >= 1f)
                {
                    visual.hoodDebt -= 1f;
                    smoke.Emit(lane.index, hoodX + UnityEngine.Random.Range(-0.45f, 0.45f), visual.lateralM + UnityEngine.Random.Range(-0.3f, 0.3f),
                        hoodY + 0.1f, speed * 0.3f - UnityEngine.Random.Range(0.2f, 0.8f), UnityEngine.Random.Range(0.8f, 1.8f),
                        UnityEngine.Random.Range(1.1f, 2.2f), UnityEngine.Random.Range(0.35f, 0.6f), UnityEngine.Random.Range(0.7f, 1.3f),
                        tint, visual.fire01 > 0.1f ? 1.2f : 1f);
                }
            }
            else
            {
                visual.hoodDebt = 0f;
            }

            // ---- óleo (ou água) pingando: riscos com o carro andando, poça quando para
            float leak = BreakdownEffects.LeakRate(profile, visual.wreckSec);
            float leakX = visual.CenterM + LeakX(visual, profile.leakFrom);
            if (visual.stoppedSec < 0f && leak > 0.01f)
            {
                visual.dropDebt += leak * 45f * dt;
                while (visual.dropDebt >= 1f)
                {
                    visual.dropDebt -= 1f;
                    float smear = 0.08f + Mathf.Min(speed * 0.012f, 0.4f);
                    wreck.EmitStain(leakX + UnityEngine.Random.Range(-0.3f, 0.3f), visual.lateralM + UnityEngine.Random.Range(-0.35f, 0.35f),
                        smear * UnityEngine.Random.Range(0.7f, 1.3f), UnityEngine.Random.Range(0.05f, 0.1f), profile.fluid);
                }
            }

            if (visual.stoppedSec >= 0f)
                wreck.SetPuddle(lane.index, leakX, visual.lateralM, BreakdownEffects.PuddleRadiusM(profile, visual.stoppedSec), profile.fluid);

            // ---- metal arrastando no asfalto (câmbio e semieixo) logo depois de quebrar
            if (profile.sparks > 0 && !profile.InEngine && speed > 3f && visual.wreckSec < 1.5f)
            {
                visual.sparkDebt += 28f * dt;
                while (visual.sparkDebt >= 1f)
                {
                    visual.sparkDebt -= 1f;
                    wreck.EmitSpark(lane.index, leakX, visual.lateralM + UnityEngine.Random.Range(-0.4f, 0.4f), 0.05f,
                        speed * 0.8f - UnityEngine.Random.Range(0f, 4f), UnityEngine.Random.Range(0.3f, 1.8f));
                }
            }
        }
    }
}
