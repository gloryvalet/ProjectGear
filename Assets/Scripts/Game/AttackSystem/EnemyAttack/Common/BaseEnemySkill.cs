using Cysharp.Threading.Tasks;
using Manager;
using UnityEngine;

namespace AttackSystem.EnemyAttack.Common
{
	public class BaseEnemySkill : MonoBehaviour
	{
		public ParticleSystem castEffect;

		public float delay;

		public Transform icon;

		protected EnemyPack enemyPack;

		protected EnemyManager enemyManager;

		protected bool isInitialized;

		private bool isWaitingForPosition;

		private const float CastPositionThresholdY = 8f;

		public virtual void InitSkill(EnemyPack enemyPack)
		{
			this.enemyPack = enemyPack;
			enemyManager = GamePlayManager.Instance?.enemyManager;
			transform.SetParent(enemyPack.enemy.transform, false);
			transform.localPosition = Vector3.zero;
			if (icon)
				icon.localScale = Vector3.one * enemyPack.record.Size;
			isInitialized = true;
			if (enemyManager)
				enemyManager.onEnemyDeadAction += OnEnemyDead;
		}

		protected virtual void OnEnemyDead(EnemyPack obj)
		{
			if (obj == enemyPack)
				DestroySkill();
		}

		public virtual async void CastSkill()
		{
			if (!isInitialized)
				return;

			if (enemyPack.center.position.y >= CastPositionThresholdY)
			{
				if (!isWaitingForPosition && enemyManager)
				{
					isWaitingForPosition = true;
					enemyManager.onMoveDownAction += OnMoveDownCheckPosition;
				}
				return;
			}

			await UniTask.WaitForSeconds(delay);
			if (this && isInitialized && castEffect)
				castEffect.Play();
		}

		private void OnMoveDownCheckPosition()
		{
			var center = enemyPack?.center;
			if (!this || !gameObject || !center || center.position.y >= CastPositionThresholdY)
				return;

			enemyManager.onMoveDownAction -= OnMoveDownCheckPosition;
			isWaitingForPosition = false;
			if (isInitialized)
				CastSkill();
		}

		public virtual void DestroySkill()
		{
			DetachFromEnemy();
			gameObject.SetActive(false);
			Destroy(gameObject);
		}

		protected void DetachFromEnemy()
		{
			if (enemyManager)
			{
				enemyManager.onEnemyDeadAction -= OnEnemyDead;
				enemyManager.onMoveDownAction -= OnMoveDownCheckPosition;
			}

			isInitialized = false;
			if (enemyPack != null && enemyPack.skill == this)
				enemyPack.skill = null;
		}
	}
}
