using Cysharp.Threading.Tasks;
using AttackSystem.EnemyAttack.Common;
using Manager;
using UnityEngine;

namespace AttackSystem.EnemyAttack
{
	public class LeechSkill : ActiveByMoveSkill
	{
		public LineRenderer lineEffect;
		public GameObject targetEffect;
		public GameObject beam1;
		public GameObject beam2;
		public float laserSize;

		private void Start()
		{
			lineEffect.startWidth = laserSize;
			lineEffect.endWidth = laserSize;
		}

		public override async void CastSkill()
		{
			base.CastSkill();
			var target = enemyManager.FindRandomNormalEnemy(enemyPack);
			if (target == null)
				return;

			Vector3 origin = transform.position;
			Vector3 destination = target.center.position;
			lineEffect.positionCount = 2;
			lineEffect.SetPosition(0, destination);
			lineEffect.SetPosition(1, origin);
			beam1.transform.position = origin;
			beam2.transform.position = destination;
			beam1.SetActive(true);
			beam2.SetActive(true);

			if (targetEffect)
				enemyManager.PlayDetachedSkillEffect(targetEffect, (Vector2)destination);
			enemyManager.HealthEnemy(enemyPack.center, target.currentHealth);
			enemyManager.DealDamage(target.center, 9999, DamageElement.None);
			await UniTask.WaitForSeconds(0.5f);
			if (!this || !isInitialized)
				return;

			lineEffect.positionCount = 0;
			beam1.SetActive(false);
			beam2.SetActive(false);
		}
	}
}
