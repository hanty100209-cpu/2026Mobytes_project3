using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class TouchCameraScroll_HTY : MonoBehaviour//블로그 & ai 사용 컴포
{
    [Header("스크롤 설정")]
    public float scrollSpeed = 0.5f;
    public float smoothTime = 15f;
    public bool invert = false;
    public float minY = -10f;
    public float maxY = 10f;
    public bool blockOnUI = true;
    public static bool isExternallyLocked = false;

    [Header("움직일 카메라")]
    public Camera targetCamera;

    private bool isInternalLocked = false;
    private bool isDragging = false;
    private Vector2 _lastScreenPos;
    private float _targetY;
    private float _originalHalfHeight;
    private float _lastAspect;
    private float _scrollMin;
    private float _scrollMax;

    private PointerEventData _pointerEventData;
    private readonly List<RaycastResult> _raycastResults = new List<RaycastResult>();

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera != null)
        {
            _targetY = targetCamera.transform.position.y;
            _originalHalfHeight = targetCamera.orthographicSize;
            FitMap();
        }
    }

    private void FitMap()
    {
        float mapWidth = TileMap_HTY.BattleBounds.width;
        _lastAspect = targetCamera.aspect;
        float halfHeight = Mathf.Min(mapWidth * 0.5f / _lastAspect,
            _originalHalfHeight + (maxY - minY) * 0.5f);
        targetCamera.orthographicSize = halfHeight;

        // Preserve the original top and bottom edges of the scrollable area.
        float extra = _originalHalfHeight - halfHeight;
        _scrollMin = minY - extra;
        _scrollMax = maxY + extra;
        _targetY = Mathf.Clamp(_targetY, _scrollMin, _scrollMax);
        Vector3 pos = targetCamera.transform.position;
        pos.y = Mathf.Clamp(pos.y, _scrollMin, _scrollMax);
        targetCamera.transform.position = pos;
    }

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
        if (finger.index != 0 || isExternallyLocked) return; 

        if (blockOnUI && IsPointerOverUI(finger.screenPosition))
        {
            isInternalLocked = true;
            isDragging = false;
        }
        else
        {
            isInternalLocked = false;
            isDragging = true;
            _lastScreenPos = finger.screenPosition;
            if (targetCamera != null)
                _targetY = targetCamera.transform.position.y;
        }
    }

    private void OnFingerMove(Finger finger)
    {
        if (finger.index != 0 || isInternalLocked || isExternallyLocked || !isDragging || targetCamera == null)
            return;

        Vector3 prevWorld = targetCamera.ScreenToWorldPoint(new Vector3(_lastScreenPos.x, _lastScreenPos.y, 10f));
        Vector3 currWorld = targetCamera.ScreenToWorldPoint(new Vector3(finger.screenPosition.x, finger.screenPosition.y, 10f));

        float worldDeltaY = currWorld.y - prevWorld.y;
        float direction = invert ? 1f : -1f;

        _targetY += worldDeltaY * scrollSpeed * direction;
        _targetY = Mathf.Clamp(_targetY, _scrollMin, _scrollMax);

        _lastScreenPos = finger.screenPosition;
    }

    private void LateUpdate()
    {
        if (targetCamera == null) return;
        if (!Mathf.Approximately(targetCamera.aspect, _lastAspect)) FitMap();
        if (isExternallyLocked) return;

        Vector3 pos = targetCamera.transform.position;
        pos.y = Mathf.Lerp(pos.y, _targetY, Time.unscaledDeltaTime * smoothTime);
        targetCamera.transform.position = pos;
    }


    private void OnFingerUp(Finger finger)
    {
        if (finger.index != 0) return;
        isInternalLocked = false;
        isDragging = false;
    }

    private bool IsPointerOverUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null) return false;

        if (_pointerEventData == null)
            _pointerEventData = new PointerEventData(EventSystem.current);

        _pointerEventData.position = screenPosition;
        _raycastResults.Clear();

        EventSystem.current.RaycastAll(_pointerEventData, _raycastResults);

        for (int i = 0; i < _raycastResults.Count; i++)
        {
            if (_raycastResults[i].gameObject.layer == LayerMask.NameToLayer("UI") ||
                _raycastResults[i].gameObject.GetComponentInParent<Canvas>() != null)
            {
                return true;
            }
        }

        return false;
    }
}
