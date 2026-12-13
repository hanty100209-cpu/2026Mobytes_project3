using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using _JHY.Scripts;
using _00_Members._JJB.Script;

public class TowerAttack_HTY : MonoBehaviour
{
    [Header("파이어 볼 설정")]
    [SerializeField] private float _fireballSpanwTiem = 3f;
    [SerializeField] private float _attackRange = 10f;
    [SerializeField] private int _damage = 10;
    [SerializeField] private int _fireCount = 1;
    [SerializeField] private FireballProjectile_HTY _fireballPrefab;

    private JJBCombatStateMachine _combat;
    private Coroutine _activeCoroutine;

    public bool IsActive => _activeCoroutine != null;
    public bool CanActivate => isActiveAndEnabled && !IsActive && _fireballPrefab != null;

    private void Start()
    {
        if (_fireballPrefab == null) return;

        _combat = FindAnyObjectByType<JJBCombatStateMachine>();
        if (_combat == null) return;

        _combat.OnStateChanged += HandleStateChanged;

        if (_combat.State == JJBCombatState.Waving)
        {
            ActivateTower();
        }
    }

    private void HandleStateChanged(JJBCombatState state)
    {
        if (state == JJBCombatState.Waving)
        {
            ActivateTower();
        }
        else if (state is JJBCombatState.WaveEnd or JJBCombatState.GameWin or JJBCombatState.GameLose)
        {
            DeactivateTower();
        }
    }

    private void ActivateTower()
    {
        if (!CanActivate) return;
        _activeCoroutine = StartCoroutine(CoFireballRoutine());
    }

    private IEnumerator CoFireballRoutine()
    {
        WaitForSeconds wait = new(_fireballSpanwTiem);

        while (true)
        {
            yield return wait;
            SearchAndFire();
        }
    }

    private void SearchAndFire()
    {
        var sortedEnemies = new List<JHY_HealthModule>();
        float sqrRange = _attackRange * _attackRange;

        foreach (var enemy in FindObjectsByType<EnemyFSM>(FindObjectsSortMode.None))
        {
            if (!enemy || !enemy.isActiveAndEnabled) continue;

            float sqrDist = Vector2.SqrMagnitude((Vector2)enemy.transform.position - (Vector2)transform.position);
            if (sqrDist > sqrRange) continue;

            var health = enemy.HealthCompo;
            if (!health || !health.isActiveAndEnabled || health.IsDead) continue;

            sortedEnemies.Add(health);
        }

        if (sortedEnemies.Count == 0) return;

        sortedEnemies.Sort((a, b) =>
        {
            float distA = Vector2.SqrMagnitude((Vector2)a.transform.position - (Vector2)transform.position);
            float distB = Vector2.SqrMagnitude((Vector2)b.transform.position - (Vector2)transform.position);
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
        DeactivateTower();
    }

    private void OnDestroy()
    {
        if (_combat != null)
        {
            _combat.OnStateChanged -= HandleStateChanged;
        }
    }

    private void DeactivateTower()
    {
        if (_activeCoroutine != null)
        {
            StopCoroutine(_activeCoroutine);
            _activeCoroutine = null;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _attackRange);
    }
}
