using System.Collections;
using _KTH.Sample_2._01_Scripts.Buildings;
using UnityEngine;

namespace _KTH.Sample_2._01_Scripts
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private int _damage = 1;
        [SerializeField] private float _speed;

        [SerializeField] private float detectRange;
        [SerializeField] private LayerMask _whatIsBuilding;
        [SerializeField] private float _lookForTargetTime = 2f;

        private Vector2 _moveDir;
        // enemy는 hq를 향해 날아가라
        // hq를 향해 날아가는 도중에, 다른 건물을 만나면 경로를 변경한다.

        private Transform _target;
        private Rigidbody2D rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            _target = BuildingManager.Instance.HQ.transform;

            Vector2 dir = _target.position - transform.position;
            SetMoveDir(_target);

            StartCoroutine(CheckCo());
        }

        private void Update()
        {
            if (_target == null)
            {
                _target = BuildingManager.Instance.HQ.transform;
                SetMoveDir(_target);
            }
        }

        private void FixedUpdate()
        {
            rb.linearVelocity = _moveDir * _speed;
        }

        private void OnDestroy()
        {
            if (SoundManager.Instance != null)
                SoundManager.Instance.PlaySound(SoundType.EnemyDie);
        }

        private void OnCollisionEnter2D(Collision2D col)
        {
            if (col.gameObject.TryGetComponent(out HealthSystem healthSystem))
            {
                healthSystem.Damaged(_damage);
                Destroy(gameObject);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, detectRange);
        }

        private void SetMoveDir(Transform target)
        {
            Vector2 dir = target.position - transform.position;
            _moveDir = dir.normalized;
        }

        private void LookForTarget()
        {
            var cols = Physics2D.OverlapCircleAll(transform.position, detectRange, _whatIsBuilding);

            foreach (var building in cols)
                if (Vector3.Distance(_target.position, transform.position) >
                    Vector3.Distance(building.transform.position, transform.position))
                    _target = building.transform;

            var dir = _target.position - transform.position;
            SetMoveDir(_target);
        }

        private IEnumerator CheckCo()
        {
            while (true)
            {
                yield return new WaitForSeconds(_lookForTargetTime);
                LookForTarget();
            }
        }
    }
}
