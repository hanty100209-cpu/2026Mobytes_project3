using System.Collections;
using _00_Members._KTH._02_Scripts.Data;
using Coffee.UIExtensions;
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
   [SerializeField] private Image buttonglow;
   [SerializeField] private float duration;
   [SerializeField] private UIParticle _particleUI;
   [SerializeField] private ParticleSystem _particle;
   
   [SerializeField] private Color rareBackground = new Color32(107, 127, 157, 255);
   [SerializeField] private Color superRareBackground = new Color32(132, 95, 175, 255);
   [SerializeField] private Color ultraRareBackground = new Color32(181, 131, 49, 255);
   [SerializeField] private float tum = 0.15f;
   public void VisualSet(UnitDataSO unit)
   {
      _particleUI.Stop();
      name.text = unit.LocalizedName; 
      rank.text = unit.Rank.ToString();
      _image.sprite = unit.Visual.VisualSprite;
      _particleUI.rectTransform.localRotation =
         Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

      
      Color c;
      if (unit.Rank == UnitRank.R) c = rareBackground;
      else if (unit.Rank == UnitRank.SR) c = superRareBackground;
      else c = ultraRareBackground;

      buttonImage.color = c;
      buttonglow.color = c;

      var main = _particle.main;
      main.startColor = c;
   }

   public void Fade()
   {
      buttonImage.DOFade(0, duration);
      
      if (_particle != null)
      {
        StartCoroutine(ParticlePlay());
      }
   }
   private IEnumerator ParticlePlay()
   {
      yield return new WaitForSeconds(tum);
      _particleUI.Play();
      _particleUI.rectTransform.localRotation =
         Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
      
      yield return new WaitForSeconds(1);
      _particleUI.rectTransform.localRotation =
         Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
      
      yield return new WaitForSeconds(1);
      _particleUI.rectTransform.localRotation =
         Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
      
      yield return new WaitForSeconds(1);
      _particle.Stop();
      _particle = null;
   }
}
