using System;
using _JHY.Scripts;
using _KTH._02_Scripts.CoreLib.Pool;
using UnityEngine;

public abstract class UnitAttack : MonoBehaviour
{
    [SerializeField] private UnitBullet _bullet;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private GameObject _missile;
    private float _range;

    public Collider2D Detect(float range)
    {
        _range = range;
        Collider2D col = Physics2D.OverlapCircle(transform.position, range , _layerMask);
        if (col != null)
        {
            return col;
        }
        else
        { 
            return null;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position , _range);
    }

    public virtual void Attack(Collider2D enemy , int damage)
    { 
       JHY_HealthModule health =  enemy.GetComponent<JHY_HealthModule>();
       //PoolManager.cre
       if (_bullet != null)
       {
           UnitBullet obj = Instantiate(_bullet, transform.position, transform.localRotation);
           obj.Set(damage , health);
       }
       else
       {
           health.GetDamage(gameObject , damage);
       }
    }

    public virtual void UseSkill(Collider2D enemy)
    {
        
    }
}
