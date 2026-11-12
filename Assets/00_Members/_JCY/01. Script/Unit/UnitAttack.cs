using _JHY.Scripts;
using UnityEngine;

public abstract class UnitAttack : MonoBehaviour
{
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private GameObject _missile;
    public Collider2D Detect(float range)
    {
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

    public virtual void Attack(Collider2D enemy)
    {
        enemy.GetComponent<JHY_HealthModule>();
    }

    public virtual void UseSkill()
    {
        
    }


}
