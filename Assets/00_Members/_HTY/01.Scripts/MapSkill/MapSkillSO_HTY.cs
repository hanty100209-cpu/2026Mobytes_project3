using UnityEngine;

public enum SkillCanUse
{
    Empty1,//비어있는거 1곳 이상
    CanUse,//상관 없음
    Unit//유닛에만
}

[CreateAssetMenu(fileName = "MapSkillSO_HTY", menuName = "SO_HTY/MapSkillSO_HTY")]
public class MapSkillSO_HTY : ScriptableObject
{
    public string _skillName;
    [TextArea] public string _skillDes;
    public Sprite _icon;
    public float _coolTime;
    public Vector2 _rangeSize;
    public float _effectDur;
    public SkillCanUse _canState;
    public MapSkillAbs_HTY _mySkill;
}
