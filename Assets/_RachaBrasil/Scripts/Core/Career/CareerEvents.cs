using System.Collections.Generic;
using RachaBrasil.Data;

namespace RachaBrasil.Career
{
    /// <summary>Um adversário da carreira: carro, preparação e habilidade do piloto.</summary>
    public sealed class RivalSpec
    {
        public string name;
        public string carId;
        public CarPrep prep;
        /// <summary>0 = novato, 1 = profissional.</summary>
        public float skill;

        public RivalSpec(string name, string carId, CarPrep prep, float skill)
        {
            this.name = name;
            this.carId = carId;
            this.prep = prep;
            this.skill = skill;
        }
    }

    /// <summary>Uma prova da carreira.</summary>
    public sealed class CareerEvent
    {
        /// <summary>ID estável: o save guarda o progresso por ele.</summary>
        public string id;
        public string name;
        public string description;
        /// <summary>Degrau da carreira (1 a 6).</summary>
        public int tier;
        public string trackId;
        public RaceDistance distance;
        public EventClass eventClass;
        public int entryFee;
        public int prize;
        /// <summary>
        /// Adversários possíveis. Em evento de classe oficial há um de tração dianteira e um de
        /// traseira: o jogador enfrenta o da mesma tração do seu carro (mesma categoria).
        /// </summary>
        public RivalSpec[] rivals;
        /// <summary>Vencer este evento libera o próximo degrau.</summary>
        public bool isBoss;
        /// <summary>Aposta máxima do "acordo da puxada" (só em No Prep). 0 = sem aposta.</summary>
        public int maxBet;
        /// <summary>
        /// Evento especial: pista oficial (preparada), mas sem categoria, como no No Prep. Entra
        /// qualquer carro inteiro, tração integral inclusive. Sem aposta, que é coisa de rua.
        /// </summary>
        public bool openRules;

        /// <summary>A classe para mostrar na tela.</summary>
        public string ClassLabel
        {
            get { return openRules ? "Livre (evento especial)" : eventClass.ToLabel(); }
        }
    }

    /// <summary>
    /// As provas da carreira, em código (como o catálogo de carros). Seis degraus de quatro provas:
    /// uma de rua (No Prep, com aposta), duas de pista e o desafio que libera o degrau seguinte.
    /// </summary>
    public static class CareerEvents
    {
        public const int MaxTier = 6;
        /// <summary>Vitórias em outras provas do degrau para o desafio final abrir.</summary>
        public const int WinsToUnlockBoss = 2;

        public static readonly string[] TierNames =
        {
            "Rua", "Aspirados Mexidos", "Turbo de Rua", "Turbo Forte", "Bólidos", "Lendas"
        };

        /// <summary>Multiplicador de prêmio e inscrição de cada degrau sobre os valores base da pista.</summary>
        private static readonly float[] TierMoney = { 1f, 2.4f, 6f, 16f, 40f, 90f };

        /// <summary>Quanto o dinheiro do degrau vale sobre os valores base da pista.</summary>
        public static float MoneyFactor(int tier)
        {
            return TierMoney[tier < 1 ? 0 : (tier > MaxTier ? MaxTier - 1 : tier - 1)];
        }

        public static string TierName(int tier)
        {
            return TierNames[tier < 1 ? 0 : (tier > MaxTier ? MaxTier - 1 : tier - 1)];
        }

