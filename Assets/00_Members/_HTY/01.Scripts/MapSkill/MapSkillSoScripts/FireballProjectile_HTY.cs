using UnityEngine;
using _JHY.Scripts;

public class FireballProjectile_HTY : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _hitDistance = 0.2f;

    private JHY_HealthModule _target;
    private int _targetSpawnVersion;
    private int _damage;
    private Vol_Skill2_HTY _owner;

    public void Init(GameObject dealer, JHY_HealthModule target, int damage)
    {
        if (!dealer || !dealer.TryGetComponent(out _owner) ||
            !target || !target.TryGetComponent<EnemyFSM>(out _))
        {
            Destroy(gameObject);
            return;
        }

        _target = target;
        _targetSpawnVersion = target.SpawnVersion;
        _damage = damage;
        MapSkillVfx_KBG.Launch(gameObject);
    }

    private void Update()
    {
        // 비행 중 풀에서 재사용된 적은 발사 당시의 대상이 아니다.
        if (!_owner || !_owner.IsActive || !_target || !_target.isActiveAndEnabled ||
            _target.IsDead || _target.SpawnVersion != _targetSpawnVersion)
        {
            Destroy(gameObject);
            return;
        }
        Vector3 destination = _target.transform.position;
        Vector3 dir = destination - transform.position;
        transform.position = Vector3.MoveTowards(transform.position, destination, _speed * Time.deltaTime);

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        if ((destination - transform.position).sqrMagnitude <= _hitDistance * _hitDistance)
        {
            HitTarget();
        }
    }

    private void HitTarget()
    {
        MapSkillVfx_KBG.Hit(transform.position);
        _target.GetDamage(_owner.gameObject, _damage);
        Destroy(gameObject);
    }
}
