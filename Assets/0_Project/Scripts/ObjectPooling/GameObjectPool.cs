using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class GameObjectPool
    {
        private readonly GameObject _prefab;
        private readonly Queue<GameObject> _idle = new();
        private readonly List<GameObject> _active = new();

        public GameObjectPool(GameObject prefab)
        {
            _prefab = prefab;
        }

        public GameObject Get(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            var obj = _idle.Count > 0 ? _idle.Dequeue() : Object.Instantiate(_prefab);
            obj.transform.SetParent(parent);
            // obj.transform.SetPositionAndRotation(position, rotation);
            obj.transform.position = position;
            obj.transform.rotation = rotation;
            obj.SetActive(true);
            _active.Add(obj);
            return obj;
        }

        public void Return(GameObject obj)
        {
            if (obj == null) return;
            obj.SetActive(false);
            _active.Remove(obj);
            _idle.Enqueue(obj);
        }

        public void ReturnAll()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                var obj = _active[i];
                if (obj != null)
                {
                    obj.SetActive(false);
                    _idle.Enqueue(obj);
                }
            }
            _active.Clear();
        }

        public void Dispose()
        {
            foreach (var obj in _active)
                if (obj != null) Object.Destroy(obj);
            foreach (var obj in _idle)
                if (obj != null) Object.Destroy(obj);
            _active.Clear();
            _idle.Clear();
        }
    }
}
