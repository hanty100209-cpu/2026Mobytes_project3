using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using _JHY.Scripts;
using _00_Members._JJB.Script;

public class Vol_Skill2_HTY : MonoBehaviour, IUseSkill_HTY
{
    [Header("파이어 볼 설정")]
    [SerializeField] private float _fireballSpanwTiem = 10f;
    [SerializeField] private int _damage = 10;
    [SerializeField] private int _fireCount = 8;
    [SerializeField] private FireballProjectile_HTY _fireballPrefab;
    [SerializeField] private SpriteRenderer _coreSrCompo;
    [SerializeField] private Sprite _fireIcon;

    private MapSkillVfx_KBG _emblem;
    private JJBCombatStateMachine _combat;
    private Coroutine _activeCoroutine;

    public bool IsActive => _activeCoroutine != null;
    public bool CanActivate => isActiveAndEnabled && !IsActive && _fireballPrefab != null;

    public void UseSkill()
    {
        if (!CanActivate) return;

        DeactivateSkill();

        _combat = FindAnyObjectByType<JJBCombatStateMachine>();
        if (_combat == null) return;

        _combat.OnStateChanged += HandleStateChanged;
        if (JJBWaveManager.Instance != null)
        {
            JJBWaveManager.Instance.WaveCompleted += HandleWaveCompleted;
        }

        _emblem = MapSkillVfx_KBG.Ignite(_coreSrCompo, transform);
        _activeCoroutine = StartCoroutine(CoFireballRoutine());
    }

    private void HandleStateChanged(JJBCombatState state)
    {
        if (state is JJBCombatState.WaveEnd or JJBCombatState.GameWin or JJBCombatState.GameLose)
        {
            DeactivateSkill();
        }
    }

    private void HandleWaveCompleted(bool isStageCleared)
    {
        DeactivateSkill();
    }

    private IEnumerator CoFireballRoutine()
    {
        if (_combat.State != JJBCombatState.Waving)
        {
            yield return new WaitUntil(() => _combat.State == JJBCombatState.Waving);
        }

        WaitForSeconds wait = new(_fireballSpanwTiem);

        while (_combat != null && _combat.State == JJBCombatState.Waving)
        {
            yield return wait;

            if (_combat == null || _combat.State != JJBCombatState.Waving)
            {
                break;
            }

            SearchAndFire();
        }

        DeactivateSkill();
    }

    private void SearchAndFire()
    {
        var sortedEnemies = new List<JHY_HealthModule>();
        foreach (var enemy in FindObjectsByType<EnemyFSM>(FindObjectsSortMode.None))
        {
            if (!enemy || !enemy.isActiveAndEnabled) continue;
            var health = enemy.HealthCompo;
            if (!health || !health.isActiveAndEnabled || health.IsDead) continue;
            sortedEnemies.Add(health);
        }

        if (sortedEnemies.Count == 0) return;

        sortedEnemies.Sort((a, b) =>
        {
            float distA = Vector3.SqrMagnitude(a.transform.position - transform.position);
            float distB = Vector3.SqrMagnitude(b.transform.position - transform.position);
            return distA.CompareTo(distB);
        });

        int targetCount = Mathf.Min(_fireCount, sortedEnemies.Count);

        for (int i = 0; i < targetCount; i++)
        {
            var fireball = Instantiate(_fireballPrefab, transform.position, Quaternion.identity);
            fireball.Init(gameObject, sortedEnemies[i], _damage);
        }
    }

    private void OnDisable()
    {
        DeactivateSkill();
    }

    public void DeactivateSkill()
    {
        if (_combat != null)
        {
            _combat.OnStateChanged -= HandleStateChanged;
            _combat = null;
        }

        if (JJBWaveManager.Instance != null)
        {
            JJBWaveManager.Instance.WaveCompleted -= HandleWaveCompleted;
        }

        if (_activeCoroutine != null)
        {
            StopCoroutine(_activeCoroutine);
            _activeCoroutine = null;
        }

        if (_emblem != null)
        {
            Destroy(_emblem.gameObject);
            _emblem = null;
        }
    }
}
