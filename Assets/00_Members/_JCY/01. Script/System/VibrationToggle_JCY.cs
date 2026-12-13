using UnityEngine;
using UnityEngine.UI;

//원하는 진동 버튼이 되지않고 , 자세한 수치조정이 어려워서 AI사용해서 작성
public class VibrationToggle_JCY : MonoBehaviour
{
    [SerializeField] private Image background;       // 스위치 배경 (비우면 이 오브젝트의 Image)
    [SerializeField] private RectTransform handle;   // 동그란 손잡이 (비우면 자식 "Handle")
    [SerializeField] private Sprite onSprite;        // 켜짐 배경 (주황)
    [SerializeField] private Sprite onButtonSprite;        
    [SerializeField] private Sprite offSprite;       // 꺼짐 배경 (보라)
    [SerializeField] private Sprite offButtonSprite;     
    [SerializeField] private float handleOnX = 43.1f;   // 켜짐일 때 손잡이 X 위치
    [SerializeField] private float handleOffX = -43.1f; // 꺼짐일 때 손잡이 X 위치
    [SerializeField] private long feedbackMilliseconds = 50; // 켤 때 "켜졌다"는 걸 알려 주는 짧은 진동

    private Image handleImage; // 손잡이 그림 (Awake에서 한 번만 찾아 둔다)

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
        var target = background != null ? background.gameObject : gameObject;
        Button button = target.GetComponent<Button>();
        if (button == null)
        {
            button = target.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
        }
        button.onClick.AddListener(Toggle);
    }

    // 설정 창을 열 때마다 저장된 값으로 모양을 맞춘다
    private void OnEnable() => Refresh();

    public void Toggle()
    {
        bool next = !Vibration_JCY.IsEnabled;
        Vibration_JCY.IsEnabled = next;
        Refresh();

        if (next)
            Vibration_JCY.Vibrate(feedbackMilliseconds);
    }

    private void Refresh()
    {
        bool on = Vibration_JCY.IsEnabled;

        if (background != null)
        {
            Sprite sprite = on ? onSprite : offSprite;
            if (sprite != null) background.sprite = sprite;
        }

        if (handleImage != null)
        {
            Sprite button = on ? onButtonSprite : offButtonSprite;
            if (button != null) handleImage.sprite = button;
        }

        if (handle != null)
        {
            Vector2 pos = handle.anchoredPosition;
            pos.x = on ? handleOnX : handleOffX;
            handle.anchoredPosition = pos;
        }
    }
}
