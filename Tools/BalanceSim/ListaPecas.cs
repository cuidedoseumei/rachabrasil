using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Tuning;

namespace RachaBrasil.BalanceSim
{
    /// <summary>
    /// Todas as peças do catálogo, uma a uma, medidas como a oficina mostra (Preview): no carro original
    /// e no Turbo de Rua. Uso: dotnet run -- lista-pecas [carro] [saida.tsv]
    /// </summary>
    public static class ListaPecas
    {
        public static void Run(GameDatabase db, string[] args)
        {
            string carId = args.Length > 1 ? args[1] : "astrinha_gsi";
            string outPath = args.Length > 2 ? args[2] : "lista_pecas.tsv";
            CarData car = db.GetCar(carId);
            TrackData track = db.GetTrack("velopark");


            CarBuild na = CarBuild.CreateStock(car, db);
            CarBuild turbo = CarBuild.CreateStock(car, db);
            BuildPresets.Apply(db, turbo, CarPrep.TurboDeRua);
            BuildPresets.TuneForTrack(turbo, track, RaceDistance.M402);
            var naMgr = new TuningManager(db, na, null, track, RaceDistance.M402);
            var tMgr = new TuningManager(db, turbo, null, track, RaceDistance.M402);

            var sb = new StringBuilder();
            sb.AppendLine("base\t" + Describe(naMgr.Summary) + "\t" + Describe(tMgr.Summary) + "\t" + string.Join(",", Ids(turbo)));
            foreach (PartGroup group in (PartGroup[])Enum.GetValues(typeof(PartGroup)))
            {
                foreach (PartSlot slot in group.Slots())
                {
                    List<PartData> parts = db.GetParts(slot);
                    parts.Sort((a, b) => a.tier != b.tier ? a.tier.CompareTo(b.tier) : a.basePriceBRL.CompareTo(b.basePriceBRL));
                    foreach (PartData part in parts)
                    {
                        if (part.id.Contains("~") || !InductionRules.OfferedFor(part, car)) continue;
                        string a = Measure(naMgr, na, part);
                        string hold = Holds(db, car, part);
                        string t = Measure(tMgr, turbo, part);
                        int price = (int)Math.Round(part.basePriceBRL * car.partsCostMultiplier);
                        sb.AppendLine(group.ToLabel() + "\t" + slot.ToLabel() + "\t" + part.id + "\t" + part.DisplayNameFor(car) + "\t" +
                                      price + "\t" + (part.isBillet ? "billet" : "") + "\t" + a + "\t" + t + "\t" + hold);
                    }
                }
            }

            foreach (FuelType fuel in (FuelType[])Enum.GetValues(typeof(FuelType)))
            {
                string a = na.fuel == fuel ? "montada" : Delta(naMgr.Preview(fuel));
                string t = turbo.fuel == fuel ? "montada" : Delta(tMgr.Preview(fuel));
                sb.AppendLine("Combustível\tCombustível\t" + fuel + "\t" + fuel + "\t\t\t" + a + "\t" + t);
            }

            // Potencial de cada turbina: motor forte, metanol, pressão até onde a turbina ou o motor deixam.
            string[] strong = { "pistoes_forjados_pro", "bielas_billet", "virabrequim_billet", "bloco_billet", "junta_oring",
                "cabecote_billet", "comando_272", "molas_titanio", "modulo_ft600", "bicos_nitro", "bomba_mecanica_nitro",
                "intercooler_ar_agua", "wastegate_60", "coletor_turbo_tubular", "escape_3", "admissao_coletor_alta", "ignicao_capacitiva",
                "carter_seco_5", "cambio_forjado", "embreagem_multidisco" };
            foreach (PartData turbine in db.GetParts(PartSlot.Turbina))
            {
                if (turbine.tier == 0 || turbine.id.Contains("~")) continue;
                CarBuild b = CarBuild.CreateStock(car, db);
                // Carro carburado de fábrica: a injeção vem com a conversão.
                if (car.carbureted) b.Install(db.GetPart(InductionRules.ConversionId));
                foreach (string id in strong) { PartData p = db.GetPart(id); if (p == null || !b.Install(p)) Console.WriteLine("não montou " + id); }
                if (!b.Install(turbine)) { sb.AppendLine("Potencial\t" + turbine.displayName + "\tnão monta"); continue; }
                b.fuel = FuelType.Metanol;
                TuneLimits limits = TuningRules.GetLimits(b);
                b.tune.revLimitRpm = limits.revLimitMax;
                b.tune.boostBar = limits.boostMax;
                VehicleSpec s0 = CarPhysicsCalculator.BuildSpec(b, null);
                b.tune.boostBar = Math.Min(limits.boostMax, s0.safeBoostBar);
                TuningRules.ClampTune(b);
                VehicleSpec s1 = CarPhysicsCalculator.BuildSpec(b, null);
                DynoResult d = CarPhysicsCalculator.ComputeDyno(s1);
                sb.AppendLine("Potencial\t" + turbine.displayName + "\t" + F(b.tune.boostBar, 1) + " bar (turbina até " + F(limits.boostMax, 1) +
                              ", motor até " + F(s0.safeBoostBar, 1) + ")\t" + F(d.peakPowerCv, 0) + " cv @ " + F(s1.dynoPeakPowerRpm, 0) +
                              "\t" + F(d.peakTorqueKgfm, 1) + " kgfm (aguenta " + F(s1.engineTorqueCapacityKgfm, 0) + ")");
            }

            File.WriteAllText(outPath, sb.ToString());
            Console.WriteLine("ok " + outPath);
        }

