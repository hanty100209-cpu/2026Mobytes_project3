using System;
using System.Collections.Generic;
using _00_Members._JJB.Script.Resource;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _00_Members._JJB.Script
{
    public class MainSceneLoader : MonoBehaviour
    {
        [SerializeField] private JJBStageRewardGiver rewardGiver;
        [SerializeField] private string mainSceneName = "Main 1";
        [SerializeField] private float delayBeforeLoad = 1f;

        private bool isLoading;

        private void OnEnable()
        {
            if (rewardGiver != null)
            {
                rewardGiver.OnRewardGranted += HandleRewardGranted;
            }
        }

        private void OnDisable()
        {
            if (rewardGiver != null)
            {
                rewardGiver.OnRewardGranted -= HandleRewardGranted;
            }
        }

        private void HandleRewardGranted(IReadOnlyList<ResourceReward> rewards)
        {
            if (isLoading)
            {
                return;
            }

            isLoading = true;
            _ = LoadMainSceneAsync();
        }

        private async Awaitable LoadMainSceneAsync()
        {
            try
            {
                Time.timeScale = 1f;

                if (delayBeforeLoad > 0f)
                {
                    await Awaitable.WaitForSecondsAsync(delayBeforeLoad, destroyCancellationToken);
                }

                AsyncOperation loadOp = SceneManager.LoadSceneAsync(mainSceneName);

                if (loadOp != null)
                {
                    await loadOp;
                }
            }
            catch (OperationCanceledException)
            {
            }
        }
    }
}