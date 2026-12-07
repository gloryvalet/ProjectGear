using System;
using System.Collections.Generic;
using AttackSystem.BulletEffect;
using AttackSystem.EnemyAttack;
using AttackSystem.EnemyAttack.Common;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Data;
using GoogleSheetData.Scripts.Configuration;
using Other;
using Plugins.Tick;
using TMPro;
using UnityEngine;

namespace Manager
{
	public class EnemyManager : MonoBehaviour, ITickable
	{
		public Transform enemyHolder;

		public float moveDuration = 2f;

		private float movementProgress;

		public float moveDistance = 0.85f;

		public TextMeshProUGUI tmpHealthPrefab;

		public Transform tmpFreezeHolder;

		public Transform tmpHolder;

		private GamePlaySessionData gamePlaySessionData;

		private GameData gameData;

		public Transform dealDamagePosition;

		public Transform startPosition;

		public Action<EnemyPack> onEnemyDeadAction;

		public Action onMoveDownAction;

		public TextMeshProUGUI tmpImmune;

		public List<EnemyAsset> randomEnemyIcon;

		public List<EnemyAsset> randomBossIcon;

		public List<EnemyAsset> randomEliteIcon;

		public GamePlayUIView gamePlayUIView;

		[SerializeField]
		private LayerMask clickableLayers;

		[SerializeField]
		private Camera cam;


		public GridManager gridManager;



		private int normalIndex;

		private int eliteIndex;

		private int bossIndex;

		private bool callNextPhase;
		private int phaseGeneration;

		private float duration;

		private const float DamageTickInterval = 0.25f;
		private readonly List<DurationEnemy> listDurationEnemyDamage = new List<DurationEnemy>(256);
		private GameManager gameTickManager;
		private FreezeEffect freezeEffect;
		private EnemyMissingFeedback missingFeedback;

		private void Awake()
		{
			BindGameData(GameDataManager.Instance);
			missingFeedback = new EnemyMissingFeedback(transform);
		}

		private void BindGameData(GameDataManager manager)
		{
			gamePlaySessionData = manager.GamePlaySessionData;
			gameData = manager.GameData;
			if (gamePlaySessionData != null && startPosition)
				gamePlaySessionData.startPosition = startPosition.position;
		}

		private void Start()
		{
			gameTickManager = GameManager.Instance;
			gameTickManager.AddTick(this);
		}

		private void OnDestroy()
		{
			missingFeedback?.Dispose();
			gameTickManager?.RemoveTick(this);
		}

		public void Tick()
		{
			UpdateEnemyMovement();
			UpdateCallPerSecond();
			UpdateSetTargetEnemy();
		}

		private void UpdateSetTargetEnemy()
		{
			if (gamePlaySessionData == null || !gamePlaySessionData.isBattle || gamePlaySessionData.isDead ||
				!cam || Input.touchCount == 0)
				return;

			Touch touch = Input.GetTouch(0);
#if UNITY_EDITOR
			if (GmPanel.BlocksTouch(touch.position))
				return;
#endif
			if (touch.phase == TouchPhase.Began)
				CheckClick(cam.ScreenToWorldPoint(touch.position));
		}

		private void CheckClick(Vector2 worldPos)
		{
			Collider2D hit = Physics2D.OverlapPoint(worldPos, clickableLayers);
			gamePlaySessionData.currentTarget = hit ? hit.transform : null;
		}

