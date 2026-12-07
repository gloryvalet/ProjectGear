using System;
using System.Collections.Generic;
using GameAction;
using GoogleSheetData.Scripts.Configuration;
using Manager;
using Other;
using Plugins.Tick;
using Unity.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

namespace Data
{
	[Serializable]
	public class GamePlaySessionData : IInitializable, IDisposable, ITickable
	{
		public DateTime StartLevelTime;

		public int gamePlayCoin;

		public int gamePlayPower;

		public int gamePlayLevel;

		public int baseHealth;

		public int currentHealth;

		public int currentShield;

		public int gamePlayExperience;

		public int currentPhaseIndex;

		public int currentScore;

		public LevelRecord levelRecord;

		public bool isBattle;

		public bool isDead;

		public BuffStats buffStats;

		public Vector3 startPosition;

		public float gameTimeScale;

		public bool canHandelGear;

		public float isDoubleShotTime;

		public int MaxBullets;

		public int MaxEnemies;

		[FormerlySerializedAs("enemiesCenter")]
		public List<Transform> enemiesCenters;

		public List<EnemyPack> enemyPacks;

		public BulletData[] Bullets;

		public NativeArray<BulletTargetData> BulletTargetData;

		public NativeArray<float2> BulletPositions;

		public NativeArray<float> EnemyCollisionRadiusSqr;

		public NativeArray<int> CollisionResults;

		public NativeArray<float2> EnemyPositions;

		public NativeList<CollisionCommand> CollisionCommands;

		public NativeArray<int> LaserCollisionResults;

		public NativeList<CollisionCommand> LaserCollisionCommands;

		private Stack<int> freeBulletIndices;

		private GameManager tickManager;

		public HashSet<long> hitEnemyIds = new();

		public Transform currentTarget;

		public PhaseRecord phaseRecord;

		private bool isShowRevive;

		private bool isLossTriggered;

		private bool isLose;

		internal bool HasTriggeredLoss => isLossTriggered;

		public bool IsSpeeding => !Mathf.Approximately(gameTimeScale, 1f);

		public float CoreGearDuration
		{
			get
			{
				float duration = 3f - (buffStats?.CoreGearSpeedReduction ?? 0f);
				float adReduction = GameDataManager.Instance.GameData?.AdsBuff?.AdsBuffCoreGearSpeedReduction ?? 0f;
				return duration - duration * adReduction;
			}
		}

		public bool IsShootAble => enemyPacks != null && enemyPacks.Count > 0;

		public bool IsDoubleShot => isDoubleShotTime > 0f;

		public int GetCurrentCoin()
		{
			return gamePlayCoin;
		}

		public void SetCurrentCoin(int coin)
		{
			gamePlayCoin = coin;
			global::GameAction.GameAction.Fire(new UpdateGamePlayCoinSignal());
		}

		public void AddGamePlayCoin(int coin)
		{
			int oldCoin = gamePlayCoin;
			gamePlayCoin += coin;
			global::GameAction.GameAction.Fire(new UpdateGamePlayCoinSignal
			{
				OldCoin = oldCoin,
				NewCoin = gamePlayCoin
			});
		}

		public void StartBattle()
		{
			Initialize();
			isBattle = true;
		}

		public void Initialize()
		{
			if (tickManager)
				return;

			InitializeBulletSlots();
			tickManager = GameManager.Instance;
			tickManager.AddTick(this);
		}

		private void InitializeBulletSlots()
		{
			if (freeBulletIndices != null || MaxBullets <= 0)
				return;

			Bullets = new BulletData[MaxBullets];
			freeBulletIndices = new Stack<int>(MaxBullets);
			for (int index = MaxBullets - 1; index >= 0; index--)
				freeBulletIndices.Push(index);
		}

		public void SetTimeScale()
		{
			Time.timeScale = gameTimeScale;
		}

