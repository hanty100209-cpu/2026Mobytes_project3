using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SetGachaStack_JCY : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI charctorTxt;
    [SerializeField] private Image icon;

    public void Set(UnitDataSO unit)
    {
        icon.sprite = unit.Visual.VisualSprite;
        charctorTxt.text = $"{unit.Name}({unit.Rank})을(를) 뽑았습니다.";
    }
}
