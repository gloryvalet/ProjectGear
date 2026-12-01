using Services;
using UnityEngine;
using UnityEngine.Purchasing;

#pragma warning disable CS0618 // Uses the Unity IAP 5.0.2 compatibility API.

public class IapListener : IStoreListener
{
	private readonly IapService iapService;

	public IapListener(IapService service)
	{
		iapService = service;
	}

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
		Debug.Log("Unity IAP initialized successfully.");
		iapService.OnInitialized(controller);
	}

	public void OnInitializeFailed(InitializationFailureReason error)
	{
		Debug.LogError($"Unity IAP initialization failed: {error}");
	}

	public void OnInitializeFailed(InitializationFailureReason error, string message = null)
	{
		OnInitializeFailed(error);
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
	{
		string productId = args.purchasedProduct.definition.id;
		Debug.Log("Purchase successful: " + productId);
		iapService.OnPurchaseSuccess(productId);
		return PurchaseProcessingResult.Complete;
	}

	public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
	{
		string productId = product.definition.id;
		Debug.LogError($"Purchase failed: {productId}, Reason: {failureReason}");
		iapService.OnPurchaseFailed(productId, failureReason.ToString());
	}
}
