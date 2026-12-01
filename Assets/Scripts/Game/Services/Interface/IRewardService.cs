using GoogleSheetData.Scripts.Configuration;

namespace Services.Interface
{
	public interface IRewardService
	{
		void ClaimReward(string rewardId);

		void ClaimReward(RewardRecord record);

		void ClaimReward(RewardRecord record, int multiplier);

		void ClaimCurrency(int amount, string key);
	}
}
