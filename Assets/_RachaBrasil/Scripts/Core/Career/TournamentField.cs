using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;

namespace RachaBrasil.Career
{
    /// <summary>
    /// Monta os inscritos do torneio Apocalipse: o jogador e os rivais, cada um com um carro liberado
    /// do catálogo (de qualquer tração) na preparação pedida, já acertado para a pista.
    /// </summary>
    public static class TournamentField
    {
        public const int DefaultSize = 16;

        /// <summary>Quanto a habilidade dos pilotos varia em volta da escolhida.</summary>
        public const float SkillSpread = 0.15f;

        private static readonly string[] Names =
        {
            "Tonhão", "Seu Nelson", "Carol", "Marcão", "Polaco", "Gaúcho", "Japa", "Alemão", "Juninho", "Doutor",
            "Baiano", "Mineiro", "Seu Zé", "Dona Neusa", "Paulista", "Careca", "Bigode", "Neguinho", "Tião", "Rafa",
            "Catarina", "Pé de Chumbo"
        };

        /// <summary>O Apocalipse é em pista tratada: nas No Prep ele não acontece. Nulo = pode.</summary>
        public static string TrackBlock(TrackData track)
        {
            return track != null && track.isNoPrep ? "O Apocalipse é em pista tratada: escolha uma pista que não seja No Prep." : null;
        }

        public static Tournament Create(GameDatabase database, CarBuild player, string playerName, TrackData track,
            RaceDistance distance, CarPrep prep, float skill, int seed, int size = DefaultSize)
        {
            var random = new Random(seed);
            var entries = new List<TournamentEntry>(size)
            {
                new TournamentEntry { name = playerName, build = player, isPlayer = true }
            };

            List<CarData> cars = database.AvailableCars;
            var names = new List<string>(Names);
            for (int i = 1; i < size; i++)
            {
                CarData car = cars[random.Next(cars.Count)];
                int pick = random.Next(names.Count);
                float pilot = Clamp01(skill + SkillSpread * (float)(random.NextDouble() * 2.0 - 1.0));
                entries.Add(new TournamentEntry
                {
                    name = names[pick],
                    build = BuildPresets.Create(database, car, prep, EventClass.Livre, track, distance),
                    driver = DriverProfile.FromSkill(pilot)
                });
                names.RemoveAt(pick);
            }

            return new Tournament(track, distance, entries, random.Next());
        }

        private static float Clamp01(float value)
        {
            return value < 0f ? 0f : (value > 1f ? 1f : value);
        }
    }
}
