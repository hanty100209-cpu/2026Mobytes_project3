using UnityEngine;

[CreateAssetMenu(fileName = "TowerSO", menuName = "SO_HTY/TowerSO")]
public class TowerSO_HTY : ScriptableObject
{
    public Sprite _towerSprite;
    public Vector2Int _towerSize;
    public GameObject _towerPrefab;
    public bool _isTower;
}
