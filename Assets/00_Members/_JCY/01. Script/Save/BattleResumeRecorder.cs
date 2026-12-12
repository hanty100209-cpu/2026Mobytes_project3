using _00_Members._JJB.Script;
using _00_Members._JJB.Script.Statistics;
using _JHY.Scripts;
using _KTH._02_Scripts.Loading;
using _KTH._02_Scripts.Shop;
using UnityEngine;

namespace _00_Members._JCY.Save
{
    // 전투 씬에서 웨이브 시작 시점마다 이어하기 기록을 남기고, 승리·패배 시 기록을 정리한다.
    // LoadManager가 로딩 끝에 코드로 만들어 붙인다 (씬에 직접 둘 필요 없음).
    public class BattleResumeRecorder : MonoBehaviour
    {
        private int stageNum;
        private ShopItemListSO owned;
        private ShopItemListSO battleItems;
        private JJBWaveManager waveManager;
        private JJBCombatStateMachine stateMachine;
        private Tower tower;
        private CombatStatsTracker stats;
        private bool finished;

        public void Begin(int stage, ShopItemListSO ownedItems, ShopItemListSO battleInventory, BattleResumeData resume)
        {
            stageNum = stage;
            owned = ownedItems;
            battleItems = battleInventory;
            waveManager = JJBWaveManager.Instance;
            stateMachine = FindAnyObjectByType<JJBCombatStateMachine>();
            tower = FindAnyObjectByType<Tower>();
            stats = FindAnyObjectByType<CombatStatsTracker>();

            if (resume != null)
                Restore(resume);

            waveManager.OnWaveCleared += HandleWaveCleared;
            if (stateMachine != null)
                stateMachine.OnStateChanged += HandleStateChanged;

            Record();   // 첫 웨이브(또는 이어한 웨이브) 시작 시점 기록
        }

        private void OnDestroy()
        {
            if (waveManager != null)
                waveManager.OnWaveCleared -= HandleWaveCleared;
            if (stateMachine != null)
                stateMachine.OnStateChanged -= HandleStateChanged;
        }

        private void Restore(BattleResumeData resume)
        {
            waveManager.SetWaveIndex(resume.waveIndex);

            if (tower != null && tower.HealthCompo != null && resume.coreHealth > 0)
                tower.HealthCompo.Health = resume.coreHealth;

            var stage = LoadManager.Instance.CurrentStageData;
            if (stats != null && stage != null && stage.unitDataList != null)
                stats.Import(resume, stage.unitDataList.unitList);
        }

        private void HandleWaveCleared(int stage, int wave)
        {
            if (!finished)
                Record();
        }

        private void HandleStateChanged(JJBCombatState state)
        {
            if (finished || (state != JJBCombatState.GameWin && state != JJBCombatState.GameLose))
                return;

            finished = true;
            BattleResume.ApplyResult(owned, battleItems);
            BattleResume.Clear();   // 안에서 저장까지 함
        }

        private void Record()
        {
            var record = new BattleResumeData
            {
                stageNum = stageNum,
                battleCoins = ResourceManager.Instance.BattleCoins,
                waveIndex = waveManager.CurrentWaveNumber - 1,
                coreHealth = tower != null && tower.HealthCompo != null ? tower.HealthCompo.Health : 0,
                usedItems = BattleResume.GetUsed(owned, battleItems)
            };

            if (stats != null)
                stats.Export(record);

            BattleResume.Write(record);
        }
    }
}
