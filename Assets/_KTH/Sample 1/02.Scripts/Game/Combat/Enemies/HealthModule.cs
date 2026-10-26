using System;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Combat.Enemies
{
    public class HealthModule : MonoBehaviour
    {
        public delegate void HPChanged(float currentHP);
        [SerializeField] private int maxHealth = 100;
        private int currentHealth;
        private bool initialized;

        public int CurrentHP => currentHealth;
        public bool IsDead => currentHealth <= 0;
        public event HPChanged OnHPChanged;
        public event Action OnDead;

        private void Awake()
        {
            if (!initialized) SetHealth(maxHealth);
        }

        public void TakeDamage(int damage)
        {
            if (IsDead || damage <= 0) return;
            currentHealth = Mathf.Max(0, currentHealth - damage);
            OnHPChanged?.Invoke(currentHealth);
            if (IsDead) OnDead?.Invoke();
        }

        public void Heal(int heal)
        {
            if (IsDead || heal <= 0) return;
            currentHealth = (int)Math.Min((long)currentHealth + heal, maxHealth);
            OnHPChanged?.Invoke(currentHealth);
        }

        public void SetHealth(int health)
        {
            initialized = true;
            maxHealth = Mathf.Max(1, health);
            currentHealth = maxHealth;
            OnHPChanged?.Invoke(currentHealth);
        }
    }
}

