using UnityEngine;

namespace _KTH.Sample_2._01_Scripts
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private HealthSystem player;
        [SerializeField] private GameOverUI gameOverUI;
        public static GameManager Instance { get; private set; }

        private void OnEnable()
        {
            if (Instance == null)
                Instance = this;

            else
                Destroy(gameObject);
            player.OnGameOver += GameOver;
        }

        public void GameOver()
        {
            Time.timeScale = 0;
            gameOverUI.ShowGameOver(EnemyManager.Instance.Wave);
        }
    }
}