using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Painel provisório da corrida, desenhado com IMGUI: pinheirinho, barra de temperatura do
    /// burnout com a Zona Ideal, conta-giros redondo com shift light (<see cref="TachometerArt"/>), marcha, velocidade, pressão
    /// de turbo, instruções de cada fase, avisos da frenagem automática e o resultado.
    ///
    /// Este HUD só desenha — os botões de toque são lidos pelo <see cref="RaceInput"/>. No jogo
    /// completo os menus em volta da corrida (pausa, continuar, de novo) são da <see cref="RaceScreen"/>;
    /// na cena de demonstração valem os atalhos do <see cref="RaceDemoBootstrap"/>.
    /// </summary>
    public sealed class RaceHud : MonoBehaviour
    {
        private static float VirtualHeight
        {
            get { return UiScale.Height; }
        }

        [SerializeField] private DragRaceManager raceManager;
        [SerializeField] private RaceInput input;

        /// <summary>Texto de rodapé do painel de resultado (atalhos da cena de demonstração).</summary>
        [HideInInspector] public string resultHint = "[R] De novo";
        /// <summary>Mensagem grande no meio da tela quando não há corrida (ex.: carro fora da categoria).</summary>
        [HideInInspector] public string idleMessage;
        /// <summary>Linha de atalhos no pé da tela durante a corrida.</summary>
        [HideInInspector] public string footerHint;
        /// <summary>Botões de toque da cena de demonstração no painel de resultado (de novo, trocar carro/pista).</summary>
        [HideInInspector] public bool demoControls = true;
        /// <summary>Mostrar a dica do giro ideal de largada.</summary>
        [HideInInspector] public bool showLaunchHint = true;
        /// <summary>Animações de resposta (pulo da marcha, clarões, resultado). Sem ele o painel fica parado.</summary>
        [HideInInspector] public GameFeel feel;

        private GUIStyle labelStyle;
        private Texture2D pixel;
        private float virtualWidth;
        private Rect safeGui;
        private float safeLeft;
        private float safeRight;
        private string toast;
        private float toastUntil;
        private Color toastColor = Color.white;
        private DragRaceManager boundManager;
        private float launchHintRpm;
        private float needleRpm;
        private float needleTime;

        private const float DialRadius = 98f;
        private const float SidePanelWidth = 176f;

        public void Bind(DragRaceManager manager, RaceInput raceInput)
        {
            Unbind();
            raceManager = manager;
            input = raceInput;
            boundManager = manager;
            if (boundManager != null) boundManager.RaceEventRaised += OnRaceEvent;
        }

        private void OnEnable()
        {
            if (raceManager != null && boundManager == null) Bind(raceManager, input);
        }

        private void OnDisable()
        {
            Unbind();
        }

        private void Unbind()
        {
            if (boundManager != null) boundManager.RaceEventRaised -= OnRaceEvent;
            boundManager = null;
        }

        private void OnRaceEvent(RaceEvent raceEvent)
        {
            DragRaceSession session = raceManager != null ? raceManager.Session : null;
            if (session == null) return;
            bool mine = raceEvent.lane == 0;

            if (mine && raceEvent.type == RaceEventType.BurnoutEnded)
            {
                // Giro ideal de largada com o pneu na temperatura em que saiu do burnout
                // (pé embaixo depois de soltar, que é como se pilota no teclado).
                RaceLane player = session.Player;
                bool twoStep = player.spec.hasTwoStep && (input == null || input.TwoStepOn);
                launchHintRpm = twoStep || !showLaunchHint
                    ? 0f
                    : CarPhysicsCalculator.FindBestLaunchRpm(player.spec, DriverProfile.Ideal(), player.tireTemp01);
            }

            switch (raceEvent.type)
            {
                case RaceEventType.RedLight:
                    if (session.RedLightDisqualifies)
                        Toast(mine ? "QUEIMOU A LARGADA!" : "O ADVERSÁRIO QUEIMOU!", mine ? Color.red : Color.green, 2.5f);
                    else if (mine)
                        Toast("Saiu antes da lanterna — vale o acordo da puxada", Color.yellow, 2.5f);
                    break;
                case RaceEventType.Launched:
                    if (mine && !session.Player.redLight)
                        Toast("Reação " + Seconds(session.Player.reactionTime, 3) + " s", Color.white, 1.6f);
                    break;
                case RaceEventType.Symptom:
                {
                    string label = raceEvent.SymptomCause.SymptomLabel(raceEvent.SymptomLevel);
                    if (mine && raceEvent.SymptomLevel >= 2)
                        Toast(label.ToUpperInvariant() + " FREIO = tirar o pé", Color.red, 2.2f);
                    else if (mine)
                        Toast(label + " — FREIO tira o pé e salva o motor", new Color(1f, 0.6f, 0.15f), 2.2f);
                    else if (raceEvent.SymptomLevel >= 2)
                        Toast("O carro do adversário está soltando fumaça!", Color.yellow, 1.8f);
                    break;
                }
                case RaceEventType.LaunchBoostOverSafe:
                    if (mine)
                        Toast("PRESSÃO ACIMA DA SEGURA DO MIOLO (" + Seconds(session.Player.spec.safeBoostBar, 2) + " bar)",
                            new Color(1f, 0.6f, 0.15f), 3f);
                    break;
                case RaceEventType.LiftedToSave:
                    if (mine) Toast("Tirou o pé: carro salvo, puxada perdida", Color.white, 2.5f);
                    break;
                case RaceEventType.Broke:
                    if (mine) Toast("QUEBROU: " + ((FailureType)raceEvent.value).ToLabel(), Color.red, 3f);
                    else Toast("O adversário quebrou!", Color.green, 2.5f);
                    break;
                case RaceEventType.Overran:
                    if (mine) Toast("PASSOU DA ÁREA DE ESCAPE!", Color.red, 3f);
                    break;
                case RaceEventType.ParachuteOpened:
                    if (mine) Toast("Paraquedas aberto", Color.white, 1.5f);
                    break;
            }
        }

        /// <summary>
        /// Ainda no alinhamento, com a turbina acima da pressão segura do miolo: lembra que a junta corre
        /// risco já na largada (onde mal dá tempo de tirar o pé) e como aliviar.
        /// </summary>
        private void DrawLaunchBoostWarning(DragRaceSession session)
        {
            RaceLane player = session.Player;
            if (player.launched || !player.BoostOverSafe) return;
            if (player.stage != LaneStage.PreStaged && player.stage != LaneStage.Staged) return;

            bool touch = input != null && input.TouchUiVisible;
            bool twoStepOn = player.spec.hasTwoStep && (input == null || input.TwoStepOn);
            string how = twoStepOn
                ? (touch ? "o botão 2-STEP desliga o two-step" : "[T] desliga o two-step")
                : "alivie o acelerador";
            Text(new Rect(0f, 284f, virtualWidth, 28f),
                "Pressão de largada " + Seconds(player.BoostBar, 2) + " bar: risco de queimar a junta já na largada · " + how,
                20, new Color(1f, 0.6f, 0.15f), TextAnchor.MiddleCenter);
        }

        private void Toast(string text, Color color, float seconds)
        {
            toast = text;
            toastColor = color;
            toastUntil = Time.unscaledTime + seconds;
        }

        // =====================================================================
        //  DESENHO
        // =====================================================================

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            EnsureStyles();

            float scale = Mathf.Max(0.01f, Screen.height / VirtualHeight);
            virtualWidth = Screen.width / scale;
            // Área segura (entalhe, cantos arredondados): empurra os painéis das pontas e os botões.
            Rect safe = RaceTouchLayout.SafeArea();
            safeGui = new Rect(safe.x / scale, (Screen.height - safe.yMax) / scale, safe.width / scale, safe.height / scale);
            safeLeft = Mathf.Max(0f, safeGui.x);
            safeRight = Mathf.Max(0f, virtualWidth - safeGui.xMax);
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));

            DragRaceSession session = raceManager != null ? raceManager.Session : null;
            if (session == null)
            {
                if (!string.IsNullOrEmpty(idleMessage))
                {
                    Box(new Rect(virtualWidth * 0.5f - 420f, 250f, 840f, 190f), new Color(0f, 0f, 0f, 0.78f));
                    Text(new Rect(virtualWidth * 0.5f - 400f, 262f, 800f, 110f), idleMessage, 24, Color.white, TextAnchor.MiddleCenter);
                    Text(new Rect(virtualWidth * 0.5f - 400f, 380f, 800f, 50f), resultHint, 16, new Color(0.8f, 0.8f, 0.8f), TextAnchor.MiddleCenter);
                }
            }
            else
            {
                // Na interface ampliada o painel de resultado ocupa a tela de cima a baixo.
                if (!session.IsFinished || !UiScale.Large)
                {
                    DrawHeader(session);
                    DrawProgress(session);
                }

                if (session.IsFinished)
                {
                    DrawResult(session);
                }
                else
                {
                    DrawTree(session);
                    DrawInstruction(session);
                    DrawDashboardScaled(session);
                    DrawTireBar(session);
                    DrawHealthBar(session);
                    DrawLaunchBoostWarning(session);
                    DrawShutdown(session);
                    DrawTouchButtons(session);
                    if (!string.IsNullOrEmpty(footerHint) && (input == null || !input.TouchUiVisible))
                        Text(new Rect(0f, VirtualHeight - 24f, virtualWidth, 22f), footerHint, 13,
                            new Color(1f, 1f, 1f, 0.6f), TextAnchor.MiddleCenter);
                }

                if (toast != null && Time.unscaledTime < toastUntil)
                    Text(new Rect(0f, 232f, virtualWidth, 50f), toast, 34, toastColor, TextAnchor.MiddleCenter);

                Color flash = feel != null ? feel.Flash : Color.clear;
                if (flash.a > 0f) Box(new Rect(0f, 0f, virtualWidth, VirtualHeight), flash);
            }

            GUI.matrix = previous;
        }

        private void DrawHeader(DragRaceSession session)
        {
            RaceSetup setup = session.Setup;
            string category = setup.classLabel ?? (setup.track.enforcesCategories ? setup.category.ToLabel() : "No Prep — categoria livre");
            Box(new Rect(safeLeft + 12f, 10f, 330f, 62f), new Color(0f, 0f, 0f, 0.55f));
            Text(new Rect(safeLeft + 22f, 12f, 320f, 26f), setup.track.displayName + " · " + setup.distance.ToLabel(), 18, Color.white, TextAnchor.MiddleLeft);
            Text(new Rect(safeLeft + 22f, 38f, 320f, 20f), category, 13, new Color(0.85f, 0.85f, 0.85f), TextAnchor.MiddleLeft);
            Text(new Rect(safeLeft + 22f, 54f, 320f, 16f), setup.playerBuild.car.displayName +
                (setup.IsSolo ? "  (solo)" : "  ×  " + setup.opponentBuild.car.displayName), 12, new Color(0.75f, 0.85f, 1f), TextAnchor.MiddleLeft);
        }

        /// <summary>Tira no alto com a posição dos dois carros até a linha de chegada.</summary>
        private void DrawProgress(DragRaceSession session)
        {
            float width = UiScale.Pick(500f, 420f);
            float x0 = TopCenterX(width * 0.5f + 8f) - width * 0.5f;
            const float y = 16f;
            Box(new Rect(x0 - 8f, y - 6f, width + 16f, 24f), new Color(0f, 0f, 0f, 0.55f));
            Box(new Rect(x0, y + 5f, width, 2f), new Color(1f, 1f, 1f, 0.5f));
            Box(new Rect(x0 + width - 3f, y - 2f, 3f, 16f), Color.white);

            for (int i = session.Lanes.Length - 1; i >= 0; i--)
            {
                RaceLane lane = session.Lanes[i];
                float t = Mathf.Clamp01(lane.TrackPositionM / session.RaceDistanceM);
                Color color = i == 0 ? new Color(0.25f, 0.7f, 1f) : new Color(1f, 0.35f, 0.3f);
                Box(new Rect(x0 + t * (width - 10f), y + (i == 0 ? 6f : -2f), 10f, 8f), color);
            }
        }

        private void DrawTree(DragRaceSession session)
        {
            bool show = session.Phase == RacePhase.Staging || session.Phase == RacePhase.Tree ||
                        (session.Phase == RacePhase.Running && session.PhaseClock < 1.2f);
            if (!show) return;

            // Fica no canto superior direito, fora do caminho dos carros.
            ChristmasTree tree = session.Tree;
            float cx = virtualWidth - safeRight - 74f;
            const float top = 112f;

            if (tree.Mode == TreeMode.Lanterna)
            {
                Box(new Rect(cx - 60f, top, 120f, 96f), new Color(0f, 0f, 0f, 0.72f));
                Bulb(cx, top + 40f, 26f, tree.Green ? new Color(1f, 1f, 0.75f) : new Color(0.18f, 0.18f, 0.2f));
                Text(new Rect(cx - 60f, top + 70f, 120f, 22f), tree.Green ? "VAI!" : "LANTERNA", 15, Color.white, TextAnchor.MiddleCenter);
                return;
            }

            Box(new Rect(cx - 52f, top, 104f, 148f), new Color(0f, 0f, 0f, 0.78f));
            var off = new Color(0.18f, 0.18f, 0.2f);
            var beam = new Color(1f, 0.9f, 0.45f);
            var amber = new Color(1f, 0.66f, 0.08f);
            for (int i = 0; i < 2; i++)
            {
                float x = cx + (i == 0 ? -22f : 22f);
                Bulb(x, top + 22f, 6f, tree.PreStage[i] ? beam : off);
                Bulb(x, top + 38f, 6f, tree.Stage[i] ? beam : off);
                Bulb(x, top + 58f, 9f, tree.Amber1 ? amber : off);
                Bulb(x, top + 79f, 9f, tree.Amber2 ? amber : off);
                Bulb(x, top + 100f, 9f, tree.Amber3 ? amber : off);
                Bulb(x, top + 121f, 9f, tree.Green && !tree.Red[i] ? new Color(0.25f, 1f, 0.35f) : off);
                Bulb(x, top + 139f, 6f, tree.Red[i] ? new Color(1f, 0.2f, 0.16f) : off);
            }

            Text(new Rect(cx - 52f, top + 1f, 52f, 14f), "VOCÊ", 10, Color.white, TextAnchor.MiddleCenter);
            if (!session.Setup.IsSolo)
                Text(new Rect(cx, top + 1f, 52f, 14f), "ADV", 10, Color.white, TextAnchor.MiddleCenter);
        }

        private void DrawInstruction(DragRaceSession session)
        {
            RaceLane player = session.Player;
            string title;
            string line;
            bool touch = input != null && input.TouchUiVisible;

            switch (session.Phase)
            {
                case RacePhase.Burnout:
                    title = "FASE 1 · BURNOUT";
                    line = touch
                        ? "Segure o ACELERADOR até a Zona Ideal e toque em ALINHAR"
                        : "Segure [W] até a Zona Ideal e aperte [ENTER] para alinhar";
                    break;
                case RacePhase.Staging:
                    title = "FASE 2 · ALINHAMENTO";
                    if (player.stage == LaneStage.RollingToLine) line = "Indo para a linha de largada...";
                    else if (player.stage == LaneStage.PreStaged)
                        line = touch ? "PRE-STAGE: segure o FREIO para entrar no Stage" : "PRE-STAGE: segure [ESPAÇO] para entrar no Stage";
                    else if (player.spec.hasTwoStep && (input == null || input.TwoStepOn))
                        line = "Alinhado! O 2-step segura " + Mathf.RoundToInt(player.spec.twoStepRpm) + " rpm sozinho";
                    else if (launchHintRpm > 0f)
                        line = "Alinhado! Suba o giro para perto de " + Mathf.RoundToInt(launchHintRpm / 100f) * 100 + " rpm";
                    else line = session.Setup.IsSolo ? "Alinhado! Segure firme..." : "Alinhado! Esperando o adversário...";
                    break;
                case RacePhase.Tree:
                    title = session.Tree.Mode == TreeMode.Lanterna ? "FASE 2 · LANTERNA" : "FASE 2 · PINHEIRINHO";
                    if (player.spec.hasTwoStep && (input == null || input.TwoStepOn))
                        line = touch
                            ? "O 2-step segura o giro: SOLTE o FREIO no verde!"
                            : "O 2-step segura o giro: SOLTE o [ESPAÇO] no verde!";
                    else
                        line = touch
                            ? "Segure FREIO + ACELERADOR e SOLTE o freio no verde!"
                            : "Suba o giro com [W], segurando [ESPAÇO] — SOLTE o espaço no verde!";
                    break;
                case RacePhase.Running:
                    title = "FASE 3 · PUXADA";
                    line = session.Setup.autoShift
                        ? "Acelerador a 100% e câmbio automático"
                        : (touch ? "Acelerador a 100%: troque de marcha quando a luz acender"
                                 : "Acelerador a 100%: troque de marcha com [E] quando a luz acender");
                    break;
                default:
                    title = "FASE 4 · FRENAGEM";
                    line = player.stage == LaneStage.Done
                        ? (touch ? "Aguardando o adversário... toque em PULAR" : "Aguardando o adversário... [ENTER] pula")
                        : (player.spec.hasParachute ? "Freio e paraquedas automáticos" : "Freio automático");
                    break;
            }

            // Na interface ampliada a instrução quebra em duas linhas numa caixa mais estreita.
            float boxWidth = UiScale.Pick(580f, 436f);
            float boxHeight = UiScale.Pick(54f, 72f);
            float x = TopCenterX(boxWidth * 0.5f) - boxWidth * 0.5f;
            const float y = 40f;
            Box(new Rect(x, y, boxWidth, boxHeight), new Color(0f, 0f, 0f, 0.5f));
            Text(new Rect(x, y + 2f, boxWidth, 24f), title, 17, new Color(1f, 0.85f, 0.3f), TextAnchor.MiddleCenter);
            Text(new Rect(x + 8f, y + 26f, boxWidth - 16f, boxHeight - 30f), line, 15, Color.white, TextAnchor.MiddleCenter);
        }

        /// <summary>
        /// Na interface ampliada o conta-giros cresceria junto e taparia o carro: ele é desenhado
        /// reduzido (em torno do pé da tela), ficando só um pouco maior do que no computador.
        /// </summary>
        private void DrawDashboardScaled(DragRaceSession session)
        {
            if (!UiScale.Large)
            {
                DrawDashboard(session);
                return;
            }

            const float shrink = 0.84f;
            Matrix4x4 saved = GUI.matrix;
            var pivot = new Vector3(virtualWidth * 0.5f, VirtualHeight, 0f);
            GUI.matrix = saved * Matrix4x4.Translate(pivot) * Matrix4x4.Scale(new Vector3(shrink, shrink, 1f)) * Matrix4x4.Translate(-pivot);
            DrawDashboard(session);
            GUI.matrix = saved;
        }

        /// <summary>
        /// Centro da faixa do alto (tira de posição e instrução). Na interface ampliada a tela virtual
        /// é mais estreita: a faixa anda para a direita para não ficar embaixo do quadro da pista.
        /// </summary>
        private float TopCenterX(float halfWidth)
        {
            float cx = virtualWidth * 0.5f;
            return UiScale.Large ? Mathf.Max(cx, safeLeft + 12f + 330f + 14f + halfWidth) : cx;
        }

        private void DrawDashboard(DragRaceSession session)
        {
            RaceLane player = session.Player;
            VehicleSpec spec = player.spec;
            float cx = virtualWidth * 0.5f;
            bool shiftLight = player.ShiftLight;
            bool limiter = player.state != null && player.state.onLimiter;
            bool blink = Mathf.FloorToInt(Time.unscaledTime * 14f) % 2 == 0;

            // Conta-giros redondo no meio; marcha e velocidade à esquerda; turbo, 2-step e tempo à direita.
            var dial = new Vector2(cx, VirtualHeight - DialRadius - 8f);
            var left = new Rect(cx - DialRadius - 10f - SidePanelWidth, VirtualHeight - 112f, SidePanelWidth, 92f);
            var right = new Rect(cx + DialRadius + 10f, left.y, SidePanelWidth, left.height);
            bool hintShown = launchHintRpm > 0f && player.stage != LaneStage.Burnout;
            bool rightUsed = spec.hasTurbo || spec.hasTwoStep || player.launched || hintShown;
            Box(left, new Color(0f, 0f, 0f, 0.72f));
            if (rightUsed) Box(right, new Color(0f, 0f, 0f, 0.72f));
            DrawTachometer(dial, DialRadius, player, shiftLight || (limiter && blink));

            // Marcha.
            Box(new Rect(left.x + 10f, left.y + 12f, 68f, 68f), new Color(0.1f, 0.1f, 0.12f, 1f));
            string gear = player.stage == LaneStage.Burnout ? "B" : player.Gear.ToString();
            float gearScale = feel != null ? feel.GearScale : 1f;
            Text(new Rect(left.x - 11f, left.y - 9f, 110f, 110f), gear, Mathf.RoundToInt(52f * gearScale),
                shiftLight ? new Color(0.35f, 0.8f, 1f) : Color.white, TextAnchor.MiddleCenter);

            // Velocidade.
            Text(new Rect(left.x + 86f, left.y + 14f, left.width - 92f, 40f), Mathf.RoundToInt(player.SpeedMs * 3.6f).ToString(), 34,
                Color.white, TextAnchor.MiddleCenter);
            Text(new Rect(left.x + 86f, left.y + 54f, left.width - 92f, 20f), "km/h", 14, new Color(0.75f, 0.75f, 0.78f), TextAnchor.MiddleCenter);

            float x = right.x + 10f;
            float w = right.width - 20f;
            if (spec.hasTurbo)
            {
                // Pressão de largada (injeção programável): vale no two-step e, depois de soltar o
                // two-step, na rampa da 1ª marcha.
                RunState rs = player.state;
                bool launchCap = spec.hasLaunchBoost && spec.launchBoostBar < spec.targetBoostBar - 0.01f &&
                                 (rs == null || !rs.launched ||
                                  (rs.gear <= 1 && rs.launchedOnTwoStep &&
                                   (spec.launchBoostRampSec >= TuningRules.LaunchBoostRampHoldSec - 0.001f || rs.time < spec.launchBoostRampSec)));
                // Acima da pressão segura do miolo a junta corre risco: texto e barra em laranja.
                bool overSafe = player.BoostOverSafe;
                Color boostColor = overSafe ? new Color(1f, 0.6f, 0.15f) : new Color(0.35f, 0.8f, 1f);
                Text(new Rect(x, right.y + 6f, w, 22f), "Turbo " + Seconds(Mathf.Max(0f, player.BoostBar), 2) +
                    (launchCap ? " · larg." : " bar"), 16, overSafe ? boostColor : new Color(0.6f, 0.9f, 1f), TextAnchor.MiddleLeft);
                float maxBoost = Mathf.Max(0.3f, spec.targetBoostBar);
                Box(new Rect(x, right.y + 30f, w, 8f), new Color(0.16f, 0.16f, 0.18f));
                Box(new Rect(x, right.y + 30f, w * Mathf.Clamp01(player.BoostBar / maxBoost), 8f), boostColor);
                // Marca da pressão segura do miolo.
                if (spec.safeBoostBar < maxBoost)
                    Box(new Rect(x + w * spec.safeBoostBar / maxBoost - 1f, right.y + 26f, 2f, 16f), new Color(1f, 0.35f, 0.25f));
            }

            if (spec.hasTwoStep)
            {
                bool on = input == null || input.TwoStepOn;
                bool active = player.state != null && player.state.twoStepActive;
                bool keyboard = input == null || !input.TouchUiVisible;
                Text(new Rect(x, right.y + 42f, w, 20f), (keyboard ? "[T] " : "") + "2-step " + Mathf.RoundToInt(spec.twoStepRpm) +
                    " · " + (on ? "LIGADO" : "desligado"), 12,
                    active ? new Color(1f, 0.6f, 0.15f) : (on ? Color.white : new Color(0.6f, 0.6f, 0.6f)), TextAnchor.MiddleLeft);
            }

            if (player.launched && player.state != null)
            {
                float elapsed = player.state.finished ? player.state.finishTime : player.state.ElapsedTime;
                Text(new Rect(x, right.y + 64f, w, 22f), "Tempo " + Seconds(Mathf.Max(0f, elapsed), 3) + " s", 16, Color.white, TextAnchor.MiddleLeft);
            }
            else if (hintShown)
            {
                // Dica do mecânico: o giro em que este carro, com este pneu, sai melhor (marcado em verde no aro).
                bool close = Mathf.Abs(player.Rpm - launchHintRpm) < 350f;
                Text(new Rect(x, right.y + 64f, w, 22f), "Largar a ~" + Mathf.RoundToInt(launchHintRpm / 100f) * 100 + " rpm", 15,
                    close ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.85f, 0.3f), TextAnchor.MiddleLeft);
            }

            if (shiftLight && session.Phase == RacePhase.Running && !session.Setup.autoShift && blink)
                Text(new Rect(right.x - 20f, right.y - 52f, right.width + 40f, 46f), "TROCA!", 40, new Color(0.35f, 0.8f, 1f), TextAnchor.MiddleCenter);
            if (player.state != null && player.state.wheelSpinning && session.Phase == RacePhase.Running)
                Text(new Rect(cx - 250f, 100f, 500f, 26f), "PATINANDO!", 20, new Color(1f, 0.8f, 0.2f), TextAnchor.MiddleCenter);
        }

        /// <summary>
        /// Conta-giros redondo (texturas em <see cref="TachometerArt"/>): shift light na haste, aro,
        /// números de 1000 em 1000, visor digital, marca do giro de largada e o ponteiro.
        /// </summary>
        private void DrawTachometer(Vector2 center, float radius, RaceLane player, bool lampOn)
        {
            VehicleSpec spec = player.spec;
            int thousands = TachometerArt.ScaleThousands(spec.revLimitRpm);
            float maxRpm = thousands * 1000f;

            // O ponteiro tem um pouco de inércia, como um de verdade, mas acompanha a troca de marcha.
            float now = Time.unscaledTime;
            float dt = Mathf.Clamp(now - needleTime, 0f, 0.1f);
            needleTime = now;
            needleRpm = Mathf.Lerp(needleRpm, player.Rpm, 1f - Mathf.Exp(-30f * dt));

            // Shift light: atrás do aro, que cobre o pé da haste.
            Rect pod = TachometerArt.PodArea;
            GUI.DrawTexture(new Rect(center.x + pod.x * radius, center.y + pod.y * radius, pod.width * radius, pod.height * radius),
                TachometerArt.Pod);
            Vector2 lens = center + TachometerArt.LensCenter * radius;
            if (lampOn) GUI.DrawTexture(Square(lens, radius * 0.70f), TachometerArt.Glow);
            GUI.DrawTexture(Square(lens, radius * TachometerArt.LensRadius), lampOn ? TachometerArt.LensOn : TachometerArt.LensOff);

            GUI.DrawTexture(Square(center, radius), TachometerArt.Face(thousands, spec.revLimitRpm));

            var ink = new Color(0.07f, 0.07f, 0.08f);
            int numberSize = Mathf.RoundToInt(radius * 0.21f);
            for (int k = 0; k <= thousands; k++)
            {
                Vector2 at = TachometerArt.Polar(center, radius * TachometerArt.NumberRadius, TachometerArt.AngleFor(k * 1000f, maxRpm));
                PlainText(new Rect(at.x - 20f, at.y - 14f, 40f, 28f), k.ToString(), numberSize, ink, TextAnchor.MiddleCenter);
            }

            PlainText(new Rect(center.x - 40f, center.y + radius * 0.22f, 80f, 16f), "x1000 rpm", Mathf.RoundToInt(radius * 0.11f),
                new Color(0.35f, 0.35f, 0.38f), TextAnchor.MiddleCenter);

            // Visor digital no canto vazio da escala, onde a foto tem a caixinha de ajuste.
            var display = new Rect(center.x + radius * 0.34f, center.y - radius * 0.38f, radius * 0.56f, radius * 0.60f);
            Box(display, new Color(0.22f, 0.22f, 0.25f));
            Box(new Rect(display.x + 1f, display.y + 1f, display.width - 2f, display.height - 2f), new Color(0.05f, 0.05f, 0.06f));
            PlainText(new Rect(display.x, display.y + 2f, display.width, display.height * 0.4f), "RPM", Mathf.RoundToInt(radius * 0.13f),
                Color.white, TextAnchor.MiddleCenter);
            PlainText(new Rect(display.x, display.y + display.height * 0.42f, display.width, display.height * 0.5f),
                (Mathf.RoundToInt(player.Rpm / 10f) * 10).ToString(), Mathf.RoundToInt(radius * 0.15f),
                new Color(1f, 0.72f, 0.2f), TextAnchor.MiddleCenter);

            // Marca verde no aro: o giro bom de largada, enquanto o carro está alinhando.
            if (launchHintRpm > 0f && !player.launched && player.stage != LaneStage.Burnout)
            {
                float hintAngle = TachometerArt.AngleFor(launchHintRpm, maxRpm);
                Rotated(center, hintAngle, () =>
                    Box(new Rect(center.x - radius * 0.03f, center.y - radius, radius * 0.06f, radius * 0.16f), new Color(0.3f, 1f, 0.4f)));
            }

            float angle = TachometerArt.AngleFor(needleRpm, maxRpm);
            float needleWidth = radius * TachometerArt.NeedleWidth;
            Rotated(center, angle, () => GUI.DrawTexture(new Rect(center.x - needleWidth * 0.5f, center.y - radius * TachometerArt.NeedleTip,
                needleWidth, radius * (TachometerArt.NeedleTip + TachometerArt.NeedleTail)), TachometerArt.Needle));
            GUI.DrawTexture(Square(center, radius * TachometerArt.CapRadius), TachometerArt.Cap);
        }

        /// <summary>Desenha girando <paramref name="angleDeg"/> graus no sentido horário em volta de <paramref name="pivot"/>.</summary>
        private static void Rotated(Vector2 pivot, float angleDeg, System.Action draw)
        {
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = previous * Matrix4x4.TRS(pivot, Quaternion.Euler(0f, 0f, angleDeg), Vector3.one) *
                         Matrix4x4.TRS(-pivot, Quaternion.identity, Vector3.one);
            draw();
            GUI.matrix = previous;
        }

        private static Rect Square(Vector2 center, float halfSize)
        {
            return new Rect(center.x - halfSize, center.y - halfSize, halfSize * 2f, halfSize * 2f);
        }

        /// <summary>Barra de temperatura dos pneus, com a Zona Ideal em verde.</summary>
        private void DrawTireBar(DragRaceSession session)
        {
            if (session.Phase != RacePhase.Burnout && session.Phase != RacePhase.Staging && session.Phase != RacePhase.Tree) return;

            RaceLane player = session.Player;
            VehicleSpec spec = player.spec;
            var bar = new Rect(safeLeft + 22f, 108f, 310f, 20f);
            Box(new Rect(safeLeft + 12f, 80f, 330f, 58f), new Color(0f, 0f, 0f, 0.6f));

            Box(bar, new Color(0.18f, 0.32f, 0.6f));
            float zoneStart = bar.x + bar.width * spec.tireOptTempMin;
            float zoneEnd = bar.x + bar.width * spec.tireOptTempMax;
            Box(new Rect(zoneStart, bar.y, zoneEnd - zoneStart, bar.height), new Color(0.2f, 0.8f, 0.3f));
            Box(new Rect(zoneEnd, bar.y, bar.xMax - zoneEnd, bar.height), new Color(0.85f, 0.2f, 0.15f));

            float marker = bar.x + bar.width * Mathf.Clamp01(player.tireTemp01);
            Box(new Rect(marker - 3f, bar.y - 5f, 6f, bar.height + 10f), Color.white);
            Box(new Rect(marker - 1f, bar.y - 5f, 2f, bar.height + 10f), Color.black);

            string status;
            Color color;
            if (player.tireTemp01 < spec.tireOptTempMin)
            {
                status = "PNEU FRIO — vai patinar";
                color = new Color(0.6f, 0.8f, 1f);
            }
            else if (player.tireTemp01 <= spec.tireOptTempMax)
            {
                status = "ZONA IDEAL";
                color = new Color(0.4f, 1f, 0.5f);
            }
            else
            {
                status = "PASSOU DO PONTO — gastando pneu";
                color = new Color(1f, 0.45f, 0.35f);
            }

            Text(new Rect(bar.x, bar.y - 25f, bar.width, 20f), "PNEUS · " + status, 13, color, TextAnchor.MiddleLeft);
        }

        /// <summary>
        /// Saúde do motor/câmbio durante a puxada: aparece só quando o carro começa a dar sinal
        /// (60% do limiar de quebra) e pisca no crítico. A barra mostra quanto já foi consumido.
        /// </summary>
        private void DrawHealthBar(DragRaceSession session)
        {
            RunState st = session.Player.state;
            if (st == null || st.symptomLevel <= 0 || st.broken || st.finished || session.Player.gaveUp) return;

            bool critical = st.symptomLevel >= 2;
            bool blink = Mathf.FloorToInt(Time.unscaledTime * 8f) % 2 == 0;
            Color orange = new Color(1f, 0.6f, 0.15f);
            Color red = new Color(1f, 0.22f, 0.16f);
            Color fill = critical ? (blink ? red : new Color(0.55f, 0.1f, 0.08f)) : orange;

            var bar = new Rect(safeLeft + 22f, 108f, 310f, 20f);
            Box(new Rect(safeLeft + 12f, 80f, 330f, 58f), new Color(0f, 0f, 0f, 0.6f));
            Box(bar, new Color(0.18f, 0.18f, 0.2f));
            Box(new Rect(bar.x, bar.y, bar.width * st.Distress, bar.height), fill);

            string part = st.symptomCause.IsGearbox() ? "CÂMBIO" : "MOTOR";
            Text(new Rect(bar.x, bar.y - 25f, bar.width, 20f), part + " · " + st.symptomCause.SymptomLabel(st.symptomLevel), 13,
                critical ? red : orange, TextAnchor.MiddleLeft);
        }

        private void DrawShutdown(DragRaceSession session)
        {
            if (session.Phase != RacePhase.Shutdown) return;
            RaceLane player = session.Player;
            if (player.state == null || player.stage == LaneStage.Done) return;

            float cx = virtualWidth * 0.5f;
            bool blink = Mathf.FloorToInt(Time.unscaledTime * 6f) % 2 == 0;
            float past = player.state.distanceM - player.state.targetDistanceM;
            float remaining = Mathf.Max(0f, session.ShutdownLengthM - past);

            Text(new Rect(cx - 300f, 130f, 600f, 54f), "FREANDO", 46, blink ? Color.white : new Color(1f, 0.3f, 0.2f), TextAnchor.MiddleCenter);
            if (player.parachuteRequired && !player.spec.hasParachute && blink)
                Text(new Rect(cx - 400f, 186f, 800f, 40f), "SEM PARAQUEDAS!", 30, new Color(1f, 0.85f, 0.2f), TextAnchor.MiddleCenter);

            // Quanto resta de área de escape.
            var bar = new Rect(safeLeft + 22f, 108f, 310f, 14f);
            Box(new Rect(safeLeft + 12f, 80f, 330f, 52f), new Color(0f, 0f, 0f, 0.6f));
            Box(bar, new Color(0.16f, 0.16f, 0.18f));
            float fraction = Mathf.Clamp01(remaining / Mathf.Max(1f, session.ShutdownLengthM));
            Box(new Rect(bar.x, bar.y, bar.width * fraction, bar.height), fraction > 0.3f ? new Color(0.3f, 0.85f, 0.4f) : new Color(1f, 0.3f, 0.2f));
            Text(new Rect(bar.x, bar.y - 25f, bar.width, 20f), "ÁREA DE ESCAPE · " + Mathf.RoundToInt(remaining) + " m", 13, Color.white, TextAnchor.MiddleLeft);
        }

        private void DrawTouchButtons(DragRaceSession session)
        {
            if (input == null || !input.TouchUiVisible) return;

            RacePhase phase = session.Phase;
            if (session.Player.spec.hasTwoStep)
                TouchButton(RaceTouchLayout.TwoStep, input.TwoStepOn ? "2-STEP\nON" : "2-STEP\nOFF", input.TwoStepOn);

            // Depois da largada acelerador e freio são automáticos: os pedais somem.
            bool beforeLaunch = phase == RacePhase.Burnout || phase == RacePhase.Staging || phase == RacePhase.Tree;
            if (beforeLaunch)
                TouchButton(RaceTouchLayout.Throttle, "ACELERA", input.IsHeld(RaceTouchLayout.Throttle));
            if (phase == RacePhase.Staging || phase == RacePhase.Tree)
                TouchButton(RaceTouchLayout.Brake, "FREIO\n(solte para largar)", input.IsHeld(RaceTouchLayout.Brake));
            if (phase == RacePhase.Running && !session.Setup.autoShift)
                TouchButton(RaceTouchLayout.Shift, "TROCA", session.Player.ShiftLight);
            // Carro dando sinal de quebra: o freio volta como "tirar o pé" (desiste e salva o carro).
            RunState st = session.Player.state;
            if (phase == RacePhase.Running && st != null && st.symptomLevel >= 1 && !st.broken && !st.finished &&
                !session.Player.gaveUp)
                TouchButton(RaceTouchLayout.Brake, "TIRAR\nO PÉ", st.symptomLevel >= 2);

            if (phase == RacePhase.Burnout) TouchButton(RaceTouchLayout.Action, "ALINHAR", session.Player.TireInIdealZone);
            else if (phase == RacePhase.Shutdown && session.Player.stage == LaneStage.Done) TouchButton(RaceTouchLayout.Action, "PULAR", false);
        }

        private void TouchButton(Rect normalized, string label, bool highlighted)
        {
            Rect rect = RaceTouchLayout.ToGui(normalized, safeGui);
            Box(rect, highlighted ? new Color(1f, 0.8f, 0.2f, 0.55f) : new Color(1f, 1f, 1f, 0.18f));
            Box(new Rect(rect.x, rect.y, rect.width, 3f), new Color(1f, 1f, 1f, 0.55f));
            Text(rect, label, 18, Color.white, TextAnchor.MiddleCenter);
        }

        // ---------------------------------------------------------------- resultado

        private void DrawResult(DragRaceSession session)
        {
            RaceResult result = session.Result;
            if (result == null) return;

            Rect panel = ResultLayout.Panel(virtualWidth, VirtualHeight, safeLeft, safeRight);
            Box(panel, new Color(0f, 0f, 0f, 0.86f));
            Box(new Rect(panel.x, panel.y, panel.width, 4f), result.playerWon ? new Color(0.3f, 1f, 0.45f) : new Color(1f, 0.35f, 0.3f));

            Color headlineColor = result.playerWon ? new Color(0.4f, 1f, 0.5f) : (session.Setup.IsSolo ? Color.white : new Color(1f, 0.45f, 0.4f));
            // A manchete entra crescendo e os números principais contam de zero até o valor.
            int headlineSize = Mathf.RoundToInt(30f * (feel != null ? feel.BannerScale : 1f));
            if (headlineSize >= 1)
                Text(new Rect(panel.x, panel.y + 4f, panel.width, 70f), result.headline, headlineSize, headlineColor, TextAnchor.MiddleCenter);
            float count = feel != null ? feel.Count01 : 1f;

            LaneResult mine = result.Player;
            LaneResult theirs = result.Opponent;
            float labelX = panel.x + 40f;
            float mineX = panel.x + panel.width * 0.4125f;
            float theirsX = panel.x + panel.width * 0.70f;
            float y = panel.y + 78f;

            Text(new Rect(mineX, y, 220f, 24f), mine.driverName, 17, new Color(0.45f, 0.8f, 1f), TextAnchor.MiddleLeft);
            if (theirs != null) Text(new Rect(theirsX, y, 220f, 24f), theirs.driverName, 17, new Color(1f, 0.5f, 0.45f), TextAnchor.MiddleLeft);
            y += 24f;
            Text(new Rect(mineX, y, 220f, 20f), mine.carName, 13, new Color(0.8f, 0.8f, 0.8f), TextAnchor.MiddleLeft);
            if (theirs != null) Text(new Rect(theirsX, y, 220f, 20f), theirs.carName, 13, new Color(0.8f, 0.8f, 0.8f), TextAnchor.MiddleLeft);
            y += 30f;

            Row("Reação", Reaction(mine), theirs != null ? Reaction(theirs) : null, labelX, mineX, theirsX, ref y);
            Row("60 pés", LapTime(mine.time60ft), theirs != null ? LapTime(theirs.time60ft) : null, labelX, mineX, theirsX, ref y);
            if (session.Setup.distance != RaceDistance.M201)
                Row("Parcial 201 m", LapTime(mine.time201), theirs != null ? LapTime(theirs.time201) : null, labelX, mineX, theirsX, ref y);
            if (session.Setup.distance == RaceDistance.M804)
                Row("Parcial 402 m", LapTime(mine.time402), theirs != null ? LapTime(theirs.time402) : null, labelX, mineX, theirsX, ref y);
            Row("Tempo de pista (" + session.Setup.distance.ToLabel() + ")", LapTime(mine.elapsedTime, count),
                theirs != null ? LapTime(theirs.elapsedTime, count) : null, labelX, mineX, theirsX, ref y);
            Row("Velocidade final", Speed(mine, count), theirs != null ? Speed(theirs, count) : null, labelX, mineX, theirsX, ref y);
            Row("Do verde à chegada", LapTime(mine.totalTime), theirs != null ? LapTime(theirs.totalTime) : null, labelX, mineX, theirsX, ref y);
            Row("Pneu na largada", TireNote(session.Player, mine), null, labelX, mineX, theirsX, ref y);
            Row("Situação", Status(mine), theirs != null ? Status(theirs) : null, labelX, mineX, theirsX, ref y);

            y += 6f;
            string wearLine = WearSummary(session, mine);
            if (wearLine != null)
                Text(new Rect(labelX, y, panel.width - 80f, 44f), wearLine, 13, new Color(1f, 0.8f, 0.5f), TextAnchor.UpperLeft);

            Text(new Rect(panel.x, panel.yMax - 40f, panel.width, 30f), resultHint, 14, new Color(0.85f, 0.85f, 0.85f), TextAnchor.MiddleCenter);

            if (demoControls && input != null && input.TouchUiVisible)
            {
                TouchButton(RaceTouchLayout.Restart, "DE NOVO", false);
                TouchButton(RaceTouchLayout.NextCar, "TROCAR\nCARRO", false);
                TouchButton(RaceTouchLayout.NextTrack, "TROCAR\nPISTA", false);
            }
        }

        private void Row(string label, string mine, string theirs, float labelX, float mineX, float theirsX, ref float y)
        {
            // Na interface ampliada o painel tem a tela inteira de altura: as linhas respiram mais.
            bool large = UiScale.Large;
            Text(new Rect(labelX, y, mineX - labelX - 8f, 26f), label, large ? 17 : 16, new Color(0.8f, 0.8f, 0.8f), TextAnchor.MiddleLeft);
            Text(new Rect(mineX, y, 220f, 26f), mine, large ? 20 : 18, Color.white, TextAnchor.MiddleLeft);
            if (theirs != null) Text(new Rect(theirsX, y, 220f, 26f), theirs, large ? 20 : 18, Color.white, TextAnchor.MiddleLeft);
            y += large ? 35f : 30f;
        }

        private static string Reaction(LaneResult lane)
        {
            if (!lane.launched) return "—";
            return Seconds(lane.reactionTime, 3) + " s" + (lane.redLight ? "  (queimou)" : "");
        }

        /// <param name="count01">Fração do valor que já "contou" na animação do resultado (1 = valor cheio).</param>
        private static string LapTime(float seconds, float count01 = 1f)
        {
            return seconds < 0f ? "—" : Seconds(seconds * count01, 3) + " s";
        }

        private static string Speed(LaneResult lane, float count01)
        {
            return lane.finished ? Seconds(lane.trapSpeedKmh * count01, 1) + " km/h" : "—";
        }

        private static string Status(LaneResult lane)
        {
            if (lane.foul != LaneFoul.None) return DragRaceSession.DescribeFoul(lane.foul);
            return lane.finished ? "Completou" : "—";
        }

        private static string TireNote(RaceLane lane, LaneResult result)
        {
            float temp = result.tireTempAtLaunch;
            if (temp < lane.spec.tireOptTempMin) return "Frio (" + Mathf.RoundToInt(temp * 100f) + "%)";
            if (temp <= lane.spec.tireOptTempMax) return "Zona Ideal (" + Mathf.RoundToInt(temp * 100f) + "%)";
            return "Passou do ponto (" + Mathf.RoundToInt(temp * 100f) + "%)";
        }

        /// <summary>O que a puxada gastou do carro (as três peças que mais sofreram).</summary>
        private static string WearSummary(DragRaceSession session, LaneResult mine)
        {
            if (mine.wear == null) return null;
            string prefix = session.Setup.AppliesWear ? "Desgaste da puxada: " : "Desgaste que teria na carreira: ";
            var used = new bool[mine.wear.wearBySlot.Length];
            string text = "";
            for (int pick = 0; pick < 3; pick++)
            {
                int best = -1;
                for (int i = 0; i < mine.wear.wearBySlot.Length; i++)
                    if (!used[i] && mine.wear.wearBySlot[i] > 0.0005f && (best < 0 || mine.wear.wearBySlot[i] > mine.wear.wearBySlot[best]))
                        best = i;
                if (best < 0) break;
                used[best] = true;
                if (text.Length > 0) text += " · ";
                text += ((PartSlot)best).ToLabel() + " −" + Seconds(mine.wear.wearBySlot[best] * 100f, 1) + "%";
            }

            return text.Length == 0 ? null : prefix + text;
        }

        // =====================================================================
        //  PRIMITIVAS
        // =====================================================================

        /// <summary>Número com vírgula decimal, do jeito que se escreve no Brasil.</summary>
        public static string Seconds(float value, int decimals)
        {
            string format = decimals <= 1 ? "0.0" : (decimals == 2 ? "0.00" : "0.000");
            return value.ToString(format, System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
        }

        private void EnsureStyles()
        {
            if (pixel == null)
            {
                pixel = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                pixel.SetPixel(0, 0, Color.white);
                pixel.Apply();
                pixel.hideFlags = HideFlags.HideAndDontSave;
            }

            if (labelStyle == null)
            {
                labelStyle = new GUIStyle(GUI.skin.label);
                UiFonts.Apply(labelStyle, true);
                labelStyle.wordWrap = true;
                labelStyle.richText = false;
            }
        }

        private void Box(Rect rect, Color color)
        {
            if (rect.width <= 0f || rect.height <= 0f) return;
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, pixel);
            GUI.color = previous;
        }

        private void Bulb(float cx, float cy, float radius, Color color)
        {
            // "Círculo" em três retângulos: combina com o resto do painel em pixel.
            Box(new Rect(cx - radius, cy - radius * 0.5f, radius * 2f, radius), color);
            Box(new Rect(cx - radius * 0.5f, cy - radius, radius, radius * 2f), color);
            Box(new Rect(cx - radius * 0.8f, cy - radius * 0.8f, radius * 1.6f, radius * 1.6f), color);
        }

        /// <summary>Texto sem sombra (no mostrador branco do conta-giros).</summary>
        private void PlainText(Rect rect, string text, int size, Color color, TextAnchor anchor)
        {
            if (string.IsNullOrEmpty(text)) return;
            labelStyle.fontSize = size;
            labelStyle.alignment = anchor;
            Color previous = GUI.color;
            GUI.color = color;
            GUI.Label(rect, text, labelStyle);
            GUI.color = previous;
        }

        private void Text(Rect rect, string text, int size, Color color, TextAnchor anchor)
        {
            if (string.IsNullOrEmpty(text)) return;
            labelStyle.fontSize = size;
            labelStyle.alignment = anchor;
            Color previous = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, color.a * 0.85f);
            GUI.Label(new Rect(rect.x + 1.5f, rect.y + 1.5f, rect.width, rect.height), text, labelStyle);
            GUI.color = color;
            GUI.Label(rect, text, labelStyle);
            GUI.color = previous;
        }

        private void OnDestroy()
        {
            if (pixel != null) Destroy(pixel);
        }
    }
}
