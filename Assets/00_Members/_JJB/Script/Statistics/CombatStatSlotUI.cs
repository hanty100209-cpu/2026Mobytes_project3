using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._JJB.Script.Statistics
{
    public class CombatStatSlotUI : MonoBehaviour
    {
        [SerializeField] private Image portraitImage;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text damageText;
        [SerializeField] private TMP_Text killsText;
        [SerializeField] private TMP_Text dpsText;

        public void SetData(UnitCombatStat stat)
        {
            if (portraitImage != null)
            {
                portraitImage.sprite = stat.Unit.Visual.Icon;
                portraitImage.enabled = portraitImage.sprite != null;
            }

            nameText?.SetText(stat.Unit.LocalizedName);
            damageText?.SetText($"{stat.Damage:N0}");
            killsText?.SetText($"{stat.Kills:N0}");
            dpsText?.SetText($"{stat.Dps:N1}");
        }
    }
}