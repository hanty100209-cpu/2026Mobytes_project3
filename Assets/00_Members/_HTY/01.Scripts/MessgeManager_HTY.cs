using System.Collections;
using _KTH._02_Scripts.CoreLib;
using TMPro;
using UnityEngine;

public class MessgeManager_HTY : MonoSingleton<MessgeManager_HTY>
{
    [SerializeField] private GameObject _messgeBox;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private float _blinkSpeed = 1f;

    private CanvasGroup _canvasGroup;
    private Coroutine _blinkCoroutine;

    public void ShowBox(string message)
    {
        if (_messgeBox == null) return;

        if (_canvasGroup == null && !_messgeBox.TryGetComponent(out _canvasGroup))
        {
            _canvasGroup = _messgeBox.AddComponent<CanvasGroup>();
        }

        if (!string.IsNullOrEmpty(message) && _text != null)
        {
            _text.text = message;
        }

        _messgeBox.SetActive(true);

        if (_blinkCoroutine != null)
            StopCoroutine(_blinkCoroutine);

        _blinkCoroutine = StartCoroutine(BlinkRoutine());
    }

    public void HideBox()
    {
        if (_blinkCoroutine != null)
        {
            StopCoroutine(_blinkCoroutine);
            _blinkCoroutine = null;
        }

        if (_canvasGroup != null)
            _canvasGroup.alpha = 1f;

        if (_messgeBox != null)
            _messgeBox.SetActive(false);
    }

    private IEnumerator BlinkRoutine()
    {
        float minAlpha = 120f / 255f;//120과 255사이를 깜빡거림
        float maxAlpha = 1f;

        while (true)
        {
            float t = Mathf.PingPong(Time.unscaledTime * _blinkSpeed, 1f);
            _canvasGroup.alpha = Mathf.Lerp(minAlpha, maxAlpha, t);
            yield return null;
        }
    }
}
