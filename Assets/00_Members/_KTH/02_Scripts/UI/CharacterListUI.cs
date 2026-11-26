using _00_Members._KTH._02_Scripts.Data;
using UnityEngine;
using UnitData = _00_Members._KTH._02_Scripts.Data.UnitDataSO;

namespace _00_Members._KTH._02_Scripts.UI
{
    public sealed class CharacterListUI : MonoBehaviour
    {
        [SerializeField] private UnitDataListSO unitList;
        [SerializeField] private Transform characterTemplate;
        [SerializeField] private CharacterInfoUI characterInfo;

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
                instance.GetComponent<CharacterCardUI>()
                    .SetUp(unit, InitialEnhancementStage, ShowInfo);
            }
        }

        private void OnDisable()
        {
            if (characterInfo != null)
                characterInfo.CloseInfo();
        }

        private void ShowInfo(UnitData unit)
        {
            characterInfo.ShowInfo(unitList, unit, InitialEnhancementStage);
        }
    }
}
