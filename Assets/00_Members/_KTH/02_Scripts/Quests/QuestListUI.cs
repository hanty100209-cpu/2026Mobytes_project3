using System;
using TMPro;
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
        private string claimedLabel;

        private void Awake()
        {
            claimedLabel = progressText.font.HasCharacter('✓', searchFallbacks: true)
                ? "✓ 수령 완료"
                : "수령 완료";
            claimBtn.onClick.AddListener(OnClaimClicked);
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
            claimBackground.enabled = canClaim;

            if (claimed)
            {
                processBar.fillAmount = 1f;
                progressText.text = claimedLabel;
                claimBackground.enabled = true;
                return;
            }

            var task = target.CurrentTaskGroup.Tasks[0];
            processBar.fillAmount = task.NeedSuccessToComplete > 0
                ? Mathf.Clamp01((float)task.CurrentSuccess / task.NeedSuccessToComplete)
                : (canClaim ? 1f : 0f);
            if (canClaim)
                progressText.text = "받기";
            else
                progressText.SetText("{0}/{1}", task.CurrentSuccess, task.NeedSuccessToComplete);
        }

        private void OnClaimClicked()
        {
            if (target == null || (!target.CanAdvanceTaskGroup && !target.IsComplatable))
                return;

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
