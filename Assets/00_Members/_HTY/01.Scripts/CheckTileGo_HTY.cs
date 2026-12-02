using UnityEngine;
using UnityEngine.AI;

public class CheckTileGo_HTY : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;
    public Transform _targetPosition;
    public bool _canGo { get; private set; } = true;

    private void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();

        navMeshAgent.SetDestination(_targetPosition.position);
    }

    private void Update()
    {
        if (!navMeshAgent.pathPending)
        {
            _canGo = navMeshAgent.pathStatus == NavMeshPathStatus.PathPartial || navMeshAgent.pathStatus == NavMeshPathStatus.PathInvalid?false:true;
        }
    }
}
