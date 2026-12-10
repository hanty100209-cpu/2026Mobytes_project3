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

        private readonly List<CombatStatSlotUI> slots = new();

        private void Awake()
        {
            if (panel != null) 
                panel.SetActive(false);
        }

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

            var stats = tracker.GetSortedStats();

            while (slots.Count < stats.Count)
            {
                slots.Add(Instantiate(slotPrefab, slotParent));
            }

            for (int i = 0; i < slots.Count; i++)
            {
                bool active = i < stats.Count;
                slots[i].gameObject.SetActive(active);
                if (active) 
                    slots[i].SetData(stats[i]);
            }
        }
    }
}