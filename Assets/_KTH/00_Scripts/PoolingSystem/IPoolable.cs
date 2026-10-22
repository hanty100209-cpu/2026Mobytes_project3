using _00_Scripts.Combat.PoolingSystem.Data;
using UnityEngine;

namespace _00_Scripts.Combat.PoolingSystem
{
    public interface IPoolable
    {
        public PoolItemSO Item { get; }
        public GameObject GameObject { get; }

        public void ResetItem();
    }
}