using System;
using System.Collections;
using _KTH._02_Scripts.CoreLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _KTH._02_Scripts.Loading
{
    public class LoadManager : MonoSingleton<LoadManager>
    {
        [Header("Data")]
        [SerializeField] private StageDataList dataList;

        [Header("Scenes")]
        [SerializeField] private string _loadingSceneName = "LoadingScene";
        [SerializeField] private string _combatSceneName = "CombatScene";

        public int CurrentStageNum { get; private set; }
        public StageData CurrentStageData { get; private set; }

        public event Action<float> OnProgressChanged;

        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(gameObject);
        }

        public void LoadStage(int stageNumber)
        {
            int index = stageNumber - 1;

            if (dataList == null || dataList.stageList == null || index < 0 || index >= dataList.stageList.Count)
            {
                Debug.LogError("로드 실패");
                return;
            }

            CurrentStageNum = stageNumber;
            CurrentStageData = dataList.stageList[index];
            SceneManager.LoadScene(_loadingSceneName);
        }

        public void StartLoadingProcess()
        {
            StartCoroutine(CoLoadBattleScene());
        }

        private IEnumerator CoLoadBattleScene()
        {
            OnProgressChanged?.Invoke(0f);

            AsyncOperation op = SceneManager.LoadSceneAsync(_combatSceneName);
            op.allowSceneActivation = false;

            while (op.progress < 0.9f)
            {
                OnProgressChanged?.Invoke(op.progress);
                yield return null;
            }

            op.allowSceneActivation = true;

            while (!op.isDone)
            {
                yield return null;
            }

            OnProgressChanged?.Invoke(1.0f);
        }
    }
}
