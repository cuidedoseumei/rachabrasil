using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Painel da corrida, desenhado com IMGUI no visual "Noite de racha" (<see cref="UiSkin"/>):
    /// pinheirinho, barra de temperatura do burnout com a Zona Ideal, marcha, velocidade, pressão de
    /// turbo, instruções de cada fase, avisos da frenagem automática, pedais e botão de troca de toque
    /// e o resultado. O giro aparece no painel digital de série (uma barra) ou, se o carro tem o
    /// acessório (<see cref="CarTachs"/>), no conta-giros redondo com shift light (<see cref="TachometerArt"/>).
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
        /// <summary>Não desenhar a caixa de instrução do alto (o tutorial escreve no lugar dela).</summary>
        [HideInInspector] public bool hideInstruction;

        // Onde cada parte do painel foi desenhada no último quadro, na tela virtual (a mesma dos menus):
        // o tutorial acende uma luz em volta delas. Vazio = não apareceu.
        /// <summary>Caixa de instrução do alto (desenhada ou não).</summary>
        public Rect InstructionRect { get; private set; }
        /// <summary>Barra de temperatura dos pneus.</summary>
        public Rect TireBarRect { get; private set; }
        /// <summary>Pinheirinho (ou lanterna).</summary>
        public Rect TreeRect { get; private set; }
        /// <summary>Giro, marcha e velocidade (com a luz de troca).</summary>
        public Rect DashboardRect { get; private set; }

        /// <summary>Giro bom de largada que o painel está sugerindo (0 = nenhum).</summary>
        public float LaunchHintRpm
        {
            get { return launchHintRpm; }
        }

        /// <summary>Retângulo de um botão de toque (<see cref="RaceTouchLayout"/>) na tela virtual.</summary>
        public Rect TouchRect(Rect normalized)
        {
            return RaceTouchLayout.ToGui(normalized, safeGui);
        }

        private GUIStyle labelStyle;
        private GUIStyle displayStyle;
        private float virtualWidth;
        private Rect safeGui;
        private float safeLeft;
        private float safeRight;
        private string toast;
        private float toastUntil;
        /// <summary>Cor do nitro no painel: um ciano mais claro que o do turbo.</summary>
        private static readonly Color NitroColor = new Color(0.44f, 0.84f, 1f);
        /// <summary>O aviso "NITRO!" já piscou nesta puxada (o nitro fecha e reabre a cada troca de marcha).</summary>
        private bool nitroFlashed;
        private float nitroFlashUntil;
        private Color toastColor = Color.white;
        private DragRaceManager boundManager;
        private float launchHintRpm;
        private float needleRpm;
        private float needleTime;

        private const float DialRadius = 98f;
        private const float SidePanelWidth = 176f;
        /// <summary>Raio do disco da marcha no painel de série.</summary>
        private const float GearRadius = 50f;
        /// <summary>Onde começa a faixa vermelha da barra de giro (fração do corte).</summary>
        private const float RedZoneStart = 0.92f;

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
                case RaceEventType.NitroOverSafe:
                    // O nitro conta como pressão: a dose (mais a turbina) passa do que o miolo aguenta.
                    if (mine)
                        Toast("NITRO ACIMA DA PRESSÃO SEGURA DO MIOLO (" + Seconds(raceEvent.value / 100f, 2) + " de " +
                              Seconds(session.Player.spec.safeBoostBar, 2) + " bar)", new Color(1f, 0.6f, 0.15f), 3f);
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
            TireBarRect = TreeRect = DashboardRect = Rect.zero;
            if (session == null)
            {
                if (!string.IsNullOrEmpty(idleMessage))
                {
                    UiSkin.Glass(new Rect(virtualWidth * 0.5f - 420f, 250f, 840f, 190f), 16f, 0.88f);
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

                if (toast != null && Time.unscaledTime < toastUntil) DrawToast();

                Color flash = feel != null ? feel.Flash : Color.clear;
                if (flash.a > 0f) UiSkin.Flat(new Rect(0f, 0f, virtualWidth, VirtualHeight), flash);
            }

            GUI.matrix = previous;
        }

        /// <summary>Aviso da corrida: pílula de vidro com o contorno e o brilho na cor do aviso.</summary>
        private void DrawToast()
        {
            const int size = 30;
            float width = Mathf.Min(virtualWidth - 40f, DisplayWidth(toast, size) + 64f);
            var rect = new Rect((virtualWidth - width) * 0.5f, 230f, width, 54f);
            UiSkin.Glow(rect, new Color(toastColor.r, toastColor.g, toastColor.b, 0.35f), 14f);
            UiSkin.Fill(rect, new Color(0.02f, 0.04f, 0.08f, 0.88f), 27f);
            UiSkin.Stroke(rect, new Color(toastColor.r, toastColor.g, toastColor.b, 0.9f), 2f, 27f);
            Title(rect, toast, size, toastColor, TextAnchor.MiddleCenter);
        }

        private void DrawHeader(DragRaceSession session)
        {
            RaceSetup setup = session.Setup;
            string category = setup.classLabel ?? (setup.track.enforcesCategories ? setup.category.ToLabel() : "No Prep — categoria livre");
            UiSkin.Glass(new Rect(safeLeft + 12f, 10f, 330f, 62f), 12f);
            Title(new Rect(safeLeft + 24f, 12f, 310f, 26f), setup.track.displayName + " · " + setup.distance.ToLabel(), 19, Color.white, TextAnchor.MiddleLeft);
            Text(new Rect(safeLeft + 24f, 37f, 310f, 18f), category, 12, UiTheme.TextDim, TextAnchor.MiddleLeft);
            Text(new Rect(safeLeft + 24f, 52f, 310f, 16f), setup.playerBuild.car.displayName +
                (setup.IsSolo ? "  (solo)" : "  ×  " + setup.opponentBuild.car.displayName), 12, UiTheme.Blue, TextAnchor.MiddleLeft);
        }

        /// <summary>Tira no alto com a posição dos dois carros até a linha de chegada.</summary>
        private void DrawProgress(DragRaceSession session)
        {
            float width = UiScale.Pick(500f, 420f);
            float x0 = TopBandX(ref width, 12f);
            const float y = 16f;
            UiSkin.Glass(new Rect(x0 - 12f, y - 7f, width + 24f, 26f), 13f);
            UiSkin.Fill(new Rect(x0, y + 4.5f, width, 3f), new Color(1f, 1f, 1f, 0.28f), 1.5f);
            UiSkin.Flat(new Rect(x0 + width - 3f, y - 2f, 3f, 16f), Color.white);

            for (int i = session.Lanes.Length - 1; i >= 0; i--)
            {
                RaceLane lane = session.Lanes[i];
                float t = Mathf.Clamp01(lane.TrackPositionM / session.RaceDistanceM);
                Color color = i == 0 ? UiTheme.Blue : UiTheme.Orange;
                var marker = new Rect(x0 + t * (width - 14f), y + (i == 0 ? 6f : -3f), 14f, 9f);
                UiSkin.Halo(new Rect(marker.x - 8f, marker.y - 9f, 30f, 27f), new Color(color.r, color.g, color.b, 0.55f));
                UiSkin.Fill(marker, color, 4.5f);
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
            // Com os botões de toque, o TROCA aparece nessa coluna assim que o carro larga: o painel das
            // luzes fica à esquerda dele para um não cobrir o outro.
            if (input != null && input.TouchUiVisible)
                cx = safeLeft + RaceTouchLayout.Shift.x * (virtualWidth - safeLeft - safeRight) - 72f;
            float top = input != null && input.TouchUiVisible ? 122f : 112f;

            if (tree.Mode == TreeMode.Lanterna)
            {
                TreeRect = new Rect(cx - 60f, top, 120f, 96f);
                UiSkin.Glass(new Rect(cx - 60f, top, 120f, 96f), 14f);
                Bulb(cx, top + 40f, 26f, new Color(1f, 1f, 0.75f), tree.Green);
                Text(new Rect(cx - 60f, top + 70f, 120f, 22f), tree.Green ? "VAI!" : "LANTERNA", 15, Color.white, TextAnchor.MiddleCenter);
                return;
            }

            TreeRect = new Rect(cx - 52f, top - 4f, 104f, 158f);
            UiSkin.Glass(TreeRect, 14f, 0.86f);
            var beam = new Color(1f, 0.9f, 0.45f);
            var amber = new Color(1f, 0.66f, 0.08f);
            for (int i = 0; i < 2; i++)
            {
                float x = cx + (i == 0 ? -22f : 22f);
                Bulb(x, top + 22f, 6f, beam, tree.PreStage[i]);
                Bulb(x, top + 38f, 6f, beam, tree.Stage[i]);
                Bulb(x, top + 58f, 9f, amber, tree.Amber1);
                Bulb(x, top + 79f, 9f, amber, tree.Amber2);
                Bulb(x, top + 100f, 9f, amber, tree.Amber3);
                Bulb(x, top + 121f, 9f, new Color(0.25f, 1f, 0.35f), tree.Green && !tree.Red[i]);
                Bulb(x, top + 139f, 6f, new Color(1f, 0.2f, 0.16f), tree.Red[i]);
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
            float x = TopBandX(ref boxWidth, 0f);
            // Em janela estreita a caixa encolhe e a instrução quebra em duas linhas.
            float boxHeight = boxWidth < 520f ? 72f : 54f;
            const float y = 40f;
            InstructionRect = new Rect(x, y, boxWidth, boxHeight);
            if (hideInstruction) return;
            UiSkin.Glass(new Rect(x, y, boxWidth, boxHeight), 14f, 0.66f);
            Title(new Rect(x, y + 2f, boxWidth, 24f), title, 18, UiTheme.Yellow, TextAnchor.MiddleCenter);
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

            // O retângulo guardado acompanha a redução em volta do pé da tela.
            Rect dash = DashboardRect;
            DashboardRect = new Rect(pivot.x + (dash.x - pivot.x) * shrink, pivot.y + (dash.y - pivot.y) * shrink,
                dash.width * shrink, dash.height * shrink);
        }

        /// <summary>
        /// Posição da faixa do alto (tira de posição e instrução): centralizada quando cabe. Em tela
        /// estreita (janela 16:10 ou 4:3, interface ampliada) ela anda para a direita do quadro da pista
        /// e, se ainda assim não couber antes do botão 2-STEP ou da borda, encolhe.
        /// </summary>
        private float TopBandX(ref float width, float inset)
        {
            float left = safeLeft + 12f + 330f + UiScale.Pick(8f, 14f) + inset;
            bool touch = input != null && input.TouchUiVisible;
            float right = (touch ? RaceTouchLayout.TwoStep.x * virtualWidth - 8f : virtualWidth - safeRight - 12f) - inset;
            width = Mathf.Max(240f, Mathf.Min(width, right - left));
            return Mathf.Clamp(virtualWidth * 0.5f - width * 0.5f, left, Mathf.Max(left, right - width));
        }

        private void DrawDashboard(DragRaceSession session)
        {
            RaceLane player = session.Player;
            VehicleSpec spec = player.spec;
            float cx = virtualWidth * 0.5f;
            bool shiftLight = player.ShiftLight;
            bool limiter = player.state != null && player.state.onLimiter;
            bool blink = Mathf.FloorToInt(Time.unscaledTime * 14f) % 2 == 0;
            TachChoice tach = CarTachs.Find(session.Setup.playerBuild != null ? session.Setup.playerBuild.tachId : null);

            // No meio: o conta-giros redondo (acessório) ou a marcha do painel de série.
            // Marcha e velocidade à esquerda; turbo, 2-step e tempo à direita.
            float centerHalf = tach != null ? DialRadius : GearRadius + 6f;
            var left = new Rect(cx - centerHalf - 10f - SidePanelWidth, VirtualHeight - 112f, SidePanelWidth, 92f);
            var right = new Rect(cx + centerHalf + 10f, left.y, SidePanelWidth, left.height);
            bool hintShown = launchHintRpm > 0f && player.stage != LaneStage.Burnout;
            bool nitro = player.HasNitro;
            // Turbo e nitro juntos: os dois blocos sobem um pouco e a linha de baixo é dividida
            // (2-step ou dica antes da largada, tempo depois).
            bool stacked = nitro && spec.hasTurbo;
            bool rightUsed = spec.hasTurbo || nitro || spec.hasTwoStep || player.launched || hintShown;
            float dashTop = tach != null ? VirtualHeight - DialRadius * 2f - 16f : left.y - 48f;
            DashboardRect = new Rect(left.x - 6f, dashTop, right.xMax - left.x + 12f, VirtualHeight - 14f - dashTop);
            UiSkin.Glass(left, 16f);
            if (rightUsed) UiSkin.Glass(right, 16f);

            string gear = player.stage == LaneStage.Burnout ? "B" : player.Gear.ToString();
            float gearScale = feel != null ? feel.GearScale : 1f;
            string speed = Mathf.RoundToInt(player.SpeedMs * 3.6f).ToString();
            if (tach != null)
            {
                DrawTachometer(new Vector2(cx, VirtualHeight - DialRadius - 8f), DialRadius, player, shiftLight || (limiter && blink), tach.darkFace);
                DrawGear(new Vector2(left.x + 46f, left.y + 46f), 36f, gear, gearScale, shiftLight);
                Title(new Rect(left.x + 88f, left.y + 12f, left.width - 94f, 44f), speed, 36, Color.white, TextAnchor.MiddleCenter);
                Text(new Rect(left.x + 88f, left.y + 56f, left.width - 94f, 18f), "KM/H", 11, UiTheme.TextDim, TextAnchor.MiddleCenter);
            }
            else
            {
                DrawRpmBar(new Rect(left.x, left.y - 44f, right.xMax - left.x, 36f), player, shiftLight || (limiter && blink));
                DrawGear(new Vector2(cx, left.y + 46f), GearRadius, gear, gearScale, shiftLight);
                Title(new Rect(left.x, left.y + 8f, left.width, 54f), speed, 46, Color.white, TextAnchor.MiddleCenter);
                Text(new Rect(left.x, left.y + 62f, left.width, 18f), "KM/H", 11, UiTheme.TextDim, TextAnchor.MiddleCenter);
            }

            float x = right.x + 14f;
            float w = right.width - 28f;
            if (spec.hasTurbo)
            {
                // Pressão de largada (injeção programável): vale no two-step e, depois de soltar o
                // two-step, na rampa da 1ª marcha.
                RunState rs = player.state;
                bool launchCap = spec.hasLaunchBoost && spec.launchBoostBar < spec.targetBoostBar - 0.01f &&
                                 (rs == null || !rs.launched ||
                                  (rs.gear <= 1 && rs.launchedOnTwoStep &&
                                   (spec.launchBoostRampSec >= TuningRules.LaunchBoostRampHoldSec - 0.001f || rs.time < spec.launchBoostRampSec)));
                // Acima da pressão segura do miolo a junta corre risco: número e barra em laranja.
                bool overSafe = player.BoostOverSafe;
                Color boostColor = overSafe ? UiTheme.Orange : UiTheme.Blue;
                float ty = right.y + (stacked ? -1f : 4f);
                float barH = stacked ? 6f : 8f;
                Text(new Rect(x, ty + 2f, w, 22f), launchCap ? "TURBO · LARG." : "TURBO", 11, UiTheme.TextDim, TextAnchor.MiddleLeft);
                Title(new Rect(x, ty, w, 24f), Seconds(Mathf.Max(0f, player.BoostBar), 2) + " bar", 19, boostColor, TextAnchor.MiddleRight);
                float maxBoost = Mathf.Max(0.3f, spec.targetBoostBar);
                var bar = new Rect(x, ty + (stacked ? 24f : 26f), w, barH);
                UiSkin.Fill(bar, new Color(1f, 1f, 1f, 0.10f), barH * 0.5f);
                float filled = w * Mathf.Clamp01(player.BoostBar / maxBoost);
                if (filled > 1f) UiSkin.Fill(new Rect(x, bar.y, Mathf.Max(8f, filled), barH), boostColor, barH * 0.5f);
                // Marca da pressão segura do miolo.
                if (spec.safeBoostBar < maxBoost)
                    UiSkin.Flat(new Rect(x + w * spec.safeBoostBar / maxBoost - 1f, bar.y - (stacked ? 3f : 4f), 2f, barH + (stacked ? 6f : 8f)), new Color(1f, 0.35f, 0.25f));
            }

            if (nitro)
            {
                // Bloco do nitro, igual ao do turbo: ARMADO antes de abrir, os cavalos enquanto aberto.
                // A barra acende inteira com ele aberto (o jogo não tem tamanho de garrafa para esvaziar).
                bool open = player.NitroOpen;
                float ny = right.y + (stacked ? 30f : 4f);
                float barH = stacked ? 6f : 8f;
                Text(new Rect(x, ny + 2f, w, 22f), "NITRO", 11, UiTheme.TextDim, TextAnchor.MiddleLeft);
                Title(new Rect(x, ny, w, 24f),
                    open ? "+" + Mathf.RoundToInt(player.NitroCv) + " cv" : (player.NitroArmed ? "ARMADO" : "FECHADO"),
                    19, open ? NitroColor : UiTheme.TextDim, TextAnchor.MiddleRight);
                var bar = new Rect(x, ny + (stacked ? 24f : 26f), w, barH);
                UiSkin.Fill(bar, new Color(1f, 1f, 1f, 0.10f), barH * 0.5f);
                if (open)
                {
                    float pulse = 0.78f + 0.22f * Mathf.Sin(Time.unscaledTime * 18f);
                    UiSkin.Fill(bar, UiTheme.WithAlpha(NitroColor, pulse), barH * 0.5f);
                }

                if (!player.launched) nitroFlashed = false;
                if (open && !nitroFlashed)
                {
                    nitroFlashed = true;
                    nitroFlashUntil = Time.unscaledTime + 1.1f;
                }
            }

            // Com turbo e nitro, a linha do 2-step desce e some depois da largada (dá lugar ao tempo).
            float twoStepY = stacked ? 64f : 42f;
            bool twoStepLine = spec.hasTwoStep && !(stacked && (player.launched || hintShown));

            if (twoStepLine)
            {
                bool on = input == null || input.TwoStepOn;
                bool active = player.state != null && player.state.twoStepActive;
                bool keyboard = input == null || !input.TouchUiVisible;
                Text(new Rect(x, right.y + twoStepY, w, 20f), (keyboard ? "[T] " : "") + "2-step " + Mathf.RoundToInt(spec.twoStepRpm) +
                    " · " + (on ? "LIGADO" : "desligado"), 12,
                    active ? UiTheme.Orange : (on ? Color.white : UiTheme.TextFaint), TextAnchor.MiddleLeft);
            }

            if (player.launched && player.state != null)
            {
                float elapsed = player.state.finished ? player.state.finishTime : player.state.ElapsedTime;
                Text(new Rect(x, right.y + 64f, w, 22f), "TEMPO", 11, UiTheme.TextDim, TextAnchor.MiddleLeft);
                Title(new Rect(x, right.y + 62f, w, 24f), Seconds(Mathf.Max(0f, elapsed), 3) + " s", 19, Color.white, TextAnchor.MiddleRight);
            }
            else if (hintShown)
            {
                // Dica do mecânico: o giro em que este carro, com este pneu, sai melhor (marcado em verde).
                bool close = Mathf.Abs(player.Rpm - launchHintRpm) < 350f;
                Text(new Rect(x, right.y + 64f, w, 22f), "Largar a ~" + Mathf.RoundToInt(launchHintRpm / 100f) * 100 + " rpm", 14,
                    close ? UiTheme.Green : UiTheme.Yellow, TextAnchor.MiddleLeft);
            }

            if (shiftLight && session.Phase == RacePhase.Running && !session.Setup.autoShift && blink)
                Title(new Rect(right.x - 20f, right.y - (tach != null ? 52f : 96f), right.width + 40f, 46f), "TROCA!", 38, UiTheme.Blue, TextAnchor.MiddleCenter);
            // Aviso curto na hora em que o nitro abre, em cima do conta-giros.
            float flashLeft = nitroFlashUntil - Time.unscaledTime;
            if (flashLeft > 0f && session.Phase == RacePhase.Running)
            {
                float fade = Mathf.Clamp01(flashLeft / 0.35f);
                Title(new Rect(cx - 220f, dashTop - 56f, 440f, 50f), "NITRO!", 42,
                    UiTheme.WithAlpha(Color.Lerp(NitroColor, Color.white, fade), fade), TextAnchor.MiddleCenter);
            }

            if (player.state != null && player.state.wheelSpinning && session.Phase == RacePhase.Running)
                Title(new Rect(cx - 250f, 100f, 500f, 26f), "PATINANDO!", 21, UiTheme.Yellow, TextAnchor.MiddleCenter);
        }

        /// <summary>A marcha num disco escuro com anel aceso: ciano, e dourado com clarão na hora de trocar.</summary>
        private void DrawGear(Vector2 center, float radius, string gear, float gearScale, bool shiftLight)
        {
            Color ring = shiftLight ? UiTheme.Yellow : UiTheme.Blue;
            UiSkin.Halo(new Rect(center.x - radius * 1.7f, center.y - radius * 1.7f, radius * 3.4f, radius * 3.4f),
                new Color(ring.r, ring.g, ring.b, shiftLight ? 0.75f : 0.38f));
            UiSkin.Disc(center, radius, new Color(0.02f, 0.04f, 0.09f, 0.94f));
            UiSkin.Ring(center, radius, Mathf.Max(3f, radius * 0.085f), ring);
            Title(new Rect(center.x - radius * 1.5f, center.y - radius * 1.5f, radius * 3f, radius * 3f), gear,
                Mathf.RoundToInt(radius * 1.16f * gearScale), Color.white, TextAnchor.MiddleCenter);
        }

        /// <summary>
        /// Painel digital de série (carro sem o conta-giros de arrancada): o giro numa barra, com a
        /// faixa vermelha perto do corte, a marca verde do giro de largada e o número ao lado.
        /// </summary>
        private void DrawRpmBar(Rect rect, RaceLane player, bool lampOn)
        {
            VehicleSpec spec = player.spec;
            float maxRpm = Mathf.Max(1000f, spec.revLimitRpm);

            // A barra tem um pouco de inércia, como o ponteiro.
            float now = Time.unscaledTime;
            float dt = Mathf.Clamp(now - needleTime, 0f, 0.1f);
            needleTime = now;
            needleRpm = Mathf.Lerp(needleRpm, player.Rpm, 1f - Mathf.Exp(-30f * dt));

            UiSkin.Glass(rect, rect.height * 0.5f);
            if (lampOn) UiSkin.Glow(rect, new Color(UiTheme.Blue.r, UiTheme.Blue.g, UiTheme.Blue.b, 0.8f), 18f);

            const float numberWidth = 118f;
            var track = new Rect(rect.x + 16f, rect.y + rect.height * 0.5f - 6f, rect.width - 32f - numberWidth, 12f);
            UiSkin.Fill(track, new Color(1f, 1f, 1f, 0.10f), 6f);
            // Faixa vermelha: os últimos 8% antes do corte de giro.
            float redFrom = track.x + track.width * RedZoneStart;
            UiSkin.Fill(new Rect(redFrom, track.y, track.xMax - redFrom, track.height), new Color(1f, 0.25f, 0.20f, 0.45f),
                new Vector4(0f, 6f, 6f, 0f));

            float t = Mathf.Clamp01(needleRpm / maxRpm);
            float filled = track.width * t;
            if (filled > 1f)
            {
                Color fill = lampOn ? Color.white : (t >= RedZoneStart ? UiTheme.Red : UiTheme.Blue);
                UiSkin.Gradient(new Rect(track.x, track.y, Mathf.Max(12f, filled), track.height), fill,
                    new Color(fill.r * 0.6f, fill.g * 0.6f, fill.b * 0.6f, 1f), 6f);
            }

            // Marcas de 1000 em 1000 rpm.
            for (float rpm = 1000f; rpm < maxRpm - 1f; rpm += 1000f)
                UiSkin.Flat(new Rect(track.x + track.width * rpm / maxRpm - 0.5f, track.y + 2f, 1f, track.height - 4f), new Color(0f, 0f, 0f, 0.45f));

            // Marca verde: o giro bom de largada, enquanto o carro está alinhando.
            if (launchHintRpm > 0f && !player.launched && player.stage != LaneStage.Burnout)
                UiSkin.Fill(new Rect(track.x + track.width * Mathf.Clamp01(launchHintRpm / maxRpm) - 2.5f, track.y - 5f, 5f, track.height + 10f),
                    new Color(0.3f, 1f, 0.4f), 2.5f);

            Title(new Rect(track.xMax + 6f, rect.y, numberWidth - 46f, rect.height), (Mathf.RoundToInt(player.Rpm / 10f) * 10).ToString(), 20,
                lampOn ? UiTheme.Blue : Color.white, TextAnchor.MiddleRight);
            Text(new Rect(rect.xMax - 50f, rect.y + 1f, 40f, rect.height), "RPM", 11, UiTheme.TextDim, TextAnchor.MiddleLeft);
        }

        /// <summary>
        /// Conta-giros redondo (texturas em <see cref="TachometerArt"/>): shift light na haste, aro,
        /// números de 1000 em 1000, visor digital, marca do giro de largada e o ponteiro.
        /// </summary>
        private void DrawTachometer(Vector2 center, float radius, RaceLane player, bool lampOn, bool darkFace)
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

            GUI.DrawTexture(Square(center, radius), TachometerArt.Face(thousands, spec.revLimitRpm, darkFace));

            Color ink = darkFace ? new Color(0.95f, 0.96f, 0.98f) : new Color(0.07f, 0.07f, 0.08f);
            int numberSize = Mathf.RoundToInt(radius * 0.21f);
            for (int k = 0; k <= thousands; k++)
            {
                Vector2 at = TachometerArt.Polar(center, radius * TachometerArt.NumberRadius, TachometerArt.AngleFor(k * 1000f, maxRpm));
                PlainText(new Rect(at.x - 20f, at.y - 14f, 40f, 28f), k.ToString(), numberSize, ink, TextAnchor.MiddleCenter);
            }

            PlainText(new Rect(center.x - 40f, center.y + radius * 0.22f, 80f, 16f), "x1000 rpm", Mathf.RoundToInt(radius * 0.11f),
                darkFace ? new Color(0.62f, 0.66f, 0.72f) : new Color(0.35f, 0.35f, 0.38f), TextAnchor.MiddleCenter);

            // Visor digital no canto vazio da escala, onde a foto tem a caixinha de ajuste.
            var display = new Rect(center.x + radius * 0.34f, center.y - radius * 0.38f, radius * 0.56f, radius * 0.60f);
            UiSkin.Fill(display, darkFace ? new Color(0.36f, 0.38f, 0.44f) : new Color(0.22f, 0.22f, 0.25f), 4f);
            UiSkin.Fill(new Rect(display.x + 1f, display.y + 1f, display.width - 2f, display.height - 2f), new Color(0.03f, 0.04f, 0.06f), 3f);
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
                    UiSkin.Flat(new Rect(center.x - radius * 0.03f, center.y - radius, radius * 0.06f, radius * 0.16f), new Color(0.3f, 1f, 0.4f)));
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
            var bar = new Rect(safeLeft + 26f, 108f, 302f, 18f);
            TireBarRect = new Rect(safeLeft + 12f, 80f, 330f, 58f);
            UiSkin.Glass(TireBarRect, 12f);

            float zoneStart = bar.x + bar.width * spec.tireOptTempMin;
            float zoneEnd = bar.x + bar.width * spec.tireOptTempMax;
            UiSkin.Fill(bar, new Color(0.16f, 0.36f, 0.75f), 9f);
            UiSkin.Fill(new Rect(zoneEnd, bar.y, bar.xMax - zoneEnd, bar.height), new Color(0.88f, 0.22f, 0.17f), new Vector4(0f, 9f, 9f, 0f));
            UiSkin.Flat(new Rect(zoneStart, bar.y, zoneEnd - zoneStart, bar.height), new Color(0.2f, 0.82f, 0.36f));
            UiSkin.Stroke(bar, new Color(1f, 1f, 1f, 0.18f), 1f, 9f);

            float marker = bar.x + bar.width * Mathf.Clamp01(player.tireTemp01);
            UiSkin.Fill(new Rect(marker - 4f, bar.y - 5f, 8f, bar.height + 10f), new Color(0f, 0f, 0f, 0.7f), 4f);
            UiSkin.Fill(new Rect(marker - 2.5f, bar.y - 4f, 5f, bar.height + 8f), Color.white, 2.5f);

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

            var bar = new Rect(safeLeft + 26f, 108f, 302f, 18f);
            var plate = new Rect(safeLeft + 12f, 80f, 330f, 58f);
            UiSkin.Glass(plate, 12f);
            if (critical) UiSkin.Stroke(plate, new Color(red.r, red.g, red.b, blink ? 0.9f : 0.4f), 2f, 12f);
            CornerBar(bar, st.Distress, fill);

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

            Title(new Rect(cx - 300f, 130f, 600f, 54f), "FREANDO", 44, blink ? Color.white : new Color(1f, 0.3f, 0.2f), TextAnchor.MiddleCenter);
            if (player.parachuteRequired && !player.spec.hasParachute && blink)
                Title(new Rect(cx - 400f, 186f, 800f, 40f), "SEM PARAQUEDAS!", 30, new Color(1f, 0.85f, 0.2f), TextAnchor.MiddleCenter);

            // Quanto resta de área de escape.
            var bar = new Rect(safeLeft + 26f, 108f, 302f, 14f);
            UiSkin.Glass(new Rect(safeLeft + 12f, 80f, 330f, 52f), 12f);
            float fraction = Mathf.Clamp01(remaining / Mathf.Max(1f, session.ShutdownLengthM));
            CornerBar(bar, fraction, fraction > 0.3f ? new Color(0.3f, 0.85f, 0.4f) : new Color(1f, 0.3f, 0.2f));
            Text(new Rect(bar.x, bar.y - 25f, bar.width, 20f), "ÁREA DE ESCAPE · " + Mathf.RoundToInt(remaining) + " m", 13, Color.white, TextAnchor.MiddleLeft);
        }

        /// <summary>Barra arredondada das caixas do canto (motor, área de escape).</summary>
        private static void CornerBar(Rect bar, float value01, Color fill)
        {
            float radius = bar.height * 0.5f;
            UiSkin.Fill(bar, new Color(1f, 1f, 1f, 0.10f), radius);
            float width = bar.width * Mathf.Clamp01(value01);
            if (width > 1f) UiSkin.Fill(new Rect(bar.x, bar.y, Mathf.Max(bar.height, width), bar.height), fill, radius);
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
                Pedal(RaceTouchLayout.Throttle, "ACELERADOR", UiTheme.Blue, false, input.IsHeld(RaceTouchLayout.Throttle));
            if (phase == RacePhase.Staging || phase == RacePhase.Tree)
                Pedal(RaceTouchLayout.Brake, "FREIO · EMBREAGEM\nsolte para largar", UiTheme.Orange, true, input.IsHeld(RaceTouchLayout.Brake));
            if (phase == RacePhase.Running && !session.Setup.autoShift)
                ShiftButton(RaceTouchLayout.Shift, session.Player.ShiftLight, input.IsHeld(RaceTouchLayout.Shift));
            // Carro dando sinal de quebra: o freio volta como "tirar o pé" (desiste e salva o carro).
            RunState st = session.Player.state;
            if (phase == RacePhase.Running && st != null && st.symptomLevel >= 1 && !st.broken && !st.finished &&
                !session.Player.gaveUp)
                Pedal(RaceTouchLayout.Brake, "TIRAR O PÉ\nsalva o motor", st.symptomLevel >= 2 ? UiTheme.Red : UiTheme.Orange, true,
                    input.IsHeld(RaceTouchLayout.Brake));

            if (phase == RacePhase.Burnout) TouchButton(RaceTouchLayout.Action, "ALINHAR", session.Player.TireInIdealZone);
            else if (phase == RacePhase.Shutdown && session.Player.stage == LaneStage.Done) TouchButton(RaceTouchLayout.Action, "PULAR", false);
        }

        /// <summary>Botão de toque comum (alinhar, pular, 2-step): vidro, e dourado quando é a hora dele.</summary>
        private void TouchButton(Rect normalized, string label, bool highlighted)
        {
            Rect rect = RaceTouchLayout.ToGui(normalized, safeGui);
            float radius = Mathf.Min(18f, rect.height * 0.3f);
            if (highlighted)
            {
                UiSkin.Glow(rect, new Color(UiTheme.Yellow.r, UiTheme.Yellow.g, UiTheme.Yellow.b, 0.55f), 16f);
                UiSkin.Gradient(rect, new Color(1f, 0.88f, 0.48f, 0.94f), new Color(0.95f, 0.62f, 0.02f, 0.94f), radius);
                UiSkin.Stroke(rect, new Color(1f, 0.96f, 0.8f, 0.8f), 1.5f, radius);
                PlainTitle(rect, label, 20, UiTheme.Dark, TextAnchor.MiddleCenter);
                return;
            }

            UiSkin.Glass(rect, radius, 0.62f);
            UiSkin.Stroke(rect, new Color(0.63f, 0.78f, 1f, 0.45f), 1.5f, radius);
            Title(rect, label, 20, Color.white, TextAnchor.MiddleCenter);
        }

        /// <summary>
        /// Pedal de toque: placa de vidro com anel aceso na cor do pedal e as travessas da sapata no
        /// meio. O acelerador é alto e estreito, o freio/embreagem é largo. Apertado, acende inteiro.
        /// </summary>
        private void Pedal(Rect normalized, string label, Color color, bool wide, bool held)
        {
            Rect area = RaceTouchLayout.ToGui(normalized, safeGui);
            float labelHeight = label.IndexOf('\n') >= 0 ? 40f : 24f;
            float available = area.height - labelHeight - 6f;
            float height = Mathf.Min(available, wide ? area.width * 0.62f : area.width * 0.95f);
            float width = Mathf.Min(area.width, wide ? height * 1.25f : height * 0.70f);
            var plate = new Rect(area.x + (area.width - width) * 0.5f, area.y + (available - height) * 0.5f + (held ? 3f : 0f), width, height);
            float radius = Mathf.Min(24f, width * 0.22f);

            UiSkin.Glow(plate, new Color(color.r, color.g, color.b, held ? 0.85f : 0.45f), held ? 20f : 14f);
            if (!held) UiSkin.Fill(new Rect(plate.x, plate.y + 5f, plate.width, plate.height), new Color(0f, 0f, 0f, 0.45f), radius);
            UiSkin.Gradient(plate, held ? new Color(color.r * 0.55f, color.g * 0.55f, color.b * 0.55f, 0.92f) : new Color(0.16f, 0.24f, 0.38f, 0.84f),
                held ? new Color(color.r * 0.22f, color.g * 0.22f, color.b * 0.22f, 0.94f) : new Color(0.04f, 0.06f, 0.12f, 0.88f), radius);
            UiSkin.Stroke(plate, color, held ? 3.5f : 2.5f, radius);
            UiSkin.Flat(new Rect(plate.x + radius, plate.y + 3f, plate.width - radius * 2f, 1f), new Color(1f, 1f, 1f, 0.25f));

            // Travessas da sapata do pedal.
            float inset = width * 0.21f;
            float top = plate.y + height * 0.16f;
            float span = height * 0.68f;
            int bars = Mathf.Clamp(Mathf.RoundToInt(span / 17f), 3, 9);
            float pitch = span / bars;
            float thick = pitch * 0.46f;
            Color lit = held ? Color.white : color;
            for (int i = 0; i < bars; i++)
                UiSkin.Fill(new Rect(plate.x + inset, top + i * pitch + (pitch - thick) * 0.5f, width - inset * 2f, thick),
                    new Color(lit.r, lit.g, lit.b, held ? 0.95f : 0.85f), thick * 0.5f);

            Text(new Rect(area.x - 30f, area.yMax - labelHeight, area.width + 60f, labelHeight), label, 13, Color.white, TextAnchor.MiddleCenter);
        }

        /// <summary>
        /// Botão da troca de marcha: redondo e dourado, com a seta para cima. Quando a shift light
        /// acende ele pulsa com um clarão em volta.
        /// </summary>
        private void ShiftButton(Rect normalized, bool shiftNow, bool held)
        {
            Rect area = RaceTouchLayout.ToGui(normalized, safeGui);
            const float labelHeight = 22f;
            float radius = Mathf.Min(area.width, area.height - labelHeight - 4f) * 0.5f;
            var center = new Vector2(area.x + area.width * 0.5f, area.y + radius + (held ? 3f : 0f));
            float pulse = shiftNow ? 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 18f) : 0f;

            float halo = radius * (shiftNow ? 2.1f + 0.25f * pulse : 1.6f);
            UiSkin.Halo(new Rect(center.x - halo, center.y - halo, halo * 2f, halo * 2f),
                new Color(UiTheme.Yellow.r, UiTheme.Yellow.g, UiTheme.Yellow.b, shiftNow ? 0.75f + 0.25f * pulse : 0.40f));
            if (!held) UiSkin.Disc(new Vector2(center.x, center.y + 6f), radius, new Color(0.45f, 0.27f, 0f, 1f));
            var face = new Rect(center.x - radius, center.y - radius, radius * 2f, radius * 2f);
            Color top = shiftNow ? Color.Lerp(new Color(1f, 0.90f, 0.54f, 1f), Color.white, pulse * 0.7f) : new Color(1f, 0.90f, 0.54f, 1f);
            UiSkin.Gradient(face, top, held ? new Color(0.75f, 0.46f, 0f, 1f) : new Color(0.93f, 0.58f, 0f, 1f), radius);
            UiSkin.Ring(center, radius, 2f, new Color(1f, 0.97f, 0.82f, 0.85f));
            UiSkin.Ring(center, radius + 5f, 3f, new Color(UiTheme.Yellow.r, UiTheme.Yellow.g, UiTheme.Yellow.b, shiftNow ? 0.55f + 0.4f * pulse : 0.25f));
            float arrow = radius * 1.25f;
            UiSkin.Chevron(new Rect(center.x - arrow * 0.5f, center.y - arrow * 0.56f, arrow, arrow), UiTheme.Dark);

            Text(new Rect(area.x, area.yMax - labelHeight, area.width, labelHeight), "TROCA", 13, Color.white, TextAnchor.MiddleCenter);
        }

        // ---------------------------------------------------------------- resultado

        private void DrawResult(DragRaceSession session)
        {
            RaceResult result = session.Result;
            if (result == null) return;

            Rect panel = ResultLayout.Panel(virtualWidth, VirtualHeight, safeLeft, safeRight);
            Color mood = result.playerWon ? new Color(0.3f, 1f, 0.45f) : (session.Setup.IsSolo ? UiTheme.Blue : new Color(1f, 0.35f, 0.3f));
            UiSkin.Glow(panel, new Color(mood.r, mood.g, mood.b, 0.30f), 18f);
            UiSkin.Glass(panel, 16f, 0.90f);
            UiSkin.Stroke(panel, new Color(mood.r, mood.g, mood.b, 0.55f), 1.5f, 16f);

            // Faixa de resultado atravessando o topo do painel: VITÓRIA / DERROTA em letra grande e
            // escura sobre a cor do resultado, com o resto da manchete ("por 0,931 s") ao lado.
            const float bannerHeight = 64f;
            var banner = new Rect(panel.x, panel.y, panel.width, bannerHeight);
            Color bannerTop = result.playerWon ? new Color(0.42f, 0.96f, 0.56f)
                : (session.Setup.IsSolo ? new Color(0.45f, 0.80f, 1f) : new Color(1f, 0.48f, 0.42f));
            Color bannerBottom = result.playerWon ? new Color(0.13f, 0.66f, 0.32f)
                : (session.Setup.IsSolo ? new Color(0.16f, 0.50f, 0.86f) : new Color(0.80f, 0.20f, 0.18f));
            UiSkin.Fill(banner, bannerBottom, new Vector4(16f, 16f, 0f, 0f));
            UiSkin.Fill(new Rect(banner.x, banner.y, banner.width, bannerHeight * 0.55f), bannerTop, new Vector4(16f, 16f, 0f, 0f));
            UiSkin.Flat(new Rect(banner.x, banner.yMax - 2f, banner.width, 2f), new Color(0f, 0f, 0f, 0.35f));

            string big, rest;
            SplitHeadline(result.headline, out big, out rest);
            // A manchete entra crescendo e os números principais contam de zero até o valor.
            float grow = feel != null ? feel.BannerScale : 1f;
            float bigSize = 46f * grow, restSize = 24f * grow;
            if (bigSize >= 1f)
            {
                const float gap = 14f;
                float total = DisplayWidth(big, Mathf.RoundToInt(bigSize)) + (rest.Length > 0 ? gap + DisplayWidth(rest, Mathf.RoundToInt(restSize)) : 0f);
                float fit = Mathf.Min(1f, (panel.width - 48f) / Mathf.Max(1f, total));
                int bigPx = Mathf.Max(1, Mathf.RoundToInt(bigSize * fit));
                int restPx = Mathf.Max(1, Mathf.RoundToInt(restSize * fit));
                float bigWidth = DisplayWidth(big, bigPx);
                float restWidth = rest.Length > 0 ? DisplayWidth(rest, restPx) : 0f;
                float x = panel.x + (panel.width - bigWidth - (rest.Length > 0 ? gap + restWidth : 0f)) * 0.5f;
                Color ink = new Color(0.03f, 0.10f, 0.06f);
                PlainTitle(new Rect(x, banner.y, bigWidth + 8f, bannerHeight), big, bigPx, ink, TextAnchor.MiddleLeft);
                if (rest.Length > 0)
                    PlainTitle(new Rect(x + bigWidth + gap, banner.y + 8f, restWidth + 8f, bannerHeight - 8f), rest, restPx, ink, TextAnchor.MiddleLeft);
            }

            float count = feel != null ? feel.Count01 : 1f;

            LaneResult mine = result.Player;
            LaneResult theirs = result.Opponent;
            float labelX = panel.x + 40f;
            float mineX = panel.x + panel.width * 0.4125f;
            float theirsX = panel.x + panel.width * 0.70f;
            float y = panel.y + 78f;

            float nameWidth = theirsX - mineX - 14f;
            TitleFit(new Rect(mineX, y, nameWidth, 24f), mine.driverName, 18, UiTheme.Blue);
            if (theirs != null) TitleFit(new Rect(theirsX, y, Mathf.Min(nameWidth, panel.xMax - theirsX - 16f), 24f), theirs.driverName, 18, UiTheme.Orange);
            y += 24f;
            Text(new Rect(mineX, y, 220f, 20f), mine.carName, 13, new Color(0.8f, 0.8f, 0.8f), TextAnchor.MiddleLeft);
            if (theirs != null) Text(new Rect(theirsX, y, 220f, 20f), theirs.carName, 13, new Color(0.8f, 0.8f, 0.8f), TextAnchor.MiddleLeft);
            y += 30f;

            // Quanto mais parciais a pista tem, mais juntas ficam as linhas: o desgaste e a dica do pé
            // continuam cabendo embaixo.
            int rowCount = 7 + (session.Setup.distance != RaceDistance.M201 ? 1 : 0) + (session.Setup.distance == RaceDistance.M804 ? 1 : 0);
            float keyRow = UiScale.Large ? 48f : 42f;
            resultRowStep = Mathf.Min(UiScale.Large ? 35f : 30f, (panel.yMax - 40f - 26f - keyRow - y) / rowCount);

            Row("Reação", Reaction(mine), theirs != null ? Reaction(theirs) : null, labelX, mineX, theirsX, ref y);
            Row("Saída do feixe (30 cm)", LapTime(mine.DisplayRolloutTime), theirs != null ? LapTime(theirs.DisplayRolloutTime) : null, labelX, mineX, theirsX, ref y);
            Row("60 pés", LapTime(mine.time60ft), theirs != null ? LapTime(theirs.time60ft) : null, labelX, mineX, theirsX, ref y);
            if (session.Setup.distance != RaceDistance.M201)
                Row("Parcial 201 m", LapTime(mine.time201), theirs != null ? LapTime(theirs.time201) : null, labelX, mineX, theirsX, ref y);
            if (session.Setup.distance == RaceDistance.M804)
                Row("Parcial 402 m", LapTime(mine.time402), theirs != null ? LapTime(theirs.time402) : null, labelX, mineX, theirsX, ref y);
            KeyRow("Tempo de pista (" + session.Setup.distance.ToLabel() + ")", LapTime(mine.elapsedTime, count),
                theirs != null ? LapTime(theirs.elapsedTime, count) : null, labelX, mineX, theirsX, ref y);
            Row("Velocidade final", Speed(mine, count), theirs != null ? Speed(theirs, count) : null, labelX, mineX, theirsX, ref y);
            Row("Total (reação + saída + pista)", LapTime(mine.totalTime), theirs != null ? LapTime(theirs.totalTime) : null, labelX, mineX, theirsX, ref y);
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

        /// <summary>"Vitória por 0,931 s" vira "VITÓRIA" + "por 0,931 s"; "Puxada válida: ..." vira o título + o resto.</summary>
        private static void SplitHeadline(string headline, out string big, out string rest)
        {
            headline = headline ?? "";
            big = headline;
            rest = "";
            if (headline.StartsWith("Vitória") || headline.StartsWith("Derrota"))
            {
                big = headline.Substring(0, 7);
                rest = headline.Substring(7).Trim(' ', '—');
            }
            else
            {
                int colon = headline.IndexOf(": ");
                if (colon > 0)
                {
                    big = headline.Substring(0, colon);
                    rest = headline.Substring(colon + 2);
                }
            }

            big = big.ToUpperInvariant();
        }

        /// <summary>A linha do tempo de pista: mais alta, com fundo, o seu tempo grande e em amarelo.</summary>
        private void KeyRow(string label, string mine, string theirs, float labelX, float mineX, float theirsX, ref float y)
        {
            bool large = UiScale.Large;
            float height = large ? 46f : 40f;
            UiSkin.Flat(new Rect(labelX - 12f, y - 2f, theirsX + 232f - labelX, height), new Color(1f, 0.77f, 0.20f, 0.09f));
            Text(new Rect(labelX, y, mineX - labelX - 8f, height - 4f), label, large ? 16 : 15, UiTheme.TextDim, TextAnchor.MiddleLeft);
            Title(new Rect(mineX, y, theirsX - mineX - 8f, height - 4f), mine, large ? 36 : 32, UiTheme.Yellow, TextAnchor.MiddleLeft);
            if (theirs != null) Title(new Rect(theirsX, y, 220f, height - 4f), theirs, large ? 27 : 24, new Color(1f, 1f, 1f, 0.82f), TextAnchor.MiddleLeft);
            y += height + 2f;
        }

        /// <summary>Altura de cada linha comum do painel de resultado (ver DrawResult).</summary>
        private float resultRowStep = 30f;

        private void Row(string label, string mine, string theirs, float labelX, float mineX, float theirsX, ref float y)
        {
            // Na interface ampliada o painel tem a tela inteira de altura: as linhas respiram mais.
            bool large = UiScale.Large;
            UiSkin.Flat(new Rect(labelX, y - 2f, theirsX + 220f - labelX, 1f), new Color(1f, 1f, 1f, 0.07f));
            Text(new Rect(labelX, y, mineX - labelX - 8f, 26f), label, large ? 16 : 15, UiTheme.TextDim, TextAnchor.MiddleLeft);
            Title(new Rect(mineX, y, 220f, 26f), mine, large ? 21 : 19, Color.white, TextAnchor.MiddleLeft);
            if (theirs != null) Title(new Rect(theirsX, y, 220f, 26f), theirs, large ? 21 : 19, Color.white, TextAnchor.MiddleLeft);
            y += resultRowStep;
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
            if (labelStyle == null)
            {
                labelStyle = new GUIStyle(GUI.skin.label);
                UiFonts.Apply(labelStyle, true);
                labelStyle.wordWrap = true;
                labelStyle.richText = false;
                labelStyle.clipping = TextClipping.Overflow;
                labelStyle.padding = new RectOffset(0, 0, 0, 0);

                displayStyle = new GUIStyle(labelStyle);
                UiFonts.ApplyDisplay(displayStyle);
            }
        }

        /// <summary>Luz do pinheirinho: redonda, com clarão em volta quando acesa.</summary>
        private static void Bulb(float cx, float cy, float radius, Color color, bool on)
        {
            var center = new Vector2(cx, cy);
            if (on) UiSkin.Halo(new Rect(cx - radius * 2.6f, cy - radius * 2.6f, radius * 5.2f, radius * 5.2f), new Color(color.r, color.g, color.b, 0.85f));
            UiSkin.Disc(center, radius, on ? color : new Color(0.13f, 0.15f, 0.20f));
            if (on) UiSkin.Disc(new Vector2(cx - radius * 0.28f, cy - radius * 0.30f), radius * 0.34f, new Color(1f, 1f, 1f, 0.55f));
            else UiSkin.Ring(center, radius, 1f, new Color(1f, 1f, 1f, 0.10f));
        }

        /// <summary>Texto sem sombra (no mostrador branco do conta-giros).</summary>
        private void PlainText(Rect rect, string text, int size, Color color, TextAnchor anchor)
        {
            Draw(displayStyle, UiFonts.Scaled(size, true), rect, text, color, anchor, false);
        }

        /// <summary>Texto comum, com sombra para ficar legível por cima da pista.</summary>
        private void Text(Rect rect, string text, int size, Color color, TextAnchor anchor)
        {
            Draw(labelStyle, UiFonts.Scaled(size, false), rect, text, color, anchor, true);
        }

        /// <summary>Título ou número: fonte condensada e inclinada, com sombra.</summary>
        private void Title(Rect rect, string text, int size, Color color, TextAnchor anchor)
        {
            Draw(displayStyle, UiFonts.Scaled(size, true), rect, text, color, anchor, true);
        }

        /// <summary>Título sem sombra (texto escuro em cima de botão dourado).</summary>
        private void PlainTitle(Rect rect, string text, int size, Color color, TextAnchor anchor)
        {
            Draw(displayStyle, UiFonts.Scaled(size, true), rect, text, color, anchor, false);
        }

        private float DisplayWidth(string text, int size)
        {
            displayStyle.fontSize = UiFonts.Scaled(size, true);
            displayStyle.wordWrap = false;
            float width = displayStyle.CalcSize(new GUIContent(text)).x;
            displayStyle.wordWrap = true;
            return width;
        }

        /// <summary>Título numa linha só: nome comprido diminui a letra e, no limite, termina em reticências.</summary>
        private void TitleFit(Rect rect, string text, int size, Color color)
        {
            if (string.IsNullOrEmpty(text)) return;
            int pixels = UiFonts.Scaled(size, true);
            int min = Mathf.CeilToInt(pixels * 0.75f);
            bool wrap = displayStyle.wordWrap;
            displayStyle.wordWrap = false;
            while (pixels > min && LineWidth(displayStyle, pixels, text) > rect.width) pixels--;
            if (LineWidth(displayStyle, pixels, text) > rect.width)
            {
                int keep = text.Length - 1;
                while (keep > 1 && LineWidth(displayStyle, pixels, text.Substring(0, keep).TrimEnd() + "…") > rect.width) keep--;
                text = text.Substring(0, keep).TrimEnd() + "…";
            }

            Draw(displayStyle, pixels, rect, text, color, TextAnchor.MiddleLeft, true);
            displayStyle.wordWrap = wrap;
        }

        private static readonly GUIContent measure = new GUIContent();

        private static float LineWidth(GUIStyle style, int pixels, string text)
        {
            style.fontSize = pixels;
            measure.text = text;
            return style.CalcSize(measure).x;
        }

        private static void Draw(GUIStyle style, int size, Rect rect, string text, Color color, TextAnchor anchor, bool shadow)
        {
            if (string.IsNullOrEmpty(text) || size < 1) return;
            style.fontSize = size;
            style.alignment = anchor;
            Color previous = GUI.color;
            if (shadow)
            {
                GUI.color = new Color(0f, 0f, 0f, color.a * 0.85f);
                GUI.Label(new Rect(rect.x + 1.5f, rect.y + 1.5f, rect.width, rect.height), text, style);
            }

            GUI.color = color;
            GUI.Label(rect, text, style);
            GUI.color = previous;
        }

    }
}
