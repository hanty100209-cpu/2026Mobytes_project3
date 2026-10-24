using System.Collections;
using UnityEngine;

namespace _KTH.Sample_2._01_Scripts.Buildings
{
    public class Tower : MonoBehaviour
    {
        [SerializeField] private Transform arrowPos;
        [SerializeField] private LayerMask _whatIsEnemy;

        public Arrow arrowPref;

        private readonly float _coolTime = 2f;
        private readonly float _radius = 30f;
        private readonly float _timer = 0.2f;
        private Transform _target;

        private void Start()
        {
            StartCoroutine(LookForTargetCo());
            StartCoroutine(TryShootingCo());
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _radius);
        }

        private IEnumerator LookForTargetCo()
        {
            while (true)
            {
                yield return new WaitForSeconds(_timer);
                LookForTarget();
            }
        }

        private IEnumerator TryShootingCo()
        {
            while (true)
            {
                if (_target != null)
                {
                    var arrow = Instantiate(arrowPref, transform);
                    arrow.transform.position = arrowPos.position;
                    arrow.SetTarget(_target);
                }

                yield return new WaitForSeconds(_coolTime);
            }
        }

        private void LookForTarget()
        {
            var enemies = Physics2D.OverlapCircleAll(transform.position, _radius, _whatIsEnemy);

            if (enemies.Length < 0) return;

            foreach (var enemy in enemies)
            {
                _target = enemy.transform;
                if (Vector3.Distance(_target.position, transform.position) >
                    Vector3.Distance(enemy.transform.position, transform.position))
                    _target = enemy.transform;
            }
        }
    }
}