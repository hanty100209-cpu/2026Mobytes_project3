using System.Collections;
using UnityEngine;
using _00_Members._JJB.Script;

public class Vol_Skill1_HTY : MonoBehaviour, IUseSkill_HTY
{
    [Header("불타는 필드 설정")]
    [SerializeField] private float _damageTime = 10f;
    [SerializeField] private float _damageAmount = 20f;

    private JJBCombatStateMachine _combat;
    private Coroutine _activeSkill;

    public bool IsActive => _activeSkill != null;
    public bool CanActivate => isActiveAndEnabled && !IsActive;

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

        _activeSkill = StartCoroutine(CoDamageRoutine());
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

    private IEnumerator CoDamageRoutine()
    {
        if (_combat.State != JJBCombatState.Waving)
        {
            yield return new WaitUntil(() => _combat.State == JJBCombatState.Waving);
        }

        WaitForSeconds wait = new WaitForSeconds(_damageTime);

        while (_combat != null && _combat.State == JJBCombatState.Waving)
        {
            yield return wait;

            if (_combat == null || _combat.State != JJBCombatState.Waving)
            {
                break;
            }

            foreach (var enemy in FindObjectsByType<EnemyFSM>(FindObjectsSortMode.None))
            {
                if (!enemy || !enemy.isActiveAndEnabled) continue;

                var health = enemy.HealthCompo;
                if (!health || !health.isActiveAndEnabled || health.IsDead) continue;

                MapSkillVfx_KBG.Hit(health.transform.position);
                health.GetDamage(gameObject, Mathf.RoundToInt(_damageAmount));
            }
        }
        DeactivateSkill();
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

        if (_activeSkill != null)
        {
            StopCoroutine(_activeSkill);
            _activeSkill = null;
        }
    }
}
