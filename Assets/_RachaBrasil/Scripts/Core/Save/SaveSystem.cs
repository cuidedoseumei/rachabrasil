using System;
using System.IO;
using UnityEngine;

namespace RachaBrasil.Save
{
    /// <summary>
    /// Grava e lê o save em JSON na pasta de dados do aplicativo
    /// (<c>Application.persistentDataPath</c>, informada por quem cria o sistema).
    ///
    /// Gravação segura: escreve em um arquivo temporário, guarda o save anterior como cópia
    /// (<c>.bak</c>) e só então troca. Se o arquivo principal estiver ilegível (o aparelho
    /// desligou no meio da gravação), a leitura usa a cópia.
    /// </summary>
    public sealed class SaveSystem
    {
        public const string FileName = "racha_brasil_save.json";

        private readonly string directory;

        /// <summary>Mensagem do último erro de leitura ou gravação (null se deu certo).</summary>
        public string LastError { get; private set; }
        /// <summary>A última leitura veio da cópia de segurança.</summary>
        public bool LoadedFromBackup { get; private set; }

        public SaveSystem(string directory)
        {
            this.directory = directory;
        }

        public string FilePath
        {
            get { return Path.Combine(directory, FileName); }
        }

        public string BackupPath
        {
            get { return FilePath + ".bak"; }
        }

        public bool Exists
        {
            get { return File.Exists(FilePath) || File.Exists(BackupPath); }
        }

        public static string ToJson(SaveData data)
        {
            return JsonUtility.ToJson(data, false);
        }

        /// <summary>Lê o JSON e atualiza a versão. Retorna null se o texto não é um save.</summary>
        public static SaveData FromJson(string json)
        {
            if (string.IsNullOrEmpty(json)) return null;
            SaveData data;
            try
            {
                data = JsonUtility.FromJson<SaveData>(json);
            }
            catch (Exception)
            {
                return null; // arquivo cortado ou corrompido
            }

            if (data == null || data.version <= 0) return null;
            return Upgrade(data);
        }

        /// <summary>
        /// Traz um save antigo para o formato atual. Cada versão nova do formato ganha um passo aqui;
        /// save de versão mais nova que o jogo é recusado para não ser estragado.
        /// </summary>
        public static SaveData Upgrade(SaveData data)
        {
            if (data.version > SaveData.CurrentVersion) return null;

            // if (data.version == 1) { ...converter...; data.version = 2; }

            if (data.career == null) data.career = new SavedCareer();
            if (data.shelvedCareers == null) data.shelvedCareers = new System.Collections.Generic.List<SavedCareer>();
            data.shelvedCareers.RemoveAll(c => c == null || !c.started);
            if (data.sandboxCars == null) data.sandboxCars = new System.Collections.Generic.List<SavedCar>();
            if (data.settings == null) data.settings = new GameSettings();
            if (data.quickRace == null) data.quickRace = new SavedQuickRace();
            if (data.ghosts == null) data.ghosts = new System.Collections.Generic.List<Network.GhostRun>();
            if (data.online == null) data.online = new SavedOnline();
            if (data.purchases == null) data.purchases = new System.Collections.Generic.List<Career.SavedPurchase>();
            data.purchases.RemoveAll(p => p == null || string.IsNullOrEmpty(p.transactionId));
            data.version = SaveData.CurrentVersion;
            return data;
        }

        public bool Save(SaveData data)
        {
            LastError = null;
            try
            {
                data.version = SaveData.CurrentVersion;
                data.savedAtUtc = DateTime.UtcNow.ToString("o", System.Globalization.CultureInfo.InvariantCulture);
                string json = ToJson(data);

                Directory.CreateDirectory(directory);
                string temp = FilePath + ".tmp";
                File.WriteAllText(temp, json);
                if (File.Exists(FilePath)) File.Copy(FilePath, BackupPath, true);
                File.Copy(temp, FilePath, true);
                File.Delete(temp);
                return true;
            }
            catch (Exception exception)
            {
                LastError = exception.Message;
                return false;
            }
        }

        /// <summary>Lê o save. Retorna null se não existe ou se nem a cópia pôde ser lida.</summary>
        public SaveData Load()
        {
            LastError = null;
            LoadedFromBackup = false;

            SaveData data = TryRead(FilePath);
            if (data != null) return data;

            data = TryRead(BackupPath);
            if (data != null)
            {
                LoadedFromBackup = true;
                return data;
            }

            return null;
        }

        private SaveData TryRead(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                SaveData data = FromJson(File.ReadAllText(path));
                if (data == null) LastError = "Save ilegível ou de uma versão mais nova do jogo.";
                return data;
            }
            catch (Exception exception)
            {
                LastError = exception.Message;
                return null;
            }
        }

        public void Delete()
        {
            LastError = null;
            try
            {
                if (File.Exists(FilePath)) File.Delete(FilePath);
                if (File.Exists(BackupPath)) File.Delete(BackupPath);
            }
            catch (Exception exception)
            {
                LastError = exception.Message;
            }
        }
    }
}
