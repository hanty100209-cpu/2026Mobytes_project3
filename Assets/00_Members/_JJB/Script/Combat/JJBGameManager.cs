using _KTH._02_Scripts.CoreLib;
using _00_Members._KTH._02_Scripts.UI;
using csiimnida.CSILib.SoundManager.RunTime;
using TMPro;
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
        [SerializeField] private TMP_Text battleSpeedText;

        private bool isPaused;
        private const int MaxBattleSpeed = 3;
        private int battleSpeed = 1;
        private JJBCombatStateMachine combatStateMachine;
        private SoundManager soundManager;

        protected override void Awake()
        {
            WaveManager = GetComponent<JJBWaveManager>();
            combatStateMachine = GetComponent<JJBCombatStateMachine>();
            soundManager = FindAnyObjectByType<SoundManager>();
            base.Awake();
        }

        private void OnEnable()
        {
            combatStateMachine.OnStateChanged += OnCombatStateChanged;
            panels.PopupChanged += OnPopupChanged;
            resumeButton.onClick.AddListener(Resume);
            ApplyBattleSpeed();
        }

        private void OnDisable()
        {
            if (combatStateMachine != null)
                combatStateMachine.OnStateChanged -= OnCombatStateChanged;
            if (panels != null)
                panels.PopupChanged -= OnPopupChanged;
            if (resumeButton != null)
                resumeButton.onClick.RemoveListener(Resume);
            isPaused = false;
            if (soundManager != null)
                soundManager.SetBackgroundHighPass(false);
            battleSpeed = 1;
            ApplyBattleSpeed();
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
            isPaused = paused;
            if (soundManager != null)
                soundManager.SetBackgroundHighPass(paused);
            ApplyBattleSpeed();
        }

        public void CycleBattleSpeed()
        {
            if (isPaused) return;

            battleSpeed = battleSpeed % MaxBattleSpeed + 1;
            ApplyBattleSpeed();
        }

        private void OnCombatStateChanged(JJBCombatState state)
        {
            if (state != JJBCombatState.GameStart) return;

            battleSpeed = 1;
            ApplyBattleSpeed();
        }

        private void ApplyBattleSpeed()
        {
            Time.timeScale = isPaused ? 0f : battleSpeed;
            if (battleSpeedText != null)
                battleSpeedText.SetText($"x{battleSpeed}");
        }
    }
}
