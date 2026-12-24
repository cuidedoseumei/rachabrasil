using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using Unity.Profiling;
using UnityEngine;
#if RB_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using Debug = UnityEngine.Debug;

namespace RachaBrasil.Game
{
    /// <summary>As partes do quadro que o medidor cronometra em separado.</summary>
    public enum PerfSection
    {
        /// <summary>GameApp.Update: navegação, tela do topo, fundo do menu, trabalho pesado aos pedaços.</summary>
        App = 0,
        /// <summary>Desenho dos menus (GameApp.OnGUI).</summary>
        Tela = 1,
        /// <summary>Painel da corrida (RaceHud.OnGUI).</summary>
        Painel = 2,
        /// <summary>Passos da física da corrida (DragRaceManager.Update).</summary>
        Fisica = 3,
        /// <summary>Carros, fumaça e cenário da pista (CameraManager.LateUpdate).</summary>
        Cameras = 4,
        /// <summary>Som (GameAudio.Update).</summary>
        Som = 5,
        /// <summary>Medir texto (largura e altura), dentro da tela e do painel.</summary>
        Medir = 6,
        /// <summary>Escrever texto, dentro da tela e do painel.</summary>
        Texto = 7,
        /// <summary>Retângulos, brilhos e imagens, dentro da tela e do painel.</summary>
        Formas = 8
    }

    /// <summary>
    /// Cronômetro das partes do quadro. Fica sempre compilado e custa dois relógios por parte; quem
    /// lê os números é o <see cref="PerfProbe"/>, que só existe em build de teste.
    /// </summary>
    public static class PerfClock
    {
        public const int Count = 9;
        /// <summary>As seis primeiras somam o quadro; as outras são pedaços da tela e do painel.</summary>
        public const int TopLevel = 6;
        public static readonly string[] Names = { "app", "tela", "painel", "fisica", "cameras", "som", "medir", "texto", "formas" };
        internal static readonly long[] Ticks = new long[Count];
        internal static readonly int[] Calls = new int[Count];

        /// <summary>Só mede com o medidor ligado; sem ele cada chamada é uma comparação.</summary>
        public static bool Enabled;

        public static long Now()
        {
            return Enabled ? Stopwatch.GetTimestamp() : 0L;
        }

        public static void Add(PerfSection section, long since)
        {
            if (!Enabled) return;
            Ticks[(int)section] += Stopwatch.GetTimestamp() - since;
            Calls[(int)section]++;
        }
    }

