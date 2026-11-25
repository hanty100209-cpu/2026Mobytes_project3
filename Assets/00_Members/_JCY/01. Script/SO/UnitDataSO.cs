using System;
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
}


[CreateAssetMenu(fileName = "UnitDataSO", menuName = "UnitSO/UnitDataSO")]
public class UnitDataSO : ScriptableObject
{
    
    //유닛 아이딩
    [field:SerializeField]
    public int ID { get; private set; }
    
    //레벨
    [field:SerializeField]
    public int CurrentLevel { get; private set; }
    
    [field:SerializeField] public float[] AttackRange { get; private set; }
    [field:SerializeField] public float[] AttackCool { get; private set; }
    [field:SerializeField] public int[] AttackDamage { get; private set; }
    
    //유닛 Name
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
    
    //유닛 스킬 게이지 카운트
    [field:SerializeField]
    public int MaxCount { get; private set; }
    
    //유닛 총알(투사체 , 근거리는 안넣기)
    [field:SerializeField]
    public UnitBullet Bullet { get; private set; }
    
    [field:SerializeField]
    public UnitAttack Skill { get; private set; }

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
