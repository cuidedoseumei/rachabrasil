using System;

namespace RachaBrasil.Data
{
    /// <summary>
    /// Regras de admissão e escape que dependem do carro e do resto do motor:
    ///   • Carburador × injeção. No carro carburado de fábrica (<see cref="CarData.carbureted"/>) a admissão é o
    ///     carburador: o original, o de corpo duplo, o trio de 40 e o quadrijet. Bicos, injeção programável e as
    ///     admissões de injeção (borboleta maior, coletor de alta, borboletas individuais) só depois da
    ///     <see cref="ConversionId">Conversão para Injeção</see>, que também fica na admissão (é o coletor com
    ///     bicos e o corpo de borboleta). No carro de injeção de fábrica os carburadores não aparecem.
    ///   • Coletor de escape do aspirado × coletor da turbina. O coletor da turbina é o que tem
    ///     <see cref="PartData.spoolFlowMult"/> abaixo de 1 (faz a turbina encher antes); o do aspirado não mexe
    ///     na turbina. Com turbina, o coletor do aspirado não vai (o kit da turbina traz o coletor dele); sem
    ///     turbina, o coletor da turbina não faz nada.
    /// Ficam por ID (e não num campo de <see cref="PartData"/>) para não mexer no formato das peças.
    /// </summary>
    public static class InductionRules
    {
        /// <summary>A Conversão para Injeção do carro carburado (componente Admissão).</summary>
        public const string ConversionId = "conversao_injecao";

        /// <summary>Carburadores à venda para o carro carburado (componente Admissão), do menor ao maior.</summary>
        public static readonly string[] CarburetorIds = { "carburador_corpo_duplo", "carburador_trio_40", "carburador_quadrijet" };

        /// <summary>Admissões de injeção: já têm os bicos e a borboleta, então pedem o motor injetado.</summary>
        public static readonly string[] InjectionIntakeIds =
        {
            "admissao_borboleta_maior", "admissao_coletor_alta", "admissao_coletor_alta_borboleta", "admissao_itb"
        };

        /// <summary>Um dos carburadores à venda (não o original de fábrica).</summary>
        public static bool IsCarburetorUpgrade(PartData part)
        {
            return part != null && part.slot == PartSlot.Admissao && Array.IndexOf(CarburetorIds, part.id) >= 0;
        }

        public static bool IsConversion(PartData part)
        {
            return part != null && part.slot == PartSlot.Admissao && part.id == ConversionId;
        }

        /// <summary>Peça só do carro carburado: os carburadores e a conversão.</summary>
        public static bool IsCarburetedOnly(PartData part)
        {
            return IsCarburetorUpgrade(part) || IsConversion(part);
        }

        /// <summary>A admissão é de injeção (a conversão ou uma das admissões de injeção)?</summary>
        public static bool IsInjectionIntake(PartData part)
        {
            return IsConversion(part) ||
                   (part != null && part.slot == PartSlot.Admissao && Array.IndexOf(InjectionIntakeIds, part.id) >= 0);
        }

        /// <summary>
        /// A peça precisa de motor injetado: bicos (de qualquer vazão, sob medida também), injeção programável
        /// e as admissões de injeção. Módulo de corte (2-step) e controlador de pressão funcionam no carburado.
        /// </summary>
        public static bool NeedsInjection(PartData part)
        {
            if (part == null) return false;
            switch (part.slot)
            {
                case PartSlot.Bicos: return part.injectorLbPerHour > 0f;
                case PartSlot.Modulo: return part.isProgrammable;
                case PartSlot.Admissao: return !IsConversion(part) && IsInjectionIntake(part);
                default: return false;
            }
        }

        /// <summary>O motor fica injetado com esta admissão? (O carro de injeção de fábrica, sempre.)</summary>
        public static bool IsInjected(CarData car, PartData intake)
        {
            return car == null || !car.carbureted || IsInjectionIntake(intake);
        }

        /// <summary>
        /// O carburador que alimenta o motor: no carro carburado sem conversão, a peça da admissão (a original e o
        /// filtro esportivo usam o carburador de fábrica). Null no motor injetado.
        /// </summary>
        public static PartData ActiveCarburetor(CarData car, PartData intake)
        {
            return car != null && car.carbureted && intake != null && !IsInjectionIntake(intake) ? intake : null;
        }

        /// <summary>Coletor da turbina (faz a turbina encher antes)?</summary>
        public static bool IsTurboManifold(PartData part)
        {
            return part != null && part.slot == PartSlot.ColetorEscape && part.spoolFlowMult < 1f;
        }

        /// <summary>
        /// O coletor de escape trabalha neste motor? O original sempre; o do aspirado só sem turbina e o da
        /// turbina só com ela.
        /// </summary>
        public static bool ManifoldWorks(PartData part, bool hasTurbo)
        {
            return part == null || part.slot != PartSlot.ColetorEscape || part.tier == 0 || IsTurboManifold(part) == hasTurbo;
        }

        /// <summary>A loja oferece a peça para este carro? Carburadores e conversão, só no carro carburado.</summary>
        public static bool OfferedFor(PartData part, CarData car)
        {
            return !IsCarburetedOnly(part) || (car != null && car.carbureted);
        }
    }
}
