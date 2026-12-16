using System;
using NUnit.Framework;
using RachaBrasil.Audio;
using RachaBrasil.Data;
using RachaBrasil.Race;

namespace RachaBrasil.Tests
{
    /// <summary>Roteiro das quebras: cada uma soa e aparece do seu jeito, e som e câmera concordam.</summary>
    public class BreakdownEffectsTests
    {
        private static FailureType[] AllFailures()
        {
            var values = (FailureType[])Enum.GetValues(typeof(FailureType));
            return Array.FindAll(values, f => f != FailureType.None);
        }

        [Test]
        public void TodaQuebraTemSomProprioEDeixaSinal()
        {
            foreach (FailureType failure in AllFailures())
            {
                BreakdownProfile p = BreakdownEffects.For(failure);
                Assert.AreNotEqual(Sfx.EngineBlow, p.impact, failure + ": sem som próprio");
                bool visible = p.leak01 > 0f || p.exhaustSmoke01 > 0f || p.hoodSmoke01 > 0f || p.debris > 0;
                Assert.IsTrue(visible, failure + ": não deixa nenhum sinal na pista");
            }
        }

        [Test]
        public void BielaParaForaDerramaOleoEPodePegarFogo()
        {
            BreakdownProfile p = BreakdownEffects.For(FailureType.BielaQuebrada);
            Assert.AreEqual(FluidKind.Oil, p.fluid);
            Assert.AreEqual(1f, p.leak01);
            Assert.Greater(p.fireChance, 0f);
            Assert.Greater(p.debris, 0);
        }

        [Test]
        public void JuntaECabecoteSoltamVaporBrancoENaoOleo()
        {
            foreach (FailureType failure in new[] { FailureType.JuntaQueimada, FailureType.CabecoteTrincado })
            {
                BreakdownProfile p = BreakdownEffects.For(failure);
                Assert.AreEqual(SmokeTint.White, p.exhaustSmoke, failure.ToString());
                Assert.AreEqual(FluidKind.Coolant, p.fluid, failure.ToString());
                Assert.Greater(p.steam01, 0f, failure.ToString());
                Assert.AreEqual(0f, p.fireChance, failure.ToString());
            }
        }

        [Test]
        public void QuebraDeTransmissaoNaoFumacaPeloEscape()
        {
            foreach (FailureType failure in new[] { FailureType.CambioQuebrado, FailureType.SemieixoQuebrado })
            {
                BreakdownProfile p = BreakdownEffects.For(failure);
                Assert.IsFalse(p.InEngine, failure.ToString());
                Assert.AreEqual(0f, p.exhaustSmoke01, failure.ToString());
                Assert.AreNotEqual(LeakSource.Engine, p.leakFrom, failure.ToString());
            }
        }

        [Test]
        public void SomECameraSorteiamOMesmoFogo()
        {
            uint seed = BreakdownEffects.SeedFor(1, 187.25f);
            for (int i = 0; i < 20; i++)
            {
                BreakdownOutcome a = BreakdownEffects.Roll(FailureType.BielaQuebrada, seed + (uint)i);
                BreakdownOutcome b = BreakdownEffects.Roll(FailureType.BielaQuebrada, seed + (uint)i);
                Assert.AreEqual(a.fire, b.fire);
                Assert.AreEqual(a.fireDelaySec, b.fireDelaySec);
            }

            Assert.AreNotEqual(BreakdownEffects.SeedFor(0, 187.25f), BreakdownEffects.SeedFor(1, 187.25f));
        }

        [Test]
        public void FogoSaiNaProporcaoDaChance()
        {
            int fires = 0;
            const int runs = 4000;
            for (int i = 0; i < runs; i++)
                if (BreakdownEffects.Roll(FailureType.BielaQuebrada, BreakdownEffects.SeedFor(i % 2, i * 0.37f)).fire) fires++;
            float share = (float)fires / runs;
            Assert.AreEqual(BreakdownEffects.For(FailureType.BielaQuebrada).fireChance, share, 0.04f);

            for (int i = 0; i < 200; i++)
                Assert.IsFalse(BreakdownEffects.Roll(FailureType.JuntaQueimada, (uint)(i + 1)).fire, "junta não pega fogo");
        }

