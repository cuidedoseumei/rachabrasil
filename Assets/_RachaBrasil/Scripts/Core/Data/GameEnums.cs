using System;

namespace RachaBrasil.Data
{
    /// <summary>Tipo de tração do veículo.</summary>
    public enum DrivetrainType
    {
        FWD = 0, // Dianteira
        RWD = 1, // Traseira
        AWD = 2  // Integral
    }

    /// <summary>Era do carro, usada para agrupar a concessionária e a progressão da carreira.</summary>
    public enum CarEra
    {
        Classicos50a70 = 0,
        Anos80e90 = 1,
        Anos2000Atuais = 2
    }

    /// <summary>Silhueta do carro, usada pela arte provisória (pixel art gerada em código).</summary>
    public enum CarBodyStyle
    {
        Hatch = 0,
        Seda = 1,
        Fastback = 2,
        Besouro = 3,
        Esportivo = 4
    }

    /// <summary>
    /// Componentes (Nível 1 - Hardware) de um carro. Cada um tem a sua peça, o seu desgaste e a
    /// sua quebra. Os componentes se juntam em <see cref="PartGroup"/> na oficina.
    /// O save guarda o ID da peça (não este número), então a ordem pode mudar sem quebrar saves.
    /// </summary>
    public enum PartSlot
    {
        // ---- Motor (miolo)
        Pistoes = 0,
        Bielas = 1,
        Virabrequim = 2,
        Bloco = 3,
        // ---- Cabeçote
        Cabecote = 4,
        Comando = 5,
        /// <summary>Molas e válvulas: dão o giro seguro do comando de válvulas.</summary>
        Molas = 6,
        /// <summary>Junta e prisioneiros do cabeçote: seguram a pressão do turbo.</summary>
        Junta = 7,
        // ---- Alimentação
        /// <summary>Módulo de injeção (original ou programável).</summary>
        Modulo = 8,
        Bicos = 9,
        /// <summary>Bomba de combustível.</summary>
        Bomba = 10,
        // ---- Admissão e escape
        /// <summary>Coletor de admissão e corpo de borboleta (no carro carburado, o carburador).</summary>
        Admissao = 11,
        /// <summary>Escapamento: os tubos do coletor para trás (o coletor é <see cref="ColetorEscape"/>).</summary>
        Escape = 12,
        // ---- Turbo
        /// <summary>Opcional (pode ficar vazio = aspirado).</summary>
        Turbina = 13,
        Wastegate = 14,
        Intercooler = 15,
        // ---- Transmissão
        Cambio = 16,
        Embreagem = 17,
        /// <summary>Diferencial e semieixos.</summary>
        Diferencial = 18,
        // ---- Chassi
        Suspensao = 19,
        Pneus = 20,
        /// <summary>Opcional (pode ficar vazio). Abre sozinho depois da chegada.</summary>
        Paraquedas = 21,
        // ---- Peças acrescentadas depois (no fim, para o save antigo continuar valendo).
        //      Todas têm uma "original/sem" de nível 0, que o carro de fábrica já traz.
        /// <summary>Volante do motor: a inércia que o motor gira.</summary>
        Volante = 22,
        /// <summary>Polias e acessórios (alternador, bomba d'água, direção hidráulica, ar).</summary>
        Polias = 23,
        /// <summary>Lubrificação: cárter (segura o óleo no pescador) e bomba de óleo, num componente só.</summary>
        Carter = 24,
        /// <summary>Lugar antigo da bomba de óleo: hoje ela vem na lubrificação. Fica só para os saves antigos; não aparece na oficina.</summary>
        BombaOleo = 25,
        /// <summary>Ignição: bobinas, velas e cabos. Faísca fraca falha com muita pressão no cilindro.</summary>
        Ignicao = 26,
        /// <summary>Óxido nitroso.</summary>
        Nitro = 27,
        /// <summary>Injeção de água e metanol (esfria o ar e segura a detonação com turbo).</summary>
        AguaMetanol = 28,
        /// <summary>Válvula de alívio (blow-off) da pressão do turbo nas trocas.</summary>
        BlowOff = 29,
        /// <summary>Conversor de torque (só trabalha com câmbio automático).</summary>
        Conversor = 30,
        /// <summary>Cardã (eixo de transmissão) dos carros de tração traseira e integral.</summary>
        Cardan = 31,
        Rodas = 32,
        /// <summary>Pneus da frente (só nos carros de tração traseira).</summary>
        PneusDianteiros = 33,
        /// <summary>Barras de tração / four-link do eixo traseiro.</summary>
        BarrasTracao = 34,
        Amortecedores = 35,
        /// <summary>Santo antônio ou gaiola de proteção.</summary>
        Gaiola = 36,
        /// <summary>Alívio de peso da carroceria.</summary>
        Alivio = 37,
        /// <summary>Lastro e posição da bateria.</summary>
        Lastro = 38,
        /// <summary>
        /// Coletor de escape (o "header" do aspirado ou o coletor da turbina), separado do escapamento
        /// (<see cref="Escape"/>) desde a revisão da escada de peças.
        /// </summary>
        ColetorEscape = 39
    }

