using System.Collections.Generic;
using Data;
using Screens.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class FreeGemsPopup : BasePopup
	{
		public FreeGemButton[] claimButtons;
		public GameObject[] collectFills;
		public Button btnNoThanks;
		public List<int> claimedList;

		private const string FreeGemIndexKey = "FreeGemIndex";
		private const string ClaimedListGemsKey = "ClaimedListGems";

		protected override void Initialize()
		{
			base.Initialize();
			btnNoThanks.onClick.RemoveListener(CloseScreen);
			btnNoThanks.onClick.AddListener(CloseScreen);
		}

		public override void OpenScreen()
		{
			EnsureInitialized();
			base.OpenScreen();
			claimedList = UserData.GetListInt(ClaimedListGemsKey);
			int currentButtonIndex = 0;
			if (UserData.IsNewDay("free_gems"))
			{
				claimedList.Clear();
				UserData.SetList(claimedList, ClaimedListGemsKey);
			}
			else if (PlayerPrefs.HasKey(FreeGemIndexKey))
			{
				currentButtonIndex = PlayerPrefs.GetInt(FreeGemIndexKey);
			}
			else
			{
				PlayerPrefs.SetInt(FreeGemIndexKey, 0);
			}

			for (int i = 0; i < claimButtons.Length; i++)
			{
				var state = i > currentButtonIndex ? FreeGemButtonState.Lock :
					claimedList.Contains(i) ? FreeGemButtonState.Claimed : FreeGemButtonState.Unlock;
				claimButtons[i].InitByState(state, i, this);
			}
			SetCollectFills(currentButtonIndex);
		}

		public void OnClickClaim(FreeGemButton button)
		{
			int index = button.currentIndex;
			int nextIndex = index + 1;
			claimedList.Add(index);
			UserData.SetList(claimedList, ClaimedListGemsKey);
			PlayerPrefs.SetInt(FreeGemIndexKey, nextIndex);
			SetCollectFills(nextIndex);
			if (nextIndex < claimButtons.Length)
				claimButtons[nextIndex].InitByState(FreeGemButtonState.Unlock, nextIndex, this);
		}

		private void SetCollectFills(int count)
		{
			for (int i = 0; i < collectFills.Length; i++)
				collectFills[i].SetActive(i < count);
		}
	}
}
