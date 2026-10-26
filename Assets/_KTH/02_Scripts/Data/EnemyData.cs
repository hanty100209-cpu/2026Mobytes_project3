using UnityEngine;

namespace _KTH._02_Scripts.Data
{
    public enum EnemyType
    {
        Normal,
        Boss
    }

    [CreateAssetMenu(fileName = "EnemyData", menuName = "SO/Enemies/Default", order = 0)]
    public class EnemyData : ScriptableObject
    {
        public string ID;
        public int Speed;
        public int HP;
        public Reward reward;
        public int Stage;
        public int Damage;
        public float AttackCool;
        public EnemyType Type;
    }

    [System.Serializable]
    public struct Reward
    {
        public int gold;
    }
}