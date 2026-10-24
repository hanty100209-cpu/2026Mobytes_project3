using TMPro;
using UnityEngine;

namespace _KTH.Sample_2._01_Scripts.UI
{
    public class EnemyWaveUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI waveText;
        [SerializeField] private TextMeshProUGUI waveTimerText;

        private int waveNum;

        private void Start()
        {
            EnemyManager.Instance.OnNextwave += AddWaveCount;
        }

        private void Update()
        {
            waveTimerText.SetText($"Next Wave Time: {EnemyManager.Instance.WaveTimer:F2}s");
        }

        private void OnDisable()
        {
            EnemyManager.Instance.OnNextwave -= AddWaveCount;
        }

        private void AddWaveCount(int waveCount)
        {
            waveNum = waveCount;
            waveText.text = $"Wave {waveNum}";
        }
    }
}