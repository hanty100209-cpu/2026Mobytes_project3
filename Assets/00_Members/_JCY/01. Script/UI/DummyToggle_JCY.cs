using UnityEngine;
using UnityEngine.UI;

// 기능 없이 모양만 바뀌는 더미 스위치 (알림 등 아직 기능이 없는 설정용)
// 누를 때마다 켜짐/꺼짐 모양만 바뀌고, 값은 저장되지 않는다.
// VibrationToggle_JCY에서 진동 기능만 뺀 구조.
public class DummyToggle_JCY : MonoBehaviour
{
    [SerializeField] private Image background;       // 스위치 배경 (비우면 이 오브젝트의 Image)
    [SerializeField] private RectTransform handle;   // 동그란 손잡이 (비우면 자식 "Handle")
    [SerializeField] private Sprite onSprite;        // 켜짐 배경
    [SerializeField] private Sprite onButtonSprite;  // 켜짐 손잡이
    [SerializeField] private Sprite offSprite;       // 꺼짐 배경
    [SerializeField] private Sprite offButtonSprite; // 꺼짐 손잡이
    [SerializeField] private float handleOnX = 43.1f;   // 켜짐일 때 손잡이 X 위치
    [SerializeField] private float handleOffX = -43.1f; // 꺼짐일 때 손잡이 X 위치
    [SerializeField] private bool isOn = true;          // 처음 상태

    private Image handleImage;

    private void Awake()
    {
        if (background == null) background = GetComponent<Image>();
        if (handle == null)
        {
            Transform found = transform.Find("Handle");
            if (found != null) handle = (RectTransform)found;
        }
        if (handle != null) handleImage = handle.GetComponent<Image>();

        // 스위치 전체를 누를 수 있게 Button을 붙인다 (이미 있으면 그걸 쓴다)
        Button button = GetComponent<Button>();
        if (button == null)
        {
            button = gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
        }
        button.onClick.AddListener(Toggle);
    }

    private void OnEnable() => Refresh();

    public void Toggle()
    {
        isOn = !isOn;
        Refresh();
    }

    private void Refresh()
    {
        if (background != null)
        {
            Sprite sprite = isOn ? onSprite : offSprite;
            if (sprite != null) background.sprite = sprite;
        }

        if (handleImage != null)
        {
            Sprite button = isOn ? onButtonSprite : offButtonSprite;
            if (button != null) handleImage.sprite = button;
        }

        if (handle != null)
        {
            Vector2 pos = handle.anchoredPosition;
            pos.x = isOn ? handleOnX : handleOffX;
            handle.anchoredPosition = pos;
        }
    }
}
