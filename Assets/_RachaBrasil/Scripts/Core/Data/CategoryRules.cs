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
    /// Nitrometano e peças billet só são permitidos nas categorias Slick e na Livre.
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
                                   build.HasBilletPart;

            if (!build.HasTurbo)
            {
                // Aspirado com nitrometano ou peça billet não cabe em categoria oficial nenhuma.
                if (build.fuel == FuelType.Nitrometano || build.HasBilletPart) return RaceCategory.Livre;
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
