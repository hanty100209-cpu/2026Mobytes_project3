using System.Collections.Generic;
using UnityEngine;

namespace _00_Members._JJB.Script.Statistics
{
    public class CombatStatsUI : MonoBehaviour
    {
        [SerializeField] private CombatStatsTracker tracker;
        [SerializeField] private GameObject panel;
        [SerializeField] private Transform slotParent;
        [SerializeField] private CombatStatSlotUI slotPrefab;
        [SerializeField] private float refreshInterval = 0.25f;

        private readonly List<CombatStatSlotUI> slots = new();
        private float nextRefreshTime;
        private bool isDirty;

        private void Awake()
        {
            if (panel != null) 
                panel.SetActive(false);
        }

        private void OnEnable()
        {
            if (tracker != null) 
                tracker.OnStatsUpdated += MarkDirty;
        }

        private void OnDisable()
        {
            if (tracker != null) 
                tracker.OnStatsUpdated -= MarkDirty;
        }

        private void Update()
        {
            if (panel == null || !panel.activeSelf) 
                return;
            if (!isDirty && Time.unscaledTime < nextRefreshTime) 
                return;
            if (Time.unscaledTime < nextRefreshTime) 
                return;

            Refresh();
        }

        public void TogglePanel()
        {
            if (panel == null) return;
            SetPanelActive(!panel.activeSelf);
        }

        public void SetPanelActive(bool active)
        {
            if (panel == null) return;
            panel.SetActive(active);
            if (active) Refresh();
        }

        public void Refresh()
        {
            if (tracker == null || slotParent == null || slotPrefab == null) return;

            var stats = tracker.GetSortedStats();

            while (slots.Count < stats.Count)
            {
                slots.Add(Instantiate(slotPrefab, slotParent));
            }

            for (int i = 0; i < slots.Count; i++)
            {
                bool active = i < stats.Count;
                slots[i].gameObject.SetActive(active);
                if (active) slots[i].SetData(stats[i]);
            }

            isDirty = false;
            nextRefreshTime = Time.unscaledTime + refreshInterval;
        }

        private void MarkDirty()
        {
            isDirty = true;
        }
    }
}