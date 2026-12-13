using System;
using _00_Members._KTH._02_Scripts.Data;
using _KTH._02_Scripts.Deck;
using UnityEngine;
using UnitData = _00_Members._KTH._02_Scripts.Data.UnitDataSO;

namespace _00_Members._KTH._02_Scripts.UI
{
    public sealed class CharacterListUI : MonoBehaviour
    {
        [SerializeField] private UnitDataListSO unitList;
        [SerializeField] private Transform characterTemplate;
        [SerializeField] private CharacterInfoUI characterInfo;
        [SerializeField] private CharactorCollector _charactorCollector;
        [SerializeField] private DeckUI deckUI;

        private const int InitialEnhancementStage = 0;

        private void Start()
        {
            if (unitList == null || unitList.unitList == null || characterTemplate == null ||
                characterInfo == null ||
                !characterTemplate.TryGetComponent<CharacterCardUI>(out _))
            {
                Debug.LogError("캐릭터 UI의 Inspector 연결을 확인하세요.", this);
                return;
            }

            foreach (UnitData unit in unitList.unitList)
            {
                if (unit == null)
                    continue;

                Transform instance = Instantiate(characterTemplate, transform);
                var card = instance.GetComponent<CharacterCardUI>();
                card.SetUp(unit, InitialEnhancementStage, ShowInfo);
                if (deckUI != null)
                    card.SetInDeck(deckUI.IsUnitInDeck(unit));
                
                _charactorCollector.allCharactors.Add(card);
            }
            
            unitList.unitList.ForEach(unit =>
            {
                if (unit != null && (unit.IsInitialCharacter || _charactorCollector.IsOwned(unit.ID)))
                    _charactorCollector.RegisterOwnedUnit(unit);
            });

            // 저장된 보유·강화 상태를 모든 카드에 반영 (미보유 카드는 "미보유"로)
            _charactorCollector.RefreshAllCards();
        }

#if UNITY_EDITOR
        public void GrantAllUnitsForTesting(bool maxEnhance = false)
        {
            if (unitList?.unitList == null) return;

            foreach (var unit in unitList.unitList)
            {
                if (unit == null || !unit.IsUnit) continue;

                if (!_charactorCollector.IsOwned(unit.ID))
                    _charactorCollector.RegisterOwnedUnit(unit);

                if (maxEnhance)
                    _charactorCollector.MaxEnhanceForTesting(unit);
            }

            if (maxEnhance && characterInfo != null && characterInfo.SelectedUnit != null)
                ShowInfo(characterInfo.SelectedUnit);
        }
#endif

        private void OnDisable()
        {
            if (characterInfo != null)
                characterInfo.CloseInfo();
        }

        private void ShowInfo(UnitData unit)
        {
            int ownedCount = _charactorCollector.GetDuplicateCount(unit.ID);

            characterInfo.SetFormationAction(deckUI != null && deckUI.IsUnitInDeck(unit));
            characterInfo.SetEnhancementRequirement(unit, ownedCount, CharactorCollector.RequiredDuplicates);
            characterInfo.ShowInfo(unitList, unit, _charactorCollector.GetEnhancementStage(unit.ID));
        }
    }
}
