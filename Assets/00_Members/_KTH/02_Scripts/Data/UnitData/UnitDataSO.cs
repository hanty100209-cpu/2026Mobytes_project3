using Unity.VisualScripting;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "UnitData", menuName = "SO/Unit", order = 0)]
    public class UnitDataSO : ScriptableObject
    {
        [field: SerializeField] public int ID { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public string Description { get; private set; }

        [field: SerializeField] public UnitRank Rank { get; private set; }
        [field: SerializeField] public Role Role { get; private set; }
        [field: SerializeField] public UnitObtainType ObtainType { get; private set; }
        [field: SerializeField] public bool AlsoAvailableInGacha { get; private set; }
        [field: SerializeField] public bool IsInitialCharacter { get; private set; }
        [field: SerializeField] public bool IsUnit { get; private set; } = true;

        public bool CanAppearInGacha => AlsoAvailableInGacha ||
            ObtainType is UnitObtainType.Gacha or UnitObtainType.Unspecified;
        
        [field: SerializeField] public string Cost { get; private set; }
        [field: SerializeField] public int CurrentLevel { get; private set; }

        [field: SerializeField] public UnitVisualData Visual { get; private set; } = new();
        [field: SerializeField] public UnitCombatData Combat { get; private set; } = new();
        [field: SerializeField] public UnitEnhancementDataSO Enhancement { get; private set; }

        // 다국어: UI 테이블의 "unit_name_ID" 키를 찾고, 없으면 Name(비어 있으면 에셋 이름)을 쓴다
        public string LocalizedName => L10n.Get($"unit_name_{ID}", string.IsNullOrWhiteSpace(Name) ? name : Name);

        // 다국어: UI 테이블의 "skill_name_ID" / "skill_desc_ID" 키를 찾고, 없으면 Combat에 적힌 한국어를 쓴다
        public string LocalizedSkillName => L10n.Get($"skill_name_{ID}", Combat?.SkillName);
        public string LocalizedSkillDescription => L10n.Get($"skill_desc_{ID}", Combat?.SkillDescription);

        public void SetEnhancementStage(int stage)
        {
            CurrentLevel = stage;
        }
    }
}
