using Manager;

namespace AttackSystem.EnemyAttack.Common
{
	public class ActiveByMoveSkill : BaseEnemySkill
	{
		public int requireStep = 1;

		private int currentStep;

		public int canCastTime = 1;

		public override void InitSkill(EnemyPack enemyPack)
		{
			base.InitSkill(enemyPack);
			currentStep = 0;
			if (enemyManager)
				enemyManager.onMoveDownAction += OnEnemyMove;
		}

		public override void DestroySkill()
		{
			if (enemyManager)
				enemyManager.onMoveDownAction -= OnEnemyMove;
			base.DestroySkill();
		}

		protected virtual void OnEnemyMove()
		{
			if (!isInitialized || ++currentStep < requireStep)
				return;

			currentStep = 0;
			switch (canCastTime)
			{
				case -1:
					CastSkill();
					break;
				case 0:
					CastSkill();
					canCastTime--;
					break;
				default:
					DestroySkill();
					break;
			}
		}
	}
}
