using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.UI.PanelStageUI
{
    public class PanelUI : MonoBehaviour
    {
        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}