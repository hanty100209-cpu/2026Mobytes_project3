using _KTH.Sample_1._02.Scripts.Game;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH.Sample_1._02.Scripts.UI.PanelStageUI.StageUIs
{
    public class WaveUI : StageUI
    {
        [SerializeField] private Button startButton;
        private WaveManager wave;
        private GameManager game;
        public WaveManager Wave => wave;

        protected override bool Bind(GameManager manager)
        {
            game = manager;
            wave = game.wave;
            if (wave == null) return false;
            wave.OnWaveChanged += RefreshView;
            wave.OnWaveCompleted += RefreshButton;
            game.OnGameFinished += HandleGameFinished;
            if (startButton != null) startButton.onClick.AddListener(StartWave);
            return true;
        }

        protected override void Unbind()
        {
            if (wave != null)
            {
                wave.OnWaveChanged -= RefreshView;
                wave.OnWaveCompleted -= RefreshButton;
            }
            if (game != null) game.OnGameFinished -= HandleGameFinished;
            if (startButton != null) startButton.onClick.RemoveListener(StartWave);
        }

        protected override void RefreshView()
        {
            if (wave != null) ShowAmount(wave.CurrentWave + 1);
            RefreshButton();
        }

        private void StartWave()
        {
            if (game != null) game.StartWave();
            RefreshButton();
        }

        private void HandleGameFinished(bool victory) => RefreshButton();

        private void RefreshButton()
        {
            if (startButton != null)
                startButton.interactable = game != null && game.CanStartWave;
        }
    }
}

