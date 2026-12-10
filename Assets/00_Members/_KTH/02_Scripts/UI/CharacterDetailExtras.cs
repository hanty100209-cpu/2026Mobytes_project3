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
        private UnitDataSO unitData;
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
            UnitEnhancementDataSO enhancement, int currentStage, UnitDataSO unit)
        {
            rangeValue.SetText(stats.HasValue ? stats.Value.range.ToString("0.##") : "—");
            currentStats = stats;
            unitData = unit;
            combatData = unit?.Combat;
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
            ShowTooltip(rangeCard, L10n.Get("tooltip_attack_range", "공격 범위 {0}\n대상을 탐색하는 반경입니다.", rangeValue.text));
        }

        private void ShowSkill()
        {
            int attackPattern = currentStats?.attackPattern ?? 0;
            int skillDamage = currentStats?.skillDamage ?? 0;
            string effect = currentStats?.skillEffectDescription;
            string name = unitData?.LocalizedSkillName;
            string description = unitData?.LocalizedSkillDescription;
            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(description) &&
                attackPattern == 0 && skillDamage == 0 && string.IsNullOrWhiteSpace(effect))
            {
                ShowTooltip(skillCard, L10n.Get("no_skill_tooltip", "등록된 스킬이 없습니다."));
                return;
            }

            string pattern = attackPattern > 0
                ? L10n.Get("skill_trigger_pattern", "발동 패턴 {0}", attackPattern)
                : L10n.Get("skill_trigger_unset", "발동 주기 미설정");
            string damage = skillDamage > 0 ? "\n" + L10n.Get("skill_damage", "스킬 피해 {0:N0}", skillDamage) : string.Empty;
            string detail = string.IsNullOrWhiteSpace(description) ? string.Empty : $"\n{description}";
            // effect는 한국어 원문이라, 번역된 description이 아니라 원문과 비교해야 중복 표시를 막는다
            string levelEffect = string.IsNullOrWhiteSpace(effect) || effect == description || effect == combatData?.SkillDescription
                ? string.Empty : $"\n{effect}";
            ShowTooltip(skillCard, $"{name ?? L10n.Get("skill_info_default", "스킬 정보")}\n{pattern}{damage}{detail}{levelEffect}");
        }

        private void ShowEnhancementEffect(int rowIndex)
        {
            UnitEnhancementDataSO.Stage stage = enhancementData.Stages[rowIndex];
            UnitLevelStats? stats = enhancementData != defaultEnhancement
                ? combatData?.GetStats(stage.number)
                : null;
            string effect = stats?.skillEffectDescription;
            if (string.IsNullOrWhiteSpace(effect) && stats.HasValue && stats.Value.skillDamage > 0)
                effect = L10n.Get("skill_damage", "스킬 피해 {0:N0}", stats.Value.skillDamage);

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
