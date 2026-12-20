using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RachaBrasil.EditorTools
{
    /// <summary>
    /// Build para Linux (64 bits, Mono). Serve para abrir o jogo de verdade numa máquina sem
    /// Windows nem celular (por exemplo, para conferir as telas num servidor). Não é entregue a
    /// quem testa.
    ///
    /// Pelo editor: menu "Racha Brasil/Build de Teste Linux" (sai em Builds/LinuxTeste, fora do Git).
    /// Pela linha de comando:
    ///   unity build . --target StandaloneLinux64 --execute-method RachaBrasil.EditorTools.LinuxTestBuild.Build --output Builds/LinuxTeste
    /// </summary>
    public static class LinuxTestBuild
    {
        private const string DefaultOutput = "Builds/LinuxTeste";
        private const string ProductName = "Racha Brasil";

        [MenuItem("Racha Brasil/Build de Teste Linux", priority = 43)]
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
                    locationPathName = System.IO.Path.Combine(output, "RachaBrasil.x86_64"),
                    target = BuildTarget.StandaloneLinux64,
                    targetGroup = BuildTargetGroup.Standalone,
                    options = BuildOptions.None,
                    extraScriptingDefines = TestBuildSupport.TestDefines
                };

                BuildSummary summary = BuildPipeline.BuildPlayer(options).summary;
                bool ok = summary.result == BuildResult.Succeeded;
                string text = "[Racha Brasil] Build de teste Linux " + PlayerSettings.bundleVersion + ": " + summary.result + " · " +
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
