using System;
using System.Collections.Generic;
using System.Globalization;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.BalanceSim
{
    public static class Program
    {
        private static GameDatabase db;

        // Conjuntos de peças por componente usados nos cenários (IDs separados por espaço; ver B).
        private const string MioloForjado = "pistoes_forjados bielas_forjadas_i junta_mls";
        private const string MioloForjadoPro = "pistoes_forjados_competicao bielas_forjadas_h virabrequim_forjado bloco_encamisado junta_mls_prisioneiros";
        private const string CabecoteTrabalhado = "cabecote_valvulas_maiores comando_284 molas_duplas";
        private const string CabecoteCompeticao = "cabecote_cnc comando_296 molas_titanio";
        private const string InjecaoFt300 = "modulo_ft300 bicos_80 bomba_alta";
        private const string InjecaoFt600 = "modulo_ft600 bicos_duplos_200 bomba_mecanica";
        private const string CambioPowershift = "cambio_powershift diferencial_reforcado";

        /// <summary>A turbina de 68 mm não tem válvula interna: sem wastegate externa ela ignora o mapa e vai à pressão máxima.</summary>
        private const string TurbinaGrande = "turbina_grande_roletada wastegate_60";

        /// <summary>O que o turbo de rua pede junto. A bi-disco não tem regulagem: só muda o que o cenário compara.</summary>
        private const string ApoioTurbo = "embreagem_bidisco ignicao_bobinas_individuais";

        /// <summary>
        /// Largada de slick passa do que o cárter original segura, e a pista oficial exige gaiola: a de 6 pontos vale
        /// até 5,5 s nos 201 m e 8,5 s nos 402 m.
        /// </summary>
        private const string OleoEGaiola = "carter_seco gaiola_6_pontos";

        /// <summary>O que os bólidos pedem junto. A multidisco só rende regulada para a pista (BuildPresets.TuneClutch ou TuneLaunch).</summary>
        private const string ApoioBolido = "embreagem_multidisco ignicao_capacitiva " + OleoEGaiola;

        /// <summary>Semi-slick a 80% do caminho entre a largura original e a caixa de roda do carro.</summary>
        private const string SemiSlickLargo = "pneu_radial@0.8";

        public static int Main(string[] args)
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            db = StarterCatalog.CreateDatabase();
            if (args.Length > 1 && args[0] == "trace") { Trace(args[1]); return 0; }
            if (args.Length > 0 && args[0] == "stockwarn")
            {
                foreach (CarData car in db.cars)
                    foreach (RaceDistance d in new[] { RaceDistance.M201, RaceDistance.M402 })
                        Report(car.displayName + " " + d, B(car.id), db.GetTrack("velopark"), d);
                return 0;
            }
            if (args.Length > 0 && args[0] == "floor") { Floor(); return 0; }
            if (args.Length > 0 && args[0] == "scen") { Scenarios(); return 0; }
            if (args.Length > 0 && args[0] == "catalog") { Catalog(); return 0; }
            if (args.Length > 0 && args[0] == "career") { Career(); return 0; }
            if (args.Length > 0 && args[0] == "limites") { Limites(); return 0; }
            if (args.Length > 0 && args[0] == "teto") { Teto.Run(db, args); return 0; }
            if (args.Length > 0 && args[0] == "lista-pecas") { ListaPecas.Run(db, args); return 0; }
            if (args.Length > 0 && args[0] == "ganho") { Ganho.Run(db, args); return 0; }
            if (args.Length > 0 && args[0] == "pecas") { Pecas.Run(db, args); return 0; }
            if (args.Length > 0 && args[0] == "pecas-auto") { Pecas.Auto(db, args); return 0; }
            if (args.Length > 0 && args[0] == "pecas-extra") { Pecas.Extra(db, args); return 0; }
            if (args.Length > 0 && args[0] == "carreira-todos") { CarreiraTodos.Run(db, args); return 0; }
            if (args.Length > 0 && args[0] == "custo-corrida") { CustoCorrida.Run(db, args); return 0; }
            if (args.Length > 0 && args[0] == "etapas") { Etapas.Run(db, args); return 0; }
            if (args.Length > 0 && args[0] == "preparacoes") { Preparacoes.Run(db, args); return 0; }
            if (args.Length > 0 && args[0] == "categorias") { Categorias.Run(db, args); return 0; }
            if (args.Length > 0 && args[0] == "grip") { Grip(); return 0; }
            if (args.Length > 0 && args[0] == "launch") { Launch(); return 0; }
            StockTable();
            return 0;
        }

        /// <summary>Limite do miolo original de cada motor, por litro^0,6, e o que cada nível forjado aguenta.</summary>
        private static void Limites()
        {
            foreach (CarData car in db.cars)
            {
                CarBuild b = CarBuild.CreateStock(car, db);
                float l = EngineAssembly.Of(b).displacementCc / 1000f;
                float lim = car.engine.stockInternalsTorqueLimitKgfm;
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(b, db.GetTrack("velopark"));
                Console.WriteLine(car.id.PadRight(26) + " L " + l.ToString("F2") + " turbo " + (car.engine.factoryBoostBar > 0f ? "S" : "-")
                    + " lim " + lim.ToString("F0") + " porL06 " + (lim / (float)Math.Pow(l, 0.6)).ToString("F1")
                    + " stockTq " + spec.dynoPeakTorqueKgfm.ToString("F0") + " safeBar " + car.engine.stockSafeBoostBar.ToString("F2") + " fab " + car.engine.factoryBoostBar.ToString("F2"));
            }
            foreach (PartSlot slot in new[] { PartSlot.Pistoes, PartSlot.Bielas, PartSlot.Virabrequim, PartSlot.Bloco, PartSlot.Junta, PartSlot.Cabecote })
                foreach (PartData p in db.GetParts(slot))
                    Console.WriteLine("  " + slot + " " + p.id.PadRight(30) + " t" + p.tier + " tq " + p.torqueCapacityMult + " boost " + p.boostToleranceMult + " floor1L " + p.torqueFloorKgfmAtOneLiter + " R$" + p.basePriceBRL);
        }

        /// <summary>
        /// O modo antigo da carreira (níveis com chefe, aposta e rivais fixos) saiu com a carreira de 6
        /// níveis × 8 etapas, em que o rival é montado para o tempo do jogador (RivalMatcher).
        /// </summary>
        private static void Career()
        {
            Console.WriteLine("A carreira agora monta o rival para o tempo do jogador (CareerEvents/RivalMatcher): este modo saiu.");
        }

        private static string CareerLine(CarBuild build, TrackData track, RaceDistance distance, float skill)
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            DriverProfile driver = DriverProfile.FromSkill(skill);
            RunResult run = CarPhysicsCalculator.SimulateRun(spec, distance, driver, RunOptions.Prediction());
            BreakdownReport risk = CarPhysicsCalculator.EstimateBreakdown(run.state);
            float total = run.finished ? driver.reactionTimeSec + run.timeFromLaunch : -1f;
            return total.ToString("F2") + "s (" + spec.dynoPeakPowerCv.ToString("F0") + "cv, quebra " + (risk.totalRisk * 100f).ToString("F0") + "%)";
        }

        /// <summary>Imprime o catálogo em tabelas Markdown (usado para manter docs/ARQUITETURA.md em dia).</summary>
        private static void Catalog()
        {
            Console.WriteLine("| Carro | Ano | Tração | Motor | cv | kgfm | kg | Preço (R$) | Degrau |");
            Console.WriteLine("|---|---|---|---|---|---|---|---|---|");
            foreach (CarData c in db.cars)
                Console.WriteLine("| " + c.displayName + " | " + c.year + " | " + c.Drivetrain.ToLabel() + " | " +
                                  c.engine.engineName + (c.engine.factoryTurbo ? " (turbo)" : "") + " | " +
                                  c.engine.nominalPowerCv.ToString("F0") + " | " + c.engine.nominalTorqueKgfm.ToString("F1") + " | " +
                                  c.chassis.curbWeightKg.ToString("F0") + " | " + c.priceBRL + " | " + c.careerTier + " |");

            Console.WriteLine();
            Console.WriteLine("| Slot | Peça | Nível | Preço base (R$) | Desgaste base por puxada |");
            Console.WriteLine("|---|---|---|---|---|");
            foreach (PartData p in db.parts)
                Console.WriteLine("| " + p.slot.ToLabel() + " | " + p.displayName + " | " + p.tier + " | " + p.basePriceBRL + " | " +
                                  (p.baseWearPerRun * 100f).ToString("F2") + "% |");

            Console.WriteLine();
            Console.WriteLine("| Pista | Local | Aderência | Irregularidade | Altitude (m) | Distâncias | Categoria | Queimar largada | Paraquedas acima de | Inscrição / Prêmio (R$) |");
            Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|");
            foreach (TrackData t in db.tracks)
                Console.WriteLine("| " + t.displayName + " | " + t.location + " | " + t.gripCoefficient.ToString("F2") + " | " +
                                  t.bumpiness.ToString("F2") + " | " + t.altitudeM.ToString("F0") + " | " +
                                  (t.supports201 ? "201" : "") + (t.supports201 && t.supports402 ? " e " : "") + (t.supports402 ? "402" : "") + " | " +
                                  (t.enforcesCategories ? "obrigatória" : "livre") + " | " +
                                  (t.redLightDisqualifies ? "desclassifica" : "vale o acordo") + " | " +
                                  t.parachuteRequiredSpeedKmh.ToString("F0") + " km/h | " + t.entryFeeBRL + " / " + t.basePrizeBRL + " |");
        }

        private static void StockTable()
        {
            Console.WriteLine("=== CARROS ORIGINAIS (gasolina, nível do mar, pista grip 0,90) ===");
            Console.WriteLine("{0,-26} {1,6} {2,6} {3,6} {4,6} {5,6} {6,6} {7,7} {8,6} {9,7} {10,6} {11,5} {12,5}",
                "carro", "cvNom", "cv", "kgfNom", "kgfm", "0-100", "60ft", "201m", "km/h", "402m", "km/h", "band", "gear");
            foreach (CarData car in db.cars)
            {
                CarBuild build = CarBuild.CreateStock(car, db);
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, null);
                DynoResult dyno = CarPhysicsCalculator.ComputeDyno(spec);
                var driver = DriverProfile.Ideal();
                driver.optimizeLaunch = true;
                RunResult run = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M402, driver, RunOptions.Prediction());
                float t100 = ZeroTo100(spec, driver);
                RunState st = run.state;
                Console.WriteLine("{0,-26} {1,6:0} {2,6:0} {3,6:0.0} {4,6:0.0} {5,6:0.0} {6,6:0.00} {7,7:0.00} {8,6:0} {9,7:0.00} {10,6:0} {11,5:0.00} {12,5}",
                    car.displayName, car.engine.nominalPowerCv, dyno.peakPowerCv, car.engine.nominalTorqueKgfm, dyno.peakTorqueKgfm,
                    t100, run.time60ft, run.time201, run.speed201Kmh, run.elapsedTime, run.trapSpeedKmh,
                    st.powerBandTime / st.time, st.gear);
            }
        }

        private static void Trace(string carId)
        {
            CarBuild build = CarBuild.CreateStock(db.GetCar(carId), db);
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, null);
            var driver = DriverProfile.Ideal();
            float launch = CarPhysicsCalculator.FindBestLaunchRpm(spec, driver);
            bool lift;
            Console.WriteLine("launch rpm {0}  mu {1:0.000}  Fmax {2:0} N  mass {3}", launch, spec.muPeak,
                CarPhysicsCalculator.TractionLimitN(spec, spec.muPeak, out lift), spec.massKg);
            if (spec.hasTwoStep) spec.twoStepRpm = launch;
            RunState st = CarPhysicsCalculator.CreateRunState(spec, RaceDistance.M402, RunOptions.Prediction());
            int n = 0;
            for (int i = 0; i < 20000 && !st.finished; i++)
            {
                DriverInput input = CarPhysicsCalculator.ComputeAutoInput(spec, st, driver, launch);
                CarPhysicsCalculator.Step(spec, st, input, PhysicsConstants.FixedDt);
                if (st.launched && n++ % 12 == 0 && st.time < 6f)
                    Console.WriteLine("t {0,5:0.00} x {1,6:0.0} v {2,5:0.0} a {3,5:0.00}g rpm {4,5:0} g{5} thr {6:0.00} slip {7:0.00} boost {8:0.00}",
                        st.time, st.distanceM, st.SpeedKmh, st.AccelG, st.rpm, st.gear, st.throttle, st.slip, st.boostBar);
            }
        }

        /// <summary>
        /// Pé no fundo (como o jogador agora corre): para carros fracos e fortes, cada pneu com a
        /// calibragem ideal, 30% abaixo e 30% acima. Mostra 60 pés, ET, final e quanto patinou.
        /// </summary>
        private static void Grip()
        {
            var cars = new List<KeyValuePair<string, Func<string, CarBuild>>>
            {
                new KeyValuePair<string, Func<string, CarBuild>>("Fusqueta original", t => B("fusqueta_1600", t)),
                new KeyValuePair<string, Func<string, CarBuild>>("Voyageira original", t => B("voyageira_gl", t)),
                new KeyValuePair<string, Func<string, CarBuild>>("Kadettão original", t => B("kadettao_gsi", t)),
                new KeyValuePair<string, Func<string, CarBuild>>("Golzera turbo 1,0", t => Golzera(1.0f, t)),
                new KeyValuePair<string, Func<string, CarBuild>>("Golzera turbo 1,8", t => Golzera(1.8f, t)),
                new KeyValuePair<string, Func<string, CarBuild>>("Opalão bólido", t => Bolido(t)),
            };
            string[] tires = { "pneu_rua", "pneu_radial", SemiSlickLargo, "pneu_slick" };
            foreach (string trackId in new[] { "velopark", "reta_011" })
            {
                TrackData track = db.GetTrack(trackId);
                Console.WriteLine();
                Console.WriteLine("== " + track.displayName + " 201 m, pé no fundo ==");
                foreach (var entry in cars)
                {
                    Console.WriteLine(entry.Key);
                    foreach (string tire in tires)
                    {
                        string line = "   " + tire.PadRight(18);
                        foreach (float factor in new[] { 0.7f, 1f, 1.3f })
                        {
                            CarBuild b = entry.Value(tire);
                            // Embreagem regulada com a calibragem ideal: entre as colunas só muda a calibragem.
                            BuildPresets.TuneClutch(b, track);
                            b.tune.tirePressurePsi *= factor;
                            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(b, track);
                            RunResult r = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201,
                                DriverProfile.Ideal(), RunOptions.Prediction());
                            RunState st = r.state;
                            float spin = st.time > 0f ? st.spinTime / Math.Max(0.01f, r.timeFromLaunch) : 0f;
                            line += string.Format(CultureInfo.InvariantCulture, " | {0,4:F0}psi 60ft {1:F2} ET {2:F2} {3,3:F0}km/h spin {4,3:F0}%",
                                b.tune.tirePressurePsi, r.time60ft, r.elapsedTime, r.trapSpeedKmh, spin * 100f);
                        }
                        Console.WriteLine(line);
                    }
                }
            }
        }

        /// <summary>
        /// Pressão de largada: o mesmo carro com a pressão cheia na largada (só o giro do two-step e a
        /// embreagem acertados) contra o acerto de largada completo (embreagem, giro e pressão), em pistas
        /// com e sem preparo.
        /// </summary>
        private static void Launch()
        {
            var cars = new List<KeyValuePair<string, Func<string, CarBuild>>>
            {
                new KeyValuePair<string, Func<string, CarBuild>>("Golzera turbo 1,8", t => Golzera(1.8f, t)),
                new KeyValuePair<string, Func<string, CarBuild>>("Opalão bólido", t => Bolido(t)),
            };
            string[] tires = { "pneu_rua", "pneu_radial", SemiSlickLargo, "pneu_slick" };
            foreach (string trackId in new[] { "velopark", "reta_011" })
            {
                TrackData track = db.GetTrack(trackId);
                Console.WriteLine();
                Console.WriteLine("== " + track.displayName + " 201 m ==");
                foreach (var entry in cars)
                {
                    Console.WriteLine(entry.Key);
                    foreach (string tire in tires)
                    {
                        CarBuild full = entry.Value(tire);
                        BuildPresets.TuneClutch(full, track);
                        VehicleSpec fullSpec = CarPhysicsCalculator.BuildSpec(full, track);
                        full.tune.twoStepRpm = CarPhysicsCalculator.FindBestLaunchRpm(fullSpec, DriverProfile.Ideal());
                        RunResult a = Run201(full, track);

                        CarBuild tuned = entry.Value(tire);
                        var watch = System.Diagnostics.Stopwatch.StartNew();
                        BuildPresets.TuneLaunch(tuned, track);
                        watch.Stop();
                        RunResult b = Run201(tuned, track);

                        Console.WriteLine(string.Format(CultureInfo.InvariantCulture,
                            "   {0,-18} cheia {1:F2} bar @{2,4:F0}: 60ft {3:F2} ET {4:F2} spin {5,3:F0}%  |  largada {6:F2} bar @{7,4:F0}: 60ft {8:F2} ET {9:F2} spin {10,3:F0}%  ({11} ms)",
                            tire, full.tune.boostBar, full.tune.twoStepRpm, a.time60ft, a.elapsedTime, Spin(a) * 100f,
                            tuned.tune.EffectiveLaunchBoostBar, tuned.tune.twoStepRpm, b.time60ft, b.elapsedTime, Spin(b) * 100f,
                            watch.ElapsedMilliseconds));
                    }
                }
            }
        }

        private static RunResult Run201(CarBuild build, TrackData track)
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            return CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, DriverProfile.Ideal(), RunOptions.Prediction());
        }

        private static float Spin(RunResult r)
        {
            return r.state.spinTime / Math.Max(0.01f, r.timeFromLaunch);
        }

        private static CarBuild Golzera(float boost, string tire)
        {
            CarBuild b = B("golzera_quadrado_ap", InjecaoFt300, ApoioTurbo, "turbina_media", "cambio_forjado", MioloForjado, tire);
            b.fuel = FuelType.Etanol;
            b.tune.boostBar = boost;
            b.tune.twoStepRpm = 4500f;
            return b;
        }

        private static CarBuild Bolido(string tire)
        {
            CarBuild b = B("opalao_4100", MioloForjadoPro, ApoioBolido, CabecoteCompeticao, InjecaoFt600,
                TurbinaGrande, CambioPowershift, "suspensao_drag", tire);
            b.fuel = FuelType.Metanol;
            b.tune.boostBar = 2.5f;
            b.tune.revLimitRpm = 7500f;
            b.tune.twoStepRpm = 4500f;
            return b;
        }

        /// <summary>
        /// Carro original com as peças por cima. Cada item é um ID do catálogo ou um conjunto de IDs separados por
        /// espaço; pneu com "@fração" vem na largura entre a original (0) e a caixa de roda (1). No carro
        /// carburado, a primeira peça de injeção traz a conversão junto.
        /// </summary>
        private static CarBuild B(string carId, params string[] partIds)
        {
            CarBuild b = CarBuild.CreateStock(db.GetCar(carId), db);
            foreach (string id in string.Join(" ", partIds).Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                PartData part = Find(id, b.car);
                if (part == null) throw new Exception("peca " + id);
                if (InductionRules.NeedsInjection(part) && !InductionRules.IsInjected(b.car, b.GetPart(PartSlot.Admissao)) &&
                    !b.Install(db.GetPart(InductionRules.ConversionId)))
                    throw new Exception("install " + InductionRules.ConversionId);
                if (!b.Install(part)) throw new Exception("install " + id);
            }
            return b;
        }

        private static PartData Find(string id, CarData car)
        {
            int at = id.IndexOf('@');
            if (at < 0) return db.GetPart(id);
            PartData tire = db.GetPart(id.Substring(0, at));
            float fraction = float.Parse(id.Substring(at + 1), CultureInfo.InvariantCulture);
            return tire == null ? null : db.GetTireSize(tire, TireSizes.WidthAtFraction(car, tire, fraction));
        }

        private static void Report(string label, CarBuild b, TrackData track, RaceDistance d, bool warnings = true)
        {
            PerformanceSummary sum = CarPhysicsCalculator.Evaluate(b, track, d);
            RunResult r = sum.predictedRun;
            RunState st = r.state;
            Console.WriteLine("{0,-44} {1,5:0}cv {2,5:0.0}kgfm fb{3,5:0} | 60ft {4:0.00} ET {5,6:0.00} @ {6,4:0} km/h L{7,5:0} g{8} rpm{9,5:0} band {10:0.00} | risco {11,3:0}% (mot {12:0}% cx {13:0}%) estr {14:0.00} {15}",
                label, sum.dyno.peakPowerCv, sum.dyno.peakTorqueKgfm, sum.dyno.fullBoostRpm, r.time60ft, r.elapsedTime, r.trapSpeedKmh,
                r.launchRpm, st.gear, st.rpm, st.powerBandTime / Math.Max(st.time, 0.01f),
                sum.breakdown.totalRisk * 100, sum.breakdown.engineRisk * 100, sum.breakdown.gearboxRisk * 100,
                sum.breakdown.peakEngineStress, sum.category);
            if (warnings)
                foreach (BuildWarning w in sum.warnings)
                    Console.WriteLine("      [{0}] {1}: {2}", w.severity, w.type, w.message);
        }

        private static void Floor()
        {
            CarBuild b = B("golzera_quadrado_ap", MioloForjado, InjecaoFt300, ApoioTurbo, "turbina_media", "cambio_forjado", "suspensao_rosca", "pneu_radial");
            b.fuel = FuelType.Etanol; b.tune.boostBar = 1.8f; b.tune.twoStepRpm = 4500;
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(b, db.GetTrack("velopark"));
            var driver = new DriverProfile { throttleControl = 0 };
            RunState st = CarPhysicsCalculator.CreateRunState(spec, RaceDistance.M201, RunOptions.Prediction());
            int n = 0;
            for (int i = 0; i < 20000 && !st.finished; i++)
            {
                DriverInput input = CarPhysicsCalculator.ComputeAutoInput(spec, st, driver, 4500);
                CarPhysicsCalculator.Step(spec, st, input, PhysicsConstants.FixedDt);
                if (st.launched && n++ % 6 == 0 && st.time < 4.5f)
                    Console.WriteLine("t {0,5:0.00} x {1,6:0.0} v {2,5:0.0} a {3,5:0.00}g rpm {4,5:0} g{5} thr {6:0.00} slip {7:0.00} boost {8:0.00} lim {9} sh {10:0.00}",
                        st.time, st.distanceM, st.SpeedKmh, st.AccelG, st.rpm, st.gear, st.throttle, st.slip, st.boostBar, st.onLimiter ? 1 : 0, st.shiftTimer);
            }
        }

        private static void Scenarios()
        {
            TrackData velo = db.GetTrack("velopark");
            TrackData cwb = db.GetTrack("curitiba_aic");
            TrackData reta = db.GetTrack("reta_011");
            TrackData lon = db.GetTrack("londrina");

            Console.WriteLine("\n--- A. Turbina x motor pequeno (Chevettão 1.4, etanol, 1.2 bar, 201 m Velopark)");
            foreach (string t in new[] { "turbina_pequena", "turbina_media", TurbinaGrande })
            {
                CarBuild b = B("chevettao_tubarao", MioloForjado, InjecaoFt300, ApoioTurbo, t, "pneu_radial");
                b.fuel = FuelType.Etanol; b.tune.boostBar = 1.2f; b.tune.twoStepRpm = 4500;
                Report(t, b, velo, RaceDistance.M201);
            }
            Console.WriteLine("\n--- A2. Mesmas turbinas no Opalão 4100 (etanol, 1.2 bar)");
            foreach (string t in new[] { "turbina_pequena", "turbina_media", TurbinaGrande })
            {
                CarBuild b = B("opalao_4100", MioloForjado, InjecaoFt300, ApoioTurbo, t, SemiSlickLargo, "cambio_forjado");
                b.fuel = FuelType.Etanol; b.tune.boostBar = 1.2f; b.tune.twoStepRpm = 3000;
                Report(t, b, velo, RaceDistance.M201);
            }

            Console.WriteLine("\n--- B. Miolo original x pressão (Golzera AP, turbina média, etanol)");
            foreach (float boost in new[] { 0.6f, 1.0f, 1.4f, 1.8f, 2.2f })
            {
                CarBuild b = B("golzera_quadrado_ap", InjecaoFt300, ApoioTurbo, "turbina_media", SemiSlickLargo, "cambio_forjado");
                b.fuel = FuelType.Etanol; b.tune.boostBar = boost; b.tune.twoStepRpm = 4500;
                Report("original " + boost + " bar", b, velo, RaceDistance.M201, boost > 1.7f);
            }
            foreach (float boost in new[] { 1.4f, 2.2f })
            {
                CarBuild b = B("golzera_quadrado_ap", MioloForjado, InjecaoFt300, ApoioTurbo, "turbina_media", SemiSlickLargo, "cambio_forjado");
                b.fuel = FuelType.Etanol; b.tune.boostBar = boost; b.tune.twoStepRpm = 4500;
                Report("forjado " + boost + " bar", b, velo, RaceDistance.M201, false);
            }
            {
                CarBuild b = B("golzera_quadrado_ap", InjecaoFt300, ApoioTurbo, "turbina_media", SemiSlickLargo, "cambio_forjado");
                b.fuel = FuelType.GasolinaPremium; b.tune.boostBar = 1.4f; b.tune.ignitionTimingDeg = 4;
                Report("gasolina 1.4 bar +4 graus", b, velo, RaceDistance.M201);
            }

            Console.WriteLine("\n--- C. Pneu x potência (Golzera AP forjado, média 1.8 bar, etanol, 201 m Velopark)");
            foreach (string t in new[] { "pneu_rua", "pneu_radial", SemiSlickLargo, "pneu_slick" })
            {
                CarBuild b = B("golzera_quadrado_ap", MioloForjado, InjecaoFt300, ApoioTurbo, "turbina_media", "cambio_forjado", "suspensao_rosca", t);
                b.fuel = FuelType.Etanol; b.tune.boostBar = 1.8f; b.tune.twoStepRpm = 4500;
                Report(t, b, velo, RaceDistance.M201);
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(b, velo);
                RunResult fl = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, new DriverProfile { throttleControl = 0 }, RunOptions.Prediction());
                Console.WriteLine("      pe no fundo: 60ft {0:0.00} ET {1:0.00} spinLow {2:0.00}", fl.time60ft, fl.elapsedTime, fl.state.spinTimeLowGears / fl.state.lowGearTime);
            }

            Console.WriteLine("\n--- D. Relação (Kadettão aspirado com câmbio forjado) 201 m e 402 m");
            foreach (float f in new[] { 0.65f, 0.8f, 1.0f, 1.2f, 1.45f })
            {
                CarBuild b = B("kadettao_gsi", "cambio_forjado");
                b.tune.finalDrive = b.car.gearbox.finalDrive * f;
                Report("final x" + f + " 201", b, velo, RaceDistance.M201);
                Report("final x" + f + " 402", b, velo, RaceDistance.M402, false);
            }

            Console.WriteLine("\n--- E. Combustíveis (Golzera AP forjado pro, média 1.6 bar, inj pro, slick)");
            foreach (FuelType f in new[] { FuelType.GasolinaPremium, FuelType.Etanol, FuelType.Metanol, FuelType.Nitrometano })
            {
                CarBuild b = B("golzera_quadrado_ap", MioloForjadoPro, ApoioBolido, InjecaoFt600, "turbina_media", CambioPowershift, "suspensao_drag", "pneu_slick");
                b.fuel = f; b.tune.boostBar = 1.6f; b.tune.twoStepRpm = 5000;
                BuildPresets.TuneLaunch(b, velo);
                Report(f.ToString(), b, velo, RaceDistance.M201);
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(b, velo);
                RunResult r = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, RunOptions.Prediction());
                WearReport w = CarPhysicsCalculator.ComputeWear(spec, r);
                Console.WriteLine("      desgaste %: pistoes {0:0.00} cab {1:0.00} turbo {2:0.00} bicos {3:0.00} cx {4:0.00} susp {5:0.00} pneu {6:0.00}",
                    w.wearBySlot[(int)PartSlot.Pistoes] * 100, w.wearBySlot[(int)PartSlot.Cabecote] * 100, w.wearBySlot[(int)PartSlot.Turbina] * 100, w.wearBySlot[(int)PartSlot.Bicos] * 100, w.wearBySlot[(int)PartSlot.Cambio] * 100, w.wearBySlot[(int)PartSlot.Suspensao] * 100, w.wearBySlot[(int)PartSlot.Pneus] * 100);
            }
            {
                CarBuild b = B("golzera_quadrado_ap");
                b.fuel = FuelType.Metanol;
                Report("metanol com injecao original", b, velo, RaceDistance.M201);
                b.fuel = FuelType.Etanol;
                Report("etanol original", b, velo, RaceDistance.M201, false);
                b.fuel = FuelType.GasolinaPremium;
                Report("gasolina original", b, velo, RaceDistance.M201, false);
            }

            Console.WriteLine("\n--- F. Altitude (Kadettão original e Lancerão) Velopark x Curitiba 402");
            Report("Kadett Velopark", B("kadettao_gsi"), velo, RaceDistance.M402, false);
            Report("Kadett Curitiba", B("kadettao_gsi"), cwb, RaceDistance.M402, false);
            Report("Evo Velopark", B("lancerao_evo"), velo, RaceDistance.M402, false);
            Report("Evo Curitiba", B("lancerao_evo"), cwb, RaceDistance.M402, false);

            Console.WriteLine("\n--- G. Pista (Opalão turbo slick) Velopark x Londrina x Reta 011, suspensão");
            foreach (string susp in new[] { "suspensao_original", "suspensao_rosca", "suspensao_drag" })
                foreach (TrackData tr in new[] { velo, lon, reta })
                {
                    CarBuild b = B("opalao_4100", MioloForjado, InjecaoFt300, ApoioTurbo, TurbinaGrande, "cambio_forjado", "pneu_slick", susp);
                    b.fuel = FuelType.Etanol; b.tune.boostBar = 1.5f; b.tune.twoStepRpm = 3500;
                    Report(susp + " " + tr.id, b, tr, RaceDistance.M201, tr == reta && susp == "suspensao_original");
                }

            Console.WriteLine("\n--- H. Bólidos");
            {
                CarBuild b = B("golzera_quadrado_ap", MioloForjadoPro, ApoioBolido, CabecoteCompeticao, InjecaoFt600, TurbinaGrande, CambioPowershift, "suspensao_drag", "pneu_slick");
                b.fuel = FuelType.Metanol; b.tune.boostBar = 2.8f; b.tune.revLimitRpm = 9000; b.tune.twoStepRpm = 6500;
                BuildPresets.TuneLaunch(b, velo);
                Report("DTA Golzera AP metanol 2.8", b, velo, RaceDistance.M201);
                Report("DTA Golzera AP metanol 2.8 402", b, velo, RaceDistance.M402, false);
            }
            {
                CarBuild b = B("opalao_4100", MioloForjadoPro, ApoioBolido, CabecoteCompeticao, InjecaoFt600, TurbinaGrande, CambioPowershift, "suspensao_drag", "pneu_slick");
                b.fuel = FuelType.Metanol; b.tune.boostBar = 2.5f; b.tune.revLimitRpm = 7500; b.tune.twoStepRpm = 4500;
                BuildPresets.TuneLaunch(b, velo);
                Report("TTA Opalao metanol 2.5", b, velo, RaceDistance.M201);
                Report("TTA Opalao metanol 2.5 402", b, velo, RaceDistance.M402, false);
            }
            {
                CarBuild b = B("godzilla_gt_erre", MioloForjado, CabecoteTrabalhado, InjecaoFt600, ApoioTurbo, OleoEGaiola, TurbinaGrande, "cambio_forjado", "suspensao_drag", "pneu_slick");
                b.fuel = FuelType.Etanol; b.tune.boostBar = 2.0f; b.tune.twoStepRpm = 4500;
                Report("Godzilla 1000cv etanol 2.0", b, velo, RaceDistance.M402);
            }
            {
                CarBuild b = B("fusqueta_1600", MioloForjado, CabecoteTrabalhado, InjecaoFt300, ApoioTurbo, "turbina_media", "cambio_forjado", "suspensao_drag", "pneu_slick");
                b.fuel = FuelType.Etanol; b.tune.boostBar = 1.5f; b.tune.twoStepRpm = 4500;
                Report("Fusqueta turbo 1.5", b, velo, RaceDistance.M201);
            }

            Console.WriteLine("\n--- I. Monte Carlo de quebra x risco estimado");
            {
                CarBuild b = B("golzera_quadrado_ap", InjecaoFt300, ApoioTurbo, "turbina_media", SemiSlickLargo, "cambio_forjado");
                b.fuel = FuelType.Etanol; b.tune.boostBar = 1.4f; b.tune.twoStepRpm = 4500;
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(b, velo);
                BreakdownReport est = CarPhysicsCalculator.EstimateBreakdown(spec, RaceDistance.M201);
                int dnf = 0; var causes = new Dictionary<FailureType, int>(); float sumDist = 0;
                for (int seed = 1; seed <= 2000; seed++)
                {
                    RunResult r = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, null, RunOptions.Race(seed, -1f));
                    if (!r.finished) { dnf++; sumDist += r.failureDistanceM; causes[r.failure] = causes.TryGetValue(r.failure, out int c) ? c + 1 : 1; }
                }
                Console.WriteLine("estimado {0:0.0}%  simulado {1:0.0}%  dist media quebra {2:0} m", est.totalRisk * 100, dnf / 20f, dnf > 0 ? sumDist / dnf : 0);
                foreach (var kv in causes) Console.WriteLine("   {0}: {1}", kv.Key, kv.Value);
            }
        }

        public static float ZeroTo100(VehicleSpec spec, DriverProfile driver)
        {
            float launch = CarPhysicsCalculator.FindBestLaunchRpm(spec, driver);
            float saved = spec.twoStepRpm;
            if (spec.hasTwoStep) spec.twoStepRpm = launch;
            RunState st = CarPhysicsCalculator.CreateRunState(spec, RaceDistance.M402, RunOptions.Prediction());
            float result = -1f;
            for (int i = 0; i < 20000; i++)
            {
                DriverInput input = CarPhysicsCalculator.ComputeAutoInput(spec, st, driver, launch);
                CarPhysicsCalculator.Step(spec, st, input, PhysicsConstants.FixedDt);
                if (st.speedMs * 3.6f >= 100f) { result = st.time; break; }
            }
            spec.twoStepRpm = saved;
            return result;
        }
    }
}
