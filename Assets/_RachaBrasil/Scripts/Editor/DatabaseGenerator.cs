using System.Collections.Generic;
using System.IO;
using System.Text;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using UnityEditor;
using UnityEngine;

namespace RachaBrasil.EditorTools
{
    /// <summary>
    /// Menu "Racha Brasil" do editor:
    ///   - Gerar Banco de Dados Inicial: grava o <see cref="StarterCatalog"/> como assets editáveis
    ///     (um .asset por carro/peça/pista + o GameDatabase em Resources).
    ///   - Validar Banco de Dados: confere IDs e se o dinamômetro bate com a ficha técnica.
    ///   - Relatório de Balanceamento: imprime no Console os tempos de todos os carros originais.
    /// </summary>
    public static class DatabaseGenerator
    {
        private const string RootFolder = "Assets/_RachaBrasil";
        private const string CarsFolder = RootFolder + "/Data/Cars";
        private const string PartsFolder = RootFolder + "/Data/Parts";
        private const string TracksFolder = RootFolder + "/Data/Tracks";
        private const string ResourcesFolder = RootFolder + "/Resources";
        private const string DatabasePath = ResourcesFolder + "/" + GameDatabase.ResourcesPath + ".asset";

        [MenuItem("Racha Brasil/Gerar Banco de Dados Inicial", priority = 0)]
        public static void Generate()
        {
            bool alreadyExists = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath) != null;
            if (alreadyExists && !EditorUtility.DisplayDialog("Racha Brasil",
                    "O banco de dados já existe. Gerar de novo SOBRESCREVE os valores dos carros, peças e " +
                    "pistas do catálogo inicial com os valores do código (StarterCatalog.cs).\n\n" +
                    "Assets criados por você com outros IDs não são alterados.",
                    "Sobrescrever", "Cancelar"))
                return;

            EnsureFolder(CarsFolder);
            EnsureFolder(PartsFolder);
            EnsureFolder(TracksFolder);
            EnsureFolder(ResourcesFolder);
            AssetDatabase.Refresh();

            var cars = new List<CarData>();
            foreach (CarData car in StarterCatalog.CreateCars())
                cars.Add(SaveAsset(car, CarsFolder + "/Car_" + car.id + ".asset"));

            var parts = new List<PartData>();
            foreach (PartData part in StarterCatalog.CreateParts())
                parts.Add(SaveAsset(part, PartsFolder + "/Part_" + part.id + ".asset"));

            var tracks = new List<TrackData>();
            foreach (TrackData track in StarterCatalog.CreateTracks())
                tracks.Add(SaveAsset(track, TracksFolder + "/Track_" + track.id + ".asset"));

            GameDatabase database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            if (database == null)
            {
                database = ScriptableObject.CreateInstance<GameDatabase>();
                AssetDatabase.CreateAsset(database, DatabasePath);
            }

            // Mantém no banco os assets extras que o time criou à mão (IDs fora do catálogo inicial).
            MergeKeepingCustom(database.cars, cars);
            MergeKeepingCustom(database.parts, parts);
            MergeKeepingCustom(database.tracks, tracks);
            database.RebuildIndex();

            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = database;

            Debug.Log("[Racha Brasil] Banco de dados gerado: " + database.cars.Count + " carros, " +
                      database.parts.Count + " peças, " + database.tracks.Count + " pistas em " + DatabasePath);
        }

