using System;
using UnityEngine;

namespace _KTH._02_Scripts.Test
{
    public class CombatTest : MonoBehaviour
    {
        private void Start()
        {
            SaveClearReward(300);
        }

        [SerializeField] private ResourceType mainCoin;
        private bool rewardSaved;

        public void SaveClearReward(int rewardAmount)
        {
            if (rewardSaved || rewardAmount <= 0) return;

            var saveManager = SaveManager.Instance;
            var data = saveManager.CurrentData;
            string key = mainCoin.MainBalanceSaveKey;
            int previousAmount = data.Get(key, mainCoin.initValue);

            data.Set(key, previousAmount + rewardAmount);

            try
            {
                saveManager.Save();
                rewardSaved = true;
            }
            catch
            {
                data.Set(key, previousAmount);
                throw;
            }
        }
    }
}