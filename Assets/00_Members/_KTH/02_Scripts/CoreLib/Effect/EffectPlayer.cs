using System.Collections;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _KTH._02_Scripts.CoreLib.Pool;
using UnityEngine;

namespace _KTH._02_Scripts.CoreLib.Effect
{
    public class EffectPlayer : MonoBehaviour, IPoolable
    {
        private WaitForSeconds _delaySec;
        private float _duration;

        private ParticleSystem _particle;

        private void Awake()
        {
            _particle = GetComponent<ParticleSystem>();
            _duration = _particle.main.duration;
            _delaySec = new WaitForSeconds(_duration);
        }

        [field: SerializeField] public PoolItemSO Item { get; private set; }
        public GameObject GameObject => gameObject;

        public void ResetItem()
        {
            _particle.Stop();
            _particle.Simulate(0);
        }

        public void SetPositionAndPlay(Vector3 position)
        {
            transform.position = position;
            _particle.Play();
            StartCoroutine(DelayAndGotoPool());
        }

        private IEnumerator DelayAndGotoPool()
        {
            yield return _delaySec;
            PoolManager.Instance.Push(this);
        }
    }
}