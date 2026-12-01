using AttackSystem.EnemyAttack.Common;
using Manager;

namespace AttackSystem.EnemyAttack
{
	public class ChestSkill : ActiveByDeadSkill
	{
		public override void CastSkill()
		{
			base.CastSkill();
			GamePlayManager.Instance.ShowUpgradePopupByChest();
		}
	}
}
