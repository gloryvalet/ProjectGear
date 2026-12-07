using System;
using System.Collections.Generic;
using AttackSystem.EnemyAttack;
using AttackSystem.EnemyAttack.Common;
using DG.Tweening;
using GoogleSheetData.Scripts.Configuration;
using Other;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Manager
{
	public class EnemyPack
	{
		public EnemyRecord record;

		public GameObject enemy;

		public Transform center;

		public ShieldSkill shield;

		public BaseEnemySkill skill;

		public int currentHealth;

		public int CurrentShield;

		public TextMeshProUGUI tmpHealth;

		public TextMeshProUGUI tmpShield;

		private Image healthFill;

		internal void InitializeHealthBar()
		{
			const string trackName = "Enemy Health Track";
			var track = tmpHealth.transform.Find(trackName) as RectTransform;
			if (track)
				healthFill = track.GetChild(0).GetComponent<Image>();
			else
			{
				Image background = CreateHealthGraphic(trackName, tmpHealth.transform);
				background.color = new Color32(15, 21, 29, 242);
				track = background.rectTransform;
				track.anchorMin = track.anchorMax = new Vector2(0.5f, 0.5f);
				track.anchoredPosition = new Vector2(0f, -25f);

				healthFill = CreateHealthGraphic("Fill", track);
				RectTransform fill = healthFill.rectTransform;
				fill.anchorMin = Vector2.zero;
				fill.anchorMax = Vector2.one;
				fill.offsetMin = new Vector2(3f, 3f);
				fill.offsetMax = new Vector2(-3f, -3f);
			}

			track.sizeDelta = new Vector2(record.Size >= 3 ? 145f : 87f, 14f);
			RefreshHealthBar();
		}

		private static Image CreateHealthGraphic(string name, Transform parent)
		{
			var graphic = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
			graphic.transform.SetParent(parent, false);
			graphic.raycastTarget = false;
			return graphic;
		}

		private void RefreshHealthBar()
		{
			if (!healthFill)
				return;

			float fill = Mathf.Clamp01((float)currentHealth / Mathf.Max(1, record.MaxHp));
			healthFill.enabled = fill > 0f;
			healthFill.rectTransform.anchorMax = new Vector2(fill, 1f);
			healthFill.color = fill < 0.30f ? new Color32(236, 53, 53, 255) : new Color32(140, 219, 69, 255);
		}

		public SpriteRenderer spriteRenderer;

		public List<GameObject> stacks;

		public float healthPerStack;

		public Vector2Int gridPosition;

		public int CurrentImmune = -1;

		public EnemyAsset asset;

		public Vector3 healthOffset;

		internal bool hasZombieArt;
		private ZombieWalkCycle walkCycle;
		private float walkPhase;
		private Vector3 visualRestPosition;

		internal void InitializeWalk(Sprite art, int spawnIndex)
		{
			bool useFixedFrames = record.PrefabPath == "BossEnemy" ||
				(record.Size == 1 && record.PrefabPath == "NormalEnemy");
			walkCycle = ZombieWalkCycle.For(art, useFixedFrames);
			if (walkCycle?.UsesFixedFacingFrames == true)
				spriteRenderer.flipX = false;
			visualRestPosition = spriteRenderer.transform.localPosition;
			walkPhase = walkCycle?.UsesReferenceFrames == true ? 0f : Mathf.Repeat(spawnIndex * 0.381966f, 1f);
		}

		internal void AnimateWalk(float distance)
		{
			if (walkCycle == null || distance <= 0f)
				return;

			float strideDistance = record.Size == 3 ? 0.90f : 0.58f;
			walkPhase = Mathf.Repeat(walkPhase + distance / strideDistance, 1f);
			if (walkCycle.UsesReferenceFrames)
			{
				float angle = walkPhase * 2f * Mathf.PI;
				Transform visual = spriteRenderer.transform;
				visual.localPosition = visualRestPosition + Vector3.up * (Mathf.Abs(Mathf.Sin(angle)) * 0.055f);
				visual.localRotation = Quaternion.Euler(0f, 0f, 3.2f * Mathf.Sin(angle));
			}
			if (walkCycle.MirrorsSecondHalf)
				spriteRenderer.flipX = walkPhase >= 0.5f;
			Sprite pose = walkCycle.FrameAt(walkPhase);
			if (spriteRenderer.sprite != pose)
				spriteRenderer.sprite = pose;
		}

		private Tween hitTween;

		private Vector3 originalScale = Vector3.one;

		private SpeedSkill speedSkill;
		private float speedBoostRemaining;
		private float speedBoostDistancePerSecond;

		internal bool StartSpeedBoost(SpeedSkill skill, float distance, float duration)
		{
			if (speedSkill)
				return false;

			speedSkill = skill;
			speedBoostRemaining = duration;
			speedBoostDistancePerSecond = distance / duration;
			return true;
		}

		internal float TakeSpeedAdvance(float deltaTime)
		{
			if (!speedSkill)
				return 0f;

			float boostedTime = Mathf.Min(deltaTime, speedBoostRemaining);
			float distance = boostedTime * speedBoostDistancePerSecond;
			speedBoostRemaining -= boostedTime;
			if (speedBoostRemaining <= 0f)
				speedSkill.DestroySkill();
			return distance;
		}

		internal void StopSpeedBoost(SpeedSkill skill)
		{
			if (speedSkill != skill)
				return;

			speedSkill = null;
			speedBoostRemaining = 0f;
			speedBoostDistancePerSecond = 0f;
		}

		public void Health(int amount)
		{
			currentHealth = Mathf.Min(record.MaxHp, currentHealth + amount);
			tmpHealth.text = currentHealth.ToString();
			RefreshHealthBar();
		}

		public void TakeDamage(int damage, Action<EnemyPack> isDead, DamageElement damageElement, Action<Vector2> isImmune, Action<int, Vector2> onDamageDealt = null)
		{
			if (damage < 1)
			{
				return;
			}

			if (damageElement != DamageElement.None && CurrentImmune == (int)damageElement)
			{
				isImmune?.Invoke(center.position);
				return;
			}

			int absorbed = Mathf.Min(damage, CurrentShield);
			CurrentShield -= absorbed;
			if (shield && CurrentShield <= 0)
			{
				if (absorbed > 0)
					GamePlayManager.Instance?.enemyManager?.PlayShieldBreak(center.position, record.Size);
				shield.DestroySkill();
			}

			if (tmpShield)
			{
				tmpShield.text = CurrentShield > 0 ? CurrentShield.ToString() : string.Empty;
			}

			int healthDamage = damage - absorbed;
			if (healthDamage > 0)
			{
				onDamageDealt?.Invoke(healthDamage, center.position);
			}

			currentHealth -= healthDamage;
			RefreshHealthBar();
			if (currentHealth <= 0)
			{
				isDead?.Invoke(this);
				tmpHealth.text = string.Empty;
				return;
			}

			PlayBeHitEffect();
			tmpHealth.text = currentHealth.ToString();
			int remainingLayers = (int)(currentHealth / healthPerStack);
			while (stacks.Count > remainingLayers && stacks.Count > 0)
			{
				int last = stacks.Count - 1;
				stacks[last].Despawn();
				stacks.RemoveAt(last);
				Transform visual = spriteRenderer.transform;
				visual.localPosition = new Vector3(0f, visual.localPosition.y - 0.15f, 0f);
				((Component)tmpHealth).transform.position = visual.position + healthOffset;
			}
		}

		private void PlayBeHitEffect()
		{
			StopHitEffect();
			hitTween = enemy.transform.DOScale(originalScale * 1.1f, 0.1f)
				.SetLoops(2, LoopType.Yoyo)
				.SetEase(Ease.OutQuad)
				.OnKill(() => hitTween = null);
		}

		internal void StopHitEffect()
		{
			if (hitTween == null)
			{
				return;
			}

			hitTween.Kill();
			hitTween = null;
			enemy.transform.localScale = originalScale;
		}
	}
}
