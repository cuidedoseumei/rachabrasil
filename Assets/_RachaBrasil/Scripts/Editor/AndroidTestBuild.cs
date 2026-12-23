using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RachaBrasil.EditorTools
{
    /// <summary>
    /// Build de teste para Android: um .apk para instalar direto no celular (não é o build da loja).
    ///
    /// Pelo editor: menu "Racha Brasil/Build de Teste Android" (sai em Builds/AndroidTeste, fora do Git).
    /// Pela linha de comando:
    ///   unity build . --target Android --execute-method RachaBrasil.EditorTools.AndroidTestBuild.Build --output Builds/AndroidTeste
    ///
    /// O que este build fixa, só enquanto roda (as opções do projeto voltam ao que eram no fim, então
    /// o build de Windows e o da Web não mudam por causa dele):
    ///   - IL2CPP para ARM64 e ARMv7 (celular novo só roda 64 bits; os de entrada ainda são 32);
    ///   - tela sempre deitada (gira entre os dois lados, nunca fica em pé);
    ///   - pacote "com.rachabrasil.teste": o jogo da loja, quando existir, instala ao lado deste;
    ///   - assinatura com a chave de teste do repositório (Tools/AndroidTeste), sempre a mesma, para
    ///     um .apk novo instalar por cima do antigo sem apagar o save. Ela NÃO serve para a loja.
    /// </summary>
    public static class AndroidTestBuild
    {
        private const string DefaultOutput = "Builds/AndroidTeste";
        private const string ApkName = "RachaBrasil-teste.apk";
        private const string PackageName = "com.rachabrasil.teste";

        // Chave só de teste, pública de propósito (como a "debug.keystore" do Android).
        private const string KeystorePath = "Tools/AndroidTeste/racha-teste.keystore";
        private const string KeystoreAlias = "rachateste";
        private const string KeystorePassword = "rachateste";

        [MenuItem("Racha Brasil/Build de Teste Android", priority = 42)]
        public static void BuildFromMenu()
        {
            Run(DefaultOutput);
        }

        /// <summary>Entrada da linha de comando: lê a pasta de saída do argumento -buildOutput.</summary>
        public static void Build()
        {
            bool ok = Run(TestBuildSupport.OutputFromCommandLine(DefaultOutput));
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        private static bool Run(string output)
        {
            NamedBuildTarget android = NamedBuildTarget.Android;

            string productName = PlayerSettings.productName;
            string package = PlayerSettings.GetApplicationIdentifier(android);
            ScriptingImplementation backend = PlayerSettings.GetScriptingBackend(android);
            AndroidArchitecture architectures = PlayerSettings.Android.targetArchitectures;
            int versionCode = PlayerSettings.Android.bundleVersionCode;
            UIOrientation orientation = PlayerSettings.defaultInterfaceOrientation;
            bool portrait = PlayerSettings.allowedAutorotateToPortrait;
            bool portraitUpsideDown = PlayerSettings.allowedAutorotateToPortraitUpsideDown;
            bool landscapeLeft = PlayerSettings.allowedAutorotateToLandscapeLeft;
            bool landscapeRight = PlayerSettings.allowedAutorotateToLandscapeRight;
            bool customKeystore = PlayerSettings.Android.useCustomKeystore;
            string keystoreName = PlayerSettings.Android.keystoreName;
            string keyaliasName = PlayerSettings.Android.keyaliasName;
            bool predictiveBack = PlayerSettings.Android.predictiveBackSupport;
            bool appBundle = EditorUserBuildSettings.buildAppBundle;
            byte[] settings = TestBuildSupport.SnapshotProjectSettings();
            string version = TestBuildSupport.StampVersion();
            try
            {
                PlayerSettings.productName = TestBuildSupport.ProductName;
                AppIconSetup.Apply();
                PlayerSettings.SetApplicationIdentifier(android, PackageName);
                PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
                PlayerSettings.Android.bundleVersionCode = TestBuildSupport.AndroidVersionCode();

                PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
                PlayerSettings.allowedAutorotateToPortrait = false;
                PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
                PlayerSettings.allowedAutorotateToLandscapeLeft = true;
                PlayerSettings.allowedAutorotateToLandscapeRight = true;

                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = Path.GetFullPath(KeystorePath);
                PlayerSettings.Android.keystorePass = KeystorePassword;
                PlayerSettings.Android.keyaliasName = KeystoreAlias;
                PlayerSettings.Android.keyaliasPass = KeystorePassword;
                EditorUserBuildSettings.buildAppBundle = false;
                // O botão de voltar chega ao jogo como Esc (é assim que os menus e a pausa o leem).
                PlayerSettings.Android.predictiveBackSupport = false;

                var options = new BuildPlayerOptions
                {
                    scenes = new[] { TestBuildSupport.GameScenePath },
                    locationPathName = Path.Combine(output, ApkName),
                    target = BuildTarget.Android,
                    targetGroup = BuildTargetGroup.Android,
                    options = BuildOptions.None,
                    extraScriptingDefines = TestBuildSupport.TestDefines
                };

                BuildSummary summary = BuildPipeline.BuildPlayer(options).summary;
                bool ok = summary.result == BuildResult.Succeeded;
                string text = "[Racha Brasil] Build de teste Android " + PlayerSettings.bundleVersion + ": " + summary.result +
                              " · " + (summary.totalSize / (1024f * 1024f)).ToString("0.0") + " MB · " +
                              summary.totalErrors + " erro(s) · " + summary.outputPath;
                if (ok) Debug.Log(text);
                else Debug.LogError(text);
                return ok;
            }
            finally
            {
                PlayerSettings.productName = productName;
                PlayerSettings.SetApplicationIdentifier(android, package);
                PlayerSettings.SetScriptingBackend(android, backend);
                PlayerSettings.Android.targetArchitectures = architectures;
                PlayerSettings.Android.bundleVersionCode = versionCode;
                PlayerSettings.defaultInterfaceOrientation = orientation;
                PlayerSettings.allowedAutorotateToPortrait = portrait;
                PlayerSettings.allowedAutorotateToPortraitUpsideDown = portraitUpsideDown;
                PlayerSettings.allowedAutorotateToLandscapeLeft = landscapeLeft;
                PlayerSettings.allowedAutorotateToLandscapeRight = landscapeRight;
                PlayerSettings.Android.useCustomKeystore = customKeystore;
                PlayerSettings.Android.keystoreName = keystoreName;
                PlayerSettings.Android.keyaliasName = keyaliasName;
                EditorUserBuildSettings.buildAppBundle = appBundle;
                PlayerSettings.Android.predictiveBackSupport = predictiveBack;
                PlayerSettings.bundleVersion = version;
                TestBuildSupport.RestoreProjectSettings(settings);
            }
        }
    }
}
