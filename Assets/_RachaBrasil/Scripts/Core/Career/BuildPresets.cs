using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Career
{
    /// <summary>Níveis de preparação prontos: os adversários da carreira e os atalhos da Corrida Rápida.</summary>
    public enum CarPrep
    {
        Original = 0,
        /// <summary>Aspirado leve: comando, suspensão de rosca e radial.</summary>
        Mexido = 1,
        /// <summary>Aspirado no limite: cabeçote trabalhado, injeção programável, álcool.</summary>
        AspiradoForte = 2,
        /// <summary>Turbo com pressão baixa, miolo e câmbio forjados e radial.</summary>
        TurboDeRua = 3,
        /// <summary>Turbo com pressão alta, cabeçote e câmbio preparados.</summary>
        TurboForte = 4,
        /// <summary>
        /// Entre o turbo forte e o bólido: drag radial (ou slick), 2,3 a 2,4 bar, turbina de 60 a 68 mm, miolo de
        /// competição e metanol.
        /// </summary>
        TurboDePista = 5,
        /// <summary>Tudo no máximo: slick, metanol, turbina grande.</summary>
        Bolido = 6
    }

    /// <summary>
    /// Classe de um evento, na ordem da carreira: aspirado, Turbo C, Turbo B, Turbo A. A categoria oficial
    /// (DA, TA, DTC, TTB...) sai dela mais a tração do carro.
    /// </summary>
    public enum EventClass
    {
        /// <summary>No Prep: entra qualquer carro inteiro.</summary>
        Livre = 0,
        Aspirado = 1,
        /// <summary>Turbo de entrada: pneu até 215 mm sem drag radial, câmbio em H, uma turbina de bucha.</summary>
        TurboC = 2,
        /// <summary>Turbo intermediário (a antiga Turbo Radial): sem slick, uma turbina, sem sequencial.</summary>
        TurboB = 3,
        /// <summary>Turbo de ponta (a antiga Turbo Slick): slick, nitro, billet e nitrometano liberados.</summary>
        TurboA = 4
    }

    /// <summary>Monta carros preparados a partir do carro de fábrica.</summary>
    /// <summary>
    /// A montagem de um carro pronto (<see cref="BuildPresets.StartCreate"/>) feita aos pedaços. A tela chama
    /// <see cref="Step"/> uns milissegundos por quadro até ele devolver false; aí <see cref="Build"/> está pronto.
    /// </summary>
    public sealed class PresetJob
    {
        private readonly IEnumerator<float> steps;
        private readonly CarBuild build;
        private readonly bool quick;

        internal PresetJob(CarBuild build, IEnumerator<float> steps, bool quick)
        {
            this.build = build;
            this.steps = steps;
            this.quick = quick;
        }

        /// <summary>O carro, pronto só depois de <see cref="Done"/>.</summary>
        public CarBuild Build { get { return build; } }
        /// <summary>Quanto da conta já foi (0 a 1, aproximado).</summary>
        public float Progress { get; private set; }
        public bool Done { get; private set; }

        /// <summary>Faz mais um pedaço. Devolve false quando o carro ficou pronto.</summary>
        public bool Step()
        {
            if (Done) return false;
            // O acerto grosso só vale enquanto este carro está na conta (outro acerto pode rodar entre dois pedaços).
            bool more;
            bool before = BuildPresets.QuickTune;
            BuildPresets.QuickTune = quick;
            try
            {
                more = steps.MoveNext();
            }
            finally
            {
                BuildPresets.QuickTune = before;
            }

            if (more)
            {
                Progress = steps.Current;
                return true;
            }

            Done = true;
            Progress = 1f;
            return false;
        }

        public void RunToEnd()
        {
            while (Step()) { }
        }
    }

    public static class BuildPresets
    {

        public static string ToLabel(this CarPrep prep)
        {
            switch (prep)
            {
                case CarPrep.Mexido: return "Mexido";
                case CarPrep.AspiradoForte: return "Aspirado forte";
                case CarPrep.TurboDeRua: return "Turbo de rua";
                case CarPrep.TurboForte: return "Turbo forte";
                case CarPrep.TurboDePista: return "Turbo de pista";
                case CarPrep.Bolido: return "Bólido";
                default: return "Original";
            }
        }

        public static string ToLabel(this EventClass eventClass)
        {
            switch (eventClass)
            {
                case EventClass.Aspirado: return "Aspirados (DA/TA)";
                case EventClass.TurboC: return "Turbo C (DTC/TTC)";
                case EventClass.TurboB: return "Turbo B (DTB/TTB)";
                case EventClass.TurboA: return "Turbo A (DTA/TTA)";
                default: return "Livre (No Prep)";
            }
        }

        /// <summary>
        /// A preparação que cabe na classe: no máximo o aspirado forte na Aspirado; no mínimo o turbo de rua nas
        /// classes turbo (o carro turbo de fábrica fica com a turbina dele em qualquer preparação).
        /// </summary>
        public static CarPrep PrepForClass(CarPrep prep, EventClass eventClass, CarData car)
        {
            if (eventClass == EventClass.Aspirado && prep > CarPrep.AspiradoForte) return CarPrep.AspiradoForte;
            if (eventClass.IsTurbo() && prep < CarPrep.TurboDeRua && !car.engine.factoryTurbo) return CarPrep.TurboDeRua;
            return prep;
        }

        /// <summary>A classe é de carro turbo (Turbo C, B ou A)?</summary>
        public static bool IsTurbo(this EventClass eventClass)
        {
            return eventClass == EventClass.TurboC || eventClass == EventClass.TurboB || eventClass == EventClass.TurboA;
        }

        /// <summary>A categoria oficial da classe na tração do carro (Livre na classe Livre).</summary>
        public static RaceCategory CategoryFor(this EventClass eventClass, DrivetrainType drivetrain)
        {
            bool front = drivetrain == DrivetrainType.FWD;
            switch (eventClass)
            {
                case EventClass.Aspirado: return front ? RaceCategory.DA : RaceCategory.TA;
                case EventClass.TurboC: return CategoryRules.TurboCategory(1, front);
                case EventClass.TurboB: return CategoryRules.TurboCategory(2, front);
                case EventClass.TurboA: return CategoryRules.TurboCategory(3, front);
                default: return RaceCategory.Livre;
            }
        }

        /// <summary>
        /// Carro novo com a preparação pedida. Se <paramref name="eventClass"/> for uma classe
        /// oficial, a preparação é ajustada para caber na regra (sem turbo em Aspirado; na Turbo C pneu até
        /// 215 mm, câmbio em H e turbina de bucha; na Turbo B drag radial no lugar do slick, uma turbina e
        /// sem sequencial; veja <see cref="FitClass"/>). Com <paramref name="track"/>, a largada e o ponto já saem acertados para a pista
        /// e a <paramref name="distance"/> do evento.
        /// </summary>
        public static CarBuild Create(GameDatabase database, CarData car, CarPrep prep,
            EventClass eventClass = EventClass.Livre, TrackData track = null, RaceDistance distance = RaceDistance.M201)
        {
            PresetJob job = StartCreate(database, car, prep, eventClass, track, distance);
            job.RunToEnd();
            return job.Build;
        }

        /// <summary>
        /// O mesmo carro de <see cref="Create"/>, montado aos pedaços: cada <see cref="PresetJob.Step"/> faz uma
        /// parte da conta (uma encomenda, um acerto de largada), para a tela não travar enquanto o adversário é
        /// montado. A conta e a ordem são as mesmas: o carro sai igual.
        /// </summary>
        /// <param name="quick">
        /// Acerto grosso de largada e de embreagem (umas quatro vezes mais barato; o carro pode ficar alguns
        /// centésimos atrás do acerto completo). Para o adversário da carreira, que é levado ao tempo da etapa
        /// depois de montado. A margem de segurança e a pressão dentro do risco valem igual.
        /// </param>
        public static PresetJob StartCreate(GameDatabase database, CarData car, CarPrep prep,
            EventClass eventClass = EventClass.Livre, TrackData track = null, RaceDistance distance = RaceDistance.M201,
            bool quick = false)
        {
            CarBuild build = CarBuild.CreateStock(car, database);
            return new PresetJob(build, CreateSteps(database, build, car, prep, eventClass, track, distance), quick);
        }

        /// <summary>Ligado pelo <see cref="PresetJob"/> só durante a conta de um carro de acerto grosso.</summary>
        [System.ThreadStatic] internal static bool QuickTune;

        /// <summary>Os pedaços de <see cref="Create"/>; cada valor é o quanto da conta já foi (0 a 1, aproximado).</summary>
        private static IEnumerator<float> CreateSteps(GameDatabase database, CarBuild build, CarData car, CarPrep prep,
            EventClass eventClass, TrackData track, RaceDistance distance)
        {
            Apply(database, build, prep, eventClass);
            // As encomendas seguem a preparação que coube na classe (o aspirado não encomenda turbina).
            prep = PrepForClass(prep, eventClass, car);
            var ordered = new int[1];
            int done = 0;
            foreach (bool unused in OrderSpecialPartsSteps(database, build, prep, track, distance, eventClass, ordered))
                yield return PhaseProgress(0f, 0.4f, ++done);
            if (ordered[0] > 0 && prep > CarPrep.Original)
            {
                // A encomenda pode subir a potência (turbina, virabrequim): bicos, bomba e embreagem conferidos de novo.
                if (prep >= CarPrep.AspiradoForte) EnoughFuel(database, build);
                StrongEnoughClutch(database, build);
            }

            done = 0;
            foreach (bool unused in TuneForTrackSteps(build, track, distance, null))
                yield return PhaseProgress(0.4f, 0.75f, ++done);
            if (FitRequiredCage(database, build, track, distance))
            {
                done = 0;
                foreach (bool unused in TuneForTrackSteps(build, track, distance, null))
                    yield return PhaseProgress(0.75f, 1f, ++done);
            }
        }

        /// <summary>Avanço dentro de uma fase de tamanho desconhecido: anda rápido no começo e nunca passa do fim dela.</summary>
        private static float PhaseProgress(float from, float to, int stepsDone)
        {
            return from + (to - from) * (1f - 1f / (1f + stepsDone * 0.25f));
        }

        /// <summary>
        /// Nas pistas oficiais, monta a gaiola que o tempo previsto exige (a mais leve do nível) para a puxada
        /// não ser desclassificada. Devolve true se trocou a gaiola.
        /// </summary>
        public static bool FitRequiredCage(GameDatabase database, CarBuild build, TrackData track, RaceDistance distance)
        {
            if (track == null || !track.enforcesCategories) return false;
            if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;
            bool changed = false;
            for (int attempt = 0; attempt < 3; attempt++)
            {
                RunResult run = CarPhysicsCalculator.Evaluate(build, track, distance).predictedRun;
                if (!run.finished) return changed;
                int required = CategoryRules.RequiredCageLevel(run.elapsedTime, distance);
                if (required <= build.CageLevel) return changed;

                PartData lightest = null;
                foreach (PartData cage in database.GetParts(PartSlot.Gaiola))
                {
                    if (cage.cageLevel < required || !build.CanInstall(cage, out _)) continue;
                    if (lightest == null || cage.cageLevel < lightest.cageLevel ||
                        (cage.cageLevel == lightest.cageLevel && cage.weightDeltaKg < lightest.weightDeltaKg))
                        lightest = cage;
                }

                if (lightest == null || !build.Install(lightest)) return changed;
                changed = true;
            }

            return changed;
        }

        /// <summary>
        /// Acerto automático completo de um carro pronto (rival ou preparação da Corrida Rápida) para a
        /// pista: largada, ponto e pressão, sempre com a margem de segurança de <see cref="TuneSafety"/>.
        /// A pressão do pacote baixa até o risco de quebra caber na margem. Devolve o que não deu para
        /// acertar com margem (a peça que não deixa); lista vazia se ficou tudo dentro.
        /// </summary>
        public static List<BuildWarning> TuneForTrack(CarBuild build, TrackData track, RaceDistance distance = RaceDistance.M201)
        {
            var warnings = new List<BuildWarning>();
            foreach (bool unused in TuneForTrackSteps(build, track, distance, warnings)) { }
            return warnings;
        }

        /// <summary>
        /// <see cref="TuneForTrack"/> aos pedaços (um por acerto de largada, de embreagem ou de pressão). O que não
        /// deu para acertar com margem entra em <paramref name="warnings"/>, se a lista for passada.
        /// </summary>
        private static IEnumerable<bool> TuneForTrackSteps(CarBuild build, TrackData track, RaceDistance distance,
            List<BuildWarning> warnings)
        {
            if (track == null) yield break;
            if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;
            foreach (bool step in TuneLaunchSteps(build, track, distance)) yield return step;
            bool timingChanged = TuneTiming(build, track, distance);
            yield return true;
            if (timingChanged)
                foreach (bool step in TuneLaunchSteps(build, track, distance)) yield return step;
            if (LimitBoost(build, track, distance))
            {
                TuneTiming(build, track, distance);
                LimitBoost(build, track, distance);
                yield return true;
                foreach (bool step in TuneLaunchSteps(build, track, distance)) yield return step;
                // A largada nova pode levar o risco de volta para cima da margem: confere de novo.
                for (int pass = 0; pass < 3 && LimitBoost(build, track, distance); pass++)
                    foreach (bool step in TuneLaunchSteps(build, track, distance)) yield return step;
                foreach (bool step in RetuneLaunchFromScratchSteps(build, track, distance)) yield return step;
            }

            if (warnings == null) yield break;
            PerformanceSummary summary = CarPhysicsCalculator.Evaluate(build, track, distance);
            warnings.AddRange(TuneSafety.Review(build, summary, true));
        }

        /// <summary>
        /// Depois de baixar a pressão do mapa, a embreagem e a largada ainda estão acertadas uma para a outra com a pressão
        /// antiga e podem ficar presas num acerto ruim (Corollão bólido: 9,19 s com a largada na pressão cheia, 8,88 com a
        /// largada acertada de novo). Acerta a largada partindo da embreagem e da largada padrão e fica com a melhor, desde
        /// que o motor continue dentro da margem.
        /// </summary>
        private static IEnumerable<bool> RetuneLaunchFromScratchSteps(CarBuild build, TrackData track, RaceDistance distance)
        {
            if (!TuningRules.HasTwoStep(build)) yield break;
            TuneSetup kept = build.tune.Clone();
            float before = TunedLaunchTime(build, track, distance);
            TuneSetup fresh = TuneSetup.CreateDefault(build.car, build.GetPart(PartSlot.Pneus));
            build.tune.clutchBasePct = fresh.clutchBasePct;
            build.tune.clutchCounterweightG = fresh.clutchCounterweightG;
            build.tune.launchBoostBar = 0f;
            build.tune.launchBoostRampSec = 0f;
            TuningRules.ClampTune(build);
            foreach (bool step in TuneLaunchSteps(build, track, distance)) yield return step;
            bool better = TunedLaunchTime(build, track, distance) < before - 0.005f &&
                          EngineRiskAt(build, track, distance, build.tune.boostBar) <= TuneSafety.MaxRiskPerRun;
            if (!better) build.tune = kept;
        }

        /// <summary>
        /// Baixa a pressão do turbo (de 0,05 em 0,05 bar) até o risco de quebrar o motor caber na margem
        /// de segurança, sem o risco próprio do combustível. Só mexe com controle eletrônico de pressão.
        /// Devolve true se baixou.
        /// </summary>
        public static bool LimitBoost(CarBuild build, TrackData track, RaceDistance distance = RaceDistance.M201)
        {
            TuneLimits limits = TuningRules.GetLimits(build);
            if (track == null || !build.HasTurbo || !limits.canEditBoost) return false;
            float start = build.tune.boostBar;
            if (EngineRiskAt(build, track, distance, start) <= TuneSafety.MaxRiskPerRun) return false;

            // Busca binária na grade de 0,05 bar: a maior pressão que cabe na margem.
            const float step = 0.05f;
            int lo = 0;
            int hi = Mathf.Max(0, Mathf.FloorToInt((start - limits.boostMin) / step + 0.001f));
            if (EngineRiskAt(build, track, distance, limits.boostMin) > TuneSafety.MaxRiskPerRun)
            {
                build.tune.boostBar = limits.boostMin;
                TuningRules.ClampTune(build);
                return true;
            }

            // lo = pressão mínima (cabe); hi = a de partida (não cabe).
            while (hi - lo > 1)
            {
                int mid = (lo + hi) / 2;
                if (EngineRiskAt(build, track, distance, limits.boostMin + mid * step) <= TuneSafety.MaxRiskPerRun) lo = mid;
                else hi = mid;
            }

            build.tune.boostBar = limits.boostMin + lo * step;
            TuningRules.ClampTune(build);
            return true;
        }

        private static float EngineRiskAt(CarBuild build, TrackData track, RaceDistance distance, float boostBar)
        {
            float keep = build.tune.boostBar;
            build.tune.boostBar = boostBar;
            TuningRules.ClampTune(build);
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            RunResult run = CarPhysicsCalculator.SimulateRun(spec, distance, DriverProfile.Ideal(), RunOptions.Prediction());
            build.tune.boostBar = keep;
            TuningRules.ClampTune(build);
            return TuneSafety.EngineRisk(run.state);
        }

        /// <summary>
        /// Escolhe o ponto de ignição como um preparador: testa avanços sem detonar (até o MBT) com a
        /// largada atual e fica com o mais rápido na pista. Carro que já patina pode render mais com o
        /// ponto mais atrasado. Devolve true se mudou o ponto.
        /// </summary>
        public static bool TuneTiming(CarBuild build, TrackData track, RaceDistance distance = RaceDistance.M201)
        {
            if (track == null || !TuningRules.GetLimits(build).canEditTiming) return false;
            if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;
            TuneSetup tune = build.tune;
            float start = tune.ignitionTimingDeg;
            DriverProfile driver = DriverProfile.Ideal();
            VehicleSpec first = CarPhysicsCalculator.BuildSpec(build, track);
            float launchRpm = first.hasTwoStep ? first.twoStepRpm : CarPhysicsCalculator.FindBestLaunchRpm(first, driver);

            // O índice de detonação sobe grau a grau com o ponto: o mais adiantado que ainda deixa a
            // margem de segurança até a detonação.
            float safeMax = Mathf.Floor(first.timingDeg - CarPhysicsCalculator.MaxKnockIndexDeg(first) - TuneSafety.KnockMarginDeg);
            float hi = Mathf.Clamp(safeMax, TuningRules.TimingMinDeg, PhysicsConstants.TimingMbtDeg);
            float lo = Mathf.Min(0f, hi);

            float best = start;
            float bestTime = float.MaxValue;
            for (float t = lo; t <= hi + 0.01f; t += 1f)
            {
                tune.ignitionTimingDeg = t;
                // O ponto mexe no torque: aqui o risco do motor também entra na margem.
                float time = CarPhysicsCalculator.SafeLaunchRunTime(CarPhysicsCalculator.BuildSpec(build, track), driver, distance, -1f,
                    launchRpm, true);
                if (time < bestTime - 0.001f)
                {
                    bestTime = time;
                    best = t;
                }
            }

            tune.ignitionTimingDeg = best;
            TuningRules.ClampTune(build);
            return Mathf.Abs(tune.ignitionTimingDeg - start) > 0.01f;
        }

        /// <summary>Aplica a preparação sobre um carro existente (troca as peças e o acerto).</summary>
        public static void Apply(GameDatabase database, CarBuild build, CarPrep prep, EventClass eventClass = EventClass.Livre)
        {
            CarData car = build.car;
            bool factoryTurbo = car.engine.factoryTurbo;

            // Volta para o original antes de montar o pacote.
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                var slot = (PartSlot)i;
                PartData stock = database.GetStockPart(slot, car);
                if (stock != null) build.Install(stock);
                else if (slot == PartSlot.Turbina) build.RemoveTurbo();
                else if (slot == PartSlot.Paraquedas) build.RemoveParachute();
            }

            build.fuel = FuelType.GasolinaPremium;
            build.tune = TuneSetup.CreateDefault(car, build.GetPart(PartSlot.Pneus));

            prep = PrepForClass(prep, eventClass, car);

            float liters = car.engine.DisplacementLiters;
            float boost = 0f;
            float timing = 0f;
            // Carro carburado: quem passa do mexido converte para injeção antes do módulo e dos bicos.
            if (car.carbureted && prep >= CarPrep.AspiradoForte) Install(database, build, InductionRules.ConversionId);

            switch (prep)
            {
                case CarPrep.Mexido:
                    Install(database, build, Cam);
                    Install(database, build, "suspensao_rosca", "pneu_radial", ClutchFor(car, prep));
                    break;

                case CarPrep.AspiradoForte:
                    Install(database, build, PortedHead);
                    Install(database, build, Ecu);
                    // Taxa alta e álcool passam do que a biela original aguenta com margem.
                    Install(database, build, "cambio_forjado", "suspensao_rosca", WideRadial(database, car), "bielas_forjadas_i",
                        ClutchFor(car, prep));
                    // Com pneu largo a largada passa de 1 g: o óleo do cárter original foge do pescador.
                    Install(database, build, "carter_defletor");
                    build.fuel = FuelType.Etanol;
                    timing = 3f;
                    break;

                case CarPrep.TurboDeRua:
                    Install(database, build, Ecu);
                    Install(database, build, ForgedBottomEnd);
                    Install(database, build, "cambio_forjado", "suspensao_rosca", WideRadial(database, car), ClutchFor(car, prep));
                    // Velas frias e cabos bons: a ignição original falha com pressão acima da de fábrica.
                    Install(database, build, "ignicao_velas_cabos", "blowoff_simples", "carter_defletor");
                    if (!factoryTurbo) Install(database, build, liters < 1.2f ? "turbina_pequena" : "turbina_media");
                    build.fuel = FuelType.Etanol;
                    boost = factoryTurbo ? car.engine.factoryBoostBar + 0.4f : 1.2f;
                    break;

                case CarPrep.TurboForte:
                    Install(database, build, EcuPro);
                    Install(database, build, ForgedBottomEnd);
                    Install(database, build, PortedHead);
                    Install(database, build, "cambio_forjado", "suspensao_rosca", WideRadial(database, car), ClutchFor(car, prep));
                    // As turbinas encomendadas (66 a 78 mm) não têm válvula interna: wastegate externa.
                    Install(database, build, "ignicao_bobinas_individuais", "carter_defletor", "blowoff_dupla",
                        "amortecedores_esportivos", "wastegate_60");
                    if (!factoryTurbo) Install(database, build, liters < 1.2f ? "turbina_pequena" : "turbina_media");
                    build.fuel = FuelType.Etanol;
                    boost = factoryTurbo ? car.engine.factoryBoostBar + 0.6f : 1.7f;
                    timing = 2f;
                    break;

                case CarPrep.TurboDePista:
                    Install(database, build, EcuPro);
                    Install(database, build, TrackBottomEnd);
                    Install(database, build, PortedHead);
                    Install(database, build, "cambio_dentes_retos", "diferencial_reforcado", "suspensao_rosca",
                        eventClass == EventClass.TurboA ? "pneu_slick" : "pneu_drag_radial", ClutchFor(car, prep));
                    Install(database, build, "ignicao_bobinas_individuais", "carter_arrancada", "blowoff_simples",
                        "amortecedores_esportivos", "barras_tracao", "intercooler_ar_ar_grande", "coletor_turbo_tubular", "escape_3");
                    Install(database, build, liters < 1.5f ? "turbina_media" : liters < 3f ? "turbina_060_bucha" : "turbina_068_bucha");
                    build.fuel = FuelType.Metanol;
                    // Motor grande enche a turbina de 68 mm de bucha com folga: um pouco mais de pressão.
                    boost = liters < 3f ? 2.3f : 2.4f;
                    timing = 2f;
                    break;

                case CarPrep.Bolido:
                    Install(database, build, RaceBottomEnd);
                    Install(database, build, RaceHead);
                    Install(database, build, EcuPro);
                    Install(database, build, "cambio_powershift", "diferencial_reforcado", "suspensao_drag", "pneu_slick",
                        ClutchFor(car, prep));
                    Install(database, build, liters < 1.5f ? "turbina_media" : "turbina_grande_roletada");
                    // Com slick e 2 g de largada o óleo sai do pescador: cárter seco com bomba de 3 estágios. A turbina
                    // de 68 mm (e as encomendadas de 82 a 88 mm) não tem válvula interna: wastegate externa de 60 mm.
                    Install(database, build, "ignicao_capacitiva", "carter_seco",
                        "amortecedores_arrancada", "barras_tracao", "wastegate_60");
                    if (car.Drivetrain != DrivetrainType.FWD) Install(database, build, "cardan_aluminio");
                    build.fuel = FuelType.Metanol;
                    boost = 4.2f;
                    timing = 2f;
                    break;
            }

            FitClass(database, build, eventClass);

            // Do turbo forte para cima a turbina (a do pacote ou a encomendada) passa do que a válvula interna
            // segura, e as de 60 mm para cima nem têm válvula interna: wastegate externa grande.
            if (prep >= CarPrep.TurboForte && build.HasTurbo) Install(database, build, "wastegate_60");

            if (boost > 0f) build.tune.boostBar = boost;
            build.tune.ignitionTimingDeg = timing;
            // A bomba de óleo original não segura o giro do comando bravo: bomba externa de 1 estágio.
            if (prep >= CarPrep.AspiradoForte && TuningRules.IsRevLimitedByOilPump(build))
                Install(database, build, "carter_arrancada");
            if (prep >= CarPrep.AspiradoForte) build.tune.revLimitRpm = TuningRules.GetSafeRpm(build);
            TuningRules.ClampTune(build);
            // Bicos e bomba do tamanho da potência (turbo consome 0,6, etanol 1,4× e metanol 2,1× a vazão): o carro turbo
            // de fábrica nunca anda sem a turbina, nem no "aspirado forte", e os fortes passam do kit de injeção.
            if (prep >= CarPrep.AspiradoForte) EnoughFuel(database, build);
            if (prep > CarPrep.Original) StrongEnoughClutch(database, build);

            // Quem anda rápido de verdade corre com paraquedas (ele abre sozinho na chegada).
            if (prep >= CarPrep.TurboForte) Install(database, build, "paraquedas_arrancada");
        }

        // =====================================================================
        //  A PREPARAÇÃO NA REGRA DA CLASSE
        // =====================================================================

        /// <summary>Câmbio em H mais forte do catálogo: o que entra no lugar do engate rápido na Turbo C.</summary>
        private const string TurboCGearbox = "cambio_dentes_retos";

        /// <summary>
        /// Ajusta a preparação para caber na classe do evento, trocando só o que a regra proíbe:
        ///   Turbo C: pneu de rua ou semi-slick até 215 mm (o semi-slick largo na maior medida que cabe), câmbio
        ///            em H (dentes retos), uma turbina de bucha (a de vazão mais perto da que estava) e nada de
        ///            nitrometano.
        ///   Turbo B: drag radial até 275 mm no lugar do slick ou do pneu mais largo, engate rápido no lugar do
        ///            sequencial, nada de nitrometano; e, se o carro ainda cabe na Turbo C, o drag radial, que é o
        ///            que a Turbo B tem a mais. Carro de pneu original mais largo que 275 mm fica como está.
        ///   Turbo A, Aspirado e Livre: nada muda.
        /// </summary>
        public static void FitClass(GameDatabase database, CarBuild build, EventClass eventClass)
        {
            if (eventClass != EventClass.TurboC && eventClass != EventClass.TurboB) return;
            bool turboC = eventClass == EventClass.TurboC;

            if (build.fuel == FuelType.Nitrometano) build.fuel = FuelType.Metanol;

            if (turboC)
            {
                if (build.TireType == TireType.Slick || CategoryRules.HasDragRadial(build) ||
                    CategoryRules.TireWidthMm(build) > CategoryRules.TurboCMaxTireWidthMm + 0.5f)
                {
                    // Carro de pneu original mais largo que 215 mm não cabe na Turbo C: fica como está.
                    PartData tire = TireUpTo(database, build.car, "pneu_radial", CategoryRules.TurboCMaxTireWidthMm);
                    if (tire == null) return;
                    build.Install(tire);
                }

                if (!CategoryRules.HasHPatternGearbox(build)) Install(database, build, TurboCGearbox);
                if (build.HasTurbo && (!CategoryRules.HasBushingTurbo(build) || CategoryRules.TurboCount(build) > 1))
                {
                    PartData turbo = ClosestBushingTurbo(database, build.GetPart(PartSlot.Turbina));
                    if (turbo != null) build.Install(turbo);
                }
            }
            else
            {
                bool wide = CategoryRules.TireWidthMm(build) > CategoryRules.TurboBMaxTireWidthMm + 0.5f;
                // Ainda cabe na Turbo C: o drag radial leva o carro para a Turbo B.
                bool stillC = build.HasTurbo && CategoryRules.IsTurboC(CategoryRules.Classify(build));
                if (build.TireType == TireType.Slick || wide || stillC)
                {
                    // Carro de pneu original mais largo que 275 mm não cabe na Turbo B: fica como está.
                    PartData tire = TireUpTo(database, build.car, "pneu_drag_radial", CategoryRules.TurboBMaxTireWidthMm);
                    if (tire == null) return;
                    build.Install(tire);
                }

                if (CategoryRules.HasSequentialGearbox(build)) Install(database, build, "cambio_powershift");
            }
        }

        /// <summary>
        /// O pneu do catálogo na medida padrão dele, ou na maior até <paramref name="maxWidthMm"/> que cabe no carro;
        /// null se nem a mais estreita cabe (carro com pneu original mais largo que o limite não corre a categoria).
        /// </summary>
        private static PartData TireUpTo(GameDatabase database, CarData car, string tireId, float maxWidthMm)
        {
            PartData basePart = database.GetPart(tireId);
            if (basePart == null) return null;
            if (TireSizes.WidthMm(basePart, car) <= maxWidthMm + 0.5f) return basePart;

            float best = -1f;
            foreach (float width in TireSizes.WidthsFor(car, basePart))
                if (width <= maxWidthMm + 0.5f && width > best) best = width;
            return best > 0f ? database.GetTireSize(basePart, best) : null;
        }

        /// <summary>A turbina de bucha (uma só) do catálogo com a vazão mais perto da desta.</summary>
        private static PartData ClosestBushingTurbo(GameDatabase database, PartData current)
        {
            float flow = current != null ? current.turboFlowCapacityCv : 0f;
            PartData best = null;
            foreach (PartData turbo in database.GetParts(PartSlot.Turbina))
            {
                if (turbo.isFactoryMatchedTurbo || turbo.IsVariant || !CategoryRules.IsBushingTurbo(turbo) ||
                    turbo.turboCount > 1) continue;
                if (best == null || Mathf.Abs(turbo.turboFlowCapacityCv - flow) < Mathf.Abs(best.turboFlowCapacityCv - flow))
                    best = turbo;
            }

            return best;
        }

        // =====================================================================
        //  PEÇAS SOB MEDIDA DOS RIVAIS
        // =====================================================================

        /// <summary>Quanto 100% de risco de quebra "custa" em segundos na escolha do preparador (1% = 0,015 s).</summary>
        public const float SpecialOrderRiskCostSec = 1.5f;

        /// <summary>Ganho mínimo (s, já com o risco) para o preparador encomendar uma peça sob medida.</summary>
        public const float SpecialOrderMinGainSec = 0.002f;

        /// <summary>
        /// Risco de quebra por puxada que as encomendas podem somar, no total, ao pacote de prateleira
        /// (0,01 = 1 ponto percentual). Ninguém triplica o risco por alguns centésimos.
        /// </summary>
        public const float SpecialOrderMaxAddedRisk = 0.01f;

        /// <summary>
        /// Quanto cada real a mais da encomenda "custa" em segundos na escolha do preparador (R$ 10.000 = 0,01 s).
        /// A encomenda segue a regra da loja (1,4× a peça mais cara do componente): a turbina sob medida sai pelo
        /// preço da biturbo. Ninguém paga R$ 70 mil a mais por um centésimo no turbo de rua.
        /// </summary>
        public const float SpecialOrderSecPerBRL = 0.01f / 10000f;

        /// <summary>Quanto as peças custam a mais que as que estavam (só o que sobe; peça ausente custa zero).</summary>
        private static float ExtraCostBRL(PartData[] custom, List<PartSlot> slots, PartData[] keep)
        {
            float extra = 0f;
            for (int k = 0; k < custom.Length; k++)
            {
                if (custom[k] == null) continue;
                int i = slots.IndexOf(custom[k].slot);
                float before = i >= 0 && keep[i] != null ? keep[i].basePriceBRL : 0f;
                extra += custom[k].basePriceBRL - before;
            }

            return Mathf.Max(0f, extra);
        }

        /// <summary>
        /// Uma opção que o preparador experimenta: uma ou mais peças sob medida montadas juntas (um kit,
        /// como o virabrequim de curso longo com os pistões de pino mais alto que ele pede).
        /// </summary>
        private sealed class OrderChoice
        {
            public readonly PartSlot[] slots;
            public readonly float[][] values;

            public OrderChoice(PartSlot slot, params object[] keyValues)
            {
                slots = new[] { slot };
                values = new[] { SpecialOrders.Values(slot, keyValues) };
            }

            private OrderChoice(PartSlot[] slots, float[][] values)
            {
                this.slots = slots;
                this.values = values;
            }

            /// <summary>A mesma encomenda com a turbina (se houver) de eixo de bucha.</summary>
            public OrderChoice WithBushingTurbo(int shaftIndex)
            {
                var newValues = new float[values.Length][];
                for (int i = 0; i < values.Length; i++)
                {
                    newValues[i] = (float[])values[i].Clone();
                    if (slots[i] == PartSlot.Turbina && shaftIndex < newValues[i].Length)
                        newValues[i][shaftIndex] = SpecialOrders.ShaftBucha;
                }

                return new OrderChoice(slots, newValues);
            }

            /// <summary>Kit: esta encomenda e mais outra, montadas juntas.</summary>
            public OrderChoice And(PartSlot slot, params object[] keyValues)
            {
                var newSlots = new PartSlot[slots.Length + 1];
                var newValues = new float[slots.Length + 1][];
                for (int i = 0; i < slots.Length; i++)
                {
                    newSlots[i] = slots[i];
                    newValues[i] = values[i];
                }

                newSlots[slots.Length] = slot;
                newValues[slots.Length] = SpecialOrders.Values(slot, keyValues);
                return new OrderChoice(newSlots, newValues);
            }
        }

        private static OrderChoice Pistons(float compression)
        {
            return new OrderChoice(PartSlot.Pistoes, "cr", compression);
        }

        private static OrderChoice OrderCam(float duration, float lift)
        {
            return new OrderChoice(PartSlot.Comando, "dur", duration, "lift", lift);
        }

        private static OrderChoice Turbo(int count, float wheelMm, float ar)
        {
            return new OrderChoice(PartSlot.Turbina, "count", count, "wheel", wheelMm, "ar", ar);
        }

        /// <summary>Virabrequim de curso longo com os pistões que sobem o pino metade do curso a mais.</summary>
        private static OrderChoice Stroker(float strokeMm, float compression)
        {
            return new OrderChoice(PartSlot.Virabrequim, "stroke", strokeMm)
                .And(PartSlot.Pistoes, "cr", compression, "pin", -strokeMm * 0.5f);
        }

        /// <summary>
        /// O que cada nível de preparação encomenda sob medida, componente por componente (cada grupo é um
        /// componente; o preparador fica com a melhor opção do grupo, ou com a peça de prateleira). Sempre
        /// forjado: billet tiraria o rival das categorias de rua.
        ///   Aspirado: comando mais bravo, válvulas maiores, pistões de taxa alta (o álcool aguenta).
        ///   Turbo: pistões de taxa baixa (aguentam mais pressão), turbina sob medida, bicos.
        ///   Bólido: tudo isso e o virabrequim de curso longo com pistões compensados (stroker).
        /// </summary>
        private static OrderChoice[][] SpecialOrderPlan(CarPrep prep)
        {
            switch (prep)
            {
                case CarPrep.Mexido:
                    return new[]
                    {
                        new[] { OrderCam(276f, 10.5f), OrderCam(282f, 11f) }
                    };
                case CarPrep.AspiradoForte:
                    return new[]
                    {
                        new[] { Pistons(1f), Pistons(1.5f), new OrderChoice(PartSlot.Pistoes, "cr", 1.5f, "bore", 0.5f) },
                        new[] { new OrderChoice(PartSlot.Cabecote, "valve", 0.5f), new OrderChoice(PartSlot.Cabecote, "valve", 1f) },
                        new[] { OrderCam(300f, 12f), OrderCam(316f, 12f) }
                    };
                case CarPrep.TurboDeRua:
                    return new[]
                    {
                        new[] { Pistons(-1f), Pistons(-2f) },
                        new[] { Turbo(1, 54f, 0.70f), Turbo(1, 58f, 0.76f), Turbo(1, 62f, 0.82f) },
                        new[] { new OrderChoice(PartSlot.Bicos, "lb", 100f, "per", 1f), new OrderChoice(PartSlot.Bicos, "lb", 140f, "per", 1f) }
                    };
                case CarPrep.TurboForte:
                    return new[]
                    {
                        new[] { Pistons(-1f), Pistons(-2f) },
                        new[] { Turbo(1, 66f, 0.82f), Turbo(1, 72f, 0.82f), Turbo(1, 78f, 0.88f) },
                        new[] { new OrderChoice(PartSlot.Cabecote, "valve", 0.5f), new OrderChoice(PartSlot.Cabecote, "valve", 1f) },
                        new[] { OrderCam(300f, 12f) }
                    };
                case CarPrep.TurboDePista:
                    return new[]
                    {
                        new[] { Pistons(-1f), Pistons(-2f) },
                        new[] { Turbo(1, 60f, 0.82f), Turbo(1, 64f, 0.82f), Turbo(1, 68f, 0.88f) },
                        new[] { new OrderChoice(PartSlot.Cabecote, "valve", 0.5f), new OrderChoice(PartSlot.Cabecote, "valve", 1f) },
                        new[] { OrderCam(300f, 12f) }
                    };
                case CarPrep.Bolido:
                    return new[]
                    {
                        new[] { Pistons(-1f), Pistons(-2f), Stroker(4f, -1f), Stroker(6f, -1f) },
                        new[] { Turbo(1, 82f, 0.88f), Turbo(1, 88f, 0.94f), Turbo(2, 72f, 0.82f), Turbo(2, 78f, 0.82f) },
                        new[] { new OrderChoice(PartSlot.Cabecote, "valve", 0.5f), new OrderChoice(PartSlot.Cabecote, "valve", 1f) },
                        new[] { OrderCam(300f, 12f), OrderCam(316f, 12f) }
                    };
                default:
                    return new OrderChoice[0][];
            }
        }

        /// <summary>
        /// O plano de encomendas na regra da classe: na Turbo C a turbina sob medida sai com eixo de bucha
        /// (a roletada levaria o carro para a Turbo B). Nas outras classes, o plano como está.
        /// </summary>
        private static OrderChoice[][] ForClass(OrderChoice[][] plan, EventClass eventClass)
        {
            if (eventClass != EventClass.TurboC) return plan;
            SpecialOrderMeasure[] measures = SpecialOrders.Measures(PartSlot.Turbina);
            int shaft = -1;
            for (int i = 0; i < measures.Length; i++)
                if (measures[i].key == "shaft") shaft = i;
            if (shaft < 0) return plan;

            var result = new OrderChoice[plan.Length][];
            for (int g = 0; g < plan.Length; g++)
            {
                result[g] = new OrderChoice[plan[g].Length];
                for (int c = 0; c < plan[g].Length; c++) result[g][c] = plan[g][c].WithBushingTurbo(shaft);
            }

            return result;
        }

        /// <summary>
        /// O rival encomenda peças sob medida como um preparador: para cada componente do plano da
        /// preparação, testa as medidas na pista do evento e fica com a que dá o melhor tempo sem
        /// aumentar demais o risco de quebra (o risco entra como tempo: <see cref="SpecialOrderRiskCostSec"/>)
        /// nem pagar caro por pouco (o preço a mais também: <see cref="SpecialOrderSecPerBRL"/>).
        /// Se nenhuma medida compensa, fica a peça de prateleira. Sem pista não há como testar: nada muda.
        /// Devolve quantas peças sob medida foram montadas.
        /// </summary>
        public static int OrderSpecialParts(GameDatabase database, CarBuild build, CarPrep prep, TrackData track,
            RaceDistance distance = RaceDistance.M201, EventClass eventClass = EventClass.Livre)
        {
            var result = new int[1];
            foreach (bool unused in OrderSpecialPartsSteps(database, build, prep, track, distance, eventClass, result)) { }
            return result[0];
        }

        /// <summary><see cref="OrderSpecialParts"/> aos pedaços (um por componente); a contagem sai em <paramref name="result"/>[0].</summary>
        private static IEnumerable<bool> OrderSpecialPartsSteps(GameDatabase database, CarBuild build, CarPrep prep, TrackData track,
            RaceDistance distance, EventClass eventClass, int[] result)
        {
            result[0] = 0;
            if (database == null || track == null) yield break;
            if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;
            OrderChoice[][] plan = ForClass(SpecialOrderPlan(prep), eventClass);
            if (plan.Length == 0) yield break;
            // Na classe oficial a encomenda não pode tirar o carro da categoria (biturbo na Turbo B, roletada na C).
            RaceCategory keepCategory = eventClass != EventClass.Livre ? CategoryRules.Classify(build) : RaceCategory.Livre;

            DriverProfile driver = DriverProfile.Ideal();
            bool revsToSafe = prep >= CarPrep.AspiradoForte;
            // A largada acertada antes de medir: com a do pacote a força a mais só patinaria a saída, e a
            // peça que anda mais ficaria de fora.
            foreach (bool step in TuneLaunchSteps(build, track, distance)) yield return step;
            VehicleSpec first = CarPhysicsCalculator.BuildSpec(build, track);
            float launchRpm = first.hasTwoStep ? first.twoStepRpm : CarPhysicsCalculator.FindBestLaunchRpm(first, driver);
            float startRisk;
            float bestScore = OrderScore(build, track, distance, driver, launchRpm, out startRisk);
            // O mesmo tempo com o custo das encomendas já escolhidas (o preparador olha os dois).
            float spentSec = 0f;
            // Encomenda não pode levar o carro além da margem de segurança (se ele já está além, por causa da
            // pressão do pacote, não pode piorar: a pressão baixa depois, em TuneForTrack).
            float maxRisk = Mathf.Min(startRisk + SpecialOrderMaxAddedRisk, Mathf.Max(startRisk, TuneSafety.MaxRiskPerRun));
            int ordered = 0;
            // O que cada componente encomendou e o que ele tinha antes, para a conferência do fim.
            var chosenSlots = new List<PartSlot[]>();
            var chosenParts = new List<PartData[]>();
            var shelfParts = new List<PartData[]>();
            var chosenCostSec = new List<float>();

            for (int g = 0; g < plan.Length; g++)
            {
                OrderChoice[] group = plan[g];
                // As peças que o grupo pode trocar: guardadas para voltar se nada compensar.
                var touched = new List<PartSlot>();
                for (int c = 0; c < group.Length; c++)
                    for (int k = 0; k < group[c].slots.Length; k++)
                        if (!touched.Contains(group[c].slots[k])) touched.Add(group[c].slots[k]);
                var keep = new PartData[touched.Count];
                for (int k = 0; k < touched.Count; k++) keep[k] = build.GetPart(touched[k]);
                float keepRev = build.tune.revLimitRpm;
                PartData[] bestParts = null;
                float bestRev = keepRev;
                float bestCostSec = 0f;
                float groupBest = bestScore + spentSec;

                for (int c = 0; c < group.Length; c++)
                {
                    OrderChoice choice = group[c];
                    Restore(build, touched, keep);

                    var custom = new PartData[choice.slots.Length];
                    bool ok = true;
                    for (int k = 0; k < choice.slots.Length && ok; k++)
                    {
                        custom[k] = database.GetSpecialOrder(choice.slots[k], false, choice.values[k]);
                        ok = custom[k] != null && build.Install(custom[k]);
                    }

                    // A montagem tem de fechar: o preparador não manda fazer peça que não cabe.
                    if (!ok || !EngineAssembly.Of(build).Feasible) continue;
                    if (eventClass != EventClass.Livre && CategoryRules.Classify(build) != keepCategory) continue;
                    if (revsToSafe) build.tune.revLimitRpm = TuningRules.GetSafeRpm(build);
                    TuningRules.ClampTune(build);

                    float risk;
                    float score = OrderScore(build, track, distance, driver, launchRpm, out risk);
                    float costSec = ExtraCostBRL(custom, touched, keep) * SpecialOrderSecPerBRL;
                    if (score + spentSec + costSec < groupBest - SpecialOrderMinGainSec && risk <= maxRisk)
                    {
                        groupBest = score + spentSec + costSec;
                        bestScore = score;
                        bestParts = custom;
                        bestRev = build.tune.revLimitRpm;
                        bestCostSec = costSec;
                    }
                }

                // Fica com a melhor encomenda do componente, ou volta as peças de antes.
                Restore(build, touched, keep);
                build.tune.revLimitRpm = keepRev;
                if (bestParts != null)
                {
                    var slots = new PartSlot[bestParts.Length];
                    var shelf = new PartData[bestParts.Length];
                    for (int k = 0; k < bestParts.Length; k++)
                    {
                        slots[k] = bestParts[k].slot;
                        shelf[k] = build.GetPart(slots[k]);
                        build.Install(bestParts[k]);
                    }

                    build.tune.revLimitRpm = bestRev;
                    ordered += bestParts.Length;
                    spentSec += bestCostSec;
                    chosenSlots.Add(slots);
                    chosenParts.Add(bestParts);
                    shelfParts.Add(shelf);
                    chosenCostSec.Add(bestCostSec);
                }

                TuningRules.ClampTune(build);
                yield return true;
            }

            // Cada componente foi escolhido com o que os outros tinham naquela hora: o pistão de taxa baixa que ganhava
            // 0,007 s com a turbina de prateleira perde 0,07 s com a encomendada depois. Com o pacote pronto, a peça sob
            // medida que já não ganha o mínimo volta para a de prateleira.
            for (int i = 0; i < chosenParts.Count; i++)
            {
                float keepRev = build.tune.revLimitRpm;
                for (int k = 0; k < shelfParts[i].Length; k++)
                    if (shelfParts[i][k] != null) build.Install(shelfParts[i][k]);
                if (revsToSafe) build.tune.revLimitRpm = TuningRules.GetSafeRpm(build);
                TuningRules.ClampTune(build);

                float risk;
                float score = OrderScore(build, track, distance, driver, launchRpm, out risk);
                // Voltar à de prateleira também devolve o dinheiro da encomenda.
                if (score < bestScore + chosenCostSec[i] + SpecialOrderMinGainSec && risk <= maxRisk)
                {
                    bestScore = Mathf.Min(bestScore, score);
                    ordered -= chosenParts[i].Length;
                    continue;
                }

                for (int k = 0; k < chosenParts[i].Length; k++) build.Install(chosenParts[i][k]);
                build.tune.revLimitRpm = keepRev;
                TuningRules.ClampTune(build);
            }

            result[0] = ordered;
        }

        /// <summary>Volta as peças de antes da encomenda; o carro que era aspirado fica sem a turbina encomendada.</summary>
        private static void Restore(CarBuild build, List<PartSlot> slots, PartData[] keep)
        {
            for (int k = 0; k < slots.Count; k++)
            {
                if (keep[k] != null) build.Install(keep[k]);
                else if (slots[k] == PartSlot.Turbina && build.HasTurbo) build.RemoveTurbo();
            }
        }

        /// <summary>
        /// Frações da pressão cheia testadas na largada rápida das encomendas. Perto do limite do pneu o tempo muda muito
        /// de um degrau para o outro (60% pode andar 0,2 s mais que 75% ou 50%): degraus de 10 a 15%.
        /// </summary>
        private static readonly float[] QuickLaunchBoostFractions = { 0.9f, 0.75f, 0.6f, 0.5f, 0.4f, 0.3f };

        /// <summary>
        /// Tempo da puxada com a melhor de umas poucas largadas (a atual, menos pressão de largada, giro
        /// mais baixo): peça que dá mais força só patinaria com a largada da outra, e o preparador acerta a
        /// saída para ela. Barato: um punhado de puxadas, não o acerto inteiro de <see cref="TuneLaunch"/>.
        /// </summary>
        private static float QuickLaunchTime(VehicleSpec spec, DriverProfile driver, RaceDistance distance, float launchRpm)
        {
            float best = CarPhysicsCalculator.LaunchRunTime(spec, driver, distance, -1f, launchRpm);
            float lowRpm = Mathf.Max(spec.idleRpm + 600f, launchRpm - 750f);
            if (lowRpm < launchRpm - 1f)
                best = Mathf.Min(best, CarPhysicsCalculator.LaunchRunTime(spec, driver, distance, -1f, lowRpm));
            if (!spec.hasTurbo || !spec.hasLaunchBoost || !spec.hasTwoStep) return best;

            float keepBoost = spec.launchBoostBar;
            float keepRamp = spec.launchBoostRampSec;
            if (spec.launchBoostRampSec <= 0f) spec.launchBoostRampSec = TuningRules.LaunchBoostRampDefaultSec;
            foreach (float fraction in QuickLaunchBoostFractions)
            {
                spec.launchBoostBar = Mathf.Max(TuningRules.LaunchBoostMinBar, spec.targetBoostBar * fraction);
                best = Mathf.Min(best, CarPhysicsCalculator.LaunchRunTime(spec, driver, distance, -1f, launchRpm));
            }

            spec.launchBoostBar = keepBoost;
            spec.launchBoostRampSec = keepRamp;
            return best;
        }

        /// <summary>Tempo da puxada mais o "custo" do risco de quebra (s). Menor é melhor.</summary>
        private static float OrderScore(CarBuild build, TrackData track, RaceDistance distance, DriverProfile driver,
            float launchRpm, out float risk)
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            risk = 1f;
            float time = QuickLaunchTime(spec, driver, distance, launchRpm);
            if (time >= float.MaxValue) return float.MaxValue;
            // Sem o risco próprio do combustível: esse a encomenda não muda.
            RunState st = CarPhysicsCalculator.SimulateRun(spec, distance, driver, RunOptions.Prediction()).state;
            risk = 1f - (1f - TuneSafety.EngineRisk(st)) * (1f - TuneSafety.GearboxRisk(st));
            return time + SpecialOrderRiskCostSec * risk;
        }

        /// <summary>
        /// Embreagem do pacote, como um preparador escolheria. A original segura pouco acima do motor
        /// de fábrica, então quem põe turbo troca: no turbo de rua de tração traseira a cerâmica (gruda
        /// e aproveita o pneu, e segura essa força); na dianteira, no turbo forte e no bólido a
        /// deslizante, que patina o quanto o pneu pede e segura o torque alto (acertada para a pista).
        /// </summary>
        public static string ClutchFor(CarData car, CarPrep prep)
        {
            if (prep == CarPrep.TurboDeRua && car.Drivetrain != DrivetrainType.FWD) return "embreagem_ceramica";
            if (prep >= CarPrep.TurboDeRua) return "embreagem_multidisco";
            // Aspirado mexido já passa do que a original segura: patinaria nas marchas.
            return prep >= CarPrep.Mexido ? "embreagem_reforcada" : "embreagem_original";
        }

        /// <summary>Embreagens comuns (sem regulagem), da mais fraca à mais forte.</summary>
        private static readonly string[] PlainClutches = { "embreagem_original", "embreagem_reforcada", "embreagem_ceramica" };

        /// <summary>
        /// Folga da embreagem comum sobre o torque do motor que o preparador quer: patinando na saída ela
        /// esquenta e perde força, então segurar o torque só no papel não basta. Com o pneu que segura
        /// até o pico de escorregamento, quem patina a saída é a embreagem: 1,4 já não bastava no V8 pesado
        /// (o Maverick com a reforçada, a 1,48, esquentava e patinava nas marchas).
        /// </summary>
        public const float ClutchTorqueMargin = 1.5f;

        /// <summary>
        /// Embreagem comum que não segura o motor do pacote patina nas marchas, esquenta e gasta: o
        /// preparador sobe para a próxima até ela segurar o torque com folga (a cerâmica é a mais forte).
        /// A deslizante fica como está: ela é acertada para a pista.
        /// </summary>
        private static void StrongEnoughClutch(GameDatabase database, CarBuild build)
        {
            PartData clutch = build.GetPart(PartSlot.Embreagem);
            if (clutch == null || clutch.clutchSlipper) return;
            int start = System.Array.IndexOf(PlainClutches, clutch.id);
            if (start < 0) return;
            float torque = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(build, null)).peakTorqueKgfm;
            for (int i = start; i < PlainClutches.Length; i++)
            {
                if (i > start)
                {
                    PartData stronger = database.GetPart(PlainClutches[i]);
                    if (stronger == null || !build.Install(stronger)) return;
                }

                if (CarPhysicsCalculator.BuildSpec(build, null).clutchCapacityKgfm >= torque * ClutchTorqueMargin) return;
            }
        }

        /// <summary>
        /// Acerta a largada para a pista: a embreagem deslizante (pressão base e contrapeso), o giro do
        /// two-step e, com turbina e injeção programável, a pressão de largada e a rampa. A embreagem é
        /// acertada antes e depois do resto, porque um depende do outro.
        /// </summary>
        public static void TuneLaunch(CarBuild build, TrackData track, RaceDistance distance = RaceDistance.M201)
        {
            foreach (bool unused in TuneLaunchSteps(build, track, distance)) { }
        }

        /// <summary><see cref="TuneLaunch"/> aos pedaços: um por regulagem (chassi e nitro, embreagem, two-step).</summary>
        private static IEnumerable<bool> TuneLaunchSteps(CarBuild build, TrackData track, RaceDistance distance)
        {
            if (track == null) yield break;
            if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;
            TuneChassis(build, track, distance);
            TuneNitro(build, track, distance);
            yield return true;
            bool slipper = TuningRules.GetLimits(build).canEditClutch;
            if (slipper)
            {
                TuneClutch(build, track, distance);
                yield return true;
            }

            if (!TuningRules.HasTwoStep(build)) yield break;

            TuneTwoStep(build, track, distance);
            yield return true;
            if (!slipper) yield break;
            float clutchBase = build.tune.clutchBasePct;
            float clutchWeight = build.tune.clutchCounterweightG;
            TuneClutch(build, track, distance);
            yield return true;
            // A embreagem ficou como estava: a procura da largada daria o mesmo resultado de agora há pouco
            // (ela só depende do carro, não da largada atual), e nada mudaria. Pula a conta repetida.
            if (build.tune.clutchBasePct == clutchBase && build.tune.clutchCounterweightG == clutchWeight) yield break;

            // A embreagem regulada muda onde o pneu solta: a largada achada antes pode ter ficado do
            // lado ruim do degrau. Procura de novo com a embreagem pronta e só troca se ganhar.
            float twoStepRpm = build.tune.twoStepRpm;
            float launchBoost = build.tune.launchBoostBar;
            float rampSec = build.tune.launchBoostRampSec;
            float before = TunedLaunchTime(build, track, distance);
            TuneTwoStep(build, track, distance);
            yield return true;
            if (TunedLaunchTime(build, track, distance) < before - 0.005f) yield break;
            build.tune.twoStepRpm = twoStepRpm;
            build.tune.launchBoostBar = launchBoost;
            build.tune.launchBoostRampSec = rampSec;
        }

        /// <summary>Giro do two-step e, se houver, pressão e rampa de largada, com o resto como está.</summary>
        private static void TuneTwoStep(CarBuild build, TrackData track, RaceDistance distance)
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            float rpm;
            if (spec.hasLaunchBoost)
            {
                float rampSec;
                float boost = CarPhysicsCalculator.FindBestLaunchBoost(spec, DriverProfile.Ideal(), distance, -1f, out rpm, out rampSec,
                    QuickTune);
                build.tune.launchBoostBar = boost >= spec.targetBoostBar - 0.001f ? 0f : Mathf.Round(boost / 0.05f) * 0.05f;
                build.tune.launchBoostRampSec = build.tune.launchBoostBar <= 0f ||
                                                Mathf.Abs(rampSec - TuningRules.LaunchBoostRampDefaultSec) < 0.001f
                    ? 0f
                    : rampSec;
            }
            else
            {
                rpm = CarPhysicsCalculator.FindBestLaunchRpm(spec, DriverProfile.Ideal(), -1f, QuickTune ? 500f : 250f);
            }

            build.tune.twoStepRpm = Mathf.Round(rpm / 50f) * 50f;
            TuningRules.ClampTune(build);
        }

        /// <summary>Tempo da puxada (com a multa da margem) com a largada do acerto atual.</summary>
        private static float TunedLaunchTime(CarBuild build, TrackData track, RaceDistance distance)
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            return CarPhysicsCalculator.SafeLaunchRunTime(spec, DriverProfile.Ideal(), distance, -1f, spec.twoStepRpm);
        }

        /// <summary>
        /// Folga de peso (kg, para mais e para menos) que a regulagem da deslizante tem de aguentar sem
        /// perder a largada. Perto do melhor tempo há um degrau: com o peso que o pneu pede ele solta na
        /// saída e a embreagem casa logo; uns quilos a mais e o pneu agarra, a embreagem patina a saída
        /// inteira, esquenta, perde força e patina nas outras marchas até a chegada (mais de 1 s). Sem
        /// folga o acerto pararia em cima do degrau e qualquer peça nova derrubaria o carro.
        /// </summary>
        public const float ClutchTuneMassMarginKg = 30f;

        /// <summary>
        /// Regula a embreagem deslizante para a pista com a largada atual: procura a pressão base e o
        /// contrapeso que dão o menor tempo (grade e depois refino). Cada regulagem vale pelo pior tempo
        /// entre o carro como está e com <see cref="ClutchTuneMassMarginKg"/> a mais e a menos, para não
        /// ficar na beira de um degrau. Devolve false se não houver o que regular.
        /// </summary>
        public static bool TuneClutch(CarBuild build, TrackData track, RaceDistance distance = RaceDistance.M201)
        {
            if (track == null || !TuningRules.GetLimits(build).canEditClutch) return false;
            if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;
            TuneSetup tune = build.tune;
            DriverProfile driver = DriverProfile.Ideal();
            VehicleSpec first = CarPhysicsCalculator.BuildSpec(build, track);
            float launchRpm = first.hasTwoStep ? first.twoStepRpm : CarPhysicsCalculator.FindBestLaunchRpm(first, driver);

            float bestBase = tune.clutchBasePct;
            float bestWeight = tune.clutchCounterweightG;
            float bestTime = ClutchTrial(build, track, distance, driver, launchRpm, bestBase, bestWeight);

            // Grade grossa (10% de base, 6 g de contrapeso) e depois o refino em volta do melhor.
            // No acerto grosso (carro do adversário), a grade tem o dobro do passo.
            float[] baseSteps = QuickTune ? new[] { 20f, 10f } : new[] { 10f, 5f };
            float[] weightSteps = QuickTune ? new[] { 12f, 6f } : new[] { 6f, 2f };
            for (int pass = 0; pass < 2; pass++)
            {
                float baseFrom = pass == 0 ? TuningRules.ClutchBaseMinPct : Mathf.Max(TuningRules.ClutchBaseMinPct, bestBase - 10f);
                float baseTo = pass == 0 ? TuningRules.ClutchBaseMaxPct : Mathf.Min(TuningRules.ClutchBaseMaxPct, bestBase + 10f);
                float weightFrom = pass == 0 ? 0f : Mathf.Max(0f, bestWeight - 6f);
                float weightTo = pass == 0 ? TuningRules.ClutchCounterweightMaxG : Mathf.Min(TuningRules.ClutchCounterweightMaxG, bestWeight + 6f);
                float centerBase = bestBase, centerWeight = bestWeight;
                for (float b = baseFrom; b <= baseTo + 0.01f; b += baseSteps[pass])
                for (float w = weightFrom; w <= weightTo + 0.01f; w += weightSteps[pass])
                {
                    if (pass == 1 && Mathf.Abs(b - centerBase) < 0.01f && Mathf.Abs(w - centerWeight) < 0.01f) continue;
                    float time = ClutchTrial(build, track, distance, driver, launchRpm, b, w, bestTime);
                    if (time < bestTime - 0.001f)
                    {
                        bestTime = time;
                        bestBase = b;
                        bestWeight = w;
                    }
                }
            }

            tune.clutchBasePct = bestBase;
            tune.clutchCounterweightG = bestWeight;
            TuningRules.ClampTune(build);
            return true;
        }

        /// <summary>
        /// Four-link no anti-squat ideal da pista e amortecedores reguláveis: frente e traseira, uma de cada vez,
        /// pelo menor tempo. Devolve false se não houver o que regular.
        /// </summary>
        public static bool TuneChassis(CarBuild build, TrackData track, RaceDistance distance = RaceDistance.M201)
        {
            if (track == null) return false;
            TuneLimits limits = TuningRules.GetLimits(build);
            if (!limits.canEditAntiSquat && !limits.canEditDampers) return false;
            if (limits.canEditAntiSquat)
            {
                VehicleSpec probe = CarPhysicsCalculator.BuildSpec(build, track);
                build.tune.antiSquatPct = Mathf.Round(CarPhysicsCalculator.IdealAntiSquatPct(probe.trackGrip, probe.trackBumpiness) / 5f) * 5f;
                TuningRules.ClampTune(build);
            }

            if (!limits.canEditDampers) return true;
            DriverProfile driver = DriverProfile.Ideal();
            float launchRpm = LaunchRpmFor(build, track, driver);
            float[] settings = { 0f, 0.25f, 0.5f, 0.75f, 1f };
            for (int pass = 0; pass < 2; pass++)
            {
                float best = pass == 0 ? build.tune.damperFront : build.tune.damperRear;
                float bestTime = float.MaxValue;
                foreach (float v in settings)
                {
                    if (pass == 0) build.tune.damperFront = v;
                    else build.tune.damperRear = v;
                    float time = CarPhysicsCalculator.SafeLaunchRunTime(CarPhysicsCalculator.BuildSpec(build, track), driver, distance,
                        -1f, launchRpm);
                    if (time < bestTime - 0.0005f)
                    {
                        bestTime = time;
                        best = v;
                    }
                }

                if (pass == 0) build.tune.damperFront = best;
                else build.tune.damperRear = best;
            }

            TuningRules.ClampTune(build);
            return true;
        }

        /// <summary>
        /// Nitro: abertura e atraso pelo menor tempo, com o risco do motor dentro da margem (nitro cedo demais só
        /// patina; aberto demais detona ou passa do que o miolo aguenta). Devolve false sem kit.
        /// </summary>
        public static bool TuneNitro(CarBuild build, TrackData track, RaceDistance distance = RaceDistance.M201)
        {
            if (track == null || !TuningRules.GetLimits(build).canEditNitro) return false;
            DriverProfile driver = DriverProfile.Ideal();
            float launchRpm = LaunchRpmFor(build, track, driver);
            float[] shots = { 100f, 75f, 50f, 25f, TuningRules.NitroShotMinPct };
            float[] delays = { 0f, 0.4f, 0.8f, 1.2f, 1.8f, 2.5f };
            float bestShot = build.tune.nitroShotPct;
            float bestDelay = build.tune.nitroDelaySec;
            float bestTime = float.MaxValue;
            foreach (float shot in shots)
            foreach (float delay in delays)
            {
                build.tune.nitroShotPct = shot;
                build.tune.nitroDelaySec = delay;
                float time = CarPhysicsCalculator.SafeLaunchRunTime(CarPhysicsCalculator.BuildSpec(build, track), driver, distance, -1f,
                    launchRpm, true);
                if (time < bestTime - 0.0005f)
                {
                    bestTime = time;
                    bestShot = shot;
                    bestDelay = delay;
                }
            }

            build.tune.nitroShotPct = bestShot;
            build.tune.nitroDelaySec = bestDelay;
            TuningRules.ClampTune(build);
            return true;
        }

        private static float LaunchRpmFor(CarBuild build, TrackData track, DriverProfile driver)
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            return spec.hasTwoStep ? spec.twoStepRpm : CarPhysicsCalculator.FindBestLaunchRpm(spec, driver);
        }

        /// <summary>
        /// Pior tempo (com a margem de segurança) da regulagem entre o carro como está e com
        /// <see cref="ClutchTuneMassMarginKg"/> a mais e a menos. Para de contar assim que passa de
        /// <paramref name="bound"/> (o melhor até aqui): essa regulagem já perdeu.
        /// </summary>
        private static float ClutchTrial(CarBuild build, TrackData track, RaceDistance distance, DriverProfile driver,
            float launchRpm, float basePct, float weightG, float bound = float.MaxValue)
        {
            build.tune.clutchBasePct = basePct;
            build.tune.clutchCounterweightG = weightG;
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            float worst = CarPhysicsCalculator.SafeLaunchRunTime(spec, driver, distance, -1f, launchRpm);
            float mass = spec.massKg;
            for (int side = 0; side < 2 && worst < bound; side++)
            {
                spec.massKg = mass + (side == 0 ? ClutchTuneMassMarginKg : -ClutchTuneMassMarginKg);
                worst = Mathf.Max(worst, CarPhysicsCalculator.SafeLaunchRunTime(spec, driver, distance, -1f, launchRpm));
            }

            spec.massKg = mass;
            return worst;
        }

        // ---- kits por componente (os mesmos números dos kits de antes da divisão)
        private static readonly string[] Cam = { "comando_272", "molas_reforcadas" };
        private static readonly string[] PortedHead = { "cabecote_valvulas_maiores", "comando_284", "molas_duplas" };
        private static readonly string[] RaceHead = { "cabecote_cnc", "comando_296", "molas_titanio" };
        private static readonly string[] ForgedBottomEnd = { "pistoes_forjados", "bielas_forjadas_i", "junta_mls" };
        /// <summary>Miolo do turbo de pista: pistões e bielas de competição, virabrequim nitretado e bloco encamisado.</summary>
        private static readonly string[] TrackBottomEnd =
            { "pistoes_forjados_competicao", "bielas_forjadas_h", "virabrequim_nitretado", "bloco_encamisado", "junta_mls_prisioneiros" };
        private static readonly string[] RaceBottomEnd =
            { "pistoes_forjados_competicao", "bielas_forjadas_h", "virabrequim_forjado", "bloco_encamisado", "junta_mls_prisioneiros" };
        private static readonly string[] Ecu = { "modulo_ft300", "bicos_80", "bomba_alta" };
        private static readonly string[] EcuPro = { "modulo_ft600", "bicos_duplos_200", "bomba_mecanica" };

        /// <summary>O semi-slick na largura do antigo "radial largo" (80% do caminho até a caixa de roda).</summary>
        private static string WideRadial(GameDatabase database, CarData car)
        {
            return SizedTire(database, car, "pneu_radial", 0.8f);
        }

        private static string SizedTire(GameDatabase database, CarData car, string baseId, float fraction)
        {
            PartData tire = database.GetPart(baseId);
            if (tire == null || !TireSizes.Allows(tire)) return baseId;
            return TireSizes.MakeId(tire, TireSizes.WidthAtFraction(car, tire, fraction));
        }

        /// <summary>Folga de vazão que a preparação deixa nos bicos e na bomba.</summary>
        public const float FuelMargin = 0.10f;

        /// <summary>Bicos e bombas de prateleira, do menor para o maior.</summary>
        private static readonly string[] InjectorLadder =
            { "bicos_80", "bicos_120", "bicos_160", "bicos_225", "bicos_duplos_200", "bicos_duplos_350", "bicos_nitro" };
        private static readonly string[] PumpLadder = { "bomba_alta", "bomba_450", "bomba_dupla", "bomba_mecanica", "bomba_mecanica_nitro" };

        /// <summary>
        /// Sobe bicos e bomba, um degrau de cada vez (o que estiver faltando), até o motor não ficar pobre na pressão e no
        /// combustível da preparação. Nunca troca por um menor que o do pacote.
        /// </summary>
        private static void EnoughFuel(GameDatabase database, CarBuild build)
        {
            for (int attempt = 0; attempt < InjectorLadder.Length + PumpLadder.Length; attempt++)
            {
                // Com 10% de folga: o mapa da injeção enriquece a mistura com pressão.
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, null);
                spec.fuelFlowCapCv *= 1f - FuelMargin;
                if (CarPhysicsCalculator.MaxLeanSeverity(spec) <= 0.005f) return;
                string[] ladder = CarPhysicsCalculator.InjectorFlowCv(build) <= CarPhysicsCalculator.FuelPumpCapacityCv(build)
                    ? InjectorLadder
                    : PumpLadder;
                if (!StepUp(database, build, ladder) && !StepUp(database, build, ladder == InjectorLadder ? PumpLadder : InjectorLadder))
                    return;
            }
        }

        /// <summary>Monta o próximo degrau acima do instalado (ou o primeiro, se o instalado é o original). False no topo.</summary>
        private static bool StepUp(GameDatabase database, CarBuild build, string[] ladder)
        {
            PartData current = build.GetPart(database.GetPart(ladder[0]).slot);
            int index = -1;
            for (int i = 0; i < ladder.Length; i++)
                if (current != null && current.id == ladder[i]) index = i;
            for (int i = index + 1; i < ladder.Length; i++)
            {
                PartData next = database.GetPart(ladder[i]);
                if (next != null && build.Install(next)) return true;
            }

            return false;
        }

        private static void Install(GameDatabase database, CarBuild build, params string[] partIds)
        {
            for (int i = 0; i < partIds.Length; i++)
            {
                List<PartData> found = database.GetPartOrLegacy(partIds[i], build.car);
                for (int j = 0; j < found.Count; j++) build.Install(found[j]);
            }
        }
    }
}
