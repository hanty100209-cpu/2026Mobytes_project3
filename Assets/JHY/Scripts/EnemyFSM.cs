using _KTH;
using _KTH._02_Scripts.Data;
using UnityEngine;
using UnityEngine.AI;
public class EnemyFSM : MonoBehaviour
{
    private Transform target;
    [SerializeField] private AbstractEnemyData data;
    private NavMeshAgent navMeshAgent;
    public JHY_EnemyAttackModule AttackCompo { get; private set; }
    public HealthModule HealthCompo { get; private set; }
    public void Setup(Transform target)
    {
        this.target = target;

        navMeshAgent = GetComponent<NavMeshAgent>();
        HealthCompo = GetComponent<HealthModule>();
        navMeshAgent.updateRotation = false;
        navMeshAgent.updateUpAxis = false;
        HealthCompo.SetHealth(data.HP);
        navMeshAgent.speed = data.Speed;
        //AttackCompo.SetDamage(data.Damage,data.AttackCool);
    }
    private void Update()
    {
        navMeshAgent.SetDestination(target.position);
    }
}
