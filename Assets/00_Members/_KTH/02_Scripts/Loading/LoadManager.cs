using System;
using System.Collections;
using _00_Members._JCY.Save;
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

        private BattleResumeData pendingResume;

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

        public void LoadStage(int stageNumber) => LoadStage(stageNumber, false);

        public void LoadStage(int stageNumber, bool resume)
        {
            int index = stageNumber - 1;

            if (dataList == null || dataList.stageList == null || index < 0 || index >= dataList.stageList.Count)
            {
                Debug.LogError("로드 실패");
                return;
            }

            if (!IsStageUnlocked(stageNumber)) return;

            bool supportsResume = BattleResume.Supports(dataList.stageList[index]);   // 무한 웨이브 스테이지는 이어하기 없음
            pendingResume = resume && supportsResume ? BattleResume.Get(stageNumber) : null;
            if (pendingResume == null)
                BattleResume.Discard(ownedItemList, stageNumber);   // 새로하기(재시작 포함): 이전 기록 정리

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
            pendingResume = null;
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
            // 이어하기를 저장하는 전투는 보유 아이템 대신 복사본을 쓴다 (이어하기면 이미 쓴 개수만큼 빼고 시작)
            // 튜토리얼·무한 웨이브는 저장하지 않으므로 보유 아이템을 바로 쓴다
            bool recordable = !IsTutorial && BattleResume.Supports(CurrentStageData);
            var battleItems = recordable
                ? BattleResume.CreateBattleInventory(ownedItemList, pendingResume?.usedItems)
                : ownedItemList;
            BattleItemManager.Instance?.Init(battleItems);
            var waveManager = JJBWaveManager.Instance;
            if (waveManager != null)
            {
                waveManager.Init(CurrentStageData, pendingResume?.battleCoins);
                waveManager.WaveCompleted += UnlockNextStage;

                if (recordable)
                {
                    var recorder = new GameObject(nameof(BattleResumeRecorder)).AddComponent<BattleResumeRecorder>();
                    recorder.Begin(CurrentStageNum, ownedItemList, battleItems, pendingResume);
                }
            }
            pendingResume = null;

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
