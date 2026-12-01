using AttackSystem.EnemyAttack.Common;

namespace AttackSystem.EnemyAttack
{
	public class SplitterSkill : ActiveByDeadSkill
	{
		public string childEnemyId;

		public int splitterCount;

		public override void CastSkill()
		{
			base.CastSkill();
			if (enemyManager && !string.IsNullOrEmpty(childEnemyId))
				enemyManager.SpawnSplitterChildren(enemyPack, childEnemyId, splitterCount);
		}
	}
}
