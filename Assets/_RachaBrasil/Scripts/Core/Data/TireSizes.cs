using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>
    /// Largura do pneu comprado (esportivo de rua, semi-slick, drag radial e slicks): o jogador escolhe a medida na compra,
    /// de 10 em 10 mm, da largura original do carro até a maior que cabe na caixa de roda. O slick vai
    /// até 10 polegadas (<see cref="SlickMaxWidthMm"/>) em qualquer carro: a caixa de roda é trabalhada
    /// para ele, como nos carros de arrancada de verdade. O pneu de rua original não tem escolha: é o que veio
    /// no carro. Slick continua proibido na Turbo C e na Turbo B; a Turbo C só vai até 215 mm e a Turbo B até 275 mm.
    ///
    /// Como na peça sob medida (<see cref="SpecialOrders"/>), o pneu numa largura é uma cópia do pneu
    /// do catálogo e o ID carrega a medida ("pneu_slick~w:255"): o save e o estoque guardam só o ID e
    /// <see cref="GameDatabase.GetPart"/> refaz o pneu a partir dele. O preço é o mesmo do catálogo.
    ///
    /// Mais largo: mais área de contato e mais tração, mas mais resistência à rolagem e roda mais
    /// pesada para girar. Em carro de pouca potência, o pneu mais estreito pode andar mais.
    /// </summary>
    public static class TireSizes
    {
        public const string IdMarker = "~w:";

        /// <summary>Passo das medidas (mm). As medidas terminam em 5, como as de verdade (205, 215...).</summary>
        public const float StepMm = 10f;

        /// <summary>Menor e maior largura que existem à venda, em qualquer carro.</summary>
        public const float MinWidthMm = 145f;
        public const float MaxWidthMm = 365f;

        /// <summary>
        /// O slick vai até 10 polegadas (254 mm, a medida "…5" mais perto é 255) em qualquer carro, mesmo
        /// que não caiba na caixa de roda original. Carro com caixa maior continua indo até ela.
        /// </summary>
        public const float SlickMaxWidthMm = 255f;

        public const float MmPerInch = 25.4f;

        /// <summary>
        /// O pneu do catálogo aceita escolher a largura? Todos os que se compram (esportivo de rua, semi-slick,
        /// drag radial, slicks); o de rua original, não: é o que veio no carro.
        /// </summary>
        public static bool Allows(PartData part)
        {
            return part != null && part.slot == PartSlot.Pneus && !part.IsVariant && part.basePriceBRL > 0 &&
                   !part.usesCarStockCompound;
        }

        /// <summary>
        /// A largura (mm, arredondada) na fração <paramref name="fraction"/> entre a largura original do carro e a
        /// caixa de roda: a mesma em que vinham os pneus antigos "fino", "largo" e "estreito", para o save antigo
        /// abrir com o pneu na largura de antes (pode não ser uma das medidas "…5" da loja).
        /// </summary>
        public static float WidthAtFraction(CarData car, PartData tire, float fraction)
        {
            if (car == null) return 0f;
            return Mathf.Round(Mathf.Lerp(car.chassis.stockTireWidthMm, car.chassis.maxTireWidthMm, Mathf.Clamp01(fraction)));
        }

        /// <summary>Largura do pneu neste carro (mm): a escolhida ou a padrão do catálogo.</summary>
        public static float WidthMm(PartData tire, CarData car)
        {
            if (car == null) return tire != null && tire.tireWidthMm > 0f ? tire.tireWidthMm : 0f;
            ChassisSpec chassis = car.chassis;
            if (tire != null && tire.tireWidthMm > 0f) return tire.tireWidthMm;
            // O pneu do catálogo vem numa fração entre a largura original e a caixa de roda; o mais largo
            // (fração 1) vem no máximo dele, que no slick é 10 polegadas.
            float fraction = tire != null ? tire.widthFraction : 0f;
            if (fraction >= 0.999f) return MaxFor(car, tire);
            return Mathf.Lerp(chassis.stockTireWidthMm, chassis.maxTireWidthMm, fraction);
        }

        /// <summary>O pneu é slick (vai até 10 polegadas em qualquer carro)?</summary>
        public static bool IsSlick(PartData tire)
        {
            return tire != null && tire.tireType == TireType.Slick;
        }

        /// <summary>
        /// Maior largura deste pneu neste carro (mm): a da caixa de roda, ou 10 polegadas no slick se a
        /// caixa for menor.
        /// </summary>
        public static float MaxFor(CarData car, PartData tire = null)
        {
            float arch = car != null ? car.chassis.maxTireWidthMm : MaxWidthMm;
            return IsSlick(tire) ? Mathf.Max(arch, SlickMaxWidthMm) : arch;
        }

        /// <summary>
        /// As medidas à venda deste pneu para este carro, da mais estreita à mais larga: de 10 em 10 mm,
        /// da largura original até a maior (<see cref="MaxFor"/>).
        /// </summary>
        public static List<float> WidthsFor(CarData car, PartData tire = null)
        {
            var widths = new List<float>();
            if (car == null) return widths;
            float max = MaxFor(car, tire);
            float from = Snap(Mathf.Max(MinWidthMm, car.chassis.stockTireWidthMm), true);
            float to = Snap(Mathf.Min(MaxWidthMm, max), false);
            for (float w = from; w <= to + 0.01f; w += StepMm) widths.Add(w);
            if (widths.Count == 0) widths.Add(Snap(max, false));
            return widths;
        }

        /// <summary>A medida à venda deste pneu mais perto desta largura, neste carro.</summary>
        public static float Nearest(CarData car, float widthMm, PartData tire = null)
        {
            List<float> widths = WidthsFor(car, tire);
            float best = widths.Count > 0 ? widths[0] : widthMm;
            for (int i = 1; i < widths.Count; i++)
                if (Mathf.Abs(widths[i] - widthMm) < Mathf.Abs(best - widthMm)) best = widths[i];
            return best;
        }

        /// <summary>A medida "…5 mm" mais perto: para cima (<paramref name="up"/>) ou para baixo.</summary>
        private static float Snap(float widthMm, bool up)
        {
            float k = (widthMm - 5f) / StepMm;
            k = up ? Mathf.Ceil(k - 0.001f) : Mathf.Floor(k + 0.001f);
            return 5f + k * StepMm;
        }

        /// <summary>A largura cabe neste carro? Se não, <paramref name="reason"/> explica.</summary>
        public static bool Fits(PartData tire, CarData car, out string reason)
        {
            reason = null;
            if (tire == null || car == null || tire.tireWidthMm <= 0f) return true;
            float max = MaxFor(car, tire);
            if (tire.tireWidthMm > max + 0.5f)
            {
                reason = "Pneu de " + Number(tire.tireWidthMm) + " mm não cabe na caixa de roda: neste carro vai até " +
                         Number(max) + " mm.";
                return false;
            }

            return true;
        }

        // ------------------------------------------------------------------ ID

        public static string MakeId(PartData basePart, float widthMm)
        {
            return basePart.id + IdMarker + Number(Mathf.Round(widthMm));
        }

        public static bool TryParseId(string id, out string baseId, out float widthMm)
        {
            baseId = null;
            widthMm = 0f;
            if (string.IsNullOrEmpty(id)) return false;
            int marker = id.IndexOf(IdMarker, StringComparison.Ordinal);
            if (marker <= 0) return false;
            if (!float.TryParse(id.Substring(marker + IdMarker.Length), NumberStyles.Float, CultureInfo.InvariantCulture,
                    out widthMm))
                return false;
            baseId = id.Substring(0, marker);
            return true;
        }

        /// <summary>
        /// O pneu nesta largura (uma nova instância a cada chamada: use
        /// <see cref="GameDatabase.GetTireSize"/> para ter sempre a mesma).
        /// </summary>
        public static PartData Create(PartData basePart, float widthMm)
        {
            if (!Allows(basePart)) return null;
            widthMm = Mathf.Clamp(Mathf.Round(widthMm), MinWidthMm, MaxWidthMm);

            PartData part = basePart.CreateCopy();
            part.id = MakeId(basePart, widthMm);
            part.name = "Part_" + part.id;
            part.displayName = basePart.displayName + " " + Label(widthMm, basePart);
            part.tireWidthMm = widthMm;
            part.sizeBase = basePart;
            part.description = "Medida " + Label(widthMm, basePart) + ". " + basePart.description;
            return part;
        }

        /// <summary>A medida como a loja mostra: "225 mm", e no slick também em polegadas ("255 mm · 10\"").</summary>
        public static string Label(float widthMm, PartData tire)
        {
            string text = Number(widthMm) + " mm";
            if (!IsSlick(tire)) return text;
            float inches = widthMm / MmPerInch;
            return text + " · " + inches.ToString("0.#", CultureInfo.InvariantCulture).Replace('.', ',') + "\"";
        }

        private static string Number(float value)
        {
            return Mathf.Round(value).ToString("0", CultureInfo.InvariantCulture);
        }
    }
}
