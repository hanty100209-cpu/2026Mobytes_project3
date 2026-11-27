using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._KTH._02_Scripts.UI
{
    public sealed class CharacterDetailExtras : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI rangeValue;
        [SerializeField] private RectTransform rangeCard;
        [SerializeField] private RectTransform skillCard;
        [SerializeField] private Image tooltip;
        [SerializeField] private TextMeshProUGUI tooltipText;

        [SerializeField] private RectTransform enhancementRows;
        [SerializeField] private EnhancementRowUI enhancementRowTemplate;
        [SerializeField] private UnitEnhancementDataSO defaultEnhancement;

        private readonly List<EnhancementRowUI> rows = new();
        private SkillDataSO skill;
        private RectTransform tooltipSource;

        private void Awake()
        {
            AddClickTarget(rangeCard.gameObject).onClick.AddListener(ShowRange);
            AddClickTarget(skillCard.gameObject).onClick.AddListener(ShowSkill);
            AddClickTarget(tooltip.gameObject).onClick.AddListener(HideTooltip);
        }

        public void Bind(
            UnitLevelStats? stats, SkillDataSO selectedSkill,
            UnitEnhancementDataSO enhancement, int currentStage)
        {
            rangeValue.SetText(stats.HasValue ? stats.Value.range.ToString("0.##") : "—");
            skill = selectedSkill;
            HideTooltip();
            BindEnhancementRows(enhancement != null ? enhancement : defaultEnhancement, currentStage);
        }

        private void BindEnhancementRows(UnitEnhancementDataSO data, int currentStage)
        {
            var stages = data != null ? data.Stages : null;
            int count = stages?.Count ?? 0;

            for (int i = 0; i < count; i++)
            {
                if (i == rows.Count)
                    rows.Add(Instantiate(enhancementRowTemplate, enhancementRows));

                EnhancementRowUI row = rows[i];
                row.Bind(stages[i], currentStage);
                row.gameObject.SetActive(true);
            }

            for (int i = count; i < rows.Count; i++)
                rows[i].gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            HideTooltip();
        }

        private void ShowRange()
        {
            ShowTooltip(rangeCard, $"공격 범위 {rangeValue.text}\n대상을 탐색하는 반경입니다.");
        }

        private void ShowSkill()
        {
            if (skill == null)
            {
                ShowTooltip(skillCard, "등록된 스킬이 없습니다.");
                return;
            }

            string name = string.IsNullOrWhiteSpace(skill.DisplayName) ? skill.name : skill.DisplayName;
            string description = string.IsNullOrWhiteSpace(skill.Description)
                ? string.Empty
                : $"\n{skill.Description}";
            ShowTooltip(skillCard, $"{name}\n발동 주기 미설정{description}");
        }

        private void ShowTooltip(RectTransform source, string text)
        {
            if (tooltip.gameObject.activeSelf && tooltipSource == source)
            {
                HideTooltip();
                return;
            }

            tooltipSource = source;
            tooltipText.SetText(text);
            tooltip.gameObject.SetActive(true);
        }

        private void HideTooltip()
        {
            tooltipSource = null;
            tooltip.gameObject.SetActive(false);
        }

        private static Button AddClickTarget(GameObject target)
        {
            Button button = target.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            return button;
        }
    }
}
