using UnityEngine;
using System.Collections;
using UnityEngine.UI;

namespace _00_Members._KTH._02_Scripts.UI
{
    public enum PopupType
    {
        Quest = 0,
        CharacterInfo = 1,
        Shop = 2,
        Profile = 3,
        Pause = 4,
        Inform,
        BuyGacha,
        GachaHistory,
        GachaRates,
        EmptyFormation,
        NickName,
        FistNickName,
        FinalWave
    }

    public class Panels : MonoBehaviour
    {
        public event System.Action<GameObject> PopupChanged;

        [SerializeField] private GameObject[] popups;
        [SerializeField] private Button questCloseButton;
        [SerializeField] private bool fitPortraitPopups;

        private GameObject currentPopup;
        private GameObject overlayPopup;
        private Coroutine entrance;
        private Vector2 restingPosition;
        private Vector3 restingScale;

        private void Awake()
        {
            if (questCloseButton != null)
                questCloseButton.onClick.AddListener(Close);

            if (currentPopup == null)
                gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (questCloseButton != null)
                questCloseButton.onClick.RemoveListener(Close);
        }

        public void Open(int index)
        {
            if (popups == null || index < 0 || index >= popups.Length ||
                popups[index] == null)
            {
                Debug.LogWarning($"Popup reference is missing at index {index}.", this);
                return;
            }

            if (currentPopup == popups[index] && currentPopup.activeInHierarchy)
                return;

            HideCurrentPopup();
            currentPopup = popups[index];
            var popupRect = (RectTransform)currentPopup.transform;
            restingPosition = popupRect.anchoredPosition;
            restingScale = popupRect.localScale;
            var parentRect = (RectTransform)transform;
            float slideDistance = Mathf.Min(parentRect.rect.height * 0.08f, 124f);
            popupRect.anchoredPosition = restingPosition - Vector2.up * slideDistance;
            currentPopup.SetActive(true);
            gameObject.SetActive(true);
            FitCurrentPopup();
            entrance = StartCoroutine(PlayEntrance(popupRect, slideDistance));
            PopupChanged?.Invoke(currentPopup);
        }

        // 지금 열린 팝업은 그대로 두고 그 위에 팝업을 하나 더 띄운다. (예: 입력창 위 경고창)
        public void OpenOverlay(int index)
        {
            if (currentPopup == null || !currentPopup.activeInHierarchy)
            {
                Open(index);
                return;
            }

            if (popups == null || index < 0 || index >= popups.Length ||
                popups[index] == null)
            {
                Debug.LogWarning($"Popup reference is missing at index {index}.", this);
                return;
            }

            if (popups[index] == currentPopup) return;

            HideOverlay();
            overlayPopup = popups[index];
            overlayPopup.transform.SetAsLastSibling();   // 입력창보다 뒤에 그려지지 않도록 맨 위로
            overlayPopup.SetActive(true);
        }

        private bool HideOverlay()
        {
            if (overlayPopup == null) return false;
            overlayPopup.SetActive(false);
            overlayPopup = null;
            return true;
        }

        public void Close()
        {
            // 덧띄운 팝업이 있으면 그것만 닫고 아래 팝업은 유지한다.
            if (HideOverlay()) return;

            HideCurrentPopup();
            gameObject.SetActive(false);
            PopupChanged?.Invoke(null);
        }

        public void Close(GameObject popup)
        {
            if (overlayPopup != null && overlayPopup == popup)
                HideOverlay();
            else if (currentPopup == popup)
                Close();
        }

        private void HideCurrentPopup()
        {
            HideOverlay();

            if (entrance != null)
            {
                StopCoroutine(entrance);
                entrance = null;
            }

            if (currentPopup == null)
                return;

            currentPopup.SetActive(false);
            var popup = (RectTransform)currentPopup.transform;
            popup.anchoredPosition = restingPosition;
            if (fitPortraitPopups)
                popup.localScale = restingScale;
            currentPopup = null;
        }

        private void OnRectTransformDimensionsChange() => FitCurrentPopup();

        private void FitCurrentPopup()
        {
            if (!fitPortraitPopups || currentPopup == null) return;

            var available = ((RectTransform)transform).rect.size;
            var popup = (RectTransform)currentPopup.transform;
            Vector2 size = Vector2.Scale(popup.rect.size, restingScale);
            if (available.x <= 0f || available.y <= 0f || size.x <= 0f || size.y <= 0f)
                return;

            const float popupMarginScale = 0.92f;
            float factor = Mathf.Min(PortraitPageFit.GetFittedWidth(available) /
                Mathf.Max(available.x, size.x), available.y / size.y) * popupMarginScale;
            popup.localScale = new Vector3(restingScale.x * factor,
                restingScale.y * factor, restingScale.z);
        }

        private IEnumerator PlayEntrance(RectTransform popup, float slideDistance)
        {
            const float riseDuration = 0.18f;
            const float settleDuration = 0.08f;
            Vector2 start = popup.anchoredPosition;
            float overshoot = slideDistance * 0.055f;
            Vector2 peak = restingPosition + Vector2.up * overshoot;
            for (float elapsed = 0f; elapsed < riseDuration; elapsed += Time.unscaledDeltaTime)
            {
                float remaining = 1f - elapsed / riseDuration;
                float eased = 1f - remaining * remaining * remaining;
                popup.anchoredPosition = Vector2.Lerp(start, peak, eased);
                yield return null;
            }

            for (float elapsed = 0f; elapsed < settleDuration; elapsed += Time.unscaledDeltaTime)
            {
                float eased = Mathf.SmoothStep(0f, 1f, elapsed / settleDuration);
                popup.anchoredPosition = Vector2.Lerp(peak, restingPosition, eased);
                yield return null;
            }

            popup.anchoredPosition = restingPosition;
            entrance = null;
        }
    }
}
