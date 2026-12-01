using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DigitalRuby.LightningBolt;
using GoogleSheetData.Scripts.Configuration;
using Manager;
using Other;
using UnityEngine;

namespace AttackSystem.BulletEffect
{
	public class LightningEffect : BaseEffect
	{
		private readonly EnemyManager manager;

		public LightningEffect(EnemyManager manager)
		{
			this.manager = manager;
		}

		public override void ApplyEffect(List<EnemyPack> enemies, BulletEffectRecord effectRecord, Vector2 root)
		{
			PlayBolts(enemies, effectRecord, root).Forget();
		}

		private async UniTask PlayBolts(List<EnemyPack> enemies, BulletEffectRecord effectRecord, Vector2 root)
		{
			GameObject prefab = await AddressableHelper.LoadAsset<GameObject>(effectRecord.EffectPath);
			if (!manager || !prefab)
				return;

			foreach (EnemyPack enemy in enemies)
			{
				if (!manager.IsActiveEnemy(enemy))
				{
					continue;
				}

				GameObject instance = prefab.Spawn();
				var bolt = instance.GetComponent<LightningBoltScript>();
				bolt.StartObject.transform.position = root;
				bolt.EndObject.transform.position = enemy.center.position;
				if (Application.isPlaying)
				{
					instance.Despawn(effectRecord.Duration);
				}
			}
		}
	}
}
