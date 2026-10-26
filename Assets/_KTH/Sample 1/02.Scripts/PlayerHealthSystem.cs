using System;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts
{
    public class PlayerHealthSystem : MonoBehaviour
    {
        public event Action<int, int> OnHPChanged;
        public event Action OnDead;
        [SerializeField] private int currentHealth;
        [SerializeField] private int maxHealth;
        private bool dead;

        public int MaxHealth => maxHealth;
        public int Health
        {
            get => currentHealth;
            set
            {
                int next = Mathf.Clamp(value, 0, maxHealth);
                if (currentHealth == next) return;
                currentHealth = next;
                OnHPChanged?.Invoke(currentHealth, maxHealth);
            }
        }

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        public void TakeDamage(int damage)
        {
            if (dead || damage <= 0) return;
            Health -= damage;
            if (Health > 0) return;
            dead = true;
            OnDead?.Invoke();
        }
    }
}

