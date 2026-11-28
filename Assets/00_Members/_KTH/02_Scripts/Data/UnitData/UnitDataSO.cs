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

        public void SetEnhancementStage(int stage)
        {
            CurrentLevel = stage;
        }
    }
}
