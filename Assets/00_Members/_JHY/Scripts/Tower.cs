using System;
using UnityEngine;

namespace _JHY.Scripts
{
    public class Tower : MonoBehaviour
    {
        public int maxHealth;
        public JHY_HealthModule HealthCompo { get; private set; }

        private void Awake()
        {
            Init(maxHealth);
        }

        public void Init(int health)
        {
            HealthCompo = GetComponent<JHY_HealthModule>();
            HealthCompo.SetHealth(health);

            HealthCompo.OnDead += () => Debug.Log("뒤짐");
        }
    }
}