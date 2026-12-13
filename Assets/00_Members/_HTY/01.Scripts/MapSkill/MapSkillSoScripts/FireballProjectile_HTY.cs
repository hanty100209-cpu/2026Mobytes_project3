using UnityEngine;
using _JHY.Scripts;

public class FireballProjectile_HTY : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _hitDistance = 0.2f;

    private JHY_HealthModule _target;
    private int _targetSpawnVersion;
    private int _damage;
    private GameObject _dealer;
    private Vol_Skill2_HTY _skillOwner;
    private TowerAttack_HTY _towerOwner;

    public void Init(GameObject dealer, JHY_HealthModule target, int damage)
    {
        if (!dealer || !target || !target.TryGetComponent<EnemyFSM>(out _))
        {
            Destroy(gameObject);
            return;
        }

        bool isSkill = dealer.TryGetComponent(out _skillOwner);
        bool isTower = dealer.TryGetComponent(out _towerOwner);

        if (!isSkill && !isTower)
        {
            Destroy(gameObject);
            return;
        }

        _dealer = dealer;
        _target = target;
        _targetSpawnVersion = target.SpawnVersion;
        _damage = damage;
        MapSkillVfx_KBG.Launch(gameObject);
    }

    private void Update()
    {
        bool isOwnerActive = (_skillOwner != null && _skillOwner.IsActive) ||
                             (_towerOwner != null && _towerOwner.IsActive);

        if (!_dealer || !isOwnerActive || !_target || !_target.isActiveAndEnabled ||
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
        _target.GetDamage(_dealer, _damage);
        Destroy(gameObject);
    }
}
