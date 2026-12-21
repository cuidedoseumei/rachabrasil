using System;
using System.Collections.Generic;
using System.Globalization;
using RachaBrasil.Data;
using UnityEngine;

namespace RachaBrasil.Garage
{
    /// <summary>Um motivo de a montagem não fechar (ou um alerta), com um código estável para comparar.</summary>
    public sealed class AssemblyIssue
    {
        public readonly string code;
        public readonly string text;

        public AssemblyIssue(string code, string text)
        {
            this.code = code;
            this.text = text;
        }
    }

    /// <summary>
    /// A montagem do motor com as peças do carro: diâmetro, curso, biela, altura do pistão, deck, taxa de
    /// compressão real e cilindrada, e se as peças cabem juntas. É o que o mecânico mede na bancada antes
    /// de fechar o motor, e o que a encomenda sob medida simula antes de mandar fazer a peça.
    ///
    ///   Topo do pistão no PMS = curso/2 + biela + altura de compressão.  Deck = a mesma soma de fábrica
    ///   (pistão rente ao bloco) + o deck a mais do bloco.  Folga = deck − topo do pistão:
    ///   positiva = pistão no buraco (perde taxa); negativa = o pistão sai do bloco e bate no cabeçote.
    ///
    /// Por isso a biela não tem comprimento infinito: biela mais longa sobe o pistão (precisa de bloco mais
    /// alto ou pino mais alto), biela mais curta derruba a relação biela/curso (a saia bate no contrapeso).
    /// </summary>
    public sealed class EngineAssembly
    {
        // ------------------------------------------------------------- limites
        /// <summary>Quanto o pistão pode passar da face do bloco (mm): a espessura que a junta absorve.</summary>
        public const float MaxProtrusionMm = 0.5f;
        /// <summary>Relação biela/curso mínima: abaixo disto a saia do pistão bate no contrapeso.</summary>
        public const float MinRodRatio = 1.40f;
        /// <summary>Abaixo disto a montagem fecha, mas o pistão sofre (atrito na parede, desgaste).</summary>
        public const float LowRodRatio = 1.55f;
        /// <summary>Altura de compressão mínima, em fração do diâmetro: menos que isto o pino invade os anéis.</summary>
        public const float MinCompressionHeightOfBore = 0.24f;
        /// <summary>Altura de compressão de fábrica estimada, em fração do diâmetro.</summary>
        public const float StockCompressionHeightOfBore = 0.37f;
        /// <summary>Válvula de admissão de fábrica estimada, em fração do diâmetro.</summary>
        public const float StockIntakeValveOfBore = 0.44f;
        /// <summary>Válvula de admissão máxima, em fração do diâmetro: maior que isto bate na parede do cilindro.</summary>
        public const float MaxIntakeValveOfBore = 0.50f;
        /// <summary>Taxa de compressão máxima: o domo do pistão encosta nas válvulas.</summary>
        public const float MaxCompressionRatio = 15f;
        /// <summary>Pistão mais fundo que isto no bloco: o mecânico avisa (perde taxa e turbulência).</summary>
        public const float DeepPistonMm = 1.5f;

        public const float DefaultCompressionRatio = 9f;
        public const float DefaultCamLiftMm = 9.5f;
        public const float DefaultSpringMaxLiftMm = 12f;
        public const float DefaultMaxBoreOversizeMm = 1f;
        public const float DefaultMaxStrokeGain = 0.10f;

        // ---- efeitos que o dinamômetro sente
        /// <summary>Torque a mais por ponto de taxa sobre a de fábrica.</summary>
        public const float CompressionTorquePerPoint = 0.025f;
        /// <summary>Graus de detonação a mais por ponto de taxa.</summary>
        public const float CompressionKnockDegPerPoint = 1.5f;

