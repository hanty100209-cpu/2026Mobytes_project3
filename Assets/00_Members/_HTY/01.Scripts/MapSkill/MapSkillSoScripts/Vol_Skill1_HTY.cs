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

    public void UseSkill()
    {
        if (IsActive || !isActiveAndEnabled) return;

        _combat = FindAnyObjectByType<JJBCombatStateMachine>();
        if (_combat == null) return;
        _combat.OnStateChanged += HandleStateChanged;
        _activeSkill = StartCoroutine(CoDamageRoutine());
    }

    private void HandleStateChanged(JJBCombatState state)
    {
        if (state is JJBCombatState.WaveEnd or JJBCombatState.GameWin or JJBCombatState.GameLose)
            DeactivateSkill();
    }

    private IEnumerator CoDamageRoutine()
    {
        // 배치 중 구매해도 첫 피해까지의 시간은 웨이브 시작부터 센다.
        if (_combat.State != JJBCombatState.Waving)
            yield return new WaitUntil(() => _combat.State == JJBCombatState.Waving);

        WaitForSeconds wait = new WaitForSeconds(_damageTime);
        while (true)
        {
            yield return wait;
            foreach (var enemy in FindObjectsByType<EnemyFSM>(FindObjectsSortMode.None))
            {
                if (!enemy || !enemy.isActiveAndEnabled) continue;
                var health = enemy.HealthCompo;
                if (!health || !health.isActiveAndEnabled || health.IsDead) continue;

                MapSkillVfx_KBG.Hit(health.transform.position);
                health.GetDamage(gameObject, Mathf.RoundToInt(_damageAmount));
            }
        }
    }

    private void OnDisable() => DeactivateSkill();

    private void DeactivateSkill()
    {
        if (_combat != null) _combat.OnStateChanged -= HandleStateChanged;
        if (_activeSkill != null) StopCoroutine(_activeSkill);
        _activeSkill = null;
    }
}
