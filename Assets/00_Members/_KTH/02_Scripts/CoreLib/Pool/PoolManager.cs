using System.Collections.Generic;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.CoreLib.Pool;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.CoreLib.Pool
{
    public class PoolManager : MonoSingleton<PoolManager>
    {
        [SerializeField] private PoolingListSO poolingList;
        private Transform _inactiveParent;
        private Dictionary<string, global::_KTH._02_Scripts.CoreLib.Pool.Pool> _poolDict;

        protected override void Awake()
        {
            base.Awake();

            _poolDict = new Dictionary<string, global::_KTH._02_Scripts.CoreLib.Pool.Pool>();

            var inactiveRoot = new GameObject("Inactive Pool Creation");
            inactiveRoot.SetActive(false);
            _inactiveParent = inactiveRoot.transform;
            _inactiveParent.SetParent(transform, false);

            foreach (var pair in poolingList.list) CreatePool(pair.ItemName, pair.Prefab, pair.Count);
        }

        private void CreatePool(string itemName, GameObject prefab, int count)
        {
            var poolable = prefab.GetComponent<IPoolable>();
            Debug.Assert(poolable != null, $"GameObject must have IPoolable component : {prefab.gameObject}");

            var pool = new global::_KTH._02_Scripts.CoreLib.Pool.Pool(poolable, transform, _inactiveParent, count);
            _poolDict.Add(itemName, pool);
        }

        public IPoolable Pop(string itemName, Vector3? position = null)
        {
            if (_poolDict.TryGetValue(itemName, out var pool))
            {
                var item = pool.Pop(position);
                item.ResetItem();
                return item;
            }

            return null;
        }

        public void Push(IPoolable item)
        {
            if (_poolDict.TryGetValue(item.Item.ItemName, out var pool)) pool.Push(item);
        }
    }
}