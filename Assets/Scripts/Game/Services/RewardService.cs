using Data;
using Manager;
using GoogleSheetData.Scripts.Configuration;
using Services.Interface;
using UnityEngine;

namespace Services
{
	public class RewardService : MonoBehaviour, IRewardService
	{
		private void Awake()
		{
			DontDestroyOnLoad(gameObject);
			ServiceLocator.Register<IRewardService>(this);
		}

		private void OnDestroy()
		{
			if (ReferenceEquals(ServiceLocator.Get<IRewardService>(), this))
				ServiceLocator.Unregister<IRewardService>();
		}

		public void ClaimReward(string rewardId)
		{
			ClaimReward(GameDataManager.Instance.GetRewardRecord(rewardId));
		}

		public void ClaimReward(RewardRecord record)
		{
			if (record == null || string.IsNullOrEmpty(record.ItemId))
				return;

			if (record.RewardType == "Currency")
				ClaimCurrency(record);
			else if (record.RewardType == "Item")
				ClaimItems(record);
		}

		public void ClaimReward(RewardRecord record, int multiplier)
		{
			if (record == null || string.IsNullOrEmpty(record.ItemId))
				return;

			if (record.RewardType == "Currency")
				ClaimCurrency(record.Amount * multiplier, record.ItemId);
			else if (record.RewardType == "Fragment")
				UserData.AddFragment(record.ItemId, record.Amount * multiplier);
		}

		public void ClaimCurrency(int amount, string key)
		{
			UserData.AddCurrency(amount, key);
		}

		public void ClaimCurrency(RewardRecord record)
		{
			ClaimCurrency(record.Amount, record.ItemId);
		}

		public void ClaimItems(RewardRecord rewardRecord)
		{
			UserData.UnlockItem(rewardRecord.ItemId);
		}
	}
}