		public void Dispose()
		{
			if (tickManager)
				tickManager.RemoveTick(this);
			tickManager = null;
			isBattle = false;
			Bullets = null;
			freeBulletIndices = null;
			if (EnemyCollisionRadiusSqr.IsCreated)
				EnemyCollisionRadiusSqr.Dispose();
			gameTimeScale = 1f;
			SetTimeScale();
		}

		internal void SetEnemyCollisionRadius(int index, float radius)
		{
			if (index >= MaxEnemies)
				return;

			if (!EnemyCollisionRadiusSqr.IsCreated)
			{
				EnemyCollisionRadiusSqr = new NativeArray<float>(MaxEnemies, Allocator.Persistent);
				for (int slot = 0; slot < EnemyCollisionRadiusSqr.Length; slot++)
					EnemyCollisionRadiusSqr[slot] = 1f;
			}
			EnemyCollisionRadiusSqr[index] = radius;
		}

		internal float GetEnemyCollisionRadius(int index)
		{
			return EnemyCollisionRadiusSqr.IsCreated && index < EnemyCollisionRadiusSqr.Length
				? EnemyCollisionRadiusSqr[index]
				: 1f;
		}

		public int SpawnBullets(Transform bulletTransform, Transform target, WeaponRecord weaponRecord, int fragmentUpgradeDamage, ParticleSystem impactEffect)
		{
			if (!bulletTransform || !target || weaponRecord == null || MaxBullets <= 0)
				return -1;

			InitializeBulletSlots();
			if (freeBulletIndices.Count == 0)
			{
				Debug.LogWarning("Bullet pool full!");
				return -1;
			}

			int index = freeBulletIndices.Pop();
			Bullets[index] = new BulletData
			{
				Bullet = bulletTransform,
				Target = target,
				PathType = weaponRecord.PathType,
				Speed = weaponRecord.Speed,
				SideSign = UnityEngine.Random.Range(-3, 1),
				StartPosition = bulletTransform.position,
				CollisionPosition = bulletTransform.position,
				EndPosition = target.position + (target.position - bulletTransform.position) * weaponRecord.PenetrationLengthMultiplier,
				ImpactEffect = impactEffect,
				DamageType = weaponRecord.DamageType switch
				{
					"Aoe" => BulletData.AreaDamage,
					"Duration" => BulletData.DurationDamage,
					_ => BulletData.SingleDamage
				},
				Damage = weaponRecord.AttackBase + fragmentUpgradeDamage,
				CanPierce = weaponRecord.CanPierce ? 1 : 0,
				DamageOnPierce = weaponRecord.DamageType == "Aoe" ? 0 : 1,
				Range = weaponRecord.Range,
				Duration = weaponRecord.Duration,
				DamageElement = weaponRecord.DamageElements,
				CriticalRate = weaponRecord.CriticalRate,
				EffectId = weaponRecord.EffectId
			};
			bulletTransform.gameObject.SetActive(true);
			return index;
		}

		public void DespawnBullets(int index)
		{
			if (Bullets == null || index < 0 || index >= Bullets.Length || Bullets[index] == null)
				return;

			var shot = Bullets[index];
			Transform bullet = shot.Bullet;
			shot.Bullet = null;
			if (bullet)
				bullet.gameObject.Despawn();
			Bullets[index] = null;
			freeBulletIndices.Push(index);
		}

		public int GetActiveBulletCount()
		{
			return Bullets == null ? 0 : Bullets.Length - freeBulletIndices.Count;
		}

		public void KillEnemies(Transform enemy)
		{
		}

		public Transform FindNearestEnemy(Vector2 referencePoint)
		{
			if (IsCurrentTargetActive())
				return currentTarget;

			Transform target = null;
			float closestDistance = float.MaxValue;
			if (enemyPacks == null)
				return null;

			foreach (EnemyPack pack in enemyPacks)
			{
				if (pack == null || !pack.enemy || !pack.enemy.activeSelf || !pack.spriteRenderer)
					continue;

				Vector2 position = pack.spriteRenderer.transform.position;
				if (position.y > startPosition.y)
					continue;

				float distance = Vector2.Distance(referencePoint, position);
				if (distance < closestDistance)
				{
					closestDistance = distance;
					target = pack.center;
				}
			}

			return target;
		}

