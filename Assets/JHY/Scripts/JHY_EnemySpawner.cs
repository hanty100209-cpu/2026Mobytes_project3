using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class JHY_EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField]private Transform target;
    [SerializeField] private int enemyCount = 10;
    private void OnEnable()
    {
        JHY_WaveManager.Instance.StartWave += EnemySpawn;
    }
    private void OnDisable()
    {
        if (JHY_WaveManager.Instance != null)
            JHY_WaveManager.Instance.StartWave -= EnemySpawn;
    }
    private void EnemySpawn()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            GameObject clone = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            clone.GetComponent<EnemyFSM>().Setup(target);
        }
    }

}
