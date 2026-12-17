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

            return true;
        }

        /// <summary>Instala uma peça (substitui a atual do mesmo slot) e reajusta o acerto.</summary>
        public bool Install(PartData part, float condition = 1f)
        {
            string reason;
            if (!CanInstall(part, out reason)) return false;

            bool hadTurbo = HasTurbo;
            parts[(int)part.slot] = new InstalledPart { part = part, condition = Mathf.Clamp01(condition) };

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
