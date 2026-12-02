using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CheckTileGo_HTY : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;
    public Transform _targetPosition;
    public bool _canGo { get; private set; } = true;

    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        StartCoroutine(Col());
    }

    private IEnumerator Col()
    {
        yield return new WaitForSeconds(0.1f);
        navMeshAgent.SetDestination(_targetPosition.position);
    }

    private void Update()
    {
        if (!navMeshAgent.pathPending)
        {
            Debug.Log(_canGo);
            _canGo = navMeshAgent.pathStatus == NavMeshPathStatus.PathPartial || navMeshAgent.pathStatus == NavMeshPathStatus.PathInvalid?false:true;
        }
    }
}
