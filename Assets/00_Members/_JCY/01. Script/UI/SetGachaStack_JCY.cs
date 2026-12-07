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

    public void SetCompact(UnitDataSO unit, int unitId, UnitDataListSO unitList)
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
        rankBadge.sprite = unitList.UnitFrame(unit);
        rankText.SetText(unit.Rank.ToString());
    }

    public void Set(UnitDataSO unit)
    {
        icon.sprite = unit.Visual.VisualSprite;
        charctorTxt.text = $"{unit.Name}({unit.Rank})을(를) 뽑았습니다.";
    }
}
