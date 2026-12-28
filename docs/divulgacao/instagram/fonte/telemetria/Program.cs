using System;
using System.Globalization;
using System.IO;
using System.Text;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.Telemetria
{
    /// <summary>
    /// Mede no simulador do jogo o que as peças do Instagram afirmam: os X1 na Reta 011 (com a puxada
    /// inteira gravada a 60 amostras por segundo, para animar os Reels) e os erros de preparação.
    /// </summary>
    public static class Program
    {
        private static GameDatabase db;

        public static int Main(string[] args)
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            db = StarterCatalog.CreateDatabase();
            string dir = args.Length > 0 ? args[0] : "telemetria";
            Directory.CreateDirectory(dir);
            Console.WriteLine("== X1, carros originais, Reta 011, 201 m");
            foreach (string id in new[] { "fusqueta_1600", "chevettao_tubarao", "monzao_sr", "uninho_bota", "opalao_4100", "mavericao_v8", "golzera_quadrado_ap" })
                Puxada(dir, id);
            Erros();
            return 0;
        }

        private static void Puxada(string dir, string id)
        {
            CarBuild b = CarBuild.CreateStock(db.GetCar(id), db);
            VehicleSpec s = CarPhysicsCalculator.BuildSpec(b, db.GetTrack("reta_011"));
            DriverProfile piloto = DriverProfile.Ideal();
            float giro = CarPhysicsCalculator.FindBestLaunchRpm(s, piloto);
            RunState st = CarPhysicsCalculator.CreateRunState(s, RaceDistance.M201, RunOptions.Prediction());
            var json = new StringBuilder("[");
            float dt = PhysicsConstants.FixedDt, prox = 0f;
            // depois da linha a gravação segue por 3 s, com o carro freando
            for (int i = 0; i < 40000 && (!st.finished || st.time < st.finishTime + 3f); i++)
            {
                DriverInput input = CarPhysicsCalculator.ComputeAutoInput(s, st, piloto, giro);
                CarPhysicsCalculator.Step(s, st, input, dt);
                if (!st.launched || st.time < prox) continue;
                prox += 1f / 60f;
                if (json.Length > 1) json.Append(",\n");
                json.AppendFormat("[{0:0.0000},{1:0.000},{2:0.000},{3:0},{4},{5:0.00},{6:0.00},{7:0.000}]",
                    st.time, st.distanceM, st.speedMs, st.rpm, st.gear, st.throttle, st.slip, st.accelMs2);
            }
            File.WriteAllText(Path.Combine(dir, id + ".json"), "{\"corte\":" + s.revLimitRpm + ",\"et\":" + st.finishTime
                + ",\"kmh\":" + st.finishSpeedMs * 3.6f + ",\"largada\":" + giro + ",\"q\":" + json + "]}");
            Console.WriteLine("{0,-22} ET {1:0.00} s  {2:0} km/h  marcha {3}", id, st.finishTime,
                st.finishSpeedMs * 3.6f, st.gear);
        }

        // ---------------------------------------------------------------- erros de preparação

        private static CarBuild Monta(string carId, bool forjado, float bar, FuelType fuel, params string[] parts)
        {
            CarBuild b = CarBuild.CreateStock(db.GetCar(carId), db);
            foreach (string id in parts) Instala(b, id);
            if (forjado) Instala(b, "miolo_forjado");
            b.fuel = fuel;
            b.tune.boostBar = bar;
            b.tune.twoStepRpm = 4500;
            return b;
        }

        private static void Instala(CarBuild b, string id)
        {
            // carro carburado: a injeção programável pede antes a conversão
            if (id == "modulo_ft300" && b.car.carbureted) Instala(b, InductionRules.ConversionId);
            if (id == "pneu_radial_largo") // a medida mais larga que cabe na caixa de roda original
                for (int w = 225; w >= 185; w -= 10)
                {
                    PartData pneu = db.GetPart("pneu_radial~w:" + w);
                    if (pneu != null && b.CanInstall(pneu, out _)) { b.Install(pneu); return; }
                }
            // "miolo_forjado", "injecao_programavel"...: conjuntos de peças, como o próprio jogo os troca
            if (StarterCatalog.LegacyParts.TryGetValue(id, out string[] kit)) { foreach (string k in kit) Instala(b, k); return; }
            PartData p = db.GetPart(id);
            if (p == null || !b.Install(p)) throw new Exception("peça " + id);
        }

        private static void Mede(string rotulo, CarBuild b, string pista)
        {
            PerformanceSummary r = CarPhysicsCalculator.Evaluate(b, db.GetTrack(pista), RaceDistance.M201);
            Console.WriteLine("  {0,-34} {1,4:0} cv  60 pés {2:0.00}  201 m {3:0.00} s  quebra {4:0.0}%  (motor {5:0}%, câmbio {6:0}%)", rotulo,
                r.dyno.peakPowerCv, r.predictedRun.time60ft, r.predictedRun.elapsedTime, r.breakdown.totalRisk * 100f,
                r.breakdown.engineRisk * 100f, r.breakdown.gearboxRisk * 100f);
        }

        private static void Erros()
        {
            const string golzera = "golzera_quadrado_ap", velo = "velopark";
            Console.WriteLine("== Turbina no motor 1.4 do Chevettão (etanol, 1,2 bar, 201 m)");
            foreach (string t in new[] { "turbina_pequena", "turbina_media", "turbina_grande_roletada" })
                Mede(t, Monta("chevettao_tubarao", true, 1.2f, FuelType.Etanol, "injecao_programavel", t, "pneu_radial"), velo);
            Console.WriteLine("== Miolo original x pressão (Golzera, turbina média, etanol)");
            foreach (float bar in new[] { 0.6f, 1.0f, 1.4f, 1.8f, 2.2f })
                Mede("original " + bar + " bar", Monta(golzera, false, bar, FuelType.Etanol, "injecao_programavel", "turbina_media", "pneu_radial_largo", "cambio_forjado"), velo);
            Mede("forjado 1.8 bar", Monta(golzera, true, 1.8f, FuelType.Etanol, "injecao_programavel", "turbina_media", "pneu_radial_largo", "cambio_forjado"), velo);
            Console.WriteLine("== Pneu x potência (Golzera forjado, 1,8 bar)");
            foreach (string pista in new[] { velo, "reta_011" })
                foreach (string t in new[] { "pneu_rua", "pneu_radial", "pneu_radial_largo", "pneu_slick" })
                    Mede(pista + " " + t, Monta(golzera, true, 1.8f, FuelType.Etanol, "injecao_programavel", "turbina_media", "cambio_forjado", "suspensao_rosca", t), pista);
            Console.WriteLine("== Metanol com a injeção original");
            foreach (string id in new[] { golzera, "uninho_bota" })
                foreach (FuelType f in new[] { FuelType.GasolinaPremium, FuelType.Metanol })
                    Mede(id + " " + f, Monta(id, false, 0f, f), velo);
            Console.WriteLine("== Ponto adiantado com gasolina (turbina média, 1,0 bar)");
            foreach (string id in new[] { golzera, "uninho_bota" })
            foreach (FuelType f in new[] { FuelType.GasolinaPremium, FuelType.Etanol })
                foreach (float graus in new[] { 0f, 4f })
                {
                    CarBuild b = Monta(id, false, 1.0f, f, "injecao_programavel", "turbina_media", "pneu_radial_largo", "cambio_forjado");
                    b.tune.ignitionTimingDeg = graus;
                    Mede(id + " " + f + " +" + graus + " graus", b, velo);
                }
            Console.WriteLine("== Slick em carro original");
            foreach (string id in new[] { "fusqueta_1600", "chevettao_tubarao", "uninho_bota" })
                foreach (string t in new[] { "pneu_rua", "pneu_slick" })
                    Mede(id + " " + t, Monta(id, false, 0f, FuelType.GasolinaPremium, t), velo);
        }
    }
}
