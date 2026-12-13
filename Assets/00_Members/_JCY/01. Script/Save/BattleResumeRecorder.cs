using System.Collections.Generic;
using System.Linq;
using _KTH._02_Scripts.Byproduct;
using _00_Members._KTH._02_Scripts.Units;
using _00_Members._JJB.Script;
using _00_Members._JJB.Script.Statistics;
using _00_Members._KTH._02_Scripts.Data;
using _JHY.Scripts;
using _KTH._02_Scripts.Combat;
using _KTH._02_Scripts.Loading;
using _KTH._02_Scripts.Shop;
using UnityEngine;

namespace _00_Members._JCY.Save
{
    // 전투 씬에서 웨이브 시작·클리어 시점마다 이어하기 기록을 남기고, 승리·패배 시 기록을 정리한다.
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
        private CombatRewardTracker rewards;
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
            rewards = FindAnyObjectByType<CombatRewardTracker>();
            if (stateMachine != null && rewards != null)
                rewards.BeginRecordedBattle(resume?.earnedGold ?? 0);

            if (resume != null)
                Restore(resume);

            ByProductPickUp.Absorbed += SaveBuffs;
            waveManager.WaveBeginning += HandleWaveBeginning;
            waveManager.OnWaveCleared += HandleWaveCleared;
            if (stateMachine != null)
                stateMachine.OnStateChanged += HandleStateChanged;

            Record();   // 첫 웨이브(또는 이어한 웨이브) 선택 단계 기록
        }

        private void SaveBuffs(Unit unit)
        {
            if (finished || unit.Data == null) return;
            var record = BattleResume.Get(stageNum);
            var saved = record?.placements?.Find(p => p.isUnit && p.unitName == unit.Data.name);
            if (saved == null)
            {
                if (stateMachine != null && stateMachine.State == JJBCombatState.Selection) Record();
                return;
            }

            saved.absorbed = unit.AbsorbedByproduct;
            saved.buffs = unit.GetBuffIds();
            BattleResume.Write(record);
        }

        private void OnDestroy()
        {
            ByProductPickUp.Absorbed -= SaveBuffs;
            if (waveManager != null)
            {
                waveManager.WaveBeginning -= HandleWaveBeginning;
                waveManager.OnWaveCleared -= HandleWaveCleared;
            }
            if (stateMachine != null)
                stateMachine.OnStateChanged -= HandleStateChanged;
        }

        private void Restore(BattleResumeData resume)
        {
            waveManager.SetWaveIndex(resume.waveIndex);

            if (tower != null && tower.HealthCompo != null && resume.coreHealth > 0)
            {
                tower.HealthCompo.Health = resume.coreHealth;
                tower.GetComponent<JJBTowerHealthBarUI>()?.RefreshImmediate();
            }

            var stage = LoadManager.Instance.CurrentStageData;
            if (stats != null && stage != null && stage.unitDataList != null)
                stats.Import(resume, stage.unitDataList.unitList);

            RestorePlacements(stage, resume.placements);
        }

        // 벽을 먼저 놓고, 그 위에 캐릭터를 놓는다
        private void RestorePlacements(StageData stage, List<PlacementSave> placements)
        {
            if (stage == null || placements == null || placements.Count == 0) return;

            var spawner = SpawnManager_HTY.Instance;
            var checkTile = spawner != null && spawner._checkTile != null
                ? spawner._checkTile
                : FindAnyObjectByType<TileCheckSpawn_HTY>();
            if (checkTile == null) return;

            foreach (var placement in placements.OrderBy(p => p.isUnit ? 1 : 0))
            {
                var data = FindUnitData(stage, placement.unitName);
                if (data == null || !checkTile.RestorePlacement(data, new Vector2Int(placement.x, placement.y)))
                    Debug.LogWarning($"배치 복원 실패: {placement.unitName} ({placement.x}, {placement.y})");
            }

            foreach (var marker in FindObjectsByType<PlacedUnitMarker_JCY>(FindObjectsSortMode.None))
            {
                if (!marker.TryGetComponent<Unit>(out var unit)) continue;
                var saved = placements.FirstOrDefault(p => p.isUnit && p.unitName == marker.Data.name);
                if (saved != null) unit.AbsorbByproduct(saved.absorbed, saved.buffs);
            }

            Utility_HTY.Instance.BakeNav();
        }

        private static UnitDataSO FindUnitData(StageData stage, string unitName)
        {
            if (stage.wall != null && stage.wall.name == unitName)
                return stage.wall;

            if (stage.unitDataList == null || stage.unitDataList.unitList == null)
                return null;

            return stage.unitDataList.unitList.FirstOrDefault(u => u != null && u.name == unitName);
        }

        private List<PlacementSave> CollectPlacements()
        {
            var list = new List<PlacementSave>();
            foreach (var marker in FindObjectsByType<PlacedUnitMarker_JCY>(FindObjectsSortMode.None))
            {
                if (marker == null || marker.Data == null) continue;

                var anchor = marker.Anchor;
                var unit = marker.GetComponent<Unit>();
                list.Add(new PlacementSave
                {
                    unitName = marker.Data.name,
                    absorbed = unit != null ? unit.AbsorbedByproduct : 0,
                    buffs = unit != null ? unit.GetBuffIds() : null,
                    isUnit = marker.Data.IsUnit,
                    x = anchor.x,
                    y = anchor.y
                });
            }
            return list;
        }

        // 웨이브 시작 버튼을 누른 순간: 배치가 끝난 상태를 저장
        private void HandleWaveBeginning()
        {
            if (!finished)
                Record();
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
            if (rewards != null)
                rewards.Settle(state == JJBCombatState.GameWin);
            BattleResume.Clear(stageNum);   // 안에서 저장까지 함
        }

        private void Record()
        {
            BattleResume.ApplyResult(owned, battleItems);
            var record = new BattleResumeData
            {
                stageNum = stageNum,
                battleCoins = ResourceManager.Instance.BattleCoins,
                earnedGold = rewards != null ? rewards.EarnedCoin : 0,
                waveIndex = waveManager.CurrentWaveNumber - 1,
                coreHealth = tower != null && tower.HealthCompo != null ? tower.HealthCompo.Health : 0,
                placements = CollectPlacements()
            };

            if (stats != null)
                stats.Export(record);

            BattleResume.Write(record);
        }
    }
}
