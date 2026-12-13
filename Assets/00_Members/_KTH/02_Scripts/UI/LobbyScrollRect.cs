using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace _00_Members._KTH._02_Scripts.UI
{
    public sealed class LobbyScrollRect : ScrollRect
    {
        private bool? horizontalGesture;
        private float decisionDistance;
        private bool raisedFrameRate;

        protected override void OnEnable()
        {
            base.OnEnable();
            raisedFrameRate = Application.isPlaying && Application.isMobilePlatform && Application.targetFrameRate < 0;
            if (raisedFrameRate) Application.targetFrameRate = 60;
        }

        protected override void OnDisable()
        {
            if (raisedFrameRate && Application.targetFrameRate == 60) Application.targetFrameRate = -1;
            raisedFrameRate = false;
            base.OnDisable();
        }

        public override void OnBeginDrag(PointerEventData eventData)
        {
            horizontalGesture = null;
            decisionDistance = Screen.width * 0.03f;
            var snap = GetComponent<HorizontalScrollSnap>();
            snap.FastSwipeThreshold = Mathf.RoundToInt(((RectTransform)transform).rect.width * 0.16f);
            base.OnBeginDrag(eventData);
        }

        public override void OnDrag(PointerEventData eventData)
        {
            // 손가락이 처음 움직인 방향을 고정해 세로 스크롤이 탭 전환으로 바뀌지 않게 한다.
            if (!horizontalGesture.HasValue)
            {
                Vector2 delta = eventData.position - eventData.pressPosition;
                if (delta.sqrMagnitude < decisionDistance * decisionDistance) return;
                horizontalGesture = Mathf.Abs(delta.x) > Mathf.Abs(delta.y) * 1.6f;
            }

            if (horizontalGesture.Value) base.OnDrag(eventData);
        }
    }
}
