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

    private void Awake()
    {
        for(int i = 0;i<enemyCount;i++)
        {
            EnemySpawn();
        }
    }
    private void EnemySpawn()
    {
        GameObject clone = Instantiate(enemyPrefab, transform.position,Quaternion.identity);
        clone.GetComponent<EnemyFSM>().Setup(target);
    }

}
