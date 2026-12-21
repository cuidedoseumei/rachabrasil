using System;
using RachaBrasil.Data;
using UnityEngine;

namespace RachaBrasil.Garage
{
    /// <summary>Peça instalada em um carro, com seu estado de conservação.</summary>
    [Serializable]
    public sealed class InstalledPart
    {
        public PartData part;

        /// <summary>Durabilidade restante: 1 = nova, 0 = quebrada.</summary>
        [Range(0f, 1f)]
        public float condition = 1f;

        public InstalledPart Clone()
        {
            return new InstalledPart { part = part, condition = condition };
        }
    }

    /// <summary>
    /// Um carro do jogador (ou de um adversário): dados de fábrica + peças instaladas +
    /// acerto + combustível + desgaste. É a entrada principal do <c>CarPhysicsCalculator</c>.
    /// A persistência (Etapa 3) salva apenas IDs e números a partir desta classe.
    /// </summary>
    public sealed class CarBuild
    {
        /// <summary>Abaixo disto a peça está "no fim": perde rendimento e quebra fácil.</summary>
        public const float WornThreshold = 0.35f;

        public string instanceId = Guid.NewGuid().ToString("N");
        public CarData car;
        public FuelType fuel = FuelType.GasolinaPremium;
        public TuneSetup tune;

        /// <summary>Cor escolhida pelo jogador (id de <see cref="CarPaints"/>); vazio = cor de fábrica.</summary>
        public string paintId = "";

        /// <summary>Conta-giros de arrancada montado (id de <see cref="CarTachs"/>); vazio = painel de série.</summary>
        public string tachId = "";

        /// <summary>A cor com que o carro é desenhado: a escolhida ou a de fábrica do modelo.</summary>
        public Color PaintColor
        {
            get
            {
                PaintChoice paint = CarPaints.Find(paintId);
                return paint != null ? paint.color : car.paintColor;
            }
        }

        private readonly InstalledPart[] parts = new InstalledPart[GameEnumExtensions.PartSlotCount];

        public CarBuild(CarData car)
        {
            if (car == null) throw new ArgumentNullException("car");
            this.car = car;
            tune = TuneSetup.CreateDefault(car, null);
        }

        /// <summary>Cria o carro como sai da concessionária: tudo original, 100% de durabilidade.</summary>
        public static CarBuild CreateStock(CarData car, GameDatabase database)
        {
            var build = new CarBuild(car);
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                var slot = (PartSlot)i;
                PartData stock = database.GetStockPart(slot, car);
                if (stock != null)
                    build.parts[i] = new InstalledPart { part = stock, condition = 1f };
            }

            build.tune = TuneSetup.CreateDefault(car, build.GetPart(PartSlot.Pneus));
            TuningRules.ClampTune(build);
            return build;
        }

        // ------------------------------------------------------------------ consulta

        public InstalledPart GetInstalled(PartSlot slot)
        {
            return parts[(int)slot];
        }

        /// <summary>Peça do slot, ou null (só a turbina e o paraquedas podem estar vazios).</summary>
        public PartData GetPart(PartSlot slot)
        {
            InstalledPart installed = parts[(int)slot];
            return installed != null ? installed.part : null;
        }

        /// <summary>Durabilidade (0..1) da peça do slot. Slot vazio retorna 1.</summary>
        public float GetCondition(PartSlot slot)
        {
            InstalledPart installed = parts[(int)slot];
            return installed != null ? installed.condition : 1f;
        }

        public bool HasTurbo
        {
            get { return GetPart(PartSlot.Turbina) != null; }
        }

        public bool HasParachute
        {
            get { return GetPart(PartSlot.Paraquedas) != null; }
        }

        public TireType TireType
        {
            get
            {
                PartData tire = GetPart(PartSlot.Pneus);
                return tire != null ? tire.tireType : TireType.Rua;
            }
        }

        /// <summary>Câmbio automático montado (conversor de torque no lugar da embreagem)?</summary>
        public bool IsAutomatic
        {
            get
            {
                PartData gearbox = GetPart(PartSlot.Cambio);
                return gearbox != null && gearbox.isAutomatic && gearbox.automaticGearRatios != null &&
                       gearbox.automaticGearRatios.Length > 0;
            }
        }

        /// <summary>Relações de fábrica do câmbio montado: as do carro, ou as do automático.</summary>
        public float[] StockGearRatios
        {
            get { return IsAutomatic ? GetPart(PartSlot.Cambio).automaticGearRatios : car.gearbox.gearRatios; }
        }

        /// <summary>Número de marchas do câmbio montado.</summary>
        public int GearCount
        {
            get { return StockGearRatios.Length; }
        }

