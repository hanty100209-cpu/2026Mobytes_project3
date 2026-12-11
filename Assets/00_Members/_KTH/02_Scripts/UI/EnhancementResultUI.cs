using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._KTH._02_Scripts.UI
{
    public sealed class EnhancementResultUI : MonoBehaviour
    {
        [SerializeField] private Image portrait;
        [SerializeField] private TMP_Text rank;
        [SerializeField] private TMP_Text characterName;
        [SerializeField] private TMP_Text stages;
        [SerializeField] private TMP_Text damage;
        [SerializeField] private TMP_Text skillTrigger;
        [SerializeField] private TMP_Text skillDamage;

        public void Show(UnitDataSO unit, int previousStage, int currentStage)
        {
            portrait.sprite = unit.Visual?.Icon ?? unit.Visual?.VisualSprite;
            portrait.enabled = portrait.sprite != null;
            rank.SetText(unit.Rank.ToString());
            characterName.SetText(unit.LocalizedName);
            stages.SetText(FormatChange($"+{previousStage}", $"+{currentStage}"));

            UnitLevelStats before = default;
            UnitLevelStats after = default;
            if (unit.Combat != null)
            {
                before = unit.Combat.GetStats(previousStage);
                after = unit.Combat.GetStats(currentStage);
            }

            SetRow(damage, before.damage.ToString(), after.damage.ToString());
            SetRow(skillTrigger,
                L10n.Get("times_count", "{0}회", before.attackPattern),
                L10n.Get("times_count", "{0}회", after.attackPattern));
            SetRow(skillDamage, before.skillDamage.ToString(), after.skillDamage.ToString());

            transform.SetAsLastSibling();
            gameObject.SetActive(true);
        }

        public void Close() => gameObject.SetActive(false);

        private static void SetRow(TMP_Text field, string before, string after)
        {
            bool changed = !string.IsNullOrWhiteSpace(after) && before != after;
            field.transform.parent.gameObject.SetActive(changed);
            if (changed)
                field.SetText(FormatChange(before, after));
        }

        private static string FormatChange(string before, string after) => $"<color=#B4C4DA>{before}</color>  >  <color=#68F5AE>{after}</color>";
    }
}