    /// <summary>
    /// Medidor de desempenho dos builds de teste.
    ///
    ///   F3 (ou a opção "Mostrar desempenho") ... quadro no canto com os quadros por segundo, o pior
    ///       quadro do último segundo e quanto cada parte do jogo gastou.
    ///   -rbPerf na linha de comando, ou "rbperf" no endereço da página (WebGL) ... roteiro
    ///       automático: passa pelas telas principais e faz uma corrida sozinho, escrevendo no log
    ///       uma linha "[RBPERF]" por fase. Com -rbPerfSair o jogo fecha no fim.
    ///
    /// O roteiro não grava o save: usa carros montados só para a medição.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public sealed class PerfProbe : MonoBehaviour
    {
        private const string Tag = "[RBPERF] ";
        private const int Window = 60;

        private sealed class Phase
        {
            public string name;
            public readonly List<float> frames = new List<float>(1024);
            public readonly double[] sectionSum = new double[PerfClock.Count];
            public readonly float[] sectionMax = new float[PerfClock.Count];
            public readonly double[] callSum = new double[PerfClock.Count];
            public double draws, batches, setPass, vertices, gcBytes;
            public long gcHeap;
            public int gcCollections;
        }

        private GameApp app;
        private Phase phase;
        private readonly float[] sectionMs = new float[PerfClock.Count];
        private readonly int[] sectionCalls = new int[PerfClock.Count];
        private readonly float[] windowFrames = new float[Window];
        private readonly float[][] windowSections = new float[PerfClock.Count][];
        private readonly float[][] windowCalls = new float[PerfClock.Count][];
        private int windowIndex;
        private int windowFilled;
        private float overlayAt;
        private string overlayText = "";
        private GUIStyle overlayStyle;
        private bool scripted;
        private int lastGcCount;

        private ProfilerRecorder drawCalls;
        private ProfilerRecorder batches;
        private ProfilerRecorder setPass;
        private ProfilerRecorder vertices;
        private ProfilerRecorder gcAlloc;
        private ProfilerRecorder gcUsed;

        /// <summary>O quadro do canto está à mostra.</summary>
        public bool Visible { get; set; }

        /// <summary>O jogo foi aberto para rodar o roteiro de medição.</summary>
        public static bool ScriptRequested
        {
            get
            {
                if (Array.IndexOf(Environment.GetCommandLineArgs(), "-rbPerf") >= 0) return true;
                string url = Application.absoluteURL;
                return !string.IsNullOrEmpty(url) && url.IndexOf("rbperf", StringComparison.OrdinalIgnoreCase) >= 0;
            }
        }

        public void Bind(GameApp owner)
        {
            app = owner;
        }

        private void Awake()
        {
            useGUILayout = false;
            for (int i = 0; i < windowSections.Length; i++)
            {
                windowSections[i] = new float[Window];
                windowCalls[i] = new float[Window];
            }

            PerfClock.Enabled = true;
            drawCalls = Recorder(ProfilerCategory.Render, "Draw Calls Count");
            batches = Recorder(ProfilerCategory.Render, "Batches Count");
            setPass = Recorder(ProfilerCategory.Render, "SetPass Calls Count");
            vertices = Recorder(ProfilerCategory.Render, "Vertices Count");
            gcAlloc = Recorder(ProfilerCategory.Memory, "GC Allocated In Frame");
            gcUsed = Recorder(ProfilerCategory.Memory, "GC Used Memory");
            lastGcCount = GC.CollectionCount(0);
        }

        private static ProfilerRecorder Recorder(ProfilerCategory category, string name)
        {
            try
            {
                return ProfilerRecorder.StartNew(category, name);
            }
            catch (Exception)
            {
                return default(ProfilerRecorder);
            }
        }

        private static double Read(ProfilerRecorder recorder)
        {
            return recorder.Valid ? recorder.LastValue : -1;
        }

        private void Start()
        {
            if (!ScriptRequested || app == null) return;
            scripted = true;
            Visible = true;
            // O roteiro roda sem ninguém olhando: com a janela sem foco (tela virtual, outra janela na
            // frente) o jogo ficaria pausado e a medição não sairia do lugar.
            Application.runInBackground = true;
            StartCoroutine(Script());
        }

        private void OnDestroy()
        {
            PerfClock.Enabled = false;
            drawCalls.Dispose();
            batches.Dispose();
            setPass.Dispose();
            vertices.Dispose();
            gcAlloc.Dispose();
            gcUsed.Dispose();
        }

        // =====================================================================
        //  QUADRO
        // =====================================================================

        /// <summary>Roda antes de todo o resto: fecha a conta do quadro que acabou.</summary>
        private void Update()
        {
            if (F3Pressed())
            {
                Visible = !Visible;
                if (app != null && app.Data != null)
                {
                    app.Data.settings.showPerf = Visible;
                    app.MarkDirty();
                }
            }

            float frameMs = Time.unscaledDeltaTime * 1000f;
            double toMs = 1000.0 / Stopwatch.Frequency;
            for (int i = 0; i < PerfClock.Count; i++)
            {
                sectionMs[i] = (float)(PerfClock.Ticks[i] * toMs);
                sectionCalls[i] = PerfClock.Calls[i];
                PerfClock.Ticks[i] = 0;
                PerfClock.Calls[i] = 0;
            }

            int gcCount = GC.CollectionCount(0);
            int collected = gcCount - lastGcCount;
            lastGcCount = gcCount;

            windowFrames[windowIndex] = frameMs;
            for (int i = 0; i < PerfClock.Count; i++)
            {
                windowSections[i][windowIndex] = sectionMs[i];
                windowCalls[i][windowIndex] = sectionCalls[i];
            }

            windowIndex = (windowIndex + 1) % Window;
            if (windowFilled < Window) windowFilled++;

            Phase current = phase;
            if (current == null) return;
            current.frames.Add(frameMs);
            for (int i = 0; i < PerfClock.Count; i++)
            {
                current.sectionSum[i] += sectionMs[i];
                current.callSum[i] += sectionCalls[i];
                if (sectionMs[i] > current.sectionMax[i]) current.sectionMax[i] = sectionMs[i];
            }

            current.draws += Read(drawCalls);
            current.batches += Read(batches);
            current.setPass += Read(setPass);
            current.vertices += Read(vertices);
            current.gcBytes += Read(gcAlloc);
            current.gcHeap = (long)Read(gcUsed);
            current.gcCollections += collected;
        }

        private static bool F3Pressed()
        {
#if RB_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard[Key.F3].wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.F3);
#endif
        }

        private void OnGUI()
        {
            if (!Visible || Event.current.type != EventType.Repaint) return;
            GUI.depth = -100;
            if (overlayStyle == null)
            {
                overlayStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 13,
                    richText = false,
                    wordWrap = false,
                    alignment = TextAnchor.UpperLeft
                };
                overlayStyle.normal.textColor = Color.white;
                if (UiFonts.Regular != null) overlayStyle.font = UiFonts.Regular;
            }

            if (Time.unscaledTime >= overlayAt)
            {
                overlayAt = Time.unscaledTime + 0.5f;
                overlayText = OverlayText();
            }

            float scale = Mathf.Max(1f, Screen.height / 720f);
            overlayStyle.fontSize = Mathf.RoundToInt(13f * scale);
            var rect = new Rect(6f * scale, Screen.height - 104f * scale, 640f * scale, 98f * scale);
            UiSkin.Flat(rect, new Color(0f, 0f, 0f, 0.72f));
            GUI.Label(new Rect(rect.x + 6f * scale, rect.y + 4f * scale, rect.width - 12f * scale, rect.height - 8f * scale),
                overlayText, overlayStyle);
        }