        /// <summary>
        /// Diferencial de partida do câmbio montado. No automático, o que deixa a última marcha com a mesma
        /// relação final da última do câmbio de fábrica (a mesma velocidade máxima).
        /// </summary>
        public float StockFinalDrive
        {
            get
            {
                if (!IsAutomatic) return car.gearbox.finalDrive;
                float[] stock = car.gearbox.gearRatios;
                float[] auto = StockGearRatios;
                float last = stock != null && stock.Length > 0 ? stock[stock.Length - 1] : 1f;
                float fd = car.gearbox.finalDrive * last / Mathf.Max(0.5f, auto[auto.Length - 1]);
                return Mathf.Clamp(Mathf.Round(fd * 100f) / 100f, TuningRules.FinalDriveMin, TuningRules.FinalDriveMax);
            }
        }

        /// <summary>Peso do carro sem piloto (kg): o de fábrica mais o que as peças põem e tiram.</summary>
        public float WeightKg
        {
            get
            {
                float weight = car.chassis.curbWeightKg;
                for (int i = 0; i < parts.Length; i++)
                {
                    PartData part = parts[i] != null ? parts[i].part : null;
                    if (part == null) continue;
                    weight += part.weightDeltaKg + part.curbWeightDeltaFraction * car.chassis.curbWeightKg;
                }

                return weight;
            }
        }

        /// <summary>Nível da gaiola (0 = nenhuma, 1 = santo antônio, 2 = 6 pontos, 3 = completa).</summary>
        public int CageLevel
        {
            get
            {
                PartData cage = GetPart(PartSlot.Gaiola);
                return cage != null ? cage.cageLevel : 0;
            }
        }

        /// <summary>Kit de nitro montado?</summary>
        public bool HasNitro
        {
            get
            {
                PartData nitro = GetPart(PartSlot.Nitro);
                return nitro != null && nitro.nitroShotCv > 0f;
            }
        }

        /// <summary>Tem alguma peça billet montada? (Só vale nas categorias Slick e no No Prep.)</summary>
        public bool HasBilletPart
        {
            get
            {
                for (int i = 0; i < parts.Length; i++)
                    if (parts[i] != null && parts[i].part != null && parts[i].part.isBillet) return true;
                return false;
            }
        }

        /// <summary>Algum componente essencial está quebrado (durabilidade zero)?</summary>
        public bool HasBrokenPart
        {
            get
            {
                for (int i = 0; i < parts.Length; i++)
                    if (parts[i] != null && parts[i].condition <= 0f) return true;
                return false;
            }
        }

        // ------------------------------------------------------------- modificação

        /// <summary>Verifica se a peça pode ser montada neste carro.</summary>
        public bool CanInstall(PartData part, out string reason)
        {
            reason = null;
            if (part == null)
            {
                reason = "Peça inválida.";
                return false;
            }

            if (part.slot == PartSlot.Turbina && part.isFactoryMatchedTurbo && !car.engine.factoryTurbo)
            {
                reason = "Este carro não saiu de fábrica com turbina.";
                return false;
            }

            if (part.slot == PartSlot.Pneus && !TireSizes.Fits(part, car, out reason)) return false;

            // Carburador × injeção (InductionRules).
            if (!InductionRules.OfferedFor(part, car))
            {
                reason = "Este carro saiu de fábrica com injeção: carburador não.";
                return false;
            }

            if (car.carbureted && InductionRules.NeedsInjection(part) &&
                !InductionRules.IsInjected(car, GetPart(PartSlot.Admissao)))
            {
                reason = "Carro carburado: monte antes a Conversão para Injeção (em Coletor e borboleta).";
                return false;
            }

            if (car.carbureted && part.slot == PartSlot.Admissao && !InductionRules.IsInjectionIntake(part) &&
                (InductionRules.NeedsInjection(GetPart(PartSlot.Bicos)) || InductionRules.NeedsInjection(GetPart(PartSlot.Modulo))))
            {
                reason = "Para voltar ao carburador, tire antes os bicos e a injeção programável.";
                return false;
            }

            DrivetrainType drivetrain = car.Drivetrain;
            if (part.slot == PartSlot.Cambio && part.isAutomatic && drivetrain != DrivetrainType.RWD)
            {
                reason = "Os automáticos da loja são de tração traseira (câmbio longitudinal).";
                return false;
            }

            if (part.slot == PartSlot.Cardan && part.tier > 0 && drivetrain == DrivetrainType.FWD)
            {
                reason = "Carro de tração dianteira não tem cardã.";
                return false;
            }

            if (part.slot == PartSlot.PneusDianteiros && part.tier > 0 && drivetrain != DrivetrainType.RWD)
            {
                reason = "Só na tração traseira: na dianteira e na integral os pneus da frente também tracionam.";
                return false;
            }

            if (part.slot == PartSlot.Alivio && part.IsSpecialOrder && part.curbWeightDeltaFraction >= 0f)
            {
                reason = "Escolha pelo menos um painel para aliviar.";
                return false;
            }

            if (part.slot == PartSlot.BarrasTracao && part.adjustableAntiSquat && drivetrain == DrivetrainType.FWD)
            {
                reason = "O four-link é do eixo traseiro de tração: na dianteira, só as barras de tração.";
                return false;
            }

            return true;
        }

