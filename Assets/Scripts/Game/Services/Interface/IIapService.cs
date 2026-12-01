using System;

namespace Services.Interface
{
	public interface IIapService
	{
		bool IsInitialized { get; }

		void Initialize();

		void Purchase(string productId, Action<bool, string> onComplete);

		bool IsProductOwned(string productId);

		void RestorePurchases();

		string GetLocalizedPrice(string productId);
	}
}
