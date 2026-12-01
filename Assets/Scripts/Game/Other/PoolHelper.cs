using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Other
{
	public static class PoolHelper
	{
		private static Dictionary<string, Queue<object>> pools = new Dictionary<string, Queue<object>>();

		private static Transform poolRoot;

		private static Transform PoolRoot
		{
			get
			{
				if (poolRoot == null)
				{
					poolRoot = new GameObject("PoolRoot").transform;
				}

				return poolRoot;
			}
		}

		private static Queue<object> GetPool(string key)
		{
			if (!pools.TryGetValue(key, out var pool))
			{
				pool = new Queue<object>();
				pools.Add(key, pool);
			}
			return pool;
		}

		public static GameObject Spawn(this GameObject prefab, Vector3 position = default(Vector3), Quaternion rotation = default(Quaternion), Transform parent = null)
		{
			if (prefab == null)
			{
				UnityEngine.Debug.LogError("Cannot spawn a missing prefab.");
				return null;
			}

			var pool = GetPool(prefab.name);

			if (pool.Count > 0 && pool.Dequeue() is GameObject instance && instance != null)
			{
				instance.transform.SetParent(parent == null ? PoolRoot : parent, false);
				instance.transform.SetPositionAndRotation(position, rotation);
				instance.SetActive(true);
				return instance;
			}

			return UnityEngine.Object.Instantiate(prefab, position, rotation, parent == null ? PoolRoot : parent);
		}

		public static T Spawn<T>(this GameObject prefab, Vector3 position = default(Vector3), Quaternion rotation = default(Quaternion), Transform parent = null) where T : Behaviour
		{
			var instance = prefab.Spawn(position, rotation, parent);
			return instance ? instance.GetComponent<T>() : null;
		}

		public static T Spawn<T>(this T prefabComponent, Vector3 position = default(Vector3), Quaternion rotation = default(Quaternion), Transform parent = null) where T : Behaviour
		{
			return prefabComponent == null ? null : prefabComponent.gameObject.Spawn<T>(position, rotation, parent);
		}

		public static void Despawn<T>(this T obj) where T : Behaviour
		{
			if (obj != null)
				obj.gameObject.Despawn();
		}

		public static async void Despawn<T>(this T obj, float delay) where T : Behaviour
		{
			if (!obj)
				return;

			await UniTask.WaitForSeconds(delay);
			if (obj)
				obj.gameObject.Despawn();
		}

		public static void Despawn(this GameObject obj)
		{
			if (obj == null)
			{
				return;
			}

			string poolKey = obj.name.Replace("(Clone)", "").Trim();
			var pool = GetPool(poolKey);

			obj.SetActive(false);
			obj.transform.SetParent(PoolRoot);
			pool.Enqueue(obj);
		}

		public static async void Despawn(this GameObject obj, float delay, Action callback = null)
		{
			if (!obj)
				return;

			await UniTask.WaitForSeconds(delay);
			if (obj)
			{
				obj.Despawn();
				callback?.Invoke();
			}
		}

		public static async UniTask DeSpawn(this GameObject obj, float delay = 0f)
		{
			if (!obj)
				return;

			string poolKey = obj.name.Replace("(Clone)", "").Trim();
			if (delay > 0f)
				await UniTask.Delay((int)(delay * 1000f));
			if (!obj)
				return;

			obj.SetActive(false);
			obj.transform.SetParent(PoolRoot);
			GetPool(poolKey).Enqueue(obj);
		}

		public static void ClearPool()
		{
			foreach (Queue<object> pool in pools.Values)
			{
				while (pool.Count > 0)
				{
					if (pool.Dequeue() is GameObject instance && instance)
						UnityEngine.Object.Destroy(instance);
				}
			}
			pools.Clear();

			if (poolRoot)
				UnityEngine.Object.Destroy(poolRoot.gameObject);
			poolRoot = null;
		}
	}
}
