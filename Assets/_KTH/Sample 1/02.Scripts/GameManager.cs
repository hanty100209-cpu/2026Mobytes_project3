using System;
using _KTH.Sample_1._02.Scripts.Game;
using _KTH.Sample_1._02.Scripts.Game.Combat;
using CSILib.SoundManager.RunTime;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts
{
    public class GameManager : MonoSingleton<GameManager>
    {
        public WaveManager wave;
        public EnemySpawner spawner;
        public ResourceManager resource;
        public PlayerHealthSystem health;

        private bool isGameOver;
        public bool CanStartWave => !isGameOver && wave != null && wave.CanStartWave;
        public event Action<bool> OnGameFinished;

        private void Awake()
        {
            if (wave == null || spawner == null || resource == null || health == null)
            {
                Debug.LogError("GameManager의 매니저 참조를 모두 연결하세요.", this);
                enabled = false;
                return;
            }
            wave.Initialize(spawner, resource, health);
        }

        private void OnEnable()
        {
            if (health == null || wave == null) return;
            health.OnDead += GameOver;
            wave.OnAllWavesCompleted += Victory;
        }

        private void OnDisable()
        {
            if (health != null) health.OnDead -= GameOver;
            if (wave != null)
            {
                wave.OnAllWavesCompleted -= Victory;
                wave.StopWave();
            }
        }

        // 기존 시작 버튼 연결 유지
        public void StartWave()
        {
            if (CanStartWave) wave.StartWave();
        }

        private void Victory() => FinishGame(true);
        private void GameOver() => FinishGame(false);

        private void FinishGame(bool victory)
        {
            if (isGameOver) return;
            isGameOver = true;
            wave.StopWave();
            Debug.Log(victory ? "승리" : "게임 오버");
            OnGameFinished?.Invoke(victory);
        }
    }
}

