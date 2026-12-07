using Manager;
using Other;
using UnityEngine;

namespace AttackSystem.Weapons
{
	public class LaserAutoTargetWeapon : LaserStraightWeapon
	{
		public GameObject laserImpactEffect;

		private Transform currentTarget;

		private EnemyManager enemyManager;

		private float currentDuration;
		protected override bool TracksStraightRay => false;

		protected override bool PlayShot(Transform shotPosition)
		{
			if (!base.PlayShot(shotPosition))
				return false;

			currentDuration = weaponRecord.Duration;
			return true;
		}

		protected override Transform FindTargets()
		{
			UnsubscribeFromEnemyDeaths();
			enemyManager = GamePlayManager.Instance ? GamePlayManager.Instance.enemyManager : null;
			currentTarget = gamePlaySessionData?.FindNearestEnemy(transform.position);
			if (currentTarget && enemyManager)
				enemyManager.onEnemyDeadAction += OnEnemyDead;

			return currentTarget;
		}

		protected override Transform FindAimTarget()
		{
			return isShooting && currentTarget
				? currentTarget
				: gamePlaySessionData?.FindNearestEnemy(transform.position);
		}

		private void UnsubscribeFromEnemyDeaths()
		{
			if (enemyManager)
				enemyManager.onEnemyDeadAction -= OnEnemyDead;
		}

		private void OnEnemyDead(EnemyPack obj)
		{
			if (obj.center != currentTarget)
				return;

			UnsubscribeFromEnemyDeaths();
			if (!isShooting)
				return;

			if (FindTargets())
			{
				int criticalRate = (gamePlaySessionData.buffStats?.CriticalRateBuff ?? 0) * 2;
				int damage = weaponRecord.AttackBase.DamageByCriticalRate(criticalRate, out _);
				QueueDamage(damage, currentDuration > 0f ? currentDuration : 0.5f, false);
				return;
			}

			StopCurrentLaser();
		}

		private void QueueDamage(int damage, float duration, bool isCritical)
		{
			if (!enemyManager)
				return;

			float adDamage = GameDataManager.Instance?.GameData?.AdsBuff?.AdsBuffDamage ?? 0f;
			enemyManager.TakeDurationDamage(currentTarget, damage + (int)(damage * adDamage), duration, isCritical);
		}

		protected override void InternalUpdate()
		{
			if (!laserLine || !castEffect || !laserImpactEffect)
				return;

			if (!isShooting || !currentTarget || !currentTarget.gameObject.activeInHierarchy ||
				gamePlaySessionData?.isBattle != true || !currentBullet)
			{
				HideBeam();
				return;
			}

			currentDuration -= Time.deltaTime;
			Vector3 endpoint = currentTarget.position;

			castEffect.gameObject.SetActive(true);
			laserImpactEffect.SetActive(true);
			laserLine.positionCount = 2;
			laserLine.SetPosition(1, endpoint);
			UpdateBeamStart();

			if (OwnsLaserBullet())
				currentBullet.transform.position = endpoint;
			laserImpactEffect.transform.position = endpoint;
		}

		protected override void FinishLaserDisplay()
		{
			base.FinishLaserDisplay();
			UnsubscribeFromEnemyDeaths();
			HideBeam();
		}

		private void HideBeam()
		{
			if (laserLine)
				laserLine.positionCount = 0;
			if (castEffect)
				castEffect.gameObject.SetActive(false);
			if (laserImpactEffect)
				laserImpactEffect.SetActive(false);
		}
	}
}
