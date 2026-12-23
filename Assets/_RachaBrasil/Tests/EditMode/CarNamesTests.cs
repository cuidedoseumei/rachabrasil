using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;

namespace RachaBrasil.Tests
{
    /// <summary>Os nomes dos carros são fictícios: nada de marca, modelo ou versão real no nome nem na descrição.</summary>
    public class CarNamesTests
    {
        private static readonly string[] RealWords =
        {
            "Volkswagen", "VW", "Ford", "Chevrolet", "GM", "Fiat", "Dodge", "Honda", "Toyota", "Mitsubishi", "Nissan",
            "Renault", "Audi", "BMW", "Porsche", "Puma", "Miura", "Autolatina", "Karmann-Ghia", "Weber", "Duratec",
            "Fusca", "Chevette", "Opala", "Gol", "Voyage", "Uno", "Kadett", "Civic", "Corcel", "Passat", "Santana",
            "Monza", "Escort", "Astra", "Vectra", "Corsa", "Omega", "Calibra", "Maverick", "Charger", "Landau",
            "GTI", "GSi", "GTS", "GTB", "GTE", "XR3", "VTi", "VTEC", "TSI", "Evo", "AP", "CHT", "Diplomata", "Pointer"
        };

        private static List<CarData> Cars => StarterCatalog.CreateCars();

        [Test]
        public void NomesEDescricoesNaoCitamCarroReal()
        {
            foreach (CarData car in Cars)
                foreach (string word in RealWords)
                {
                    string pattern = @"(?<!\w)" + Regex.Escape(word) + @"(?!\w)";
                    Assert.IsFalse(Regex.IsMatch(car.displayName, pattern), car.id + ": nome com " + word);
                    Assert.IsFalse(Regex.IsMatch(car.description, pattern), car.id + ": descrição com " + word);
                }
        }

        [Test]
        public void CadaCarroTemUmNomeSoDele()
        {
            Assert.AreEqual(Cars.Count, Cars.Select(c => c.displayName).Distinct().Count());
        }

        [TestCase("miurao_saga", "Boi Bravo")]
        [TestCase("santa_matildona", "Dona Encrenca")]
        [TestCase("audizao_rs_dois", "Perua Braba")]
        [TestCase("lancerao_evo", "Lobo-Guará")]
        [TestCase("opalao_4100", "Opalão")]
        public void NomeCurtoDoRivalDizOCarro(string id, string expected)
        {
            Assert.AreEqual(expected, RivalMatcher.ShortCarName(Cars.First(c => c.id == id)));
        }
    }
}
