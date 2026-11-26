using _00_Members._KTH._02_Scripts.Data;
using _KTH._02_Scripts.CoreLib;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._JCY._01._Script.Gacha
{
    public class GachaManager_JCY : MonoSingleton<GachaManager_JCY>
    {
        [Header("유닛 SO")]
        [SerializeField] private UnitDataListSO allUnitSO;
        [SerializeField] private CurrentUnitSO currentUnitSO;
        
        [Header("UI 관련")]
        [SerializeField] private GameObject gachaPanel;
        [SerializeField] private RectTransform[] displayRTfs = new RectTransform[10];
        [SerializeField] private RectTransform displayRTf;
        [SerializeField] private RectTransform showRTf;
        [SerializeField] private Image baseImage;
        [SerializeField] private float moveDuration;

        private UnitDataSO data;
        private bool isGacha;
    

        public void TenGachaStart()
        {
            if (isGacha)
            {
                Debug.Log("가챠 진행중");
                return;
            }
            
            GachaStart();
            
            for (int i = 0; i < 10; i++)
            {
                data = allUnitSO.RandomUnit();
                currentUnitSO.AddUnit(data);
                
                GachaVisual();
            }
        }

        public void OneGachaStart()
        {
            if (isGacha)
            {
                Debug.Log("가챠 진행중");
                return;
            }
            GachaStart();
            
            data = allUnitSO.RandomUnit();
            currentUnitSO.AddUnit(data);
            
            GachaVisual();
        }

        public void GachaStart()
        {
            isGacha = true;
        }

        public void GachaEned()
        {
            isGacha = false;
        }

        public void GachaVisual()
        {
            Image image = Instantiate(baseImage, showRTf);
            image.sprite = data.Visual.VisualSprite;
            RectTransform currRect = image.GetComponent<RectTransform>();
            currRect.DOAnchorPos(displayRTf.position , 1f).SetEase(Ease.InOutQuad);
        }
    }
}
