using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using _00_Members._KTH._02_Scripts.UI;
using _KTH._02_Scripts;
using _KTH._02_Scripts.Data;
using UnityEngine;

public class CharactorCollector : MonoBehaviour, ISaveable
{
    private const string SaveKey = "OwnedUnits";

    [SerializeField] private CharacterListUI _characterListUI;
    [SerializeField] private Category enhancementQuestCategory;
    public List<CharacterCardUI> allCharactors;

    private readonly Dictionary<int, OwnedUnitProgress> ownedUnits = new();
    private SaveManager saveManager;

    private void Awake()
    {
        saveManager = SaveManager.Instance;
        saveManager.Register(this);
        Load(saveManager.CurrentData);
    }

    private void OnDestroy()
    {
        if (saveManager != null)
            saveManager.Unregister(this);
    }

    public bool IsOwned(int unitId) => ownedUnits.ContainsKey(unitId);

#if UNITY_EDITOR
    private const int TestingMaxEnhancementStage = 3;
    private bool grantedAllUnitsForTesting;

    private void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current?.tKey.wasPressedThisFrame != true ||
            _characterListUI == null)
            return;

        _characterListUI.GrantAllUnitsForTesting(grantedAllUnitsForTesting);
        grantedAllUnitsForTesting = true;
    }

    public void MaxEnhanceForTesting(UnitDataSO unit)
    {
        if (!ownedUnits.TryGetValue(unit.ID, out var progress))
            return;

        progress.enhancementStage = TestingMaxEnhancementStage;
        unit.SetEnhancementStage(TestingMaxEnhancementStage);
        RefreshOwnedCard(unit);
    }
#endif

    public void Collect(UnitDataSO unit)
    {
        if (ownedUnits.TryGetValue(unit.ID, out var progress))
        {
            progress.duplicationCount++;
            RefreshOwnedCard(unit);
        }
        else
        {
            RegisterOwnedUnit(unit);
        }

        RequestSave();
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

   
    public void RefreshAllCards()
    {
        foreach (var card in allCharactors)
        {
            if (card == null || card.unit == null)
                continue;

            var unit = card.unit;
            if (unit.IsInitialCharacter && !ownedUnits.ContainsKey(unit.ID))
                ownedUnits.Add(unit.ID, new OwnedUnitProgress());   // 처음 지급 캐릭터는 항상 보유

            bool owned = ownedUnits.ContainsKey(unit.ID);
            int stage = GetEnhancementStage(unit.ID);

            if (unit.IsUnit)
                unit.SetEnhancementStage(stage);

            card.SetCollected(owned);
            card.SetEnhancementState(stage, owned && CanEnhance(unit));
        }
    }

    public int GetDuplicateCount(int unitId)
    {
        if (ownedUnits.TryGetValue(unitId, out var progress))
            return progress.duplicationCount;

        return 0;
    }

    #region Enhance

    public const int RequiredDuplicates = 1;

    public bool CanEnhance(UnitDataSO unit) => GetAvailableEnhancementCount(unit) > 0;

    public int GetAvailableEnhancementCount(UnitDataSO unit)
    {
        if (unit == null || unit.Enhancement == null ||
            !ownedUnits.TryGetValue(unit.ID, out var progress))
            return 0;

        int count = 0;
        int limit = progress.duplicationCount / RequiredDuplicates;
        while (count < limit && HasStage(unit, progress.enhancementStage + count + 1))
            count++;
        return count;
    }

    private static bool HasStage(UnitDataSO unit, int number)
    {
        foreach (var stage in unit.Enhancement.Stages)
            if (stage.number == number) return true;
        return false;
    }

    public bool TryEnhance(UnitDataSO unit, int count = 1)
    {
        if (count <= 0 || count > GetAvailableEnhancementCount(unit))
            return false;

        var progress = ownedUnits[unit.ID];
        var quests = unit.IsUnit && enhancementQuestCategory != null ? QuestSystem.Instance : null;
        for (int i = 0; i < count; i++)
        {
            progress.duplicationCount -= RequiredDuplicates;
            progress.enhancementStage++;
            if (unit.IsUnit)
                unit.SetEnhancementStage(progress.enhancementStage);
            quests?.ReceiveReport(enhancementQuestCategory.CodeName, null, progress.enhancementStage);
        }

        RefreshOwnedCard(unit);
        RequestSave();
        quests?.Save();
        return true;
    }

    public int GetEnhancementStage(int unitId)
    {
        if (ownedUnits.TryGetValue(unitId, out var progress))
            return progress.enhancementStage;

        return 0;
    }
    #endregion

    #region Save

    public void Save(SaveData data)
    {
        data.Set(SaveKey, ownedUnits);
    }

    public void Load(SaveData data)
    {
        ownedUnits.Clear();

        var saved = data.Get<Dictionary<int, OwnedUnitProgress>>(SaveKey);
        if (saved != null)
        {
            foreach (var entry in saved)
            {
                if (entry.Value != null)
                    ownedUnits[entry.Key] = entry.Value;
            }
        }

        RefreshAllCards();
    }

    private void RequestSave()
    {
        if (saveManager != null)
            saveManager.Save();
    }

    #endregion
}
