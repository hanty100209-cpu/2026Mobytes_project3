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
    // 드롭다운에 보여줄 언어 코드. 순서 = 드롭다운 항목 순서 = flags 순서. 여기 없는 언어(예: ar)는 표시되지 않음
    [SerializeField] private string[] localeCodes = { "ko", "en", "ja", "zh", "fr", "es", "ru" };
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

        // 드롭다운 항목 수를 localeCodes 수에 맞춤 (기존에 적어둔 표시 이름은 유지)
        if (_dropdown.options.Count > localeCodes.Length)
            _dropdown.options.RemoveRange(localeCodes.Length, _dropdown.options.Count - localeCodes.Length);
        for (int i = _dropdown.options.Count; i < localeCodes.Length; i++)
        {
            var locale = LocalizationSettings.AvailableLocales.GetLocale(localeCodes[i]);
            _dropdown.options.Add(new TMP_Dropdown.OptionData(locale != null ? locale.LocaleName : localeCodes[i]));
        }
        _dropdown.RefreshShownValue();

        var selected = LocalizationSettings.SelectedLocale;
        int current = selected != null ? Array.IndexOf(localeCodes, selected.Identifier.Code) : -1;
        if (current >= 0)
        {
            _dropdown.SetValueWithoutNotify(current);
            ChangeFlag(current);
        }
        _dropdown.interactable = true;
    }

    private void OnLanguageChanged(int index)
    {
        if (index < 0 || index >= localeCodes.Length) return;
        var locale = LocalizationSettings.AvailableLocales.GetLocale(localeCodes[index]);
        if (locale == null) return;
        LocalizationSettings.SelectedLocale = locale;
        ChangeFlag(index);
    }

    public void ChangeFlag(int index)
    {
        if (flagImage == null) return;
        flagImage.enabled = flags != null && index >= 0 && index < flags.Length && flags[index] != null;
        if (flagImage.enabled) flagImage.sprite = flags[index];
    }
}
