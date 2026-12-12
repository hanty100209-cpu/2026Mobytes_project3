using System;
using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using _KTH._02_Scripts;
using _KTH._02_Scripts.Data;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class GachaStackManager_JCY : MonoBehaviour, ISaveable
{
    private const string SaveKey = "GachaHistory";
    private const int MaxEntries = 30;

    [SerializeField] private GachaHistoryRow rowTemplate;
    [SerializeField] private SetGachaStack_JCY baseGacha;
    [SerializeField] private RectTransform content;
    [SerializeField] private UnitDataListSO unitList;

    private readonly List<GachaHistoryRow> rows = new();
    private List<Entry> history = new();
    private SaveManager saveManager;

    [Serializable]
    private class Entry
    {
        public long DrawnAt;
        public int[] UnitIds;
    }

    private void Awake()
    {
        if (rowTemplate == null || baseGacha == null || content == null || unitList == null)
            return;

        saveManager = SaveManager.Instance;
        if (saveManager != null)
        {
            saveManager.Register(this);
            Load(saveManager.CurrentData);
        }
        else
        {
            ClearRows();
        }
    }

    private void OnEnable() => LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    private void OnDisable() => LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;

    // 언어가 바뀌면 이미 만들어 둔 기록 줄("○회 뽑기", 캐릭터 이름)을 새 언어로 다시 그린다
    private void OnLocaleChanged(Locale _)
    {
        if (rowTemplate == null || content == null) return;

        ClearRows();
        foreach (var entry in history)
            AddRow(entry, false);
    }

    private void OnDestroy()
    {
        if (saveManager != null)
            saveManager.Unregister(this);
    }

    public void Record(UnitDataSO[] units)
    {
        if (units == null || units.Length == 0 || rowTemplate == null) return;

        var entry = new Entry
        {
            DrawnAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            UnitIds = Array.ConvertAll(units, unit => unit.ID)
        };
        history.Insert(0, entry);
        AddRow(entry, true);

        if (history.Count > MaxEntries)
        {
            history.RemoveAt(MaxEntries);
            var oldest = rows[MaxEntries];
            rows.RemoveAt(MaxEntries);
            Destroy(oldest.gameObject);
        }

        if (saveManager != null)
        {
            Save(saveManager.CurrentData);
            saveManager.Save();
        }
    }

    public void Save(SaveData data) => data.Set(SaveKey, history);

    public void Load(SaveData data)
    {
        history = data.Get(SaveKey, new List<Entry>()) ?? new List<Entry>();
        history.RemoveAll(entry => entry == null || entry.UnitIds == null || entry.UnitIds.Length == 0);
        if (history.Count > MaxEntries)
            history.RemoveRange(MaxEntries, history.Count - MaxEntries);

        ClearRows();
        foreach (var entry in history)
            AddRow(entry, false);
    }

    private void AddRow(Entry entry, bool newest)
    {
        var row = Instantiate(rowTemplate, content);
        row.Bind(entry.DrawnAt, entry.UnitIds, unitList, baseGacha);

        if (newest)
        {
            row.transform.SetAsFirstSibling();
            rows.Insert(0, row);
        }
        else
        {
            rows.Add(row);
        }
    }

    private void ClearRows()
    {
        foreach (Transform child in content)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        rows.Clear();
    }
}
