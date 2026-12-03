using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.UI
{
    public class ResourceUI : MonoBehaviour
    {
        // 자원의 개수만큼 템플릿을 만드세요
        public GameObject resourceTemplate;
        [SerializeField] private ResourceManager resourceManager;

        private readonly Dictionary<ResourceType, TextMeshProUGUI> resourceDict = new();
        
        private ResourceTypeList resourceTypeList;

        private void Start()
        {
            resourceTypeList = resourceManager.ResourceTypeList;
            CreateResourceUI();
            resourceManager.OnResourceAmountChanged += UpdateUI;
        }

        private void OnDestroy()
        {
            if (resourceManager != null)
                resourceManager.OnResourceAmountChanged -= UpdateUI;
        }

        private void CreateResourceUI()
        {
            if (resourceTypeList == null || resourceTypeList.list == null) return;

            foreach (var resourceType in resourceTypeList.list)
            {
                if (resourceType == null) continue;

                var template = Instantiate(resourceTemplate, transform);
                template.transform.GetChild(1).GetComponent<Image>().sprite = resourceType.sprite;

                var amount = resourceManager.GetResourceAmount(resourceType);
                resourceDict[resourceType] = template.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
                resourceDict[resourceType].text = amount.ToString("N0");
            }
        }

        private void UpdateUI()
        {
            if (resourceTypeList == null || resourceTypeList.list == null) return;

            foreach (var resourceType in resourceTypeList.list)
            {
                var amount = resourceManager.GetResourceAmount(resourceType);
                resourceDict[resourceType].text = amount.ToString("N0");
            }
        }
    }
}