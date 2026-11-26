using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace _00_Members._KTH._02_Scripts.UI
{
    [System.Serializable]
    public struct Buttons
    {
        public Image tabBackgrounds;
        public Image selectImage;
    }
    [RequireComponent(typeof(HorizontalScrollSnap))]
    public class TabHighLight : MonoBehaviour
    {
        public Buttons[] tabBackgrounds;
        
        [SerializeField] private Color activeColor = new Color32(38, 133, 148, 255);
        [SerializeField] private Color inactiveColor = new Color32(28, 93, 105, 255);
        [SerializeField] private Sprite activeSprite;
        [SerializeField] private Sprite inactiveSprite;

        private void Start()
        {
            SetActiveTab(GetComponent<HorizontalScrollSnap>().StartingScreen);
        }

        public void SetActiveTab(int pageIndex)
        {
            for (int i = 0; i < tabBackgrounds.Length; i++)
            {
                bool isActive = i == pageIndex;
                Image background = tabBackgrounds[i].tabBackgrounds;
                background.color = isActive ? activeColor : inactiveColor;
                if (activeSprite != null && inactiveSprite != null)
                    background.sprite = isActive ? activeSprite : inactiveSprite;
                tabBackgrounds[i].selectImage.enabled = isActive;
            }
        }
    }
}
