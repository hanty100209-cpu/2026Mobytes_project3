using _KTH._02_Scripts.Loading;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Test_HTY : MonoBehaviour
{
    [SerializeField] private TileMap_HTY tileMap;
    //[SerializeField] private SpawnManager_HTY spawnManager;
    [SerializeField] private StageData _stageData;
    //private IReadOnlyList<TowerSO_HTY> _towerSoList;


    private void Start()
    {
        tileMap.Init(_stageData);
        //spawnManager.Init(_towerSoList);
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.aliceBlue;
        Gizmos.DrawWireCube(transform.position,new Vector3(2,2));
    }
}
