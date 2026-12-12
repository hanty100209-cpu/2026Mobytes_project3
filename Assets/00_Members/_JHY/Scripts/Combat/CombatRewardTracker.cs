using _00_Members._JJB.Script;
using _JHY.Scripts;
using _KTH._02_Scripts.CoreLib;
using UnityEngine;

namespace _KTH._02_Scripts.Combat
{
    public class CombatRewardTracker : MonoSingleton<CombatRewardTracker>
    {
        [SerializeField] private ResourceType coinType; 

        private int earnedCoin;
        private bool settled;

        private JJBWaveManager waveManager;
        private JHY_HealthModule towerHealth;

        public int EarnedCoin => earnedCoin;
        public int VictoryCoins { get; private set; }

        private void Start()
        {
            waveManager = FindFirstObjectByType<JJBWaveManager>();
            if (waveManager != null)
                waveManager.WaveCompleted += HandleWaveCompleted;

            var tower = FindFirstObjectByType<Tower>();
            if (tower != null)
            {
                towerHealth = tower.HealthCompo;
                if (towerHealth != null)
                    towerHealth.OnDead += Settle;
            }
        }

        protected override void OnDestroy()
        {
            if (waveManager != null)
                waveManager.WaveCompleted -= HandleWaveCompleted;
            if (towerHealth != null)
                towerHealth.OnDead -= Settle;

            base.OnDestroy();
        }

        public void Add(int amount)
        {
            if (settled || amount <= 0) return;
            earnedCoin += amount;
        }

        private void HandleWaveCompleted(bool isVictory)
        {
            if (!settled && isVictory && coinType != null)
                VictoryCoins = earnedCoin;
            Settle();
        }

        private void Settle()
        {
            if (settled) return;
            settled = true;

            if (earnedCoin <= 0) return;

            if (coinType == null) return;
          
            var saveManager = SaveManager.Instance;
            var data = saveManager.CurrentData;
            string key = coinType.MainBalanceSaveKey;

            data.Set(key, data.Get(key, coinType.initValue) + earnedCoin);
            saveManager.Save();
        }
    }
}
