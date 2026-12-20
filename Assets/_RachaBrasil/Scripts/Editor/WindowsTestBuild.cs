using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RachaBrasil.EditorTools
{
    /// <summary>
    /// Build de teste para Windows (64 bits, Mono), para mandar num .zip a quem vai testar:
    /// a pasta de saída inteira roda direto, sem instalar (abrir "Racha Brasil.exe").
    /// Não é o build de lançamento.
    ///
    /// Pelo editor: menu "Racha Brasil/Build de Teste Windows" (sai em Builds/WindowsTeste, fora do Git).
    /// Pela linha de comando:
    ///   unity build . --target StandaloneWindows64 --execute-method RachaBrasil.EditorTools.WindowsTestBuild.Build --output Builds/WindowsTeste
    ///
    /// O nome do produto (título da janela, nome do .exe) vira "Racha Brasil" só durante o build;
    /// as opções do projeto voltam ao que eram quando ele termina.
    /// </summary>
    public static class WindowsTestBuild
    {
        private const string DefaultOutput = "Builds/WindowsTeste";
        private const string ProductName = "Racha Brasil";

        [MenuItem("Racha Brasil/Build de Teste Windows", priority = 41)]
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
            string productName = PlayerSettings.productName;
            bool resizable = PlayerSettings.resizableWindow;
            byte[] settings = TestBuildSupport.SnapshotProjectSettings();
            string version = TestBuildSupport.StampVersion();
            try
            {
                PlayerSettings.productName = ProductName;
                PlayerSettings.resizableWindow = true;

                var options = new BuildPlayerOptions
                {
                    scenes = new[] { TestBuildSupport.GameScenePath },
                    locationPathName = System.IO.Path.Combine(output, ProductName + ".exe"),
                    target = BuildTarget.StandaloneWindows64,
                    targetGroup = BuildTargetGroup.Standalone,
                    options = BuildOptions.None,
                    extraScriptingDefines = TestBuildSupport.TestDefines
                };

                BuildSummary summary = BuildPipeline.BuildPlayer(options).summary;
                bool ok = summary.result == BuildResult.Succeeded;
                string text = "[Racha Brasil] Build de teste Windows " + PlayerSettings.bundleVersion + ": " + summary.result + " · " +
                              (summary.totalSize / (1024f * 1024f)).ToString("0.0") + " MB · " +
                              summary.totalErrors + " erro(s) · " + summary.outputPath;
                if (ok) Debug.Log(text);
                else Debug.LogError(text);
                return ok;
            }
            finally
            {
                PlayerSettings.bundleVersion = version;
                TestBuildSupport.RestoreProjectSettings(settings);
                PlayerSettings.productName = productName;
                PlayerSettings.resizableWindow = resizable;
            }
        }
    }
}