		private void UpdateEnemyMovement()
		{
			var session = gamePlaySessionData;
			if (session == null || !session.isBattle || session.isDead)
				return;

			float deltaTime = Time.deltaTime;
			float stepDuration = Mathf.Max(0.01f, moveDuration + (session.buffStats?.EnemyMoveDebuff ?? 0f));
			float stepProgress = deltaTime / stepDuration;
			float advance = moveDistance * stepProgress;
			List<EnemyPack> enemies = session.enemyPacks;
			bool occupancyChanged = false;

			foreach (EnemyPack enemy in enemies)
			{
				if (freezeEffect?.IsFrozen(enemy) == true)
					continue;

				occupancyChanged |= AdvanceEnemy(enemy, advance + enemy.TakeSpeedAdvance(deltaTime));
			}

			if (occupancyChanged)
				RefreshEnemyOccupancy();

			var gameplay = GamePlayManager.Instance;
			if (gameplay && dealDamagePosition)
			{
				// TakeDamage can remove the crossed enemy and change the battle state.
				for (int index = enemies.Count - 1; index >= 0 && !session.isDead; index--)
				{
					if (index < enemies.Count && enemies[index].enemy.transform.position.y < dealDamagePosition.position.y)
						gameplay.TakeDamage(enemies[index]);
				}
			}

			// Move-based skills retain their original interval while position advances every frame.
			movementProgress += stepProgress;
			while (movementProgress >= 1f && session.isBattle && !session.isDead)
			{
				movementProgress -= 1f;
				onMoveDownAction?.Invoke();
			}
		}

		public void MoveFormationForRevive()
		{
			foreach (EnemyPack enemy in gamePlaySessionData.enemyPacks)
			{
				if (freezeEffect?.IsFrozen(enemy) != true)
					AdvanceEnemy(enemy, -15f);
			}

			RefreshEnemyOccupancy();
			if (!callNextPhase && gamePlaySessionData.enemyPacks.Count == 0)
				AdvanceClearedPhase(GamePlayManager.Instance).Forget();
		}

		private bool AdvanceEnemy(EnemyPack enemy, float distance)
		{
			Transform root = enemy.enemy.transform;
			root.position += Vector3.down * distance;
			enemy.AnimateWalk(distance);

			Transform label = enemy.tmpHealth.transform;
			label.position = enemy.spriteRenderer.transform.position + enemy.healthOffset;

			int row = gridManager.GetRowAtPosition(root.position, enemy.gridPosition);
			if (row == enemy.gridPosition.x)
				return false;

			enemy.gridPosition = new Vector2Int(row, enemy.gridPosition.y);
			return true;
		}

		private void RefreshEnemyOccupancy()
		{
			gridManager.ResetAllGrid();
			foreach (EnemyPack enemy in gamePlaySessionData.enemyPacks)
				gridManager.FillEnemy(enemy.gridPosition, enemy.record.Size);
		}

		private void ResetPhase()
		{
			movementProgress = 0f;
			gridManager.Reset();
			enemyHolder.localPosition = Vector3.zero;
			ClearPhaseTargets();
			foreach (EnemyPack pack in gamePlaySessionData.enemyPacks)
			{
				RecycleEnemyResources(pack, keepDefeatedRoot: false);
			}

			gamePlaySessionData.enemyPacks.Clear();
			gamePlaySessionData.hitEnemyIds.Clear();
			normalIndex = eliteIndex = bossIndex = 0;
		}

		internal void ClearPhaseTargets()
		{
			foreach (Transform center in gamePlaySessionData.enemiesCenters)
			{
				// Defeated centers stay under their original icon until the phase changes.
				Transform root = center ? center.parent?.parent : null;
				if (root && !root.gameObject.activeSelf)
					center.gameObject.Despawn();
			}

			gamePlaySessionData.enemiesCenters.Clear();
		}

		public void InitEnemy()
		{
			InitEnemy(GameDataManager.Instance.GamePlaySessionData.PhaseRecord());
		}

		public void InitEnemy(PhaseRecord phaseRecord)
		{
			LoadPhaseEnemies(phaseRecord).Forget();
		}

