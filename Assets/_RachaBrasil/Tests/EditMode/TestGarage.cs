using System;
using System.Collections.Generic;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.Tests
{
    /// <summary>Atalhos para montar carros nos testes a partir do catálogo inicial.</summary>
    internal static class TestGarage
    {
        private static GameDatabase database;

        public static GameDatabase Database
        {
            get { return database ?? (database = StarterCatalog.CreateDatabase()); }
        }

        public static TrackData Track(string id)
        {
            TrackData track = Database.GetTrack(id);
            if (track == null) throw new ArgumentException("Pista inexistente: " + id);
            return track;
        }

        public static TrackData Velopark
        {
            get { return Track("velopark"); }
        }

        /// <summary>Carro original com as peças informadas instaladas por cima.</summary>
        public static CarBuild Build(string carId, params string[] partIds)
        {
            CarData car = Database.GetCar(carId);
            if (car == null) throw new ArgumentException("Carro inexistente: " + carId);

            CarBuild build = CarBuild.CreateStock(car, Database);
            foreach (string partId in partIds) InstallAll(build, partId);
            return build;
        }

        /// <summary>
        /// Monta a peça do ID; um ID de kit antigo ("miolo_forjado", "injecao_programavel"...) monta as
        /// peças por componente que o substituem, como um save antigo.
        /// </summary>
        public static bool InstallAll(CarBuild build, string partId)
        {
            List<PartData> parts = Database.GetPartOrLegacy(partId, build.car);
            if (parts.Count == 0) throw new ArgumentException("Peça inexistente: " + partId);
            foreach (PartData part in parts)
            {
                // Carro carburado de fábrica: bicos e injeção pedem a conversão antes, como no save antigo.
                if (build.car.carbureted && InductionRules.NeedsInjection(part) &&
                    !InductionRules.IsInjected(build.car, build.GetPart(PartSlot.Admissao)))
                    build.Install(Database.GetPart(InductionRules.ConversionId));
                if (!build.Install(part)) throw new InvalidOperationException("Não foi possível instalar: " + part.id);
            }

            return true;
        }

        /// <summary>Golzera AP turbo "de rua": turbina média, injeção programável, etanol.</summary>
        public static CarBuild GolzeraTurbo(float boostBar, bool forged, string tireId = "pneu_radial_largo")
        {
            // Com turbo a embreagem original patina: o Golzera de teste usa a cerâmica.
            var parts = new List<string> { "injecao_programavel", "turbina_media", "cambio_forjado", "embreagem_ceramica", tireId };
            // Bobinas individuais: a ignição original falha com pressão acima de 1 bar.
            if (boostBar > PhysicsConstants.StockIgnitionLoadBar) parts.Add("ignicao_bobinas_individuais");
            if (forged) parts.Add("miolo_forjado");
            CarBuild build = Build("golzera_quadrado_ap", parts.ToArray());
            build.fuel = FuelType.Etanol;
            build.tune.boostBar = boostBar;
            build.tune.twoStepRpm = 4500f;
            return build;
        }

        /// <summary>
        /// Preparação pronta (<see cref="BuildPresets.Create"/>) com a wastegate externa que a turbina
        /// pede: turbina de 60 mm para cima não tem válvula interna. Enquanto a lista do Bólido não traz a válvula,
        /// ela entra aqui antes da encomenda e do acerto; quando trouxer, isto é o mesmo que o Create.
        /// </summary>
        public static CarBuild Preset(CarData car, CarPrep prep, EventClass eventClass = EventClass.Livre,
            TrackData track = null, RaceDistance distance = RaceDistance.M201)
        {
            CarBuild probe = CarBuild.CreateStock(car, Database);
            BuildPresets.Apply(Database, probe, prep, eventClass);
            if (CarPhysicsCalculator.WastegateCreepBar(probe) <= 0f)
                return BuildPresets.Create(Database, car, prep, eventClass, track, distance);

            CarBuild build = probe;
            build.Install(Database.GetPart("wastegate_60"));
            TuningRules.ClampTune(build);
            BuildPresets.OrderSpecialParts(Database, build, prep, track, distance);
            BuildPresets.TuneForTrack(build, track, distance);
            if (BuildPresets.FitRequiredCage(Database, build, track, distance))
                BuildPresets.TuneForTrack(build, track, distance);
            return build;
        }

        public static RunResult Run(CarBuild build, TrackData track, RaceDistance distance)
        {
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, track);
            return CarPhysicsCalculator.SimulateRun(spec, distance, DriverProfile.Ideal(), RunOptions.Prediction());
        }

        public static bool HasWarning(PerformanceSummary summary, BuildWarningType type)
        {
            foreach (BuildWarning warning in summary.warnings)
                if (warning.type == type) return true;
            return false;
        }
    }
}
