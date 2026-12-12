using System;
using UnityEngine;
using _KTH._02_Scripts.CoreLib.Pool;
namespace _00_Members._KTH._02_Scripts.Data
{
    [Serializable]
    public sealed class UnitVisualData
    {
        [field: SerializeField] public GameObject Prefab { get; private set; }
        [field: SerializeField] public Sprite VisualSprite { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public PoolItemSO AttackEffect { get; private set; }
    }
}