		private async UniTask LoadPhaseEnemies(PhaseRecord phaseRecord)
		{
			GameDataManager dataManager = GameDataManager.Instance;
			var session = dataManager.GamePlaySessionData;
			if (!ReferenceEquals(gamePlaySessionData, session))
				BindGameData(dataManager);
			int generation = ++phaseGeneration;
			session.enemiesCenters ??= new List<Transform>();
			session.enemyPacks ??= new List<EnemyPack>();
			ResetPhase();
			bool warnedAboutBoss = false;
			foreach (EnemyCount group in phaseRecord.Enemys)
			{
				EnemyRecord record = dataManager.GetEnemyRecord(group.Id);
				GameObject prefab = await AddressableHelper.LoadAsset<GameObject>(record.PrefabPath);
				if (!IsCurrentPhase(session, generation))
					return;
				if (!prefab)
					continue;

				if (record.Size == 3 && !warnedAboutBoss)
				{
					warnedAboutBoss = true;
					GamePlayManager.Instance?.introLevel?.CheckToInitBossWarning();
				}

				for (int index = 0; index < group.Amount && GetPosBySizeTest(record.Size, out Vector2Int position, phaseRecord); index++)
				{
					// The ordinary spawn loop starts writing radii at slot zero for each enemy group.
					SpawnEnemy(record, prefab, position, index);
				}
			}

			if (IsCurrentPhase(session, generation))
			{
				callNextPhase = false;
#if UNITY_EDITOR
				gmReadyPhaseGeneration = generation;
#endif
			}
		}

		private bool IsCurrentPhase(GamePlaySessionData session, int generation)
		{
			return this && generation == phaseGeneration && ReferenceEquals(gamePlaySessionData, session);
		}

#if UNITY_EDITOR
		private int gmReadyPhaseGeneration = -1;
		private int gmWaveRevision;

		public bool IsGmWaveReady => gmReadyPhaseGeneration == phaseGeneration;

		internal void InvalidateGmWaveCallbacks()
		{
			gmWaveRevision++;
			gamePlaySessionData.currentTarget = null;
		}

		internal void ClearGmBattle()
		{
			InvalidateGmWaveCallbacks();
			phaseGeneration++;
			callNextPhase = true;
			ResetPhase();
		}

		public async UniTask<int> SpawnGmEnemies(EnemyRecord record, int count)
		{
			if (!IsGmWaveReady || !gamePlaySessionData.isBattle || gamePlaySessionData.isDead || record == null)
				return 0;

			var session = gamePlaySessionData;
			int generation = phaseGeneration;
			GameObject prefab = await AddressableHelper.LoadAsset<GameObject>(record.PrefabPath);
			if (!IsCurrentPhase(session, generation) || !prefab || !session.isBattle || session.isDead)
				return 0;

			var ignoredColumns = new List<int>();
			int spawned = 0;
			while (spawned < count && session.enemiesCenters.Count < session.MaxEnemies)
			{
				PointPack cell = gridManager.FindFirstEmptyCell(record, ignoredColumns);
				if (cell == null)
					break;

				// The search reserves the cells. The ordinary spawn path reserves them again when positioning.
				gridManager.RemovePointPack(cell, record.Size);
				SpawnEnemy(record, prefab, cell.pos);
				spawned++;
			}
			return spawned;
		}
#endif

