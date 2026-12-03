using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class TouchCameraScroll_HTY : MonoBehaviour
{
    [Header("스크롤 설정")]
    [Tooltip("손가락 이동 대비 카메라 이동 속도")]
    public float scrollSpeed = 0.01f;

    [Tooltip("체크하면 스크롤 방향이 반대로 바뀝니다")]
    public bool invertDirection = false;

    [Header("카메라 이동 범위 제한 (Y축)")]
    public float minY = -10f;
    public float maxY = 10f; 
    public bool blockOnUI = true;
    public static bool isExternallyLocked = false;

    private bool isInternalLocked = false;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();

        Touch.onFingerDown += OnFingerDown;
        Touch.onFingerMove += OnFingerMove;
        Touch.onFingerUp += OnFingerUp;
    }

    private void OnDisable()
    {
        Touch.onFingerDown -= OnFingerDown;
        Touch.onFingerMove -= OnFingerMove;
        Touch.onFingerUp -= OnFingerUp;

        EnhancedTouchSupport.Disable();
    }

    private void OnFingerDown(Finger finger)
    {
        if (finger.index != 0) return;

        if (blockOnUI && EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject(finger.index))
        {
            isInternalLocked = true;
        }
        else
        {
            isInternalLocked = false;
        }
    }

    private void OnFingerMove(Finger finger)
    {
        if (finger.index != 0 || isInternalLocked || isExternallyLocked)
            return;

        float deltaY = finger.currentTouch.delta.y;
        float direction = invertDirection ? 1f : -1f;

        Vector3 pos = transform.position;
        pos.y += deltaY * scrollSpeed * direction;
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        transform.position = pos;
    }

    private void OnFingerUp(Finger finger)
    {
        if (finger.index != 0) return;
        isInternalLocked = false;
    }

}
