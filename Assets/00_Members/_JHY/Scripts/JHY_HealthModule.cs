using _00_Members._KTH._02_Scripts.UI;
using _01.Scripts.TAE.UI;
using UnityEngine;

namespace _JHY.Scripts
{
    using System;
    using System.Collections;
    using UnityEngine;

    public class JHY_HealthModule : MonoBehaviour
    {
        public event Action OnDead;
        public event Action OnDamaged;
        
        [SerializeField] private int _health;
        private int maxHealth;

        public bool IsDead => Health <= 0;

        public int Health
        {
            get => _health;
            set => _health = Mathf.Clamp(value, 0, maxHealth);
        }
        
        public void SetHealth(int health)
        {
            maxHealth = health;
            Health = maxHealth;
        }
        
        public void GetDamage(GameObject dealer, int amount)
        {
            if (IsDead) return;

            Health -= amount;
            
            DamageUI.Instance.ShowDamageTMP(transform, amount);
            
            OnDamaged?.Invoke();

            if (Health <= 0)
                OnDead?.Invoke();
        }
    }

}