		private void SpawnEnemy(EnemyRecord record, GameObject prefab, Vector2Int position, int? groupIndex = null,
			int? summonedSortingOrder = null, Vector3? summonedPosition = null)
		{
			GameObject enemy = prefab.Spawn(parent: enemyHolder);
			var labelTemplate = (Component)tmpHealthPrefab;
			GameObject healthObject = labelTemplate.gameObject.Spawn(parent: labelTemplate.transform.parent);
			var health = healthObject.GetComponent<TextMeshProUGUI>();
			health.text = record.MaxHp.ToString();
			healthObject.transform.position = enemy.transform.position;
			healthObject.transform.localScale = Vector3.one;

			SpriteRenderer sprite = enemy.transform.Find("icon").GetComponent<SpriteRenderer>();
			Transform center = enemy.transform.Find("center");
			Transform prefabVisual = prefab.transform.Find("icon");
			sprite.transform.localPosition = prefabVisual.localPosition;
			sprite.transform.localRotation = prefabVisual.localRotation;
			sprite.flipX = prefab.GetComponentInChildren<SpriteRenderer>().flipX;
			center.localPosition = prefab.transform.Find("center").localPosition;
			sprite.sortingOrder = summonedSortingOrder ?? position.x * (gridManager.rows - position.y) + position.x;
			EnemyAsset asset = GetSpriteBySize(record.Size);
			Sprite zombieSprite = ZombieBattleArt.Enemy(record, asset.sprite);
			sprite.sprite = zombieSprite ? zombieSprite : asset.sprite;
			int collisionIndex = gamePlaySessionData.enemiesCenters.Count;
			var pack = new EnemyPack
			{
				record = record,
				enemy = enemy,
				center = center,
				currentHealth = record.MaxHp,
				tmpHealth = health,
				spriteRenderer = sprite,
				stacks = zombieSprite ? new List<GameObject>() : AddStack(record.Stack, sprite, 0.15f, center),
				hasZombieArt = zombieSprite != null,
				healthPerStack = (float)record.MaxHp / record.Stack,
				asset = asset
			};
			pack.InitializeWalk(zombieSprite, collisionIndex);
			pack.InitializeHealthBar();
			gamePlaySessionData.enemiesCenters.Add(center);
			gamePlaySessionData.SetEnemyCollisionRadius(groupIndex ?? collisionIndex, record.BodyRange);
			gamePlaySessionData.enemyPacks.Add(pack);
			if (summonedPosition.HasValue)
				PositionEnemy(pack, position, summonedPosition.Value, 0f);
			else
				FillBySize(pack, position);

			if (!string.IsNullOrEmpty(record.SkillId))
				InitEnemySkill(pack, record.SkillId);
		}

		internal void SpawnFortressChildren(EnemyPack parent, string childEnemyId, GameObject spawnEffect)
		{
			LoadSummonedEnemies(parent, childEnemyId, null, spawnEffect).Forget();
		}

		internal void SpawnSplitterChildren(EnemyPack parent, string childEnemyId, int count)
		{
			LoadSummonedEnemies(parent, childEnemyId, count, null).Forget();
		}

		private async UniTask LoadSummonedEnemies(EnemyPack parent, string childEnemyId, int? count, GameObject spawnEffect)
		{
			var record = GameDataManager.Instance.GetEnemyRecord(childEnemyId);
			if (record.Id != childEnemyId)
				return;

			var session = gamePlaySessionData;
			int generation = phaseGeneration;
			Vector2Int position = parent.gridPosition;
			GameObject prefab = await AddressableHelper.LoadAsset<GameObject>(record.PrefabPath);
			if (!IsCurrentPhase(session, generation) || !prefab)
				return;

			float defenseY = dealDamagePosition ? dealDamagePosition.position.y : float.NegativeInfinity;
			var cells = count.HasValue
				? gridManager.FindNearEmptyCells(position, count.Value, defenseY)
				: gridManager.FindFrontEmptyCells(position, defenseY);
			int sortingOrder = gridManager.rows * gridManager.columns;
			foreach (Vector2Int cell in cells)
			{
				if (!gridManager.TryGetCellPosition(cell, out Vector3 worldPosition))
					continue;

				gridManager.FillEnemy(cell, record.Size);
				sortingOrder -= 10;
				if (spawnEffect)
					PlayDetachedSkillEffect(spawnEffect, worldPosition);
				else if (count.HasValue)
					missingFeedback.SplitLanding(worldPosition);
				SpawnEnemy(record, prefab, cell, summonedSortingOrder: sortingOrder, summonedPosition: worldPosition);
			}
		}

		public EnemyAsset GetSpriteBySize(int size)
		{
			List<EnemyAsset> assets = size switch
			{
				2 => randomEliteIcon,
				3 => randomBossIcon,
				_ => randomEnemyIcon
			};
			return assets[UnityEngine.Random.Range(0, assets.Count)];
		}

		public void InitEnemySkill(EnemyPack enemyPack, string skillID)
		{
			LoadEnemySkill(enemyPack, skillID).Forget();
		}

