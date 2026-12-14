using RachaBrasil.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RachaBrasil.EditorTools
{
    /// <summary>
    /// Cria as cenas do projeto. As duas são uma cena vazia com um único objeto, que monta todo o
    /// resto por código quando o jogo roda:
    ///
    ///   Jogo.unity ......... <see cref="GameApp"/>: o jogo completo (menus, carreira, oficina, corrida)
    ///   CorridaDemo.unity .. <see cref="RaceDemoBootstrap"/>: só a corrida, com atalhos de teclado
    /// </summary>
    public static class RaceSceneBuilder
    {
        private const string ScenesFolder = "Assets/_RachaBrasil/Scenes";
        private const string ScenePath = ScenesFolder + "/CorridaDemo.unity";
        private const string GameScenePath = ScenesFolder + "/Jogo.unity";

        [MenuItem("Racha Brasil/Criar Cena do Jogo", priority = 10)]
        public static void CreateGameScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            if (!AssetDatabase.IsValidFolder(ScenesFolder))
                AssetDatabase.CreateFolder("Assets/_RachaBrasil", "Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Racha Brasil");
            root.AddComponent<GameApp>();

            EditorSceneManager.SaveScene(scene, GameScenePath);
            AssetDatabase.Refresh();
            Selection.activeGameObject = root;
            PutFirstInBuild(GameScenePath);

            Debug.Log("[Racha Brasil] Cena do jogo criada em " + GameScenePath + " e colocada como primeira cena do build. " +
                      "Aperte Play: o jogo abre no menu principal.");
        }

        /// <summary>Deixa a cena como a primeira de File > Build Settings (é a que abre no aparelho).</summary>
        private static void PutFirstInBuild(string path)
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s.path == path);
            scenes.Insert(0, new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        [MenuItem("Racha Brasil/Criar Cena de Corrida (Demo)", priority = 20)]
        public static void CreateDemoScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            if (!AssetDatabase.IsValidFolder(ScenesFolder))
                AssetDatabase.CreateFolder("Assets/_RachaBrasil", "Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Corrida (Demo)");
            root.AddComponent<RaceDemoBootstrap>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            Selection.activeGameObject = root;

            Debug.Log("[Racha Brasil] Cena criada em " + ScenePath + ". Aperte Play para correr.\n" +
                      "W acelera (burnout e giro de largada) · ESPAÇO freio/embreagem (segure para alinhar, solte para largar) · " +
                      "E troca de marcha · ENTER alinhar · T two-step · C câmera · R de novo. " +
                      "Depois da largada o acelerador vai a 100% e o freio/paraquedas são automáticos.");
        }
    }
}
