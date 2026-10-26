using System.Collections;
using _KTH.Sample_1._02.Scripts.Game.Combat.Enemies;
using _KTH.Sample_1._02.Scripts.Modules.Pool;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Combat
{
    public class Bullet : MonoBehaviour, IPoolable
    {
        [SerializeField] private PoolItemSO poolItem;
        [SerializeField] private float flightTime = 0.06f;

        private void OnDisable()
        {
            StopAllCoroutines();
        }

        public PoolItemSO Item => poolItem;
        public GameObject GameObject => gameObject;

        public void ResetItem()
        {
        }

        public void Launch(Enemy target, int damage)
        {
            // 발사 순간의 타겟 위치를 고정한다.
            var destination = target.transform.position;
            StartCoroutine(Fly(target, destination, damage));
        }

        private IEnumerator Fly(Enemy target, Vector3 destination, int damage)
        {
            var start = transform.position;

            var elapsed = 0f;
            var duration = Mathf.Max(flightTime, 0.01f);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                transform.position = Vector3.Lerp(start, destination, elapsed / duration);
                yield return null;
            }

            // 충돌한 대상이 아닌, 발사할 때 지정한 적에게 피해.
            target.HealthCompo.TakeDamage(damage);
            PoolManager.Instance.Push(this);
        }
    }
}