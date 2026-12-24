using System.Collections.Generic;
using RachaBrasil.Data;

namespace RachaBrasil.Career
{
    /// <summary>
    /// Uma etapa da carreira. O adversário não é fixo: ele é montado na hora da inscrição com outro
    /// carro de mesma tração (<see cref="RivalMatcher"/>), um pouco mais lento que o do jogador, mas nunca
    /// abaixo do ritmo da etapa. O que a etapa define é a pista, a distância, o dinheiro, o ritmo e a
    /// experiência do piloto do outro lado.
    /// </summary>
    public sealed class CareerEvent
    {
        /// <summary>ID estável ("n3_e5" = nível 3, etapa 5): o save guarda o progresso por ele.</summary>
        public string id;
        public string name;
        public string description;
        /// <summary>Nível de dificuldade (1 a 6).</summary>
        public int level;
        /// <summary>Etapa dentro do nível (1 a 8): 1–4 na rua (No Prep), 5–8 em pista tratada.</summary>
        public int stage;
        public string trackId;
        public RaceDistance distance;
        public int entryFee;
        public int prize;
        /// <summary>Habilidade do piloto adversário (0 = novato, 1 = profissional).</summary>
        public float rivalSkill;
        /// <summary>
        /// Folga do jogador: o carro do adversário é montado para um tempo previsto esta fração mais lento
        /// que o do carro do jogador (grande no Estreante, quase nada na Lenda).
        /// </summary>
        public float playerEdge;
        /// <summary>
        /// Ritmo da etapa: quanto o carro do adversário anda, no mínimo, numa escala que vai do carro
        /// original típico da tração (0) ao bólido típico (1). Sobe a cada etapa: carro sem preparação
        /// ganha o começo do Estreante e precisa de peças para seguir (<see cref="RivalMatcher.StageTime"/>).
        /// </summary>
        public float pace;
        /// <summary>Apelido do piloto adversário; o carro dele entra no nome ("Carol do Opalão").</summary>
        public string rivalNickname;
        /// <summary>Etapa de rua (pista No Prep): sem categoria, entra qualquer carro inteiro.</summary>
        public bool street;
        /// <summary>
        /// A classe que o ritmo do nível pede (<see cref="CareerEvents.LevelClass"/>): aspirados até o Regional,
        /// Turbo C no Nacional, Turbo B na Elite e Turbo A na Lenda. Só referência para o jogador: na pista
        /// tratada o adversário corre na categoria do carro dele.
        /// </summary>
        public EventClass levelClass;

        /// <summary>A última etapa do nível: vencer fecha o nível.</summary>
        public bool IsFinal
        {
            get { return stage == CareerEvents.StagesPerLevel; }
        }
    }

    /// <summary>
    /// As etapas da carreira, em código (como o catálogo de carros): seis níveis de dificuldade com
    /// oito etapas cada, corridas em ordem. Etapas 1 a 4 na rua (No Prep), 5 a 8 em pista tratada;
    /// a 4 e a 8 são de 402 m. O carro do adversário acompanha o do jogador, mas sobe de ritmo etapa a
    /// etapa: para seguir na carreira, o carro do jogador tem de ser preparado.
    /// </summary>
    public static class CareerEvents
    {
        public const int MaxLevel = 6;
        public const int StagesPerLevel = 8;
        /// <summary>Etapas de rua no começo de cada nível.</summary>
        public const int StreetStages = 4;

        public static readonly string[] LevelNames =
        {
            "Estreante", "Amador", "Regional", "Nacional", "Elite", "Lenda"
        };