    /// <summary>
    /// Grupos de componentes, como a oficina mostra (dez, na ordem da oficina). Só a tela usa: o save
    /// guarda o ID da peça, então a ordem e os números podem mudar.
    /// </summary>
    public enum PartGroup
    {
        /// <summary>Resistência do motor: pistões, bielas, virabrequim, bloco, junta e prisioneiros.</summary>
        Motor = 0,
        /// <summary>Cabeçote, comando e molas.</summary>
        Cabecote = 1,
        /// <summary>Lubrificação (cárter e bomba de óleo), polias e volante.</summary>
        Lubrificacao = 2,
        /// <summary>Módulo, bicos, bomba de combustível e ignição.</summary>
        Alimentacao = 3,
        /// <summary>Admissão, coletor de escape e escapamento.</summary>
        AdmissaoEscape = 4,
        /// <summary>Turbina, wastegate, intercooler e blow-off.</summary>
        Turbo = 5,
        /// <summary>Nitro e água-metanol.</summary>
        Nitro = 6,
        /// <summary>Câmbio, conversor, embreagem, cardã, diferencial e semieixos.</summary>
        Transmissao = 7,
        /// <summary>Suspensão e pneus: suspensão, amortecedores, barras, rodas e pneus.</summary>
        Chassi = 8,
        /// <summary>Carroceria e segurança: alívio, lastro, gaiola e paraquedas.</summary>
        Carroceria = 9
    }

    /// <summary>Composto do pneu de tração.</summary>
    public enum TireType
    {
        Rua = 0,
        RadialSemiSlick = 1,
        Slick = 2
    }

    /// <summary>
    /// Categorias oficiais, por nível como na arrancada brasileira: aspirada, Turbo C (entrada), Turbo B
    /// (intermediária) e Turbo A (ponta). Obrigatórias nas pistas oficiais; nas pistas No Prep vale
    /// <see cref="Livre"/>. Os números ficam os de antes: a Turbo B é a antiga Turbo Radial (DTR/TTR) e a
    /// Turbo A, a antiga Turbo Slick (DTS/TTS); o que está gravado (fantasmas, recordes) abre no nível certo.
    /// </summary>
    public enum RaceCategory
    {
        DA = 0,   // Dianteira Aspirada
        TA = 1,   // Traseira Aspirada
        DTB = 2,  // Dianteira Turbo B (era a Dianteira Turbo Radial, DTR)
        TTB = 3,  // Traseira Turbo B (era a Traseira Turbo Radial, TTR)
        DTA = 4,  // Dianteira Turbo A (era a Dianteira Turbo Slick, DTS)
        TTA = 5,  // Traseira Turbo A (era a Traseira Turbo Slick, TTS)
        Livre = 6, // Sem restrição (No Prep / clandestina)
        DTC = 7,  // Dianteira Turbo C
        TTC = 8   // Traseira Turbo C
    }

