using System;
using TMPro;
using _01_Scripts.UI;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH._02_Scripts.Quests
{
    public class QuestListUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI questNameText;
        [SerializeField] private Image resourceIconImage;
        [SerializeField] private TextMeshProUGUI resourceCountText;
        [SerializeField] private Button claimBtn;
        [SerializeField] private Image processBar;
        [SerializeField] private TextMeshProUGUI progressText;
        [SerializeField] private Image cardBackground;
        [SerializeField] private Image claimBackground;

        private Quest target;
        private Quest nextAchievement;
        private string claimedPrefix;
        private ResourceUI resourceUI;

        private void Awake()
        {
            // 체크 표시는 폰트에 있을 때만 붙이고, "수령 완료"는 표시할 때 현재 언어로 가져옴
            claimedPrefix = progressText.font.HasCharacter('✓', searchFallbacks: true) ? "✓ " : "";
            claimBtn.onClick.AddListener(OnClaimClicked);
            resourceUI = FindFirstObjectByType<ResourceUI>();
        }

        private void OnDestroy()
        {
            claimBtn.onClick.RemoveListener(OnClaimClicked);
        }

        public void SetUp(Quest achievement)
        {
            var reward = achievement.CurrentReward;
            resourceCountText.text = reward.Quantity.ToString();
            resourceIconImage.sprite = reward.Icon;
            
            var task = achievement.CurrentTaskGroup.Tasks[0];
            questNameText.text = task.DisplayName;
            target = achievement;
            RefreshStatus();
        }

        private void LateUpdate()
        {
            if (target != null)
                RefreshStatus();
        }

        private void RefreshStatus()
        {
            bool claimed = target.IsComplete;
            bool canClaim = !claimed && (target.CanAdvanceTaskGroup || target.IsComplatable);
            claimBtn.gameObject.SetActive(canClaim);
            claimBackground.enabled = claimed;
            progressText.enabled = !canClaim;

            if (claimed)
            {
                processBar.fillAmount = 1f;
                progressText.text = claimedPrefix + L10n.Get("quest_claimed", "수령 완료");
                return;
            }

            var task = target.CurrentTaskGroup.Tasks[0];
            processBar.fillAmount = task.NeedSuccessToComplete > 0
                ? Mathf.Clamp01((float)task.CurrentSuccess / task.NeedSuccessToComplete)
                : (canClaim ? 1f : 0f);
            if (!canClaim)
                progressText.SetText("{0}/{1}", task.CurrentSuccess, task.NeedSuccessToComplete);
        }

        private void OnClaimClicked()
        {
            if (target == null || target.IsComplete || (!target.CanAdvanceTaskGroup && !target.IsComplatable))
                return;

            int before = 0;
            bool animate = resourceUI != null && resourceUI.TryGetQuestGold(out before);
            Vector2 origin = default;
            if (animate)
                origin = resourceUI.GetRewardOrigin((RectTransform)claimBtn.transform);

            ClaimReward();

            if (animate && resourceUI.TryGetQuestGold(out int after) && after > before)
                resourceUI.PlayQuestGold(origin, after - before);
        }

        private void ClaimReward()
        {
            if (target.CanAdvanceTaskGroup)
                target.CurrentReward?.Give(target);
            
            if (target.TryAdvanceTaskGroup())
            {
                QuestSystem.Instance.Save();
                SetUp(target);
                return;
            }

            target.Complete();

            QuestSystem.Instance.Save();

            if (nextAchievement != null)
                SetUp(nextAchievement);
            else
                RefreshStatus();
        }
    }
}
