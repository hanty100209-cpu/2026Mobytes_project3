using System;
using System.Collections.Generic;
using _01_Scripts.UI;
using _KTH._02_Scripts;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.Data;
using UnityEngine;

public class ResourceManager : MonoSingleton<ResourceManager>, ISaveable
{
    [SerializeField] private ResourceTypeList _rList;
    private readonly Dictionary<ResourceType, int> resourceAmountDict = new();
    public event Action OnResourceAmountChanged;

    [SerializeField] private ResourceUI resourceUI;
    [SerializeField] private bool persistBalance;

    private SaveManager saveManager;

    public ResourceTypeList ResourceTypeList => _rList;
    
    protected override void Awake()
    {
        base.Awake();
        
        SetResourcesAmountDict();

        if (!persistBalance) return;

        saveManager = SaveManager.Instance;
        saveManager.Register(this);
        Load(saveManager.CurrentData);
    }

    protected override void OnDestroy()
    {
        saveManager?.Unregister(this);
    }
    
    private void SetResourcesAmountDict()
    {
        _rList.list.ForEach(t => resourceAmountDict[t] = t.initValue);
    }
    
    public bool TryAddAndSaveResource(ResourceType type, int amount)
    {
        if (saveManager == null || type == null ||
            amount <= 0 || !resourceAmountDict.ContainsKey(type))
            return false;

        AddResource(type, amount);
        saveManager.Save();
        return true;
    }
    
    // CombatList has one local currency. Never charge the lobby wallet.
    private ResourceType BattleCoin => !persistBalance && _rList.list.Count == 1 ? _rList.list[0] : null;
    public int BattleCoins => BattleCoin == null ? 0 : GetResourceAmount(BattleCoin);
    public void SetBattleCoins(int amount)
    {
        if (BattleCoin == null) return;
        resourceAmountDict[BattleCoin] = Mathf.Max(0, amount);
        OnResourceAmountChanged?.Invoke();
    }

    public void AddBattleCoins(int amount) => AddResource(BattleCoin, amount);
    public bool SpendBattleCoins(int price) => TrySpendResource(BattleCoin, price);

    public bool TrySpendResource(ResourceType type, int price)
    {
        if (type == null || price < 0)
            return false;

        if (!resourceAmountDict.TryGetValue(type, out int balance) || balance < price)
            return false;

        resourceAmountDict[type] = balance - price;
        OnResourceAmountChanged?.Invoke();
        return true;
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

    public void Save(SaveData data)
    {
        foreach (var entry in resourceAmountDict)
            data.Set(entry.Key.MainBalanceSaveKey, entry.Value);
    }

    public void Load(SaveData data)
    {
        _rList.list.ForEach(r => resourceAmountDict[r] = data.Get(r.MainBalanceSaveKey, r.initValue));
        ResetCoinOnce(data);
        OnResourceAmountChanged?.Invoke();
    }

    // 예전 저장 데이터에 남은 Coin(100만)을 딱 한 번만 initValue(300)로 되돌린다.
    private const string CoinResetSaveKey = "main.resource.migration.coinReset.v1";

    private void ResetCoinOnce(SaveData data)
    {
        if (data.Has(CoinResetSaveKey)) return;

        foreach (var r in _rList.list)
        {
            if (r == null || r.resourceName != "Coin") continue;
            resourceAmountDict[r] = r.initValue;
            data.Set(r.MainBalanceSaveKey, r.initValue);
        }

        data.Set(CoinResetSaveKey, true);
    }
}