using RachaBrasil.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RachaBrasil.EditorTools
{
    /// <summary>
    /// Cria a cena de demonstração da corrida (Etapa 2): uma cena vazia com um único objeto, o
    /// <see cref="RaceDemoBootstrap"/>, que monta pista, carros, câmeras e painel quando o jogo roda.
    /// </summary>
    public static class RaceSceneBuilder
    {
        private const string ScenesFolder = "Assets/_RachaBrasil/Scenes";
        private const string ScenePath = ScenesFolder + "/CorridaDemo.unity";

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
                      "W acelera · ESPAÇO freio/embreagem (segure para alinhar, solte para largar) · E troca de marcha · " +
                      "P paraquedas · ENTER alinhar · T two-step · C câmera · R de novo.");
        }
    }
}