    /// <summary>Distância da puxada.</summary>
    public enum RaceDistance
    {
        M201 = 0,
        M402 = 1,
        /// <summary>Meia milha: só nos eventos especiais, em pista comprida.</summary>
        M804 = 2
    }

    /// <summary>Nível de tratamento (cola/VHT) da pista.</summary>
    public enum TrackPrepLevel
    {
        NoPrep = 0,
        Medio = 1,
        Alto = 2,
        VHT = 3
    }

    /// <summary>Causa de uma quebra (DNF).</summary>
    public enum FailureType
    {
        None = 0,
        BielaQuebrada = 1,      // torque acima do que o miolo aguenta
        PistaoFurado = 2,       // detonação (ponto/pressão demais para o combustível, ou mistura pobre)
        JuntaQueimada = 3,      // pressão de turbo acima do limite do motor
        ValvulaFlutuou = 4,     // giro acima do limite seguro
        MotorExplodiu = 5,      // risco inerente do combustível (nitrometano)
        CambioQuebrado = 6,     // torque/tranco acima do que o câmbio aguenta
        TurbinaEstourou = 7,    // turbina gasta trabalhando perto da pressão máxima
        PistaoQuebrado = 8,     // torque/pressão acima do que os pistões aguentam
        VirabrequimQuebrado = 9,
        BlocoRachado = 10,
        SemieixoQuebrado = 11,  // diferencial/semieixo mais fraco que o câmbio
        CabecoteTrincado = 12,  // pressão acima do que o cabeçote aguenta
        BronzinaFundida = 13,   // faltou óleo (cárter que não segura o óleo na largada, bomba que cavita no alto giro)
        CardanQuebrado = 14     // torque acima do que o cardã aguenta (tração traseira e integral)
    }

    /// <summary>Modos de jogo (os menus da Etapa 3 usam este enum).</summary>
    public enum GameMode
    {
        Carreira = 0,
        CorridaRapida = 1,
        Dinamometro = 2,
        Multiplayer = 3
    }

    /// <summary>Textos de exibição (pt-BR) e utilidades dos enums.</summary>
    public static class GameEnumExtensions
    {
        public const int PartSlotCount = 40;
        public const int PartGroupCount = 10;

        /// <summary>
        /// Lugar do coletor de escape (componente que vem depois, separado do escapamento). Enquanto o enum
        /// não tiver esse número, ele não aparece na oficina; quando tiver, já cai em "Admissão e escape".
        /// </summary>
        private const PartSlot ColetorEscapeSlot = PartSlot.ColetorEscape;

        /// <summary>
        /// Grupo da oficina a que o componente pertence. Componente que esta lista ainda não conhece cai
        /// em "Carroceria e segurança" (aparece no fim da oficina em vez de sumir).
        /// </summary>
        public static PartGroup Group(this PartSlot slot)
        {
            switch (slot)
            {
                case PartSlot.Pistoes:
                case PartSlot.Bielas:
                case PartSlot.Virabrequim:
                case PartSlot.Bloco:
                case PartSlot.Junta:
                    return PartGroup.Motor;
                case PartSlot.Cabecote:
                case PartSlot.Comando:
                case PartSlot.Molas:
                    return PartGroup.Cabecote;
                case PartSlot.Carter:
                case PartSlot.BombaOleo:
                case PartSlot.Polias:
                case PartSlot.Volante:
                    return PartGroup.Lubrificacao;
                case PartSlot.Modulo:
                case PartSlot.Bicos:
                case PartSlot.Bomba:
                case PartSlot.Ignicao:
                    return PartGroup.Alimentacao;
                case PartSlot.Admissao:
                case ColetorEscapeSlot:
                case PartSlot.Escape:
                    return PartGroup.AdmissaoEscape;
                case PartSlot.Turbina:
                case PartSlot.Wastegate:
                case PartSlot.Intercooler:
                case PartSlot.BlowOff:
                    return PartGroup.Turbo;
                case PartSlot.Nitro:
                case PartSlot.AguaMetanol:
                    return PartGroup.Nitro;
                case PartSlot.Cambio:
                case PartSlot.Embreagem:
                case PartSlot.Diferencial:
                case PartSlot.Conversor:
                case PartSlot.Cardan:
                    return PartGroup.Transmissao;
                case PartSlot.Suspensao:
                case PartSlot.Amortecedores:
                case PartSlot.BarrasTracao:
                case PartSlot.Rodas:
                case PartSlot.Pneus:
                case PartSlot.PneusDianteiros:
                    return PartGroup.Chassi;
                default:
                    return PartGroup.Carroceria;
            }
        }

