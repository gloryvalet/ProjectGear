using System;
using System.Collections.Generic;
using Services.Interface;
using UnityEngine;

namespace Services
{
	public class DummyIapService : MonoBehaviour, IIapService
	{
		private bool isInitialized;

		public List<string> ownedProducts = new();

		public bool IsInitialized => isInitialized;

		private void Awake()
		{
			DontDestroyOnLoad(gameObject);
			ServiceLocator.Register<IIapService>(this);
		}

		private void Start()
		{
			Initialize();
		}

		public void Initialize()
		{
			Debug.Log("DummyIapService initialized.");
			isInitialized = true;
		}

		public void Purchase(string productId, Action<bool, string> onComplete)
		{
			Debug.Log("[Dummy] Simulating purchase of: " + productId);
			ownedProducts.Add(productId);
			onComplete?.Invoke(true, productId);
		}

		public bool IsProductOwned(string productId)
		{
			return ownedProducts.Contains(productId);
		}

		public void RestorePurchases()
		{
			Debug.Log("Dummy restore purchases.");
		}

		public string GetLocalizedPrice(string productId)
		{
			return "$0.99";
		}
	}
}
