using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units;
using _JHY.Scripts;
using _KTH._02_Scripts.Loading;
using UnityEngine;

namespace _00_Members._JJB.Script
{
    public sealed class BattleQuestReporter : MonoBehaviour
    {
        [SerializeField] private JJBWaveManager waveManager;
        [SerializeField] private Category clearWaveCategory;
        [SerializeField] private TaskTarget anyTarget;
        [SerializeField] private Category stageClearCategory;
        [SerializeField] private Category noCoreDamageCategory;
        [SerializeField] private Category wallUnitsCategory;
        [SerializeField] private Category rolesCategory;
        [SerializeField] private JHY_HealthModule coreHealth;
        [SerializeField] private JJBEnemySpawner enemySpawner;
        [SerializeField] private Category killEnemyCategory;
        [SerializeField] private Category killEnemyInStageCategory;

        private readonly HashSet<Role> deployedRoles = new();
        private bool trackingWave;
        private bool coreTookDamage;
        private int loadedStage;
        private QuestSystem pendingKillProgress;

        private void OnEnable()
        {
            waveManager.WaveBeginning += BeginWave;
            waveManager.WaveCompleted += ReportWaveClear;
            coreHealth.OnDamaged += MarkCoreDamage;
            if (enemySpawner != null)
                enemySpawner.EnemyKilled += ReportEnemyKill;
        }

        private void OnDisable()
        {
            waveManager.WaveBeginning -= BeginWave;
            waveManager.WaveCompleted -= ReportWaveClear;
            coreHealth.OnDamaged -= MarkCoreDamage;
            if (enemySpawner != null)
                enemySpawner.EnemyKilled -= ReportEnemyKill;
            trackingWave = false;
            if (pendingKillProgress != null)
                pendingKillProgress.Save();
            pendingKillProgress = null;
        }

        private void BeginWave()
        {
            coreTookDamage = false;
            var loader = FindAnyObjectByType<LoadManager>();
            trackingWave = loader == null || !loader.IsTutorial;
            if (!trackingWave) return;
            loadedStage = loader != null && loader.CurrentStageNum > 0
                ? loader.CurrentStageNum : waveManager.CurrentStageNumber;
        }

        private void ReportEnemyKill()
        {
            if (!trackingWave || coreHealth.IsDead) return;

            var quests = QuestSystem.Instance;
            quests.ReceiveReport(killEnemyCategory, anyTarget, 1);
            quests.ReceiveReport(killEnemyInStageCategory.CodeName, loadedStage, 1);
            pendingKillProgress = quests;
        }

        private void MarkCoreDamage()
        {
            if (trackingWave)
                coreTookDamage = true;
        }

        // 마지막 웨이브도 포함한다. false는 패배가 아니라 다음 웨이브가 있다는 뜻이다.
        private void ReportWaveClear(bool isLastWave)
        {
            if (!trackingWave) return;
            trackingWave = false;
            if (coreHealth.IsDead) return;

            var quests = QuestSystem.Instance;
            quests.ReceiveReport(clearWaveCategory, anyTarget, 1);
            quests.ReceiveReport(stageClearCategory.CodeName, loadedStage, 1);
            if (!coreTookDamage)
                quests.ReceiveReport(noCoreDamageCategory, anyTarget, 1);

            deployedRoles.Clear();
            int wallUnits = 0;
            foreach (var unit in FindObjectsByType<Unit>(FindObjectsSortMode.None))
            {
                if (!unit.isActiveAndEnabled || unit.Data == null || !unit.Data.IsUnit) continue;

                deployedRoles.Add(unit.Data.Role);
                if (unit.GetComponentInChildren<UnitChangeWall_HTY>() != null)
                    wallUnits++;
            }

            if (wallUnits >= 5)
                quests.ReceiveReport(wallUnitsCategory.CodeName, 5, 1);
            if (deployedRoles.Contains(Role.Tank) && deployedRoles.Contains(Role.MeleeDealer) &&
                deployedRoles.Contains(Role.RangedDealer) && deployedRoles.Contains(Role.Support))
                quests.ReceiveReport(rolesCategory.CodeName, 4, 1);

            quests.Save();
            pendingKillProgress = null;
        }
    }
}
