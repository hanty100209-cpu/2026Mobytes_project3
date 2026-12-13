using System.Collections.Generic;
using DG.Tweening;
using csiimnida.CSILib.SoundManager.RunTime;
using _00_Members._JJB.Script;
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
        [SerializeField] private ResourceType questGold;

        private readonly Dictionary<ResourceType, TextMeshProUGUI> resourceDict = new();
        private long pendingQuestGold;
        
        private ResourceTypeList resourceTypeList;

        private void Start()
        {
            resourceTypeList = resourceManager.ResourceTypeList;
            CreateResourceUI();
            resourceManager.OnResourceAmountChanged += UpdateUI;

            if (!TryGetQuestGold(out _)) return;

            int victoryCoins = SceneLoader.TakeVictoryCoins();
            if (victoryCoins <= 0) return;

            Canvas.ForceUpdateCanvases();
            var root = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
            PlayQuestGold(root.rect.center, victoryCoins);
        }

// G키 골드 지급 개발용 코드 (주석 처리)
// #if UNITY_EDITOR || DEVELOPMENT_BUILD || MOBYTES_DEV_KEYS
//         private void Update()
//         {
//             if (UnityEngine.InputSystem.Keyboard.current?.gKey.wasPressedThisFrame != true) return;
//             var selected = UnityEngine.EventSystems.EventSystem.current?.currentSelectedGameObject;
//             if (selected != null && selected.GetComponentInParent<TMP_InputField>() != null) return;
//
//             if (resourceManager.TryAddAndSaveResource(questGold, 3000))
//                 Debug.Log("[Dev] Gold +3000");
//         }
// #endif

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
                UpdateAmount(resourceType);
        }

        private void UpdateAmount(ResourceType resourceType)
        {
            if (resourceType == null || !resourceDict.TryGetValue(resourceType, out var label)) return;

            long amount = resourceManager.GetResourceAmount(resourceType);
            if (resourceType == questGold)
                amount = System.Math.Max(0, amount - pendingQuestGold);
            label.text = amount.ToString("N0");
        }

        public bool TryGetQuestGold(out int amount)
        {
            amount = 0;
            if (questGold == null || !resourceDict.ContainsKey(questGold)) return false;
            amount = resourceManager.GetResourceAmount(questGold);
            return true;
        }

        public Vector2 GetRewardOrigin(RectTransform button)
        {
            var canvas = GetComponentInParent<Canvas>().rootCanvas;
            var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            var root = (RectTransform)canvas.transform;
            var screenPoint = RectTransformUtility.WorldToScreenPoint(camera, button.TransformPoint(button.rect.center));
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root, screenPoint, camera, out var point);
            return point + Vector2.up * 24f;
        }

        public void PlayQuestGold(Vector2 origin, int reward)
        {
            const int coinCount = 7;
            var icon = resourceDict[questGold].transform.parent.GetChild(1).GetComponent<Image>();
            var root = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
            var overlay = new GameObject("Quest Gold Effect", typeof(RectTransform), typeof(Canvas));
            var layer = overlay.GetComponent<RectTransform>();
            layer.SetParent(root, false);
            var canvas = overlay.GetComponent<Canvas>();
            canvas.overrideSorting = true;
            canvas.sortingOrder = root.GetComponent<Canvas>().sortingOrder + 10;
            layer.anchorMin = layer.anchorMax = root.pivot;
            layer.anchoredPosition = Vector2.zero;
            layer.sizeDelta = Vector2.zero;

            long remaining = reward;
            pendingQuestGold += remaining;
            UpdateAmount(questGold);
            var animation = DOTween.Sequence()
                .SetUpdate(true)
                .SetLink(gameObject, LinkBehaviour.KillOnDisable)
                .OnKill(() =>
                {
                    pendingQuestGold -= remaining;
                    if (this != null && resourceManager != null) UpdateAmount(questGold);
                    if (overlay != null) Destroy(overlay);
                });
            for (int i = 0; i < coinCount; i++)
            {
                bool firstCoin = i == 0;
                long share = (long)reward * (i + 1) / coinCount - (long)reward * i / coinCount;
                var flight = FlyQuestCoin(layer, icon, origin, i).AppendCallback(() =>
                {
                    if (firstCoin) SoundManager.Instance?.PlaySound("GoldArrival");
                    remaining -= share;
                    pendingQuestGold -= share;
                    UpdateAmount(questGold);
                });
                animation.Insert(i * 0.055f, flight);
            }
        }

        private Sequence FlyQuestCoin(RectTransform layer, Image icon, Vector2 origin, int index)
        {
            const float flightDuration = 0.8f;
            var image = new GameObject("Coin", typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(layer, false);
            image.sprite = icon.sprite;
            image.raycastTarget = false;
            image.preserveAspect = true;
            var coin = image.rectTransform;
            coin.sizeDelta = icon.rectTransform.rect.size;
            coin.anchoredPosition = origin;
            coin.localScale = Vector3.zero;
            var launch = origin + new Vector2((index - 4) * 22f, 36f + index % 3 * 18f);
            var control = launch + new Vector2((index - 4) * 18f, -95f);

            return DOTween.Sequence()
                .Append(coin.DOAnchorPos(launch, 0.18f).SetEase(Ease.OutSine))
                .Join(coin.DOScale(1.35f, 0.18f).SetEase(Ease.OutBack))
                .Append(DOVirtual.Float(0f, 1f, flightDuration, t =>
                {
                    var iconCenter = icon.rectTransform.TransformPoint(icon.rectTransform.rect.center);
                    var target = (Vector2)layer.InverseTransformPoint(iconCenter);
                    var first = Vector2.Lerp(launch, control, t);
                    var second = Vector2.Lerp(control, target, t);
                    coin.anchoredPosition = Vector2.Lerp(first, second, t);
                }).SetEase(Ease.InSine))
                .Join(coin.DOScale(0.75f, flightDuration).SetEase(Ease.InQuad))
                .AppendCallback(() => image.enabled = false);
        }
    }
}
