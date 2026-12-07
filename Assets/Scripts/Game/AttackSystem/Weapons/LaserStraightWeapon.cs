using System.Threading;
using Cysharp.Threading.Tasks;
using Data;
using UnityEngine;

namespace AttackSystem.Weapons
{
	public class LaserStraightWeapon : BaseWeapon
	{
		public LineRenderer laserLine;

		protected bool isShooting;

		protected int laserBulletIndex = -1;

		private CancellationTokenSource laserLifetime = new();
		protected Transform BeamMuzzle { get; private set; }
		private BulletData laserBullet;

		protected virtual bool TracksStraightRay => true;

		internal bool IsFiring => isShooting;
		internal bool RequiresAlignedMuzzle => TracksStraightRay;

		internal void RefreshAfterTurretAim()
		{
			if (TracksStraightRay && isShooting)
				RefreshStraightRay();
		}

		protected override Transform FindTargets()
		{
			return gamePlaySessionData?.FindStrongestEnemy();
		}

		protected override Transform FindAimTarget()
		{
			return isShooting && CanKeepStraightTarget() ? LastShotTarget : FindTargets();
		}

		public override bool Shot(Transform shotPosition)
		{
			if (TracksStraightRay && isShooting && !CanKeepStraightTarget())
				StopCurrentLaser();
			return !isShooting && PlayShot(shotPosition);
		}

		protected override bool PlayShot(Transform shotPosition)
		{
			if (!laserLine || !base.PlayShot(shotPosition))
				return false;

			laserBulletIndex = currentBulletIndex;
			laserBullet = gamePlaySessionData.Bullets[laserBulletIndex];
			BeamMuzzle = shotPosition;
			laserLine.positionCount = 2;
			laserLine.SetPosition(0, shotPosition.position);
			if (castEffect)
				castEffect.gameObject.SetActive(true);
			isShooting = true;
			if (TracksStraightRay)
				RefreshStraightRay();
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

		protected virtual void FinishLaserDisplay()
		{
			isShooting = false;
			BeamMuzzle = null;
			if (laserLine)
				laserLine.positionCount = 0;
			if (castEffect)
				castEffect.gameObject.SetActive(false);
		}

		private void DespawnLaserBullet()
		{
			if (laserBulletIndex < 0)
				return;
			if (OwnsLaserBullet())
				gamePlaySessionData?.DespawnBullets(laserBulletIndex);
			laserBullet = null;
			laserBulletIndex = -1;
		}

		public override void OnDisable()
		{
			if (isShooting)
				StopCurrentLaser();
			base.OnDisable();
		}

		private void OnDestroy()
		{
			laserLifetime.Cancel();
			laserLifetime.Dispose();
		}

		protected bool OwnsLaserBullet()
		{
			var bullets = gamePlaySessionData?.Bullets;
			return laserBullet != null && bullets != null && laserBulletIndex >= 0 &&
				laserBulletIndex < bullets.Length && ReferenceEquals(bullets[laserBulletIndex], laserBullet);
		}

		private bool CanKeepStraightTarget()
		{
			if (!LastShotTarget || !LastShotTarget.gameObject.activeInHierarchy)
				return false;

			Transform selected = gamePlaySessionData.currentTarget;
			return !selected || !selected.gameObject.activeInHierarchy || selected == LastShotTarget;
		}

		protected override void InternalUpdate()
		{
			if (isShooting)
				RefreshStraightRay();
		}

		private void RefreshStraightRay()
		{
			if (gamePlaySessionData?.isBattle != true || !laserLine || !BeamMuzzle || !OwnsLaserBullet() || !CanKeepStraightTarget())
			{
				StopCurrentLaser();
				return;
			}

			Vector3 start = BeamMuzzle.position;
			Vector3 contact = LastShotTarget.position;
			Vector3 end = contact + (contact - start) * weaponRecord.PenetrationLengthMultiplier;
			// Keep the rendered beam and the damage job on the same ray as the target moves.
			laserBullet.StartPosition = start;
			laserBullet.EndPosition = end;
			if (castEffect)
				castEffect.transform.position = start;
			laserLine.SetPosition(0, start);
			laserLine.SetPosition(1, end);
		}

		protected void UpdateBeamStart()
		{
			if (BeamMuzzle)
				castEffect.transform.position = BeamMuzzle.position;
			laserLine.SetPosition(0, castEffect.transform.position);
		}
	}
}
