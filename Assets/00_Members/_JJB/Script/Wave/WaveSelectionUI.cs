using System;
using UnityEngine;

namespace _00_Members._JJB.Script.Wave
{
    public class WaveSelectionUI : MonoBehaviour
    {
        [SerializeField] private GameObject selectPanel;

        private JJBWaveManager waveManager;
        private Action onSelectionComplete;

        private void Awake()
        {
            selectPanel.SetActive(false);
        }

        private void Start()
        {
            waveManager = JJBWaveManager.Instance;

            if (waveManager == null)
            {
                return;
            }
            
            waveManager.OnCharacterSelectRequested += OpenPanel;
        }

        private void OnDestroy()
        {
            if (waveManager == null)
            {
                return;
            }

            waveManager.OnCharacterSelectRequested -= OpenPanel;
        }

        private void OpenPanel(Action onComplete)
        {
            onSelectionComplete = onComplete;
            selectPanel.SetActive(true);
        }

        public void CompleteSelection()
        {
            if (onSelectionComplete == null)
            {
                return;
            }
            
            selectPanel.SetActive(false);

            Action callback = onSelectionComplete;
            onSelectionComplete = null;
            callback?.Invoke();
        }
    }
}