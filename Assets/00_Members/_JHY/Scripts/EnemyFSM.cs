using System.Collections;
using _JHY.Scripts;
using _KTH._02_Scripts.CoreLib.Pool;
using _KTH._02_Scripts.Data;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using Random = UnityEngine.Random;

public class EnemyFSM : MonoBehaviour, IPoolable
{
    public UnityEvent OnHitEvent;
    
    [SerializeField] private LayerMask whatIsBase;
    [SerializeField] private EnemyData data;
    [SerializeField] private PoolItemSO poolItem;
    
    public JHY_AttackModule AttackCompo { get; private set; }
    public JHY_HealthModule HealthCompo { get; private set; }
    
    private Transform target;
    private NavMeshAgent navMeshAgent;
    private Vector3 targetPosition;
    
    private SpriteRenderer visual;
    

    private void OnEnable() => StartCoroutine(CheckTarget());
    private void OnDisable()
    {
        StopCoroutine(CheckTarget());

        if (HealthCompo != null)
        {
            HealthCompo.OnDamaged -= HandleOnDamaged;
            HealthCompo.OnDead -= HandleDead;
        }
    }


    public void Setup(Transform target)
    {
        this.target = target;
        AfterInitialize();

        navMeshAgent.updateRotation = false;
        navMeshAgent.updateUpAxis = false;
        navMeshAgent.speed = data.Speed;

        HealthCompo.SetHealth(data.HP);
        AttackCompo.SetDefault(data);
        
        Collider2D towerCollider = target.GetComponent<Collider2D>();
        Bounds bounds = towerCollider.bounds;

        float x = Random.Range(bounds.min.x, bounds.max.x);
        float y = bounds.max.y + 0.5f;

        targetPosition = new Vector3(x, y, transform.position.z);
        navMeshAgent.SetDestination(targetPosition);
    }

    private void AfterInitialize()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        HealthCompo = GetComponent<JHY_HealthModule>();
        AttackCompo = GetComponent<JHY_AttackModule>();

        HealthCompo.OnDamaged += HandleOnDamaged;
        HealthCompo.OnDead += HandleDead;
    }


    private void HandleOnDamaged()
    {
        OnHitEvent?.Invoke();
    }

    private void HandleDead() => PoolManager.Instance.Push(this);
    

    private Collider2D FindTarget()
    {
        return Physics2D.OverlapCircle(transform.position, data.AttackRange, whatIsBase);
    }
    
    public bool CanAttack()
    {
        return FindTarget() != null;
    }

    private IEnumerator CheckTarget()
    {
        while (true)
        {
            if (!navMeshAgent) yield return null;
            
            Collider2D targetCollider = FindTarget();   

            if (targetCollider && targetCollider.TryGetComponent(out JHY_HealthModule tower))
            {
                navMeshAgent.isStopped = true;
                AttackCompo.Attack(tower);
            }
            else
            {
                navMeshAgent.isStopped = false;
            }

            yield return new WaitForSeconds(1f);
        }
    }

    public PoolItemSO Item => poolItem;
    public GameObject GameObject => gameObject;
    public void ResetItem()
    {
        if (visual == null)
            visual = GetComponentInChildren<SpriteRenderer>();

        if (visual == null)
            return;

        visual.color = Color.white;
        visual.SetPropertyBlock(null);
    }
}
