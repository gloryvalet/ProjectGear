using AttackSystem.EnemyAttack.Common;
using Manager;
using Services;
using Services.Interface;

namespace AttackSystem.EnemyAttack
{
	public class CurrencySkill : ActiveByDeadSkill
	{
		public int amount;

		public string key;

		public override void CastSkill()
		{
			base.CastSkill();
			ServiceLocator.Get<IRewardService>().ClaimCurrency(amount, key);
			var gameplay = GamePlayManager.Instance;
			gameplay.ClaimCurrencyReward(gameplay.gamePlayUIView.gemPrefab, transform.position);
		}
	}
}
