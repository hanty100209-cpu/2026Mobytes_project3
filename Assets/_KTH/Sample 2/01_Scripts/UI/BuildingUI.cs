using System.Collections.Generic;
using _KTH.Sample_2._01_Scripts.Buildings;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH.Sample_2._01_Scripts.UI
{
    public class BuildingUI : MonoBehaviour
    {
        [SerializeField] private Tooltip _tooltip;
        [SerializeField] private Sprite cursor;

        [SerializeField] private BuildingTypeListSO buildingTypeList;
        public Transform buildingTemplate;

        private readonly Dictionary<BuildingTypeSO, Transform> buildingDict = new();
        private Transform _arrowBtn;


        private void Start()
        {
            CreateBuildingUI();
        }

        // 빌딩 버튼을 클릭하면 해당 버튼으로 빌딩 타입을 설정한다.
        private void CreateBuildingUI()
        {
            _arrowBtn = Instantiate(buildingTemplate, transform);
            _arrowBtn.GetChild(0).GetComponent<Image>().sprite = cursor;
            _arrowBtn.GetComponent<Button>().onClick.AddListener(() =>
            {
                BuildingManager.Instance.SetActiveBuildingType(null);
                SelectOutline(null);
            });
            _arrowBtn.Find("Outline").gameObject.SetActive(true);


            foreach (var building in buildingTypeList.list)
            {
                var template = Instantiate(buildingTemplate, transform);
                template.GetChild(0).GetComponent<Image>().sprite = building.sprite;

                buildingDict[building] = template.GetChild(1);
                buildingDict[building].gameObject.SetActive(false);

                var mouseEvent = template.GetComponent<MouseEnterExitEvent>();
                mouseEvent.OnMouseEnter += () => _tooltip.Show(building.buildingName + "\n" + building.CostText());
                mouseEvent.OnMouseExit += () => _tooltip.Hide();

                template.GetComponent<Button>().onClick.AddListener(() =>
                {
                    BuildingManager.Instance.SetActiveBuildingType(building);
                    SelectOutline(building);
                });
            }
        }

        private void SelectOutline(BuildingTypeSO selected)
        {
            foreach (var building in buildingTypeList.list) buildingDict[building].gameObject.SetActive(false);

            if (selected == null)
            {
                _arrowBtn.Find("Outline").gameObject.SetActive(true);
            }
            else
            {
                _arrowBtn.Find("Outline").gameObject.SetActive(false);
                buildingDict[selected].gameObject.SetActive(true);
            }
        }
    }
}