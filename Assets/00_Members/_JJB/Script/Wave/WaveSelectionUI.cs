using System;
using UnityEngine;

namespace _00_Members._JJB.Script.Wave
{
    public class WaveSelectionUI : MonoBehaviour
    {
        [SerializeField] private GameObject[] selectPanels;
        [SerializeField] private JJBWaveManager waveManager;
        
        private Action onSelectionComplete;
        
        private void Awake()
        {
            SetPanelsActive(true);
        }

        private void Start()
        {
            waveManager = JJBWaveManager.Instance;

            if (waveManager == null)
            {
                return;
            }
            
            waveManager.OnCharacterSelectRequested += OpenPanels;
        }

        private void OnDestroy()
        {
            if (waveManager == null)
            {
                return;
            }

            waveManager.OnCharacterSelectRequested -= OpenPanels;
        }

        private void OpenPanels(Action onComplete)
        {
            onSelectionComplete = onComplete;
            SetPanelsActive(true);
        }

        public void CompleteSelection()
        {
            if (!IsAnyPanelActive())
            {
                return;
            }

            SetPanelsActive(false);

            if (onSelectionComplete != null)
            {
                Action callback = onSelectionComplete;
                onSelectionComplete = null;
                callback.Invoke();
            }
            else if (waveManager != null)
            {
                waveManager.StartWave();
            }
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