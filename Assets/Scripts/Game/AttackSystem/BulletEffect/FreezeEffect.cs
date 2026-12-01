using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GoogleSheetData.Scripts.Configuration;
using Manager;
using Other;
using UnityEngine;

namespace AttackSystem.BulletEffect
{
	public class FreezeEffect : BaseEffect
	{
		private readonly EnemyManager manager;
		private readonly HashSet<EnemyPack> frozen = new HashSet<EnemyPack>();
		private readonly Dictionary<EnemyPack, GameObject> overlays = new Dictionary<EnemyPack, GameObject>();

		public FreezeEffect(EnemyManager manager)
		{
			this.manager = manager;
		}

		public override void ApplyEffect(List<EnemyPack> enemies, BulletEffectRecord effectRecord, Vector2 root)
		{
			ApplyFreeze(enemies, effectRecord).Forget();
		}

		private async UniTask ApplyFreeze(List<EnemyPack> enemies, BulletEffectRecord effectRecord)
		{
			GameObject prefab = await AddressableHelper.LoadAsset<GameObject>(effectRecord.EffectPath);
			if (!manager || !prefab)
				return;

			var affected = new List<EnemyPack>();
			foreach (EnemyPack target in enemies)
			{
				if (!manager.IsActiveEnemy(target) || overlays.ContainsKey(target))
					continue;

				GameObject overlay = prefab.Spawn(rotation: Quaternion.identity, parent: target.center);
				overlay.transform.localPosition = Vector3.zero;
				overlay.transform.localScale = Vector3.one;
				var renderer = overlay.GetComponent<SpriteRenderer>();
				renderer.sortingLayerID = target.spriteRenderer.sortingLayerID;
				renderer.sortingOrder = target.spriteRenderer.sortingOrder + 1;
				overlays.Add(target, overlay);

				string spriteAddress = target.record.Size switch
				{
					2 => "Ice_Boss_1",
					3 => "Ice_Boss_2",
					_ => "Ice"
				};
				Sprite sprite = await AddressableHelper.LoadAsset<Sprite>(spriteAddress);
				if (!manager)
					return;
				if (!overlays.TryGetValue(target, out GameObject current) || current != overlay)
					continue;
				if (!sprite)
				{
					RecycleOverlay(target);
					continue;
				}

				renderer.sprite = sprite;
				affected.AddRange(manager.FindInteractEnemy(target));
				if (Application.isPlaying)
					RecycleOverlayAfter(target, effectRecord.Duration).Forget();
			}

			foreach (EnemyPack enemy in affected)
			{
				if (!manager.IsActiveEnemy(enemy) || !frozen.Add(enemy))
					continue;

				enemy.enemy.transform.SetParent(null);
				((Component)enemy.tmpHealth).transform.SetParent(manager.tmpFreezeHolder);
				if (enemy.tmpShield != null)
				{
					((Component)enemy.tmpShield).transform.SetParent(manager.tmpFreezeHolder);
				}
			}

			if (affected.Count > 0 && Application.isPlaying)
				ThawAfter(affected, effectRecord.Duration).Forget();
		}

		public void Release(EnemyPack enemy)
		{
			RecycleOverlay(enemy);
			Thaw(enemy);
		}

		private void Thaw(EnemyPack enemy)
		{
			if (!frozen.Remove(enemy))
			{
				return;
			}

			enemy.enemy.transform.SetParent(manager.enemyHolder);
			((Component)enemy.tmpHealth).transform.SetParent(manager.tmpHolder);
			if (enemy.tmpShield != null)
			{
				((Component)enemy.tmpShield).transform.SetParent(manager.tmpHolder);
			}
		}

		private async UniTask ThawAfter(List<EnemyPack> enemies, float duration)
		{
			await UniTask.WaitForSeconds(duration);
			if (!manager)
				return;

			foreach (EnemyPack enemy in enemies)
				Thaw(enemy);
		}

		private async UniTask RecycleOverlayAfter(EnemyPack enemy, float duration)
		{
			await UniTask.WaitForSeconds(duration);
			if (manager)
				RecycleOverlay(enemy);
		}

		private void RecycleOverlay(EnemyPack enemy)
		{
			if (overlays.Remove(enemy, out GameObject overlay))
				overlay.Despawn();
		}
	}
}
