using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace AttackSystem.Weapons
{
	public class LaserStraightWeapon : BaseWeapon
	{
		public LineRenderer laserLine;

		protected bool isShooting;

		protected int laserBulletIndex = -1;

		private CancellationTokenSource laserLifetime = new();

		protected override Transform FindTargets()
		{
			return gamePlaySessionData?.FindStrongestEnemy();
		}

		public override bool Shot(Transform shotPosition)
		{
			return !isShooting && PlayShot(shotPosition);
		}

		protected override bool PlayShot(Transform shotPosition)
		{
			if (!laserLine || !base.PlayShot(shotPosition))
				return false;

			laserBulletIndex = currentBulletIndex;
			laserLine.positionCount = 2;
			laserLine.SetPosition(0, shotPosition.position);
			if (castEffect)
				castEffect.gameObject.SetActive(true);
			isShooting = true;
			ExpireLaser(weaponRecord.Duration, laserLifetime.Token).Forget();
			return true;
		}

		private async UniTask ExpireLaser(float duration, CancellationToken token)
		{
			bool canceled = await UniTask.WaitForSeconds(duration, cancellationToken: token).SuppressCancellationThrow();
			if (canceled || !this)
				return;

			FinishLaserDisplay();
			DespawnLaserBullet();
		}

		protected void StopCurrentLaser()
		{
			DespawnLaserBullet();
			laserLifetime.Cancel();
			laserLifetime.Dispose();
			laserLifetime = new CancellationTokenSource();
			FinishLaserDisplay();
		}

		private void FinishLaserDisplay()
		{
			isShooting = false;
			if (laserLine)
				laserLine.positionCount = 0;
			if (castEffect)
				castEffect.gameObject.SetActive(false);
		}

		private void DespawnLaserBullet()
		{
			if (laserBulletIndex < 0)
				return;
			gamePlaySessionData?.DespawnBullets(laserBulletIndex);
			laserBulletIndex = -1;
		}

		protected override void InternalUpdate()
		{
			if (!laserLine || !castEffect)
				return;

			if (!isShooting || !currentBullet)
			{
				laserLine.positionCount = 0;
				return;
			}

			if (laserLine.positionCount >= 2)
			{
				laserLine.SetPosition(1, currentBullet.transform.position);
				laserLine.SetPosition(0, castEffect.transform.position);
			}
		}
	}
}