		internal void GrantEnemySkill(EnemyPack enemyPack, string skillID)
		{
			LoadEnemySkill(enemyPack, skillID, allowMultiple: true).Forget();
		}

		private async UniTask LoadEnemySkill(EnemyPack enemyPack, string skillID, bool allowMultiple = false)
		{
			if (enemyPack == null || (!allowMultiple && enemyPack.skill) || string.IsNullOrEmpty(skillID))
				return;

			var session = gamePlaySessionData;
			var prefab = await AddressableHelper.LoadComponent<BaseEnemySkill>(skillID);
			if (!this || !prefab || session == null || !ReferenceEquals(gamePlaySessionData, session) ||
				!enemyPack.enemy || !enemyPack.enemy.activeInHierarchy || enemyPack.currentHealth <= 0 ||
				(!allowMultiple && enemyPack.skill) || session.enemyPacks?.Contains(enemyPack) != true)
				return;

			var skill = Instantiate(prefab);
			Sprite badge = ZombieBattleArt.Skill(skillID);
			if (badge && skill.icon && skill.icon.TryGetComponent(out SpriteRenderer skillIcon))
				skillIcon.sprite = badge;
			if (!enemyPack.skill)
				enemyPack.skill = skill;
			skill.InitSkill(enemyPack);
		}

		internal void PlayDetachedSkillEffect(GameObject prefab, Vector3 position)
		{
			var effect = prefab.Spawn();
			effect.transform.position = position;
			effect.SetActive(true);
			effect.Despawn(2f);
		}

		internal void PlayShieldBreak(Vector3 position, int size)
		{
			missingFeedback.ShieldBreak(position, size);
		}

		private bool GetPosBySize(int size, out Vector2Int point)
		{
			return GetPosBySizeTest(size, out point, gamePlaySessionData.PhaseRecord());
		}

		private bool GetPosBySizeTest(int size, out Vector2Int point, PhaseRecord phaseRecord)
		{
			switch (size)
			{
				case 1:
					return TryTakeSpawnPosition(phaseRecord.NormalEnemyPos, ref normalIndex, out point);
				case 2:
					return TryTakeSpawnPosition(phaseRecord.EliteEnemyPos, ref eliteIndex, out point);
				case 3:
					return TryTakeSpawnPosition(phaseRecord.BossEnemyPos, ref bossIndex, out point);
				default:
					point = Vector2Int.zero;
					return false;
			}
		}

		private static bool TryTakeSpawnPosition(List<Vector2Int> positions, ref int index, out Vector2Int point)
		{
			if (index >= positions.Count)
			{
				point = Vector2Int.zero;
				return false;
			}

			point = positions[index];
			index++;
			return true;
		}

		private void FillBySize(EnemyPack enemyPack, Vector2Int pos)
		{
			PointPack cell = gridManager.GetPointPack(pos);
			if (cell == null || !gridManager.CheckPointAvailable(cell, enemyPack.record.Size))
			{
				return;
			}

			PositionEnemy(enemyPack, cell.pos, cell.point.transform.position, FindYOffset(enemyPack.record.Size));
			cell.isFill = true;
		}

		private static void PositionEnemy(EnemyPack enemyPack, Vector2Int cell, Vector3 origin, float sizeOffset)
		{
			enemyPack.enemy.transform.position = origin;

			Vector3 labelPosition = origin + new Vector3(0f, sizeOffset + enemyPack.record.Stack * 0.15f, 0f);
			if (enemyPack.hasZombieArt)
				labelPosition.y = enemyPack.spriteRenderer.bounds.max.y + 0.24f;
			Transform healthLabel = ((Component)enemyPack.tmpHealth).transform;
			healthLabel.position = labelPosition;
			enemyPack.healthOffset = healthLabel.position - enemyPack.spriteRenderer.transform.position;
			enemyPack.gridPosition = cell;
		}