		public Transform FindStrongestEnemy()
		{
			return FindEnemyByHealth(strongest: true);
		}

		public Transform FindWeakestEnemy()
		{
			return FindEnemyByHealth(strongest: false);
		}

		private Transform FindEnemyByHealth(bool strongest)
		{
			if (IsCurrentTargetActive())
				return currentTarget;

			Transform target = null;
			int bestHealth = strongest ? int.MinValue : int.MaxValue;
			if (enemyPacks == null)
				return null;

			foreach (EnemyPack pack in enemyPacks)
			{
				if (pack == null || !pack.enemy || !pack.spriteRenderer ||
					pack.spriteRenderer.transform.position.y > startPosition.y)
					continue;

				int health = pack.currentHealth;
				if (strongest ? health > bestHealth : health < bestHealth)
				{
					bestHealth = health;
					target = pack.center;
				}
			}

			return target;
		}

		public Transform FindRandomEnemy()
		{
			if (IsCurrentTargetActive())
				return currentTarget;

			if (enemyPacks == null)
				return null;

			var candidates = new List<Transform>();
			foreach (EnemyPack pack in enemyPacks)
			{
				if (pack != null && pack.enemy && pack.spriteRenderer &&
					pack.spriteRenderer.transform.position.y < startPosition.y)
					candidates.Add(pack.center);
			}

			return candidates.Count == 0 ? null : candidates[UnityEngine.Random.Range(0, candidates.Count)];
		}

		private bool IsCurrentTargetActive()
		{
			return currentTarget && currentTarget.gameObject.activeInHierarchy;
		}

		public PhaseRecord PhaseRecord()
		{
			if (phaseRecord == null)
			{
				phaseRecord = GameDataManager.Instance.GetPhaseRecord(levelRecord.Phases[currentPhaseIndex]);
			}

			return phaseRecord;
		}

		public bool CanNextPhase(int addValue)
		{
			int nextIndex = currentPhaseIndex + addValue;
			int lastIndex = levelRecord.Phases.Count - 1;
			if (nextIndex > lastIndex)
			{
				return false;
			}

			currentPhaseIndex = Mathf.Clamp(nextIndex, 0, lastIndex);
			return true;
		}

		public void OnLose()
		{
			if (isLossTriggered)
				return;

			// Boss warnings and the wheel also toggle isDead to pause battle.
			isLossTriggered = true;
			isDead = true;
			var gameplay = GamePlayManager.Instance;
			if (!gameplay)
				return;

			if (!isShowRevive)
			{
				isShowRevive = true;
				gameplay.ShowReviveOffer(this);
				return;
			}

			FinishLoss();
		}

		public void FinishLoss()
		{
			if (!isLossTriggered || isLose)
				return;

			isLose = true;
			GamePlayManager.Instance?.ShowLossResult(this);
		}

#if UNITY_EDITOR
		public void FinishGmLoss()
		{
			currentHealth = 0;
			currentShield = 0;
			isLossTriggered = true;
			isDead = true;
			FinishLoss();
		}
#endif

		public void OnRevive()
		{
			if (!isLossTriggered || !isShowRevive || isLose)
				return;

			var gameplay = GamePlayManager.Instance;
			if (!gameplay)
				return;

			float healthBonus = GameDataManager.Instance.GameData?.AdsBuff?.AdsBuffHealth ?? 0f;
			currentHealth = baseHealth + (int)(baseHealth * healthBonus);
			if (gameplay.enemyManager)
				gameplay.enemyManager.MoveFormationForRevive();
			isDead = false;
			isLossTriggered = false;
			gameplay.UpdateUI();
		}

		public void Tick()
		{
			if (isDoubleShotTime > 0f)
				isDoubleShotTime -= Time.deltaTime;
		}
	}
}