        /// <summary>
        /// Ordem dos componentes na oficina, grupo por grupo. Um número que o enum ainda não tem (o coletor de
        /// escape) é pulado; um componente do enum que não está aqui entra no fim do grupo dele.
        /// </summary>
        private static readonly PartSlot[] WorkshopOrder =
        {
            PartSlot.Pistoes, PartSlot.Bielas, PartSlot.Virabrequim, PartSlot.Bloco, PartSlot.Junta,
            PartSlot.Cabecote, PartSlot.Comando, PartSlot.Molas,
            PartSlot.Carter, PartSlot.Polias, PartSlot.Volante,
            PartSlot.Modulo, PartSlot.Bicos, PartSlot.Bomba, PartSlot.Ignicao,
            PartSlot.Admissao, ColetorEscapeSlot, PartSlot.Escape,
            PartSlot.Turbina, PartSlot.Wastegate, PartSlot.Intercooler, PartSlot.BlowOff,
            PartSlot.Nitro, PartSlot.AguaMetanol,
            PartSlot.Cambio, PartSlot.Conversor, PartSlot.Embreagem, PartSlot.Cardan, PartSlot.Diferencial,
            PartSlot.Suspensao, PartSlot.Amortecedores, PartSlot.BarrasTracao, PartSlot.Rodas, PartSlot.Pneus,
            PartSlot.PneusDianteiros,
            PartSlot.Alivio, PartSlot.Lastro, PartSlot.Gaiola, PartSlot.Paraquedas
        };

        /// <summary>Componentes que existem só para o save antigo e não aparecem na oficina.</summary>
        public static bool IsHiddenInWorkshop(this PartSlot slot)
        {
            return slot == PartSlot.BombaOleo;
        }

        private static PartSlot[][] slotsByGroup;

        /// <summary>Componentes de um grupo, na ordem da oficina (sempre pelo menos um).</summary>
        public static PartSlot[] Slots(this PartGroup group)
        {
            if (slotsByGroup == null) slotsByGroup = BuildSlotsByGroup();
            int index = (int)group;
            return index >= 0 && index < slotsByGroup.Length ? slotsByGroup[index] : new PartSlot[0];
        }

        private static PartSlot[][] BuildSlotsByGroup()
        {
            var lists = new System.Collections.Generic.List<PartSlot>[PartGroupCount];
            for (int g = 0; g < PartGroupCount; g++) lists[g] = new System.Collections.Generic.List<PartSlot>();
            for (int i = 0; i < WorkshopOrder.Length; i++)
            {
                PartSlot slot = WorkshopOrder[i];
                if (!Enum.IsDefined(typeof(PartSlot), slot) || lists[(int)slot.Group()].Contains(slot)) continue;
                lists[(int)slot.Group()].Add(slot);
            }

            // Componente novo que a ordem ainda não lista: entra no fim do grupo dele.
            foreach (PartSlot slot in (PartSlot[])Enum.GetValues(typeof(PartSlot)))
            {
                if (slot.IsHiddenInWorkshop()) continue;
                int g = (int)slot.Group();
                if (g < 0 || g >= PartGroupCount || lists[g].Contains(slot)) continue;
                lists[g].Add(slot);
            }

            var result = new PartSlot[PartGroupCount][];
            for (int g = 0; g < PartGroupCount; g++) result[g] = lists[g].ToArray();
            return result;
        }

