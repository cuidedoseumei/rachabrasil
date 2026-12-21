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
    /// Pintura escolhida pelo jogador: começa na cor de fábrica, o seletor dá a volta na lista e
    /// passa pela cor de fábrica, a cor vai para o save, uma cor desconhecida volta para a de fábrica,
    /// e a funilaria cobra na carreira e é de graça no modo livre.
    /// </summary>
    [TestFixture]
    public class CarPaintTests
    {
        [Test]
        public void NewCar_UsesTheFactoryColor()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap");
            Assert.AreEqual("", build.paintId);
            Assert.AreEqual(build.car.paintColor, build.PaintColor);
            Assert.AreEqual(CarPaints.FactoryName, CarPaints.NameOf(build.paintId));
        }

        [Test]
        public void Stepper_WrapsAroundThroughTheFactoryColor()
        {
            Assert.AreEqual(CarPaints.All[0].id, CarPaints.Step("", 1));
            Assert.AreEqual(CarPaints.All[CarPaints.All.Count - 1].id, CarPaints.Step("", -1));
            Assert.AreEqual("", CarPaints.Step(CarPaints.All[CarPaints.All.Count - 1].id, 1));
            Assert.AreEqual("", CarPaints.Step(CarPaints.All[0].id, -1));

            // Andando a lista inteira volta ao começo sem repetir cor.
            string id = "";
            for (int i = 0; i < CarPaints.All.Count + 1; i++) id = CarPaints.Step(id, 1);
            Assert.AreEqual("", id);
        }

        [Test]
        public void ChosenColor_PaintsTheCarAndSurvivesTheSave()
        {
            CarBuild build = TestGarage.Build("uninho_bota");
            build.paintId = "preto";
            Assert.AreEqual(CarPaints.Find("preto").color, build.PaintColor);
            Assert.AreEqual("preto", build.Clone().paintId);

            string json = JsonUtility.ToJson(SaveMapper.ToSaved(build));
            CarBuild loaded = SaveMapper.ToBuild(JsonUtility.FromJson<SavedCar>(json), TestGarage.Database);
            Assert.AreEqual("preto", loaded.paintId);
            Assert.AreEqual(CarPaints.Find("preto").color, loaded.PaintColor);
        }

        [Test]
        public void OldOrUnknownColor_FallsBackToTheFactoryColor()
        {
            CarBuild build = TestGarage.Build("kadettao_gsi");
            SavedCar saved = SaveMapper.ToSaved(build);

            saved.paintId = null; // save antigo, sem o campo
            Assert.AreEqual("", SaveMapper.ToBuild(saved, TestGarage.Database).paintId);

            saved.paintId = "rosa_choque"; // cor que não existe mais
            CarBuild loaded = SaveMapper.ToBuild(saved, TestGarage.Database);
            Assert.AreEqual("", loaded.paintId);
            Assert.AreEqual(loaded.car.paintColor, loaded.PaintColor);
        }

        private static PlayerProfile ProfileWith(string carId, int money)
        {
            PlayerProfile profile = CareerManager.CreateNewProfile("Teste");
            CarBuild build = CarBuild.CreateStock(TestGarage.Database.GetCar(carId), TestGarage.Database);
            profile.garage.Add(build);
            profile.activeCarInstanceId = build.instanceId;
            profile.money = money;
            return profile;
        }

        [Test]
        public void Career_PaintJobCostsMoney()
        {
            PlayerProfile profile = ProfileWith("fusqueta_1600", 5000);
            var workshop = new TuningManager(TestGarage.Database, profile.ActiveCar, profile, TestGarage.Velopark, RaceDistance.M201);
            string reason;

            Assert.AreEqual(EconomyRules.PaintJobPrice, workshop.PaintCost);
            Assert.IsTrue(workshop.Paint("azul", out reason), reason);
            Assert.AreEqual("azul", profile.ActiveCar.paintId);
            Assert.AreEqual(5000 - EconomyRules.PaintJobPrice, profile.money);

            // Mesma cor não cobra de novo; voltar à cor de fábrica é outra pintura.
            Assert.IsFalse(workshop.Paint("azul", out reason));
            Assert.AreEqual(5000 - EconomyRules.PaintJobPrice, profile.money);
            Assert.IsTrue(workshop.Paint("", out reason), reason);
            Assert.AreEqual("", profile.ActiveCar.paintId);
            Assert.AreEqual(5000 - 2 * EconomyRules.PaintJobPrice, profile.money);
        }

        [Test]
        public void Career_WithoutMoney_KeepsTheOldColor()
        {
            PlayerProfile profile = ProfileWith("fusqueta_1600", EconomyRules.PaintJobPrice - 1);
            var workshop = new TuningManager(TestGarage.Database, profile.ActiveCar, profile, TestGarage.Velopark, RaceDistance.M201);
            string reason;

            Assert.IsFalse(workshop.Paint("preto", out reason));
            Assert.IsNotNull(reason);
            Assert.AreEqual("", profile.ActiveCar.paintId);
            Assert.AreEqual(EconomyRules.PaintJobPrice - 1, profile.money);
        }

        [Test]
        public void FreeMode_PaintJobIsFree()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap");
            var workshop = new TuningManager(TestGarage.Database, build, null, TestGarage.Velopark, RaceDistance.M201);
            string reason;

            Assert.AreEqual(0, workshop.PaintCost);
            Assert.IsTrue(workshop.Paint("verde", out reason), reason);
            Assert.AreEqual("verde", build.paintId);
            Assert.IsFalse(workshop.Paint("rosa_choque", out reason));
            Assert.AreEqual("verde", build.paintId);
        }

        [Test]
        public void PaintIds_AreUniqueAndNamed()
        {
            for (int i = 0; i < CarPaints.All.Count; i++)
            {
                Assert.IsFalse(string.IsNullOrEmpty(CarPaints.All[i].id));
                Assert.IsFalse(string.IsNullOrEmpty(CarPaints.All[i].displayName));
                for (int j = i + 1; j < CarPaints.All.Count; j++)
                    Assert.AreNotEqual(CarPaints.All[i].id, CarPaints.All[j].id);
            }
        }
    }
}
