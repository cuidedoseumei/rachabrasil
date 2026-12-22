using System;
using System.Collections.Generic;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;

namespace RachaBrasil.BalanceSim
{
    /// <summary>
    /// Todo carro termina a carreira? Para cada carro à venda e cada etapa, procura a preparação pronta mais
    /// barata (do turbo forte ao bólido, com o acerto da pista) que alcança o ritmo da etapa para aquele carro.
    /// Lista as etapas que nenhum alcança e, por carro, a etapa mais difícil (menor folga).
    /// Uso: dotnet run -- carreira-todos [parte de] [total de partes]   (para dividir em processos)
    /// </summary>
    public static class CarreiraTodos
    {
        private static readonly CarPrep[] Preps = { CarPrep.TurboForte, CarPrep.TurboDePista, CarPrep.Bolido };

        public static void Run(GameDatabase db, string[] args)
        {
            int part = args.Length > 1 ? int.Parse(args[1]) : 0;
            int parts = args.Length > 2 ? int.Parse(args[2]) : 1;
            List<CareerEvent> events = CareerEvents.Create(db);
            List<CarData> cars = db.AvailableCars;
            int failures = 0;
            for (int c = part; c < cars.Count; c += parts)
            {
                CarData car = cars[c];
                var best = new Dictionary<string, float>();
                float worstSlack = float.MaxValue;
                string worst = "";
                foreach (CareerEvent ev in events)
                {
                    TrackData track = db.GetTrack(ev.trackId);
                    string key = track.id + "|" + (int)ev.distance;
                    float time;
                    if (!best.TryGetValue(key, out time))
                    {
                        time = -1f;
                        foreach (CarPrep prep in Preps)
                        {
                            float t = RivalMatcher.PredictTime(BuildPresets.Create(db, car, prep, EventClass.Livre, track, ev.distance),
                                track, ev.distance);
                            if (t > 0f && (time < 0f || t < time)) time = t;
                        }

                        best[key] = time;
                    }

                    float stageTime = RivalMatcher.StageTime(db, car, track, ev.distance, ev.pace);
                    float slack = time > 0f && stageTime > 0f ? stageTime / time - 1f : -1f;
                    if (slack < worstSlack)
                    {
                        worstSlack = slack;
                        worst = CareerEvents.LevelName(ev.level) + " " + ev.stage;
                    }

                    if (slack < 0f)
                    {
                        failures++;
                        Console.WriteLine(string.Format("FALHA {0,-26} {1,-12} melhor {2:0.000} s, ritmo {3:0.000} s",
                            car.id, CareerEvents.LevelName(ev.level) + " " + ev.stage, time, stageTime));
                    }
                }

                Console.WriteLine(string.Format("{0,-26} etapa mais justa {1,-12} folga {2:+0.0%;-0.0%}", car.id, worst, worstSlack));
            }

            Console.WriteLine("falhas: " + failures);
        }
    }
}
