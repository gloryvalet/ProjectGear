using Manager;
using Other;
using System.Collections.Generic;
using Screens.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class GiveUpPopup : BasePopup
	{
		public Button btnQuit;

		public Button btnResume;

		public TextMeshProUGUI tmpCurrentRound;

		public TextMeshProUGUI tmpCurrentScore;

		public GameRewardItem rewardPrefab;

		public Transform rewardContainer;

		public List<GameRewardItem> rewardItems;

		protected override void Initialize()
		{
			base.Initialize();
			InitButtons();
		}

		public override void OpenScreen()
		{
			EnsureInitialized();
			base.OpenScreen();
			InitData();
		}

		private void InitButtons()
		{
			btnResume.onClick.AddListener(OnClickResume);
			btnQuit.onClick.AddListener(OnClickQuit);
		}

		private void OnClickResume()
		{
			CloseScreen();
		}

		private void OnClickQuit()
		{
			if (!gameObject.activeSelf)
				return;

			GameManager.Instance.GoHomeScene();
		}

		private void InitData()
		{
			rewardItems ??= new List<GameRewardItem>();
			foreach (GameRewardItem item in rewardItems)
				item.Recycle();
			rewardItems.Clear();

			var session = GameDataManager.Instance.GamePlaySessionData;
			if (session == null)
				return;

			InitItemRewards(session.levelRecord?.WinRewardId, rewardPrefab, rewardContainer);
			if (tmpCurrentRound)
				tmpCurrentRound.text = $"{session.currentPhaseIndex + 1} Round";
			if (tmpCurrentScore)
				tmpCurrentScore.text = session.currentScore.ToString();
		}

		private void InitItemRewards(List<string> rewardsId, GameRewardItem itemPrefab, Transform holder, int multipleValue = 1)
		{
			if (rewardsId == null || !itemPrefab || !holder)
				return;

			var manager = GameDataManager.Instance;
			foreach (string id in rewardsId)
			{
				var record = manager.GetRewardRecord(id);
				if (record == null)
					continue;
				var item = itemPrefab.Spawn();
				item.transform.SetParent(holder);
				item.InitItem(record, multipleValue);
				item.transform.localScale = Vector3.one;
				item.gameObject.SetActive(true);
				rewardItems.Add(item);
			}
		}
	}
}
