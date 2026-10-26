using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _KTH.Sample_2._01_Scripts
{
    public class Arrow : MonoBehaviour
    {
        [SerializeField] private float speed = 20f;
        [SerializeField] private float lifeTime = 2f;
        private Vector2 _moveDir;
        private Rigidbody2D _rb;

        private Transform _target;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            if (_target == null) return;
            _moveDir = _target.position - transform.position;
            _moveDir.Normalize();
            _rb.linearVelocity = _moveDir * speed;

            SetRotation(_moveDir);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("Enemy"))
            {
                Destroy(other.gameObject);
                Destroy(gameObject);
            }
        }

        // 적을 향해 날아간다.
        public void SetTarget(Transform target)
        {
            _target = target;

            LifeCo().Forget();
        }

        private async UniTask LifeCo()
        {
            var canceled = await UniTask.Delay(
                TimeSpan.FromSeconds(lifeTime),
                cancellationToken: this.GetCancellationTokenOnDestroy()
            ).SuppressCancellationThrow();

            if (canceled || this == null) return;

            Destroy(gameObject);
        }

        private void SetRotation(Vector2 dir)
        {
            var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}