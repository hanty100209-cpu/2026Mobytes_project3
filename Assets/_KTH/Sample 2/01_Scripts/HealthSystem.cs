using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _KTH.Sample_2._01_Scripts
{
    public enum HealthType
    {
        Player,
        Havester,
        Tower
    }

    public class HealthSystem : MonoBehaviour
    {
        public HealthType healthType = HealthType.Tower;
        [SerializeField] private int maxHP;
        private int _hp;

        public Action OnDamaged;
        public Action OnDead;
        public Action OnHeal;

        public int HP
        {
            get => _hp;
            set => _hp = Mathf.Clamp(value, 0, maxHP);
        }

        public int MaxHP => maxHP;

        public bool isDead => HP <= 0;

        private void Awake()
        {
            HP = maxHP;
        }

        private void Update()
        {
            if (Keyboard.current.tKey.wasPressedThisFrame) Damaged(1);
        }

        private void OnEnable()
        {
            OnDead += Dead;
        }

        private void OnDisable()
        {
            OnDead -= Dead;
        }

        public event Action OnGameOver;

        public void Damaged(int damage)
        {
            _hp -= damage;
            OnDamaged?.Invoke();
            SoundManager.Instance.PlaySound(SoundType.BuildingDamaged);

            if (isDead)
                OnDead?.Invoke();
        }

        public float GetHealthNormalized()
        {
            return (float)_hp / maxHP;
        }

        private void Dead()
        {
            switch (healthType)
            {
                case HealthType.Player:
                    OnGameOver?.Invoke();
                    break;
                case HealthType.Havester:
                case HealthType.Tower:
                    Destroy(gameObject);
                    break;
            }
        }

        public void Heal()
        {
            // 현재 체력의 양을 보고 그에 따른 금액 계산
            _hp = maxHP;
            OnHeal?.Invoke();
        }
    }
}