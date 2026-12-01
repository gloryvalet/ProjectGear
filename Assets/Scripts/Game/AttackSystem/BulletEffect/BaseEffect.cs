using System.Collections.Generic;
using GoogleSheetData.Scripts.Configuration;
using Manager;
using UnityEngine;

namespace AttackSystem.BulletEffect
{
	public class BaseEffect : IBulletEffect
	{
		public virtual void ApplyEffect(List<EnemyPack> enemies, BulletEffectRecord effectRecord, Vector2 root)
		{
		}
	}
}
