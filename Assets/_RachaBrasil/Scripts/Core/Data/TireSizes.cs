using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>
    /// Largura do pneu de arrancada (radial semi-slick e slick): o jogador escolhe a medida na compra,
    /// de 10 em 10 mm, da largura original do carro até a maior que cabe na caixa de roda. O pneu de
    /// rua não tem escolha: é o que veio no carro. Slick continua proibido nas categorias Radial.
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

        /// <summary>O pneu do catálogo aceita escolher a largura? (Radial e slick; o de rua, não.)</summary>
        public static bool Allows(PartData part)
        {
            return part != null && part.slot == PartSlot.Pneus && !part.IsVariant && part.basePriceBRL > 0 &&
                   part.tireType != TireType.Rua;
        }

        /// <summary>Largura do pneu neste carro (mm): a escolhida ou a padrão do catálogo.</summary>
        public static float WidthMm(PartData tire, CarData car)
        {
            if (car == null) return tire != null && tire.tireWidthMm > 0f ? tire.tireWidthMm : 0f;
            ChassisSpec chassis = car.chassis;
            if (tire != null && tire.tireWidthMm > 0f) return tire.tireWidthMm;
            float fraction = tire != null ? tire.widthFraction : 0f;
            return Mathf.Lerp(chassis.stockTireWidthMm, chassis.maxTireWidthMm, fraction);
        }

        /// <summary>Maior largura que cabe na caixa de roda deste carro (mm).</summary>
        public static float MaxFor(CarData car)
        {
            return car != null ? car.chassis.maxTireWidthMm : MaxWidthMm;
        }

        /// <summary>
        /// As medidas à venda para este carro, da mais estreita à mais larga: de 10 em 10 mm, da
        /// largura original até a maior que cabe.
        /// </summary>
        public static List<float> WidthsFor(CarData car)
        {
            var widths = new List<float>();
            if (car == null) return widths;
            float from = Snap(Mathf.Max(MinWidthMm, car.chassis.stockTireWidthMm), true);
            float to = Snap(Mathf.Min(MaxWidthMm, car.chassis.maxTireWidthMm), false);
            for (float w = from; w <= to + 0.01f; w += StepMm) widths.Add(w);
            if (widths.Count == 0) widths.Add(Snap(car.chassis.maxTireWidthMm, false));
            return widths;
        }

        /// <summary>A medida à venda mais perto desta largura, neste carro.</summary>
        public static float Nearest(CarData car, float widthMm)
        {
            List<float> widths = WidthsFor(car);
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
            if (tire.tireWidthMm > car.chassis.maxTireWidthMm + 0.5f)
            {
                reason = "Pneu de " + Number(tire.tireWidthMm) + " mm não cabe na caixa de roda: neste carro vai até " +
                         Number(car.chassis.maxTireWidthMm) + " mm.";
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
            part.displayName = basePart.displayName + " " + Number(widthMm) + " mm";
            part.tireWidthMm = widthMm;
            part.sizeBase = basePart;
            part.description = "Medida " + Number(widthMm) + " mm. " + basePart.description;
            return part;
        }

        private static string Number(float value)
        {
            return Mathf.Round(value).ToString("0", CultureInfo.InvariantCulture);
        }
    }
}
