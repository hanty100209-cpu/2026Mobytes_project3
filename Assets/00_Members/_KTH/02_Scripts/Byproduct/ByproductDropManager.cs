using _KTH._02_Scripts.CoreLib;
using UnityEngine;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _KTH._02_Scripts.CoreLib.Pool;

namespace _KTH._02_Scripts.Byproduct
{
    public class ByproductDropManager : MonoSingleton<ByproductDropManager>
    {
        [SerializeField] private PoolItemSO pickupPool;

        public void Drop(Vector3 position, int amount, bool isBoss = false)
        {
            if (pickupPool == null) return;

            if (PoolManager.Instance.Pop(pickupPool.ItemName, position) is ByProductPickUp pickup)
                pickup.Init(amount, isBoss);
        }
    }
}
