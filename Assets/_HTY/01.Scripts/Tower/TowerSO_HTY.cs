using UnityEngine;

[CreateAssetMenu(fileName = "TowerSO", menuName = "SO_HTY/TowerSO")]
public class TowerSO_HTY : ScriptableObject
{
    public Sprite _towerSprite;
    public Vector2Int _towerSize;
    public GameObject _towerPrefab;//나중에 캐릭터와 연개하면 바꾸기
    public bool _isTower;
}