        /// <summary>
        /// Multiplicador de prêmio e inscrição de cada nível sobre os valores base da pista. Um terço do
        /// que era nos degraus antigos (pedido do usuário: menos dinheiro em jogo); Nacional, Elite e Lenda
        /// cortados de novo (2026-12-19): o que a etapa paga cobre a peça seguinte, não o carro inteiro.
        /// Amador 0,8 → 1,0 e Regional 2,0 → 2,2 (opção C, frente 4): o carro carburado paga a Conversão para
        /// Injeção (R$ 3.800) do aspirado forte para cima, e o semi-slick custa R$ 3.800; isso devolve os uns
        /// R$ 3 mil que ele perdeu no meio da carreira. Elite e Lenda ficam: o Turbo de Pista já barateou ali.
        /// </summary>
        private static readonly float[] LevelMoney = { 1f / 3f, 1f, 2.2f, 3.5f, 6f, 10f };

        /// <summary>Faixa de habilidade dos adversários de cada nível: a primeira etapa e a última.</summary>
        // Folga do jogador (fração do tempo previsto) na primeira e na última etapa de cada nível.
        private static readonly float[] EdgeFirst = { 0.080f, 0.060f, 0.045f, 0.030f, 0.020f, 0.010f };
        private static readonly float[] EdgeLast = { 0.060f, 0.045f, 0.030f, 0.020f, 0.010f, 0.000f };

        // Ritmo (0 = original típico da tração, 1 = bólido típico; escala de tempo logarítmica) na primeira
        // e na última etapa de cada nível. Os degraus seguem as preparações de um carro barato acertado
        // (Chevettão, média das pistas: Tools/BalanceSim "etapas"), medidas com o ganho das peças igual ao de
        // motores reais e o pneu que perde tempo patinando: original -0,24, mexido -0,13 (R$ 11 mil em peças),
        // aspirado forte 0,20 (R$ 41 mil), turbo de rua 0,30, turbo forte 0,53 (R$ 80 mil), bólido 1,04 (R$ 163 mil).
        // O pneu novo segura mais quem tem potência: do Regional para cima a tabela subiu com os degraus; e o
        // pneu que só esquenta com a força que patina deixa o original andar um pouco mais: o Estreante começa
        // em -0,38 para o adversário da primeira etapa continuar mais lento que um carro original.
        // Cada nível pede um degrau a mais: o original ganha o começo do Estreante; o mexido, o começo do
        // Amador; o aspirado forte fecha o Regional; o turbo forte fecha o Nacional; a Elite pede mais que o
        // turbo forte e a Lenda, bólido.
        private static readonly float[] PaceFirst = { -0.38f, -0.12f, 0.06f, 0.22f, 0.53f, 0.94f };
        private static readonly float[] PaceLast = { -0.15f, 0.05f, 0.20f, 0.50f, 0.92f, 1.14f };

        private static readonly float[] SkillFirst = { 0.25f, 0.38f, 0.50f, 0.62f, 0.74f, 0.85f };
        private static readonly float[] SkillLast = { 0.40f, 0.53f, 0.65f, 0.77f, 0.88f, 0.97f };

        /// <summary>Peso do prêmio de cada etapa: as de 402 m e a final pagam mais.</summary>
        private static readonly float[] StagePrize = { 1f, 1f, 1f, 1.5f, 1f, 1f, 1f, 2f };

        /// <summary>As pistas tratadas das etapas 5 a 8 de cada nível (a última é a de 402 m).</summary>
        private static readonly string[][] OfficialTracks =
        {
            new[] { "ecpa_piracicaba", "londrina", "interlagos", "ecpa_piracicaba" },
            new[] { "londrina", "interlagos", "curitiba_aic", "curitiba_aic" },
            new[] { "interlagos", "ecpa_piracicaba", "velopark", "interlagos" },
            new[] { "curitiba_aic", "londrina", "velopark", "velopark" },
            new[] { "velopark", "interlagos", "curitiba_aic", "interlagos" },
            new[] { "ecpa_piracicaba", "velopark", "interlagos", "curitiba_aic" }
        };