		public List<GameObject> AddStack(int stack, SpriteRenderer sprite, float offsetY, Transform center)
		{
			var layers = new List<GameObject>();
			for (int index = 0; index < stack; index++)
			{
				GameObject layer = sprite.gameObject.Spawn(parent: sprite.transform.parent);
				SpriteRenderer layerRenderer = layer.GetComponent<SpriteRenderer>();
				layerRenderer.sprite = sprite.sprite;
				layer.transform.localPosition = Vector3.up * (index * offsetY);
				layerRenderer.sortingOrder = sprite.sortingOrder - stack + index;
				layerRenderer.sortingLayerName = "Stack";
				layers.Add(layer);
			}

			center.SetParent(sprite.transform);
			sprite.transform.localPosition = Vector3.up * (stack * offsetY);
			return layers;
		}

		private float FindYOffset(int size)
		{
			return size switch
			{
				1 => -0.31f,
				2 => 0.60f,
				3 => 0.99f,
				_ => 0f
			};
		}

		public void DealDamage(Transform enemyCenter, int damage, DamageElement damageElement, bool isCrit = false)
		{
			EnemyPack pack = gamePlaySessionData.enemyPacks.Find(candidate => candidate.center == enemyCenter);
			if (pack == null)
			{
				return;
			}

			float elementBuff = gamePlaySessionData.buffStats?.GetElementBuff(damageElement) ?? 0f;
			int adjustedDamage = damage + (int)(damage * elementBuff);
			pack.TakeDamage(adjustedDamage, OnEnemyDead, damageElement, SpawnImmune,
				(amount, position) => gamePlayUIView?.ShowDamage(amount, position, isCrit));
		}

		private void DealEffect(string effectId, Vector2 position)
		{
			BulletEffectRecord record = GameDataManager.Instance.GetBulletEffectRecord(effectId);
			FindEffect(record.EffectType)?.ApplyEffect(FindEnemyByRange(position, record.Range), record, position);
		}

		private List<EnemyPack> FindEnemyByRange(Vector2 position, float range)
		{
			var matches = new List<EnemyPack>();
			List<EnemyPack> packs = gamePlaySessionData.enemyPacks;
			for (int index = packs.Count - 1; index >= 0; index--)
			{
				EnemyPack pack = packs[index];
				if (IsEnemyInRange(pack, position, range))
				{
					matches.Add(pack);
				}
			}

			return matches;
		}

		private static bool IsEnemyInRange(EnemyPack pack, Vector2 position, float range)
		{
			return pack?.center != null && Vector2.Distance(pack.center.position, position) <= range;
		}

		internal bool IsActiveEnemy(EnemyPack pack)
		{
			return pack?.center && pack.enemy && pack.enemy.activeInHierarchy &&
				gamePlaySessionData?.enemyPacks?.Contains(pack) == true;
		}

		private BaseEffect FindEffect(string effectType)
		{
			return effectType switch
			{
				"Burn" => new BurnEffect(),
				"Freeze" => freezeEffect ??= new FreezeEffect(this),
				"Lightning" => new LightningEffect(this),
				_ => null
			};
		}

		private void SpawnImmune(Vector2 obj)
		{
			if (!tmpImmune)
				return;

			var label = tmpImmune.Spawn(Vector3.zero, Quaternion.identity, tmpImmune.transform.parent);
			label.transform.position = obj;
			label.transform.localScale = Vector3.zero;
			DOTween.To(() => label.alpha, alpha => label.alpha = alpha, 1f, 0f)
				.SetLink(label.gameObject);
			label.gameObject.SetActive(true);

			label.transform.DOScale(1f, 0.15f).SetEase(Ease.OutBack).SetLink(label.gameObject)
				.OnComplete(() =>
				{
					DOTween.To(() => label.alpha, alpha => label.alpha = alpha, 0f, 0.35f)
						.SetDelay(0.5f).SetLink(label.gameObject);
				});
			label.Despawn(2f);
		}

