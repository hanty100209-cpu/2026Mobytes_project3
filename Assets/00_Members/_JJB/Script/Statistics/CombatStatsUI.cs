using System.Collections.Generic;
using UnityEngine;

namespace _00_Members._JJB.Script.Statistics
{
    public class CombatStatsUI : MonoBehaviour
    {
        [SerializeField] private TMPro.TMP_Text title;
        [SerializeField] private CombatStatsTracker tracker;
        [SerializeField] private GameObject panel;
        [SerializeField] private Transform slotParent;
        [SerializeField] private CombatStatSlotUI slotPrefab;

        private readonly List<CombatStatSlotUI> slots = new();

        private void Awake()
        {
            if (panel != null) 
                panel.SetActive(false);
        }

        public void ClosePanel() => SetPanelActive(false);

        public void TogglePanel()
        {
            if (panel == null) 
                return;
            SetPanelActive(!panel.activeSelf);
        }

        private void SetPanelActive(bool active)
        {
            if (panel == null) 
                return;
            panel.SetActive(active);
            if (active) Refresh();
        }

        private void Refresh()
        {
            if (tracker == null || slotParent == null || slotPrefab == null) return;

            if (title != null) title.text = L10n.Get("combat_stats", "Stats");
            var stats = tracker.GetSortedStats();
            var rect = (RectTransform)panel.transform;
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 180f + 180f * Mathf.Max(1, stats.Count));

            while (slots.Count < stats.Count)
            {
                slots.Add(Instantiate(slotPrefab, slotParent));
            }

            for (int i = 0; i < slots.Count; i++)
            {
                bool active = i < stats.Count;
                slots[i].gameObject.SetActive(active);
                if (active) 
                    slots[i].SetData(stats[i], stats[0].Damage);
            }
        }
    }
}