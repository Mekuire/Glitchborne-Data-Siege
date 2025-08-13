using System.Collections.Generic;
using UnityEngine;

namespace Glitchborne
{
    public class ObjectPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Stack<T> _pool = new();

        public ObjectPool(T prefab, int initialSize = 0)
        {
            _prefab = prefab;

            for (int i = 0; i < initialSize; i++)
            {
                T instance = CreateNewObject();

                instance.gameObject.SetActive(false);

                Return(instance);
            }
        }

        public T Get()
        {
            T instance = _pool.Count > 0 ? _pool.Pop() : CreateNewObject();

            instance.gameObject.SetActive(true);

            return instance;
        }

        public void Return(T instance)
        {
            instance.gameObject.SetActive(false);

            _pool.Push(instance);
        }

        private T CreateNewObject()
        {
            T instance = Object.Instantiate(_prefab);

            return instance;
        }
    }
}
