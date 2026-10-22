using System.Collections.Generic;
using _00_Scripts.Combat.PoolingSystem.Data;
using UnityEngine;

namespace _00_Scripts.Combat.PoolingSystem
{
    public class Pool
    {
        private readonly PoolItemSO poolItem;
        private readonly Transform parent;

        private readonly Stack<IPoolable> available = new();
        private readonly HashSet<IPoolable> inUse = new();

        public Pool(PoolItemSO poolItem, Transform parent)
        {
            this.poolItem = poolItem;
            this.parent = parent;
            
            for (int i = 0; i < poolItem.InitialCount; i++)
                available.Push(CreateItem());
        }
        
        private IPoolable CreateItem()
        {
            GameObject obj = Object.Instantiate(poolItem.Prefab, parent);
            obj.SetActive(false);

            IPoolable item = obj.GetComponent<IPoolable>();

            if (item == null)
            {
                Object.Destroy(obj);
                throw new System.InvalidOperationException($"{poolItem.name}: 프리팹에 IPoolable 구현이 필요합니다.");
            }

            item.SetPoolItem(poolItem);

            return item;
        }
        
        public IPoolable Pop()
        {
            IPoolable item = available.Count > 0 ? available.Pop() : CreateItem();

            inUse.Add(item);
            item.PopInit();

            return item;
        }

        public void Push(IPoolable item)
        {
            if (item == null || !inUse.Remove(item))
                return;

            item.GameObject.SetActive(false);
            item.PushInit();
            item.GameObject.transform.SetParent(parent, false);

            available.Push(item);
        }
        
        public void ReturnAll<T>() where T : class, IPoolable
        {
            var snapshot = new List<IPoolable>(inUse);

            foreach (var item in snapshot)
            {
                if (item is T)
                    Push(item);
            }
        }
    }
}