        /// <summary>Apelidos dos pilotos; o adversário de cada etapa sai daqui, sempre o mesmo para a etapa.</summary>
        private static readonly string[] Nicknames =
        {
            "Juninho", "Seu Nelson", "Tonhão", "Alemão", "Marcão", "Carol", "Polaco", "Gaúcho", "Japa", "Doutor",
            "Barão", "Playboy", "Magrão", "Tio Beto", "Rafinha", "Bia", "Feijão", "Paulão", "Ruivo", "Dona Cida",
            "Zé Pistão", "Cabeção", "Baixinho", "Neném", "Galego", "Tatá", "Mineiro", "Careca", "Lelê", "Fumaça"
        };

        public static int ClampLevel(int level)
        {
            return level < 1 ? 1 : (level > MaxLevel ? MaxLevel : level);
        }

        /// <summary>Quanto o dinheiro do nível vale sobre os valores base da pista.</summary>
        public static float MoneyFactor(int level)
        {
            return LevelMoney[ClampLevel(level) - 1];
        }

        public static string LevelName(int level)
        {
            return LevelNames[ClampLevel(level) - 1];
        }

        /// <summary>
        /// A classe que o ritmo de cada nível pede, na ordem da arrancada brasileira: o ritmo do Estreante ao
        /// Regional sai dos aspirados (original, mexido, aspirado forte); o do Nacional, do turbo de rua ao
        /// turbo forte, é o da Turbo C (pneu até 215 mm, câmbio em H, turbina de bucha); a Elite pede mais
        /// que o turbo forte, a Turbo B (drag radial, turbina roletada, engate rápido); a Lenda, o bólido da
        /// Turbo A.
        /// </summary>
        private static readonly EventClass[] LevelClasses =
        {
            EventClass.Aspirado, EventClass.Aspirado, EventClass.Aspirado,
            EventClass.TurboC, EventClass.TurboB, EventClass.TurboA
        };

        /// <summary>A classe que o ritmo do nível pede (veja <see cref="LevelClasses"/>).</summary>
        public static EventClass LevelClass(int level)
        {
            return LevelClasses[ClampLevel(level) - 1];
        }

        /// <summary>Quanto o carro do adversário é mais lento que o do jogador, em fração do tempo previsto.</summary>
        public static float PlayerEdge(int level, int stage)
        {
            int i = ClampLevel(level) - 1;
            float t = (System.Math.Max(1, System.Math.Min(stage, StagesPerLevel)) - 1) / (float)(StagesPerLevel - 1);
            return EdgeFirst[i] + (EdgeLast[i] - EdgeFirst[i]) * t;
        }

        /// <summary>Ritmo mínimo do carro do adversário na etapa (0 = original típico, 1 = bólido típico).</summary>
        public static float Pace(int level, int stage)
        {
            int i = ClampLevel(level) - 1;
            float t = (System.Math.Max(1, System.Math.Min(stage, StagesPerLevel)) - 1) / (float)(StagesPerLevel - 1);
            return PaceFirst[i] + (PaceLast[i] - PaceFirst[i]) * t;
        }

        /// <summary>Habilidade do adversário: sobe etapa a etapa dentro do nível e de um nível para o outro.</summary>
        public static float RivalSkill(int level, int stage)
        {
            int i = ClampLevel(level) - 1;
            float t = (System.Math.Max(1, System.Math.Min(StagesPerLevel, stage)) - 1) / (float)(StagesPerLevel - 1);
            return SkillFirst[i] + (SkillLast[i] - SkillFirst[i]) * t;
        }

        /// <summary>Como a experiência do adversário aparece na tela.</summary>
        public static string SkillLabel(float skill)
        {
            if (skill < 0.35f) return "novato";
            if (skill < 0.50f) return "de fim de semana";
            if (skill < 0.65f) return "experiente";
            if (skill < 0.78f) return "competidor";
            if (skill < 0.90f) return "profissional";
            return "lenda da reta";
        }

        public static string Id(int level, int stage)
        {
            return "n" + level + "_e" + stage;
        }

        public static List<CareerEvent> Create(GameDatabase database)
        {
            var events = new List<CareerEvent>();
            for (int level = 1; level <= MaxLevel; level++)
            {
                for (int stage = 1; stage <= StagesPerLevel; stage++)
                {
                    CareerEvent careerEvent = CreateStage(database, level, stage);
                    if (careerEvent != null) events.Add(careerEvent);
                }
            }

            return events;
        }

