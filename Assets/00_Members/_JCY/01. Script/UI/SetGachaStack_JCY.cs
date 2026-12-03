    using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SetGachaStack_JCY : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI charctorTxt;
    [SerializeField] private Image icon;

    [SerializeField] private Image rankBadge;
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private Image slotBackground;

    public void SetCompact(UnitDataSO unit, int unitId)
    {
        if (unit == null)
        {
            charctorTxt.SetText($"#{unitId}");
            icon.enabled = false;
            rankBadge.gameObject.SetActive(false);
            return;
        }

        icon.sprite = unit.Visual?.Icon ?? unit.Visual?.VisualSprite;
        icon.enabled = icon.sprite != null;
        charctorTxt.SetText(unit.Name);

        rankBadge.gameObject.SetActive(true);
        Color tint = unit.Rank switch
        {
            UnitRank.SR => new Color32(190, 125, 255, 255),
            UnitRank.SSR => new Color32(255, 202, 94, 255),
            _ => new Color32(102, 189, 255, 255)
        };
        rankBadge.color = tint;
        slotBackground.color = tint;
        rankText.SetText(unit.Rank.ToString());
    }

    public void Set(UnitDataSO unit)
    {
        icon.sprite = unit.Visual.VisualSprite;
        charctorTxt.text = $"{unit.Name}({unit.Rank})을(를) 뽑았습니다.";
    }
}
