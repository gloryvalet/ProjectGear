using Manager;
using UnityEngine;

namespace AttackSystem.EnemyAttack.Common
{
	public class ActiveByDurationSkill : BaseEnemySkill
	{
		public float duration;

		private float currentDuration;

		public int castTime = -1;

		private void Update()
		{
			if (!isInitialized)
				return;

			if (currentDuration > 0f)
			{
				currentDuration -= Time.deltaTime;
				return;
			}

			CheckToCastSkill();
		}

		public override void InitSkill(EnemyPack enemyPack)
		{
			currentDuration = duration;
			base.InitSkill(enemyPack);
		}

		private void CheckToCastSkill()
		{
			if (castTime == 0)
			{
				DestroySkill();
				return;
			}

			if (castTime != -1)
				castTime--;
			currentDuration = duration;
			CastSkill();
		}
	}
}
