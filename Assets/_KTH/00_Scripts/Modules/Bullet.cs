using System;
using System.Collections;
using _00_Scripts.Combat.PoolingSystem;
using _00_Scripts.Combat.PoolingSystem.Data;
using UnityEngine;

namespace _00_Scripts.Modules
{
    public class Bullet : MonoBehaviour, IPoolable
    {
        [SerializeField] private PoolItemSO poolItem;
        [SerializeField] private float flightTime = 0.06f;
        
        public void Launch(Enemy target, int damage)
        {
            // 발사 순간의 타겟 위치를 고정한다.
            Vector3 destination = target.transform.position;
            StartCoroutine(Fly(target, destination, damage));
        }
        
        private IEnumerator Fly(Enemy target, Vector3 destination, int damage)
        {
            Vector3 start = transform.position;

            float elapsed = 0f;
            float duration = Mathf.Max(flightTime, 0.01f);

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

        public PoolItemSO Item => poolItem;
        public GameObject GameObject => gameObject;

        private void OnDisable()
        {
            StopAllCoroutines();
        }

        public void ResetItem()
        {
            
        }
    }
}