using System;
using System.Globalization;
using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>As medidas de uma peça sob medida: dois números cujo sentido depende do componente.</summary>
    [Serializable]
    public sealed class SpecialOrder
    {
        public PartData basePart;
        public float a;
        public float b;
    }

    /// <summary>Uma medida ajustável da encomenda (valores relativos à peça base; 0 = igual à base).</summary>
    public sealed class SpecialOrderMeasure
    {
        public readonly string label;
        public readonly float min;
        public readonly float max;
        public readonly float step;

        public SpecialOrderMeasure(string label, float min, float max, float step)
        {
            this.label = label;
            this.min = min;
            this.max = max;
            this.step = step;
        }

        /// <summary>Encaixa o valor no passo e nos limites da medida.</summary>
        public float Snap(float value)
        {
            float snapped = min + Mathf.Round((value - min) / step) * step;
            snapped = Mathf.Clamp(snapped, min, max);
            return Mathf.Round(snapped * 1000f) / 1000f;
        }
    }

    /// <summary>
    /// Special order: a peça feita sob medida para o carro. O jogador escolhe a peça base no catálogo,
    /// ajusta as medidas e paga <see cref="PriceMult"/> vezes o preço; a peça sai na hora.
    ///
    ///   Pistões ...... taxa de compressão e sobremedida do diâmetro
    ///   Virabrequim .. curso (stroker: mais cilindrada, menos giro)
    ///   Cabeçote ..... válvulas maiores (fluxo)
    ///   Comando ...... duração
    ///   Turbina ...... roda do compressor e A/R da carcaça quente
    ///   Bicos ........ vazão
    ///
    /// A peça sob medida é uma cópia da base com os números ajustados, e o ID carrega as medidas
    /// ("comando_272~so:6:0"): o save, o estoque e o multiplayer guardam só o ID, como de costume, e
    /// <see cref="GameDatabase.GetPart"/> refaz a peça a partir dele.
    /// </summary>
    public static class SpecialOrders
    {
        /// <summary>Acréscimo da encomenda sob medida: +60% sobre a peça base.</summary>
        public const float PriceMult = 1.6f;

        public const string IdMarker = "~so:";

        // ---- pistões
        public const float CompressionTorquePerPoint = 0.025f;
        public const float CompressionKnockDegPerPoint = 1.5f;
        public const float CompressionBoostTolerancePerPoint = 0.08f;

        // ---- virabrequim: cada mm de curso a mais tira este giro seguro (pistão mais rápido)
        public const float StrokeRpmPerMm = 60f;

        // ---- cabeçote: por mm de válvula
        public const float ValveAirflowPerMm = 0.02f;
        public const float ValveBandRpmPerMm = 150f;
        public const float ValveLowEndPerMm = 0.008f;

        // ---- comando: por grau de duração (a mesma inclinação do catálogo entre 272° e 284°)
        public const float CamAirflowPerDeg = 0.0025f;
        public const float CamBandRpmPerDeg = 42f;
        public const float CamLowEndPerDeg = 0.006f;

        // ---- turbina: por mm de roda do compressor e por passo de A/R
        public const float WheelFlowPerMm = 0.05f;
        public const float WheelBoostBarPerMm = 0.08f;
        public const float WheelSpoolFlowPerMm = 0.04f;
        public const float WheelSpoolTimePerMm = 0.03f;
        public const float ArPerStep = 0.06f;
        public const float ArSpoolFlowPerStep = 0.07f;
        public const float ArFlowPerStep = 0.025f;

        private static readonly SpecialOrderMeasure[] PistonMeasures =
        {
            new SpecialOrderMeasure("Taxa de compressão", -2f, 1.5f, 0.5f),
            new SpecialOrderMeasure("Sobremedida do diâmetro", 0f, 1f, 0.25f)
        };

        private static readonly SpecialOrderMeasure[] CrankMeasures =
        {
            new SpecialOrderMeasure("Curso", -4f, 8f, 1f)
        };

        private static readonly SpecialOrderMeasure[] HeadMeasures =
        {
            new SpecialOrderMeasure("Válvulas maiores", 0f, 2f, 0.5f)
        };

        private static readonly SpecialOrderMeasure[] CamMeasures =
        {
            new SpecialOrderMeasure("Duração", -8f, 8f, 2f)
        };

        private static readonly SpecialOrderMeasure[] TurboMeasures =
        {
            new SpecialOrderMeasure("Roda do compressor", -3f, 3f, 1f),
            new SpecialOrderMeasure("A/R da carcaça quente", -2f, 2f, 1f)
        };

        private static readonly SpecialOrderMeasure[] InjectorMeasures =
        {
            new SpecialOrderMeasure("Vazão", -20f, 40f, 5f)
        };

        private static readonly SpecialOrderMeasure[] None = new SpecialOrderMeasure[0];

        /// <summary>As medidas que dá para encomendar neste componente (vazio = não tem sob medida).</summary>
        public static SpecialOrderMeasure[] Measures(PartSlot slot)
        {
            switch (slot)
            {
                case PartSlot.Pistoes: return PistonMeasures;
                case PartSlot.Virabrequim: return CrankMeasures;
                case PartSlot.Cabecote: return HeadMeasures;
                case PartSlot.Comando: return CamMeasures;
                case PartSlot.Turbina: return TurboMeasures;
                case PartSlot.Bicos: return InjectorMeasures;
                default: return None;
            }
        }

        /// <summary>A peça do catálogo pode ser a base de uma encomenda? (Peça original não.)</summary>
        public static bool Allows(PartData part)
        {
            if (part == null || part.IsSpecialOrder || part.basePriceBRL <= 0) return false;
            if (Measures(part.slot).Length == 0) return false;
            if (part.slot == PartSlot.Turbina) return !part.isFactoryMatchedTurbo;
            if (part.slot == PartSlot.Bicos) return part.injectorLbPerHour > 0f;
            return true;
        }

        /// <summary>Preço da encomenda: a peça base + 60%.</summary>
        public static int PriceBRL(PartData basePart)
        {
            return Mathf.RoundToInt(basePart.basePriceBRL * PriceMult / 10f) * 10;
        }

        // ------------------------------------------------------------------ ID

        public static string MakeId(PartData basePart, float a, float b)
        {
            SpecialOrderMeasure[] measures = Measures(basePart.slot);
            a = measures.Length > 0 ? measures[0].Snap(a) : 0f;
            b = measures.Length > 1 ? measures[1].Snap(b) : 0f;
            return basePart.id + IdMarker + Number(a) + ":" + Number(b);
        }

        public static bool TryParseId(string id, out string baseId, out float a, out float b)
        {
            baseId = null;
            a = b = 0f;
            if (string.IsNullOrEmpty(id)) return false;
            int marker = id.IndexOf(IdMarker, StringComparison.Ordinal);
            if (marker <= 0) return false;
            string[] values = id.Substring(marker + IdMarker.Length).Split(':');
            if (values.Length != 2 ||
                !float.TryParse(values[0], NumberStyles.Float, CultureInfo.InvariantCulture, out a) ||
                !float.TryParse(values[1], NumberStyles.Float, CultureInfo.InvariantCulture, out b))
                return false;
            baseId = id.Substring(0, marker);
            return true;
        }

        private static string Number(float value)
        {
            return value.ToString("0.###", CultureInfo.InvariantCulture);
        }

        // ------------------------------------------------------------ a peça

        /// <summary>
        /// Faz a peça sob medida (uma nova instância a cada chamada: use
        /// <see cref="GameDatabase.GetSpecialOrder"/> para ter sempre a mesma).
        /// </summary>
        public static PartData Create(PartData basePart, float a, float b)
        {
            if (!Allows(basePart)) return null;
            SpecialOrderMeasure[] measures = Measures(basePart.slot);
            a = measures.Length > 0 ? measures[0].Snap(a) : 0f;
            b = measures.Length > 1 ? measures[1].Snap(b) : 0f;

            PartData part = basePart.CreateCopy();
            part.id = MakeId(basePart, a, b);
            part.name = "Part_" + part.id;
            part.displayName = basePart.displayName + " sob medida";
            part.basePriceBRL = PriceBRL(basePart);
            part.specialOrder = new SpecialOrder { basePart = basePart, a = a, b = b };

            switch (basePart.slot)
            {
                case PartSlot.Pistoes:
                    part.compressionDelta = a;
                    part.boreOversizeMm = b;
                    part.boostToleranceMult = Mathf.Max(0.5f,
                        basePart.boostToleranceMult * (1f - CompressionBoostTolerancePerPoint * a));
                    break;
                case PartSlot.Virabrequim:
                    part.strokeDeltaMm = a;
                    break;
                case PartSlot.Cabecote:
                    part.airflowMult = basePart.airflowMult * (1f + ValveAirflowPerMm * a);
                    part.powerbandShiftRpm = basePart.powerbandShiftRpm + ValveBandRpmPerMm * a;
                    part.lowEndTorqueLoss = Mathf.Clamp(basePart.lowEndTorqueLoss + ValveLowEndPerMm * a, 0f, 0.4f);
                    break;
                case PartSlot.Comando:
                    part.camDurationDeg = basePart.camDurationDeg + a;
                    part.airflowMult = Mathf.Max(1f, basePart.airflowMult + CamAirflowPerDeg * a);
                    part.powerbandShiftRpm = Mathf.Max(0f, basePart.powerbandShiftRpm + CamBandRpmPerDeg * a);
                    part.lowEndTorqueLoss = Mathf.Clamp(basePart.lowEndTorqueLoss + CamLowEndPerDeg * a, 0f, 0.4f);
                    break;
                case PartSlot.Turbina:
                    part.turboFlowCapacityCv = basePart.turboFlowCapacityCv * (1f + WheelFlowPerMm * a) * (1f + ArFlowPerStep * b);
                    part.turboMaxBoostBar = Mathf.Max(0.5f, basePart.turboMaxBoostBar + WheelBoostBarPerMm * a);
                    part.turboFullSpoolFlow = basePart.turboFullSpoolFlow * (1f + WheelSpoolFlowPerMm * a) * (1f + ArSpoolFlowPerStep * b);
                    part.turboSpoolTimeSec = basePart.turboSpoolTimeSec * (1f + WheelSpoolTimePerMm * a);
                    break;
                case PartSlot.Bicos:
                    part.injectorLbPerHour = Mathf.Max(20f, basePart.injectorLbPerHour + a);
                    break;
            }

            part.description = "Feita sob medida: " + Summary(part, null) + ". Base: " + basePart.displayName + ".";
            return part;
        }

        // ------------------------------------------------------- cilindrada

        /// <summary>Diâmetro (= curso) estimado do motor, em mm: motor "quadrado" com a cilindrada da ficha.</summary>
        public static float EstimatedBoreMm(EngineSpec engine)
        {
            if (engine == null || engine.cylinders <= 0) return 80f;
            float cylinderMm3 = engine.displacementCc * 1000f / engine.cylinders;
            return Mathf.Pow(4f * cylinderMm3 / Mathf.PI, 1f / 3f);
        }

        /// <summary>Quanto a cilindrada cresce com a sobremedida dos pistões e o curso do virabrequim.</summary>
        public static float DisplacementMult(EngineSpec engine, PartData pistons, PartData crank)
        {
            float bore = EstimatedBoreMm(engine);
            float oversize = pistons != null ? pistons.boreOversizeMm : 0f;
            float stroke = crank != null ? crank.strokeDeltaMm : 0f;
            float boreRatio = (bore + oversize) / bore;
            return boreRatio * boreRatio * Mathf.Max(0.5f, (bore + stroke) / bore);
        }

        // --------------------------------------------------------------- texto

        /// <summary>O valor de uma medida, como a tela mostra ("272° → 278°", "+1,0 ponto").</summary>
        public static string ValueText(PartData basePart, CarData car, int index, float value)
        {
            EngineSpec engine = car != null ? car.engine : null;
            switch (basePart.slot)
            {
                case PartSlot.Pistoes:
                    if (index == 0)
                        return Mathf.Abs(value) < 0.01f ? "Original" : Signed(value, 1) + (Mathf.Abs(value) <= 1f ? " ponto" : " pontos");
                    return value <= 0f ? "Sem sobremedida" : "+" + Dec(value, 2) + " mm";
                case PartSlot.Virabrequim:
                    if (engine == null) return Signed(value, 0) + " mm";
                    float stroke = EstimatedBoreMm(engine);
                    return Dec(stroke, 1) + " → " + Dec(stroke + value, 1) + " mm";
                case PartSlot.Cabecote:
                    return value <= 0f ? "Como a base" : "+" + Dec(value, 1) + " mm";
                case PartSlot.Comando:
                    return Dec(basePart.camDurationDeg + value, 0) + "°";
                case PartSlot.Turbina:
                    if (index == 0) return Mathf.Abs(value) < 0.01f ? "Como a base" : Signed(value, 0) + " mm";
                    return Mathf.Abs(value) < 0.01f ? "Como a base" : "A/R " + Signed(value * ArPerStep, 2);
                case PartSlot.Bicos:
                    return Dec(basePart.injectorLbPerHour + value, 0) + " lb/h";
                default:
                    return Dec(value, 1);
            }
        }

        /// <summary>Resumo das medidas ("Taxa +1,0 · sobremedida +0,50 mm"). Vazio se não é sob medida.</summary>
        public static string Summary(PartData part, CarData car)
        {
            if (part == null || part.specialOrder == null) return "";
            PartData basePart = part.specialOrder.basePart;
            SpecialOrderMeasure[] measures = Measures(part.slot);
            string text = "";
            for (int i = 0; i < measures.Length; i++)
            {
                if (text.Length > 0) text += " · ";
                text += measures[i].label.ToLowerInvariant() + " " +
                        ValueText(basePart, car, i, i == 0 ? part.specialOrder.a : part.specialOrder.b);
            }

            if (text.Length > 0) text = char.ToUpperInvariant(text[0]) + text.Substring(1);
            return text;
        }

        private static string Dec(float value, int decimals)
        {
            return value.ToString("F" + decimals, CultureInfo.InvariantCulture).Replace('.', ',');
        }

        private static string Signed(float value, int decimals)
        {
            return (value >= 0f ? "+" : "−") + Dec(Mathf.Abs(value), decimals);
        }
    }
}
