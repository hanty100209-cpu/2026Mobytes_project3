using _JHY.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._JJB.Script
{
    public class JJBTowerHealthBarUI : MonoBehaviour
    {
        [SerializeField] private JHY_HealthModule healthModule;
        [SerializeField] private Image fillImage;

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
            int current = healthModule.Health;
            fillImage.fillAmount = maxHealth > 0 ? (float)current / maxHealth : 0f;
        }
    }
}