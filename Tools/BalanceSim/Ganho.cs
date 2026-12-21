using System;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.BalanceSim
{
    /// <summary>
    /// Ganho de potência por degrau de preparação, no dinamômetro (nível do mar, 20 °C), para comparar com
    /// motores reais: cv, kgfm, cv/L, kgfm/L e PME (bar). Uso: dotnet run -- ganho [carro...]
    /// </summary>
    public static class Ganho
    {
        private static GameDatabase db;

        public static void Run(GameDatabase database, string[] args)
        {
            db = database;
            string[] cars = args.Length > 1
                ? args[1..]
                : new[] { "voyageira_gl", "golzera_quadrado_ap", "kadettao_gsi", "civiczao_vti", "opalao_4100", "mavericao_v8" };
            foreach (string id in cars)
            {
                CarData car = db.GetCar(id);
                if (car == null) { Console.WriteLine("?? " + id); continue; }
                Console.WriteLine();
                Console.WriteLine("== " + car.displayName + " (" + car.engine.engineName + ", " + car.engine.displacementCc + " cc)");
                float stock = Row(car, "original", FuelType.GasolinaPremium, 0f);
                Row(car, "escape 3\" + coletor de alta", FuelType.GasolinaPremium, 0f, stock, "coletor_4x1_inox", "escape_3", "admissao_coletor_alta");
                Row(car, "+ comando 272 (sem ponto)", FuelType.GasolinaPremium, 0f, stock, "coletor_4x1_inox", "escape_3", "admissao_coletor_alta", "comando_272", "molas_reforcadas");
                string[] street = { "coletor_4x1_inox", "escape_3", "admissao_coletor_alta", "comando_272", "molas_reforcadas", "modulo_ft300", "bicos_60", "bomba_alta" };
                Row(car, "+ FT300 acertada, gasolina", FuelType.GasolinaPremium, 0f, stock, street);
                Row(car, "  mesma, etanol", FuelType.Etanol, 0f, stock, street);
                string[] mid = { "coletor_4x1_inox", "escape_3", "admissao_coletor_alta", "comando_284", "molas_duplas", "cabecote_valvulas_maiores", "modulo_ft300", "bicos_80", "bomba_alta" };
                Row(car, "cabeçote válv. maiores + 284, etanol", FuelType.Etanol, 0f, stock, mid);
                string[] race = { "coletor_4x1_inox", "escape_aberto", "admissao_itb", "comando_296", "molas_titanio", "cabecote_cnc", "modulo_ft600", "bicos_120", "bomba_dupla", "polias_sem_acessorios" };
                Row(car, "CNC + 296 + ITB, etanol", FuelType.Etanol, 0f, stock, race);
                Row(car, "  mesma, metanol", FuelType.Metanol, 0f, stock, race);
                string[] top = { "coletor_4x1_inox", "escape_aberto", "admissao_itb", "comando_310_roletado", "molas_titanio", "cabecote_billet", "modulo_ft600", "bicos_160", "bomba_mecanica", "polias_bomba_eletrica", "carter_seco_5" };
                Row(car, "topo aspirado, metanol", FuelType.Metanol, 0f, stock, top);

                Console.WriteLine("  -- turbo");
                Row(car, "original + .42 0,5 bar gasolina", FuelType.GasolinaPremium, 0.5f, stock, "turbina_pequena");
                Row(car, "original + .42 0,8 bar etanol", FuelType.Etanol, 0.8f, stock, "turbina_pequena", "bicos_60", "bomba_alta");
                string[] t1 = { "turbina_media", "intercooler_ar_ar", "modulo_ft300", "bicos_80", "bomba_alta", "coletor_turbo_tubular", "escape_3" };
                Row(car, ".50 + inter + FT300 1,0 bar etanol", FuelType.Etanol, 1.0f, stock, t1);
                Row(car, "  mesma 1,5 bar", FuelType.Etanol, 1.5f, stock, t1);
                string[] t2 = { "wastegate_60", "turbina_063_roletada", "intercooler_ar_agua", "modulo_ft600", "bicos_160", "bomba_dupla", "coletor_turbo_tubular", "escape_3", "comando_272", "molas_duplas", "cabecote_valvulas_maiores", "admissao_coletor_alta" };
                Row(car, ".63 + cabeçote + 272 2,0 bar metanol", FuelType.Metanol, 2.0f, stock, t2);
                Row(car, "  mesma 2,5 bar", FuelType.Metanol, 2.5f, stock, t2);
                string[] t3 = { "turbina_096_roletada", "intercooler_gelo", "modulo_ft600", "bicos_duplos_350", "bomba_mecanica", "coletor_turbo_tubular", "escape_aberto", "comando_310_roletado", "molas_titanio", "cabecote_billet", "admissao_coletor_alta", "wastegate_60", "polias_bomba_eletrica", "ignicao_capacitiva" };
                Row(car, ".96 + topo 3,0 bar metanol", FuelType.Metanol, 3.0f, stock, t3);
                Row(car, "  mesma 4,0 bar", FuelType.Metanol, 4.0f, stock, t3);
            }
        }

        private static float Row(CarData car, string label, FuelType fuel, float boost, float stockCv = 0f, params string[] parts)
        {
            CarBuild b = CarBuild.CreateStock(car, db);
            // Carro carburado: a injeção e os bicos pedem a conversão antes.
            if (car.carbureted)
                foreach (string id in parts)
                    if (InductionRules.NeedsInjection(db.GetPart(id))) { b.Install(db.GetPart(InductionRules.ConversionId)); break; }
            foreach (string id in parts)
            {
                PartData p = db.GetPart(id);
                string why = "";
                if (p == null || (!b.CanInstall(p, out why) | !b.Install(p))) Console.WriteLine("     (não montou " + id + " " + why + ")");
            }

            b.fuel = fuel;
            TuneLimits limits = TuningRules.GetLimits(b);
            b.tune.boostBar = boost;
            b.tune.revLimitRpm = limits.revLimitMax;

            // Ponto: o que rende mais sem detonar na pressão de trabalho.
            float bestTiming = 0f, bestCv = 0f;
            VehicleSpec best = null;
            float from = limits.canEditTiming ? limits.timingMin : 0f, to = limits.canEditTiming ? limits.timingMax : 0f;
            for (float t = from; t <= to + 0.01f; t += 0.5f)
            {
                b.tune.ignitionTimingDeg = t;
                VehicleSpec s = CarPhysicsCalculator.BuildSpec(b, null);
                bool knocks = CarPhysicsCalculator.KnockIndexDeg(s, s.hasTurbo ? s.targetBoostBar : 0f, 0f) > 0f;
                if (best == null || (!knocks && s.dynoPeakPowerCv > bestCv))
                {
                    if (best != null && knocks) continue;
                    best = s; bestCv = s.dynoPeakPowerCv; bestTiming = t;
                }
            }

            float l = best.displacementL;
            float tq = best.dynoPeakTorqueKgfm;
            float bmep = tq * 9.80665f * 4f * (float)Math.PI / (l * 100f);
            float knock = CarPhysicsCalculator.KnockIndexDeg(best, best.hasTurbo ? best.targetBoostBar : 0f, 0f);
            Console.WriteLine("  " + label.PadRight(40) + bestCv.ToString("F0").PadLeft(5) + " cv @" + best.dynoPeakPowerRpm.ToString("F0").PadLeft(5) +
                              "  " + tq.ToString("F1").PadLeft(6) + " kgfm  " + (bestCv / l).ToString("F0").PadLeft(4) + " cv/L  PME " +
                              bmep.ToString("F1").PadLeft(5) + " bar  x" + (stockCv > 0f ? bestCv / stockCv : 1f).ToString("F2") +
                              "  [pressão " + (best.hasTurbo ? best.targetBoostBar : 0f).ToString("F1") + " ponto " + bestTiming.ToString("F1") +
                              " corte " + best.revLimitRpm.ToString("F0") + " seguro " + best.safeRpm.ToString("F0") +
                              (knock > 0f ? " DETONA " + knock.ToString("F1") : "") +
                              " miolo " + best.engineTorqueCapacityKgfm.ToString("F0") + " kgfm, " + best.safeBoostBar.ToString("F1") + " bar]");
            return bestCv;
        }
    }
}
