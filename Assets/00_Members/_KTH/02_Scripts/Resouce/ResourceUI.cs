using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.UI
{
    public class ResourceUI : MonoBehaviour
    {
        // 자원의 개수만큼 템플릿을 만드세요
        [SerializeField] private ResourceTypeList resourceTypeList;
        public GameObject resourceTemplate;

        private readonly Dictionary<ResourceType, TextMeshProUGUI> resourceDict = new();
        
        private ResourceManager resourceManager;

        private void Start()
        {
            resourceManager = ResourceManager.Instance;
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
                template.GetComponentInChildren<Image>().sprite = resourceType.sprite;

                var amount = ResourceManager.Instance.GetResourceAmount(resourceType);
                resourceDict[resourceType] = template.GetComponentInChildren<TextMeshProUGUI>();
                resourceDict[resourceType].text = amount.ToString();
            }
        }

        private void UpdateUI()
        {
            if (resourceTypeList == null || resourceTypeList.list == null) return;

            foreach (var resourceType in resourceTypeList.list)
            {
                var amount = ResourceManager.Instance.GetResourceAmount(resourceType);
                resourceDict[resourceType].text = amount.ToString();
            }
        }
    }
}