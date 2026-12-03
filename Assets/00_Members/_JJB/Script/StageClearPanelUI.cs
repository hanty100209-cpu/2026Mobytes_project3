using System.Text;
using DG.Tweening;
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

            if (panelCanvasGroup != null)
            {
                fadeTween?.Kill();
                panelCanvasGroup.alpha = 0f;
                fadeTween = panelCanvasGroup.DOFade(1f, fadeDuration).SetUpdate(true);
            }
        }

        private void UpdateRewardText()
        {
            if (rewardText == null || rewardList == null || rewardList.list == null)
            {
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