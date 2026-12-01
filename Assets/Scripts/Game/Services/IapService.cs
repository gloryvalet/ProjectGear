using System;
using System.Collections.Generic;
using Other;
using Services.Interface;
using UnityEngine;
using UnityEngine.Purchasing;

#pragma warning disable CS0618 // Uses the Unity IAP 5.0.2 compatibility API.

namespace Services
{
	public class IapService : MonoBehaviour, IIapService
	{
		private bool isInitialized;
		private IStoreController storeController;
		private readonly Dictionary<string, Action<bool, string>> purchaseCallbacks = new();

		public bool IsInitialized => isInitialized;

		private void Awake()
		{
			DontDestroyOnLoad(gameObject);
			ServiceLocator.Register<IIapService>(this);
		}

		private void OnDestroy()
		{
			if (ReferenceEquals(ServiceLocator.Get<IIapService>(), this))
				ServiceLocator.Unregister<IIapService>();
		}

		private void Start()
		{
			Initialize();
		}

		public void Initialize()
		{
			if (isInitialized)
				return;

			var catalog = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
			catalog.AddProduct(GameConstants.IAPPack.StaterPack1, ProductType.NonConsumable);
			catalog.AddProduct(GameConstants.IAPPack.StaterPack2, ProductType.NonConsumable);
			catalog.AddProduct(GameConstants.IAPPack.GemPack1, ProductType.Consumable);
			catalog.AddProduct(GameConstants.IAPPack.GemPack2, ProductType.Consumable);
			catalog.AddProduct(GameConstants.IAPPack.GemPack3, ProductType.Consumable);
			catalog.AddProduct(GameConstants.IAPPack.GemPack4, ProductType.Consumable);
			catalog.AddProduct(GameConstants.IAPPack.GemPack5, ProductType.Consumable);
			catalog.AddProduct(GameConstants.IAPPack.GemPack6, ProductType.Consumable);
			UnityPurchasing.Initialize(new IapListener(this), catalog);
		}

		public void OnInitialized(IStoreController controller)
		{
			storeController = controller;
			isInitialized = true;
		}

		public void Purchase(string productId, Action<bool, string> onComplete)
		{
			if (!isInitialized || storeController == null)
			{
				onComplete?.Invoke(false, "IAP not initialized.");
				return;
			}

			var product = storeController.products.WithID(productId);
			if (product == null || !product.availableToPurchase)
			{
				onComplete?.Invoke(false, "Product not available.");
				return;
			}

			purchaseCallbacks[productId] = onComplete;
			storeController.InitiatePurchase(product);
		}

		public void OnPurchaseSuccess(string productId)
		{
			if (purchaseCallbacks.Remove(productId, out var callback))
				callback?.Invoke(true, productId);
		}

		public void OnPurchaseFailed(string productId, string reason)
		{
			if (purchaseCallbacks.Remove(productId, out var callback))
				callback?.Invoke(false, reason);
		}

		public bool IsProductOwned(string productId)
		{
			return isInitialized && storeController?.products.WithID(productId)?.hasReceipt == true;
		}

		public string GetLocalizedPrice(string productId)
		{
			return isInitialized ? storeController?.products.WithID(productId)?.metadata?.localizedPriceString : null;
		}

		public void RestorePurchases()
		{
		}
	}
}
