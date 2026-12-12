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
    public int _cost;

    [Header("설치 스킬")]
    public Vector2Int _spawnSize;
    public GameObject _spawnPrefab;
    [Header("유닛 버프 스킬")]
    public float _attackSpeed;
    public float _attackDamage;
    [Header("즉발 사용")]
    public bool _isFireBall;

    // 다국어: UI 테이블의 "mapskill_name_에셋이름" / "mapskill_desc_에셋이름" 키를 찾고, 없으면 위에 적힌 한국어를 쓴다
    // (에셋 이름의 띄어쓰기는 _ 로 바꾼다. 예: "ForestSkill 1" → mapskill_name_ForestSkill_1)
    private string LocalizationId => name.Replace("(Clone)", "").Trim().Replace(' ', '_');
    public string LocalizedName => L10n.Get($"mapskill_name_{LocalizationId}", _skillName);
    public string LocalizedDescription => L10n.Get($"mapskill_desc_{LocalizationId}", _skillDes?.Trim());
}
