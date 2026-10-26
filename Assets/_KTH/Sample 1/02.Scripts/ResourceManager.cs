using System;
using System.Collections.Generic;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts
{
    [Serializable]
    public struct ResourceCost
    {
        public ResourceTypeSO resourceType;
        [Min(0)] public int amount;
    }

    public class ResourceManager : MonoBehaviour
    {
        public static ResourceManager Instance { get; private set; }
        [SerializeField] private ResourceTypeListSO _rList;
        private readonly Dictionary<ResourceTypeSO, int> resourceAmountDict = new();
        public event Action OnResourceAmountChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (_rList == null || _rList.list == null)
            {
                Debug.LogError("ResourceTypeListSO를 연결하세요.", this);
                return;
            }
            foreach (var type in _rList.list)
                if (type != null) resourceAmountDict[type] = 0;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public int GetResourceAmount(ResourceTypeSO type)
        {
            return type != null && resourceAmountDict.TryGetValue(type, out int amount) ? amount : 0;
        }

        public void AddResource(ResourceTypeSO type, int amount)
        {
            if (type == null ||  amount <= 0) return;
            resourceAmountDict[type] += amount;
            OnResourceAmountChanged?.Invoke();
        }

        public bool CanAfford(ResourceTypeSO type, int amount)
        {
            return type != null && amount >= 0 &&
                   resourceAmountDict.TryGetValue(type, out int available) && available >= amount;
        }

        public bool TrySpend(ResourceTypeSO type, int amount)
        {
            if (!CanAfford(type, amount)) return false;
            if (amount == 0) return true;
            resourceAmountDict[type] -= amount;
            OnResourceAmountChanged?.Invoke();
            return true;
        }

        public bool CanAfford(ResourceCost[] costs)
        {
            return TryGetTotals(costs, out _);
        }

        public bool TrySpend(ResourceCost[] costs)
        {
            if (!TryGetTotals(costs, out var totals)) return false;
            bool changed = false;
            foreach (var cost in totals)
            {
                resourceAmountDict[cost.Key] -= cost.Value;
                changed |= cost.Value > 0;
            }
            if (changed) OnResourceAmountChanged?.Invoke();
            return true;
        }

        private bool TryGetTotals(ResourceCost[] costs, out Dictionary<ResourceTypeSO, int> totals)
        {
            totals = new Dictionary<ResourceTypeSO, int>();
            if (costs == null) return false;
            foreach (var cost in costs)
            {
                if (cost.resourceType == null || cost.amount < 0 ||
                    !resourceAmountDict.ContainsKey(cost.resourceType)) return false;
                totals.TryGetValue(cost.resourceType, out int previous);
                long total = (long)previous + cost.amount;
                if (total > resourceAmountDict[cost.resourceType]) return false;
                totals[cost.resourceType] = (int)total;
            }
            return true;
        }
    }
}
