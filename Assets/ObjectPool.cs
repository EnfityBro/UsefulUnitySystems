//using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

namespace Enfity.UsefulUnitySystems
{
    /// <summary>
    /// Class for managing an objects pool.
    /// </summary>
    /// <remarks>
    /// Supports working with component classes only.
    /// </remarks>
    public class ObjectPool<T> where T : Component
    {
        /// <summary>
        /// The number of inactive objects ready to use.
        /// </summary>
        public int AvailableCount => pool.Count;

        private readonly T prefab;
        private readonly Transform parent;
        private readonly Queue<T> pool;

        private readonly int initialSize;

        public ObjectPool(T prefab, int initialSize = 8, Transform parent = null)
        {
            this.prefab = prefab;
            this.parent = parent;
            this.initialSize = initialSize;
            pool = new Queue<T>();

            Prepare();
        }

        /// <summary>
        /// Gets the object from object pool at specified position and rotation.
        /// </summary>
        public T Get(Vector3 position, Quaternion rotation)
        {
            if (pool.Count == 0)
            {
                T newObj = Object.Instantiate(prefab, parent);
                newObj.gameObject.SetActive(false);
                pool.Enqueue(newObj);
            }

            T obj = pool.Dequeue();
            obj.transform.position = position;
            obj.transform.rotation = rotation;
            obj.gameObject.SetActive(true);

            return obj;
        }

        /// <summary>
        /// Returns the specified object to the object pool.
        /// </summary>
        public void Return(T obj)
        {
            if (obj != null)
            {
                obj.gameObject.SetActive(false);
                pool.Enqueue(obj);
            }
        }

        /*
        /// <summary>
        /// Returns the specified object to the object pool after delay.
        /// </summary>
        public void Return(T obj, float delay)
        {
            ReturnAfterDelay(obj, delay).Forget();
        }
        */

        /// <summary>
        /// Clears the object pool.
        /// </summary>
        public void Clear()
        {
            while (pool.Count > 0)
            {
                T obj = pool.Dequeue();

                if (obj != null)
                    Object.Destroy(obj.gameObject);
            }
        }

        private void Prepare()
        {
            for (int i = 0; i < initialSize; i++)
            {
                T obj = Object.Instantiate(prefab, parent);
                obj.gameObject.SetActive(false);
                pool.Enqueue(obj);
            }
        }

        /*
        private async UniTask ReturnAfterDelay(T obj, float delay)
        {
            await UniTask.WaitForSeconds(delay);
            Return(obj);
        }
        */
    }
}



/*

How to use:
1. Just create an instance and call necessary methods.
2. If you have the UniTask in your project, you can uncomment the Return(T obj, float delay) and ReturnAfterDelay methods.

*/