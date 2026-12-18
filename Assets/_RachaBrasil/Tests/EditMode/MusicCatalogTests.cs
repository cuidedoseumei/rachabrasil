using System.IO;
using NUnit.Framework;
using RachaBrasil.Audio;
using RachaBrasil.Data;
using RachaBrasil.Race;
using RachaBrasil.Save;

namespace RachaBrasil.Tests
{
    /// <summary>As músicas: uma por menu e por pista, os arquivos no jogo e quando ela sobe na pista.</summary>
    public class MusicCatalogTests
    {
        [Test]
        public void EveryTrackHasItsOwnSong()
        {
            foreach (TrackData track in TestGarage.Database.tracks)
                Assert.IsTrue(MusicCatalog.HasTrackSong(track.id), track.id + " sem música própria");
        }

        [Test]
        public void EverySongFileIsInResources()
        {
            string resources = ResourcesDir();
            foreach (string song in MusicCatalog.All)
            {
                string path = Path.Combine(resources, MusicCatalog.ResourcePath(song) + ".ogg");
                Assert.IsTrue(File.Exists(path), path);
            }
        }

        /// <summary>
        /// A pasta Resources do jogo, subindo a partir da pasta atual (no Unity é a raiz do projeto; no
        /// <c>dotnet test</c> de Tools/CoreTests é a pasta do binário).
        /// </summary>
        private static string ResourcesDir()
        {
            foreach (string start in new[] { Directory.GetCurrentDirectory(), TestContext.CurrentContext.TestDirectory })
            {
                for (string dir = start; dir != null; dir = Path.GetDirectoryName(dir))
                {
                    string candidate = Path.Combine(dir, "Assets", "_RachaBrasil", "Resources");
                    if (Directory.Exists(candidate)) return candidate;
                }
            }

            Assert.Fail("Pasta Resources do jogo não encontrada.");
            return null;
        }

        [Test]
        public void UnknownTrackFallsBackToQuickRaceSong()
        {
            Assert.AreEqual(MusicCatalog.QuickRace, MusicCatalog.ForTrack("pista_que_nao_existe"));
            Assert.AreEqual(MusicCatalog.QuickRace, MusicCatalog.ForTrack(null));
        }

        [Test]
        public void RaceMusicIsLoudOnlyBeforeBurnoutAndBeforeStaging()
        {
            Assert.IsTrue(MusicCatalog.RaceMusicLoud(LaneStage.Burnout, false), "antes do burnout");
            Assert.IsFalse(MusicCatalog.RaceMusicLoud(LaneStage.Burnout, true), "no burnout");
            Assert.IsTrue(MusicCatalog.RaceMusicLoud(LaneStage.RollingToLine, true), "antes do alinhamento");
            Assert.IsFalse(MusicCatalog.RaceMusicLoud(LaneStage.PreStaged, true), "alinhando");
            Assert.IsFalse(MusicCatalog.RaceMusicLoud(LaneStage.Staged, true), "alinhado");
            Assert.IsFalse(MusicCatalog.RaceMusicLoud(LaneStage.Running, true), "puxada");
            Assert.IsFalse(MusicCatalog.RaceMusicLoud(LaneStage.Done, true), "chegada");
        }

        [Test]
        public void Save_FromBeforeTheMusicOption_KeepsTheDefaultMusicVolume()
        {
            string json = SaveSystem.ToJson(new SaveData()).Replace("\"musicVolume\"", "\"campoAntigo\"");
            SaveData old = SaveSystem.FromJson(json);
            Assert.AreEqual(new GameSettings().musicVolume, old.settings.musicVolume, 1e-6f);
            Assert.Greater(old.settings.musicVolume, 0f, "Jogo novo não pode começar sem música");

            var data = new SaveData();
            data.settings.musicVolume = 0.25f;
            Assert.AreEqual(0.25f, SaveSystem.FromJson(SaveSystem.ToJson(data)).settings.musicVolume, 1e-6f);
        }
    }
}
