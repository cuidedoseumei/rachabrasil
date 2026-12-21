using System.Collections.Generic;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Save;
using UnityEngine;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Opção C, peças novas: coletor de escape separado do escapamento, admissão em cinco degraus, bomba de
    /// 450 L/h, bi-disco, intercooler grande, virabrequim nitretado, bloco cintado, pneus por composto, a
    /// preparação "Turbo de Pista" e o carro carburado com a escada própria e a conversão para injeção.
    /// </summary>
    public class OptionCPartsTests
    {
        private static GameDatabase Db
        {
            get { return TestGarage.Database; }
        }

        private static PartData P(string id)
        {
            PartData part = Db.GetPart(id);
            Assert.IsNotNull(part, id);
            return part;
        }

        private static VehicleSpec Spec(CarBuild build)
        {
            return CarPhysicsCalculator.BuildSpec(build, TestGarage.Velopark);
        }

        // ------------------------------------------------------------ coletor de escape

        [Test]
        public void ColetorDeEscape_ComponenteNovoNoGrupoDeAdmissaoEEscape()
        {
            Assert.AreEqual(40, GameEnumExtensions.PartSlotCount);
            Assert.AreEqual(39, (int)PartSlot.ColetorEscape);
            Assert.AreEqual(PartGroup.AdmissaoEscape, PartSlot.ColetorEscape.Group());
            CollectionAssert.Contains(PartGroup.AdmissaoEscape.Slots(), PartSlot.ColetorEscape);
            foreach (CarData car in Db.cars)
                Assert.AreEqual("coletor_escape_original", CarBuild.CreateStock(car, Db).GetPart(PartSlot.ColetorEscape).id, car.id);
        }

        [Test]
        public void ColetorDoAspirado_RendeSoSemTurbina_EODaTurbinaSoComEla()
        {
            CarBuild stock = TestGarage.Build("astrinha_gsi");
            CarBuild header = TestGarage.Build("astrinha_gsi", "coletor_4x1_inox");
            CarBuild turboManifoldNa = TestGarage.Build("astrinha_gsi", "coletor_turbo_tubular");
            Assert.Greater(Spec(header).partsAirflowMult, Spec(stock).partsAirflowMult * 1.03f);
            Assert.AreEqual(Spec(stock).partsAirflowMult, Spec(turboManifoldNa).partsAirflowMult, 1e-4f,
                "coletor de turbina num aspirado não faz nada");

            CarBuild turbo = TestGarage.Build("astrinha_gsi", "turbina_media");
            CarBuild turboHeader = TestGarage.Build("astrinha_gsi", "turbina_media", "coletor_4x1_inox");
            CarBuild turboTubular = TestGarage.Build("astrinha_gsi", "turbina_media", "coletor_turbo_tubular");
            Assert.AreEqual(Spec(turbo).partsAirflowMult, Spec(turboHeader).partsAirflowMult, 1e-4f,
                "com turbina o coletor do aspirado não vai");
            Assert.AreEqual(Spec(turbo).spoolFullFlow * 0.92f, Spec(turboTubular).spoolFullFlow, 1f,
                "o tubular faz a turbina encher 8% antes");
        }

        [Test]
        public void EscapeCompleto_UnsSeisEMeioPorCento_ETopoAspiradoNoMaximo2PorCentoAcimaDoAntigo()
        {
            float full = P("coletor_4x1_inox").airflowMult * P("escape_aberto").airflowMult;
            Assert.AreEqual(1.065f, full, 0.006f);
            // O topo de antes: coletor dimensionado + 3" (+4,5%) e borboletas individuais (+4%).
            float before = 1.045f * 1.04f;
            float now = full * P("admissao_itb").airflowMult;
            Assert.LessOrEqual(now, before * 1.021f);
            Assert.AreEqual(3, P("escape_aberto").tier);
            Assert.Less(P("escape_2_5").airflowMult, P("escape_3").airflowMult);
            Assert.Less(P("escape_3").airflowMult, P("escape_aberto").airflowMult);
            Assert.Greater(P("escape_aberto").lowEndTorqueLoss, P("escape_3").lowEndTorqueLoss, "o aberto perde em baixa");
        }

        [Test]
        public void Admissao_CincoDegrausDeInjecao_EmOrdemDeFluxo()
        {
            string[] ladder = { "admissao_filtro", "admissao_borboleta_maior", "admissao_coletor_alta", "admissao_coletor_alta_borboleta", "admissao_itb" };
            for (int i = 1; i < ladder.Length; i++)
            {
                Assert.Greater(P(ladder[i]).airflowMult, P(ladder[i - 1]).airflowMult, ladder[i]);
                Assert.Greater(P(ladder[i]).tier, P(ladder[i - 1]).tier, ladder[i]);
            }

            Assert.AreEqual(400, P("admissao_filtro").basePriceBRL);
            Assert.AreEqual(3800, P("admissao_coletor_alta_borboleta").basePriceBRL);
        }

        // ------------------------------------------------------------ peças novas no meio das escadas

        [Test]
        public void DegrausNovos_FicamEntreOsVizinhos()
        {
            Assert.That(P("bomba_450").fuelPumpCapacityCv, Is.GreaterThan(P("bomba_alta").fuelPumpCapacityCv)
                .And.LessThan(P("bomba_dupla").fuelPumpCapacityCv));
            Assert.AreEqual(1600, P("bomba_450").basePriceBRL);

            PartData bidisco = P("embreagem_bidisco");
            Assert.IsFalse(bidisco.clutchSlipper);
            Assert.AreEqual(3.4f, bidisco.clutchCapacityX, 1e-4f);
            Assert.That(bidisco.tier, Is.GreaterThan(P("embreagem_ceramica").tier).And.LessThan(P("embreagem_multidisco").tier));

            float[] coolers =
            {
                P("intercooler_ar_ar").intercoolerEfficiency, P("intercooler_ar_ar_grande").intercoolerEfficiency,
                P("intercooler_ar_agua").intercoolerEfficiency, P("intercooler_gelo").intercoolerEfficiency
            };
            CollectionAssert.AreEqual(new[] { 0.55f, 0.65f, 0.78f, 0.92f }, coolers);

            Assert.AreEqual(2.8f, P("virabrequim_nitretado").torqueCapacityMult, 1e-4f);
            Assert.AreEqual(2500, P("virabrequim_nitretado").basePriceBRL);
            Assert.That(P("virabrequim_nitretado").tier, Is.LessThan(P("virabrequim_forjado").tier));
            Assert.AreEqual(2.8f, P("bloco_cinta").torqueCapacityMult, 1e-4f);
            Assert.AreEqual(3500, P("bloco_cinta").basePriceBRL);
            Assert.That(P("bloco_cinta").tier, Is.LessThan(P("bloco_encamisado").tier));

            // A encomenda sob medida continua montada sobre as mesmas peças.
            Assert.AreEqual("virabrequim_forjado", SpecialOrders.BaseId(PartSlot.Virabrequim, false));
            Assert.AreEqual("bloco_competicao", SpecialOrders.BaseId(PartSlot.Bloco, false));
        }

        [Test]
        public void PecasNovas_TemPesoInstalado()
        {
            string[] ids =
            {
                "coletor_4x2x1", "coletor_4x1_inox", "coletor_turbo_reforcado", "coletor_turbo_tubular", "escape_3",
                "admissao_filtro", "admissao_coletor_alta_borboleta", "carburador_corpo_duplo", "carburador_trio_40",
                "carburador_quadrijet", InductionRules.ConversionId, "bomba_450", "intercooler_ar_ar_grande",
                "embreagem_bidisco", "bloco_cinta", "pneu_esportivo", "pneu_slick_pro"
            };
            foreach (string id in ids) Assert.AreNotEqual(0f, P(id).weightDeltaKg, id);
        }

        [Test]
        public void PecasUniversais_NomeSemOMotor()
        {
            foreach (PartData part in Db.parts)
            {
                StringAssert.DoesNotContain("Opala", part.displayName, part.id);
                StringAssert.DoesNotContain("AP ", part.displayName + " ", part.id);
                StringAssert.DoesNotContain("V8", part.displayName, part.id);
            }
        }

        // ------------------------------------------------------------ pneus por composto

        [Test]
        public void Pneus_UmCompostoPorDegrau_ComLarguraNaCompra()
        {
            string[] ladder = { "pneu_rua", "pneu_esportivo", "pneu_radial", "pneu_drag_radial", "pneu_slick", "pneu_slick_pro" };
            for (int i = 1; i < ladder.Length; i++)
            {
                Assert.AreEqual(i, P(ladder[i]).tier, ladder[i]);
                Assert.Greater(P(ladder[i]).baseMu, P(ladder[i - 1]).baseMu, ladder[i]);
                Assert.IsTrue(TireSizes.Allows(P(ladder[i])), ladder[i]);
            }

            Assert.IsFalse(TireSizes.Allows(P("pneu_rua")));
            Assert.AreEqual(TireType.Rua, P("pneu_esportivo").tireType, "o esportivo é pneu de rua");
            Assert.AreEqual(1800, P("pneu_esportivo").basePriceBRL);
            Assert.AreEqual(10500, P("pneu_slick_pro").basePriceBRL);
            Assert.IsNull(Db.GetPart("pneu_radial_largo"));
            Assert.IsNull(Db.GetPart("pneu_slick_estreito"));
        }

        [Test]
        public void PneusAntigos_ViramOCompostoNaLarguraEquivalente()
        {
            CarData car = Db.GetCar("astrinha_gsi");
            PartData wide = Db.GetPartOrLegacy("pneu_radial_largo", car)[0];
            Assert.AreEqual("pneu_radial", wide.BasePart.id);
            // A mesma largura em que o "radial largo" vinha neste carro.
            float expected = Mathf.Round(Mathf.Lerp(car.chassis.stockTireWidthMm, car.chassis.maxTireWidthMm, 0.8f));
            Assert.AreEqual(expected, wide.tireWidthMm, 0.01f);
            Assert.AreEqual(expected, TireSizes.WidthMm(wide, car), 0.01f);

            PartData narrowSlick = Db.GetPartOrLegacy("pneu_slick_estreito", car)[0];
            Assert.AreEqual("pneu_slick", narrowSlick.BasePart.id);
            Assert.Less(narrowSlick.tireWidthMm, TireSizes.WidthMm(P("pneu_slick"), car));

            PartData sized = Db.GetPartOrLegacy("pneu_slick_estreito~w:225", car)[0];
            Assert.AreEqual("pneu_slick~w:225", sized.id);
            // Sem o carro: o composto, na medida do ID se tiver.
            Assert.AreEqual("pneu_radial", Db.GetPartOrLegacy("pneu_radial_largo")[0].id);
            Assert.AreEqual("pneu_radial~w:215", Db.GetPartOrLegacy("pneu_radial_largo~w:215")[0].id);
        }

        [Test]
        public void SaveAntigo_AbreComPneuEscapeEConversao_EReembolsaSoOQueFicouMaisBarato()
        {
            var savedCar = new SavedCar { instanceId = "c1", carId = "opalao_4100" };
            savedCar.parts.Add(new SavedPart { slot = (int)PartSlot.Modulo, partId = "modulo_ft300" });
            savedCar.parts.Add(new SavedPart { slot = (int)PartSlot.Bicos, partId = "bicos_80" });
            savedCar.parts.Add(new SavedPart { slot = (int)PartSlot.Admissao, partId = "admissao_original" });
            savedCar.parts.Add(new SavedPart { slot = (int)PartSlot.Escape, partId = "escape_dimensionado_3" });
            savedCar.parts.Add(new SavedPart { slot = (int)PartSlot.Pneus, partId = "pneu_radial_largo" });
            var warnings = new List<string>();
            CarBuild build = SaveMapper.ToBuild(savedCar, Db, warnings);

            Assert.AreEqual("modulo_ft300", build.GetPart(PartSlot.Modulo).id);
            Assert.AreEqual("bicos_80", build.GetPart(PartSlot.Bicos).id);
            Assert.AreEqual(InductionRules.ConversionId, build.GetPart(PartSlot.Admissao).id, "a injeção do save trouxe a conversão");
            Assert.AreEqual("escape_3", build.GetPart(PartSlot.Escape).id);
            Assert.AreEqual("coletor_4x1_inox", build.GetPart(PartSlot.ColetorEscape).id);
            Assert.AreEqual("pneu_radial", build.GetPart(PartSlot.Pneus).BasePart.id);
            Assert.Greater(build.GetPart(PartSlot.Pneus).tireWidthMm, build.car.chassis.stockTireWidthMm);

            var saved = new SavedCareer { started = true, catalogVersion = 1, money = 0 };
            saved.cars.Add(savedCar);
            PlayerProfile profile = SaveMapper.ToProfile(saved, Db, warnings);
            // Coletor + escape 3" valem mais que o antigo: nada. O semi-slick (R$ 3.800) ficou mais barato que o
            // radial largo (R$ 4.600): a diferença, no fator do Opala.
            int expected = Mathf.RoundToInt(4600 * 1.3f / 10f) * 10 - P("pneu_radial").GetPrice(build.car);
            Assert.AreEqual(expected, SaveMapper.CatalogRefund(saved, profile, Db));
        }

        // ------------------------------------------------------------ carro carburado

        [Test]
        public void CarburadosDeFabrica_Marcados()
        {
            foreach (string id in new[] { "opalao_4100", "mavericao_v8", "chevettao_tubarao", "fusqueta_1600", "chevettinho_sr" })
                Assert.IsTrue(Db.GetCar(id).carbureted, id);
            foreach (string id in new[] { "astrinha_gsi", "kadettao_gsi", "omegao_cd", "lancerao_evo", "monzao_classic" })
                Assert.IsFalse(Db.GetCar(id).carbureted, id);
        }

        [Test]
        public void CarroCarburado_InjecaoSoDepoisDaConversao()
        {
            CarBuild opala = CarBuild.CreateStock(Db.GetCar("opalao_4100"), Db);
            string reason;
            Assert.IsFalse(opala.CanInstall(P("bicos_80"), out reason), "bicos sem conversão");
            Assert.IsFalse(opala.CanInstall(P("modulo_ft300"), out reason), "programável sem conversão");
            Assert.IsFalse(opala.CanInstall(P("admissao_itb"), out reason), "borboletas individuais sem conversão");
            Assert.IsTrue(opala.CanInstall(P("modulo_corte_2step"), out reason), "o 2-step funciona no carburado");
            Assert.IsTrue(opala.CanInstall(P("admissao_filtro"), out reason));
            Assert.IsTrue(opala.Install(P("carburador_quadrijet")));

            Assert.IsTrue(opala.Install(P(InductionRules.ConversionId)));
            Assert.IsTrue(opala.Install(P("modulo_ft300")));
            Assert.IsTrue(opala.Install(P("bicos_80")));
            Assert.IsTrue(opala.Install(P("admissao_itb")));
            Assert.IsFalse(opala.CanInstall(P("carburador_trio_40"), out reason), "para voltar ao carburador, tira a injeção");

            CarBuild astra = CarBuild.CreateStock(Db.GetCar("astrinha_gsi"), Db);
            Assert.IsFalse(astra.CanInstall(P("carburador_corpo_duplo"), out reason));
            Assert.IsFalse(astra.CanInstall(P(InductionRules.ConversionId), out reason));
            Assert.IsTrue(astra.CanInstall(P("bicos_80"), out reason));
        }

        [Test]
        public void Carburador_DaOCombustivelEOFluxo_EmDegraus()
        {
            CarData car = Db.GetCar("opalao_4100");
            float last = CarPhysicsCalculator.InjectorFlowCv(CarBuild.CreateStock(car, Db));
            float lastFlow = 1f;
            foreach (string id in InductionRules.CarburetorIds)
            {
                CarBuild build = CarBuild.CreateStock(car, Db);
                Assert.IsTrue(build.Install(P(id)), id);
                float fuel = CarPhysicsCalculator.InjectorFlowCv(build);
                Assert.Greater(fuel, last, id);
                Assert.Greater(P(id).airflowMult, lastFlow, id);
                last = fuel;
                lastFlow = P(id).airflowMult;
                StringAssert.DoesNotContain("Opala", P(id).displayName);
            }

            // A loja não mostra carburador no carro de injeção.
            Assert.IsFalse(InductionRules.OfferedFor(P("carburador_trio_40"), Db.GetCar("astrinha_gsi")));
            Assert.IsTrue(InductionRules.OfferedFor(P("carburador_trio_40"), car));
        }

        // ------------------------------------------------------------ preparação "Turbo de Pista"

        [Test]
        public void TurboDePista_FicaEntreOTurboForteEOBolido()
        {
            Assert.AreEqual(5, (int)CarPrep.TurboDePista);
            Assert.Greater(CarPrep.Bolido, CarPrep.TurboDePista);
            foreach (string carId in new[] { "astrinha_gsi", "opalao_4100" })
            {
                CarData car = Db.GetCar(carId);
                float forte = Time(car, CarPrep.TurboForte);
                float pista = Time(car, CarPrep.TurboDePista);
                float bolido = Time(car, CarPrep.Bolido);
                Assert.That(pista, Is.LessThan(forte - 0.8f).And.GreaterThan(bolido + 0.8f), carId);

                CarBuild build = BuildPresets.Create(Db, car, CarPrep.TurboDePista);
                Assert.AreEqual(TireType.RadialSemiSlick, build.TireType, "drag radial fora da classe slick");
                Assert.AreEqual("pistoes_forjados_competicao", build.GetPart(PartSlot.Pistoes).id);
                Assert.AreEqual(car.engine.DisplacementLiters < 3f ? 2.3f : 2.4f, build.tune.boostBar, 0.01f);
                Assert.AreEqual(TireType.Slick,
                    BuildPresets.Create(Db, car, CarPrep.TurboDePista, EventClass.TurboSlick).TireType);
            }
        }

        private static float Time(CarData car, CarPrep prep)
        {
            CarBuild build = BuildPresets.Create(Db, car, prep);
            BuildPresets.TuneForTrack(build, TestGarage.Velopark, RaceDistance.M402);
            return RivalMatcher.PredictTime(build, TestGarage.Velopark, RaceDistance.M402);
        }

        [Test]
        public void Preparacoes_NoCarburadoConvertemParaInjecao()
        {
            CarData opala = Db.GetCar("opalao_4100");
            Assert.AreEqual("admissao_original", BuildPresets.Create(Db, opala, CarPrep.Mexido).GetPart(PartSlot.Admissao).id);
            CarBuild forte = BuildPresets.Create(Db, opala, CarPrep.TurboForte);
            Assert.AreEqual(InductionRules.ConversionId, forte.GetPart(PartSlot.Admissao).id);
            Assert.IsTrue(forte.GetPart(PartSlot.Modulo).isProgrammable);
            Assert.Greater(forte.GetPart(PartSlot.Bicos).injectorLbPerHour, 0f);
        }
    }
}
