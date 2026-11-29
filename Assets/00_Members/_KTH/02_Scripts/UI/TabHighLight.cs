using System.Collections;
using TMPro;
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
        public TMP_Text label;
    }

    [RequireComponent(typeof(HorizontalScrollSnap))]
    public class TabHighLight : MonoBehaviour
    {
        public Buttons[] tabBackgrounds;

        [SerializeField] private Color activeColor = new Color32(38, 133, 148, 255);
        [SerializeField] private Color inactiveColor = new Color32(28, 93, 105, 255);
        [SerializeField] private Sprite activeSprite;
        [SerializeField] private Sprite inactiveSprite;
        [SerializeField, Min(1f)] private float selectedHeightScale = 1f;
        [SerializeField, Min(0f)] private float resizeDuration = 0.18f;

        private Vector3[] baseScales;
        private Vector3[] startScales;
        private int selectedTab = -1;
        private Coroutine resize;

        private void Start()
        {
            if (selectedTab < 0)
                SetActiveTab(GetComponent<HorizontalScrollSnap>().StartingScreen);
        }

        public void SetActiveTab(int pageIndex)
        {
            if (pageIndex < 0 || pageIndex >= tabBackgrounds.Length || pageIndex == selectedTab)
                return;

            if (baseScales == null)
            {
                baseScales = new Vector3[tabBackgrounds.Length];
                startScales = new Vector3[tabBackgrounds.Length];
                for (int i = 0; i < tabBackgrounds.Length; i++)
                    baseScales[i] = tabBackgrounds[i].tabBackgrounds.rectTransform.localScale;
            }

            bool animate = selectedTab >= 0 && selectedHeightScale > 1f && resizeDuration > 0f;
            selectedTab = pageIndex;
            if (resize != null)
                StopCoroutine(resize);

            for (int i = 0; i < tabBackgrounds.Length; i++)
            {
                Buttons tab = tabBackgrounds[i];
                bool isActive = i == pageIndex;
                tab.tabBackgrounds.color = isActive ? activeColor : inactiveColor;
                if (activeSprite != null && inactiveSprite != null)
                    tab.tabBackgrounds.sprite = isActive ? activeSprite : inactiveSprite;
                tab.selectImage.enabled = isActive;
                startScales[i] = tab.tabBackgrounds.rectTransform.localScale;
                if (tab.label != null)
                    tab.label.enabled = false;
            }

            if (animate && isActiveAndEnabled)
                resize = StartCoroutine(ResizeTabs());
            else
                FinishResize();
        }

        private void OnDisable()
        {
            if (resize == null)
                return;

            StopCoroutine(resize);
            FinishResize();
        }

        private IEnumerator ResizeTabs()
        {
            for (float elapsed = 0f; elapsed < resizeDuration; elapsed += Time.unscaledDeltaTime)
            {
                float progress = Mathf.SmoothStep(0f, 1f, elapsed / resizeDuration);
                for (int i = 0; i < tabBackgrounds.Length; i++)
                {
                    tabBackgrounds[i].tabBackgrounds.rectTransform.localScale =
                        Vector3.Lerp(startScales[i], GetTargetScale(i), progress);
                }

                yield return null;
            }

            FinishResize();
        }

        private void FinishResize()
        {
            for (int i = 0; i < tabBackgrounds.Length; i++)
            {
                Buttons tab = tabBackgrounds[i];
                tab.tabBackgrounds.rectTransform.localScale = GetTargetScale(i);
                if (tab.label != null)
                    tab.label.enabled = i == selectedTab;
            }

            resize = null;
        }

        private Vector3 GetTargetScale(int index)
        {
            Vector3 scale = baseScales[index];
            if (index == selectedTab)
                scale.y *= selectedHeightScale;
            return scale;
        }
    }
}
