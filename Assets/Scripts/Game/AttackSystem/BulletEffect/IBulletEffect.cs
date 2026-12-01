using System.Collections.Generic;
using GoogleSheetData.Scripts.Configuration;
using Manager;
using UnityEngine;

namespace AttackSystem.BulletEffect
{
	public interface IBulletEffect
	{
		void ApplyEffect(List<EnemyPack> enemies, BulletEffectRecord effectRecord, Vector2 root);
	}
}