        public static string ToLabel(this PartGroup group)
        {
            switch (group)
            {
                case PartGroup.Motor: return "Motor";
                case PartGroup.Cabecote: return "Cabeçote e comando";
                case PartGroup.Lubrificacao: return "Lubrificação e acessórios";
                case PartGroup.Alimentacao: return "Alimentação e ignição";
                case PartGroup.AdmissaoEscape: return "Admissão e escape";
                case PartGroup.Turbo: return "Turbo";
                case PartGroup.Nitro: return "Nitro e água-metanol";
                case PartGroup.Transmissao: return "Transmissão";
                case PartGroup.Chassi: return "Suspensão e pneus";
                default: return "Carroceria e segurança";
            }
        }

        /// <summary>Nome curto do grupo, para as listas de condição (uma linha estreita por grupo).</summary>
        public static string ShortLabel(this PartGroup group)
        {
            switch (group)
            {
                case PartGroup.Motor: return "Motor";
                case PartGroup.Cabecote: return "Cabeçote";
                case PartGroup.Lubrificacao: return "Lubrificação";
                case PartGroup.Alimentacao: return "Alimentação";
                case PartGroup.AdmissaoEscape: return "Admissão/escape";
                case PartGroup.Turbo: return "Turbo";
                case PartGroup.Nitro: return "Nitro";
                case PartGroup.Transmissao: return "Transmissão";
                case PartGroup.Chassi: return "Suspensão";
                default: return "Carroceria";
            }
        }

        /// <summary>Distância em metros (1/8, 1/4 e 1/2 milha: 201 m, 402 m e 804 m).</summary>
        public static float Meters(this RaceDistance distance)
        {
            return distance == RaceDistance.M201 ? 201.168f : (distance == RaceDistance.M804 ? 804.672f : 402.336f);
        }

        public static string ToLabel(this RaceDistance distance)
        {
            return distance == RaceDistance.M201 ? "201 m" : (distance == RaceDistance.M804 ? "804 m" : "402 m");
        }

        public static string ToLabel(this DrivetrainType drivetrain)
        {
            switch (drivetrain)
            {
                case DrivetrainType.FWD: return "Dianteira";
                case DrivetrainType.RWD: return "Traseira";
                default: return "Integral";
            }
        }

        public static string ToLabel(this PartSlot slot)
        {
            switch (slot)
            {
                case PartSlot.Pistoes: return "Pistões";
                case PartSlot.Bielas: return "Bielas";
                case PartSlot.Virabrequim: return "Virabrequim";
                case PartSlot.Bloco: return "Bloco";
                case PartSlot.Cabecote: return "Cabeçote";
                case PartSlot.Comando: return "Comando";
                case PartSlot.Molas: return "Molas e válvulas";
                case PartSlot.Junta: return "Junta e prisioneiros";
                case PartSlot.Modulo: return "Módulo de injeção";
                case PartSlot.Bicos: return "Bicos";
                case PartSlot.Bomba: return "Bomba de combustível";
                case PartSlot.Admissao: return "Coletor e borboleta";
                case PartSlot.ColetorEscape: return "Coletor de escape";
                case PartSlot.Escape: return "Escapamento";
                case PartSlot.Turbina: return "Turbina";
                case PartSlot.Wastegate: return "Wastegate";
                case PartSlot.Intercooler: return "Intercooler";
                case PartSlot.Cambio: return "Câmbio";
                case PartSlot.Embreagem: return "Embreagem";
                case PartSlot.Diferencial: return "Diferencial e semieixos";
                case PartSlot.Suspensao: return "Suspensão";
                case PartSlot.Paraquedas: return "Paraquedas";
                case PartSlot.Volante: return "Volante do motor";
                case PartSlot.Polias: return "Polias e acessórios";
                case PartSlot.Carter: return "Lubrificação";
                case PartSlot.BombaOleo: return "Bomba de óleo";
                case PartSlot.Ignicao: return "Ignição";
                case PartSlot.Nitro: return "Nitro";
                case PartSlot.AguaMetanol: return "Água-metanol";
                case PartSlot.BlowOff: return "Blow-off";
                case PartSlot.Conversor: return "Conversor de torque";
                case PartSlot.Cardan: return "Cardã";
                case PartSlot.Rodas: return "Rodas";
                case PartSlot.PneusDianteiros: return "Pneus da frente";
                case PartSlot.BarrasTracao: return "Barras de tração";
                case PartSlot.Amortecedores: return "Amortecedores";
                case PartSlot.Gaiola: return "Gaiola";
                case PartSlot.Alivio: return "Alívio de peso";
                case PartSlot.Lastro: return "Lastro e bateria";
                default: return "Pneus";
            }
        }

