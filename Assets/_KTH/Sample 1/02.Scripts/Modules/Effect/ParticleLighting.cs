using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace _KTH.Sample_1._02.Scripts.Modules.Effect
{
    public class ParticleLighting : MonoBehaviour
    {
        [SerializeField] private Light2D particleLight;
        [SerializeField] private ParticleSystem particle;
        [SerializeField] private AnimationCurve curve;
        [SerializeField] private float maxIntensity = 5f;
        private float _currentTimer;

        private float _particleDuration;

        private void Awake()
        {
            _particleDuration = particle.main.duration;
        }

        private void Update()
        {
            var normalizedTimer = Mathf.Clamp01(_currentTimer / _particleDuration);
            particleLight.intensity = curve.Evaluate(normalizedTimer) * maxIntensity;
            _currentTimer += Time.deltaTime;
        }

        private void OnEnable()
        {
            _currentTimer = 0;
        }
    }
}