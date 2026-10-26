using _KTH.Sample_2._01_Scripts.Resources;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH.Sample_2._01_Scripts
{
    public class DemolishBtn : MonoBehaviour
    {
        // 버튼을 클릭 시 빌딩 파괴 및 자원 보상 (처음 구매의 60%만)
        private BuildingTypeHolder _building;

        private void Awake()
        {
            _building = GetComponentInParent<BuildingTypeHolder>(true);

            GetComponentInChildren<Button>().onClick.AddListener(() =>
            {
                foreach (var cost in _building.buildingType.buildingCost)
                    ResourceManager.Instance.AddResource(cost.resourceType, Mathf.FloorToInt(cost.cost * 0.6f));
                Destroy(_building.gameObject);
            });
        }
    }
}