        // --------------------------------------------------------------- medidas
        public int cylinders;
        public float stockBoreMm, boreMm;
        public float stockStrokeMm, strokeMm;
        public float stockRodMm, rodMm;
        public float stockCompressionHeightMm, compressionHeightMm;
        public float stockDeckMm, deckMm;
        /// <summary>Folga do pistão no PMS (mm): + = abaixo da face do bloco, − = saindo do bloco.</summary>
        public float pistonClearanceMm;
        public float stockCompressionRatio, compressionRatio;
        public float stockDisplacementCc, displacementCc;
        public float stockRodRatio, rodRatio;
        public float boreOversizeMm, maxBoreOversizeMm;
        public float strokeGain, maxStrokeGain;
        public float intakeValveMm, maxIntakeValveMm;
        public float camLiftMm, springMaxLiftMm;
        /// <summary>Turbina sob medida (0 = não é): rotores (mm), carcaça fria e eixo.</summary>
        public float turboCompressorWheelMm, turboTurbineWheelMm, turboColdAr;
        public int turboShaft = -1;
        /// <summary>Giro seguro da parte de baixo em relação ao de fábrica, pela aceleração do pistão (1 = igual).</summary>
        public float rodRevFactor = 1f;

        public readonly List<AssemblyIssue> problems = new List<AssemblyIssue>();
        public readonly List<AssemblyIssue> warnings = new List<AssemblyIssue>();

        /// <summary>Todas as peças cabem juntas.</summary>
        public bool Feasible
        {
            get { return problems.Count == 0; }
        }

        public float DisplacementMult
        {
            get { return stockDisplacementCc > 0f ? displacementCc / stockDisplacementCc : 1f; }
        }

        /// <summary>Pontos de taxa sobre a de fábrica (o que muda torque e detonação).</summary>
        public float CompressionDelta
        {
            get { return compressionRatio - stockCompressionRatio; }
        }

        // ================================================================= cálculo

        public static EngineAssembly Of(CarBuild build)
        {
            return Of(build.car.engine, build.GetPart);
        }

        /// <summary>A montagem com uma peça trocada (o carro não muda): a simulação da encomenda.</summary>
        public static EngineAssembly With(CarBuild build, PartData part)
        {
            if (part == null) return Of(build);
            return Of(build.car.engine, slot => slot == part.slot ? part : build.GetPart(slot));
        }

