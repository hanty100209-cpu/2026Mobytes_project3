using System.Collections;
using UnityEngine;

public class JHY_EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField]private Transform target;
    [SerializeField] private int enemyCount = 10;
    private void OnEnable()
    {
        JHY_WaveManager.Instance.StartWave += Spawn;
    }
    private void OnDisable()
    {
        if (JHY_WaveManager.Instance != null)
            JHY_WaveManager.Instance.StartWave -= Spawn;
    }
    private void Spawn()
    {
        StartCoroutine(EnemySpawn());
    }
    private IEnumerator EnemySpawn()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            GameObject clone = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            clone.GetComponent<EnemyFSM>().Setup(target);
            yield return new WaitForSeconds(1.5f);
        }
    }

}
