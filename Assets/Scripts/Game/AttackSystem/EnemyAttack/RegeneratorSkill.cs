using AttackSystem.EnemyAttack.Common;

namespace AttackSystem.EnemyAttack
{
	public class RegeneratorSkill : ActiveByDurationSkill
	{
		public int healthAmount;

		public float range;

		public override void CastSkill()
		{
			base.CastSkill();
			if (enemyManager)
				enemyManager.HealthAoe(range, healthAmount, transform.position);
		}
	}
}
