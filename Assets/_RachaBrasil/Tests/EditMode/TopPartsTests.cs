using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// As peças do topo de linha não podem ser o gargalo: com tudo do melhor montado e a turbina no
    /// máximo, quem limita o carro é o motor e a turbina, não os bicos, a bomba, os pistões, a junta,
    /// a embreagem ou o câmbio.
    /// </summary>
    public class TopPartsTests
    {
        private static readonly FuelType[] Fuels =
        {
            FuelType.GasolinaPremium, FuelType.Etanol, FuelType.Metanol, FuelType.Nitrometano
        };

        /// <summary>
        /// Os avisos que dizem "esta peça não dá conta". O miolo e a pressão ficam de fora de propósito
        /// (pedido de 19/12/2026): o billet foi reduzido para valores reais e passa a ser o teto do motor,
        /// então com a maior turbina no talo é o motor que limita, como na vida real. Bicos, bomba,
        /// embreagem, câmbio e turbina continuam não podendo segurar o carro.
        /// </summary>
        private static readonly BuildWarningType[] Bottlenecks =
        {
            BuildWarningType.BicosInsuficientes, BuildWarningType.CambioSobrecarregado,
            BuildWarningType.EmbreagemPatinando, BuildWarningType.TurbinaAfogada
        };

        /// <summary>O carro com a peça de maior nível de cada componente, a turbina dada e a pressão no máximo.</summary>
        private static CarBuild TopBuild(CarData car, FuelType fuel, PartData turbo)
        {
            GameDatabase db = TestGarage.Database;
            CarBuild build = CarBuild.CreateStock(car, db);
            // Carro carburado: a conversão para injeção antes do módulo, dos bicos e da admissão de topo.
            if (car.carbureted) build.Install(db.GetPart(InductionRules.ConversionId));
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                var slot = (PartSlot)i;
                // Nitro e lastro não são "a melhor peça": um soma potência por fora, o outro só pesa.
                if (slot == PartSlot.Turbina || slot == PartSlot.Nitro || slot == PartSlot.Lastro) continue;
                PartData best = db.GetParts(slot).Where(p => { string r; return build.CanInstall(p, out r); })
                    .OrderByDescending(p => p.tier).FirstOrDefault();
                if (best != null) build.Install(best);
            }

            build.Install(turbo);
            build.fuel = fuel;
            build.tune.boostBar = TuningRules.GetTurboMaxBoostBar(build);
            TuningRules.ClampTune(build);
            CarPhysicsCalculator.RefreshDefaultEcuMap(build, true);
            return build;
        }

        /// <summary>Turbinas sob medida, de uma média até uma biturbo maior que a do catálogo.</summary>
        private static List<PartData> BiggestTurbos()
        {
            GameDatabase db = TestGarage.Database;
            var sizes = new[] { new[] { 1f, 62f, 0.82f }, new[] { 1f, 72f, 0.88f }, new[] { 1f, 84f, 0.94f },
                                new[] { 2f, 72f, 0.82f }, new[] { 2f, 84f, 0.94f } };
            return sizes.Select(v => db.GetSpecialOrder(PartSlot.Turbina, false,
                SpecialOrders.Values(PartSlot.Turbina, "count", v[0], "wheel", v[1], "ar", v[2]))).ToList();
        }

        /// <summary>A turbina que dá mais potência neste carro (a que o jogador escolheria para ir no talo).</summary>
        private static PartData BestTurbo(CarData car, FuelType fuel)
        {
            PartData best = null;
            float bestCv = 0f;
            foreach (PartData turbo in BiggestTurbos())
            {
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(TopBuild(car, fuel, turbo), TestGarage.Velopark);
                float cv = CarPhysicsCalculator.ComputeDyno(spec).peakPowerCv;
                if (cv > bestCv)
                {
                    bestCv = cv;
                    best = turbo;
                }
            }

            return best;
        }

        [Test]
        public void TopFuelSystem_FeedsTheBiggestTurbo_OnEveryCarAndFuel()
        {
            PartData biggest = BiggestTurbos().OrderByDescending(p => p.turboFlowCapacityCv).First();
            var failures = new List<string>();
            foreach (CarData car in TestGarage.Database.cars)
            foreach (FuelType fuel in Fuels)
            {
                // Com o mapa padrão (rico, ~λ 0,70): sobra vazão até para enriquecer.
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(TopBuild(car, fuel, biggest), TestGarage.Velopark);
                float lean = CarPhysicsCalculator.MaxLeanSeverity(spec);
                if (lean > 0f) failures.Add(car.id + " " + fuel + ": falta " + (lean * 100f).ToString("0") + "% de combustível");
            }

            Assert.IsEmpty(failures, string.Join("\n", failures));
        }

        [Test]
        public void TopParts_AreNotTheBottleneck_WithTheBestTurboAtFullBoost()
        {
            var failures = new List<string>();
            foreach (CarData car in TestGarage.Database.cars)
            foreach (FuelType fuel in new[] { FuelType.GasolinaPremium, FuelType.Nitrometano })
            {
                CarBuild build = TopBuild(car, fuel, BestTurbo(car, fuel));
                BuildPresets.TuneLaunch(build, TestGarage.Velopark, RaceDistance.M402);
                PerformanceSummary summary = CarPhysicsCalculator.Evaluate(build, TestGarage.Velopark, RaceDistance.M402);
                foreach (BuildWarning warning in summary.warnings)
                    if (Bottlenecks.Contains(warning.type))
                        failures.Add(car.id + " " + fuel + " (" + build.GetPart(PartSlot.Turbina).id + "): " + warning.message);
            }

            Assert.IsEmpty(failures, string.Join("\n", failures));
        }

        [Test]
        public void TopPistons_AreNotWeakerThanTheTopRodsAndGasket()
        {
            GameDatabase db = TestGarage.Database;
            PartData Top(PartSlot slot) => db.GetParts(slot).Last();
            Assert.GreaterOrEqual(Top(PartSlot.Pistoes).torqueCapacityMult, Top(PartSlot.Bielas).torqueCapacityMult);
            Assert.GreaterOrEqual(Top(PartSlot.Pistoes).boostToleranceMult, Top(PartSlot.Junta).boostToleranceMult);
            Assert.IsFalse(Top(PartSlot.Pistoes).isBillet, "Pistão não é peça billet: vale em todas as categorias.");
        }

        [Test]
        public void TopEngineInternals_HoldTheSamePressure_InAWeakOrAStrongEngine()
        {
            // O Fusca original aguenta pouca pressão; com junta o-ring, pistões, bloco e cabeçote do topo
            // ele chega ao mesmo piso de um motor forte, senão nunca alcança o rival no fim da carreira.
            string[] top = { "junta_oring", "pistoes_forjados_pro", "bloco_billet", "cabecote_billet" };
            CarBuild fusca = TestGarage.Build("fusqueta_1600", top);
            Assert.GreaterOrEqual(CarPhysicsCalculator.SafeBoostBar(fusca, out _),
                PhysicsConstants.TopEngineBoostFloorBar - 0.001f);

            // Falta uma (a junta): vale o original × a peça mais fraca, que fica abaixo do piso.
            CarBuild noGasket = TestGarage.Build("fusqueta_1600", top.Skip(1).ToArray());
            PartSlot weakest;
            float safe = CarPhysicsCalculator.SafeBoostBar(noGasket, out weakest);
            Assert.Less(safe, PhysicsConstants.TopEngineBoostFloorBar);
            Assert.AreEqual(PartSlot.Junta, weakest);
        }

        [Test]
        public void DragSuspension_KeepsTheWeightOnTheFront_OfAFrontWheelDriveCar()
        {
            TrackData noPrep = TestGarage.Track("aeroporto_abandonado");
            // Gol turbo com força para patinar: aí é a suspensão que decide quanto ele traciona.
            CarBuild stock = TestGarage.GolzeraTurbo(1.6f, true, "pneu_slick");
            CarBuild drag = TestGarage.GolzeraTurbo(1.6f, true, "pneu_slick");
            TestGarage.InstallAll(drag, "suspensao_drag");

            VehicleSpec dragSpec = CarPhysicsCalculator.BuildSpec(drag, noPrep);
            Assert.AreEqual(PhysicsConstants.FwdTransferUseDrag, dragSpec.transferUse, 0.001f);
            Assert.Greater(CarPhysicsCalculator.BuildSpec(stock, noPrep).transferUse, dragSpec.transferUse);

            // Menos peso saindo da frente = sai melhor nos primeiros 60 pés.
            Assert.Less(TestGarage.Run(drag, noPrep, RaceDistance.M402).time60ft,
                TestGarage.Run(stock, noPrep, RaceDistance.M402).time60ft);
        }
    }
}
