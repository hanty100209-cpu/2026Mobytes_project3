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
        private readonly List<ISaveable> saves = new();

        public SaveData CurrentData { get; private set; } = new();
        private string SaveFilePath => Path.Combine(Application.persistentDataPath, "SaveGame.json");
        
        protected override void Awake()
        {
            base.Awake();
            
            DontDestroyOnLoad(gameObject);
            Load();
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
            File.WriteAllText(SaveFilePath, json);
            Debug.Log("저장");
        }

        public void Load()
        {
            if (!File.Exists(SaveFilePath)) return;

            string json = File.ReadAllText(SaveFilePath);
            CurrentData = JsonConvert.DeserializeObject<SaveData>(json) ?? new SaveData();
            saves.ForEach(saveable => saveable.Load(CurrentData));
            Debug.Log("불러오기");
        }
        
        public void ResetSaveData()
        {
            File.Delete(SaveFilePath);
            CurrentData = new SaveData();

            foreach (var saveable in saves)
                saveable.Load(CurrentData);
        }
    }
}
