using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Modules.Pool
{
    public interface IPoolable
    {
        public PoolItemSO Item { get; }
        public GameObject GameObject { get; }

        public void ResetItem();
    }
}