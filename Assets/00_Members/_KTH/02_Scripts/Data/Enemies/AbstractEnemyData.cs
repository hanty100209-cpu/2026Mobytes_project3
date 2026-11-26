using UnityEngine;

namespace _KTH._02_Scripts.Data
{
    public enum EnemyType
    {
        Normal,
        Boss
    }

    public class AbstractEnemyData : ScriptableObject
    {
        public string ID;
        public float Speed;
        public int HP;
        public Reward reward;
        public int Stage;
        public int Damage;
        public float AttackCool;
        public float AttackRange;
        public EnemyType Type;
    }

    [System.Serializable]
    public struct Reward
    {
        public int gold;
    }
}