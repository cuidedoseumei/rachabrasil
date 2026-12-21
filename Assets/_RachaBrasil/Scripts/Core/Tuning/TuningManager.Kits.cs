using System.Collections.Generic;
using System.Globalization;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Tuning
{
    /// <summary>Como está cada item do kit neste carro.</summary>
    public enum KitItemState
    {
        /// <summary>A peça do kit está montada.</summary>
        Installed = 0,
        /// <summary>Está montada outra peça do componente, igual ou melhor (nível igual ou maior).</summary>
        Better = 1,
        /// <summary>Falta, mas está guardada para este carro: montar é de graça.</summary>
        Stored = 2,
        /// <summary>Falta comprar.</summary>
        Missing = 3,
        /// <summary>Não serve neste carro (cardã na tração dianteira, automático na dianteira...): fora da conta.</summary>
        NotForThisCar = 4
    }

    /// <summary>Um item do kit visto do carro da oficina.</summary>
    public sealed class KitItemStatus
    {
        public PartSlot slot;
        /// <summary>A peça do kit (null se o catálogo não tem mais nenhuma das alternativas).</summary>
        public PartData part;
        /// <summary>A peça montada no componente agora (null se vazio).</summary>
        public PartData installed;
        public KitItemState state;
        /// <summary>Quanto custa montar (0 se já tem, se está guardada ou no modo livre).</summary>
        public int price;
        /// <summary>
        /// Por que não dá para montar agora (null se dá). Pode ser só a ordem: montando o resto do kit antes,
        /// às vezes passa a caber (o "comprar tudo" acha a ordem).
        /// </summary>
        public string blockedReason;

        public bool Has
        {
            get { return state == KitItemState.Installed || state == KitItemState.Better; }
        }

        public bool Pending
        {
            get { return state == KitItemState.Missing || state == KitItemState.Stored; }
        }
    }

    /// <summary>O kit visto do carro: o que já tem, o que falta e quanto custa o que falta.</summary>
    public sealed class KitStatus
    {
        public StageKit kit;
        public readonly List<KitItemStatus> items = new List<KitItemStatus>();
        /// <summary>Itens que servem neste carro.</summary>
        public int applicableCount;
        public int haveCount;
        public int missingCount;
        /// <summary>Soma do que falta comprar (as guardadas não entram).</summary>
        public int missingPrice;
        /// <summary>Dá para montar tudo o que falta, em alguma ordem, e o dinheiro dá?</summary>
        public bool canBuyAll;
        /// <summary>Por que não dá para comprar tudo (null se dá ou se já está completo).</summary>
        public string buyAllBlockedReason;

        public bool Complete
        {
            get { return missingCount == 0; }
        }
    }

    /// <summary>Nota de capacidade na linha da loja ("aguenta 45 kgfm", "sobra 30%", "a partir de 430 cv").</summary>
    public sealed class ShopNote
    {
        public string text;
        /// <summary>A peça fica abaixo do que o carro pede hoje (a tela pinta de laranja).</summary>
        public bool shortfall;
    }

    public sealed partial class TuningManager
    {
        private static readonly NumberFormatInfo PtBrNumbers = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = ".",
            NumberGroupSizes = new[] { 3 }
        };

        private readonly Dictionary<PartData, ShopNote> shopNotes = new Dictionary<PartData, ShopNote>();
        private int shopNotesAtChange = -1;
        private float fuelDemandCv = -1f;

        // =====================================================================
        //  KITS DE ESTÁGIO
        // =====================================================================

        /// <summary>Todos os kits, com o que este carro já tem.</summary>
        public List<KitStatus> GetKits()
        {
            var result = new List<KitStatus>();
            for (int i = 0; i < StageKits.All.Length; i++) result.Add(GetKitStatus(StageKits.All[i]));
            return result;
        }

        /// <summary>O kit visto deste carro: item a item, o que tem, o que falta e quanto custa.</summary>
        public KitStatus GetKitStatus(StageKit kit)
        {
            var status = new KitStatus { kit = kit };
            if (kit == null) return status;
            for (int i = 0; i < kit.items.Length; i++)
            {
                KitItemStatus item = ItemStatus(kit.items[i]);
                if (item == null) continue;
                status.items.Add(item);
                if (item.state == KitItemState.NotForThisCar) continue;
                status.applicableCount++;
                if (item.Has) status.haveCount++;
                else
                {
                    status.missingCount++;
                    status.missingPrice += item.price;
                }
            }

            if (status.Complete) return status;
            List<PartData> order = PlanKit(status, out string reason);
            if (order == null) status.buyAllBlockedReason = reason;
            else if (!IsSandbox && status.missingPrice > Money)
                status.buyAllBlockedReason = "Faltam " + EconomyRules.Money(status.missingPrice - Money) + ".";
            status.canBuyAll = status.buyAllBlockedReason == null;
            return status;
        }

        /// <summary>
        /// Compra e monta tudo o que falta do kit, na ordem em que as peças cabem juntas. Só gasta se der
        /// para montar tudo e o dinheiro der; senão não mexe no carro.
        /// </summary>
        public bool BuyKit(StageKit kit, out string reason)
        {
            KitStatus status = GetKitStatus(kit);
            if (kit == null || status.Complete)
            {
                reason = "O carro já tem o kit inteiro.";
                return false;
            }

            if (!status.canBuyAll)
            {
                reason = status.buyAllBlockedReason;
                return false;
            }

            List<PartData> order = PlanKit(status, out reason);
            if (order == null) return false;
            for (int i = 0; i < order.Count; i++)
            {
                if (!BuyOrInstall(order[i], out reason))
                {
                    reason = order[i].displayName + ": " + reason;
                    return false;
                }
            }

            reason = null;
            return true;
        }

        private KitItemStatus ItemStatus(KitItem item)
        {
            PartData part = null;
            PartData fallback = null;
            for (int i = 0; i < item.partIds.Length && part == null; i++)
            {
                List<PartData> found = database.GetPartOrLegacy(item.partIds[i]);
                for (int j = 0; j < found.Count && part == null; j++)
                {
                    if (fallback == null) fallback = found[j];
                    string ignored;
                    if (Build.CanInstall(found[j], out ignored)) part = found[j];
                }
            }

            if (part == null && fallback == null) return null; // o catálogo não tem mais a peça
            var status = new KitItemStatus { part = part ?? fallback };
            status.slot = status.part.slot;
            status.installed = Build.GetPart(status.slot);
            if (part == null)
            {
                status.state = KitItemState.NotForThisCar;
                Build.CanInstall(fallback, out status.blockedReason);
                return status;
            }

            PartData installed = status.installed;
            if (installed == part) status.state = KitItemState.Installed;
            else if (installed != null && (installed.BasePart.tier >= part.tier && installed.BasePart.tier > 0 ||
                                           item.anyCounts && (installed.tier > 0 || installed.isFactoryMatchedTurbo)))
                status.state = KitItemState.Better;
            else
            {
                PartOffer offer = GetOffer(part);
                status.state = offer.stored ? KitItemState.Stored : KitItemState.Missing;
                status.price = offer.price;
                string reason;
                if (!CanFit(part, out reason)) status.blockedReason = reason;
            }

            return status;
        }

        /// <summary>
        /// A ordem em que o que falta do kit cabe no carro (numa cópia: as peças do motor têm de caber juntas
        /// a cada troca, e às vezes uma só cabe depois da outra). Null se alguma não cabe em ordem nenhuma.
        /// </summary>
        private List<PartData> PlanKit(KitStatus status, out string reason)
        {
            reason = null;
            var pending = new List<PartData>();
            for (int i = 0; i < status.items.Count; i++)
                if (status.items[i].Pending) pending.Add(status.items[i].part);

            CarBuild copy = Build.Clone();
            var order = new List<PartData>();
            bool progress = true;
            while (pending.Count > 0 && progress)
            {
                progress = false;
                for (int i = 0; i < pending.Count; i++)
                {
                    string why;
                    if (!Fits(copy, pending[i], out why))
                    {
                        reason = pending[i].displayName + ": " + why;
                        continue;
                    }

                    copy.Install(pending[i]);
                    order.Add(pending[i]);
                    pending.RemoveAt(i);
                    i--;
                    progress = true;
                }
            }

            if (pending.Count > 0) return null;
            reason = null;
            return order;
        }

        // =====================================================================
        //  NOTAS DE CAPACIDADE DA LOJA
        // =====================================================================

        /// <summary>
        /// A nota de capacidade da peça neste carro: "aguenta X kgfm" no câmbio, embreagem, cardã e diferencial;
        /// "sobra X%" (ou "falta X%") nos bicos e na bomba, com o que o motor pede hoje; "a partir de X cv"
        /// nas turbinas. Null nas outras.
        /// </summary>
        public ShopNote GetShopNote(PartData part)
        {
            if (part == null) return null;
            if (shopNotesAtChange != changeCount)
            {
                shopNotes.Clear();
                fuelDemandCv = -1f;
                shopNotesAtChange = changeCount;
            }

            ShopNote note;
            if (shopNotes.TryGetValue(part, out note)) return note;
            note = MakeShopNote(part);
            shopNotes[part] = note;
            return note;
        }

        private ShopNote MakeShopNote(PartData part)
        {
            CarData car = Build.car;
            float engineTorque = Summary.dyno.peakTorqueKgfm;
            switch (part.slot)
            {
                case PartSlot.Cambio:
                case PartSlot.Diferencial:
                case PartSlot.Cardan:
                {
                    if (part.slot == PartSlot.Cardan && car.Drivetrain == DrivetrainType.FWD) return null;
                    float held = car.gearbox.torqueCapacityKgfm * Mathf.Max(0.01f, part.gearboxCapacityMult);
                    return new ShopNote { text = "aguenta " + Whole(held) + " kgfm", shortfall = held < engineTorque };
                }
                case PartSlot.Embreagem:
                {
                    float reference = car.engine.nominalTorqueKgfm;
                    if (part.clutchSlipper)
                    {
                        float held = (part.clutchCapacityX + part.clutchCounterweightX) * reference;
                        return new ShopNote { text = "aguenta até " + Whole(held) + " kgfm", shortfall = held < engineTorque };
                    }

                    float plain = part.clutchCapacityX * reference;
                    return new ShopNote { text = "aguenta " + Whole(plain) + " kgfm", shortfall = plain < engineTorque };
                }
                case PartSlot.Bicos:
                case PartSlot.Bomba:
                {
                    if (fuelDemandCv < 0f) fuelDemandCv = PartInsight.FuelDemandCv(Summary.spec);
                    if (fuelDemandCv <= 1f) return null;
                    CarBuild copy = Build.Clone();
                    if (!copy.Install(part)) return null;
                    float capacity = part.slot == PartSlot.Bicos
                        ? CarPhysicsCalculator.InjectorFlowCv(copy)
                        : CarPhysicsCalculator.FuelPumpCapacityCv(copy);
                    float spare = capacity / fuelDemandCv - 1f;
                    int pct = Mathf.RoundToInt(Mathf.Abs(spare) * 100f);
                    if (spare >= 0f) return new ShopNote { text = "sobra " + Whole(pct) + "%" };
                    return new ShopNote { text = "falta " + Whole(pct) + "%", shortfall = true };
                }
                case PartSlot.Turbina:
                {
                    if (part.isFactoryMatchedTurbo || part.turboFlowCapacityCv <= 0f) return null;
                    float from = TurboStartsAtCv(part);
                    return new ShopNote
                    {
                        text = from > 0f ? "a partir de " + Whole(from) + " cv" : "até " + Whole(part.turboFlowCapacityCv) + " cv"
                    };
                }
                default:
                    return null;
            }
        }

        /// <summary>
        /// A partir de que potência a turbina compensa: onde a vazão da turbina menor seguinte do catálogo acaba
        /// (abaixo disso a menor enche antes e rende o mesmo). 0 para a menor de todas.
        /// </summary>
        public float TurboStartsAtCv(PartData turbine)
        {
            float flow = turbine != null ? turbine.BasePart.turboFlowCapacityCv : 0f;
            float best = 0f;
            List<PartData> all = database.GetParts(PartSlot.Turbina);
            for (int i = 0; i < all.Count; i++)
            {
                float other = all[i].turboFlowCapacityCv;
                if (all[i].isFactoryMatchedTurbo || other <= 0f || other >= flow - 0.5f) continue;
                best = Mathf.Max(best, other);
            }

            return best;
        }

        private static string Whole(float value)
        {
            return Mathf.RoundToInt(value).ToString("N0", PtBrNumbers);
        }
    }
}
