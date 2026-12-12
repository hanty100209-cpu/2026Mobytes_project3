using UnityEngine;
using _JHY.Scripts;

public class FireballProjectile_HTY : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _hitDistance = 0.2f;

    private JHY_HealthModule _target;
    private int _damage;
    private GameObject _dealer;

    public void Init(GameObject dealer, JHY_HealthModule target, int damage)
    {
        _dealer = dealer;
        _target = target;
        _damage = damage;
        MapSkillVfx_KBG.Launch(gameObject);
    }

    private void Update()
    {
        if (_target == null || _target.IsDead)
        {
            Destroy(gameObject);
            return;
        }
        Vector3 dir = (_target.transform.position - transform.position).normalized;
        transform.position += dir * _speed * Time.deltaTime;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        if (Vector3.Distance(transform.position, _target.transform.position) <= _hitDistance)
        {
            HitTarget();
        }
    }

    private void HitTarget()
    {
        MapSkillVfx_KBG.Hit(transform.position);
        if (_target != null && !_target.IsDead) _target.GetDamage(_dealer, _damage);
        Destroy(gameObject);
    }
}