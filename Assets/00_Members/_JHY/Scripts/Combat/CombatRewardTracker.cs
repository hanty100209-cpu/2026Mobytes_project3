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
        private bool recordedBattle;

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
                    towerHealth.OnDead += HandleDefeat;
            }
        }

        protected override void OnDestroy()
        {
            if (waveManager != null)
                waveManager.WaveCompleted -= HandleWaveCompleted;
            if (towerHealth != null)
                towerHealth.OnDead -= HandleDefeat;

            base.OnDestroy();
        }

        public void Add(int amount)
        {
            if (settled || amount <= 0) return;
            earnedCoin += Mathf.Min(amount, int.MaxValue - earnedCoin);
        }

        internal void BeginRecordedBattle(int savedGold)
        {
            recordedBattle = true;
            earnedCoin = Mathf.Max(0, savedGold);
        }

        // 이어하기 기록이 없는 튜토리얼 등은 마지막 웨이브 또는 기지 파괴 시 직접 정산한다.
        private void HandleWaveCompleted(bool isVictory)
        {
            if (!recordedBattle && isVictory) Settle(true);
        }

        private void HandleDefeat()
        {
            if (!recordedBattle) Settle(false);
        }

        internal void Settle(bool victory)
        {
            if (settled) return;
            settled = true;

            if (earnedCoin <= 0 || coinType == null) return;
          
            var saveManager = SaveManager.Instance;
            var data = saveManager.CurrentData;
            string key = coinType.MainBalanceSaveKey;
            int balance = data.Get(key, coinType.initValue);
            earnedCoin = (int)System.Math.Min(earnedCoin, (long)int.MaxValue - balance);
            data.Set(key, balance + earnedCoin);
            if (victory) VictoryCoins = earnedCoin;

            // 일반 전투는 기록을 지울 때 보상과 남은 아이템까지 한 번에 저장한다.
            if (!recordedBattle) saveManager.Save();
        }
    }
}
