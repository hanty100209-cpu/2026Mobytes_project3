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

        private static readonly Color32 InProgressBackground = new Color32(246, 221, 190, 255);
        private static readonly Color32 ClaimableBackground = new Color32(255, 211, 75, 255);
        private static readonly Color32 ClaimedBackground = new Color32(232, 225, 214, 255);
        private static readonly Color32 InProgressFill = new Color32(117, 179, 72, 255);
        private static readonly Color32 ClaimedFill = new Color32(148, 168, 117, 255);
        private static readonly Color32 DarkText = new Color32(69, 41, 30, 255);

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
            questNameText.text = task.Description;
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
            progressText.color = canClaim ? Color.white : (Color)DarkText;

            if (claimed)
            {
                cardBackground.color = ClaimedBackground;
                processBar.color = ClaimedFill;
                processBar.fillAmount = 1f;
                progressText.text = claimedLabel;
                return;
            }

            cardBackground.color = canClaim ? ClaimableBackground : InProgressBackground;
            processBar.color = InProgressFill;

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
            if (target == null)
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
