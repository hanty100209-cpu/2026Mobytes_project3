using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

//다국어를 처음해보고 , 어떻게 하는건지 빠른 이해를 위해 AI사용 코드는 복붙이 아닌 직접 작성
[RequireComponent(typeof(TMP_Dropdown))]
public class LanguageSelector_JCY : MonoBehaviour
{
    private TMP_Dropdown _dropdown;
    [SerializeField] private Sprite[] flags;
    [SerializeField] private Image flagImage;

    private void Awake()
    {
        _dropdown = GetComponent<TMP_Dropdown>();
        _dropdown.onValueChanged.AddListener(OnLanguageChanged);
    }

    private void OnEnable()
    {
        StartCoroutine(SyncRoutine());
    }

    private IEnumerator SyncRoutine()
    {
        _dropdown.interactable = false;
        yield return LocalizationSettings.InitializationOperation;

        var locales = LocalizationSettings.AvailableLocales.Locales;
        int current = locales.IndexOf(LocalizationSettings.SelectedLocale);

        if (_dropdown.options.Count < locales.Count)
        {
            for (int i = _dropdown.options.Count; i < locales.Count; i++)
                _dropdown.options.Add(new TMP_Dropdown.OptionData(locales[i].LocaleName));
        }
        if (current < 0) { _dropdown.interactable = true; yield break; }
        _dropdown.SetValueWithoutNotify(current);
        ChangeFlag(current);
        _dropdown.interactable = true;
    }
    
    private void OnLanguageChanged(int index)
    {
        if (index < 0 || index >= LocalizationSettings.AvailableLocales.Locales.Count) return;
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[index];
        ChangeFlag(index);
    }

    public void ChangeFlag(int index)
    {
        if (flagImage == null) return;
        flagImage.enabled = flags != null && index >= 0 && index < flags.Length && flags[index] != null;
        if (flagImage.enabled) flagImage.sprite = flags[index];
    }
}
