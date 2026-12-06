using _00_Members._JJB.Script;
using _JHY.Scripts;
using csiimnida.CSILib.SoundManager.RunTime;
using UnityEngine;
using UnityEngine.UI;

public sealed class SceneAudio : MonoBehaviour
{
    [SerializeField] private SoundManager soundManager;
    [SerializeField] private string backgroundMusic;
    [SerializeField] private bool battle;
    [SerializeField] private bool playButtonClicks = true;

    private JJBWaveManager waves;
    private JHY_HealthModule core;
    private bool coreWarningPlayed;
    private float nextHitTime;

    private void Start()
    {
        soundManager.PlaySound(backgroundMusic);
        if (playButtonClicks)
        {
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
            {
                foreach (Button button in root.GetComponentsInChildren<Button>(true))
                    button.onClick.AddListener(PlayButton);
            }
        }

        if (!battle) return;
        waves = FindAnyObjectByType<JJBWaveManager>();
        if (waves != null)
        {
            waves.WaveBeginning += PlayWaveStart;
            waves.OnWaveCleared += PlayWaveClear;
        }
        EnemyFSM.OnBossSpawned += PlayBossAppear;
        JHY_HealthModule.DamageApplied += PlayHit;
        var tower = FindAnyObjectByType<Tower>();
        if (tower == null) return;
        core = tower.HealthCompo;
        if (core != null)
            core.OnDamaged += PlayCoreWarning;
    }

    private void OnDestroy()
    {
        if (waves != null)
        {
            waves.WaveBeginning -= PlayWaveStart;
            waves.OnWaveCleared -= PlayWaveClear;
        }
        EnemyFSM.OnBossSpawned -= PlayBossAppear;
        JHY_HealthModule.DamageApplied -= PlayHit;
        if (core != null)
            core.OnDamaged -= PlayCoreWarning;
    }

    private void PlayButton() => soundManager.PlaySound("BtnClick");
    private void PlayWaveStart() => soundManager.PlaySound("WaveStart");
    private void PlayWaveClear(int stage, int wave) => soundManager.PlaySound("WaveClear");
    private void PlayBossAppear(EnemyFSM boss) => soundManager.PlaySound("BossAppear");

    private void PlayHit(GameObject dealer, int damage, bool killed)
    {
        if (Time.unscaledTime < nextHitTime) return;
        nextHitTime = Time.unscaledTime + 0.08f;
        soundManager.PlaySound("Hit");
    }

    private void PlayCoreWarning()
    {
        if (coreWarningPlayed || core.IsDead || core.Health > core.MaxHealth * 0.25f) return;
        coreWarningPlayed = true;
        soundManager.PlaySound("TowerWarning");
    }
}
