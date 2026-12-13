using _00_Members._JJB.Script;
using _JHY.Scripts;
using _KTH._02_Scripts.Loading;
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
    private JJBCombatStateMachine combat;
    private JHY_HealthModule core;
    private string stageMusic;
    private bool coreWarningPlayed;
    private float nextHitTime;
    private float nextCoreHitTime;
    private static int dedicatedButtonFrame = -1;
    private int clickFrame = -1;
    private bool BattleEnded => combat != null && combat.State is JJBCombatState.GameWin or JJBCombatState.GameLose;

    private void Start()
    {
        if (soundManager == null) return;
        AudioControler_JCY.ApplySavedVolumes(soundManager.Mixer);
        stageMusic = backgroundMusic;
        if (battle)
        {
            var loader = FindAnyObjectByType<LoadManager>();
            stageMusic = loader?.CurrentStageNum switch
            {
                0 when loader.IsTutorial => "TutorialBGM",
                1 => "Stage1BGM",
                2 => "Stage2BGM",
                3 => "Stage3BGM",
                4 => "Stage4BGM",
                _ => backgroundMusic
            };
        }
        soundManager.PlaySound(stageMusic);
        if (playButtonClicks)
        {
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
            {
                foreach (Button button in root.GetComponentsInChildren<Button>(true))
                    button.onClick.AddListener(RequestClick);
            }
        }

        if (!battle) return;
        waves = FindAnyObjectByType<JJBWaveManager>();
        if (waves != null)
        {
            waves.WaveBeginning += PlayWaveStart;
            waves.OnWaveCleared += PlayWaveClear;
            combat = waves.GetComponent<JJBCombatStateMachine>();
            if (combat != null)
                combat.OnStateChanged += OnCombatStateChanged;
        }
        _00_Members._Tutorial.TutorialEvents.MapSkillUsed += PlayMapSkill;
        EnemyFSM.OnBossSpawned += PlayBossAppear;
        JHY_HealthModule.DamageApplied += PlayHit;
        var tower = FindAnyObjectByType<Tower>();
        if (tower == null) return;
        core = tower.HealthCompo;
        if (core != null)
            core.OnDamaged += PlayCoreHit;
    }

    private void OnDestroy()
    {
        if (waves != null)
        {
            waves.WaveBeginning -= PlayWaveStart;
            waves.OnWaveCleared -= PlayWaveClear;
        }
        if (combat != null)
            combat.OnStateChanged -= OnCombatStateChanged;
        _00_Members._Tutorial.TutorialEvents.MapSkillUsed -= PlayMapSkill;
        EnemyFSM.OnBossSpawned -= PlayBossAppear;
        JHY_HealthModule.DamageApplied -= PlayHit;
        if (core != null)
            core.OnDamaged -= PlayCoreHit;
    }

    // 버튼 리스너 호출 순서와 관계없이 전용 효과음이 기본 클릭음보다 우선한다.
    private void RequestClick() => clickFrame = Time.frameCount;

    private void LateUpdate()
    {
        if (clickFrame == Time.frameCount && dedicatedButtonFrame != clickFrame)
            soundManager.PlaySound("BtnClick");
    }

    public static void ReserveButtonFeedback() => dedicatedButtonFrame = Time.frameCount;

    public static void PlayButtonFeedback(string sound)
    {
        ReserveButtonFeedback();
        SoundManager.Instance?.PlaySound(sound);
    }

    private void PlayMapSkill() => PlayButtonFeedback("MapSkill");
    private void PlayWaveStart() => PlayButtonFeedback("WaveStart");

    private void PlayWaveClear(int stage, int wave)
    {
        if (BattleEnded) return;
        soundManager.PlaySound(stageMusic);
        soundManager.PlaySound("WaveClear");
    }

    private void PlayBossAppear(EnemyFSM boss)
    {
        if (BattleEnded) return;
        soundManager.PlaySound("StageBossBGM");
    }

    private void OnCombatStateChanged(JJBCombatState state)
    {
        if (state is JJBCombatState.GameWin or JJBCombatState.GameLose)
            soundManager.StopBackgroundMusic();
        else if (state == JJBCombatState.GameStart)
            soundManager.PlaySound(stageMusic);
    }

    private void PlayHit(GameObject dealer, int damage, bool killed)
    {
        if (BattleEnded || Time.unscaledTime < nextHitTime) return;
        if (dealer != null && dealer.TryGetComponent<EnemyFSM>(out _)) return;
        nextHitTime = Time.unscaledTime + 0.13f;
        soundManager.PlaySound("Hit");
    }

    private void PlayCoreHit()
    {
        if (core.IsDead) return;
        if (!coreWarningPlayed && core.Health <= core.MaxHealth * 0.25f)
        {
            coreWarningPlayed = true;
            nextCoreHitTime = Time.unscaledTime + 0.65f;
            soundManager.PlaySound("TowerWarning");
        }
        else if (Time.unscaledTime >= nextCoreHitTime)
        {
            nextCoreHitTime = Time.unscaledTime + 0.25f;
            soundManager.PlaySound("CoreHit");
        }
    }
}
