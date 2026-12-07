using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Data;
using Manager;
using Other;
using Plugins.Tick;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace AttackSystem
{
	public class BulletMoveJob : MonoBehaviour, IFixedTickable, ITickable
	{
		[BurstCompile]
		private struct MoveBulletJob : IJobParallelFor
		{
			public NativeArray<BulletTargetData> bulletTargetData;

			public float deltaTime;

			public void Execute(int index)
			{
				BulletTargetData bullet = bulletTargetData[index];
				if (bullet.IsActive == 0)
					return;

				float2 previous = bullet.BulletPosition;
				float2 target = bullet.TargetPosition;
				float dx = target.x - previous.x;
				float dy = target.y - previous.y;
				float remainingSquared = dx * dx + dy * dy;
				bullet.VisualScale = 1f;
				if (remainingSquared <= 1e-6f)
				{
					bullet.BulletPosition = target;
					bulletTargetData[index] = bullet;
					return;
				}

				float remaining = Mathf.Sqrt(remainingSquared);
				float2 direction = new float2 { x = dx / remaining, y = dy / remaining };
				float2 next = new float2
				{
					x = previous.x + direction.x * bullet.Speed * deltaTime,
					y = previous.y + direction.y * bullet.Speed * deltaTime
				};
				bullet.BulletPosition = next;

				float2 start = bullet.StartPosition;
				float launchDx = target.x - start.x;
				float launchDy = target.y - start.y;
				float launchDistance = Mathf.Sqrt(launchDx * launchDx + launchDy * launchDy);
				if (launchDistance > 1e-6f)
				{
					bullet.AccumulatedTime += deltaTime;
					switch (bullet.PathType)
					{
						case 1:
							ApplyLateralArc(ref bullet, direction, previous, launchDistance);
							break;
						case 2:
						case 3:
							ApplyBezier(ref bullet, launchDx, launchDy, launchDistance);
							break;
						case BulletData.StraightLaserPath:
							bullet.BulletPosition = target;
							break;
					}
				}

				bulletTargetData[index] = bullet;
			}

			private static void ApplyLateralArc(ref BulletTargetData bullet, float2 direction,
				float2 previous, float launchDistance)
			{
				float2 next = bullet.BulletPosition;
				float x = next.x - bullet.StartPosition.x;
				float y = next.y - bullet.StartPosition.y;
				float remainingProgress = 1f - Mathf.Min(Mathf.Sqrt(x * x + y * y) / launchDistance, 1f);
				float side = bullet.SideSign < 0 ? -1f : 1f;
				float offset = side * bullet.ArcRadius * (remainingProgress * remainingProgress);
				next.x -= direction.y * offset;
				next.y += direction.x * offset;
				bullet.BulletPosition = next;

				x = next.x - previous.x;
				y = next.y - previous.y;
				float lengthSquared = x * x + y * y;
				bullet.CurrentDirection = lengthSquared > 1e-4f ? Normalize(x, y, lengthSquared) : direction;
			}

			private static void ApplyBezier(ref BulletTargetData bullet, float dx, float dy, float launchDistance)
			{
				float t = Mathf.Clamp01(bullet.Speed * bullet.AccumulatedTime / launchDistance);
				float remaining = 1f - t;
				float side = bullet.SideSign < 0 ? -1f : 1f;
				float2 start = bullet.StartPosition;
				float2 target = bullet.TargetPosition;
				float2 control;
				if (bullet.PathType == 2)
				{
					float2 direction = Normalize(dx, dy, dx * dx + dy * dy);
					control = new float2
					{
						x = (start.x + target.x) * 0.5f - direction.y * side * 2f,
						y = (start.y + target.y) * 0.5f + direction.x * side * 2f
					};
				}
				else
				{
					control = new float2 { x = start.x + 5f * side, y = start.y - 5f };
					float x = (2f * remaining) * (control.x - start.x) + (2f * t) * (target.x - control.x);
					float y = (2f * remaining) * (control.y - start.y) + (2f * t) * (target.y - control.y);
					float lengthSquared = x * x + y * y;
					if (lengthSquared > 1e-8f)
						bullet.CurrentDirection = Normalize(x, y, lengthSquared);
				}

				float startWeight = remaining * remaining;
				float controlWeight = (2f * remaining) * t;
				float targetWeight = t * t;
				bullet.BulletPosition = new float2
				{
					x = target.x * targetWeight + (start.x * startWeight + control.x * controlWeight),
					y = target.y * targetWeight + (start.y * startWeight + control.y * controlWeight)
				};
				float scaleOffset = 2f * t - 1f;
				bullet.VisualScale = 1f + bullet.PeakScale * (1f - scaleOffset * scaleOffset);
			}

			private static float2 Normalize(float x, float y, float lengthSquared)
			{
				float inverseLength = 1f / Mathf.Sqrt(lengthSquared);
				return new float2 { x = x * inverseLength, y = y * inverseLength };
			}
		}

		[BurstCompile]
		public struct LaserDamageJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<BulletTargetData> BulletTargetData;

			[ReadOnly]
			public int BulletCount;

			[ReadOnly]
			public NativeArray<float2> EnemyPositions;

			[ReadOnly]
			public NativeArray<float> EnemyCollisionRadiusSqr;

			public NativeArray<int> LaserCollisionResults;

			public void Execute(int enemyIndex)
			{
				float2 enemyPosition = EnemyPositions[enemyIndex];
				LaserCollisionResults[enemyIndex] = -1;
				if (enemyPosition.x == 0f && enemyPosition.y == 0f)
					return;

				// Compare distance directly with this value.
				float radius = EnemyCollisionRadiusSqr[enemyIndex];
				for (int bulletIndex = 0; bulletIndex < BulletCount; bulletIndex++)
				{
					BulletTargetData bullet = BulletTargetData[bulletIndex];
					if (bullet.IsActive == 0 || bullet.PathType != BulletData.StraightLaserPath)
						continue;

					if (LaserHitsPoint(bullet.StartPosition.x, bullet.StartPosition.y,
						bullet.TargetPosition.x, bullet.TargetPosition.y, enemyPosition.x, enemyPosition.y, radius))
					{
						LaserCollisionResults[enemyIndex] = bulletIndex;
						return;
					}
				}
			}
		}

		[BurstCompile]
		public struct CollisionCheckJob : IJobParallelFor
		{
			public int EnemyCount;

			[ReadOnly]
			public NativeArray<float2> BulletPositions;

			[ReadOnly]
			public NativeArray<float2> PrevBulletPositions;

			[ReadOnly]
			public NativeArray<float2> EnemyPositions;

			[ReadOnly]
			public NativeArray<float> EnemyCollisionRadiusSqr;

			public NativeArray<int> CollisionResults;

			public void Execute(int index)
			{
				float2 previous = PrevBulletPositions[index];
				float2 next = BulletPositions[index];
				bool hasPrevious = previous.x < UnsetBulletPosition;
				CollisionResults[index] = -1;
				if (!hasPrevious && next.x == 0f && next.y == 0f)
					return;

				bool moved = hasPrevious && (previous.x != next.x || previous.y != next.y);
				float dx = next.x - previous.x;
				float dy = next.y - previous.y;
				float lengthSquared = dx * dx + dy * dy;
				float bestTime = float.MaxValue;
				for (int target = 0; target < EnemyCount; target++)
				{
					float2 center = EnemyPositions[target];
					if (center.x == 0f && center.y == 0f)
						continue;

					float radiusSquared = EnemyCollisionRadiusSqr[target];
					if (!moved)
					{
						if (IsInsideCircle(next, center, radiusSquared))
						{
							CollisionResults[index] = target;
							return;
						}
						continue;
					}

					float time = lengthSquared <= 1e-8f
						? (IsInsideCircle(next, center, radiusSquared) ? 1f : float.MaxValue)
						: FindContactTime(previous, center, dx, dy, lengthSquared, radiusSquared);
					if (time < bestTime)
					{
						bestTime = time;
						CollisionResults[index] = target;
					}
				}
			}
		}

		private const float ReachedThreshold = 0.1f;
		private const float UnsetBulletPosition = 1e37f;
		private static readonly float2 InactiveBulletPosition = new float2 { x = float.MaxValue, y = float.MaxValue };
		private JobHandle jobHandle;

		private JobHandle jobCollisionHandle;

		private JobHandle jobLaserHandle;

		private GamePlaySessionData gamePlaySessionData;

		private CollisionCheckJob collisionJob;
		private MoveBulletJob movementJob;
		private LaserDamageJob laserJob;
		private int collisionBulletCount;
		private bool hasStraightLaser;

		private List<int> bulletsToRemove;

		private GameManager tickManager;

		private static bool LaserHitsPoint(float startX, float startY, float endX, float endY,
			float pointX, float pointY, float radius)
		{
			float dx = endX - startX;
			float dy = endY - startY;
			float lengthSquared = LaserProduct(dx, dx) + LaserProduct(dy, dy);
			float offsetX = pointX - startX;
			float offsetY = pointY - startY;
			if (lengthSquared > 1e-8f)
			{
				float projection = Mathf.Clamp01((LaserProduct(offsetX, dx) + LaserProduct(offsetY, dy)) / lengthSquared);
				offsetX = pointX - LaserSum(startX, LaserProduct(dx, projection));
				offsetY = pointY - LaserSum(startY, LaserProduct(dy, projection));
			}

			return Mathf.Sqrt(LaserProduct(offsetX, offsetX) + LaserProduct(offsetY, offsetY)) < radius;
		}

		// Round the products before adding them or projecting the closest point.
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static float LaserProduct(float left, float right) => left * right;

		[MethodImpl(MethodImplOptions.NoInlining)]
		private static float LaserSum(float left, float right) => left + right;

		private void Awake()
		{
			gamePlaySessionData = GameDataManager.Instance.GamePlaySessionData;
			tickManager = GameManager.Instance;
			tickManager.AddTick(this);
		}

		private void OnDestroy()
		{
			jobCollisionHandle.Complete();
			jobLaserHandle.Complete();
			ReleaseBuffer(ref laserJob.LaserCollisionResults);
			ReleaseBuffer(ref movementJob.bulletTargetData);
			ReleaseBuffer(ref collisionJob.BulletPositions);
			ReleaseBuffer(ref collisionJob.PrevBulletPositions);
			ReleaseBuffer(ref collisionJob.EnemyPositions);
			ReleaseBuffer(ref collisionJob.EnemyCollisionRadiusSqr);
			ReleaseBuffer(ref collisionJob.CollisionResults);
			gamePlaySessionData?.Dispose();
			tickManager?.RemoveTick(this);
		}

		private static void EnsureBufferCapacity<T>(ref NativeArray<T> buffer, int count) where T : struct
		{
			if (buffer.IsCreated && buffer.Length >= count)
				return;

			int capacity = buffer.IsCreated ? Mathf.Max(count, buffer.Length * 2) : count;
			ReleaseBuffer(ref buffer);
			buffer = new NativeArray<T>(capacity, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		}

		private static void ReleaseBuffer<T>(ref NativeArray<T> buffer) where T : struct
		{
			if (buffer.IsCreated)
				buffer.Dispose();
		}

		public void Tick()
		{
		}

		public void FixedTick()
		{
			UpdateMove();
			LateUpdateMove();
			UpdateCollision();
			try
			{
				UpdateLaserDamage();
				LateUpdateLaserDamage();
			}
			finally
			{
				jobCollisionHandle.Complete();
			}
			LateUpdateCollision();
		}

		private void UpdateMove()
		{
			var bullets = gamePlaySessionData?.Bullets;
			if (bullets == null)
				return;

			EnsureBufferCapacity(ref collisionJob.PrevBulletPositions, bullets.Length);
			EnsureBufferCapacity(ref movementJob.bulletTargetData, bullets.Length);
			bool hasProjectiles = false;

			for (int index = 0; index < bullets.Length; index++)
			{
				BulletData bullet = bullets[index];
				if (bullet == null)
				{
					collisionJob.PrevBulletPositions[index] = InactiveBulletPosition;
					movementJob.bulletTargetData[index] = default;
					continue;
				}

				Vector2 previous = bullet.CollisionPosition;
				collisionJob.PrevBulletPositions[index] = new float2 { x = previous.x, y = previous.y };
				movementJob.bulletTargetData[index] = new BulletTargetData
				{
					IsActive = 1,
					StartPosition = new float2 { x = bullet.StartPosition.x, y = bullet.StartPosition.y },
					BulletPosition = collisionJob.PrevBulletPositions[index],
					TargetPosition = new float2 { x = bullet.EndPosition.x, y = bullet.EndPosition.y },
					Speed = bullet.Speed,
					DamageType = bullet.DamageType,
					PathType = bullet.PathType,
					SideSign = bullet.SideSign,
					ArcRadius = 0.05f,
					PeakScale = 0.8f,
					AccumulatedTime = bullet.FlightTime,
					CurrentDirection = new float2 { x = bullet.MoveDirection.x, y = bullet.MoveDirection.y }
				};
				hasProjectiles = true;
			}

			if (!hasProjectiles)
				return;

			movementJob.deltaTime = Time.fixedDeltaTime;
			movementJob.Schedule(bullets.Length, 64).Complete();
			for (int index = 0; index < bullets.Length; index++)
			{
				BulletData bullet = bullets[index];
				if (bullet == null)
					continue;

				BulletTargetData step = movementJob.bulletTargetData[index];
				bullet.CollisionPosition = new Vector2(step.BulletPosition.x, step.BulletPosition.y);
				bullet.MoveDirection = new Vector2(step.CurrentDirection.x, step.CurrentDirection.y);
				bullet.VisualScale = step.VisualScale;
				bullet.FlightTime = step.AccumulatedTime;
			}
		}

		private void LateUpdateMove()
		{
			var bullets = gamePlaySessionData?.Bullets;
			if (bullets == null)
				return;

			for (int index = 0; index < bullets.Length; index++)
			{
				BulletData bullet = bullets[index];
				if (bullet == null || !bullet.Bullet)
					continue;

				Vector2 next = bullet.CollisionPosition;
				bullet.Bullet.position = new Vector3(next.x, next.y, bullet.Bullet.position.z);
				if (bullet.PathType == 2)
					bullet.Bullet.localScale = Vector3.one * bullet.VisualScale;
				else if (bullet.PathType == 1 || bullet.PathType == 3)
					bullet.Bullet.localRotation = Quaternion.Euler(0f, 0f,
						Mathf.Atan2(bullet.MoveDirection.y, bullet.MoveDirection.x) * Mathf.Rad2Deg - 90f);

				// Retire an expired single-target shot before resolving collisions.
				if (bullet.DamageType == BulletData.SingleDamage && next.y >= bullet.EndPosition.y)
				{
					gamePlaySessionData.DespawnBullets(index);
					ClearHitsForBullet(index);
				}
				else if (bullet.DamageType == BulletData.AreaDamage &&
					(next - bullet.EndPosition).sqrMagnitude < ReachedThreshold * ReachedThreshold)
				{
					PlayImpactEffect(bullet.ImpactEffect, bullet.Bullet.position);
					GamePlayManager.Instance?.enemyManager?.TakeAoeDamage(bullet, bullet.Bullet.position, (DamageElement)bullet.DamageElement);
					gamePlaySessionData.DespawnBullets(index);
					ClearHitsForBullet(index);
				}
			}
		}

		private static bool IsInsideCircle(float2 point, float2 center, float radiusSquared)
		{
			float x = point.x - center.x;
			float y = point.y - center.y;
			return x * x + y * y <= radiusSquared;
		}

		private static float FindContactTime(float2 previous, float2 center, float dx, float dy,
			float lengthSquared, float radiusSquared)
		{
			float x = previous.x - center.x;
			float y = previous.y - center.y;
			float projection = 2f * (dx * x + dy * y);
			float discriminant = projection * projection -
				4f * lengthSquared * (x * x + y * y - radiusSquared);
			if (discriminant < 0f)
				return float.MaxValue;

			float root = Mathf.Sqrt(discriminant);
			float denominator = 2f * lengthSquared;
			float time = (-projection - root) / denominator;
			if (time < 0f)
				time = (root - projection) / denominator;
			return time >= 0f && time <= 1f ? time : float.MaxValue;
		}

		private void ProcessProjectileHit(int bulletIndex, int targetIndex, EnemyManager enemyManager)
		{
			var centers = gamePlaySessionData.enemiesCenters;
			if (targetIndex < 0 || targetIndex >= centers.Count)
				return;

			Transform target = centers[targetIndex];
			var bullet = gamePlaySessionData.Bullets?[bulletIndex];
			if (bullet == null || !bullet.Bullet || HasHit(bulletIndex, targetIndex) || !IsCollisionTargetActive(target))
				return;

			AddHit(bulletIndex, targetIndex);
			if (bullet.CanPierce != 0 && bullet.DamageOnPierce == 0)
				return;

			var element = (DamageElement)bullet.DamageElement;
			Vector3 position = bullet.Bullet.position;
			if (bullet.CanPierce == 0)
			{
				PlayImpactEffect(bullet.ImpactEffect, position);
				gamePlaySessionData.DespawnBullets(bulletIndex);
				ClearHitsForBullet(bulletIndex);
			}

			int criticalRate = bullet.CriticalRate + (gamePlaySessionData.buffStats?.CriticalRateBuff ?? 0);
			// Contact rolls once before damage dispatch. Area damage then rolls for each target.
			int damage = bullet.Damage.DamageByCriticalRate(criticalRate, out bool isCritical);
			if (bullet.DamageType == BulletData.AreaDamage)
			{
				enemyManager.TakeAoeDamage(bullet, position, element);
				return;
			}

			float adDamage = GameDataManager.Instance.GameData?.AdsBuff?.AdsBuffDamage ?? 0f;
			damage += (int)(damage * adDamage);
			if (bullet.DamageType == BulletData.DurationDamage)
			{
				enemyManager.TakeDurationDamage(target, damage, bullet.Duration, isCritical);
			}
			else
			{
				enemyManager.DealDamage(target, damage, element, isCritical);
			}
		}

		private void UpdateCollision()
		{
			collisionBulletCount = 0;
			hasStraightLaser = false;
			var centers = gamePlaySessionData?.enemiesCenters;
			var bullets = gamePlaySessionData?.Bullets;
			if (centers == null || centers.Count == 0 || bullets == null)
				return;

			EnsureBufferCapacity(ref collisionJob.BulletPositions, bullets.Length);
			EnsureBufferCapacity(ref collisionJob.CollisionResults, bullets.Length);
			bool hasProjectiles = false;
			for (int index = 0; index < bullets.Length; index++)
			{
				BulletData bullet = bullets[index];
				hasStraightLaser |= bullet?.PathType == BulletData.StraightLaserPath;
				if (bullet == null || !bullet.Bullet)
				{
					collisionJob.BulletPositions[index] = default;
					collisionJob.PrevBulletPositions[index] = InactiveBulletPosition;
					continue;
				}

				Vector3 next = bullet.Bullet.position;
				collisionJob.BulletPositions[index] = new float2 { x = next.x, y = next.y };
				hasProjectiles = true;
			}
			if (!hasProjectiles && !hasStraightLaser)
				return;

			collisionJob.EnemyCount = centers.Count;
			EnsureBufferCapacity(ref collisionJob.EnemyPositions, collisionJob.EnemyCount);
			EnsureBufferCapacity(ref collisionJob.EnemyCollisionRadiusSqr, collisionJob.EnemyCount);
			// Keep retired center positions in the snapshot. Commands check the root's activity.
			for (int target = 0; target < collisionJob.EnemyCount; target++)
			{
				Vector2 center = centers[target] ? (Vector2)centers[target].position : Vector2.zero;
				collisionJob.EnemyPositions[target] = new float2 { x = center.x, y = center.y };
				collisionJob.EnemyCollisionRadiusSqr[target] = gamePlaySessionData.GetEnemyCollisionRadius(target);
			}

			collisionBulletCount = bullets.Length;
			jobCollisionHandle = collisionJob.Schedule(collisionBulletCount, 64);
		}

		private void UpdateLaserDamage()
		{
			if (!hasStraightLaser)
				return;

			var bullets = gamePlaySessionData.Bullets;
			// LateUpdateMove can retire or spawn bullets. Snapshot the live slots after that pass.
			var laserBullets = movementJob.bulletTargetData;
			for (int index = 0; index < bullets.Length; index++)
			{
				BulletData bullet = bullets[index];
				laserBullets[index] = bullet?.PathType == BulletData.StraightLaserPath
					? new BulletTargetData
					{
						IsActive = 1,
						PathType = BulletData.StraightLaserPath,
						StartPosition = new float2 { x = bullet.StartPosition.x, y = bullet.StartPosition.y },
						TargetPosition = new float2 { x = bullet.EndPosition.x, y = bullet.EndPosition.y }
					}
					: default;
			}

			EnsureBufferCapacity(ref laserJob.LaserCollisionResults, collisionJob.EnemyCount);
			laserJob.BulletTargetData = laserBullets;
			laserJob.BulletCount = bullets.Length;
			laserJob.EnemyPositions = collisionJob.EnemyPositions;
			laserJob.EnemyCollisionRadiusSqr = collisionJob.EnemyCollisionRadiusSqr;
			jobLaserHandle = laserJob.Schedule(collisionJob.EnemyCount, 32);
		}

		private void LateUpdateCollision()
		{
			var gameplay = GamePlayManager.Instance;
			if (!gameplay || !gameplay.enemyManager)
				return;

			for (int index = 0; index < collisionBulletCount; index++)
			{
				int hitIndex = collisionJob.CollisionResults[index];
				if (hitIndex >= 0)
					ProcessProjectileHit(index, hitIndex, gameplay.enemyManager);
			}
		}

		private void LateUpdateLaserDamage()
		{
			if (!hasStraightLaser)
				return;

			jobLaserHandle.Complete();
			ProcessLaserCommands();
		}

		private static bool IsCollisionTargetActive(Transform target)
		{
			Transform root = target ? target.parent?.parent : null;
			return root && root.gameObject.activeSelf;
		}

		private void ProcessLaserCommands()
		{
			var session = gamePlaySessionData;
			var gameplay = GamePlayManager.Instance;
			if (session?.Bullets == null || !gameplay || !gameplay.enemyManager)
				return;

			float adDamage = GameDataManager.Instance.GameData?.AdsBuff?.AdsBuffDamage ?? 0f;
			for (int targetIndex = 0; targetIndex < collisionJob.EnemyCount && targetIndex < session.enemiesCenters.Count; targetIndex++)
			{
				int bulletIndex = laserJob.LaserCollisionResults[targetIndex];
				if (bulletIndex < 0)
					continue;

				BulletData bullet = session.Bullets[bulletIndex];
				Transform target = session.enemiesCenters[targetIndex];
				if (bullet == null || !bullet.Bullet || !IsCollisionTargetActive(target))
					continue;

				int criticalRate = bullet.CriticalRate + (session.buffStats?.CriticalRateBuff ?? 0);
				int damage = bullet.Damage.DamageByCriticalRate(criticalRate, out bool isCritical);
				damage += (int)(damage * adDamage);
				var element = (DamageElement)bullet.DamageElement;
				if (bullet.DamageType == BulletData.AreaDamage)
					gameplay.enemyManager.TakeAoeDamage(bullet, bullet.Bullet.position, element);
				else if (bullet.DamageType == BulletData.DurationDamage)
					gameplay.enemyManager.TakeDurationDamage(target, damage, bullet.Duration, isCritical);
				else
					gameplay.enemyManager.DealDamage(target, damage, element, isCritical);
			}
		}

		private static long MakeKey(int bulletId, int enemyId)
		{
			return ((long)bulletId << 32) | (uint)enemyId;
		}

		private void PlayImpactEffect(ParticleSystem impactEffect, Vector2 position)
		{
			if (!impactEffect)
				return;

			GameObject instance = impactEffect.gameObject.Spawn();
			instance.transform.position = position;
			instance.SetActive(true);
			instance.GetComponent<ParticleSystem>().Play();

			instance.Despawn(2f);
		}

		private void AddHit(int bulletId, int enemyId)
		{
			gamePlaySessionData.hitEnemyIds.Add(MakeKey(bulletId, enemyId));
		}

		private bool HasHit(int bulletId, int enemyId)
		{
			return gamePlaySessionData.hitEnemyIds.Contains(MakeKey(bulletId, enemyId));
		}

		public void ClearHitsForBullet(int bulletId)
		{
			gamePlaySessionData.hitEnemyIds.RemoveWhere(key => (int)(key >> 32) == bulletId);
		}

		public void ClearAll()
		{
			gamePlaySessionData.hitEnemyIds.Clear();
		}
	}
}