        public static EngineAssembly Of(EngineSpec engine, Func<PartSlot, PartData> getPart)
        {
            var a = new EngineAssembly();
            PartData pistons = getPart(PartSlot.Pistoes);
            PartData rods = getPart(PartSlot.Bielas);
            PartData crank = getPart(PartSlot.Virabrequim);
            PartData block = getPart(PartSlot.Bloco);
            PartData head = getPart(PartSlot.Cabecote);
            PartData cam = getPart(PartSlot.Comando);
            PartData springs = getPart(PartSlot.Molas);

            // ---- fábrica
            a.cylinders = engine != null ? Mathf.Max(1, engine.cylinders) : 4;
            a.stockBoreMm = StockBoreMm(engine);
            a.stockStrokeMm = engine != null && engine.strokeMm > 0f ? engine.strokeMm : a.stockBoreMm;
            a.stockRodMm = engine != null && engine.rodLengthMm > 0f ? engine.rodLengthMm : 1.65f * a.stockStrokeMm;
            a.stockCompressionRatio = engine != null && engine.compressionRatio > 1f ? engine.compressionRatio : DefaultCompressionRatio;
            a.stockCompressionHeightMm = StockCompressionHeightOfBore * a.stockBoreMm;
            a.stockDeckMm = a.stockStrokeMm * 0.5f + a.stockRodMm + a.stockCompressionHeightMm;
            a.stockRodRatio = a.stockRodMm / a.stockStrokeMm;
            float stockSwept = SweptCc(a.stockBoreMm, a.stockStrokeMm);
            float chamberCc = stockSwept / (a.stockCompressionRatio - 1f);
            a.stockDisplacementCc = stockSwept * a.cylinders;

            // ---- com as peças
            float strokeDelta = crank != null ? crank.strokeDeltaMm : 0f;
            a.boreOversizeMm = pistons != null ? pistons.boreOversizeMm : 0f;
            a.boreMm = a.stockBoreMm + a.boreOversizeMm;
            a.strokeMm = a.stockStrokeMm + strokeDelta;
            a.rodMm = a.stockRodMm + (rods != null ? rods.rodLengthDeltaMm : 0f);
            a.compressionHeightMm = a.stockCompressionHeightMm + (pistons != null ? pistons.compressionHeightDeltaMm : 0f);
            // O virabrequim antigo vinha em kit, com pistões de pino mais baixo para o curso maior.
            if (crank != null && crank.strokerKit) a.compressionHeightMm -= strokeDelta * 0.5f;
            a.deckMm = a.stockDeckMm + (block != null ? block.deckHeightDeltaMm : 0f);
            a.pistonClearanceMm = a.deckMm - (a.strokeMm * 0.5f + a.rodMm + a.compressionHeightMm);
            a.rodRatio = a.rodMm / Mathf.Max(1f, a.strokeMm);

            // Taxa: o domo do pistão é feito para dar a taxa pedida no motor de fábrica; o que muda em
            // volta dele (diâmetro, curso, folga no bloco) muda a taxa de verdade.
            float pistonTaxa = a.stockCompressionRatio + (pistons != null ? pistons.compressionDelta : 0f);
            float domeCc = chamberCc - stockSwept / Mathf.Max(1.5f, pistonTaxa - 1f);
            float swept = SweptCc(a.boreMm, a.strokeMm);
            float clearanceCc = Mathf.PI * 0.25f * a.boreMm * a.boreMm * a.pistonClearanceMm / 1000f;
            float closedCc = Mathf.Max(swept / 40f, chamberCc - domeCc + clearanceCc);
            a.compressionRatio = (swept + closedCc) / closedCc;
            a.displacementCc = swept * a.cylinders;

            // Giro seguro: a aceleração do pistão cresce com o raio da manivela e com biela curta,
            // a = ω² r (1 + r/L); para a mesma aceleração, ω cai com a raiz.
            float r0 = a.stockStrokeMm * 0.5f, r = a.strokeMm * 0.5f;
            float accel0 = r0 * (1f + r0 / a.stockRodMm);
            float accel = r * (1f + r / Mathf.Max(1f, a.rodMm));
            a.rodRevFactor = accel > 0f ? Mathf.Sqrt(accel0 / accel) : 1f;

            a.maxBoreOversizeMm = block != null && block.maxBoreOversizeMm > 0f ? block.maxBoreOversizeMm : DefaultMaxBoreOversizeMm;
            a.maxStrokeGain = block != null && block.maxStrokeGain > 0f ? block.maxStrokeGain : DefaultMaxStrokeGain;
            a.strokeGain = strokeDelta / a.stockStrokeMm;
            a.intakeValveMm = StockIntakeValveOfBore * a.stockBoreMm + (head != null ? head.valveSizeMm : 0f);
            a.maxIntakeValveMm = MaxIntakeValveOfBore * a.boreMm;
            a.camLiftMm = cam != null && cam.camLiftMm > 0f ? cam.camLiftMm : DefaultCamLiftMm;
            a.springMaxLiftMm = springs != null && springs.springMaxLiftMm > 0f ? springs.springMaxLiftMm : DefaultSpringMaxLiftMm;

            PartData turbo = getPart(PartSlot.Turbina);
            if (turbo != null && turbo.turboCompressorWheelMm > 0f)
            {
                a.turboCompressorWheelMm = turbo.turboCompressorWheelMm;
                a.turboTurbineWheelMm = turbo.turboTurbineWheelMm;
                a.turboColdAr = turbo.turboColdAR;
                a.turboShaft = turbo.turboShaft;
            }

            a.Check(block, crank);
            a.CheckTurbo();
            return a;
        }

