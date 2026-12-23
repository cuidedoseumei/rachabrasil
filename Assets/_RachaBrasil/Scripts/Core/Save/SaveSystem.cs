using System;
using System.IO;
using UnityEngine;

namespace RachaBrasil.Save
{
    /// <summary>
    /// Grava e lê o save em JSON na pasta de dados do aplicativo
    /// (<c>Application.persistentDataPath</c>, informada por quem cria o sistema).
    ///
    /// O arquivo vai lacrado (<see cref="SaveSeal"/>): cifrado, assinado e com o dono do save
    /// dentro. Arquivo alterado à mão não abre; save de outra conta é recusado.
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
        /// <summary>A última leitura achou um save lacrado para outra conta (e não o usou).</summary>
        public bool RefusedForeignSave { get; private set; }

        /// <summary>
        /// Dono do save: a conta da loja em que o jogo está aberto ("steam:7656..."), ou vazio quando
        /// não há conta (Android, jogo aberto fora do Steam). Save de um dono não abre para outro.
        /// </summary>
        public string Owner { get; set; }

        /// <summary>
        /// Build de teste ou editor. Lacra com outra chave (save de teste não abre no jogo de loja,
        /// nem o contrário) e ainda lê save antigo em texto aberto, de antes do lacre. Num jogo de
        /// loja, texto aberto seria a porta para editar o dinheiro.
        /// </summary>
        public bool TestBuild { get; set; }

        /// <summary>O dono gravado no save que está em uso: fica nele mesmo se a conta não estiver à mão agora.</summary>
        private string boundOwner;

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

        /// <summary>Onde fica guardado o último save que o jogo não conseguiu ler (ver <see cref="Load"/>).</summary>
        public string UnreadablePath
        {
            get { return FilePath + ".ilegivel"; }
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
            if (data.version < 2) CountTimesFromLaunch(data);
            data.version = SaveData.CurrentVersion;
            return data;
        }

        /// <summary>
        /// Quanto os recordes antigos ganham ao passar para o relógio que dispara na largada: os primeiros
        /// 30 cm levam de 0,17 a 0,43 s conforme o carro, e o recorde não guardou o tempo exato.
        /// </summary>
        public const float OldRecordRolloutSec = 0.25f;

        /// <summary>
        /// Versão 1 → 2: os tempos salvos não contavam os primeiros 30 cm. O fantasma guarda quanto foi e é
        /// convertido exato; o recorde recebe o valor típico, senão ninguém mais bateria o próprio tempo.
        /// </summary>
        private static void CountTimesFromLaunch(SaveData data)
        {
            foreach (Network.GhostRun ghost in data.ghosts)
            {
                if (ghost == null || ghost.trace == null) continue;
                float added = ghost.trace.CountFromLaunch();
                if (ghost.elapsedTime > 0f) ghost.elapsedTime += added; // o total já incluía essa parte
            }

            ShiftRecords(data.career);
            foreach (SavedCareer career in data.shelvedCareers) ShiftRecords(career);
        }

        private static void ShiftRecords(SavedCareer career)
        {
            if (career.bestTimes == null) return;
            foreach (Career.BestTime best in career.bestTimes)
                if (best != null && best.elapsedTime > 0f) best.elapsedTime += OldRecordRolloutSec;
        }

        public bool Save(SaveData data)
        {
            LastError = null;
            try
            {
                data.version = SaveData.CurrentVersion;
                data.savedAtUtc = DateTime.UtcNow.ToString("o", System.Globalization.CultureInfo.InvariantCulture);
                if (!string.IsNullOrEmpty(Owner)) boundOwner = Owner;
                string json = SaveSeal.Seal(ToJson(data), boundOwner, TestBuild);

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

        /// <summary>
        /// Lê o save. Retorna null se não existe ou se nem a cópia pôde ser lida; nesse caso o
        /// arquivo que não abriu fica guardado em <see cref="UnreadablePath"/>, porque o jogo vai
        /// recomeçar do zero e gravar por cima (e ali pode haver dinheiro comprado a recuperar).
        /// </summary>
        public SaveData Load()
        {
            LastError = null;
            LoadedFromBackup = false;
            RefusedForeignSave = false;
            boundOwner = null;

            SaveData data = TryRead(FilePath);
            if (data != null) return data;

            data = TryRead(BackupPath);
            if (data != null)
            {
                LoadedFromBackup = true;
                return data;
            }

            string loadError = LastError;
            try
            {
                if (File.Exists(FilePath)) File.Copy(FilePath, UnreadablePath, true);
                else if (File.Exists(BackupPath)) File.Copy(BackupPath, UnreadablePath, true);
            }
            catch (Exception)
            {
                // Sem espaço ou sem permissão: segue sem a cópia.
            }

            LastError = loadError;
            return null;
        }

        private SaveData TryRead(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                string text = File.ReadAllText(path);
                string json, owner = null;
                if (SaveSeal.IsSealed(text))
                {
                    if (!SaveSeal.TryOpen(text, out json, out owner, TestBuild))
                    {
                        LastError = "Save danificado ou alterado.";
                        return null;
                    }

                    if (!string.IsNullOrEmpty(owner) && !string.IsNullOrEmpty(Owner) && owner != Owner)
                    {
                        RefusedForeignSave = true;
                        LastError = "Este save pertence a outra conta.";
                        return null;
                    }
                }
                else if (TestBuild)
                {
                    json = text;
                }
                else
                {
                    LastError = "Save danificado ou alterado.";
                    return null;
                }

                SaveData data = FromJson(json);
                if (data == null) LastError = "Save ilegível ou de uma versão mais nova do jogo.";
                else boundOwner = owner;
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
                boundOwner = null;
            }
            catch (Exception exception)
            {
                LastError = exception.Message;
            }
        }
    }
}
