using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpawnTowerListSO", menuName = "SO_HTY/SpawnTowerListSO")]
public class SpawnTowerListSO : ScriptableObject
{
    public List<TowerSO_HTY> _towerList;
}
