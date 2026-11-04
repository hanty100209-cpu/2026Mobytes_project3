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

        navMeshAgent = GetComponent<NavMeshAgent>();
        HealthCompo = GetComponent<JHY_HealthModule>();
        AttackCompo = GetComponent<JHY_AttackModule>();
        navMeshAgent.updateRotation = false;
        navMeshAgent.updateUpAxis = false;
        HealthCompo.SetHealth(data.HP);
        SetSpeed(data.Speed);
        AttackCompo.SetDefault(data.Damage,data.AttackCool,data.AttackRange);
    }
    private void Update()
    {

        if (navMeshAgent == null || target == null) return;

        JHY_TowerHealth baseHealth = AttackCompo.FindTarget();

        if (baseHealth != null)
        {
            navMeshAgent.isStopped = true;
            AttackCompo.Attack(baseHealth);
        }
        else
        {
            navMeshAgent.isStopped = false;
            navMeshAgent.SetDestination(target.position);
        }
    }

    public void SetSpeed(float speed)
    {
        navMeshAgent.speed = speed;
    }
}