        private void Check(PartData block, PartData crank)
        {
            if (pistonClearanceMm < -MaxProtrusionMm)
                problems.Add(new AssemblyIssue("deck",
                    "O pistão passa " + Mm(-pistonClearanceMm, 1) + " da face do bloco e bate no cabeçote. " +
                    "Use biela mais curta, pino mais alto no pistão, curso menor ou bloco com deck mais alto."));
            else if (pistonClearanceMm > DeepPistonMm)
                warnings.Add(new AssemblyIssue("fundo",
                    "Pistão " + Mm(pistonClearanceMm, 1) + " abaixo da face do bloco: perde taxa e turbulência."));

            if (rodRatio < MinRodRatio)
                problems.Add(new AssemblyIssue("rs",
                    "Biela curta demais para o curso (R/S " + Dec(rodRatio, 2) + ", mínimo " + Dec(MinRodRatio, 2) +
                    "): a saia do pistão bate no contrapeso do virabrequim."));
            else if (rodRatio < LowRodRatio && rodRatio < stockRodRatio - 0.01f)
                warnings.Add(new AssemblyIssue("rs-baixo",
                    "R/S " + Dec(rodRatio, 2) + ": o pistão força a parede do cilindro, mais atrito e desgaste."));

            float minHeight = MinCompressionHeightOfBore * boreMm;
            if (compressionHeightMm < minHeight - 0.01f)
                problems.Add(new AssemblyIssue("pino",
                    "Pino alto demais no pistão (" + Mm(compressionHeightMm, 1) + " do pino ao topo, mínimo " + Mm(minHeight, 1) +
                    "): o furo do pino invade a canaleta dos anéis."));

            if (boreOversizeMm > maxBoreOversizeMm + 0.001f)
                problems.Add(new AssemblyIssue("camisa",
                    "Pistões +" + Mm(boreOversizeMm, 2) + " não cabem: o " + Name(block, "bloco") + " aceita até +" +
                    Mm(maxBoreOversizeMm, 2) + " de sobremedida antes de a parede do cilindro ficar fina demais."));

            if (strokeGain > maxStrokeGain + 0.001f)
                problems.Add(new AssemblyIssue("curso",
                    "Curso de " + Mm(strokeMm, 1) + " (+" + Dec(strokeGain * 100f, 0) + "%): o contrapeso do virabrequim bate no " +
                    Name(block, "bloco") + ", que aceita até +" + Dec(maxStrokeGain * 100f, 0) + "% de curso."));

            if (intakeValveMm > maxIntakeValveMm + 0.001f)
                problems.Add(new AssemblyIssue("valvula",
                    "Válvula de " + Mm(intakeValveMm, 1) + " não cabe no cilindro de " + Mm(boreMm, 1) +
                    " (máximo " + Mm(maxIntakeValveMm, 1) + "): bate na parede. Aumente o diâmetro ou use válvula menor."));

            if (camLiftMm > springMaxLiftMm + 0.001f)
                problems.Add(new AssemblyIssue("molas",
                    "Comando com " + Mm(camLiftMm, 1) + " de levante e molas que vão até " + Mm(springMaxLiftMm, 1) +
                    ": as espiras encostam e a mola quebra. Use molas de curso maior."));

            if (compressionRatio > MaxCompressionRatio)
                problems.Add(new AssemblyIssue("taxa",
                    "Taxa de " + Dec(compressionRatio, 1) + ":1 (máximo " + Dec(MaxCompressionRatio, 0) +
                    ":1): o domo do pistão encosta nas válvulas."));
        }

