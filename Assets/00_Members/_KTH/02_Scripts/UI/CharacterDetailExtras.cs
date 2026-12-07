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
        private UnitLevelStats? currentStats;
        private UnitCombatData combatData;
        private UnitEnhancementDataSO enhancementData;
        private RectTransform tooltipSource;

        private void Awake()
        {
            AddClickTarget(rangeCard.gameObject).onClick.AddListener(ShowRange);
            AddClickTarget(skillCard.gameObject).onClick.AddListener(ShowSkill);
            AddClickTarget(tooltip.gameObject).onClick.AddListener(HideTooltip);
        }

        public void Bind(
            UnitLevelStats? stats,
            UnitEnhancementDataSO enhancement, int currentStage, UnitCombatData combat)
        {
            rangeValue.SetText(stats.HasValue ? stats.Value.range.ToString("0.##") : "—");
            currentStats = stats;
            combatData = combat;
            HideTooltip();
            enhancementData = enhancement != null ? enhancement : defaultEnhancement;
            BindEnhancementRows(enhancementData, currentStage);
        }

        private void BindEnhancementRows(UnitEnhancementDataSO data, int currentStage)
        {
            var stages = data != null ? data.Stages : null;
            int count = stages?.Count ?? 0;

            for (int i = 0; i < count; i++)
            {
                if (i == rows.Count)
                {
                    EnhancementRowUI instance = Instantiate(enhancementRowTemplate, enhancementRows);
                    int rowIndex = i;
                    instance.GetComponent<Image>().raycastTarget = true;
                    AddClickTarget(instance.gameObject).onClick.AddListener(() => ShowEnhancementEffect(rowIndex));
                    rows.Add(instance);
                }

                EnhancementRowUI row = rows[i];
                row.Bind(stages[i], currentStage);
                row.gameObject.SetActive(true);
            }

            for (int i = count; i < rows.Count; i++)
                rows[i].gameObject.SetActive(false);
        }

        public void PlayEnhancementUnlock(int stageNumber, Color tint)
        {
            if (enhancementData == null) return;

            for (int i = 0; i < enhancementData.Stages.Count; i++)
            {
                if (enhancementData.Stages[i].number != stageNumber) continue;
                rows[i].PlayUnlock(tint);
                return;
            }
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
            int attackPattern = currentStats?.attackPattern ?? 0;
            int skillDamage = currentStats?.skillDamage ?? 0;
            string effect = currentStats?.skillEffectDescription;
            string name = combatData?.SkillName;
            string description = combatData?.SkillDescription;
            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(description) &&
                attackPattern == 0 && skillDamage == 0 && string.IsNullOrWhiteSpace(effect))
            {
                ShowTooltip(skillCard, "등록된 스킬이 없습니다.");
                return;
            }

            string pattern = attackPattern > 0 ? $"발동 패턴 {attackPattern}" : "발동 주기 미설정";
            string damage = skillDamage > 0 ? $"\n스킬 피해 {skillDamage:N0}" : string.Empty;
            string detail = string.IsNullOrWhiteSpace(description) ? string.Empty : $"\n{description}";
            string levelEffect = string.IsNullOrWhiteSpace(effect) || effect == description
                ? string.Empty : $"\n{effect}";
            ShowTooltip(skillCard, $"{name ?? "스킬 정보"}\n{pattern}{damage}{detail}{levelEffect}");
        }

        private void ShowEnhancementEffect(int rowIndex)
        {
            UnitEnhancementDataSO.Stage stage = enhancementData.Stages[rowIndex];
            UnitLevelStats? stats = enhancementData != defaultEnhancement
                ? combatData?.GetStats(stage.number)
                : null;
            string effect = stats?.skillEffectDescription;
            if (string.IsNullOrWhiteSpace(effect) && stats.HasValue && stats.Value.skillDamage > 0)
                effect = $"스킬 피해 {stats.Value.skillDamage:N0}";

            string detail = string.IsNullOrWhiteSpace(effect) ? string.Empty : $"\n{effect}";
            string description = EnhancementRowUI.FormatEffectDescription(stage.effectDescription);
            ShowTooltip((RectTransform)rows[rowIndex].transform, $"+{stage.number}\n{description}{detail}");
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
