using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using _00_Members._KTH._02_Scripts.UI;
using _KTH._02_Scripts;
using NUnit.Framework;
using UnityEngine;

public class CharactorCollector : MonoBehaviour
{
    [SerializeField] private CharacterListUI _characterListUI;
    public List<CharacterCardUI> allCharactors;

    private readonly Dictionary<int, OwnedUnitProgress> ownedUnits = new();

    public void Collect(UnitDataSO unit)
    {
        if (ownedUnits.TryGetValue(unit.ID, out var progress))
        {
            progress.duplicationCount++;
            RefreshOwnedCard(unit);
            return;
        }

        RegisterOwnedUnit(unit);
    }
    
    
    public void RegisterOwnedUnit(UnitDataSO unit)
    {
        if (!ownedUnits.ContainsKey(unit.ID))
            ownedUnits.Add(unit.ID, new OwnedUnitProgress());

        RefreshOwnedCard(unit);
    }

    private void RefreshOwnedCard(UnitDataSO unit)
    {
        int stage = GetEnhancementStage(unit.ID);
        bool canEnhance = CanEnhance(unit);

        foreach (var card in allCharactors)
        {
            if (card == null || card.unit == null || card.unit.ID != unit.ID)
                continue;

            card.Collect();
            card.SetEnhancementState(stage, canEnhance);
        }
    }
    
    public int GetDuplicateCount(int unitId)
    {
        if (ownedUnits.TryGetValue(unitId, out var progress))
            return progress.duplicationCount;

        return 0;
    }
    
    #region Enhance

    public int requiredDuplicates = 1;
    public int GetRequiredDuplicates(UnitDataSO unit)
    {
        if (unit == null || unit.Enhancement == null)
            return 0;

        int nextStage = GetEnhancementStage(unit.ID) + 1;

        foreach (var stage in unit.Enhancement.Stages)
        {
            if (stage.number == nextStage)
                return stage.requiredDuplicates;
        }

        return 0;
    }

    public bool CanEnhance(UnitDataSO unit)
    {
        if (unit == null || unit.Enhancement == null ||
            !ownedUnits.TryGetValue(unit.ID, out var progress) ||
            progress.duplicationCount < requiredDuplicates)
            return false;

        foreach (var stage in unit.Enhancement.Stages)
        {
            if (stage.number == progress.enhancementStage + 1)
                return true;
        }

        return false;
    }

    public bool TryEnhance(UnitDataSO unit)
    {
        if (!CanEnhance(unit))
            return false;

        var progress = ownedUnits[unit.ID];
        progress.duplicationCount -= requiredDuplicates;
        progress.enhancementStage++;
        if (unit.IsUnit)
            unit.SetEnhancementStage(progress.enhancementStage);
        RefreshOwnedCard(unit);
        return true;
    }
    
    public int GetEnhancementStage(int unitId)
    {
        if (ownedUnits.TryGetValue(unitId, out var progress))
            return progress.enhancementStage;

        return 0;
    }
    #endregion
}
