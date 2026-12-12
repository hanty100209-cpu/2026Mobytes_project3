using System.Collections.Generic;
using UnityEngine;

namespace _KTH._02_Scripts.CoreLib.Pool
{
    public class Pool
    {
        private readonly Transform _parentTrm;
        private readonly Transform _inactiveParent;
        private readonly Stack<IPoolable> _pool;
        private readonly IPoolable _poolable;
        private readonly GameObject _prefab;

        //생성자
        public Pool(IPoolable poolable, Transform parentTrm, Transform inactiveParent, int count)
        {
            _pool = new Stack<IPoolable>(count);
            _parentTrm = parentTrm;
            _inactiveParent = inactiveParent;
            _poolable = poolable;
            _prefab = poolable.GameObject;

            for (var i = 0; i < count; i++)
            {
                var item = CreatePoolItem();
                _pool.Push(item);
            }
        }

        private IPoolable CreatePoolItem()
        {
            var gameObject = Object.Instantiate(_prefab, _inactiveParent);
            gameObject.SetActive(false);
            gameObject.transform.SetParent(_parentTrm, false);
            gameObject.name = _poolable.Item.ItemName;
            return gameObject.GetComponent<IPoolable>();
        }

        public IPoolable Pop(Vector3? position)
        {
            IPoolable item = null;
            if (_pool.Count <= 0)
                item = CreatePoolItem();
            else
                item = _pool.Pop();

            if (position.HasValue)
                item.GameObject.transform.position = position.Value;

            item.GameObject.SetActive(true);
            return item;
        }

        public void Push(IPoolable item)
        {
            item.GameObject.SetActive(false);
            _pool.Push(item);
        }
    }
}