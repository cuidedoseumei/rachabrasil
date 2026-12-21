using System;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.BalanceSim
{
    /// <summary>
    /// As preparações prontas (<see cref="CarPrep"/>) de alguns carros nos 402 m do Velopark: potência no
    /// dinamômetro, tempo previsto (piloto ideal, largada acertada para a pista) e custo das peças.
    /// Uso: dotnet run -- preparacoes [carId ...]
    /// </summary>
    public static class Preparacoes
    {
        private static string Line(CarBuild build, TrackData track)
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            float time = RivalMatcher.PredictTime(build, track, RaceDistance.M402);
            int cost = 0;
            foreach (PartSlot slot in Enum.GetValues(typeof(PartSlot)))
            {
                PartData part = build.GetPart(slot);
                if (part != null && part.basePriceBRL > 0) cost += part.GetPrice(build.car);
            }

            PartData turbo = build.GetPart(PartSlot.Turbina);
            return string.Format("{0,5:0} cv {1,6:0.00} s R$ {2,8:N0} {3,-7} {4:0.00} bar {5}", spec.dynoPeakPowerCv, time, cost,
                build.fuel.ToString().Substring(0, Math.Min(7, build.fuel.ToString().Length)), build.tune.boostBar,
                turbo != null ? turbo.id.Split('~')[0] : "-");
        }

        public static void Run(GameDatabase db, string[] args)
        {
            TrackData track = db.GetTrack("velopark");
            string[] cars = args.Length > 1 ? args[1..] : new[] { "astrinha_gsi", "opalao_4100" };
            foreach (string id in cars)
            {
                CarData car = db.GetCar(id);
                Console.WriteLine("== " + car.displayName);
                foreach (CarPrep prep in (CarPrep[])Enum.GetValues(typeof(CarPrep)))
                {
                    // De prateleira (sem encomenda sob medida), com a largada e o ponto acertados para a pista.
                    CarBuild shelf = BuildPresets.Create(db, car, prep);
                    BuildPresets.TuneForTrack(shelf, track, RaceDistance.M402);
                    BuildPresets.FitRequiredCage(db, shelf, track, RaceDistance.M402);
                    BuildPresets.TuneForTrack(shelf, track, RaceDistance.M402);
                    // O rival da carreira: com as encomendas sob medida.
                    CarBuild rival = BuildPresets.Create(db, car, prep, EventClass.Livre, track, RaceDistance.M402);
                    Console.WriteLine(string.Format("  {0,-16} {1}   | rival {2}", prep.ToLabel(), Line(shelf, track), Line(rival, track)));
                }
            }
        }
    }
}
