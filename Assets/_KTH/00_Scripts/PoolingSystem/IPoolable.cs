using _00_Scripts.Combat.PoolingSystem.Data;
using UnityEngine;

namespace _00_Scripts.Combat.PoolingSystem
{
    public interface IPoolable
    {
        GameObject GameObject { get; }
        PoolItemSO PoolItem { get; }

        void SetPoolItem(PoolItemSO item);
        void PopInit();
        void PushInit();
    }
}