        public static string ToLabel(this TireType tire)
        {
            switch (tire)
            {
                case TireType.Rua: return "Rua";
                case TireType.RadialSemiSlick: return "Radial Semi-Slick";
                default: return "Slick";
            }
        }

        public static string ToLabel(this RaceCategory category)
        {
            switch (category)
            {
                case RaceCategory.DA: return "Dianteira Aspirada (DA)";
                case RaceCategory.TA: return "Traseira Aspirada (TA)";
                case RaceCategory.DTC: return "Dianteira Turbo C (DTC)";
                case RaceCategory.TTC: return "Traseira Turbo C (TTC)";
                case RaceCategory.DTB: return "Dianteira Turbo B (DTB)";
                case RaceCategory.TTB: return "Traseira Turbo B (TTB)";
                case RaceCategory.DTA: return "Dianteira Turbo A (DTA)";
                case RaceCategory.TTA: return "Traseira Turbo A (TTA)";
                default: return "Livre (No Prep)";
            }
        }

        public static string ToLabel(this FailureType failure)
        {
            switch (failure)
            {
                case FailureType.BielaQuebrada: return "Biela quebrada";
                case FailureType.PistaoFurado: return "Pistão furado (detonação)";
                case FailureType.JuntaQueimada: return "Junta do cabeçote queimada";
                case FailureType.ValvulaFlutuou: return "Válvula flutuou e bateu no pistão";
                case FailureType.MotorExplodiu: return "Motor explodiu";
                case FailureType.CambioQuebrado: return "Câmbio quebrado";
                case FailureType.TurbinaEstourou: return "Turbina estourou";
                case FailureType.PistaoQuebrado: return "Pistão quebrado";
                case FailureType.VirabrequimQuebrado: return "Virabrequim quebrado";
                case FailureType.BlocoRachado: return "Bloco rachado";
                case FailureType.SemieixoQuebrado: return "Semieixo quebrado";
                case FailureType.CabecoteTrincado: return "Cabeçote trincado";
                case FailureType.BronzinaFundida: return "Bronzina fundida (faltou óleo)";
                case FailureType.CardanQuebrado: return "Cardã quebrado";
                default: return "Sem quebra";
            }
        }

