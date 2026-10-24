using UnityEngine;

namespace _KTH.Sample_2._01_Scripts.UI
{
    public class HPBar : MonoBehaviour
    {
        [SerializeField] private Transform _bar;
        private HealthSystem _healthSystem;

        private void Awake()
        {
            _healthSystem = GetComponentInParent<HealthSystem>();
        }

        private void OnEnable()
        {
            if (_healthSystem == null)
                return;
            _healthSystem.OnDamaged += UpdateUI;
            _healthSystem.OnHeal += UpdateUI;
            UpdateUI();
        }

        private void OnDisable()
        {
            if (_healthSystem == null)
                return;
            _healthSystem.OnDamaged -= UpdateUI;
            _healthSystem.OnHeal -= UpdateUI;
        }

        private void UpdateUI()
        {
            _bar.localScale = new Vector3(_healthSystem.GetHealthNormalized(), _bar.localScale.y, _bar.localScale.z);
        }
    }
}
