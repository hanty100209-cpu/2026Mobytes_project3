using System.Collections.Generic;
using System.Linq;
using _00_Members._KTH._02_Scripts.Data;
using _00_Members._KTH._02_Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH._02_Scripts.Deck
{
    public class DeckUI : MonoBehaviour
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

        private UnitDataSO pendingUnit;
        private Deck replacementSlot;

        private void Awake()
        {
            deckList.ForEach(deck => deck.Initialize(unitList));
        }

        public void BeginSelectedPlacement()
        {
            BeginPlacement(characterInfo.SelectedUnit);
        }

        public void BeginPlacement(UnitDataSO unit)
        {
            if (unit == null || pendingUnit != null ||
                deckList.Any(deck => deck.IsBuildDeck && deck.CurrentUnit.ID == unit.ID))
                return;

            pendingUnit = unit;
            characterInfo.CloseInfo();
            Deck.BindCard(unitList, unit, selectedPortrait, selectedName, selectedRank);
            SetPlacementVisible(true);
        }

        public void SelectSlot(int index)
        {
            if (index < 0 || index >= deckList.Count || replacementSlot != null)
                return;

            Deck slot = deckList[index];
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
            slot.SetDeck(pendingUnit);

            formationUnitList.unitList.Clear();
            foreach (var deck in deckList)
                formationUnitList.unitList.Add(deck.CurrentUnit);

            foreach (var card in roster.GetComponentsInChildren<CharacterCardUI>(true))
                card.SetInDeck(card.unit != null && deckList.Any(deck =>
                    deck.IsBuildDeck && deck.CurrentUnit.ID == card.unit.ID));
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
