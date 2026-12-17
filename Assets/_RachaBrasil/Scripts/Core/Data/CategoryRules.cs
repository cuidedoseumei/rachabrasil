using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>
    /// Regras das 6 categorias oficiais. Obrigatórias nas pistas oficiais; nas pistas
    /// No Prep (<see cref="TrackData.enforcesCategories"/> = false) a categoria é LIVRE.
    ///
    ///   DA  - Dianteira Aspirada      : tração dianteira, sem turbo
    ///   TA  - Traseira Aspirada       : tração traseira, sem turbo
    ///   DTR - Dianteira Turbo Radial  : dianteira, turbo, pneu de rua ou radial (slick proibido)
    ///   TTR - Traseira Turbo Radial   : traseira, turbo, pneu de rua ou radial (slick proibido)
    ///   DTS - Dianteira Turbo Slick   : dianteira, turbo, pneu livre, combustível livre
    ///   TTS - Traseira Turbo Slick    : traseira, turbo, pneu livre, combustível livre
    ///
    /// Nitrometano, nitro (óxido nitroso) e peças billet só são permitidos nas categorias Slick e na Livre.
    /// Cada categoria oficial tem peso mínimo (uma fração do peso de fábrica, sem o piloto): alívio
    /// demais pede lastro. Nas pistas oficiais, quem anda abaixo de certos tempos precisa de gaiola.
    /// Tração integral (AWD) não tem categoria oficial: só corre nas pistas No Prep (Livre).
    /// </summary>
    public static class CategoryRules
    {
        public static readonly RaceCategory[] Official =
        {
            RaceCategory.DA, RaceCategory.TA, RaceCategory.DTR,
            RaceCategory.TTR, RaceCategory.DTS, RaceCategory.TTS
        };

        public static bool IsFrontWheelCategory(RaceCategory category)
        {
            return category == RaceCategory.DA || category == RaceCategory.DTR || category == RaceCategory.DTS;
        }

        public static bool IsTurboCategory(RaceCategory category)
        {
            return category == RaceCategory.DTR || category == RaceCategory.TTR ||
                   category == RaceCategory.DTS || category == RaceCategory.TTS;
        }

        public static bool AllowsSlick(RaceCategory category)
        {
            return category != RaceCategory.DTR && category != RaceCategory.TTR;
        }

        /// <summary>Peças billet (bloco, cabeçote, virabrequim, bielas) só valem nas Slick e na Livre (No Prep).</summary>
        public static bool AllowsBillet(RaceCategory category)
        {
            return category == RaceCategory.DTS || category == RaceCategory.TTS || category == RaceCategory.Livre;
        }

        /// <summary>Nitro (óxido nitroso) só nas categorias Slick e na Livre.</summary>
        public static bool AllowsNitro(RaceCategory category)
        {
            return category == RaceCategory.DTS || category == RaceCategory.TTS || category == RaceCategory.Livre;
        }

        /// <summary>
        /// Peso mínimo da categoria em fração do peso de fábrica (sem piloto); 0 = livre. Aspirada 90%,
        /// Turbo Radial 88%, Turbo Slick 80%.
        /// </summary>
        public static float MinWeightFraction(RaceCategory category)
        {
            switch (category)
            {
                case RaceCategory.DA:
                case RaceCategory.TA:
                    return 0.90f;
                case RaceCategory.DTR:
                case RaceCategory.TTR:
                    return 0.88f;
                case RaceCategory.DTS:
                case RaceCategory.TTS:
                    return 0.80f;
                default:
                    return 0f;
            }
        }

        /// <summary>Peso mínimo (kg, sem piloto) deste carro na categoria; 0 = sem mínimo.</summary>
        public static float MinWeightKg(CarBuild build, RaceCategory category)
        {
            return Mathf.Round(build.car.chassis.curbWeightKg * MinWeightFraction(category));
        }

        /// <summary>
        /// Gaiola exigida nas pistas oficiais para quem anda abaixo destes tempos (s) na distância:
        /// santo antônio (nível 1), gaiola de 6 pontos (2) e gaiola completa (3).
        /// </summary>
        public static float CageEtLimitSec(int level, RaceDistance distance)
        {
            bool quarter = distance == RaceDistance.M402;
            switch (level)
            {
                case 1: return quarter ? 11.5f : 7.35f;
                case 2: return quarter ? 10.0f : 6.4f;
                case 3: return quarter ? 8.5f : 5.5f;
                default: return 0f;
            }
        }

        /// <summary>Nível de gaiola que um tempo (ET) exige na distância (0 = nenhuma).</summary>
        public static int RequiredCageLevel(float elapsedTime, RaceDistance distance)
        {
            if (elapsedTime <= 0f) return 0;
            for (int level = 3; level >= 1; level--)
                if (elapsedTime < CageEtLimitSec(level, distance)) return level;
            return 0;
        }

        public static string CageLevelName(int level)
        {
            switch (level)
            {
                case 1: return "santo antônio";
                case 2: return "gaiola de 6 pontos";
                case 3: return "gaiola completa";
                default: return "sem gaiola";
            }
        }

        public static bool IsFuelAllowed(RaceCategory category, FuelType fuel)
        {
            if (fuel != FuelType.Nitrometano) return true;
            return category == RaceCategory.DTS || category == RaceCategory.TTS || category == RaceCategory.Livre;
        }

        /// <summary>O carro se enquadra em alguma categoria oficial? Falso = só corre em pista No Prep.</summary>
        public static bool HasOfficialCategory(CarBuild build)
        {
            return Classify(build) != RaceCategory.Livre;
        }

        /// <summary>
        /// Categoria oficial mais restrita em que o carro se enquadra do jeito que está montado.
        /// Devolve <see cref="RaceCategory.Livre"/> quando não cabe em nenhuma (tração integral,
        /// aspirado com nitrometano): esse carro só corre em pista No Prep.
        /// </summary>
        public static RaceCategory Classify(CarBuild build)
        {
            if (build.car.Drivetrain == DrivetrainType.AWD) return RaceCategory.Livre;

            bool front = build.car.Drivetrain == DrivetrainType.FWD;
            bool needsSlickClass = build.TireType == TireType.Slick || build.fuel == FuelType.Nitrometano ||
                                   build.HasBilletPart || build.HasNitro;

            if (!build.HasTurbo)
            {
                // Aspirado com nitrometano, nitro ou peça billet não cabe em categoria oficial nenhuma.
                if (build.fuel == FuelType.Nitrometano || build.HasBilletPart || build.HasNitro) return RaceCategory.Livre;
                return front ? RaceCategory.DA : RaceCategory.TA;
            }

            if (needsSlickClass) return front ? RaceCategory.DTS : RaceCategory.TTS;
            return front ? RaceCategory.DTR : RaceCategory.TTR;
        }

        /// <summary>O carro pode correr nesta categoria? Se não, <paramref name="reason"/> explica (pt-BR).</summary>
        public static bool IsEligible(CarBuild build, RaceCategory category, out string reason)
        {
            reason = null;
            if (category == RaceCategory.Livre) return true;

            if (build.car.Drivetrain == DrivetrainType.AWD)
            {
                reason = "Tração integral não tem categoria nas pistas oficiais: só corre nas pistas No Prep.";
                return false;
            }

            bool carIsFront = build.car.Drivetrain == DrivetrainType.FWD;
            if (IsFrontWheelCategory(category) != carIsFront)
            {
                reason = IsFrontWheelCategory(category)
                    ? "Categoria exclusiva para tração dianteira."
                    : "Categoria exclusiva para tração traseira.";
                return false;
            }

            if (IsTurboCategory(category) != build.HasTurbo)
            {
                reason = IsTurboCategory(category)
                    ? "Categoria exige motor turbo."
                    : "Categoria exclusiva para motores aspirados: remova a turbina.";
                return false;
            }

            if (!AllowsSlick(category) && build.TireType == TireType.Slick)
            {
                reason = "Slick é proibido nesta categoria: use pneu de rua ou radial.";
                return false;
            }

            if (!IsFuelAllowed(category, build.fuel))
            {
                reason = "Nitrometano só é permitido nas categorias Slick e nas pistas No Prep.";
                return false;
            }

            if (!AllowsBillet(category) && build.HasBilletPart)
            {
                reason = "Peças billet só são permitidas nas categorias Slick e nas pistas No Prep.";
                return false;
            }

            if (!AllowsNitro(category) && build.HasNitro)
            {
                reason = "Nitro só é permitido nas categorias Slick e nas pistas No Prep: tire o kit.";
                return false;
            }

            float minKg = MinWeightKg(build, category);
            if (minKg > 0f && build.WeightKg < minKg - 0.5f)
            {
                reason = "Abaixo do peso mínimo da categoria (" + Mathf.RoundToInt(minKg) + " kg sem piloto; o carro tem " +
                         Mathf.RoundToInt(build.WeightKg) + " kg). Ponha lastro ou alivie menos.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Valida a inscrição em uma pista: distância suportada, peças inteiras e regra de categoria.
        /// Em pistas No Prep qualquer carro inteiro entra (categoria livre).
        /// </summary>
        public static bool CanEnter(CarBuild build, TrackData track, RaceDistance distance,
            RaceCategory category, out string reason)
        {
            reason = null;
            if (!track.Supports(distance))
            {
                reason = "Esta pista não realiza provas de " + distance.ToLabel() + ".";
                return false;
            }

            if (build.HasBrokenPart)
            {
                reason = "O carro está com peça quebrada. Passe na oficina antes de correr.";
                return false;
            }

            if (!track.enforcesCategories) return true;

            if (category == RaceCategory.Livre)
            {
                if (build.car.Drivetrain == DrivetrainType.AWD)
                    reason = "Tração integral não tem categoria nas pistas oficiais: só corre nas pistas No Prep.";
                else if (!HasOfficialCategory(build))
                    reason = "Este carro não se enquadra em nenhuma categoria oficial: só corre nas pistas No Prep.";
                else
                    reason = "Pista oficial: escolha uma das categorias (DA, TA, DTR, TTR, DTS ou TTS).";
                return false;
            }

            return IsEligible(build, category, out reason);
        }

        /// <summary>
        /// Inscrição em prova de categoria aberta (torneio Apocalipse, final da carreira): só a distância e as peças
        /// inteiras contam, em qualquer pista e com qualquer tração.
        /// </summary>
        public static bool CanEnterOpen(CarBuild build, TrackData track, RaceDistance distance, out string reason)
        {
            reason = null;
            if (!track.Supports(distance))
            {
                reason = "Esta pista não realiza provas de " + distance.ToLabel() + ".";
                return false;
            }

            if (build.HasBrokenPart)
            {
                reason = "O carro está com peça quebrada.";
                return false;
            }

            return true;
        }

        /// <summary>Categoria efetiva de uma prova: a escolhida na pista oficial, Livre na No Prep.</summary>
        public static RaceCategory ResolveCategory(TrackData track, RaceCategory requested)
        {
            return track.enforcesCategories ? requested : RaceCategory.Livre;
        }
    }
}
