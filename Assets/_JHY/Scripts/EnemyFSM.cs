using _JHY.Scripts;
using _KTH._02_Scripts.Data;
using UnityEngine;
using UnityEngine.AI;
public class EnemyFSM : MonoBehaviour
{
    private Transform target;
    [SerializeField] private AbstractEnemyData data;
    private NavMeshAgent navMeshAgent;
    public JHY_AttackModule AttackCompo { get; private set; }
    public JHY_HealthModule HealthCompo { get; private set; }
    public void Setup(Transform target)
    {
        this.target = target;
        AfterInitialize();

        navMeshAgent.updateRotation = false;
        navMeshAgent.updateUpAxis = false;

        HealthCompo.SetHealth(data.HP);
        AttackCompo.SetDefault(data.Damage, data.AttackCool, data.AttackRange);

        SetSpeed(data.Speed);
    }

    private void AfterInitialize()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        HealthCompo = GetComponent<JHY_HealthModule>();
        AttackCompo = GetComponent<JHY_AttackModule>();
    }

    private void Update()
    {
        if (navMeshAgent == null) return;

        Collider2D targetCollider = AttackCompo.FindTarget();

        if (targetCollider != null && targetCollider.TryGetComponent(out JHY_TowerHealth target))
        {
            Debug.Log(target);
            navMeshAgent.isStopped = true;
            AttackCompo.Attack(target);
        }
        else
        {
            navMeshAgent.isStopped = false;
            navMeshAgent.SetDestination(this.target.position);
        }
    }

    public void SetSpeed(float speed)
    {
        navMeshAgent.speed = speed;
    }
}