		private void OnEnemyDead(EnemyPack enemyPack)
		{
			enemyPack.enemy.SetActive(false);
			enemyPack.enemy.transform.SetParent(null);
			if (enemyPack.asset.deadEffect != null)
			{
				GameObject deathEffect = enemyPack.asset.deadEffect.Spawn();
				deathEffect.transform.position = enemyPack.center.position;
				deathEffect.SetActive(true);
				deathEffect.Despawn(2f);
			}

			gamePlaySessionData.enemyPacks.Remove(enemyPack);
			GameData data = gameData ?? GameDataManager.Instance.GameData;
			if (data != null)
			{
				data.EnemyKilled++;
			}

			var gameplay = GamePlayManager.Instance;
			gameplay?.ClaimKillReward(enemyPack.record, enemyPack.center.position);
			RefreshEnemyOccupancy();
			onEnemyDeadAction?.Invoke(enemyPack);
			RecycleEnemyResources(enemyPack, keepDefeatedRoot: true);
			if (Application.isPlaying)
			{
				AdvanceClearedPhase(gameplay).Forget();
			}
		}

		private async UniTask AdvanceClearedPhase(GamePlayManager gameplay)
		{
			var session = gamePlaySessionData;
			int generation = phaseGeneration;
#if UNITY_EDITOR
			int gmRevision = gmWaveRevision;
#endif
			await UniTask.WaitForSeconds(2f);

#if UNITY_EDITOR
			if (gmRevision != gmWaveRevision)
				return;
#endif

			// An enemy reaching the defense line can both clear the wave and trigger a loss.
			if (!IsCurrentPhase(session, generation) || !gameplay || callNextPhase ||
				session.HasTriggeredLoss || session.enemyPacks.Count != 0)
				return;

			callNextPhase = true;
			gameplay.NextPhase();
		}

		private void RecycleEnemyResources(EnemyPack enemyPack, bool keepDefeatedRoot)
		{
			freezeEffect?.Release(enemyPack);
			foreach (var skill in enemyPack.enemy.GetComponentsInChildren<BaseEnemySkill>(true))
			{
				if (skill.gameObject.activeSelf)
					skill.DestroySkill();
			}
			enemyPack.StopHitEffect();
			if (keepDefeatedRoot)
				enemyPack.enemy.transform.SetParent(null);
			else
			{
				enemyPack.center.SetParent(enemyPack.enemy.transform, false);
				enemyPack.enemy.Despawn();
			}
			((Component)enemyPack.tmpHealth).gameObject.Despawn();
			foreach (GameObject layer in enemyPack.stacks)
			{
				layer.Despawn();
			}
		}

		public void TakeAoeDamage(BulletData bulletData, Vector2 position, DamageElement damageElement)
		{
			List<EnemyPack> packs = gamePlaySessionData.enemyPacks;
			for (int index = packs.Count - 1; index >= 0; index--)
			{
				// A death skill can remove additional enemies during the scan.
				if (index >= packs.Count || !IsEnemyInRange(packs[index], position, bulletData.Range))
					continue;

				int criticalRate = bulletData.CriticalRate + (gamePlaySessionData.buffStats?.CriticalRateBuff ?? 0);
				int damage = bulletData.Damage.DamageByCriticalRate(criticalRate, out bool isCritical);
				DealDamage(packs[index].center, damage, damageElement, isCritical);
			}

			if (!string.IsNullOrEmpty(bulletData.EffectId))
			{
				DealEffect(bulletData.EffectId, position);
			}
		}

		public void TakeAoeDamage(float range, int damage, Vector2 position, DamageElement damageElement, bool isCrit = false)
		{
			List<EnemyPack> packs = gamePlaySessionData.enemyPacks;
			for (int index = packs.Count - 1; index >= 0; index--)
			{
				if (index < packs.Count && IsEnemyInRange(packs[index], position, range))
					DealDamage(packs[index].center, damage, damageElement, isCrit);
			}
		}

		public void HealthEnemy(Transform enemyCenter, int amount)
		{
			gamePlaySessionData.enemyPacks.Find(candidate => candidate.center == enemyCenter)?.Health(amount);
		}

