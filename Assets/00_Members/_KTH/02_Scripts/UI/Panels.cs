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
        EmptyFormation
    }

    public class Panels : MonoBehaviour
    {
        public event System.Action<GameObject> PopupChanged;

        [SerializeField] private GameObject[] popups;
        [SerializeField] private Button questCloseButton;

        private GameObject currentPopup;
        private Coroutine entrance;
        private Vector2 restingPosition;

        private void Awake()
        {
            if (questCloseButton != null)
                questCloseButton.onClick.AddListener(Close);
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

            if (currentPopup == popups[index])
                return;

            HideCurrentPopup();
            currentPopup = popups[index];
            var popupRect = (RectTransform)currentPopup.transform;
            restingPosition = popupRect.anchoredPosition;
            var parentRect = (RectTransform)transform;
            float slideDistance = parentRect.rect.height;
            popupRect.anchoredPosition = restingPosition - Vector2.up * slideDistance;
            currentPopup.SetActive(true);
            gameObject.SetActive(true);
            entrance = StartCoroutine(PlayEntrance(popupRect, slideDistance));
            PopupChanged?.Invoke(currentPopup);
        }

        public void Close()
        {
            HideCurrentPopup();
            gameObject.SetActive(false);
            PopupChanged?.Invoke(null);
        }

        public void Close(GameObject popup)
        {
            if (currentPopup == popup)
                Close();
        }

        private void HideCurrentPopup()
        {
            if (entrance != null)
            {
                StopCoroutine(entrance);
                entrance = null;
            }

            if (currentPopup == null)
                return;

            currentPopup.SetActive(false);
            ((RectTransform)currentPopup.transform).anchoredPosition = restingPosition;
            currentPopup = null;
        }

        private IEnumerator PlayEntrance(RectTransform popup, float slideDistance)
        {
            const float riseDuration = 0.30f;
            const float settleDuration = 0.14f;
            Vector2 start = popup.anchoredPosition;
            float overshoot = slideDistance * 0.025f;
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