        private static readonly PartSlot[] StrengthSlots =
            { PartSlot.Pistoes, PartSlot.Bielas, PartSlot.Virabrequim, PartSlot.Bloco, PartSlot.Junta, PartSlot.Molas, PartSlot.Cabecote };
        private static readonly string[] Strongest =
            { "pistoes_forjados_pro", "bielas_billet", "virabrequim_billet", "bloco_billet", "junta_oring", "molas_titanio", "cabecote_billet", "carter_seco_5" };

        /// <summary>Com o resto do motor no topo, o que o motor aguenta com esta peça (ela vira o elo mais fraco).</summary>
        private static string Holds(GameDatabase db, CarData car, PartData part)
        {
            if (Array.IndexOf(StrengthSlots, part.slot) < 0) return "";
            CarBuild b = CarBuild.CreateStock(car, db);
            foreach (string id in Strongest) { PartData p = db.GetPart(id); if (p != null) b.Install(p); }
            b.Install(part);
            VehicleSpec s = CarPhysicsCalculator.BuildSpec(b, null);
            return F(s.engineTorqueCapacityKgfm, 0) + " kgfm, " + F(s.safeBoostBar, 1) + " bar, " + F(s.safeRpm, 0) + " rpm";
        }

        private static IEnumerable<string> Ids(CarBuild b)
        {
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                PartData p = b.GetPart((PartSlot)i);
                if (p != null && p.tier > 0) yield return p.id;
            }
        }

        private static string Describe(PerformanceSummary s)
        {
            return F(s.dyno.peakPowerCv, 0) + " cv / " + F(s.dyno.peakTorqueKgfm, 1) + " kgfm / " +
                   (s.predictedRun.finished ? F(s.predictedRun.elapsedTime, 3) + " s" : "não completa");
        }

        private static string Measure(TuningManager mgr, CarBuild build, PartData part)
        {
            PartData current = build.GetPart(part.slot);
            if (current == part) return "montada";
            string why;
            if (!build.CanInstall(part, out why)) return "não monta: " + why;
            if (!mgr.CanFit(part, out why)) return "não monta: " + why;
            BuildComparison c = mgr.Preview(part);
            string text = Signed(c.PowerDeltaCv, 0, " cv") + " · " + Signed(c.TorqueDeltaKgfm, 1, " kgfm");
            if (c.before.predictedRun.finished && c.after.predictedRun.finished) text += " · " + Signed(c.TimeDeltaSec, 3, " s");
            else if (!c.after.predictedRun.finished) text += " · não completa";
            float risk = c.RiskDelta * 100f;
            if (Math.Abs(risk) >= 0.5f) text += " · risco " + Signed(risk, 0, "%");
            text += " | " + F(c.after.dyno.peakPowerCv, 0) + " cv | aguenta " + F(c.after.spec.engineTorqueCapacityKgfm, 0) + " kgfm, " +
                    F(c.after.spec.safeBoostBar, 1) + " bar, " + F(c.after.spec.safeRpm, 0) + " rpm";
            return text;
        }

        private static string Delta(BuildComparison c)
        {
            string text = Signed(c.PowerDeltaCv, 0, " cv") + " · " + Signed(c.TorqueDeltaKgfm, 1, " kgfm");
            if (c.before.predictedRun.finished && c.after.predictedRun.finished) text += " · " + Signed(c.TimeDeltaSec, 3, " s");
            return text + " | " + F(c.after.dyno.peakPowerCv, 0) + " cv";
        }

        private static string F(float v, int d)
        {
            return v.ToString("F" + d, new NumberFormatInfo { NumberDecimalSeparator = ",", NumberGroupSeparator = "." });
        }

        private static string Signed(float v, int d, string unit)
        {
            string s = F(Math.Abs(v), d);
            bool zero = Math.Abs(v) < 0.5f * Math.Pow(10, -d);
            return (zero ? "+" : v > 0 ? "+" : "−") + (zero ? F(0f, d) : s) + unit;
        }
    }
}
