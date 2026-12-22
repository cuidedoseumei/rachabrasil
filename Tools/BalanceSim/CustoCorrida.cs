using System;
using System.Collections.Generic;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.BalanceSim
{
    /// <summary>
    /// Repetir etapa junta dinheiro? Para cada carro, no bólido e no turbo de pista, o custo de uma puxada nas
    /// etapas da Elite e da Lenda (reparo do desgaste da puxada prevista + inscrição + combustível) contra o
    /// prêmio de quem corre de novo uma etapa já vencida (<see cref="EconomyRules.RematchPrizeFraction"/>).
    /// Uso: dotnet run -- custo-corrida [carId ...]
    /// </summary>
    public static class CustoCorrida
    {
        public static void Run(GameDatabase db, string[] args)
        {
            var ids = new List<string>();
            for (int i = 1; i < args.Length; i++) ids.Add(args[i]);
            if (ids.Count == 0) ids.AddRange(new[] { "chevettao_tubarao", "fusqueta_1600", "golzera_quadrado_ap", "opalao_4100" });

            foreach (string id in ids)
            {
                CarData car = db.GetCar(id);
                Console.WriteLine("== " + car.displayName);
                foreach (CareerEvent ev in CareerEvents.Create(db))
                {
                    if (ev.level < CareerEvents.MaxLevel - 1) continue;
                    TrackData track = db.GetTrack(ev.trackId);
                    int rematch = (int)Math.Round(ev.prize * EconomyRules.RematchPrizeFraction / 10f) * 10;
                    string line = string.Format("  {0,-11} prêmio de novo {1,7:N0}", CareerEvents.LevelName(ev.level) + " " + ev.stage, rematch);
                    foreach (CarPrep prep in new[] { CarPrep.TurboDePista, CarPrep.Bolido })
                    {
                        CarBuild build = BuildPresets.Create(db, car, prep, EventClass.Livre, track, ev.distance);
                        VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
                        RunResult run = CarPhysicsCalculator.SimulateRun(spec, ev.distance, DriverProfile.Ideal(), RunOptions.Prediction());
                        WearReport wear = CarPhysicsCalculator.ComputeWear(spec, run);
                        CarBuild after = build.Clone();
                        after.ApplyWear(wear.wearBySlot, FailureType.None);
                        int cost = after.GetTotalRepairCost() + ev.entryFee + EconomyRules.RunConsumablesCost(build);
                        line += string.Format(" | {0} custo {1,6:N0} sobra {2,7:N0}", prep == CarPrep.Bolido ? "bol" : "tPis", cost, rematch - cost);
                    }

                    Console.WriteLine(line);
                }
            }
        }
    }
}
