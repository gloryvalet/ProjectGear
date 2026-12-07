using AttackSystem.EnemyAttack.Common;
using UnityEngine;

namespace AttackSystem.EnemyAttack
{
	public class FortressSkill : ActiveByMoveSkill
	{
		public string childEnemyId;

		public GameObject spawnEffect;

		public override void CastSkill()
		{
			if (!enemyManager || string.IsNullOrEmpty(childEnemyId))
				return;

			Transform entry = enemyManager.startPosition;
			if (entry && enemyPack.spriteRenderer.bounds.max.y > entry.position.y)
				return;

			base.CastSkill();
			enemyManager.SpawnFortressChildren(enemyPack, childEnemyId, spawnEffect);
		}
	}
}
