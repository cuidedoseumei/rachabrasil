using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace RachaBrasil.EditorTools
{
    /// <summary>
    /// Build de teste para Android feito na nuvem da Unity (Unity Build Automation), para quem está sem PC.
    ///
    /// No painel da Unity, em Advanced settings do alvo Android, o campo do método de pré-exportação leva:
    ///   RachaBrasil.EditorTools.CloudTestBuild.PreExport
    ///
    /// Lá quem chama o build é a própria Unity, então este método só prepara as opções, na cópia que a
    /// máquina da nuvem baixou do Git (nada volta para o repositório). Diferenças para o build local:
    ///   - pacote próprio, "com.rachabrasil.online" (preencher igual em Bundle ID): a assinatura é a chave
    ///     de teste da Unity, e com o pacote do build local o celular recusaria instalar por cima;
    ///   - só ARM64, para gastar menos minutos grátis. Celular de 32 bits precisa do build local.
    /// </summary>
    public static class CloudTestBuild
    {
        private const string PackageName = "com.rachabrasil.online";

        public static void PreExport()
        {
            NamedBuildTarget android = NamedBuildTarget.Android;

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(TestBuildSupport.GameScenePath, true) };

            PlayerSettings.productName = TestBuildSupport.ProductName + " Online";
            AppIconSetup.Apply();
            TestBuildSupport.StampVersion();
            PlayerSettings.SetApplicationIdentifier(android, PackageName);
            PlayerSettings.Android.bundleVersionCode = TestBuildSupport.AndroidVersionCode();
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingDefineSymbols(android, TestBuildSupport.TestDefines);

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            // O botão de voltar chega ao jogo como Esc (é assim que os menus e a pausa o leem).
            PlayerSettings.Android.predictiveBackSupport = false;
            EditorUserBuildSettings.buildAppBundle = false;

            if (string.IsNullOrEmpty(Application.cloudProjectId))
                Debug.LogWarning("[Racha Brasil] Projeto sem ID da Unity: o x1 ao vivo não vai conectar neste build.");
            Debug.Log("[Racha Brasil] Build de teste na nuvem preparado: " + PlayerSettings.bundleVersion);
        }
    }
}