        [MenuItem("Racha Brasil/Validar Banco de Dados", priority = 1)]
        public static void Validate()
        {
            GameDatabase database = GameDatabase.LoadOrCreateDefault();
            database.RebuildIndex();
            int problems = 0;

            var ids = new HashSet<string>();
            foreach (CarData car in database.cars) problems += CheckId(ids, car, car != null ? car.id : null);
            foreach (PartData part in database.parts) problems += CheckId(ids, part, part != null ? part.id : null);
            foreach (TrackData track in database.tracks) problems += CheckId(ids, track, track != null ? track.id : null);

            foreach (CarData car in database.cars)
            {
                if (car == null) continue;
                CarBuild build = CarBuild.CreateStock(car, database);
                DynoResult dyno = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(build, null));
                float powerError = Mathf.Abs(dyno.peakPowerCv - car.engine.nominalPowerCv) / Mathf.Max(car.engine.nominalPowerCv, 1f);
                float torqueError = Mathf.Abs(dyno.peakTorqueKgfm - car.engine.nominalTorqueKgfm) / Mathf.Max(car.engine.nominalTorqueKgfm, 1f);
                if (powerError > 0.03f || torqueError > 0.03f)
                {
                    problems++;
                    Debug.LogWarning("[Racha Brasil] " + car.displayName + ": dinamômetro dá " +
                                     dyno.peakPowerCv.ToString("F0") + " cv / " + dyno.peakTorqueKgfm.ToString("F1") +
                                     " kgfm, mas a ficha diz " + car.engine.nominalPowerCv.ToString("F0") + " cv / " +
                                     car.engine.nominalTorqueKgfm.ToString("F1") + " kgfm.", car);
                }
            }

            if (problems == 0)
                Debug.Log("[Racha Brasil] Banco de dados OK: " + database.cars.Count + " carros, " +
                          database.parts.Count + " peças, " + database.tracks.Count + " pistas.");
            else
                Debug.LogWarning("[Racha Brasil] Validação encontrou " + problems + " problema(s). Veja os avisos acima.");
        }

        [MenuItem("Racha Brasil/Relatório de Balanceamento (Console)", priority = 2)]
        public static void BalanceReport()
        {
            GameDatabase database = GameDatabase.LoadOrCreateDefault();
            var report = new StringBuilder();
            report.AppendLine("[Racha Brasil] Carros originais, pista de referência (nível do mar, aderência média):");
            report.AppendLine("carro | cv | kgfm | 60 pés | 201 m | 402 m | km/h | categoria");

            foreach (CarData car in database.cars)
            {
                if (car == null) continue;
                CarBuild build = CarBuild.CreateStock(car, database);
                VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, null);
                RunResult run = CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M402, DriverProfile.Ideal(), RunOptions.Prediction());
                report.Append(car.displayName).Append(" | ")
                    .Append(spec.dynoPeakPowerCv.ToString("F0")).Append(" | ")
                    .Append(spec.dynoPeakTorqueKgfm.ToString("F1")).Append(" | ")
                    .Append(run.time60ft.ToString("F2")).Append(" | ")
                    .Append(run.time201.ToString("F2")).Append(" | ")
                    .Append(run.elapsedTime.ToString("F2")).Append(" | ")
                    .Append(run.trapSpeedKmh.ToString("F0")).Append(" | ")
                    .AppendLine(CategoryRules.Classify(build).ToString());
            }

            Debug.Log(report.ToString());
        }

        // ------------------------------------------------------------------ apoio

        /// <summary>
        /// Cria o asset ou, se já existir, copia os valores por cima mantendo o mesmo arquivo/GUID
        /// (assim nenhuma referência em cenas ou no banco se perde ao gerar de novo).
        /// </summary>
        private static T SaveAsset<T>(T source, string path) where T : ScriptableObject
        {
            source.name = Path.GetFileNameWithoutExtension(path);
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(source, path);
                return source;
            }

            EditorUtility.CopySerialized(source, existing);
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(source);
            return existing;
        }

        private static void MergeKeepingCustom<T>(List<T> target, List<T> generated) where T : ScriptableObject
        {
            var merged = new List<T>(generated);
            foreach (T item in target)
                if (item != null && !merged.Contains(item)) merged.Add(item);
            target.Clear();
            target.AddRange(merged);
        }

        private static int CheckId(HashSet<string> ids, Object asset, string id)
        {
            if (asset == null)
            {
                Debug.LogWarning("[Racha Brasil] Há uma referência vazia nas listas do GameDatabase.");
                return 1;
            }

            if (string.IsNullOrEmpty(id))
            {
                Debug.LogWarning("[Racha Brasil] Asset sem ID: " + asset.name, asset);
                return 1;
            }

            if (!ids.Add(id))
            {
                Debug.LogWarning("[Racha Brasil] ID duplicado: " + id, asset);
                return 1;
            }

            return 0;
        }

        private static void EnsureFolder(string assetFolder)
        {
            if (!Directory.Exists(assetFolder)) Directory.CreateDirectory(assetFolder);
        }
    }
}
