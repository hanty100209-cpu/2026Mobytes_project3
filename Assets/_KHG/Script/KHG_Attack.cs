using System;
using System.Collections;
using UnityEngine;

public class KHG_Attack : MonoBehaviour
{
    [SerializeField] private float detectRange = 3f;
    [SerializeField] private float attacktime = 0.5f; 
    [SerializeField] private int damage = 1;
    [SerializeField] private LayerMask enemy;

    private float attackTimer;


    private void Update()
    {
        attackTimer += Time.deltaTime;

        Collider2D target = Physics2D.OverlapCircle(transform.position, detectRange, enemy);


        if (target != null && attackTimer >= attacktime)
        {
            attackTimer = 0f;
            Attack(target.gameObject);
        }
    }
    private void Attack(GameObject target)
    {
            
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}
