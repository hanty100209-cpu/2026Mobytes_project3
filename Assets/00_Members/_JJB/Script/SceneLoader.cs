using System;
using _KTH._02_Scripts;
using UnityEngine;
using _KTH._02_Scripts.Combat;
using UnityEngine.SceneManagement;

namespace _00_Members._JJB.Script
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private string mainSceneName = "Main 1";

        private bool isLoading;
        private static int pendingVictoryCoins;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPendingReward() => pendingVictoryCoins = 0;

        public static int TakeVictoryCoins()
        {
            int coins = pendingVictoryCoins;
            pendingVictoryCoins = 0;
            return coins;
        }
        
        public void LoadScene()
        {
            if (isLoading)
            {
                return;
            }
            
            isLoading = true;
            var tracker = CombatRewardTracker.Instance;
            
            if (JJBWaveManager.Instance != null && JJBWaveManager.Instance.IsInfinite && tracker != null)
            {
                tracker.Settle(false);
                SaveManager.Instance.Save();
            }
            
            pendingVictoryCoins = tracker != null ? tracker.VictoryCoins : 0;
            _ = LoadMainSceneAsync();
        }

        private async Awaitable LoadMainSceneAsync()
        {
            try
            {
                Time.timeScale = 1f;

                AsyncOperation loadOp = SceneManager.LoadSceneAsync(mainSceneName);

                if (loadOp != null)
                {
                    await loadOp;
                    return;
                }
            }
            catch (OperationCanceledException)
            {
            }

            pendingVictoryCoins = 0;
            isLoading = false;
        }
    }
}
