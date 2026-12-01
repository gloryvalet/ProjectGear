using Data;
using Screens.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class StarterPackPopup : BasePopup
	{
		public string productId;
		public Button btnClose;
		public Button btnBuy;
		public Button btnClaim;
		public StarterPackDailyItem[] starterPackDailyItems;

		private const string StarterPackKey = "starter_pack";
		private const string StarterPackEnabledKey = "starter_pack_enable";
		private const string StarterPackDayIndexKey = "starter_pack_daily_index";
		private int currentIndex;

		protected override void Initialize()
		{
			base.Initialize();
			btnClose.onClick.AddListener(CloseScreen);
			btnBuy.onClick.AddListener(OnClickBuy);
			btnClaim.onClick.AddListener(OnClickClaim);
		}

		public override void OpenScreen()
		{
			EnsureInitialized();
			base.OpenScreen();
			InitData();
		}

		private void InitData()
		{
			bool enabled = UserData.GetBool(StarterPackEnabledKey);
			bool newDay = UserData.IsNewDay(StarterPackKey);
			btnClaim.gameObject.SetActive(enabled && newDay);
			btnBuy.gameObject.SetActive(!enabled);
			if (!enabled)
				return;

			currentIndex = PlayerPrefs.GetInt(StarterPackDayIndexKey);
			for (int i = 0; i < starterPackDailyItems.Length; i++)
				starterPackDailyItems[i].Setup(newDay && i == currentIndex);
		}

		private void OnClickBuy()
		{
			if (!btnBuy.gameObject.activeInHierarchy)
				return;

			UserData.SetBool(StarterPackEnabledKey, true);
			PlayerPrefs.SetInt(StarterPackDayIndexKey, 0);
			currentIndex = 0;
			starterPackDailyItems[0].Setup(true);
			btnClaim.gameObject.SetActive(true);
			btnBuy.gameObject.SetActive(false);
			UserData.Save();
		}

		private void OnClickClaim()
		{
			if (!btnClaim.gameObject.activeInHierarchy || currentIndex < 0 || currentIndex >= starterPackDailyItems.Length)
				return;

			starterPackDailyItems[currentIndex].ClaimRewards();
			btnClaim.gameObject.SetActive(false);
			PlayerPrefs.SetInt(StarterPackDayIndexKey, currentIndex + 1);
			UserData.SetToday(StarterPackKey);
			UserData.Save();
		}
	}
}
