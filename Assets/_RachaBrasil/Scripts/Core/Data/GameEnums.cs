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
        Paraquedas = 7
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
        CambioQuebrado = 6      // torque/tranco acima do que o câmbio aguenta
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
        public const int PartSlotCount = 8;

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
                default: return "Sem quebra";
            }
        }

        /// <summary>Slot da peça destruída por cada tipo de quebra.</summary>
        public static PartSlot BrokenSlot(this FailureType failure)
        {
            switch (failure)
            {
                case FailureType.CambioQuebrado: return PartSlot.Cambio;
                case FailureType.ValvulaFlutuou: return PartSlot.Cabecote;
                case FailureType.JuntaQueimada: return PartSlot.Cabecote;
                default: return PartSlot.Miolo;
            }
        }
    }
}
