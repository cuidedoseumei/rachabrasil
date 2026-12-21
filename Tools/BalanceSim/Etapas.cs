using System;
using System.Collections.Generic;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;

namespace RachaBrasil.BalanceSim
{
    /// <summary>
    /// Progressão da carreira etapa a etapa: prêmio, inscrição, dinheiro acumulado (só das etapas, sem
    /// reparo) e a preparação mais barata que acompanha o ritmo da etapa em alguns carros de referência.
    /// Uso: dotnet run -- etapas [carId ...]
    /// </summary>
    public static class Etapas
    {
        private static readonly string[] DefaultCars = { "chevettao_tubarao", "golzera_quadrado_ap", "opalao_4100" };

        public static void Run(GameDatabase db, string[] args)
        {
            var carIds = new List<string>();
            for (int i = 1; i < args.Length; i++) carIds.Add(args[i]);
            if (carIds.Count == 0) carIds.AddRange(DefaultCars);

            Console.WriteLine("Custo das peças de cada preparação (R$), sem o carro:");
            foreach (string id in carIds)
            {
                CarData car = db.GetCar(id);
                string line = string.Format("  {0,-22} carro {1,7:N0}", id, car.priceBRL);
                for (int p = 0; p <= (int)CarPrep.Bolido; p++)
                    line += string.Format(" | {0} {1,7:N0}", Short((CarPrep)p), PartsCost(db, BuildPresets.Create(db, car, (CarPrep)p)));
                Console.WriteLine(line);
            }

            Console.WriteLine();
            Console.WriteLine("Ritmo equivalente de cada preparação (média das pistas e distâncias da carreira):");
            foreach (string id in carIds)
            {
                CarData car = db.GetCar(id);
                string line = string.Format("  {0,-22}", id);
                for (int p = 0; p <= (int)CarPrep.Bolido; p++)
                {
                    double sum = 0;
                    int n = 0;
                    foreach (TrackData track in db.tracks)
                    foreach (RaceDistance d in new[] { RaceDistance.M201, RaceDistance.M402 })
                    {
                        if (!track.Supports(d)) continue;
                        float t0 = RivalMatcher.StageTime(db, car.Drivetrain, track, d, 0f);
                        float t1 = RivalMatcher.StageTime(db, car.Drivetrain, track, d, 1f);
                        float time = RivalMatcher.PredictTime(BuildPresets.Create(db, car, (CarPrep)p, EventClass.Livre, track, d), track, d);
                        if (t0 <= 0f || t1 <= 0f || time <= 0f) continue;
                        sum += Math.Log(time / t0) / Math.Log(t1 / t0);
                        n++;
                    }

                    line += string.Format(" | {0} {1,5:0.00}", Short((CarPrep)p), n > 0 ? sum / n : double.NaN);
                }

                Console.WriteLine(line);
            }

            if (Environment.GetEnvironmentVariable("SO_RITMO") == "1") return;
            Console.WriteLine();
            string head =string.Format("{0,-14} {1,-22} {2,4} {3,7} {4,7} {5,9} {6,6}", "etapa", "pista", "m", "inscr", "prêmio", "acumul.", "ritmo");
            foreach (string id in carIds) head += string.Format(" | {0,-14}", Trim(id, 14));
            Console.WriteLine(head);

            int total = 0;
            foreach (CareerEvent ev in CareerEvents.Create(db))
            {
                TrackData track = db.GetTrack(ev.trackId);
                total += ev.prize - ev.entryFee;
                string line = string.Format("{0,-14} {1,-22} {2,4} {3,7:N0} {4,7:N0} {5,9:N0} {6,6:0.00}",
                    CareerEvents.LevelName(ev.level) + " " + ev.stage, Trim(track.displayName, 22),
                    ev.distance == RaceDistance.M402 ? 402 : 201, ev.entryFee, ev.prize, total, ev.pace);
                foreach (string id in carIds)
                {
                    CarData car = db.GetCar(id);
                    float stageTime = RivalMatcher.StageTime(db, car.Drivetrain, track, ev.distance, ev.pace);
                    string need = "nenhuma";
                    for (int p = 0; p <= (int)CarPrep.Bolido; p++)
                    {
                        CarBuild build = BuildPresets.Create(db, car, (CarPrep)p, EventClass.Livre, track, ev.distance);
                        float time = RivalMatcher.PredictTime(build, track, ev.distance);
                        if (time > 0f && time <= stageTime)
                        {
                            need = Short((CarPrep)p) + string.Format(" {0:0.00}/{1:0.00}", time, stageTime);
                            break;
                        }
                    }

                    line += string.Format(" | {0,-14}", Trim(need, 14));
                }

                Console.WriteLine(line);
            }
        }

        private static int PartsCost(GameDatabase db, CarBuild build)
        {
            int sum = 0;
            foreach (PartSlot slot in Enum.GetValues(typeof(PartSlot)))
            {
                PartData part = build.GetPart(slot);
                if (part != null && part.basePriceBRL > 0) sum += part.GetPrice(build.car);
            }

            return sum;
        }

        private static string Short(CarPrep prep)
        {
            switch (prep)
            {
                case CarPrep.Original: return "orig";
                case CarPrep.Mexido: return "mex";
                case CarPrep.AspiradoForte: return "aspF";
                case CarPrep.TurboDeRua: return "tRua";
                case CarPrep.TurboForte: return "tFor";
                case CarPrep.TurboDePista: return "tPis";
                default: return "bol";
            }
        }

        private static string Trim(string s, int n)
        {
            return s.Length <= n ? s : s.Substring(0, n);
        }
    }
}
