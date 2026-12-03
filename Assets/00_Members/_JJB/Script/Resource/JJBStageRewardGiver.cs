using System;
using System.Collections.Generic;
using UnityEngine;

namespace _00_Members._JJB.Script.Resource
{
    public class JJBStageRewardGiver : MonoBehaviour
    {
        [SerializeField] private ResourceTypeList resourceTypeList;
        [SerializeField] private List<ResourceReward> rewards = new();

        private JJBWaveManager waveManager;
        private ResourceManager resourceManager;
        
        public event Action<IReadOnlyList<ResourceReward>> OnRewardGranted;

        private bool hasGranted;

        private void OnValidate()
        {
            SyncWithResourceTypeList();
        }
        
        private void Start()
        {
            waveManager = JJBWaveManager.Instance;
            resourceManager = ResourceManager.Instance;

            if (waveManager != null)
            {
                waveManager.WaveCompleted += HandleWaveCompleted;
            }
        }
        
        private void OnDestroy()
        {
            if (waveManager != null)
            {
                waveManager.WaveCompleted -= HandleWaveCompleted;
            }
        }
        
        private void HandleWaveCompleted(bool isVictory)
        {
            Debug.Log("들어옴");
            if (!isVictory || hasGranted)
            {
                return;
            }

            GrantRewards();
        }

        public void GrantRewards()
        {
            ResourceManager targetManager = resourceManager != null ? resourceManager : ResourceManager.Instance;

            if (targetManager == null)
            {
                return;
            }

            hasGranted = true;

            foreach (ResourceReward reward in rewards)
            {
                if (reward.resourceType == null || reward.amount <= 0)
                {
                    continue;
                }

                if (!targetManager.TryAddAndSaveResource(reward.resourceType, reward.amount))
                {
                    targetManager.AddResource(reward.resourceType, reward.amount);
                }
            }

            OnRewardGranted?.Invoke(rewards);
        }

        private void SyncWithResourceTypeList()
        {
            if (resourceTypeList == null || resourceTypeList.list == null)
            {
                return;
            }

            Dictionary<ResourceType, int> savedAmounts = new();

            foreach (ResourceReward entry in rewards)
            {
                if (entry.resourceType != null && !savedAmounts.ContainsKey(entry.resourceType))
                {
                    savedAmounts[entry.resourceType] = entry.amount;
                }
            }

            rewards.Clear();

            foreach (ResourceType type in resourceTypeList.list)
            {
                if (type == null)
                {
                    continue;
                }

                savedAmounts.TryGetValue(type, out int amount);
                rewards.Add(new ResourceReward { resourceType = type, amount = amount });
            }
        }
    }
}