using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GachaVisual : MonoBehaviour
{
   [SerializeField] private TextMeshProUGUI rank;
   [SerializeField] private TextMeshProUGUI name;
   [SerializeField] private Image _image;
   public void VisualSet(UnitDataSO unit)
   {
      name.text = unit.name; 
      rank.text = unit.Rank.ToString();
      _image.sprite = unit.Visual.VisualSprite;
   }
}
