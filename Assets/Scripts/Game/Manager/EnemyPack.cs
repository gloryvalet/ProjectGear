using System;
using System.Collections.Generic;
using AttackSystem.EnemyAttack;
using AttackSystem.EnemyAttack.Common;
using DG.Tweening;
using GoogleSheetData.Scripts.Configuration;
using Other;
using TMPro;
using UnityEngine;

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

		public SpriteRenderer spriteRenderer;

		public List<GameObject> stacks;

		public float healthPerStack;

		public Vector2Int gridPosition;

		public int CurrentImmune = -1;

		public EnemyAsset asset;

		public Vector3 healthOffset;

		private Tween hitTween;

		private Vector3 originalScale = Vector3.one;

		public void Health(int amount)
		{
			currentHealth = Mathf.Min(record.MaxHp, currentHealth + amount);
			tmpHealth.text = currentHealth.ToString();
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
