using System;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.Race
{
    /// <summary>As fases de uma puxada, na ordem em que acontecem.</summary>
    public enum RacePhase
    {
        /// <summary>Fase 1: aquecer os pneus até a Zona Ideal.</summary>
        Burnout = 0,
        /// <summary>Fase 2a: alinhar (Pre-Stage e Stage).</summary>
        Staging = 1,
        /// <summary>Fase 2b: pinheirinho correndo, segurando no freio/embreagem.</summary>
        Tree = 2,
        /// <summary>Fase 3: puxada e trocas de marcha.</summary>
        Running = 3,
        /// <summary>Fase 4: frenagem e paraquedas depois da linha de chegada.</summary>
        Shutdown = 4,
        Finished = 5
    }

    /// <summary>Tipo de largada.</summary>
    public enum TreeMode
    {
        /// <summary>Pinheirinho completo: três âmbares, um a cada 0,5 s, e o verde.</summary>
        Completo = 0,
        /// <summary>Pro tree: os três âmbares juntos e o verde 0,4 s depois.</summary>
        Pro = 1,
        /// <summary>No Prep: largada na lanterna, sem contagem. A luz acende de surpresa.</summary>
        Lanterna = 2
    }

    /// <summary>Onde o carro de uma pista está no ritual da largada.</summary>
    public enum LaneStage
    {
        Burnout = 0,
        RollingToLine = 1,
        PreStaged = 2,
        Staged = 3,
        Running = 4,
        Done = 5
    }

    /// <summary>O que tirou o piloto da disputa (ou invalidou a puxada).</summary>
    public enum LaneFoul
    {
        None = 0,
        /// <summary>Saiu antes do verde em pista oficial.</summary>
        Queimou = 1,
        /// <summary>Quebrou motor ou câmbio antes da chegada (DNF).</summary>
        Quebrou = 2,
        /// <summary>Não largou depois do verde.</summary>
        NaoLargou = 3,
        /// <summary>Largou e não chegou (parou no meio da pista).</summary>
        NaoCompletou = 4,
        /// <summary>O paraquedas era obrigatório e não foi aberto.</summary>
        SemParaquedas = 5,
        /// <summary>Não parou dentro da área de escape.</summary>
        PassouDaAreaDeEscape = 6,
        /// <summary>Desistiu da corrida (perde sempre).</summary>
        Desistiu = 7,
        /// <summary>Andou abaixo do tempo que exige gaiola (pista oficial) sem a gaiola do nível pedido.</summary>
        SemGaiola = 8
    }

    public enum RaceEventType
    {
        BurnoutEnded = 0,
        PreStaged = 1,
        Staged = 2,
        TreeActivated = 3,
        Green = 4,
        Launched = 5,
        RedLight = 6,
        Shifted = 7,
        CrossedFinish = 8,
        Broke = 9,
        ParachuteOpened = 10,
        Stopped = 11,
        Overran = 12,
        /// <summary>O carro deu sinal de que vai quebrar. Valor: ver <see cref="RaceEvent.SymptomLevel"/>.</summary>
        Symptom = 13,
        /// <summary>O piloto tirou o pé para salvar o carro (a puxada vira desistência). Valor: causa do sintoma.</summary>
        LiftedToSave = 14,
        /// <summary>
        /// Ainda no alinhamento, a pressão da turbina passou da segura do miolo: risco de queimar a junta
        /// logo na largada. Valor: pressão em centésimos de bar.
        /// </summary>
        LaunchBoostOverSafe = 15,
        /// <summary>
        /// Ainda no alinhamento: a dose do nitro (somada à pressão-alvo da turbina) passa da pressão segura
        /// do miolo. Valor: pressão equivalente no cilindro em centésimos de bar.
        /// </summary>
        NitroOverSafe = 16
    }

    /// <summary>Acontecimento da corrida, para áudio, câmeras e HUD reagirem.</summary>
    public struct RaceEvent
    {
        public RaceEventType type;
        /// <summary>Índice da pista (0 = jogador, 1 = adversário). -1 = evento geral.</summary>
        public int lane;
        /// <summary>Valor do evento (ex.: marcha engatada).</summary>
        public int value;

        public RaceEvent(RaceEventType type, int lane, int value = 0)
        {
            this.type = type;
            this.lane = lane;
            this.value = value;
        }

        /// <summary>Empacota nível (1 aviso, 2 crítico) e causa do sintoma no <see cref="value"/>.</summary>
        public static int PackSymptom(int level, FailureType cause)
        {
            return level * 16 + (int)cause;
        }

        /// <summary>Nível do sintoma de um evento <see cref="RaceEventType.Symptom"/>.</summary>
        public int SymptomLevel
        {
            get { return value / 16; }
        }

        /// <summary>Causa provável do sintoma de um evento <see cref="RaceEventType.Symptom"/>.</summary>
        public FailureType SymptomCause
        {
            get { return (FailureType)(value % 16); }
        }
    }

    /// <summary>
    /// Comandos do jogador em um passo da corrida. Vêm do teclado/toque (<c>RaceInput</c>) e valem
    /// para todas as fases: cada fase lê só o que interessa.
    ///
    /// Depois da largada o jogador só troca de marcha: o acelerador vai a 100% sozinho e, na
    /// chegada, o carro freia e abre o paraquedas (se tiver) sozinho.
    /// </summary>
    public struct PlayerCommand
    {
        /// <summary>Acelerador, 0..1. Só vale no burnout e alinhado (para escolher o giro de largada).</summary>
        public float throttle;
        /// <summary>
        /// Segurando o freio/embreagem. Alinhado: segura o carro no Stage; SOLTAR é largar.
        /// </summary>
        public bool clutchHeld;
        /// <summary>Two-step ligado (só tem efeito se o carro tiver).</summary>
        public bool twoStep;
        /// <summary>Pulso: subir marcha.</summary>
        public bool shiftUp;
        /// <summary>Pulso: terminar o burnout e ir alinhar.</summary>
        public bool advance;
        /// <summary>
        /// Pulso: tirar o pé para salvar o carro. Só vale na puxada, com o carro dando sintoma de
        /// quebra; a puxada vira desistência.
        /// </summary>
        public bool liftToSave;
    }

    /// <summary>Tudo que define uma corrida antes de ela começar.</summary>
    public sealed class RaceSetup
    {
        public TrackData track;
        public RaceDistance distance = RaceDistance.M201;
        public RaceCategory category = RaceCategory.Livre;
        public GameMode mode = GameMode.CorridaRapida;

        public CarBuild playerBuild;
        public string playerName = "Você";

        /// <summary>Carro do adversário. Nulo = puxada solo (treino / tomada de tempo).</summary>
        public CarBuild opponentBuild;
        public DriverProfile opponentDriver;
        public string opponentName = "Adversário";
        /// <summary>
        /// Fantasma: se preenchido, o adversário repete esta gravação em vez de ser pilotado pela IA
        /// (PvP assíncrono). Precisa ter sido gravado na mesma pista e distância.
        /// </summary>
        public GhostTrace opponentGhost;
        /// <summary>Gravar a puxada do jogador (fica em <c>DragRaceSession.PlayerGhost</c>).</summary>
        public bool recordGhost = true;

        /// <summary>Semente da corrida: quebra, atraso do pinheirinho e reações da IA.</summary>
        public int seed = 1;
        public TreeMode treeMode = TreeMode.Completo;
        /// <summary>Câmbio automático (opção das configurações).</summary>
        public bool autoShift;

        /// <summary>
        /// "Acordo da puxada" (No Prep): metros de vantagem na largada para cada lado.
        /// Só vale em pista sem categoria; em pista oficial é ignorado.
        /// </summary>
        public float playerHeadStartM;
        public float opponentHeadStartM;

        /// <summary>
        /// Categoria aberta numa pista tratada (o torneio Apocalipse): entra qualquer carro inteiro, de
        /// qualquer tração, mesmo sendo pista oficial. As regras da pista (pinheirinho, queimada,
        /// paraquedas) continuam valendo.
        /// </summary>
        public bool openClass;
        /// <summary>Nome da classe para o painel e a papeleta, no lugar da categoria. Nulo = a categoria.</summary>
        public string classLabel;
        /// <summary>O desgaste desta puxada fica no carro mesmo fora da carreira (torneio sem conserto).</summary>
        public bool wearsCar;

        /// <summary>A carreira gasta peça; Corrida Rápida e Dinamômetro não mexem no carro, salvo em torneio.</summary>
        public bool AppliesWear
        {
            get { return mode == GameMode.Carreira || wearsCar; }
        }

        public bool IsSolo
        {
            get { return opponentBuild == null; }
        }

        /// <summary>Monta a corrida com o tipo de largada padrão da pista (lanterna em No Prep).</summary>
        public static RaceSetup Create(TrackData track, RaceDistance distance, CarBuild player,
            CarBuild opponent, DriverProfile opponentDriver, int seed)
        {
            return new RaceSetup
            {
                track = track,
                distance = distance,
                category = track.enforcesCategories ? CategoryRules.Classify(player) : RaceCategory.Livre,
                playerBuild = player,
                opponentBuild = opponent,
                opponentDriver = opponentDriver,
                seed = seed,
                treeMode = track.isNoPrep ? TreeMode.Lanterna : TreeMode.Completo
            };
        }

        /// <summary>A corrida pode acontecer? Confere distância, peças inteiras e categoria do jogador.</summary>
        public bool Validate(out string reason)
        {
            reason = null;
            if (track == null)
            {
                reason = "Nenhuma pista escolhida.";
                return false;
            }

            if (playerBuild == null || playerBuild.car == null)
            {
                reason = "Nenhum carro escolhido.";
                return false;
            }

            if (openClass) return CategoryRules.CanEnterOpen(playerBuild, track, distance, out reason);
            RaceCategory entered = CategoryRules.ResolveCategory(track, category);
            return CategoryRules.CanEnter(playerBuild, track, distance, entered, out reason);
        }
    }

    /// <summary>Resultado de um dos carros.</summary>
    public sealed class LaneResult
    {
        public int lane;
        public bool isPlayer;
        public string driverName;
        public string carName;

        public bool launched;
        /// <summary>Tempo de reação: do verde até soltar. Negativo = saiu antes do verde.</summary>
        public float reactionTime;
        public bool redLight;
        /// <summary>
        /// Da saída até o pneu deixar o feixe de Stage (30 cm), quando o relógio da pista dispara (s).
        /// Fica fora da reação e do tempo de pista, mas conta no total. -1 se o carro não chegou lá.
        /// </summary>
        public float rolloutTime = -1f;

        /// <summary>Cruzou a linha sem quebrar.</summary>
        public bool finished;
        /// <summary>Tempo de pista (ET). -1 se não completou.</summary>
        public float elapsedTime = -1f;
        public float time60ft = -1f;
        public float time100 = -1f;
        public float time201 = -1f;
        /// <summary>Velocidade ao passar pelos 201 m (km/h). 0 se não chegou lá.</summary>
        public float speed201Kmh;
        public float time300 = -1f;
        /// <summary>Parcial dos 402 m (só existe na meia milha, onde a chegada é depois).</summary>
        public float time402 = -1f;
        public float speed402Kmh;
        public float trapSpeedKmh;
        /// <summary>Reação + saída do feixe + tempo de pista: é o que decide a corrida.</summary>
        public float totalTime = -1f;

        /// <summary>
        /// A saída do feixe para mostrar ao lado dos outros tempos: em milésimos, fecha exatamente a conta
        /// reação + saída + pista = total com os números arredondados da tela.
        /// </summary>
        public float DisplayRolloutTime
        {
            get
            {
                if (!finished) return rolloutTime;
                return (float)(Math.Round(totalTime, 3) - Math.Round(reactionTime, 3) - Math.Round(elapsedTime, 3));
            }
        }

        public FailureType failure;
        public float failureDistanceM;
        public LaneFoul foul;
        public bool parachuteRequired;
        public bool parachuteDeployed;
        public bool overran;
        /// <summary>O piloto desistiu da corrida: não vence.</summary>
        public bool gaveUp;
        public float tireTempAtLaunch;

        /// <summary>Desgaste da puxada (já com o dano de sair da pista). A carreira aplica no carro.</summary>
        public WearReport wear;
        public RunResult run;
    }

    /// <summary>Resultado da corrida.</summary>
    public sealed class RaceResult
    {
        public LaneResult[] lanes;
        /// <summary>Pista vencedora. -1 = sem vencedor.</summary>
        public int winnerLane = -1;
        public bool playerWon;
        /// <summary>Diferença na linha de chegada (s). 0 quando a vitória não foi no tempo.</summary>
        public float marginSec;
        /// <summary>Manchete em pt-BR ("Vitória por 0,152 s", "Queimou a largada"...).</summary>
        public string headline;

        public LaneResult Player
        {
            get { return lanes[0]; }
        }

        public LaneResult Opponent
        {
            get { return lanes.Length > 1 ? lanes[1] : null; }
        }
    }

    /// <summary>Números do ritual da corrida (o que não é física do carro).</summary>
    public static class RaceConstants
    {
        /// <summary>Posição do carro no burnout, em metros a partir da linha de largada.</summary>
        public const float BurnoutBoxM = -12f;
        public const float PreStageM = -0.45f;
        public const float RollSpeedMs = 3.5f;
        public const float StageCreepSpeedMs = 0.9f;
        /// <summary>Folga acima da pressão segura do miolo antes de avisar (evita aviso por arredondamento).</summary>
        public const float BoostOverSafeMarginBar = 0.02f;
        /// <summary>O rival desliga o two-step quando largar sem ele ganha pelo menos isto (s).</summary>
        public const float AiTwoStepOffMinGainSec = 0.01f;

        public const float BurnoutStartTemp = 0.05f;
        /// <summary>O burnout termina sozinho depois deste tempo.</summary>
        public const float BurnoutMaxSec = 15f;
        /// <summary>Pneu esfriando depois do burnout (fração da temperatura por segundo).</summary>
        public const float StagingCoolRate = 0.012f;

        /// <summary>Tempo com os dois carros alinhados antes de o pinheirinho armar.</summary>
        public const float ArmedHoldSec = 0.35f;
        public const float TreeDelayMinSec = 0.6f;
        public const float TreeDelayMaxSec = 1.4f;
        public const float FlashlightDelayMinSec = 1.0f;
        public const float FlashlightDelayMaxSec = 3.5f;
        public const float FullTreeIntervalSec = 0.5f;
        public const float ProTreeDelaySec = 0.4f;

        public const float AiReactionJitterSec = 0.05f;
        /// <summary>
        /// Na lanterna não há contagem nem amarelas para pegar o ritmo: a luz acende de surpresa e
        /// gente de verdade não reage abaixo disso. Vale para o adversário (o jogador já é gente).
        /// </summary>
        public const float FlashlightAiMinReactionSec = 0.20f;

        /// <summary>
        /// Reação sorteada da IA, com o piso da lanterna: os pilotos rápidos caem entre o piso e o piso
        /// mais a variação; os lentos não mudam. <paramref name="random01"/> é um sorteio entre 0 e 1.
        /// </summary>
        public static float AiReaction(float rolled, bool flashlight, double random01)
        {
            float reaction = rolled < 0.01f ? 0.01f : rolled;
            if (!flashlight) return reaction;
            float floor = FlashlightAiMinReactionSec + AiReactionJitterSec * (float)random01;
            return reaction < floor ? floor : reaction;
        }
        /// <summary>Chance de a IA queimar a largada em pista oficial.</summary>
        public const float AiRedLightChance = 0.04f;
        /// <summary>O paraquedas abre sozinho este tempo depois de cruzar a linha (ou de quebrar).</summary>
        public const float AutoChuteDelaySec = 0.35f;

        /// <summary>Quem não larga neste tempo depois do verde perde a puxada.</summary>
        public const float NoLaunchTimeoutSec = 12f;
        public const float StoppedSpeedMs = 0.5f;
        /// <summary>Chegar ao fim da área de escape acima disto é acidente (≈ 30 km/h).</summary>
        public const float OverrunSpeedMs = 8f;
        public const float OverrunSuspensionDamage = 0.25f;
        public const float OverrunTireDamage = 0.15f;
    }
}
