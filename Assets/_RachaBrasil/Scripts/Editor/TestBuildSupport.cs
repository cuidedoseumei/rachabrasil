using System;
using System.Diagnostics;
using System.IO;
using UnityEditor;

namespace RachaBrasil.EditorTools
{
    /// <summary>
    /// O que os builds de teste (Windows, Android, Web) têm em comum, para as versões não se
    /// misturarem: todos saem da mesma cena e do mesmo código, cada um na sua pasta, e todos levam
    /// o mesmo carimbo de versão (data + commit do Git), que aparece no menu principal do jogo.
    /// Com o carimbo dá para saber se o .exe e o .apk em teste saíram do mesmo código.
    ///
    /// Nenhum build de teste deixa o projeto alterado: cada script guarda as opções que troca e as
    /// devolve no fim (ProjectSettings fica igual no Git).
    /// </summary>
    public static class TestBuildSupport
    {
        public const string GameScenePath = "Assets/_RachaBrasil/Scenes/Jogo.unity";
        public const string ProductName = "Racha Brasil";

        /// <summary>Pasta de saída: o argumento -buildOutput da linha de comando, ou a padrão.</summary>
        public static string OutputFromCommandLine(string defaultOutput)
        {
            string output = defaultOutput;
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-buildOutput") output = args[i + 1];
            return output;
        }

        /// <summary>
        /// Símbolo de compilação que só os builds de teste levam. É ele que põe no jogo a compra de
        /// mentira e a chave de teste do save; o build de loja não pode levar.
        /// </summary>
        public static readonly string[] TestDefines = { "RB_TEST_BUILD" };

        /// <summary>Carimbo do build, igual em todas as plataformas: "teste-2026.12.16-0ce3fc4".</summary>
        public static string VersionStamp()
        {
            return "teste-" + DateTime.UtcNow.ToString("yyyy.MM.dd") + "-" + GitShortCommit();
        }

        /// <summary>
        /// Número de versão do Android (precisa crescer a cada build para o celular aceitar a
        /// atualização por cima): minutos desde 01/01/2026 (UTC).
        /// </summary>
        public static int AndroidVersionCode()
        {
            double minutes = (DateTime.UtcNow - new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMinutes;
            return Math.Max(1, (int)minutes);
        }

        /// <summary>Troca a versão do jogo pelo carimbo durante o build; devolve a anterior.</summary>
        public static string StampVersion()
        {
            string previous = PlayerSettings.bundleVersion;
            PlayerSettings.bundleVersion = VersionStamp();
            return previous;
        }

        private const string ProjectSettingsPath = "ProjectSettings/ProjectSettings.asset";

        /// <summary>Guarda o arquivo de opções do projeto como está antes do build.</summary>
        public static byte[] SnapshotProjectSettings()
        {
            AssetDatabase.SaveAssets();
            return File.Exists(ProjectSettingsPath) ? File.ReadAllBytes(ProjectSettingsPath) : null;
        }

        /// <summary>
        /// Devolve o arquivo de opções do projeto byte a byte. Só devolver os valores não basta:
        /// o Unity regrava o arquivo com campos novos da plataforma (ícones, pacote), e o Git
        /// acusaria uma mudança que ninguém fez.
        /// </summary>
        public static void RestoreProjectSettings(byte[] snapshot)
        {
            if (snapshot == null) return;
            AssetDatabase.SaveAssets();
            File.WriteAllBytes(ProjectSettingsPath, snapshot);
        }

        private static string GitShortCommit()
        {
            try
            {
                var info = new ProcessStartInfo("git", "rev-parse --short=7 HEAD")
                {
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                using (Process process = Process.Start(info))
                {
                    string text = process.StandardOutput.ReadToEnd().Trim();
                    process.WaitForExit(5000);
                    if (process.ExitCode == 0 && text.Length >= 7) return text;
                }
            }
            catch (Exception)
            {
                // Sem Git na máquina (ou fora de um repositório): o carimbo fica só com a data.
            }

            return "local";
        }
    }
}