		public void HealthAoe(float range, int amount, Vector2 position)
		{
			List<EnemyPack> packs = gamePlaySessionData.enemyPacks;
			for (int index = packs.Count - 1; index >= 0; index--)
			{
				EnemyPack pack = packs[index];
				if (IsEnemyInRange(pack, position, range))
					HealthEnemy(pack.center, amount);
			}
		}

		private void UpdateCallPerSecond()
		{
			if (duration > 0f)
			{
				duration -= Time.deltaTime;
				return;
			}

			duration = DamageTickInterval;
			CallPerSecond();
		}

		private void CallPerSecond()
		{
			for (int index = listDurationEnemyDamage.Count - 1; index >= 0; index--)
			{
				DurationEnemy hit = listDurationEnemyDamage[index];
				if (hit.duration <= 0f)
				{
					listDurationEnemyDamage.RemoveAt(index);
					continue;
				}

				DealDamage(hit.enemy, hit.damage, DamageElement.Fire, hit.isCrit);
				hit.duration -= DamageTickInterval;
				listDurationEnemyDamage[index] = hit;
			}
		}

		public void TakeDurationDamage(Transform enemy, int damage, float duration, bool isCrit = false)
		{
			listDurationEnemyDamage.Add(new DurationEnemy
			{
				enemy = enemy,
				damage = damage,
				duration = duration,
				isCrit = isCrit
			});
		}

		public void AddShield(Transform enemyCenter, int amount, TextMeshProUGUI tmpShield = null)
		{
			var target = gamePlaySessionData.enemyPacks.Find(pack => pack.center == enemyCenter);
			if (target != null)
				target.CurrentShield += amount;
		}

		public void AddShield(ShieldSkill shieldSkill, EnemyPack enemyPack, int amount, TextMeshProUGUI tmpShield = null)
		{
			if (enemyPack == null)
				return;

			enemyPack.shield = shieldSkill;
			enemyPack.CurrentShield += amount;
			if (tmpShield)
				enemyPack.tmpShield = tmpShield;
		}

		public void TakeAoeShield(float range, int amount, Vector2 position)
		{
			foreach (EnemyPack pack in FindEnemyByRange(position, range))
				AddShield(pack.center, amount);
		}

		public void AddImmuneElement(Transform enemyCenter, DamageElement damageElement)
		{
			var target = gamePlaySessionData.enemyPacks.Find(pack => pack.center == enemyCenter || pack.enemy.transform == enemyCenter);
			if (target != null)
				target.CurrentImmune = (int)damageElement;
		}

		public EnemyPack FindRandomNormalEnemy(EnemyPack enemy)
		{
			return gamePlaySessionData.enemyPacks.Find(candidate =>
				candidate != null && candidate != enemy &&
				candidate.enemy && candidate.enemy.activeSelf && candidate.record.Size == 1 &&
				string.IsNullOrEmpty(candidate.record.SkillId) &&
				candidate.center.position.y < startPosition.position.y);
		}

		public List<EnemyPack> FindInteractEnemy(EnemyPack rootEnemy)
		{
			var connected = new List<EnemyPack>();
			if (rootEnemy == null || rootEnemy.currentHealth <= 0)
			{
				return connected;
			}

			var visited = new HashSet<EnemyPack> { rootEnemy };
			connected.Add(rootEnemy);
			for (int index = 0; index < connected.Count; index++)
			{
				Vector2Int cell = connected[index].gridPosition;
				int sideOffset = (cell.y & 1) == 0 ? -1 : 0;
				AddNeighbors(cell + new Vector2Int(sideOffset, 1));
				AddNeighbors(cell + new Vector2Int(sideOffset, -1));
				AddNeighbors(cell + Vector2Int.left);
			}

			return connected;

			void AddNeighbors(Vector2Int cell)
			{
				foreach (EnemyPack enemy in gamePlaySessionData.enemyPacks)
				{
					if (enemy != null && enemy.currentHealth > 0 && enemy.gridPosition == cell && visited.Add(enemy))
					{
						connected.Add(enemy);
					}
				}
			}
		}
	}
}
