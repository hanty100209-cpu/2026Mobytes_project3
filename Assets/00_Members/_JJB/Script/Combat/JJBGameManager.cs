using _KTH._02_Scripts.CoreLib;
using _00_Members._KTH._02_Scripts.UI;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._JJB.Script
{
    public class JJBGameManager : MonoSingleton<JJBGameManager>
    {
        public JJBWaveManager WaveManager { get; private set; }

        [SerializeField] private Panels panels;
        [SerializeField] private GameObject pausePopup;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Image popupBackdrop;

        private bool isPaused;
        private float previousTimeScale;

        protected override void Awake()
        {
            WaveManager = GetComponent<JJBWaveManager>();
            base.Awake();
        }

        private void OnEnable()
        {
            if (panels != null)
                panels.PopupChanged += OnPopupChanged;
            if (resumeButton != null)
                resumeButton.onClick.AddListener(Resume);
        }

        private void OnDisable()
        {
            if (panels != null)
                panels.PopupChanged -= OnPopupChanged;
            if (resumeButton != null)
                resumeButton.onClick.RemoveListener(Resume);
            SetPaused(false);
        }

        private void OnPopupChanged(GameObject popup)
        {
            SetPaused(pausePopup != null && popup == pausePopup);
        }

        private void Resume()
        {
            if (panels != null)
                panels.Close(pausePopup);
        }

        private void SetPaused(bool paused)
        {
            if (paused == isPaused)
                return;

            if (paused)
            {
                previousTimeScale = Time.timeScale;
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = previousTimeScale;
            }

            isPaused = paused;
        }
    }
}