        /// <summary>Instala uma peça (substitui a atual do mesmo slot) e reajusta o acerto.</summary>
        public bool Install(PartData part, float condition = 1f)
        {
            string reason;
            if (!CanInstall(part, out reason)) return false;

            bool hadTurbo = HasTurbo;
            bool wasAutomatic = IsAutomatic;
            int gearsBefore = GearCount;
            parts[(int)part.slot] = new InstalledPart { part = part, condition = Mathf.Clamp01(condition) };

            // Trocou entre manual e automático (ou o número de marchas): as relações e o diferencial voltam aos do câmbio novo.
            if (part.slot == PartSlot.Cambio && (wasAutomatic != IsAutomatic || gearsBefore != GearCount))
            {
                tune.gearRatios = (float[])StockGearRatios.Clone();
                tune.finalDrive = StockFinalDrive;
            }

            if (part.slot == PartSlot.Turbina && !hadTurbo && tune.boostBar <= 0f)
                tune.boostBar = part.isFactoryMatchedTurbo ? car.engine.factoryBoostBar : part.wastegateSpringBar;
            if (part.slot == PartSlot.Pneus)
                tune.tirePressurePsi = part.optimalPressurePsi;

            TuningRules.ClampTune(this);
            return true;
        }

        /// <summary>Remove a turbina (volta a ser aspirado).</summary>
        public void RemoveTurbo()
        {
            parts[(int)PartSlot.Turbina] = null;
            TuningRules.ClampTune(this);
        }

        /// <summary>Tira o paraquedas. Turbina e paraquedas são os únicos lugares que podem ficar vazios.</summary>
        public void RemoveParachute()
        {
            parts[(int)PartSlot.Paraquedas] = null;
        }

        public void SetCondition(PartSlot slot, float condition)
        {
            InstalledPart installed = parts[(int)slot];
            if (installed != null) installed.condition = Mathf.Clamp01(condition);
        }

        /// <summary>
        /// Aplica o desgaste de uma puxada. <paramref name="wearBySlot"/> é indexado por
        /// <see cref="PartSlot"/> (fração 0..1 perdida). Peça quebrada vai a zero.
        /// </summary>
        public void ApplyWear(float[] wearBySlot, FailureType failure)
        {
            if (wearBySlot != null)
            {
                for (int i = 0; i < parts.Length && i < wearBySlot.Length; i++)
                {
                    if (parts[i] == null) continue;
                    parts[i].condition = Mathf.Clamp01(parts[i].condition - wearBySlot[i]);
                }
            }

            if (failure != FailureType.None)
            {
                InstalledPart broken = parts[(int)failure.BrokenSlot()];
                if (broken != null) broken.condition = 0f;
            }
        }

        // ---------------------------------------------------------------- economia

        public int GetRepairCost(PartSlot slot)
        {
            InstalledPart installed = parts[(int)slot];
            return installed != null ? installed.part.GetRepairCost(car, installed.condition) : 0;
        }

        public int GetTotalRepairCost()
        {
            int total = 0;
            for (int i = 0; i < parts.Length; i++)
                total += GetRepairCost((PartSlot)i);
            return total;
        }

        public void Repair(PartSlot slot)
        {
            SetCondition(slot, 1f);
        }

        public void RepairAll()
        {
            for (int i = 0; i < parts.Length; i++)
                if (parts[i] != null) parts[i].condition = 1f;
        }

        /// <summary>Cópia independente, usada pela oficina para simular "e se eu trocar esta peça?".</summary>
        public CarBuild Clone()
        {
            var copy = new CarBuild(car)
            {
                instanceId = instanceId,
                fuel = fuel,
                tune = tune.Clone(),
                paintId = paintId,
                tachId = tachId
            };
            for (int i = 0; i < parts.Length; i++)
                copy.parts[i] = parts[i] != null ? parts[i].Clone() : null;
            return copy;
        }
    }
}
