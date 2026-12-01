using AttackSystem.EnemyAttack.Common;
using Data;
using Manager;
using Services;
using Services.Interface;

namespace AttackSystem.EnemyAttack
{
	public class TicketSkill : ActiveByDeadSkill
	{
		public override void CastSkill()
		{
			base.CastSkill();

			ServiceLocator.Get<IRewardService>().ClaimCurrency(1, PlayerPrefsKey.Ticket);
			var session = GameDataManager.Instance.GamePlaySessionData;
			if (session.currentHealth < 1)
				return;

			var gameplay = GamePlayManager.Instance;
			gameplay.TryOpenSpinPopup(pauseBattle: true);
			gameplay.ClaimCurrencyReward(gameplay.gamePlayUIView.ticketPrefab, transform.position);
		}
	}
}
