using System.Collections.Generic;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Save
{
    /// <summary>
    /// Converte os objetos do jogo (que apontam para ScriptableObjects) para o formato do save
    /// (só IDs e números) e de volta. Ler um save nunca falha por causa de um ID que deixou de
    /// existir: o carro some da garagem e a peça volta para a original, e isso é anotado em
    /// <c>warnings</c>.
    /// </summary>
    public static class SaveMapper
    {
        // ------------------------------------------------------------------ carro

        public static SavedCar ToSaved(CarBuild build)
        {
            var saved = new SavedCar
            {
                instanceId = build.instanceId,
                carId = build.car.id,
                fuel = (int)build.fuel,
                boostBar = build.tune.boostBar,
                revLimitRpm = build.tune.revLimitRpm,
                twoStepRpm = build.tune.twoStepRpm,
                launchBoostBar = build.tune.launchBoostBar,
                launchBoostRampSec = build.tune.launchBoostRampSec,
                clutchBasePct = build.tune.clutchBasePct,
                clutchCounterweightG = build.tune.clutchCounterweightG,
                ignitionTimingDeg = build.tune.ignitionTimingDeg,
                gearRatios = build.tune.gearRatios != null ? (float[])build.tune.gearRatios.Clone() : null,
                finalDrive = build.tune.finalDrive,
                tirePressurePsi = build.tune.tirePressurePsi,
                ecu = build.tune.ecu != null ? build.tune.ecu.Clone() : null,
                paintId = build.paintId ?? "",
                tachId = build.tachId ?? "",
                chassisTune = true,
                nitroShotPct = build.tune.nitroShotPct,
                nitroDelaySec = build.tune.nitroDelaySec,
                antiSquatPct = build.tune.antiSquatPct,
                damperFront = build.tune.damperFront,
                damperRear = build.tune.damperRear
            };

            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                InstalledPart installed = build.GetInstalled((PartSlot)i);
                if (installed == null) continue;
                saved.parts.Add(new SavedPart { slot = i, partId = installed.part.id, condition = installed.condition });
            }

            return saved;
        }

        /// <summary>Remonta o carro a partir do save. Retorna null se o modelo não existe mais.</summary>
        public static CarBuild ToBuild(SavedCar saved, GameDatabase database, List<string> warnings = null)
        {
            if (saved == null) return null;
            CarData car = database.GetCar(saved.carId);
            if (car == null)
            {
                Warn(warnings, "Carro desconhecido no save: " + saved.carId);
                return null;
            }

            CarBuild build = CarBuild.CreateStock(car, database);
            if (!string.IsNullOrEmpty(saved.instanceId)) build.instanceId = saved.instanceId;
            build.paintId = CarPaints.Find(saved.paintId) != null ? saved.paintId : "";
            build.tachId = CarTachs.Find(saved.tachId) != null ? saved.tachId : "";

            bool hasTurbo = false;
            bool hasParachute = false;
            if (saved.parts != null)
            {
                for (int i = 0; i < saved.parts.Count; i++)
                {
                    // O ID diz o componente (o número do slot mudou quando as peças foram divididas).
                    // Peça antiga ("miolo_forjado"...) vira as peças por componente que a substituem.
                    SavedPart savedPart = saved.parts[i];
                    List<PartData> found = database.GetPartOrLegacy(savedPart.partId);
                    if (found.Count == 0)
                    {
                        Warn(warnings, "Peça desconhecida no save (" + savedPart.partId + "): voltou para a original.");
                        continue;
                    }

                    for (int j = 0; j < found.Count; j++)
                    {
                        PartData part = found[j];
                        // Cárter e bomba de óleo antigos caem no mesmo componente: fica o melhor dos dois.
                        PartData current = build.GetPart(part.slot);
                        if (part.slot == PartSlot.Carter && current != null && current.tier > part.tier) continue;
                        if (part.slot == PartSlot.Turbina) hasTurbo = true;
                        if (part.slot == PartSlot.Paraquedas) hasParachute = true;
                        build.Install(part, savedPart.condition);
                    }
                }
            }

            // Carro turbo de fábrica que o jogador deixou aspirado.
            if (!hasTurbo && build.HasTurbo) build.RemoveTurbo();
            if (!hasParachute && build.HasParachute) build.RemoveParachute();

            build.fuel = System.Enum.IsDefined(typeof(FuelType), saved.fuel) ? (FuelType)saved.fuel : FuelType.GasolinaPremium;
            TuneSetup tune = build.tune;
            tune.boostBar = saved.boostBar;
            if (saved.revLimitRpm > 0f) tune.revLimitRpm = saved.revLimitRpm;
            if (saved.twoStepRpm > 0f) tune.twoStepRpm = saved.twoStepRpm;
            tune.launchBoostBar = saved.launchBoostBar;
            tune.launchBoostRampSec = saved.launchBoostRampSec;
            if (saved.clutchBasePct > 0f)
            {
                tune.clutchBasePct = saved.clutchBasePct;
                tune.clutchCounterweightG = saved.clutchCounterweightG;
            }
            tune.ignitionTimingDeg = saved.ignitionTimingDeg;
            if (saved.gearRatios != null && saved.gearRatios.Length == build.GearCount)
                tune.gearRatios = (float[])saved.gearRatios.Clone();
            if (saved.finalDrive > 0f) tune.finalDrive = saved.finalDrive;
            if (saved.tirePressurePsi > 0f) tune.tirePressurePsi = saved.tirePressurePsi;
            if (saved.ecu != null && saved.ecu.generated) tune.ecu = saved.ecu.Clone();
            if (saved.chassisTune)
            {
                tune.nitroShotPct = saved.nitroShotPct;
                tune.nitroDelaySec = saved.nitroDelaySec;
                tune.antiSquatPct = saved.antiSquatPct;
                tune.damperFront = saved.damperFront;
                tune.damperRear = saved.damperRear;
            }
            TuningRules.ClampTune(build);
            return build;
        }

        // --------------------------------------------------------------- carreira

        public static SavedCareer ToSaved(PlayerProfile profile)
        {
            var saved = new SavedCareer();
            if (profile == null) return saved;

            saved.started = true;
            saved.playerName = profile.playerName;
            saved.money = profile.money;
            saved.catalogVersion = StarterCatalog.CatalogVersion;
            saved.activeCarInstanceId = profile.activeCarInstanceId;
            saved.stats = profile.stats;
            saved.helpCount = profile.helpCount;
            saved.oddJobs = profile.oddJobs;
            saved.usedLotBatch = profile.usedLotBatch;
            saved.practiceTrackId = profile.practiceTrackId;
            saved.practiceDistance = profile.practiceDistance;
            saved.usedLotSold.AddRange(profile.usedLotSold);
            saved.events.AddRange(profile.events);
            saved.bestTimes.AddRange(profile.bestTimes);
            for (int i = 0; i < profile.garage.Count; i++)
                saved.cars.Add(ToSaved(profile.garage[i]));
            for (int i = 0; i < profile.storedParts.Count; i++)
            {
                StoredPart stored = profile.storedParts[i];
                saved.storedParts.Add(new SavedStoredPart
                {
                    carInstanceId = stored.carInstanceId,
                    partId = stored.part.id,
                    condition = stored.condition
                });
            }

            return saved;
        }

        /// <summary>Remonta a carreira. Retorna null se o save não tem carreira começada.</summary>
        public static PlayerProfile ToProfile(SavedCareer saved, GameDatabase database, List<string> warnings = null)
        {
            if (saved == null || !saved.started) return null;

            var profile = new PlayerProfile
            {
                playerName = string.IsNullOrEmpty(saved.playerName) ? "Piloto" : saved.playerName,
                money = saved.money < 0 ? 0 : saved.money,
                activeCarInstanceId = saved.activeCarInstanceId,
                stats = saved.stats ?? new CareerStats(),
                helpCount = saved.helpCount,
                oddJobs = saved.oddJobs,
                usedLotBatch = saved.usedLotBatch,
                practiceTrackId = saved.practiceTrackId,
                practiceDistance = saved.practiceDistance
            };
            if (saved.usedLotSold != null) profile.usedLotSold.AddRange(saved.usedLotSold);

            if (saved.cars != null)
            {
                for (int i = 0; i < saved.cars.Count; i++)
                {
                    CarBuild build = ToBuild(saved.cars[i], database, warnings);
                    if (build != null) profile.garage.Add(build);
                }
            }

            if (saved.storedParts != null)
            {
                for (int i = 0; i < saved.storedParts.Count; i++)
                {
                    SavedStoredPart stored = saved.storedParts[i];
                    if (profile.FindCar(stored.carInstanceId) == null) continue;
                    List<PartData> found = database.GetPartOrLegacy(stored.partId);
                    for (int j = 0; j < found.Count; j++)
                    {
                        // Peça antiga guardada: só as que não são originais (a original já vem com o carro).
                        if (found.Count > 1 && found[j].basePriceBRL <= 0) continue;
                        profile.Store(stored.carInstanceId, found[j], stored.condition);
                    }
                }
            }

            if (saved.catalogVersion < StarterCatalog.CatalogVersion)
            {
                int refund = CatalogRefund(saved, profile, database);
                if (refund > 0)
                {
                    profile.money += refund;
                    Warn(warnings, "Revisão das peças: algumas saíram ou ficaram mais baratas. Você recebeu R$ " + refund + " de volta.");
                }
            }

            if (saved.events != null)
            {
                for (int i = 0; i < saved.events.Count; i++)
                    if (saved.events[i] != null && !string.IsNullOrEmpty(saved.events[i].eventId))
                        profile.events.Add(saved.events[i]);
            }

            if (saved.bestTimes != null)
            {
                for (int i = 0; i < saved.bestTimes.Count; i++)
                    if (saved.bestTimes[i] != null && database.GetTrack(saved.bestTimes[i].trackId) != null)
                        profile.bestTimes.Add(saved.bestTimes[i]);
            }

            if (profile.ActiveCar != null) profile.activeCarInstanceId = profile.ActiveCar.instanceId;
            return profile;
        }

        /// <summary>
        /// Reembolso das peças revistas (<see cref="StarterCatalog.RevisedPrices"/>): por componente de cada carro,
        /// o que as peças montadas valiam na lista antiga menos o que vale hoje a que ficou no lugar; nas
        /// guardadas, peça a peça. Nunca cobra: onde a peça nova vale mais, fica por isso mesmo.
        /// </summary>
        public static int CatalogRefund(SavedCareer saved, PlayerProfile profile, GameDatabase database)
        {
            int total = 0;
            if (saved.cars != null)
            {
                for (int i = 0; i < saved.cars.Count; i++)
                {
                    SavedCar savedCar = saved.cars[i];
                    CarBuild build = savedCar != null ? profile.FindCar(savedCar.instanceId) : null;
                    if (build == null || savedCar.parts == null) continue;
                    float mult = build.car.partsCostMultiplier;
                    // Por componente: o que as peças antigas dele valiam contra o que vale a que ficou.
                    var before = new Dictionary<PartSlot, int>();
                    for (int k = 0; k < savedCar.parts.Count; k++)
                    {
                        int old;
                        string id = savedCar.parts[k].partId;
                        if (id == null || !StarterCatalog.RevisedPrices.TryGetValue(id, out old)) continue;
                        List<PartData> now = database.GetPartOrLegacy(id);
                        if (now.Count == 0) continue;
                        int sum;
                        before.TryGetValue(now[0].slot, out sum);
                        before[now[0].slot] = sum + Mathf.RoundToInt(old * mult / 10f) * 10;
                    }

                    foreach (KeyValuePair<PartSlot, int> entry in before)
                    {
                        PartData part = build.GetPart(entry.Key);
                        total += Mathf.Max(0, entry.Value - (part != null ? part.GetPrice(build.car) : 0));
                    }
                }
            }

            if (saved.storedParts != null)
            {
                for (int i = 0; i < saved.storedParts.Count; i++)
                {
                    int old;
                    SavedStoredPart stored = saved.storedParts[i];
                    CarBuild build = stored != null ? profile.FindCar(stored.carInstanceId) : null;
                    if (build == null || stored.partId == null || !StarterCatalog.RevisedPrices.TryGetValue(stored.partId, out old)) continue;
                    int after = 0;
                    List<PartData> now = database.GetPartOrLegacy(stored.partId);
                    for (int j = 0; j < now.Count; j++) after += now[j].GetPrice(build.car);
                    total += Mathf.Max(0, Mathf.RoundToInt(old * build.car.partsCostMultiplier / 10f) * 10 - after);
                }
            }

            return total;
        }

        private static void Warn(List<string> warnings, string message)
        {
            if (warnings != null) warnings.Add(message);
        }
    }
}
