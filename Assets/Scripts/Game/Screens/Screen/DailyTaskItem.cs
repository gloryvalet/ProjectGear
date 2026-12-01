using System;
using Data;
using GoogleSheetData.Scripts.Configuration;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class DailyTaskItem : MonoBehaviour
	{
		[FormerlySerializedAs("recordFix")]
		public DailyTaskRecord record;

		public Button btnClaim;
		public Button btnGo;
		public Image imgIcon;
		public TextMeshProUGUI tmpName;
		public TextMeshProUGUI tmpAmount;
		public TextMeshProUGUI tmpProgress;
		public Image imgFill;
		public GameObject claimedObject;
		public DailyTaskState state;

		internal Action<string> GoToTask { get; set; }

		private void Start()
		{
			btnClaim.onClick.AddListener(OnClickClaim);
			btnGo.onClick.AddListener(OnClickGo);
		}

		private void OnClickClaim()
		{
			var manager = GameDataManager.Instance;
			if (!btnClaim.gameObject.activeSelf || state != DailyTaskState.Completed ||
				manager.GameData.GetDailyTaskProgress(record.QuestType) < record.RequireAmount ||
				manager.GameData.ClaimedDailyTasks.Contains(record.Id))
				return;

			claimedObject.SetActive(true);
			btnClaim.gameObject.SetActive(false);
			UserData.AddCurrency(record.RewardAmount, record.RewardCurrencyKey);
			manager.GameData.ClaimedDailyTasks.Add(record.Id);
			transform.SetAsFirstSibling();
		}

		private void OnClickGo()
		{
			if (state == DailyTaskState.Progress)
				GoToTask?.Invoke(record.QuestType);
		}

		public void InitData(DailyTaskRecord record)
		{
			this.record = record;
			var gameData = GameDataManager.Instance.GameData;
			int progress = Mathf.Min(record.RequireAmount, gameData.GetDailyTaskProgress(record.QuestType));
			tmpName.text = record.Name;
			tmpAmount.text = record.RewardAmount.ToString();
			tmpProgress.text = $"{progress}/{record.RequireAmount}";
			imgFill.fillAmount = record.RequireAmount > 0 ? (float)progress / record.RequireAmount : 1f;

			RefreshState(gameData.ClaimedDailyTasks.Contains(record.Id) ? DailyTaskState.Claimed :
				progress >= record.RequireAmount ? DailyTaskState.Completed : DailyTaskState.Progress);
		}

		private void RefreshState(DailyTaskState taskState)
		{
			state = taskState;
			btnClaim.gameObject.SetActive(state == DailyTaskState.Completed);
			btnGo.gameObject.SetActive(state == DailyTaskState.Progress);
			claimedObject.SetActive(state == DailyTaskState.Claimed);
		}
	}
}
