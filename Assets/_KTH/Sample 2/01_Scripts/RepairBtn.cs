using _KTH.Sample_2._01_Scripts.Resources;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH.Sample_2._01_Scripts
{
    public class RepairBtn : MonoBehaviour
    {
        // 버튼을 클릭 시 빌딩 파괴 및 자원 보상 (처음 구매의 60%만)
        private BuildingTypeHolder _building;
        private HealthSystem healthSystem;

        private void Awake()
        {
            _building = GetComponentInParent<BuildingTypeHolder>(true);
            healthSystem = GetComponentInParent<HealthSystem>();

            GetComponentInChildren<Button>().onClick.AddListener(() =>
            {
                if (ResourceManager.Instance.CanAffordGold(_building.buildingType.repairCost.resourceType,
                        _building.buildingType.repairCost.cost)) healthSystem.Heal();
            });
        }
    }
}