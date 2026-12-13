using System.Collections.Generic;
using System.Linq;
using _00_Members._KTH._02_Scripts.Data;
using _00_Members._KTH._02_Scripts.UI;
using _KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH._02_Scripts.Deck
{
    public class DeckUI : MonoBehaviour, ISaveable
    {
        [SerializeField] private List<Deck> deckList;
        [SerializeField] private UnitDataListSO unitList;
        [SerializeField] private InformPopup informPopup;
        [SerializeField] private CharacterInfoUI characterInfo;
        [SerializeField] private GameObject roster;
        [SerializeField] private GameObject placementPreview;
        [SerializeField] private Image selectedPortrait;
        [SerializeField] private TMP_Text selectedName;
        [SerializeField] private TMP_Text selectedRank;
        [SerializeField] private UnitDataListSO formationUnitList;

        private const string SaveKey = "FormationSlots";
        private SaveManager saveManager;
        private UnitDataSO pendingUnit;
        private Deck replacementSlot;

        private void Awake()
        {
            deckList.ForEach(deck => deck.Initialize(unitList));
            SyncFormation();

            saveManager = SaveManager.Instance;
            if (saveManager == null) return;

            saveManager.Register(this);
            Load(saveManager.CurrentData);
        }

        private void OnDestroy()
        {
            if (saveManager != null)
                saveManager.Unregister(this);
        }

        private void OnDisable()
        {
            if (pendingUnit != null)
                CancelPlacement();
        }

        public void Save(SaveData data)
        {
            data.Set(SaveKey, deckList.Select(deck => deck.CurrentUnit?.ID ?? 0).ToArray());
        }

        public void Load(SaveData data)
        {
            var slotIds = data.Get<int[]>(SaveKey) ?? System.Array.Empty<int>();
            for (int i = 0; i < deckList.Count; i++)
            {
                UnitDataSO unit = null;
                if (i < slotIds.Length && slotIds[i] != 0)
                {
                    int id = slotIds[i];
                    unit = unitList.unitList.Find(candidate =>
                        candidate != null && candidate.IsUnit && candidate.ID == id);
                }

                deckList[i].SetDeck(unit);
            }

            SyncFormation();
            RefreshDeckMarkers();
        }

        public bool SyncFormation()
        {
            formationUnitList.unitList.Clear();
            deckList.ForEach(d => formationUnitList.unitList.Add(d.CurrentUnit));
            return deckList.Any(deck => deck.CurrentUnit != null && deck.CurrentUnit.IsUnit);
        }

        public bool IsUnitInDeck(UnitDataSO unit)
        {
            return unit != null && deckList.Any(deck =>
                deck.IsBuildDeck && deck.CurrentUnit.ID == unit.ID);
        }

        public void BeginSelectedPlacement()
        {
            BeginPlacement(characterInfo.SelectedUnit);
        }

        public void BeginPlacement(UnitDataSO unit)
        {
            if (unit == null || pendingUnit != null)
                return;

            characterInfo.CloseInfo();
            int currentIndex = deckList.FindIndex(slot => slot.IsBuildDeck && slot.CurrentUnit.ID == unit.ID);
            if (currentIndex >= 0)
            {
                // With no pending unit, selecting the occupied slot clears it.
                SelectSlot(currentIndex);
                return;
            }

            pendingUnit = unit;
            int emptyIndex = deckList.FindIndex(slot => slot.CurrentUnit == null);
            if (emptyIndex >= 0)
            {
                SelectSlot(emptyIndex);
                return;
            }

            Deck.BindCard(unitList, unit, selectedPortrait, selectedName, selectedRank);
            SetPlacementVisible(true);
        }

        public void SelectSlot(int index)
        {
            if (index < 0 || index >= deckList.Count || replacementSlot != null)
                return;

            Deck slot = deckList[index];
            if (pendingUnit == null && !slot.IsBuildDeck)
                return;

            if (pendingUnit != null && slot.IsBuildDeck)
            {
                replacementSlot = slot;
                informPopup.Show(unitList, index + 1, slot.CurrentUnit, pendingUnit);
                return;
            }

            ApplySlot(slot);
            CancelPlacement();
        }

        public void ConfirmReplace()
        {
            if (replacementSlot == null)
                return;

            ApplySlot(replacementSlot);
            CancelPlacement();
        }

        private void ApplySlot(Deck slot)
        {
            slot.SetDeck(pendingUnit, animate: true);
            SyncFormation();
            RefreshDeckMarkers();

            if (saveManager != null)
            {
                Save(saveManager.CurrentData);
                saveManager.Save();
            }
        }

        private void RefreshDeckMarkers()
        {
            foreach (var card in roster.GetComponentsInChildren<CharacterCardUI>(true))
                card.SetInDeck(IsUnitInDeck(card.unit));
        }

        public void CancelPlacement()
        {
            if (replacementSlot != null)
                informPopup.Hide();

            replacementSlot = null;
            pendingUnit = null;
            SetPlacementVisible(false);
        }

        private void SetPlacementVisible(bool visible)
        {
            roster.SetActive(!visible);
            placementPreview.SetActive(visible);
        }
    }
}
