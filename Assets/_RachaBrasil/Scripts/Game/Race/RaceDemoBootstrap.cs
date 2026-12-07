using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>Nível de preparação dos carros na cena de demonstração.</summary>
    public enum DemoPreset
    {
        /// <summary>Como saiu da concessionária.</summary>
        Original = 0,
        /// <summary>Turbina média, injeção programável, miolo forjado, radial largo, etanol.</summary>
        TurboDeRua = 1,
        /// <summary>Tudo de competição: turbina grande, slick, metanol. Pede paraquedas.</summary>
        Bolido = 2
    }

    /// <summary>
    /// Cena de demonstração da Etapa 2: um objeto só que monta a corrida inteira por código
    /// (controles, controlador, câmeras e painel) e deixa trocar carro, adversário, pista e
    /// distância pelo teclado. Coloque este componente num GameObject vazio e aperte Play — ou use
    /// o menu "Racha Brasil > Criar Cena de Corrida (Demo)".
    ///
    /// É um andaime: os menus de verdade, a garagem e a carreira (Etapa 3) vão montar o
    /// <see cref="RaceSetup"/> no lugar deste script e chamar <see cref="DragRaceManager.StartRace"/>.
    ///
    ///   R de novo · B carro · G preparação · V adversário · N pista · M 201/402 m
    ///   K câmbio automático · O puxada solo · C câmera
    /// </summary>
    public sealed class RaceDemoBootstrap : MonoBehaviour
    {
        [Header("Corrida")]
        [Tooltip("ID do carro do jogador (veja StarterCatalog).")]
        public string playerCarId = "golzera_quadrado_ap";

        [Tooltip("ID do carro do adversário.")]
        public string opponentCarId = "chevettao_tubarao";

        [Tooltip("ID da pista: velopark, curitiba_aic, interlagos, ecpa_piracicaba, londrina, reta_011, aeroporto_abandonado.")]
        public string trackId = "velopark";

        public RaceDistance distance = RaceDistance.M201;
        public DemoPreset preset = DemoPreset.TurboDeRua;

        [Tooltip("Puxada solo (sem adversário), para treinar.")]
        public bool solo;

        [Tooltip("Câmbio automático.")]
        public bool autoShift;

        [Range(0f, 1f)]
        [Tooltip("Habilidade do adversário: 0 = novato, 1 = piloto profissional.")]
        public float opponentSkill = 0.6f;

        [Tooltip("Semente da corrida. 0 = sorteia uma nova a cada largada.")]
        public int seed;

        public CameraViewMode startCamera = CameraViewMode.Lateral;

        private GameDatabase database;
        private RaceInput input;
        private DragRaceManager raceManager;
        private CameraManager cameras;
        private RaceHud hud;
        private int raceCount;

        private const string Hint =
            "[R] De novo · [B] Carro · [G] Preparação · [V] Adversário · [N] Pista · [M] 201/402 m · [K] Câmbio auto · [O] Solo · [C] Câmera";

        private void Awake()
        {
            database = GameDatabase.LoadOrCreateDefault();

            input = gameObject.AddComponent<RaceInput>();
            raceManager = gameObject.AddComponent<DragRaceManager>();
            raceManager.Input = input;

            var cameraObject = new GameObject("Câmeras");
            cameraObject.transform.SetParent(transform, false);
            cameras = cameraObject.AddComponent<CameraManager>();
            cameras.Bind(raceManager, input);
            cameras.SetMode(startCamera);
            if (!SceneHasAudioListener()) cameraObject.AddComponent<AudioListener>();

            hud = gameObject.AddComponent<RaceHud>();
            hud.Bind(raceManager, input, cameras);
            hud.resultHint = Hint;
            hud.footerHint = Hint;
        }

        private void Start()
        {
            StartRace();
        }

        /// <summary>
        /// Procura um AudioListener na cena ativa sem usar as APIs Object.Find*, que mudam de nome
        /// (e ficam obsoletas) entre versões do Unity.
        /// </summary>
        private static bool SceneHasAudioListener()
        {
            GameObject[] roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (roots[i].GetComponentInChildren<AudioListener>(true) != null) return true;
            }
            return false;
        }

        private void Update()
        {
            RaceInputFrame frame = input.Frame;
            bool finished = raceManager.Session == null || raceManager.Session.IsFinished;
            input.resultButtonsActive = finished;
            input.drivingButtonsActive = !finished;

            bool restart = frame.restart;
            if (frame.nextCar)
            {
                playerCarId = NextCarId(playerCarId);
                restart = true;
            }

            if (frame.nextOpponent)
            {
                opponentCarId = NextCarId(opponentCarId);
                solo = false;
                restart = true;
            }

            if (frame.nextPreset)
            {
                preset = (DemoPreset)(((int)preset + 1) % 3);
                restart = true;
            }

            if (frame.nextTrack)
            {
                trackId = NextTrackId(trackId);
                restart = true;
            }

            if (frame.toggleDistance)
            {
                distance = distance == RaceDistance.M201 ? RaceDistance.M402 : RaceDistance.M201;
                restart = true;
            }

            if (frame.toggleAutoShift)
            {
                autoShift = !autoShift;
                restart = true;
            }

            if (frame.toggleSolo)
            {
                solo = !solo;
                restart = true;
            }

            if (restart) StartRace();
        }

        /// <summary>Monta os carros e larga uma corrida nova com as opções atuais.</summary>
        public void StartRace()
        {
            TrackData track = database.GetTrack(trackId) ?? database.tracks[0];
            CarData playerCar = database.GetCar(playerCarId) ?? database.cars[0];
            CarData opponentCar = database.GetCar(opponentCarId) ?? database.cars[0];
            trackId = track.id;
            playerCarId = playerCar.id;
            opponentCarId = opponentCar.id;
            if (!track.Supports(distance))
                distance = distance == RaceDistance.M201 ? RaceDistance.M402 : RaceDistance.M201;

            CarBuild player = BuildCar(playerCar, track);
            CarBuild opponent = solo ? null : BuildCar(opponentCar, track);
            raceCount++;
            int raceSeed = seed != 0 ? seed : unchecked(System.Environment.TickCount + raceCount * 7919);

            RaceSetup setup = RaceSetup.Create(track, distance, player, opponent,
                DriverProfile.FromSkill(opponentSkill), raceSeed);
            setup.mode = GameMode.CorridaRapida;
            setup.autoShift = autoShift;
            setup.playerName = "Você";
            setup.opponentName = "Adversário";

            if (raceManager.StartRace(setup))
            {
                hud.idleMessage = null;
                return;
            }

            // Carro fora da regra da pista: mostra o motivo e espera o jogador trocar algo.
            hud.idleMessage = playerCar.displayName + " (" + PresetLabel(preset) + ") não pode correr em " +
                              track.displayName + ":\n" + raceManager.LastError;
        }

        private CarBuild BuildCar(CarData car, TrackData track)
        {
            CarBuild build = CarBuild.CreateStock(car, database);
            switch (preset)
            {
                case DemoPreset.TurboDeRua:
                    Install(build, "injecao_programavel", "turbina_media", "miolo_forjado", "cambio_forjado",
                        "suspensao_rosca", "pneu_radial_largo");
                    build.fuel = FuelType.Etanol;
                    build.tune.boostBar = 1.2f;
                    build.tune.twoStepRpm = 4500f;
                    break;
                case DemoPreset.Bolido:
                    Install(build, "miolo_forjado_pro", "cabecote_competicao", "injecao_programavel_pro",
                        "turbina_grande_roletada", "cambio_engate_rapido", "suspensao_drag", "pneu_slick");
                    build.fuel = FuelType.Metanol;
                    build.tune.boostBar = 2.4f;
                    build.tune.revLimitRpm = TuningRules.GetSafeRpm(build);
                    build.tune.twoStepRpm = 4800f;
                    break;
            }

            TuningRules.ClampTune(build);

            // Acerto de demonstração: regula o two-step no giro em que o carro sai melhor nesta pista.
            // No jogo completo (Etapa 3) quem regula isso é o jogador, na oficina.
            if (TuningRules.HasTwoStep(build))
            {
                DriverProfile flatOut = DriverProfile.Ideal();
                flatOut.throttleControl = 0f;
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
                build.tune.twoStepRpm = CarPhysicsCalculator.FindBestLaunchRpm(spec, flatOut);
                TuningRules.ClampTune(build);
            }

            return build;
        }

        private void Install(CarBuild build, params string[] partIds)
        {
            for (int i = 0; i < partIds.Length; i++)
            {
                PartData part = database.GetPart(partIds[i]);
                if (part != null) build.Install(part);
            }
        }

        private static string PresetLabel(DemoPreset value)
        {
            switch (value)
            {
                case DemoPreset.TurboDeRua: return "turbo de rua";
                case DemoPreset.Bolido: return "bólido";
                default: return "original";
            }
        }

        private string NextCarId(string current)
        {
            List<CarData> cars = database.cars;
            int index = cars.FindIndex(c => c != null && c.id == current);
            return cars[(index + 1 + cars.Count) % cars.Count].id;
        }

        private string NextTrackId(string current)
        {
            List<TrackData> tracks = database.tracks;
            int index = tracks.FindIndex(t => t != null && t.id == current);
            return tracks[(index + 1 + tracks.Count) % tracks.Count].id;
        }
    }
}
