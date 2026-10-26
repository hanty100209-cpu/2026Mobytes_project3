using UnityEngine;

namespace _KTH._02_Scripts.CoreLib.Pool
{
    public interface IPoolable
    {
        public PoolItemSO Item { get; }
        public GameObject GameObject { get; }

        public void ResetItem();
    }
}