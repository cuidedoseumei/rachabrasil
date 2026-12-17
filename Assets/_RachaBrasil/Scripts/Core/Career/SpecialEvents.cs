using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;

namespace RachaBrasil.Career
{
    /// <summary>
    /// Os eventos especiais da carreira: o Apocalipse (mata-mata de 16) e a Meia Milha (velocidade em
    /// 804 m, por tração). Ficam fora dos degraus: não liberam nada, valem dinheiro. A inscrição, os
    /// prêmios e o nível dos rivais acompanham o degrau em que o jogador está.
    /// </summary>
    public static class SpecialEvents
    {
        public const string ApocalipseId = "especial_apocalipse";
        public const string HalfMileId = "especial_meia_milha";

        public const string ApocalipseTrackId = "velopark";
        public const RaceDistance ApocalipseDistance = RaceDistance.M201;
        public const string HalfMileTrackId = "aeroporto_abandonado";

        /// <summary>Pilotos por categoria (tração) na Meia Milha, contando o jogador na dele.</summary>
        public const int HalfMilePerCategory = 6;

        private static readonly CarPrep[] PrepByTier =
        {
            CarPrep.Original, CarPrep.Mexido, CarPrep.TurboDeRua, CarPrep.TurboForte, CarPrep.Bolido, CarPrep.Bolido
        };

        // Frações do prêmio base da pista (já multiplicado pelo degrau).
        private static readonly float[] ApocalipsePrize = { 8f, 3f, 1.2f }; // campeão, vice, semifinalista
        private static readonly float[] HalfMileCategoryPrize = { 2.5f, 1.2f, 0.6f };
        private static readonly float[] HalfMileOverallPrize = { 4f, 2f, 1f };

        private static readonly string[] Names =
        {
            "Tonhão", "Seu Nelson", "Carol", "Marcão", "Polaco", "Gaúcho", "Japa", "Alemão", "Juninho", "Doutor",
            "Baiano", "Mineiro", "Seu Zé", "Dona Neusa", "Paulista", "Careca", "Bigode", "Neguinho", "Tião", "Rafa",
            "Catarina", "Pé de Chumbo", "Playboy", "Barão", "Herdeiro", "Goiano"
        };

        public static CarPrep PrepForTier(int tier)
        {
            return PrepByTier[ClampTier(tier) - 1];
        }

        public static float SkillForTier(int tier)
        {
            return 0.40f + 0.08f * ClampTier(tier);
        }

        private static int ClampTier(int tier)
        {
            return tier < 1 ? 1 : (tier > CareerEvents.MaxLevel ? CareerEvents.MaxLevel : tier);
        }

        // ---------------------------------------------------------------- Apocalipse

        public static int ApocalipseEntryFee(TrackData track, int tier)
        {
            return Round(Math.Max(track.entryFeeBRL, 200) * CareerEvents.MoneyFactor(tier) * 3f);
        }

        /// <summary>Prêmio do Apocalipse: 1 = campeão, 2 = vice, 3 = caiu na semifinal. Outras posições: 0.</summary>
        public static int ApocalipsePrizeFor(TrackData track, int tier, int place)
        {
            if (place < 1 || place > ApocalipsePrize.Length) return 0;
            return Round(track.basePrizeBRL * CareerEvents.MoneyFactor(tier) * ApocalipsePrize[place - 1]);
        }

        /// <summary>
        /// Onde o jogador terminou o Apocalipse: 1 campeão, 2 vice, 3 caiu na semifinal, 0 caiu antes.
        /// -1 enquanto ele ainda está na disputa.
        /// </summary>
        public static int ApocalipsePlace(Tournament tournament)
        {
            if (tournament.PlayerIsChampion) return 1;
            if (tournament.PlayerAlive) return -1;
            int player = tournament.PlayerIndex;
            int rounds = tournament.rounds.Length;
            for (int r = rounds - 1; r >= 0; r--)
            {
                TournamentMatch[] round = tournament.rounds[r];
                for (int i = 0; i < round.Length; i++)
                {
                    if (!round[i].played || !round[i].Has(player)) continue;
                    return r == rounds - 1 ? 2 : (r == rounds - 2 ? 3 : 0);
                }
            }

            return 0;
        }

        // ---------------------------------------------------------------- Meia Milha

        public static int HalfMileEntryFee(TrackData track, int tier)
        {
            return Round(track.basePrizeBRL * CareerEvents.MoneyFactor(tier) * 0.25f);
        }

        /// <summary>Prêmio da categoria (tração) na Meia Milha, do 1º ao 3º.</summary>
        public static int HalfMileCategoryPrizeFor(TrackData track, int tier, int position)
        {
            if (position < 1 || position > HalfMileCategoryPrize.Length) return 0;
            return Round(track.basePrizeBRL * CareerEvents.MoneyFactor(tier) * HalfMileCategoryPrize[position - 1]);
        }

        /// <summary>Prêmio da classificação geral da Meia Milha, do 1º ao 3º.</summary>
        public static int HalfMileOverallPrizeFor(TrackData track, int tier, int position)
        {
            if (position < 1 || position > HalfMileOverallPrize.Length) return 0;
            return Round(track.basePrizeBRL * CareerEvents.MoneyFactor(tier) * HalfMileOverallPrize[position - 1]);
        }

        /// <summary>A Meia Milha só acontece em pista comprida. Nulo = pode.</summary>
        public static string HalfMileTrackBlock(TrackData track)
        {
            return track != null && track.supports804 ? null : "A Meia Milha precisa de uma pista de 804 m: só o Aeroporto Abandonado tem.";
        }

        /// <summary>
        /// Monta os inscritos da Meia Milha: <see cref="HalfMilePerCategory"/> por tração (o jogador
        /// conta na dele), cada rival com um carro liberado daquela tração na preparação pedida.
        /// Tração sem carro liberado no catálogo fica sem rivais.
        /// </summary>
        public static HalfMileEvent CreateHalfMile(GameDatabase database, CarBuild player, string playerName, TrackData track,
            CarPrep prep, float skill, int seed)
        {
            var random = new Random(seed);
            var entries = new List<HalfMileEntry>
            {
                new HalfMileEntry { name = playerName, build = player, isPlayer = true }
            };

            var names = new List<string>(Names);
            List<CarData> cars = database.AvailableCars;
            foreach (DrivetrainType drivetrain in HalfMileEvent.Categories)
            {
                var pool = new List<CarData>();
                for (int i = 0; i < cars.Count; i++)
                    if (cars[i].Drivetrain == drivetrain) pool.Add(cars[i]);
                if (pool.Count == 0) continue;

                int rivals = HalfMilePerCategory - (player.car.Drivetrain == drivetrain ? 1 : 0);
                for (int i = 0; i < rivals; i++)
                {
                    CarData car = pool[random.Next(pool.Count)];
                    int pick = random.Next(names.Count);
                    float pilot = skill + TournamentField.SkillSpread * (float)(random.NextDouble() * 2.0 - 1.0);
                    entries.Add(new HalfMileEntry
                    {
                        name = names[pick],
                        build = BuildPresets.Create(database, car, prep, EventClass.Livre, track, HalfMileEvent.Distance),
                        driver = DriverProfile.FromSkill(pilot < 0f ? 0f : (pilot > 1f ? 1f : pilot))
                    });
                    names.RemoveAt(pick);
                }
            }

            return new HalfMileEvent(track, entries, random.Next());
        }

        private static int Round(float value)
        {
            return (int)Math.Round(value / 50f) * 50;
        }
    }
}
