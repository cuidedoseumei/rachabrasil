using System;
using System.Collections.Generic;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.BalanceSim
{
    /// <summary>
    /// Teto de cada carro no fim da carreira: o Bólido do rival e a melhor montagem que o jogador consegue
    /// (o topo de cada componente, billet, encomendas de turbina, metanol ou nitrometano, acerto automático
    /// com margem de segurança), na prova final. Uso: dotnet run -- teto [pista] [201|402] [carro]
    /// </summary>
    public static class Teto
    {
        public static void Run(GameDatabase db, string[] args)
        {
            string trackId = args.Length > 1 ? args[1] : "aeroporto_abandonado";
            RaceDistance distance = args.Length > 2 && args[2] == "201" ? RaceDistance.M201 : RaceDistance.M402;
            string only = args.Length > 3 ? args[3] : null;
            TrackData track = db.GetTrack(trackId);

            CarBuild rival = BuildPresets.Create(db, db.GetCar("lancerao_evo"), CarPrep.Bolido, EventClass.Livre, track, distance);
            Console.WriteLine("rival Lancerão Evo Bólido: " + Line(db, rival, track, distance));

            foreach (CarData car in db.cars)
            {
                if (!GameDatabase.IsAvailable(car)) continue;
                if (only != null && car.id != only) continue;
                CarBuild bolido = BuildPresets.Create(db, car, CarPrep.Bolido, EventClass.Livre, track, distance);
                Console.WriteLine(car.displayName.PadRight(22) + " bólido " + Line(db, bolido, track, distance));
                if (Environment.GetEnvironmentVariable("TETO_NOMAX") != null)
                {
                    if (Environment.GetEnvironmentVariable("TETO_TRACE") != null) TraceRun(bolido, track, distance);
                    continue;
                }
                CarBuild best = Max(db, car, track, distance);
                Console.WriteLine("".PadRight(22) + " máximo " + Line(db, best, track, distance));
                if (Environment.GetEnvironmentVariable("TETO_FINAL") != null)
                {
                    // A última etapa da Lenda: o adversário anda pelo menos no ritmo da etapa (bólido típico da tração).
                    float pace = CareerEvents.Pace(CareerEvents.MaxLevel, CareerEvents.StagesPerLevel);
                    float target = RivalMatcher.StageTime(db, car.Drivetrain, track, distance, pace);
                    Console.WriteLine("".PadRight(30) + "final: ritmo " + pace.ToString("F2") + " alvo " + target.ToString("F2") +
                                      "s; folga do máximo " + (target - Time(best, track, distance)).ToString("F2") + "s");
                }
                Console.WriteLine("".PadRight(30) + Parts(best));
                if (Environment.GetEnvironmentVariable("TETO_WHATIF") != null) WhatIf(best, track, distance);
                if (Environment.GetEnvironmentVariable("TETO_TRACE") != null) TraceRun(best, track, distance);
            }
        }

        private static readonly string[] Tops =
        {
            "pistoes_forjados_pro", "bielas_billet", "virabrequim_billet", "bloco_billet", "cabecote_billet",
            "comando_310_roletado", "bicos_nitro", "bomba_mecanica_nitro", "intercooler_gelo", "wastegate_60",
            "cambio_pro_mod", "embreagem_multidisco_pro", "diferencial_pro_mod", "suspensao_drag", "pneu_slick",
            "paraquedas_arrancada", "junta_oring", "molas_titanio", "modulo_ft600", "escape_dimensionado_3", "admissao_coletor_alta",
            // Peças novas: ignição, óleo, volante e polias, água-metanol, cardã, rodas, chassi e carroceria.
            "ignicao_capacitiva", "carter_seco", "bomba_oleo_externa_5", "volante_aluminio", "polias_bomba_eletrica",
            "agua_metanol_competicao", "cardan_carbono", "rodas_beadlock", "pneu_dianteiro_competicao", "four_link_competicao",
            "amortecedores_duplo", "gaiola_completa_cromo", "alivio_estagio3"
        };

        public static CarBuild Max(GameDatabase db, CarData car, TrackData track, RaceDistance distance)
        {
            CarBuild best = null;
            float bestTime = float.MaxValue;
            var turbos = new List<PartData>();
            foreach (PartData p in db.GetParts(PartSlot.Turbina))
                if (p.basePriceBRL >= 19000) turbos.Add(p);
            foreach (int count in new[] { 1, 2 })
                foreach (float wheel in new[] { 70f, 78f, 86f, 96f })
                    foreach (float cold in new[] { 0.70f, 0.90f })
                        turbos.Add(db.GetSpecialOrder(PartSlot.Turbina, false, SpecialOrders.Values(PartSlot.Turbina, "count", count,
                            "wheel", wheel, "car", cold, "ar", 0.82f, "shaft", 2f)));

            // Cilindrada: a original e a maior que o bloco billet deixa (pistões na sobremedida máxima e
            // virabrequim billet de curso longo, pino do pistão compensando metade do curso a mais).
            // Se a biela fica curta para o curso, biela billet mais longa com o bloco billet mais alto.
            var engines = new List<float[]> { new[] { 0f, 0f } };
            if (Environment.GetEnvironmentVariable("TETO_NOSTROKER") == null)
            {
                float max = Math.Min(16f, (float)Math.Floor(car.engine.strokeMm * 0.28f));
                foreach (float st in new[] { max, (float)Math.Floor(max * 0.66f) })
                    foreach (float rod in new[] { 0f, 8f, 15f })
                        engines.Add(new[] { st, rod });
            }

            foreach (float[] engine in engines)
            foreach (FuelType fuel in new[] { FuelType.Metanol, FuelType.Nitrometano })
                foreach (PartData turbo in turbos)
                {
                    CarBuild b = BuildPresets.Create(db, car, CarPrep.Bolido, EventClass.Livre, null, distance);
                    foreach (string id in Tops)
                    {
                        PartData p = db.GetPart(id);
                        if (p == null) continue;
                        if (p.slot == PartSlot.Pneus)
                        {
                            List<float> widths = TireSizes.WidthsFor(car, p);
                            p = db.GetTireSize(p, widths[widths.Count - 1]) ?? p;
                        }

                        b.Install(p);
                    }

                    b.Install(turbo);
                    float stroke = engine[0], rod = engine[1];
                    if (stroke > 0f)
                    {
                        if (rod > 0f)
                        {
                            PartData rods = db.GetSpecialOrder(PartSlot.Bielas, true, SpecialOrders.Values(PartSlot.Bielas, "len", rod));
                            PartData block = db.GetSpecialOrder(PartSlot.Bloco, true, SpecialOrders.Values(PartSlot.Bloco, "deck", rod));
                            if (rods == null || block == null || !b.Install(rods) || !b.Install(block)) continue;
                        }

                        PartData crank = db.GetSpecialOrder(PartSlot.Virabrequim, true, SpecialOrders.Values(PartSlot.Virabrequim, "stroke", stroke));
                        PartData pistons = db.GetSpecialOrder(PartSlot.Pistoes, false,
                            SpecialOrders.Values(PartSlot.Pistoes, "cr", -1f, "bore", 5f, "pin", -stroke * 0.5f));
                        if (crank == null || pistons == null || !b.Install(crank) || !b.Install(pistons))
                        {
                            if (Environment.GetEnvironmentVariable("TETO_ASM") != null)
                            {
                                string why;
                                Console.WriteLine("    não monta: crank " + (crank != null) + " pistões " + (pistons != null) + " " +
                                                  (crank != null && !b.CanInstall(crank, out why) ? why : "") +
                                                  (pistons != null && !b.CanInstall(pistons, out why) ? why : ""));
                            }
                            continue;
                        }
                        EngineAssembly asm = EngineAssembly.Of(b);
                        if (!asm.Feasible)
                        {
                            if (Environment.GetEnvironmentVariable("TETO_ASM") != null)
                                foreach (AssemblyIssue issue in asm.problems) Console.WriteLine("    montagem: " + issue.text);
                            continue;
                        }
                    }

                    b.fuel = fuel;
                    b.tune.revLimitRpm = TuningRules.GetSafeRpm(b);
                    b.tune.boostBar = 9f;
                    TuningRules.ClampTune(b);
                    BuildPresets.TuneForTrack(b, track, distance);
                    float t = Time(b, track, distance);
                    if (t < bestTime)
                    {
                        bestTime = t;
                        best = b;
                    }
                }

            return best;
        }

        public static void TraceRun(CarBuild build, TrackData track, RaceDistance distance)
        {
            VehicleSpec s = CarPhysicsCalculator.BuildSpec(build, track);
            DriverProfile driver = DriverProfile.Ideal();
            float launchRpm = s.hasTwoStep ? s.twoStepRpm : CarPhysicsCalculator.FindBestLaunchRpm(s, driver);
            RunOptions options = RunOptions.Prediction();
            RunState st = CarPhysicsCalculator.CreateRunState(s, distance, options);
            Console.WriteLine("    mu " + s.muPeak.ToString("F2") + " pneu " + s.tireWidthMm + "mm transfer " + s.transferUse.ToString("F2") +
                              " twoStep " + s.hasTwoStep + " " + s.twoStepRpm + " launchBoost " + s.launchBoostBar.ToString("F2") + " target " +
                              s.targetBoostBar.ToString("F2") + " spool " + s.spoolTimeSec.ToString("F2") + "s flow " + s.spoolFullFlow.ToString("F0") +
                              " clutchCap " + s.clutchCapacityKgfm.ToString("F0") + " slipper " + s.clutchSlipper);
            float dt = 0.002f, next = 0f;
            for (int i = 0; i < 20000 && !st.finished && !st.broken; i++)
            {
                DriverInput input = CarPhysicsCalculator.ComputeAutoInput(s, st, driver, launchRpm);
                CarPhysicsCalculator.Step(s, st, input, dt);
                if (st.launched && st.time >= next)
                {
                    Console.WriteLine("    t " + st.time.ToString("F2") + " d " + st.distanceM.ToString("F0") + " v " + (st.speedMs * 3.6f).ToString("F0") +
                                      " g" + st.gear + " rpm " + st.rpm.ToString("F0") + " boost " + st.boostBar.ToString("F2") + " slip " +
                                      st.slip.ToString("F2") + " acc " + (st.accelMs2 / 9.81f).ToString("F2") + "g T " + st.driveTorqueKgfm.ToString("F0") +
                                      " clutchLocked " + st.clutchLocked + " temp " + st.tireTemp01.ToString("F2") + " thr " + st.throttle.ToString("F2") +
                                      " cut " + st.ecuTractionCut);
                    next += st.time < 2f ? 0.1f : 0.5f;
                }
            }
        }

        private static void WhatIf(CarBuild build, TrackData track, RaceDistance distance)
        {
            string line = "".PadRight(30) + "e se:";
            foreach (string what in new[] { "sem perda", "mu+10%", "mu+25%", "transfer 0", "pressão -1 bar", "cv+20%" })
            {
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
                if (what == "sem perda") { spec.spinLoss = 0f; spec.tireHeatRate = 0f; }
                if (what == "mu+10%") spec.muPeak *= 1.10f;
                if (what == "mu+25%") spec.muPeak *= 1.25f;
                if (what == "transfer 0") spec.transferUse = 0f;
                if (what == "cv+20%") spec.fuelPowerMult *= 1.2f;
                if (what == "pressão -1 bar") { spec.targetBoostBar -= 1f; spec.launchBoostBar = Math.Min(spec.launchBoostBar, spec.targetBoostBar); }
                float launch = spec.hasTwoStep ? spec.twoStepRpm : CarPhysicsCalculator.FindBestLaunchRpm(spec, DriverProfile.Ideal());
                RunResult run = CarPhysicsCalculator.SimulateRun(spec, distance, DriverProfile.Ideal(), RunOptions.Prediction());
                line += "  " + what + " " + (run.finished ? run.timeFromLaunch : -1f).ToString("F2") + " (60ft " + run.time60ft.ToString("F2") + ")";
            }
            Console.WriteLine(line);
        }

        private static float Time(CarBuild build, TrackData track, RaceDistance distance)
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            RunResult run = CarPhysicsCalculator.SimulateRun(spec, distance, DriverProfile.Ideal(), RunOptions.Prediction());
            return run.finished ? run.timeFromLaunch : 99f;
        }

        public static string Line(GameDatabase db, CarBuild build, TrackData track, RaceDistance distance)
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            RunResult run = CarPhysicsCalculator.SimulateRun(spec, distance, DriverProfile.Ideal(), RunOptions.Prediction());
            BreakdownReport risk = CarPhysicsCalculator.EstimateBreakdown(run.state);
            PartSlot weakBoost, weakTorque;
            float tol = CarPhysicsCalculator.BoostToleranceMult(build, out weakBoost);
            float cap = CarPhysicsCalculator.EngineTorqueCapacityMult(build, out weakTorque);
            return (run.finished ? run.timeFromLaunch : -1f).ToString("F2") + "s 60ft " + run.time60ft.ToString("F2") +
                   " " + run.trapSpeedKmh.ToString("F0") + "km/h " + spec.dynoPeakPowerCv.ToString("F0") + "cv " +
                   build.tune.boostBar.ToString("F2") + "bar " + build.fuel + " risco " + (risk.totalRisk * 100f).ToString("F1") +
                   "% tol " + tol.ToString("F2") + "(" + weakBoost + ") torque " + cap.ToString("F2") + "(" + weakTorque + ") " +
                   spec.massKg.ToString("F0") + "kg\n" + "".PadRight(30) + "haz torque " + run.state.hazardTorque.ToString("F4") +
                   " rpm " + run.state.hazardRpm.ToString("F4") + " knock " + run.state.hazardKnock.ToString("F4") + " boost " +
                   run.state.hazardBoost.ToString("F4") + " turbo " + run.state.hazardTurbo.ToString("F4") + " fuel " + run.state.hazardFuel.ToString("F4") +
                   " | safeBoost " + spec.safeBoostBar.ToString("F2") + " cap " + spec.engineTorqueCapacityKgfm.ToString("F0") + "kgfm peak " +
                   spec.dynoPeakTorqueKgfm.ToString("F0") + "kgfm safeRpm " + spec.safeRpm.ToString("F0") + " L " + (EngineAssembly.Of(build).displacementCc / 1000f).ToString("F2");
        }

        private static string Parts(CarBuild build)
        {
            PartData t = build.GetPart(PartSlot.Turbina);
            PartData tire = build.GetPart(PartSlot.Pneus);
            return "turbina " + (t != null ? t.displayName + " " + SpecialOrders.Summary(t, build.car) : "-") + " · pneu " +
                   (tire != null ? tire.displayName : "-");
        }
    }
}
