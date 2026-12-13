using _KTH._02_Scripts.CoreLib;
using UnityEngine;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _00_Members._KTH._02_Scripts.Units;
using _KTH._02_Scripts.CoreLib.Pool;

namespace _KTH._02_Scripts.Byproduct
{
    public class ByproductDropManager : MonoSingleton<ByproductDropManager>
    {
        [SerializeField] private PoolItemSO pickupPool;
        private int remainingAmount = TileCheckSpawn_HTY.MaxUnits * Unit.MaxByproduct;
        private bool initialized;

        public void Drop(Vector3 position, int amount, bool isBoss = false)
        {
            if (pickupPool == null || amount <= 0 || remainingAmount <= 0) return;

            // 이어하기로 복원된 흡수량은 첫 드롭 전에 한 번만 반영한다.
            if (!initialized)
            {
                foreach (var unit in FindObjectsByType<Unit>(FindObjectsSortMode.None))
                    remainingAmount -= unit.AbsorbedByproduct;
                initialized = true;
                if (remainingAmount <= 0) return;
            }

            if (PoolManager.Instance.Pop(pickupPool.ItemName, position) is ByProductPickUp pickup)
            {
                amount = Mathf.Min(amount, remainingAmount);
                pickup.Init(amount, isBoss);
                remainingAmount -= amount;
            }
        }
    }
}
