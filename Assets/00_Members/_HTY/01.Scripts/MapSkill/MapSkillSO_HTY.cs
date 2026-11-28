using UnityEngine;

public enum SkillCanUse
{
    Empty1,//비어있는거 1곳 이상
    CanUse,//상관 없음
    Unit//유닛에만
}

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
    public SkillCanUse _canState;
    public SkillUseType _useType;
    public MapSkillAbs_HTY _mySkill;
    [Header("설치 스킬")]
    public Vector2Int _spawnSize;
    public GameObject _spawnPrefab;
}
