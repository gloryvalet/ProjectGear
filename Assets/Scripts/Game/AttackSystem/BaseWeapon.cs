using AttackSystem.Interfaces;
using Cysharp.Threading.Tasks;
using Data;
using GoogleSheetData.Scripts.Configuration;
using Plugins.Tick;
using Manager;
using Other;
using UnityEngine;

namespace AttackSystem
{
	public class BaseWeapon : MonoBehaviour, IShootable, ITickable
	{
		public WeaponRecord weaponRecord;

		public FragmentRecord fragmentRecord;

		public GameObject bullet;

		public ParticleSystem castEffect;

		public ParticleSystem impactEffect;

		public GamePlaySessionData gamePlaySessionData;

		protected GameObject currentBullet;

		protected int currentBulletIndex;

		protected Transform LastShotTarget { get; private set; }
		internal float LastShotTime { get; private set; } = float.NegativeInfinity;

		private GameManager tickManager;

		private void Awake()
		{
			gamePlaySessionData = GameDataManager.Instance?.GamePlaySessionData;
		}

		public virtual bool Shot(Transform shotPosition)
		{
			if (gamePlaySessionData?.IsDoubleShot == true)
				CallDelayShot(shotPosition);

			return PlayShot(shotPosition);
		}

		private async void CallDelayShot(Transform shotPosition)
		{
			// The delay keeps running while a weapon is inactive in the pool.
			await UniTask.WaitForSeconds(0.25f);
			if (this && shotPosition)
				PlayShot(shotPosition);
		}

		protected virtual bool PlayShot(Transform shotPosition)
		{
			if (gamePlaySessionData?.isBattle != true || !gamePlaySessionData.IsShootAble ||
				!bullet || !shotPosition || weaponRecord == null || fragmentRecord == null)
				return false;

			Transform target = FindTargets();
			if (!target)
				return false;

			currentBullet = bullet.Spawn();
			Transform projectile = currentBullet.transform;
			projectile.position = shotPosition.position;
			projectile.localScale = Vector3.one * weaponRecord.BulletSize;
			int upgradeDamage = fragmentRecord == null ? 0 :
				fragmentRecord.GetCurrentBaseStat(UserData.GetFragmentLevel(fragmentRecord.Id));
			currentBulletIndex = gamePlaySessionData.SpawnBullets(projectile, target, weaponRecord, upgradeDamage, impactEffect);
			if (currentBulletIndex < 0)
			{
				currentBullet.Despawn();
				currentBullet = null;
				return false;
			}

			LastShotTarget = target;
			LastShotTime = Time.time;
			Vector2 direction = target.position - projectile.position;
			float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
			projectile.rotation = Quaternion.Euler(0f, 0f, angle);
			if (castEffect)
			{
				castEffect.transform.position = shotPosition.position;
				castEffect.Play();
			}
			return true;
		}

		public virtual void OnEnable()
		{
			tickManager = GameManager.Instance;
			tickManager?.AddTick(this);
		}

		public virtual void OnDisable()
		{
			tickManager?.RemoveTick(this);
		}

		public void SetupWeapon(WeaponRecord record, FragmentRecord _fragmentRecord)
		{
			weaponRecord = record;
			fragmentRecord = _fragmentRecord;
		}

		protected virtual Transform FindTargets()
		{
			return null;
		}

		internal Transform AimTarget()
		{
			return gamePlaySessionData?.isBattle == true ? FindAimTarget() : null;
		}

		protected virtual Transform FindAimTarget()
		{
			return FindTargets();
		}

		protected virtual void FindDirection()
		{
		}

		public void Tick()
		{
			InternalUpdate();
		}

		protected virtual void InternalUpdate()
		{
		}
	}
}
