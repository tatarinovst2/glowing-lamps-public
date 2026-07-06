using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kit.Pool
{
    [Serializable]
    public class Pool
    {
        [SerializeField]
        private string _prefabTag;
        public string PrefabTag => _prefabTag;

        [SerializeField]
        private GameObject _prefab;
        public GameObject Prefab => _prefab;

        [SerializeField]
        private int _size;
        public int Size => _size;
    }

    public class ObjectPool : MonoBehaviour
    {
        private static ObjectPool _instance;
        public static ObjectPool Instance => _instance;

        [SerializeField]
        private List<Pool> _pools;
        private Dictionary<string, Queue<GameObject>> _poolDictionary;

        private void Awake()
        {
            _instance = this;

            _poolDictionary = new Dictionary<string, Queue<GameObject>>();

            foreach (var pool in _pools)
            {
                Queue<GameObject> objectPool = new Queue<GameObject>();

                for (int i = 0; i < pool.Size; i++)
                {
                    GameObject obj = Instantiate(pool.Prefab);

                    if (obj.TryGetComponent<IPoolable>(out _) == false)
                    {
                        Debug.LogError($"Object with tag {pool.PrefabTag} doesn't implement IPoolable interface.");
                        continue;
                    }

                    obj.SetActive(false);
                    objectPool.Enqueue(obj);
                }

                _poolDictionary.Add(pool.PrefabTag, objectPool);
            }
        }

        private void OnDestroy()
        {
            _instance = null;
        }

        public GameObject SpawnFromPool(string prefabTag, Vector3 position, Quaternion rotation)
        {
            if (!_poolDictionary.ContainsKey(prefabTag))
            {
                Debug.LogError($"Pool with tag {prefabTag} doesn't exist.");
                return null;
            }

            Queue<GameObject> objectPool = _poolDictionary[prefabTag];

            if (objectPool.Count == 0)
            {
                Debug.LogWarning($"Pool with tag {prefabTag} is empty. Instantiating a new object.");
                var pool = _pools.Find(p => p.PrefabTag == prefabTag);
                if (pool != null)
                {
                    GameObject obj = Instantiate(pool.Prefab);
                    obj.SetActive(false);
                    objectPool.Enqueue(obj);
                }
            }

            GameObject objectToSpawn = objectPool.Dequeue();

            if (objectToSpawn.activeInHierarchy)
            {
                Debug.LogWarning($"Object with tag {prefabTag} is still active. Instantiating a new object.");
                var pool = _pools.Find(p => p.PrefabTag == prefabTag);
                if (pool != null)
                {
                    objectToSpawn = Instantiate(pool.Prefab);
                }
            }

            objectToSpawn.SetActive(true);
            objectToSpawn.transform.position = position;
            objectToSpawn.transform.rotation = rotation;

            objectPool.Enqueue(objectToSpawn);

            return objectToSpawn;
        }
    }
}
