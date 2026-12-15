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
        /// em Turbo Radial). Com <paramref name="track"/>, o two-step já sai regulado para a pista.
        /// </summary>
        public static CarBuild Create(GameDatabase database, CarData car, CarPrep prep,
            EventClass eventClass = EventClass.Livre, TrackData track = null)
        {
            CarBuild build = CarBuild.CreateStock(car, database);
            Apply(database, build, prep, eventClass);
            TuneLaunch(build, track);
            return build;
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
                    Install(database, build, "cambio_forjado", "suspensao_rosca", "pneu_radial_largo");
                    if (!factoryTurbo) Install(database, build, liters < 1.2f ? "turbina_pequena" : "turbina_media");
                    build.fuel = FuelType.Etanol;
                    boost = factoryTurbo ? car.engine.factoryBoostBar + 0.3f : 1.0f;
                    break;

                case CarPrep.TurboForte:
                    Install(database, build, EcuPro);
                    Install(database, build, ForgedBottomEnd);
                    Install(database, build, PortedHead);
                    Install(database, build, "cambio_forjado", "suspensao_rosca", "pneu_radial_largo");
                    if (!factoryTurbo) Install(database, build, liters < 1.2f ? "turbina_pequena" : "turbina_media");
                    build.fuel = FuelType.Etanol;
                    boost = factoryTurbo ? car.engine.factoryBoostBar + 0.6f : 1.7f;
                    timing = 2f;
                    break;

                case CarPrep.Bolido:
                    Install(database, build, RaceBottomEnd);
                    Install(database, build, RaceHead);
                    Install(database, build, EcuPro);
                    Install(database, build, "cambio_powershift", "diferencial_reforcado", "suspensao_drag", "pneu_slick");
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
        /// Regula o two-step no giro em que o carro sai melhor na pista (se tiver two-step) e, com
        /// turbina e injeção programável, também a pressão de largada.
        /// </summary>
        public static void TuneLaunch(CarBuild build, TrackData track, RaceDistance distance = RaceDistance.M201)
        {
            if (track == null || !TuningRules.HasTwoStep(build)) return;
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            float rpm;
            if (spec.hasLaunchBoost)
            {
                if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;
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
