using System;
using System.Collections;
using _JHY.Scripts;
using UnityEngine;

public class KHG_Attack : MonoBehaviour
{
    [SerializeField] private float attacktRange = 3f;
    [SerializeField] private float attacktime = 0.5f; 
    [SerializeField] private int damage = 1;
    [SerializeField] private LayerMask enemy;

    
    private float attackTimer;


    private void Update()
    {

        Collider2D target = Physics2D.OverlapCircle(transform.position, attacktRange, enemy);


        if (target != null)
        {
            if (Time.time < attackTimer + attacktime) return;
            attackTimer = Time.time;

            if (target.TryGetComponent(out JHY_HealthModule damageable))
            {
                Debug.Log("��");
                damageable.GetDamage(gameObject, damage);
            }
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attacktRange);
    }
}
