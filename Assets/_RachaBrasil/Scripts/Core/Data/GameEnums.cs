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

    /// <summary>Slots de peças (Nível 1 - Hardware) de um carro.</summary>
    public enum PartSlot
    {
        Miolo = 0,     // Pistões / bielas
        Cabecote = 1,  // Cabeçote / comando
        Turbina = 2,
        Injecao = 3,
        Cambio = 4,
        Suspensao = 5,
        Pneus = 6,
        /// <summary>Opcional (pode ficar vazio). Abre sozinho depois da chegada.</summary>
        Paraquedas = 7,
        /// <summary>Embreagem: o jeito que ela agarra na largada (veio depois; por isso o 8).</summary>
        Embreagem = 8
    }

    /// <summary>Composto do pneu de tração.</summary>
    public enum TireType
    {
        Rua = 0,
        RadialSemiSlick = 1,
        Slick = 2
    }

    /// <summary>
    /// Categorias oficiais. Obrigatórias nas pistas oficiais; nas pistas No Prep vale <see cref="Livre"/>.
    /// </summary>
    public enum RaceCategory
    {
        DA = 0,   // Dianteira Aspirada
        TA = 1,   // Traseira Aspirada
        DTR = 2,  // Dianteira Turbo Radial
        TTR = 3,  // Traseira Turbo Radial
        DTS = 4,  // Dianteira Turbo Slick
        TTS = 5,  // Traseira Turbo Slick
        Livre = 6 // Sem restrição (No Prep / clandestina)
    }

    /// <summary>Distância da puxada.</summary>
    public enum RaceDistance
    {
        M201 = 0,
        M402 = 1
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
        TurbinaEstourou = 7     // turbina gasta trabalhando perto da pressão máxima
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
        public const int PartSlotCount = 9;

        /// <summary>
        /// Ordem de exibição das peças (o número do slot é o do save, e a embreagem veio por último):
        /// a embreagem aparece junto do câmbio e o paraquedas, opcional, fica no fim.
        /// </summary>
        public static readonly PartSlot[] PartSlotDisplayOrder =
        {
            PartSlot.Miolo, PartSlot.Cabecote, PartSlot.Turbina, PartSlot.Injecao, PartSlot.Embreagem,
            PartSlot.Cambio, PartSlot.Suspensao, PartSlot.Pneus, PartSlot.Paraquedas
        };

        /// <summary>Distância em metros (1/8 e 1/4 de milha: 201 m e 402 m).</summary>
        public static float Meters(this RaceDistance distance)
        {
            return distance == RaceDistance.M201 ? 201.168f : 402.336f;
        }

        public static string ToLabel(this RaceDistance distance)
        {
            return distance == RaceDistance.M201 ? "201 m" : "402 m";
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
                case PartSlot.Miolo: return "Motor (Pistões/Bielas)";
                case PartSlot.Cabecote: return "Cabeçote/Comando";
                case PartSlot.Turbina: return "Turbina";
                case PartSlot.Injecao: return "Injeção";
                case PartSlot.Cambio: return "Câmbio";
                case PartSlot.Suspensao: return "Suspensão";
                case PartSlot.Paraquedas: return "Paraquedas";
                case PartSlot.Embreagem: return "Embreagem";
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
                case RaceCategory.DTR: return "Dianteira Turbo Radial (DTR)";
                case RaceCategory.TTR: return "Traseira Turbo Radial (TTR)";
                case RaceCategory.DTS: return "Dianteira Turbo Slick (DTS)";
                case RaceCategory.TTS: return "Traseira Turbo Slick (TTS)";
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
                default: return critical ? "Carro no limite!" : "Barulho estranho";
            }
        }

        /// <summary>A quebra é do câmbio (e não do motor)?</summary>
        public static bool IsGearbox(this FailureType failure)
        {
            return failure == FailureType.CambioQuebrado;
        }

        /// <summary>Slot da peça destruída por cada tipo de quebra.</summary>
        public static PartSlot BrokenSlot(this FailureType failure)
        {
            switch (failure)
            {
                case FailureType.CambioQuebrado: return PartSlot.Cambio;
                case FailureType.ValvulaFlutuou: return PartSlot.Cabecote;
                case FailureType.JuntaQueimada: return PartSlot.Cabecote;
                case FailureType.TurbinaEstourou: return PartSlot.Turbina;
                default: return PartSlot.Miolo;
            }
        }
    }
}
