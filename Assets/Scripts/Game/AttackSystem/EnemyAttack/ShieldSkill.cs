using AttackSystem.EnemyAttack.Common;
using Manager;
using TMPro;

namespace AttackSystem.EnemyAttack
{
	public class ShieldSkill : BaseEnemySkill
	{
		public int shieldAmount;

		public TextMeshProUGUI tmpShieldAmount;

		public override void InitSkill(EnemyPack enemyPack)
		{
			base.InitSkill(enemyPack);
			CastSkill();
		}

		public override void CastSkill()
		{
			base.CastSkill();
			if (enemyManager)
				enemyManager.AddShield(this, enemyPack, shieldAmount, tmpShieldAmount);
		}

		public override void DestroySkill()
		{
			if (enemyPack != null && enemyPack.shield == this)
			{
				enemyPack.shield = null;
				enemyPack.tmpShield = null;
			}

			base.DestroySkill();
		}
	}
}
