using System.Collections.Generic;
using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>
    /// Registro central de carros, peças e pistas. Um único asset (em Resources) referencia
    /// todos os ScriptableObjects; o save guarda apenas os IDs e resolve por aqui.
    /// Gerado pelo menu "Racha Brasil > Gerar Banco de Dados Inicial".
    /// </summary>
    [CreateAssetMenu(fileName = "GameDatabase", menuName = "Racha Brasil/Banco de Dados", order = 10)]
    public sealed class GameDatabase : ScriptableObject
    {
        public const string ResourcesPath = "GameDatabase";

        public List<CarData> cars = new List<CarData>();
        public List<PartData> parts = new List<PartData>();
        public List<TrackData> tracks = new List<TrackData>();

        private Dictionary<string, CarData> carsById;
        private Dictionary<string, PartData> partsById;
        private Dictionary<string, PartData> specialOrdersById;
        private Dictionary<string, PartData> tireSizesById;
        private Dictionary<string, TrackData> tracksById;
        private List<CarData> availableCars;

        /// <summary>Carrega o banco salvo em Resources; se não existir, monta o catálogo inicial em memória.</summary>
        public static GameDatabase LoadOrCreateDefault()
        {
            GameDatabase database = Resources.Load<GameDatabase>(ResourcesPath);
            return database != null ? database : StarterCatalog.CreateDatabase();
        }

        public CarData GetCar(string id)
        {
            EnsureIndex();
            CarData car;
            return id != null && carsById.TryGetValue(id, out car) ? car : null;
        }

        /// <summary>
        /// Carros que aparecem no jogo (concessionária, escolha de carro, adversários): todos menos
        /// os bloqueados. <see cref="cars"/> continua com o catálogo inteiro, para o save achar um
        /// carro bloqueado que o jogador já tinha.
        /// </summary>
        public List<CarData> AvailableCars
        {
            get
            {
                EnsureIndex();
                return availableCars;
            }
        }

        public static bool IsAvailable(CarData car)
        {
            return car != null && !car.locked;
        }

        /// <summary>O carro do ID, se liberado; senão (ou se não existir) o primeiro carro liberado.</summary>
        public CarData GetAvailableCar(string id)
        {
            CarData car = GetCar(id);
            if (IsAvailable(car)) return car;
            List<CarData> available = AvailableCars;
            return available.Count > 0 ? available[0] : car;
        }

        /// <summary>
        /// Carro que um adversário usa no lugar de um bloqueado: o liberado de mesma tração (para
        /// a categoria da prova continuar valendo) com o preço mais perto, que é o que mais se
        /// aproxima do nível do carro original. Carro liberado volta como ele mesmo.
        /// </summary>
        public CarData GetStandInCar(string id)
        {
            CarData car = GetCar(id);
            if (car == null || IsAvailable(car)) return car;

            CarData best = null;
            bool bestSameDrive = false;
            float bestGap = float.MaxValue;
            List<CarData> available = AvailableCars;
            for (int i = 0; i < available.Count; i++)
            {
                CarData candidate = available[i];
                bool sameDrive = candidate.Drivetrain == car.Drivetrain;
                float gap = (float)System.Math.Abs(System.Math.Log(System.Math.Max(1, candidate.priceBRL)) -
                                                   System.Math.Log(System.Math.Max(1, car.priceBRL)));
                if (best == null || (sameDrive && !bestSameDrive) || (sameDrive == bestSameDrive && gap < bestGap))
                {
                    best = candidate;
                    bestSameDrive = sameDrive;
                    bestGap = gap;
                }
            }

            return best ?? car;
        }

        /// <summary>
        /// A peça do ID. Peças sob medida ("virabrequim_billet~so:stroke=6") são refeitas a partir da base e das
        /// medidas do ID, e o mesmo ID devolve sempre a mesma instância.
        /// </summary>
        public PartData GetPart(string id)
        {
            EnsureIndex();
            PartData part;
            if (id == null) return null;
            if (partsById.TryGetValue(id, out part)) return part;
            return GetSpecialOrderById(id) ?? GetTireSizeById(id);
        }

        /// <summary>O pneu do catálogo nesta largura (sempre a mesma instância); null se o pneu não tem escolha de largura.</summary>
        public PartData GetTireSize(PartData basePart, float widthMm)
        {
            if (!TireSizes.Allows(basePart)) return null;
            return GetTireSizeById(TireSizes.MakeId(basePart, widthMm));
        }

        // As peças criadas na hora (pneu de outra largura, encomenda sob medida) ficam guardadas por ID.
        // Uma conta em segundo plano também pode pedir uma: a consulta é protegida e a criação (um objeto
        // do Unity) acontece sempre na thread principal.
        private readonly object madeSync = new object();

        private PartData GetTireSizeById(string id)
        {
            PartData part;
            lock (madeSync)
            {
                if (tireSizesById == null) tireSizesById = new Dictionary<string, PartData>();
                if (tireSizesById.TryGetValue(id, out part)) return part;
            }

            string baseId;
            float width;
            if (!TireSizes.TryParseId(id, out baseId, out width)) return null;
            PartData basePart;
            if (!partsById.TryGetValue(baseId, out basePart)) return null;
            return Work.MainThread.Run(() =>
            {
                lock (madeSync)
                {
                    PartData made;
                    if (tireSizesById.TryGetValue(id, out made)) return made;
                    made = TireSizes.Create(basePart, width);
                    if (made == null) return null;

                    PartData existing;
                    if (tireSizesById.TryGetValue(made.id, out existing)) made = existing;
                    else tireSizesById[made.id] = made;
                    tireSizesById[id] = made;
                    return made;
                }
            });
        }

        /// <summary>A peça base da encomenda desta categoria no material (a última do catálogo); null se não tem.</summary>
        public PartData GetSpecialOrderBase(PartSlot slot, bool billet)
        {
            string id = SpecialOrders.BaseId(slot, billet);
            return id != null ? GetPart(id) : null;
        }

        /// <summary>A peça sob medida desta categoria, no material e nas medidas pedidas (sempre a mesma instância).</summary>
        public PartData GetSpecialOrder(PartSlot slot, bool billet, float[] values)
        {
            PartData basePart = GetSpecialOrderBase(slot, billet);
            if (basePart == null) return null;
            return GetSpecialOrderById(SpecialOrders.MakeId(basePart, values));
        }

        private PartData GetSpecialOrderById(string id)
        {
            EnsureIndex();
            PartData part;
            lock (madeSync)
            {
                if (specialOrdersById == null) specialOrdersById = new Dictionary<string, PartData>();
                if (specialOrdersById.TryGetValue(id, out part)) return part;
            }

            string baseId;
            Dictionary<string, float> values;
            float a, b;
            bool legacy;
            if (!SpecialOrders.TryParseId(id, out baseId, out values, out a, out b, out legacy)) return null;
            PartData basePart;
            if (!partsById.TryGetValue(baseId, out basePart)) return null;
            return Work.MainThread.Run(() =>
            {
                lock (madeSync)
                {
                    PartData made;
                    if (specialOrdersById.TryGetValue(id, out made)) return made;
                    made = legacy
                        ? SpecialOrders.CreateLegacy(basePart, a, b)
                        : SpecialOrders.Create(basePart, SpecialOrders.ValuesFrom(basePart.slot, values));
                    if (made == null) return null;

                    // O ID normalizado (medidas encaixadas no passo) e o pedido apontam para a mesma peça.
                    PartData existing;
                    if (specialOrdersById.TryGetValue(made.id, out existing)) made = existing;
                    else specialOrdersById[made.id] = made;
                    specialOrdersById[id] = made;
                    return made;
                }
            });
        }

        public TrackData GetTrack(string id)
        {
            EnsureIndex();
            TrackData track;
            return id != null && tracksById.TryGetValue(id, out track) ? track : null;
        }

        /// <summary>Peças de um slot, da original à mais preparada.</summary>
        public List<PartData> GetParts(PartSlot slot)
        {
            var result = new List<PartData>();
            for (int i = 0; i < parts.Count; i++)
                if (parts[i] != null && parts[i].slot == slot) result.Add(parts[i]);
            result.Sort((a, b) => a.tier.CompareTo(b.tier));
            return result;
        }

        /// <summary>
        /// Peça original de fábrica do slot para o carro. Turbina: só carros turbo de fábrica
        /// têm (os demais retornam null = aspirado).
        /// </summary>
        public PartData GetStockPart(PartSlot slot, CarData car)
        {
            for (int i = 0; i < parts.Count; i++)
            {
                PartData part = parts[i];
                if (part == null || part.slot != slot || part.tier != 0) continue;
                if (slot == PartSlot.Turbina)
                {
                    if (car.engine.factoryTurbo && part.isFactoryMatchedTurbo) return part;
                    continue;
                }

                return part;
            }

            return null;
        }

        /// <summary>
        /// A peça do ID ou, se for um ID antigo (de antes da divisão por componente), as peças que a
        /// substituem (<see cref="StarterCatalog.LegacyParts"/>). Lista vazia se não existe.
        /// </summary>
        public List<PartData> GetPartOrLegacy(string id)
        {
            return GetPartOrLegacy(id, null);
        }

        /// <summary>
        /// Como <see cref="GetPartOrLegacy(string)"/>, e o pneu antigo que saiu (<see cref="StarterCatalog.LegacyTires"/>)
        /// vira o que ficou no lugar na largura equivalente neste carro (<paramref name="car"/> nulo: na medida do ID,
        /// ou o pneu do catálogo).
        /// </summary>
        public List<PartData> GetPartOrLegacy(string id, CarData car)
        {
            var result = new List<PartData>();
            PartData part = GetPart(id);
            if (part != null)
            {
                result.Add(part);
                return result;
            }

            PartData tire = GetLegacyTire(id, car);
            if (tire != null)
            {
                result.Add(tire);
                return result;
            }

            string[] replacements;
            if (id != null && StarterCatalog.LegacyParts.TryGetValue(id, out replacements))
            {
                for (int i = 0; i < replacements.Length; i++)
                {
                    PartData replacement = GetPart(replacements[i]);
                    if (replacement != null) result.Add(replacement);
                }
            }

            return result;
        }

        /// <summary>
        /// O pneu que substitui um pneu que saiu da loja ("pneu_radial_largo", "pneu_slick_estreito~w:235"): o
        /// composto que ficou, na medida do ID ou, sem ela, na largura em que o antigo vinha neste carro. Null se o
        /// ID não é de um pneu antigo.
        /// </summary>
        public PartData GetLegacyTire(string id, CarData car)
        {
            if (string.IsNullOrEmpty(id)) return null;
            string baseId;
            float width;
            if (!TireSizes.TryParseId(id, out baseId, out width))
            {
                baseId = id;
                width = 0f;
            }

            KeyValuePair<string, float> legacy;
            if (!StarterCatalog.LegacyTires.TryGetValue(baseId, out legacy)) return null;
            PartData now = GetPart(legacy.Key);
            if (now == null) return null;
            if (width <= 0f) width = TireSizes.WidthAtFraction(car, now, legacy.Value);
            if (width <= 0f) return now;
            return GetTireSize(now, width) ?? now;
        }

        /// <summary>Reconstrói os índices por ID (chame após alterar as listas em runtime).</summary>
        public void RebuildIndex()
        {
            // Monta tudo à parte e só então troca: quem estiver consultando (as contas em segundo plano
            // consultam) nunca vê um índice pela metade. carsById é o último porque é por ele que
            // EnsureIndex sabe que o índice existe.
            var newCars = new Dictionary<string, CarData>();
            var newParts = new Dictionary<string, PartData>();
            var newTracks = new Dictionary<string, TrackData>();
            var newAvailable = new List<CarData>();

            for (int i = 0; i < cars.Count; i++)
            {
                if (cars[i] == null) continue;
                newCars[cars[i].id] = cars[i];
                if (IsAvailable(cars[i])) newAvailable.Add(cars[i]);
            }
            for (int i = 0; i < parts.Count; i++)
                if (parts[i] != null) newParts[parts[i].id] = parts[i];
            for (int i = 0; i < tracks.Count; i++)
                if (tracks[i] != null) newTracks[tracks[i].id] = tracks[i];

            lock (madeSync)
            {
                partsById = newParts;
                tracksById = newTracks;
                availableCars = newAvailable;
                System.Threading.Thread.MemoryBarrier();
                carsById = newCars;
            }
        }

        private void EnsureIndex()
        {
            if (carsById == null || carsById.Count != cars.Count ||
                partsById.Count != parts.Count || tracksById.Count != tracks.Count)
                RebuildIndex();
        }
    }
}
