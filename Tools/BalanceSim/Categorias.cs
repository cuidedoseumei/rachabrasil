using System;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;

namespace RachaBrasil.BalanceSim
{
    /// <summary>
    /// Em que categoria cada preparação pronta cai: a de fábrica (classe Livre) e a ajustada para cada classe
    /// turbo (Turbo C, B e A). Mostra também o pneu, o câmbio e a turbina, para conferir a regra.
    /// Uso: dotnet run -- categorias [carId ...]
    /// </summary>
    public static class Categorias
    {
        private static readonly EventClass[] Classes =
            { EventClass.Livre, EventClass.Aspirado, EventClass.TurboC, EventClass.TurboB, EventClass.TurboA };

        public static void Run(GameDatabase db, string[] args)
        {
            if (args.Length > 1 && args[1] == "ritmo")
            {
                Pace(db, args);
                return;
            }

            TrackData track = db.GetTrack("velopark");
            foreach (CarData car in db.AvailableCars)
            {
                if (args.Length > 1 && Array.IndexOf(args, car.id, 1) < 0) continue;
                Console.WriteLine(string.Format("{0} ({1}, pneu original {2:0} mm, caixa {3:0} mm)", car.id, car.Drivetrain,
                    car.chassis.stockTireWidthMm, car.chassis.maxTireWidthMm));
                for (int p = 0; p <= (int)CarPrep.Bolido; p++)
                {
                    string line = string.Format("  {0,-14}", ((CarPrep)p).ToLabel());
                    foreach (EventClass eventClass in Classes)
                    {
                        CarBuild build = BuildPresets.Create(db, car, (CarPrep)p, eventClass, track);
                        RaceCategory category = CategoryRules.Classify(build);
                        bool fits = eventClass == EventClass.Livre || category == eventClass.CategoryFor(car.Drivetrain);
                        line += string.Format(" | {0,-6}{1} {2,-5}", Short(eventClass), fits ? " " : "!", category);
                    }

                    Console.WriteLine(line);
                }

                CarBuild c = BuildPresets.Create(db, car, CarPrep.Bolido, EventClass.TurboC, track);
                Console.WriteLine(string.Format("  bólido na C: {0} ({1:0} mm) · {2} · {3}", c.GetPart(PartSlot.Pneus).displayName,
                    CategoryRules.TireWidthMm(c), c.GetPart(PartSlot.Cambio).displayName,
                    c.HasTurbo ? c.GetPart(PartSlot.Turbina).displayName : "aspirado"));
            }
        }

        private static readonly string[] PaceCars = { "chevettao_tubarao", "golzera_quadrado_ap", "opalao_4100" };

        /// <summary>
        /// Ritmo equivalente (a escala das etapas: 0 = original típico, 1 = bólido típico) das preparações turbo
        /// montadas em cada classe, na média das pistas oficiais e distâncias, para comparar com o ritmo dos níveis.
        /// Uso: dotnet run -- categorias ritmo [carId ...]
        /// </summary>
        private static void Pace(GameDatabase db, string[] args)
        {
            string[] carIds = args.Length > 2 ? args[2..] : PaceCars;
            CarPrep[] preps = { CarPrep.TurboDeRua, CarPrep.TurboForte, CarPrep.Bolido };
            EventClass[] classes = { EventClass.Livre, EventClass.TurboC, EventClass.TurboB, EventClass.TurboA };
            Console.WriteLine("Ritmo equivalente nas pistas oficiais (Nacional 0,22-0,50 · Elite 0,53-0,92 · Lenda 0,94-1,14):");
            foreach (string id in carIds)
            {
                CarData car = db.GetCar(id);
                foreach (CarPrep prep in preps)
                {
                    string line = string.Format("  {0,-20} {1,-12}", id, prep.ToLabel());
                    foreach (EventClass eventClass in classes)
                    {
                        double sum = 0;
                        int n = 0;
                        bool fits = true;
                        foreach (TrackData track in db.tracks)
                        foreach (RaceDistance d in new[] { RaceDistance.M201, RaceDistance.M402 })
                        {
                            if (!track.enforcesCategories || !track.Supports(d)) continue;
                            float t0 = RivalMatcher.StageTime(db, car.Drivetrain, track, d, 0f);
                            float t1 = RivalMatcher.StageTime(db, car.Drivetrain, track, d, 1f);
                            CarBuild build = BuildPresets.Create(db, car, prep, eventClass, track, d);
                            if (eventClass != EventClass.Livre && CategoryRules.Classify(build) != eventClass.CategoryFor(car.Drivetrain))
                                fits = false;
                            float time = RivalMatcher.PredictTime(build, track, d);
                            if (t0 <= 0f || t1 <= 0f || time <= 0f) continue;
                            sum += Math.Log(time / t0) / Math.Log(t1 / t0);
                            n++;
                        }

                        line += string.Format(" | {0,-5} {1,5:0.00}{2}", Short(eventClass), n > 0 ? sum / n : double.NaN, fits ? " " : "!");
                    }

                    Console.WriteLine(line);
                }
            }
        }

        private static string Short(EventClass eventClass)
        {
            switch (eventClass)
            {
                case EventClass.Aspirado: return "asp";
                case EventClass.TurboC: return "C";
                case EventClass.TurboB: return "B";
                case EventClass.TurboA: return "A";
                default: return "livre";
            }
        }
    }
}
