using System;
using _KTH._02_Scripts.CoreLib;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using _KTH._02_Scripts.Data;
using Newtonsoft.Json;
using UnityEngine;

namespace _KTH._02_Scripts
{
    public class SaveManager : MonoSingleton<SaveManager>
    {
       // private string saveFilePath;
        private readonly List<ISaveable> saves = new();
        private bool isSaving;
        private bool saveRequested;
        private bool isLoaded;   // 불러오기가 성공한 뒤에만 저장 허용

        public SaveData CurrentData { get; private set; } = new();
        public event Action CurrentDataChanged;

        protected override void Awake()
        {
            base.Awake();
            if (Instance == this)
                DontDestroyOnLoad(gameObject);
        }
        
        // protected override void Awake()
        // {
        //     base.Awake();
        //     saveFilePath = Path.Combine(Application.persistentDataPath, "SaveGame.json");
        // }

        public void Register(ISaveable saveable)
        {
            if (saveable != null && !saves.Contains(saveable))
                saves.Add(saveable);
        }

        public void Unregister(ISaveable saveable)
        {
            saves.Remove(saveable);
        }
        
        public void Save() => _ = SaveAsync();
        public void Load() => _ = LoadAsync();

        public async Task SaveAsync()
        {
            if (!FirestoreSaveService.Instance.IsLoggedIn || !isLoaded) return;
            if (isSaving)
            {
                saveRequested = true;
                return;
            }

            isSaving = true;
            try
            {
                saves.ForEach(saveable => saveable.Save(CurrentData));   
                await FirestoreSaveService.Instance.SaveAsync(CurrentData);
                Debug.Log("저장");
            }
            catch (Exception e)
            {
                Debug.LogError($"저장 실패: {e}");
            }
            finally
            {
                isSaving = false;
                if (saveRequested)
                {
                    saveRequested = false;
                    Save();
                }
            }
        }
        
        public async Task LoadAsync()
        {
            while (isSaving)
                await Task.Yield();

            if (!FirestoreSaveService.Instance.IsLoggedIn) return;
            try
            {
                CurrentData = await FirestoreSaveService.Instance.LoadAsync();
                saves.ForEach(saveable => saveable.Load(CurrentData));   
                isLoaded = true;
                CurrentDataChanged?.Invoke();
                Debug.Log("불러오기");
            }
            catch (Exception e)
            {
                Debug.LogError($"불러오기 실패: {e}");
            }
        }
        
        public void ResetData()
        {
            CurrentData = new SaveData();
            saveRequested = false;
            isLoaded = false;   // 다시 로드하기 전까지 저장 막기
            CurrentDataChanged?.Invoke();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Save();
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        // public void Save()
        // {
        //     saves.ForEach(saveable => saveable.Save(CurrentData));
        //     string json = JsonConvert.SerializeObject(CurrentData);
        //     File.WriteAllText(saveFilePath, json);
        //     Debug.Log("저장");
        // }
        //
        // public void Load()
        // {
        //     if (!File.Exists(saveFilePath)) return;
        //
        //     string json = File.ReadAllText(saveFilePath);
        //     CurrentData = JsonConvert.DeserializeObject<SaveData>(json) ?? new SaveData();
        //     saves.ForEach(saveable => saveable.Load(CurrentData));
        //     Debug.Log("불러오기");
        // }
        
    }
}
