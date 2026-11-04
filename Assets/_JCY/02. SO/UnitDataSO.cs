using UnityEngine;


[CreateAssetMenu(fileName = "UnitDataSO", menuName = "UnitSO/UnitDataSO")]
public class UnitDataSO : ScriptableObject
{
    public enum UnitRank
    {
        S,
        SR,
        SSR,
        EasterEgg
        //LR 이스터에그
    }

    //유닛
    [field:SerializeField]
    public GameObject Unit { get; private set; }
    
    //공격 사거리
    [field:SerializeField]
    public float AttackRange { get; private set; }
    
    //현체
    [field:SerializeField]
    public int CurrentHealth { get; private set; }
    
    //최체
    [field:SerializeField]
    public int MaxHealth { get; private set; }
    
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
}
