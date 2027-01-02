using System;
using System.Collections.Generic;
using RachaBrasil.Career;
using RachaBrasil.Garage;
using RachaBrasil.Network;

namespace RachaBrasil.Save
{
    // Tudo aqui é gravado em JSON pelo JsonUtility do Unity: só campos públicos, listas e tipos
    // simples (sem dicionário, sem herança). Carros, peças e pistas entram só pelo ID.

    /// <summary>Peça montada em um carro salvo.</summary>
    [Serializable]
    public sealed class SavedPart
    {
        public int slot;
        public string partId;
        public float condition = 1f;
    }

    /// <summary>Um carro com suas peças, combustível e acerto.</summary>
    [Serializable]
    public sealed class SavedCar
    {
        public string instanceId;
        public string carId;
        public int fuel;
        public float boostBar;
        public float revLimitRpm;
        public float twoStepRpm;
        /// <summary>Pressão de largada (bar); 0 em saves antigos = a mesma do mapa.</summary>
        public float launchBoostBar;
        /// <summary>Rampa da pressão de largada (s); 0 em saves antigos = a padrão.</summary>
        public float launchBoostRampSec;
        /// <summary>Embreagem deslizante: pressão base (%); 0 em saves antigos = a padrão (e o contrapeso também).</summary>
        public float clutchBasePct;
        public float clutchCounterweightG;
        public float ignitionTimingDeg;
        public float[] gearRatios;
        public float finalDrive;
        public float tirePressurePsi;
        /// <summary>
        /// Mapas da injeção programável. Save antigo não tem: o JsonUtility devolve um mapa com
        /// <c>generated</c> falso e o acerto gera o mapa padrão.
        /// </summary>
        public EcuMap ecu;
        /// <summary>Cor escolhida (id de <c>CarPaints</c>); vazio ou ausente em save antigo = cor de fábrica.</summary>
        public string paintId;
        /// <summary>Conta-giros de arrancada (id de <c>CarTachs</c>); vazio ou ausente em save antigo = painel de série.</summary>
        public string tachId;
        /// <summary>Falso em save antigo: nitro, anti-squat e amortecedores ficam no padrão.</summary>
        public bool chassisTune;
        public float nitroShotPct;
        public float nitroDelaySec;
        public float antiSquatPct;
        public float damperFront;
        public float damperRear;
        public List<SavedPart> parts = new List<SavedPart>();
    }

    /// <summary>Peça desmontada e guardada.</summary>
    [Serializable]
    public sealed class SavedStoredPart
    {
        public string carInstanceId;
        public string partId;
        public float condition = 1f;
    }

    /// <summary>A carreira do jogador.</summary>
    [Serializable]
    public sealed class SavedCareer
    {
        /// <summary>Falso = ainda não começou uma carreira.</summary>
        public bool started;
        /// <summary>
        /// Versão da lista de peças com que a carreira foi salva (<see cref="StarterCatalog.CatalogVersion"/>);
        /// 0 nos saves de antes de ela existir. Mais antiga que a atual = reembolso das peças revistas ao abrir.
        /// </summary>
        public int catalogVersion;
        /// <summary>Quando esta carreira foi gravada pela última vez (ISO 8601, UTC); vazio em save antigo.</summary>
        public string lastPlayedUtc;
        public string playerName = "Piloto";
        public int money;
        public string activeCarInstanceId;
        public List<SavedCar> cars = new List<SavedCar>();
        public List<SavedStoredPart> storedParts = new List<SavedStoredPart>();
        public List<EventProgress> events = new List<EventProgress>();
        public List<BestTime> bestTimes = new List<BestTime>();
        public CareerStats stats = new CareerStats();
        /// <summary>Desafios e conquistas; ausente em save antigo = começa do zero e as conquistas já feitas saem ao abrir.</summary>
        public GoalProgress goals = new GoalProgress();
        public int helpCount;
        public int oddJobs;
        /// <summary>Loja de usados: leva atual e as vagas dela já compradas.</summary>
        public int usedLotBatch;
        public List<int> usedLotSold = new List<int>();
        /// <summary>Treino livre: a última pista e distância escolhidas.</summary>
        public string practiceTrackId;
        public int practiceDistance;
    }

    /// <summary>Opções do jogador.</summary>
    [Serializable]
    public sealed class GameSettings
    {
        /// <summary>Câmbio automático: o jogo troca as marchas no ponto.</summary>
        public bool autoShift;
        /// <summary>Mostrar os botões de toque também no computador.</summary>
        public bool alwaysShowTouchButtons;
        /// <summary>Interface ampliada (letras e botões maiores) também no computador; no celular é sempre assim.</summary>
        public bool largeUi;
        /// <summary>Pinheirinho Pro (os três âmbares juntos) nas pistas oficiais da Corrida Rápida.</summary>
        public bool proTree;
        /// <summary>Mostrar o giro recomendado de largada no painel.</summary>
        public bool launchHint = true;
        /// <summary>Volume dos efeitos (motor, pneus, pinheirinho, menus), 0..1.</summary>
        public float sfxVolume = 0.8f;
        /// <summary>Volume do som ambiente (oficina, pista), 0..1.</summary>
        public float ambienceVolume = 0.6f;
        /// <summary>Volume da música, 0..1.</summary>
        public float musicVolume = 0.7f;
        /// <summary>O tutorial da primeira corrida já foi feito (ou pulado): não abre mais sozinho na carreira nova.</summary>
        public bool tutorialDone;
    }

    /// <summary>Últimas escolhas da Corrida Rápida, para a tela abrir como o jogador deixou.</summary>
    [Serializable]
    public sealed class SavedQuickRace
    {
        public string carId = "golzera_quadrado_ap";
        public string opponentCarId = "chevettao_tubarao";
        public int opponentPrep = 1;
        public float opponentSkill = 0.5f;
        public bool solo;
        public string trackId = "velopark";
        public int distance;
    }

    /// <summary>Placar do multiplayer local.</summary>
    [Serializable]
    public sealed class SavedOnline
    {
        public int wins;
        public int losses;
        public List<string> beatenChallengeIds = new List<string>();
    }

    /// <summary>O arquivo de save inteiro.</summary>
    [Serializable]
    public sealed class SaveData
    {
        /// <summary>2: o relógio da pista passou a disparar na largada (antes, 30 cm depois).</summary>
        public const int CurrentVersion = 2;

        public int version = CurrentVersion;
        public string savedAtUtc;
        /// <summary>A carreira em uso.</summary>
        public SavedCareer career = new SavedCareer();
        /// <summary>
        /// Outras carreiras guardadas (ver <see cref="CareerSlots"/>): quem começa uma carreira nova
        /// não perde a anterior. Ausente em save antigo = nenhuma.
        /// </summary>
        public List<SavedCareer> shelvedCareers = new List<SavedCareer>();
        /// <summary>Carros do modo livre (Corrida Rápida e Dinamômetro): um acerto por modelo.</summary>
        public List<SavedCar> sandboxCars = new List<SavedCar>();
        public GameSettings settings = new GameSettings();
        public SavedQuickRace quickRace = new SavedQuickRace();
        /// <summary>Fantasmas do próprio jogador: o melhor tempo de cada pista e distância.</summary>
        public List<GhostRun> ghosts = new List<GhostRun>();
        public SavedOnline online = new SavedOnline();

        /// <summary>Compras da loja de dinheiro: valem para o save todo, não para uma carreira só.</summary>
        public List<SavedPurchase> purchases = new List<SavedPurchase>();
    }
}
