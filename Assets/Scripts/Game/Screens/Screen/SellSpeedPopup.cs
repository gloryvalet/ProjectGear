using System;
using Data;
using Manager;
using Other;
using Screens.Common;
using Services;
using Services.Interface;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class SellSpeedPopup : BasePopup, IPopupInitializable<SellSpeedPopupData>
	{
		public Button btnClose;

		public Button btnBuyAds;

		public Button btnBuyMoney;

		public IAPProductId productId;

		public float speedValue;

		public int gemValue;

		public float adsSpeedTime;

		private Action onX2;
		private bool purchasePending;
		private bool rewardApplied;

		protected override void Initialize()
		{
			base.Initialize();
			InitButtons();
		}

		private void InitButtons()
		{
			btnClose.onClick.RemoveListener(CloseScreen);
			btnClose.onClick.AddListener(CloseScreen);
			btnBuyAds.onClick.RemoveListener(OnClickBuyAds);
			btnBuyAds.onClick.AddListener(OnClickBuyAds);
			btnBuyMoney.onClick.RemoveListener(OnClickBuyMoney);
			btnBuyMoney.onClick.AddListener(OnClickBuyMoney);
		}

		public override void OpenScreen()
		{
			if (!gameObject.activeSelf)
				rewardApplied = false;
			base.OpenScreen();
		}

		private void OnClickBuyMoney()
		{
			if (purchasePending || rewardApplied || GameDataManager.Instance.GameData.IsDoubleClick())
				return;

			var iap = ServiceLocator.Get<IIapService>();
			if (iap?.IsInitialized != true)
			{
				Debug.LogWarning("IAP not initialized.");
				return;
			}

			purchasePending = true;
			iap.Purchase(GameConstants.GetProductId(productId), CompletePurchase);
		}

		private void OnClickBuyAds()
		{
			if (!rewardApplied && !purchasePending && !GameDataManager.Instance.GameData.IsDoubleClick())
				OnAdsWatched();
		}

		private void OnAdsWatched()
		{
			UserData.SetAdsSpeed(speedValue, adsSpeedTime);
			ApplySpeedReward();
		}

		private void CompletePurchase(bool success, string message)
		{
			if (!purchasePending)
				return;

			purchasePending = false;
			if (!success)
			{
				Debug.LogError("Mua thất bại: " + message);
				return;
			}

			UserData.SetSpeed(speedValue);
			UserData.AddCurrency(gemValue, "Diamond");
			UserData.Save();
			ApplySpeedReward();
		}

		private void ApplySpeedReward()
		{
			rewardApplied = true;
			if (!this)
				return;

			onX2?.Invoke();
			CloseScreen();
		}

		public void Init(SellSpeedPopupData data)
		{
			onX2 = data.onX2;
			EnsureInitialized();
		}
	}
}
