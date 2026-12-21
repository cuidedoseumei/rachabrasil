using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Tuning;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Todo acerto automático deixa margem de segurança até a quebra; quando uma peça não deixa
    /// acertar o carro com margem, o jogo avisa qual é.
    /// </summary>
    public class TuneSafetyTests
    {
        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        private static RunState Predict(CarBuild build, RaceDistance distance = RaceDistance.M201)
        {
            return CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, distance).predictedRun.state;
        }

        /// <summary>Um carro de cada tipo: nacional pequeno, AP, V8, japonês de giro alto e integral.</summary>
        private static readonly string[] SampleCars =
            { "fusqueta_1600", "golzera_quadrado_ap", "mavericao_v8", "civiczao_vti", "lancerao_evo" };

        [Test]
        public void ReadyMadeCars_AreTunedInsideTheSafetyMargin()
        {
            var failures = new List<string>();
            foreach (string carId in SampleCars)
            foreach (CarPrep prep in new[] { CarPrep.Mexido, CarPrep.AspiradoForte, CarPrep.TurboDeRua, CarPrep.TurboForte, CarPrep.Bolido })
            {
                CarBuild build = BuildPresets.Create(Db, Db.GetCar(carId), prep, EventClass.Livre, TestGarage.Velopark);
                PerformanceSummary summary = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M201);
                RunState st = summary.predictedRun.state;
                string name = carId + " " + prep + ": ";

                List<BuildWarning> issues = TuneSafety.Review(build, summary, true);
                foreach (BuildWarning issue in issues) failures.Add(name + issue.message);
                if (TuneSafety.EngineRisk(st) > TuneSafety.MaxRiskPerRun + 1e-4f)
                    failures.Add(name + "motor com " + TuneSafety.EngineRisk(st).ToString("P2"));
                if (TuneSafety.GearboxRisk(st) > TuneSafety.MaxRiskPerRun + 1e-4f)
                    failures.Add(name + "câmbio com " + TuneSafety.GearboxRisk(st).ToString("P2"));
                if (summary.spec.clutchSlipper && TuneSafety.ClutchHeatShare(summary.spec, st) > TuneSafety.MaxSlipperHeatShare + 0.005f)
                    failures.Add(name + "embreagem com " + TuneSafety.ClutchHeatShare(summary.spec, st).ToString("P0") + " do calor");
                if (summary.spec.ecuActive && CarPhysicsCalculator.MaxKnockIndexDeg(summary.spec) > -TuneSafety.KnockMarginDeg + 0.05f)
                    failures.Add(name + "ponto a " + (-CarPhysicsCalculator.MaxKnockIndexDeg(summary.spec)).ToString("0.0") + "° da detonação");
            }

            Assert.IsEmpty(failures, string.Join("\n", failures));
        }

        [Test]
        public void QuickRacePrep_LowersTheBoostUntilTheEngineHasMargin()
        {
            // O Fusqueta no Turbo Forte do pacote (1,7 bar) passava de 10% de quebra por puxada; com as forjadas
            // valendo meio a meio sobre um motor típico (o miolo do Fusca é fraco) e o torque por bar de um
            // motor real, fica perto de 1%: ainda o dobro da margem do acerto.
            CarBuild build = CarBuild.CreateStock(Db.GetCar("fusqueta_1600"), Db);
            BuildPresets.Apply(Db, build, CarPrep.TurboForte);
            // Toda a pressão que a turbina do pacote dá: bem acima do que o miolo do Fusca segura.
            build.tune.boostBar = TuningRules.GetLimits(build).boostMax;
            float packageBoost = build.tune.boostBar;
            Assert.Greater(TuneSafety.EngineRisk(Predict(build)), TuneSafety.MaxRiskPerRun * 1.5f, "Sem o acerto com margem o pacote quebra");

            List<BuildWarning> issues = BuildPresets.TuneForTrack(build, TestGarage.Velopark);
            Assert.IsEmpty(issues, string.Join("\n", issues.Select(i => i.message)));
            Assert.Less(build.tune.boostBar, packageBoost - 0.1f);
            Assert.LessOrEqual(TuneSafety.EngineRisk(Predict(build)), TuneSafety.MaxRiskPerRun + 1e-4f);
        }

        [Test]
        public void LimitBoost_KeepsTheHighestBoostInsideTheMargin()
        {
            CarBuild build = TestGarage.GolzeraTurbo(2.2f, false);
            TuningRules.ClampTune(build);
            Assert.IsTrue(BuildPresets.LimitBoost(build, TestGarage.Velopark));
            float limited = build.tune.boostBar;
            Assert.LessOrEqual(TuneSafety.EngineRisk(Predict(build)), TuneSafety.MaxRiskPerRun + 1e-4f);

            build.tune.boostBar = limited + 0.05f;
            Assert.Greater(TuneSafety.EngineRisk(Predict(build)), TuneSafety.MaxRiskPerRun, "0,05 bar a mais já sai da margem");
        }

        [Test]
        public void AutoTiming_StopsShortOfKnock()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.0f, true);
            build.tune.ignitionTimingDeg = 10f;
            TuningRules.ClampTune(build);
            BuildPresets.TuneTiming(build, TestGarage.Velopark);
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
            Assert.LessOrEqual(CarPhysicsCalculator.MaxKnockIndexDeg(spec), -TuneSafety.KnockMarginDeg + 0.05f);
        }

        [Test]
        public void LaunchTune_KeepsTheSlipperClutchCool_WithTheCatalogBiturbo()
        {
            // O Lancer Evo com tudo do topo e a biturbo do catálogo na gasolina: o acerto da largada
            // pelo menor tempo deixava a deslizante esquentar além do aviso.
            CarBuild build = CarBuild.CreateStock(Db.GetCar("lancerao_evo"), Db);
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                var slot = (PartSlot)i;
                if (slot == PartSlot.Turbina) continue;
                PartData best = Db.GetParts(slot).Where(p => { string r; return build.CanInstall(p, out r); })
                    .OrderByDescending(p => p.tier).FirstOrDefault();
                if (best != null) build.Install(best);
            }

            build.Install(Db.GetPart("biturbo_082_roletado"));
            build.fuel = FuelType.GasolinaPremium;
            build.tune.boostBar = TuningRules.GetTurboMaxBoostBar(build);
            TuningRules.ClampTune(build);
            CarPhysicsCalculator.RefreshDefaultEcuMap(build, true);

            BuildPresets.TuneLaunch(build, TestGarage.Velopark, RaceDistance.M402);
            PerformanceSummary summary = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M402);
            Assert.LessOrEqual(TuneSafety.ClutchHeatShare(summary.spec, summary.predictedRun.state), TuneSafety.MaxSlipperHeatShare + 0.005f);
            Assert.IsFalse(TestGarage.HasWarning(summary, BuildWarningType.EmbreagemPatinando));
        }

        private static TuningManager Workshop(CarBuild build)
        {
            return new TuningManager(Db, build, null, TestGarage.Velopark, RaceDistance.M201);
        }

        [Test]
        public void Workshop_AutoTune_NamesTheClutchThatCannotHoldTheEngine()
        {
            // Turbo forte com a embreagem original: nenhum acerto evita que ela patine.
            CarBuild build = TestGarage.Build("golzera_quadrado_ap", "injecao_programavel", "turbina_media", "cambio_forjado",
                "miolo_forjado", "pneu_radial_largo");
            build.fuel = FuelType.Etanol;
            build.tune.boostBar = 1.6f;
            TuningManager workshop = Workshop(build);

            Assert.IsTrue(workshop.AutoTuneLaunch());
            List<BuildWarning> issues = workshop.AutoTuneIssues;
            Assert.IsNotEmpty(issues);
            Assert.AreEqual(BuildWarningType.AcertoSemMargem, issues[0].type);
            StringAssert.Contains("Embreagem Original", issues[0].message);
            Assert.IsTrue(TestGarage.HasWarning(workshop.Summary, BuildWarningType.AcertoSemMargem), "O aviso fica na lista da oficina");

            // Com uma embreagem que segura o motor, o aviso some.
            string reason;
            Assert.IsTrue(workshop.BuyOrInstall(Db.GetPart("embreagem_ceramica"), out reason), reason);
            Assert.IsFalse(TestGarage.HasWarning(workshop.Summary, BuildWarningType.AcertoSemMargem));
            Assert.IsTrue(workshop.AutoTuneLaunch());
            Assert.IsEmpty(workshop.AutoTuneIssues, string.Join("\n", workshop.AutoTuneIssues.Select(i => i.message)));
        }

        [Test]
        public void Workshop_AutoTuneIssue_LastsUntilTheNextChange()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap", "injecao_programavel", "turbina_media", "cambio_forjado",
                "miolo_forjado", "pneu_radial_largo");
            build.fuel = FuelType.Etanol;
            build.tune.boostBar = 1.6f;
            TuningManager workshop = Workshop(build);
            workshop.AutoTuneLaunch();
            Assert.IsNotEmpty(workshop.AutoTuneIssues);

            workshop.SetTirePressure(build.tune.tirePressurePsi + 1f);
            Assert.IsEmpty(workshop.AutoTuneIssues, "Mexeu no carro: o acerto já não é o automático");
        }

        [Test]
        public void InstallingASlipperClutch_TunesItForTheTrack()
        {
            CarBuild build = TestGarage.GolzeraTurbo(1.4f, true);
            TuningManager workshop = Workshop(build);
            string reason;
            Assert.IsTrue(workshop.BuyOrInstall(Db.GetPart("embreagem_multidisco"), out reason), reason);
            bool factory = System.Math.Abs(build.tune.clutchBasePct - TuningRules.ClutchBaseDefaultPct) < 0.01f &&
                           System.Math.Abs(build.tune.clutchCounterweightG - TuningRules.ClutchCounterweightDefaultG) < 0.01f;
            Assert.IsFalse(factory, "A deslizante já sai acertada para a pista");
            Assert.IsFalse(TestGarage.HasWarning(workshop.Summary, BuildWarningType.EmbreagemSemAcerto));
        }
    }
}
