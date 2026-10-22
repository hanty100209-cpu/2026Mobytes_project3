using System.Collections.Generic;
using _00_Scripts.Combat.PoolingSystem.Data;
using _00_Scripts.Modules;
using UnityEngine;

namespace _00_Scripts.Combat.PoolingSystem
{
    public class PoolManager : MonoBehaviour
    {
        public static PoolManager Instance { get;  private set; }
        
        [SerializeField] private PoolingListSO poolingList;
        private readonly Dictionary<PoolItemSO, Pool> pools = new();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }

            else
            {
                Destroy(gameObject);
                return;
            }
            
            if (poolingList == null)
            {
                Debug.LogError("PoolingList가 연결되지 않았습니다.", this);
                return;
            }
            
            foreach (PoolItemSO item in poolingList.Items)
            {
                CreatePool(item);
            }
        }

        private void CreatePool(PoolItemSO item)
        {
            GameObject root = new GameObject($"{item.name}_Pool");
            root.transform.SetParent(transform, false);

            pools.Add(item, new Pool(item, root.transform));
        }

        public IPoolable Pop(PoolItemSO poolItem)
        {
            if (poolItem == null || !pools.TryGetValue(poolItem, out Pool pool))
            {
                Debug.LogError("등록되지 않은 풀입니다.", this);
                return null;
            }
            
            return pool.Pop();
        }

        public void Push(IPoolable item)
        {
            if (item == null)
                return;

            if (item.PoolItem == null || !pools.TryGetValue(item.PoolItem, out Pool pool))
            {
                Debug.LogError("객체가 소속된 풀을 찾을 수 없습니다.", this);
                return;
            }
            
            pool.Push(item);
        }
        
        //public void ClearBullets()
        //{
        //    foreach (var pool in pools.Values)
        //        pool.ReturnAll<Bullet>();
        //}
    }
}