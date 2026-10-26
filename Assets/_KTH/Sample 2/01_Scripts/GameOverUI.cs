using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _KTH.Sample_2._01_Scripts
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI waveText;
        [SerializeField] private Button retryBtn;
        [SerializeField] private Button exitBtn;

        private void Awake()
        {
            retryBtn.onClick.AddListener(() =>
            {
                Time.timeScale = 1;
                SceneManager.LoadScene(gameObject.scene.path);
            });

            exitBtn.onClick.AddListener(() => { Application.Quit(); });
        }

        public void ShowGameOver(int wave)
        {
            SoundManager.Instance.PlaySound(SoundType.GameOver);
            waveText.SetText($"You survived {wave} waves!");
            gameObject.SetActive(true);
        }
    }
}