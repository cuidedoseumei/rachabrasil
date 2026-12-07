using RachaBrasil.Garage;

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
    /// Nitrometano só é permitido nas categorias Slick e na Livre.
    /// Tração integral (AWD) corre com as "Traseiras", carregando lastro (ver <see cref="AwdBallastFraction"/>).
    /// </summary>
    public static class CategoryRules
    {
        /// <summary>Lastro dos carros de tração integral nas categorias oficiais (fração do peso).</summary>
        public const float AwdBallastFraction = 0.06f;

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

        public static bool IsFuelAllowed(RaceCategory category, FuelType fuel)
        {
            if (fuel != FuelType.Nitrometano) return true;
            return category == RaceCategory.DTS || category == RaceCategory.TTS || category == RaceCategory.Livre;
        }

        /// <summary>
        /// Categoria oficial mais restrita em que o carro se enquadra do jeito que está montado.
        /// </summary>
        public static RaceCategory Classify(CarBuild build)
        {
            bool front = build.car.Drivetrain == DrivetrainType.FWD;
            bool needsSlickClass = build.TireType == TireType.Slick || build.fuel == FuelType.Nitrometano;

            if (!build.HasTurbo)
            {
                // Aspirado com nitrometano não cabe em categoria oficial nenhuma.
                if (build.fuel == FuelType.Nitrometano) return RaceCategory.Livre;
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

            bool carIsFront = build.car.Drivetrain == DrivetrainType.FWD;
            if (IsFrontWheelCategory(category) != carIsFront)
            {
                reason = IsFrontWheelCategory(category)
                    ? "Categoria exclusiva para tração dianteira."
                    : "Categoria exclusiva para tração traseira (ou integral com lastro).";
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
                reason = "Pista oficial: escolha uma das categorias (DA, TA, DTR, TTR, DTS ou TTS).";
                return false;
            }

            return IsEligible(build, category, out reason);
        }

        /// <summary>Categoria efetiva de uma prova: a escolhida na pista oficial, Livre na No Prep.</summary>
        public static RaceCategory ResolveCategory(TrackData track, RaceCategory requested)
        {
            return track.enforcesCategories ? requested : RaceCategory.Livre;
        }

        /// <summary>Lastro (kg) que o carro carrega na categoria. Só AWD em categoria oficial.</summary>
        public static float GetBallastKg(CarBuild build, RaceCategory category)
        {
            if (category == RaceCategory.Livre) return 0f;
            if (build.car.Drivetrain != DrivetrainType.AWD) return 0f;
            return build.car.chassis.curbWeightKg * AwdBallastFraction;
        }
    }
}
