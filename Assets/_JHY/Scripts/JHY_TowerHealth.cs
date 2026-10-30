using UnityEngine;

namespace _JHY.Scripts
{
    using System;
    using UnityEngine;

    public class JHY_TowerHealth : MonoBehaviour
    {
        [SerializeField] private int _health;
        public int maxHealth;

        public Action OnDead;
        public Action OnDamaged;

        public bool IsDead => Health <= 0;

        public int Health
        {
            set { _health = Mathf.Clamp(value, 0, maxHealth); }
            get { return _health; }
        }

        private void Start()
        {
            OnDead += () => Debug.Log("Ÿ�� �ı�!");
            _health = maxHealth;
        }
        public void GetDamage(GameObject dealer, int amount)
        {
            if (IsDead) return;

            _health -= amount;
            OnDamaged?.Invoke();

            if (_health <= 0)
                OnDead?.Invoke();
        }
    }

}