        private string OverlayText()
        {
            if (windowFilled == 0) return "";
            float sum = 0f;
            float worst = 0f;
            for (int i = 0; i < windowFilled; i++)
            {
                sum += windowFrames[i];
                if (windowFrames[i] > worst) worst = windowFrames[i];
            }

            float average = sum / windowFilled;
            var text = new StringBuilder(256);
            text.Append(F(1000f / Mathf.Max(0.01f, average), 0)).Append(" qps · quadro ").Append(F(average, 1)).Append(" ms (pior ")
                .Append(F(worst, 0)).Append(" ms) · ").Append(Screen.width).Append('x').Append(Screen.height).Append('\n');
            for (int s = 0; s < PerfClock.Count; s++)
            {
                float total = 0f;
                float calls = 0f;
                for (int i = 0; i < windowFilled; i++)
                {
                    total += windowSections[s][i];
                    calls += windowCalls[s][i];
                }

                if (s == PerfClock.TopLevel) text.Append('\n').Append("dentro da tela: ");
                text.Append(PerfClock.Names[s]).Append(' ').Append(F(total / windowFilled, 1));
                if (s >= PerfClock.TopLevel) text.Append(" (").Append(F(calls / windowFilled, 0)).Append("x)");
                text.Append("  ");
            }

            text.Append('\n').Append("desenhos ").Append(F((float)Read(drawCalls), 0)).Append(" · lotes ").Append(F((float)Read(batches), 0))
                .Append(" · lixo ").Append(F((float)Read(gcAlloc) / 1024f, 0)).Append(" KB/quadro · memória ")
                .Append(F((float)Read(gcUsed) / (1024f * 1024f), 0)).Append(" MB");
            text.Append('\n').Append(Application.version).Append(" · F3 esconde");
            return text.ToString();
        }

        private static string F(float value, int decimals)
        {
            return value.ToString(decimals == 0 ? "0" : decimals == 1 ? "0.0" : "0.00", CultureInfo.InvariantCulture);
        }

        // =====================================================================
        //  ROTEIRO AUTOMÁTICO
        // =====================================================================

