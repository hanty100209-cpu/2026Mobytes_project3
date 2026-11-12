using UnityEngine;

[CreateAssetMenu(fileName = "MapSkillSO_HTY", menuName = "SO_HTY/MapSkillSO_HTY")]
public class MapSkillSO_HTY : ScriptableObject
{
    public string _skillName;
    public string _skillDes;
    public Sprite _icon;
    public float _coolTime;
    public Vector2 _rangeSize;
    public float _effectDur;
    public CellState _canState;
}
