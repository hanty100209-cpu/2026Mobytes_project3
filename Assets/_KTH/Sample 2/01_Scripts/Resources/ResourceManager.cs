using System;
using System.Collections.Generic;
using _KTH.Sample_2._01_Scripts.Buildings;
using UnityEngine;

namespace _KTH.Sample_2._01_Scripts.Resources
{
    public class ResourceManager : MonoBehaviour
    {
        // 내가 보유하고 있는 자원 관리
        public static ResourceManager Instance;
        [SerializeField] private ResourceTypeListSO _rList;
        private readonly Dictionary<ResourceTypeSO, int> resourceAmountDict = new();

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            SetResourcesDict();
        }

        public event Action OnResourceAmountChanged;

        private void SetResourcesDict()
        {
            foreach (var t in _rList.list)
                //resourceAmountDict.Add(t, 0);
                resourceAmountDict[t] = 0;
        }

        public void AddResource(ResourceTypeSO resourceType, int amount)
        {
            resourceAmountDict[resourceType] += amount;
            OnResourceAmountChanged?.Invoke();
        }

        public int GetResourceAmount(ResourceTypeSO resourceType)
        {
            return resourceAmountDict[resourceType];
        }

        public bool CanAford(BuildingCost[] costs)
        {
            foreach (var c in costs)
                if (resourceAmountDict[c.resourceType] < c.cost)
                    return false;

            return true;
        }

        public bool CanAffordGold(ResourceTypeSO resourceType, int repairCost)
        {
            if (resourceAmountDict[resourceType] < repairCost)
                return false;

            resourceAmountDict[resourceType] -= repairCost;

            return true;
        }

        public void SpendBuilding(BuildingCost[] costs)
        {
            foreach (var c in costs) resourceAmountDict[c.resourceType] -= c.cost;
            OnResourceAmountChanged?.Invoke();
        }
    }
}