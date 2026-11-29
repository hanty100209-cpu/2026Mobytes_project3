using _00_Members._KTH._02_Scripts.Data;
using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GachaVisual : MonoBehaviour
{
   [SerializeField] private TextMeshProUGUI rank;
   [SerializeField] private TextMeshProUGUI name;
   [SerializeField] private Image _image;
   [SerializeField] private Image buttonImage;
   [SerializeField] private float duration;
   
   [SerializeField] private Color rareBackground = new Color32(107, 127, 157, 255);
   [SerializeField] private Color superRareBackground = new Color32(132, 95, 175, 255);
   [SerializeField] private Color ultraRareBackground = new Color32(181, 131, 49, 255);
   public void VisualSet(UnitDataSO unit)
   {
      name.text = unit.Name; 
      rank.text = unit.Rank.ToString();
      _image.sprite = unit.Visual.VisualSprite;
      if (unit.Rank == UnitRank.R)
      {
         buttonImage.color = rareBackground;
      }
      else if(unit.Rank == UnitRank.SR)
      {
         buttonImage.color = superRareBackground;
      }
      else
      {
         buttonImage.color = ultraRareBackground;
      }
   }

   public void Fade()
   {
      buttonImage.DOFade(0, duration);
   }
}
