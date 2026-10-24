using System;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Combat.Enemies
{
    public class HealthModule : MonoBehaviour
    {
        public delegate void HPChanged(float currentHP);

        [SerializeField] private int maxHealth = 100;

        private int currentHealth;

        public int CurrentHP
        {
            get => currentHealth;
            private set => currentHealth = Mathf.Clamp(value, 0, maxHealth);
        }

        public bool IsDead => currentHealth <= 0;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        public event HPChanged OnHPChanged;
        public event Action OnDead;

        public void TakeDamage(int damage)
        {
            if (IsDead) return;

            CurrentHP -= damage;

            if (IsDead) OnDead?.Invoke();
        }

        public void Heal(int heal)
        {
            if (IsDead || heal <= 0f) return;
            CurrentHP = Mathf.Min(CurrentHP + heal, maxHealth);
        }

        public void SetHealth(int health)
        {
            CurrentHP = maxHealth;
        }
    }
}