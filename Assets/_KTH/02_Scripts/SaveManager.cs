using _KTH._02_Scripts.CoreLib;
using System.Collections.Generic;
using System.IO;
using _KTH._02_Scripts.Data;
using Newtonsoft.Json;
using UnityEngine;

namespace _KTH._02_Scripts
{
    public class SaveManager : MonoSingleton<SaveManager>
    {
        private string saveFilePath;
        private readonly List<ISaveable> saves = new();

        public SaveData CurrentData { get; private set; } = new();
        
        protected override void Awake()
        {
            base.Awake();
            saveFilePath = Path.Combine(Application.persistentDataPath, "SaveGame.json");
        }

        public void Register(ISaveable saveable)
        {
            if (saveable != null && !saves.Contains(saveable))
                saves.Add(saveable);
        }

        public void Unregister(ISaveable saveable)
        {
            saves.Remove(saveable);
        }

        public void Save()
        {
            saves.ForEach(saveable => saveable.Save(CurrentData));
            string json = JsonConvert.SerializeObject(CurrentData);
            File.WriteAllText(saveFilePath, json);
            Debug.Log("저장");
        }

        public void Load()
        {
            if (!File.Exists(saveFilePath)) return;

            string json = File.ReadAllText(saveFilePath);
            CurrentData = JsonConvert.DeserializeObject<SaveData>(json) ?? new SaveData();
            saves.ForEach(saveable => saveable.Load(CurrentData));
            Debug.Log("불러오기");
        }
    }
}
