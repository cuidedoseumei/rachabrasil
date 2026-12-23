using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RachaBrasil.Career;
using RachaBrasil.Data;

namespace RachaBrasil.Tests
{
    /// <summary>Os nomes das pistas são fictícios: nada de autódromo ou cidade real no que o jogador lê.</summary>
    public class TrackNamesTests
    {
        private static readonly string[] RealWords =
        {
            "Velopark", "Nova Santa Rita", "Curitiba", "AIC", "Pinhais", "Interlagos", "São Paulo", "ECPA",
            "Piracicaba", "Londrina"
        };

        private static void AssertFictional(string text, string where)
        {
            foreach (string word in RealWords)
                Assert.IsFalse(text.Contains(word), where + " cita " + word + ": " + text);
        }

        [Test]
        public void PistasNaoCitamLugarReal()
        {
            List<TrackData> tracks = StarterCatalog.CreateTracks();
            foreach (TrackData track in tracks)
            {
                AssertFictional(track.displayName, track.id);
                AssertFictional(track.location, track.id);
                AssertFictional(track.description, track.id);
                AssertFictional(CareerEvents.PlaceOf(track), track.id);
            }

            Assert.AreEqual(tracks.Count, tracks.Select(t => t.displayName).Distinct().Count());
        }

        [TestCase("velopark", "no Tchê Park")]
        [TestCase("curitiba_aic", "no Gralha Azul")]
        [TestCase("interlagos", "na Garoa")]
        [TestCase("ecpa_piracicaba", "no Canavial")]
        [TestCase("londrina", "no Pé-Vermelho")]
        public void EtapaDizAPistaComAPreposicao(string id, string expected)
        {
            Assert.AreEqual(expected, CareerEvents.PlaceOf(StarterCatalog.CreateTracks().First(t => t.id == id)));
        }
    }
}