        [Test]
        public void FogoComecaDepoisCresceEApagaDepoisDeParado()
        {
            BreakdownOutcome outcome = Find(FailureType.BielaQuebrada, true);
            Assert.AreEqual(0f, BreakdownEffects.FireLevel(outcome, outcome.fireDelaySec * 0.5f, -1f));
            float early = BreakdownEffects.FireLevel(outcome, outcome.fireDelaySec + 0.1f, -1f);
            float later = BreakdownEffects.FireLevel(outcome, outcome.fireDelaySec + 2f, 0.5f);
            Assert.Greater(early, 0f);
            Assert.Greater(later, early);
            Assert.AreEqual(1f, later, 1e-4f);

            float end = BreakdownEffects.FireBurnSec + BreakdownEffects.FireFadeSec;
            Assert.AreEqual(0f, BreakdownEffects.FireLevel(outcome, 30f, end + 0.1f));
            Assert.IsTrue(BreakdownEffects.FireOut(outcome, end + 0.1f));

            BreakdownOutcome nitro = Find(FailureType.MotorExplodiu, true);
            Assert.AreEqual(1f, BreakdownEffects.FireLevel(nitro, 0.01f, -1f), "nitrometano explode já em chamas");
        }

        [Test]
        public void VazamentoDiminuiEAPocaCresceAteOQueVazou()
        {
            BreakdownProfile p = BreakdownEffects.For(FailureType.BielaQuebrada);
            Assert.Greater(BreakdownEffects.LeakRate(p, 0f), BreakdownEffects.LeakRate(p, 5f));
            Assert.AreEqual(0f, BreakdownEffects.PuddleRadiusM(p, -1f));
            float small = BreakdownEffects.PuddleRadiusM(p, 0.5f);
            float big = BreakdownEffects.PuddleRadiusM(p, 20f);
            Assert.Greater(big, small);
            Assert.LessOrEqual(big, 1.1f);

            BreakdownProfile drip = BreakdownEffects.For(FailureType.PistaoFurado);
            Assert.Less(BreakdownEffects.PuddleRadiusM(drip, 20f), big, "pouco vazamento faz mancha pequena");
        }

        [Test]
        public void PecasSoltasSoBatemComOCarroRolando()
        {
            BreakdownProfile p = BreakdownEffects.For(FailureType.CambioQuebrado);
            Assert.AreEqual(0f, BreakdownEffects.RattleVolume(p, 0f));
            Assert.Greater(BreakdownEffects.RattleVolume(p, 20f), BreakdownEffects.RattleVolume(p, 5f));
            Assert.AreEqual(0f, BreakdownEffects.RattleVolume(BreakdownEffects.For(FailureType.JuntaQueimada), 20f));
        }

        [Test]
        public void VentoAbafaAFumacaDoCofre()
        {
            BreakdownProfile p = BreakdownEffects.For(FailureType.CabecoteTrincado);
            Assert.Greater(BreakdownEffects.HoodSmoke(p, 0f, 0f), BreakdownEffects.HoodSmoke(p, 40f, 0f));
        }

        [Test]
        public void SintomaAcompanhaOGiroOuARoda()
        {
            SymptomSound knock = BreakdownEffects.Symptom(FailureType.BielaQuebrada);
            Assert.AreEqual(SoundLoop.SymptomKnock, knock.loop);
            Assert.AreEqual(1f, BreakdownEffects.SymptomPitch(knock, BreakdownEffects.KnockRefRpm, 0f), 1e-4f);
            Assert.AreEqual(2f, BreakdownEffects.SymptomPitch(knock, BreakdownEffects.KnockRefRpm * 2f, 0f), 1e-4f);

            SymptomSound gear = BreakdownEffects.Symptom(FailureType.CambioQuebrado);
            Assert.IsTrue(gear.followsWheel);
            Assert.AreEqual(1f, BreakdownEffects.SymptomPitch(gear, 7000f, BreakdownEffects.GearWhineRefMs), 1e-4f);

            Assert.Greater(BreakdownEffects.SymptomVolume(2), BreakdownEffects.SymptomVolume(1));
            Assert.AreEqual(0f, BreakdownEffects.SymptomVolume(0));
            Assert.AreEqual(SmokeTint.White, BreakdownEffects.Symptom(FailureType.JuntaQueimada).smoke);
            Assert.AreEqual(0f, BreakdownEffects.SymptomExhaustSmoke(gear, 2), "câmbio não fumaça pelo escape");
        }

        private static BreakdownOutcome Find(FailureType failure, bool fire)
        {
            for (uint seed = 1; seed < 5000; seed++)
            {
                BreakdownOutcome outcome = BreakdownEffects.Roll(failure, seed);
                if (outcome.fire == fire) return outcome;
            }

            Assert.Fail("nenhuma semente deu fogo = " + fire);
            return default(BreakdownOutcome);
        }
    }
}
