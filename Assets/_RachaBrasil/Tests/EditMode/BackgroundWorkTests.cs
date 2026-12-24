using System;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Tuning;
using RachaBrasil.Work;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// As contas pesadas fora do quadro: a prévia de cada peça da oficina e o carro do adversário rodam em
    /// segundo plano e têm de dar exatamente o mesmo resultado da conta direta. O que cria objeto do Unity
    /// (encomenda sob medida) é feito pela thread principal, a pedido.
    /// </summary>
    [TestFixture]
    public class BackgroundWorkTests
    {
        [SetUp]
        public void TurnOn()
        {
            BackgroundWork.OnError = null;
            BackgroundWork.Enable(3);
        }

        [TearDown]
        public void TurnOff()
        {
            BackgroundWork.Shutdown();
            MainThread.Uninstall();
        }

        /// <summary>Espera a conta, atendendo os pedidos para a thread principal (o papel do jogo a cada quadro).</summary>
        private static T Wait<T>(BackgroundJob<T> job, int seconds = 120)
        {
            DateTime limit = DateTime.UtcNow.AddSeconds(seconds);
            while (!job.Done && DateTime.UtcNow < limit)
            {
                MainThread.Pump();
                Thread.Sleep(1);
            }

            Assert.IsTrue(job.Done, "a conta em segundo plano não terminou");
            if (job.Error != null) Assert.Fail("a conta em segundo plano falhou: " + job.Error);
            return job.Result;
        }

        // ------------------------------------------------------------------ a fila

        [Test]
        public void Work_RunsOnAnotherThread_AndReturnsTheResult()
        {
            int caller = Thread.CurrentThread.ManagedThreadId;
            BackgroundJob<string> job = BackgroundWork.Run<string>(self => Thread.CurrentThread.ManagedThreadId == caller ? "mesma" : "outra");
            Assert.AreEqual("outra", Wait(job));
        }

        [Test]
        public void ManyJobs_AllFinish()
        {
            var jobs = new List<BackgroundJob<string>>();
            for (int i = 0; i < 40; i++)
            {
                int n = i;
                jobs.Add(BackgroundWork.Run<string>(self => (n * n).ToString()));
            }

            for (int i = 0; i < jobs.Count; i++) Assert.AreEqual((i * i).ToString(), Wait(jobs[i]));
        }

        [Test]
        public void AFailure_TurnsTheBackgroundOff_AndKeepsTheError()
        {
            Exception reported = null;
            BackgroundWork.OnError = error => reported = error;
            BackgroundJob<string> job = BackgroundWork.Run<string>(self => { throw new InvalidOperationException("quebrou"); });
            DateTime limit = DateTime.UtcNow.AddSeconds(30);
            while (!job.Done && DateTime.UtcNow < limit) Thread.Sleep(1);

            Assert.IsTrue(job.Done);
            Assert.IsNotNull(job.Error);
            Assert.IsNotNull(reported);
            Assert.IsFalse(BackgroundWork.Available, "depois de uma falha o jogo volta para a conta direta");
        }

        [Test]
        public void ACanceledJob_ThatHasNotStarted_DoesNotRun()
        {
            BackgroundWork.Enable(1);
            var gate = new ManualResetEventSlim(false);
            BackgroundJob<string> first = BackgroundWork.Run<string>(self => { gate.Wait(10000); return "a"; });
            bool ran = false;
            BackgroundJob<string> second = BackgroundWork.Run<string>(self => { ran = true; return "b"; });
            second.Cancel();
            gate.Set();
            Assert.AreEqual("a", Wait(first));
            Wait(second);
            Assert.IsFalse(ran);
            Assert.IsNull(second.Result);
        }

        [Test]
        public void TheMainThread_DoesWhatAWorkerAsks()
        {
            MainThread.Install();
            int main = Thread.CurrentThread.ManagedThreadId;
            BackgroundJob<string> job = BackgroundWork.Run<string>(self =>
                MainThread.Run(() => Thread.CurrentThread.ManagedThreadId == main ? "principal" : "outra"));
            Assert.AreEqual("principal", Wait(job));
        }

        [Test]
        public void WithoutInstall_MainThreadRun_RunsInPlace()
        {
            Assert.IsTrue(MainThread.IsMain);
            Assert.AreEqual("aqui", MainThread.Run(() => "aqui"));
        }

        // ------------------------------------------------------------------ valor que chega depois

        [Test]
        public void Deferred_WithoutBackground_ComputesOnlyWhenItsTurnComes()
        {
            BackgroundWork.Enable(0);
            int prepared = 0;
            var value = new Deferred<string>(() =>
            {
                prepared++;
                return () => "pronto";
            });

            bool allowed = false;
            Assert.IsNull(value.Poll(ref allowed));
            Assert.AreEqual(0, prepared);

            allowed = true;
            Assert.AreEqual("pronto", value.Poll(ref allowed));
            Assert.IsFalse(allowed, "gastou a vez do quadro");
            Assert.AreEqual(1, prepared);

            allowed = true;
            Assert.AreEqual("pronto", value.Poll(ref allowed));
            Assert.IsTrue(allowed, "valor pronto não gasta a vez");
            Assert.AreEqual(1, prepared);
        }

        [Test]
        public void Deferred_WithBackground_ArrivesLater_WithoutSpendingTheTurn()
        {
            var gate = new ManualResetEventSlim(false);
            var value = new Deferred<string>(() => () =>
            {
                gate.Wait(10000);
                return "pronto";
            });

            bool allowed = true;
            Assert.IsNull(value.Poll(ref allowed));
            Assert.IsTrue(allowed);
            gate.Set();

            string result = null;
            DateTime limit = DateTime.UtcNow.AddSeconds(30);
            while (result == null && DateTime.UtcNow < limit)
            {
                result = value.Poll(ref allowed);
                Thread.Sleep(1);
            }

            Assert.AreEqual("pronto", result);
        }

        // ------------------------------------------------------------------ oficina

        private static TuningManager TurboWorkshop()
        {
            GameDatabase db = TestGarage.Database;
            CarBuild build = BuildPresets.Create(db, db.GetCar("golzera_quadrado_ap"), CarPrep.TurboDeRua, EventClass.Livre, TestGarage.Velopark);
            return new TuningManager(db, build, null, TestGarage.Velopark, RaceDistance.M201);
        }

        private static List<PartData> PartsToPreview(TuningManager workshop)
        {
            var parts = new List<PartData>();
            foreach (PartSlot slot in new[] { PartSlot.Turbina, PartSlot.Pistoes, PartSlot.Embreagem })
                foreach (PartOffer offer in workshop.GetOffers(slot))
                    if (!offer.installed) parts.Add(offer.part);
            return parts;
        }

        [Test]
        public void PartPreviews_InBackground_MatchTheDirectOnes()
        {
            TuningManager direct = TurboWorkshop();
            TuningManager background = TurboWorkshop();
            List<PartData> parts = PartsToPreview(direct);
            Assert.Greater(parts.Count, 8);

            var jobs = new List<BackgroundJob<BuildComparison>>();
            foreach (PartData part in parts)
            {
                Func<BuildComparison> work = background.PreviewWork(part);
                jobs.Add(BackgroundWork.Run<BuildComparison>(self => work()));
            }

            for (int i = 0; i < parts.Count; i++)
            {
                BuildComparison expected = direct.Preview(parts[i]);
                BuildComparison actual = Wait(jobs[i]);
                string name = parts[i].id;
                Assert.AreEqual(expected.before.predictedRun.elapsedTime, actual.before.predictedRun.elapsedTime, name + ": antes");
                Assert.AreEqual(expected.after.predictedRun.finished, actual.after.predictedRun.finished, name);
                Assert.AreEqual(expected.after.predictedRun.elapsedTime, actual.after.predictedRun.elapsedTime, name + ": tempo");
                Assert.AreEqual(expected.after.dyno.peakPowerCv, actual.after.dyno.peakPowerCv, name + ": potência");
                Assert.AreEqual(expected.RiskDelta, actual.RiskDelta, name + ": risco");
            }
        }

        [Test]
        public void APreviewPreparedBeforeAChange_StillDescribesTheCarOfThen()
        {
            TuningManager workshop = TurboWorkshop();
            PartData turbo = null;
            foreach (PartOffer offer in workshop.GetOffers(PartSlot.Turbina))
                if (!offer.installed) turbo = offer.part;
            Assert.IsNotNull(turbo);

            BuildComparison now = workshop.Preview(turbo);
            Func<BuildComparison> prepared = workshop.PreviewWork(turbo);
            workshop.Build.tune.boostBar = Math.Max(0.3f, workshop.Build.tune.boostBar - 0.3f);
            BuildComparison later = prepared();
            Assert.AreEqual(now.after.predictedRun.elapsedTime, later.after.predictedRun.elapsedTime,
                "a conta usa a cópia do carro separada no pedido, não o carro que a tela mexeu depois");
        }

        [Test]
        public void TheAutoLaunchTune_InBackground_MatchesTheDirectOne()
        {
            TuningManager direct = TurboWorkshop();
            TuningManager background = TurboWorkshop();
            foreach (TuningManager workshop in new[] { direct, background })
            {
                // Tira do ponto, para a conta ter o que acertar.
                workshop.Build.tune.twoStepRpm = Math.Max(2000f, workshop.Build.tune.twoStepRpm - 900f);
            }

            BuildPresets.TuneLaunch(direct.Build, TestGarage.Velopark, RaceDistance.M201);

            Func<TuneSetup> work = background.AutoTuneLaunchWork();
            Assert.IsNotNull(work, "o carro de teste tem two-step");
            float before = background.Build.tune.twoStepRpm;
            BackgroundJob<TuneSetup> job = BackgroundWork.Run<TuneSetup>(self => work());
            TuneSetup tuned = Wait(job);
            Assert.AreEqual(before, background.Build.tune.twoStepRpm, "a conta mexe numa cópia; o carro só muda ao aplicar");
            Assert.IsTrue(background.ApplyAutoTuneLaunch(tuned));

            Assert.AreEqual(direct.Build.tune.twoStepRpm, background.Build.tune.twoStepRpm);
            Assert.AreEqual(direct.Build.tune.launchBoostBar, background.Build.tune.launchBoostBar);
            Assert.AreEqual(direct.Build.tune.clutchBasePct, background.Build.tune.clutchBasePct);
            Assert.AreEqual(direct.Build.tune.clutchCounterweightG, background.Build.tune.clutchCounterweightG);
            Assert.AreEqual(direct.Build.tune.boostBar, background.Build.tune.boostBar);
        }

        // ------------------------------------------------------------------ carro do adversário

        [Test]
        public void TheOpponentCar_BuiltInBackground_IsTheSameCar()
        {
            // Bancos de dados novos: as encomendas sob medida ainda não existem e têm de ser criadas no caminho.
            GameDatabase directDb = StarterCatalog.CreateDatabase();
            CarBuild direct = BuildPresets.Create(directDb, directDb.GetCar("golzera_quadrado_ap"), CarPrep.Bolido, EventClass.Livre,
                directDb.tracks[0]);

            MainThread.Install();
            GameDatabase db = StarterCatalog.CreateDatabase();
            db.GetCar("golzera_quadrado_ap"); // os índices do catálogo ficam prontos antes, como no jogo
            int main = Thread.CurrentThread.ManagedThreadId;
            BackgroundJob<CarBuild> job = BackgroundWork.Run<CarBuild>(self =>
            {
                Assert.AreNotEqual(main, Thread.CurrentThread.ManagedThreadId);
                PresetJob preset = BuildPresets.StartCreate(db, db.GetCar("golzera_quadrado_ap"), CarPrep.Bolido, EventClass.Livre, db.tracks[0]);
                while (preset.Step())
                    if (self.Canceled) return null;
                return preset.Build;
            });
            CarBuild built = Wait(job);

            foreach (PartSlot slot in (PartSlot[])Enum.GetValues(typeof(PartSlot)))
            {
                PartData expected = direct.GetPart(slot);
                PartData actual = built.GetPart(slot);
                Assert.AreEqual(expected != null ? expected.id : null, actual != null ? actual.id : null, slot.ToString());
            }

            Assert.AreEqual(direct.tune.twoStepRpm, built.tune.twoStepRpm);
            Assert.AreEqual(direct.tune.boostBar, built.tune.boostBar);
            Assert.AreEqual(direct.tune.launchBoostBar, built.tune.launchBoostBar);
            Assert.AreEqual(direct.tune.clutchBasePct, built.tune.clutchBasePct);
            Assert.AreEqual(direct.tune.clutchCounterweightG, built.tune.clutchCounterweightG);
        }
    }
}