        private static void Log(string text)
        {
            Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "{0}", Tag + text);
        }

        private IEnumerator Measure(string name, float seconds)
        {
            Log("INICIO fase=" + name);
            phase = new Phase { name = name };
            float until = Time.unscaledTime + seconds;
            // O primeiro quadro da fase ainda é do que veio antes: ele entra no próximo Update.
            while (Time.unscaledTime < until) yield return null;
            yield return null;
            Report();
        }

        private void BeginPhase(string name)
        {
            Log("INICIO fase=" + name);
            phase = new Phase { name = name };
        }

        private void Report()
        {
            Phase done = phase;
            phase = null;
            if (done == null) return;
            int count = done.frames.Count;
            if (count == 0)
            {
                Log("fase=" + done.name + " quadros=0");
                return;
            }

            var sorted = new List<float>(done.frames);
            sorted.Sort();
            double sum = 0;
            int over33 = 0, over50 = 0, over100 = 0;
            for (int i = 0; i < count; i++)
            {
                float ms = done.frames[i];
                sum += ms;
                if (ms > 33.4f) over33++;
                if (ms > 50f) over50++;
                if (ms > 100f) over100++;
            }

            var text = new StringBuilder(512);
            text.Append("fase=").Append(done.name).Append(" quadros=").Append(count)
                .Append(" media_ms=").Append(F((float)(sum / count), 2))
                .Append(" p50=").Append(F(sorted[count / 2], 1))
                .Append(" p95=").Append(F(sorted[Mathf.Min(count - 1, (int)(count * 0.95f))], 1))
                .Append(" p99=").Append(F(sorted[Mathf.Min(count - 1, (int)(count * 0.99f))], 1))
                .Append(" max=").Append(F(sorted[count - 1], 1))
                .Append(" acima33=").Append(over33).Append(" acima50=").Append(over50).Append(" acima100=").Append(over100)
                .Append(" |");
            for (int s = 0; s < PerfClock.Count; s++)
            {
                if (s == PerfClock.TopLevel) text.Append(" |");
                text.Append(' ').Append(PerfClock.Names[s]).Append('=').Append(F((float)(done.sectionSum[s] / count), 2))
                    .Append('/').Append(F(done.sectionMax[s], 1));
                if (s >= PerfClock.TopLevel) text.Append('x').Append(F((float)(done.callSum[s] / count), 0));
            }

            text.Append(" | desenhos=").Append(F((float)(done.draws / count), 0))
                .Append(" lotes=").Append(F((float)(done.batches / count), 0))
                .Append(" setpass=").Append(F((float)(done.setPass / count), 0))
                .Append(" vertices=").Append(F((float)(done.vertices / count), 0))
                .Append(" | lixo_kb_quadro=").Append(F((float)(done.gcBytes / count / 1024.0), 1))
                .Append(" coletas=").Append(done.gcCollections)
                .Append(" memoria_mb=").Append(F(done.gcHeap / (1024f * 1024f), 1));
            Log(text.ToString());
        }

        private static IEnumerator Wait(float seconds)
        {
            float until = Time.unscaledTime + seconds;
            while (Time.unscaledTime < until) yield return null;
        }

        private IEnumerator Script()
        {
            Log("INFO versao=" + Application.version + " plataforma=" + Application.platform + " unity=" + Application.unityVersion +
                " tela=" + Screen.width + "x" + Screen.height + " cheia=" + Screen.fullScreenMode +
                " qualidade=" + QualitySettings.names[QualitySettings.GetQualityLevel()] + " vsync=" + QualitySettings.vSyncCount +
                " msaa=" + QualitySettings.antiAliasing + " alvo=" + Application.targetFrameRate +
                " gpu=\"" + SystemInfo.graphicsDeviceName + "\" api=" + SystemInfo.graphicsDeviceType +
                " cpu=\"" + SystemInfo.processorType + "\" nucleos=" + SystemInfo.processorCount +
                " segundo_plano=" + (RachaBrasil.Work.BackgroundWork.Available ? "sim" : "nao"));

            GameDatabase database = app.Database;
            SavedQuickRaceSnapshot choice = SavedQuickRaceSnapshot.From(app);

            yield return Measure("abrir-jogo", 4f);
            yield return Measure("menu", 6f);

            app.Push(new QuickRaceScreen());
            yield return Measure("abrir-corrida-rapida", 2f);
            yield return Measure("corrida-rapida", 5f);

            // Carros só da medição: nada disto vai para o save.
            CarBuild player = null;
            CarBuild opponent = null;
            BeginPhase("montar-carros");
            yield return null;
            player = BuildPresets.Create(database, choice.car, CarPrep.TurboDeRua, EventClass.Livre, choice.track, choice.distance);
            yield return null;
            opponent = BuildPresets.Create(database, choice.opponentCar, CarPrep.TurboDeRua, EventClass.Livre, choice.track, choice.distance);
            yield return null;
            Report();

            var workshop = new WorkshopScreen(player, null, "OFICINA LIVRE");
            app.Push(workshop);
            yield return Measure("abrir-oficina", 2f);
            yield return Measure("oficina-pecas", 5f);

            BeginPhase("oficina-trocar-componente");
            PartSlot[] slots =
            {
                PartSlot.Turbina, PartSlot.Pistoes, PartSlot.Comando, PartSlot.Pneus, PartSlot.Embreagem, PartSlot.Cambio
            };
            for (int i = 0; i < slots.Length; i++)
            {
                workshop.Show(0, slots[i]);
                yield return Wait(0.8f);
            }

            yield return null;
            Report();

            workshop.Show(1, null);
            yield return Measure("oficina-acerto", 4f);
            workshop.Show(2, null);
            yield return Measure("oficina-combustivel", 3f);
            workshop.Show(3, null);
            yield return Measure("oficina-reparos", 3f);

            app.Push(new DynoScreen(player, choice.track, "Modo livre"));
            yield return Measure("abrir-dinamometro", 2f);
            yield return Measure("dinamometro", 4f);
            app.Back();
            yield return Wait(0.5f);
            app.Back();
            yield return Measure("voltar-corrida-rapida", 2f);

            // ---- corrida com piloto automático
            pilotBurnoutSec = 0f;
            app.RaceInput.Autopilot = Pilot;
            int seed = 12345;
            app.Push(RaceScreen.ForQuickRace(() =>
            {
                RaceSetup setup = RaceSetup.Create(choice.track, choice.distance, player.Clone(), opponent.Clone(),
                    DriverProfile.FromSkill(0.6f), seed++);
                setup.mode = GameMode.CorridaRapida;
                setup.playerName = "Medição";
                setup.opponentName = "Rival";
                setup.autoShift = true;
                return setup;
            }));
            BeginPhase("abrir-corrida");
            yield return Wait(2f);
            yield return null;
            Report();

            DragRaceSession session = app.Race.Session;
            if (session == null)
            {
                Log("ERRO corrida não começou: " + app.Race.LastError);
            }
            else
            {
                string[] stageNames =
                {
                    "corrida-burnout", "corrida-indo-alinhar", "corrida-pre-alinhado", "corrida-alinhado", "corrida-puxada",
                    "corrida-frenagem"
                };
                float giveUpAt = Time.unscaledTime + 90f;
                int stage = -1;
                while (!session.IsFinished && Time.unscaledTime < giveUpAt)
                {
                    int now = (int)session.Player.stage;
                    if (now != stage)
                    {
                        if (stage >= 0) Report();
                        stage = now;
                        BeginPhase(stageNames[Mathf.Clamp(stage, 0, stageNames.Length - 1)]);
                    }

                    yield return null;
                }

                Report();
                if (!session.IsFinished) Log("ERRO a corrida não terminou em 90 s (fase " + session.Player.stage + ")");
                yield return Measure("corrida-resultado", 4f);
            }

            app.RaceInput.Autopilot = null;
            app.GoHome();
            yield return Measure("voltar-menu", 2f);
            yield return Measure("menu-depois", 4f);

            Log("FIM");
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-rbPerfSair") >= 0) Application.Quit();
        }

        private float pilotBurnoutSec;

        /// <summary>Piloto da medição: burnout de 3 s, alinha, larga no verde e deixa o câmbio automático trocar.</summary>
        private RaceInputFrame Pilot()
        {
            var frame = new RaceInputFrame { twoStep = true };
            DragRaceSession session = app.Race.Session;
            if (session == null || session.IsFinished) return frame;
            RaceLane lane = session.Player;
            switch (lane.stage)
            {
                case LaneStage.Burnout:
                    pilotBurnoutSec += Time.deltaTime;
                    frame.throttle = pilotBurnoutSec < 3f ? 1f : 0f;
                    frame.advance = pilotBurnoutSec >= 3.2f;
                    break;
                case LaneStage.PreStaged:
                    frame.brake = true;
                    break;
                case LaneStage.Staged:
                    frame.throttle = 1f;
                    frame.brake = session.Tree == null || !session.Tree.IsGreen;
                    break;
                case LaneStage.Running:
                    frame.throttle = lane.state != null && lane.state.finished ? 0f : 1f;
                    break;
            }

            return frame;
        }

        /// <summary>As escolhas da Corrida Rápida que o roteiro usa (carro, adversário, pista e distância).</summary>
        private sealed class SavedQuickRaceSnapshot
        {
            public CarData car;
            public CarData opponentCar;
            public TrackData track;
            public RaceDistance distance;

            public static SavedQuickRaceSnapshot From(GameApp app)
            {
                GameDatabase database = app.Database;
                var saved = app.Data.quickRace;
                TrackData track = database.GetTrack(saved.trackId) ?? database.tracks[0];
                var distance = (RaceDistance)Mathf.Clamp(saved.distance, 0, 2);
                if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;
                return new SavedQuickRaceSnapshot
                {
                    car = database.GetAvailableCar(saved.carId),
                    opponentCar = database.GetAvailableCar(saved.opponentCarId),
                    track = track,
                    distance = distance
                };
            }
        }
    }
}
