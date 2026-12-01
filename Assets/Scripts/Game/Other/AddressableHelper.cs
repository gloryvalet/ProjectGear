using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Other
{
	public static class AddressableHelper
	{
		private static readonly Dictionary<string, Dictionary<Type, AsyncOperationHandle>> loadedHandles = new();

		public static async UniTask<T> LoadComponent<T>(string assetName) where T : class
		{
			var prefab = await LoadAsset<GameObject>(assetName);
			return prefab ? prefab.GetComponent<T>() : null;
		}

		public static async UniTask<T> LoadAsset<T>(string assetName)
		{
			if (string.IsNullOrEmpty(assetName))
				return default;

			if (!loadedHandles.TryGetValue(assetName, out var handles))
			{
				handles = new Dictionary<Type, AsyncOperationHandle>();
				loadedHandles.Add(assetName, handles);
			}

			var assetType = typeof(T);
			if (!handles.TryGetValue(assetType, out var handle) || !handle.IsValid())
			{
				handle = Addressables.LoadAssetAsync<T>(assetName);
				handles[assetType] = handle;
			}

			try
			{
				await handle;
			}
			catch (Exception error)
			{
				if (handles.TryGetValue(assetType, out var cached) && cached.Equals(handle))
				{
					handles.Remove(assetType);
					if (handle.IsValid())
						Addressables.Release(handle);
					if (handles.Count == 0 && loadedHandles.TryGetValue(assetName, out var active) && active == handles)
						loadedHandles.Remove(assetName);
				}
				Debug.LogError($"Could not load addressable asset '{assetName}': {error.Message}");
				return default;
			}

			if (handle.IsValid() && handle.Result is T asset)
				return asset;

			Debug.LogError($"Addressable asset '{assetName}' is unavailable as {typeof(T).Name}.");
			return default;
		}

		public static void ReleaseAsset(string assetName)
		{
			if (!string.IsNullOrEmpty(assetName) && loadedHandles.Remove(assetName, out var handles))
				ReleaseHandles(handles);
		}

		public static void ReleaseAllAsset()
		{
			foreach (var handles in loadedHandles.Values)
				ReleaseHandles(handles);
			loadedHandles.Clear();
		}

		private static void ReleaseHandles(Dictionary<Type, AsyncOperationHandle> handles)
		{
			foreach (var handle in handles.Values)
			{
				if (handle.IsValid())
					Addressables.Release(handle);
			}
			handles.Clear();
		}
	}
}
