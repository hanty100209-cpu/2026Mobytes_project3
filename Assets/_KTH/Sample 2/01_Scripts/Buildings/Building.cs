using UnityEngine;
using UnityEngine.EventSystems;

namespace _KTH.Sample_2._01_Scripts.Buildings
{
    public class Building : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private DemolishBtn _demolishBtn;
        private RepairBtn _repairBtn;

        private void Awake()
        {
            _demolishBtn = GetComponentInChildren<DemolishBtn>();
            _repairBtn = GetComponentInChildren<RepairBtn>();
            HideDemolishBtn();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            ShowDemolishBtn();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            HideDemolishBtn();
        }

        private void ShowDemolishBtn()
        {
            _demolishBtn.gameObject.SetActive(true);
            _repairBtn.gameObject.SetActive(true);
        }

        private void HideDemolishBtn()
        {
            _demolishBtn.gameObject.SetActive(false);
            _repairBtn.gameObject.SetActive(false);
        }
    }
}