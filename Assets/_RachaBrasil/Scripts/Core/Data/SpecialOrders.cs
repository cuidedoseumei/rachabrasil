using System;
using System.Collections.Generic;
using System.Globalization;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>As medidas de uma peça sob medida, na ordem de <see cref="SpecialOrders.Measures"/>.</summary>
    [Serializable]
    public sealed class SpecialOrder
    {
        /// <summary>A peça do catálogo que serve de base (a última da categoria no material escolhido).</summary>
        public PartData basePart;
        public float[] values;

        /// <summary>Encomenda das versões antigas (ID "base~so:a:b"): continua valendo no save, mas não se encomenda mais.</summary>
        public bool legacy;
        public float legacyA;
        public float legacyB;

        public bool Billet
        {
            get { return basePart != null && basePart.isBillet; }
        }
    }

    /// <summary>Uma medida ajustável da encomenda.</summary>
    public sealed class SpecialOrderMeasure
    {
        /// <summary>Nome curto no ID ("stroke=6").</summary>
        public readonly string key;
        public readonly string label;
        public readonly float min;
        public readonly float max;
        public readonly float step;
        /// <summary>O valor de partida: o da peça base.</summary>
        public readonly float defaultValue;

        public SpecialOrderMeasure(string key, string label, float min, float max, float step, float defaultValue = 0f)
        {
            this.key = key;
            this.label = label;
            this.min = min;
            this.max = max;
            this.step = step;
            this.defaultValue = defaultValue;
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
    /// Special order: uma por componente, a última opção da lista. O jogador escolhe o material (forjado,
    /// ou billet onde existe), configura as medidas e paga <see cref="PriceMult"/> vezes a peça anterior
    /// (a melhor do catálogo naquele material); a peça sai na hora.
    ///
    ///   Pistões ...... taxa de compressão, sobremedida do diâmetro, altura do pino
    ///   Bielas ....... comprimento                         (forjada em H ou billet)
    ///   Virabrequim .. curso                               (forjado ou billet)
    ///   Bloco ........ altura do deck                      (competição ou billet)
    ///   Cabeçote ..... válvulas de admissão                (CNC ou billet)
    ///   Comando ...... duração e levante
    ///   Turbina ...... uma ou duas, rotor do compressor, carcaça fria, rotor da turbina, carcaça quente, eixo
    ///   Bicos ........ vazão e bicos por cilindro
    ///   Alívio ....... painel por painel: interior, capô, vidros, portas, teto, para-lamas e porta-malas
    ///
    /// Se a peça cabe com as outras (a biela não tem comprimento infinito) quem diz é a montagem do motor
    /// (<see cref="EngineAssembly"/>); a oficina simula antes de encomendar.
    ///
    /// A peça sob medida é uma cópia da base com os números ajustados, e o ID carrega as medidas
    /// ("virabrequim_billet~so:stroke=6"): o save, o estoque e o multiplayer guardam só o ID e
    /// <see cref="GameDatabase.GetPart"/> refaz a peça a partir dele.
    /// </summary>
    public static class SpecialOrders
    {
        /// <summary>A encomenda custa 40% a mais que a peça anterior da lista.</summary>
        public const float PriceMult = 1.4f;

        public const string IdMarker = "~so:";

        // ---- pistões
        public const float CompressionBoostTolerancePerPoint = 0.08f;
        /// <summary>Pistão mais baixo (pino mais alto) é mais leve: giro a mais por mm.</summary>
        public const float PinHeightRevPerMm = 40f;
        /// <summary>...e tem a coroa mais perto do pino: pressão segura a menos por mm.</summary>
        public const float PinHeightBoostPerMm = 0.03f;

        // ---- bloco sob medida: camisas e cárter usinados para o kit
        public const float BlockExtraOversizeMm = 1f;
        public const float BlockExtraStrokeGain = 0.04f;

        // ---- cabeçote: por mm de válvula
        public const float ValveAirflowPerMm = 0.015f;
        public const float ValveBandRpmPerMm = 150f;
        public const float ValveLowEndPerMm = 0.008f;

        // ---- comando: por grau de duração (a inclinação do catálogo) e por mm de levante
        public const float CamAirflowPerDeg = 0.0013f;
        public const float CamBandRpmPerDeg = 42f;
        public const float CamLowEndPerDeg = 0.006f;
        public const float CamAirflowPerLiftMm = 0.006f;

        // ---- turbina: os dois rotores, as duas carcaças e o eixo
        //   compressor (lado frio): o rotor diz quanto ar ela sopra e até que pressão; a carcaça fria
        //     maior solta mais ar em cima e demora um pouco mais para encher.
        //   turbina (lado quente): o rotor e a carcaça quente têm de dar conta de girar o compressor.
        //     Rotor pequeno ou carcaça apertada enchem cedo, mas seguram o escape e limitam a vazão;
        //     grandes soltam o motor em cima e enchem tarde.
        //   eixo: bucha, roletado ou roletado cerâmico (gira mais leve e aguenta mais rotação).
        /// <summary>cv na gasolina por mm² do rotor do compressor (0,25 × 78² ≈ 1500 cv, a .82 do catálogo).</summary>
        public const float TurboCvPerWheelMm2 = 0.25f;
        public const float TurboSpoolFlowPerCv = 9f;
        /// <summary>Vazão do lado quente por unidade de A/R da carcaça quente (em torno de 0,82).</summary>
        public const float TurboArFlowPerUnit = 0.42f;
        public const float TurboArSpoolPerUnit = 1.17f;
        public const float TurboReferenceAr = 0.82f;
        /// <summary>Vazão e enchimento por unidade de A/R da carcaça fria (em torno de 0,70).</summary>
        public const float TurboColdArFlowPerUnit = 0.30f;
        public const float TurboColdArSpoolPerUnit = 0.50f;
        public const float TurboReferenceColdAr = 0.70f;
        /// <summary>
        /// Rotor da turbina "casado": esta fração do rotor do compressor gira ele na carcaça quente de
        /// referência, sem sobrar nem faltar. Menor segura a vazão; maior enche mais tarde.
        /// </summary>
        public const float TurboMatchedTurbineOfCompressor = 0.95f;
        public const float TurboTurbineSpoolExponent = 0.6f;
        /// <summary>Rotor da turbina entre estas frações do compressor; fora disso a turbina não fecha.</summary>
        public const float TurboMinTurbineOfCompressor = 0.78f;
        public const float TurboMaxTurbineOfCompressor = 1.10f;
        /// <summary>A carcaça fria precisa de A/R mínimo para o rotor: 0,40 no de 44 mm, +0,005 por mm.</summary>
        public const float TurboMinColdArAt44 = 0.40f;
        public const float TurboMinColdArPerMm = 0.005f;
        public const float TurboMaxBoostCapBar = 6.5f;
        /// <summary>Pressão máxima pelo rotor do compressor: base + por mm (78 mm = 5,2 bar, a .82 do catálogo).</summary>
        public const float TurboBoostBaseBar = 0.6f;
        public const float TurboBoostBarPerWheelMm = 0.059f;

        /// <summary>O eixo da turbina.</summary>
        public const int ShaftBucha = 0, ShaftRoletado = 1, ShaftCeramico = 2;
        /// <summary>Por eixo (bucha, roletado, cerâmico): pressão máxima a mais, tempo de enchimento e desgaste.</summary>
        private static readonly float[] ShaftBoostBar = { -0.3f, 0f, 0.3f };
        private static readonly float[] ShaftSpoolMult = { 1.25f, 1f, 0.85f };
        private static readonly float[] ShaftWearMult = { 1.4f, 1f, 0.8f };

        // ---- alívio de peso por painel
        /// <summary>Um painel do alívio sob medida: quanto do peso de fábrica sai, onde e a que preço.</summary>
        public sealed class ReliefPanel
        {
            public readonly string key;
            public readonly string label;
            public readonly string detail;
            public readonly float fraction;
            public readonly float frontShare;
            public readonly float cgMm;
            public readonly int priceBRL;

            public ReliefPanel(string key, string label, string detail, float fraction, float frontShare, float cgMm, int priceBRL)
            {
                this.key = key;
                this.label = label;
                this.detail = detail;
                this.fraction = fraction;
                this.frontShare = frontShare;
                this.cgMm = cgMm;
                this.priceBRL = priceBRL;
            }
        }

        /// <summary>Os painéis, na ordem das medidas. Todos juntos = o estágio 3 do catálogo (−16,5%, 50% da frente, CG −26 mm).</summary>
        public static readonly ReliefPanel[] ReliefPanels =
        {
            new ReliefPanel("int", "Interior", "bancos, forros e carpete", 0.050f, 0.31f, -6f, 1500),
            new ReliefPanel("hood", "Capô", "fibra", 0.020f, 1.00f, -2f, 1800),
            new ReliefPanel("glass", "Vidros", "policarbonato", 0.025f, 0.50f, -6f, 2200),
            new ReliefPanel("doors", "Portas", "fibra, sem máquina de vidro", 0.030f, 0.50f, -4f, 3200),
            new ReliefPanel("roof", "Teto", "fibra", 0.015f, 0.50f, -5f, 2000),
            new ReliefPanel("fenders", "Para-lamas", "fibra", 0.015f, 0.80f, -1f, 1200),
            new ReliefPanel("trunk", "Porta-malas", "tampa de fibra", 0.010f, 0.00f, -2f, 600)
        };

        private static SpecialOrderMeasure[] ReliefMeasures()
        {
            var measures = new SpecialOrderMeasure[ReliefPanels.Length];
            for (int i = 0; i < ReliefPanels.Length; i++)
                measures[i] = new SpecialOrderMeasure(ReliefPanels[i].key, ReliefPanels[i].label, 0f, 1f, 1f, 1f);
            return measures;
        }

        private sealed class Spec
        {
            public readonly PartSlot slot;
            public readonly string forgedBaseId;
            public readonly string billetBaseId;
            public readonly SpecialOrderMeasure[] measures;

            public Spec(PartSlot slot, string forgedBaseId, string billetBaseId, params SpecialOrderMeasure[] measures)
            {
                this.slot = slot;
                this.forgedBaseId = forgedBaseId;
                this.billetBaseId = billetBaseId;
                this.measures = measures;
            }
        }

        private static readonly Spec[] Specs =
        {
            new Spec(PartSlot.Pistoes, "pistoes_forjados_pro", null,
                new SpecialOrderMeasure("cr", "Taxa de compressão", -3f, 5f, 0.5f),
                new SpecialOrderMeasure("bore", "Sobremedida do diâmetro", 0f, 5f, 0.25f),
                new SpecialOrderMeasure("pin", "Altura do pino ao topo", -10f, 4f, 0.5f)),
            new Spec(PartSlot.Bielas, "bielas_forjadas_h", "bielas_billet",
                new SpecialOrderMeasure("len", "Comprimento", -20f, 20f, 1f)),
            new Spec(PartSlot.Virabrequim, "virabrequim_forjado", "virabrequim_billet",
                new SpecialOrderMeasure("stroke", "Curso", -10f, 16f, 1f)),
            new Spec(PartSlot.Bloco, "bloco_competicao", "bloco_billet",
                new SpecialOrderMeasure("deck", "Altura do deck", 0f, 15f, 1f)),
            new Spec(PartSlot.Cabecote, "cabecote_cnc", "cabecote_billet",
                new SpecialOrderMeasure("valve", "Válvulas de admissão", 0f, 4f, 0.5f)),
            new Spec(PartSlot.Comando, "comando_310_roletado", null,
                new SpecialOrderMeasure("dur", "Duração", 250f, 340f, 2f, 310f),
                new SpecialOrderMeasure("lift", "Levante", 9f, 16f, 0.5f, 12f)),
            new Spec(PartSlot.Turbina, "biturbo_082_roletado", null,
                new SpecialOrderMeasure("count", "Turbinas", 1f, 2f, 1f, 2f),
                new SpecialOrderMeasure("wheel", "Rotor do compressor", 44f, 96f, 2f, 78f),
                new SpecialOrderMeasure("car", "Carcaça fria (A/R)", 0.40f, 1.00f, 0.05f, 0.70f),
                new SpecialOrderMeasure("twheel", "Rotor da turbina", 36f, 104f, 2f, 74f),
                new SpecialOrderMeasure("ar", "Carcaça quente (A/R)", 0.52f, 1.30f, 0.06f, 0.82f),
                new SpecialOrderMeasure("shaft", "Eixo", 0f, 2f, 1f, 1f)),
            new Spec(PartSlot.Bicos, "bicos_nitro", null,
                new SpecialOrderMeasure("lb", "Vazão de cada bico", 40f, 600f, 10f, 400f),
                new SpecialOrderMeasure("per", "Bicos por cilindro", 1f, 4f, 1f, 4f)),
            new Spec(PartSlot.Alivio, "alivio_estagio3", null, ReliefMeasures())
        };

        private static readonly SpecialOrderMeasure[] None = new SpecialOrderMeasure[0];

        private static Spec Find(PartSlot slot)
        {
            for (int i = 0; i < Specs.Length; i++)
                if (Specs[i].slot == slot) return Specs[i];
            return null;
        }

        /// <summary>A categoria tem encomenda sob medida?</summary>
        public static bool Allows(PartSlot slot)
        {
            return Find(slot) != null;
        }

        /// <summary>Dá para escolher billet na encomenda desta categoria?</summary>
        public static bool AllowsBillet(PartSlot slot)
        {
            Spec spec = Find(slot);
            return spec != null && spec.billetBaseId != null;
        }

        /// <summary>As medidas que dá para encomendar neste componente (vazio = não tem sob medida).</summary>
        public static SpecialOrderMeasure[] Measures(PartSlot slot)
        {
            Spec spec = Find(slot);
            return spec != null ? spec.measures : None;
        }

        /// <summary>ID da peça base: a última do catálogo no material (forjado ou billet).</summary>
        public static string BaseId(PartSlot slot, bool billet)
        {
            Spec spec = Find(slot);
            if (spec == null) return null;
            return billet && spec.billetBaseId != null ? spec.billetBaseId : spec.forgedBaseId;
        }

        /// <summary>As medidas de partida (as da peça base).</summary>
        public static float[] Defaults(PartSlot slot)
        {
            SpecialOrderMeasure[] measures = Measures(slot);
            var values = new float[measures.Length];
            for (int i = 0; i < measures.Length; i++) values[i] = measures[i].defaultValue;
            return values;
        }

        /// <summary>As medidas de partida com algumas trocadas pelo nome: Values(slot, "stroke", 6f).</summary>
        public static float[] Values(PartSlot slot, params object[] keyValues)
        {
            float[] values = Defaults(slot);
            SpecialOrderMeasure[] measures = Measures(slot);
            bool turbineGiven = false;
            for (int k = 0; k + 1 < keyValues.Length; k += 2)
            {
                string key = (string)keyValues[k];
                float value = Convert.ToSingle(keyValues[k + 1], CultureInfo.InvariantCulture);
                if (key == "twheel") turbineGiven = true;
                for (int i = 0; i < measures.Length; i++)
                    if (measures[i].key == key) values[i] = value;
            }

            // Turbina: sem o rotor da turbina, vem o casado com o compressor pedido.
            if (slot == PartSlot.Turbina && !turbineGiven)
            {
                int wheel = IndexOf(measures, "wheel"), turbine = IndexOf(measures, "twheel");
                if (wheel >= 0 && turbine >= 0) values[turbine] = MatchedTurbineWheelMm(values[wheel]);
            }

            return values;
        }

        private static int IndexOf(SpecialOrderMeasure[] measures, string key)
        {
            for (int i = 0; i < measures.Length; i++)
                if (measures[i].key == key) return i;
            return -1;
        }

        /// <summary>Preço da encomenda: a peça base + 40%.</summary>
        public static int PriceBRL(PartData basePart)
        {
            return Mathf.RoundToInt(basePart.basePriceBRL * PriceMult / 10f) * 10;
        }

        /// <summary>
        /// Preço com as medidas: no alívio, os painéis escolhidos + 40% (todos = o estágio 3 + 40%); nas outras,
        /// a peça base + 40%.
        /// </summary>
        public static int PriceBRL(PartData basePart, float[] values)
        {
            if (basePart.slot != PartSlot.Alivio) return PriceBRL(basePart);
            float sum = 0f;
            for (int i = 0; i < ReliefPanels.Length; i++)
                if (values != null && i < values.Length && values[i] > 0.5f) sum += ReliefPanels[i].priceBRL;
            return Mathf.RoundToInt(sum * PriceMult / 10f) * 10;
        }

        /// <summary>Medidas encaixadas nos passos e limites (faltando = as de partida).</summary>
        public static float[] Snap(PartSlot slot, float[] values)
        {
            SpecialOrderMeasure[] measures = Measures(slot);
            var snapped = new float[measures.Length];
            for (int i = 0; i < measures.Length; i++)
                snapped[i] = measures[i].Snap(values != null && i < values.Length ? values[i] : measures[i].defaultValue);
            return snapped;
        }

        // ------------------------------------------------------------------ ID

        public static string MakeId(PartData basePart, float[] values)
        {
            SpecialOrderMeasure[] measures = Measures(basePart.slot);
            float[] snapped = Snap(basePart.slot, values);
            var text = new System.Text.StringBuilder(basePart.id).Append(IdMarker);
            for (int i = 0; i < measures.Length; i++)
            {
                if (i > 0) text.Append(';');
                text.Append(measures[i].key).Append('=').Append(Number(snapped[i]));
            }

            return text.ToString();
        }

        /// <summary>Lê um ID de encomenda: o novo ("base~so:k=v;k=v") ou o antigo ("base~so:a:b").</summary>
        public static bool TryParseId(string id, out string baseId, out Dictionary<string, float> values,
            out float legacyA, out float legacyB, out bool legacy)
        {
            baseId = null;
            values = null;
            legacyA = legacyB = 0f;
            legacy = false;
            if (string.IsNullOrEmpty(id)) return false;
            int marker = id.IndexOf(IdMarker, StringComparison.Ordinal);
            if (marker <= 0) return false;
            string body = id.Substring(marker + IdMarker.Length);
            baseId = id.Substring(0, marker);

            if (body.IndexOf('=') < 0)
            {
                string[] parts = body.Split(':');
                legacy = parts.Length == 2 &&
                         float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out legacyA) &&
                         float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out legacyB);
                return legacy;
            }

            values = new Dictionary<string, float>();
            string[] pairs = body.Split(';');
            for (int i = 0; i < pairs.Length; i++)
            {
                int eq = pairs[i].IndexOf('=');
                float value;
                if (eq <= 0 || !float.TryParse(pairs[i].Substring(eq + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                    return false;
                values[pairs[i].Substring(0, eq)] = value;
            }

            return true;
        }

        /// <summary>As medidas de um ID novo, na ordem da categoria.</summary>
        public static float[] ValuesFrom(PartSlot slot, Dictionary<string, float> byKey)
        {
            SpecialOrderMeasure[] measures = Measures(slot);
            var values = new float[measures.Length];
            for (int i = 0; i < measures.Length; i++)
            {
                float value;
                if (byKey != null && byKey.TryGetValue(measures[i].key, out value)) values[i] = value;
                // Turbina encomendada antes de dar para escolher o rotor da turbina: vem o casado com o compressor.
                else if (slot == PartSlot.Turbina && measures[i].key == "twheel" && byKey != null && byKey.ContainsKey("wheel"))
                    values[i] = MatchedTurbineWheelMm(byKey["wheel"]);
                else values[i] = measures[i].defaultValue;
            }

            return values;
        }

        /// <summary>O rotor da turbina casado com este rotor de compressor (mm, no passo da medida).</summary>
        public static float MatchedTurbineWheelMm(float compressorWheelMm)
        {
            return 2f * Mathf.Round(TurboMatchedTurbineOfCompressor * compressorWheelMm * 0.5f);
        }

        /// <summary>A/R mínimo da carcaça fria para este rotor de compressor.</summary>
        public static float MinColdAr(float compressorWheelMm)
        {
            return TurboMinColdArAt44 + TurboMinColdArPerMm * Mathf.Max(0f, compressorWheelMm - 44f);
        }

        public static string ShaftName(int shaft)
        {
            switch (shaft)
            {
                case ShaftBucha: return "Bucha";
                case ShaftCeramico: return "Roletado cerâmico";
                default: return "Roletado";
            }
        }

        private static string Number(float value)
        {
            return value.ToString("0.###", CultureInfo.InvariantCulture);
        }

        // ------------------------------------------------------------ a peça

        /// <summary>A peça do catálogo serve de base para a encomenda (é a última da categoria no material)?</summary>
        public static bool IsBase(PartData part)
        {
            return part != null && !part.IsVariant && part.id == BaseId(part.slot, part.isBillet);
        }

        /// <summary>
        /// Faz a peça sob medida (uma nova instância a cada chamada: use
        /// <see cref="GameDatabase.GetSpecialOrder"/> para ter sempre a mesma).
        /// </summary>
        public static PartData Create(PartData basePart, float[] values)
        {
            if (!IsBase(basePart)) return null;
            float[] v = Snap(basePart.slot, values);

            PartData part = basePart.CreateCopy();
            part.id = MakeId(basePart, v);
            part.name = "Part_" + part.id;
            part.basePriceBRL = PriceBRL(basePart, v);
            part.specialOrder = new SpecialOrder { basePart = basePart, values = v };
            part.displayName = OrderName(basePart, v);

            switch (basePart.slot)
            {
                case PartSlot.Pistoes:
                {
                    part.compressionDelta = v[0];
                    part.boreOversizeMm = v[1];
                    part.compressionHeightDeltaMm = v[2];
                    float lowered = Mathf.Max(0f, -v[2]);
                    float tolerance = (1f - CompressionBoostTolerancePerPoint * v[0]) * (1f - PinHeightBoostPerMm * lowered);
                    part.boostToleranceMult = Mathf.Max(0.5f, basePart.boostToleranceMult * tolerance);
                    part.boostFloorBar = basePart.boostFloorBar * Mathf.Max(0f, tolerance);
                    part.revLimitBonusRpm = basePart.revLimitBonusRpm + PinHeightRevPerMm * lowered;
                    break;
                }
                case PartSlot.Bielas:
                    part.rodLengthDeltaMm = v[0];
                    break;
                case PartSlot.Virabrequim:
                    part.strokeDeltaMm = v[0];
                    break;
                case PartSlot.Bloco:
                    part.deckHeightDeltaMm = v[0];
                    part.maxBoreOversizeMm = basePart.maxBoreOversizeMm + BlockExtraOversizeMm;
                    part.maxStrokeGain = basePart.maxStrokeGain + BlockExtraStrokeGain;
                    break;
                case PartSlot.Cabecote:
                    part.valveSizeMm = basePart.valveSizeMm + v[0];
                    part.airflowMult = basePart.airflowMult * (1f + ValveAirflowPerMm * v[0]);
                    part.powerbandShiftRpm = basePart.powerbandShiftRpm + ValveBandRpmPerMm * v[0];
                    part.lowEndTorqueLoss = Mathf.Clamp(basePart.lowEndTorqueLoss + ValveLowEndPerMm * v[0], 0f, 0.4f);
                    break;
                case PartSlot.Comando:
                {
                    float deg = v[0] - basePart.camDurationDeg;
                    part.camDurationDeg = v[0];
                    part.camLiftMm = v[1];
                    part.airflowMult = Mathf.Max(1f, (basePart.airflowMult + CamAirflowPerDeg * deg) *
                                                     (1f + CamAirflowPerLiftMm * (v[1] - basePart.camLiftMm)));
                    part.powerbandShiftRpm = Mathf.Max(0f, basePart.powerbandShiftRpm + CamBandRpmPerDeg * deg);
                    part.lowEndTorqueLoss = Mathf.Clamp(basePart.lowEndTorqueLoss + CamLowEndPerDeg * deg, 0f, 0.4f);
                    break;
                }
                case PartSlot.Turbina:
                    ApplyTurbo(part, basePart, v);
                    break;
                case PartSlot.Bicos:
                    part.injectorLbPerHour = v[0];
                    part.injectorsPerCylinder = Mathf.RoundToInt(v[1]);
                    break;
                case PartSlot.Alivio:
                {
                    float fraction = 0f, front = 0f, cg = 0f;
                    for (int i = 0; i < ReliefPanels.Length && i < v.Length; i++)
                    {
                        if (v[i] < 0.5f) continue;
                        fraction += ReliefPanels[i].fraction;
                        front += ReliefPanels[i].fraction * ReliefPanels[i].frontShare;
                        cg += ReliefPanels[i].cgMm;
                    }

                    part.curbWeightDeltaFraction = -fraction;
                    part.weightFrontShare = fraction > 0f ? front / fraction : 0.5f;
                    part.cgHeightDeltaMm = cg;
                    break;
                }
            }

            part.description = "Feita sob medida: " + Summary(part, null) + ".";
            return part;
        }

        /// <summary>
        /// Os números da turbina sob medida a partir das medidas (turbinas, rotor do compressor, carcaça fria,
        /// rotor da turbina, carcaça quente, eixo). A vazão é a menor entre o lado frio e o quente.
        /// </summary>
        private static void ApplyTurbo(PartData part, PartData basePart, float[] v)
        {
            int count = Mathf.RoundToInt(v[0]);
            float wheel = v[1], cold = v[2], turbine = v[3], hot = v[4];
            int shaft = Mathf.Clamp(Mathf.RoundToInt(v[5]), ShaftBucha, ShaftCeramico);
            float matched = TurboMatchedTurbineOfCompressor * wheel;

            float wheelCv = TurboCvPerWheelMm2 * wheel * wheel;
            float compressorCv = wheelCv * (1f + TurboColdArFlowPerUnit * (cold - TurboReferenceColdAr));
            float turbineCv = TurboCvPerWheelMm2 * (turbine / TurboMatchedTurbineOfCompressor) *
                              (turbine / TurboMatchedTurbineOfCompressor) * (1f + TurboArFlowPerUnit * (hot - TurboReferenceAr));

            part.turboCount = count;
            part.turboAR = hot;
            part.turboColdAR = cold;
            part.turboCompressorWheelMm = wheel;
            part.turboTurbineWheelMm = turbine;
            part.turboShaft = shaft;
            part.turboFlowCapacityCv = count * Mathf.Min(compressorCv, turbineCv);
            part.turboFullSpoolFlow = count * wheelCv * TurboSpoolFlowPerCv *
                                      (1f + TurboArSpoolPerUnit * (hot - TurboReferenceAr)) *
                                      (1f + TurboColdArSpoolPerUnit * (cold - TurboReferenceColdAr)) *
                                      Mathf.Pow(turbine / matched, TurboTurbineSpoolExponent);
            part.turboMaxBoostBar = Mathf.Clamp(TurboBoostBaseBar + TurboBoostBarPerWheelMm * wheel + ShaftBoostBar[shaft], 2f,
                TurboMaxBoostCapBar);
            part.turboSpoolTimeSec = (0.25f + 0.0029f * (wheel + turbine / TurboMatchedTurbineOfCompressor)) * ShaftSpoolMult[shaft];
            part.baseWearPerRun = basePart.baseWearPerRun * ShaftWearMult[shaft];
            // Kit de cada turbina (turbina, coletor, downpipe, tubos): cresce com o rotor, ~22 kg num 70 mm.
            part.weightDeltaKg = Mathf.Round(count * (6f + 0.23f * wheel));
            part.weightAtEngine = true;
        }

        /// <summary>Vazão de um lado só da turbina sob medida (cv, todas as turbinas): o compressor ou a turbina.</summary>
        public static float TurboSideCv(PartData part, bool compressorSide)
        {
            if (part == null || part.turboCompressorWheelMm <= 0f) return part != null ? part.turboFlowCapacityCv : 0f;
            float wheel = part.turboCompressorWheelMm, turbine = part.turboTurbineWheelMm;
            float side = compressorSide
                ? TurboCvPerWheelMm2 * wheel * wheel * (1f + TurboColdArFlowPerUnit * (part.turboColdAR - TurboReferenceColdAr))
                : TurboCvPerWheelMm2 * (turbine / TurboMatchedTurbineOfCompressor) * (turbine / TurboMatchedTurbineOfCompressor) *
                  (1f + TurboArFlowPerUnit * (part.turboAR - TurboReferenceAr));
            return Mathf.Max(1, part.turboCount) * side;
        }

        private static string OrderName(PartData basePart, float[] v)
        {
            switch (basePart.slot)
            {
                case PartSlot.Pistoes: return "Pistões Forjados sob medida";
                case PartSlot.Comando: return "Comando Roletado sob medida";
                case PartSlot.Turbina: return Mathf.RoundToInt(v[0]) >= 2 ? "Biturbo sob medida" : "Turbina sob medida";
                case PartSlot.Bicos: return "Bicos sob medida";
                case PartSlot.Alivio: return "Alívio de Peso sob medida";
                default: return basePart.displayName + " sob medida";
            }
        }

        // ------------------------------------------------- encomendas antigas

        private const float LegacyPriceMult = 1.6f;
        private const float LegacyWheelFlowPerMm = 0.05f;
        private const float LegacyWheelBoostBarPerMm = 0.08f;
        private const float LegacyWheelSpoolFlowPerMm = 0.04f;
        private const float LegacyWheelSpoolTimePerMm = 0.03f;
        private const float LegacyArSpoolFlowPerStep = 0.07f;
        private const float LegacyArFlowPerStep = 0.025f;

        /// <summary>
        /// Refaz uma encomenda das versões antigas (ID "base~so:a:b", sobre qualquer peça do catálogo),
        /// para o save continuar abrindo. O virabrequim antigo vira um kit stroker (pistões compensados).
        /// </summary>
        public static PartData CreateLegacy(PartData basePart, float a, float b)
        {
            if (basePart == null || basePart.IsVariant || basePart.basePriceBRL <= 0) return null;
            PartData part = basePart.CreateCopy();
            part.id = basePart.id + IdMarker + Number(a) + ":" + Number(b);
            part.name = "Part_" + part.id;
            part.displayName = basePart.displayName + " sob medida";
            part.basePriceBRL = Mathf.RoundToInt(basePart.basePriceBRL * LegacyPriceMult / 10f) * 10;
            part.specialOrder = new SpecialOrder { basePart = basePart, legacy = true, legacyA = a, legacyB = b };

            switch (basePart.slot)
            {
                case PartSlot.Pistoes:
                    part.compressionDelta = a;
                    part.boreOversizeMm = b;
                    part.boostToleranceMult = Mathf.Max(0.5f, basePart.boostToleranceMult * (1f - CompressionBoostTolerancePerPoint * a));
                    break;
                case PartSlot.Virabrequim:
                    part.strokeDeltaMm = a;
                    part.strokerKit = true;
                    break;
                case PartSlot.Cabecote:
                    part.valveSizeMm = basePart.valveSizeMm + a;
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
                    if (basePart.isFactoryMatchedTurbo) return null;
                    part.turboFlowCapacityCv = basePart.turboFlowCapacityCv * (1f + LegacyWheelFlowPerMm * a) * (1f + LegacyArFlowPerStep * b);
                    part.turboMaxBoostBar = Mathf.Max(0.5f, basePart.turboMaxBoostBar + LegacyWheelBoostBarPerMm * a);
                    part.turboFullSpoolFlow = basePart.turboFullSpoolFlow * (1f + LegacyWheelSpoolFlowPerMm * a) * (1f + LegacyArSpoolFlowPerStep * b);
                    part.turboSpoolTimeSec = basePart.turboSpoolTimeSec * (1f + LegacyWheelSpoolTimePerMm * a);
                    break;
                case PartSlot.Bicos:
                    if (basePart.injectorLbPerHour <= 0f) return null;
                    part.injectorLbPerHour = Mathf.Max(20f, basePart.injectorLbPerHour + a);
                    break;
                default:
                    return null;
            }

            part.description = "Encomenda antiga, feita sob medida sobre " + basePart.displayName + ".";
            return part;
        }

        // --------------------------------------------------------------- texto

        /// <summary>
        /// O valor de uma medida, como a tela mostra. Com o carro, as medidas de motor aparecem em
        /// milímetros de verdade ("92,4 mm (+6)"); sem o carro, como diferença ("+6 mm").
        /// </summary>
        public static string ValueText(PartSlot slot, CarData car, int index, float value)
        {
            EngineSpec engine = car != null ? car.engine : null;
            float bore = engine != null ? EngineAssembly.StockBoreMm(engine) : 0f;
            float stroke = engine != null ? (engine.strokeMm > 0f ? engine.strokeMm : bore) : 0f;
            switch (slot)
            {
                case PartSlot.Pistoes:
                    if (index == 0)
                    {
                        string points = Mathf.Abs(value) < 0.01f ? "como a original" : Signed(value, 1);
                        if (engine == null) return points;
                        float cr = engine.compressionRatio > 1f ? engine.compressionRatio : EngineAssembly.DefaultCompressionRatio;
                        return Dec(cr + value, 1) + ":1 (" + points + ")";
                    }
                    if (index == 1)
                    {
                        if (value <= 0f) return "Sem sobremedida";
                        return engine != null ? Dec(bore + value, 2) + " mm (+" + Dec(value, 2) + ")" : "+" + Dec(value, 2) + " mm";
                    }
                    if (engine == null) return Signed(value, 1) + " mm";
                    return Dec(EngineAssembly.StockCompressionHeightOfBore * bore + value, 1) + " mm (" + Signed(value, 1) + ")";
                case PartSlot.Bielas:
                    if (engine == null) return Signed(value, 0) + " mm";
                    float rod = engine.rodLengthMm > 0f ? engine.rodLengthMm : 1.65f * stroke;
                    return Dec(rod + value, 1) + " mm (" + Signed(value, 0) + ")";
                case PartSlot.Virabrequim:
                    return engine != null ? Dec(stroke + value, 1) + " mm (" + Signed(value, 0) + ")" : Signed(value, 0) + " mm";
                case PartSlot.Bloco:
                    return value <= 0f ? "Original" : "+" + Dec(value, 0) + " mm";
                case PartSlot.Cabecote:
                    return value <= 0f ? "Como a base" : "+" + Dec(value, 1) + " mm";
                case PartSlot.Comando:
                    return index == 0 ? Dec(value, 0) + "°" : Dec(value, 1) + " mm";
                case PartSlot.Turbina:
                    switch (index)
                    {
                        case 0: return Mathf.RoundToInt(value) >= 2 ? "Duas (biturbo)" : "Uma";
                        case 1: return Dec(value, 0) + " mm (~" + Mathf.RoundToInt(TurboCvPerWheelMm2 * value * value / 10f) * 10 + " cv cada)";
                        case 3: return Dec(value, 0) + " mm";
                        case 5: return ShaftName(Mathf.RoundToInt(value));
                        default: return Dec(value, 2);
                    }
                case PartSlot.Bicos:
                    return index == 0 ? Dec(value, 0) + " lb/h" : Dec(value, 0);
                case PartSlot.Alivio:
                {
                    if (index < 0 || index >= ReliefPanels.Length) return Dec(value, 0);
                    ReliefPanel panel = ReliefPanels[index];
                    if (value < 0.5f) return "Original";
                    string kg = car != null
                        ? "−" + Mathf.RoundToInt(panel.fraction * car.chassis.curbWeightKg) + " kg"
                        : "−" + Dec(panel.fraction * 100f, 1) + "%";
                    return "Aliviar (" + kg + ")";
                }
                default:
                    return Dec(value, 1);
            }
        }

        /// <summary>Resumo das medidas ("Curso 92,4 mm (+6) · billet"). Vazio se não é sob medida.</summary>
        public static string Summary(PartData part, CarData car)
        {
            if (part == null || part.specialOrder == null) return "";
            SpecialOrder order = part.specialOrder;
            if (order.legacy) return "encomenda antiga sobre " + order.basePart.displayName;
            SpecialOrderMeasure[] measures = Measures(part.slot);
            string text = "";
            if (part.slot == PartSlot.Alivio)
            {
                for (int i = 0; i < ReliefPanels.Length && i < order.values.Length; i++)
                {
                    if (order.values[i] < 0.5f) continue;
                    text += (text.Length > 0 ? ", " : "") + ReliefPanels[i].label.ToLowerInvariant();
                }

                return text.Length > 0
                    ? char.ToUpperInvariant(text[0]) + text.Substring(1) + " (−" + Dec(-part.curbWeightDeltaFraction * 100f, 1) + "% do peso)"
                    : "Nenhum painel";
            }

            for (int i = 0; i < measures.Length && i < order.values.Length; i++)
            {
                if (text.Length > 0) text += " · ";
                text += measures[i].label.ToLowerInvariant() + " " + ValueText(part.slot, car, i, order.values[i]);
            }

            if (order.Billet) text += " · billet";
            if (text.Length > 0) text = char.ToUpperInvariant(text[0]) + text.Substring(1);
            return text;
        }

        public static string Dec(float value, int decimals)
        {
            return value.ToString("F" + decimals, CultureInfo.InvariantCulture).Replace('.', ',');
        }

        public static string Signed(float value, int decimals)
        {
            return (value >= 0f ? "+" : "−") + Dec(Mathf.Abs(value), decimals);
        }
    }
}
