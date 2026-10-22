using System.Collections;
using UnityEngine;

namespace _00_Scripts.Modules
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float flightTime = 0.06f;
        
        public void Launch(Enemy target, int damage)
        {
            if (target == null)
            {
                Destroy(gameObject);
                return;
            }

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
            Destroy(gameObject);
        }
    }
}