        private static CareerEvent CreateStage(GameDatabase database, int level, int stage)
        {
            bool street = stage <= StreetStages;
            bool long402 = stage == StreetStages || stage == StagesPerLevel;
            string trackId = street
                ? (stage % 2 == 1 ? "reta_011" : "aeroporto_abandonado")
                : OfficialTracks[level - 1][stage - StreetStages - 1];
            TrackData track = database.GetTrack(trackId);
            if (track == null) return null;

            RaceDistance distance = long402 ? RaceDistance.M402 : RaceDistance.M201;
            float money = MoneyFactor(level);
            var careerEvent = new CareerEvent
            {
                id = Id(level, stage),
                level = level,
                stage = stage,
                trackId = trackId,
                distance = distance,
                street = street,
                entryFee = Round(track.entryFeeBRL * money),
                prize = Round(track.basePrizeBRL * money * StagePrize[stage - 1]),
                rivalSkill = RivalSkill(level, stage),
                playerEdge = PlayerEdge(level, stage),
                pace = Pace(level, stage),
                levelClass = LevelClass(level),
                rivalNickname = Nicknames[(level * 7 + stage * 11) % Nicknames.Length]
            };
            Describe(careerEvent, track);
            return careerEvent;
        }

        private static void Describe(CareerEvent careerEvent, TrackData track)
        {
            int level = careerEvent.level;
            string place = PlaceOf(track);
            switch (careerEvent.stage)
            {
                case 1:
                    careerEvent.name = "Racha da Madrugada";
                    careerEvent.description = "Reta 011, sem inscrição e sem categoria. Largada na lanterna: queimou, perdeu.";
                    break;
                case 2:
                    careerEvent.name = "Pista de Pouso";
                    careerEvent.description = "Concreto sem tratamento no aeroporto. Quem patina menos sai na frente.";
                    break;
                case 3:
                    careerEvent.name = "Revanche na 011";
                    careerEvent.description = "A turma da rua quer outra. Asfalto sujo do mesmo jeito.";
                    break;
                case 4:
                    careerEvent.name = "402 no Escuro";
                    careerEvent.description = "402 metros na pista de pouso. Fecha a parte de rua do nível.";
                    break;
                case 5:
                    careerEvent.name = "Abertura " + place;
                    careerEvent.description = "Pista tratada, categoria do seu carro e pinheirinho de verdade: queimou, perdeu.";
                    break;
                case 6:
                    careerEvent.name = "Rodada " + place;
                    careerEvent.description = "Mesma categoria do seu carro do outro lado. A largada decide.";
                    break;
                case 7:
                    careerEvent.name = "Semifinal " + place;
                    careerEvent.description = "Quem passa daqui corre a final do nível.";
                    break;
                default:
                    if (level == MaxLevel)
                    {
                        careerEvent.name = "Rei da Reta";
                        careerEvent.description = "A última puxada da carreira: 402 metros " + place +
                                                  " contra o melhor piloto do país.";
                    }
                    else
                    {
                        careerEvent.name = "Final " + LevelName(level) + " " + place;
                        careerEvent.description = "402 metros. Vencer fecha o nível e libera o próximo.";
                    }

                    break;
            }
        }

        /// <summary>O nome curto da pista já com a preposição ("no Gralha Azul", "na Garoa").</summary>
        public static string PlaceOf(TrackData track)
        {
            switch (track.id)
            {
                case "velopark": return "no Tchê Park";
                case "curitiba_aic": return "no Gralha Azul";
                case "interlagos": return "na Garoa";
                case "ecpa_piracicaba": return "no Canavial";
                case "londrina": return "no Pé-Vermelho";
                default: return "em " + track.displayName;
            }
        }

        private static int Round(float value)
        {
            return (int)System.Math.Round(value / 50f) * 50;
        }
    }
}
