using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Save;
using RachaBrasil.Tuning;
using UnityEngine;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Controle de tração ativo do módulo completo (como no FT-600): alvo de patinação por tempo,
    /// primeiro atraso de ponto e depois corte, nível de reação, pressão tirada do turbo e tempo
    /// para começar. Só no módulo completo; o preparador liga quando ganha tempo.
    /// </summary>
    [TestFixture]
    public class TractionControlTests
    {
        private static CarBuild Prepared(string carId, CarPrep prep, string ecuId = "injecao_programavel_pro")
        {
            CarBuild build = TestGarage.Build(carId);
            BuildPresets.Apply(TestGarage.Database, build, prep);
            TestGarage.InstallAll(build, ecuId);
            CarPhysicsCalculator.GenerateDefaultEcuMap(build);
            return build;
        }

        private static float Time(CarBuild build, TrackData track)
        {
            TuningRules.ClampTune(build);
            VehicleSpec s = CarPhysicsCalculator.BuildSpec(build, track);
            DriverProfile driver = DriverProfile.Ideal();
            float rpm = s.hasTwoStep ? s.twoStepRpm : CarPhysicsCalculator.FindBestLaunchRpm(s, driver);
            return CarPhysicsCalculator.SafeLaunchRunTime(s, driver, RaceDistance.M201, -1f, rpm, true);
        }

        private static void TurnOn(EcuMap ecu, float targetPct, float reaction)
        {
            ecu.tractionEnabled = true;
            for (int i = 0; i < ecu.tractionSlipPct.Length; i++) ecu.tractionSlipPct[i] = targetPct;
            ecu.tractionMinSlipPct = Mathf.Min(targetPct, EcuMap.DefaultTractionMinSlipPct);
            ecu.tractionReaction = reaction;
        }

        private static VehicleSpec ControllerSpec()
        {
            var s = new VehicleSpec
            {
                tcSlipTarget = new float[EcuMap.TimePoints],
                tcMinSlip = 0.08f,
                tcReaction = 5f,
                tcMaxRetardDeg = 20f,
                tcMaxCut = 0.5f,
                tcStartSec = 0f,
                hasTurbo = true,
                targetBoostBar = 1.5f,
                tcBoostCutBar = 0.4f
            };
            for (int i = 0; i < s.tcSlipTarget.Length; i++) s.tcSlipTarget[i] = 0.10f;
            return s;
        }

        // ------------------------------------------------------------ o controle

        [Test]
        public void Controller_RetardsFirst_ThenCuts_AndGivesBackWhenTheTireGrips()
        {
            VehicleSpec s = ControllerSpec();
            var st = new RunState { launched = true, time = 1f, slip = 0.40f };
            float dt = PhysicsConstants.FixedDt;

            CarPhysicsCalculator.UpdateTractionControl(s, st, false, dt);
            Assert.IsTrue(st.tcActive);
            Assert.Greater(st.tcRetardDeg, 0f);
            Assert.AreEqual(0f, st.tcCut, "Primeiro só atrasa");

            int steps = 0;
            while (st.tcRetardDeg < s.tcMaxRetardDeg - 0.001f && steps++ < 1000)
            {
                Assert.AreEqual(0f, st.tcCut, "Corta só depois do atraso máximo");
                CarPhysicsCalculator.UpdateTractionControl(s, st, false, dt);
            }

            while (st.tcCut < s.tcMaxCut - 0.0001f && steps++ < 1000) CarPhysicsCalculator.UpdateTractionControl(s, st, false, dt);
            Assert.AreEqual(s.tcMaxCut, st.tcCut, 0.001f, "Patinação que não para chega ao corte máximo");
            Assert.AreEqual(s.targetBoostBar - s.tcBoostCutBar, CarPhysicsCalculator.TractionBoostCap(s, st, float.MaxValue), 0.001f);

            // Troca de marcha: congela.
            float level = st.tcLevel;
            st.slip = 0f;
            CarPhysicsCalculator.UpdateTractionControl(s, st, true, dt);
            Assert.AreEqual(level, st.tcLevel, 0.0001f);

            // Pneu tracionou: devolve tudo, e mais rápido do que tirou.
            int release = 0;
            while (st.tcActive && release++ < 1000) CarPhysicsCalculator.UpdateTractionControl(s, st, false, dt);
            Assert.Less(release, steps, "Devolve mais rápido do que tira");
            Assert.AreEqual(0f, st.tcRetardDeg);
            Assert.AreEqual(0f, st.tcCut);
            Assert.AreEqual(1.2f, CarPhysicsCalculator.TractionBoostCap(s, st, 1.2f), 0.0001f, "Parado não mexe na pressão");
        }

        [Test]
        public void Controller_WaitsForTheMinimumSlip_AndTheStartTime()
        {
            VehicleSpec s = ControllerSpec();
            for (int i = 0; i < s.tcSlipTarget.Length; i++) s.tcSlipTarget[i] = 0.04f;
            var st = new RunState { launched = true, time = 1f, slip = 0.06f };
            CarPhysicsCalculator.UpdateTractionControl(s, st, false, PhysicsConstants.FixedDt);
            Assert.IsFalse(st.tcActive, "Acima do alvo, mas abaixo da patinação mínima");

            s.tcStartSec = 1.5f;
            st.slip = 0.5f;
            CarPhysicsCalculator.UpdateTractionControl(s, st, false, PhysicsConstants.FixedDt);
            Assert.IsFalse(st.tcActive, "Antes do tempo de início");
            st.time = 1.6f;
            CarPhysicsCalculator.UpdateTractionControl(s, st, false, PhysicsConstants.FixedDt);
            Assert.IsTrue(st.tcActive);
        }

        // ------------------------------------------------------------- na pista

        [Test]
        public void OnASlipperyTrack_HoldsTheWheelspin_AndGainsTime()
        {
            // Acertado para o Velopark (pista colada) e levado para a Reta 011 (pouca aderência).
            CarBuild build = Prepared("kadettao_gsi", CarPrep.TurboForte);
            PreparerTuner.Tune(build, TestGarage.Velopark, RaceDistance.M201);
            build.tune.ecu.ResetTraction();
            TrackData street = TestGarage.Track("reta_011");
            float off = Time(build, street);
            RunLog offLog = CarPhysicsCalculator.SimulateRunLog(CarPhysicsCalculator.BuildSpec(build, street), RaceDistance.M201,
                DriverProfile.Ideal(), RunOptions.Prediction(), "", "", "");

            TurnOn(build.tune.ecu, 8f, 8f);
            float on = Time(build, street);
            RunLog onLog = CarPhysicsCalculator.SimulateRunLog(CarPhysicsCalculator.BuildSpec(build, street), RaceDistance.M201,
                DriverProfile.Ideal(), RunOptions.Prediction(), "", "", "");

            Assert.Less(on, off - 0.2f, "Segura a patinação e anda mais");
            Assert.Less(SpinTime(onLog), SpinTime(offLog), "Menos tempo patinando acima de 10%");

            bool flagged = false, retarded = false;
            for (int i = 0; i < onLog.samples.Count; i++)
            {
                RunLogSample sample = onLog.samples[i];
                if (!sample.Has(LogFlags.TractionControl)) continue;
                flagged = true;
                RunLogSample plain = offLog.SampleAt(sample.time);
                if (sample.timingDeg < plain.timingDeg - 1f) retarded = true;
            }

            Assert.IsTrue(flagged, "O datalogger marca o controle de tração atuando");
            Assert.IsTrue(retarded, "O ponto do datalogger mostra o atraso");
        }

        private static float SpinTime(RunLog log)
        {
            float time = 0f;
            for (int i = 1; i < log.samples.Count; i++)
                if (log.samples[i].time > 0f && log.samples[i].slip > 0.10f)
                    time += log.samples[i].time - log.samples[i - 1].time;
            return time;
        }

        [Test]
        public void BasicModule_OrSwitchedOff_ChangesNothing()
        {
            TrackData street = TestGarage.Track("reta_011");
            CarBuild basic = Prepared("golzera_quadrado_ap", CarPrep.TurboForte, "injecao_programavel");
            Assert.IsFalse(TuningRules.GetLimits(basic).HasAdvancedEcu);
            float before = Time(basic, street);
            TurnOn(basic.tune.ecu, 8f, 8f);
            Assert.IsNull(CarPhysicsCalculator.BuildSpec(basic, street).tcSlipTarget, "Sem os sensores de roda do FT-600");
            Assert.AreEqual(before, Time(basic, street), 0.0001f);

            CarBuild full = Prepared("golzera_quadrado_ap", CarPrep.TurboForte);
            float plain = Time(full, street);
            TurnOn(full.tune.ecu, 8f, 8f);
            full.tune.ecu.tractionEnabled = false;
            Assert.AreEqual(plain, Time(full, street), 0.0001f, "Desligado não faz nada");
        }

        // ------------------------------------------------------- mapa e save

        [Test]
        public void OldSave_GetsTractionControlOff_AndValuesAreClamped()
        {
            CarBuild build = Prepared("golzera_quadrado_ap", CarPrep.TurboForte);
            EcuMap ecu = build.tune.ecu;
            Assert.IsFalse(ecu.tractionEnabled, "De fábrica vem desligado");
            Assert.IsTrue(ecu.IsTractionDefault);

            ecu.tractionEnabled = true;
            ecu.tractionSlipPct = new float[0]; // save de antes do controle de tração
            ecu.Sanitize(build.car.GearCount);
            Assert.IsFalse(ecu.tractionEnabled);
            Assert.AreEqual(EcuMap.TimePoints, ecu.tractionSlipPct.Length);
            Assert.AreEqual(EcuMap.DefaultTractionSlipPct, ecu.tractionSlipPct[3]);

            ecu.tractionReaction = 15f;
            ecu.tractionCutPct = 120f;
            ecu.tractionRetardDeg = -5f;
            ecu.tractionSlipPct[0] = 80f;
            ecu.Sanitize(build.car.GearCount);
            Assert.AreEqual(EcuMap.TractionReactionMax, ecu.tractionReaction);
            Assert.AreEqual(EcuMap.TractionCutMaxPct, ecu.tractionCutPct);
            Assert.AreEqual(0f, ecu.tractionRetardDeg);
            Assert.AreEqual(EcuMap.TractionSlipMaxPct, ecu.tractionSlipPct[0]);
        }

        [Test]
        public void Save_AndClone_KeepTheTractionControl()
        {
            CarBuild build = Prepared("golzera_quadrado_ap", CarPrep.TurboForte);
            TurnOn(build.tune.ecu, 9f, 7f);
            build.tune.ecu.tractionSlipPct[0] = 20f;
            build.tune.ecu.tractionBoostCutBar = 0.3f;

            EcuMap copy = build.tune.ecu.Clone();
            copy.tractionSlipPct[0] = 5f;
            Assert.AreEqual(20f, build.tune.ecu.tractionSlipPct[0], "A cópia tem a tabela dela");
            Assert.IsFalse(build.tune.ecu.IsDefault);

            string json = JsonUtility.ToJson(SaveMapper.ToSaved(build));
            EcuMap back = SaveMapper.ToBuild(JsonUtility.FromJson<SavedCar>(json), TestGarage.Database).tune.ecu;
            Assert.IsTrue(back.tractionEnabled);
            Assert.AreEqual(20f, back.tractionSlipPct[0]);
            Assert.AreEqual(9f, back.tractionSlipPct[1]);
            Assert.AreEqual(7f, back.tractionReaction);
            Assert.AreEqual(0.3f, back.tractionBoostCutBar, 0.0001f);
        }

        // ----------------------------------------------------------- preparador

        [Test]
        public void Preparer_TurnsItOnWhereItGainsTime_AndSaysSo()
        {
            TrackData street = TestGarage.Track("reta_011");
            // Os turbo de tração dianteira sem as peças novas (ignição, blow-off, amortecedores e cárter
            // originais) são os que mais patinam na rua. Qual deles fica com o controle depende de detalhe do
            // acerto (peso, embreagem), então vale o primeiro em que o preparador liga: nele o controle tem de
            // ganhar tempo de verdade e o preparador tem de dizer.
            string[] candidates = { "golzera_g4", "corsinha_gsi", "kadettao_gsi", "calibrao_16v", "temprao_turbo" };
            bool found = false;
            foreach (string carId in candidates)
            foreach (CarPrep prep in new[] { CarPrep.TurboForte, CarPrep.TurboDeRua })
            {
                if (found) break;
                CarBuild build = Prepared(carId, prep);
                foreach (PartSlot slot in new[] { PartSlot.Ignicao, PartSlot.BlowOff, PartSlot.Amortecedores, PartSlot.Carter })
                    build.Install(TestGarage.Database.GetStockPart(slot, build.car));
                CarBuild before = build.Clone();
                PreparerTuner.Tune(build, street, RaceDistance.M201);
                if (!build.tune.ecu.tractionEnabled) continue;

                found = true;
                float with = Time(build, street);
                CarBuild without = build.Clone();
                without.tune.ecu.ResetTraction();
                Assert.Less(with, Time(without, street) - PreparerTuner.MinGainSec + 0.0001f, carId + " " + prep);
                Assert.IsTrue(PreparerTuner.Describe(before, build).Exists(line => line.StartsWith("Controle de tração:")), carId + " " + prep);
            }

            Assert.IsTrue(found, "Na pista lisa o controle ganha tempo em algum turbo de tração dianteira");

            // Um controle mal acertado de antes não fica: o preparador refaz ou desliga.
            CarBuild basic = Prepared("golzera_quadrado_ap", CarPrep.AspiradoForte, "injecao_programavel");
            TurnOn(basic.tune.ecu, 3f, 10f);
            PreparerTuner.Tune(basic, street, RaceDistance.M201);
            Assert.IsFalse(basic.tune.ecu.tractionEnabled, "Módulo básico não tem controle de tração");
        }
    }
}
