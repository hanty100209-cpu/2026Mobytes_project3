using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._Tutorial
{
    public class TutorialUI : MonoBehaviour
    {
        [Header("배경 / 대사")]
        [SerializeField] private GameObject overlayRoot;
        [SerializeField] private CanvasGroup dim;
        [SerializeField] private GameObject messageBox;
        [SerializeField] private TMP_Text messageText;
        [Range(0f, 1f)] [SerializeField] private float messageDim = 0.6f;  

        [Header("손가락")]
        [SerializeField] private RectTransform finger;
        [SerializeField] private Image fingerImage;
        [SerializeField] private float blinkTime = 0.4f;  
        [SerializeField] private float blinkMinAlpha = 0.3f;
        [SerializeField] private float dragTime = 1.2f;   

        [Header("강조")]
        [SerializeField] private int highlightOrder = 105; 

        private Canvas highlightCanvas;
        private GraphicRaycaster highlightRaycaster;
        private bool isDragging;    
        private bool isWaitingDrop;  
        private RectTransform followTarget; 

        private void Awake()
        {
            fingerImage.raycastTarget = false;   
            Hide();
        }

        private void LateUpdate()
        {
            if (followTarget == null) return;
            finger.anchoredPosition = ScreenToFingerPos(GetScreenCenter(followTarget));
        }

        public void Show(string message, float dimAlpha, bool block)
        {
            overlayRoot.SetActive(true);

            bool hasMessage = !string.IsNullOrEmpty(message);
            if (hasMessage) dimAlpha = Mathf.Max(dimAlpha, messageDim);

            dim.DOKill();
            dim.DOFade(dimAlpha, 0.2f).SetUpdate(true);
            dim.blocksRaycasts = block;

            messageBox.SetActive(hasMessage);
            messageText.text = message;
        }

        public bool IsMessageShown => messageBox.activeSelf;

        public void HideMessage()
        {
            messageBox.SetActive(false);
        }

        public void Hide()
        {
            StopFinger();
            Unhighlight();
            overlayRoot.SetActive(false);
        }

        public void PointAt(RectTransform target, bool flip)
        {
            BlinkAt(GetScreenCenter(target), flip);
            followTarget = target;
        }

        private void BlinkAt(Vector2 screenPos, bool flip)
        {
            StopFinger();

            finger.gameObject.SetActive(true);
            finger.localScale = new Vector3(flip ? -1f : 1f, 1f, 1f);
            finger.anchoredPosition = ScreenToFingerPos(screenPos);

            fingerImage.DOFade(blinkMinAlpha, blinkTime).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
        }

        public void DragFinger(RectTransform card, Vector3 worldPos)
        {
            DragFingerScreen(GetScreenCenter(card), Camera.main.WorldToScreenPoint(worldPos), LoopType.Restart);
        }

        public void DragFingerWorld(Vector3 fromWorld, Vector3 toWorld)
        {
            DragFingerScreen(Camera.main.WorldToScreenPoint(fromWorld), Camera.main.WorldToScreenPoint(toWorld), LoopType.Restart);
        }

        public void SwipeFingerVertical()
        {
            Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            Vector2 offset = new Vector2(0f, Screen.height * 0.15f);
            DragFingerScreen(center - offset, center + offset, LoopType.Yoyo);
        }

        private void DragFingerScreen(Vector2 fromScreen, Vector2 toScreen, LoopType loop)
        {
            if (isDragging) return;

            StopFingerTween();
            isDragging = true;
            finger.gameObject.SetActive(true);
            finger.localScale = Vector3.one;
            SetFingerAlpha(1f);

            finger.anchoredPosition = ScreenToFingerPos(fromScreen);
            finger.DOAnchorPos(ScreenToFingerPos(toScreen), dragTime).SetEase(Ease.InOutSine)
                .SetLoops(-1, loop).SetUpdate(true);
        }

        public void BlinkAtDropPoint(Vector3 worldPos)
        {
            if (isWaitingDrop) return;

            BlinkAt(Camera.main.WorldToScreenPoint(worldPos), false);
            isWaitingDrop = true;
        }

        public void StopFinger()
        {
            StopFingerTween();
            finger.gameObject.SetActive(false);
        }

        private void StopFingerTween()
        {
            followTarget = null;
            isDragging = false;
            isWaitingDrop = false;
            finger.DOKill();
            fingerImage.DOKill();
            SetFingerAlpha(1f);
        }

        private void SetFingerAlpha(float alpha)
        {
            Color color = fingerImage.color;
            color.a = alpha;
            fingerImage.color = color;
        }

        public void Highlight(RectTransform target)
        {
            Unhighlight();

            if (target.GetComponent<Canvas>() != null) return;

            highlightCanvas = target.gameObject.AddComponent<Canvas>();
            highlightCanvas.overrideSorting = true;
            highlightCanvas.sortingOrder = highlightOrder;
            highlightRaycaster = target.gameObject.AddComponent<GraphicRaycaster>();
        }

        public void Unhighlight()
        {
            if (highlightRaycaster != null) DestroyImmediate(highlightRaycaster);
            if (highlightCanvas != null) DestroyImmediate(highlightCanvas);
            highlightRaycaster = null;
            highlightCanvas = null;
        }

        private Vector2 GetScreenCenter(RectTransform target)
        {
            Vector3 center = target.TransformPoint(target.rect.center);
            return RectTransformUtility.WorldToScreenPoint(null, center);
        }

        private Vector2 ScreenToFingerPos(Vector2 screenPos)
        {
            RectTransform parent = (RectTransform)finger.parent;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPos, null, out Vector2 localPos);
            return localPos;
        }
    }
}
