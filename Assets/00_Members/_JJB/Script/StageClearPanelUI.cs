using System.Collections.Generic;
using System.Text;
using _00_Members._JJB.Script.Resource;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._JJB.Script
{
    public class StageClearPanelUI : MonoBehaviour
    {
        [SerializeField] private JJBStageRewardGiver rewardGiver;
        [SerializeField] private GameObject panel;
        [SerializeField] private CanvasGroup panelCanvasGroup;
        [SerializeField] private TMP_Text rewardText;
        [SerializeField] private float fadeDuration = 0.4f;

        private Tween fadeTween;

        private void Awake()
        {
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            if (rewardGiver != null)
            {
                rewardGiver.OnRewardGranted += ShowPanel;
            }
        }

        private void OnDisable()
        {
            if (rewardGiver != null)
            {
                rewardGiver.OnRewardGranted -= ShowPanel;
            }

            fadeTween?.Kill();
        }

        private void ShowPanel(IReadOnlyList<ResourceReward> rewards)
        {
            Debug.Log("ShowPanel");
            UpdateRewardText(rewards);
            panel.SetActive(true);

            if (panelCanvasGroup != null)
            {
                fadeTween?.Kill();
                panelCanvasGroup.alpha = 0f;
                fadeTween = panelCanvasGroup.DOFade(1f, fadeDuration).SetUpdate(true);
            }
        }

        private void UpdateRewardText(IReadOnlyList<ResourceReward> rewards)
        {
            if (rewardText == null || rewards == null)
            {
                return;
            }

            StringBuilder sb = new();

            foreach (ResourceReward reward in rewards)
            {
                if (reward.resourceType == null || reward.amount <= 0)
                {
                    continue;
                }

                if (sb.Length > 0)
                {
                    sb.AppendLine();
                }

                sb.Append($"{reward.resourceType.resourceName} +{reward.amount}");
            }

            rewardText.text = sb.ToString();
        }
    }
}