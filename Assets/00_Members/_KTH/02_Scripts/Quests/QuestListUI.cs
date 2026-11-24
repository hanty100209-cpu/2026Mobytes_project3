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
        [SerializeField] private Image bgBlack;

        private Quest target;
        private Quest nextAchievement;

        private void Awake()
        {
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
            processBar.fillAmount = Mathf.Clamp01((float)task.CurrentSuccess / task.NeedSuccessToComplete);
            claimBtn.interactable = achievement.IsComplatable;
            progressText.text = $"{task.CurrentSuccess}/{task.NeedSuccessToComplete}";

            target = achievement;
            claimBtn.interactable = achievement.CanAdvanceTaskGroup || achievement.IsComplatable;
        }

        private void LateUpdate()
        {
            claimBtn.interactable = target && (target.CanAdvanceTaskGroup || target.IsComplatable);
            bgBlack.enabled = target != null && target.IsComplete;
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
                claimBtn.interactable = false;
        }
    }
}