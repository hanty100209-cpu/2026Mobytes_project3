using System.Text;
using DG.Tweening;
using _KTH._02_Scripts.Combat;
using TMPro;
using UnityEngine;

namespace _00_Members._JJB.Script
{
    public class StageClearPanelUI : MonoBehaviour
    {
        [SerializeField] private ResourceTypeList rewardList;
        [SerializeField] private GameObject panel;
        [SerializeField] private CanvasGroup panelCanvasGroup;
        [SerializeField] private TMP_Text rewardText;
        [SerializeField] private RectTransform clearTitle;
        [SerializeField] private RectTransform rewardCard;
        [SerializeField] private RectTransform returnButton;
        [SerializeField] private float fadeDuration = 0.4f;
        
        private Tween fadeTween;
        private bool hasGranted;

        private void Awake()
        {
            panel.SetActive(false);
        }

        private void Start()
        {
            if (JJBWaveManager.Instance != null)
            {
                JJBWaveManager.Instance.WaveCompleted += HandleWaveCompleted;
            }
        }

        private void OnDestroy()
        {
            if (JJBWaveManager.Instance != null)
            {
                JJBWaveManager.Instance.WaveCompleted -= HandleWaveCompleted;
            }

            fadeTween?.Kill();
        }

        private void HandleWaveCompleted(bool isVictory)
        {
            if (!isVictory || hasGranted)
            {
                return;
            }

            hasGranted = true;
            GrantRewards();
            ShowPanel();
        }

        private void GrantRewards()
        {
            if (ResourceManager.Instance == null || rewardList == null || rewardList.list == null)
            {
                return;
            }

            foreach (ResourceType type in rewardList.list)
            {
                if (type == null)
                {
                    continue;
                }

                ResourceManager.Instance.TryAddAndSaveResource(type, type.initValue);
            }
        }

        private void ShowPanel()
        {
            UpdateRewardText();
            panel.SetActive(true);

            if (panelCanvasGroup == null) return;

            fadeTween?.Kill();
            panelCanvasGroup.alpha = 0f;
            panelCanvasGroup.interactable = false;

            var motion = DOTween.Sequence().SetUpdate(true);
            motion.Append(panelCanvasGroup.DOFade(1f, fadeDuration));
            if (clearTitle != null)
                motion.Insert(0f, clearTitle.DOScale(1f, 0.32f).From(Vector3.one * 0.76f).SetEase(Ease.OutBack));
            if (rewardCard != null)
                motion.Insert(0.18f, rewardCard.DOScale(1f, 0.3f).From(Vector3.zero).SetEase(Ease.OutBack));
            if (returnButton != null)
                motion.Insert(0.34f, returnButton.DOScale(1f, 0.24f).From(Vector3.zero).SetEase(Ease.OutBack));
            motion.OnComplete(() => panelCanvasGroup.interactable = true);
            fadeTween = motion;
        }

        private void UpdateRewardText()
        {
            if (rewardText == null)
            {
                return;
            }

            if (rewardList == null || rewardList.list == null)
            {
                var tracker = CombatRewardTracker.Instance;
                int earnedCoin = tracker != null ? tracker.EarnedCoin : 0;
                rewardText.text = $"+{earnedCoin:N0}";
                return;
            }

            StringBuilder sb = new();

            foreach (ResourceType type in rewardList.list)
            {
                if (type == null || type.initValue <= 0)
                {
                    continue;
                }

                if (sb.Length > 0)
                {
                    sb.AppendLine();
                }

                sb.Append($"{type.resourceName} +{type.initValue}");
            }

            rewardText.text = sb.ToString();
        }
    }
}
