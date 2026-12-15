using NUnit.Framework;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Save;
using UnityEngine;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Pintura escolhida pelo jogador: começa na cor de fábrica, o seletor dá a volta na lista e
    /// passa pela cor de fábrica, a cor vai para o save e uma cor desconhecida volta para a de fábrica.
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
