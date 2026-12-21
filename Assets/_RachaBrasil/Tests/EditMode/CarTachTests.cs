using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Save;
using RachaBrasil.Tuning;

namespace RachaBrasil.Tests
{
    /// <summary>
    /// Conta-giros de arrancada como acessório: o carro começa com o painel de série, o seletor dá a
    /// volta pelas duas cores de mostrador, a escolha vai para o save, e a oficina cobra o instrumento
    /// na carreira (menos para trocar só o mostrador) e nada no modo livre.
    /// </summary>
    [TestFixture]
    public class CarTachTests
    {
        [Test]
        public void NewCar_HasTheStockPanel()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap");
            Assert.AreEqual("", build.tachId);
            Assert.IsNull(CarTachs.Find(build.tachId));
            Assert.AreEqual(CarTachs.NoneName, CarTachs.NameOf(build.tachId));
        }

        [Test]
        public void Stepper_WrapsAroundThroughTheStockPanel()
        {
            Assert.AreEqual(CarTachs.LightId, CarTachs.Step("", 1));
            Assert.AreEqual(CarTachs.DarkId, CarTachs.Step(CarTachs.LightId, 1));
            Assert.AreEqual("", CarTachs.Step(CarTachs.DarkId, 1));
            Assert.AreEqual(CarTachs.DarkId, CarTachs.Step("", -1));
            Assert.IsFalse(CarTachs.Find(CarTachs.LightId).darkFace);
            Assert.IsTrue(CarTachs.Find(CarTachs.DarkId).darkFace);
        }

        [Test]
        public void Tach_SurvivesSaveAndClone_AndUnknownIdFallsBack()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap");
            build.tachId = CarTachs.DarkId;
            Assert.AreEqual(CarTachs.DarkId, build.Clone().tachId);

            SavedCar saved = SaveMapper.ToSaved(build);
            Assert.AreEqual(CarTachs.DarkId, saved.tachId);
            Assert.AreEqual(CarTachs.DarkId, SaveMapper.ToBuild(saved, TestGarage.Database).tachId);

            saved.tachId = "cromado_que_nao_existe";
            Assert.AreEqual("", SaveMapper.ToBuild(saved, TestGarage.Database).tachId);
            saved.tachId = null; // save antigo
            Assert.AreEqual("", SaveMapper.ToBuild(saved, TestGarage.Database).tachId);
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
        public void Career_TachCostsMoney_AndSwappingTheFaceCostsLess()
        {
            PlayerProfile profile = ProfileWith("fusqueta_1600", 5000);
            var workshop = new TuningManager(TestGarage.Database, profile.ActiveCar, profile, TestGarage.Velopark, RaceDistance.M201);
            string reason;

            Assert.AreEqual(EconomyRules.TachPrice, workshop.TachCost(CarTachs.LightId));
            Assert.IsTrue(workshop.InstallTach(CarTachs.LightId, out reason), reason);
            Assert.AreEqual(CarTachs.LightId, profile.ActiveCar.tachId);
            Assert.AreEqual(5000 - EconomyRules.TachPrice, profile.money);

            // O mesmo não cobra de novo; trocar o mostrador é mais barato; tirar é de graça.
            Assert.IsFalse(workshop.InstallTach(CarTachs.LightId, out reason));
            Assert.AreEqual(EconomyRules.TachFaceSwapPrice, workshop.TachCost(CarTachs.DarkId));
            Assert.IsTrue(workshop.InstallTach(CarTachs.DarkId, out reason), reason);
            Assert.AreEqual(5000 - EconomyRules.TachPrice - EconomyRules.TachFaceSwapPrice, profile.money);
            Assert.AreEqual(0, workshop.TachCost(""));
            Assert.IsTrue(workshop.InstallTach("", out reason), reason);
            Assert.AreEqual("", profile.ActiveCar.tachId);
            Assert.AreEqual(5000 - EconomyRules.TachPrice - EconomyRules.TachFaceSwapPrice, profile.money);
        }

        [Test]
        public void Career_WithoutMoney_KeepsTheStockPanel()
        {
            PlayerProfile profile = ProfileWith("fusqueta_1600", EconomyRules.TachPrice - 1);
            var workshop = new TuningManager(TestGarage.Database, profile.ActiveCar, profile, TestGarage.Velopark, RaceDistance.M201);
            string reason;

            Assert.IsFalse(workshop.InstallTach(CarTachs.DarkId, out reason));
            Assert.IsNotNull(reason);
            Assert.AreEqual("", profile.ActiveCar.tachId);
            Assert.AreEqual(EconomyRules.TachPrice - 1, profile.money);
        }

        [Test]
        public void Sandbox_TachIsFree()
        {
            CarBuild build = TestGarage.Build("golzera_quadrado_ap");
            var workshop = new TuningManager(TestGarage.Database, build, null, TestGarage.Velopark, RaceDistance.M201);
            string reason;
            Assert.AreEqual(0, workshop.TachCost(CarTachs.DarkId));
            Assert.IsTrue(workshop.InstallTach(CarTachs.DarkId, out reason), reason);
            Assert.AreEqual(CarTachs.DarkId, build.tachId);
            Assert.IsFalse(workshop.InstallTach("fosforescente", out reason));
        }
    }
}
