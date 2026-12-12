using System;
using UnityEngine;

namespace _00_Members._JJB.Script.Wave
{
    public class WaveSelectionUI : MonoBehaviour
    {
        [SerializeField] private GameObject[] selectPanels;
        
        private Action onSelectionComplete;
        
        private void Awake()
        {
            SetPanelsActive(true);
        }

        private void Start()
        {
            JJBWaveManager.Instance.OnWaveCleared += HandleWaveCleared;
        }

        private void OnDestroy()
        {
            JJBWaveManager.Instance.OnWaveCleared -= HandleWaveCleared;
        }

        private void HandleWaveCleared(int stageNumber, int waveNumber)
        {
            SetPanelsActive(true);
        }

        public void CompleteSelection()
        {
            if (!IsAnyPanelActive())
            {
                return;
            }

            SetPanelsActive(false);
            JJBWaveManager.Instance?.StartWave();
        }

        private void SetPanelsActive(bool isActive)
        {
            if (selectPanels == null)
            {
                return;
            }

            foreach (GameObject panel in selectPanels)
            {
                if (panel != null)
                {
                    panel.SetActive(isActive);
                }
            }
        }

        private bool IsAnyPanelActive()
        {
            if (selectPanels == null)
            {
                return false;
            }

            foreach (GameObject panel in selectPanels)
            {
                if (panel != null && panel.activeSelf)
                {
                    return true;
                }
            }

            return false;
        }
    }
}