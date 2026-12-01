using System.Collections.Generic;
using AttackSystem.EnemyAttack.Common;
using Manager;

namespace AttackSystem.EnemyAttack
{
	public class LaserSkill : ActiveByDeadSkill
	{
		public int damage;

		protected List<EnemyPack> FindEnemy(EnemyPack enemyPack, LaserSkillType type)
		{
			var packs = GameDataManager.Instance.GamePlaySessionData?.enemyPacks;
			if (packs == null)
				return new List<EnemyPack>();

			var origin = enemyPack.gridPosition;
			return packs.FindAll(target => target.currentHealth > 0 && (type switch
			{
				LaserSkillType.Horizontal => target.gridPosition.x == origin.x,
				LaserSkillType.Vertical => target.gridPosition.y == origin.y,
				LaserSkillType.Both => target.gridPosition.x == origin.x || target.gridPosition.y == origin.y,
				_ => false
			}));
		}

		protected void CastLaser(LaserSkillType type)
		{
			base.CastSkill();
			if (!enemyManager)
				return;

			if (type != LaserSkillType.Horizontal)
				GamePlayManager.Instance?.TakeDamage(damage);

			foreach (var target in FindEnemy(enemyPack, type))
			{
				// The Android vertical skill passes the enemy root to the center-only damage lookup.
				var transform = type == LaserSkillType.Vertical ? target.enemy.transform : target.center;
				enemyManager.DealDamage(transform, damage, DamageElement.None);
			}
		}
	}
}