        public static List<CareerEvent> Create(GameDatabase database)
        {
            var events = new List<CareerEvent>();

            // ------------------------------------------------------------- 1 · Rua
            Add(events, database, "t1_reta", "Racha da Zona Leste", 1, "reta_011", RaceDistance.M201, EventClass.Livre, 1.0f, false,
                "Madrugada na Reta 011. Sem inscrição, sem categoria: chegou na frente, levou.",
                new RivalSpec("Juninho do Corsa", "corsinha_wind", CarPrep.Original, 0.25f));
            Add(events, database, "t1_ecpa", "Estreantes de Piracicaba", 1, "ecpa_piracicaba", RaceDistance.M201, EventClass.Aspirado, 1.0f, false,
                "Primeira prova com pinheirinho de verdade. Queimou, perdeu.",
                new RivalSpec("Juninho do Corsa", "corsinha_wind", CarPrep.Original, 0.40f),
                new RivalSpec("Seu Nelson", "chevettao_tubarao", CarPrep.Original, 0.40f));
            Add(events, database, "t1_londrina", "Noite de Arrancada em Londrina", 1, "londrina", RaceDistance.M201, EventClass.Aspirado, 1.2f, false,
                "Pista com pouca cola: quem acerta a calibragem e o giro de largada sai na frente.",
                new RivalSpec("Tonhão da Voyageira", "voyageira_gl", CarPrep.Original, 0.45f),
                new RivalSpec("Alemão do Fusca", "fusqueta_1600", CarPrep.Original, 0.50f));
            Add(events, database, "t1_desafio", "Desafio do Seu Zé", 1, "ecpa_piracicaba", RaceDistance.M402, EventClass.Aspirado, 2.0f, true,
                "O dono da oficina quer ver se você aprendeu. 402 metros contra o carro dele.",
                new RivalSpec("Seu Zé", "voyageira_gl", CarPrep.Mexido, 0.55f),
                new RivalSpec("Seu Zé", "chevettao_tubarao", CarPrep.Mexido, 0.55f));

            // ---------------------------------------------- 2 · Aspirados Mexidos
            Add(events, database, "t2_reta", "Reta 011: Valendo", 2, "reta_011", RaceDistance.M201, EventClass.Livre, 1.0f, false,
                "A turma do AP apareceu. Aposta mais alta e asfalto do mesmo jeito: ruim.",
                new RivalSpec("Marcão do AP", "golzera_quadrado_ap", CarPrep.Mexido, 0.45f));
            Add(events, database, "t2_interlagos", "Track Day de Interlagos", 2, "interlagos", RaceDistance.M201, EventClass.Aspirado, 1.0f, false,
                "A reta dos boxes tratada para arrancada. Aspirados de comando bravo.",
                new RivalSpec("Carol do G4", "golzera_g4", CarPrep.Mexido, 0.50f),
                new RivalSpec("Seu Nelson", "chevettao_tubarao", CarPrep.AspiradoForte, 0.50f));
            Add(events, database, "t2_curitiba", "Copa Curitiba de Aspirados", 2, "curitiba_aic", RaceDistance.M402, EventClass.Aspirado, 1.2f, false,
                "900 metros de altitude: o motor aspirado respira menos. 402 metros.",
                new RivalSpec("Polaco do Kadett", "kadettao_gsi", CarPrep.Mexido, 0.55f),
                new RivalSpec("Gaúcho do Opala", "opalao_4100", CarPrep.Original, 0.45f));
            Add(events, database, "t2_desafio", "Rei dos Aspirados", 2, "velopark", RaceDistance.M402, EventClass.Aspirado, 2.0f, true,
                "Velopark colado e ar denso. O melhor aspirado da região está esperando.",
                new RivalSpec("Carol do G4", "golzera_g4", CarPrep.AspiradoForte, 0.62f),
                new RivalSpec("Seu Nelson", "chevettao_tubarao", CarPrep.AspiradoForte, 0.62f));

            // --------------------------------------------------- 3 · Turbo de Rua
            Add(events, database, "t3_aeroporto", "Aeroporto: 402 no Escuro", 3, "aeroporto_abandonado", RaceDistance.M402, EventClass.Livre, 1.0f, false,
                "Pista de pouso sem tratamento e comprida. Seis cilindros turbo do outro lado.",
                new RivalSpec("Gaúcho do Opala", "opalao_4100", CarPrep.TurboDeRua, 0.50f));
            Add(events, database, "t3_ecpa", "Festival Turbo de Piracicaba", 3, "ecpa_piracicaba", RaceDistance.M201, EventClass.TurboRadial, 1.0f, false,
                "Turbo com pneu radial. Potência sobra: o difícil é colocar no chão.",
                new RivalSpec("Marcão do AP", "golzera_quadrado_ap", CarPrep.TurboDeRua, 0.55f),
                new RivalSpec("Seu Nelson", "chevettao_tubarao", CarPrep.TurboDeRua, 0.55f));
            Add(events, database, "t3_interlagos", "Turbo Radial de Interlagos", 3, "interlagos", RaceDistance.M402, EventClass.TurboRadial, 1.2f, false,
                "402 metros: aqui o câmbio longo e a turbina certa fazem diferença.",
                new RivalSpec("Polaco do Kadett", "kadettao_gsi", CarPrep.TurboDeRua, 0.60f),
                new RivalSpec("Gaúcho do Opala", "opalao_4100", CarPrep.TurboDeRua, 0.60f));
            Add(events, database, "t3_desafio", "Copa Radial do Velopark", 3, "velopark", RaceDistance.M201, EventClass.TurboRadial, 2.0f, true,
                "Final da temporada de radial. O campeão corre de pressão alta.",
                new RivalSpec("Polaco do Kadett", "kadettao_gsi", CarPrep.TurboDeRua, 0.68f),
                new RivalSpec("Doutor do Maverick", "mavericao_v8", CarPrep.TurboDeRua, 0.68f));

            // ---------------------------------------------------- 4 · Turbo Forte
            Add(events, database, "t4_reta", "Reta 011: Dinheiro Alto", 4, "reta_011", RaceDistance.M201, EventClass.Livre, 1.0f, false,
                "Um importado de tração integral apareceu na rua. Em asfalto sujo ele larga muito.",
                new RivalSpec("Playboy do Evo", "lancerao_evo", CarPrep.Original, 0.60f));
            Add(events, database, "t4_curitiba", "Turbo Radial de Curitiba", 4, "curitiba_aic", RaceDistance.M201, EventClass.TurboRadial, 1.0f, false,
                "Radial com muita pressão. Quem tem miolo original não termina a temporada.",
                new RivalSpec("Carol do G4", "golzera_g4", CarPrep.TurboForte, 0.65f),
                new RivalSpec("Gaúcho do Opala", "opalao_4100", CarPrep.TurboForte, 0.62f));
            Add(events, database, "t4_londrina", "Slick de Londrina", 4, "londrina", RaceDistance.M201, EventClass.TurboSlick, 1.2f, false,
                "Primeira prova de slick, em pista de pouca cola. Burnout no ponto ou não sai do lugar.",
                new RivalSpec("Japa do VTi", "civiczao_vti", CarPrep.TurboForte, 0.70f),
                new RivalSpec("Doutor do Maverick", "mavericao_v8", CarPrep.TurboForte, 0.68f));
            Add(events, database, "t4_desafio", "Desafio dos Importados", 4, "aeroporto_abandonado", RaceDistance.M402, EventClass.Livre, 2.0f, true,
                "402 metros no aeroporto contra um Evo preparado. Categoria livre.",
                new RivalSpec("Playboy do Evo", "lancerao_evo", CarPrep.TurboForte, 0.70f));

            // -------------------------------------------------------- 5 · Bólidos
            Add(events, database, "t5_aeroporto", "Aeroporto: Importados", 5, "aeroporto_abandonado", RaceDistance.M402, EventClass.Livre, 1.0f, false,
                "Cinco cilindros, tração integral e controle de largada de fábrica.",
                new RivalSpec("Herdeiro do RS", "audizao_rs_tres", CarPrep.Original, 0.70f));
            Add(events, database, "t5_velopark", "Slick do Velopark", 5, "velopark", RaceDistance.M201, EventClass.TurboSlick, 1.0f, false,
                "Bólidos de metanol na melhor pista do país. 201 metros em seis segundos.",
                new RivalSpec("Marcão do AP", "golzera_quadrado_ap", CarPrep.Bolido, 0.70f),
                new RivalSpec("Seu Nelson", "chevettao_tubarao", CarPrep.Bolido, 0.70f));
            Add(events, database, "t5_interlagos", "Festival de Interlagos", 5, "interlagos", RaceDistance.M402, EventClass.TurboSlick, 1.2f, false,
                "402 metros de slick. Paraquedas na mão.",
                new RivalSpec("Polaco do Kadett", "kadettao_gsi", CarPrep.Bolido, 0.75f),
                new RivalSpec("Barão do Dodge", "dodjao_charger", CarPrep.Bolido, 0.75f));
            Add(events, database, "t5_desafio", "Copa Slick de Curitiba", 5, "curitiba_aic", RaceDistance.M201, EventClass.TurboSlick, 2.0f, true,
                "O título nacional de slick passa por aqui.",
                new RivalSpec("Japa do VTi", "civiczao_vti", CarPrep.Bolido, 0.80f),
                new RivalSpec("Gaúcho do Opala", "opalao_4100", CarPrep.Bolido, 0.80f));

            // --------------------------------------------------------- 6 · Lendas
            Add(events, database, "t6_reta", "Reta 011: Lendas da Madrugada", 6, "reta_011", RaceDistance.M201, EventClass.Livre, 1.0f, false,
                "Todo mundo conhece o carro. Ninguém quer alinhar do lado dele.",
                new RivalSpec("Fantasma da 011", "godzilla_gt_erre", CarPrep.TurboForte, 0.80f));
            Add(events, database, "t6_aeroporto", "A Milha do Aeroporto", 6, "aeroporto_abandonado", RaceDistance.M402, EventClass.Livre, 1.2f, false,
                "Boxer biturbo de fábrica contra o que você tiver.",
                new RivalSpec("Colecionador", "porschao_nove_onze_turbo", CarPrep.Original, 0.85f));
            Add(events, database, "t6_velopark", "Final Brasileira de Slick", 6, "velopark", RaceDistance.M402, EventClass.TurboSlick, 1.5f, false,
                "Os carros mais rápidos do país, 402 metros, pista perfeita.",
                new RivalSpec("Carol do G4", "golzera_g4", CarPrep.Bolido, 0.90f),
                new RivalSpec("Doutor do Maverick", "mavericao_v8", CarPrep.Bolido, 0.90f));
            // A final é em pista colada: com cola a tração 4x4 deixa de decidir sozinha, e quem
            // preparou bem o carro chega lá com qualquer tração.
            CareerEvent final = Add(events, database, "t6_desafio", "Rei da Reta", 6, "curitiba_aic", RaceDistance.M402, EventClass.Livre, 3.0f, true,
                "A última puxada, a convite do autódromo: pista colada, mais de mil cavalos do outro lado e nenhuma regra.",
                new RivalSpec("Rei da Reta", "godzilla_gt_erre", CarPrep.Bolido, 0.95f));
            if (final != null) final.openRules = true;

            return events;
        }

