using System;
using System.Collections.Generic;
using RachaBrasil.Audio;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Network;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using RachaBrasil.Save;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// A raiz do jogo. Um único objeto na cena com este componente monta tudo por código: carrega o
    /// catálogo e o save, cria o serviço de multiplayer, os componentes da corrida (controles,
    /// controlador, câmeras e painel) e a pilha de telas dos menus.
    ///
    /// Use o menu "Racha Brasil > Criar Cena do Jogo" para gerar a cena, ou coloque este componente
    /// num GameObject vazio e aperte Play.
    /// </summary>
    [DefaultExecutionOrder(-80)]
    public sealed class GameApp : MonoBehaviour
    {
        private sealed class Dialog
        {
            public string title;
            public string message;
            public string[] labels;
            public ButtonKind[] kinds;
            public Action[] actions;
        }

        /// <summary>Trabalho pesado feito aos pedaços, com uma tela de espera por cima.</summary>
        private sealed class BusyWork
        {
            public string title;
            public Func<bool> step;
            public Func<string> status;
            public Func<float> progress;
            public Action onDone;
            public int shownFrames;
        }

        private const float AutosaveDelaySec = 0.75f;
        /// <summary>Quanto de cada quadro o trabalho pesado pode usar (o resto desenha a tela de espera).</summary>
        private const float BusySliceSec = 0.03f;
        /// <summary>Altura da barra do alto; mais baixa na interface ampliada, onde cada linha de tela vale mais.</summary>
        private static float HeaderHeight
        {
            get { return UiScale.Pick(60f, 50f); }
        }

        private readonly List<GameScreen> stack = new List<GameScreen>();
        private readonly List<Action> navigation = new List<Action>();
        private readonly Dictionary<string, CarBuild> sandboxCars = new Dictionary<string, CarBuild>();
        private readonly Dictionary<string, DynoResult> pinnedDynos = new Dictionary<string, DynoResult>();
        private readonly RunLogBook logBook = new RunLogBook();

        private Dialog dialog;
        private BusyWork busy;
        private string toastText;
        private Color toastColor;
        private float toastUntil;
        private bool dirty;
        private bool backdropFailed;
        private string backdropShot = "menu";
        private float dirtySince;
        private int raceCounter;
        private bool headerShown;
        private bool headerHasBack;
        private bool headerHasMoney;
        private PlayerProfile moneyProfile;
        private int moneyFrom;
        private int moneyTo;
        private float moneyAt = -1000f;

        public GameDatabase Database { get; private set; }
        public SaveSystem Saves { get; private set; }
        public SaveData Data { get; private set; }

        /// <summary>A carreira em andamento, ou nulo se o jogador ainda não começou uma.</summary>
        public PlayerProfile Profile { get; private set; }
        public CareerManager Career { get; private set; }

        /// <summary>O multiplayer. Hoje é o serviço local; um backend de verdade entra aqui.</summary>
        public INetworkRaceService Network { get; private set; }

        /// <summary>Quem abre a conexão do x1 ao vivo (ver <see cref="CreateLiveConnector"/>).</summary>
        public ILiveConnector LiveConnector { get; internal set; }

        /// <summary>A sala do x1 ao vivo em que o jogador está, ou nulo.</summary>
        public LiveRoom LiveRoom { get; private set; }

        /// <summary>Quem cobra as compras da loja de dinheiro (ver <see cref="CreatePayments"/>).</summary>
        public IPaymentProvider Payments { get; private set; }

        public Ui Ui { get; private set; }
        public UiPointer Pointer { get; private set; }
        public RaceInput RaceInput { get; private set; }
        public DragRaceManager Race { get; private set; }
        public CameraManager Cameras { get; private set; }
        /// <summary>O posto que aparece atrás dos menus.</summary>
        public MenuBackdrop Backdrop { get; private set; }
        public RaceHud Hud { get; private set; }
        /// <summary>Todo o som do jogo (sintetizado por código).</summary>
        public GameAudio Sound { get; private set; }
        public GameMusic Music { get; private set; }
        /// <summary>Animações de resposta: pulo da marcha, clarões, números contando.</summary>
        public GameFeel Feel { get; private set; }

        /// <summary>Avisos da leitura do save (itens que não existem mais, cópia de segurança usada...).</summary>
        public List<string> LoadWarnings { get; private set; }

        public GameScreen Top
        {
            get { return stack.Count > 0 ? stack[stack.Count - 1] : null; }
        }

        public bool HasDialog
        {
            get { return dialog != null || busy != null; }
        }

        // =====================================================================
        //  MONTAGEM
        // =====================================================================

        private void Awake()
        {
            Application.targetFrameRate = 60;
            // No celular a tela não apaga no meio da corrida (o jogador fica segundos sem tocar nela).
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Database = GameDatabase.LoadOrCreateDefault();
            string savePath = Application.persistentDataPath;
#if UNITY_EDITOR || RB_TEST_BUILD
            string photos = PhotoTour.Folder;
            if (photos != null)
            {
                savePath = System.IO.Path.Combine(photos, "save");
                System.IO.Directory.CreateDirectory(savePath);
            }
#endif
            Saves = new SaveSystem(savePath) { TestBuild = IsTestBuild, Owner = SaveOwner.Current() };
            LoadWarnings = new List<string>();
            LiveConnector = CreateLiveConnector();

            Ui = new Ui();
            Pointer = gameObject.AddComponent<UiPointer>();

            RaceInput = gameObject.AddComponent<RaceInput>();
            RaceInput.mouseRevealsTouchButtons = false;
            Race = gameObject.AddComponent<DragRaceManager>();
            Race.Input = RaceInput;

            var cameraObject = new GameObject("Câmeras");
            cameraObject.transform.SetParent(transform, false);
            Cameras = cameraObject.AddComponent<CameraManager>();
            Cameras.Bind(Race, RaceInput);
            if (!SceneHasAudioListener()) cameraObject.AddComponent<AudioListener>();

            Hud = gameObject.AddComponent<RaceHud>();
            Hud.Bind(Race, RaceInput);
            Hud.demoControls = false;
            Hud.resultHint = null;
            Hud.footerHint = null;

            Feel = gameObject.AddComponent<GameFeel>();
            Feel.Bind(Race);
            Hud.feel = Feel;

            Sound = gameObject.AddComponent<GameAudio>();
            Sound.Bind(Race);
            Ui.Sound = Sound.Play;
            Music = gameObject.AddComponent<GameMusic>();

            LoadGame();
            SetRaceComponentsActive(false);
            Backdrop = new MenuBackdrop();

            Push(new MainMenuScreen());
            FlushNavigation();
#if UNITY_EDITOR || RB_TEST_BUILD
            if (photos != null) gameObject.AddComponent<PhotoTour>().Begin(this, photos);
#endif
        }

        private static bool SceneHasAudioListener()
        {
            GameObject[] roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
                if (roots[i].GetComponentInChildren<AudioListener>(true) != null) return true;
            return false;
        }

        private void LoadGame()
        {
            LoadWarnings.Clear();
            Data = Saves.Load();
            if (Data == null)
            {
                if (Saves.Exists) LoadWarnings.Add("O save não pôde ser lido (" + Saves.LastError + "). Começando do zero.");
                Data = new SaveData();
            }
            else if (Saves.LoadedFromBackup)
            {
                LoadWarnings.Add("O save principal estava danificado: foi usada a cópia de segurança.");
            }

            Profile = SaveMapper.ToProfile(Data.career, Database, LoadWarnings);
            Career = Profile != null ? new CareerManager(Database, Profile) : null;
            if (Payments == null)
            {
                Payments = CreatePayments();
                Payments.Deliver = DeliverMoneyPack;
            }

            bool pendingMoney = MoneyStore.GrantPending(Data.purchases, Profile) > 0;

            sandboxCars.Clear();
            pinnedDynos.Clear();
            for (int i = 0; i < Data.sandboxCars.Count; i++)
            {
                CarBuild build = SaveMapper.ToBuild(Data.sandboxCars[i], Database, LoadWarnings);
                if (build != null) sandboxCars[build.car.id] = build;
            }

            // Fantasma de carro que saiu do jogo não serve mais.
            Data.ghosts.RemoveAll(g => g == null || !g.IsUsable || g.BuildCar(Database) == null);

            Network = new OfflineRaceService(Database, Data.ghosts, Data.online);
            Network.SignIn(Profile != null ? Profile.playerName : "Você", result => { });
            ApplySettings();
            if (pendingMoney) SaveNow();
        }

        /// <summary>"-rbInterfaceGrande" na linha de comando abre o jogo com a interface de celular (para conferir no computador).</summary>
        private static readonly bool LargeUiFromCommandLine =
            System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-rbInterfaceGrande") >= 0;

        /// <summary>Passa as opções para os componentes da corrida.</summary>
        public void ApplySettings()
        {
            GameSettings settings = Data.settings;
            RaceInput.alwaysShowTouchButtons = settings.alwaysShowTouchButtons;
            UiScale.ForceLarge = settings.largeUi || LargeUiFromCommandLine;
            Hud.showLaunchHint = settings.launchHint;
            GameAudio.SfxGain = Mathf.Clamp01(settings.sfxVolume);
            GameAudio.AmbienceGain = Mathf.Clamp01(settings.ambienceVolume);
            GameMusic.MusicGain = Mathf.Clamp01(settings.musicVolume);
        }

        /// <summary>Liga os controles e o painel da corrida (ficam desligados nos menus).</summary>
        public void SetRaceComponentsActive(bool active)
        {
            RaceInput.enabled = active;
            Hud.enabled = active;
            Sound.SetScene(active ? AudioScene.Race : AudioScene.Menu);
        }

        // =====================================================================
        //  NAVEGAÇÃO
        // =====================================================================

        /// <summary>Abre uma tela por cima da atual.</summary>
        public void Push(GameScreen screen)
        {
            navigation.Add(() => DoPush(screen));
        }

        /// <summary>Fecha a tela atual e volta para a de baixo.</summary>
        public void Back()
        {
            navigation.Add(DoPop);
        }

        /// <summary>Troca a tela atual por outra (o "voltar" da nova pula a antiga).</summary>
        public void Replace(GameScreen screen)
        {
            navigation.Add(() =>
            {
                DoPop();
                DoPush(screen);
            });
        }

        /// <summary>Volta para o menu principal.</summary>
        public void GoHome()
        {
            navigation.Add(() =>
            {
                while (stack.Count > 1) DoPop();
            });
        }

        private void DoPush(GameScreen screen)
        {
            if (screen == null) return;
            GameScreen top = Top;
            if (top != null) top.OnHide();
            screen.App = this;
            stack.Add(screen);
            screen.OnShow();
        }

        private void DoPop()
        {
            if (stack.Count <= 1) return;
            GameScreen top = Top;
            top.OnHide();
            stack.RemoveAt(stack.Count - 1);
            Top.OnShow();
        }

        private void FlushNavigation()
        {
            // As ações podem pedir mais navegação; o limite evita laço infinito por engano.
            for (int guard = 0; guard < 16 && navigation.Count > 0; guard++)
            {
                Action[] pending = navigation.ToArray();
                navigation.Clear();
                for (int i = 0; i < pending.Length; i++) pending[i]();
            }
        }

        // =====================================================================
        //  QUADRO
        // =====================================================================

        private void Update()
        {
            FlushNavigation();
            var paymentTicker = Payments as IPaymentTicker;
            if (paymentTicker != null) paymentTicker.Tick();

            float deltaTime = Time.unscaledDeltaTime;
            if (Network != null) Network.Tick(deltaTime);
            if (LiveRoom != null) LiveRoom.Tick(deltaTime);

            GameScreen top = Top;
            if (top != null)
            {
                if (Pointer.Back)
                {
                    Sound.Play(Sfx.UiBack);
                    if (busy != null) busy = null;
                    else if (dialog != null) dialog = null;
                    else top.OnBack();
                }
                else if (Pointer.Confirm && dialog == null && busy == null)
                {
                    top.OnConfirm();
                }

                top.Update(deltaTime);
            }

            UpdateMusic();
            UpdateBackdrop(Top, deltaTime);

            StepBusy();
            if (dirty && Time.unscaledTime - dirtySince >= AutosaveDelaySec) SaveNow();
        }

        /// <summary>A música é a da tela mais alta da pilha que tem uma; a altura é a da tela do topo.</summary>
        private void UpdateMusic()
        {
            if (Music == null) return;
            string song = null;
            for (int i = stack.Count - 1; i >= 0 && song == null; i--)
                song = stack[i].MusicId;
            GameScreen top = Top;
            Music.Request(song, top != null ? top.MusicLevel : 1f);
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            GUI.depth = -10; // por cima do painel da corrida

            Ui.Begin(Pointer);
            headerShown = false;
            GameScreen top = Top;
            if (top != null)
            {
                if (!top.ShowsWorld) DrawBackground(top);
                Ui.Enabled = dialog == null && busy == null;
                top.Draw();
                Ui.Enabled = true;
            }

            DrawToast();
            if (busy != null) DrawBusy();
            else if (dialog != null) DrawDialog();
            Ui.End();
        }

        /// <summary>
        /// Mantém o posto do fundo: montado com o carro do jogador na vaga de destaque, ligado só
        /// nos menus e com a câmera no canto que a tela pede.
        /// </summary>
        private void UpdateBackdrop(GameScreen top, float deltaTime)
        {
            if (Backdrop == null || backdropFailed) return;
            bool menu = top != null && !top.ShowsWorld;
            if (!menu)
            {
                Backdrop.SetVisible(false);
                SetRaceCamera(true);
                return;
            }

            try
            {
                CarBuild active = Profile != null ? Profile.ActiveCar : null;
                CarBuild featured = active ?? GetSandboxCar(Data.quickRace.carId);
                // Só remonta (troca de carro ou de pintura) no menu principal, para não travar as outras telas.
                if (!Backdrop.Ready || top is MainMenuScreen)
                    Backdrop.Build(transform, Database.cars, featured.car, featured.PaintColor);
            }
            catch (Exception exception)
            {
                // Sem o posto o menu continua funcionando, com o fundo liso de antes.
                Debug.LogWarning("Posto do menu não pôde ser montado: " + exception.Message);
                backdropFailed = true;
                Backdrop.SetVisible(false);
                SetRaceCamera(true);
                return;
            }

            string shot = top.BackdropShot;
            if (shot != null) backdropShot = shot;
            Backdrop.SetVisible(true);
            SetRaceCamera(false);
            Backdrop.Tick(deltaTime, PostoScenery.Shot(backdropShot), top.BackdropAside);
        }

        private void SetRaceCamera(bool on)
        {
            Camera raceCamera = Cameras != null && Cameras.Side != null ? Cameras.Side.Camera : null;
            if (raceCamera != null && raceCamera.enabled != on) raceCamera.enabled = on;
        }

        private void DrawBackground(GameScreen top)
        {
            if (Backdrop != null && Backdrop.Visible)
            {
                // O posto aparece por trás: escurece o quanto a tela pedir, para o texto continuar legível.
                var screen = new Rect(0f, 0f, Ui.Width, Ui.Height);
                float dim = Mathf.Clamp01(top.BackdropDim);
                if (dim > 0f) Ui.Flat(screen, UiTheme.WithAlpha(UiTheme.BackgroundDeep, dim));
                return;
            }

            DrawBackground();
        }

        private void DrawBackground()
        {
            // Azul-noite em degradê, com duas manchas de luz (azul em cima, ciano embaixo à direita).
            var full = new Rect(0f, 0f, Ui.Width, Ui.Height);
            UiSkin.Gradient(full, UiTheme.Background, UiTheme.BackgroundDeep, 0f);
            UiSkin.Halo(new Rect(-Ui.Width * 0.35f, -Ui.Height * 0.75f, Ui.Width * 1.1f, Ui.Height * 1.5f), new Color(0.16f, 0.45f, 1f, 0.26f));
            UiSkin.Halo(new Rect(Ui.Width * 0.55f, Ui.Height * 0.45f, Ui.Width * 0.9f, Ui.Height * 1.1f), new Color(0f, 0.78f, 1f, 0.12f));
            // Faixa quadriculada de linha de chegada no pé da tela.
            const float cell = 8f;
            int columns = Mathf.CeilToInt(Ui.Width / cell);
            for (int i = 0; i < columns; i++)
            {
                bool odd = (i & 1) == 1;
                Ui.Flat(new Rect(i * cell, Ui.Height - cell, cell, cell), odd ? new Color(1f, 1f, 1f, 0.07f) : new Color(0f, 0f, 0f, 0.30f));
            }
        }

        // =====================================================================
        //  CABEÇALHO, AVISOS E DIÁLOGOS
        // =====================================================================

        /// <summary>Área útil abaixo do cabeçalho.</summary>
        public Rect ContentArea
        {
            get
            {
                Rect safe = Ui.Safe;
                float width = Mathf.Min(safe.width - UiScale.Pick(32f, 20f), 1360f);
                float x = safe.x + (safe.width - width) * 0.5f;
                float top = Mathf.Max(safe.y, 0f) + HeaderHeight + UiScale.Pick(14f, 8f);
                return new Rect(x, top, width, Ui.Height - top - UiScale.Pick(22f, 8f));
            }
        }

        /// <summary>Barra do alto: voltar, título e (na carreira) o dinheiro.</summary>
        public void Header(string title, string subtitle = null, bool showMoney = false, bool showBack = true)
        {
            headerShown = true;
            headerHasBack = showBack;
            headerHasMoney = showMoney && Profile != null;
            Rect safe = Ui.Safe;
            float top = Mathf.Max(safe.y, 0f);
            UiSkin.Gradient(new Rect(0f, 0f, Ui.Width, top + HeaderHeight), new Color(0.07f, 0.105f, 0.19f, 1f),
                new Color(0.03f, 0.05f, 0.10f, 1f), 0f);
            Ui.Flat(new Rect(0f, top + HeaderHeight - 2f, Ui.Width, 2f), UiTheme.WithAlpha(UiTheme.Blue, 0.75f));
            UiSkin.Gradient(new Rect(0f, top + HeaderHeight, Ui.Width, 10f), UiTheme.WithAlpha(UiTheme.Blue, 0.16f), Color.clear, 0f);

            Rect area = ContentArea;
            float x = area.x;
            if (showBack)
            {
                Ui.ClickSound = Sfx.UiBack;
                if (Ui.Button(new Rect(x, top + UiScale.Pick(10f, 5f), 124f, UiScale.Pick(38f, 38f)), "VOLTAR", ButtonKind.Quiet, true, 15, UiIcon.Back))
                {
                    GameScreen screen = Top;
                    if (screen != null) screen.OnBack();
                }

                Ui.ClickSound = null;

                x += 140f;
            }

            float lift = UiScale.Pick(0f, 5f);
            Ui.Label(new Rect(x, top + 6f - lift, area.xMax - x - 260f, subtitle != null ? 30f : 46f), title, 24, UiTheme.Text);
            if (subtitle != null)
                Ui.Label(new Rect(x, top + 33f - lift - UiScale.Pick(0f, 3f), area.xMax - x - 260f, 20f), subtitle, 13, UiTheme.TextDim, TextAnchor.MiddleLeft, false);

            if (showMoney && Profile != null)
            {
                Ui.Label(new Rect(area.xMax - 260f, top + 4f - UiScale.Pick(0f, 3f), 260f, 20f), "DINHEIRO", 11, UiTheme.TextDim, TextAnchor.MiddleRight);
                Ui.Label(new Rect(area.xMax - 260f, top + 20f - UiScale.Pick(0f, 6f), 260f, 34f), EconomyRules.Money(ShownMoney()), 24,
                    UiTheme.Green, TextAnchor.MiddleRight);
            }
        }

        /// <summary>
        /// O dinheiro do cabeçalho não pula de um valor para o outro: conta até o novo saldo. A
        /// contagem só começa quando o cabeçalho está na tela, para o jogador ver o prêmio entrar.
        /// </summary>
        private int ShownMoney()
        {
            int money = Profile.money;
            float t = Ease.OutCubic(Ease.Progress(moneyAt, Feel.moneyCountSeconds));
            int shown = t >= 1f ? moneyTo : Mathf.RoundToInt(Mathf.Lerp(moneyFrom, moneyTo, t));
            if (moneyProfile != Profile)
            {
                moneyProfile = Profile;
                moneyFrom = moneyTo = shown = money;
            }
            else if (money != moneyTo)
            {
                moneyFrom = shown;
                moneyTo = money;
                moneyAt = Time.unscaledTime;
            }

            return shown;
        }

        /// <summary>Mensagem curta no pé da tela, some sozinha.</summary>
        public void Toast(string text, Color color, float seconds = 2.6f)
        {
            toastText = text;
            toastColor = color;
            toastUntil = Time.unscaledTime + seconds;

            // Nos menus, aviso vermelho é "não deu" e aviso verde é negócio fechado.
            if (color == UiTheme.Red) Sound.Play(Sfx.UiDenied);
            else if (color == UiTheme.Green) Sound.Play(Sfx.Cash);
        }

        public void Toast(string text)
        {
            Toast(text, UiTheme.Text);
        }

        private void DrawToast()
        {
            if (toastText == null || Time.unscaledTime >= toastUntil) return;

            Rect rect;
            if (headerShown)
            {
                // Nos menus o aviso ocupa o lugar do título por um instante: os botões de ação ficam
                // no pé da tela e não podem ser tapados.
                Rect area = ContentArea;
                float left = area.x + (headerHasBack ? 140f : 0f);
                rect = new Rect(left, Mathf.Max(Ui.Safe.y, 0f) + UiScale.Pick(5f, 4f), area.xMax - left - (headerHasMoney ? 270f : 0f),
                    HeaderHeight - UiScale.Pick(12f, 10f));
            }
            else
            {
                GameScreen top = Top;
                bool overWorld = top != null && top.ShowsWorld;
                float width = Mathf.Min(Ui.Safe.width - 60f, 640f);
                float height = Mathf.Max(44f, Ui.TextHeight(toastText, 17, width - 40f) + 20f);
                float y = overWorld ? Mathf.Max(Ui.Safe.y, 0f) + 104f : Ui.Height - height - 34f;
                rect = new Rect(Ui.Safe.x + (Ui.Safe.width - width) * 0.5f, y, width, height);
            }

            // Pílula escura com o contorno e o brilho na cor do aviso.
            // No cabeçalho o aviso tapa o título inteiro: com canto de pílula as letras sobravam nas pontas.
            float radius = headerShown ? UiSkin.Radius : Mathf.Min(22f, rect.height * 0.5f);
            if (headerShown) rect = new Rect(rect.x - 6f, rect.y, rect.width + 6f, rect.height);
            UiSkin.Glow(rect, UiTheme.WithAlpha(toastColor, 0.30f), 12f);
            UiSkin.Fill(rect, new Color(0.02f, 0.04f, 0.08f, headerShown ? 1f : 0.95f), radius);
            UiSkin.Stroke(rect, UiTheme.WithAlpha(toastColor, 0.85f), 1.5f, radius);
            Ui.Label(new Rect(rect.x + 20f, rect.y, rect.width - 40f, rect.height), toastText, 17, toastColor, TextAnchor.MiddleCenter, true, true);
        }

        /// <summary>
        /// Faz um trabalho pesado aos pedaços (alguns milissegundos por quadro) com uma tela de espera
        /// por cima, para o jogo não travar. <paramref name="step"/> faz um pedaço e devolve false quando
        /// terminou; aí <paramref name="onDone"/> roda. CANCELAR ou VOLTAR desistem (onDone não roda).
        /// </summary>
        public void RunBusy(string title, Func<bool> step, Func<string> status, Func<float> progress, Action onDone)
        {
            dialog = null;
            busy = new BusyWork { title = title, step = step, status = status, progress = progress, onDone = onDone };
        }

        private void StepBusy()
        {
            BusyWork work = busy;
            // Só começa depois que a tela de espera já foi desenhada uma vez.
            if (work == null || work.shownFrames < 1) return;
            float until = Time.realtimeSinceStartup + BusySliceSec;
            bool more;
            do more = work.step();
            while (more && Time.realtimeSinceStartup < until);
            if (more || busy != work) return;
            busy = null;
            if (work.onDone != null) work.onDone();
        }

        private void DrawBusy()
        {
            BusyWork work = busy;
            work.shownFrames++;
            Ui.Flat(new Rect(0f, 0f, Ui.Width, Ui.Height), new Color(0.01f, 0.02f, 0.05f, 0.78f));

            float width = Mathf.Min(Ui.Width - 40f, 560f);
            const float height = 190f;
            var rect = new Rect((Ui.Width - width) * 0.5f, (Ui.Height - height) * 0.5f, width, height);
            Ui.Window(rect);
            Ui.Label(new Rect(rect.x + 24f, rect.y + 14f, rect.width - 48f, 34f), work.title, 22, UiTheme.Yellow);

            int dots = 1 + (int)(Time.unscaledTime * 2.5f) % 3;
            string status = work.status != null ? work.status() : "";
            Ui.Label(new Rect(rect.x + 24f, rect.y + 62f, rect.width - 48f, 26f), status + new string('.', dots), 17, UiTheme.Text,
                TextAnchor.MiddleLeft, false);

            float progress = Mathf.Clamp01(work.progress != null ? work.progress() : 0f);
            var bar = new Rect(rect.x + 24f, rect.y + 102f, rect.width - 48f, 14f);
            Ui.Bar(bar, progress, UiTheme.Blue);
            if (Ui.Button(new Rect(rect.xMax - 24f - 180f, rect.yMax - 62f, 180f, 42f), "CANCELAR", ButtonKind.Normal))
                busy = null;
        }

        /// <summary>Pergunta com dois botões. Só o "sim" faz alguma coisa.</summary>
        public void Confirm(string title, string message, string yesLabel, Action onYes,
            ButtonKind yesKind = ButtonKind.Primary, string noLabel = "CANCELAR")
        {
            dialog = new Dialog
            {
                title = title,
                message = message,
                labels = new[] { noLabel, yesLabel },
                kinds = new[] { ButtonKind.Normal, yesKind },
                actions = new[] { null, onYes }
            };
        }

        /// <summary>
        /// Pergunta com vários botões, da esquerda para a direita (o primeiro costuma ser o CANCELAR,
        /// com ação null).
        /// </summary>
        public void Choose(string title, string message, string[] labels, ButtonKind[] kinds, Action[] actions)
        {
            dialog = new Dialog
            {
                title = title,
                message = message,
                labels = labels,
                kinds = kinds,
                actions = actions
            };
        }

        /// <summary>Aviso com um botão só.</summary>
        public void Alert(string title, string message)
        {
            dialog = new Dialog
            {
                title = title,
                message = message,
                labels = new[] { "OK" },
                kinds = new[] { ButtonKind.Primary },
                actions = new Action[] { null }
            };
        }

        private void DrawDialog()
        {
            Dialog current = dialog;
            Ui.Flat(new Rect(0f, 0f, Ui.Width, Ui.Height), new Color(0.01f, 0.02f, 0.05f, 0.78f));

            float width = Mathf.Min(Ui.Width - 40f, 620f);
            float textHeight = Ui.TextHeight(current.message, 17, width - 48f, false);
            float height = 64f + textHeight + 90f;
            var rect = new Rect((Ui.Width - width) * 0.5f, (Ui.Height - height) * 0.5f, width, height);
            Ui.Window(rect);
            Ui.Label(new Rect(rect.x + 24f, rect.y + 14f, rect.width - 48f, 34f), current.title, 23, UiTheme.Yellow);
            Ui.Flat(new Rect(rect.x + 24f, rect.y + 52f, rect.width - 48f, 1f), UiTheme.Line);
            Ui.Label(new Rect(rect.x + 24f, rect.y + 60f, rect.width - 48f, textHeight), current.message, 17, UiTheme.Text,
                TextAnchor.UpperLeft, false);

            int count = current.labels.Length;
            float buttonWidth = Mathf.Min(240f, (rect.width - 48f - (count - 1) * 12f) / count);
            float x = rect.xMax - 24f - count * buttonWidth - (count - 1) * 12f;
            for (int i = 0; i < count; i++)
            {
                var button = new Rect(x + i * (buttonWidth + 12f), rect.yMax - 66f, buttonWidth, 46f);
                if (Ui.Button(button, current.labels[i], current.kinds[i]))
                {
                    dialog = null;
                    Action action = current.actions[i];
                    if (action != null) action();
                }
            }
        }

        // =====================================================================
        //  SAVE
        // =====================================================================

        /// <summary>Marca que algo mudou; o jogo grava sozinho logo em seguida.</summary>
        public void MarkDirty()
        {
            if (dirty) return;
            dirty = true;
            dirtySince = Time.unscaledTime;
        }

        /// <summary>Grava o save agora. Falso se o disco não aceitou (cheio, sem permissão).</summary>
        public bool SaveNow()
        {
            dirty = false;
            StoreActiveCareer();
            Data.sandboxCars.Clear();
            foreach (CarBuild build in sandboxCars.Values) Data.sandboxCars.Add(SaveMapper.ToSaved(build));
            if (Saves.Save(Data)) return true;
            Debug.LogWarning("[Racha Brasil] Não foi possível gravar o save: " + Saves.LastError);
            return false;
        }

        /// <summary>Passa a carreira em uso para o save em memória (ainda sem gravar no disco).</summary>
        private void StoreActiveCareer()
        {
            Data.career = Profile != null ? SaveMapper.ToSaved(Profile) : new SavedCareer();
            if (Profile != null)
                Data.career.lastPlayedUtc = DateTime.UtcNow.ToString("o", System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <summary>Editor ou build de teste: compra de mentira e save lacrado com a chave de teste.</summary>
#if UNITY_EDITOR || RB_TEST_BUILD
        public const bool IsTestBuild = true;
#else
        public const bool IsTestBuild = false;
#endif

        // =====================================================================
        //  LOJA DE DINHEIRO
        // =====================================================================

        /// <summary>
        /// Build de teste (símbolo RB_TEST_BUILD, ver TestBuildSupport) e o editor compram de mentira, sem
        /// cobrar; a escolha é feita na compilação, e o jogo de loja não leva o código da compra de mentira. No Android de loja quem cobra é o Google Play (com o pacote com.unity.purchasing
        /// instalado); no computador, o Steam (com o Steamworks.NET instalado). Qualquer outro build fica sem vender até ganhar um meio de pagamento de verdade.
        /// </summary>
        private static IPaymentProvider CreatePayments()
        {
#if UNITY_EDITOR || RB_TEST_BUILD
            return new TestPaymentProvider();
#elif RB_UNITY_IAP && UNITY_ANDROID
            return new GooglePlayPaymentProvider();
#elif RB_STEAMWORKS && UNITY_STANDALONE
            return new SteamPaymentProvider();
#else
            return new UnavailablePaymentProvider();
#endif
        }

        /// <summary>
        /// Põe no save um pagamento confirmado. Verdadeiro também quando ele já estava registrado.
        /// Só é verdadeiro com o save gravado no disco: é com essa resposta que a loja fecha o pedido,
        /// e pedido fechado sem gravar seria dinheiro pago e perdido. Se a gravação falha, a entrega é
        /// desfeita e a loja reapresenta o pagamento na próxima abertura.
        /// </summary>
        private bool DeliverMoneyPack(MoneyPack pack, string transactionId)
        {
            if (pack == null || string.IsNullOrEmpty(transactionId)) return false;
            if (MoneyStore.WasRecorded(Data.purchases, transactionId)) return true;
            string now = DateTime.UtcNow.ToString("o", System.Globalization.CultureInfo.InvariantCulture);
            if (!MoneyStore.Record(Data.purchases, Profile, pack, transactionId, Payments.IsTest, now)) return false;
            if (!SaveNow())
            {
                MoneyStore.Undo(Data.purchases, Profile, transactionId);
                Toast("Não deu para gravar a compra (confira o espaço do aparelho). O dinheiro entra na próxima vez que abrir o jogo.",
                    UiTheme.Red, 6f);
                return false;
            }

            Toast(Profile != null
                ? EconomyRules.Money(pack.money) + " na conta!"
                : "Compra recebida: o dinheiro entra na próxima carreira que você abrir.", UiTheme.Green, 4f);
            return true;
        }

        /// <summary>
        /// Compra um pacote de dinheiro. O dinheiro só entra depois que o pagamento é confirmado, e
        /// o save é gravado na hora (com o aviso na tela). <paramref name="done"/> só é chamado com
        /// uma mensagem quando há algo a dizer: o erro, ou que o pagamento continua na janela da loja.
        /// </summary>
        public void BuyMoneyPack(MoneyPack pack, Action<bool, string> done)
        {
            if (pack == null || !Payments.Available)
            {
                done(false, "A loja ainda não está aberta nesta versão.");
                return;
            }

            Payments.Purchase(pack, result =>
            {
                if (result != null && result.success) return;
                if (result != null && result.pending)
                    done(true, "Conclua o pagamento na janela da loja: o dinheiro entra assim que ela confirmar.");
                else
                    done(false, result != null && !string.IsNullOrEmpty(result.error) ? result.error : "A compra não foi concluída.");
            });
        }

        /// <summary>
        /// Começa uma carreira do zero. A que estava em uso não se perde: fica guardada com as
        /// outras (ver <see cref="CareerSlots"/>) e dá para voltar a ela pela tela CARREIRAS.
        /// </summary>
        public void StartNewCareer(string playerName)
        {
            StoreActiveCareer();
            CareerSlots.ShelveActive(Data);
            Profile = CareerManager.CreateNewProfile(playerName);
            MoneyStore.GrantPending(Data.purchases, Profile);
            Career = new CareerManager(Database, Profile);
            Network.SignIn(Profile.playerName, result => { });
            SaveNow();
        }

        /// <summary>
        /// Troca para a carreira guardada na posição <paramref name="index"/>; a atual fica guardada.
        /// Retorna falso, sem mudar nada, se ela não pôde ser lida.
        /// </summary>
        public bool SwitchCareer(int index)
        {
            if (index < 0 || index >= Data.shelvedCareers.Count) return false;
            PlayerProfile loaded = SaveMapper.ToProfile(Data.shelvedCareers[index], Database, LoadWarnings);
            if (loaded == null) return false;

            StoreActiveCareer();
            CareerSlots.Activate(Data, index);
            Profile = loaded;
            MoneyStore.GrantPending(Data.purchases, Profile);
            Career = new CareerManager(Database, Profile);
            Network.SignIn(Profile.playerName, result => { });
            SaveNow();
            return true;
        }

        /// <summary>Apaga só a carreira em uso. As guardadas, o modo livre e as opções ficam.</summary>
        public void DeleteActiveCareer()
        {
            Profile = null;
            Career = null;
            CareerSlots.DeleteActive(Data);
            SaveNow();
        }

        /// <summary>Apaga só a carreira guardada na posição <paramref name="index"/>.</summary>
        public void DeleteShelvedCareer(int index)
        {
            if (CareerSlots.DeleteShelved(Data, index)) SaveNow();
        }

        /// <summary>
        /// Apaga o save e volta o jogo ao estado de recém-instalado. Só a lista de compras fica: a
        /// compra paga que ainda não entrou em nenhuma carreira continua valendo para a próxima, e
        /// pagamento já entregue não é entregue de novo.
        /// </summary>
        public void DeleteAllData()
        {
            List<SavedPurchase> purchases = Data != null ? Data.purchases : null;
            Saves.Delete();
            dirty = false;
            LoadGame();
            if (purchases == null || purchases.Count == 0) return;
            Data.purchases = purchases;
            SaveNow();
        }

        /// <summary>Dinheiro comprado com dinheiro de verdade que entrou na carreira (-1 = a em uso; senão, a guardada nessa posição).</summary>
        public int BoughtMoneyIn(int shelvedIndex)
        {
            if (shelvedIndex < 0) return Profile != null ? Profile.stats.moneyBought : 0;
            if (shelvedIndex >= Data.shelvedCareers.Count) return 0;
            SavedCareer career = Data.shelvedCareers[shelvedIndex];
            return career != null && career.stats != null ? career.stats.moneyBought : 0;
        }

        /// <summary>Dinheiro comprado que já entrou em alguma carreira do save (é o que se perde ao apagar tudo).</summary>
        public int BoughtMoneyInAllCareers()
        {
            int total = BoughtMoneyIn(-1);
            for (int i = 0; i < Data.shelvedCareers.Count; i++) total += BoughtMoneyIn(i);
            return total;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && dirty && Data != null) SaveNow();
        }

        private void OnApplicationQuit()
        {
            CloseLiveRoom();
            if (dirty && Data != null) SaveNow();
        }

        private void OnDestroy()
        {
            CloseLiveRoom();
            if (Ui != null) Ui.Dispose();
        }

        // =====================================================================
        //  CARROS DO MODO LIVRE
        // =====================================================================

        /// <summary>
        /// O carro do modo livre (Corrida Rápida, Dinamômetro, Multiplayer) para esse modelo. Cada
        /// modelo guarda a sua preparação no save; na primeira vez vem original de fábrica.
        /// </summary>
        public CarBuild GetSandboxCar(string carId)
        {
            CarData car = Database.GetAvailableCar(carId);

            CarBuild build;
            if (!sandboxCars.TryGetValue(car.id, out build) || build == null)
            {
                build = CarBuild.CreateStock(car, Database);
                sandboxCars[car.id] = build;
            }

            return build;
        }

        /// <summary>No multiplayer valem os carros da carreira em uso; sem carreira, os do modo livre.</summary>
        public bool OnlineUsesCareer
        {
            get { return Profile != null && Profile.garage.Count > 0; }
        }

        /// <summary>O carro escolhido para o multiplayer.</summary>
        public CarBuild OnlineCar
        {
            get
            {
                if (!OnlineUsesCareer) return GetSandboxCar(Data.quickRace.carId);
                return Profile.FindCar(Data.online.carInstanceId) ?? Profile.ActiveCar ?? Profile.garage[0];
            }
        }

        /// <summary>Uma cópia do carro escolhido, para a corrida: no multiplayer nada gasta nem quebra de verdade.</summary>
        public CarBuild OnlineRaceCar()
        {
            return SaveMapper.ToBuild(SaveMapper.ToSaved(OnlineCar), Database);
        }

        /// <param name="build">O carro da garagem; nulo no modo livre.</param>
        public void SetOnlineCar(CarData car, CarBuild build)
        {
            if (build != null) Data.online.carInstanceId = build.instanceId;
            else Data.quickRace.carId = car.id;
            MarkDirty();
        }

        /// <summary>As últimas puxadas gravadas pelo datalogger, por carro (só enquanto o jogo está aberto).</summary>
        public RunLogBook Logs
        {
            get { return logBook; }
        }

        /// <summary>Guarda a gravação de uma puxada do carro.</summary>
        public void KeepRunLog(CarBuild build, RunLog log)
        {
            if (build != null && log != null) logBook.Add(build.instanceId, log);
        }

        /// <summary>Curva de dinamômetro fixada para comparar (por carro).</summary>
        public DynoResult GetPinnedDyno(CarBuild build)
        {
            DynoResult dyno;
            return build != null && pinnedDynos.TryGetValue(build.instanceId, out dyno) ? dyno : null;
        }

        public void SetPinnedDyno(CarBuild build, DynoResult dyno)
        {
            if (build == null) return;
            if (dyno == null) pinnedDynos.Remove(build.instanceId);
            else pinnedDynos[build.instanceId] = dyno;
        }

        // =====================================================================
        //  CORRIDA
        // =====================================================================

        /// <summary>Semente nova para cada largada.</summary>
        public int NextSeed()
        {
            raceCounter++;
            return unchecked(Environment.TickCount * 31 + raceCounter * 7919);
        }

        /// <summary>Opções do jogador que valem para qualquer corrida.</summary>
        public void ApplyRaceSettings(RaceSetup setup)
        {
            setup.autoShift = Data.settings.autoShift;
            if (Data.settings.proTree && setup.treeMode == TreeMode.Completo) setup.treeMode = TreeMode.Pro;
        }

        private static ILiveConnector CreateLiveConnector()
        {
#if RB_UNITY_RELAY
            return new UnityRelayConnector();
#else
            return new UnavailableLiveConnector();
#endif
        }

        /// <summary>Entra numa sala já conectada. O jogo segue rodando mesmo sem o foco enquanto ela existir.</summary>
        public LiveRoom OpenLiveRoom(ILiveLink link, bool isHost, string code)
        {
            CloseLiveRoom();
            string name = Profile != null && !string.IsNullOrEmpty(Profile.playerName) ? Profile.playerName : "Piloto";
            LiveRoom = new LiveRoom(link, isHost, code, name, Database);
            Application.runInBackground = true;
            return LiveRoom;
        }

        public void CloseLiveRoom()
        {
            if (LiveRoom == null) return;
            LiveRoom.Leave();
            LiveRoom = null;
            Application.runInBackground = false;
        }

        /// <summary>
        /// Guarda a puxada do jogador como fantasma (o serviço só fica com a melhor de cada pista e
        /// distância). É o que os outros jogadores enfrentam no multiplayer assíncrono.
        /// </summary>
        public GhostRun KeepPlayerGhost(DragRaceSession session)
        {
            if (session == null || session.Result == null) return null;
            LaneResult mine = session.Result.Player;
            if (!mine.finished || mine.foul != LaneFoul.None) return null;

            OnlinePlayer player = Network.LocalPlayer;
            GhostRun ghost = GhostRun.FromLane(session, 0, player != null ? player.id : "local",
                player != null ? player.displayName : "Você");
            if (ghost == null || !ghost.IsUsable) return null;
            Network.UploadGhost(ghost, result => { });
            MarkDirty();
            return ghost;
        }
    }
}
