using _JHY.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._JJB.Script
{
    public class JJBTowerHealthBarUI : MonoBehaviour
    {
        [SerializeField] private JHY_HealthModule healthModule;
        [SerializeField] private Transform fillImage;

        private int maxHealth;

        private void Start()
        {
            maxHealth = healthModule.Health;
            Refresh();
        }

        private void OnEnable()
        {
            healthModule.OnDamaged += Refresh;
            healthModule.OnHealed += Refresh;
        }

        private void OnDisable()
        {
            healthModule.OnDamaged -= Refresh;
            healthModule.OnHealed -= Refresh;
        }

        private void Refresh()
        {
            float health = Mathf.Clamp01((float)healthModule.Health/ healthModule.MaxHealth);
            fillImage.localScale = new Vector3(health, fillImage.localScale.y, fillImage.localScale.z);
        }
    }
}