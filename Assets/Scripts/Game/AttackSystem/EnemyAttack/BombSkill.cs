using AttackSystem.EnemyAttack.Common;
using Manager;

namespace AttackSystem.EnemyAttack
{
	public class BombSkill : ActiveByDeadSkill
	{
		public int damage;

		public float range;

		public override void CastSkill()
		{
			base.CastSkill();
			if (!enemyManager)
				return;

			enemyManager.TakeAoeDamage(range, damage, transform.position, DamageElement.Fire);

			// Area damage can invoke enemy death callbacks before the defense-line check.
			if (enemyManager.dealDamagePosition && transform.position.y - enemyManager.dealDamagePosition.position.y < range)
				GamePlayManager.Instance?.TakeDamage(damage);
		}
	}
}
