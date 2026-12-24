using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>
    /// Regras das 8 categorias oficiais, por nível como na arrancada brasileira. Obrigatórias nas pistas
    /// oficiais; nas pistas No Prep (<see cref="TrackData.enforcesCategories"/> = false) a categoria é LIVRE.
    ///
    ///   DA  / TA  - Aspirada (dianteira / traseira): sem turbo.
    ///   DTC / TTC - Turbo C, a de entrada: pneu de rua ou semi-slick (drag radial não) até 215 mm, câmbio em H
    ///               (sem engate rápido, sequencial ou automático) e uma turbina de bucha (a de fábrica vale).
    ///   DTB / TTB - Turbo B, a intermediária (a antiga Turbo Radial): pneu de rua, semi-slick ou drag radial
    ///               até 275 mm (slick proibido), uma turbina só e sem câmbio sequencial.
    ///   DTA / TTA - Turbo A, a de ponta (a antiga Turbo Slick): pneu e combustível livres, biturbo liberado.
    ///
    /// Nitrometano, nitro (óxido nitroso) e peças billet só são permitidos na Turbo A e na Livre. Cada
    /// categoria oficial tem peso mínimo (uma fração do peso de fábrica, sem o piloto): alívio demais pede
    /// lastro. Nas pistas oficiais, quem anda abaixo de certos tempos precisa de gaiola. Tração integral (AWD)
    /// não tem categoria oficial: só corre nas pistas No Prep (Livre).
    /// </summary>
    public static class CategoryRules
    {
        /// <summary>As categorias oficiais, da mais restrita para a mais livre em cada tração.</summary>
        public static readonly RaceCategory[] Official =
        {
            RaceCategory.DA, RaceCategory.TA, RaceCategory.DTC, RaceCategory.TTC,
            RaceCategory.DTB, RaceCategory.TTB, RaceCategory.DTA, RaceCategory.TTA
        };

        /// <summary>Largura máxima do pneu de tração na Turbo C (mm).</summary>
        public const float TurboCMaxTireWidthMm = 215f;

        /// <summary>Largura máxima do pneu de tração na Turbo B (mm).</summary>
        public const float TurboBMaxTireWidthMm = 275f;

        /// <summary>IDs dos câmbios sequenciais do catálogo (proibidos na Turbo C e na Turbo B).</summary>
        private static readonly string[] SequentialGearboxIds = { "cambio_sequencial", "cambio_pro_mod" };

        public static bool IsFrontWheelCategory(RaceCategory category)
        {
            return category == RaceCategory.DA || category == RaceCategory.DTC || category == RaceCategory.DTB ||
                   category == RaceCategory.DTA;
        }

        public static bool IsTurboCategory(RaceCategory category)
        {
            return TurboLevel(category) > 0;
        }

        /// <summary>Nível turbo da categoria: 1 = Turbo C, 2 = Turbo B, 3 = Turbo A; 0 = aspirada ou Livre.</summary>
        public static int TurboLevel(RaceCategory category)
        {
            switch (category)
            {
                case RaceCategory.DTC:
                case RaceCategory.TTC:
                    return 1;
                case RaceCategory.DTB:
                case RaceCategory.TTB:
                    return 2;
                case RaceCategory.DTA:
                case RaceCategory.TTA:
                    return 3;
                default:
                    return 0;
            }
        }

        public static bool IsTurboC(RaceCategory category)
        {
            return TurboLevel(category) == 1;
        }

        public static bool IsTurboB(RaceCategory category)
        {
            return TurboLevel(category) == 2;
        }

        public static bool IsTurboA(RaceCategory category)
        {
            return TurboLevel(category) == 3;
        }

        /// <summary>A categoria turbo de um nível (1 = C, 2 = B, 3 = A) na tração pedida.</summary>
        public static RaceCategory TurboCategory(int level, bool front)
        {
            switch (level)
            {
                case 1: return front ? RaceCategory.DTC : RaceCategory.TTC;
                case 2: return front ? RaceCategory.DTB : RaceCategory.TTB;
                default: return front ? RaceCategory.DTA : RaceCategory.TTA;
            }
        }

        /// <summary>Slick só fica proibido na Turbo C e na Turbo B.</summary>
        public static bool AllowsSlick(RaceCategory category)
        {
            return !IsTurboC(category) && !IsTurboB(category);
        }

        /// <summary>Drag radial (radial de competição) é proibido na Turbo C.</summary>
        public static bool AllowsDragRadial(RaceCategory category)
        {
            return !IsTurboC(category);
        }

        /// <summary>Largura máxima do pneu de tração (mm); 0 = livre. Turbo C até 215 mm, Turbo B até 275 mm.</summary>
        public static float MaxTireWidthMm(RaceCategory category)
        {
            if (IsTurboC(category)) return TurboCMaxTireWidthMm;
            if (IsTurboB(category)) return TurboBMaxTireWidthMm;
            return 0f;
        }

        /// <summary>A Turbo C só aceita câmbio em H: sem engate rápido, sequencial ou automático.</summary>
        public static bool RequiresHPatternGearbox(RaceCategory category)
        {
            return IsTurboC(category);
        }

        /// <summary>Câmbio sequencial: proibido na Turbo C e na Turbo B.</summary>
        public static bool AllowsSequentialGearbox(RaceCategory category)
        {
            return !IsTurboC(category) && !IsTurboB(category);
        }

        /// <summary>Quantas turbinas a categoria aceita (0 = sem limite): uma só na Turbo C e na Turbo B.</summary>
        public static int MaxTurbos(RaceCategory category)
        {
            return IsTurboC(category) || IsTurboB(category) ? 1 : 0;
        }

        /// <summary>A Turbo C só aceita turbina de bucha (a de fábrica vale).</summary>
        public static bool RequiresBushingTurbo(RaceCategory category)
        {
            return IsTurboC(category);
        }

        /// <summary>Peças billet (bloco, cabeçote, virabrequim, bielas) só valem na Turbo A e na Livre (No Prep).</summary>
        public static bool AllowsBillet(RaceCategory category)
        {
            return IsTurboA(category) || category == RaceCategory.Livre;
        }

        /// <summary>Nitro (óxido nitroso) só na Turbo A e na Livre.</summary>
        public static bool AllowsNitro(RaceCategory category)
        {
            return IsTurboA(category) || category == RaceCategory.Livre;
        }

        /// <summary>
        /// Peso mínimo da categoria em fração do peso de fábrica (sem piloto); 0 = livre. Aspirada 90%,
        /// Turbo C e Turbo B 88%, Turbo A 80%.
        /// </summary>
        public static float MinWeightFraction(RaceCategory category)
        {
            switch (category)
            {
                case RaceCategory.DA:
                case RaceCategory.TA:
                    return 0.90f;
                case RaceCategory.DTC:
                case RaceCategory.TTC:
                case RaceCategory.DTB:
                case RaceCategory.TTB:
                    return 0.88f;
                case RaceCategory.DTA:
                case RaceCategory.TTA:
                    return 0.80f;
                default:
                    return 0f;
            }
        }

        // ---------------------------------------------------------------------
        //  O que o carro tem montado, do jeito que a regra lê
        // ---------------------------------------------------------------------

        /// <summary>Largura do pneu de tração montado (mm): a escolhida na compra ou a padrão dele no carro.</summary>
        public static float TireWidthMm(CarBuild build)
        {
            PartData tire = build.GetPart(PartSlot.Pneus);
            return tire != null ? TireSizes.WidthMm(tire, build.car) : build.car.chassis.stockTireWidthMm;
        }

        /// <summary>O pneu de tração montado é drag radial?</summary>
        public static bool HasDragRadial(CarBuild build)
        {
            PartData tire = build.GetPart(PartSlot.Pneus);
            return tire != null && tire.dragRadial;
        }

        /// <summary>Câmbio sequencial (o de competição e o Pro Mod, e qualquer manual com "Sequencial" no nome)?</summary>
        public static bool IsSequentialGearbox(PartData gearbox)
        {
            if (gearbox == null || gearbox.slot != PartSlot.Cambio || gearbox.isAutomatic) return false;
            string id = gearbox.id ?? "";
            for (int i = 0; i < SequentialGearboxIds.Length; i++)
                if (id == SequentialGearboxIds[i]) return true;
            return gearbox.displayName != null &&
                   gearbox.displayName.IndexOf("sequencial", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>Câmbio em H: o de fábrica ou um manual sem engate rápido (nem sequencial, nem automático).</summary>
        public static bool IsHPatternGearbox(PartData gearbox)
        {
            if (gearbox == null) return true;
            return !gearbox.isAutomatic && !gearbox.powerShift && !IsSequentialGearbox(gearbox);
        }

        /// <summary>O carro tem câmbio em H?</summary>
        public static bool HasHPatternGearbox(CarBuild build)
        {
            return IsHPatternGearbox(build.GetPart(PartSlot.Cambio));
        }

        /// <summary>O carro tem câmbio sequencial?</summary>
        public static bool HasSequentialGearbox(CarBuild build)
        {
            return IsSequentialGearbox(build.GetPart(PartSlot.Cambio));
        }

        /// <summary>Quantas turbinas o carro tem (0 = aspirado).</summary>
        public static int TurboCount(CarBuild build)
        {
            PartData turbo = build.GetPart(PartSlot.Turbina);
            return turbo == null ? 0 : Mathf.Max(1, turbo.turboCount);
        }

        /// <summary>
        /// Turbina de bucha: a de eixo de bucha (<see cref="PartData.turboShaft"/> = 0) ou a original de fábrica.
        /// Roletada, cerâmica ou sem eixo informado, não.
        /// </summary>
        public static bool IsBushingTurbo(PartData turbo)
        {
            return turbo != null && (turbo.isFactoryMatchedTurbo || turbo.turboShaft == 0);
        }

        /// <summary>O carro tem uma turbina de bucha (ou a de fábrica)?</summary>
        public static bool HasBushingTurbo(CarBuild build)
        {
            return IsBushingTurbo(build.GetPart(PartSlot.Turbina));
        }

        /// <summary>Peso mínimo (kg, sem piloto) deste carro na categoria; 0 = sem mínimo.</summary>
        public static float MinWeightKg(CarBuild build, RaceCategory category)
        {
            return Mathf.Round(build.car.chassis.curbWeightKg * MinWeightFraction(category));
        }

        /// <summary>
        /// Gaiola exigida nas pistas oficiais para quem anda abaixo destes tempos (s) na distância:
        /// santo antônio (nível 1), gaiola de 6 pontos (2) e gaiola completa (3).
        /// No relógio que dispara na largada: 11,5 / 10,0 / 8,5 s do relógio com 30 cm de rolagem, mais essa rolagem.
        /// </summary>
        public static float CageEtLimitSec(int level, RaceDistance distance)
        {
            bool quarter = distance == RaceDistance.M402;
            switch (level)
            {
                case 1: return quarter ? 11.75f : 7.6f;
                case 2: return quarter ? 10.2f : 6.6f;
                case 3: return quarter ? 8.7f : 5.7f;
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
            return IsTurboA(category) || category == RaceCategory.Livre;
        }

        /// <summary>O carro se enquadra em alguma categoria oficial? Falso = só corre em pista No Prep.</summary>
        public static bool HasOfficialCategory(CarBuild build)
        {
            return Classify(build) != RaceCategory.Livre;
        }

        /// <summary>
        /// Categoria oficial mais restrita em que o carro se enquadra do jeito que está montado: no turbo, a
        /// Turbo C, depois a Turbo B, depois a Turbo A. Devolve <see cref="RaceCategory.Livre"/> quando não cabe
        /// em nenhuma (tração integral, aspirado com nitrometano): esse carro só corre em pista No Prep. O peso
        /// não entra: abaixo do mínimo o carro continua na categoria e precisa de lastro para correr.
        /// </summary>
        public static RaceCategory Classify(CarBuild build)
        {
            if (build.car.Drivetrain == DrivetrainType.AWD) return RaceCategory.Livre;

            bool front = build.car.Drivetrain == DrivetrainType.FWD;
            if (!build.HasTurbo)
            {
                // Aspirado com nitrometano, nitro ou peça billet não cabe em categoria oficial nenhuma.
                RaceCategory aspirated = front ? RaceCategory.DA : RaceCategory.TA;
                return PartsFit(build, aspirated, out _) ? aspirated : RaceCategory.Livre;
            }

            for (int level = 1; level <= 3; level++)
            {
                RaceCategory category = TurboCategory(level, front);
                if (PartsFit(build, category, out _)) return category;
            }

            return RaceCategory.Livre;
        }

        /// <summary>
        /// As peças, o pneu e o combustível cabem na regra da categoria? (Sem tração, turbo e peso, que
        /// <see cref="IsEligible"/> confere à parte.) Se não, <paramref name="reason"/> explica (pt-BR).
        /// </summary>
        public static bool PartsFit(CarBuild build, RaceCategory category, out string reason)
        {
            reason = null;
            if (category == RaceCategory.Livre) return true;

            if (!AllowsSlick(category) && build.TireType == TireType.Slick)
            {
                reason = IsTurboC(category)
                    ? "Slick é proibido na Turbo C: use pneu de rua ou semi-slick."
                    : "Slick é proibido na Turbo B: use pneu de rua, semi-slick ou drag radial (o slick vai para a Turbo A).";
                return false;
            }

            if (!AllowsDragRadial(category) && HasDragRadial(build))
            {
                reason = "Drag radial é proibido na Turbo C: use pneu de rua ou semi-slick (o drag radial vai para a Turbo B).";
                return false;
            }

            float maxWidth = MaxTireWidthMm(category);
            float width = TireWidthMm(build);
            if (maxWidth > 0f && width > maxWidth + 0.5f)
            {
                reason = "Pneu de " + Mathf.RoundToInt(width) + " mm é largo demais para a " +
                         (IsTurboC(category) ? "Turbo C" : "Turbo B") + ": vai até " + Mathf.RoundToInt(maxWidth) + " mm" +
                         (IsTurboC(category) ? " (o mais largo vai para a Turbo B)." : " (o mais largo vai para a Turbo A).");
                return false;
            }

            if (RequiresHPatternGearbox(category) && !HasHPatternGearbox(build))
            {
                reason = "A Turbo C só aceita câmbio em H: engate rápido, sequencial e automático vão para a Turbo B.";
                return false;
            }

            if (!AllowsSequentialGearbox(category) && HasSequentialGearbox(build))
            {
                reason = "Câmbio sequencial é proibido na Turbo B: ele vai para a Turbo A.";
                return false;
            }

            int maxTurbos = MaxTurbos(category);
            if (maxTurbos > 0 && TurboCount(build) > maxTurbos)
            {
                reason = "Uma turbina só nesta categoria: o biturbo vai para a Turbo A.";
                return false;
            }

            if (RequiresBushingTurbo(category) && build.HasTurbo && !HasBushingTurbo(build))
            {
                reason = "A Turbo C só aceita turbina de bucha (a de fábrica vale): a roletada vai para a Turbo B.";
                return false;
            }

            if (!IsFuelAllowed(category, build.fuel))
            {
                reason = "Nitrometano só é permitido na Turbo A e nas pistas No Prep.";
                return false;
            }

            if (!AllowsBillet(category) && build.HasBilletPart)
            {
                reason = "Peças billet só são permitidas na Turbo A e nas pistas No Prep.";
                return false;
            }

            if (!AllowsNitro(category) && build.HasNitro)
            {
                reason = "Nitro só é permitido na Turbo A e nas pistas No Prep: tire o kit.";
                return false;
            }

            return true;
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

            if (!PartsFit(build, category, out reason)) return false;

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
                    reason = "Pista oficial: escolha uma das categorias (DA, TA, DTC, TTC, DTB, TTB, DTA ou TTA).";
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
