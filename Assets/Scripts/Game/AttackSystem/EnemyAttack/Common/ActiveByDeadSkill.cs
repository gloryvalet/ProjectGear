using Manager;

namespace AttackSystem.EnemyAttack.Common
{
	public class ActiveByDeadSkill : BaseEnemySkill
	{
		protected override void OnEnemyDead(EnemyPack obj)
		{
			if (obj != enemyPack)
				return;

			enemyManager.onEnemyDeadAction -= OnEnemyDead;
			CastSkill();
			DestroySkill();
		}

		public override void CastSkill()
		{
			base.CastSkill();
			if (castEffect && enemyManager)
				enemyManager.PlayDetachedSkillEffect(castEffect.gameObject, castEffect.transform.position);
		}
	}
}
