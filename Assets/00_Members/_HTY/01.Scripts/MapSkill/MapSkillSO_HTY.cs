using UnityEngine;

public enum SkillUseType 
{ 
    Unit,
    Spawn,
    CheckUse
}


[CreateAssetMenu(fileName = "MapSkillSO_HTY", menuName = "SO_HTY/MapSkillSO_HTY")]
public class MapSkillSO_HTY : ScriptableObject
{
    public string _skillName;
    [TextArea] public string _skillDes;
    public Sprite _icon;
    public SkillUseType _useType;
    [Header("설치 스킬")]
    public Vector2Int _spawnSize;
    public GameObject _spawnPrefab;
    [Header("유닛 버프 스킬")]
    public float _attackSpeed;
    public float _attackDamage;
    [Header("즉발 사용")]
    public bool _isFireBall;
}
