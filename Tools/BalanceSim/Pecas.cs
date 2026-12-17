using System;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.BalanceSim
{
    /// <summary>
    /// Sonda das peças acrescentadas depois (óleo, automático, nitro, chassi). Uso:
    ///   dotnet run -- pecas [pista] [201|402]           aceleração e riscos por preparação
    ///   dotnet run -- pecas-auto [pista] [carro]         manual × automáticos × conversores
    ///   dotnet run -- pecas-extra [pista] [carro] [ids]  o Bólido com estas peças a mais
    /// </summary>
    public static class Pecas
    {
        public static void Run(GameDatabase db, string[] args)
        {
            string trackId = args.Length > 1 ? args[1] : "curitiba_aic";
            RaceDistance distance = args.Length > 2 && args[2] == "201" ? RaceDistance.M201 : RaceDistance.M402;
            TrackData track = db.GetTrack(trackId);
            foreach (CarData car in db.cars)
            {
                if (!GameDatabase.IsAvailable(car)) continue;
                foreach (CarPrep prep in (CarPrep[])Enum.GetValues(typeof(CarPrep)))
                {
                    CarBuild b = BuildPresets.Create(db, car, prep, EventClass.Livre, track, distance);
                    Console.WriteLine(car.id.PadRight(26) + prep.ToString().PadRight(14) + Line(b, track, distance));
                }
            }
        }

        public static void Auto(GameDatabase db, string[] args)
        {
            string trackId = args.Length > 1 ? args[1] : "curitiba_aic";
            string carId = args.Length > 2 ? args[2] : "mavericao_v8";
            TrackData track = db.GetTrack(trackId);
            CarData car = db.GetCar(carId);
            CarBuild baseBuild = BuildPresets.Create(db, car, CarPrep.Bolido, EventClass.Livre, track, RaceDistance.M402);
            Console.WriteLine("manual".PadRight(40) + Line(baseBuild, track, RaceDistance.M402));
            foreach (string box in new[] { "cambio_pauerglaide", "cambio_turbo_hidra", "cambio_pauerglaide_pro" })
                foreach (string conv in new[] { "conversor_original", "conversor_3500", "conversor_4500", "conversor_5500", "conversor_6500" })
                {
                    CarBuild b = baseBuild.Clone();
                    b.Install(db.GetPart(box));
                    b.Install(db.GetPart(conv));
                    BuildPresets.TuneForTrack(b, track, RaceDistance.M402);
                    Console.WriteLine((box + "+" + conv).PadRight(40) + Line(b, track, RaceDistance.M402));
                    if (Environment.GetEnvironmentVariable("PECAS_TRACE") != null && conv == "conversor_5500" && box == "cambio_pauerglaide")
                        Teto.TraceRun(b, track, RaceDistance.M402);
                }
        }

        public static void Extra(GameDatabase db, string[] args)
        {
            string trackId = args.Length > 1 ? args[1] : "curitiba_aic";
            string carId = args.Length > 2 ? args[2] : "mavericao_v8";
            TrackData track = db.GetTrack(trackId);
            CarData car = db.GetCar(carId);
            CarBuild b = BuildPresets.Create(db, car, CarPrep.Bolido, EventClass.Livre, track, RaceDistance.M402);
            Console.WriteLine("bólido".PadRight(40) + Line(b, track, RaceDistance.M402));
            for (int i = 3; i < args.Length; i++)
            {
                PartData p = db.GetPart(args[i]);
                if (p == null) { Console.WriteLine("?? " + args[i]); continue; }
                b.Install(p);
                BuildPresets.TuneForTrack(b, track, RaceDistance.M402);
                Console.WriteLine(("+" + args[i]).PadRight(40) + Line(b, track, RaceDistance.M402));
            }

            if (Environment.GetEnvironmentVariable("PECAS_TRACE") != null) Teto.TraceRun(b, track, RaceDistance.M402);
        }

        public static string Line(CarBuild b, TrackData track, RaceDistance distance)
        {
            VehicleSpec s = CarPhysicsCalculator.BuildSpec(b, track);
            RunResult run = CarPhysicsCalculator.SimulateRun(s, distance, DriverProfile.Ideal(), RunOptions.Prediction());
            BreakdownReport risk = CarPhysicsCalculator.EstimateBreakdown(run.state);
            return (run.finished ? run.timeFromLaunch : -1f).ToString("F2") + "s 60ft " + run.time60ft.ToString("F2") + " " +
                   run.trapSpeedKmh.ToString("F0") + "km/h pico " + run.state.peakAccelG.ToString("F2") + "g óleo " +
                   (risk.oilRisk * 100f).ToString("F1") + "% risco " + (risk.totalRisk * 100f).ToString("F1") + "% (" +
                   risk.mostLikelyFailure + ") " + s.massKg.ToString("F0") + "kg flex " + (s.chassisFlexLoss * 100f).ToString("F1") +
                   "% " + s.dynoPeakPowerCv.ToString("F0") + "cv nitro " + run.state.nitroTime.ToString("F1") + "s";
        }
    }
}
