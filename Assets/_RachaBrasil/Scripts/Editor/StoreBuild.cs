using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RachaBrasil.EditorTools
{
    /// <summary>
    /// Builds de loja: o que vai para o Steam e para o Google Play. Diferente dos builds de teste:
    ///   - NÃO leva o símbolo RB_TEST_BUILD: a compra de mentira não entra e o save usa a chave de loja;
    ///   - IL2CPP também no computador: o código vira programa nativo, bem mais difícil de ler e
    ///     alterar do que o Mono dos builds de teste;
    ///   - a versão é a das opções do projeto (Player › Version), nunca um carimbo "teste-...".
    ///
    /// Windows: menu "Racha Brasil/Build de Loja Windows (Steam)" (sai em Builds/WindowsLoja). Precisa
    /// do módulo "Windows Build Support (IL2CPP)" e de ser gerado num Windows.
    ///   unity build . --target StandaloneWindows64 --execute-method RachaBrasil.EditorTools.StoreBuild.BuildWindows --output Builds/WindowsLoja
    ///
    /// Android: menu "Racha Brasil/Build de Loja Android (Google Play)" (sai um .aab em
    /// Builds/AndroidLoja). Antes, preencha <see cref="AndroidPackageName"/> e ponha a chave de
    /// lançamento nas variáveis de ambiente (ela e as senhas ficam fora do Git):
    ///   RB_KEYSTORE (caminho do .keystore), RB_KEYSTORE_PASS, RB_KEY_ALIAS, RB_KEY_PASS
    ///   unity build . --target Android --execute-method RachaBrasil.EditorTools.StoreBuild.BuildAndroid --output Builds/AndroidLoja
    ///
    /// As opções do projeto voltam ao que eram quando o build termina.
    /// </summary>
    public static class StoreBuild
    {
        /// <summary>
        /// Pacote do jogo no Google Play (ex.: "com.suaempresa.rachabrasil"). Depois de publicado não
        /// muda mais. Tem de ser diferente do pacote de teste, para os dois instalarem lado a lado.
        /// </summary>
        public const string AndroidPackageName = "";

        private const string WindowsOutput = "Builds/WindowsLoja";
        private const string AndroidOutput = "Builds/AndroidLoja";
        private const string BundleName = "RachaBrasil.aab";

        [MenuItem("Racha Brasil/Build de Loja Windows (Steam)", priority = 60)]
        public static void BuildWindowsFromMenu()
        {
            RunWindows(WindowsOutput);
        }

        [MenuItem("Racha Brasil/Build de Loja Android (Google Play)", priority = 61)]
        public static void BuildAndroidFromMenu()
        {
            RunAndroid(AndroidOutput);
        }

        public static void BuildWindows()
        {
            bool ok = RunWindows(TestBuildSupport.OutputFromCommandLine(WindowsOutput));
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        public static void BuildAndroid()
        {
            bool ok = RunAndroid(TestBuildSupport.OutputFromCommandLine(AndroidOutput));
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        /// <summary>A versão de loja não pode parecer build de teste (nem estar vazia).</summary>
        private static bool VersionIsFit()
        {
            string version = PlayerSettings.bundleVersion;
            if (!string.IsNullOrEmpty(version) && !version.StartsWith("teste", StringComparison.OrdinalIgnoreCase)) return true;
            Debug.LogError("[Racha Brasil] Build de loja cancelado: a versão do projeto (Player › Version) é \"" + version +
                           "\". Ponha a versão de lançamento (ex.: 1.0.0).");
            return false;
        }

        private static bool RunWindows(string output)
        {
            if (!VersionIsFit()) return false;
            NamedBuildTarget standalone = NamedBuildTarget.Standalone;
            string productName = PlayerSettings.productName;
            ScriptingImplementation backend = PlayerSettings.GetScriptingBackend(standalone);
            byte[] settings = TestBuildSupport.SnapshotProjectSettings();
            try
            {
                PlayerSettings.productName = TestBuildSupport.ProductName;
                PlayerSettings.SetScriptingBackend(standalone, ScriptingImplementation.IL2CPP);

                return Report("Windows", BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { TestBuildSupport.GameScenePath },
                    locationPathName = Path.Combine(output, TestBuildSupport.ProductName + ".exe"),
                    target = BuildTarget.StandaloneWindows64,
                    targetGroup = BuildTargetGroup.Standalone,
                    options = BuildOptions.None
                }).summary);
            }
            finally
            {
                PlayerSettings.productName = productName;
                PlayerSettings.SetScriptingBackend(standalone, backend);
                TestBuildSupport.RestoreProjectSettings(settings);
            }
        }

        private static bool RunAndroid(string output)
        {
            if (!VersionIsFit()) return false;
            if (string.IsNullOrEmpty(AndroidPackageName))
            {
                Debug.LogError("[Racha Brasil] Build de loja cancelado: preencha StoreBuild.AndroidPackageName com o pacote do jogo no Google Play.");
                return false;
            }

            string keystore = Environment.GetEnvironmentVariable("RB_KEYSTORE");
            string keystorePass = Environment.GetEnvironmentVariable("RB_KEYSTORE_PASS");
            string alias = Environment.GetEnvironmentVariable("RB_KEY_ALIAS");
            string aliasPass = Environment.GetEnvironmentVariable("RB_KEY_PASS");
            if (string.IsNullOrEmpty(keystore) || !File.Exists(keystore) || string.IsNullOrEmpty(keystorePass) ||
                string.IsNullOrEmpty(alias) || string.IsNullOrEmpty(aliasPass))
            {
                Debug.LogError("[Racha Brasil] Build de loja cancelado: falta a chave de lançamento. Defina as variáveis de ambiente " +
                               "RB_KEYSTORE (caminho do arquivo), RB_KEYSTORE_PASS, RB_KEY_ALIAS e RB_KEY_PASS.");
                return false;
            }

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
            try
            {
                PlayerSettings.productName = TestBuildSupport.ProductName;
                PlayerSettings.SetApplicationIdentifier(android, AndroidPackageName);
                AppIconSetup.Apply();
                PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
                // O Google Play exige um número maior a cada envio.
                PlayerSettings.Android.bundleVersionCode = TestBuildSupport.AndroidVersionCode();

                PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
                PlayerSettings.allowedAutorotateToPortrait = false;
                PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
                PlayerSettings.allowedAutorotateToLandscapeLeft = true;
                PlayerSettings.allowedAutorotateToLandscapeRight = true;

                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = Path.GetFullPath(keystore);
                PlayerSettings.Android.keystorePass = keystorePass;
                PlayerSettings.Android.keyaliasName = alias;
                PlayerSettings.Android.keyaliasPass = aliasPass;
                // O Google Play só aceita o pacote .aab.
                EditorUserBuildSettings.buildAppBundle = true;
                // O botão de voltar chega ao jogo como Esc (é assim que os menus e a pausa o leem).
                PlayerSettings.Android.predictiveBackSupport = false;

                return Report("Android", BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { TestBuildSupport.GameScenePath },
                    locationPathName = Path.Combine(output, BundleName),
                    target = BuildTarget.Android,
                    targetGroup = BuildTargetGroup.Android,
                    options = BuildOptions.None
                }).summary);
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
                TestBuildSupport.RestoreProjectSettings(settings);
            }
        }

        private static bool Report(string platform, BuildSummary summary)
        {
            bool ok = summary.result == BuildResult.Succeeded;
            string text = "[Racha Brasil] Build de LOJA " + platform + " " + PlayerSettings.bundleVersion + ": " + summary.result +
                          " · " + (summary.totalSize / (1024f * 1024f)).ToString("0.0") + " MB · " +
                          summary.totalErrors + " erro(s) · " + summary.outputPath;
            if (ok) Debug.Log(text);
            else Debug.LogError(text);
            return ok;
        }
    }
}
