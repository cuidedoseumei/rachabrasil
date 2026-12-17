using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;

namespace RachaBrasil.Career
{
    /// <summary>
    /// Monta os inscritos de um torneio: o jogador e os rivais, cada um com um carro liberado do
    /// catálogo na preparação pedida, já acertado para a pista e dentro da categoria do jogador.
    /// </summary>
    public static class TournamentField
    {
        public const int DefaultSize = 8;

        /// <summary>Quanto a habilidade dos pilotos varia em volta da escolhida.</summary>
        public const float SkillSpread = 0.15f;

        private static readonly string[] Names =
        {
            "Tonhão", "Seu Nelson", "Carol", "Marcão", "Polaco", "Gaúcho", "Japa", "Alemão", "Juninho", "Doutor",
            "Baiano", "Mineiro", "Seu Zé", "Dona Neusa", "Paulista", "Careca", "Bigode", "Neguinho", "Tião", "Rafa",
            "Catarina", "Pé de Chumbo"
        };

        public static Tournament Create(GameDatabase database, CarBuild player, string playerName, TrackData track,
            RaceDistance distance, CarPrep prep, EventClass eventClass, float skill, int seed, int size = DefaultSize)
        {
            var random = new Random(seed);
            var entries = new List<TournamentEntry>(size)
            {
                new TournamentEntry { name = playerName, build = player, isPlayer = true }
            };

            List<CarData> cars = Eligible(database, track);
            var names = new List<string>(Names);
            for (int i = 1; i < size; i++)
            {
                CarData car = cars[random.Next(cars.Count)];
                int pick = random.Next(names.Count);
                float pilot = Clamp01(skill + SkillSpread * (float)(random.NextDouble() * 2.0 - 1.0));
                entries.Add(new TournamentEntry
                {
                    name = names[pick],
                    build = BuildPresets.Create(database, car, prep, eventClass, track, distance),
                    driver = DriverProfile.FromSkill(pilot)
                });
                names.RemoveAt(pick);
            }

            return new Tournament(track, distance, entries, random.Next());
        }

        /// <summary>Carros liberados que podem correr nesta pista (tração integral só em No Prep).</summary>
        public static List<CarData> Eligible(GameDatabase database, TrackData track)
        {
            var cars = new List<CarData>();
            List<CarData> available = database.AvailableCars;
            for (int i = 0; i < available.Count; i++)
                if (track == null || !track.enforcesCategories || available[i].Drivetrain != DrivetrainType.AWD)
                    cars.Add(available[i]);
            if (cars.Count == 0) cars.AddRange(available);
            return cars;
        }

        private static float Clamp01(float value)
        {
            return value < 0f ? 0f : (value > 1f ? 1f : value);
        }
    }
}
