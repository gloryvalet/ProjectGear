using AttackSystem.EnemyAttack.Common;
using Cysharp.Threading.Tasks;
using Data;
using DG.Tweening;
using Manager;
using UnityEngine;

namespace AttackSystem.EnemyAttack
{
	public class SpeedSkill : BaseEnemySkill
	{
		private GamePlaySessionData gamePlaySessionData;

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

			base.CastSkill();
			if (!CanSpeed())
			{
				DestroySkill();
				return;
			}

			float destination = enemyPack.center.localPosition.y - 3f * enemyManager.moveDistance;
			enemyPack.enemy.transform.DOLocalMoveY(destination, 1f)
				.SetId(this)
				.OnUpdate(() =>
				{
					if (enemyPack.tmpHealth)
						enemyPack.tmpHealth.transform.position = enemyPack.center.position;
				})
				.OnComplete(DestroySkill);
		}

		private bool CanSpeed()
		{
			for (int offset = 1; offset <= 3; offset++)
			{
				var cell = enemyManager.gridManager.GetPointPack(enemyPack.gridPosition + Vector2Int.right * offset);
				if (cell != null && cell.isFill)
					return false;
			}
			return true;
		}

		public override void DestroySkill()
		{
			if (!this || !isInitialized)
				return;

			DOTween.Kill(this);
			base.DestroySkill();
		}

		private void OnDestroy()
		{
			DOTween.Kill(this);
			DetachFromEnemy();
		}
	}
}
