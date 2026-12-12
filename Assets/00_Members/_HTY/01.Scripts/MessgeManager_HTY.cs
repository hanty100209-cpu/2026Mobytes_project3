using System.Collections;
using _KTH._02_Scripts.CoreLib;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class MessgeManager_HTY : MonoSingleton<MessgeManager_HTY>
{
    [SerializeField] private GameObject _messgeBox;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private float _blinkSpeed = 1f;

    private CanvasGroup _canvasGroup;
    private Coroutine _blinkCoroutine;

    // 지금 떠 있는 문장의 다국어 키 (언어가 바뀌면 이 키로 다시 그린다)
    private string _currentKey;
    private string _currentFallback;

    private void OnEnable() => LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    private void OnDisable() => LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;

    private void OnLocaleChanged(Locale _)
    {
        if (string.IsNullOrEmpty(_currentKey) || _text == null) return;
        if (_messgeBox == null || !_messgeBox.activeSelf) return;
        _text.text = L10n.Get(_currentKey, _currentFallback);
    }

    /// <summary>
    /// 다국어 표(UI)의 키로 메시지를 띄운다. fallback 은 표에 키가 없을 때 쓸 한국어 원문.
    /// </summary>
    public void ShowBoxKey(string key, string fallback)
    {
        _currentKey = key;
        _currentFallback = fallback;
        ShowBoxInternal(L10n.Get(key, fallback));
    }

    public void ShowBox(string message)
    {
        _currentKey = null;
        _currentFallback = null;
        ShowBoxInternal(message);
    }

    private void ShowBoxInternal(string message)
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
