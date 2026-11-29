using System;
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
        [SerializeField] private GachaVisual _gachaVisual; 
        [SerializeField] private float moveDuration;


        [SerializeField] private CharactorCollector _charactorCollector;
        private UnitDataSO data;
        private bool isGacha;


        private void Start()
        {
            GachaEned();
        }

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
                
                if(_charactorCollector != null)
                   _charactorCollector.Collect(data);
                GachaDisplay(displayRTfs[i]);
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
            if(_charactorCollector != null)
                _charactorCollector.Collect(data);
            GachaDisplay(displayRTf);
        }

        public void GachaStart()
        {
            isGacha = true;
            gachaPanel.SetActive(true);
        }

        public void GachaEned()
        {
            isGacha = false;
            gachaPanel.SetActive(false);
        }

        public void GachaDisplay(RectTransform rect)
        {
            GachaVisual visual = Instantiate(_gachaVisual, displayRTf);
            visual.VisualSet(data);

            RectTransform currRect = visual.GetComponent<RectTransform>();
            currRect.DOMove(rect.position, 1f).SetEase(Ease.InOutQuad);
        }
    }
}
