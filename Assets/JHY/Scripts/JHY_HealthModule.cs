using System;
using UnityEngine;

public class JHY_HealthModule : MonoBehaviour
{
    [SerializeField]private int _health;
    public int maxHealth;

    public Action OnDead;
    public Action OnDamaged;

    public bool IsDead => Health <= 0;

    public int Health
    {
        set { _health = Mathf.Clamp(value, 0, maxHealth); }
        get { return _health; }
    }
    public void SetHealth(int health)
    {
        maxHealth = health;
        _health = health;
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
