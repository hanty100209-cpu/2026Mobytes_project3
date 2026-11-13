using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace _00_Members._KTH._02_Scripts.UI
{
    [RequireComponent(typeof(HorizontalScrollSnap))]
    public class TabHighLight : MonoBehaviour
    {
        [SerializeField] private Image[] tabBackgrounds;
        [SerializeField] private Color activeColor = new Color32(38, 133, 148, 255);
        [SerializeField] private Color inactiveColor = new Color32(28, 93, 105, 255);

        private void Start()
        {
            SetActiveTab(GetComponent<HorizontalScrollSnap>().StartingScreen);
        }

        public void SetActiveTab(int pageIndex)
        {
            for (int i = 0; i < tabBackgrounds.Length; i++)
            {
                tabBackgrounds[i].color = i == pageIndex ? activeColor : inactiveColor;
            }
        }
    }
}