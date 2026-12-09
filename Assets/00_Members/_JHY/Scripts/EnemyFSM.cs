using System;
using System.Collections;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _JHY.Scripts;
using _KTH._02_Scripts.Byproduct;
using _KTH._02_Scripts.Combat;
using _KTH._02_Scripts.CoreLib.Pool;
using _KTH._02_Scripts.Data;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using Random = UnityEngine.Random;

public class EnemyFSM : MonoBehaviour, IPoolable
{
    public UnityEvent OnHitEvent;

    public static event Action<EnemyFSM> OnBossSpawned;
    
    [SerializeField] private LayerMask whatIsBase;
    [SerializeField] private EnemyData data;
    [SerializeField] private PoolItemSO poolItem;
    [SerializeField] private float deathDelay = 0.7f; 
    
    public JHY_AttackModule AttackCompo { get; private set; }
    public JHY_HealthModule HealthCompo { get; private set; }
    public bool IsBoss => data != null && data.Type == EnemyType.Boss;
    
    private Transform _target;
    private NavMeshAgent navMeshAgent;
    private Vector3 targetPosition;
    
    private SpriteRenderer visual;
    private Animator animator;
    private bool isDead;
    public EnemyData Data => data;
    private Action onDeadCallback;
    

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

    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");

    private void Update()
    {
        if (isDead || animator == null || navMeshAgent == null) return;

        Vector2 velocity = navMeshAgent.velocity;
        bool isMoving = velocity.sqrMagnitude > 0.01f;

        animator.SetBool(IsMovingHash, isMoving);

        if (isMoving)
        {
            velocity.Normalize();
            animator.SetFloat(MoveXHash, velocity.x);
            animator.SetFloat(MoveYHash, velocity.y);
        }
    }


    public void Setup(Transform target, Action onDead)
    {
        _target = target;
        onDeadCallback = onDead;
        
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

        if (IsBoss)
            OnBossSpawned?.Invoke(this);
    }

    private void AfterInitialize()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        HealthCompo = GetComponent<JHY_HealthModule>();
        AttackCompo = GetComponent<JHY_AttackModule>();
        animator = GetComponentInChildren<Animator>();

        HealthCompo.OnDamaged += HandleOnDamaged;
        HealthCompo.OnDead += HandleDead;
    }


    private void HandleOnDamaged()
    {
        OnHitEvent?.Invoke();
    }

    private void HandleDead()
    {
        if (isDead)
        {
            return;
        }
        
        isDead = true;

        CombatRewardTracker.Instance.Add(data.reward.gold);
        ByproductDropManager.Instance.Drop(transform.position, IsBoss ? 5 : 1, IsBoss);

        onDeadCallback?.Invoke();
        onDeadCallback = null;
        StartCoroutine(DeadRoutine());
    }

    private IEnumerator DeadRoutine()
    {
        navMeshAgent.isStopped = true;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        yield return new WaitForSeconds(deathDelay);

        PoolManager.Instance.Push(this);
    }
    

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

            if (isDead)
            {
                yield return null;
                continue;
            }

            if (TryGetComponent(out EnemyStatusReceiver status) && status.IsStopped)
            {
                yield return null;
                continue;
            }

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
        isDead = false;
        ResetAnimation();

        if (visual == null)
            visual = GetComponentInChildren<SpriteRenderer>();

        if (visual == null)
            return;

        visual.color = Color.white;
        visual.SetPropertyBlock(null);
    }

    private void ResetAnimation()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator == null) return;

        animator.Play("Idle");
        animator.SetBool(IsMovingHash, false);
        animator.SetFloat(MoveXHash, 0f);
        animator.SetFloat(MoveYHash, -1f); 
        animator.ResetTrigger("Attack");
        animator.ResetTrigger("Die");
    }

    private float _enemySlow = 1;

    public void ApplySlow(float multipli)
    {
        _enemySlow = multipli;
        navMeshAgent.speed = data.Speed - (data.Speed * _enemySlow);

    }
    public void RemoveSlow()
    {
        _enemySlow = 0;
        navMeshAgent.speed = data.Speed - (data.Speed * _enemySlow);
    }
}
