using System;
using System.Collections;
using _00_Members._JJB.Script;
using _JHY.Scripts;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.Shop;
using _KTH._02_Scripts.ShopItems;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _KTH._02_Scripts.Loading
{
    public class LoadManager : MonoSingleton<LoadManager>
    {
        [Header("Data")]
        [SerializeField] private StageDataList dataList;
        [SerializeField] private ShopItemListSO ownedItemList;
        [SerializeField] private StageData tutorialStage;

        [Header("Scenes")]
        [SerializeField] private string _loadingSceneName = "LoadingScene";
        [SerializeField] private string _combatSceneName = "CombatScene";
        

        private const string HighestUnlockedStageKey = "HighestUnlockedStage";

        public int CurrentStageNum { get; private set; }
        public StageData CurrentStageData { get; private set; }
        public StageDataList StageList => dataList;
        public bool IsTutorial { get; private set; }

        public event Action<float> OnProgressChanged;

        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(gameObject);
        }

#if UNITY_EDITOR
        private void Update()
        {
            if (UnityEngine.InputSystem.Keyboard.current?.f1Key.wasPressedThisFrame != true ||
                dataList == null || dataList.stageList == null || dataList.stageList.Count == 0) return;

            var save = SaveManager.Instance;
            if (save == null || save.CurrentData == null) return;

            UnlockThrough(dataList.stageList.Count);
            FindAnyObjectByType<_00_Members._KTH._02_Scripts.UI.StageUI>()?.RefreshLock();
        }
#endif

        public bool IsStageUnlocked(int stageNumber)
        {
            int highest = SaveManager.Instance.CurrentData.Get(HighestUnlockedStageKey, 1);
            return stageNumber >= 1 && stageNumber <= Mathf.Max(1, highest);
        }

        public void LoadStage(int stageNumber)
        {
            int index = stageNumber - 1;

            if (dataList == null || dataList.stageList == null || index < 0 || index >= dataList.stageList.Count)
            {
                Debug.LogError("로드 실패");
                return;
            }

            if (!IsStageUnlocked(stageNumber)) return;

            IsTutorial = false;
            CurrentStageNum = stageNumber;
            CurrentStageData = dataList.stageList[index];
            SceneManager.LoadScene(_loadingSceneName);
        }

        public void LoadTutorial()
        {
            if (tutorialStage == null)
            {
                Debug.LogError("LoadManager에 tutorialStage가 비어 있습니다.");
                return;
            }

            IsTutorial = true;
            CurrentStageNum = 0;
            CurrentStageData = tutorialStage;
            SceneManager.LoadScene(_loadingSceneName);
        }

        public void StartLoadingProcess()
        {
            StartCoroutine(CoLoadBattleScene());
        }

        private void UnlockNextStage(bool isVictory)
        {
            if (!isVictory || CurrentStageNum < 1 ||
                CurrentStageNum >= dataList.stageList.Count) return;

            var tower = FindAnyObjectByType<Tower>();
            if (tower == null || tower.HealthCompo == null || tower.HealthCompo.IsDead) return;

            UnlockThrough(CurrentStageNum + 1);
        }

        private void UnlockThrough(int nextStage)
        {
            var saveManager = SaveManager.Instance;
            var data = saveManager.CurrentData;
            int highest = data.Get(HighestUnlockedStageKey, 1);
            if (nextStage <= highest) return;

            data.Set(HighestUnlockedStageKey, nextStage);
            saveManager.Save();
        }

        private IEnumerator CoLoadBattleScene()
        {
            OnProgressChanged?.Invoke(0f);

            AsyncOperation op = SceneManager.LoadSceneAsync(_combatSceneName);
            op.allowSceneActivation = false;

            while (op.progress < 0.9f)
            {
                OnProgressChanged?.Invoke((op.progress / 0.9f) * 0.7f);
                yield return null;
            }

            op.allowSceneActivation = true;
            
            while (!op.isDone)
            {
                yield return null;
            }
            
            OnProgressChanged?.Invoke(0.8f);

            TileMap_HTY tileMap = FindAnyObjectByType<TileMap_HTY>();
            tileMap?.Init(CurrentStageData);

            OnProgressChanged?.Invoke(0.9f);
            SkillUseManager_HTY.Instance?.Init(CurrentStageData);
            SpawnManager_HTY.Instance?.Init(CurrentStageData);
            BattleItemManager.Instance?.Init(ownedItemList);
            var waveManager = JJBWaveManager.Instance;
            if (waveManager != null)
            {
                waveManager.Init(CurrentStageData);
                waveManager.WaveCompleted += UnlockNextStage;
            }

            yield return null;
            OnProgressChanged?.Invoke(1.0f);

            LoadingUI loadingUI = FindAnyObjectByType<LoadingUI>();
            if (loadingUI != null)
            {
                yield return new WaitForSeconds(1f);
                Destroy(loadingUI.gameObject);
            }
        }
    }
}