        private static CareerEvent Add(List<CareerEvent> events, GameDatabase database, string id, string name, int tier,
            string trackId, RaceDistance distance, EventClass eventClass, float prizeFactor, bool boss,
            string description, params RivalSpec[] rivals)
        {
            TrackData track = database.GetTrack(trackId);
            if (track == null) return null;

            // Carro bloqueado (ainda sem som próprio) não entra como adversário: vai o liberado
            // mais parecido, de mesma tração.
            for (int i = 0; i < rivals.Length; i++)
            {
                CarData standIn = database.GetStandInCar(rivals[i].carId);
                if (standIn != null) rivals[i].carId = standIn.id;
            }

            float money = TierMoney[tier - 1];
            var careerEvent = new CareerEvent
            {
                id = id,
                name = name,
                description = description,
                tier = tier,
                trackId = trackId,
                distance = distance,
                eventClass = eventClass,
                entryFee = Round(track.entryFeeBRL * money),
                prize = Round(track.basePrizeBRL * money * prizeFactor),
                rivals = rivals,
                isBoss = boss,
                maxBet = track.isNoPrep ? Round(track.basePrizeBRL * money * 0.75f) : 0
            };
            events.Add(careerEvent);
            return careerEvent;
        }

        private static int Round(float value)
        {
            return (int)System.Math.Round(value / 50f) * 50;
        }
    }
}
