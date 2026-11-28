using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Seans.Core
{
    public sealed class SaveService
    {
        public const int CurrentSchemaVersion = 1;

        private readonly string _savePath;

        public SaveService(string savePath = null)
        {
            _savePath = string.IsNullOrEmpty(savePath)
                ? Path.Combine(Application.persistentDataPath, "seans_save.json")
                : savePath;
        }

        public string SavePath
        {
            get { return _savePath; }
        }

        public bool Save(SaveData data)
        {
            if (data == null)
            {
                return false;
            }

            data.schemaVersion = CurrentSchemaVersion;

            try
            {
                string directory = Path.GetDirectoryName(_savePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = JsonUtility.ToJson(data, true);
                string tempPath = _savePath + ".tmp";
                string backupPath = _savePath + ".bak";
                File.WriteAllText(tempPath, json);

                if (File.Exists(_savePath))
                {
                    File.Replace(tempPath, _savePath, backupPath);
                    if (File.Exists(backupPath))
                    {
                        File.Delete(backupPath);
                    }
                }
                else
                {
                    File.Move(tempPath, _savePath);
                }

                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("[Seans.SaveService] Save failed: " + exception);
                return false;
            }
        }

        public bool TryLoad(out SaveData data)
        {
            data = null;

            try
            {
                if (!File.Exists(_savePath))
                {
                    return false;
                }

                string json = File.ReadAllText(_savePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return false;
                }

                SaveData loaded = JsonUtility.FromJson<SaveData>(json);
                if (loaded == null || loaded.schemaVersion != CurrentSchemaVersion)
                {
                    return false;
                }

                Normalize(loaded);
                data = loaded;
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("[Seans.SaveService] Load failed: " + exception);
                data = null;
                return false;
            }
        }

        public void Delete()
        {
            try
            {
                if (File.Exists(_savePath))
                {
                    File.Delete(_savePath);
                }
            }
            catch (Exception exception)
            {
                Debug.LogError("[Seans.SaveService] Delete failed: " + exception);
            }
        }

        private static void Normalize(SaveData data)
        {
            if (data.solvedPuzzles == null)
            {
                data.solvedPuzzles = new List<string>();
            }

            if (data.flags == null)
            {
                data.flags = new List<string>();
            }

            if (data.findings == null)
            {
                data.findings = new List<FindingRecord>();
            }

            if (data.journal == null)
            {
                data.journal = new List<GameEvent>();
            }
        }
    }
}
