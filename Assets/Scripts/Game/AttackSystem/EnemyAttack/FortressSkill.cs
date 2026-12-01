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
			base.CastSkill();
			if (enemyManager && !string.IsNullOrEmpty(childEnemyId))
				enemyManager.SpawnFortressChildren(enemyPack, childEnemyId, spawnEffect);
		}
	}
}
