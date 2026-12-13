using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.UI
{
    public sealed class CharacterDetailExtras : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI damageLabel;
        [SerializeField] private TextMeshProUGUI speedLabel;
        [SerializeField] private TextMeshProUGUI rangeLabel;
        [SerializeField] private TextMeshProUGUI rangeValue;

        [SerializeField] private RectTransform enhancementRows;
        [SerializeField] private EnhancementRowUI enhancementRowTemplate;
        [SerializeField] private UnitEnhancementDataSO defaultEnhancement;

        private readonly List<EnhancementRowUI> rows = new();
        private UnitEnhancementDataSO enhancementData;

        public void Bind(
            UnitLevelStats? stats,
            UnitEnhancementDataSO enhancement, int currentStage)
        {
            damageLabel.SetText(L10n.Get("buff_attack_damage", "공격력"));
            speedLabel.SetText(L10n.Get("buff_attack_speed", "공격 속도"));
            rangeLabel.SetText(L10n.Get("buff_attack_range", "사거리"));
            rangeValue.SetText(stats.HasValue ? stats.Value.range.ToString("0.##") : "—");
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

    }
}
