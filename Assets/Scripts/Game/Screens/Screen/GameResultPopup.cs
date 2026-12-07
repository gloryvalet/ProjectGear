using Cysharp.Threading.Tasks;
using Other;
using Services;
using Services.Interface;
using System.Collections.Generic;
using GoogleSheetData.Scripts.Configuration;
using Manager;
using Screens.Common;
using Screens.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class GameResultPopup : BasePopup, IPopupInitializable<GameResultPopupData>
	{
		private GameResultPopupData data;

		public GameObject winPanel;

		public GameObject losePanel;

		public TextMeshProUGUI[] tmpRounds;

		public Transform adsRewardHolder;

		public Transform normalRewardHolder;

		public Button[] btnClaimNormals;

		public Button btnClaimAds;

		public GameRewardItem adsItemPrefab;

		public GameRewardItem normalItemPrefab;

		private GameDataManager gameDataManager;

		public int multipleValue;

		public List<GameRewardItem> rewardItems = new();

		public List<RewardRecord> rewardRecords = new();

		public void Init(GameResultPopupData data)
		{
			gameDataManager = GameDataManager.Instance;
			this.data = data;
			foreach (GameRewardItem item in rewardItems)
				item.Recycle();
			rewardItems.Clear();
			rewardRecords.Clear();
			hasClaimed = false;
			InitRewards();
			InitButtons();
			winPanel.SetActive(data.IsWin);
			losePanel.SetActive(!data.IsWin);
			if (data.IsWin)
			{
				gameDataManager.GameData.WinCount++;
			}

			int round = gameDataManager.GamePlaySessionData.currentPhaseIndex + 1;
			string roundText = $"ROUND {round}/{data.levelRecord.Phases.Count}";
			foreach (TextMeshProUGUI label in tmpRounds)
			{
				label.text = roundText;
			}
		}

		private void InitRewards()
		{
			List<string> rewardIds = data.IsWin ? data.levelRecord.WinRewardId : data.levelRecord.LoseRewardId;
			InitItemRewards(rewardIds, normalItemPrefab, normalRewardHolder);
			InitItemRewards(rewardIds, adsItemPrefab, adsRewardHolder, multipleValue);
		}

		private void InitItemRewards(List<string> rewardsId, GameRewardItem itemPrefab, Transform holder, int multipleValue = 1)
		{
			foreach (string id in rewardsId)
			{
				RewardRecord record = gameDataManager.GetRewardRecord(id);
				if (record == null)
					continue;
				GameRewardItem item = itemPrefab.Spawn();
				item.transform.SetParent(holder);
				item.InitItem(record, multipleValue);
				item.gameObject.SetActive(true);
				rewardItems.Add(item);
				rewardRecords.Add(record);
			}
		}

		private bool hasClaimed;

		private void InitButtons()
		{
			foreach (Button button in btnClaimNormals)
			{
				button.onClick.RemoveAllListeners();
				button.onClick.AddListener(OnClickClaimNormal);
			}

			if (btnClaimAds)
			{
				btnClaimAds.onClick.RemoveAllListeners();
				btnClaimAds.onClick.AddListener(OnClickClaimAds);
			}
		}

		private void OnClickClaimNormal()
		{
			ClaimReward(1);
		}

		private void OnClickClaimAds()
		{
			ClaimReward(multipleValue);
		}

		private void ClaimReward(int multiplier)
		{
			if (hasClaimed || ServiceLocator.Get<IRewardService>() == null || gameDataManager.GameData.IsDoubleClick())
				return;

			hasClaimed = true;
			ScreenManager.Instance.ClosePopup<GameResultPopup>();
			GrantRewardsAndReturnHome(multiplier).Forget();
		}

		private async UniTask GrantRewardsAndReturnHome(int multiplier)
		{
			// Grant the records collected while building both reward rows.
			foreach (RewardRecord record in rewardRecords)
				ServiceLocator.Get<IRewardService>().ClaimReward(record, multiplier);

			await UniTask.WaitForSeconds(1f);
			GameManager.Instance.GoHomeScene();
			foreach (GameRewardItem item in rewardItems)
				item.Recycle();
			rewardItems.Clear();
			rewardRecords.Clear();
		}
	}
}
