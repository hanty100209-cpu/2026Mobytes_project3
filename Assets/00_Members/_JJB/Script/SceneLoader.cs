using System;
using System.Collections.Generic;
using _00_Members._JJB.Script.Resource;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _00_Members._JJB.Script
{
    public class SceneLoader : MonoBehaviour
    {
        [SerializeField] private string mainSceneName = "Main 1";

        private bool isLoading;
        
        public void LoadScene()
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

                AsyncOperation loadOp = SceneManager.LoadSceneAsync(mainSceneName);

                if (loadOp != null)
                {
                    await loadOp;
                }
            }
            catch (OperationCanceledException)
            {
                isLoading = false;
            }
        }
    }
}