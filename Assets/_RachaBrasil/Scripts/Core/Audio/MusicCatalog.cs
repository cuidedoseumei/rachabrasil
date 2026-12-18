using System.Collections.Generic;
using RachaBrasil.Race;

namespace RachaBrasil.Audio
{
    /// <summary>
    /// As músicas do jogo: uma para o menu principal, uma para cada menu que sai dele (Carreira,
    /// Corrida Rápida, Dinamômetro, Multiplayer e Opções) e uma para cada pista. Os arquivos ficam
    /// em Resources/Audio/Musica e são gerados por Tools/MusicStudio (composições próprias no estilo
    /// das trilhas de corrida dos 16 bits).
    /// </summary>
    public static class MusicCatalog
    {
        public const string ResourceFolder = "Audio/Musica/";

        public const string MainMenu = "menu";
        public const string Career = "carreira";
        public const string QuickRace = "corrida_rapida";
        public const string Dyno = "dinamometro";
        public const string Multiplayer = "multiplayer";
        public const string Settings = "opcoes";

        private static readonly Dictionary<string, string> TrackSongs = new Dictionary<string, string>
        {
            { "velopark", "pista_velopark" },
            { "curitiba_aic", "pista_curitiba" },
            { "interlagos", "pista_interlagos" },
            { "ecpa_piracicaba", "pista_piracicaba" },
            { "londrina", "pista_londrina" },
            { "reta_011", "pista_reta011" },
            { "aeroporto_abandonado", "pista_aeroporto" },
        };

        /// <summary>Todas as músicas, para conferir que existem.</summary>
        public static IEnumerable<string> All
        {
            get
            {
                yield return MainMenu;
                yield return Career;
                yield return QuickRace;
                yield return Dyno;
                yield return Multiplayer;
                yield return Settings;
                foreach (string song in TrackSongs.Values) yield return song;
            }
        }

        public static string ResourcePath(string songId)
        {
            return ResourceFolder + songId;
        }

        /// <summary>A música da pista. Pista sem música própria toca a da Corrida Rápida.</summary>
        public static string ForTrack(string trackId)
        {
            string song;
            return trackId != null && TrackSongs.TryGetValue(trackId, out song) ? song : QuickRace;
        }

        public static bool HasTrackSong(string trackId)
        {
            return trackId != null && TrackSongs.ContainsKey(trackId);
        }

        /// <summary>
        /// Na pista a música só sobe em dois momentos: antes do burnout (o carro parado na caixa
        /// d'água, antes de o jogador acelerar) e antes do alinhamento (o carro rodando da caixa até
        /// a linha). No burnout, no alinhamento, na largada, na puxada e no resultado ela fica baixa,
        /// para o motor e o pinheirinho aparecerem.
        /// </summary>
        /// <param name="playerStage">Onde o carro do jogador está no ritual da largada.</param>
        /// <param name="burnoutBegan">O jogador já acelerou no burnout desta puxada.</param>
        public static bool RaceMusicLoud(LaneStage playerStage, bool burnoutBegan)
        {
            if (playerStage == LaneStage.Burnout) return !burnoutBegan;
            return playerStage == LaneStage.RollingToLine;
        }
    }
}
