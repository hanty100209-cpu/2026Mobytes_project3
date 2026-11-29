using _JHY.Scripts;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._JJB.Script
{
    public class JJBTowerHealthBarUI : MonoBehaviour
    {
        [SerializeField] private JHY_HealthModule healthModule;
        [SerializeField] private Slider healthSlider;
        [SerializeField] private float decreaseSpeed = 5f;
        [SerializeField] private bool hideWhenDead = true;

        private float targetValue;

        private void Start()
        {
            if (healthModule == null || healthSlider == null)
            {
                return;
            }

            Bind(healthModule, healthModule.Health);
        }

        private void Update()
        {
            if (healthSlider == null || Mathf.Approximately(healthSlider.value, targetValue))
            {
                return;
            }

            healthSlider.value = Mathf.Lerp(healthSlider.value, targetValue, Time.deltaTime * decreaseSpeed);

            if (Mathf.Abs(healthSlider.value - targetValue) < 0.01f)
            {
                healthSlider.value = targetValue;
            }
        }

        private void OnDestroy()
        {
            Unbind();
        }

        public void Bind(JHY_HealthModule target, int maxHealth)
        {
            Unbind();

            healthModule = target;
            healthSlider.minValue = 0f;
            healthSlider.maxValue = maxHealth;
            targetValue = healthModule.Health;
            healthSlider.value = targetValue;

            healthModule.OnDamaged += UpdateTargetHealth;
            healthModule.OnDead += HandleDead;
        }

        private void Unbind()
        {
            if (healthModule == null)
            {
                return;
            }

            healthModule.OnDamaged -= UpdateTargetHealth;
            healthModule.OnDead -= HandleDead;
        }

        private void UpdateTargetHealth()
        {
            targetValue = healthModule.Health;
        }

        private void HandleDead()
        {
            targetValue = 0f;

            if (hideWhenDead)
            {
                healthSlider.gameObject.SetActive(false);
            }
        }
    }
}