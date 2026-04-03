using UnityEngine;

namespace Game
{
    public interface IPoolManager
    {
        GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null);
        void Return(GameObject prefab, GameObject instance);
        void ReturnAll(GameObject prefab);
        void ReturnAll();
        void Dispose();
    }
}
