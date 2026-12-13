using _JHY.Scripts;
using DG.Tweening;
using UnityEngine;

namespace _00_Members._JJB.Script
{
    public class JJBTowerHealthBarUI : MonoBehaviour
    {
        [SerializeField] private JHY_HealthModule healthModule;
        [SerializeField] private Transform fillImage;
        [SerializeField] private Transform fillDelay;
        [SerializeField, Min(0f)] private float delayFollowWait = 0.15f;
        [SerializeField, Min(0f)] private float delayFollowDuration = 0.45f;

        private Tween delayTween;

        private void Start() => RefreshImmediate();

        private void OnEnable()
        {
            healthModule.OnDamaged += ShowDamage;
            healthModule.OnHealed += RefreshImmediate;
            if (healthModule.MaxHealth > 0) RefreshImmediate();
        }

        private void OnDisable()
        {
            healthModule.OnDamaged -= ShowDamage;
            healthModule.OnHealed -= RefreshImmediate;
            delayTween?.Kill();
        }

        private float RefreshFill()
        {
            delayTween?.Kill();
            float ratio = Mathf.Clamp01((float)healthModule.Health / Mathf.Max(1, healthModule.MaxHealth));
            fillImage.localScale = new Vector3(ratio, 1f, 1f);
            return ratio;
        }

        public void RefreshImmediate()
        {
            float ratio = RefreshFill();
            if (fillDelay != null) fillDelay.localScale = new Vector3(ratio, 1f, 1f);
        }

        private void ShowDamage()
        {
            float ratio = RefreshFill();
            if (fillDelay == null) return;

            delayTween = fillDelay.DOScaleX(ratio, delayFollowDuration)
                .SetDelay(delayFollowWait)
                .SetEase(Ease.OutQuad);
        }
    }
}
