using System;
using System.Collections.Generic;
using _KTH._02_Scripts.CoreLib;
using UnityEngine;

public class ResourceManager : MonoSingleton<ResourceManager>
{
    [SerializeField] private ResourceTypeList _rList;
    private readonly Dictionary<ResourceType, int> resourceAmountDict = new();

    public event Action OnResourceAmountChanged;

    protected override void Awake()
    {
        base.Awake();
        SetResourcesAmountDict();
    }

    private void SetResourcesAmountDict()
    {
        _rList.list.ForEach(t => resourceAmountDict[t] = 0);
    }

    public void AddResource(ResourceType resourceType, int amount)
    {
        if (resourceType == null || amount <= 0) return;

        resourceAmountDict[resourceType] += amount;
        OnResourceAmountChanged?.Invoke();
    }

    public int GetResourceAmount(ResourceType resourceType)
    {
        return resourceAmountDict[resourceType];
    }

    public bool CanAfford(BuildingCost[] costs)
    {
        if (costs == null) return true;

        foreach (var c in costs)
        {
            if (c.resourceType == null) continue;
            if (GetResourceAmount(c.resourceType) < c.cost)
                return false;
        }

        return true;
    }

    public bool TrySpendBuilding(BuildingCost[] costs)
    {
        if (!CanAfford(costs)) return false;
        foreach (var c in costs)
            resourceAmountDict[c.resourceType] -= c.cost;
        OnResourceAmountChanged?.Invoke();
        return true;
    }

    public void SpendBuilding(BuildingCost[] costs)
    {
        TrySpendBuilding(costs);
    }
}