using UnityEngine;

public enum UnitRank
{
    R,
    SR,
    SSR,
}
    
public enum Role
{
    Tank,
    MeleeDealer,
    RangedDealer,
    Support,
    Wall
}


[CreateAssetMenu(fileName = "UnitDataSO", menuName = "UnitSO/UnitDataSO")]
public class UnitDataSO_JCY : ScriptableObject
{
    //유닛 아이딩
    [field:SerializeField]
    public int ID { get; private set; }
    
    //레벨
    [field:SerializeField]
    public int CurrentLevel { get; private set; }
    
    [SerializeField] private GameObject visualPrefab;
    [SerializeField] private float[] attackRangeByLevel;
    [SerializeField] private float[] attackCoolByLevel;
    [SerializeField] private float[] attackDamageByLevel;

    public GameObject VisualPrefab => visualPrefab;
    public float AttackRange => GetAttackStat(attackRangeByLevel);
    public float AttackCool => GetAttackStat(attackCoolByLevel);
    public float AttackDamage => GetAttackStat(attackDamageByLevel);
    
    //코스트
    [field:SerializeField]
    public string Cost { get; private set; }
    
    //유닛 이름
    [field:SerializeField]
    public string Name { get; private set; }
    
    //유닛 설명
    [field:SerializeField]
    public string Description { get; private set; }
    
    //유닛 등급
    [field:SerializeField]
    public UnitRank Rank { get; private set; }
    
    //유닛 역할
    [field:SerializeField]
    public Role Role { get; private set; }

    public Sprite unitSprite;

    private float GetAttackStat(float[] values)
    {
        if (values == null || values.Length == 0) return 0f;
        return values[Mathf.Clamp(CurrentLevel, 0, values.Length - 1)];
    }

    public void LevelUp(int value)
    {
        if (value < 1 || CurrentLevel >= 3)
        {
            return;
        }

        if (CurrentLevel + value >= 3)
        {
            CurrentLevel = 3;
            return;
        }

        CurrentLevel += value;
    }
}