        /// <summary>
        /// A turbina sob medida tem de fechar: o rotor da turbina precisa dar conta de girar o do compressor
        /// (nem pequeno, nem grande demais para o eixo), e a carcaça fria precisa ter espaço para o rotor.
        /// </summary>
        private void CheckTurbo()
        {
            if (turboCompressorWheelMm <= 0f) return;
            float ratio = turboTurbineWheelMm / turboCompressorWheelMm;
            if (ratio < SpecialOrders.TurboMinTurbineOfCompressor - 0.001f)
                problems.Add(new AssemblyIssue("turbo-rotor",
                    "Rotor da turbina de " + Mm(turboTurbineWheelMm, 0) + " é pequeno demais para o compressor de " +
                    Mm(turboCompressorWheelMm, 0) + ": não tem força para girar a roda fria (mínimo " +
                    Mm(Mathf.Ceil(SpecialOrders.TurboMinTurbineOfCompressor * turboCompressorWheelMm), 0) + ")."));
            else if (ratio > SpecialOrders.TurboMaxTurbineOfCompressor + 0.001f)
                problems.Add(new AssemblyIssue("turbo-rotor",
                    "Rotor da turbina de " + Mm(turboTurbineWheelMm, 0) + " não cabe no mesmo eixo do compressor de " +
                    Mm(turboCompressorWheelMm, 0) + " (máximo " +
                    Mm(Mathf.Floor(SpecialOrders.TurboMaxTurbineOfCompressor * turboCompressorWheelMm), 0) + ")."));

            float minCold = SpecialOrders.MinColdAr(turboCompressorWheelMm);
            if (turboColdAr < minCold - 0.001f)
                problems.Add(new AssemblyIssue("turbo-carcaca",
                    "Carcaça fria A/R " + Dec(turboColdAr, 2) + " não comporta o rotor de " + Mm(turboCompressorWheelMm, 0) +
                    ": o compressor entra em surge (mínimo " + Dec(Mathf.Ceil(minCold * 20f) / 20f, 2) + ")."));

            if (turboShaft == SpecialOrders.ShaftBucha && turboCompressorWheelMm >= 70f)
                warnings.Add(new AssemblyIssue("turbo-bucha",
                    "Eixo de bucha com rotor de " + Mm(turboCompressorWheelMm, 0) + ": enche mais devagar e gasta mais rápido."));
        }

        /// <summary>Problemas desta montagem que a outra (a de antes) não tinha.</summary>
        public List<AssemblyIssue> NewProblems(EngineAssembly before)
        {
            var list = new List<AssemblyIssue>();
            for (int i = 0; i < problems.Count; i++)
            {
                bool had = false;
                if (before != null)
                    for (int j = 0; j < before.problems.Count && !had; j++)
                        had = before.problems[j].code == problems[i].code;
                if (!had) list.Add(problems[i]);
            }

            return list;
        }

        // ============================================================== ajudantes

        /// <summary>Diâmetro de fábrica (mm): o da ficha, ou de um motor "quadrado" com a cilindrada dela.</summary>
        public static float StockBoreMm(EngineSpec engine)
        {
            if (engine != null && engine.boreMm > 0f) return engine.boreMm;
            if (engine == null || engine.cylinders <= 0) return 80f;
            float cylinderMm3 = engine.displacementCc * 1000f / engine.cylinders;
            return Mathf.Pow(4f * cylinderMm3 / Mathf.PI, 1f / 3f);
        }

        /// <summary>Só o fator de giro (biela × curso), sem montar o resto: usado a cada ajuste do corte.</summary>
        public static float RevFactor(CarBuild build)
        {
            PartData crank = build.GetPart(PartSlot.Virabrequim);
            PartData rods = build.GetPart(PartSlot.Bielas);
            float strokeDelta = crank != null ? crank.strokeDeltaMm : 0f;
            float rodDelta = rods != null ? rods.rodLengthDeltaMm : 0f;
            if (strokeDelta == 0f && rodDelta == 0f) return 1f;
            EngineSpec engine = build.car.engine;
            float stroke0 = engine.strokeMm > 0f ? engine.strokeMm : StockBoreMm(engine);
            float rod0 = engine.rodLengthMm > 0f ? engine.rodLengthMm : 1.65f * stroke0;
            float r0 = stroke0 * 0.5f, r = (stroke0 + strokeDelta) * 0.5f;
            float accel0 = r0 * (1f + r0 / rod0);
            float accel = r * (1f + r / Mathf.Max(1f, rod0 + rodDelta));
            return accel > 0f ? Mathf.Sqrt(accel0 / accel) : 1f;
        }

        private static float SweptCc(float boreMm, float strokeMm)
        {
            return Mathf.PI * 0.25f * boreMm * boreMm * strokeMm / 1000f;
        }

        private static string Name(PartData part, string fallback)
        {
            return part != null ? part.displayName.ToLowerInvariant() : fallback;
        }

        public static string Dec(float value, int decimals)
        {
            return value.ToString("F" + decimals, CultureInfo.InvariantCulture).Replace('.', ',');
        }

        public static string Mm(float value, int decimals)
        {
            return Dec(value, decimals) + " mm";
        }
    }
}
