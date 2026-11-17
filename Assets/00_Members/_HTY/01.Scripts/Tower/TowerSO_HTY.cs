using UnityEngine;
using UnitData = _00_Members._KTH._02_Scripts.Data.UnitDataSO;

[CreateAssetMenu(fileName = "TowerSO", menuName = "SO_HTY/TowerSO")]
public class TowerSO_HTY : ScriptableObject
{
    public Sprite _towerSprite;
    public Vector2Int _towerSize;
    public GameObject _towerPrefab;
    public bool _isTower;
    public UnitData data;
}
