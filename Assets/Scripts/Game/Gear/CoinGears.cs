using Manager;

namespace Gear
{
	public class CoinGears : BaseGearsMotionFillAble
	{
		public int coinAmount;

		protected override void ActiveGearsFeature()
		{
			var session = gamePlaySessionData ?? GameDataManager.Instance.GamePlaySessionData;
			session?.AddGamePlayCoin(coinAmount + FragmentBonus);
		}
	}
}
