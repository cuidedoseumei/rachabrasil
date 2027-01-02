using System;
using System.Collections.Generic;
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
    /// Corrida Rápida: escolhe o carro (do modo livre), a pista, a distância e o adversário e larga.
    /// Aqui nada custa e nada gasta: é o lugar de testar acerto e treinar largada.
    /// </summary>
    public sealed class QuickRaceScreen : GameScreen
    {
        public override string MusicId
        {
            get { return RachaBrasil.Audio.MusicCatalog.QuickRace; }
        }

        public override string BackdropShot
        {
            get { return "corrida"; }
        }

        private static readonly CarPrep[] Preps =
        {
            CarPrep.Original, CarPrep.Mexido, CarPrep.AspiradoForte, CarPrep.TurboDeRua, CarPrep.TurboForte, CarPrep.TurboDePista,
            CarPrep.Bolido
        };

        private PerformanceSummary summary;
        private string blockedReason;
        private bool stale = true;

        // O carro do adversário leva um bom tempo de conta (encomendas e acerto de pista): montado aos pedaços,
        // uns milissegundos por quadro, e guardado por carro + preparação + classe + pista. Mexer na pintura, no
        // piloto ou no carro do jogador (na mesma classe) não monta de novo, e largar usa o que já está pronto.
        private readonly Dictionary<string, CarBuild> opponents = new Dictionary<string, CarBuild>();
        private PresetJob opponentJob;
        private string opponentJobKey;
        private bool opponentPending;

        /// <summary>Tempo da montagem do adversário por quadro (s): o resto do quadro fica para a tela.</summary>
        private const float OpponentSliceSec = 0.012f;

        private string OpponentKey(SavedQuickRace choice, TrackData track, CarBuild player)
        {
            return choice.opponentCarId + "|" + choice.opponentPrep + "|" + (int)ClassFor(track, player) + "|" + track.id;
        }

        public override void Update(float deltaTime)
        {
            if (opponentJob == null) return;
            float until = Time.realtimeSinceStartup + OpponentSliceSec;
            bool more;
            do more = opponentJob.Step();
            while (more && Time.realtimeSinceStartup < until);
            if (more) return;
            opponents[opponentJobKey] = opponentJob.Build;
            opponentJob = null;
        }

        private SavedQuickRace Choice
        {
            get { return App.Data.quickRace; }
        }

        public override void OnShow()
        {
            SavedQuickRace choice = Choice;
            choice.carId = Database.GetAvailableCar(choice.carId).id;
            choice.opponentCarId = Database.GetAvailableCar(choice.opponentCarId).id;
            if (Database.GetTrack(choice.trackId) == null) choice.trackId = Database.tracks[0].id;
            choice.distance = Mathf.Clamp(choice.distance, 0, 2);
            choice.opponentPrep = Mathf.Clamp(choice.opponentPrep, 0, Preps.Length - 1);
            stale = true;
        }

        private void Changed()
        {
            stale = true;
            App.MarkDirty();
        }

        /// <summary>Classe do adversário para ele caber na categoria em que o jogador vai correr.</summary>
        public static EventClass ClassFor(TrackData track, CarBuild player)
        {
            if (track == null || !track.enforcesCategories || !CategoryRules.HasOfficialCategory(player)) return EventClass.Livre;
            return RivalMatcher.ClassFor(CategoryRules.Classify(player));
        }

        private RaceSetup BuildSetup()
        {
            SavedQuickRace choice = Choice;
            TrackData track = Database.GetTrack(choice.trackId);
            var distance = (RaceDistance)choice.distance;
            if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;

            CarBuild player = App.GetSandboxCar(choice.carId);
            CarBuild opponent = null;
            if (!choice.solo)
            {
                string key = OpponentKey(choice, track, player);
                CarBuild ready;
                if (!opponents.TryGetValue(key, out ready))
                {
                    // Só acontece se a corrida pedir o carro antes de a tela terminar de montar: aí vai de uma vez.
                    CarData opponentCar = Database.GetCar(choice.opponentCarId);
                    ready = BuildPresets.Create(Database, opponentCar, Preps[choice.opponentPrep], ClassFor(track, player), track);
                    opponents[key] = ready;
                }

                opponent = ready.Clone(); // o guardado não muda com a corrida
            }

            RaceSetup setup = RaceSetup.Create(track, distance, player, opponent, DriverProfile.FromSkill(choice.opponentSkill), App.NextSeed());
            setup.mode = GameMode.CorridaRapida;
            setup.playerName = "Você";
            setup.opponentName = SkillName(choice.opponentSkill);
            App.ApplyRaceSettings(setup);
            return setup;
        }

        private void Refresh()
        {
            SavedQuickRace choice = Choice;
            TrackData track = Database.GetTrack(choice.trackId);
            CarBuild player = App.GetSandboxCar(choice.carId);
            if (stale)
            {
                stale = false;
                if (!track.Supports((RaceDistance)choice.distance)) choice.distance = track.supports201 ? 0 : 1;
                summary = CarPhysicsCalculator.Evaluate(player, track, (RaceDistance)choice.distance, CategoryRules.Classify(player));
                opponentPending = true;
            }

            if (!opponentPending) return;
            if (!choice.solo)
            {
                string key = OpponentKey(choice, track, player);
                if (!opponents.ContainsKey(key))
                {
                    // Monta aos pedaços (no Update); até ficar pronto não dá para largar.
                    if (opponentJob == null || opponentJobKey != key)
                    {
                        opponentJob = BuildPresets.StartCreate(Database, Database.GetCar(choice.opponentCarId),
                            Preps[choice.opponentPrep], ClassFor(track, player), track);
                        opponentJobKey = key;
                    }

                    blockedReason = "Montando o carro do adversário... " +
                                    Mathf.RoundToInt(Mathf.Clamp01(opponentJob.Progress) * 100f) + "%";
                    return;
                }
            }

            opponentPending = false;
            opponentJob = null;
            RaceSetup setup = BuildSetup();
            if (!setup.Validate(out blockedReason)) return;
            blockedReason = null;
            if (!choice.solo && track.enforcesCategories && setup.opponentBuild.car.Drivetrain == DrivetrainType.AWD)
                blockedReason = "O adversário é de tração integral: só corre nas pistas No Prep. Troque o carro dele ou a pista.";
        }

        public override void Draw()
        {
            Refresh();
            App.Header("CORRIDA RÁPIDA", "Sem dinheiro e sem desgaste: é só correr");
            Rect area = ContentArea;
            float half = (area.width - 16f) * 0.5f;
            DrawPlayer(new Rect(area.x, area.y, half, area.height));
            DrawRace(new Rect(area.x + half + 16f, area.y, half, area.height));
        }

        private float playerScroll;
        private float playerContent = 420f;

        private void DrawPlayer(Rect rect)
        {
            SavedQuickRace choice = Choice;
            CarBuild build = App.GetSandboxCar(choice.carId);
            Rect inner = Ui.Panel(rect, "SEU CARRO");
            // Na interface ampliada o miolo do painel rola (os dois botões do pé ficam sempre à vista).
            bool large = UiScale.Large;
            float w = inner.width - (large ? 8f : 0f);
            float x0 = large ? 0f : inner.x;
            float y = large ? 0f : inner.y - 4f;
            if (large)
                Ui.BeginScroll(new Rect(inner.x, inner.y - 4f, inner.width, rect.yMax - 66f - (inner.y - 4f)), ref playerScroll, playerContent);

            int step = Ui.Stepper(new Rect(x0, y, w, 42f), build.car.NameWithYear, true, 17);
            if (step != 0)
            {
                choice.carId = NextCar(choice.carId, step);
                Changed();
                return;
            }

            y += 50f;
            float previewHeight = large ? Mathf.Clamp(rect.yMax - 66f - (inner.y - 4f) - 284f, 70f, 150f) : Mathf.Clamp(rect.height - 458f, 90f, 170f);
            Ui.Box(new Rect(x0, y, w, previewHeight), UiTheme.PanelDark);
            UiWidgets.DrawCar(Ui, new Rect(x0 + 30f, y + 14f, w - 60f, previewHeight - 28f), build);
            y += previewHeight + 6f;

            int paintStep = UiWidgets.PaintStepper(Ui, new Rect(x0, y, w, 32f), build.car, build.paintId);
            if (paintStep != 0)
            {
                build.paintId = CarPaints.Step(build.paintId, paintStep); // modo livre: pintura de graça
                Changed();
                return;
            }

            y += 40f;

            Ui.Label(new Rect(x0, y, w, 22f), UiWidgets.SpecLine(build, summary), 15, UiTheme.Text);
            y += 24f;
            string setupLine = (build.HasTurbo ? "Turbo " + Num(build.tune.boostBar, 2) + " bar" : "Aspirado") + " · Pneu " +
                               build.TireType.ToLabel() + " · " + FuelDatabase.Get(build.fuel).displayName;
            Ui.Label(new Rect(x0, y, w, 20f), setupLine, 13, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            y += 22f;
            RunResult run = summary.predictedRun;
            Ui.Label(new Rect(x0, y, w, 20f),
                "Previsão nesta pista: " + (run.finished ? Num(run.elapsedTime, 3) + " s a " + Num(run.trapSpeedKmh, 0) + " km/h" : "não completa") +
                " · risco de quebra " + UiWidgets.Percent(summary.breakdown.totalRisk), 13, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            y += 30f;

            Ui.Label(new Rect(x0, y, w, 18f), "PREPARAÇÃO PRONTA (troca as peças e o acerto)", 11, UiTheme.Yellow);
            y += 22f;
            // No celular são quatro por fileira: com três, a última fileira caía fora do pedaço visível do painel.
            int columns = large ? 4 : 3;
            float buttonWidth = (w - 6f * (columns - 1)) / columns;
            for (int i = 0; i < Preps.Length; i++)
            {
                var button = new Rect(x0 + (i % columns) * (buttonWidth + 6f), y + (i / columns) * 44f, buttonWidth, 38f);
                if (Ui.Button(button, Preps[i].ToLabel().ToUpper(), ButtonKind.Normal, true, large ? 13 : 12))
                {
                    BuildPresets.Apply(Database, build, Preps[i]);
                    List<BuildWarning> issues = BuildPresets.TuneForTrack(build, Database.GetTrack(choice.trackId),
                        (RaceDistance)choice.distance);
                    if (BuildPresets.FitRequiredCage(Database, build, Database.GetTrack(choice.trackId), (RaceDistance)choice.distance))
                        issues = BuildPresets.TuneForTrack(build, Database.GetTrack(choice.trackId), (RaceDistance)choice.distance);
                    Changed();
                    // Acerto com margem de segurança; se uma peça não deixa, avisa qual.
                    if (issues.Count > 0)
                        App.Toast(build.car.displayName + ": " + Preps[i].ToLabel() + ". " + issues[0].message,
                            issues[0].severity == WarningSeverity.Critico ? UiTheme.Red : UiTheme.Yellow, 7f);
                    else
                        App.Toast(build.car.displayName + ": " + Preps[i].ToLabel() + ", acertado com margem de segurança.", UiTheme.Text);
                }
            }

            if (large)
            {
                int rows = (Preps.Length + columns - 1) / columns;
                playerContent = y + rows * 44f;
                Ui.EndScroll();
            }

            float by = rect.yMax - 62f;
            float halfWidth = (w - 10f) * 0.5f;
            if (Ui.Button(new Rect(inner.x, by, halfWidth, 50f), "OFICINA LIVRE", ButtonKind.Normal, true, 17, UiIcon.Wrench))
                App.Push(new WorkshopScreen(build, null, "OFICINA LIVRE"));
            if (Ui.Button(new Rect(inner.x + halfWidth + 10f, by, halfWidth, 50f), "DINAMÔMETRO", ButtonKind.Normal, true, 17, UiIcon.Gauge))
                App.Push(new DynoScreen(build, Database.GetTrack(choice.trackId), "Modo livre"));
        }

        private void DrawRace(Rect rect)
        {
            SavedQuickRace choice = Choice;
            TrackData track = Database.GetTrack(choice.trackId);
            Rect inner = Ui.Panel(rect, "A CORRIDA");
            float y = inner.y - 4f;
            float w = inner.width;

            Ui.Label(new Rect(inner.x, y, w, 18f), "PISTA", 11, UiTheme.Yellow);
            y += 20f;
            int step = Ui.Stepper(new Rect(inner.x, y, w - 100f, 42f), track.displayName, true, 16);
            if (step != 0)
            {
                int index = Database.tracks.IndexOf(track);
                choice.trackId = Database.tracks[(index + step + Database.tracks.Count) % Database.tracks.Count].id;
                Changed();
                return;
            }

            bool both = track.DistanceCount > 1;
            if (Ui.Button(new Rect(inner.xMax - 94f, y, 94f, 42f), ((RaceDistance)choice.distance).ToLabel(), ButtonKind.Normal, both, 15))
            {
                choice.distance = (int)track.NextDistance((RaceDistance)choice.distance);
                Changed();
            }

            y += 46f;
            Ui.Label(new Rect(inner.x, y, w, 18f), UiWidgets.TrackLine(track), 12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            y += 18f;
            CarBuild player = App.GetSandboxCar(choice.carId);
            string rule = track.enforcesCategories
                ? (CategoryRules.HasOfficialCategory(player) ? "Pista oficial · sua categoria: " + CategoryRules.Classify(player).ToLabel() : "Pista oficial · exige categoria")
                : "No Prep · categoria livre, largada na lanterna: queimou, perdeu";
            Ui.Label(new Rect(inner.x, y, w, 18f), rule, 12, UiTheme.Blue, TextAnchor.MiddleLeft, false);
            y += 30f;

            Ui.Label(new Rect(inner.x, y, w, 18f), "ADVERSÁRIO", 11, UiTheme.Yellow);
            y += 22f;
            bool solo = Ui.Toggle(new Rect(inner.x, y, w, 44f), "Puxada solo (treino, sem adversário)", choice.solo);
            if (solo != choice.solo)
            {
                choice.solo = solo;
                Changed();
            }

            y += 50f;
            CarData opponentCar = Database.GetCar(choice.opponentCarId);
            step = Ui.Stepper(new Rect(inner.x, y, w, 40f), opponentCar.NameWithYear, !choice.solo, 15);
            if (step != 0)
            {
                choice.opponentCarId = NextCar(choice.opponentCarId, step);
                Changed();
            }

            y += 46f;
            step = Ui.Stepper(new Rect(inner.x, y, w, 40f), "Preparação: " + Preps[choice.opponentPrep].ToLabel(), !choice.solo, 15);
            if (step != 0)
            {
                choice.opponentPrep = (choice.opponentPrep + step + Preps.Length) % Preps.Length;
                Changed();
            }

            y += 50f;
            Ui.Label(new Rect(inner.x, y, w * 0.6f, 22f), "Piloto: " + SkillName(choice.opponentSkill), 14,
                choice.solo ? UiTheme.TextFaint : UiTheme.Text);
            y += 26f;
            float skill = Ui.Slider(new Rect(inner.x + 4f, y, w - 8f, 22f), choice.opponentSkill, 0f, 1f, 0.05f, !choice.solo);
            if (Mathf.Abs(skill - choice.opponentSkill) > 0.001f)
            {
                choice.opponentSkill = skill;
                App.MarkDirty();
            }

            // ---- largar
            var go = new Rect(inner.x, rect.yMax - 72f, w, 60f);
            if (blockedReason != null)
            {
                float height = Ui.TextHeight(blockedReason, 13, w, false);
                Ui.Label(new Rect(inner.x, go.y - height - 8f, w, height), blockedReason, 13, UiTheme.Orange, TextAnchor.UpperLeft, false);
            }

            // O Apocalipse usa o carro, a pista e a distância daqui; a preparação e o nível do piloto do
            // adversário valem para os quinze rivais.
            // A Meia Milha usa o carro e os rivais daqui, mas sempre na pista de 804 m.
            float cupWidth = Mathf.Min(176f, w * 0.29f);
            var mile = new Rect(go.xMax - cupWidth, go.y, cupWidth, go.height);
            var cup = new Rect(mile.x - cupWidth - 8f, go.y, cupWidth, go.height);
            go.width -= (cupWidth + 8f) * 2f;
            if (Ui.Button(go, blockedReason == null ? "LARGAR" : opponentPending ? "AGUARDE" : "NÃO PODE", ButtonKind.Primary, blockedReason == null, 22,
                    blockedReason == null ? UiIcon.Flag : UiIcon.None))
                Go();
            if (Ui.Button(cup, Tournament.Name.ToUpper(), ButtonKind.Normal, true, 15, UiIcon.Trophy)) StartTournament();
            if (Ui.Button(mile, HalfMileEvent.Name.ToUpper(), ButtonKind.Normal, true, 15, UiIcon.Gauge)) StartHalfMile();
        }

        /// <summary>A Meia Milha: velocidade em 804 m, por tração, na única pista comprida o bastante.</summary>
        private void StartHalfMile()
        {
            SavedQuickRace choice = Choice;
            TrackData track = Database.GetTrack(SpecialEvents.HalfMileTrackId);
            CarBuild player = App.GetSandboxCar(choice.carId);

            string reason = SpecialEvents.HalfMileTrackBlock(track);
            if (reason == null) CategoryRules.CanEnterOpen(player, track, HalfMileEvent.Distance, out reason);
            if (reason != null)
            {
                App.Toast(reason, UiTheme.Orange, 6f);
                return;
            }

            App.SaveNow();
            HalfMileEvent halfMile = SpecialEvents.CreateHalfMile(Database, player, "Você", track, Preps[choice.opponentPrep],
                choice.opponentSkill, App.NextSeed());
            App.Push(new HalfMileScreen(halfMile, Preps[choice.opponentPrep].ToLabel()));
        }

        /// <summary>O torneio Apocalipse: 16 pilotos, pista tratada, categoria aberta.</summary>
        private void StartTournament()
        {
            SavedQuickRace choice = Choice;
            TrackData track = Database.GetTrack(choice.trackId);
            var distance = (RaceDistance)choice.distance;
            CarBuild player = App.GetSandboxCar(choice.carId);

            string reason = TournamentField.TrackBlock(track);
            if (reason == null) CategoryRules.CanEnterOpen(player, track, distance, out reason);
            if (reason != null)
            {
                App.Toast(reason, UiTheme.Orange, 6f);
                return;
            }

            App.SaveNow();
            Tournament tournament = TournamentField.Create(Database, player, "Você", track, distance, Preps[choice.opponentPrep],
                choice.opponentSkill, App.NextSeed());
            App.Push(new TournamentScreen(tournament, Preps[choice.opponentPrep].ToLabel()));
        }

        public override void OnConfirm()
        {
            Refresh();
            if (blockedReason == null) Go();
        }

        private void Go()
        {
            App.SaveNow();
            App.Push(RaceScreen.ForQuickRace(BuildSetup));
        }

        private string NextCar(string carId, int step)
        {
            List<CarData> cars = Database.AvailableCars;
            int index = cars.FindIndex(c => c.id == carId);
            return cars[(index + step + cars.Count) % cars.Count].id;
        }

        private static string SkillName(float skill)
        {
            if (skill < 0.25f) return "Novato";
            if (skill < 0.5f) return "Piloto de fim de semana";
            if (skill < 0.75f) return "Piloto experiente";
            return skill < 0.95f ? "Profissional" : "Lenda da pista";
        }
    }

    /// <summary>
    /// A corrida em si, vista pelos menus: liga os componentes da pista (controles, controlador,
    /// câmeras e painel), cuida da pausa e, quando a corrida acaba, fecha a conta conforme o modo
    /// (Carreira paga e desgasta; Corrida Rápida só mostra; Multiplayer registra o desafio).
    /// </summary>
    public sealed class RaceScreen : GameScreen
    {
        /// <summary>Altura da música na pista fora dos momentos em que ela sobe.</summary>
        private const float QuietMusic = 0.22f;
        private DragRaceSession musicSession;
        private bool musicBurnoutBegan;

        public override string MusicId
        {
            get
            {
                DragRaceSession session = startError == null ? Session : null;
                return session != null && session.Setup != null && session.Setup.track != null
                    ? RachaBrasil.Audio.MusicCatalog.ForTrack(session.Setup.track.id)
                    : null;
            }
        }

        /// <summary>A música da pista só sobe antes do burnout e antes do alinhamento.</summary>
        public override float MusicLevel
        {
            get
            {
                DragRaceSession session = startError == null ? Session : null;
                RaceLane player = session != null ? session.Player : null;
                if (player == null) return 1f;
                if (session != musicSession)
                {
                    musicSession = session;
                    musicBurnoutBegan = false;
                }

                if (player.stage == LaneStage.Burnout && player.burnoutThrottle > 0.05f) musicBurnoutBegan = true;
                return RachaBrasil.Audio.MusicCatalog.RaceMusicLoud(player.stage, musicBurnoutBegan) ? 1f : QuietMusic;
            }
        }

        private enum Kind
        {
            Quick,
            Career,
            Challenge,
            Tournament,
            Tutorial,
            Practice,
            Live
        }

        private Kind kind;
        private Func<RaceSetup> setupFactory;
        private CareerRace careerRace;
        private GhostChallenge challenge;
        private LiveRoom room;
        private string startErrorTitle = "O CARRO NÃO PODE ENTRAR";
        private Action<RaceResult> onResult;

        // Tutorial da primeira corrida: quem desenha e o que fazer ao terminar (ou pular).
        private RaceTutorialCoach coach;
        private Action onTutorialDone;
        private string tutorialDoneLabel;
        /// <summary>A corrida continua parada até este quadro (o Enter que fechou o cartão não vira "alinhar").</summary>
        private int tutorialHoldUntilFrame;

        private RaceOutcome outcome;
        private bool resultHandled;
        private bool paused;
        private string startError;
        private string resultNote;
        private Color resultNoteColor = Color.white;
        private int raceNumber;

        // O datalogger abre por cima da tela de resultado: ao voltar, o resultado continua lá (a corrida não
        // é encerrada nem começada de novo).
        private bool viewingLog;

        // A papeleta da puxada que acabou (montada uma vez, para a data e o número não mudarem).
        private TimeSlip slip;
        private static int slipCounter;

        private RaceScreen()
        {
        }

        /// <param name="setupFactory">Monta a corrida; é chamado de novo a cada "de novo" (semente nova).</param>
        public static RaceScreen ForQuickRace(Func<RaceSetup> setupFactory)
        {
            return new RaceScreen { kind = Kind.Quick, setupFactory = setupFactory };
        }

        /// <summary>Treino livre da carreira: puxada solo com o carro da garagem, sem custo nem desgaste.</summary>
        public static RaceScreen ForPractice(Func<RaceSetup> setupFactory)
        {
            return new RaceScreen { kind = Kind.Practice, setupFactory = setupFactory };
        }

        /// <summary>Corrida da carreira já inscrita (inscrição e combustível pagos).</summary>
        public static RaceScreen ForCareer(CareerRace race)
        {
            return new RaceScreen { kind = Kind.Career, careerRace = race };
        }

        /// <summary>Desafio do multiplayer assíncrono contra um fantasma.</summary>
        public static RaceScreen ForChallenge(GhostChallenge challenge, Func<RaceSetup> setupFactory)
        {
            return new RaceScreen { kind = Kind.Challenge, challenge = challenge, setupFactory = setupFactory };
        }

        /// <summary>
        /// Puxada de torneio (tomada de tempo ou bateria): vale uma vez só, sem "de novo", e o
        /// resultado volta para a tela do torneio por <paramref name="onResult"/>.
        /// </summary>
        public static RaceScreen ForTournament(RaceSetup setup, Action<RaceResult> onResult)
        {
            return new RaceScreen { kind = Kind.Tournament, setupFactory = () => setup, onResult = onResult };
        }

        /// <summary>
        /// O tutorial de uma corrida só, antes da primeira carreira (ou pelas Opções). Ao terminar ou
        /// pular, marca o tutorial como visto e chama <paramref name="onDone"/>.
        /// </summary>
        public static RaceScreen ForTutorial(Action onDone, string doneLabel)
        {
            var screen = new RaceScreen { kind = Kind.Tutorial, onTutorialDone = onDone, tutorialDoneLabel = doneLabel };
            screen.setupFactory = () => RaceTutorial.CreateSetup(screen.App.Database, screen.App.NextSeed());
            return screen;
        }

        /// <summary>
        /// Corrida do x1 ao vivo, já combinada na sala. Não para no menu nem se repete: a revanche sai da sala.
        /// </summary>
        public static RaceScreen ForLive(LiveRoom room, int seed)
        {
            return new RaceScreen { kind = Kind.Live, room = room, setupFactory = () => room.CreateRaceSetup(seed) };
        }

        private bool IsTutorial
        {
            get { return kind == Kind.Tutorial; }
        }

        /// <summary>Corrida que vale: não dá para repetir, e largar no meio é perder.</summary>
        private bool OneShot
        {
            get { return kind == Kind.Career || kind == Kind.Tournament || kind == Kind.Live; }
        }

        public override bool ShowsWorld
        {
            get { return startError == null; }
        }

        private DragRaceSession Session
        {
            get { return App.Race.Session; }
        }

        private bool Finished
        {
            get { return Session != null && Session.IsFinished; }
        }

        // =====================================================================
        //  CICLO
        // =====================================================================

        public override void OnShow()
        {
            App.SetRaceComponentsActive(true);
            if (viewingLog)
            {
                viewingLog = false;
                return;
            }

            StartRace();
        }

        public override void OnHide()
        {
            if (!viewingLog) App.Race.StopRace();
            App.SetRaceComponentsActive(false);
            App.Hud.hideInstruction = false;
        }

        private void StartRace()
        {
            raceNumber++;
            outcome = null;
            resultHandled = false;
            resultNote = null;
            slip = null;
            paused = false;
            startError = null;

            RaceSetup setup = kind == Kind.Career ? careerRace.setup : setupFactory();
            if (IsTutorial)
            {
                // Na primeira vez o tutorial começa pela apresentação; "de novo" vai direto ao burnout.
                if (coach == null) coach = new RaceTutorialCoach();
                else coach.Tutorial.Restart();
                App.Hud.hideInstruction = true;
                tutorialHoldUntilFrame = 0;
            }

            if (!App.Race.StartRace(setup)) startError = App.Race.LastError ?? "Não foi possível começar a corrida.";
            // O outro não pode ficar esperando um carro que não vem.
            if (kind == Kind.Live && startError != null) room.Leave();
        }

        public override void Update(float deltaTime)
        {
            if (startError != null) return;

            bool finished = Finished;
            App.RaceInput.drivingButtonsActive = !finished && !paused;
            App.RaceInput.resultButtonsActive = false;
            bool tutorialHold = false;
            if (IsTutorial && !paused)
            {
                RaceTutorial tutorial = coach.Tutorial;
                // Na dica da troca, apertar a troca (E ou o botão TROCA) já é continuar: a marcha entra
                // neste mesmo quadro.
                if (tutorial.Step == TutorialStep.ShiftTips && App.RaceInput.Frame.shiftUp) tutorial.Continue();
                tutorial.Observe(Session);
                tutorialHold = tutorial.WantsPause || Time.frameCount <= tutorialHoldUntilFrame;
            }

            if (kind == Kind.Live && !finished && OpponentLeftBeforeTheRace())
            {
                startErrorTitle = "A CORRIDA NÃO ACONTECEU";
                startError = room.CloseReason ?? "O adversário saiu da sala.";
                App.Race.StopRace();
                return;
            }

            // Ao vivo o menu abre por cima e a corrida continua: o outro está correndo.
            App.Race.Paused = (paused || tutorialHold) && !finished && kind != Kind.Live;

            if (finished && !resultHandled) HandleResult();
            if (!OneShot && !paused && App.RaceInput.Frame.restart) StartRace();
        }

        /// <summary>O outro saiu e o jogador ainda não largou: não há corrida para terminar.</summary>
        private bool OpponentLeftBeforeTheRace()
        {
            DragRaceSession session = Session;
            return session != null && session.IsLive && session.Setup.liveOpponent.Left && !session.Player.launched;
        }

        private void FinishLiveRace(DragRaceSession session)
        {
            RaceResult result = session.Result;
            App.KeepPlayerGhost(session);
            if (!room.FinishRace(result))
            {
                resultNote = (room.CloseReason ?? "O adversário saiu.") + " Esta não conta no placar.";
                resultNoteColor = UiTheme.Orange;
                return;
            }

            if (result.winnerLane == 0) App.Data.online.wins++;
            else if (result.winnerLane == 1) App.Data.online.losses++;
            App.SaveNow();
            resultNote = "Placar da sala: você " + room.LocalWins + " × " + room.OpponentWins + " " + room.OpponentName;
            resultNoteColor = result.winnerLane == 0 ? UiTheme.Green : (result.winnerLane == 1 ? UiTheme.Red : UiTheme.TextDim);
        }

        private void HandleResult()
        {
            resultHandled = true;
            slipCounter++;
            slip = TimeSlip.Build(Session.Setup, Session.Result, System.DateTime.Now.ToString("dd/MM/yyyy HH:mm"), slipCounter);
            paused = false;
            DragRaceSession session = Session;
            RaceResult result = session.Result;
            App.KeepRunLog(session.Setup.playerBuild, session.PlayerLog);

            switch (kind)
            {
                case Kind.Career:
                    outcome = App.Career.CompleteRace(careerRace, result);
                    App.KeepPlayerGhost(session);
                    App.SaveNow();
                    break;

                case Kind.Tournament:
                    if (onResult != null) onResult(result);
                    break;

                case Kind.Live:
                    FinishLiveRace(session);
                    break;

                case Kind.Tutorial:
                case Kind.Practice:
                    break;

                case Kind.Challenge:
                    GhostRun mine = App.KeepPlayerGhost(session);
                    resultNote = "Enviando o resultado...";
                    resultNoteColor = UiTheme.TextDim;
                    int sentFrom = raceNumber;
                    App.Network.SubmitChallengeResult(challenge, mine, result.playerWon, result.marginSec, reply =>
                    {
                        // A resposta de uma corrida antiga não pode escrever por cima da atual.
                        if (sentFrom == raceNumber) OnChallengeSubmitted(reply);
                    });
                    App.MarkDirty();
                    break;

                default:
                    if (App.KeepPlayerGhost(session) != null)
                    {
                        resultNote = "Puxada guardada: se for a sua melhor nesta pista, vira o seu fantasma no Multiplayer.";
                        resultNoteColor = UiTheme.TextDim;
                    }

                    break;
            }
        }

        private void OnChallengeSubmitted(NetworkResult<ChallengeOutcome> reply)
        {
            if (!reply.ok)
            {
                resultNote = "Resultado não registrado: " + reply.error;
                resultNoteColor = UiTheme.Orange;
                return;
            }

            ChallengeOutcome value = reply.value;
            if (challenge.isOwnGhost)
                resultNote = value.won ? "Você bateu o seu próprio fantasma." : "O seu fantasma ainda é mais rápido.";
            else
                resultNote = (value.won ? "Desafio vencido! " : "Desafio perdido. ") + "Placar: " + value.totalWins + " V · " + value.totalLosses + " D";
            resultNoteColor = value.won ? UiTheme.Green : UiTheme.Red;
            App.MarkDirty();
        }

        // =====================================================================
        //  TECLAS
        // =====================================================================

        public override void OnBack()
        {
            if (startError != null) App.Back();
            else if (Finished) Leave();
            else paused = !paused;
        }

        public override void OnConfirm()
        {
            if (startError != null) App.Back();
            else if (Finished && resultHandled) PrimaryAction();
            else if (IsTutorial && !paused && coach.Tutorial.WantsPause) AnswerCard(RaceTutorialCoach.CardAnswer.Continue);
        }

        private void PrimaryAction()
        {
            if (OneShot || IsTutorial) Leave();
            else StartRace();
        }

        private void Leave()
        {
            if (kind == Kind.Career && outcome != null) App.Replace(new PostRaceScreen(careerRace, outcome));
            else if (IsTutorial) FinishTutorial();
            else App.Back();
        }

        /// <summary>Fim do tutorial (terminado ou pulado): não aparece mais sozinho.</summary>
        private void FinishTutorial()
        {
            App.Data.settings.tutorialDone = true;
            App.MarkDirty();
            if (onTutorialDone != null) onTutorialDone();
            else App.Back();
        }

        /// <summary>Resposta a um cartão do tutorial (botão ou Enter).</summary>
        private void AnswerCard(RaceTutorialCoach.CardAnswer answer)
        {
            if (answer == RaceTutorialCoach.CardAnswer.Skip)
            {
                FinishTutorial();
                return;
            }

            if (answer != RaceTutorialCoach.CardAnswer.Continue) return;
            RaceTutorial tutorial = coach.Tutorial;
            if (tutorial.Step == TutorialStep.ShiftTips) App.Race.RequestShift();
            tutorial.Continue();
            // A corrida volta no quadro seguinte: o Enter (ou o toque) que fechou o cartão não vale na pista.
            tutorialHoldUntilFrame = Time.frameCount + 1;
        }

        /// <summary>Largar a corrida no meio. Na carreira ela termina sem o jogador e conta como derrota.</summary>
        private void GiveUp()
        {
            paused = false;
            if (!OneShot || kind == Kind.Live)
            {
                if (kind == Kind.Live) room.Leave();
                App.Back();
                return;
            }

            App.Race.Paused = false;
            App.Race.GiveUp();
        }

        // =====================================================================
        //  DESENHO
        // =====================================================================

        public override void Draw()
        {
            if (startError != null)
            {
                DrawStartError();
                return;
            }

            DragRaceSession session = Session;
            if (session == null) return;

            if (session.IsFinished)
            {
                if (resultHandled) DrawResultButtons();
                return;
            }

            if (paused)
            {
                DrawPause();
                return;
            }

            if (IsTutorial) DrawTutorial(session);

            // Botão de pausa: abaixo das barras da esquerda, fora do caminho dos pedais.
            var pause = new Rect(Ui.Safe.x + 12f, 146f, UiScale.Pick(96f, 108f), UiScale.Pick(34f, 40f));
            Ui.Box(pause, new Color(0f, 0f, 0f, 0.5f));
            Color pauseColor = Ui.Hover(pause) ? UiTheme.Yellow : UiTheme.Text;
            Ui.Icon(new Rect(pause.x + 10f, pause.y + (pause.height - 18f) * 0.5f, 18f, 18f), UiIcon.Pause, pauseColor);
            Ui.Shadowed(new Rect(pause.x + 34f, pause.y, pause.width - 38f, pause.height), kind == Kind.Live ? "MENU" : "PAUSA", UiScale.Large ? 14 : 13, pauseColor);
            if (Ui.Clicked(pause)) paused = true;
        }

        private void DrawTutorial(DragRaceSession session)
        {
            RaceTutorialCoach.CardAnswer answer = coach.Draw(Ui, App.Hud, session, App.RaceInput.TouchUiVisible);
            if (answer != RaceTutorialCoach.CardAnswer.None)
            {
                AnswerCard(answer);
                return;
            }

            // Fora dos cartões, o pular fica no canto de cima à direita, longe dos pedais e do pinheirinho.
            if (coach.Tutorial.WantsPause) return;
            Rect safe = Ui.Safe;
            var skip = new Rect(safe.xMax - 12f - 200f, Mathf.Max(safe.y, 0f) + 8f, 200f, UiScale.Pick(34f, 40f));
            if (Ui.Button(skip, "PULAR TUTORIAL", ButtonKind.Quiet, true, 14, UiIcon.Exit)) FinishTutorial();
        }

        private void DrawStartError()
        {
            App.Header("CORRIDA");
            Rect area = ContentArea;
            float width = Mathf.Min(area.width, 720f);
            var panel = new Rect(area.x + (area.width - width) * 0.5f, area.y + 60f, width, 260f);
            Rect inner = Ui.Panel(panel, startErrorTitle);
            Ui.Label(new Rect(inner.x, inner.y, inner.width, 120f), startError, 17, UiTheme.Text, TextAnchor.UpperLeft, false);
            if (Ui.Button(new Rect(inner.xMax - 220f, panel.yMax - 66f, 220f, 50f), "VOLTAR", ButtonKind.Primary, icon: UiIcon.Back))
                App.Back();
        }

        private void DrawPause()
        {
            Ui.Box(new Rect(0f, 0f, Ui.Width, Ui.Height), new Color(0f, 0f, 0f, 0.66f));
            float width = Mathf.Min(Ui.Width - 40f, 460f);
            bool career = OneShot;
            float height = career ? 262f : 318f;
            var panel = new Rect((Ui.Width - width) * 0.5f, (Ui.Height - height) * 0.5f, width, height);
            Rect inner = Ui.Panel(panel, kind == Kind.Live ? "MENU · A CORRIDA CONTINUA" : "PAUSA");
            float y = inner.y;

            if (Ui.Button(new Rect(inner.x, y, inner.width, 54f), "CONTINUAR", ButtonKind.Primary, true, 17, UiIcon.Play)) paused = false;
            y += 62f;

            if (!career)
            {
                if (Ui.Button(new Rect(inner.x, y, inner.width, 48f), "COMEÇAR DE NOVO", ButtonKind.Normal, true, 17, UiIcon.Repeat)) StartRace();
                y += 56f;
            }

            bool auto = Ui.Toggle(new Rect(inner.x, y, inner.width, 46f), "Câmbio automático (próxima corrida)", Settings.autoShift);
            if (auto != Settings.autoShift)
            {
                Settings.autoShift = auto;
                App.MarkDirty();
            }

            y += 54f;
            string exitLabel = IsTutorial ? "PULAR TUTORIAL" : (career ? "DESISTIR DA CORRIDA" : "SAIR DA CORRIDA");
            if (Ui.Button(new Rect(inner.x, y, inner.width, 48f), exitLabel, IsTutorial ? ButtonKind.Normal : ButtonKind.Danger, icon: UiIcon.Exit))
            {
                if (IsTutorial)
                {
                    paused = false;
                    FinishTutorial();
                }
                else if (kind == Kind.Tournament)
                {
                    App.Confirm("Desistir?", "No evento a puxada vale uma vez só: desistir agora é ficar sem marca ou perder a bateria.",
                        "DESISTIR", GiveUp, ButtonKind.Danger);
                }
                else if (kind == Kind.Live)
                {
                    App.Confirm("Sair da sala?", "O outro jogador fica sem adversário e a sala fecha.", "SAIR", GiveUp, ButtonKind.Danger);
                }
                else if (career)
                {
                    App.Confirm("Desistir?",
                        "A inscrição e o combustível já foram pagos e não voltam. O carro fica sem piloto e a corrida termina como " +
                        "estiver: se o adversário chegar, é derrota.",
                        "DESISTIR", GiveUp, ButtonKind.Danger);
                }
                else
                {
                    GiveUp();
                }
            }
        }

        private void DrawResultButtons()
        {
            if (IsTutorial)
            {
                DrawTutorialResultButtons();
                return;
            }

            if (UiScale.Large)
            {
                DrawResultButtonsBeside();
                return;
            }

            // O painel de resultado (RaceHud) vai de y=96 a y=566, com 800 de largura; os botões
            // acompanham o painel quando ele abre espaço para o placar.
            float cx = ResultLayout.PanelCenterX(Ui.Width);
            const float y = 582f;

            if (resultNote != null)
            {
                Ui.Box(new Rect(cx - 400f, y + 62f, 800f, 30f), new Color(0f, 0f, 0f, 0.7f));
                Ui.Label(new Rect(cx - 390f, y + 62f, 780f, 30f), resultNote, 14, resultNoteColor, TextAnchor.MiddleCenter);
            }

            // Uma fileira só, centrada no painel: a ação principal, a papeleta e (com injeção) o datalogger.
            bool career = OneShot;
            bool log = HasDatalogger;
            const float gap = 12f;
            float primaryWidth = career ? 320f : 230f;
            float secondWidth = career ? 0f : 250f;
            const float slipWidth = 160f;
            float logWidth = log ? 170f : 0f;
            float total = primaryWidth + (career ? 0f : secondWidth + gap) + gap + slipWidth + (log ? gap + logWidth : 0f);
            float x = Mathf.Clamp(cx - total * 0.5f, 16f, Mathf.Max(16f, Ui.Width - 16f - total));

            if (career)
            {
                if (Ui.Button(new Rect(x, y, primaryWidth, 56f), kind == Kind.Live ? "VOLTAR PARA A SALA" : "CONTINUAR", ButtonKind.Primary, true, 20, UiIcon.Play)) Leave();
                x += primaryWidth + gap;
            }
            else
            {
                if (Ui.Button(new Rect(x, y, primaryWidth, 56f), "DE NOVO", ButtonKind.Primary, true, 20, UiIcon.Repeat)) StartRace();
                x += primaryWidth + gap;
                if (Ui.Button(new Rect(x, y, secondWidth, 56f), kind == Kind.Challenge ? "VOLTAR AOS DESAFIOS" : (kind == Kind.Practice ? "TROCAR PISTA" : "TROCAR CARRO OU PISTA"),
                        ButtonKind.Normal, true, 15))
                    Leave();
                x += secondWidth + gap;
            }

            if (Ui.Button(new Rect(x, y, slipWidth, 56f), "PAPELETA", ButtonKind.Normal, slip != null, 16, UiIcon.Flag)) OpenTimeSlip();
            x += slipWidth + gap;

            if (log && Ui.Button(new Rect(x, y, logWidth, 56f), "DATALOGGER", ButtonKind.Normal, true, 16, UiIcon.Chart))
                OpenDatalogger();
        }

        /// <summary>Interface ampliada: os botões do resultado numa coluna à direita do painel, do pé para cima.</summary>
        private void DrawResultButtonsBeside()
        {
            Rect safe = Ui.Safe;
            Rect panel = ResultLayout.Panel(Ui.Width, Ui.Height, Mathf.Max(0f, safe.x), Mathf.Max(0f, Ui.Width - safe.xMax));
            float x = panel.xMax + 12f;
            float w = ResultLayout.SideButtonsWidth;
            float y = panel.yMax;

            if (OneShot)
            {
                y -= 72f;
                if (Ui.Button(new Rect(x, y, w, 72f), kind == Kind.Live ? "VOLTAR À SALA" : "CONTINUAR", ButtonKind.Primary, true, 22, UiIcon.Play)) Leave();
            }
            else
            {
                y -= 72f;
                if (Ui.Button(new Rect(x, y, w, 72f), "DE NOVO", ButtonKind.Primary, true, 22, UiIcon.Repeat)) StartRace();
                y -= 66f;
                if (Ui.Button(new Rect(x, y, w, 58f), kind == Kind.Challenge ? "DESAFIOS" : (kind == Kind.Practice ? "TROCAR PISTA" : "CARRO OU PISTA"), ButtonKind.Normal, true, 17,
                        kind == Kind.Challenge ? UiIcon.People : UiIcon.Swap))
                    Leave();
            }

            y -= 66f;
            if (Ui.Button(new Rect(x, y, w, 58f), "PAPELETA", ButtonKind.Normal, slip != null, 17, UiIcon.Flag)) OpenTimeSlip();

            if (HasDatalogger)
            {
                y -= 66f;
                if (Ui.Button(new Rect(x, y, w, 58f), "DATALOGGER", ButtonKind.Normal, true, 17, UiIcon.Chart)) OpenDatalogger();
            }

            if (resultNote != null)
            {
                float height = Ui.TextHeight(resultNote, 14, w - 20f) + 16f;
                y -= height + 8f;
                Ui.Box(new Rect(x, y, w, height), new Color(0f, 0f, 0f, 0.78f));
                Ui.Label(new Rect(x + 10f, y + 8f, w - 20f, height - 16f), resultNote, 14, resultNoteColor, TextAnchor.UpperLeft);
            }
        }

        /// <summary>
        /// Fim do tutorial: começar a carreira (aceso), correr de novo e a papeleta, com o fecho do
        /// tutorial numa caixa acesa. Na interface ampliada fica na coluna à direita do resultado.
        /// </summary>
        private void DrawTutorialResultButtons()
        {
            string summary = RaceTutorialCoach.Summary(Session);
            string doneLabel = tutorialDoneLabel ?? "CONTINUAR";

            if (UiScale.Large)
            {
                Rect safe = Ui.Safe;
                Rect panel = ResultLayout.Panel(Ui.Width, Ui.Height, Mathf.Max(0f, safe.x), Mathf.Max(0f, Ui.Width - safe.xMax));
                float x = panel.xMax + 12f;
                float w = ResultLayout.SideButtonsWidth;
                float y = panel.yMax - 72f;
                var done = new Rect(x, y, w, 72f);
                RaceTutorialCoach.Highlight(done);
                if (Ui.Button(done, doneLabel, ButtonKind.Primary, true, 18, UiIcon.Play)) FinishTutorial();
                y -= 66f;
                if (Ui.Button(new Rect(x, y, w, 58f), "CORRER DE NOVO", ButtonKind.Normal, true, 17, UiIcon.Repeat)) StartRace();
                y -= 66f;
                if (Ui.Button(new Rect(x, y, w, 58f), "PAPELETA", ButtonKind.Normal, slip != null, 17, UiIcon.Flag)) OpenTimeSlip();

                float height = Ui.RichTextHeight(summary.Replace("{", "").Replace("}", ""), 14, w - 24f, false) + 18f;
                float top = Mathf.Max(panel.y, y - height - 8f);
                coach.DrawSummary(Ui, new Rect(x, top, w, Mathf.Min(height, y - 8f - top)), summary);
                return;
            }

            float cx = ResultLayout.PanelCenterX(Ui.Width);
            const float rowY = 582f;
            const float gap = 12f;
            const float doneWidth = 300f;
            const float againWidth = 220f;
            const float slipWidth = 160f;
            float total = doneWidth + againWidth + slipWidth + gap * 2f;
            float bx = Mathf.Clamp(cx - total * 0.5f, 16f, Mathf.Max(16f, Ui.Width - 16f - total));

            var doneRect = new Rect(bx, rowY, doneWidth, 56f);
            RaceTutorialCoach.Highlight(doneRect);
            if (Ui.Button(doneRect, doneLabel, ButtonKind.Primary, true, 19, UiIcon.Play)) FinishTutorial();
            bx += doneWidth + gap;
            if (Ui.Button(new Rect(bx, rowY, againWidth, 56f), "CORRER DE NOVO", ButtonKind.Normal, true, 16, UiIcon.Repeat)) StartRace();
            bx += againWidth + gap;
            if (Ui.Button(new Rect(bx, rowY, slipWidth, 56f), "PAPELETA", ButtonKind.Normal, slip != null, 16, UiIcon.Flag)) OpenTimeSlip();

            const float noteWidth = 800f;
            float noteHeight = Ui.RichTextHeight(summary.Replace("{", "").Replace("}", ""), 14, noteWidth - 24f, false) + 16f;
            float noteY = rowY + 64f;
            coach.DrawSummary(Ui, new Rect(cx - noteWidth * 0.5f, noteY, noteWidth, Mathf.Min(noteHeight, Ui.Height - 6f - noteY)), summary);
        }

        /// <summary>O datalogger é da injeção programável: com a original não há o que ler.</summary>
        private bool HasDatalogger
        {
            get
            {
                DragRaceSession session = Session;
                return session != null && session.PlayerLog != null && session.Setup.playerBuild != null &&
                       TuningRules.GetLimits(session.Setup.playerBuild).HasEcu;
            }
        }

        /// <summary>Abre a papeleta por cima do resultado (como o datalogger: a corrida continua lá ao voltar).</summary>
        private void OpenTimeSlip()
        {
            if (slip == null) return;
            viewingLog = true;
            App.Push(new TimeSlipScreen(slip));
        }

        private void OpenDatalogger()
        {
            DragRaceSession session = Session;
            RaceSetup setup = session.Setup;
            viewingLog = true;
            App.Push(new DataloggerScreen(setup.playerBuild, setup.track, setup.distance, setup.track.displayName, session.PlayerLog));
        }
    }
}
