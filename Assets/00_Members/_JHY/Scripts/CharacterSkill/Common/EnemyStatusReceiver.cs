using System.Collections;
using _JHY.Scripts;
using UnityEngine;
using UnityEngine.AI;

public class EnemyStatusReceiver : MonoBehaviour
{
    private NavMeshAgent _agent;
    private JHY_HealthModule _health;
    private SpriteRenderer _visual;

    private float _stopTimer;
    private float _freezeTimer;
    private bool _isKnockback;

    public bool IsFrozen => _freezeTimer > 0f;

    public bool IsStopped => _stopTimer > 0f || _isKnockback;

    public static EnemyStatusReceiver Get(JHY_HealthModule target)
    {
        EnemyStatusReceiver receiver = target.GetComponent<EnemyStatusReceiver>();

        if (receiver == null)
            receiver = target.gameObject.AddComponent<EnemyStatusReceiver>();

        return receiver;
    }

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _health = GetComponent<JHY_HealthModule>();
        _visual = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        _stopTimer = 0f;
        _freezeTimer = 0f;
        _isKnockback = false;

        if (_visual != null)
            _visual.color = Color.white;
    }

    private void Update()
    {
        if (_freezeTimer > 0f)
        {
            _freezeTimer -= Time.deltaTime;

            if (_freezeTimer <= 0f && _visual != null)
                _visual.color = Color.white;
        }

        if (_stopTimer > 0f)
        {
            _stopTimer -= Time.deltaTime;
            _agent.isStopped = true;

            if (_stopTimer <= 0f && _isKnockback == false)
                _agent.isStopped = false;
        }
    }

    public void Root(float duration)
    {
        if (_health.IsDead) return;

        if (duration > _stopTimer)
            _stopTimer = duration;
    }

    public void Freeze(float duration)
    {
        if (_health.IsDead) return;

        if (duration > _stopTimer)
            _stopTimer = duration;

        if (duration > _freezeTimer)
            _freezeTimer = duration;

        if (_visual != null)
            _visual.color = new Color(0.55f, 0.8f, 1f);
    }

    public void Knockback(Vector2 dir, float distance, float duration)
    {
        if (_health.IsDead) return;

        StartCoroutine(KnockbackRoutine(dir.normalized, distance, duration));
    }

    private IEnumerator KnockbackRoutine(Vector2 dir, float distance, float duration)
    {
        _isKnockback = true;
        _agent.isStopped = true;

        Vector3 destination = _agent.destination;
        Vector3 move = new Vector3(dir.x, dir.y, 0f);
        float speed = distance / duration;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            Vector3 nextPos = transform.position + move * speed * Time.deltaTime;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(nextPos, out hit, 0.5f, NavMesh.AllAreas) == false)
                break;

            _agent.Warp(new Vector3(hit.position.x, hit.position.y, transform.position.z));
            yield return null;
        }

        _agent.SetDestination(destination);

        if (_stopTimer <= 0f)
            _agent.isStopped = false;

        _isKnockback = false;
    }

    public void Dot(GameObject dealer, int damage, float interval, float duration)
    {
        if (_health.IsDead) return;

        StartCoroutine(DotRoutine(dealer, damage, interval, duration));
    }

    private IEnumerator DotRoutine(GameObject dealer, int damage, float interval, float duration)
    {
        int count = Mathf.RoundToInt(duration / interval);

        for (int i = 0; i < count; i++)
        {
            yield return new WaitForSeconds(interval);

            if (_health.IsDead) yield break;

            _health.GetDamage(dealer, damage);
        }
    }
}
