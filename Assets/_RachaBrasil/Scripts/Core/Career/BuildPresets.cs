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
        /// <summary>Tudo no máximo: slick, metanol, turbina grande.</summary>
        Bolido = 5
    }

    /// <summary>Classe de um evento. A categoria oficial (DA, TA, DTR...) sai dela mais a tração do carro.</summary>
    public enum EventClass
    {
        /// <summary>No Prep: entra qualquer carro inteiro.</summary>
        Livre = 0,
        Aspirado = 1,
        TurboRadial = 2,
        TurboSlick = 3
    }

    /// <summary>Monta carros preparados a partir do carro de fábrica.</summary>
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
                case CarPrep.Bolido: return "Bólido";
                default: return "Original";
            }
        }

        public static string ToLabel(this EventClass eventClass)
        {
            switch (eventClass)
            {
                case EventClass.Aspirado: return "Aspirados (DA/TA)";
                case EventClass.TurboRadial: return "Turbo Radial (DTR/TTR)";
                case EventClass.TurboSlick: return "Turbo Slick (DTS/TTS)";
                default: return "Livre (No Prep)";
            }
        }

        /// <summary>
        /// Carro novo com a preparação pedida. Se <paramref name="eventClass"/> for uma classe
        /// oficial, a preparação é ajustada para caber na regra (sem turbo em Aspirado, sem slick
        /// em Turbo Radial). Com <paramref name="track"/>, a largada e o ponto já saem acertados para a pista
        /// e a <paramref name="distance"/> do evento.
        /// </summary>
        public static CarBuild Create(GameDatabase database, CarData car, CarPrep prep,
            EventClass eventClass = EventClass.Livre, TrackData track = null, RaceDistance distance = RaceDistance.M201)
        {
            CarBuild build = CarBuild.CreateStock(car, database);
            Apply(database, build, prep, eventClass);
            TuneLaunch(build, track, distance);
            if (TuneTiming(build, track, distance)) TuneLaunch(build, track, distance);
            return build;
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

            // O índice de detonação sobe grau a grau com o ponto: o mais adiantado sem detonar.
            float safeMax = Mathf.Floor(first.timingDeg - CarPhysicsCalculator.MaxKnockIndexDeg(first));
            float hi = Mathf.Min(safeMax, PhysicsConstants.TimingMbtDeg);
            float lo = Mathf.Min(0f, hi);

            float best = start;
            float bestTime = float.MaxValue;
            for (float t = lo; t <= hi + 0.01f; t += 1f)
            {
                tune.ignitionTimingDeg = t;
                float time = CarPhysicsCalculator.LaunchRunTime(CarPhysicsCalculator.BuildSpec(build, track), driver, distance, -1f, launchRpm);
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

            if (eventClass == EventClass.Aspirado && prep > CarPrep.AspiradoForte) prep = CarPrep.AspiradoForte;
            if ((eventClass == EventClass.TurboRadial || eventClass == EventClass.TurboSlick) &&
                prep < CarPrep.TurboDeRua && !factoryTurbo)
                prep = CarPrep.TurboDeRua;

            float liters = car.engine.DisplacementLiters;
            float boost = 0f;
            float timing = 0f;

            switch (prep)
            {
                case CarPrep.Mexido:
                    Install(database, build, Cam);
                    Install(database, build, "suspensao_rosca", "pneu_radial");
                    break;

                case CarPrep.AspiradoForte:
                    Install(database, build, PortedHead);
                    Install(database, build, Ecu);
                    Install(database, build, "cambio_forjado", "suspensao_rosca", "pneu_radial_largo");
                    build.fuel = FuelType.Etanol;
                    timing = 3f;
                    break;

                case CarPrep.TurboDeRua:
                    Install(database, build, Ecu);
                    Install(database, build, ForgedBottomEnd);
                    Install(database, build, "cambio_forjado", "suspensao_rosca", "pneu_radial_largo", ClutchFor(car, prep));
                    if (!factoryTurbo) Install(database, build, liters < 1.2f ? "turbina_pequena" : "turbina_media");
                    build.fuel = FuelType.Etanol;
                    boost = factoryTurbo ? car.engine.factoryBoostBar + 0.3f : 1.0f;
                    break;

                case CarPrep.TurboForte:
                    Install(database, build, EcuPro);
                    Install(database, build, ForgedBottomEnd);
                    Install(database, build, PortedHead);
                    Install(database, build, "cambio_forjado", "suspensao_rosca", "pneu_radial_largo", ClutchFor(car, prep));
                    if (!factoryTurbo) Install(database, build, liters < 1.2f ? "turbina_pequena" : "turbina_media");
                    build.fuel = FuelType.Etanol;
                    boost = factoryTurbo ? car.engine.factoryBoostBar + 0.6f : 1.7f;
                    timing = 2f;
                    break;

                case CarPrep.Bolido:
                    Install(database, build, RaceBottomEnd);
                    Install(database, build, RaceHead);
                    Install(database, build, EcuPro);
                    Install(database, build, "cambio_powershift", "diferencial_reforcado", "suspensao_drag", "pneu_slick",
                        ClutchFor(car, prep));
                    Install(database, build, liters < 1.5f ? "turbina_media" : "turbina_grande_roletada");
                    build.fuel = FuelType.Metanol;
                    boost = 2.4f;
                    timing = 2f;
                    break;
            }

            // Turbo Radial não aceita slick.
            if (eventClass == EventClass.TurboRadial && build.TireType == TireType.Slick)
                Install(database, build, "pneu_radial_largo");

            if (boost > 0f) build.tune.boostBar = boost;
            build.tune.ignitionTimingDeg = timing;
            if (prep >= CarPrep.AspiradoForte) build.tune.revLimitRpm = TuningRules.GetSafeRpm(build);
            TuningRules.ClampTune(build);

            // Quem anda rápido de verdade corre com paraquedas (ele abre sozinho na chegada).
            if (prep >= CarPrep.TurboForte) Install(database, build, "paraquedas_arrancada");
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
            return prep >= CarPrep.TurboDeRua ? "embreagem_multidisco" : "embreagem_original";
        }

        /// <summary>
        /// Acerta a largada para a pista: a embreagem deslizante (pressão base e contrapeso), o giro do
        /// two-step e, com turbina e injeção programável, a pressão de largada e a rampa. A embreagem é
        /// acertada antes e depois do resto, porque um depende do outro.
        /// </summary>
        public static void TuneLaunch(CarBuild build, TrackData track, RaceDistance distance = RaceDistance.M201)
        {
            if (track == null) return;
            if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;
            bool slipper = TuningRules.GetLimits(build).canEditClutch;
            if (slipper) TuneClutch(build, track, distance);
            if (!TuningRules.HasTwoStep(build)) return;

            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            float rpm;
            if (spec.hasLaunchBoost)
            {
                float rampSec;
                float boost = CarPhysicsCalculator.FindBestLaunchBoost(spec, DriverProfile.Ideal(), distance, -1f, out rpm, out rampSec);
                build.tune.launchBoostBar = boost >= spec.targetBoostBar - 0.001f ? 0f : Mathf.Round(boost / 0.05f) * 0.05f;
                build.tune.launchBoostRampSec = build.tune.launchBoostBar <= 0f ||
                                                Mathf.Abs(rampSec - TuningRules.LaunchBoostRampDefaultSec) < 0.001f
                    ? 0f
                    : rampSec;
            }
            else
            {
                rpm = CarPhysicsCalculator.FindBestLaunchRpm(spec, DriverProfile.Ideal());
            }

            build.tune.twoStepRpm = Mathf.Round(rpm / 50f) * 50f;
            TuningRules.ClampTune(build);
            if (slipper) TuneClutch(build, track, distance);
        }

        /// <summary>
        /// Regula a embreagem deslizante para a pista com a largada atual: procura a pressão base e o
        /// contrapeso que dão o menor tempo (grade e depois refino). Devolve false se não houver o que regular.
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
            float[] baseSteps = { 10f, 5f };
            float[] weightSteps = { 6f, 2f };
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
                    float time = ClutchTrial(build, track, distance, driver, launchRpm, b, w);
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

        private static float ClutchTrial(CarBuild build, TrackData track, RaceDistance distance, DriverProfile driver,
            float launchRpm, float basePct, float weightG)
        {
            build.tune.clutchBasePct = basePct;
            build.tune.clutchCounterweightG = weightG;
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            return CarPhysicsCalculator.LaunchRunTime(spec, driver, distance, -1f, launchRpm);
        }

        // ---- kits por componente (os mesmos números dos kits de antes da divisão)
        private static readonly string[] Cam = { "comando_272", "molas_reforcadas" };
        private static readonly string[] PortedHead = { "cabecote_valvulas_maiores", "comando_284", "molas_duplas" };
        private static readonly string[] RaceHead = { "cabecote_cnc", "comando_296", "molas_titanio" };
        private static readonly string[] ForgedBottomEnd = { "pistoes_forjados", "bielas_forjadas_i", "junta_mls" };
        private static readonly string[] RaceBottomEnd =
            { "pistoes_forjados_competicao", "bielas_forjadas_h", "virabrequim_forjado", "bloco_encamisado", "junta_mls_prisioneiros" };
        private static readonly string[] Ecu = { "modulo_ft300", "bicos_80", "bomba_alta" };
        private static readonly string[] EcuPro = { "modulo_ft600", "bicos_duplos_200", "bomba_mecanica" };

        private static void Install(GameDatabase database, CarBuild build, params string[] partIds)
        {
            for (int i = 0; i < partIds.Length; i++)
            {
                List<PartData> found = database.GetPartOrLegacy(partIds[i]);
                for (int j = 0; j < found.Count; j++) build.Install(found[j]);
            }
        }
    }
}
