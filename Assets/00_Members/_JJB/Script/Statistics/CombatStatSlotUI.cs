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

        [SerializeField] private Image damageFill;
        [SerializeField] private Image portraitFrame;

        public void SetData(UnitCombatStat stat, long maxDamage)
        {
            bool leader = maxDamage > 0 && stat.Damage == maxDamage;
            Color accent = leader ? new Color32(255, 203, 76, 255) : new Color32(70, 211, 255, 255);
            damageFill.fillAmount = maxDamage > 0 ? (float)stat.Damage / maxDamage : 0f;
            damageFill.color = portraitFrame.color = damageText.color = accent;
            if (portraitImage != null)
            {
                portraitImage.sprite = stat.Unit.Visual.Icon;
                portraitImage.enabled = portraitImage.sprite != null;
            }

            nameText?.SetText(stat.Unit.LocalizedName);
            damageText?.SetText(L10n.Get("combat_damage", "Damage") + $"   {stat.Damage:N0}");
            killsText?.SetText($"<color=#A1C2DF>{L10n.Get("combat_kills", "Kills")}</color>  {stat.Kills:N0}");
            dpsText?.SetText($"<color=#A1C2DF>DPS</color>  {stat.Dps:N1}");
        }
    }
}