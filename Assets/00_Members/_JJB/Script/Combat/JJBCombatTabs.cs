using _00_Members._JJB.Script;
using UnityEngine;
using UnityEngine.UI;

namespace _JJB.Script
{
    public sealed class JJBCombatTabs : MonoBehaviour
    {
        [SerializeField] private GameObject[] contents;
        [SerializeField] private Image[] tabImages;
        private JJBWaveManager waves;

        private static readonly Color32 Active = new(18, 177, 213, 255);
        private static readonly Color32 Inactive = new(42, 74, 116, 255);

        private void Start()
        {
            waves = JJBWaveManager.Instance;
            waves.WaveBeginning += HideTabs;
            waves.OnWaveCleared += ShowTabs;
            Select(1);
        }

        private void HideTabs() => gameObject.SetActive(false);
        private void ShowTabs(int stage, int wave) => gameObject.SetActive(true);

        private void OnDestroy()
        {
            if (waves == null) return;
            waves.WaveBeginning -= HideTabs;
            waves.OnWaveCleared -= ShowTabs;
        }

        public void Select(int index)
        {
            if (index < 0 || index >= contents.Length)
                return;

            for (int i = 0; i < contents.Length; i++)
            {
                contents[i].SetActive(i == index);
                tabImages[i].color = i == index ? Active : Inactive;
            }
        }
    }
}
