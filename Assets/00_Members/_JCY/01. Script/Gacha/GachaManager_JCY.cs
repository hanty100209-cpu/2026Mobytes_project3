using System;
using System.Collections;
using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using _KTH._02_Scripts.CoreLib;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Object = System.Object;

namespace _00_Members._JCY._01._Script.Gacha
{
    public class GachaManager_JCY : MonoSingleton<GachaManager_JCY>
    {
        [Header("유닛 SO")]
        [SerializeField] private UnitDataListSO allUnitSO;
        [SerializeField] private CurrentUnitSO currentUnitSO;
        [SerializeField] private List<GachaVisual> currentUnitVisual;
        
        [Header("UI 관련")]
        [SerializeField] private CanvasGroup gachaPanel;
        [SerializeField] private RectTransform[] displayRTfs = new RectTransform[10];
        [SerializeField] private RectTransform displayRTf;
        [SerializeField] private GachaVisual _gachaVisual; 
        [SerializeField] private float moveDuration;
        [SerializeField] private GameObject[] gachaBtns;


        [SerializeField] private CharactorCollector _charactorCollector;
        private UnitDataSO data;
        private bool isGacha;
        private bool allFade = false;


        private void Start()
        {
            SetPanel(false);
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
            SetPanel(true);
        }

        public void GachaEnd()
        {
            if (isGacha)
            {
                StartCoroutine(GachaEned());
            }
        }
        private IEnumerator GachaEned()
        {
            if (!allFade)
            {
                AllFade(); 
                yield return new WaitForSeconds(1.5f);
            }

            allFade = false;
            
            foreach (var unit in currentUnitVisual)
            {
                Destroy(unit.gameObject);
            }
            currentUnitVisual.Clear();
            SetPanel(false);
            isGacha = false;
        }

        public void GachaDisplay(RectTransform rect)
        {
            GachaVisual visual = Instantiate(_gachaVisual, displayRTf);
            visual.VisualSet(data);
            
            currentUnitVisual.Add(visual);
            

            RectTransform currRect = visual.GetComponent<RectTransform>();
            currRect.DOMove(rect.position, 1f).SetEase(Ease.InOutQuad);
        }

        public void AllFade()
        {
            if(allFade)
                return;
            foreach (var visual in currentUnitVisual)
            {
                visual.Fade();
            }

            allFade = true;
        }
        
        private void SetPanel(bool on)
        {
            gachaPanel.alpha = on ? 1f : 0f;
            gachaPanel.blocksRaycasts = on;
            gachaPanel.interactable = on;
        }
    }
}
