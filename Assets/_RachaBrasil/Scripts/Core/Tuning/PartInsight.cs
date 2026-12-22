using System.Collections.Generic;
using System.Globalization;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Tuning
{
    /// <summary>Um número da ficha técnica ("Curso" → "92,4 mm").</summary>
    public sealed class InsightFact
    {
        public readonly string label;
        public readonly string value;

        public InsightFact(string label, string value)
        {
            this.label = label;
            this.value = value;
        }
    }

    /// <summary>Quanto da peça o carro usa (1 = no limite). A tela desenha como barra.</summary>
    public sealed class InsightGauge
    {
        public readonly string label;
        public readonly string value;
        public readonly float usage;

        public InsightGauge(string label, string value, float usage)
        {
            this.label = label;
            this.value = value;
            this.usage = usage;
        }
    }

    /// <summary>O painel técnico de uma categoria de peça: a peça montada, a ficha dela e quanto o carro a usa.</summary>
    public sealed class PartInsightPanel
    {
        public PartSlot slot;
        public PartData part;
        public float condition = 1f;
        public readonly List<InsightFact> facts = new List<InsightFact>();
        public readonly List<InsightGauge> gauges = new List<InsightGauge>();
        /// <summary>O que o mecânico diz da montagem (problemas e alertas).</summary>
        public readonly List<string> notes = new List<string>();
    }

    /// <summary>
    /// O painel técnico que a oficina mostra ao entrar em cada categoria de peça: as medidas e números da
    /// peça montada no carro, e quanto dela o carro está usando (torque no miolo, pressão, bicos, câmbio...).
    /// </summary>
    public static class PartInsight
    {
        /// <summary>Vírgula decimal e ponto de milhar, sem depender das culturas do sistema (o WebGL só tem a invariante).</summary>
        private static readonly NumberFormatInfo PtBr = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = ".",
            NumberGroupSizes = new[] { 3 }
        };

        public static PartInsightPanel For(CarBuild build, PerformanceSummary summary, PartSlot slot)
        {
            var panel = new PartInsightPanel { slot = slot, part = build.GetPart(slot) };
            if (build.GetInstalled(slot) != null) panel.condition = build.GetCondition(slot);
            PartData part = panel.part;
            VehicleSpec s = summary.spec;
            EngineAssembly a = EngineAssembly.Of(build);
            EngineSpec engine = build.car.engine;

            switch (slot)
            {
                case PartSlot.Pistoes:
                    Fact(panel, "Diâmetro", Mm(a.boreMm, 1) + (a.boreOversizeMm > 0f ? " (+" + F(a.boreOversizeMm, 2) + ")" : ""));
                    Fact(panel, "Taxa de compressão", F(a.compressionRatio, 1) + ":1");
                    Fact(panel, "Pino ao topo", Mm(a.compressionHeightMm, 1));
                    Fact(panel, "Aguenta", TorqueHeld(build, part, a));
                    Fact(panel, "Giro extra", Rpm(part != null ? part.revLimitBonusRpm : 0f));
                    EngineLoad(panel, s, summary);
                    BoostLoad(panel, s);
                    AssemblyNotes(panel, a);
                    break;
                case PartSlot.Bielas:
                    Fact(panel, "Comprimento", Mm(a.rodMm, 1));
                    Fact(panel, "Relação biela/curso", F(a.rodRatio, 2));
                    Fact(panel, "Aguenta", TorqueHeld(build, part, a));
                    Fact(panel, "Giro extra", Rpm(part != null ? part.revLimitBonusRpm : 0f));
                    EngineLoad(panel, s, summary);
                    AssemblyNotes(panel, a);
                    break;
                case PartSlot.Virabrequim:
                    Fact(panel, "Curso", Mm(a.strokeMm, 1));
                    Fact(panel, "Cilindrada", F(a.displacementCc / 1000f, 2) + " L");
                    Fact(panel, "Giro seguro", Rpm(s.safeRpm));
                    Fact(panel, "Aguenta", TorqueHeld(build, part, a));
                    EngineLoad(panel, s, summary);
                    AssemblyNotes(panel, a);
                    break;
                case PartSlot.Bloco:
                    Fact(panel, "Pistão × face do bloco", ClearanceText(a.pistonClearanceMm));
                    Fact(panel, "Deck", part != null && part.deckHeightDeltaMm > 0f ? "+" + Mm(part.deckHeightDeltaMm, 0) : "Original");
                    Fact(panel, "Sobremedida máxima", "+" + Mm(a.maxBoreOversizeMm, 1));
                    Fact(panel, "Curso máximo", "+" + F(a.maxStrokeGain * 100f, 0) + "%");
                    Fact(panel, "Aguenta", TorqueHeld(build, part, a) + " · " + BoostHeld(build, part));
                    EngineLoad(panel, s, summary);
                    BoostLoad(panel, s);
                    AssemblyNotes(panel, a);
                    break;
                case PartSlot.Cabecote:
                    Fact(panel, "Válvula de admissão", Mm(a.intakeValveMm, 1) + " (máx. " + Mm(a.maxIntakeValveMm, 1) + ")");
                    Fact(panel, "Fluxo", Percent(part != null ? part.airflowMult : 1f));
                    Fact(panel, "Faixa de potência", SignedRpm(part != null ? part.powerbandShiftRpm : 0f));
                    Fact(panel, "Aguenta", BoostHeld(build, part));
                    BoostLoad(panel, s);
                    AssemblyNotes(panel, a);
                    break;
                case PartSlot.Comando:
                    Fact(panel, "Duração", part != null && part.camDurationDeg > 0f ? F(part.camDurationDeg, 0) + "°" : "De fábrica");
                    Fact(panel, "Levante", Mm(a.camLiftMm, 1) + " (molas até " + Mm(a.springMaxLiftMm, 1) + ")");
                    Fact(panel, "Fluxo", Percent(part != null ? part.airflowMult : 1f));
                    Fact(panel, "Faixa de potência", SignedRpm(part != null ? part.powerbandShiftRpm : 0f));
                    Fact(panel, "Perde em baixa", F((part != null ? part.lowEndTorqueLoss : 0f) * 100f, 0) + "%");
                    Fact(panel, "Pico de potência", Rpm(summary.dyno.peakPowerRpm));
                    AssemblyNotes(panel, a);
                    break;
                case PartSlot.Molas:
                    Fact(panel, "Levante máximo", Mm(a.springMaxLiftMm, 1));
                    Fact(panel, "Giro extra", Rpm(part != null ? part.revLimitBonusRpm : 0f));
                    Fact(panel, "Giro seguro", Rpm(s.safeRpm));
                    Fact(panel, "Corte", Rpm(s.revLimitRpm));
                    Gauge(panel, "Corte × giro seguro", Rpm(s.revLimitRpm) + " de " + Rpm(s.safeRpm), s.revLimitRpm / Mathf.Max(1f, s.safeRpm));
                    Gauge(panel, "Levante do comando", Mm(a.camLiftMm, 1) + " de " + Mm(a.springMaxLiftMm, 1), a.camLiftMm / a.springMaxLiftMm);
                    AssemblyNotes(panel, a);
                    break;
                case PartSlot.Junta:
                    Fact(panel, "Aguenta", BoostHeld(build, part));
                    Fact(panel, "Pressão segura do motor", Bar(s.safeBoostBar));
                    BoostLoad(panel, s);
                    break;
                case PartSlot.Modulo:
                    Fact(panel, "Tipo", part != null && part.isProgrammable ? "Programável" : "Original");
                    Fact(panel, "Mapas", part != null && part.isProgrammable ? (part.ecuTier >= 2 ? "Completos (tempo e marcha)" : "Básicos") : "Fechados");
                    Fact(panel, "Two-step", part != null && part.hasTwoStep ? "Sim" : (engine.hasFactoryLaunchControl ? "De fábrica" : "Não"));
                    Fact(panel, "Controle de pressão", part != null && part.hasBoostControl ? "Sim" : "Não");
                    FuelLoad(panel, build, s, true, true);
                    break;
                case PartSlot.Bicos:
                {
                    float injectorCv = CarPhysicsCalculator.InjectorFlowCv(build);
                    Fact(panel, "Bicos", part != null && part.injectorLbPerHour > 0f
                        ? Mathf.Max(1, part.injectorsPerCylinder) * engine.cylinders + " × " + F(part.injectorLbPerHour, 0) + " lb/h"
                        : "Originais");
                    Fact(panel, "Vazão", F0(injectorCv) + " cv na gasolina");
                    Fact(panel, "Combustível", FuelDatabase.Get(build.fuel).displayName + " (" + Times(s.fuelFlowFactor) + " a vazão)");
                    FuelLoad(panel, build, s, true, false);
                    break;
                }
                case PartSlot.Bomba:
                    Fact(panel, "Alimenta", F0(CarPhysicsCalculator.FuelPumpCapacityCv(build)) + " cv na gasolina");
                    Fact(panel, "Combustível", FuelDatabase.Get(build.fuel).displayName + " (" + Times(s.fuelFlowFactor) + " a vazão)");
                    FuelLoad(panel, build, s, false, true);
                    break;
                case PartSlot.Admissao:
                case PartSlot.ColetorEscape:
                case PartSlot.Escape:
                    Fact(panel, "Fluxo", Percent(part != null ? part.airflowMult : 1f));
                    Fact(panel, "Faixa de potência", SignedRpm(part != null ? part.powerbandShiftRpm : 0f));
                    if (slot != PartSlot.Admissao && s.hasTurbo)
                        Fact(panel, "Turbina enche com", Percent(part != null && part.spoolFlowMult > 0f ? part.spoolFlowMult : 1f) + " do fluxo");
                    Fact(panel, "Potência", F0(summary.dyno.peakPowerCv) + " cv a " + Rpm(summary.dyno.peakPowerRpm));
                    break;
                case PartSlot.Turbina:
                    if (part == null || !s.hasTurbo)
                    {
                        Fact(panel, "Motor", "Aspirado");
                        break;
                    }

                    Fact(panel, "Turbinas", part.turboCount >= 2 ? "Duas (biturbo)" : "Uma");
                    Fact(panel, "Vazão", F0(s.turboFlowCapCv) + " cv");
                    Fact(panel, "Pressão máxima", Bar(s.turboMaxBoostBar));
                    Fact(panel, "Pressão cheia a", Rpm(summary.dyno.fullBoostRpm));
                    if (part.turboCompressorWheelMm > 0f)
                    {
                        Fact(panel, "Rotores", F0(part.turboCompressorWheelMm) + " / " + F0(part.turboTurbineWheelMm) + " mm");
                        Fact(panel, "Carcaças (A/R)", F(part.turboColdAR, 2) + " fria / " + F(part.turboAR, 2) + " quente");
                        Fact(panel, "Eixo", SpecialOrders.ShaftName(part.turboShaft));
                    }
                    else if (part.turboAR > 0f) Fact(panel, "A/R", F(part.turboAR, 2));
                    Fact(panel, "Enche em", F(s.spoolTimeSec, 2) + " s");
                    Gauge(panel, "Vazão usada", F0(summary.dyno.peakPowerCv) + " de " + F0(s.turboFlowCapCv) + " cv",
                        summary.dyno.peakPowerCv / Mathf.Max(1f, s.turboFlowCapCv));
                    Gauge(panel, "Pressão da turbina", Bar(s.targetBoostBar) + " de " + Bar(s.turboMaxBoostBar),
                        s.targetBoostBar / Mathf.Max(0.1f, s.turboMaxBoostBar));
                    break;
                case PartSlot.Wastegate:
                    Fact(panel, "Segura a mais", Bar(part != null ? part.wastegateExtraBoostBar : 0f));
                    Fact(panel, "Enchimento", Percent(part != null && part.spoolTimeMult > 0f ? part.spoolTimeMult : 1f) + " do tempo");
                    if (s.hasTurbo)
                        Gauge(panel, "Pressão da turbina", Bar(s.targetBoostBar) + " de " + Bar(s.turboMaxBoostBar),
                            s.targetBoostBar / Mathf.Max(0.1f, s.turboMaxBoostBar));
                    break;
                case PartSlot.Intercooler:
                    Fact(panel, "Eficiência", F((part != null ? part.intercoolerEfficiency : 0f) * 100f, 0) + "%");
                    Fact(panel, "Detonação por bar", Percent(s.knockPerBarMult));
                    break;
                case PartSlot.Cambio:
                case PartSlot.Diferencial:
                {
                    float gearboxMult = CarPhysicsCalculator.GearboxCapacityMult(build, out PartSlot weakest);
                    Fact(panel, "Aguenta", Times(part != null ? part.gearboxCapacityMult : 1f) + " o original");
                    Fact(panel, "Conjunto aguenta", F0(build.car.gearbox.torqueCapacityKgfm * gearboxMult) + " kgfm (" +
                                                    weakest.ToLabel().ToLowerInvariant() + ")");
                    if (slot == PartSlot.Cambio)
                    {
                        Fact(panel, "Troca", F(s.shiftTimeSec, 2) + " s" + (s.powerShift ? " · engate rápido" : ""));
                        Fact(panel, "Relações", part != null && part.allowsCustomRatios ? "Livres" : "De fábrica");
                    }

                    Gauge(panel, "Carga na transmissão", F0(summary.breakdown.peakGearboxStress * 100f) + "% do que aguenta",
                        summary.breakdown.peakGearboxStress);
                    break;
                }
                case PartSlot.Embreagem:
                    Fact(panel, "Tipo", part != null && part.clutchSlipper ? "Deslizante (regulável)" : "Com pedal");
                    Fact(panel, "Segura", F0(s.clutchCapacityKgfm < 1e5f ? s.clutchCapacityKgfm : 0f) + " kgfm");
                    Fact(panel, "Aguenta calor", F0(s.clutchHeatHalfKj) + " kJ");
                    if (!s.clutchSlipper && s.clutchCapacityKgfm < 1e5f)
                        Gauge(panel, "Torque do motor", F0(summary.dyno.peakTorqueKgfm) + " de " + F0(s.clutchCapacityKgfm) + " kgfm",
                            summary.dyno.peakTorqueKgfm / Mathf.Max(1f, s.clutchCapacityKgfm));
                    break;
                case PartSlot.Suspensao:
                    Fact(panel, "Transferência de peso", F((part != null ? part.weightTransferControl : 0f) * 100f, 0) + "%");
                    Fact(panel, "Copia o piso", F((part != null ? part.bumpCompliance : 0.5f) * 100f, 0) + "%");
                    Fact(panel, "Wheelie bar", part != null && part.hasWheelieBar ? "Sim" : "Não");
                    Fact(panel, "Peso", F0(s.massKg) + " kg com o piloto");
                    break;
                case PartSlot.Pneus:
                    Fact(panel, "Tipo", s.tireType.ToLabel());
                    Fact(panel, "Largura", F0(s.tireWidthMm > 0f ? s.tireWidthMm : TireSizes.WidthMm(part, build.car)) + " mm");
                    Fact(panel, "Aderência", F(s.muPeak, 2));
                    Fact(panel, "Calibragem ideal", F0(part != null ? part.optimalPressurePsi : 0f) + " psi");
                    break;
                case PartSlot.Paraquedas:
                    Fact(panel, "Paraquedas", part != null ? "Abre sozinho na chegada" : "Sem paraquedas");
                    Fact(panel, "Velocidade final", F0(summary.predictedRun.trapSpeedKmh) + " km/h");
                    break;
                default:
                    LaterParts(panel, build, summary, slot);
                    break;
            }

            return panel;
        }

        /// <summary>Volante, polias, óleo, ignição, nitro, automático, cardã, rodas, chassi e carroceria.</summary>
        private static void LaterParts(PartInsightPanel panel, CarBuild build, PerformanceSummary summary, PartSlot slot)
        {
            PartData part = panel.part;
            VehicleSpec s = summary.spec;
            RunState st = summary.predictedRun != null ? summary.predictedRun.state : null;
            switch (slot)
            {
                case PartSlot.Volante:
                    Fact(panel, "Inércia", Percent(part != null && part.flywheelInertiaMult > 0f
                        ? 1f - PhysicsConstants.FlywheelInertiaShare * (1f - part.flywheelInertiaMult) : 1f) + " do motor girando");
                    Fact(panel, "Sobe giro", Times(s.freeRevRateMult) + " mais rápido");
                    Fact(panel, "Peso", SignedKg(part != null ? part.weightDeltaKg : 0f));
                    break;
                case PartSlot.Polias:
                    Fact(panel, "Acessórios", Percent(part != null && part.accessoryPowerMult > 0f ? part.accessoryPowerMult : 1f) +
                                              " de potência");
                    Fact(panel, "Peso", SignedKg(part != null ? part.weightDeltaKg : 0f));
                    Fact(panel, "Potência", F0(summary.dyno.peakPowerCv) + " cv a " + Rpm(summary.dyno.peakPowerRpm));
                    break;
                case PartSlot.Carter:
                    Fact(panel, "Tipo", part != null && part.drySump ? "Seco (tanque separado)" : "Úmido");
                    Fact(panel, "Óleo segura até", s.drySumpNoScavenge ? "Nada: falta a bomba de estágios" : F(s.oilControlG, 1) + " g");
                    if (st != null)
                        Gauge(panel, "Aceleração na largada", F(st.peakAccelG, 1) + " de " + F(s.oilControlG, 1) + " g",
                            Mathf.Max(0.01f, st.peakAccelG / Mathf.Max(0.1f, s.oilControlG)));
                    Fact(panel, "Chance de fundir", F(summary.breakdown.oilRisk * 100f, 1) + "% por puxada");
                    goto case PartSlot.BombaOleo;
                case PartSlot.BombaOleo:
                {
                    int stages = CarPhysicsCalculator.OilPumpStages(build);
                    Fact(panel, "Bomba", stages > 1 ? "Externa de " + stages + " estágios" : stages == 1 ? "De alto volume" : "Original, no motor");
                    Fact(panel, "Estágios de retorno", CarPhysicsCalculator.ScavengeStages(build).ToString());
                    Fact(panel, "Segura até", s.oilPumpMaxRpm >= 99999f ? "Qualquer giro" : Rpm(s.oilPumpMaxRpm));
                    PartData sump = build.GetPart(PartSlot.Carter);
                    float perStage = sump != null && sump.drySump
                        ? PhysicsConstants.OilVacuumPowerPerStageDry
                        : PhysicsConstants.OilVacuumPowerPerStageWet;
                    Fact(panel, "Vácuo no cárter", Percent(1f + perStage * Mathf.Min(4, CarPhysicsCalculator.ScavengeStages(build))) +
                                                   " de potência");
                    if (s.oilPumpMaxRpm < 99999f)
                        Gauge(panel, "Corte × bomba", Rpm(s.revLimitRpm) + " de " + Rpm(s.oilPumpMaxRpm),
                            s.revLimitRpm / Mathf.Max(1f, s.oilPumpMaxRpm));
                    break;
                }
                case PartSlot.Ignicao:
                {
                    float load = (s.hasTurbo ? s.targetBoostBar : 0f) + CarPhysicsCalculator.NitroLoadBar(s, s.nitroCv);
                    Fact(panel, "Acende até", Bar(s.ignitionMaxLoadBar) + " de carga");
                    Fact(panel, "Menos detonação", F(part != null ? part.ignitionKnockReliefDeg : 0f, 1) + "°");
                    Fact(panel, "Carga pedida", Bar(load) + (s.nitroCv > 0f ? " (com nitro)" : ""));
                    if (load > 0.01f)
                        Gauge(panel, "Carga × ignição", Bar(load) + " de " + Bar(s.ignitionMaxLoadBar),
                            load / Mathf.Max(0.1f, s.ignitionMaxLoadBar));
                    break;
                }
                case PartSlot.Nitro:
                    if (part == null || part.nitroShotCv <= 0f)
                    {
                        Fact(panel, "Nitro", "Sem kit");
                        Fact(panel, "Categorias", "Só Turbo A (DTA/TTA) e pistas No Prep");
                        break;
                    }

                    Fact(panel, "Kit", (part.nitroWet ? "Molhado" : "Seco") + " de " + F0(part.nitroShotCv) + " cv");
                    Fact(panel, "No acerto", F0(s.nitroCv) + " cv (" + F0(build.tune.nitroShotPct) + "%)");
                    Fact(panel, "Abre", "Depois de " + F(s.nitroDelaySec, 1) + " s, acima de " + Rpm(s.nitroMinRpm));
                    Fact(panel, "Recarga", "R$ " + F0(part.nitroRefillBRL * build.tune.nitroShotPct / 100f) + " por puxada");
                    if (st != null) Fact(panel, "Aberto na puxada", F(st.nitroTime, 1) + " s");
                    Fact(panel, "Categorias", "Só Turbo A (DTA/TTA) e pistas No Prep");
                    break;
                case PartSlot.AguaMetanol:
                    Fact(panel, "Injeção", part != null && part.waterMethKnockRelief > 0f ? "Água-metanol" : "Sem injeção");
                    Fact(panel, "Menos detonação", F((part != null ? part.waterMethKnockRelief : 0f) *
                                                      CarPhysicsCalculator.WaterMethFuelScale(build.fuel) * 100f, 0) +
                                                    "% (" + FuelDatabase.Get(build.fuel).displayName + ")");
                    Fact(panel, "Esfria o ar", F((part != null ? part.waterMethCooling : 0f) *
                                                 CarPhysicsCalculator.WaterMethFuelScale(build.fuel) * 100f, 0) + "%");
                    Fact(panel, "Detonação por bar", Percent(s.knockPerBarMult));
                    break;
                case PartSlot.BlowOff:
                    Fact(panel, "Válvula", part != null && part.blowOffRetention > 0f ? part.displayName : "Sem válvula");
                    Fact(panel, "Turbina na troca", s.hasTurbo ? F0(s.blowOffRetention * 100f) + "% cheia" : "Motor aspirado");
                    if (s.powerShift) Fact(panel, "Engate rápido", "Não tira o pé: a válvula quase não trabalha");
                    break;
                case PartSlot.Conversor:
                    if (!s.isAutomatic)
                    {
                        Fact(panel, "Conversor", "Só funciona com câmbio automático");
                        break;
                    }

                    Fact(panel, "Estol nominal", Rpm(part != null ? part.converterStallRpm : 0f));
                    Fact(panel, "Estol neste motor", Rpm(s.converterStallRpm));
                    Fact(panel, "Multiplica", F(s.converterStallRatio, 1) + "× o torque no estol");
                    Fact(panel, "Largada", st != null ? Rpm(summary.predictedRun.launchRpm) : "-");
                    break;
                case PartSlot.Cardan:
                {
                    float gearboxMult = CarPhysicsCalculator.GearboxCapacityMult(build, out PartSlot weakest);
                    Fact(panel, "Aguenta", Times(part != null ? part.gearboxCapacityMult : 1f) + " o original");
                    Fact(panel, "Conjunto aguenta", F0(build.car.gearbox.torqueCapacityKgfm * gearboxMult) + " kgfm (" +
                                                    weakest.ToLabel().ToLowerInvariant() + ")");
                    Fact(panel, "Inércia", Percent(part != null && part.rotatingInertiaMult > 0f ? part.rotatingInertiaMult : 1f));
                    if (s.drivetrain == DrivetrainType.FWD) Fact(panel, "Tração dianteira", "Não tem cardã");
                    else
                        Gauge(panel, "Carga na transmissão", F0(summary.breakdown.peakGearboxStress * 100f) + "% do que aguenta",
                            Mathf.Max(0.01f, summary.breakdown.peakGearboxStress));
                    break;
                }
                case PartSlot.Rodas:
                    Fact(panel, "Inércia", Percent(part != null && part.rotatingInertiaMult > 0f ? part.rotatingInertiaMult : 1f));
                    Fact(panel, "Peso", SignedKg(part != null ? part.weightDeltaKg : 0f));
                    Fact(panel, "Beadlock", part != null && part.beadlock ? "Sim: roda mais vazio sem o pneu girar no aro" : "Não");
                    break;
                case PartSlot.PneusDianteiros:
                    Fact(panel, "Pneus da frente", part != null ? part.displayName : "Originais");
                    Fact(panel, "Rolamento", Percent(part != null && part.frontRollingMult > 0f ? part.frontRollingMult : 1f) +
                                             " na frente");
                    Fact(panel, "Peso", SignedKg(part != null ? part.weightDeltaKg : 0f));
                    break;
                case PartSlot.BarrasTracao:
                    Fact(panel, "Controle da transferência", "+" + F((part != null ? part.tractionControlBonus : 0f) * 100f, 0) + "%");
                    if (part != null && part.adjustableAntiSquat && s.drivetrain != DrivetrainType.FWD)
                    {
                        float ideal = CarPhysicsCalculator.IdealAntiSquatPct(s.trackGrip, s.trackBumpiness);
                        Fact(panel, "Anti-squat", F0(build.tune.antiSquatPct) + "% (ideal nesta pista: " + F0(ideal) + "%)");
                    }
                    Fact(panel, "Peso", SignedKg(part != null ? part.weightDeltaKg : 0f));
                    break;
                case PartSlot.Amortecedores:
                    Fact(panel, "Controle da transferência", "+" + F((part != null ? part.tractionControlBonus : 0f) * 100f, 0) + "%");
                    Fact(panel, "Copia o piso", "+" + F((part != null ? part.bumpCompliance : 0f) * 100f, 0) + "%");
                    Fact(panel, "Regulagem", part != null && part.adjustableDampers
                        ? "Frente " + F0(build.tune.damperFront * 100f) + "% · traseira " + F0(build.tune.damperRear * 100f) + "%"
                        : "Fixa");
                    break;
                case PartSlot.Gaiola:
                {
                    Fact(panel, "Gaiola", CategoryRules.CageLevelName(s.cageLevel));
                    Fact(panel, "Rigidez", F((part != null ? part.chassisStiffness : 0f) * 100f, 0) + "%");
                    Fact(panel, "Tração perdida na torção", F(s.chassisFlexLoss * 100f, 1) + "%");
                    Fact(panel, "Peso", SignedKg(part != null ? part.weightDeltaKg : 0f));
                    RaceDistance d = summary.predictedRun != null ? summary.predictedRun.distance : RaceDistance.M402;
                    float et = summary.predictedRun != null && summary.predictedRun.finished ? summary.predictedRun.elapsedTime : 0f;
                    int required = CategoryRules.RequiredCageLevel(et, d);
                    Fact(panel, "Exigida na pista oficial", required > 0
                        ? CategoryRules.CageLevelName(required) + " (" + F(et, 2) + " s)"
                        : "Nenhuma neste tempo");
                    break;
                }
                case PartSlot.Alivio:
                case PartSlot.Lastro:
                {
                    RaceCategory category = CategoryRules.Classify(build);
                    float minKg = CategoryRules.MinWeightKg(build, category);
                    Fact(panel, slot == PartSlot.Alivio ? "Alívio" : "Lastro", part != null ? part.displayName : "Nenhum");
                    Fact(panel, "Peso", F0(build.WeightKg) + " kg sem piloto (fábrica " + F0(build.car.chassis.curbWeightKg) + " kg)");
                    Fact(panel, "Na frente", F0(s.frontWeightFraction * 100f) + "% com o piloto");
                    Fact(panel, "Mínimo da " + category, minKg > 0f ? F0(minKg) + " kg" : "Sem mínimo");
                    if (minKg > 0f)
                        Gauge(panel, "Folga até o mínimo", F0(build.WeightKg - minKg) + " kg",
                            Mathf.Max(0.01f, minKg / Mathf.Max(1f, build.WeightKg)));
                    break;
                }
            }
        }

        // ------------------------------------------------------------ medidores

        private static void EngineLoad(PartInsightPanel panel, VehicleSpec s, PerformanceSummary summary)
        {
            Gauge(panel, "Torque no miolo", F0(summary.dyno.peakTorqueKgfm) + " de " + F0(s.engineTorqueCapacityKgfm) + " kgfm",
                summary.dyno.peakTorqueKgfm / Mathf.Max(1f, s.engineTorqueCapacityKgfm));
        }

        private static void BoostLoad(PartInsightPanel panel, VehicleSpec s)
        {
            if (!s.hasTurbo && s.nitroCv <= 0f) return;
            // O nitro aberto conta como pressão: a dose entra em "bar equivalentes" por cima da turbina.
            float load = CarPhysicsCalculator.TargetLoadBar(s);
            Gauge(panel, s.nitroCv > 0f ? (s.hasTurbo ? "Pressão no motor com o nitro" : "Nitro como pressão no motor") : "Pressão no motor",
                Bar(load) + " de " + Bar(s.safeBoostBar) + " seguros", load / Mathf.Max(0.1f, s.safeBoostBar));
        }

        /// <summary>Quanto dos bicos e da bomba o motor pede na pior rotação, com a pressão do mapa.</summary>
        private static void FuelLoad(PartInsightPanel panel, CarBuild build, VehicleSpec s, bool injectors, bool pump)
        {
            float demandCv = FuelDemandCv(s);
            if (injectors)
            {
                float cap = CarPhysicsCalculator.InjectorFlowCv(build);
                Gauge(panel, "Uso dos bicos", F0(demandCv) + " de " + F0(cap) + " cv", demandCv / Mathf.Max(1f, cap));
            }

            if (pump)
            {
                float cap = CarPhysicsCalculator.FuelPumpCapacityCv(build);
                Gauge(panel, "Uso da bomba", F0(demandCv) + " de " + F0(cap) + " cv", demandCv / Mathf.Max(1f, cap));
            }
        }

        /// <summary>
        /// Combustível que o motor pede na pior rotação, com a pressão do mapa, em cv na gasolina (o que bicos
        /// e bomba têm de entregar).
        /// </summary>
        public static float FuelDemandCv(VehicleSpec s)
        {
            float duty = 0f;
            for (float rpm = s.peakTorqueRpm; rpm <= s.revLimitRpm; rpm += 250f)
                duty = Mathf.Max(duty, CarPhysicsCalculator.ReadEcu(s, rpm, CarPhysicsCalculator.SteadyBoostBar(s, rpm, 1f)).injectorDuty);
            return duty * s.fuelFlowCapCv;
        }

        private static void AssemblyNotes(PartInsightPanel panel, EngineAssembly a)
        {
            for (int i = 0; i < a.problems.Count; i++) panel.notes.Add(a.problems[i].text);
            for (int i = 0; i < a.warnings.Count; i++) panel.notes.Add(a.warnings[i].text);
        }

        // ------------------------------------------------------------- texto

        private static void Fact(PartInsightPanel panel, string label, string value)
        {
            panel.facts.Add(new InsightFact(label, value));
        }

        private static void Gauge(PartInsightPanel panel, string label, string value, float usage)
        {
            panel.gauges.Add(new InsightGauge(label, value, Mathf.Max(0f, usage)));
        }

        public static string ClearanceText(float clearanceMm)
        {
            if (Mathf.Abs(clearanceMm) < 0.05f) return "Rente";
            return clearanceMm > 0f ? Mm(clearanceMm, 1) + " abaixo" : Mm(-clearanceMm, 1) + " acima";
        }

        private static string F(float value, int decimals)
        {
            return value.ToString("F" + decimals, PtBr);
        }

        private static string F0(float value)
        {
            return Mathf.RoundToInt(value).ToString("N0", PtBr);
        }

        private static string Mm(float value, int decimals)
        {
            return F(value, decimals) + " mm";
        }

        private static string Rpm(float value)
        {
            return F0(value) + " rpm";
        }

        private static string SignedRpm(float value)
        {
            return Mathf.Abs(value) < 1f ? "De fábrica" : (value > 0f ? "+" : "−") + Rpm(Mathf.Abs(value));
        }

        private static string Bar(float value)
        {
            return F(value, 2) + " bar";
        }

        private static string SignedKg(float kg)
        {
            if (Mathf.Abs(kg) < 0.5f) return "De fábrica";
            return (kg > 0f ? "+" : "−") + F0(Mathf.Abs(kg)) + " kg";
        }

        private static string Times(float value)
        {
            return F(value, value < 10f ? 1 : 0) + "×";
        }

        /// <summary>Torque que esta peça aguenta neste motor, sem o desgaste.</summary>
        private static string TorqueHeld(CarBuild build, PartData part, EngineAssembly a)
        {
            return F(CarPhysicsCalculator.PartTorqueCapacityKgfm(build.car, part, a.displacementCc / 1000f), 0) + " kgfm";
        }

        /// <summary>Pressão que esta peça aguenta neste motor.</summary>
        private static string BoostHeld(CarBuild build, PartData part)
        {
            return Bar(CarPhysicsCalculator.PartSafeBoostBar(build.car, part));
        }

        private static string Percent(float mult)
        {
            float pct = (mult - 1f) * 100f;
            if (Mathf.Abs(pct) < 0.5f) return "De fábrica";
            return (pct > 0f ? "+" : "−") + F(Mathf.Abs(pct), 0) + "%";
        }
    }
}
