using System.Collections.Generic;
using _KTH.Sample_2._01_Scripts.Resources;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH.Sample_2._01_Scripts.UI
{
    public class ResourceUI : MonoBehaviour
    {
        // 자원의 개수만큼 탬플릿을 만드세요
        [SerializeField] private ResourceTypeListSO resourceTypeList;
        public GameObject resourceTemplate;

        private readonly Dictionary<ResourceTypeSO, TextMeshProUGUI> resourceDict = new();
        private ResourceManager resourceManager;

        private void Start()
        {
            CreateResourceUI();
            ResourceManager.Instance.OnResourceAmountChanged += UpdateUI;
        }

        private void OnDestroy()
        {
            ResourceManager.Instance.OnResourceAmountChanged -= UpdateUI;
        }

        private void CreateResourceUI()
        {
            foreach (var resourceType in resourceTypeList.list)
            {
                var template = Instantiate(resourceTemplate, transform);
                template.GetComponentInChildren<Image>().sprite = resourceType.sprite;

                var amount = ResourceManager.Instance.GetResourceAmount(resourceType);
                resourceDict[resourceType] = template.GetComponentInChildren<TextMeshProUGUI>();
                resourceDict[resourceType].text = amount.ToString();
            }
        }

        private void UpdateUI()
        {
            foreach (var resourceType in resourceTypeList.list)
            {
                var amount = ResourceManager.Instance.GetResourceAmount(resourceType);
                resourceDict[resourceType].text = amount.ToString();
            }
        }
    }
}