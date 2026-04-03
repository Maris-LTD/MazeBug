using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class PoolManager : IPoolManager
    {
        private readonly Dictionary<GameObject, GameObjectPool> _pools = new();

        public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            return GetOrCreatePool(prefab).Get(position, rotation, parent);
        }

        public void Return(GameObject prefab, GameObject instance)
        {
            if (_pools.TryGetValue(prefab, out var pool))
                pool.Return(instance);
            else
                Object.Destroy(instance);
        }

        public void ReturnAll(GameObject prefab)
        {
            if (_pools.TryGetValue(prefab, out var pool))
                pool.ReturnAll();
        }

        public void ReturnAll()
        {
            foreach (var pool in _pools.Values)
                pool.ReturnAll();
        }

        public void Dispose()
        {
            foreach (var pool in _pools.Values)
                pool.Dispose();
            _pools.Clear();
        }

        private GameObjectPool GetOrCreatePool(GameObject prefab)
        {
            if (!_pools.TryGetValue(prefab, out var pool))
            {
                pool = new GameObjectPool(prefab);
                _pools[prefab] = pool;
            }
            return pool;
        }
    }
}
