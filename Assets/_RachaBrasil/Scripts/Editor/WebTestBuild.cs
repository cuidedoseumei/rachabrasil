using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RachaBrasil.EditorTools
{
    /// <summary>
    /// Build de teste para navegador (WebGL), feito para abrir em qualquer hospedagem estática:
    /// sem compressão (não depende de cabeçalho Content-Encoding do servidor) e sem cache em IndexedDB
    /// (que não existe em página embutida/isolada). Não é o build de lançamento.
    ///
    /// Pelo editor: menu "Racha Brasil/Build de Teste Web" (sai em Builds/WebTeste, fora do Git).
    /// Pela linha de comando:
    ///   unity build . --target WebGL --execute-method RachaBrasil.EditorTools.WebTestBuild.Build --output Builds/WebTeste
    ///
    /// Com a variável de ambiente RB_WEB_SIMBOLOS=1 (ou o argumento -rbSimbolos) o build sai com os
    /// nomes das funções dentro do .wasm, para o medidor de desempenho (Tools/PerfProbe/medir.js)
    /// dizer onde o tempo é gasto. Fica maior: não é para publicar.
    ///
    /// As opções do projeto (ProjectSettings) voltam ao que eram quando o build termina.
    /// </summary>
    public static class WebTestBuild
    {
        private const string DefaultOutput = "Builds/WebTeste";

        [MenuItem("Racha Brasil/Build de Teste Web", priority = 40)]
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
            WebGLCompressionFormat compression = PlayerSettings.WebGL.compressionFormat;
            bool fallback = PlayerSettings.WebGL.decompressionFallback;
            bool caching = PlayerSettings.WebGL.dataCaching;
            bool hashes = PlayerSettings.WebGL.nameFilesAsHashes;
            WebGLDebugSymbolMode symbols = PlayerSettings.WebGL.debugSymbolMode;
            byte[] settings = TestBuildSupport.SnapshotProjectSettings();
            string version = TestBuildSupport.StampVersion();
            try
            {
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
                PlayerSettings.WebGL.decompressionFallback = false;
                PlayerSettings.WebGL.dataCaching = false;
                PlayerSettings.WebGL.nameFilesAsHashes = false;
                if (WithSymbols) PlayerSettings.WebGL.debugSymbolMode = WebGLDebugSymbolMode.Embedded;

                var options = new BuildPlayerOptions
                {
                    scenes = new[] { TestBuildSupport.GameScenePath },
                    locationPathName = output,
                    target = BuildTarget.WebGL,
                    targetGroup = BuildTargetGroup.WebGL,
                    options = BuildOptions.None,
                    extraScriptingDefines = TestBuildSupport.TestDefines
                };

                BuildSummary summary = BuildPipeline.BuildPlayer(options).summary;
                bool ok = summary.result == BuildResult.Succeeded;
                string text = "[Racha Brasil] Build de teste web " + PlayerSettings.bundleVersion + ": " + summary.result + " · " +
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
                PlayerSettings.WebGL.compressionFormat = compression;
                PlayerSettings.WebGL.decompressionFallback = fallback;
                PlayerSettings.WebGL.dataCaching = caching;
                PlayerSettings.WebGL.nameFilesAsHashes = hashes;
                PlayerSettings.WebGL.debugSymbolMode = symbols;
            }
        }

        private static bool WithSymbols
        {
            get
            {
                return System.Environment.GetEnvironmentVariable("RB_WEB_SIMBOLOS") == "1" ||
                       System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-rbSimbolos") >= 0;
            }
        }
    }
}
