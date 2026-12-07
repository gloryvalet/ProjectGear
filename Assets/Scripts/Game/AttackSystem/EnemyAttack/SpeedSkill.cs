using AttackSystem.EnemyAttack.Common;
using Cysharp.Threading.Tasks;
using Data;
using Manager;
using UnityEngine;

namespace AttackSystem.EnemyAttack
{
	public class SpeedSkill : BaseEnemySkill
	{
		private GamePlaySessionData gamePlaySessionData;
		private bool boostStarted;

		public override void InitSkill(EnemyPack enemyPack)
		{
			base.InitSkill(enemyPack);
			gamePlaySessionData = GameDataManager.Instance.GamePlaySessionData;
			CastSkill();
		}

		public override async void CastSkill()
		{
			bool canceled = await UniTask.WaitUntil(
				() => gamePlaySessionData?.isBattle == true && !gamePlaySessionData.isDead,
				cancellationToken: destroyCancellationToken).SuppressCancellationThrow();
			if (canceled || !isInitialized)
				return;

			if (!boostStarted)
			{
				boostStarted = enemyManager && CanSpeed() &&
					enemyPack.StartSpeedBoost(this, 3f * enemyManager.moveDistance, 1f);
				if (!boostStarted)
				{
					DestroySkill();
					return;
				}
			}

			base.CastSkill();
		}

		private bool CanSpeed()
		{
			for (int offset = 1; offset <= 3; offset++)
			{
				if (enemyManager.gridManager.IsOccupied(enemyPack.gridPosition + Vector2Int.right * offset))
					return false;
			}
			return true;
		}

		public override void DestroySkill()
		{
			if (!this || !isInitialized)
				return;

			enemyPack?.StopSpeedBoost(this);
			base.DestroySkill();
		}

		private void OnDestroy()
		{
			enemyPack?.StopSpeedBoost(this);
			DetachFromEnemy();
		}
	}
}