        /// <summary>
        /// O que o piloto percebe antes da quebra. Nível 1 = aviso (ainda dá para salvar tirando o pé),
        /// nível 2 = crítico (está para quebrar).
        /// </summary>
        public static string SymptomLabel(this FailureType cause, int level)
        {
            bool critical = level >= 2;
            switch (cause)
            {
                case FailureType.BielaQuebrada: return critical ? "Biela batendo forte!" : "Barulho de batida no motor";
                case FailureType.PistaoFurado: return critical ? "Detonando forte!" : "Batida de pino (detonação)";
                case FailureType.JuntaQueimada: return critical ? "Junta cedendo, fumaça branca!" : "Pressão vazando pela junta";
                case FailureType.ValvulaFlutuou: return critical ? "Válvula flutuando!" : "Motor falhando no alto giro";
                case FailureType.MotorExplodiu: return critical ? "Motor no limite!" : "Motor esquentando demais";
                case FailureType.CambioQuebrado: return critical ? "Câmbio estalando!" : "Câmbio rangendo";
                case FailureType.TurbinaEstourou: return critical ? "Turbina chiando alto!" : "Fumaça azul da turbina";
                case FailureType.PistaoQuebrado: return critical ? "Pistão batendo forte!" : "Blow-by: fumaça pelo respiro";
                case FailureType.VirabrequimQuebrado: return critical ? "Virabrequim vibrando forte!" : "Vibração no motor";
                case FailureType.BlocoRachado: return critical ? "Bloco cedendo, água no óleo!" : "Motor esquentando demais";
                case FailureType.SemieixoQuebrado: return critical ? "Semieixo estalando!" : "Estalo na transmissão";
                case FailureType.CabecoteTrincado: return critical ? "Cabeçote cedendo, fumaça branca!" : "Água sumindo do radiador";
                case FailureType.BronzinaFundida: return critical ? "Sem pressão de óleo!" : "Luz do óleo piscando";
                case FailureType.CardanQuebrado: return critical ? "Cardã batendo no assoalho!" : "Vibração no túnel do cardã";
                default: return critical ? "Carro no limite!" : "Barulho estranho";
            }
        }

        /// <summary>A quebra é da transmissão (e não do motor)?</summary>
        public static bool IsGearbox(this FailureType failure)
        {
            return failure == FailureType.CambioQuebrado || failure == FailureType.SemieixoQuebrado ||
                   failure == FailureType.CardanQuebrado;
        }

        /// <summary>Componente destruído por cada tipo de quebra.</summary>
        public static PartSlot BrokenSlot(this FailureType failure)
        {
            switch (failure)
            {
                case FailureType.CambioQuebrado: return PartSlot.Cambio;
                case FailureType.SemieixoQuebrado: return PartSlot.Diferencial;
                case FailureType.ValvulaFlutuou: return PartSlot.Molas;
                case FailureType.JuntaQueimada: return PartSlot.Junta;
                case FailureType.CabecoteTrincado: return PartSlot.Cabecote;
                case FailureType.TurbinaEstourou: return PartSlot.Turbina;
                case FailureType.PistaoFurado:
                case FailureType.PistaoQuebrado: return PartSlot.Pistoes;
                case FailureType.VirabrequimQuebrado: return PartSlot.Virabrequim;
                case FailureType.BlocoRachado: return PartSlot.Bloco;
                case FailureType.BronzinaFundida: return PartSlot.Virabrequim;
                case FailureType.CardanQuebrado: return PartSlot.Cardan;
                default: return PartSlot.Bielas;
            }
        }

        /// <summary>Quebra causada por excesso de torque no componente do motor que cedeu.</summary>
        public static FailureType TorqueFailure(this PartSlot slot)
        {
            switch (slot)
            {
                case PartSlot.Pistoes: return FailureType.PistaoQuebrado;
                case PartSlot.Virabrequim: return FailureType.VirabrequimQuebrado;
                case PartSlot.Bloco: return FailureType.BlocoRachado;
                default: return FailureType.BielaQuebrada;
            }
        }

        /// <summary>Quebra causada por excesso de pressão no componente que cedeu.</summary>
        public static FailureType BoostFailure(this PartSlot slot)
        {
            switch (slot)
            {
                case PartSlot.Pistoes: return FailureType.PistaoQuebrado;
                case PartSlot.Bloco: return FailureType.BlocoRachado;
                case PartSlot.Cabecote: return FailureType.CabecoteTrincado;
                default: return FailureType.JuntaQueimada;
            }
        }
    }
}
