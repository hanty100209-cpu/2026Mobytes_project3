using System;
using _JHY.Scripts;
using UnityEngine;

public class UnitBullet : MonoBehaviour
{
   public int Damage { get; private set; }
   public JHY_HealthModule EnemyHealth { get; private set; }
   [SerializeField] private float speed = 5f;
   
   public void Set(int amount , JHY_HealthModule health)
   {
      EnemyHealth = health;
      Damage = amount;
   }

   private void Update()
   {
       Vector3 dir = (EnemyHealth.transform.position - transform.position).normalized;
       transform.position += dir * (speed * Time.deltaTime);
   }

   private void OnCollisionEnter2D(Collision2D other)
   {
       if (other.gameObject.CompareTag("Enemy"))
       {
           EnemyHealth.GetDamage(gameObject, Damage);
       }
   }
}
